# .FOUR Statement

<a id="status-four-is-implemented"></a>Use `.FOUR` with [`.TRAN`](tran.md) to check how closely an output
resembles a sine wave. It measures the average (DC), the repeating tone
(the fundamental), its harmonics 2–9 and total harmonic distortion (THD)
over the last period. Read the results from `model.FourierAnalyses`
after each simulation.

- [Syntax](#syntax) and [circuit examples](#circuit-examples)
- [Choose between a netlist and C# samples](#choosing-a-fourier-analysis)
- [Read the Fourier results in C#](#c-api)
- [Analyze a list of samples with `WaveformAnalyzer`](four-waveform-analyzer.md#waveformanalyzer-in-c)
- [Work through the Fourier calculations](four-theory.md#how-fourier-analysis-works-the-concept)

## How `.FOUR` Works

Add a `.FOUR` line to a netlist containing `.TRAN`.

```spice
.TRAN 1u 10m 0 2u
.FOUR 1k V(OUT)
```

At 1 kHz each cycle takes 1 ms. The run ends at 10 ms, so the
measurement covers **9 ms to 10 ms**. If the output contains a 1 V
tone at 1 kHz and a 0.1 V tone at 2 kHz, expect about **10% THD**.
The [circuit examples](#circuit-examples) include this test.

The calculator does not test whether the circuit has settled. Extend the
run if the result changes when you move the analysis window later.

## Syntax

```spice
.FOUR <fundamental_frequency> <expr1> [<expr2> ...]
```

| Parameter | Description |
|-----------|-------------|
| `fundamental_frequency` | Positive, finite repetition frequency in hertz. |
| `expr` | Signal expression, e.g. `V(OUT)`, `I(V1)`. |

For multiple signals, list the expressions on the same line, as in
`.FOUR 60 V(LINE) I(VLOAD)`. You can also use a parameter, as in
`.FOUR {freq} V(IN) V(OUT)`. The reader evaluates the frequency when
it reads the statement, before individual [`.STEP`](step.md) runs begin.

## The Idea, In Plain Language

A Fourier series approximates a periodic signal with three ingredients.

- One **fundamental** tone at the repeat rate (for a 1 kHz buzzer, that is 1 kHz).
- **Harmonics** at integer multiples of the fundamental, such as 2, 3 or 4 kHz.
- A **DC** component equal to the average over one period.

A pure sine has only the fundamental. Clipping that sine introduces harmonics
whose amplitudes depend on how much of the waveform is clipped.

**THD** compares the combined root mean square (RMS) amplitude of the measured higher harmonics
to the fundamental's RMS amplitude. A result of 10% means the higher harmonics
together have one tenth the RMS amplitude of the fundamental. A result near
zero can still hide noise or distortion beyond the measured harmonics.

---

## Choosing a Fourier analysis

<a id="two-fourier-paths--read-this-before-the-examples"></a>Use `.FOUR` to measure the final cycle of a transient simulation.
If you already have evenly spaced samples and want to analyze the full
recording, use [`WaveformAnalyzer`](four-waveform-analyzer.md).

| Aspect | `WaveformAnalyzer` (C#) | `.FOUR` (netlist) |
|--------|---------------------------------------------|--------------------------------|
| How you invoke it | Call `WaveformAnalyzer.THD(...)` / `FFT(...)` from C# on samples you collected | Write `.FOUR 1k V(OUT)` in the netlist |
| Transform used | Least-squares fit for `THD` and a zero-padded `FFT` for the spectrum, both over the **whole** capture | Resample the **last complete period**, correlate at exact harmonics |
| Sample spacing | Supply uniformly spaced samples | Automatic resampling of the final period |
| Phase | **Not computed** — magnitude only | Cosine-referenced phase in degrees |
| THD harmonics | Harmonics `2 … numHarmonics+1` (default **2–11**) strictly below Nyquist | Harmonics 2–9 at exact multiples of $f_0$ |
| Normalized dB | Not provided | Provided per harmonic |
| Result you get | A `double` THD %, or a raw `List<(double Frequency, double Magnitude)>` | Structured `model.FourierAnalyses` |

## `.FOUR` Netlist Support

### How The Analysis Runs, Step By Step

Use the [C# example](#c-api) to inspect the results after a run. The
following steps explain how the calculator turns transient points into
a list of harmonics.

| Step | What it does | Why |
|------|--------------|-----|
| 1 | Run the `.TRAN` simulation. | `.FOUR` needs a transient waveform to analyze. |
| 2 | Collect the requested signal samples during the run (via the same export event used by `.MEAS`). | Captures `V(OUT)` over time. |
| 3 | Compute one period $T = 1 / f_0$. | $f_0$ from your `.FOUR` line defines what "one cycle" means. |
| 4 | Select the **last complete period** before the final time. | The first cycles often contain startup transients; the last settled cycle is the steady-state answer. |
| 5 | Resample that period onto evenly spaced points. | Transient steps are non-uniform; the correlation math needs even spacing. |
| 6 | Correlate against $\cos$/$\sin$ at exactly $f_0, 2 \cdot f_0, \ldots$. | Measures each harmonic at its *true* frequency — no FFT bin rounding. |
| 7 | Convert to magnitude, phase, normalized magnitude, and dB. | The human-readable per-harmonic numbers. |
| 8 | Compute THD from harmonics 2–9 vs. harmonic 1. | One distortion figure of merit. |
| 9 | Store a structured result per signal. | Read it later from `model.FourierAnalyses`. |

#### Worked trace: what `.FOUR 1k V(OUT)` produces

Take the *sine plus second harmonic* netlist below, with `.TRAN 1u 10m 0 2u`.
Follow the steps:

$$
V(OUT) \approx
\sin(2\pi \cdot 1\,\text{kHz} \cdot t) +
0.1 \cdot \sin(2\pi \cdot 2\,\text{kHz} \cdot t)
$$

- **Step 3** — $f_0 = 1 \text{ kHz}$, so $T = 1 \text{ ms}$.
- **Step 4** — the run is `10 ms` = 10 periods. The reader keeps the window
  roughly `9 ms … 10 ms` (the last whole period).
- **Step 5** — that 1 ms slice is resampled to evenly spaced points.
- **Step 6** — correlating at `1 kHz` finds a strong match (the `sin` term);
  at `2 kHz` a weaker match (the `0.1` term); at `3–9 kHz` ≈ 0.
- **Step 7–8** — the result becomes:

| Harmonic | Frequency | Magnitude | Normalized | Normalized dB |
|----------|-----------|-----------|------------|---------------|
| 0 (DC) | `0` | ≈ `0` | — | — |
| 1 | `1 kHz` | ≈ `1.0` | `1.0` | `0 dB` |
| 2 | `2 kHz` | ≈ `0.1` | `0.1` | `-20 dB` |
| 3–9 | `3–9 kHz` | ≈ `0` | ≈ `0` | very negative |

  $\text{THD} = 100 \cdot \sqrt{0.1^2 + 0^2 + \ldots} / 1.0 \approx 10\%$,
  and $\text{phase}_1 \approx -90^\circ$
  (a pure `sin` against a cosine reference).

That whole table is what you read back from one `FourierAnalysisResult` —
no FFT code, no manual period trimming.

> `WaveformAnalyzer.THD` fits the entire capture and returns a single percentage.
> Its default harmonic range is 2–11, limited to frequencies below Nyquist.

### C# API

Save the **Sine plus second harmonic** circuit below as `harmonics.cir` and
run this console program with `dotnet run -- harmonics.cir`. Each transient
simulation produces one result per requested signal.

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var compilation = SpiceCompiler.CompileFile(args[0]);
var model = compilation.Model
    ?? throw new InvalidOperationException(string.Join(Environment.NewLine, compilation.Diagnostics));
foreach (var simulation in model.Simulations)
    simulation.Execute(model.Circuit);

foreach (var result in model.FourierAnalyses)
{
    if (!result.Success)
    {
        Console.Error.WriteLine(result.ErrorMessage);
        continue;
    }

    Console.WriteLine($"{result.SignalName}  f0 = {result.FundamentalFrequency} Hz" +
                      $"  THD = {result.TotalHarmonicDistortionPercent:F1} %");

    foreach (var h in result.Harmonics)
        Console.WriteLine($"  h{h.HarmonicNumber} @ {h.Frequency} Hz : " +
                          $"mag={h.Magnitude:F4}  {h.NormalizedMagnitudeDecibels:F1} dB" +
                          $"  phase={h.PhaseDegrees:F0} deg");
}
```

Expect harmonic 1 near `1.0` (`0 dB`), harmonic 2 near `0.1` (`-20 dB`)
and THD near `10%`. The DC row contains the signed average and uses `NaN`
for phase and both normalized fields.

`FourierAnalysisResult`:

| Field | Meaning |
|-------|---------|
| `SignalName` | Analyzed expression, e.g. `V(OUT)`. |
| `SimulationName` | Transient simulation that produced this result. |
| `FundamentalFrequency` | Frequency passed to `.FOUR`. |
| `TotalHarmonicDistortionPercent` | THD from harmonics 2–9. |
| `Harmonics` | Rows for DC and harmonics 1–9. |
| `Success` | `true` when a complete final-period result was computed. |
| `ErrorMessage` | Reason the result failed, when `Success` is `false`. |

Harmonic row: `HarmonicNumber`, `Frequency`, `Magnitude`,
`PhaseDegrees` (cosine reference), `NormalizedMagnitude`,
`NormalizedMagnitudeDecibels`.

### Circuit examples

Each "expected" table below is what *theory* predicts and what `.FOUR` reports
for sufficiently settled simulations with small enough time steps.

**Sine plus second harmonic**

![V1 produces a 1 kHz sine wave at A. V2 adds a 2 kHz sine wave in series, so OUT contains both tones.](../figures/four-schematic.svg)

```spice
Second harmonic distortion
V1 A 0 SIN(0 1 1k)
V2 OUT A SIN(0 0.1 2k)
R1 OUT 0 1k
.TRAN 1u 10m 0 2u
.FOUR 1k V(OUT)
.END
```

| Result | Predicted |
|--------|-----------|
| harmonic 1 magnitude | `1` |
| harmonic 2 magnitude | `0.1` (`-20 dB` normalized) |
| THD | `10%` |

![The output peak occurs slightly earlier than the peak at A. The spectrum shows 1 V at 1 kHz and 0.1 V at 2 kHz.](../figures/four-plot.svg)

The top panel compares the final cycle at `A` and `OUT`. The difference
is small in the waveform, but the second bar in the spectrum makes it
easy to measure. Its height is one tenth of the first bar, giving about
10% THD. See [the calculation](four-theory.md#worked-math-examples).

**Pure sine**

```spice
Pure sine Fourier analysis
V1 IN 0 SIN(0 1 1k)
R1 IN 0 1k
.TRAN 1u 10m 0 2u
.FOUR 1k V(IN)
.END
```

| Result | Predicted |
|--------|-----------|
| harmonic 1 magnitude | `1` |
| harmonics 2–9 | near `0` |
| THD | near `0%` |

**Square wave odd harmonics**

```spice
Square wave Fourier analysis
V1 OUT 0 PULSE(-1 1 0 100n 100n 500u 1m)
R1 OUT 0 1k
.TRAN 1u 10m 0 2u
.FOUR 1k V(OUT)
.END
```

| Result | Predicted |
|--------|-----------|
| harmonic 2 | near `0` |
| harmonic 3 normalized | about `0.333` |
| harmonic 5 normalized | about `0.2` |
| harmonic 7 normalized | about `0.143` |

![The last cycle of a square wave and its first nine harmonics. The strongest bars occur at 1, 3, 5, 7 and 9 kHz.](../figures/square-plot.svg)

The bars show magnitudes in volts. To compare them with the normalized
values in the table, divide each by the first bar. For example, the
third harmonic gives `0.424 / 1.273 ≈ 0.333`. The reported THD includes
harmonics 2 through 9, so it leaves out higher tones in the square wave.

**RC low-pass at cutoff** (`R = 1k`, `C = 159.154943n` → `fc ≈ 1 kHz`)

```spice
RC low-pass Fourier analysis
V1 IN 0 SIN(0 1 1k)
R1 IN OUT 1k
C1 OUT 0 159.154943n
.TRAN 1u 10m 0 2u
.FOUR 1k V(IN) V(OUT)
.END
```

| Result | Predicted |
|--------|-----------|
| `V(IN)` harmonic 1 | `1` |
| `V(OUT)` harmonic 1 | `≈ 0.707` |
| `V(IN)` phase | about `-90 deg` |
| `V(OUT)` phase | about `-135 deg`, a shift of `-45 deg` relative to the input |

**Low-pass harmonic cleanup**

```spice
Low-pass harmonic cleanup
V1 IN 0 SIN(0 1 1k)
V3 IN MID SIN(0 0.2 3k)
R1 MID OUT 1k
C1 OUT 0 159.154943n
.TRAN 1u 10m 0 2u
.FOUR 1k V(MID) V(OUT)
.END
```

| Result | Predicted |
|--------|-----------|
| `V(MID)` THD | about `20%` |
| `V(OUT)` THD | about `9%` (filter attenuates the 3 kHz harmonic) |

**Wrong fundamental frequency** — source is 1 kHz but `.FOUR` asks for 900 Hz:

```spice
Wrong fundamental frequency example
V1 IN 0 SIN(0 1 1k)
R1 IN 0 1k
.TRAN 1u 10m 0 2u
.FOUR 900 V(IN)
.END
```

The 900 Hz window spans about 1.11 cycles of the input. Spectral leakage
gives an apparent fundamental near 0.94 V and roughly 21% THD even though
the source is a pure sine. Use `.FOUR 1k V(IN)` to match the source frequency.

### `.TRAN` guidance

These rules matter for `.FOUR` and also matter when using `WaveformAnalyzer`
directly:

- **Simulate enough periods** so startup behavior settles before the final time
  (e.g. `.TRAN 1u 10m 0 2u` = ten periods of a 1 kHz wave).
- **Limit the maximum step.** To resolve up to the 9th harmonic of a 1 kHz
  analysis (9 kHz, ~111 µs period), a 2 µs step gives ~55 samples per
  9th-harmonic period. Aim for ≥ 20 samples/period for rough THD, 50–100 for
  good magnitudes.
- **Watch for unsettled output**: if fundamental magnitude or THD changes when
  you increase `tstop`, the final cycle is not steady state yet.
- **For filters**, analyze input and output together to compare attenuation and
  THD before/after.

### Troubleshooting

| Symptom | Likely cause | Check |
|---------|--------------|-------|
| No result | Missing `.TRAN` or invalid statement | Check the compilation diagnostics. |
| `Success` is false | Too few finite samples or an incomplete period | Read `ErrorMessage` and check `.TRAN` start and stop times. |
| Harmonics appear in a pure sine | Wrong $f_0$, coarse step, or unsettled waveform | Match $f_0$ to the source; reduce max step. |
| THD changes when `tstop` changes | Final waveform not settled | Simulate more periods. |
| THD is `NaN` despite `Success` | Fundamental magnitude is at most `1e-12` | Verify the signal and reference frequency. |
| Phase is `NaN` | DC row or harmonic magnitude at most `1e-12` | Inspect the magnitude before interpreting phase. |

### Limitations

- The exported samples must span at least a full period, with at least two
  finite samples in the final period. Interpolation cannot recover missed edges.
- `.FOUR` reports DC and harmonics 1–9. THD uses harmonics 2–9.
- The API exposes structured results, not LTspice's exact textual report.
- Phase uses a cosine reference and may not match other simulators.
- Accuracy always depends on step size, settling, and capture length.

<a id="mna-view"></a>

## When Fourier analysis reads the waveform

`.FOUR` collects the requested signals at the output points of each transient
simulation. The Fourier calculation runs after the final point and leaves
the [modified nodal analysis](solver/mna.md) (MNA) matrix unchanged. A separate `.SAVE` is optional.

For the transient solve path, see [.TRAN](tran.md#mna-view).

---

## See Also

- [.TRAN](tran.md) — produces the transient samples Fourier analysis consumes.
- [.MEAS](meas.md) — other transient post-processing measurements.
- [`WaveformAnalyzer`](../../SpiceSharpParser/Analysis/WaveformAnalyzer.cs) — the
  working FFT/THD/RMS source.
- <a id="waveformanalyzer-in-c"></a><a id="what-you-can-do-today-waveformanalyzer-c"></a><a id="runnable-end-to-end-example"></a>[Run the WaveformAnalyzer example](four-waveform-analyzer.md#runnable-end-to-end-example) to calculate distortion from captured samples.
- <a id="method-signatures"></a><a id="the-real-api"></a>[Method signatures](four-waveform-analyzer.md#method-signatures) list the inputs and return types for `FFT`, `THD` and `RMS`.
- <a id="sampling-and-computation"></a><a id="how-it-actually-computes-be-aware-of-these"></a>[Sampling and computation](four-waveform-analyzer.md#sampling-and-computation) explains how the sample interval affects the spectrum.
- <a id="how-fourier-analysis-works-the-concept"></a><a id="fundamental-frequency"></a><a id="harmonics-and-thd"></a><a id="math-background"></a><a id="correlation-in-plain-language"></a><a id="discrete-formulas"></a><a id="magnitude-and-phase"></a><a id="normalized-magnitude-and-db"></a><a id="thd"></a><a id="worked-math-examples"></a><a id="algorithm-used-by-four"></a>[Fourier theory](four-theory.md#how-fourier-analysis-works-the-concept) explains phase, distortion, normalization and the algorithm used by `.FOUR`.
