# WaveformAnalyzer in C#

The static [`WaveformAnalyzer`](../../SpiceSharpParser/Analysis/WaveformAnalyzer.cs)
class in `SpiceSharpParser.Analysis` accepts lists of `(time, value)` samples.
You can supply samples from a simulation or a recording.

Run the example below to measure total harmonic distortion (THD) and inspect
a spectrum with the fast Fourier transform (FFT). For a netlist that performs
the measurement automatically over the last cycle, see [`.FOUR`](four.md).

## Runnable end-to-end example

This circuit adds a 2 kHz second harmonic to a 1 kHz fundamental. The ideal
sources set the voltage directly, so fixed-step Euler provides uniform sampling
without introducing integration error in a reactive device.

```spice
Second harmonic distortion
V1 A 0 SIN(0 1 1k)
V2 OUT A SIN(0 0.1 2k)
R1 OUT 0 1k
.OPTIONS METHOD=EULER
.TRAN 1.953125u 8m
.SAVE V(OUT)
.END
```

Save this example as `samples.cir` and run the console program with
`dotnet run -- samples.cir`. The time step gives 512 samples per cycle.
Take the first 4096 samples for eight complete cycles without a repeated
endpoint. Both tones then fall on FFT bins.

```csharp
using System;
using System.Collections.Generic;
using System.Linq;
using SpiceSharpParser.Analysis;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var compilation = SpiceCompiler.CompileFile(args[0]);
var model = compilation.Model
    ?? throw new InvalidOperationException(string.Join(Environment.NewLine, compilation.Diagnostics));
var sim = model.Simulations.OfType<TransientWithEvents>().Single();
var vout = model.Exports.Single(e => e.Name == "V(OUT)");

var samples = new List<(double Time, double Value)>();
sim.EventExportData += (_, _) =>
{
    if (samples.Count < 4096)
        samples.Add((sim.Time, vout.Extract()));
};
sim.Execute(model.Circuit);

double thdPercent = WaveformAnalyzer.THD(samples, 1000.0);   // f0 = 1 kHz
double dc         = WaveformAnalyzer.DCOffset(samples);
var spectrum      = WaveformAnalyzer.FFT(samples);           // (freq, magnitude)

Console.WriteLine($"THD ≈ {thdPercent:F1} %, DC ≈ {dc:F4}");
foreach (var (freq, mag) in spectrum.Where(s => s.Magnitude > 0.01))
    Console.WriteLine($"  {freq,8:F0} Hz : {mag:F4}");
```

Expect about `10%` THD. The FFT should report magnitudes of 1 V at 1 kHz
and 0.1 V at 2 kHz.

## Method signatures

```csharp
// Magnitude spectrum, bins 0 .. Nyquist
List<(double Frequency, double Magnitude)> FFT(
    List<(double Time, double Value)> data);

// Total Harmonic Distortion, as a percentage
double THD(
    List<(double Time, double Value)> data,
    double fundamentalFreq,
    int numHarmonics = 10);

// Useful siblings
double DCOffset(List<(double Time, double Value)> data);
double RMS(List<(double Time, double Value)> data,
           double fromTime = double.MinValue, double toTime = double.MaxValue);
double Average(List<(double Time, double Value)> data,
               double fromTime = double.MinValue, double toTime = double.MaxValue);
double SNR(List<(double Time, double Value)> data, double signalFreq); // dB
```

## Sampling and computation

`FFT`
([WaveformAnalyzer.cs:233](../../SpiceSharpParser/Analysis/WaveformAnalyzer.cs#L233)):

- Needs **≥ 4** samples, otherwise it returns an empty list.
- **Zero-pads** the values up to the next power of two, then runs an in-place
  Cooley–Tukey radix-2 FFT over the whole captured waveform.
- Derives the sample rate as `(count − 1) / (lastTime − firstTime)` and
  assumes uniformly spaced samples. Resample adaptive transient data on a
  regular time grid before calling `FFT`.
- Returns `(frequency, magnitude)` for bins `0 … n/2`, where
  $\text{magnitude} = \sqrt{re^2 + im^2} \cdot 2 / \text{count}$ and the DC bin
  is halved.
- Applies **no window** (rectangular). Capturing a non-integer number of periods
  leaks energy between bins.
- **No phase** is computed or returned — magnitude only.

`THD`
([WaveformAnalyzer.cs:290](../../SpiceSharpParser/Analysis/WaveformAnalyzer.cs#L290)):

- Fits the DC offset and sine/cosine pairs at the fundamental and its exact
  harmonics together by least squares. The fit uses the actual sample times
  across the full capture, which can include a fractional number of cycles.
- Supply at least four samples in increasing time order and enough for one
  period at the sample rate. For example, 1 kHz at 48 kHz requires at least
  48 samples. The last sample need not repeat the first.
- Requests harmonics `2 … numHarmonics + 1` and includes only frequencies
  strictly below Nyquist (half the sample rate). The default requests **2–11**.
  Pass `numHarmonics: 8` to request 2–9.
- For fitted amplitudes $A_h$, returns $100 \cdot \sqrt{\sum_{h \ge 2} A_h^2} / A_1$.
  The DC offset contributes no distortion.
- Returns `double.NaN` for invalid inputs or an absent or unresolvable fundamental.

> **Practical tip.** Supply uniformly spaced samples and trim startup transients
> before calling `THD`. If you also inspect the `FFT` spectrum, aligning the
> fundamental with an FFT bin can reduce leakage in that spectrum.

Compare [the two analysis methods](four.md#choosing-a-fourier-analysis) or review [the mathematics](four-theory.md).
