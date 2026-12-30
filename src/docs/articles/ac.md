# .AC Statement

Use `.AC` to see which frequencies a circuit passes and how it shifts
their phase. The solver first finds the [DC operating point](op.md), then
estimates how the circuit responds to small changes around that point.
To see clipping or distortion from a large input, use [`.TRAN`](tran.md)
and [`.FOUR`](four.md).

## Typical Usage

This low-pass filter passes slow changes and attenuates fast ones. The
resistor and capacitor set the frequency where the output starts to drop
appreciably.

![R1 connects IN to OUT. C1 connects OUT to ground, forming a low-pass filter.](../figures/ac-schematic.svg)

```spice
Low-pass filter
V1 IN 0 AC 1
R1 IN OUT 1k
C1 OUT 0 1u
.AC DEC 10 1 1MEG
.SAVE AC VM(OUT) VP(OUT)
.END
```

Read `.AC DEC 10 1 1MEG` as a sweep from 1 Hz to 1 MHz with ten steps
for every tenfold increase in frequency. With a 1 V input, the output
magnitude in volts equals the numerical gain.

| Frequency | Approximate `VM(OUT)` | Interpretation |
|---|---:|---|
| 1 Hz | 1.000 V | Almost the entire input gets through. |
| 100 Hz | 0.847 V | The output is already smaller. |
| 1 kHz | 0.157 V | Only about 16% of the input amplitude remains. |

At the cutoff $1/(2\pi RC) \approx 159.15$ Hz, expect approximately 0.707 V
and $-\pi/4$ radians. The logarithmic sweep samples frequencies on either
side of the cutoff. Look for the change between samples.

![Bode plot of simulated gain and phase. At 159 Hz the response passes through −3.01 dB and −45 degrees.](../figures/ac-plot.svg)

Both panels use the same frequency axis. The top panel converts the
gain to decibels with `20 × log10(VM(OUT))` for the 1 V input. The
lower panel converts `VP(OUT)` from radians to degrees. The orange
markers show the calculated cutoff between sweep samples.

Use **`VM(OUT)` for magnitude**. Plain `V(OUT)` gives only one component
of the AC result and can make a filter appear to attenuate too much.

| AC export | Returned value |
|---|---|
| `V(OUT)` or `VR(OUT)` | Real component in volts |
| `VI(OUT)` | Imaginary component in volts |
| `VM(OUT)` | Magnitude in volts |
| `VDB(OUT)` | $20\log_{10}$ of the magnitude in volts |
| `VP(OUT)` | Phase in radians |

See [AC measurements](meas.md#ac-measurements) for a bandwidth example.

## AC Sources

Give at least one independent source a nonzero AC magnitude to excite the circuit.

```spice
V1 IN 0 DC 0 AC 1 0
```

The `AC` keyword is followed by magnitude and optional phase in degrees.
Here `DC 0` sets the bias, `AC 1` sets the amplitude and the last `0`
sets the phase. The output export `VP` reports radians. If every output
is zero, check for a missing `AC` setting. A transient `SIN(...)` waveform
alone does not excite an AC sweep.

## Syntax

```
.AC DEC <points> <fstart> <fstop>
.AC OCT <points> <fstart> <fstop>
.AC LIN <points> <fstart> <fstop>
```

| Parameter | Description |
|-----------|-------------|
| `DEC` | *points* per decade (a tenfold frequency change) |
| `OCT` | *points* per octave (a doubling of frequency) |
| `LIN` | Linear sweep — *points* total between fstart and fstop |
| `fstart` | Starting frequency (Hz). Must be > 0 for DEC/OCT |
| `fstop` | Ending frequency (Hz) |

## Examples

```spice
* 10 points per decade from 1 Hz to 1 MHz
.AC DEC 10 1 1MEG

* 100 linearly spaced points from 60 Hz to 10 kHz
.AC LIN 100 60 10K

* 5 points per octave from 100 Hz to 100 kHz
.AC OCT 5 100 100K
```

## C# API

Save the filter as `filter.cir` and run the console program with
`dotnet run -- filter.cir`.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var compilation = SpiceCompiler.CompileFile(args[0]);
var model = compilation.Model
    ?? throw new InvalidOperationException(string.Join(Environment.NewLine, compilation.Diagnostics));
var sim = model.Simulations.OfType<ACWithEvents>().Single();
var magnitude = model.Exports.Single(e => e.Name == "VM(OUT)");
var phase = model.Exports.Single(e => e.Name == "VP(OUT)");
sim.EventExportData += (s, args) =>
{
    Console.WriteLine($"{sim.Frequency} Hz, {magnitude.Extract()} V, {phase.Extract()} rad");
};
sim.Execute(model.Circuit);
```

<a id="mna-view"></a>

## Why the solver uses complex voltages

At each frequency, **[modified nodal analysis](solver/mna.md) (MNA)** uses complex numbers
to represent both magnitude and phase. A device contributes terms to a
matrix of circuit equations. These terms are called its *stamp*.
For a frequency $f$ in hertz, $s = j2\pi f$, where $j^2=-1$.

| Device | Contribution to the AC equations |
|--------|---------------------------------|
| Capacitor | Admittance $sC$, relating current to voltage. |
| Inductor | Branch equation $V = sLI$. |
| Nonlinear device | Local slope of its current or voltage curve at the operating point. |
| AC source | Complex voltage or current on the right-hand side. |

For a worked explanation, see the
[frequency-domain matrix](solver/analyses.md#frequency-domain-matrix).

---

**[Beginner path · 6 of 7](../learning-paths.md#beginner)** · [← Capacitor charging](tran.md) · [Measure rise time →](meas.md)
