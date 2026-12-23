using System.Diagnostics;
using SpiceSharp;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.Entities;
using SpiceSharp.ParameterSets;
using SpiceSharp.Simulations;
using SpiceSharp.Simulations.IntegrationMethods;
using SpiceSharpParser;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;
using SpiceSharpParser.ModelReaders.Netlist.Spice;

namespace TubeAudioStudio;

public enum LiveDspMode
{
    FastKorenFir = 0,
    FullSpiceFixedTran = 1,
}

public enum LiveTranRateMode
{
    Auto = 0,
    HalfRate = 1,
    Native1x = 2,
    Oversampled2x = 3,
    Oversampled4x = 4,
}

/// <summary>
/// Live, zero-allocation per-sample FixedTrapezoidal SPICE .TRAN solver for real-time WASAPI streaming.
/// Uses <see cref="FastKorenMnaTranSolver"/> (Schur-complement pre-factorized MNA / Discrete K-Method)
/// by default for ~20-50x faster exact cycle-by-cycle FixedTrapezoidal simulation (supporting 48 kHz,
/// 96 kHz, and 192 kHz 4x oversampled .TRAN across all 11 circuits), with automatic fallback to
/// generic <see cref="Transient"/> if an unknown nonlinear device is ever encountered.
/// </summary>
public sealed class RealtimeSpiceTranSession : ILiveSignalPath
{
    private const double SwitchOnOhms = 0.05;
    private const double SwitchOffOhms = 1e7;

    private readonly FastKorenMnaTranSolver? fastSolver;
    private readonly Circuit? fallbackCircuit;
    private readonly LiveSampleWaveform? liveWave;
    private readonly int rateCode; // -2 = HalfRate (1/2x), 1 = Native (1x), 2 = 2x, 4 = 4x
    private readonly float dcR;
    private readonly float paramSmooth;

    private Transient? tran;
    private RealVoltageExport? vAcOut;
    private IEnumerator<int>? enumerator;

    private readonly Dictionary<string, ResistorHandle> resistors = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, VcvsHandle> vcvs = new(StringComparer.OrdinalIgnoreCase);

    private double driveScale;
    private double driveScaleTarget;
    private double outNorm;
    private double outNormTarget;
    private double lastRawVolts;

    private float prevIn;
    private bool halfToggle;
    private float h0, h1, h2, h3;
    private float dcX1, dcY1;
    private long fallbackSteps;
    private long livePotUpdates;

    private sealed class LiveSampleWaveform : ParameterSet<IWaveformDescription>, IWaveformDescription, IWaveform
    {
        public double Value { get; set; }
        public IWaveform Create(IBindingContext context) => this;
        public void Probe() { }
        public void Accept() { }
        public override IWaveformDescription Clone() => this;
    }

    private sealed record ResistorHandle(
        SpiceSharp.Components.Resistors.Parameters EntityParams,
        SpiceSharp.Components.Resistors.Parameters BehaviorParams,
        ITemperatureBehavior TempBehavior)
    {
        public double LastOhms { get; set; } = double.NaN;

        public void SetResistance(double ohms)
        {
            if (Math.Abs(ohms - LastOhms) <= 1e-6) return;
            LastOhms = ohms;
            EntityParams.Resistance = ohms;
            BehaviorParams.Resistance = ohms;
            TempBehavior.Temperature();
        }
    }

    private sealed record VcvsHandle(
        SpiceSharp.Components.VoltageControlledVoltageSources.Parameters EntityParams,
        SpiceSharp.Components.VoltageControlledVoltageSources.Parameters BehaviorParams)
    {
        public double LastGain { get; set; } = double.NaN;

        public void SetGain(double gain)
        {
            if (Math.Abs(gain - LastGain) <= 1e-9) return;
            LastGain = gain;
            EntityParams.Coefficient = gain;
            BehaviorParams.Coefficient = gain;
        }
    }

    private RealtimeSpiceTranSession(
        StudioSettings initialSettings,
        FastKorenMnaTranSolver? fastSolver,
        Circuit? fallbackCircuit,
        LiveSampleWaveform? liveWave,
        int deviceSampleRate,
        int solverSampleRate,
        int rateCode,
        double initialTubeDivisor,
        double plateVolts,
        double plateCurrentMa,
        double plateWatts,
        double plateMaxWatts,
        string tubeLabel,
        string voiceName,
        long compileMs)
    {
        Settings = initialSettings;
        Voice = initialSettings.Voice;
        this.fastSolver = fastSolver;
        this.fallbackCircuit = fallbackCircuit;
        this.liveWave = liveWave;
        SampleRate = deviceSampleRate;
        SolverSampleRate = solverSampleRate;
        this.rateCode = rateCode;

        PlateVolts = plateVolts;
        PlateCurrentMa = plateCurrentMa;
        PlateWatts = plateWatts;
        PlateMaxWatts = plateMaxWatts;
        TubeLabel = tubeLabel;
        VoiceName = voiceName;
        CompileMilliseconds = compileMs;

        double driveV = Math.Max(0.002, initialSettings.DriveMv / 1000.0);
        driveScale = driveScaleTarget = driveV / 0.72;
        outNorm = outNormTarget = 1.0 / Math.Max(0.1, initialTubeDivisor);

        dcR = 1f - (2f * MathF.PI * 8f / Math.Max(8000, deviceSampleRate));
        paramSmooth = 1f - MathF.Exp(-1f / (0.004f * Math.Max(8000, solverSampleRate)));

        if (fastSolver != null)
        {
            for (int i = 0; i < 64; i++)
            {
                double v = fastSolver.Step(0.0);
                if (double.IsFinite(v)) lastRawVolts = v;
            }

            float initOut = (float)(lastRawVolts * outNorm);
            h0 = h1 = h2 = h3 = initOut;
            dcX1 = initOut;
            dcY1 = 0f;
        }
        else
        {
            StartFallbackTransientIterator();
        }
    }

    public StudioSettings Settings { get; private set; }
    public TubeVoiceKind Voice { get; }
    public int SampleRate { get; }
    public int SolverSampleRate { get; }
    public bool IsSchurAccelerated => fastSolver != null;
    public int WarmupLength => fastSolver != null ? 192 : 48;
    public double PlateVolts { get; }
    public double PlateCurrentMa { get; }
    public double PlateWatts { get; }
    public double PlateMaxWatts { get; }
    public string TubeLabel { get; }
    public string VoiceName { get; }
    public long CompileMilliseconds { get; }
    public long FallbackSteps => Interlocked.Read(ref fallbackSteps);
    public long LivePotUpdates => Interlocked.Read(ref livePotUpdates);

    public string RateTag => rateCode switch
    {
        -2 => $"TRAN {SolverSampleRate / 1000.0:F0}k (½×)",
        2 => $"TRAN {SolverSampleRate / 1000.0:F0}k (2×)",
        4 => $"TRAN {SolverSampleRate / 1000.0:F0}k (4×)",
        _ => $"TRAN {SolverSampleRate / 1000.0:F0}k",
    };

    public string ModeSummary => fastSolver != null
        ? $"DK-MNA .TRAN {SolverSampleRate / 1000.0:F1} kHz"
        : $"FixedTrap {SolverSampleRate / 1000.0:F1} kHz";

    public static RealtimeSpiceTranSession Create(
        StudioSettings settings,
        int deviceSampleRate,
        LiveTranRateMode rateMode = LiveTranRateMode.Auto,
        bool forceGenericSpiceSharp = false)
    {
        var sw = Stopwatch.StartNew();
        string libPath = TubeAudioEngine.FindStandardAnalogLib();
        string netlist = TubeAudioEngine.BuildLiveTranNetlist(settings, libPath, out double tubeDivisor);

        var compiled = SpiceCompiler.CompileText(netlist, new SpiceCompileOptions
        {
            Dialect = SpiceDialect.LTspice,
            ConfigureReader = r => r.UseCustomComponents(),
        });
        if (!compiled.Success || compiled.Model == null)
        {
            throw new InvalidOperationException(
                "Live SPICE .TRAN compile failed: " + string.Join("; ", compiled.Diagnostics));
        }

        int rateCode = ResolveRateCode(settings.Voice, rateMode, forceGenericSpiceSharp);
        int solverRate = rateCode switch
        {
            -2 => Math.Max(8000, deviceSampleRate / 2),
            2 => deviceSampleRate * 2,
            4 => deviceSampleRate * 4,
            _ => deviceSampleRate,
        };
        double solverDt = 1.0 / solverRate;

        var (tubeLabel, maxW) = TubeAudioEngine.GetTubeRating(settings.Voice);

        if (!forceGenericSpiceSharp &&
            FastKorenMnaTranSolver.TryCreate(compiled.Model, solverDt, out var fast, out double fastVp, out double fastIp) &&
            fast != null)
        {
            sw.Stop();
            return new RealtimeSpiceTranSession(
                settings,
                fast,
                null,
                null,
                deviceSampleRate,
                solverRate,
                rateCode,
                tubeDivisor,
                fastVp,
                fastIp * 1000.0,
                Math.Max(0.0, fastVp * fastIp),
                maxW,
                tubeLabel,
                TubeAudioEngine.GetVoiceDisplayName(settings.Voice),
                sw.ElapsedMilliseconds);
        }

        // Fallback: generic SpiceSharp.Simulations.Transient
        foreach (var sim in compiled.Model.Simulations)
        {
            sim.Execute(compiled.Model.Circuit);
        }

        double opVp = TubeAudioEngine.ReadMeas(compiled.Model, "op_vp", 200.0);
        double opIp = Math.Abs(TubeAudioEngine.ReadMeas(compiled.Model, "op_ip", 0.001));
        var circuit = compiled.Model.Circuit;
        var vin = (VoltageSource)circuit["VIN"];
        var wave = new LiveSampleWaveform();
        vin.Parameters.Waveform = wave;

        sw.Stop();
        return new RealtimeSpiceTranSession(
            settings,
            null,
            circuit,
            wave,
            deviceSampleRate,
            solverRate,
            rateCode,
            tubeDivisor,
            opVp,
            opIp * 1000.0,
            Math.Max(0.0, opVp * opIp),
            maxW,
            tubeLabel,
            TubeAudioEngine.GetVoiceDisplayName(settings.Voice),
            sw.ElapsedMilliseconds);
    }

    public static int ResolveRateCode(TubeVoiceKind voice, LiveTranRateMode mode, bool genericFallback = false) => mode switch
    {
        LiveTranRateMode.HalfRate => -2,
        LiveTranRateMode.Native1x => 1,
        LiveTranRateMode.Oversampled2x => 2,
        LiveTranRateMode.Oversampled4x => 4,
        _ when genericFallback => voice is TubeVoiceKind.Blackface6L6Clean
            or TubeVoiceKind.Kt88UltralinearHifi
            or TubeVoiceKind.VoxAc30El84Chime
            ? -2
            : 1,
        // With Schur-complement DK-MNA, ALL 11 circuits easily run at 2x Hi-Res (96 kHz) in Auto!
        _ => 2,
    };

    private void StartFallbackTransientIterator()
    {
        if (fallbackCircuit == null || liveWave == null) return;
        enumerator?.Dispose();
        resistors.Clear();
        vcvs.Clear();

        double dt = 1.0 / SolverSampleRate;
        tran = new Transient("live_fixed_tran", new FixedTrapezoidal
        {
            Step = dt,
            StopTime = 1e9,
            TransientMaxIterations = 24,
        });
        vAcOut = new RealVoltageExport(tran, "ac_out");
        enumerator = tran.Run(fallbackCircuit, Simulation.Exports).GetEnumerator();

        liveWave.Value = 0.0;
        enumerator.MoveNext();
        BindFallbackHandles();

        for (int i = 0; i < 64; i++)
        {
            enumerator.MoveNext();
            double v = vAcOut.Value;
            if (double.IsFinite(v)) lastRawVolts = v;
        }

        float initOut = (float)(lastRawVolts * outNorm);
        h0 = h1 = h2 = h3 = initOut;
        dcX1 = initOut;
        dcY1 = 0f;
    }

    private void BindFallbackHandles()
    {
        if (fallbackCircuit == null || tran == null) return;
        foreach (var entity in fallbackCircuit)
        {
            if (entity is Resistor r &&
                tran.EntityBehaviors.TryGetBehaviors(r.Name, out var rCont) &&
                rCont.TryGetValue<ITemperatureBehavior>(out var tb) &&
                rCont.TryGetParameterSet<SpiceSharp.Components.Resistors.Parameters>(out var rBehParams))
            {
                resistors[r.Name] = new ResistorHandle(r.Parameters, rBehParams, tb);
            }
            else if (entity is VoltageControlledVoltageSource e &&
                     tran.EntityBehaviors.TryGetBehaviors(e.Name, out var eCont) &&
                     eCont.TryGetParameterSet<SpiceSharp.Components.VoltageControlledVoltageSources.Parameters>(out var eBehParams))
            {
                vcvs[e.Name] = new VcvsHandle(e.Parameters, eBehParams);
            }
        }
    }

    public float ProcessSample(float x)
    {
        float rawOut;
        if (rateCode == 1)
        {
            rawOut = StepSpice(x);
            prevIn = x;
        }
        else if (rateCode == 2)
        {
            float y0 = StepSpice(0.5f * (prevIn + x));
            float y1 = StepSpice(x);
            prevIn = x;
            rawOut = 0.5f * (y0 + y1);
        }
        else if (rateCode == 4)
        {
            float d = x - prevIn;
            float y0 = StepSpice(prevIn + (0.25f * d));
            float y1 = StepSpice(prevIn + (0.50f * d));
            float y2 = StepSpice(prevIn + (0.75f * d));
            float y3 = StepSpice(x);
            prevIn = x;
            // 3rd-order binomial anti-aliasing low-pass [1, 3, 3, 1] / 8 (triple zero at Nyquist!)
            rawOut = 0.125f * (y0 + (3f * y1) + (3f * y2) + y3);
        }
        else
        {
            halfToggle = !halfToggle;
            if (halfToggle)
            {
                float xAvg = 0.5f * (prevIn + x);
                prevIn = x;
                h0 = h1;
                h1 = h2;
                h2 = h3;
                h3 = StepSpice(xAvg);
                rawOut = (0.5625f * (h1 + h2)) - (0.0625f * (h0 + h3));
            }
            else
            {
                prevIn = x;
                rawOut = h2;
            }
        }

        float dcOut = rawOut - dcX1 + (dcR * dcY1);
        dcX1 = rawOut;
        dcY1 = dcOut;
        return dcOut;
    }

    private float StepSpice(float xNorm)
    {
        driveScale += (driveScaleTarget - driveScale) * paramSmooth;
        outNorm += (outNormTarget - outNorm) * paramSmooth;
        double vIn = driveScale * Math.Clamp((double)xNorm, -2.5, 2.5);

        if (fastSolver != null)
        {
            double v = fastSolver.Step(vIn);
            if (double.IsFinite(v))
            {
                lastRawVolts = v;
            }
            else
            {
                Interlocked.Increment(ref fallbackSteps);
            }

            return (float)(lastRawVolts * outNorm);
        }

        liveWave!.Value = vIn;
        bool ok = false;
        try
        {
            if (enumerator != null && enumerator.MoveNext())
            {
                double v = vAcOut!.Value;
                if (double.IsFinite(v))
                {
                    lastRawVolts = v;
                    ok = true;
                }
            }
        }
        catch (SpiceSharpException)
        {
            ok = false;
        }

        if (!ok)
        {
            Interlocked.Increment(ref fallbackSteps);
            try { StartFallbackTransientIterator(); } catch { }
        }

        return (float)(lastRawVolts * outNorm);
    }

    /// <summary>
    /// Mutates potentiometers, driver gains, and CK / Cab switches directly inside the active MNA matrix
    /// on the audio thread in ~6 us without re-compiling or losing capacitor/inductor state.
    /// </summary>
    public bool TryApplyLiveSettings(StudioSettings s)
    {
        if (s.Voice != Voice) return false;
        Settings = s;

        double driveV = Math.Max(0.002, s.DriveMv / 1000.0);
        driveScaleTarget = driveV / 0.72;

        bool dirty = false;
        dirty |= SetRes("RSW_CK", s.CathodeBypassEnabled ? SwitchOnOhms : SwitchOffOhms);
        dirty |= SetRes("RSW_CAB", s.CabFilterEnabled ? SwitchOnOhms : SwitchOffOhms);

        double tubeDivisor;
        switch (Voice)
        {
            case TubeVoiceKind.Ecc83GuitarCrunch:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.06, 0.92);
                dirty |= SetRes("RGAIN1", Math.Max(10e3, (1.0 - gainA) * 500e3));
                dirty |= SetRes("RGAIN2", Math.Max(10e3, gainA * 500e3));
                double trebA = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                dirty |= SetRes("RTREB1", Math.Max(5e3, (1.0 - trebA) * 250e3));
                dirty |= SetRes("RTREB2", Math.Max(5e3, trebA * 250e3));
                dirty |= SetRes("RBASS", Math.Max(5e3, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 1000e3));
                dirty |= SetRes("RMID", Math.Max(500.0, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 25e3));
                tubeDivisor = 28.0;
                break;
            }

            case TubeVoiceKind.TweedChamp6V6:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.95);
                dirty |= SetRes("RVOL1", Math.Max(10e3, (1.0 - gainA) * 1000e3));
                dirty |= SetRes("RVOL2", Math.Max(10e3, gainA * 1000e3));
                tubeDivisor = 115.0;
                break;
            }

            case TubeVoiceKind.VoxAc30El84Chime:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.95);
                dirty |= SetRes("RGAIN1", Math.Max(10e3, (1.0 - gainA) * 500e3));
                dirty |= SetRes("RGAIN2", Math.Max(10e3, gainA * 500e3));
                double trebA = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                dirty |= SetRes("RTREB1", Math.Max(10e3, (1.0 - trebA) * 1000e3));
                dirty |= SetRes("RTREB2", Math.Max(10e3, trebA * 1000e3));
                dirty |= SetRes("RBASS", Math.Max(10e3, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 1000e3));
                dirty |= SetRes("RMID", Math.Max(1e3, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 22e3));
                tubeDivisor = 105.0;
                break;
            }

            case TubeVoiceKind.Blackface6L6Clean:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.95);
                dirty |= SetRes("RVOL1", Math.Max(10e3, (1.0 - gainA) * 1000e3));
                dirty |= SetRes("RVOL2", Math.Max(10e3, gainA * 1000e3));
                double trebA = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                dirty |= SetRes("RTREB1", Math.Max(5e3, (1.0 - trebA) * 250e3));
                dirty |= SetRes("RTREB2", Math.Max(5e3, trebA * 250e3));
                dirty |= SetRes("RBASS", Math.Max(5e3, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 250e3));
                dirty |= SetRes("RMID", Math.Max(500.0, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 10e3));
                tubeDivisor = 135.0;
                break;
            }

            case TubeVoiceKind.Ecc82StudioConsole:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.10, 0.95);
                dirty |= SetRes("RGAIN1", Math.Max(2e3, (1.0 - gainA) * 100e3));
                dirty |= SetRes("RGAIN2", Math.Max(5e3, gainA * 100e3));
                double bassA = Math.Clamp(s.BassPercent / 100.0, 0.05, 0.95);
                dirty |= SetRes("RBTOP", Math.Max(2e3, (1.0 - bassA) * 100e3));
                dirty |= SetRes("RBBOT", Math.Max(2e3, bassA * 100e3));
                double trebA = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                dirty |= SetRes("RTTOP", Math.Max(2e3, (1.0 - trebA) * 100e3));
                dirty |= SetRes("RTBOT", Math.Max(2e3, trebA * 100e3));
                tubeDivisor = Math.Max(2.5, driveV * gainA * (s.CathodeBypassEnabled ? 60.0 : 38.0));
                break;
            }

            case TubeVoiceKind.Ecc88SrppHeadphone:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.10, 1.0);
                dirty |= SetRes("RGAIN1", Math.Max(1e3, (1.0 - gainA) * 50e3));
                dirty |= SetRes("RGAIN2", Math.Max(5e3, gainA * 50e3));
                tubeDivisor = Math.Max(1.0, driveV * gainA * (s.CathodeBypassEnabled ? 12.0 : 8.5));
                break;
            }

            case TubeVoiceKind.Kt88UltralinearHifi:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.15, 1.0);
                dirty |= SetVcvs("EDRV_A", 10.0 * gainA);
                dirty |= SetVcvs("EDRV_B", -10.0 * gainA);
                tubeDivisor = 175.0;
                break;
            }

            case TubeVoiceKind.Ecc83CleanPreamp:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.10, 1.0);
                dirty |= SetRes("RGAIN1", Math.Max(1e3, (1.0 - gainA) * 100e3));
                dirty |= SetRes("RGAIN2", Math.Max(5e3, gainA * 100e3));
                tubeDivisor = Math.Max(2.0, driveV * gainA * (s.CathodeBypassEnabled ? 65.0 : 35.0));
                break;
            }

            case TubeVoiceKind.Triode300BSet:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.15, 1.0);
                dirty |= SetVcvs("EDRV", 180.0 * gainA);
                tubeDivisor = 120.0;
                break;
            }

            case TubeVoiceKind.PentodeEl34PushPull:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.15, 1.0);
                dirty |= SetVcvs("EDRV_A", 65.0 * gainA);
                dirty |= SetVcvs("EDRV_B", -65.0 * gainA);
                tubeDivisor = 150.0;
                break;
            }

            case TubeVoiceKind.Ecc83RiaaPhono:
                tubeDivisor = Math.Max(0.8, driveV * (s.CathodeBypassEnabled ? 260.0 : 140.0));
                break;

            default:
                tubeDivisor = 10.0;
                break;
        }

        if (dirty && fastSolver != null)
        {
            fastSolver.RebuildProjections();
        }

        outNormTarget = 1.0 / Math.Max(0.1, tubeDivisor);
        Interlocked.Increment(ref livePotUpdates);
        return true;
    }

    private bool SetRes(string name, double ohms)
    {
        if (fastSolver != null) return fastSolver.SetResistor(name, ohms);
        if (resistors.TryGetValue(name, out var h))
        {
            h.SetResistance(ohms);
            return true;
        }

        return false;
    }

    private bool SetVcvs(string name, double gain)
    {
        if (fastSolver != null) return fastSolver.SetVcvs(name, gain);
        if (vcvs.TryGetValue(name, out var h))
        {
            h.SetGain(gain);
            return true;
        }

        return false;
    }

    public void Dispose()
    {
        enumerator?.Dispose();
        enumerator = null;
    }
}
