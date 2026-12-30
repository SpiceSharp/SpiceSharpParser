# Triodes · How the grid controls plate current

[Vacuum tubes](README.md) · [Power tubes](power-tubes-junior-guide.md) · [Animated Triode Lab](../../interactive/triode-junior-animation.html) · [How Pentodes Work](pentode-junior-guide.md) · [Tube labs](tube-circuits-junior-labs.md) · [Koren model](koren-tube-model-guide.md)

The three active electrodes are the plate (P), grid (G) and cathode (K). A triode can amplify a signal because a change in grid voltage changes the current supplied through the plate. The choice of output node determines whether the output rises or falls.

## First experiment

Fix the plate at 250 V and move the grid from −4 V to +1 V. Does twice the grid voltage change always give twice the change in current?

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
ECC83 grid-voltage sweep at fixed plate voltage
.INCLUDE "standard-analog.lib"
VP p 0 250
VG g 0 -2
X1 p g 0 ECC83
.DC VG -4 1 0.5
.SAVE I(VP) I(VG)
.END
```

Both voltage sources deliver current to the tube. Negate the saved branch currents to read them as current into the device. `.DC` overrides the value on `VG` during the sweep.

| Grid voltage | Plate current | What to notice |
| ---: | ---: | --- |
| −4 V | 6.52 µA | Near cutoff, the model still passes a small current. |
| −2 V | 1.195 mA | The current is now measured in milliamperes. |
| −1.5 V | 2.125 mA | A 0.5 V change adds about 0.93 mA. |
| +1 V | 8.702 mA | The grid also draws about 0.5 mA. |

The [JJ ECC83S data sheet](https://www.jj-electronic.com/images/stories/product/preamplifying_tubes/pdf/ecc83s.pdf) lists a typical 1.2 mA at 250 V and −2 V. The positive-grid point illustrates the model’s conduction rule. It is not a recommended operating condition.

## Key ideas

The heated cathode emits electrons. A positive plate attracts them. A negative grid near the cathode limits how many reach the plate. Electron travel and conventional current point in opposite directions.

![Three glass-tube cross-sections showing an ECC83 triode in Cutoff at -4 V, Class A Sweet Spot at -2 V, and Positive-Grid Overdrive at +1 V.](../../figures/triode-how-it-works-diagram.svg)

Use **grid-to-cathode voltage** `V(g,k) = V(g) − V(k)`, even when the cathode is above ground. In this model, positive `V(g,k)` activates a grid current term. At negative bias the model still has a very large grid-to-cathode resistance, so the current is tiny. Capacitance can also load the driving circuit at high frequencies.

## Reading the two circuits

![Side-by-side schematics comparing an inverting ECC83 common-cathode voltage amplifier against a non-inverting 12BH7A cathode follower buffer.](../../figures/triode-circuits-schematic-diagram.svg)

### Worked Example 1 · Find the bias

With a grid at 0 V and a cathode at +1.318 V, the controlling voltage is −1.318 V. A 1.5 kΩ cathode resistor carries `1.318 / 1500 ≈ 0.879 mA`. You can reproduce this in [lab 1](tube-self-bias-junior-guide.md).

### Worked Example 2 · Predict the direction of gain

Put a 100 kΩ resistor between a 250 V supply and the plate. A 0.10 mA increase in plate current adds 10 V to the resistor drop. The plate voltage therefore **falls by 10 V**. In the first experiment an ideal source fixed the plate at 250 V, so there was no voltage gain to observe.

![Two-panel comparison: ECC83 Common-Cathode Gain Stage on the left showing steep inverting -59x boost, and 12BH7A Cathode Follower on the right tracking Vin right-side-up at +0.93x.](../../figures/triode-two-circuits-plot.svg)

### Worked Example 3 · Follow the cathode

Take the output from a resistor under the cathode. When current increases, the cathode rises and makes the grid less positive relative to it. This local feedback keeps the voltage gain close to, and usually below, one. The follower can drive a lower impedance than a comparable plate output.

### Worked Example 4 · Estimate small-signal gain

For a grounded cathode with no additional load, approximate the gain by `−μ × RP / (rp + RP)`. At the [JJ operating point](https://www.jj-electronic.com/images/stories/product/preamplifying_tubes/pdf/ecc83s.pdf), `μ = 100` and `rp = 62.5 kΩ`. With a 100 kΩ plate resistor that gives about −61.5 V/V. The estimate assumes those local parameters. The loaded circuit settles at a different bias, so recalculate with `.AC` before comparing.

![Two-panel comparison across all seven built-in triodes: local amplification factor μ with rp and Ip on the left, and bare CGP versus effective Miller input capacitance on the right.](../../figures/triode-seven-tubes-plot.svg)

## Guided Exercises in the Animated Triode Lab

1. Hold the plate voltage fixed. Move the grid toward zero and watch the change in current.
2. Compare the plate and cathode outputs. Identify which moves in the same direction as the grid.
3. Compare two tube types at matched voltages. Check the axis scales before comparing slopes. A steeper curve means a larger current change per volt at that point.

## Compare a gain stage and follower in C#

Use the change between two DC outputs to check the direction of the response. The two examples use different tube types and bias conditions. The first plate falls from about 200.3 V to 141.5 V. The follower cathode rises from about 106.4 V to 143.7 V.

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

// 1) ECC83 Gain Stage: measure plate voltage at two grid biases
foreach (double vg in new[] { -2.0, -1.0 })
{
    var c = new Circuit(
        new VoltageSource("VB", "b", "0", 250.0),
        new Resistor("RP", "b", "p", 100_000.0),
        new VoltageSource("VG", "g", "0", vg));
    analog.AddEcc83(c, "X1", "p", "g", "0");
    Console.WriteLine($"Gain Stage (ECC83):  Vin = {vg,5:F1} V  ->  Vout(plate) = {ReadNodeV(c, "p"),6:F1} V");
}

// 2) 12BH7A Cathode Follower: measure the cathode as the grid voltage rises
foreach (double vin in new[] { 100.0, 140.0 })
{
    var c = new Circuit(
        new VoltageSource("VB", "b", "0", 250.0),
        new VoltageSource("VIN", "g", "0", vin),
        new Resistor("RK", "k", "0", 18_000.0));
    analog.Add12Bh7A(c, "X1", "b", "g", "k");
    Console.WriteLine($"Follower (12BH7A):   Vin = {vin,5:F1} V  ->  Vout(cath.) = {ReadNodeV(c, "k"),6:F1} V");
}

static double ReadNodeV(Circuit c, string node)
{
    var op = new OP("op");
    var v = new RealVoltageExport(op, node);
    double val = 0;
    foreach (int _ in op.Run(c)) val = v.Value;
    return val;
}
```

## Model details

This fragment isolates the plate and positive-grid current terms. It assumes cathode-referenced voltages and fitted coefficients. See the [complete model walkthrough](koren-tube-model-guide.md) for definitions and units.

```csharp
double x  = kp * (1.0 / mu + (vgk + vct) / Math.Sqrt(kvb + vpk * vpk));   // 1. Control term
double sp = Math.Log(1.0 + Math.Exp(Math.Min(30.0, x))) + Math.Max(x - 30.0, 0.0); // 2. Smooth ReLU
double e1 = Math.Max(vpk, 0.0) * sp / kp;                                 // 3. Effective volts
double ip = (2.0 / kg1) * Math.Pow(e1, ex);                               // 4. Plate current (A)
double ig = vgk > 0.0 ? ig1 * Math.Pow(vgk, 1.5) : 0.0;                   // + Grid diode when Vgk > 0
```

## Check your understanding

Does a grid at +100 V relative to ground always draw substantial current?

<details>
<summary>Answer (click to expand)</summary>

No. If the cathode is at +102 V, the grid is at −2 V relative to the cathode. Use the difference between the two nodes.

</details>

## Related resources

- [workbench](../../interactive/power-tubes-junior-lab.html)
- [`ecc83-12bh7a.cir`](../../../../circuits/vacuum-tubes/ecc83-12bh7a.cir)
- [`standard-analog.lib`](../../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib)
- [Koren Knob Playground](../../interactive/koren-junior-playground.html)
- [300B Single-Ended Triode HiFi Cookbook](../../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md)
