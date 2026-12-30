# Tube lab 1 · Self-bias and the cathode bypass capacitor

[Open lab 1](../../interactive/tube-self-bias-lab.html) · [All labs](tube-circuits-junior-labs.md) · [How Triodes Work](triode-junior-guide.md) · [Lab 2 Guide: Push-Pull →](tube-push-pull-junior-guide.md)

## First experiment

Can a capacitor raise AC gain without changing the DC bias? Compare the two values of `CK` at the first sweep frequency, 10 Hz.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
ECC83 cathode bypass cap comparison
.INCLUDE "standard-analog.lib"
.PARAM ckval=22u
VB b 0 250
RP b p 100k
VIN g 0 DC 0 AC 1
RK k 0 1.5k
CK k 0 {ckval}
X1 p g k ECC83
.STEP PARAM ckval LIST 1u 22u
.AC DEC 15 10 20k
.SAVE VM(p)
.END
```

**Expected result** — With `1u`, `VM(p)` starts near 31.87 V. With `22u` it starts near 49.79 V. Both approach 61.2 V at the upper end of the sweep. The unit AC input makes these magnitudes numerically equal to voltage gain.

## Key ideas

The grid sits at zero DC volts. Cathode current through `RK` raises the cathode voltage, so the grid voltage relative to the cathode becomes negative. At DC an ideal bypass capacitor is open. At 10 Hz the 22 µF capacitor has about 723 Ω of reactance, compared with about 15.9 kΩ for 1 µF. The larger capacitor reduces cathode feedback at that frequency.

## Reading the circuit and plots

Trace the path from the cathode to ground through the resistor and capacitor. In the gain plot, compare the curves at the same frequency. Use the midband plateau of each curve as the reference for locating its low-frequency corner.

![Lab 1 schematic showing ECC83 self-bias with RG tying the grid to 0 V, RK lifting the cathode to +1.32 V, and CK bypassing AC to ground.](../../figures/tube-lab-self-bias-diagram.svg)

![Lab 1 self-bias plot comparing CK = 22 uF, CK = 1 uF bass shelf, and unbypassed RK frequency response on the left, and the gain versus H2 distortion tradeoff on the right.](../../figures/tube-lab-self-bias-plot.svg)

## Try the interactive lab

[Open lab 1](../../interactive/tube-self-bias-lab.html). Choose preset 1 and record the bias. Switch to preset 2, which removes the bypass capacitor. Compare the gain with preset 3, which uses 1 µF. Look for a change in bass response even when the idle voltage barely moves.

## C# example

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
var circuit = new Circuit(
    new VoltageSource("VB", "b", "0", 250.0),
    new Resistor("RP", "b", "p", 100_000.0),
    new Resistor("RG", "g", "0", 1_000_000.0), // Grid return to ground
    new Resistor("RK", "k", "0", 1_500.0));    // Cathode bias resistor
analog.AddEcc83(circuit, "X1", "p", "g", "k");

var op = new OP("op");
var vp = new RealVoltageExport(op, "p");
var vk = new RealVoltageExport(op, "k");
var ib = new RealPropertyExport(op, "VB", "i");

foreach (int _ in op.Run(circuit))
    Console.WriteLine($"Vp = {vp.Value:F1} V,  Vk = +{vk.Value:F2} V (Vgk = -{vk.Value:F2} V),  Ip = {-ib.Value * 1000:F2} mA");
```

## Check your understanding

Why does the gain difference shrink at higher frequencies?

<details>
<summary>Answer (click to expand)</summary>

Both capacitors eventually present a low impedance compared with the impedance at the cathode. Read the gain as a small-signal slope. A large input can drive the tube out of its linear range.

</details>

## Related resources

- [ecc83-12bh7a.cir](../../../../circuits/vacuum-tubes/ecc83-12bh7a.cir)
- [ecc83-el84-single-ended.cir](../../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir)
