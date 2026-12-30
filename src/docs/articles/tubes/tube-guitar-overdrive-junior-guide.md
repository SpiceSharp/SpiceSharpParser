# Tube lab 4 · Grid current and asymmetric clipping

[Open lab 4](../../interactive/tube-guitar-overdrive-lab.html) · [All labs](tube-circuits-junior-labs.md) · [← Lab 3 Guide](tube-transformer-junior-guide.md) · [Lab 5 Guide: Coupling & Bandwidth →](tube-coupling-bandwidth-junior-guide.md)

## First experiment

The source swings 2.2 V either side of −1.5 V. Predict the highest source voltage. Then compare it with the voltage at the grid after the 220 kΩ resistor.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
ECC83 grid-diode overdrive check
.INCLUDE "standard-analog.lib"
VB b 0 250
RP b p 100k
RG src g 220k
VIN src 0 DC -1.5 SIN(-1.5 2.2 1k)
X1 p g 0 ECC83
.TRAN 5u 4m 2m 5u
.FOUR 1k V(p)
.END
```

**Expected result** — The unloaded source reaches +0.7 V. Positive grid current causes a drop across `RG`, so the grid sees a smaller positive peak. The short verification run reports about 14.0% THD at the plate.

## Key ideas

As the grid becomes more positive, plate current rises and the plate voltage falls. At the opposite extreme plate current approaches cutoff and the plate voltage approaches the supply. These two limits have different shapes. For a closer look, add `.SAVE V(src) V(g) V(p)` and compare the three traces. The separate tone-control diagram shows a later stage outside this test.

## Reading the circuit and plots

Follow the signal from the input to the grid and then the plate. In the interactive lab, increase the drive while leaving the tone controls fixed. Compare the two peaks before changing any filter settings.

![Grid current and asymmetric clipping — plot](../../figures/tube-lab-overdrive-tone-plot.svg)

![Lab 4 schematic showing an ECC83 grid-stopper overdrive stage feeding a 3-knob passive FMV guitar tone stack.](../../figures/tube-lab-overdrive-tone-diagram.svg)

![Voltage buildup diagram tracing a 50 mV guitar pickup through V1A clean boost, Volume/Bright, V1B crunch, V2A cold-clipper, V2B cathode follower, and the passive FMV tone stack.](../../figures/tube-lab-guitar-rig-signal-flow-diagram.svg)

## Try the interactive lab

[Open lab 4](../../interactive/tube-guitar-overdrive-lab.html). Use presets 1 through 3 in sequence. Watch which peak flattens first. In preset 4 look at the tone-control curve separately. Filtering a waveform after clipping does not undo the nonlinear process.

## C# example

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

foreach (double vSrc in new[] { -1.5, 0.0, 3.0 })
{
    var c = new Circuit(
        new VoltageSource("VP", "p", "0", 250.0),
        new VoltageSource("VSRC", "src", "0", vSrc),
        new Resistor("RG", "src", "g", 220_000.0)); // 220 kΩ grid stopper
    analog.AddEcc83(c, "X1", "p", "g", "0");

    var op = new OP("op");
    var vg = new RealVoltageExport(op, "g");
    var ig = new RealPropertyExport(op, "VSRC", "i");
    foreach (int _ in op.Run(c))
        Console.WriteLine($"Vsrc = {vSrc,5:+0.0;-0.0} V  ->  Actual Grid Vg = {vg.Value,6:+0.000;-0.000} V  (Ig = {-ig.Value * 1e6,5:F1} µA)");
}
```

## Check your understanding

Would a spectrum alone tell you whether clipping sounds pleasant?

<details>
<summary>Answer (click to expand)</summary>

No. The spectrum describes this waveform under a specified drive. Listening comparisons also depend on frequency content, filtering and level matching.

</details>

## Related resources

- [Op-Amp Baxandall Guide](../audio/opamp-audio-junior-guide.md)
