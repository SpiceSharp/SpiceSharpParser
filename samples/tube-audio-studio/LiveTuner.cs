namespace TubeAudioStudio;

/// <summary>
/// Lightweight YIN-style chromatic pitch detector for the Live WASAPI tab.
/// Runs off the audio thread on the scope buffer (zero audio-thread overhead).
/// </summary>
internal static class LiveTuner
{
    private static readonly string[] NoteNames =
    {
        "C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B",
    };

    public readonly record struct PitchReading(bool HasPitch, double FrequencyHz, string NoteName, double CentsOffset);

    public static PitchReading Detect(ReadOnlySpan<float> samples, int sampleRate)
    {
        int n = samples.Length;
        if (n < 512 || sampleRate < 8000) return default;

        // Check signal energy (ignore silence / background noise)
        double rmsSq = 0;
        for (int i = 0; i < n; i++) rmsSq += samples[i] * samples[i];
        double rms = Math.Sqrt(rmsSq / n);
        if (rms < 0.008) return default;

        // Guitar & bass fundamental range: 38 Hz (low Eb1) to 1320 Hz (E6)
        int minLag = Math.Max(8, (int)(sampleRate / 1320.0));
        int maxLag = Math.Min(n / 2 - 2, (int)(sampleRate / 38.0));
        if (maxLag <= minLag + 4) return default;

        int win = n - maxLag;
        if (win < 256) return default;

        // YIN cumulative mean normalized difference function d'(tau)
        Span<float> diff = stackalloc float[maxLag + 1];
        Span<float> cmnd = stackalloc float[maxLag + 1];
        cmnd[0] = 1f;
        double runningSum = 0.0;

        for (int tau = 1; tau <= maxLag; tau++)
        {
            double sum = 0.0;
            for (int i = 0; i < win; i++)
            {
                float d = samples[i] - samples[i + tau];
                sum += d * d;
            }

            diff[tau] = (float)sum;
            runningSum += sum;
            cmnd[tau] = runningSum > 1e-12 ? (float)(sum * tau / runningSum) : 1f;
        }

        // Find first local minimum below threshold (0.16) to avoid octave-down errors
        int bestTau = -1;
        for (int tau = minLag; tau < maxLag; tau++)
        {
            if (cmnd[tau] < 0.16f)
            {
                while (tau + 1 < maxLag && cmnd[tau + 1] < cmnd[tau])
                {
                    tau++;
                }

                bestTau = tau;
                break;
            }
        }

        // Fallback: global minimum if still reasonably periodic (< 0.24)
        if (bestTau < 0)
        {
            float bestVal = 0.24f;
            for (int tau = minLag; tau < maxLag; tau++)
            {
                if (cmnd[tau] < bestVal)
                {
                    bestVal = cmnd[tau];
                    bestTau = tau;
                }
            }
        }

        if (bestTau < minLag) return default;

        // Parabolic interpolation around bestTau for sub-sample cent accuracy
        double refinedTau = bestTau;
        if (bestTau > 1 && bestTau < maxLag)
        {
            double s0 = cmnd[bestTau - 1];
            double s1 = cmnd[bestTau];
            double s2 = cmnd[bestTau + 1];
            double denom = (2.0 * s1) - s2 - s0;
            if (Math.Abs(denom) > 1e-9)
            {
                refinedTau += Math.Clamp(0.5 * (s2 - s0) / denom, -0.5, 0.5);
            }
        }

        double freq = sampleRate / refinedTau;
        if (!double.IsFinite(freq) || freq < 35.0 || freq > 1400.0) return default;

        double midiExact = 69.0 + (12.0 * Math.Log2(freq / 440.0));
        int midi = (int)Math.Round(midiExact);
        double cents = (midiExact - midi) * 100.0;
        int noteIdx = ((midi % 12) + 12) % 12;
        int octave = (midi / 12) - 1;
        return new PitchReading(true, freq, $"{NoteNames[noteIdx]}{octave}", cents);
    }
}
