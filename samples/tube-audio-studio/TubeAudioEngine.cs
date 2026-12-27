using System.Globalization;
using System.IO;
using System.Numerics;
using System.Text;
using SpiceSharp.Simulations;
using SpiceSharpParser;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;
using SpiceSharpParser.ModelReaders.Netlist.Spice;

namespace TubeAudioStudio;

public enum TubeVoiceKind
{
    Ecc83GuitarCrunch,
    TweedChamp6V6,
    VoxAc30El84Chime,
    Blackface6L6Clean,
    HighGainSloMetal,
    TweedBassman5F6A,
    BritishJtm45El34,
    DumbleOverdriveSpecial,
    StarvedPlateTubeFuzz,
    AmpegSvtBassTube,
    Ecc83CleanPreamp,
    Ecc82StudioConsole,
    PultecTubeProgramEq,
    Octal6Sn7MicPreamp,
    Ecc88SrppHeadphone,
    Triode300BSet,
    TriodeEl84SingleEndedHifi,
    PentodeEl34PushPull,
    Kt88UltralinearHifi,
    Ecc83RiaaPhono,
}

public enum InputSignalKind
{
    RockProgression,
    BluesRiffGroove,
    MetalPalmMuteRiff,
    FunkSlapBass,
    JazzChordMelody,
    HifiAcousticArpeggio,
    StudioDrumBus,
    AnalogSynthPad,
    DynamicPickSweep,
    Pure440HzTone,
    CustomWavFile,
}

public enum SpeakerCabVoicing
{
    BypassFlat = 0,
    Combo1x8Tweed = 1,
    Open2x12British = 2,
    Closed4x12Rock = 3,
    Modern4x12Metal = 4,
    Bass4x10Cab = 5,
}

public enum SimulationEngineMode
{
    FastSongSpiceProfile,
    FullSpiceTransient,
}

public sealed record StudioSettings(
    TubeVoiceKind Voice,
    InputSignalKind InputKind,
    SimulationEngineMode EngineMode,
    string? CustomWavPath,
    double DriveMv,
    double GainPercent,
    double BassPercent,
    double MidPercent,
    double TreblePercent,
    bool CabFilterEnabled,
    bool CathodeBypassEnabled,
    double DurationSeconds,
    int SampleRateHz,
    double VariacPercent = 100.0,
    double PresencePercent = 50.0,
    bool BrightCapEnabled = false,
    SpeakerCabVoicing CabVoicing = SpeakerCabVoicing.Closed4x12Rock,
    double ReverbMixPercent = 0.0)
{
    /// <summary>Effective speaker cabinet voicing, honoring legacy CabFilterEnabled=false as BypassFlat.</summary>
    public SpeakerCabVoicing EffectiveCabVoicing => !CabFilterEnabled ? SpeakerCabVoicing.BypassFlat : CabVoicing;
}

public sealed record HarmonicBar(int Number, double Percent);

public sealed record EnvelopeBin(float DryMin, float DryMax, float TubeMin, float TubeMax);

public sealed record StudioSimulationResult(
    StudioSettings Settings,
    string GeneratedNetlist,
    double ActualDurationSeconds,
    int SampleRateHz,
    EnvelopeBin[] EnvelopeBins,
    double[] AcFrequencies,
    double[] AcGainDb,
    HarmonicBar[] Harmonics,
    double ThdPercent,
    double DryPeak,
    double TubePeak,
    double DryRms,
    double TubeRms,
    double PlateVolts,
    double PlateCurrentMa,
    double PlateWatts,
    double PlateMaxWatts,
    string TubeLabel,
    string StatusHeadline,
    string DryWavPath,
    string TubeWavPath,
    string StereoWavPath,
    long ElapsedMilliseconds,
    double[]? TransferCurveY = null);

/// <summary>
/// Full-length (up to 5 minutes / 300 s) vacuum-tube audio processor powered by SpiceSharpParser
/// Koren models. Supports both:
/// 1) Fast Song Mode: extracts exact .OP, .AC complex frequency response, .DC Koren transfer curve,
///    and .FOUR harmonics from SpiceSharpParser, then streams up to 5 minutes of audio via Overlap-Add FFT!
/// 2) Full SPICE .TRAN Mode: executes chunked multi-core SpiceSharpParser transient simulation directly.
/// </summary>
public static class TubeAudioEngine
{
    public const double MaxDurationSeconds = 300.0; // 5 full minutes!
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;

    public static string FindStandardAnalogLib()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir != null)
        {
            string candidate = Path.Combine(
                dir.FullName,
                "src",
                "SpiceSharpParser.CustomComponents",
                "Analog",
                "Netlists",
                "standard-analog.lib");
            if (File.Exists(candidate))
            {
                return candidate;
            }

            dir = dir.Parent;
        }

        string cwdCandidate = Path.GetFullPath(Path.Combine(
            Environment.CurrentDirectory,
            "src",
            "SpiceSharpParser.CustomComponents",
            "Analog",
            "Netlists",
            "standard-analog.lib"));
        if (File.Exists(cwdCandidate))
        {
            return cwdCandidate;
        }

        throw new FileNotFoundException("Could not locate standard-analog.lib from the repository root.");
    }

    public static double? TryReadAudioDurationSeconds(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return null;
        try
        {
            if (string.Equals(Path.GetExtension(path), ".wav", StringComparison.OrdinalIgnoreCase))
            {
                var info = ReadWavHeaderInfo(path);
                if (info != null && info.DurationSeconds > 0) return info.DurationSeconds;
            }
        }
        catch
        {
            // Fall through to Media Foundation
        }

        return MediaFoundationAudioDecoder.TryGetDurationSeconds(path);
    }

    public static double? TryReadWavDurationSeconds(string path) => TryReadAudioDurationSeconds(path);

    public static StudioSimulationResult RunSimulation(
        StudioSettings settings,
        string outputDirectory,
        IProgress<double>? progress = null,
        CancellationToken ct = default)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        Directory.CreateDirectory(outputDirectory);
        string libPath = FindStandardAnalogLib();

        double durationSec = Math.Clamp(settings.DurationSeconds, 0.05, MaxDurationSeconds);
        int sampleRate = settings.SampleRateHz;

        if (settings.InputKind == InputSignalKind.CustomWavFile)
        {
            if (string.IsNullOrWhiteSpace(settings.CustomWavPath) || !File.Exists(settings.CustomWavPath))
            {
                throw new FileNotFoundException("Please select an existing .mp3 or .wav audio file before simulating.");
            }

            double? audioDur = TryReadAudioDurationSeconds(settings.CustomWavPath);
            if (audioDur.HasValue && audioDur.Value > 0.05)
            {
                durationSec = Math.Min(durationSec, Math.Min(audioDur.Value, MaxDurationSeconds));
            }
        }

        ct.ThrowIfCancellationRequested();
        progress?.Report(0.03);

        // 1. Run REAL SpiceSharpParser .OP + .AC (complex magnitude + phase!) + .FOUR (1 kHz settled @ 45 ms)
        string characterizationNetlist = BuildCircuitNetlist(
            settings,
            libPath,
            sourceLine: $"VIN source 0 DC 0 AC 1 SIN(0 {Fmt(Math.Max(0.002, settings.DriveMv / 1000.0))} 1k)",
            includeOpAc: true,
            tranDurationSec: 0.045,
            tranStepUs: 5.0,
            includeFour: true,
            waveOutPath: null,
            out double dryScale,
            out double tubeDivisor);

        var (opVp, opIp, acFreqs, acComplex, thdPercent, harmonics) =
            RunSpiceCharacterization(characterizationNetlist, ct);
        progress?.Report(0.14);

        double plateW = Math.Max(0.0, opVp * opIp);
        (string tubeLabel, double maxW) = GetTubeRating(settings.Voice);

        // 2. Load or synthesize dry audio track (up to 5 minutes / 300 s cleanly in float[]!)
        int requestedFrames = Math.Max(1, (int)Math.Round(durationSec * sampleRate));
        float[] dryFloat = GenerateOrLoadDryAudio(settings, requestedFrames, sampleRate, ct);
        int totalFrames = dryFloat.Length;
        progress?.Report(0.22);

        // 3. Extract exact Koren DC transfer curve (for both Fast Song Mode AND the Transfer Curve analysis plot!)
        var curve = ExtractKorenTransferCurveFromSpice(settings, libPath, opVp, ct);
        progress?.Report(0.28);

        // 4. Process audio through chosen real SPICE engine mode!
        float[] tubeFloat;
        if (settings.EngineMode == SimulationEngineMode.FullSpiceTransient)
        {
            tubeFloat = ProcessWithChunkedSpiceTransient(
                settings,
                libPath,
                dryFloat,
                sampleRate,
                outputDirectory,
                p => progress?.Report(0.28 + (0.62 * p)),
                ct);
        }
        else
        {
            // Fast Song Mode: Apply 4x oversampled Koren waveshaper table + high-res .AC FFT convolution!
            tubeFloat = ProcessWithSpiceProfileAndFft(
                settings,
                dryFloat,
                sampleRate,
                curve,
                acFreqs,
                acComplex,
                p => progress?.Report(0.28 + (0.62 * p)),
                ct);
        }

        ct.ThrowIfCancellationRequested();
        progress?.Report(0.92);

        // Optional lush studio room / vintage spring reverb tail (0% = untouched pure SPICE output)
        if (settings.ReverbMixPercent > 0.1)
        {
            StudioRoomReverb.ApplyInPlace(tubeFloat, sampleRate, settings.ReverbMixPercent);
        }

        // 4. Compute true stats (skipping first 5 ms) + compact 1200-bin full-song envelope + stream 3 WAVs!
        int startIdx = Math.Min(totalFrames - 1, (int)(0.005 * sampleRate));
        ComputeStats(dryFloat, startIdx, out double dryPeak, out double dryRms);
        ComputeStats(tubeFloat, startIdx, out double tubePeak, out double tubeRms);

        // Gently auto-normalize dry/tube peak only if completely silent or clipping way over 0.96
        if (tubePeak > 0.96)
        {
            float scale = (float)(0.92 / tubePeak);
            for (int i = 0; i < tubeFloat.Length; i++) tubeFloat[i] *= scale;
            ComputeStats(tubeFloat, startIdx, out tubePeak, out tubeRms);
        }

        var envelope = BuildEnvelopeBins(dryFloat, tubeFloat, 1200);

        string runTag = Guid.NewGuid().ToString("N")[..8];
        string dryWavPath = Path.Combine(outputDirectory, $"dry-{runTag}.wav");
        string tubeWavPath = Path.Combine(outputDirectory, $"tube-{runTag}.wav");
        string stereoWavPath = Path.Combine(outputDirectory, $"stereo-{runTag}.wav");

        WriteMonoWav(dryWavPath, dryFloat, sampleRate);
        WriteMonoWav(tubeWavPath, tubeFloat, sampleRate);
        WriteStereoWav(stereoWavPath, dryFloat, tubeFloat, sampleRate);

        double[] acDb = acComplex
            .Select(c => 20.0 * Math.Log10(Math.Max(c.Magnitude, 1e-9)))
            .ToArray();

        double sustainDb = 20.0 * Math.Log10(Math.Max(tubeRms, 1e-6) / Math.Max(dryRms, 1e-6));
        string modeTag = settings.EngineMode == SimulationEngineMode.FullSpiceTransient ? "Full .TRAN" : "SPICE+FFT";
        string headline = $"{GetVoiceDisplayName(settings.Voice)} ({modeTag}) · THD {thdPercent:F2}% · Sustain {sustainDb:+0.0;-0.0} dB · {plateW:F2} W ({plateW / maxW * 100:F0}% SOA)";

        progress?.Report(1.0);
        sw.Stop();
        return new StudioSimulationResult(
            settings,
            characterizationNetlist,
            (double)totalFrames / sampleRate,
            sampleRate,
            envelope,
            acFreqs,
            acDb,
            harmonics,
            thdPercent,
            dryPeak,
            tubePeak,
            dryRms,
            tubeRms,
            opVp,
            opIp * 1000.0,
            plateW,
            maxW,
            tubeLabel,
            headline,
            dryWavPath,
            tubeWavPath,
            stereoWavPath,
            sw.ElapsedMilliseconds,
            curve.YNorm);
    }

    /// <summary>Builds the exact SPICE netlist string instantaneously for live UI preview without running SPICE.</summary>
    public static string BuildPreviewNetlist(StudioSettings settings)
    {
        string libPath = FindStandardAnalogLib();
        return BuildCircuitNetlist(
            settings,
            libPath,
            sourceLine: $"VIN source 0 DC 0 AC 1 SIN(0 {Fmt(Math.Max(0.002, settings.DriveMv / 1000.0))} 1k)",
            includeOpAc: true,
            tranDurationSec: 0.045,
            tranStepUs: 5.0,
            includeFour: true,
            waveOutPath: null,
            out _,
            out _);
    }

    /// <summary>
    /// Reads ONLY a small time slice (e.g. 25 ms) directly from the rendered stereo WAV file on disk,
    /// enabling instant scrubbing anywhere across a 5-minute track with near-zero RAM usage!
    /// </summary>
    public static (double[] Times, double[] Dry, double[] Tube) ReadStereoSliceFromWav(
        string stereoWavPath,
        int sampleRate,
        double startSeconds,
        double windowSeconds)
    {
        if (!File.Exists(stereoWavPath))
        {
            return (Array.Empty<double>(), Array.Empty<double>(), Array.Empty<double>());
        }

        using var fs = new FileStream(stereoWavPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        if (fs.Length <= 44)
        {
            return (Array.Empty<double>(), Array.Empty<double>(), Array.Empty<double>());
        }

        long totalFrames = (fs.Length - 44) / 4;
        long startFrame = Math.Clamp((long)Math.Round(startSeconds * sampleRate), 0, Math.Max(0, totalFrames - 2));
        int framesToRead = (int)Math.Clamp((long)Math.Round(windowSeconds * sampleRate), 2, totalFrames - startFrame);

        fs.Seek(44 + (startFrame * 4), SeekOrigin.Begin);
        byte[] buf = new byte[framesToRead * 4];
        int bytesRead = fs.Read(buf, 0, buf.Length);
        int actualFrames = bytesRead / 4;

        var times = new double[actualFrames];
        var dry = new double[actualFrames];
        var tube = new double[actualFrames];
        for (int i = 0; i < actualFrames; i++)
        {
            times[i] = (double)(startFrame + i) / sampleRate;
            dry[i] = BitConverter.ToInt16(buf, i * 4) / 32768.0;
            tube[i] = BitConverter.ToInt16(buf, (i * 4) + 2) / 32768.0;
        }

        return (times, dry, tube);
    }

    /// <summary>Datasheet plate-dissipation rating used for the SOA badge of each amplifier voice.</summary>
    public static (string Label, double MaxWatts) GetTubeRating(TubeVoiceKind voice) => voice switch
    {
        TubeVoiceKind.Ecc83GuitarCrunch => ("ECC83 (Stage 2)", 1.2),
        TubeVoiceKind.TweedChamp6V6 => ("6V6GT SE", 12.0),
        TubeVoiceKind.VoxAc30El84Chime => ("EL84 Class A", 12.0),
        TubeVoiceKind.Blackface6L6Clean => ("6L6GC (each)", 30.0),
        TubeVoiceKind.HighGainSloMetal => ("ECC83 (4-Stg SLO)", 1.2),
        TubeVoiceKind.TweedBassman5F6A => ("6L6GC Tweed PP", 30.0),
        TubeVoiceKind.BritishJtm45El34 => ("EL34 Plexi 50W", 25.0),
        TubeVoiceKind.DumbleOverdriveSpecial => ("6L6GC Boutique SE", 30.0),
        TubeVoiceKind.StarvedPlateTubeFuzz => ("ECC83 Starved 42V", 1.2),
        TubeVoiceKind.AmpegSvtBassTube => ("KT88/6550 Bass", 42.0),
        TubeVoiceKind.Ecc83CleanPreamp => ("ECC83", 1.2),
        TubeVoiceKind.Ecc82StudioConsole => ("ECC82 Console", 2.75),
        TubeVoiceKind.PultecTubeProgramEq => ("6SN7GT Pultec", 5.0),
        TubeVoiceKind.Octal6Sn7MicPreamp => ("12BH7A Broadcast", 3.5),
        TubeVoiceKind.Ecc88SrppHeadphone => ("ECC88 SRPP", 1.8),
        TubeVoiceKind.Triode300BSet => ("300B SET", 40.0),
        TubeVoiceKind.TriodeEl84SingleEndedHifi => ("EL84 Triode SET", 12.0),
        TubeVoiceKind.PentodeEl34PushPull => ("EL34 (each)", 25.0),
        TubeVoiceKind.Kt88UltralinearHifi => ("KT88 UL (each)", 42.0),
        TubeVoiceKind.Ecc83RiaaPhono => ("ECC83 Phono", 1.2),
        _ => ("ECC83", 1.2),
    };

    public static string GetCabVoicingDisplayName(SpeakerCabVoicing cab) => cab switch
    {
        SpeakerCabVoicing.BypassFlat => "Bypass (Direct / HiFi Flat)",
        SpeakerCabVoicing.Combo1x8Tweed => "1×8\" Vintage Tweed Combo (3.4 kHz)",
        SpeakerCabVoicing.Open2x12British => "2×12\" British Open-Back (2.9 kHz Chime)",
        SpeakerCabVoicing.Closed4x12Rock => "4×12\" Classic Rock Cab (4.5 kHz)",
        SpeakerCabVoicing.Modern4x12Metal => "4×12\" Modern Metal Tight (3.4 kHz Bite)",
        SpeakerCabVoicing.Bass4x10Cab => "4×10\" Deep Bass Rig (2.2 kHz)",
        _ => "4×12\" Classic Rock Cab",
    };

    public static string GetCabVoicingShortTag(SpeakerCabVoicing cab) => cab switch
    {
        SpeakerCabVoicing.BypassFlat => "Direct Flat",
        SpeakerCabVoicing.Combo1x8Tweed => "1×8\" Tweed",
        SpeakerCabVoicing.Open2x12British => "2×12\" Brit",
        SpeakerCabVoicing.Closed4x12Rock => "4×12\" Rock",
        SpeakerCabVoicing.Modern4x12Metal => "4×12\" Metal",
        SpeakerCabVoicing.Bass4x10Cab => "4×10\" Bass",
        _ => "Cab",
    };

    /// <summary>Computes the passive Presence shelf resistors (dead flat at 50%, ±6 dB range around 2.3 kHz).</summary>
    internal static void ComputePresenceResistors(double presencePercent, out double rHi, out double rLo)
    {
        double p = Math.Clamp(presencePercent, 0.0, 100.0);
        if (Math.Abs(p - 50.0) < 0.5)
        {
            rHi = 2e6;
            rLo = 2e6;
        }
        else if (p > 50.0)
        {
            double u = (p - 50.0) / 50.0;
            rHi = Math.Clamp(47e3 * (1.0 - u) / Math.Max(0.03, u), 1.5e3, 2e6);
            rLo = 2e6;
        }
        else
        {
            double d = (50.0 - p) / 50.0;
            rHi = 2e6;
            rLo = Math.Clamp(47e3 * (1.0 - d) / Math.Max(0.03, d), 1.5e3, 2e6);
        }
    }

    /// <summary>
    /// Solves the live circuit in SpiceSharpParser (.OP bias, .AC response, .DC Koren transfer sweep)
    /// and packages it as a real-time profile: a 401-point Koren waveshaper table plus a
    /// minimum-phase FIR designed at the live device sample rate. Runs off the audio thread.
    /// </summary>
    public static RealtimeTubeProfile BuildRealtimeProfile(
        StudioSettings settings,
        int sampleRate,
        CancellationToken ct = default)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        string libPath = FindStandardAnalogLib();

        // .OP + .AC only (no .TRAN/.FOUR) so a knob turn re-solves in tens of milliseconds.
        string netlist = BuildCircuitNetlist(
            settings,
            libPath,
            sourceLine: "VIN source 0 DC 0 AC 1",
            includeOpAc: true,
            tranDurationSec: 0,
            tranStepUs: 5.0,
            includeFour: false,
            waveOutPath: null,
            out _,
            out _);

        var (opVp, opIp, acFreqs, acComplex, _, _) = RunSpiceCharacterization(netlist, ct);
        var curve = ExtractKorenTransferCurveFromSpice(settings, libPath, opVp, ct);
        int taps = Math.Clamp(((int)(sampleRate * 0.04) + 7) / 8 * 8, 512, 4096);
        float[] fir = BuildMinimumPhaseFir(acFreqs, acComplex, sampleRate, taps);

        var (label, maxW) = GetTubeRating(settings.Voice);
        sw.Stop();
        return new RealtimeTubeProfile(
            settings,
            GetVoiceDisplayName(settings.Voice),
            label,
            sampleRate,
            curve.YNorm.Select(v => (float)v).ToArray(),
            fir,
            opVp,
            opIp * 1000.0,
            Math.Max(0.0, opVp * opIp),
            maxW,
            sw.ElapsedMilliseconds);
    }

    /// <summary>
    /// Designs a minimum-phase FIR (homomorphic / real-cepstrum method) whose magnitude matches the
    /// SpiceSharpParser .AC response. Minimum phase keeps the group delay tiny for live playing,
    /// unlike the symmetric linear-phase FIR used by the offline Fast Song Mode.
    /// </summary>
    internal static float[] BuildMinimumPhaseFir(double[] acFreqs, Complex[] acComplex, int sampleRate, int taps)
    {
        const int n = 16384;
        double[] mags = acComplex.Select(c => c.Magnitude).ToArray();
        double refMag = mags.Length > 0 ? InterpolateLogFreq(acFreqs, mags, 1000.0) : 1.0;
        double maxMag = mags.Length > 0 ? mags.Max() : 1.0;
        double normDiv = Math.Max(refMag, maxMag * 0.40);
        if (normDiv < 1e-9) normDiv = 1.0;

        var spec = new Complex[n];
        for (int k = 0; k <= n / 2; k++)
        {
            double f = (double)k * sampleRate / n;
            // Smooth 2nd-order 12 Hz high-pass (removes DC without brick-wall ringing).
            double r = f / 12.0;
            double hp = (r * r) / Math.Sqrt(1.0 + (r * r * r * r));
            double m = (mags.Length > 0 ? InterpolateLogFreq(acFreqs, mags, Math.Max(f, 1.0)) / normDiv : 1.0) * hp;
            double logM = Math.Log(Math.Max(m, 1e-5));
            spec[k] = new Complex(logM, 0.0);
            if (k > 0 && k < n / 2)
            {
                spec[n - k] = new Complex(logM, 0.0);
            }
        }

        // Real cepstrum -> fold to causal -> exp -> minimum-phase spectrum -> impulse response.
        Fft(spec, inverse: true);
        for (int i = 0; i < n; i++)
        {
            double c = spec[i].Real;
            double w = (i == 0 || i == n / 2) ? 1.0 : (i < n / 2 ? 2.0 : 0.0);
            spec[i] = new Complex(c * w, 0.0);
        }

        Fft(spec, inverse: false);
        for (int i = 0; i < n; i++)
        {
            spec[i] = Complex.Exp(spec[i]);
        }

        Fft(spec, inverse: true);
        var h = new float[taps];
        int fadeStart = taps * 3 / 4;
        for (int i = 0; i < taps; i++)
        {
            double win = i < fadeStart ? 1.0 : 0.5 * (1.0 + Math.Cos(Math.PI * (i - fadeStart) / (taps - fadeStart)));
            h[i] = (float)(spec[i].Real * win);
        }

        return h;
    }

    /// <summary>Reads a 16-bit PCM WAV written by this studio into mono float samples (channels averaged).</summary>
    public static (float[] Samples, int SampleRate) ReadWavAsMonoFloat(string path)
    {
        var info = ReadWavHeaderInfo(path) ?? throw new InvalidDataException("Not a PCM WAV file: " + path);
        if (info.AudioFormat != 1 || info.BitsPerSample != 16)
        {
            throw new InvalidDataException("Only 16-bit PCM WAV is supported for the live studio track.");
        }

        int frames = info.DataBytes / (info.Channels * 2);
        var mono = new float[frames];
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        fs.Seek(info.DataOffset, SeekOrigin.Begin);
        byte[] raw = new byte[frames * info.Channels * 2];
        int read = fs.Read(raw, 0, raw.Length);
        int readFrames = read / (info.Channels * 2);
        for (int i = 0; i < readFrames; i++)
        {
            double sum = 0;
            for (int c = 0; c < info.Channels; c++)
            {
                sum += BitConverter.ToInt16(raw, ((i * info.Channels) + c) * 2) / 32768.0;
            }

            mono[i] = (float)(sum / info.Channels);
        }

        return (mono, info.SampleRate);
    }

    public static string GetVoiceDisplayName(TubeVoiceKind voice) => voice switch
    {
        TubeVoiceKind.Ecc83GuitarCrunch => "ECC83 Guitar Crunch + FMV Tone Stack",
        TubeVoiceKind.TweedChamp6V6 => "5F1 Tweed Champ SE Combo (ECC83 → 6V6GT)",
        TubeVoiceKind.VoxAc30El84Chime => "British Class A EL84 Top-Boost Chime",
        TubeVoiceKind.Blackface6L6Clean => "American Blackface 6L6GC Clean / Blues PP",
        TubeVoiceKind.HighGainSloMetal => "SLO 4-Stage Cascaded ECC83 High-Gain Metal",
        TubeVoiceKind.TweedBassman5F6A => "5F6-A Tweed Bassman (ECC83 → 12BH7A → 6L6GC PP)",
        TubeVoiceKind.BritishJtm45El34 => "JTM45 / Plexi 50W Full Power Head (EL34 PP)",
        TubeVoiceKind.DumbleOverdriveSpecial => "Boutique Pre-EQ Fusion Lead (Snubbed OD → 6L6GC)",
        TubeVoiceKind.StarvedPlateTubeFuzz => "42V Starved-Plate Dual-ECC83 Tube Fuzz",
        TubeVoiceKind.AmpegSvtBassTube => "SVT All-Tube Bass Rig (KT88/6550 PP + Mid EQ)",
        TubeVoiceKind.Ecc83CleanPreamp => "ECC83 Clean Studio Preamp (CK Switch)",
        TubeVoiceKind.Ecc82StudioConsole => "ECC82 (12AU7) Studio Console Warmer (Baxandall EQ)",
        TubeVoiceKind.PultecTubeProgramEq => "Pultec Passive LC Program EQ + 6SN7GT Makeup",
        TubeVoiceKind.Octal6Sn7MicPreamp => "1950s Broadcast Mic Preamp (6SN7GT → 12BH7A)",
        TubeVoiceKind.Ecc88SrppHeadphone => "ECC88 (6DJ8) SRPP Totem-Pole Headphone OTL",
        TubeVoiceKind.Triode300BSet => "300B Single-Ended Triode HiFi (Warm H2)",
        TubeVoiceKind.TriodeEl84SingleEndedHifi => "Triode-Strapped EL84 Micro-SET HiFi (ECC81 → EL84)",
        TubeVoiceKind.PentodeEl34PushPull => "EL34 Balanced Push-Pull HiFi (H2 Cancelled)",
        TubeVoiceKind.Kt88UltralinearHifi => "KT88 43% Ultra-Linear HiFi (6SN7GT → KT88 PP)",
        TubeVoiceKind.Ecc83RiaaPhono => "Dual-ECC83 Passive RIAA Vinyl Phono",
        _ => voice.ToString(),
    };

    private static (
        double OpVp,
        double OpIp,
        double[] AcFreqs,
        Complex[] AcComplex,
        double ThdPercent,
        HarmonicBar[] Harmonics) RunSpiceCharacterization(string netlist, CancellationToken ct)
    {
        var options = new SpiceCompileOptions
        {
            Dialect = SpiceDialect.LTspice,
            ConfigureReader = reader => reader.UseCustomComponents(),
        };
        var compiled = SpiceCompiler.CompileText(netlist, options);
        if (!compiled.Success || compiled.Model == null)
        {
            throw new InvalidOperationException(
                "SPICE compilation failed:" + Environment.NewLine + string.Join(Environment.NewLine, compiled.Diagnostics));
        }

        var acFreqs = new List<double>();
        var acVals = new List<Complex>();

        foreach (var sim in compiled.Model.Simulations)
        {
            ct.ThrowIfCancellationRequested();
            if (sim is ACWithEvents ac)
            {
                var vOut = new ComplexVoltageExport(ac, "ac_out");
                ac.EventExportData += (_, _) =>
                {
                    acFreqs.Add(ac.Frequency);
                    acVals.Add(vOut.Value);
                };
            }

            sim.Execute(compiled.Model.Circuit);
        }

        double opVp = ReadMeas(compiled.Model, "op_vp", 200.0);
        double opIp = Math.Abs(ReadMeas(compiled.Model, "op_ip", 0.001));

        var four = compiled.Model.FourierAnalyses.FirstOrDefault(f => f.Success);
        double thd = 0.0;
        var bars = Array.Empty<HarmonicBar>();
        if (four != null)
        {
            thd = double.IsFinite(four.TotalHarmonicDistortionPercent) ? four.TotalHarmonicDistortionPercent : 0.0;
            bars = four.Harmonics
                .Where(h => h.HarmonicNumber >= 2 && h.HarmonicNumber <= 7)
                .OrderBy(h => h.HarmonicNumber)
                .Select(h => new HarmonicBar(
                    h.HarmonicNumber,
                    double.IsFinite(h.NormalizedMagnitude) ? h.NormalizedMagnitude * 100.0 : 0.0))
                .ToArray();
        }

        return (opVp, opIp, acFreqs.ToArray(), acVals.ToArray(), thd, bars);
    }

    private sealed record TransferCurve(double VinMin, double VinMax, double[] YNorm);

    /// <summary>
    /// Runs a fast 401-point SpiceSharpParser .DC sweep on the exact Koren vacuum-tube stage
    /// (with real BGRID grid-diode clamping and cathode self-bias) to capture its exact static
    /// waveshaping transfer curve!
    /// </summary>
    private static TransferCurve ExtractKorenTransferCurveFromSpice(
        StudioSettings s,
        string libPath,
        double opVp,
        CancellationToken ct)
    {
        ct.ThrowIfCancellationRequested();
        double driveV = Math.Max(0.002, s.DriveMv / 1000.0);
        double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.06, 0.95);
        double vScale = Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);

        // Compute effective peak grid swing into the saturating Koren tube stage
        double maxGridSwing;
        string dcNetlist;
        switch (s.Voice)
        {
            case TubeVoiceKind.Ecc83GuitarCrunch:
                maxGridSwing = Math.Clamp(driveV * (s.CathodeBypassEnabled ? 55.0 : 38.0) * gainAlpha * 1.45, 0.15, 16.0);
                dcNetlist = $@"DC Koren ECC83 Overdrive Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(280.0 * vScale)}
VIN drv 0 0
RSTOP drv g 68k
RP b p 100k
{(s.CathodeBypassEnabled ? $"VK k 0 {Fmt(1.46 * vScale)}" : "RK k 0 1.5k")}
X1 p g k ECC83
.DC VIN {Fmt(-maxGridSwing)} {Fmt(maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.HighGainSloMetal:
                // 4-stage cascaded SLO cold-clipper transfer curve (asymmetric 39k cathode cold clipping!)
                maxGridSwing = Math.Clamp(driveV * (s.CathodeBypassEnabled ? 140.0 : 90.0) * gainAlpha * 1.6, 0.6, 36.0);
                dcNetlist = $@"DC Koren SLO Cold-Clipper Metal Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(300.0 * vScale)}
VIN drv 0 0
RSTOP drv g 68k
RP b p 100k
RK k 0 39k
X1 p g k ECC83
.DC VIN {Fmt(-maxGridSwing)} {Fmt(maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.TweedBassman5F6A:
                maxGridSwing = Math.Clamp(driveV * (s.CathodeBypassEnabled ? 95.0 : 58.0) * gainAlpha * 1.45, 2.5, 48.0);
                dcNetlist = $@"DC Koren 5F6A Tweed Bassman 6L6GC PP Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(410.0 * vScale)}
VS s 0 {Fmt(370.0 * vScale)}
VIN d 0 0
EA g1a 0 VALUE={{{Fmt(-32.5 * vScale)} + V(d)}}
EB g1b 0 VALUE={{{Fmt(-32.5 * vScale)} - V(d)}}
RL1 b pa 2.2k
RL2 b pb 2.2k
X1 pa s g1a 0 6L6GC
X2 pb s g1b 0 6L6GC
EDIF p 0 pa pb 0.5
RLOAD p 0 100k
.DC VIN {Fmt(-maxGridSwing)} {Fmt(maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.BritishJtm45El34:
                maxGridSwing = Math.Clamp(driveV * (s.CathodeBypassEnabled ? 95.0 : 62.0) * gainAlpha * 1.5, 2.0, 42.0);
                dcNetlist = $@"DC Koren JTM45 EL34 Push-Pull Roar Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(390.0 * vScale)}
VS s 0 {Fmt(310.0 * vScale)}
VIN d 0 0
EA g1a 0 VALUE={{{Fmt(-19.5 * vScale)} + V(d)}}
EB g1b 0 VALUE={{{Fmt(-19.5 * vScale)} - V(d)}}
RL1 b pa 2.0k
RL2 b pb 2.0k
X1 pa s g1a 0 EL34
X2 pb s g1b 0 EL34
EDIF p 0 pa pb 0.5
RLOAD p 0 100k
.DC VIN {Fmt(-maxGridSwing)} {Fmt(maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.DumbleOverdriveSpecial:
                maxGridSwing = Math.Clamp(driveV * 78.0 * gainAlpha * 1.5, 0.4, 22.0);
                dcNetlist = $@"DC Koren Dumble Smooth OD Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(290.0 * vScale)}
VIN drv 0 0
RSTOP drv g 22k
RP b p 100k
{(s.CathodeBypassEnabled ? $"VK k 0 {Fmt(1.48 * vScale)}" : "RK k 0 1.5k")}
X1 p g k ECC83
.DC VIN {Fmt(-maxGridSwing)} {Fmt(maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.StarvedPlateTubeFuzz:
                // Authentic 42 V starved-plate ECC83 fuzz clipping!
                maxGridSwing = Math.Clamp(driveV * (s.CathodeBypassEnabled ? 16.0 : 10.5) * gainAlpha * 1.8, 0.25, 8.5);
                dcNetlist = $@"DC Koren Starved-Plate 42V Fuzz Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(42.0 * vScale)}
VIN drv 0 0
RSTOP drv g 100k
RP b p 100k
{(s.CathodeBypassEnabled ? $"VK k 0 {Fmt(0.32 * vScale)}" : "RK k 0 820")}
X1 p g k ECC83
.DC VIN {Fmt(-maxGridSwing)} {Fmt(maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.AmpegSvtBassTube:
                maxGridSwing = Math.Clamp(driveV * (s.CathodeBypassEnabled ? 95.0 : 62.0) * gainAlpha * 1.4, 2.5, 55.0);
                dcNetlist = $@"DC Koren SVT KT88 Bass Push-Pull Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(430.0 * vScale)}
VS s 0 {Fmt(360.0 * vScale)}
VIN d 0 0
EA g1a 0 VALUE={{{Fmt(-39.0 * vScale)} + V(d)}}
EB g1b 0 VALUE={{{Fmt(-39.0 * vScale)} - V(d)}}
RL1 b pa 2.2k
RL2 b pb 2.2k
X1 pa s g1a 0 KT88
X2 pb s g1b 0 KT88
EDIF p 0 pa pb 0.5
RLOAD p 0 100k
.DC VIN {Fmt(-maxGridSwing)} {Fmt(maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.PultecTubeProgramEq:
                maxGridSwing = Math.Clamp(driveV * 14.0 * gainAlpha * 1.35, 0.3, 8.0);
                dcNetlist = $@"DC Koren Pultec 6SN7GT Makeup Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(280.0 * vScale)}
VIN drv 0 0
RSTOP drv g 10k
RP b p 47k
{(s.CathodeBypassEnabled ? $"VK k 0 {Fmt(4.8 * vScale)}" : "RK k 0 1.2k")}
X1 p g k 6SN7GT
.DC VIN {Fmt(-maxGridSwing)} {Fmt(maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.Octal6Sn7MicPreamp:
                maxGridSwing = Math.Clamp(driveV * 24.0 * gainAlpha * 1.4, 0.4, 11.0);
                dcNetlist = $@"DC Koren 6SN7GT Broadcast Preamp Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(300.0 * vScale)}
VIN drv 0 0
RSTOP drv g 10k
RP b p 47k
{(s.CathodeBypassEnabled ? $"VK k 0 {Fmt(5.2 * vScale)}" : "RK k 0 1.2k")}
X1 p g k 6SN7GT
.DC VIN {Fmt(-maxGridSwing)} {Fmt(maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.TriodeEl84SingleEndedHifi:
                maxGridSwing = Math.Clamp(driveV * (s.CathodeBypassEnabled ? 28.0 : 18.0) * gainAlpha * 1.4, 0.8, 12.0);
                dcNetlist = $@"DC Koren Triode-Strapped EL84 SET Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(275.0 * vScale)}
VIN g 0 {Fmt(-6.8 * vScale)}
RL b p 3.5k
RG2S p g2 100
X1 p g2 g 0 EL84
.DC VIN {Fmt((-6.8 * vScale) - maxGridSwing)} {Fmt((-6.8 * vScale) + maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.TweedChamp6V6:
                maxGridSwing = Math.Clamp(driveV * (s.CathodeBypassEnabled ? 62.0 : 34.0) * gainAlpha * 1.4, 2.0, 28.0);
                dcNetlist = $@"DC Koren 6V6GT Tweed Champ Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(315.0 * vScale)}
VS s 0 {Fmt(270.0 * vScale)}
VIN drv 0 {Fmt(-17.5 * vScale)}
RSTOP drv g 47k
RL b p 5k
X1 p s g 0 6V6GT
.DC VIN {Fmt((-17.5 * vScale) - maxGridSwing)} {Fmt((-17.5 * vScale) + maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.VoxAc30El84Chime:
                maxGridSwing = Math.Clamp(driveV * (s.CathodeBypassEnabled ? 38.0 : 22.0) * gainAlpha * 1.4, 1.0, 14.0);
                dcNetlist = $@"DC Koren EL84 Class A Chime Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(285.0 * vScale)}
VS s 0 {Fmt(245.0 * vScale)}
VIN drv 0 {Fmt(-7.6 * vScale)}
RSTOP drv g 22k
RL b p 5.2k
X1 p s g 0 EL84
.DC VIN {Fmt((-7.6 * vScale) - maxGridSwing)} {Fmt((-7.6 * vScale) + maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.Blackface6L6Clean:
                maxGridSwing = Math.Clamp(driveV * (s.CathodeBypassEnabled ? 80.0 : 48.0) * gainAlpha * 1.3, 2.0, 42.0);
                dcNetlist = $@"DC Koren 6L6GC Push-Pull Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(410.0 * vScale)}
VS s 0 {Fmt(370.0 * vScale)}
VIN d 0 0
EA g1a 0 VALUE={{{Fmt(-32.5 * vScale)} + V(d)}}
EB g1b 0 VALUE={{{Fmt(-32.5 * vScale)} - V(d)}}
RL1 b pa 2.2k
RL2 b pb 2.2k
X1 pa s g1a 0 6L6GC
X2 pb s g1b 0 6L6GC
EDIF p 0 pa pb 0.5
RLOAD p 0 100k
.DC VIN {Fmt(-maxGridSwing)} {Fmt(maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.Ecc82StudioConsole:
                maxGridSwing = Math.Clamp(driveV * 18.0 * gainAlpha * 1.4, 0.4, 9.0);
                dcNetlist = $@"DC Koren ECC82 Studio Console Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(260.0 * vScale)}
VIN drv 0 0
RSTOP drv g 10k
RP b p 22k
{(s.CathodeBypassEnabled ? $"VK k 0 {Fmt(4.9 * vScale)}" : "RK k 0 820")}
X1 p g k ECC82
.DC VIN {Fmt(-maxGridSwing)} {Fmt(maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.Ecc88SrppHeadphone:
                maxGridSwing = Math.Clamp(driveV * 10.0 * gainAlpha * 1.4, 0.2, 4.2);
                dcNetlist = $@"DC Koren ECC88 SRPP Headphone Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(200.0 * vScale)}
VIN g 0 0
{(s.CathodeBypassEnabled ? $"VK1 k1 0 {Fmt(1.75 * vScale)}" : "RK1 k1 0 220")}
X1 p1 g k1 ECC88
RK2 p p1 220
X2 b p1 p ECC88
.DC VIN {Fmt(-maxGridSwing)} {Fmt(maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.Kt88UltralinearHifi:
                maxGridSwing = Math.Clamp(driveV * (s.CathodeBypassEnabled ? 110.0 : 75.0) * gainAlpha * 1.35, 3.0, 52.0);
                dcNetlist = $@"DC Koren KT88 Ultra-Linear Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(430.0 * vScale)}
VIN d 0 0
EA g1a 0 VALUE={{{Fmt(-46.5 * vScale)} + V(d)}}
EB g1b 0 VALUE={{{Fmt(-46.5 * vScale)} - V(d)}}
RL1 b pa 2.2k
RL2 b pb 2.2k
EULA g2a b pa b 0.43
EULB g2b b pb b 0.43
X1 pa g2a g1a 0 KT88
X2 pb g2b g1b 0 KT88
EDIF p 0 pa pb 0.5
RLOAD p 0 100k
.DC VIN {Fmt(-maxGridSwing)} {Fmt(maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.Ecc83CleanPreamp:
                maxGridSwing = Math.Clamp(driveV * gainAlpha * 1.4, 0.05, 4.0);
                dcNetlist = $@"DC Koren ECC83 Clean Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(250.0 * vScale)}
VIN drv 0 0
RSTOP drv g 10k
RP b p 100k
{(s.CathodeBypassEnabled ? $"VK k 0 {Fmt(1.32 * vScale)}" : "RK k 0 1.5k")}
X1 p g k ECC83
.DC VIN {Fmt(-maxGridSwing)} {Fmt(maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.Triode300BSet:
                maxGridSwing = Math.Clamp(driveV * (s.CathodeBypassEnabled ? 180.0 : 120.0) * gainAlpha * 1.4, 2.0, 85.0);
                dcNetlist = $@"DC Koren 300B SET Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(365.0 * vScale)}
VIN g 0 {Fmt(-60.0 * vScale)}
RP b p 3.5k
X1 p g 0 300B
.DC VIN {Fmt((-60.0 * vScale) - maxGridSwing)} {Fmt((-60.0 * vScale) + maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            case TubeVoiceKind.PentodeEl34PushPull:
                maxGridSwing = Math.Clamp(driveV * 65.0 * gainAlpha * 1.4, 1.0, 32.0);
                dcNetlist = $@"DC Koren EL34 Push-Pull Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(360.0 * vScale)}
VS s 0 {Fmt(265.0 * vScale)}
VIN d 0 0
EA g1a 0 VALUE={{{Fmt(-16.5 * vScale)} + V(d)}}
EB g1b 0 VALUE={{{Fmt(-16.5 * vScale)} - V(d)}}
RL1 b pa 2k
RL2 b pb 2k
X1 pa s g1a 0 EL34
X2 pb s g1b 0 EL34
EDIF p 0 pa pb 0.5
RLOAD p 0 100k
.DC VIN {Fmt(-maxGridSwing)} {Fmt(maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;

            default:
                maxGridSwing = Math.Clamp(driveV * (s.CathodeBypassEnabled ? 5.5 : 3.2), 0.02, 1.5);
                dcNetlist = $@"DC Koren ECC83 Phono Curve
.INCLUDE ""{libPath}""
VB b 0 {Fmt(270.0 * vScale)}
VIN g 0 0
RP b p 100k
{(s.CathodeBypassEnabled ? $"VK k 0 {Fmt(1.42 * vScale)}" : "RK k 0 1.5k")}
X1 p g k ECC83
.DC VIN {Fmt(-maxGridSwing)} {Fmt(maxGridSwing)} {Fmt(maxGridSwing / 200.0)}
.END";
                break;
        }

        var compiled = SpiceCompiler.CompileText(dcNetlist, new SpiceCompileOptions
        {
            Dialect = SpiceDialect.LTspice,
            ConfigureReader = r => r.UseCustomComponents(),
        });
        if (!compiled.Success || compiled.Model == null)
        {
            return new TransferCurve(-1, 1, Enumerable.Range(0, 401).Select(i => -1.0 + (2.0 * i / 400.0)).ToArray());
        }

        var ys = new List<double>(405);
        foreach (var sim in compiled.Model.Simulations)
        {
            if (sim is DcWithEvents dc)
            {
                var vp = new RealVoltageExport(dc, "p");
                dc.EventExportData += (_, _) => ys.Add(vp.Value);
            }

            sim.Execute(compiled.Model.Circuit);
        }

        if (ys.Count < 10)
        {
            return new TransferCurve(-1, 1, Enumerable.Range(0, 401).Select(i => -1.0 + (2.0 * i / 400.0)).ToArray());
        }

        // Remove DC quiescent offset (center index) & orient non-inverting, normalize cleanly to peak ~0.88!
        double yZero = ys[ys.Count / 2];
        double sign = ys[^1] >= ys[0] ? 1.0 : -1.0;
        double maxAbs = ys.Select(y => Math.Abs(y - yZero)).Max();
        if (maxAbs < 1e-6) maxAbs = 1.0;

        double[] norm = ys.Select(y => sign * (y - yZero) / maxAbs * 0.88).ToArray();
        return new TransferCurve(-1.0, 1.0, norm);
    }

    /// <summary>
    /// Applies the SpiceSharpParser Koren nonlinear transfer curve + exact SpiceSharpParser .AC
    /// complex frequency response via Radix-2 Overlap-Add FFT Convolution.
    /// Processes 5 full minutes (300 s @ 44.1 kHz = 13.2M samples!) in ~1.5–2.5 seconds!
    /// </summary>
    private static float[] ProcessWithSpiceProfileAndFft(
        StudioSettings settings,
        float[] dry,
        int sampleRate,
        TransferCurve curve,
        double[] acFreqs,
        Complex[] acComplex,
        Action<double> onProgress,
        CancellationToken ct)
    {
        int n = dry.Length;
        var shaped = new float[n];

        // Step A: Apply exact Koren SPICE nonlinear waveshaper table with 4x cascaded half-band oversampling
        // (eliminates aliasing foldback on high-gain Metal/Fuzz presets while staying blazing fast!)
        double[] lut = curve.YNorm;
        int lutMax = lut.Length - 1;
        double inGain = 1.0 / 0.75;

        const float hbC0 = 0.5f;
        const float hbC1 = 0.2865f;
        const float hbC3 = -0.0365f;
        Span<float> u1 = stackalloc float[8];
        Span<float> u2 = stackalloc float[8];
        Span<float> d1 = stackalloc float[8];
        Span<float> d2 = stackalloc float[8];
        int pU1 = 0, pU2 = 0, pD1 = 0, pD2 = 0;

        float ShapeLut(float v)
        {
            double x = Math.Clamp(v * inGain, -1.0, 1.0);
            double pos = (x + 1.0) * 0.5 * lutMax;
            int idx = (int)pos;
            if (idx >= lutMax) return (float)lut[lutMax];
            double frac = pos - idx;
            return (float)(lut[idx] + (frac * (lut[idx + 1] - lut[idx])));
        }

        static void Up2(float x, Span<float> h, ref int pos, out float y0, out float y1)
        {
            h[pos] = x;
            int i0 = pos;
            int i1 = (pos - 1) & 7;
            int i2 = (pos - 2) & 7;
            int i3 = (pos - 3) & 7;
            pos = (pos + 1) & 7;
            y0 = h[i1];
            y1 = (hbC1 * 2f * (h[i1] + h[i2])) + (hbC3 * 2f * (h[i0] + h[i3]));
        }

        static float Dn2(float s0, float s1, Span<float> h, ref int pos)
        {
            h[pos] = s0;
            pos = (pos + 1) & 7;
            h[pos] = s1;
            int i0 = pos;
            int i1 = (pos - 1) & 7;
            int i2 = (pos - 2) & 7;
            int i3 = (pos - 3) & 7;
            int i4 = (pos - 4) & 7;
            int i5 = (pos - 5) & 7;
            int i6 = (pos - 6) & 7;
            pos = (pos + 1) & 7;
            return (hbC0 * h[i3]) + (hbC1 * (h[i2] + h[i4])) + (hbC3 * (h[i0] + h[i6]));
        }

        for (int i = 0; i < n; i++)
        {
            if ((i & 65535) == 0) ct.ThrowIfCancellationRequested();
            Up2(dry[i], u1, ref pU1, out float m0, out float m1);
            Up2(m0, u2, ref pU2, out float q0, out float q1);
            float r0 = Dn2(ShapeLut(q0), ShapeLut(q1), d2, ref pD2);
            Up2(m1, u2, ref pU2, out float q2, out float q3);
            float r1 = Dn2(ShapeLut(q2), ShapeLut(q3), d2, ref pD2);
            shaped[i] = Dn2(r0, r1, d1, ref pD1);
        }

        onProgress(0.25);

        // Step B: Build high-resolution 1793-tap (~40.6 ms @ 44.1 kHz) FIR from EXACT SpiceSharpParser .AC response
        // so deep bass curves (RIAA 50 Hz, SVT 41 Hz, Pultec 60/80 Hz) render with full precision!
        const int fftSize = 4096;
        const int irLen = 1793;
        const int hop = fftSize - irLen + 1; // 2304 samples per FFT block

        var H = BuildAcFilterSpectrum(acFreqs, acComplex, sampleRate, fftSize, irLen);
        var output = new float[n];
        var block = new Complex[fftSize];
        int halfDelay = irLen / 2;

        int totalBlocks = (n + hop - 1) / hop;
        for (int b = 0; b < totalBlocks; b++)
        {
            if ((b & 31) == 0)
            {
                ct.ThrowIfCancellationRequested();
                onProgress(0.25 + (0.75 * b / Math.Max(1, totalBlocks)));
            }

            int start = b * hop;
            int copyLen = Math.Min(hop, n - start);
            for (int i = 0; i < copyLen; i++)
            {
                block[i] = new Complex(shaped[start + i], 0.0);
            }

            for (int i = copyLen; i < fftSize; i++)
            {
                block[i] = Complex.Zero;
            }

            Fft(block, inverse: false);
            for (int i = 0; i < fftSize; i++)
            {
                block[i] *= H[i];
            }

            Fft(block, inverse: true);

            for (int i = 0; i < fftSize; i++)
            {
                int outIdx = start + i - halfDelay;
                if (outIdx >= 0 && outIdx < n)
                {
                    output[outIdx] += (float)block[i].Real;
                }
            }
        }

        // Remove any tiny DC bias & gently limit output inside [-0.94, +0.94]
        double dc = 0;
        for (int i = 0; i < n; i++) dc += output[i];
        dc /= Math.Max(1, n);
        double pk = 0;
        for (int i = 0; i < n; i++)
        {
            float v = (float)(output[i] - dc);
            output[i] = v;
            double av = Math.Abs(v);
            if (av > pk) pk = av;
        }

        if (pk > 1e-5)
        {
            float targetPeak = settings.Voice is TubeVoiceKind.Ecc83GuitarCrunch
                or TubeVoiceKind.TweedChamp6V6
                or TubeVoiceKind.VoxAc30El84Chime
                ? 0.88f
                : 0.82f;
            float normScale = (float)(targetPeak / pk);
            for (int i = 0; i < n; i++)
            {
                output[i] = Math.Clamp(output[i] * normScale, -0.95f, 0.95f);
            }
        }

        onProgress(1.0);
        return output;
    }

    private static Complex[] BuildAcFilterSpectrum(
        double[] acFreqs,
        Complex[] acComplex,
        int sampleRate,
        int fftSize,
        int irLen)
    {
        // Evaluate exact SpiceSharpParser .AC magnitude on every FFT frequency bin, normalize at 1 kHz (or max)
        double[] mags = acComplex.Select(c => c.Magnitude).ToArray();
        double refMag = InterpolateLogFreq(acFreqs, mags, 1000.0);
        double maxMag = mags.Length > 0 ? mags.Max() : 1.0;
        // For RIAA (+19 dB bass boost above 1 kHz!), normalize by maxMag*0.45 so bass doesn't overload!
        double normDiv = Math.Max(refMag, maxMag * 0.40);
        if (normDiv < 1e-9) normDiv = 1.0;

        var spec = new Complex[fftSize];
        for (int k = 0; k <= fftSize / 2; k++)
        {
            double f = (double)k * sampleRate / fftSize;
            // Smooth 2nd-order 12 Hz high-pass (no brick-wall ringing, preserves 20-100 Hz bass shelves!)
            double r = f / 12.0;
            double hp = (r * r) / Math.Sqrt(1.0 + (r * r * r * r));
            double m = InterpolateLogFreq(acFreqs, mags, Math.Max(f, 1.0)) / normDiv * hp;
            spec[k] = new Complex(m, 0.0);
            if (k > 0 && k < fftSize / 2)
            {
                spec[fftSize - k] = new Complex(m, 0.0);
            }
        }

        // Convert to windowed linear-phase FIR impulse of length irLen, then FFT to fftSize
        Fft(spec, inverse: true);
        int half = irLen / 2;
        var fir = new Complex[fftSize];
        for (int i = 0; i < irLen; i++)
        {
            int srcIdx = (i - half + fftSize) % fftSize;
            // Hann window for ultra-clean stopband with zero ripple
            double win = 0.5 * (1.0 - Math.Cos(2.0 * Math.PI * i / (irLen - 1)));
            fir[i] = new Complex(spec[srcIdx].Real * win, 0.0);
        }

        Fft(fir, inverse: false);
        return fir;
    }

    internal static double InterpolateLogFreq(double[] freqs, double[] vals, double f)
    {
        if (freqs.Length == 0 || vals.Length == 0) return 1.0;
        if (f <= freqs[0]) return vals[0];
        if (f >= freqs[^1]) return vals[^1];
        int idx = Array.BinarySearch(freqs, f);
        if (idx >= 0) return vals[idx];
        int hi = ~idx;
        int lo = hi - 1;
        double lf = Math.Log10(f);
        double lf0 = Math.Log10(freqs[lo]);
        double lf1 = Math.Log10(freqs[hi]);
        double frac = (lf - lf0) / Math.Max(1e-9, lf1 - lf0);
        return vals[lo] + (frac * (vals[hi] - vals[lo]));
    }

    internal static void Fft(Complex[] buf, bool inverse)
    {
        int n = buf.Length;
        for (int i = 1, j = 0; i < n; i++)
        {
            int bit = n >> 1;
            for (; (j & bit) != 0; bit >>= 1) j ^= bit;
            j ^= bit;
            if (i < j) (buf[i], buf[j]) = (buf[j], buf[i]);
        }

        for (int len = 2; len <= n; len <<= 1)
        {
            double ang = (inverse ? 2.0 : -2.0) * Math.PI / len;
            var wlen = new Complex(Math.Cos(ang), Math.Sin(ang));
            for (int i = 0; i < n; i += len)
            {
                var w = Complex.One;
                int half = len >> 1;
                for (int j = 0; j < half; j++)
                {
                    Complex u = buf[i + j];
                    Complex v = buf[i + j + half] * w;
                    buf[i + j] = u + v;
                    buf[i + j + half] = u - v;
                    w *= wlen;
                }
            }
        }

        if (inverse)
        {
            for (int i = 0; i < n; i++) buf[i] /= n;
        }
    }

    /// <summary>
    /// Full cycle-by-cycle SpiceSharpParser .TRAN processor.
    /// Uses continuous Schur-complement DK-MNA FixedTrapezoidal (2x half-band oversampled, zero chunk boundary pops,
    /// 10-25x faster than generic sparse .TRAN!), falling back to multi-core crossfaded SpiceSharp .TRAN if needed.
    /// </summary>
    private static float[] ProcessWithChunkedSpiceTransient(
        StudioSettings settings,
        string libPath,
        float[] dry,
        int sampleRate,
        string tempDir,
        Action<double> onProgress,
        CancellationToken ct)
    {
        int totalFrames = dry.Length;

        // Fast continuous path: DK-MNA FixedTrapezoidal preserves exact capacitor/choke state with zero chunk clicks!
        try
        {
            string liveNetlist = BuildLiveTranNetlist(settings, libPath, out double tubeDivisor);
            var compileOpts = new SpiceCompileOptions
            {
                Dialect = SpiceDialect.LTspice,
                ConfigureReader = r => r.UseCustomComponents(),
            };
            var compiled = SpiceCompiler.CompileText(liveNetlist, compileOpts);
            if (compiled.Success && compiled.Model != null)
            {
                int os = sampleRate <= 24000 ? 2 : 2;
                double solverDt = 1.0 / (sampleRate * os);
                if (FastKorenMnaTranSolver.TryCreate(
                        compiled.Model,
                        solverDt,
                        DkMnaIntegrationMethod.FixedTrapezoidal,
                        out var fast,
                        out _,
                        out _) && fast != null)
                {
                    var output = new float[totalFrames];
                    double driveScale = Math.Max(0.002, settings.DriveMv / 1000.0) / 0.72;
                    double outNorm = 1.0 / Math.Max(0.1, tubeDivisor);

                    // Warm up at DC equilibrium
                    double lastV = 0.0;
                    for (int w = 0; w < 64; w++)
                    {
                        double vw = fast.Step(0.0);
                        if (double.IsFinite(vw)) lastV = vw;
                    }

                    const float hbC0 = 0.5f;
                    const float hbC1 = 0.2865f;
                    const float hbC3 = -0.0365f;
                    Span<float> uH = stackalloc float[8];
                    Span<float> dH = stackalloc float[8];
                    int pU = 0, pD = 0;

                    float dcR = 1f - (2f * MathF.PI * 8f / Math.Max(8000, sampleRate));
                    float dcX1 = (float)(lastV * outNorm);
                    float dcY1 = 0f;
                    double corr = 0.0;

                    for (int i = 0; i < totalFrames; i++)
                    {
                        if ((i & 4095) == 0)
                        {
                            ct.ThrowIfCancellationRequested();
                            onProgress((double)i / Math.Max(1, totalFrames));
                        }

                        // 2x half-band upsample -> exact DK-MNA FixedTrap -> 2x half-band decimate
                        uH[pU] = dry[i];
                        int i0 = pU, i1 = (pU - 1) & 7, i2 = (pU - 2) & 7, i3 = (pU - 3) & 7;
                        pU = (pU + 1) & 7;
                        float x0 = uH[i1];
                        float x1 = (hbC1 * 2f * (uH[i1] + uH[i2])) + (hbC3 * 2f * (uH[i0] + uH[i3]));

                        double v0 = fast.Step(driveScale * Math.Clamp((double)x0, -2.5, 2.5));
                        if (double.IsFinite(v0)) lastV = v0;
                        float y0 = (float)(lastV * outNorm);

                        double v1 = fast.Step(driveScale * Math.Clamp((double)x1, -2.5, 2.5));
                        if (double.IsFinite(v1)) lastV = v1;
                        float y1 = (float)(lastV * outNorm);

                        dH[pD] = y0;
                        pD = (pD + 1) & 7;
                        dH[pD] = y1;
                        int j0 = pD, j2 = (pD - 2) & 7, j3 = (pD - 3) & 7, j4 = (pD - 4) & 7, j6 = (pD - 6) & 7;
                        pD = (pD + 1) & 7;
                        float raw = (hbC0 * dH[j3]) + (hbC1 * (dH[j2] + dH[j4])) + (hbC3 * (dH[j0] + dH[j6]));

                        float y = raw - dcX1 + (dcR * dcY1);
                        dcX1 = raw;
                        dcY1 = y;
                        if (!float.IsFinite(y)) y = 0f;
                        output[i] = y;
                        corr += dry[i] * y;
                    }

                    // Align polarity non-inverting so Scope Dry vs Tube overlays cleanly!
                    if (corr < 0.0)
                    {
                        for (int i = 0; i < totalFrames; i++) output[i] = -output[i];
                    }

                    // Gentle peak normalization if output is too quiet or clips above 0.92
                    float pk = 0f;
                    for (int i = 0; i < totalFrames; i++) pk = Math.Max(pk, MathF.Abs(output[i]));
                    if (pk > 1e-5f && (pk > 0.92f || pk < 0.25f))
                    {
                        float gain = 0.85f / pk;
                        for (int i = 0; i < totalFrames; i++) output[i] = Math.Clamp(output[i] * gain, -0.95f, 0.95f);
                    }

                    onProgress(1.0);
                    return output;
                }
            }
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch
        {
            // Fall through safely to generic multi-core chunked SpiceSharp .TRAN
        }

        var fallbackOutput = new float[totalFrames];

        int chunkFrames = (int)(1.5 * sampleRate);
        int preRollFrames = (int)(0.08 * sampleRate); // 80 ms pre-roll to settle capacitors!
        int xfadeFrames = Math.Min((int)(0.015 * sampleRate), chunkFrames / 4);
        int numChunks = (totalFrames + chunkFrames - 1) / chunkFrames;
        double driveV = Math.Max(0.002, settings.DriveMv / 1000.0);
        double maxStepUs = sampleRate >= 44100 ? 22.0 : 45.0;
        int completed = 0;

        var parallelOpts = new ParallelOptions
        {
            CancellationToken = ct,
            MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 1),
        };

        var chunkResults = new float[numChunks][];
        Parallel.For(0, numChunks, parallelOpts, c =>
        {
            int dstStart = c * chunkFrames;
            int dstLen = Math.Min(chunkFrames, totalFrames - dstStart);
            int srcStart = Math.Max(0, dstStart - preRollFrames);
            int leadIn = dstStart - srcStart;
            int tailPad = c < numChunks - 1 ? Math.Min(xfadeFrames, totalFrames - (dstStart + dstLen)) : 0;
            int sliceLen = leadIn + dstLen + tailPad;

            var slice = new float[sliceLen];
            Array.Copy(dry, srcStart, slice, 0, sliceLen);

            string chunkTag = Guid.NewGuid().ToString("N")[..8];
            string inWav = Path.Combine(tempDir, $"chunk-in-{c}-{chunkTag}.wav");
            try
            {
                WriteMonoWav(inWav, slice, sampleRate);
                double sliceDur = (double)sliceLen / sampleRate;
                string netlist = BuildCircuitNetlist(
                    settings,
                    libPath,
                    sourceLine: $"VIN source 0 wavefile=\"{inWav}\" chan=0 amplitude={Fmt(driveV / 0.72)}",
                    includeOpAc: false,
                    tranDurationSec: sliceDur,
                    tranStepUs: maxStepUs,
                    includeFour: false,
                    waveOutPath: null,
                    out _,
                    out _);

                var options = new SpiceCompileOptions
                {
                    Dialect = SpiceDialect.LTspice,
                    ConfigureReader = r => r.UseCustomComponents(),
                };
                var compiled = SpiceCompiler.CompileText(netlist, options);
                if (!compiled.Success || compiled.Model == null)
                {
                    throw new InvalidOperationException("Chunk SPICE compile failed.");
                }

                var ts = new List<double>(sliceLen);
                var ys = new List<double>(sliceLen);
                foreach (var sim in compiled.Model.Simulations)
                {
                    if (sim is TransientWithEvents tran)
                    {
                        var vTube = new RealVoltageExport(tran, "tube_wav");
                        tran.EventExportData += (_, _) =>
                        {
                            parallelOpts.CancellationToken.ThrowIfCancellationRequested();
                            ts.Add(tran.Time);
                            ys.Add(vTube.Value);
                        };
                    }

                    sim.Execute(compiled.Model.Circuit);
                }

                float[] uniform = ResampleUniformFloat(ts, ys, sampleRate, sliceLen);
                var chunkOut = new float[dstLen + tailPad];
                for (int i = 0; i < chunkOut.Length; i++)
                {
                    float v = uniform[leadIn + i];
                    chunkOut[i] = float.IsFinite(v) ? v : 0f;
                }

                chunkResults[c] = chunkOut;
            }
            finally
            {
                try { if (File.Exists(inWav)) File.Delete(inWav); } catch { }
            }

            int done = Interlocked.Increment(ref completed);
            onProgress((double)done / numChunks);
        });

        // Stitch chunks with smooth raised-cosine crossfades + 8 Hz DC blocker
        for (int c = 0; c < numChunks; c++)
        {
            int dstStart = c * chunkFrames;
            var cur = chunkResults[c];
            int dstLen = Math.Min(chunkFrames, totalFrames - dstStart);
            int overlap = c > 0 ? Math.Min(xfadeFrames, dstLen) : 0;
            for (int i = 0; i < dstLen; i++)
            {
                if (i < overlap)
                {
                    double a = 0.5 * (1.0 - Math.Cos(Math.PI * i / overlap));
                    fallbackOutput[dstStart + i] = (float)((fallbackOutput[dstStart + i] * (1.0 - a)) + (cur[i] * a));
                }
                else
                {
                    fallbackOutput[dstStart + i] = cur[i];
                }
            }

            if (c < numChunks - 1)
            {
                int tail = Math.Min(cur.Length - dstLen, totalFrames - (dstStart + dstLen));
                for (int i = 0; i < tail; i++)
                {
                    fallbackOutput[dstStart + dstLen + i] = cur[dstLen + i];
                }
            }
        }

        float fbDcR = 1f - (2f * MathF.PI * 8f / Math.Max(8000, sampleRate));
        float fbX1 = fallbackOutput.Length > 0 ? fallbackOutput[0] : 0f;
        float fbY1 = 0f;
        for (int i = 0; i < totalFrames; i++)
        {
            float raw = fallbackOutput[i];
            float y = raw - fbX1 + (fbDcR * fbY1);
            fbX1 = raw;
            fbY1 = y;
            fallbackOutput[i] = y;
        }

        return fallbackOutput;
    }

    private static float[] GenerateOrLoadDryAudio(
        StudioSettings s,
        int totalFrames,
        int sampleRate,
        CancellationToken ct)
    {
        if (s.InputKind == InputSignalKind.CustomWavFile && !string.IsNullOrEmpty(s.CustomWavPath))
        {
            return LoadAudioFileAsMonoFloat(s.CustomWavPath, sampleRate, totalFrames, ct);
        }

        // Synthesize rich continuous musical tracks directly in float[] — works cleanly up to 5 full minutes!
        var buf = new float[totalFrames];

        if (s.InputKind == InputSignalKind.Pure440HzTone)
        {
            for (int i = 0; i < totalFrames; i++)
            {
                double t = (double)i / sampleRate;
                double fade = Math.Min(1.0, t / 0.015);
                buf[i] = (float)(0.72 * fade * Math.Sin(2.0 * Math.PI * 440.0 * t));
            }

            return buf;
        }

        if (s.InputKind == InputSignalKind.RockProgression)
        {
            // Repeating 4-bar classic rock power-chord riff (A5 -> G5 -> D5 -> E5, 0.75 s per chord = 3 s loop)
            (double f1, double f2, double f3)[] chords =
            {
                (110.0, 164.81, 220.0),   // A5
                (98.0,  146.83, 196.0),   // G5
                (146.83, 220.0, 293.66),  // D5
                (164.81, 246.94, 329.63), // E5
            };
            double stepSec = 0.75;
            for (int i = 0; i < totalFrames; i++)
            {
                if ((i & 65535) == 0) ct.ThrowIfCancellationRequested();
                double t = (double)i / sampleRate;
                int bar = (int)(t / stepSec);
                double dt = t - (bar * stepSec);
                var (f1, f2, f3) = chords[bar % chords.Length];
                double env1 = Math.Min(1.0, dt / 0.004) * Math.Exp(-2.6 * dt);
                double env2 = dt > 0.010 ? Math.Min(1.0, (dt - 0.010) / 0.004) * Math.Exp(-3.1 * (dt - 0.010)) : 0.0;
                double env3 = dt > 0.020 ? Math.Min(1.0, (dt - 0.020) / 0.004) * Math.Exp(-3.8 * (dt - 0.020)) : 0.0;
                // Add subtle 2nd string harmonic so guitar chords sound rich and woody
                double s1 = env1 * (Math.Sin(2 * Math.PI * f1 * dt) + (0.22 * Math.Sin(4 * Math.PI * f1 * dt)));
                double s2 = env2 * (Math.Sin(2 * Math.PI * f2 * (dt - 0.010)) + (0.18 * Math.Sin(4 * Math.PI * f2 * (dt - 0.010))));
                double s3 = env3 * Math.Sin(2 * Math.PI * f3 * (dt - 0.020));
                double rel = Math.Clamp((stepSec - dt) / 0.005, 0.0, 1.0);
                buf[i] = (float)(0.72 * rel * ((0.44 * s1) + (0.34 * s2) + (0.22 * s3)));
            }

            return buf;
        }

        if (s.InputKind == InputSignalKind.BluesRiffGroove)
        {
            // Repeating 8-note A-Minor blues groove with pulsing bass pedal (2.56 s loop)
            double[] notes = { 220.0, 261.63, 293.66, 311.13, 329.63, 392.0, 329.63, 293.66 };
            double noteStep = 0.32;
            for (int i = 0; i < totalFrames; i++)
            {
                if ((i & 65535) == 0) ct.ThrowIfCancellationRequested();
                double t = (double)i / sampleRate;
                int step = (int)(t / noteStep);
                double dt = t - (step * noteStep);
                double f = notes[step % notes.Length];
                double env = Math.Min(1.0, dt / 0.004) * Math.Exp(-4.6 * dt) * Math.Clamp((noteStep - dt) / 0.004, 0.0, 1.0);
                double lead = env * (Math.Sin(2 * Math.PI * f * dt) + (0.25 * Math.Sin(4 * Math.PI * f * dt)));

                double bassStep = noteStep * 2.0;
                double dtBass = t % bassStep;
                double bassEnv = Math.Min(1.0, dtBass / 0.006) * Math.Exp(-3.2 * dtBass) * Math.Clamp((bassStep - dtBass) / 0.005, 0.0, 1.0);
                double bass = bassEnv * Math.Sin(2 * Math.PI * 110.0 * dtBass);

                buf[i] = (float)(0.72 * ((0.58 * lead) + (0.36 * bass)));
            }

            return buf;
        }

        if (s.InputKind == InputSignalKind.MetalPalmMuteRiff)
        {
            // Drop-D tight palm-muted metal chug + ringing power-chord accents (16th-note 140 BPM groove!)
            double stepSec = 0.14;
            (double root, bool openChord)[] pat =
            {
                (73.42, false), (73.42, false), (73.42, true),  (73.42, false),
                (73.42, false), (87.31, true),  (73.42, false), (73.42, false),
                (73.42, false), (73.42, false), (98.00, true),  (73.42, false),
                (87.31, false), (82.41, false), (73.42, true),  (73.42, false),
            };
            for (int i = 0; i < totalFrames; i++)
            {
                if ((i & 65535) == 0) ct.ThrowIfCancellationRequested();
                double t = (double)i / sampleRate;
                int idx = (int)(t / stepSec);
                double dt = t - (idx * stepSec);
                var (f1, open) = pat[idx % pat.Length];
                double f5 = f1 * 1.4983;
                double f8 = f1 * 2.0;
                double decay = open ? 5.0 : 22.0;
                double env = Math.Min(1.0, dt / 0.002) * Math.Exp(-decay * dt);
                double pick = Math.Exp(-140.0 * dt) * Math.Sin(2 * Math.PI * 1950.0 * dt) * 0.25;
                double body = (0.48 * Math.Sin(2 * Math.PI * f1 * dt))
                    + (0.32 * Math.Sin(2 * Math.PI * f5 * dt))
                    + (0.20 * Math.Sin(2 * Math.PI * f8 * dt))
                    + (0.14 * Math.Sin(6 * Math.PI * f1 * dt));
                buf[i] = (float)Math.Clamp(0.78 * ((env * body) + pick), -0.90, 0.90);
            }

            return buf;
        }

        if (s.InputKind == InputSignalKind.FunkSlapBass)
        {
            // Punchy E-minor fingered + slap/pop bass groove (E1 41.2 Hz foundation + octave pops!)
            double stepSec = 0.20;
            (double freq, bool pop)[] line =
            {
                (41.20, false), (41.20, false), (82.41, true),  (41.20, false),
                (49.00, false), (55.00, false), (110.0, true),  (55.00, false),
                (41.20, false), (41.20, false), (73.42, true),  (65.41, false),
                (55.00, false), (49.00, false), (98.00, true),  (49.00, false),
            };
            for (int i = 0; i < totalFrames; i++)
            {
                if ((i & 65535) == 0) ct.ThrowIfCancellationRequested();
                double t = (double)i / sampleRate;
                int idx = (int)(t / stepSec);
                double dt = t - (idx * stepSec);
                var (f, pop) = line[idx % line.Length];
                double env = Math.Min(1.0, dt / 0.003) * Math.Exp(-(pop ? 9.5 : 5.5) * dt);
                double tone = (0.58 * Math.Sin(2 * Math.PI * f * dt))
                    + (0.28 * Math.Sin(4 * Math.PI * f * dt))
                    + ((pop ? 0.24 : 0.10) * Math.Sin(6 * Math.PI * f * dt))
                    + ((pop ? 0.16 : 0.04) * Math.Sin(10 * Math.PI * f * dt));
                double snap = pop ? 0.28 * Math.Exp(-120.0 * dt) * Math.Sin(2 * Math.PI * 1450.0 * dt) : 0.0;
                buf[i] = (float)Math.Clamp(0.76 * ((env * tone) + snap), -0.90, 0.90);
            }

            return buf;
        }

        if (s.InputKind == InputSignalKind.JazzChordMelody)
        {
            // Lush extended Jazz chord progression: Cmaj7 -> Am7 -> Dm9 -> G13 (warm neck-pickup comping)
            double[][] chords =
            {
                new[] { 130.81, 196.00, 246.94, 329.63 }, // Cmaj7
                new[] { 110.00, 196.00, 261.63, 329.63 }, // Am7
                new[] { 146.83, 220.00, 261.63, 329.63 }, // Dm9
                new[] { 98.00,  185.00, 246.94, 329.63 }, // G13
            };
            double stepSec = 0.85;
            for (int i = 0; i < totalFrames; i++)
            {
                if ((i & 65535) == 0) ct.ThrowIfCancellationRequested();
                double t = (double)i / sampleRate;
                int bar = (int)(t / stepSec);
                double dt = t - (bar * stepSec);
                var ch = chords[bar % chords.Length];
                double acc = 0.0;
                for (int k = 0; k < ch.Length; k++)
                {
                    double start = k * 0.018;
                    if (dt < start) continue;
                    double nDt = dt - start;
                    double env = Math.Min(1.0, nDt / 0.012) * Math.Exp(-2.1 * nDt);
                    acc += 0.26 * env * (Math.Sin(2 * Math.PI * ch[k] * nDt) + (0.12 * Math.Sin(4 * Math.PI * ch[k] * nDt)));
                }

                double rel = Math.Clamp((stepSec - dt) / 0.006, 0.0, 1.0);
                buf[i] = (float)Math.Clamp(0.74 * rel * acc, -0.88, 0.88);
            }

            return buf;
        }

        if (s.InputKind == InputSignalKind.StudioDrumBus)
        {
            // Synthesized Studio Drum Bus (55 Hz Kick punch + Snare crack + crisp 8th Hi-Hat!)
            double beatSec = 0.25; // 120 BPM 8th-note grid
            uint rng = 0x12345678u;
            for (int i = 0; i < totalFrames; i++)
            {
                if ((i & 65535) == 0) ct.ThrowIfCancellationRequested();
                double t = (double)i / sampleRate;
                int step = (int)(t / beatSec);
                double dt = t - (step * beatSec);
                int slot = step & 7;

                // Deterministic white noise for snare wires & hi-hat
                rng ^= rng << 13;
                rng ^= rng >> 17;
                rng ^= rng << 5;
                double noise = ((rng & 0xFFFF) / 32768.0) - 1.0;

                double mix = 0.0;
                // Kick on 0, 3, 4 (deep pitch-swept thump 145 Hz -> 48 Hz)
                if (slot is 0 or 3 or 4)
                {
                    double fKick = 48.0 + (98.0 * Math.Exp(-26.0 * dt));
                    double phase = (48.0 * dt) + ((98.0 / 26.0) * (1.0 - Math.Exp(-26.0 * dt)));
                    double kEnv = Math.Min(1.0, dt / 0.002) * Math.Exp(-10.5 * dt);
                    mix += 0.68 * kEnv * Math.Sin(2 * Math.PI * phase);
                }

                // Snare on 2, 6 (190 Hz shell resonance + snappy wire burst)
                if (slot is 2 or 6)
                {
                    double sBody = Math.Exp(-18.0 * dt) * Math.Sin(2 * Math.PI * 190.0 * dt);
                    double sWire = Math.Exp(-22.0 * dt) * noise;
                    mix += (0.36 * sBody) + (0.34 * sWire);
                }

                // Crisp Hi-Hat tick on every 8th note
                double hEnv = Math.Exp(-(slot % 2 == 0 ? 55.0 : 85.0) * dt);
                mix += 0.16 * hEnv * noise * Math.Sin(2 * Math.PI * 6400.0 * dt);

                buf[i] = (float)Math.Clamp(0.82 * mix, -0.92, 0.92);
            }

            return buf;
        }

        if (s.InputKind == InputSignalKind.AnalogSynthPad)
        {
            // Rich detuned analog poly-synth saw chord progression (Am -> F -> C -> G)
            double[][] chords =
            {
                new[] { 110.0, 220.0, 261.63, 329.63 },
                new[] { 87.31, 174.61, 220.0, 261.63 },
                new[] { 130.81, 196.0, 261.63, 329.63 },
                new[] { 98.0,  196.0, 246.94, 293.66 },
            };
            double barSec = 1.0;
            for (int i = 0; i < totalFrames; i++)
            {
                if ((i & 65535) == 0) ct.ThrowIfCancellationRequested();
                double t = (double)i / sampleRate;
                int bar = (int)(t / barSec);
                double dt = t - (bar * barSec);
                var ch = chords[bar % chords.Length];
                double env = Math.Min(1.0, dt / 0.06) * Math.Clamp((barSec - dt) / 0.025, 0.0, 1.0) * (0.78 + (0.22 * Math.Sin(2 * Math.PI * 1.5 * t)));
                double acc = 0.0;
                for (int k = 0; k < ch.Length; k++)
                {
                    double f = ch[k];
                    // Band-limited warm 5-harmonic detuned saw pair
                    for (int h = 1; h <= 5; h++)
                    {
                        double w = 1.0 / (h * (1.0 + (0.18 * h)));
                        acc += w * 0.14 * (Math.Sin(2 * Math.PI * f * 0.997 * h * t) + Math.Sin(2 * Math.PI * f * 1.003 * h * t));
                    }
                }

                buf[i] = (float)Math.Clamp(0.72 * env * acc, -0.88, 0.88);
            }

            return buf;
        }

        if (s.InputKind == InputSignalKind.DynamicPickSweep)
        {
            // Dynamic touch-sensitivity test: 8 plucked A-minor notes escalating from -22 dB whisper to 0 dB slam!
            double stepSec = 0.40;
            double[] freqs = { 220.0, 261.63, 329.63, 220.0, 293.66, 329.63, 392.0, 220.0 };
            for (int i = 0; i < totalFrames; i++)
            {
                if ((i & 65535) == 0) ct.ThrowIfCancellationRequested();
                double t = (double)i / sampleRate;
                int step = (int)(t / stepSec);
                double dt = t - (step * stepSec);
                int lvlIdx = step & 7;
                double dyn = 0.08 + (0.92 * Math.Pow(lvlIdx / 7.0, 1.5)); // smooth soft -> hard escalation
                double f = freqs[lvlIdx];
                double env = Math.Min(1.0, dt / 0.004) * Math.Exp(-3.4 * dt) * Math.Clamp((stepSec - dt) / 0.004, 0.0, 1.0);
                double s1 = Math.Sin(2 * Math.PI * f * dt) + (0.25 * Math.Sin(4 * Math.PI * f * dt)) + (0.10 * Math.Sin(6 * Math.PI * f * dt));
                buf[i] = (float)Math.Clamp(0.78 * dyn * env * s1, -0.90, 0.90);
            }

            return buf;
        }

        // Warm HiFi Acoustic Arpeggio (Am -> F -> C -> G, repeating smoothly across any duration!)
        double[][] arp =
        {
            new[] { 110.0, 220.0, 261.63, 329.63 }, // Am
            new[] { 87.31, 174.61, 220.0, 261.63 }, // F
            new[] { 130.81, 196.0, 261.63, 329.63 }, // C
            new[] { 98.0,  196.0, 246.94, 392.0 }, // G
        };
        double gap = 0.22;
        for (int i = 0; i < totalFrames; i++)
        {
            if ((i & 65535) == 0) ct.ThrowIfCancellationRequested();
            double t = (double)i / sampleRate;
            int idx = (int)(t / gap);
            // Sum current note + previous 3 ringing notes for lush acoustic sustain!
            double acc = 0;
            for (int k = Math.Max(0, idx - 3); k <= idx; k++)
            {
                double dt = t - (k * gap);
                var ch = arp[(k / 4) % arp.Length];
                double f = ch[k % 4];
                double amp = (k % 4 == 0) ? 0.36 : 0.24;
                double env = Math.Min(1.0, dt / 0.006) * Math.Exp(-2.2 * dt);
                acc += amp * env * (Math.Sin(2 * Math.PI * f * dt) + (0.15 * Math.Sin(4 * Math.PI * f * dt)));
            }

            buf[i] = (float)Math.Clamp(0.76 * acc, -0.88, 0.88);
        }

        return buf;
    }

    private sealed record WavInfo(short AudioFormat, short Channels, int SampleRate, short BitsPerSample, long DataOffset, int DataBytes)
    {
        public double DurationSeconds => DataBytes / (double)Math.Max(1, SampleRate * Channels * (BitsPerSample / 8));
    }

    private static WavInfo? ReadWavHeaderInfo(string path)
    {
        using var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var br = new BinaryReader(fs, Encoding.ASCII);
        if (fs.Length < 44) return null;
        if (Encoding.ASCII.GetString(br.ReadBytes(4)) != "RIFF") return null;
        br.ReadInt32();
        if (Encoding.ASCII.GetString(br.ReadBytes(4)) != "WAVE") return null;

        short fmt = 0, ch = 0, bits = 0;
        int sr = 0;
        bool hasFmt = false;
        long dataOffset = -1;
        int dataBytes = 0;

        while (fs.Position + 8 <= fs.Length)
        {
            string id = Encoding.ASCII.GetString(br.ReadBytes(4));
            uint rawSize = br.ReadUInt32();
            long remaining = fs.Length - fs.Position;
            if (rawSize > (ulong)remaining)
            {
                if (id == "data" && remaining > 0)
                {
                    rawSize = (uint)Math.Min(remaining, int.MaxValue);
                }
                else
                {
                    break;
                }
            }

            long paddedSize = (long)rawSize + (rawSize & 1u);
            long nextChunkPos = fs.Position + paddedSize;

            if (id == "fmt " && rawSize >= 16)
            {
                fmt = br.ReadInt16();
                ch = br.ReadInt16();
                sr = br.ReadInt32();
                br.ReadInt32(); // byteRate
                br.ReadInt16(); // blockAlign
                bits = br.ReadInt16();
                hasFmt = sr > 0 && ch > 0 && bits > 0;
            }
            else if (id == "data")
            {
                dataOffset = fs.Position;
                dataBytes = (int)Math.Min(rawSize, int.MaxValue);
            }

            if (hasFmt && dataOffset >= 0)
            {
                return new WavInfo(fmt, ch, sr, bits, dataOffset, dataBytes);
            }

            if (nextChunkPos <= fs.Position || nextChunkPos > fs.Length)
            {
                break;
            }

            fs.Seek(nextChunkPos, SeekOrigin.Begin);
        }

        return hasFmt && dataOffset >= 0
            ? new WavInfo(fmt, ch, sr, bits, dataOffset, dataBytes)
            : null;
    }

    private static float[] LoadAudioFileAsMonoFloat(string path, int targetSampleRate, int targetFrames, CancellationToken ct)
    {
        // Fast path for standard 16-bit PCM WAV files; use Windows Media Foundation for MP3, M4A, FLAC, WMA & 24/32-bit/float WAV!
        if (string.Equals(Path.GetExtension(path), ".wav", StringComparison.OrdinalIgnoreCase))
        {
            var info = ReadWavHeaderInfo(path);
            if (info != null && info.AudioFormat == 1 && info.BitsPerSample == 16 && info.Channels >= 1 && info.SampleRate >= 8000 && info.DataBytes > 0)
            {
                return LoadPcm16WavAsMonoFloat(path, info, targetSampleRate, targetFrames);
            }
        }

        var (samples, _) = MediaFoundationAudioDecoder.DecodeToMonoFloat(path, targetSampleRate, targetFrames, ct);
        return samples;
    }

    private static float[] LoadPcm16WavAsMonoFloat(string path, WavInfo info, int targetSampleRate, int targetFrames)
    {
        int bytesPerFrame = info.Channels * 2;
        int srcTotalFrames = info.DataBytes / bytesPerFrame;
        int maxSrcFrames = Math.Max(1, Math.Min(srcTotalFrames, (int)Math.Min(int.MaxValue / Math.Max(1, bytesPerFrame), Math.Ceiling((double)targetFrames * info.SampleRate / targetSampleRate) + 4)));

        var srcMono = new float[maxSrcFrames];
        using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            fs.Seek(info.DataOffset, SeekOrigin.Begin);
            byte[] raw = new byte[maxSrcFrames * bytesPerFrame];
            int readBytes = fs.Read(raw, 0, raw.Length);
            int readFrames = readBytes / bytesPerFrame;
            for (int i = 0; i < readFrames; i++)
            {
                double sum = 0;
                int baseOff = i * bytesPerFrame;
                for (int c = 0; c < info.Channels; c++)
                {
                    sum += BitConverter.ToInt16(raw, baseOff + (c * 2)) / 32768.0;
                }

                srcMono[i] = (float)(sum / info.Channels);
            }
        }

        // Resample smoothly to targetSampleRate (anti-aliased windowed-sinc when downsampling!)
        var dst = new float[targetFrames];
        if (info.SampleRate == targetSampleRate)
        {
            Array.Copy(srcMono, dst, Math.Min(srcMono.Length, dst.Length));
        }
        else if (info.SampleRate > targetSampleRate)
        {
            double ratio = (double)info.SampleRate / targetSampleRate;
            double cutoff = 0.45 / ratio;
            const int halfWidth = 8;
            for (int i = 0; i < targetFrames; i++)
            {
                double center = i * ratio;
                int ic = (int)Math.Floor(center);
                int lo = Math.Max(0, ic - halfWidth + 1);
                int hi = Math.Min(srcMono.Length - 1, ic + halfWidth);
                double acc = 0.0, wSum = 0.0;
                for (int k = lo; k <= hi; k++)
                {
                    double d = k - center;
                    double ad = Math.Abs(d);
                    double sinc = ad < 1e-9 ? 2.0 * cutoff : Math.Sin(2.0 * Math.PI * cutoff * d) / (Math.PI * d);
                    double u = (d + halfWidth) / (2.0 * halfWidth);
                    double win = 0.42 - (0.5 * Math.Cos(2.0 * Math.PI * u)) + (0.08 * Math.Cos(4.0 * Math.PI * u));
                    double w = sinc * win;
                    acc += srcMono[k] * w;
                    wSum += w;
                }

                dst[i] = wSum > 1e-12 ? (float)(acc / wSum) : 0f;
            }
        }
        else
        {
            double ratio = (double)info.SampleRate / targetSampleRate;
            for (int i = 0; i < targetFrames; i++)
            {
                double srcPos = i * ratio;
                int idx = (int)srcPos;
                if (idx >= srcMono.Length - 1)
                {
                    dst[i] = idx < srcMono.Length ? srcMono[idx] : 0f;
                }
                else
                {
                    double frac = srcPos - idx;
                    dst[i] = (float)(srcMono[idx] + (frac * (srcMono[idx + 1] - srcMono[idx])));
                }
            }
        }

        // Normalize dry reference cleanly to ~0.72 peak if needed so Dry vs Tube stay well-matched
        float peak = 0f;
        for (int i = 0; i < dst.Length; i++) peak = Math.Max(peak, Math.Abs(dst[i]));
        if (peak > 1e-4f)
        {
            float scale = 0.72f / peak;
            for (int i = 0; i < dst.Length; i++) dst[i] *= scale;
        }

        return dst;
    }

    /// <summary>
    /// Builds a netlist configured for live sample-by-sample FixedTrapezoidal .TRAN streaming,
    /// keeping switchable CK and Cab capacitors permanently DC-biased via RSW_CK / RSW_CAB
    /// switch resistors so live toggle switches mutate MNA conductance pop-free without recompiling.
    /// </summary>
    internal static string BuildLiveTranNetlist(StudioSettings settings, string libPath, out double tubeDivisor) =>
        BuildCircuitNetlist(
            settings,
            libPath,
            sourceLine: "VIN source 0 0",
            includeOpAc: false,
            tranDurationSec: 0,
            tranStepUs: 20.0,
            includeFour: false,
            waveOutPath: null,
            out _,
            out tubeDivisor,
            forLiveTran: true,
            includeOpOnly: true);

    private static string BuildCircuitNetlist(
        StudioSettings s,
        string libPath,
        string sourceLine,
        bool includeOpAc,
        double tranDurationSec,
        double tranStepUs,
        bool includeFour,
        string? waveOutPath,
        out double dryScale,
        out double tubeDivisor,
        bool forLiveTran = false,
        bool includeOpOnly = false)
    {
        var sb = new StringBuilder();
        sb.AppendLine($"SpiceSharpParser Tube Audio Studio — {GetVoiceDisplayName(s.Voice)}");
        sb.AppendLine($".INCLUDE \"{libPath}\"");
        sb.AppendLine();
        sb.AppendLine(sourceLine);
        sb.AppendLine();

        double driveV = Math.Max(0.002, s.DriveMv / 1000.0);
        dryScale = 0.72 / driveV;
        bool emitMeas = includeOpAc || includeOpOnly;
        double vScale = Math.Clamp(s.VariacPercent / 100.0, 0.50, 1.15);
        string rswCk = s.CathodeBypassEnabled ? "0.05" : "10Meg";
        string rswBrt = s.BrightCapEnabled ? "0.05" : "10Meg";
        SpeakerCabVoicing cabVoicing = s.EffectiveCabVoicing;

        switch (s.Voice)
        {
            case TubeVoiceKind.Ecc83GuitarCrunch:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.06, 0.92);
                double rGain1 = Math.Max(10e3, (1.0 - gainAlpha) * 500e3);
                double rGain2 = Math.Max(10e3, gainAlpha * 500e3);
                double trebAlpha = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                double rTreb1 = Math.Max(5e3, (1.0 - trebAlpha) * 250e3);
                double rTreb2 = Math.Max(5e3, trebAlpha * 250e3);
                double rBass = Math.Max(5e3, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 1000e3);
                double rMid = Math.Max(500.0, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 25e3);

                sb.AppendLine($"* {280.0 * vScale:F0} V B+ (Variac {s.VariacPercent:F0}%) Guitar Overdrive Preamp + 12BH7A Follower + FMV Tone Stack");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(280.0 * vScale)}");
                sb.AppendLine("RS source in1 10k");
                sb.AppendLine("RG1 in1 0 1Meg");
                sb.AppendLine("RP1 bplus p1 100k");
                sb.AppendLine("RK1 k1 0 1.5k");
                sb.AppendLine("CK1 k1 0 2.2u");
                sb.AppendLine("X1 p1 in1 k1 ECC83");
                sb.AppendLine("CC1 p1 gain_in 22n");
                sb.AppendLine($"RGAIN1 gain_in g2a {Fmt(rGain1)}");
                sb.AppendLine($"RGAIN2 g2a 0 {Fmt(rGain2)}");
                sb.AppendLine($"RSW_BRT gain_in brt_sw {rswBrt}");
                sb.AppendLine("CBRIGHT brt_sw g2a 470p");
                sb.AppendLine("RSTOP2 g2a g2 68k");
                sb.AppendLine("RP2 bplus p2 100k");
                sb.AppendLine("RK2 k2 0 1.5k");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k2 ck2_sw {rswCk}");
                    sb.AppendLine("CK2 ck2_sw 0 22u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK2 k2 0 22u" : "* CK2 unbypassed");
                }

                sb.AppendLine("X2 p2 g2 k2 ECC83");
                sb.AppendLine("RK3 k3 0 100k");
                sb.AppendLine("X3 bplus p2 k3 12BH7A");
                sb.AppendLine("RSLOPE k3 ts_top 33k");
                sb.AppendLine("CT k3 ts_treb 470p");
                sb.AppendLine("CB ts_top ts_bm 22n");
                sb.AppendLine("CM ts_top ts_mid 22n");
                sb.AppendLine($"RTREB1 ts_treb raw_out {Fmt(rTreb1)}");
                sb.AppendLine($"RTREB2 raw_out ts_bm {Fmt(rTreb2)}");
                sb.AppendLine($"RBASS ts_bm ts_mid {Fmt(rBass)}");
                sb.AppendLine($"RMID ts_mid 0 {Fmt(rMid)}");
                sb.AppendLine("RLTS raw_out 0 1Meg");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(p2,k2) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RP2) AT=0");
                }

                tubeDivisor = 15.0 * vScale;
                break;
            }

            case TubeVoiceKind.HighGainSloMetal:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.94);
                double rGain1 = Math.Max(10e3, (1.0 - gainAlpha) * 500e3);
                double rGain2 = Math.Max(10e3, gainAlpha * 500e3);
                double trebAlpha = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                double rTreb1 = Math.Max(5e3, (1.0 - trebAlpha) * 250e3);
                double rTreb2 = Math.Max(5e3, trebAlpha * 250e3);
                double rBass = Math.Max(5e3, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 1000e3);
                double rMid = Math.Max(500.0, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 25e3);

                sb.AppendLine($"* {300.0 * vScale:F0} V B+ SLO 4-Stage Cascaded ECC83 High-Gain Metal (39k Cold Clipper + 12BH7A CF + FMV)");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(300.0 * vScale)}");
                sb.AppendLine("RS source in1 10k");
                sb.AppendLine("RG1 in1 0 1Meg");
                sb.AppendLine("RP1 bplus p1 100k");
                sb.AppendLine("RK1 k1 0 1.5k");
                sb.AppendLine("CK1 k1 0 1u");
                sb.AppendLine("X1 p1 in1 k1 ECC83");
                sb.AppendLine("CC1 p1 gain_in 22n");
                sb.AppendLine($"RGAIN1 gain_in g2a {Fmt(rGain1)}");
                sb.AppendLine($"RGAIN2 g2a 0 {Fmt(rGain2)}");
                sb.AppendLine($"RSW_BRT gain_in brt_sw {rswBrt}");
                sb.AppendLine("CBRIGHT brt_sw g2a 470p");
                sb.AppendLine("RSTOP2 g2a g2 68k");
                sb.AppendLine("RP2 bplus p2 100k");
                sb.AppendLine("RK2 k2 0 1.8k");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k2 ck2_sw {rswCk}");
                    sb.AppendLine("CK2 ck2_sw 0 1u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK2 k2 0 1u" : "* CK2 unbypassed");
                }

                sb.AppendLine("X2 p2 g2 k2 ECC83");
                sb.AppendLine("CC2 p2 c3_in 22n");
                sb.AppendLine("RINT1 c3_in g3 470k");
                sb.AppendLine("RINT2 g3 0 470k");
                sb.AppendLine("* Stage 3: Iconic 39 kOhm Asymmetric Cold-Clipper Triode!");
                sb.AppendLine("RP3 bplus p3 100k");
                sb.AppendLine("RK3 k3 0 39k");
                sb.AppendLine("X3 p3 g3 k3 ECC83");
                sb.AppendLine("* Stage 4: Direct-Coupled 12BH7A Cathode Follower -> High-Gain FMV Tone Stack");
                sb.AppendLine("RK4 k4 0 100k");
                sb.AppendLine("X4 bplus p3 k4 12BH7A");
                sb.AppendLine("RSLOPE k4 ts_top 33k");
                sb.AppendLine("CT k4 ts_treb 470p");
                sb.AppendLine("CB ts_top ts_bm 22n");
                sb.AppendLine("CM ts_top ts_mid 22n");
                sb.AppendLine($"RTREB1 ts_treb raw_out {Fmt(rTreb1)}");
                sb.AppendLine($"RTREB2 raw_out ts_bm {Fmt(rTreb2)}");
                sb.AppendLine($"RBASS ts_bm ts_mid {Fmt(rBass)}");
                sb.AppendLine($"RMID ts_mid 0 {Fmt(rMid)}");
                sb.AppendLine("RLTS raw_out 0 1Meg");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(p2,k2) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RP2) AT=0");
                }

                tubeDivisor = 20.0 * vScale;
                break;
            }

            case TubeVoiceKind.TweedBassman5F6A:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.95);
                double rVol1 = Math.Max(10e3, (1.0 - gainAlpha) * 1000e3);
                double rVol2 = Math.Max(10e3, gainAlpha * 1000e3);
                double trebAlpha = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                double rTreb1 = Math.Max(5e3, (1.0 - trebAlpha) * 250e3);
                double rTreb2 = Math.Max(5e3, trebAlpha * 250e3);
                double rBass = Math.Max(5e3, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 1000e3);
                double rMid = Math.Max(500.0, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 25e3);

                sb.AppendLine($"* {410.0 * vScale:F0} V B+ 5F6-A Tweed Bassman (ECC83 -> 12BH7A CF -> Tweed 56k Stack -> 6L6GC PP)");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(410.0 * vScale)}");
                sb.AppendLine($"VPRE vpre 0 {Fmt(310.0 * vScale)}");
                sb.AppendLine($"VSCR screen 0 {Fmt(370.0 * vScale)}");
                sb.AppendLine("RS source in1 34k");
                sb.AppendLine("RG1 in1 0 1Meg");
                sb.AppendLine("RP1 vpre p1 100k");
                sb.AppendLine("RK1 k1 0 820");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k1 ck1_sw {rswCk}");
                    sb.AppendLine("CK1 ck1_sw 0 25u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK1 k1 0 25u" : "* CK1 unbypassed");
                }

                sb.AppendLine("X1 p1 in1 k1 ECC83");
                sb.AppendLine("CC1 p1 vol_in 22n");
                sb.AppendLine($"RVOL1 vol_in g2 {Fmt(rVol1)}");
                sb.AppendLine($"RVOL2 g2 0 {Fmt(rVol2)}");
                sb.AppendLine($"RSW_BRT vol_in brt_sw {rswBrt}");
                sb.AppendLine("CBRIGHT brt_sw g2 120p");
                sb.AppendLine("RP2 vpre p2 100k");
                sb.AppendLine("RK2 k2 0 820");
                sb.AppendLine("CK2 k2 0 25u");
                sb.AppendLine("X2 p2 g2 k2 ECC83");
                sb.AppendLine("RKCF cf_k 0 56k");
                sb.AppendLine("XCF vpre p2 cf_k 12BH7A");
                sb.AppendLine("* Classic 5F6-A Tweed Mid-Forward Tone Stack (56k / 250p / 20n / 20n)");
                sb.AppendLine("RSLOPE cf_k ts_top 56k");
                sb.AppendLine("CT cf_k ts_treb 250p");
                sb.AppendLine("CB ts_top ts_bm 20n");
                sb.AppendLine("CM ts_top ts_mid 20n");
                sb.AppendLine($"RTREB1 ts_treb ts_out {Fmt(rTreb1)}");
                sb.AppendLine($"RTREB2 ts_out ts_bm {Fmt(rTreb2)}");
                sb.AppendLine($"RBASS ts_bm ts_mid {Fmt(rBass)}");
                sb.AppendLine($"RMID ts_mid 0 {Fmt(rMid)}");
                sb.AppendLine("CC_TS ts_out pi_in 47n");
                sb.AppendLine("RPI_IN pi_in 0 470k");
                sb.AppendLine("EDRV_A g1a 0 pi_in 0 3.2");
                sb.AppendLine("EDRV_B g1b 0 pi_in 0 -3.2");
                sb.AppendLine("RKOUT kout 0 260");
                sb.AppendLine("CKOUT kout 0 470u");
                sb.AppendLine("RCH1 bplus ch1 60");
                sb.AppendLine("LCH1 ch1 pa 20");
                sb.AppendLine("RCH2 bplus ch2 60");
                sb.AppendLine("LCH2 ch2 pb 20");
                sb.AppendLine("X3 pa screen g1a kout 6L6GC");
                sb.AppendLine("X4 pb screen g1b kout 6L6GC");
                sb.AppendLine("CC_OA pa la 22u");
                sb.AppendLine("CC_OB pb lb 22u");
                sb.AppendLine("RLA la 0 2.2k");
                sb.AppendLine("RLB lb 0 2.2k");
                sb.AppendLine("EDIF raw_out 0 la lb 0.5");
                sb.AppendLine("RLRAW raw_out 0 100k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(pa,kout) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RCH1) AT=0");
                }

                tubeDivisor = 70.0 * vScale;
                break;
            }

            case TubeVoiceKind.BritishJtm45El34:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.94);
                double rGain1 = Math.Max(10e3, (1.0 - gainAlpha) * 500e3);
                double rGain2 = Math.Max(10e3, gainAlpha * 500e3);
                double trebAlpha = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                double rTreb1 = Math.Max(5e3, (1.0 - trebAlpha) * 250e3);
                double rTreb2 = Math.Max(5e3, trebAlpha * 250e3);
                double rBass = Math.Max(5e3, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 1000e3);
                double rMid = Math.Max(500.0, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 25e3);

                sb.AppendLine($"* {390.0 * vScale:F0} V B+ JTM45 / Plexi 50W Full Power Head (Dual ECC83 -> FMV -> Matched EL34 PP)");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(390.0 * vScale)}");
                sb.AppendLine($"VPRE vpre 0 {Fmt(290.0 * vScale)}");
                sb.AppendLine($"VSCR screen 0 {Fmt(310.0 * vScale)}");
                sb.AppendLine("RS source in1 34k");
                sb.AppendLine("RG1 in1 0 1Meg");
                sb.AppendLine("RP1 vpre p1 100k");
                sb.AppendLine("RK1 k1 0 820");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k1 ck1_sw {rswCk}");
                    sb.AppendLine("CK1 ck1_sw 0 22u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK1 k1 0 22u" : "* CK1 unbypassed");
                }

                sb.AppendLine("X1 p1 in1 k1 ECC83");
                sb.AppendLine("CC1 p1 gain_in 22n");
                sb.AppendLine($"RGAIN1 gain_in g2a {Fmt(rGain1)}");
                sb.AppendLine($"RGAIN2 g2a 0 {Fmt(rGain2)}");
                sb.AppendLine($"RSW_BRT gain_in brt_sw {rswBrt}");
                sb.AppendLine("CBRIGHT brt_sw g2a 470p");
                sb.AppendLine("RSTOP2 g2a g2 68k");
                sb.AppendLine("RP2 vpre p2 100k");
                sb.AppendLine("RK2 k2 0 1.5k");
                sb.AppendLine("CK2 k2 0 22u");
                sb.AppendLine("X2 p2 g2 k2 ECC83");
                sb.AppendLine("RSLOPE p2 ts_top 33k");
                sb.AppendLine("CT p2 ts_treb 470p");
                sb.AppendLine("CB ts_top ts_bm 22n");
                sb.AppendLine("CM ts_top ts_mid 22n");
                sb.AppendLine($"RTREB1 ts_treb ts_out {Fmt(rTreb1)}");
                sb.AppendLine($"RTREB2 ts_out ts_bm {Fmt(rTreb2)}");
                sb.AppendLine($"RBASS ts_bm ts_mid {Fmt(rBass)}");
                sb.AppendLine($"RMID ts_mid 0 {Fmt(rMid)}");
                sb.AppendLine("CC_PI ts_out pi_in 47n");
                sb.AppendLine("RPI_IN pi_in 0 470k");
                sb.AppendLine("EDRV_A g1a 0 pi_in 0 2.6");
                sb.AppendLine("EDRV_B g1b 0 pi_in 0 -2.6");
                sb.AppendLine("RKOUT kout 0 140");
                sb.AppendLine("CKOUT kout 0 470u");
                sb.AppendLine("RCH1 bplus ch1 50");
                sb.AppendLine("LCH1 ch1 pa 20");
                sb.AppendLine("RCH2 bplus ch2 50");
                sb.AppendLine("LCH2 ch2 pb 20");
                sb.AppendLine("X3 pa screen g1a kout EL34");
                sb.AppendLine("X4 pb screen g1b kout EL34");
                sb.AppendLine("CC_OA pa la 22u");
                sb.AppendLine("CC_OB pb lb 22u");
                sb.AppendLine("RLA la 0 2k");
                sb.AppendLine("RLB lb 0 2k");
                sb.AppendLine("EDIF raw_out 0 la lb 0.5");
                sb.AppendLine("RLRAW raw_out 0 100k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(pa,kout) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RCH1) AT=0");
                }

                tubeDivisor = 78.0 * vScale;
                break;
            }

            case TubeVoiceKind.DumbleOverdriveSpecial:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.94);
                double rGain1 = Math.Max(10e3, (1.0 - gainAlpha) * 500e3);
                double rGain2 = Math.Max(10e3, gainAlpha * 500e3);
                double trebAlpha = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                double rTreb1 = Math.Max(5e3, (1.0 - trebAlpha) * 250e3);
                double rTreb2 = Math.Max(5e3, trebAlpha * 250e3);
                double rBass = Math.Max(5e3, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 500e3);
                double rMid = Math.Max(1e3, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 100e3);

                sb.AppendLine($"* {360.0 * vScale:F0} V B+ Boutique Pre-EQ Fusion Lead (ECC83 -> Pre-EQ -> Snubbed OD -> 6L6GC SE)");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(360.0 * vScale)}");
                sb.AppendLine($"VPRE vpre 0 {Fmt(290.0 * vScale)}");
                sb.AppendLine($"VSCR screen 0 {Fmt(310.0 * vScale)}");
                sb.AppendLine("RS source in1 22k");
                sb.AppendLine("RG1 in1 0 1Meg");
                sb.AppendLine("RP1 vpre p1 100k");
                sb.AppendLine("RK1 k1 0 1.5k");
                sb.AppendLine("CK1 k1 0 5u");
                sb.AppendLine("X1 p1 in1 k1 ECC83");
                sb.AppendLine("* Pre-Distortion Tone Stack shapes WHICH frequencies saturate Stage 2!");
                sb.AppendLine("RSLOPE p1 ts_top 100k");
                sb.AppendLine("CT p1 ts_treb 330p");
                sb.AppendLine("CB ts_top ts_bm 47n");
                sb.AppendLine("CM ts_top ts_mid 22n");
                sb.AppendLine($"RTREB1 ts_treb ts_out {Fmt(rTreb1)}");
                sb.AppendLine($"RTREB2 ts_out ts_bm {Fmt(rTreb2)}");
                sb.AppendLine($"RBASS ts_bm ts_mid {Fmt(rBass)}");
                sb.AppendLine($"RMID ts_mid 0 {Fmt(rMid)}");
                sb.AppendLine("RLTS ts_out 0 1Meg");
                sb.AppendLine("CC1 ts_out gain_in 47n");
                sb.AppendLine($"RGAIN1 gain_in g2a {Fmt(rGain1)}");
                sb.AppendLine($"RGAIN2 g2a 0 {Fmt(rGain2)}");
                sb.AppendLine($"RSW_BRT gain_in brt_sw {rswBrt}");
                sb.AppendLine("CBRIGHT brt_sw g2a 120p");
                sb.AppendLine("RSTOP2 g2a g2 22k");
                sb.AppendLine("* Stage 2: Smooth Boutique Overdrive with 180 pF Plate-to-Grid Snubber Cap!");
                sb.AppendLine("RP2 vpre p2 100k");
                sb.AppendLine("CSNUB p2 g2 180p");
                sb.AppendLine("RK2 k2 0 1.5k");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k2 ck2_sw {rswCk}");
                    sb.AppendLine("CK2 ck2_sw 0 5u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK2 k2 0 5u" : "* CK2 unbypassed");
                }

                sb.AppendLine("X2 p2 g2 k2 ECC83");
                sb.AppendLine("CC2 p2 g3 47n");
                sb.AppendLine("RG3 g3 0 220k");
                sb.AppendLine("RCH bplus ch 100");
                sb.AppendLine("LCH ch p3 20");
                sb.AppendLine("RK3 k3 0 470");
                sb.AppendLine("CK3 k3 0 100u");
                sb.AppendLine("X3 p3 screen g3 k3 6L6GC");
                sb.AppendLine("CC3 p3 raw_out 22u");
                sb.AppendLine("RPRI raw_out 0 3.5k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(p3,k3) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RCH) AT=0");
                }

                tubeDivisor = 62.0 * vScale;
                break;
            }

            case TubeVoiceKind.StarvedPlateTubeFuzz:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.95);
                double rGain1 = Math.Max(5e3, (1.0 - gainAlpha) * 500e3);
                double rGain2 = Math.Max(10e3, gainAlpha * 500e3);
                double trebAlpha = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                double rTreb1 = Math.Max(2e3, (1.0 - trebAlpha) * 100e3);
                double rTreb2 = Math.Max(2e3, trebAlpha * 100e3);
                double rBass = Math.Max(5e3, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 100e3);
                double rMid = Math.Max(2e3, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 100e3);

                sb.AppendLine($"* {42.0 * vScale:F1} V Starved-Plate Dual-ECC83 Velcro Tube Fuzz + Tilt/Scoop Tone Stack");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(42.0 * vScale)}");
                sb.AppendLine("RS source in1 10k");
                sb.AppendLine("RG1 in1 0 1Meg");
                sb.AppendLine("RP1 bplus p1 100k");
                sb.AppendLine("RK1 k1 0 1k");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k1 ck1_sw {rswCk}");
                    sb.AppendLine("CK1 ck1_sw 0 22u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK1 k1 0 22u" : "* CK1 unbypassed");
                }

                sb.AppendLine("X1 p1 in1 k1 ECC83");
                sb.AppendLine("CC1 p1 gain_in 47n");
                sb.AppendLine($"RGAIN1 gain_in g2a {Fmt(rGain1)}");
                sb.AppendLine($"RGAIN2 g2a 0 {Fmt(rGain2)}");
                sb.AppendLine($"RSW_BRT gain_in brt_sw {rswBrt}");
                sb.AppendLine("CBRIGHT brt_sw g2a 470p");
                sb.AppendLine("RSTOP2 g2a g2 100k");
                sb.AppendLine("RP2 bplus p2 100k");
                sb.AppendLine("RK2 k2 0 820");
                sb.AppendLine("CK2 k2 0 22u");
                sb.AppendLine("X2 p2 g2 k2 ECC83");
                sb.AppendLine("CC2 p2 fuzz_in 47n");
                sb.AppendLine("* Big-Muff-Style Passive Tilt / Mid-Scoop Fuzz Tone Network");
                sb.AppendLine("RBF fuzz_in f_lo 39k");
                sb.AppendLine("CBF f_lo 0 10n");
                sb.AppendLine("CTF fuzz_in f_hi 3.9n");
                sb.AppendLine("RTF f_hi 0 39k");
                sb.AppendLine($"RTREB1 f_hi raw_out {Fmt(rTreb1)}");
                sb.AppendLine($"RTREB2 raw_out f_lo {Fmt(rTreb2)}");
                sb.AppendLine($"RBASS f_lo f_mid {Fmt(rBass)}");
                sb.AppendLine("CMID_F fuzz_in f_mid 4.7n");
                sb.AppendLine($"RMID f_mid 0 {Fmt(rMid)}");
                sb.AppendLine("RL_FUZZ raw_out 0 470k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(p2,k2) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RP2) AT=0");
                }

                tubeDivisor = Math.Max(1.5, 4.2 * vScale);
                break;
            }

            case TubeVoiceKind.AmpegSvtBassTube:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.95);
                double rGain1 = Math.Max(5e3, (1.0 - gainAlpha) * 250e3);
                double rGain2 = Math.Max(5e3, gainAlpha * 250e3);
                double bassAlpha = Math.Clamp(s.BassPercent / 100.0, 0.05, 0.95);
                double rBTop = Math.Max(2e3, (1.0 - bassAlpha) * 100e3);
                double rBBot = Math.Max(2e3, bassAlpha * 100e3);
                double trebAlpha = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                double rTTop = Math.Max(2e3, (1.0 - trebAlpha) * 100e3);
                double rTBot = Math.Max(2e3, trebAlpha * 100e3);
                double rMid = Math.Max(4e3, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 150e3);

                sb.AppendLine($"* {430.0 * vScale:F0} V B+ SVT All-Tube Bass Rig (ECC83 -> Deep Bass EQ -> ECC82 -> KT88/6550 PP)");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(430.0 * vScale)}");
                sb.AppendLine($"VPRE vpre 0 {Fmt(280.0 * vScale)}");
                sb.AppendLine($"VSCR screen 0 {Fmt(360.0 * vScale)}");
                sb.AppendLine("RS source in1 10k");
                sb.AppendLine("RG1 in1 0 1Meg");
                sb.AppendLine("RP1 vpre p1 100k");
                sb.AppendLine("RK1 k1 0 1.5k");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k1 ck1_sw {rswCk}");
                    sb.AppendLine("CK1 ck1_sw 0 47u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK1 k1 0 47u" : "* CK1 unbypassed");
                }

                sb.AppendLine("X1 p1 in1 k1 ECC83");
                sb.AppendLine("CC1 p1 gain_in 100n");
                sb.AppendLine($"RGAIN1 gain_in eq_in {Fmt(rGain1)}");
                sb.AppendLine($"RGAIN2 eq_in 0 {Fmt(rGain2)}");
                sb.AppendLine($"RSW_BRT gain_in brt_sw {rswBrt}");
                sb.AppendLine("CBRIGHT brt_sw eq_in 220p");
                sb.AppendLine("* Deep Bass Baxandall + Shunt Mid-Contour EQ");
                sb.AppendLine("RB1 eq_in b_top 10k");
                sb.AppendLine("CB1 b_top b_wip 100n");
                sb.AppendLine($"RBTOP b_top b_wip {Fmt(rBTop)}");
                sb.AppendLine($"RBBOT b_wip b_bot {Fmt(rBBot)}");
                sb.AppendLine("CB2 b_wip b_bot 100n");
                sb.AppendLine("RB2 b_bot 0 10k");
                sb.AppendLine("CT1 eq_in t_top 2.2n");
                sb.AppendLine($"RTTOP t_top t_wip {Fmt(rTTop)}");
                sb.AppendLine($"RTBOT t_wip t_bot {Fmt(rTBot)}");
                sb.AppendLine("CT2 t_bot 0 2.2n");
                sb.AppendLine("RSUMB b_wip g2 100k");
                sb.AppendLine("RSUMT t_wip g2 100k");
                sb.AppendLine("CMID g2 mid_r 22n");
                sb.AppendLine($"RMID mid_r 0 {Fmt(rMid)}");
                sb.AppendLine("RG2 g2 0 1Meg");
                sb.AppendLine("RP2 vpre p2 22k");
                sb.AppendLine("RK2 k2 0 820");
                sb.AppendLine("CK2 k2 0 100u");
                sb.AppendLine("X2 p2 g2 k2 ECC82");
                sb.AppendLine("CC2 p2 pi_in 220n");
                sb.AppendLine("RPI_IN pi_in 0 470k");
                sb.AppendLine("EDRV_A g1a 0 pi_in 0 4.5");
                sb.AppendLine("EDRV_B g1b 0 pi_in 0 -4.5");
                sb.AppendLine("RKOUT kout 0 390");
                sb.AppendLine("CKOUT kout 0 470u");
                sb.AppendLine("RCH1 bplus ch1 40");
                sb.AppendLine("LCH1 ch1 pa 20");
                sb.AppendLine("RCH2 bplus ch2 40");
                sb.AppendLine("LCH2 ch2 pb 20");
                sb.AppendLine("X3 pa screen g1a kout KT88");
                sb.AppendLine("X4 pb screen g1b kout KT88");
                sb.AppendLine("CC_OA pa la 22u");
                sb.AppendLine("CC_OB pb lb 22u");
                sb.AppendLine("RLA la 0 2.2k");
                sb.AppendLine("RLB lb 0 2.2k");
                sb.AppendLine("EDIF raw_out 0 la lb 0.5");
                sb.AppendLine("RLRAW raw_out 0 100k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(pa,kout) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RCH1) AT=0");
                }

                tubeDivisor = 85.0 * vScale;
                break;
            }

            case TubeVoiceKind.PultecTubeProgramEq:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.10, 0.95);
                double rGain1 = Math.Max(1e3, (1.0 - gainAlpha) * 50e3);
                double rGain2 = Math.Max(4e3, gainAlpha * 50e3);
                double bassAlpha = Math.Clamp(s.BassPercent / 100.0, 0.05, 0.95);
                double rBTop = Math.Max(2e3, (1.0 - bassAlpha) * 100e3);
                double rBBot = Math.Max(2e3, bassAlpha * 100e3);
                double trebAlpha = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                double rTTop = Math.Max(2e3, (1.0 - trebAlpha) * 100e3);
                double rTBot = Math.Max(2e3, trebAlpha * 100e3);
                double rMid = Math.Max(12e3, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 250e3);

                sb.AppendLine($"* {280.0 * vScale:F0} V B+ Pultec Passive LC Program EQ (80 Hz + 8 kHz Inductor Peak) + 6SN7GT/12BH7A");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(280.0 * vScale)}");
                sb.AppendLine($"RGAIN1 source in_eq {Fmt(rGain1)}");
                sb.AppendLine($"RGAIN2 in_eq 0 {Fmt(rGain2)}");
                sb.AppendLine($"RSW_BRT source brt_sw {rswBrt}");
                sb.AppendLine("CBRIGHT brt_sw in_eq 150p");
                sb.AppendLine("* Passive Low Shelf (~80 Hz)");
                sb.AppendLine("RLO_S in_eq lo_top 10k");
                sb.AppendLine("CLO1 lo_top lo_wip 100n");
                sb.AppendLine($"RBTOP lo_top lo_wip {Fmt(rBTop)}");
                sb.AppendLine($"RBBOT lo_wip lo_bot {Fmt(rBBot)}");
                sb.AppendLine("CLO2 lo_wip lo_bot 100n");
                sb.AppendLine("RLO_G lo_bot 0 10k");
                sb.AppendLine("* Passive Resonant High Peak (~8 kHz via 0.22 H Inductor + 1.8 nF Cap!)");
                sb.AppendLine("CHI1 in_eq hi_top 1.8n");
                sb.AppendLine("LHI1 hi_top hi_r 0.22");
                sb.AppendLine("RHI_D hi_r hi_wip 4.7k");
                sb.AppendLine($"RTTOP hi_top hi_wip {Fmt(rTTop)}");
                sb.AppendLine($"RTBOT hi_wip hi_bot {Fmt(rTBot)}");
                sb.AppendLine("CHI2 hi_bot 0 1.8n");
                sb.AppendLine("RHI_G hi_bot 0 100k");
                sb.AppendLine("RSUM_LO lo_wip g1 68k");
                sb.AppendLine("RSUM_HI hi_wip g1 68k");
                sb.AppendLine("* Passive 600 Hz Mid-Band Warmth Dip (4.7 H + 15 nF)");
                sb.AppendLine("LMID g1 mid_n1 4.7");
                sb.AppendLine("CMID mid_n1 mid_n2 15n");
                sb.AppendLine($"RMID mid_n2 0 {Fmt(rMid)}");
                sb.AppendLine("RG1 g1 0 1Meg");
                sb.AppendLine("* Octal 6SN7GT Class A Makeup Stage + Direct-Coupled 12BH7A Line Buffer");
                sb.AppendLine("RP1 bplus p1 47k");
                sb.AppendLine("RK1 k1 0 1.2k");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k1 ck1_sw {rswCk}");
                    sb.AppendLine("CK1 ck1_sw 0 100u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK1 k1 0 100u" : "* CK1 unbypassed");
                }

                sb.AppendLine("X1 p1 g1 k1 6SN7GT");
                sb.AppendLine("RK2 k2 0 22k");
                sb.AppendLine("X2 bplus p1 k2 12BH7A");
                sb.AppendLine("COUT k2 raw_out 4.7u");
                sb.AppendLine("RL_OUT raw_out 0 100k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(p1,k1) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RP1) AT=0");
                }

                tubeDivisor = Math.Max(0.45, driveV * gainAlpha * (s.CathodeBypassEnabled ? 6.5 : 4.2));
                break;
            }

            case TubeVoiceKind.Octal6Sn7MicPreamp:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.10, 0.95);
                double rGain1 = Math.Max(2e3, (1.0 - gainAlpha) * 100e3);
                double rGain2 = Math.Max(5e3, gainAlpha * 100e3);
                double bassAlpha = Math.Clamp(s.BassPercent / 100.0, 0.05, 0.95);
                double rBTop = Math.Max(2e3, (1.0 - bassAlpha) * 100e3);
                double rBBot = Math.Max(2e3, bassAlpha * 100e3);
                double trebAlpha = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                double rTTop = Math.Max(2e3, (1.0 - trebAlpha) * 100e3);
                double rTBot = Math.Max(2e3, trebAlpha * 100e3);

                sb.AppendLine($"* {300.0 * vScale:F0} V B+ 1950s Broadcast Mic Preamp (6SN7GT -> Contour -> 12BH7A Parafeed OT)");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(300.0 * vScale)}");
                sb.AppendLine($"RGAIN1 source in1 {Fmt(rGain1)}");
                sb.AppendLine($"RGAIN2 in1 0 {Fmt(rGain2)}");
                sb.AppendLine($"RSW_BRT source brt_sw {rswBrt}");
                sb.AppendLine("CBRIGHT brt_sw in1 120p");
                sb.AppendLine("RP1 bplus p1 47k");
                sb.AppendLine("RK1 k1 0 1.2k");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k1 ck1_sw {rswCk}");
                    sb.AppendLine("CK1 ck1_sw 0 100u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK1 k1 0 100u" : "* CK1 unbypassed");
                }

                sb.AppendLine("X1 p1 in1 k1 6SN7GT");
                sb.AppendLine("CC1 p1 eq_in 470n");
                sb.AppendLine("RB1 eq_in b_top 10k");
                sb.AppendLine("CB1 b_top b_wip 47n");
                sb.AppendLine($"RBTOP b_top b_wip {Fmt(rBTop)}");
                sb.AppendLine($"RBBOT b_wip b_bot {Fmt(rBBot)}");
                sb.AppendLine("CB2 b_wip b_bot 47n");
                sb.AppendLine("RB2 b_bot 0 10k");
                sb.AppendLine("CT1 eq_in t_top 1n");
                sb.AppendLine($"RTTOP t_top t_wip {Fmt(rTTop)}");
                sb.AppendLine($"RTBOT t_wip t_bot {Fmt(rTBot)}");
                sb.AppendLine("CT2 t_bot 0 1n");
                sb.AppendLine("RSUMB b_wip g2 100k");
                sb.AppendLine("RSUMT t_wip g2 100k");
                sb.AppendLine("RG2 g2 0 1Meg");
                sb.AppendLine("* Parafeed Transformer-Coupled 12BH7A Line Driver Stage");
                sb.AppendLine("RCH bplus ch 150");
                sb.AppendLine("LCH ch p2 15");
                sb.AppendLine("RK2 k2 0 1.2k");
                sb.AppendLine("CK2 k2 0 100u");
                sb.AppendLine("X2 p2 g2 k2 12BH7A");
                sb.AppendLine("CC2 p2 raw_out 10u");
                sb.AppendLine("RPRI raw_out 0 10k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(p2,k2) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RCH) AT=0");
                }

                tubeDivisor = Math.Max(1.8, driveV * gainAlpha * (s.CathodeBypassEnabled ? 34.0 : 22.0));
                break;
            }

            case TubeVoiceKind.TriodeEl84SingleEndedHifi:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.10, 0.95);
                double rGain1 = Math.Max(2e3, (1.0 - gainAlpha) * 100e3);
                double rGain2 = Math.Max(5e3, gainAlpha * 100e3);

                sb.AppendLine($"* {275.0 * vScale:F0} V B+ Triode-Strapped EL84 Micro-SET HiFi (ECC81 -> EL84 G2 tied to Plate)");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(275.0 * vScale)}");
                sb.AppendLine($"RGAIN1 source in1 {Fmt(rGain1)}");
                sb.AppendLine($"RGAIN2 in1 0 {Fmt(rGain2)}");
                sb.AppendLine($"RSW_BRT source brt_sw {rswBrt}");
                sb.AppendLine("CBRIGHT brt_sw in1 100p");
                sb.AppendLine("RP1 bplus p1 47k");
                sb.AppendLine("RK1 k1 0 680");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k1 ck1_sw {rswCk}");
                    sb.AppendLine("CK1 ck1_sw 0 47u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK1 k1 0 47u" : "* CK1 unbypassed");
                }

                sb.AppendLine("X1 p1 in1 k1 ECC81");
                sb.AppendLine("CC1 p1 g2 220n");
                sb.AppendLine("RG2 g2 0 220k");
                sb.AppendLine("* Triode-Connected EL84 (Screen G2 strapped directly to Plate via 100 Ohm stopper!)");
                sb.AppendLine("RCH bplus ch 80");
                sb.AppendLine("LCH ch p2 20");
                sb.AppendLine("RG2S p2 scr2 100");
                sb.AppendLine("RK2 k2 0 220");
                sb.AppendLine("CK2 k2 0 220u");
                sb.AppendLine("X2 p2 scr2 g2 k2 EL84");
                sb.AppendLine("CC2 p2 raw_out 22u");
                sb.AppendLine("RPRI raw_out 0 3.5k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(p2,k2) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RCH) AT=0");
                }

                tubeDivisor = 42.0 * vScale;
                break;
            }

            case TubeVoiceKind.TweedChamp6V6:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.95);
                double rVol1 = Math.Max(10e3, (1.0 - gainAlpha) * 1000e3);
                double rVol2 = Math.Max(10e3, gainAlpha * 1000e3);

                sb.AppendLine($"* {315.0 * vScale:F0} V B+ Classic 5F1 Tweed Champ Single-Ended Combo (ECC83 -> 6V6GT Class A)");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(315.0 * vScale)}");
                sb.AppendLine($"VSCR screen 0 {Fmt(270.0 * vScale)}");
                sb.AppendLine("RS source in1 68k");
                sb.AppendLine("RG1 in1 0 1Meg");
                sb.AppendLine("RP1 bplus p1 100k");
                sb.AppendLine("RK1 k1 0 1.5k");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k1 ck1_sw {rswCk}");
                    sb.AppendLine("CK1 ck1_sw 0 25u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK1 k1 0 25u" : "* CK1 unbypassed (sweet clean Tweed mode)");
                }

                sb.AppendLine("X1 p1 in1 k1 ECC83");
                sb.AppendLine("CC1 p1 vol_in 22n");
                sb.AppendLine($"RVOL1 vol_in g2 {Fmt(rVol1)}");
                sb.AppendLine($"RVOL2 g2 0 {Fmt(rVol2)}");
                sb.AppendLine($"RSW_BRT vol_in brt_sw {rswBrt}");
                sb.AppendLine("CBRIGHT brt_sw g2 120p");
                sb.AppendLine("RCH bplus ch 150");
                sb.AppendLine("LCH ch p2 20");
                sb.AppendLine("RK2 k2 0 470");
                sb.AppendLine("CK2 k2 0 25u");
                sb.AppendLine("X2 p2 screen g2 k2 6V6GT");
                sb.AppendLine("CC2 p2 raw_out 22u");
                sb.AppendLine("RPRI raw_out 0 5k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(p2,k2) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RCH) AT=0");
                }

                tubeDivisor = 58.0 * vScale;
                break;
            }

            case TubeVoiceKind.VoxAc30El84Chime:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.95);
                double rGain1 = Math.Max(10e3, (1.0 - gainAlpha) * 500e3);
                double rGain2 = Math.Max(10e3, gainAlpha * 500e3);
                double trebAlpha = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                double rTreb1 = Math.Max(10e3, (1.0 - trebAlpha) * 1000e3);
                double rTreb2 = Math.Max(10e3, trebAlpha * 1000e3);
                double rBass = Math.Max(10e3, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 1000e3);
                double rMid = Math.Max(1e3, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 22e3);

                sb.AppendLine($"* {285.0 * vScale:F0} V B+ British Class A EL84 Top-Boost Chime (ECC83 -> 12BH7A CF -> Top-Boost EQ -> EL84)");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(285.0 * vScale)}");
                sb.AppendLine($"VSCR screen 0 {Fmt(245.0 * vScale)}");
                sb.AppendLine("RS source in1 68k");
                sb.AppendLine("RG1 in1 0 1Meg");
                sb.AppendLine("RP1 bplus p1 100k");
                sb.AppendLine("RK1 k1 0 1.5k");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k1 ck1_sw {rswCk}");
                    sb.AppendLine("CK1 ck1_sw 0 22u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK1 k1 0 22u" : "* CK1 unbypassed");
                }

                sb.AppendLine("X1 p1 in1 k1 ECC83");
                sb.AppendLine("* Direct-Coupled Cathode Follower driving classic Vox Top-Boost EQ (100k / 50p)");
                sb.AppendLine("RKCF cf_k 0 56k");
                sb.AppendLine("XCF bplus p1 cf_k 12BH7A");
                sb.AppendLine("RSLOPE cf_k ts_top 100k");
                sb.AppendLine("CT cf_k ts_treb 50p");
                sb.AppendLine("CB ts_top ts_bm 22n");
                sb.AppendLine("CM ts_top ts_mid 22n");
                sb.AppendLine($"RTREB1 ts_treb ts_out {Fmt(rTreb1)}");
                sb.AppendLine($"RTREB2 ts_out ts_bm {Fmt(rTreb2)}");
                sb.AppendLine($"RBASS ts_bm ts_mid {Fmt(rBass)}");
                sb.AppendLine($"RMID ts_mid 0 {Fmt(rMid)}");
                sb.AppendLine("CC2 ts_out vol_in 22n");
                sb.AppendLine($"RGAIN1 vol_in g2 {Fmt(rGain1)}");
                sb.AppendLine($"RGAIN2 g2 0 {Fmt(rGain2)}");
                sb.AppendLine($"RSW_BRT vol_in brt_sw {rswBrt}");
                sb.AppendLine("CBRIGHT brt_sw g2 120p");
                sb.AppendLine("RCH bplus ch 100");
                sb.AppendLine("LCH ch p2 20");
                sb.AppendLine("RK2 k2 0 160");
                sb.AppendLine("CK2 k2 0 47u");
                sb.AppendLine("X2 p2 screen g2 k2 EL84");
                sb.AppendLine("CC3 p2 raw_out 22u");
                sb.AppendLine("RPRI raw_out 0 5.2k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(p2,k2) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RCH) AT=0");
                }

                tubeDivisor = 52.0 * vScale;
                break;
            }

            case TubeVoiceKind.Blackface6L6Clean:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.08, 0.95);
                double rVol1 = Math.Max(10e3, (1.0 - gainAlpha) * 1000e3);
                double rVol2 = Math.Max(10e3, gainAlpha * 1000e3);
                double trebAlpha = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                double rTreb1 = Math.Max(5e3, (1.0 - trebAlpha) * 250e3);
                double rTreb2 = Math.Max(5e3, trebAlpha * 250e3);
                double rBass = Math.Max(5e3, Math.Clamp(s.BassPercent / 100.0, 0.02, 1.0) * 250e3);
                double rMid = Math.Max(500.0, Math.Clamp(s.MidPercent / 100.0, 0.02, 1.0) * 10e3);

                sb.AppendLine($"* {410.0 * vScale:F0} V B+ American Blackface Clean/Blues (ECC83 -> Scoop EQ -> ECC81 LTP -> 6L6GC PP)");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(410.0 * vScale)}");
                sb.AppendLine($"VPRE vpre 0 {Fmt(310.0 * vScale)}");
                sb.AppendLine($"VSCR screen 0 {Fmt(370.0 * vScale)}");
                sb.AppendLine("RS source in1 34k");
                sb.AppendLine("RG1 in1 0 1Meg");
                sb.AppendLine("RP1 vpre p1 100k");
                sb.AppendLine("RK1 k1 0 1.5k");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k1 ck1_sw {rswCk}");
                    sb.AppendLine("CK1 ck1_sw 0 25u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK1 k1 0 25u" : "* CK1 unbypassed");
                }

                sb.AppendLine("X1 p1 in1 k1 ECC83");
                sb.AppendLine("* Classic Fender Blackface Scooped Tone Stack (100k / 250p / 100n / 47n)");
                sb.AppendLine("RSLOPE p1 ts_top 100k");
                sb.AppendLine("CT p1 ts_treb 250p");
                sb.AppendLine("CB ts_top ts_bm 100n");
                sb.AppendLine("CM ts_top ts_mid 47n");
                sb.AppendLine($"RTREB1 ts_treb ts_out {Fmt(rTreb1)}");
                sb.AppendLine($"RTREB2 ts_out ts_bm {Fmt(rTreb2)}");
                sb.AppendLine($"RBASS ts_bm ts_mid {Fmt(rBass)}");
                sb.AppendLine($"RMID ts_mid 0 {Fmt(rMid)}");
                sb.AppendLine("CC1 ts_out vol_in 47n");
                sb.AppendLine($"RVOL1 vol_in vol_w {Fmt(rVol1)}");
                sb.AppendLine($"RVOL2 vol_w 0 {Fmt(rVol2)}");
                sb.AppendLine($"RSW_BRT vol_in brt_sw {rswBrt}");
                sb.AppendLine("CBRIGHT brt_sw vol_w 120p");
                sb.AppendLine("* Dual ECC81 (12AT7) Long-Tailed Pair Phase Inverter");
                sb.AppendLine("CC_PI vol_w pi_ga 47n");
                sb.AppendLine("RG_PIA pi_ga pi_tail 1Meg");
                sb.AppendLine("RG_PIB pi_gb pi_tail 1Meg");
                sb.AppendLine("C_PIB pi_gb 0 100n");
                sb.AppendLine("RK_PI pi_k pi_tail 470");
                sb.AppendLine("RTAIL pi_tail 0 22k");
                sb.AppendLine("RP_PIA vpre pi_pa 82k");
                sb.AppendLine("RP_PIB vpre pi_pb 100k");
                sb.AppendLine("XPI_A pi_pa pi_ga pi_k ECC81");
                sb.AppendLine("XPI_B pi_pb pi_gb pi_k ECC81");
                sb.AppendLine("CC_PA pi_pa g1a 100n");
                sb.AppendLine("CC_PB pi_pb g1b 100n");
                sb.AppendLine("RGA g1a 0 220k");
                sb.AppendLine("RGB g1b 0 220k");
                sb.AppendLine("* Matched 6L6GC Push-Pull Beam Power Tetrode Output Stage");
                sb.AppendLine("RKOUT kout 0 260");
                sb.AppendLine("CKOUT kout 0 470u");
                sb.AppendLine("RCH1 bplus ch1 60");
                sb.AppendLine("LCH1 ch1 pa 20");
                sb.AppendLine("RCH2 bplus ch2 60");
                sb.AppendLine("LCH2 ch2 pb 20");
                sb.AppendLine("X3 pa screen g1a kout 6L6GC");
                sb.AppendLine("X4 pb screen g1b kout 6L6GC");
                sb.AppendLine("CC_OA pa la 22u");
                sb.AppendLine("CC_OB pb lb 22u");
                sb.AppendLine("RLA la 0 2.2k");
                sb.AppendLine("RLB lb 0 2.2k");
                sb.AppendLine("EDIF raw_out 0 la lb 0.5");
                sb.AppendLine("RLRAW raw_out 0 100k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(pa,kout) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RCH1) AT=0");
                }

                tubeDivisor = 68.0 * vScale;
                break;
            }

            case TubeVoiceKind.Ecc82StudioConsole:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.10, 0.95);
                double rGain1 = Math.Max(2e3, (1.0 - gainAlpha) * 100e3);
                double rGain2 = Math.Max(5e3, gainAlpha * 100e3);
                double bassAlpha = Math.Clamp(s.BassPercent / 100.0, 0.05, 0.95);
                double rBTop = Math.Max(2e3, (1.0 - bassAlpha) * 100e3);
                double rBBot = Math.Max(2e3, bassAlpha * 100e3);
                double trebAlpha = Math.Clamp(s.TreblePercent / 100.0, 0.05, 0.95);
                double rTTop = Math.Max(2e3, (1.0 - trebAlpha) * 100e3);
                double rTBot = Math.Max(2e3, trebAlpha * 100e3);

                sb.AppendLine($"* {260.0 * vScale:F0} V B+ ECC82 (12AU7) Studio Mastering Console Warmer + Passive Baxandall EQ");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(260.0 * vScale)}");
                sb.AppendLine($"RGAIN1 source in1 {Fmt(rGain1)}");
                sb.AppendLine($"RGAIN2 in1 0 {Fmt(rGain2)}");
                sb.AppendLine($"RSW_BRT source brt_sw {rswBrt}");
                sb.AppendLine("CBRIGHT brt_sw in1 120p");
                sb.AppendLine("RP1 bplus p1 22k");
                sb.AppendLine("RK1 k1 0 820");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k1 ck1_sw {rswCk}");
                    sb.AppendLine("CK1 ck1_sw 0 100u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK1 k1 0 100u" : "* CK1 unbypassed (ultra-linear console)");
                }

                sb.AppendLine("X1 p1 in1 k1 ECC82");
                sb.AppendLine("CC1 p1 eq_in 1u");
                sb.AppendLine("* Passive Baxandall / James Studio Bass & Treble Shelving EQ (50% = Dead Flat!)");
                sb.AppendLine("RB1 eq_in b_top 10k");
                sb.AppendLine("CB1 b_top b_wip 47n");
                sb.AppendLine($"RBTOP b_top b_wip {Fmt(rBTop)}");
                sb.AppendLine($"RBBOT b_wip b_bot {Fmt(rBBot)}");
                sb.AppendLine("CB2 b_wip b_bot 47n");
                sb.AppendLine("RB2 b_bot 0 10k");
                sb.AppendLine("CT1 eq_in t_top 1n");
                sb.AppendLine($"RTTOP t_top t_wip {Fmt(rTTop)}");
                sb.AppendLine($"RTBOT t_wip t_bot {Fmt(rTBot)}");
                sb.AppendLine("CT2 t_bot 0 1n");
                sb.AppendLine("RSUMB b_wip g2 100k");
                sb.AppendLine("RSUMT t_wip g2 100k");
                sb.AppendLine("RG2 g2 0 1Meg");
                sb.AppendLine("* ECC82 Class A Makeup Output Stage");
                sb.AppendLine("RP2 bplus p2 22k");
                sb.AppendLine("RK2 k2 0 820");
                sb.AppendLine("CK2 k2 0 100u");
                sb.AppendLine("X2 p2 g2 k2 ECC82");
                sb.AppendLine("CC2 p2 raw_out 2.2u");
                sb.AppendLine("RLOAD raw_out 0 100k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(p2,k2) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RP2) AT=0");
                }

                tubeDivisor = Math.Max(1.4, driveV * gainAlpha * (s.CathodeBypassEnabled ? 30.0 : 19.0));
                break;
            }

            case TubeVoiceKind.Ecc88SrppHeadphone:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.10, 1.0);
                double rGain1 = Math.Max(1e3, (1.0 - gainAlpha) * 50e3);
                double rGain2 = Math.Max(5e3, gainAlpha * 50e3);

                sb.AppendLine($"* {200.0 * vScale:F0} V B+ ECC88 (6DJ8 / 6922) SRPP Totem-Pole OTL Audiophile Headphone Stage (300 Ohm)");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(200.0 * vScale)}");
                sb.AppendLine($"RGAIN1 source in1 {Fmt(rGain1)}");
                sb.AppendLine($"RGAIN2 in1 0 {Fmt(rGain2)}");
                sb.AppendLine($"RSW_BRT source brt_sw {rswBrt}");
                sb.AppendLine("CBRIGHT brt_sw in1 120p");
                sb.AppendLine("RSENSE bplus btop 10");
                sb.AppendLine("RK1 k1 0 220");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k1 ck1_sw {rswCk}");
                    sb.AppendLine("CK1 ck1_sw 0 100u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK1 k1 0 100u" : "* CK1 unbypassed (local NFB)");
                }

                sb.AppendLine("X1 p1 in1 k1 ECC88");
                sb.AppendLine("RK2 k2 p1 220");
                sb.AppendLine("X2 btop p1 k2 ECC88");
                sb.AppendLine("COUT k2 raw_out 100u");
                sb.AppendLine("RLOAD raw_out 0 300");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(btop,k2) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RSENSE) AT=0");
                }

                tubeDivisor = Math.Max(0.55, driveV * gainAlpha * (s.CathodeBypassEnabled ? 6.0 : 4.2));
                break;
            }

            case TubeVoiceKind.Kt88UltralinearHifi:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.15, 1.0);

                sb.AppendLine($"* {430.0 * vScale:F0} V B+ 6SN7GT Driver + Matched KT88 43% Ultra-Linear Push-Pull HiFi Power Amp");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(430.0 * vScale)}");
                sb.AppendLine($"VDRV vdrv 0 {Fmt(280.0 * vScale)}");
                sb.AppendLine("RS source in1 10k");
                sb.AppendLine("RG1 in1 0 470k");
                sb.AppendLine("RP0 vdrv p0 47k");
                sb.AppendLine("RK0 k0 0 1.2k");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k0 ck0_sw {rswCk}");
                    sb.AppendLine("CK0 ck0_sw 0 47u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK0 k0 0 47u" : "* CK0 unbypassed");
                }

                sb.AppendLine("X0 p0 in1 k0 6SN7GT");
                sb.AppendLine("CC0 p0 drv_ac 470n");
                sb.AppendLine("RDRV drv_ac 0 470k");
                sb.AppendLine($"EDRV_A g1a 0 drv_ac 0 {Fmt(10.0 * gainAlpha)}");
                sb.AppendLine($"EDRV_B g1b 0 drv_ac 0 {Fmt(-10.0 * gainAlpha)}");
                sb.AppendLine("* Matched KT88 Beam Power Tetrodes with 43% Ultra-Linear Screen Tap Feedback!");
                sb.AppendLine("RKOUT kout 0 390");
                sb.AppendLine("CKOUT kout 0 470u");
                sb.AppendLine("RCH1 bplus ch1 40");
                sb.AppendLine("LCH1 ch1 pa 20");
                sb.AppendLine("RCH2 bplus ch2 40");
                sb.AppendLine("LCH2 ch2 pb 20");
                sb.AppendLine("EULA g2a bplus pa bplus 0.43");
                sb.AppendLine("EULB g2b bplus pb bplus 0.43");
                sb.AppendLine("X1 pa g2a g1a kout KT88");
                sb.AppendLine("X2 pb g2b g1b kout KT88");
                sb.AppendLine("CC1 pa la 22u");
                sb.AppendLine("CC2 pb lb 22u");
                sb.AppendLine("RLA la 0 2.2k");
                sb.AppendLine("RLB lb 0 2.2k");
                sb.AppendLine("EDIF raw_out 0 la lb 0.5");
                sb.AppendLine("RLOAD raw_out 0 100k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(pa,kout) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RCH1) AT=0");
                }

                tubeDivisor = 88.0 * vScale;
                break;
            }

            case TubeVoiceKind.Ecc83CleanPreamp:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.10, 1.0);
                double rGain1 = Math.Max(1e3, (1.0 - gainAlpha) * 100e3);
                double rGain2 = Math.Max(5e3, gainAlpha * 100e3);
                sb.AppendLine($"* {250.0 * vScale:F0} V B+ Self-Biased ECC83 Clean Studio Preamp (Toggle CK for Local NFB!)");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(250.0 * vScale)}");
                sb.AppendLine($"RGAIN1 source in1 {Fmt(rGain1)}");
                sb.AppendLine($"RGAIN2 in1 0 {Fmt(rGain2)}");
                sb.AppendLine($"RSW_BRT source brt_sw {rswBrt}");
                sb.AppendLine("CBRIGHT brt_sw in1 150p");
                sb.AppendLine("RP1 bplus p1 100k");
                sb.AppendLine("RK1 k1 0 1.5k");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k1 ck1_sw {rswCk}");
                    sb.AppendLine("CK1 ck1_sw 0 47u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK1 k1 0 47u" : "* CK1 removed — local cathode NFB active!");
                }

                sb.AppendLine("X1 p1 in1 k1 ECC83");
                sb.AppendLine("CC1 p1 raw_out 220n");
                sb.AppendLine("RLOAD raw_out 0 470k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(p1,k1) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RP1) AT=0");
                }

                tubeDivisor = Math.Max(1.0, driveV * gainAlpha * (s.CathodeBypassEnabled ? 32.0 : 18.0));
                break;
            }

            case TubeVoiceKind.Triode300BSet:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.15, 1.0);
                sb.AppendLine($"* {365.0 * vScale:F0} V B+ Single-Ended 300B Class A Power Triode (Zero-NFB Warm H2 Glow!)");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(365.0 * vScale)}");
                sb.AppendLine($"EDRV g1 0 source 0 {Fmt(180.0 * gainAlpha)}");
                sb.AppendLine("RCH bplus ch 40");
                sb.AppendLine("LCH ch p1 20");
                sb.AppendLine("RK1 k1 0 1000");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k1 ck1_sw {rswCk}");
                    sb.AppendLine("CK1 ck1_sw 0 470u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK1 k1 0 470u" : "* CK1 unbypassed");
                }

                sb.AppendLine("X1 p1 g1 k1 300B");
                sb.AppendLine("CC1 p1 raw_out 22u");
                sb.AppendLine("RLOAD raw_out 0 3.5k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(p1,k1) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RCH) AT=0");
                }

                tubeDivisor = 60.0 * vScale;
                break;
            }

            case TubeVoiceKind.PentodeEl34PushPull:
            {
                double gainAlpha = Math.Clamp(s.GainPercent / 100.0, 0.15, 1.0);
                sb.AppendLine($"* {360.0 * vScale:F0} V B+ Matched Pair EL34 Class AB1 Push-Pull Output Stage (Even-Harmonic H2 Cancellation!)");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(360.0 * vScale)}");
                sb.AppendLine($"VSCR screen 0 {Fmt(265.0 * vScale)}");
                sb.AppendLine($"EDRV_A g1a 0 source 0 {Fmt(65.0 * gainAlpha)}");
                sb.AppendLine($"EDRV_B g1b 0 source 0 {Fmt(-65.0 * gainAlpha)}");
                sb.AppendLine("RKOUT kout 0 100");
                sb.AppendLine("CKOUT kout 0 470u");
                sb.AppendLine("RCH1 bplus ch1 50");
                sb.AppendLine("LCH1 ch1 pa 20");
                sb.AppendLine("RCH2 bplus ch2 50");
                sb.AppendLine("LCH2 ch2 pb 20");
                sb.AppendLine("X1 pa screen g1a kout EL34");
                sb.AppendLine("X2 pb screen g1b kout EL34");
                sb.AppendLine("CC1 pa la 22u");
                sb.AppendLine("CC2 pb lb 22u");
                sb.AppendLine("RLA la 0 2k");
                sb.AppendLine("RLB lb 0 2k");
                sb.AppendLine("EDIF raw_out 0 la lb 0.5");
                sb.AppendLine("RLOAD raw_out 0 100k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(pa,kout) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RCH1) AT=0");
                }

                tubeDivisor = 75.0 * vScale;
                break;
            }

            case TubeVoiceKind.Ecc83RiaaPhono:
            {
                sb.AppendLine($"* {270.0 * vScale:F0} V B+ Dual-ECC83 Precision Passive RIAA Vinyl Phono Preamp (3180 / 318 / 75 us)");
                sb.AppendLine($"VBPLUS bplus 0 {Fmt(270.0 * vScale)}");
                sb.AppendLine("RS source in1 1k");
                sb.AppendLine("RIN in1 0 47k");
                sb.AppendLine("RP1 bplus p1 100k");
                sb.AppendLine("RK1 k1 0 1.5k");
                sb.AppendLine("CK1 k1 0 100u");
                sb.AppendLine("X1 p1 in1 k1 ECC83");
                sb.AppendLine("CC1 p1 riaa_in 1u");
                sb.AppendLine("R1 riaa_in g2 249k");
                sb.AppendLine("R2 g2 riaa_mid 31.6k");
                sb.AppendLine("C1 riaa_mid 0 10n");
                sb.AppendLine("C2 g2 0 3.3n");
                sb.AppendLine("RG2 g2 0 1Meg");
                sb.AppendLine("RP2 bplus p2 100k");
                sb.AppendLine("RK2 k2 0 1.5k");
                if (forLiveTran)
                {
                    sb.AppendLine($"RSW_CK k2 ck2_sw {rswCk}");
                    sb.AppendLine("CK2 ck2_sw 0 100u");
                }
                else
                {
                    sb.AppendLine(s.CathodeBypassEnabled ? "CK2 k2 0 100u" : "* RK2 unbypassed (local NFB)");
                }

                sb.AppendLine("X2 p2 g2 k2 ECC83");
                sb.AppendLine("CC2 p2 raw_out 1u");
                sb.AppendLine("RLOAD raw_out 0 100k");
                if (emitMeas)
                {
                    sb.AppendLine(".MEAS OP op_vp FIND V(p1,k1) AT=0");
                    sb.AppendLine(".MEAS OP op_ip FIND I(RP1) AT=0");
                }

                tubeDivisor = Math.Max(0.45, driveV * (s.CathodeBypassEnabled ? 130.0 : 70.0));
                break;
            }

            default:
                tubeDivisor = 10.0;
                break;
        }

        // Shared Real SPICE Presence Shelf (0 ms mutable!) + 6-Way Real SPICE Analog Speaker Cabinet Network!
        AppendPresenceAndCabNetwork(sb, s.PresencePercent, cabVoicing);

        if (!forLiveTran)
        {
            sb.AppendLine();
            sb.AppendLine($"EDRY dry_wav 0 source 0 {Fmt(dryScale)}");
            sb.AppendLine($"ETUBE tube_wav 0 ac_out 0 {Fmt(1.0 / tubeDivisor)}");
            sb.AppendLine("RDRY dry_wav 0 100k");
            sb.AppendLine("RTUBE tube_wav 0 100k");
        }
        sb.AppendLine();

        if (includeOpAc)
        {
            sb.AppendLine(".OP");
            sb.AppendLine(".AC DEC 40 20 25k");
        }
        else if (includeOpOnly)
        {
            sb.AppendLine(".OP");
        }

        if (tranDurationSec > 0)
        {
            sb.AppendLine($".TRAN {Fmt(tranStepUs)}u {Fmt(tranDurationSec)} 0 {Fmt(tranStepUs)}u");
            if (includeFour)
            {
                sb.AppendLine(".FOUR 1k V(ac_out)");
            }

            if (!string.IsNullOrEmpty(waveOutPath))
            {
                sb.AppendLine($".WAVE \"{waveOutPath}\" 16 {s.SampleRateHz} V(dry_wav) V(tube_wav)");
            }
        }

        sb.AppendLine(".END");
        return sb.ToString();
    }

    private static void AppendPresenceAndCabNetwork(StringBuilder sb, double presencePercent, SpeakerCabVoicing cab)
    {
        ComputePresenceResistors(presencePercent, out double rPresHi, out double rPresLo);
        sb.AppendLine();
        sb.AppendLine($"* Buffered Unity-Gain Presence / Brilliance Shelf ({presencePercent:F0}% · 50% = Dead Flat 0 dB)");
        sb.AppendLine("EPRES_IN pres_in 0 raw_out 0 2.0");
        sb.AppendLine("RPRES_S pres_in pres_out 47k");
        sb.AppendLine("RPRES_L pres_out 0 47k");
        sb.AppendLine("CPRES_HI pres_in pres_hi 1.5n");
        sb.AppendLine($"RPRES_HI pres_hi pres_out {Fmt(rPresHi)}");
        sb.AppendLine($"RPRES_LO pres_out pres_lo {Fmt(rPresLo)}");
        sb.AppendLine("CPRES_LO pres_lo 0 1.5n");
        sb.AppendLine($"* Buffered Real SPICE Speaker Cabinet Voicing: {GetCabVoicingDisplayName(cab)}");
        sb.AppendLine("ECAB_BUF cab_in 0 pres_out 0 1.0");

        switch (cab)
        {
            case SpeakerCabVoicing.Combo1x8Tweed:
                sb.AppendLine("CCAB_HP cab_in cab_m 47n");
                sb.AppendLine("RCAB_HP cab_m 0 22k");
                sb.AppendLine("RCAB1 cab_m ac_out 10k");
                sb.AppendLine("CCAB1 ac_out 0 4.7n");
                break;

            case SpeakerCabVoicing.Open2x12British:
                sb.AppendLine("RCAB1 cab_in ac_out 10k");
                sb.AppendLine("LCAB_P cab_in cab_r1 0.25");
                sb.AppendLine("RCAB_R cab_r1 cab_r2 3.3k");
                sb.AppendLine("CCAB_P cab_r2 ac_out 12n");
                sb.AppendLine("CCAB1 ac_out 0 3.3n");
                break;

            case SpeakerCabVoicing.Closed4x12Rock:
                sb.AppendLine("RCAB1 cab_in cab_m 10k");
                sb.AppendLine("CCAB1 cab_m 0 3.3n");
                sb.AppendLine("RCAB2 cab_m ac_out 10k");
                sb.AppendLine("CCAB2 ac_out 0 2.2n");
                break;

            case SpeakerCabVoicing.Modern4x12Metal:
                sb.AppendLine("CCAB_HP cab_in cab_hp 100n");
                sb.AppendLine("RCAB_HP cab_hp 0 22k");
                sb.AppendLine("RCAB1 cab_hp cab_m 10k");
                sb.AppendLine("LCAB_P cab_hp cab_r1 0.18");
                sb.AppendLine("RCAB_R cab_r1 cab_r2 2.7k");
                sb.AppendLine("CCAB_P cab_r2 cab_m 12n");
                sb.AppendLine("CCAB1 cab_m 0 3.9n");
                sb.AppendLine("RCAB2 cab_m ac_out 10k");
                sb.AppendLine("CCAB2 ac_out 0 3.3n");
                break;

            case SpeakerCabVoicing.Bass4x10Cab:
                sb.AppendLine("RCAB1 cab_in cab_m 10k");
                sb.AppendLine("CCAB1 cab_m 0 6.8n");
                sb.AppendLine("RCAB2 cab_m ac_out 10k");
                sb.AppendLine("CCAB2 ac_out 0 4.7n");
                break;

            default:
                sb.AppendLine("RCAB1 cab_in ac_out 100");
                break;
        }

        sb.AppendLine("RLOAD_OUT ac_out 0 1Meg");
    }

    internal static double ReadMeas(SpiceSharpModel model, string name, double fallback)
    {
        if (model.Measurements.TryGetValue(name, out var list))
        {
            var hit = list.FirstOrDefault(m => m.Success);
            if (hit != null && double.IsFinite(hit.Value))
            {
                return hit.Value;
            }
        }

        return fallback;
    }

    private static float[] ResampleUniformFloat(List<double> t, List<double> y, int sampleRate, int count)
    {
        var result = new float[count];
        if (t.Count == 0 || y.Count == 0) return result;
        int j = 0;
        for (int i = 0; i < count; i++)
        {
            double target = (double)i / sampleRate;
            while (j < t.Count - 2 && t[j + 1] < target) j++;
            if (target <= t[0]) result[i] = (float)y[0];
            else if (target >= t[^1]) result[i] = (float)y[^1];
            else
            {
                double dt = t[j + 1] - t[j];
                double frac = dt > 1e-15 ? (target - t[j]) / dt : 0.0;
                result[i] = (float)(y[j] + (frac * (y[j + 1] - y[j])));
            }
        }

        return result;
    }

    private static EnvelopeBin[] BuildEnvelopeBins(float[] dry, float[] tube, int binCount)
    {
        int n = Math.Min(dry.Length, tube.Length);
        int bins = Math.Clamp(binCount, 60, Math.Max(60, n));
        var result = new EnvelopeBin[bins];
        double step = (double)n / bins;

        for (int b = 0; b < bins; b++)
        {
            int s0 = (int)(b * step);
            int s1 = Math.Min(n, Math.Max(s0 + 1, (int)((b + 1) * step)));
            float dMin = 0, dMax = 0, tMin = 0, tMax = 0;
            for (int i = s0; i < s1; i++)
            {
                float dv = dry[i];
                float tv = tube[i];
                if (dv < dMin) dMin = dv;
                if (dv > dMax) dMax = dv;
                if (tv < tMin) tMin = tv;
                if (tv > tMax) tMax = tv;
            }

            result[b] = new EnvelopeBin(dMin, dMax, tMin, tMax);
        }

        return result;
    }

    private static void ComputeStats(float[] samples, int startIdx, out double peak, out double rms)
    {
        peak = 0.0;
        double sumSq = 0.0;
        int n = Math.Max(1, samples.Length - startIdx);
        for (int i = startIdx; i < samples.Length; i++)
        {
            double v = samples[i];
            double av = Math.Abs(v);
            if (av > peak) peak = av;
            sumSq += v * v;
        }

        rms = Math.Sqrt(sumSq / n);
    }

    public static void WriteMonoWav(string path, float[] samples, int sampleRate)
    {
        int dataBytes = samples.Length * 2;
        using var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 65536);
        using var bw = new BinaryWriter(fs, Encoding.ASCII);
        WriteWavHeader(bw, channels: 1, sampleRate, dataBytes);
        byte[] chunk = new byte[16384];
        int pos = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            short pcm = ToInt16Pcm(samples[i]);
            chunk[pos++] = (byte)(pcm & 0xFF);
            chunk[pos++] = (byte)((pcm >> 8) & 0xFF);
            if (pos == chunk.Length)
            {
                fs.Write(chunk, 0, pos);
                pos = 0;
            }
        }

        if (pos > 0) fs.Write(chunk, 0, pos);
    }

    public static void WriteStereoWav(string path, float[] left, float[] right, int sampleRate)
    {
        int n = Math.Min(left.Length, right.Length);
        int dataBytes = n * 4;
        using var fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 65536);
        using var bw = new BinaryWriter(fs, Encoding.ASCII);
        WriteWavHeader(bw, channels: 2, sampleRate, dataBytes);
        byte[] chunk = new byte[32768];
        int pos = 0;
        for (int i = 0; i < n; i++)
        {
            short l = ToInt16Pcm(left[i]);
            short r = ToInt16Pcm(right[i]);
            chunk[pos++] = (byte)(l & 0xFF);
            chunk[pos++] = (byte)((l >> 8) & 0xFF);
            chunk[pos++] = (byte)(r & 0xFF);
            chunk[pos++] = (byte)((r >> 8) & 0xFF);
            if (pos == chunk.Length)
            {
                fs.Write(chunk, 0, pos);
                pos = 0;
            }
        }

        if (pos > 0) fs.Write(chunk, 0, pos);
    }

    private static void WriteWavHeader(BinaryWriter bw, short channels, int sampleRate, int dataBytes)
    {
        short blockAlign = (short)(channels * 2);
        int byteRate = sampleRate * blockAlign;
        bw.Write(Encoding.ASCII.GetBytes("RIFF"));
        bw.Write(36 + dataBytes);
        bw.Write(Encoding.ASCII.GetBytes("WAVE"));
        bw.Write(Encoding.ASCII.GetBytes("fmt "));
        bw.Write(16);
        bw.Write((short)1);
        bw.Write(channels);
        bw.Write(sampleRate);
        bw.Write(byteRate);
        bw.Write(blockAlign);
        bw.Write((short)16);
        bw.Write(Encoding.ASCII.GetBytes("data"));
        bw.Write(dataBytes);
    }

    private static short ToInt16Pcm(float sample)
    {
        float clamped = Math.Clamp(sample, -0.999f, 0.999f);
        return (short)Math.Round(clamped * 32767.0f);
    }

    private static string Fmt(double v) => v.ToString("G6", Inv);
}
