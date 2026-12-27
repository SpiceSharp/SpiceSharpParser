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
    DkMnaFixedTrap = 1,
    DkMnaFixedGear2 = 2,
    DkMnaFixedEuler = 3,
    SpiceSharpFixedTrap = 4,
    SpiceSharpFixedEuler = 5,
    SpiceSharpAdaptiveTrap = 6,
    SpiceSharpAdaptiveGear = 7,
    SpiceSharpBehavioralTrap = 8,
}

public enum LiveTranRateMode
{
    Auto = 0,
    QuarterRate = 1,
    HalfRate = 2,
    Native1x = 3,
    Oversampled2x = 4,
    Oversampled4x = 5,
}

/// <summary>
/// Live, real-time cycle-by-cycle SPICE .TRAN solver session for WASAPI audio streaming.
/// Supports both Schur-complement / Discrete K-Method accelerated engines (FixedTrap, Gear/BDF2, FixedEuler)
/// and pure, unmodified <see cref="Transient"/> SpiceSharp engines without DK-MNA:
/// - Native C# Koren FixedTrapezoidal &amp; FixedEuler (full sparse MNA)
/// - Native C# Koren Adaptive Trapezoidal &amp; Adaptive Gear (LTE variable timestep with 1-sample lookahead)
/// - Pure SPICE netlist Behavioral B-Source FixedTrapezoidal (no custom C# tube components, no DK-MNA)
/// All engines support 0 ms live potentiometer &amp; CK/Cab switch mutation without recompiling.
/// </summary>
public sealed class RealtimeSpiceTranSession : ILiveSignalPath
{
    private const double SwitchOnOhms = 0.05;
    private const double SwitchOffOhms = 1e7;
    private const int AdaptiveMaxSubSteps = 24;

    private readonly FastKorenMnaTranSolver? fastSolver;
    private readonly Circuit? spiceCircuit;
    private readonly LiveSampleWaveform? fixedWave;
    private readonly LiveAdaptiveWaveform? adaptiveWave;
    private readonly int rateCode; // -4 = 1/4x, -2 = 1/2x, 1 = 1x, 2 = 2x, 4 = 4x
    private readonly double solverDt;
    private readonly float dcR;
    private readonly float paramSmooth;

    private Transient? tran;
    private RealVoltageExport? vAcOut;
    private IEnumerator<int>? enumerator;

    private readonly Dictionary<string, ResistorHandle> resistors = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string, VcvsHandle> vcvs = new(StringComparer.OrdinalIgnoreCase);

    private readonly double initialVariacScale;
    private double driveScale;
    private double driveScaleTarget;
    private double outNorm;
    private double outNormTarget;
    private double lastRawVolts;

    // Smooth zero-allocation multi-step MNA parameter ramping (eliminates knob zipper noise & switch clicks!)
    private sealed class RampEntry
    {
        public readonly string Name;
        public double Cur;
        public double Target;

        public RampEntry(string name, double cur, double target)
        {
            Name = name;
            Cur = cur;
            Target = target;
        }
    }

    private readonly List<RampEntry> rampResList = new(16);
    private readonly Dictionary<string, RampEntry> rampResByName = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<RampEntry> rampVcvsList = new(4);
    private readonly Dictionary<string, RampEntry> rampVcvsByName = new(StringComparer.OrdinalIgnoreCase);
    private double curRailScale = 1.0;
    private double targetRailScale = 1.0;
    private int rampStepsRemaining;
    private int rampSampleCountdown;
    private int consecutiveFaults;
    private volatile bool needsRecovery;

    // Rate-conversion (half-band FIR for 2x/4x/1/2x) & DC-blocker state
    private float prevIn;
    private bool halfToggle;
    private int quarterPhase;
    private float quarterAccum;
    private float h0, h1, h2, h3;
    private float dcX1, dcY1;

    // 7-tap linear-phase half-band FIR filter states (flat passband, >52 dB stopband)
    // Prototype taps: [-0.0365, 0, 0.2865, 0.5, 0.2865, 0, -0.0365]
    private const float HbC0 = 0.5f;
    private const float HbC1 = 0.2865f;
    private const float HbC3 = -0.0365f;
    private readonly float[] up1Hist = new float[8];
    private readonly float[] dn1Hist = new float[8];
    private readonly float[] up2Hist = new float[8];
    private readonly float[] dn2Hist = new float[8];
    private readonly float[] halfInHist = new float[8];
    private int up1Pos, dn1Pos, up2Pos, dn2Pos, halfInPos;

    // Adaptive LTE streaming synchronization state (1-sample lookahead continuous interpolation)
    private long adaptiveWriteIndex;
    private double prevExportTime;
    private double prevExportOut;
    private double currExportTime;
    private double currExportOut;
    private int baseRejectedSteps;

    // Telemetry counters
    private long fallbackSteps;
    private long livePotUpdates;
    private long audioSolverSteps;
    private long adaptiveAcceptedSteps;
    private long adaptiveRejectedSteps;

    private sealed class LiveSampleWaveform : ParameterSet<IWaveformDescription>, IWaveformDescription, IWaveform
    {
        public double Value { get; set; }
        public IWaveform Create(IBindingContext context) => this;
        public void Probe() { }
        public void Accept() { }
        public override IWaveformDescription Clone() => this;
    }

    /// <summary>
    /// Breakpoint-free continuous linear-interpolation waveform for live adaptive LTE transient engines
    /// (<see cref="Trapezoidal"/> and <see cref="Gear"/>). Reads <see cref="IIntegrationMethod.Time"/>
    /// on every candidate step and rollback, interpolating smoothly across a 64-sample ring buffer.
    /// </summary>
    private sealed class LiveAdaptiveWaveform : ParameterSet<IWaveformDescription>, IWaveformDescription
    {
        private const int RingSize = 64;
        private const int RingMask = RingSize - 1;

        private readonly double[] ring = new double[RingSize];
        private readonly double sampleRate;
        private long latestIndex;
        private long oldestIndex;

        public LiveAdaptiveWaveform(double sampleRate)
        {
            this.sampleRate = sampleRate;
        }

        public void Reset()
        {
            Array.Clear(ring);
            latestIndex = 1;
            oldestIndex = 0;
        }

        public void PushSample(long index, double value)
        {
            ring[index & RingMask] = value;
            latestIndex = index;
            long minOldest = index - (RingSize - 2);
            if (minOldest > oldestIndex) oldestIndex = minOldest;
        }

        public double EvaluateAt(double time)
        {
            double pos = time * sampleRate;
            if (pos <= oldestIndex) return ring[oldestIndex & RingMask];
            if (pos >= latestIndex) return ring[latestIndex & RingMask];
            long idx = (long)pos;
            double frac = pos - idx;
            double s0 = ring[idx & RingMask];
            double s1 = ring[(idx + 1) & RingMask];
            return s0 + ((s1 - s0) * frac);
        }

        public IWaveform Create(IBindingContext context)
        {
            context.TryGetState<IIntegrationMethod>(out var method);
            return new Instance(this, method);
        }

        public override IWaveformDescription Clone() => this;

        private sealed class Instance : IWaveform
        {
            private readonly LiveAdaptiveWaveform owner;
            private readonly IIntegrationMethod? method;

            public Instance(LiveAdaptiveWaveform owner, IIntegrationMethod? method)
            {
                this.owner = owner;
                this.method = method;
                Value = owner.EvaluateAt(0.0);
            }

            public double Value { get; private set; }

            public void Probe()
            {
                Value = method != null ? owner.EvaluateAt(method.Time) : owner.EvaluateAt(0.0);
            }

            public void Accept() { }
        }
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
        LiveDspMode dspMode,
        FastKorenMnaTranSolver? fastSolver,
        Circuit? spiceCircuit,
        LiveSampleWaveform? fixedWave,
        LiveAdaptiveWaveform? adaptiveWave,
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
        DspMode = dspMode;
        Voice = initialSettings.Voice;
        this.fastSolver = fastSolver;
        this.spiceCircuit = spiceCircuit;
        this.fixedWave = fixedWave;
        this.adaptiveWave = adaptiveWave;
        SampleRate = deviceSampleRate;
        SolverSampleRate = solverSampleRate;
        solverDt = 1.0 / solverSampleRate;
        this.rateCode = rateCode;

        PlateVolts = plateVolts;
        PlateCurrentMa = plateCurrentMa;
        PlateWatts = plateWatts;
        PlateMaxWatts = plateMaxWatts;
        TubeLabel = tubeLabel;
        VoiceName = voiceName;
        CompileMilliseconds = compileMs;
        initialVariacScale = Math.Clamp(initialSettings.VariacPercent / 100.0, 0.50, 1.15);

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
            StartSpiceSharpTransientIterator();
        }
    }

    public StudioSettings Settings { get; private set; }
    public LiveDspMode DspMode { get; }
    public TubeVoiceKind Voice { get; }
    public int SampleRate { get; }
    public int SolverSampleRate { get; }
    public bool IsSchurAccelerated => fastSolver != null;
    public bool IsAdaptive => DspMode is LiveDspMode.SpiceSharpAdaptiveTrap or LiveDspMode.SpiceSharpAdaptiveGear;
    public bool IsBehavioral => DspMode == LiveDspMode.SpiceSharpBehavioralTrap;
    public double PlateVolts { get; }
    public double PlateCurrentMa { get; }
    public double PlateWatts { get; }
    public double PlateMaxWatts { get; }
    public string TubeLabel { get; }
    public string VoiceName { get; }
    public long CompileMilliseconds { get; }
    public long FallbackSteps => Interlocked.Read(ref fallbackSteps);
    public long LivePotUpdates => Interlocked.Read(ref livePotUpdates);
    public long AudioSolverSteps => Interlocked.Read(ref audioSolverSteps);
    public long AdaptiveAcceptedSteps => Interlocked.Read(ref adaptiveAcceptedSteps);
    public long AdaptiveRejectedSteps => Interlocked.Read(ref adaptiveRejectedSteps);
    public bool NeedsRecovery => needsRecovery;

    public double AverageStepsPerSample
    {
        get
        {
            long samples = AudioSolverSteps;
            return samples > 0 ? (double)AdaptiveAcceptedSteps / samples : 1.0;
        }
    }

    public int WarmupLength => DspMode switch
    {
        LiveDspMode.DkMnaFixedTrap or LiveDspMode.DkMnaFixedGear2 or LiveDspMode.DkMnaFixedEuler => 192,
        LiveDspMode.SpiceSharpBehavioralTrap => 24,
        LiveDspMode.SpiceSharpAdaptiveTrap or LiveDspMode.SpiceSharpAdaptiveGear => 32,
        _ => 48,
    };

    public string ShortTag => GetShortTag(DspMode);

    public string RateTag => rateCode switch
    {
        -4 => $"TRAN {SolverSampleRate / 1000.0:F0}k (¼×)",
        -2 => $"TRAN {SolverSampleRate / 1000.0:F0}k (½×)",
        2 => $"TRAN {SolverSampleRate / 1000.0:F0}k (2×)",
        4 => $"TRAN {SolverSampleRate / 1000.0:F0}k (4×)",
        _ => $"TRAN {SolverSampleRate / 1000.0:F0}k",
    };

    public string ModeSummary
    {
        get
        {
            string khz = $"{SolverSampleRate / 1000.0:F1} kHz";
            return DspMode switch
            {
                LiveDspMode.DkMnaFixedTrap when fastSolver != null => $"DK-MNA FixedTrap {khz}",
                LiveDspMode.DkMnaFixedGear2 when fastSolver != null => $"DK-MNA Gear/BDF2 {khz}",
                LiveDspMode.DkMnaFixedEuler when fastSolver != null => $"DK-MNA FixedEuler {khz}",
                LiveDspMode.SpiceSharpFixedTrap => $"SpiceSharp FixedTrap {khz}",
                LiveDspMode.SpiceSharpFixedEuler => $"SpiceSharp FixedEuler {khz}",
                LiveDspMode.SpiceSharpAdaptiveTrap => $"SpiceSharp AdaptTrap {khz}",
                LiveDspMode.SpiceSharpAdaptiveGear => $"SpiceSharp AdaptGear {khz}",
                LiveDspMode.SpiceSharpBehavioralTrap => $"SpiceSharp B-Src Trap {khz}",
                _ => $"SpiceSharp FixedTrap {khz}",
            };
        }
    }

    public static string GetShortTag(LiveDspMode mode) => mode switch
    {
        LiveDspMode.FastKorenFir => "LUT+FIR",
        LiveDspMode.DkMnaFixedTrap => "DK-Trap",
        LiveDspMode.DkMnaFixedGear2 => "DK-Gear2",
        LiveDspMode.DkMnaFixedEuler => "DK-Euler",
        LiveDspMode.SpiceSharpFixedTrap => "SS-Trap",
        LiveDspMode.SpiceSharpFixedEuler => "SS-Euler",
        LiveDspMode.SpiceSharpAdaptiveTrap => "Adapt-Trap",
        LiveDspMode.SpiceSharpAdaptiveGear => "Adapt-Gear",
        LiveDspMode.SpiceSharpBehavioralTrap => "B-Src",
        _ => ".TRAN",
    };

    public static bool IsDkMnaMode(LiveDspMode mode) => mode is
        LiveDspMode.DkMnaFixedTrap or
        LiveDspMode.DkMnaFixedGear2 or
        LiveDspMode.DkMnaFixedEuler;

    public static RealtimeSpiceTranSession Create(
        StudioSettings settings,
        int deviceSampleRate,
        LiveDspMode dspMode = LiveDspMode.DkMnaFixedTrap,
        LiveTranRateMode rateMode = LiveTranRateMode.Auto)
    {
        if (dspMode == LiveDspMode.FastKorenFir)
        {
            dspMode = LiveDspMode.DkMnaFixedTrap;
        }

        var sw = Stopwatch.StartNew();
        string libPath = TubeAudioEngine.FindStandardAnalogLib();
        string netlist = TubeAudioEngine.BuildLiveTranNetlist(settings, libPath, out double tubeDivisor);

        bool useCustomComponents = dspMode != LiveDspMode.SpiceSharpBehavioralTrap;
        var compileOptions = new SpiceCompileOptions
        {
            Dialect = SpiceDialect.LTspice,
        };
        if (useCustomComponents)
        {
            compileOptions.ConfigureReader = r => r.UseCustomComponents();
        }

        var compiled = SpiceCompiler.CompileText(netlist, compileOptions);
        if (!compiled.Success || compiled.Model == null)
        {
            throw new InvalidOperationException(
                "Live SPICE .TRAN compile failed: " + string.Join("; ", compiled.Diagnostics));
        }

        int rateCode = ResolveRateCode(settings.Voice, dspMode, rateMode);
        int solverRate = rateCode switch
        {
            -4 => Math.Max(8000, deviceSampleRate / 4),
            -2 => Math.Max(8000, deviceSampleRate / 2),
            2 => deviceSampleRate * 2,
            4 => deviceSampleRate * 4,
            _ => deviceSampleRate,
        };
        double solverDt = 1.0 / solverRate;
        var (tubeLabel, maxW) = TubeAudioEngine.GetTubeRating(settings.Voice);

        if (IsDkMnaMode(dspMode))
        {
            var dkMethod = dspMode switch
            {
                LiveDspMode.DkMnaFixedGear2 => DkMnaIntegrationMethod.FixedGear2,
                LiveDspMode.DkMnaFixedEuler => DkMnaIntegrationMethod.FixedEuler,
                _ => DkMnaIntegrationMethod.FixedTrapezoidal,
            };

            if (FastKorenMnaTranSolver.TryCreate(compiled.Model, solverDt, dkMethod, out var fast, out double fastVp, out double fastIp) &&
                fast != null)
            {
                sw.Stop();
                return new RealtimeSpiceTranSession(
                    settings,
                    dspMode,
                    fast,
                    null,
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
        }

        // Pure SpiceSharp.Simulations.Transient engine (NO DK-MNA!)
        foreach (var sim in compiled.Model.Simulations)
        {
            sim.Execute(compiled.Model.Circuit);
        }

        double opVp = TubeAudioEngine.ReadMeas(compiled.Model, "op_vp", 200.0);
        double opIp = Math.Abs(TubeAudioEngine.ReadMeas(compiled.Model, "op_ip", 0.001));
        var circuit = compiled.Model.Circuit;
        var vin = (VoltageSource)circuit["VIN"];

        bool isAdaptive = dspMode is LiveDspMode.SpiceSharpAdaptiveTrap or LiveDspMode.SpiceSharpAdaptiveGear;
        LiveSampleWaveform? fWave = null;
        LiveAdaptiveWaveform? aWave = null;
        if (isAdaptive)
        {
            aWave = new LiveAdaptiveWaveform(solverRate);
            vin.Parameters.Waveform = aWave;
        }
        else
        {
            fWave = new LiveSampleWaveform();
            vin.Parameters.Waveform = fWave;
        }

        sw.Stop();
        return new RealtimeSpiceTranSession(
            settings,
            dspMode,
            null,
            circuit,
            fWave,
            aWave,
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

    public static int ResolveRateCode(TubeVoiceKind voice, LiveDspMode mode, LiveTranRateMode rateMode)
    {
        if (rateMode != LiveTranRateMode.Auto)
        {
            return rateMode switch
            {
                LiveTranRateMode.QuarterRate => -4,
                LiveTranRateMode.HalfRate => -2,
                LiveTranRateMode.Native1x => 1,
                LiveTranRateMode.Oversampled2x => 2,
                LiveTranRateMode.Oversampled4x => 4,
                _ => 1,
            };
        }

        // Schur-complement DK-MNA easily runs ALL 11 circuits at 2x Hi-Res (96 kHz) in Auto!
        if (IsDkMnaMode(mode))
        {
            return 2;
        }

        int complexity = GetCircuitComplexity(voice); // 1 = single-tube, 2 = 2-tube, 3 = 3-tube, 5 = 5-tube

        if (mode == LiveDspMode.SpiceSharpBehavioralTrap)
        {
            return complexity switch
            {
                <= 1 => 1,  // 1-tube B-source runs comfortably at 1x (48 kHz, ~23% CPU)
                <= 3 => -2, // 2-3 tube B-source runs cleanly at 1/2x (24 kHz, ~30-37% CPU)
                _ => -4,    // 5-tube Blackface B-source runs live at 1/4x (12 kHz, ~43% CPU)
            };
        }

        // Pure SpiceSharp (NO DK-MNA) with native C# Koren tubes (FixedTrap, FixedEuler, Adaptive Trap, Adaptive Gear):
        // 1-3 tube amps (10 of 11 circuits!) run smoothly at full 1x Native (48 kHz, ~11-38% CPU);
        // 5-tube Blackface runs cleanly at 1/2x (24 kHz, ~26-38% CPU)!
        return complexity <= 3 ? 1 : -2;
    }

    private static int GetCircuitComplexity(TubeVoiceKind voice) => voice switch
    {
        TubeVoiceKind.Ecc83CleanPreamp or TubeVoiceKind.Triode300BSet => 1,
        TubeVoiceKind.TweedChamp6V6 or TubeVoiceKind.Ecc82StudioConsole
            or TubeVoiceKind.Ecc88SrppHeadphone or TubeVoiceKind.PentodeEl34PushPull
            or TubeVoiceKind.Ecc83RiaaPhono or TubeVoiceKind.StarvedPlateTubeFuzz
            or TubeVoiceKind.PultecTubeProgramEq or TubeVoiceKind.Octal6Sn7MicPreamp
            or TubeVoiceKind.TriodeEl84SingleEndedHifi => 2,
        TubeVoiceKind.Ecc83GuitarCrunch or TubeVoiceKind.VoxAc30El84Chime
            or TubeVoiceKind.Kt88UltralinearHifi or TubeVoiceKind.DumbleOverdriveSpecial => 3,
        TubeVoiceKind.BritishJtm45El34 or TubeVoiceKind.AmpegSvtBassTube => 4,
        TubeVoiceKind.Blackface6L6Clean or TubeVoiceKind.TweedBassman5F6A
            or TubeVoiceKind.HighGainSloMetal => 5,
        _ => 2,
    };

    private TimeParameters BuildTimeParameters() => DspMode switch
    {
        LiveDspMode.SpiceSharpFixedEuler or LiveDspMode.DkMnaFixedEuler => new FixedEuler
        {
            Step = solverDt,
            StopTime = 1e9,
            TransientMaxIterations = 24,
        },
        LiveDspMode.SpiceSharpAdaptiveTrap => new Trapezoidal
        {
            InitialStep = solverDt,
            MaxStep = solverDt,
            StopTime = 1e9,
            TransientMaxIterations = 24,
        },
        LiveDspMode.SpiceSharpAdaptiveGear => new Gear
        {
            InitialStep = solverDt,
            MaxStep = solverDt,
            StopTime = 1e9,
            TransientMaxIterations = 24,
        },
        _ => new FixedTrapezoidal
        {
            Step = solverDt,
            StopTime = 1e9,
            TransientMaxIterations = 24,
        },
    };

    private void StartSpiceSharpTransientIterator()
    {
        if (spiceCircuit == null) return;
        enumerator?.Dispose();
        resistors.Clear();
        vcvs.Clear();

        tran = new Transient("live_spice_tran", BuildTimeParameters());
        vAcOut = new RealVoltageExport(tran, "ac_out");
        enumerator = tran.Run(spiceCircuit, Simulation.Exports).GetEnumerator();

        if (adaptiveWave != null)
        {
            adaptiveWave.Reset();
            adaptiveWriteIndex = 1;
            enumerator.MoveNext(); // DC .OP at t = 0
            BindSpiceSharpHandles();

            prevExportTime = tran.Time;
            prevExportOut = double.IsFinite(vAcOut.Value) ? vAcOut.Value : 0.0;
            currExportTime = prevExportTime;
            currExportOut = prevExportOut;

            for (int i = 0; i < 32; i++)
            {
                if (TryStepAdaptiveCore(0.0, out double v) && double.IsFinite(v))
                {
                    lastRawVolts = v;
                }
            }

            baseRejectedSteps = tran.Statistics.Rejected;
            Interlocked.Exchange(ref audioSolverSteps, 0);
            Interlocked.Exchange(ref adaptiveAcceptedSteps, 0);
            Interlocked.Exchange(ref adaptiveRejectedSteps, 0);
        }
        else if (fixedWave != null)
        {
            fixedWave.Value = 0.0;
            enumerator.MoveNext(); // DC .OP at t = 0
            BindSpiceSharpHandles();

            int warmSteps = DspMode == LiveDspMode.SpiceSharpBehavioralTrap ? 16 : 48;
            for (int i = 0; i < warmSteps; i++)
            {
                enumerator.MoveNext();
                double v = vAcOut.Value;
                if (double.IsFinite(v)) lastRawVolts = v;
            }
        }

        float initOut = (float)(lastRawVolts * outNorm);
        h0 = h1 = h2 = h3 = initOut;
        dcX1 = initOut;
        dcY1 = 0f;
    }

    private void BindSpiceSharpHandles()
    {
        if (spiceCircuit == null || tran == null) return;
        foreach (var entity in spiceCircuit)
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
        if (rampStepsRemaining > 0)
        {
            if (--rampSampleCountdown <= 0)
            {
                AdvanceParameterRamp();
            }
        }

        float rawOut;
        if (rateCode == 1)
        {
            rawOut = StepSpice(x);
            prevIn = x;
        }
        else if (rateCode == 2)
        {
            // Half-band 2x upsample: even sample = delayed x, odd sample = symmetric 4-tap half-band interp!
            HalfBandUpsample2x(x, up1Hist, ref up1Pos, out float x0, out float x1);
            float y0 = StepSpice(x0);
            float y1 = StepSpice(x1);
            rawOut = HalfBandDecimate2x(y0, y1, dn1Hist, ref dn1Pos);
            prevIn = x;
        }
        else if (rateCode == 4)
        {
            // Cascaded 2x -> 2x half-band 4x oversampling & decimation (flat to 20 kHz, strong alias rejection!)
            HalfBandUpsample2x(x, up1Hist, ref up1Pos, out float m0, out float m1);
            HalfBandUpsample2x(m0, up2Hist, ref up2Pos, out float q0, out float q1);
            float s0 = StepSpice(q0);
            float s1 = StepSpice(q1);
            float d0 = HalfBandDecimate2x(s0, s1, dn2Hist, ref dn2Pos);

            HalfBandUpsample2x(m1, up2Hist, ref up2Pos, out float q2, out float q3);
            float s2 = StepSpice(q2);
            float s3 = StepSpice(q3);
            float d1 = HalfBandDecimate2x(s2, s3, dn2Hist, ref dn2Pos);

            rawOut = HalfBandDecimate2x(d0, d1, dn1Hist, ref dn1Pos);
            prevIn = x;
        }
        else if (rateCode == -2)
        {
            halfToggle = !halfToggle;
            if (halfToggle)
            {
                float xFiltered = HalfBandDecimate2x(prevIn, x, halfInHist, ref halfInPos);
                prevIn = x;
                h0 = h1;
                h1 = h2;
                h2 = h3;
                h3 = StepSpice(xFiltered);
                rawOut = (0.5625f * (h1 + h2)) - (0.0625f * (h0 + h3));
            }
            else
            {
                prevIn = x;
                rawOut = h2;
            }
        }
        else
        {
            // Quarter-rate (-4): 4-sample anti-alias box average into solver + C^1 Catmull-Rom 4x upsample
            quarterAccum += x;
            int phase = quarterPhase;
            quarterPhase = (phase + 1) & 3;
            prevIn = x;

            if (phase == 0)
            {
                rawOut = CatmullRom(h0, h1, h2, h3, 0.25f);
            }
            else if (phase == 1)
            {
                rawOut = CatmullRom(h0, h1, h2, h3, 0.50f);
            }
            else if (phase == 2)
            {
                rawOut = CatmullRom(h0, h1, h2, h3, 0.75f);
            }
            else
            {
                float xAvg = 0.25f * quarterAccum;
                quarterAccum = 0f;
                h0 = h1;
                h1 = h2;
                h2 = h3;
                h3 = StepSpice(xAvg);
                rawOut = h1;
            }
        }

        float dcOut = rawOut - dcX1 + (dcR * dcY1);
        dcX1 = rawOut;
        dcY1 = dcOut;
        return dcOut;
    }

    private static void HalfBandUpsample2x(float x, float[] hist, ref int pos, out float y0, out float y1)
    {
        hist[pos] = x;
        int p0 = pos;
        int p1 = (pos - 1) & 7;
        int p2 = (pos - 2) & 7;
        int p3 = (pos - 3) & 7;
        pos = (pos + 1) & 7;

        // Exact half-band polyphase: phase 0 is delayed sample x[n-1]; phase 1 is symmetric 4-tap interpolator
        y0 = hist[p1];
        y1 = (HbC1 * 2f * (hist[p1] + hist[p2])) + (HbC3 * 2f * (hist[p0] + hist[p3]));
    }

    private static float HalfBandDecimate2x(float s0, float s1, float[] hist, ref int pos)
    {
        hist[pos] = s0;
        pos = (pos + 1) & 7;
        hist[pos] = s1;
        int p0 = pos;
        int p1 = (pos - 1) & 7;
        int p2 = (pos - 2) & 7;
        int p3 = (pos - 3) & 7;
        int p4 = (pos - 4) & 7;
        int p5 = (pos - 5) & 7;
        int p6 = (pos - 6) & 7;
        pos = (pos + 1) & 7;
        return (HbC0 * hist[p3]) + (HbC1 * (hist[p2] + hist[p4])) + (HbC3 * (hist[p0] + hist[p6]));
    }

    private static float CatmullRom(float p0, float p1, float p2, float p3, float t)
    {
        float t2 = t * t;
        float t3 = t2 * t;
        return 0.5f * (
            (2f * p1) +
            ((-p0 + p2) * t) +
            (((2f * p0) - (5f * p1) + (4f * p2) - p3) * t2) +
            ((-p0 + (3f * p1) - (3f * p2) + p3) * t3));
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

        if (adaptiveWave != null)
        {
            bool ok = false;
            try
            {
                if (TryStepAdaptiveCore(vIn, out double v) && double.IsFinite(v))
                {
                    lastRawVolts = v;
                    consecutiveFaults = 0;
                    ok = true;
                }
            }
            catch (SpiceSharpException)
            {
                ok = false;
            }

            if (!ok)
            {
                Interlocked.Increment(ref fallbackSteps);
                lastRawVolts *= 0.985; // Smoothly decay instead of stalling audio thread with sync .OP restart
                if (++consecutiveFaults >= 64)
                {
                    needsRecovery = true;
                }
            }

            return (float)(lastRawVolts * outNorm);
        }

        fixedWave!.Value = vIn;
        bool fixedOk = false;
        try
        {
            if (enumerator != null && enumerator.MoveNext())
            {
                double v = vAcOut!.Value;
                if (double.IsFinite(v))
                {
                    lastRawVolts = v;
                    consecutiveFaults = 0;
                    fixedOk = true;
                }
            }
        }
        catch (SpiceSharpException)
        {
            fixedOk = false;
        }

        if (!fixedOk)
        {
            Interlocked.Increment(ref fallbackSteps);
            lastRawVolts *= 0.985;
            if (++consecutiveFaults >= 64)
            {
                needsRecovery = true;
            }
        }

        return (float)(lastRawVolts * outNorm);
    }

    private bool TryStepAdaptiveCore(double vIn, out double vOut)
    {
        vOut = lastRawVolts;
        if (enumerator == null || tran == null || vAcOut == null || adaptiveWave == null)
        {
            return false;
        }

        adaptiveWriteIndex++;
        adaptiveWave.PushSample(adaptiveWriteIndex, vIn);

        // 1-sample lookahead: targetTime is always strictly inside [oldest, latest] when MaxStep = solverDt!
        double targetTime = (adaptiveWriteIndex - 1) * solverDt;
        int subSteps = 0;

        while (currExportTime < targetTime && subSteps < AdaptiveMaxSubSteps)
        {
            if (!enumerator.MoveNext())
            {
                return false;
            }

            prevExportTime = currExportTime;
            prevExportOut = currExportOut;
            currExportTime = tran.Time;
            currExportOut = vAcOut.Value;
            subSteps++;
        }

        Interlocked.Increment(ref audioSolverSteps);
        if (subSteps > 0) Interlocked.Add(ref adaptiveAcceptedSteps, subSteps);
        Interlocked.Exchange(ref adaptiveRejectedSteps, Math.Max(0, tran.Statistics.Rejected - baseRejectedSteps));

        if (currExportTime >= targetTime)
        {
            double span = currExportTime - prevExportTime;
            if (span > 1e-15)
            {
                double frac = Math.Clamp((targetTime - prevExportTime) / span, 0.0, 1.0);
                vOut = prevExportOut + (frac * (currExportOut - prevExportOut));
            }
            else
            {
                vOut = currExportOut;
            }

            return true;
        }

        // If adaptive LTE took many substeps on a violent transient and lagged > 32 samples behind, recover cleanly
        if (targetTime - currExportTime > 32.0 * solverDt)
        {
            return false;
        }

        vOut = currExportOut;
        return true;
    }

    /// <summary>
    /// Returns true if the given settings can be applied directly inside the active MNA matrix
    /// (same topology &amp; speaker cab network; DK-MNA also hot-sweeps Variac B+ rails continuously!).
    /// </summary>
    public bool CanHotMutate(StudioSettings s) =>
        s.Voice == Voice &&
        s.EffectiveCabVoicing == Settings.EffectiveCabVoicing &&
        (IsSchurAccelerated || Math.Abs(s.VariacPercent - Settings.VariacPercent) <= 0.25);

    /// <summary>
    /// Mutates potentiometers, driver gains, Presence shelf, Bright Cap, CK switches, and (in DK-MNA)
    /// Variac B+ rails smoothly across short ramp sub-steps inside the active MNA matrix without recompiling.
    /// </summary>
    public bool TryApplyLiveSettings(StudioSettings s)
    {
        if (!CanHotMutate(s)) return false;
        Settings = s;

        double driveV = Math.Max(0.002, s.DriveMv / 1000.0);
        double vScale = Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        driveScaleTarget = driveV / 0.72;

        bool dirty = false;
        if (fastSolver != null)
        {
            double nextRailScale = vScale / Math.Max(0.1, initialVariacScale);
            if (Math.Abs(nextRailScale - targetRailScale) > 1e-6)
            {
                targetRailScale = nextRailScale;
                dirty = true;
            }
        }

        dirty |= QueueRes("RSW_CK", s.CathodeBypassEnabled ? SwitchOnOhms : SwitchOffOhms);
        dirty |= QueueRes("RSW_BRT", s.BrightCapEnabled ? SwitchOnOhms : SwitchOffOhms);

        TubeAudioEngine.ComputePresenceResistors(s.PresencePercent, out double rPresHi, out double rPresLo);
        dirty |= QueueRes("RPRES_HI", rPresHi);
        dirty |= QueueRes("RPRES_LO", rPresLo);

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
                tubeDivisor = 15.0 * vScale;
                break;
            }

            case TubeVoiceKind.HighGainSloMetal:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.94);
                dirty |= SetRes("RGAIN1", Math.Max(10e3, (1.0 - gainA) * 500e3));
                dirty |= SetRes("RGAIN2", Math.Max(10e3, gainA * 500e3));
                double trebA = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                dirty |= SetRes("RTREB1", Math.Max(5e3, (1.0 - trebA) * 250e3));
                dirty |= SetRes("RTREB2", Math.Max(5e3, trebA * 250e3));
                dirty |= SetRes("RBASS", Math.Max(5e3, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 1000e3));
                dirty |= SetRes("RMID", Math.Max(500.0, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 25e3));
                tubeDivisor = 20.0 * vScale;
                break;
            }

            case TubeVoiceKind.TweedBassman5F6A:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.95);
                dirty |= SetRes("RVOL1", Math.Max(10e3, (1.0 - gainA) * 1000e3));
                dirty |= SetRes("RVOL2", Math.Max(10e3, gainA * 1000e3));
                double trebA = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                dirty |= SetRes("RTREB1", Math.Max(5e3, (1.0 - trebA) * 250e3));
                dirty |= SetRes("RTREB2", Math.Max(5e3, trebA * 250e3));
                dirty |= SetRes("RBASS", Math.Max(5e3, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 1000e3));
                dirty |= SetRes("RMID", Math.Max(500.0, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 25e3));
                tubeDivisor = 70.0 * vScale;
                break;
            }

            case TubeVoiceKind.BritishJtm45El34:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.94);
                dirty |= SetRes("RGAIN1", Math.Max(10e3, (1.0 - gainA) * 500e3));
                dirty |= SetRes("RGAIN2", Math.Max(10e3, gainA * 500e3));
                double trebA = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                dirty |= SetRes("RTREB1", Math.Max(5e3, (1.0 - trebA) * 250e3));
                dirty |= SetRes("RTREB2", Math.Max(5e3, trebA * 250e3));
                dirty |= SetRes("RBASS", Math.Max(5e3, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 1000e3));
                dirty |= SetRes("RMID", Math.Max(500.0, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 25e3));
                tubeDivisor = 78.0 * vScale;
                break;
            }

            case TubeVoiceKind.DumbleOverdriveSpecial:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.94);
                dirty |= SetRes("RGAIN1", Math.Max(10e3, (1.0 - gainA) * 500e3));
                dirty |= SetRes("RGAIN2", Math.Max(10e3, gainA * 500e3));
                double trebA = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                dirty |= SetRes("RTREB1", Math.Max(5e3, (1.0 - trebA) * 250e3));
                dirty |= SetRes("RTREB2", Math.Max(5e3, trebA * 250e3));
                dirty |= SetRes("RBASS", Math.Max(5e3, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 500e3));
                dirty |= SetRes("RMID", Math.Max(1e3, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 100e3));
                tubeDivisor = 62.0 * vScale;
                break;
            }

            case TubeVoiceKind.StarvedPlateTubeFuzz:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.95);
                dirty |= SetRes("RGAIN1", Math.Max(5e3, (1.0 - gainA) * 500e3));
                dirty |= SetRes("RGAIN2", Math.Max(10e3, gainA * 500e3));
                double trebA = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                dirty |= SetRes("RTREB1", Math.Max(2e3, (1.0 - trebA) * 100e3));
                dirty |= SetRes("RTREB2", Math.Max(2e3, trebA * 100e3));
                dirty |= SetRes("RBASS", Math.Max(5e3, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 100e3));
                dirty |= SetRes("RMID", Math.Max(2e3, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 100e3));
                tubeDivisor = Math.Max(1.5, 4.2 * vScale);
                break;
            }

            case TubeVoiceKind.AmpegSvtBassTube:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.95);
                dirty |= SetRes("RGAIN1", Math.Max(5e3, (1.0 - gainA) * 250e3));
                dirty |= SetRes("RGAIN2", Math.Max(5e3, gainA * 250e3));
                double bassA = Math.Clamp(s.BassPercent / 100.0, 0.05, 0.95);
                dirty |= SetRes("RBTOP", Math.Max(2e3, (1.0 - bassA) * 100e3));
                dirty |= SetRes("RBBOT", Math.Max(2e3, bassA * 100e3));
                double trebA = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                dirty |= SetRes("RTTOP", Math.Max(2e3, (1.0 - trebA) * 100e3));
                dirty |= SetRes("RTBOT", Math.Max(2e3, trebA * 100e3));
                dirty |= SetRes("RMID", Math.Max(4e3, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 150e3));
                tubeDivisor = 85.0 * vScale;
                break;
            }

            case TubeVoiceKind.PultecTubeProgramEq:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.10, 0.95);
                dirty |= SetRes("RGAIN1", Math.Max(1e3, (1.0 - gainA) * 50e3));
                dirty |= SetRes("RGAIN2", Math.Max(4e3, gainA * 50e3));
                double bassA = Math.Clamp(s.BassPercent / 100.0, 0.05, 0.95);
                dirty |= SetRes("RBTOP", Math.Max(2e3, (1.0 - bassA) * 100e3));
                dirty |= SetRes("RBBOT", Math.Max(2e3, bassA * 100e3));
                double trebA = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                dirty |= SetRes("RTTOP", Math.Max(2e3, (1.0 - trebA) * 100e3));
                dirty |= SetRes("RTBOT", Math.Max(2e3, trebA * 100e3));
                dirty |= SetRes("RMID", Math.Max(12e3, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 250e3));
                tubeDivisor = Math.Max(0.45, driveV * gainA * (s.CathodeBypassEnabled ? 6.5 : 4.2));
                break;
            }

            case TubeVoiceKind.Octal6Sn7MicPreamp:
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
                tubeDivisor = Math.Max(1.8, driveV * gainA * (s.CathodeBypassEnabled ? 34.0 : 22.0));
                break;
            }

            case TubeVoiceKind.TriodeEl84SingleEndedHifi:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.10, 0.95);
                dirty |= SetRes("RGAIN1", Math.Max(2e3, (1.0 - gainA) * 100e3));
                dirty |= SetRes("RGAIN2", Math.Max(5e3, gainA * 100e3));
                tubeDivisor = 42.0 * vScale;
                break;
            }

            case TubeVoiceKind.TweedChamp6V6:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.95);
                dirty |= SetRes("RVOL1", Math.Max(10e3, (1.0 - gainA) * 1000e3));
                dirty |= SetRes("RVOL2", Math.Max(10e3, gainA * 1000e3));
                tubeDivisor = 58.0 * vScale;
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
                tubeDivisor = 52.0 * vScale;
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
                tubeDivisor = 68.0 * vScale;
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
                tubeDivisor = Math.Max(1.4, driveV * gainA * (s.CathodeBypassEnabled ? 30.0 : 19.0));
                break;
            }

            case TubeVoiceKind.Ecc88SrppHeadphone:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.10, 1.0);
                dirty |= SetRes("RGAIN1", Math.Max(1e3, (1.0 - gainA) * 50e3));
                dirty |= SetRes("RGAIN2", Math.Max(5e3, gainA * 50e3));
                tubeDivisor = Math.Max(0.55, driveV * gainA * (s.CathodeBypassEnabled ? 6.0 : 4.2));
                break;
            }

            case TubeVoiceKind.Kt88UltralinearHifi:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.15, 1.0);
                dirty |= SetVcvs("EDRV_A", 10.0 * gainA);
                dirty |= SetVcvs("EDRV_B", -10.0 * gainA);
                tubeDivisor = 88.0 * vScale;
                break;
            }

            case TubeVoiceKind.Ecc83CleanPreamp:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.10, 1.0);
                dirty |= SetRes("RGAIN1", Math.Max(1e3, (1.0 - gainA) * 100e3));
                dirty |= SetRes("RGAIN2", Math.Max(5e3, gainA * 100e3));
                tubeDivisor = Math.Max(1.0, driveV * gainA * (s.CathodeBypassEnabled ? 32.0 : 18.0));
                break;
            }

            case TubeVoiceKind.Triode300BSet:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.15, 1.0);
                dirty |= SetVcvs("EDRV", 180.0 * gainA);
                tubeDivisor = 60.0 * vScale;
                break;
            }

            case TubeVoiceKind.PentodeEl34PushPull:
            {
                double gainA = Math.Clamp(s.GainPercent / 100.0, 0.15, 1.0);
                dirty |= SetVcvs("EDRV_A", 65.0 * gainA);
                dirty |= SetVcvs("EDRV_B", -65.0 * gainA);
                tubeDivisor = 75.0 * vScale;
                break;
            }

            case TubeVoiceKind.Ecc83RiaaPhono:
                tubeDivisor = Math.Max(0.45, driveV * (s.CathodeBypassEnabled ? 130.0 : 70.0));
                break;

            default:
                tubeDivisor = 10.0;
                break;
        }

        if (dirty)
        {
            if (fastSolver != null)
            {
                // Ramp across 6 smooth mini-steps (~4 ms total) to eliminate zipper noise / switch clicks!
                rampStepsRemaining = 6;
                rampSampleCountdown = 1;
                AdvanceParameterRamp();
            }
            else
            {
                ApplyAllTargetsImmediate();
            }
        }

        outNormTarget = 1.0 / Math.Max(0.1, tubeDivisor);
        Interlocked.Increment(ref livePotUpdates);
        return true;
    }

    private void AdvanceParameterRamp()
    {
        if (fastSolver == null || rampStepsRemaining <= 0) return;
        double alpha = 1.0 / rampStepsRemaining;
        bool changed = false;

        for (int i = 0; i < rampResList.Count; i++)
        {
            var entry = rampResList[i];
            double cur = entry.Cur;
            double tgt = entry.Target;
            if (Math.Abs(tgt - cur) <= 1e-6) continue;
            // Geometric interpolation for wide-range resistances (e.g., 0.05 Ohm <-> 10 MOhm switches)
            double next = rampStepsRemaining == 1
                ? tgt
                : Math.Exp(Math.Log(Math.Max(1e-3, cur)) + (alpha * (Math.Log(Math.Max(1e-3, tgt)) - Math.Log(Math.Max(1e-3, cur)))));
            entry.Cur = next;
            changed |= fastSolver.SetResistor(entry.Name, next);
        }

        for (int i = 0; i < rampVcvsList.Count; i++)
        {
            var entry = rampVcvsList[i];
            double cur = entry.Cur;
            double tgt = entry.Target;
            if (Math.Abs(tgt - cur) <= 1e-9) continue;
            double next = rampStepsRemaining == 1 ? tgt : cur + ((tgt - cur) * alpha);
            entry.Cur = next;
            changed |= fastSolver.SetVcvs(entry.Name, next);
        }

        if (Math.Abs(targetRailScale - curRailScale) > 1e-7)
        {
            curRailScale = rampStepsRemaining == 1
                ? targetRailScale
                : curRailScale + ((targetRailScale - curRailScale) * alpha);
            changed |= fastSolver.SetGlobalRailScale(curRailScale);
        }

        if (changed)
        {
            fastSolver.RebuildProjections();
        }

        rampStepsRemaining--;
        rampSampleCountdown = Math.Max(12, SampleRate / 1500); // ~0.67 ms per ramp step -> ~4 ms total
    }

    private void ApplyAllTargetsImmediate()
    {
        for (int i = 0; i < rampResList.Count; i++)
        {
            var entry = rampResList[i];
            entry.Cur = entry.Target;
            if (resistors.TryGetValue(entry.Name, out var h)) h.SetResistance(entry.Target);
        }

        for (int i = 0; i < rampVcvsList.Count; i++)
        {
            var entry = rampVcvsList[i];
            entry.Cur = entry.Target;
            if (vcvs.TryGetValue(entry.Name, out var h)) h.SetGain(entry.Target);
        }
    }

    private bool QueueRes(string name, double ohms)
    {
        if (rampResByName.TryGetValue(name, out var entry))
        {
            if (Math.Abs(entry.Target - ohms) <= 1e-6) return false;
            entry.Target = ohms;
            return true;
        }

        double seed = ohms;
        if (fastSolver != null && fastSolver.TryGetResistor(name, out double fOhms))
        {
            seed = fOhms;
        }
        else if (resistors.TryGetValue(name, out var h) && double.IsFinite(h.EntityParams.Resistance))
        {
            seed = h.EntityParams.Resistance;
        }

        var created = new RampEntry(name, seed, ohms);
        rampResByName[name] = created;
        rampResList.Add(created);
        return Math.Abs(seed - ohms) > 1e-6 || fastSolver == null;
    }

    private bool SetRes(string name, double ohms) => QueueRes(name, ohms);

    private bool SetVcvs(string name, double gain)
    {
        if (rampVcvsByName.TryGetValue(name, out var entry))
        {
            if (Math.Abs(entry.Target - gain) <= 1e-9) return false;
            entry.Target = gain;
            return true;
        }

        double seed = gain;
        if (fastSolver != null && fastSolver.TryGetVcvs(name, out double fGain))
        {
            seed = fGain;
        }
        else if (vcvs.TryGetValue(name, out var h))
        {
            seed = h.EntityParams.Coefficient;
        }

        var created = new RampEntry(name, seed, gain);
        rampVcvsByName[name] = created;
        rampVcvsList.Add(created);
        return Math.Abs(seed - gain) > 1e-9 || fastSolver == null;
    }

    public void Dispose()
    {
        enumerator?.Dispose();
        enumerator = null;
    }
}
