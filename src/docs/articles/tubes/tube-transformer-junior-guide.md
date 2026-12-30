# Tube lab 3 · Matching a tube to a speaker

[Open lab 3](../../interactive/tube-transformer-lab.html) · [All labs](tube-circuits-junior-labs.md) · [← Lab 2 Guide](tube-push-pull-junior-guide.md) · [Lab 4 Guide: Overdrive & Tone →](tube-guitar-overdrive-junior-guide.md)

## First experiment

Predict what impedance the 8 Ω resistor presents to the EL84. Then inspect the speaker waveform with `.FOUR`.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
EL84 single-ended output transformer (5.2 kΩ : 8 Ω)
.INCLUDE "standard-analog.lib"
VB b 0 250
VS s 0 250
VG g 0 DC -7.3 SIN(-7.3 5.5 1k)
X1 p s g 0 EL84
LPRI b p 15
LSEC spk 0 23.08m
K1 LPRI LSEC 0.998
RSPK spk 0 8
.TRAN 5u 4m 2m 5u
.FOUR 1k V(spk)
.END
```

**Expected result** — The inductance ratio is `15 / 0.02308 ≈ 650`. Its square root gives the approximate turns ratio of 25.5 to 1. In the ideal midband approximation the primary sees `650 × 8 Ω ≈ 5.2 kΩ`. The transient example reports roughly 10.6% THD at this drive level.

## Key ideas

The turns ratio scales voltage. The inverse ratio scales current, so their quotient, impedance, scales with the square of the turns ratio. The model includes finite magnetizing inductance and coupling below unity. A resistor stands in for the speaker. Core saturation, losses in iron and the frequency dependence of a real speaker are outside this model.

## Reading the circuit and plots

Read the load line where it passes through the idle point. A smaller reflected resistance makes the line steeper on a plot of current against voltage. The EL34 comparison uses a different device from the EL84 in this netlist.

![Matching a tube to a speaker — circuit diagram](../../figures/tube-lab-transformer-diagram.svg)

![Lab 3 transformer plot showing EL84 load lines for direct 8 ohm, 2 kOhm, and 5.2 kOhm on the left, and EL34 output power and H2 null at 1.45 kOhm versus reflected load on the right.](../../figures/tube-lab-transformer-plot.svg)

## Try the interactive lab

[Open lab 3](../../interactive/tube-transformer-lab.html). Compare presets 1 and 2. Multiply the displayed load by the square of the turns ratio and check the reflected impedance. Preset 3 uses an EL34. Its second-harmonic minimum applies only to that particular operating condition.

## C# example

At 1 kHz, compare the gain of a 1:1 transformer with the 25.5:1 version. The first model still includes coupled inductors. The AC magnitude is a linearized result, so measure output power separately in a driven transient.

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

foreach (var (name, lSec) in new[] { ("1:1 with 8 Ω load  ", 15.0), ("Matched 5.2k (25.5)", 15.0 / 650.0) })
{
    var c = new Circuit(
        new VoltageSource("VB", "b", "0", 250.0),
        new VoltageSource("VS", "s", "0", 250.0),
        new VoltageSource("VG", "g", "0", -7.3).SetParameter("acmag", 1.0),
        new Inductor("LPRI", "b", "p", 15.0),
        new Inductor("LSEC", "spk", "0", lSec),
        new MutualInductance("K1", "LPRI", "LSEC", 0.998),
        new Resistor("RSPK", "spk", "0", 8.0));
    analog.AddEl84(c, "X1", "p", "s", "g", "0");

    var ac = new AC("ac", new LinearSweep(1000.0, 1000.0, 1));
    var vSpk = new ComplexVoltageExport(ac, "spk");
    double vMag = 0;
    foreach (int _ in ac.Run(c, AC.ExportSmallSignal)) vMag = vSpk.Value.Magnitude;
    Console.WriteLine($"{name} -> Small-signal voltage gain = {vMag:F3} V/V");
}
```

## Check your understanding

What happens to the ideal reflected impedance if the simulated load changes to 4 Ω?

<details>
<summary>Answer (click to expand)</summary>

It halves to about 2.6 kΩ. Recalculate the operating conditions before interpreting distortion. A simulated load change gives no assurance that a physical amplifier can drive it.

</details>

## Related resources

- [Lab 19: Output & Power Transformers](tube-output-power-transformer-junior-guide.md)
- [ecc83-el84-single-ended.cir](../../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir)
- [300B SET HiFi Cookbook](../../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md)
