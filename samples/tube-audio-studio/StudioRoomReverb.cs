namespace TubeAudioStudio;

/// <summary>
/// Allocation-free, true-stereo warm studio room / vintage amp spring-style reverb
/// (decorrelated L/R damped Schroeder combs + allpass diffusers with sample-rate-invariant damping).
/// Completely bypassed with zero overhead when mix is 0%.
/// </summary>
public sealed class StudioRoomReverb
{
    private readonly ChannelState left;
    private readonly ChannelState right;
    private readonly float dampAlpha;
    private bool hasTail;

    private const float Feedback = 0.80f;
    private const float ApGain = 0.50f;
    private const double DampCutoffHz = 3600.0;

    private sealed class ChannelState
    {
        public readonly float[][] CombBufs;
        public readonly int[] CombIdx;
        public readonly float[] CombFilt;
        public readonly float[][] ApBufs;
        public readonly int[] ApIdx;

        public ChannelState(int sampleRate, double stereoSpreadMs)
        {
            // Mutually prime-like tap lengths (~25..43 ms combs + 5.1 / 1.7 ms diffusers),
            // offset slightly between L and R for natural stereo room width.
            double[] combMs = { 25.31 + stereoSpreadMs, 31.17 + (stereoSpreadMs * 0.7), 37.43 + (stereoSpreadMs * 1.1), 42.89 + (stereoSpreadMs * 0.5) };
            double[] apMs = { 5.12 + (stereoSpreadMs * 0.35), 1.73 + (stereoSpreadMs * 0.25) };

            CombBufs = new float[combMs.Length][];
            CombIdx = new int[combMs.Length];
            CombFilt = new float[combMs.Length];
            for (int i = 0; i < combMs.Length; i++)
            {
                CombBufs[i] = new float[Math.Max(32, (int)Math.Round(sampleRate * combMs[i] / 1000.0))];
            }

            ApBufs = new float[apMs.Length][];
            ApIdx = new int[apMs.Length];
            for (int i = 0; i < apMs.Length; i++)
            {
                ApBufs[i] = new float[Math.Max(16, (int)Math.Round(sampleRate * apMs[i] / 1000.0))];
            }
        }

        public void Reset()
        {
            for (int i = 0; i < CombBufs.Length; i++)
            {
                Array.Clear(CombBufs[i]);
                CombIdx[i] = 0;
                CombFilt[i] = 0f;
            }

            for (int i = 0; i < ApBufs.Length; i++)
            {
                Array.Clear(ApBufs[i]);
                ApIdx[i] = 0;
            }
        }

        public float Step(float dryIn, float damp)
        {
            float oneMinusDamp = 1f - damp;
            float sum = 0f;
            for (int c = 0; c < CombBufs.Length; c++)
            {
                float[] buf = CombBufs[c];
                int idx = CombIdx[c];
                float y = buf[idx];
                float f = (y * oneMinusDamp) + (CombFilt[c] * damp);
                CombFilt[c] = f;
                buf[idx] = dryIn + (f * Feedback);
                idx++;
                if (idx >= buf.Length) idx = 0;
                CombIdx[c] = idx;
                sum += y;
            }

            float diffused = sum;
            for (int a = 0; a < ApBufs.Length; a++)
            {
                float[] buf = ApBufs[a];
                int idx = ApIdx[a];
                float delayed = buf[idx];
                float v = diffused + (delayed * ApGain);
                buf[idx] = v;
                diffused = delayed - (v * ApGain);
                idx++;
                if (idx >= buf.Length) idx = 0;
                ApIdx[a] = idx;
            }

            return diffused;
        }
    }

    public StudioRoomReverb(int sampleRate)
    {
        int sr = Math.Max(8000, sampleRate);
        // Sample-rate-invariant 1-pole lowpass damping coefficient so reverb tone matches across 22..192 kHz!
        dampAlpha = MathF.Exp(-2f * MathF.PI * (float)DampCutoffHz / sr);
        left = new ChannelState(sr, stereoSpreadMs: 0.0);
        right = new ChannelState(sr, stereoSpreadMs: 0.63);
    }

    public void Reset()
    {
        left.Reset();
        right.Reset();
        hasTail = false;
    }

    public float ProcessSample(float x, float wetMix)
    {
        if (wetMix <= 0.0005f)
        {
            if (hasTail) Reset();
            return x;
        }

        hasTail = true;
        float diffused = left.Step(x * 0.28f, dampAlpha);
        float w = Math.Clamp(wetMix, 0f, 0.65f);
        return (x * (1f - (0.35f * w))) + (diffused * w * 1.35f);
    }

    /// <summary>Processes a mono tube signal into a lush decorrelated stereo room tail (L/R).</summary>
    public void ProcessStereo(float x, float wetMix, out float outL, out float outR)
    {
        if (wetMix <= 0.0005f)
        {
            if (hasTail) Reset();
            outL = x;
            outR = x;
            return;
        }

        hasTail = true;
        float dryIn = x * 0.28f;
        float wetL = left.Step(dryIn, dampAlpha);
        float wetR = right.Step(dryIn, dampAlpha);
        float w = Math.Clamp(wetMix, 0f, 0.65f);
        float dryGain = 1f - (0.35f * w);
        float wetGain = w * 1.35f;
        outL = (x * dryGain) + (((wetL * 0.78f) + (wetR * 0.22f)) * wetGain);
        outR = (x * dryGain) + (((wetR * 0.78f) + (wetL * 0.22f)) * wetGain);
    }

    public static void ApplyInPlace(float[] samples, int sampleRate, double mixPercent)
    {
        if (mixPercent <= 0.1 || samples.Length == 0) return;
        float wet = (float)Math.Clamp(mixPercent / 100.0, 0.0, 0.65);
        var rev = new StudioRoomReverb(sampleRate);
        for (int i = 0; i < samples.Length; i++)
        {
            samples[i] = Math.Clamp(rev.ProcessSample(samples[i], wet), -0.96f, 0.96f);
        }
    }
}
