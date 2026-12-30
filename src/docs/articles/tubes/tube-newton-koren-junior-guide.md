# Tube lab 13 · Finding the operating point by Newton iteration

[Open lab 13](../../interactive/tube-newton-koren-lab.html) · [Power tubes](power-tubes-junior-guide.md) · [How Triodes Work](triode-junior-guide.md) · [How Pentodes Work](pentode-junior-guide.md) · [All labs](tube-circuits-junior-labs.md) · [← Lab 12: Real-Time `.TRAN`](tube-realtime-tran-junior-guide.md) · [Lab 14: Blocking Distortion →](tube-blocking-distortion-junior-guide.md)

## First experiment

A 250 V supply and a 100 kΩ resistor feed an ECC83. Estimate the plate current once you know the DC plate voltage.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
ECC83 operating point and 1 kHz small-signal gain
.INCLUDE "standard-analog.lib"
VB b 0 250
RP b p 100k
VIN g 0 DC -1.5 AC 1
X1 p g 0 ECC83
.OP
.AC LIN 2 1k 2k
.MEAS OP vp_dc FIND V(p) AT=0
.MEAS AC gain_1k FIND VM(p) AT=1k
.END
```

**Expected result** — The operating point gives `vp_dc ≈ 172.32 V`. The resistor therefore carries `(250 − 172.32) / 100000 ≈ 0.777 mA`. The 1 kHz small-signal magnitude is about 59.54 V/V.

## Key ideas

For the grounded cathode in this circuit, define `F(v) = (250 − v) / 100000 − Ip(v, −1.5)`. The operating point has `F(v) = 0`. Newton’s update is `v − F(v) / F′(v)`. At 250 V the resistor supplies zero current while the model draws current, so the first correction should lower the plate voltage.

## Reading the circuit and plots

Find the intersection between the resistor load line and the tube characteristic. Then follow each tangent to its next estimate. The component count in the second panel concerns the implementation. It does not measure runtime or establish a fixed iteration count.

![Newton steps converging to the ECC83 load-line intersection and a comparison of native and subcircuit representations.](../../figures/tube-lab-newton-koren-plot.svg)

![Lab 13 architecture diagram showing the Newton-Raphson tangent companion loop accelerated by native C# Koren triode and pentode stamps.](../../figures/tube-lab-newton-koren-diagram.svg)

## Guided Exercises in Interactive Lab 13

1. Open the interactive lab with `?story=three` appended to the file name. Follow the initial estimate and each correction. The default grid setting is −1.35 V. Set it to −1.5 V before comparing the result with this example.
2. Compare the previous solution as a starting point (`?story=warm`) with the overdrive example (`?story=overdrive`). Look at how much the solution moves between samples.
3. In `?story=matrix`, compare the internal unknowns for the library subcircuit and the native device. Both representations must conserve current at the same external terminals.

## C# example

Run with `standard-analog.lib` in the working directory. This example selects the native device and measures the DC result only.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;

var options = new SpiceCompileOptions
{
    ConfigureReader = reader => reader.UseCustomComponents(),
};

var result = SpiceCompiler.CompileText(@"Native KorenTriode ECC83 Operating Point
.INCLUDE ""standard-analog.lib""
VB b 0 250
RP b p 100k
VG g 0 -1.5
X1 p g 0 ECC83
.OP
.MEAS OP v_plate FIND V(p) AT=0
.END", options);

if (!result.Success)
    throw new InvalidOperationException(string.Join(Environment.NewLine, result.Diagnostics));

foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

var measurement = result.Model.Measurements["v_plate"][0];
if (!measurement.Success)
    throw new InvalidOperationException("The operating point measurement failed.");

var triode = result.Model.Circuit.OfType<KorenTriode>().Single();
Console.WriteLine($"Entity: {triode.Name} ({result.Model.Circuit.Count} total entities), V(p) = {measurement.Value:F2} V");
```

## Check your understanding

Why might your interactive iteration count differ from a full run?

<details>
<summary>Answer (click to expand)</summary>

The interactive lab isolates a scalar equation. The full solver applies its own starting point, tolerances and convergence checks. The native implementation also changes the internal unknowns.

</details>
