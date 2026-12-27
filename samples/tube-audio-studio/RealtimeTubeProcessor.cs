using System.Numerics;
using System.Runtime.InteropServices;

namespace TubeAudioStudio;

/// <summary>
/// Immutable SPICE-derived snapshot of one amplifier setting, built off the audio thread by
/// <see cref="TubeAudioEngine.BuildRealtimeProfile"/>.
/// </summary>
public sealed record RealtimeTubeProfile(
    StudioSettings Settings,
    string VoiceName,
    string TubeLabel,
    int SampleRate,
    float[] KorenLut,
    float[] MinimumPhaseFir,
    double PlateVolts,
    double PlateCurrentMa,
    double PlateWatts,
    double PlateMaxWatts,
    long SolveMilliseconds);

/// <summary>Common interface for hot-swappable live audio signal paths (Fast Koren+FIR or Full SPICE .TRAN).</summary>
public interface ILiveSignalPath : IDisposable
{
    int SampleRate { get; }
    int WarmupLength { get; }
    string RateTag { get; }
    string ModeSummary { get; }
    float ProcessSample(float x);
    bool TryApplyLiveSettings(StudioSettings settings);
}

/// <summary>
/// Real-time, allocation-free tube processor for the WASAPI audio thread.
/// Supports hot-swappable live SPICE engines:
/// 1) Fast Koren + FIR: N x polyphase oversampling -> Koren waveshaper LUT -> SIMD minimum-phase FIR (.AC).
/// 2) Live Full SPICE .TRAN (DK-MNA Schur FixedTrap / Gear2 / FixedEuler, or pure SpiceSharp
///    FixedTrap / FixedEuler / Adaptive Trap / Adaptive Gear / Behavioral B-Sources without DK-MNA).
/// New paths are prepared off the audio thread, warmed up with recent input, then crossfaded in over 20 ms.
/// </summary>
public sealed class RealtimeTubeProcessor
{
    private const int RawHistorySize = 8192; // power of two
    private const int ScopeSize = 4096;      // power of two

    private readonly float[] rawHistory = new float[RawHistorySize];
    private int rawPos;

    private readonly float[] scopeIn = new float[ScopeSize];
    private readonly float[] scopeOut = new float[ScopeSize];
    private int scopePos;

    private ILiveSignalPath? pendingPath;
    private StudioSettings? pendingLiveSettings;
    private ILiveSignalPath? active;
    private ILiveSignalPath? fadingTo;
    private int fadePos;
    private int fadeLen = 960;

    private volatile float inGainTarget = 1f;
    private volatile float outGainTarget = 0.7079f; // -3 dB
    private volatile float wetTarget = 1f;
    private volatile float dryWetMixTarget = 1f;
    private volatile float reverbMixTarget;
    private volatile float gateThresholdLin; // 0 = off
    private float inGain = 1f;
    private float outGain = 0.7079f;
    private float wet = 1f;
    private float reverbMix;
    private float gateEnv;
    private float gateGain = 1f;
    private StudioRoomReverb? reverb;
    private int reverbSampleRate;

    private double inPeakAccum;
    private double outPeakAccum;
    private long profileSwaps;

    public RealtimeTubeProfile? CurrentProfile { get; private set; }

    public RealtimeSpiceTranSession? CurrentTranSession { get; private set; }

    public LiveDspMode ActiveMode { get; private set; } = LiveDspMode.FastKorenFir;

    public int Oversampling { get; private set; } = 4;

    public string ActiveRateTag => (fadingTo ?? active)?.RateTag ?? $"{Oversampling}× OS";

    public long ProfileSwaps => Interlocked.Read(ref profileSwaps);

    public float InputGainDb
    {
        set => inGainTarget = DbToLinear(value);
    }

    public float OutputGainDb
    {
        set => outGainTarget = value <= -59.5f ? 0f : DbToLinear(value);
    }

    public bool Bypass
    {
        set => wetTarget = value ? 0f : dryWetMixTarget;
    }

    public float DryWetMixPercent
    {
        set
        {
            float m = Math.Clamp(value / 100f, 0f, 1f);
            dryWetMixTarget = m;
            if (wetTarget > 0.001f) wetTarget = m;
        }
    }

    /// <summary>Input noise gate threshold in dBFS (&lt;= -79 dB disables gate).</summary>
    public float NoiseGateThresholdDb
    {
        set => gateThresholdLin = value <= -79f ? 0f : DbToLinear(value);
    }

    public bool IsGateClosed => gateThresholdLin > 0f && Volatile.Read(ref gateGain) < 0.25f;

    public float ReverbMixPercent
    {
        set => reverbMixTarget = Math.Clamp(value / 100f, 0f, 0.65f);
    }

    /// <summary>Queues a new Fast Koren+FIR SPICE profile. Heavy allocation happens on the caller's thread.</summary>
    public void SetProfile(RealtimeTubeProfile profile, int oversampling)
    {
        int os = oversampling is 1 or 2 or 4 or 8 ? oversampling : 4;
        CurrentProfile = profile;
        CurrentTranSession = null;
        ActiveMode = LiveDspMode.FastKorenFir;
        Oversampling = os;
        Interlocked.Exchange(ref pendingLiveSettings, null);
        var oldPending = Interlocked.Exchange(ref pendingPath, new ChannelPath(profile, os));
        oldPending?.Dispose();
    }

    /// <summary>Queues a live full SPICE .TRAN session prepared on a background thread.</summary>
    public void SetTranSession(RealtimeSpiceTranSession session)
    {
        CurrentTranSession = session;
        CurrentProfile = null;
        ActiveMode = session.DspMode;
        Interlocked.Exchange(ref pendingLiveSettings, null);
        var oldPending = Interlocked.Exchange(ref pendingPath, session);
        oldPending?.Dispose();
    }

    /// <summary>
    /// Queues an instant zero-recompile MNA pot/switch update for the running Full SPICE .TRAN session.
    /// Returns true if a matching .TRAN session is currently active or queued.
    /// </summary>
    public bool TryQueueLiveTranSettings(StudioSettings settings)
    {
        var session = CurrentTranSession;
        if (ActiveMode == LiveDspMode.FastKorenFir || session == null || !session.CanHotMutate(settings))
        {
            return false;
        }

        Volatile.Write(ref pendingLiveSettings, settings);
        return true;
    }

    public void SetOversampling(int oversampling)
    {
        var profile = CurrentProfile;
        if (ActiveMode == LiveDspMode.FastKorenFir && profile != null)
        {
            SetProfile(profile, oversampling);
        }
        else
        {
            Oversampling = oversampling;
        }
    }

    /// <summary>Clears all paths and state. Call only while the audio thread is stopped.</summary>
    public void ResetForNewStream(int oversampling, int sampleRate = 48000)
    {
        Interlocked.Exchange(ref pendingPath, null)?.Dispose();
        Interlocked.Exchange(ref pendingLiveSettings, null);
        active?.Dispose();
        fadingTo?.Dispose();
        active = null;
        fadingTo = null;
        CurrentProfile = null;
        CurrentTranSession = null;
        Oversampling = oversampling is 1 or 2 or 4 or 8 ? oversampling : 4;
        Array.Clear(rawHistory);
        Array.Clear(scopeIn);
        Array.Clear(scopeOut);
        inGain = inGainTarget;
        outGain = outGainTarget;
        wet = wetTarget;
        reverbMix = reverbMixTarget;
        gateEnv = 0f;
        gateGain = 1f;
        int sr = Math.Max(8000, sampleRate);
        if (reverb == null || reverbSampleRate != sr)
        {
            reverb = new StudioRoomReverb(sr);
            reverbSampleRate = sr;
        }
        else
        {
            reverb.Reset();
        }

        Interlocked.Exchange(ref inPeakAccum, 0.0);
        Interlocked.Exchange(ref outPeakAccum, 0.0);
    }

    /// <summary>Processes one mono audio block. Safe to call only from the single audio thread.</summary>
    public void Process(ReadOnlySpan<float> input, Span<float> output) => ProcessStereo(input, output, Span<float>.Empty);

    /// <summary>Processes one audio block with true stereo room reverb output. Safe to call only from the single audio thread.</summary>
    public void ProcessStereo(ReadOnlySpan<float> input, Span<float> outputLeft, Span<float> outputRight)
    {
        var incoming = Interlocked.Exchange(ref pendingPath, null);
        if (incoming != null)
        {
            BeginSwap(incoming);
        }

        var liveUpdate = Interlocked.Exchange(ref pendingLiveSettings, null);
        if (liveUpdate != null)
        {
            active?.TryApplyLiveSettings(liveUpdate);
            fadingTo?.TryApplyLiveSettings(liveUpdate);
        }

        bool stereoOut = outputRight.Length >= outputLeft.Length && outputRight.Length > 0;
        int n = Math.Min(input.Length, outputLeft.Length);
        int sr = Math.Max(8000, active?.SampleRate ?? (reverbSampleRate > 0 ? reverbSampleRate : 48000));
        if (reverb == null || reverbSampleRate != sr)
        {
            reverb = new StudioRoomReverb(sr);
            reverbSampleRate = sr;
        }

        float smooth = 1f - MathF.Exp(-1f / (0.004f * sr));
        float gateAtt = 1f - MathF.Exp(-1f / (0.0015f * sr));
        float gateRel = 1f - MathF.Exp(-1f / (0.065f * sr));
        float gateOpenCoeff = 1f - MathF.Exp(-1f / (0.0015f * sr));
        float gateCloseCoeff = 1f - MathF.Exp(-1f / (0.045f * sr));
        float tIn = inGainTarget, tOut = outGainTarget, tWet = wetTarget, tRev = reverbMixTarget, tGate = gateThresholdLin;
        float peakIn = 0f, peakOut = 0f;

        for (int i = 0; i < n; i++)
        {
            inGain += (tIn - inGain) * smooth;
            outGain += (tOut - outGain) * smooth;
            wet += (tWet - wet) * smooth;
            reverbMix += (tRev - reverbMix) * smooth;

            float xRaw = input[i] * inGain;
            float ax = MathF.Abs(xRaw);
            if (ax > peakIn) peakIn = ax;

            // Allocation-free pre-amp input noise gate (4 dB hysteresis, smooth attack/release)
            float x = xRaw;
            if (tGate > 0f)
            {
                gateEnv += (ax - gateEnv) * (ax > gateEnv ? gateAtt : gateRel);
                float targetG = gateGain > 0.5f
                    ? (gateEnv >= tGate * 0.63f ? 1f : 0f)
                    : (gateEnv >= tGate ? 1f : 0f);
                gateGain += (targetG - gateGain) * (targetG > gateGain ? gateOpenCoeff : gateCloseCoeff);
                x *= gateGain;
            }
            else
            {
                gateGain = 1f;
            }

            rawHistory[rawPos] = x;
            rawPos = (rawPos + 1) & (RawHistorySize - 1);

            float tubeL = 0f;
            float tubeR = 0f;
            if (active != null)
            {
                float tube = active.ProcessSample(x);
                if (fadingTo != null)
                {
                    float next = fadingTo.ProcessSample(x);
                    float a = (float)fadePos / fadeLen;
                    tube = (tube * (1f - a)) + (next * a);
                    if (++fadePos >= fadeLen)
                    {
                        active.Dispose();
                        active = fadingTo;
                        fadingTo = null;
                    }
                }

                if (reverbMix > 0.0005f)
                {
                    if (stereoOut)
                    {
                        reverb.ProcessStereo(tube, reverbMix, out tubeL, out tubeR);
                    }
                    else
                    {
                        tubeL = reverb.ProcessSample(tube, reverbMix);
                        tubeR = tubeL;
                    }
                }
                else
                {
                    tubeL = tube;
                    tubeR = tube;
                }
            }

            float dryPart = x * (1f - wet);
            float yL = SoftLimit((dryPart + (tubeL * wet)) * outGain);
            outputLeft[i] = yL;
            if (stereoOut)
            {
                float yR = SoftLimit((dryPart + (tubeR * wet)) * outGain);
                outputRight[i] = yR;
                float ayR = MathF.Abs(yR);
                if (ayR > peakOut) peakOut = ayR;
            }

            float ay = MathF.Abs(yL);
            if (ay > peakOut) peakOut = ay;

            scopeIn[scopePos] = xRaw;
            scopeOut[scopePos] = yL;
            scopePos = (scopePos + 1) & (ScopeSize - 1);
        }

        if (peakIn > Volatile.Read(ref inPeakAccum)) Volatile.Write(ref inPeakAccum, peakIn);
        if (peakOut > Volatile.Read(ref outPeakAccum)) Volatile.Write(ref outPeakAccum, peakOut);
    }

    /// <summary>Returns the peak input/output levels since the last call (linear, 1.0 = 0 dBFS).</summary>
    public (double InPeak, double OutPeak) TakePeaks() =>
        (Interlocked.Exchange(ref inPeakAccum, 0.0), Interlocked.Exchange(ref outPeakAccum, 0.0));

    /// <summary>Copies the most recent <paramref name="count"/> input/output samples (oldest first) for the live scope.</summary>
    public void CopyScope(float[] inDst, float[] outDst, int count)
    {
        count = Math.Min(Math.Min(count, ScopeSize - 1), Math.Min(inDst.Length, outDst.Length));
        int end = Volatile.Read(ref scopePos);
        for (int i = 0; i < count; i++)
        {
            int idx = (end - count + i) & (ScopeSize - 1);
            inDst[i] = scopeIn[idx];
            outDst[i] = scopeOut[idx];
        }
    }

    private void BeginSwap(ILiveSignalPath incoming)
    {
        // Cap synchronous audio-thread priming to <= 64 samples so hot-swapping never triggers an xrun burst!
        int warm = Math.Min(Math.Min(incoming.WarmupLength, 64), RawHistorySize - 1);
        for (int i = 0; i < warm; i++)
        {
            incoming.ProcessSample(rawHistory[(rawPos - warm + i) & (RawHistorySize - 1)]);
        }

        Interlocked.Increment(ref profileSwaps);
        if (active == null)
        {
            active = incoming;
            fadingTo = null;
            return;
        }

        if (fadingTo != null)
        {
            active.Dispose();
            active = fadingTo; // finish any in-flight fade instantly
        }

        fadingTo = incoming;
        fadePos = 0;
        fadeLen = Math.Max(64, incoming.SampleRate / 50); // 20 ms
    }

    private static float SoftLimit(float x)
    {
        const float knee = 0.85f;
        float a = MathF.Abs(x);
        if (a <= knee) return x;
        float over = (a - knee) / (1f - knee);
        float y = knee + ((1f - knee) * MathF.Tanh(over));
        return x < 0 ? -y : y;
    }

    private static float DbToLinear(float db) => MathF.Pow(10f, db / 20f);

    internal static float Dot(ReadOnlySpan<float> a, ReadOnlySpan<float> b)
    {
        int len = Math.Min(a.Length, b.Length);
        int i = 0;
        float sum = 0f;
        if (Vector.IsHardwareAccelerated && len >= Vector<float>.Count)
        {
            var va = MemoryMarshal.Cast<float, Vector<float>>(a[..len]);
            var vb = MemoryMarshal.Cast<float, Vector<float>>(b[..len]);
            var acc = Vector<float>.Zero;
            for (int v = 0; v < va.Length; v++)
            {
                acc += va[v] * vb[v];
            }

            sum = Vector.Dot(acc, Vector<float>.One);
            i = va.Length * Vector<float>.Count;
        }

        for (; i < len; i++)
        {
            sum += a[i] * b[i];
        }

        return sum;
    }

    /// <summary>One complete Fast Koren+FIR signal path with its own filter state (one instance per profile).</summary>
    private sealed class ChannelPath : ILiveSignalPath
    {
        private const float InputScale = 1f / 0.75f; // same mapping as the offline Fast Song Mode
        private const int TapsPerPhase = 48;

        private readonly float[] lut;
        private readonly int lutMax;
        private readonly int os;

        private readonly float[][] upRev = Array.Empty<float[]>();
        private readonly float[] upHist = Array.Empty<float>();
        private int upPos;
        private readonly float[] downRev = Array.Empty<float>();
        private readonly float[] downHist = Array.Empty<float>();
        private readonly int downLen;
        private int downPos;

        private readonly float[] firRev;
        private readonly float[] firHist;
        private readonly int firLen;
        private int firPos;

        private readonly float dcR;
        private float dcX1;
        private float dcY1;

        public ChannelPath(RealtimeTubeProfile profile, int oversampling)
        {
            SampleRate = profile.SampleRate;
            lut = profile.KorenLut.Length >= 2 ? profile.KorenLut : new[] { -1f, 1f };
            lutMax = lut.Length - 1;
            os = oversampling;

            firLen = Math.Max(1, profile.MinimumPhaseFir.Length);
            firRev = new float[firLen];
            for (int j = 0; j < firLen; j++)
            {
                firRev[j] = profile.MinimumPhaseFir.Length > 0 ? profile.MinimumPhaseFir[firLen - 1 - j] : 1f;
            }

            firHist = new float[firLen * 2];
            dcR = 1f - (2f * MathF.PI * 8f / SampleRate);

            if (os > 1)
            {
                downLen = TapsPerPhase * os;
                float[] h = DesignLowpass(downLen, 0.4375 / os);
                upRev = new float[os][];
                for (int p = 0; p < os; p++)
                {
                    upRev[p] = new float[TapsPerPhase];
                    for (int j = 0; j < TapsPerPhase; j++)
                    {
                        upRev[p][j] = h[p + ((TapsPerPhase - 1 - j) * os)] * os;
                    }
                }

                upHist = new float[TapsPerPhase * 2];
                downRev = new float[downLen];
                for (int j = 0; j < downLen; j++)
                {
                    downRev[j] = h[downLen - 1 - j];
                }

                downHist = new float[downLen * 2];
            }
        }

        public int SampleRate { get; }

        public int WarmupLength => firLen + TapsPerPhase + 64;

        public string RateTag => $"{os}× OS";

        public string ModeSummary => $"Koren+FIR ({os}× OS)";

        public bool TryApplyLiveSettings(StudioSettings settings) => false;

        public void Dispose() { }

        public float ProcessSample(float x)
        {
            float xs = x * InputScale;
            float shaped;
            if (os == 1)
            {
                shaped = Shape(xs);
            }
            else
            {
                upHist[upPos] = xs;
                upHist[upPos + TapsPerPhase] = xs;
                upPos = upPos + 1 == TapsPerPhase ? 0 : upPos + 1;
                var upWin = new ReadOnlySpan<float>(upHist, upPos, TapsPerPhase);

                for (int p = 0; p < os; p++)
                {
                    float s = Shape(Dot(upWin, upRev[p]));
                    downHist[downPos] = s;
                    downHist[downPos + downLen] = s;
                    downPos = downPos + 1 == downLen ? 0 : downPos + 1;
                }

                shaped = Dot(new ReadOnlySpan<float>(downHist, downPos, downLen), downRev);
            }

            firHist[firPos] = shaped;
            firHist[firPos + firLen] = shaped;
            firPos = firPos + 1 == firLen ? 0 : firPos + 1;
            float y = Dot(new ReadOnlySpan<float>(firHist, firPos, firLen), firRev);

            float d = y - dcX1 + (dcR * dcY1);
            dcX1 = y;
            dcY1 = d;
            return d;
        }

        private float Shape(float v)
        {
            if (v <= -1f) return lut[0];
            if (v >= 1f) return lut[lutMax];
            float pos = (v + 1f) * 0.5f * lutMax;
            int idx = (int)pos;
            if (idx >= lutMax) return lut[lutMax];
            float frac = pos - idx;
            return lut[idx] + (frac * (lut[idx + 1] - lut[idx]));
        }

        private static float[] DesignLowpass(int taps, double cutoffCyclesPerSample)
        {
            var h = new double[taps];
            double mid = (taps - 1) / 2.0;
            double sum = 0;
            for (int j = 0; j < taps; j++)
            {
                double t = j - mid;
                double sinc = Math.Abs(t) < 1e-9 ? 2.0 * cutoffCyclesPerSample
                    : Math.Sin(2.0 * Math.PI * cutoffCyclesPerSample * t) / (Math.PI * t);
                double w = 0.42 - (0.5 * Math.Cos(2.0 * Math.PI * j / (taps - 1))) + (0.08 * Math.Cos(4.0 * Math.PI * j / (taps - 1)));
                h[j] = sinc * w;
                sum += h[j];
            }

            return h.Select(v => (float)(v / sum)).ToArray();
        }
    }
}
