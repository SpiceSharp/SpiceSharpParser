namespace TubeAudioStudio;

/// <summary>
/// Allocation-free, warm studio room / vintage amp spring-style reverb (4 damped Schroeder combs + 2 allpass diffusers).
/// Completely bypassed with zero overhead when mix is 0%.
/// </summary>
public sealed class StudioRoomReverb
{
    private readonly float[][] combBufs;
    private readonly int[] combIdx;
    private readonly float[] combFilt;
    private readonly float[][] apBufs;
    private readonly int[] apIdx;

    private const float Feedback = 0.80f;
    private const float Damp = 0.34f;
    private const float ApGain = 0.50f;

    public StudioRoomReverb(int sampleRate)
    {
        int sr = Math.Max(8000, sampleRate);
        // Mutually prime-like tap lengths (~25..43 ms combs + 5.1 / 1.7 ms diffusers)
        double[] combMs = { 25.31, 31.17, 37.43, 42.89 };
        double[] apMs = { 5.12, 1.73 };

        combBufs = new float[combMs.Length][];
        combIdx = new int[combMs.Length];
        combFilt = new float[combMs.Length];
        for (int i = 0; i < combMs.Length; i++)
        {
            combBufs[i] = new float[Math.Max(32, (int)Math.Round(sr * combMs[i] / 1000.0))];
        }

        apBufs = new float[apMs.Length][];
        apIdx = new int[apMs.Length];
        for (int i = 0; i < apMs.Length; i++)
        {
            apBufs[i] = new float[Math.Max(16, (int)Math.Round(sr * apMs[i] / 1000.0))];
        }
    }

    public void Reset()
    {
        for (int i = 0; i < combBufs.Length; i++)
        {
            Array.Clear(combBufs[i]);
            combIdx[i] = 0;
            combFilt[i] = 0f;
        }

        for (int i = 0; i < apBufs.Length; i++)
        {
            Array.Clear(apBufs[i]);
            apIdx[i] = 0;
        }
    }

    public float ProcessSample(float x, float wetMix)
    {
        if (wetMix <= 0.0005f) return x;

        float dryIn = x * 0.28f;
        float sum = 0f;
        for (int c = 0; c < combBufs.Length; c++)
        {
            float[] buf = combBufs[c];
            int idx = combIdx[c];
            float y = buf[idx];
            float f = (y * (1f - Damp)) + (combFilt[c] * Damp);
            combFilt[c] = f;
            buf[idx] = dryIn + (f * Feedback);
            idx++;
            if (idx >= buf.Length) idx = 0;
            combIdx[c] = idx;
            sum += y;
        }

        float diffused = sum;
        for (int a = 0; a < apBufs.Length; a++)
        {
            float[] buf = apBufs[a];
            int idx = apIdx[a];
            float delayed = buf[idx];
            float v = diffused + (delayed * ApGain);
            buf[idx] = v;
            diffused = delayed - (v * ApGain);
            idx++;
            if (idx >= buf.Length) idx = 0;
            apIdx[a] = idx;
        }

        float w = Math.Clamp(wetMix, 0f, 0.65f);
        return (x * (1f - (0.35f * w))) + (diffused * w * 1.35f);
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
