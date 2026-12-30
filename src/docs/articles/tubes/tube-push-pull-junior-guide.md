# Tube lab 2 · Bias and cancellation in a push-pull stage

[Open lab 2](../../interactive/tube-push-pull-lab.html) · [All labs](tube-circuits-junior-labs.md) · [← Lab 1 Guide](tube-self-bias-junior-guide.md) · [Lab 3 Guide: Output Transformer →](tube-transformer-junior-guide.md)

## First experiment

Use one EL34 to see how grid voltage changes idle current. Predict which of the three grid settings draws the most current.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

foreach (var (label, vg1) in new[] { ("Bias 1", -14.0), ("Bias 2", -22.0), ("Bias 3", -38.0) })
{
    var c = new Circuit(
        new VoltageSource("VP", "p", "0", 360.0),
        new VoltageSource("VS", "s", "0", 260.0),
        new VoltageSource("VG", "g", "0", vg1));
    analog.AddEl34(c, "X1", "p", "s", "g", "0");

    var op = new OP("op");
    var i = new RealPropertyExport(op, "VP", "i");
    double ma = 0;
    foreach (int _ in op.Run(c)) ma = -i.Value * 1000.0;
    Console.WriteLine($"{label} (Vg1 = {vg1,5:F1} V)  ->  Idle Ip = {ma,6:F2} mA");
}
```

**Expected result** — At −14 V the model draws about 109.5 mA. At −22 V it draws about 29.8 mA. The more negative bias brings the tube closer to cutoff. At −38 V the idle current is about 0.01 mA. The labels in the loop identify example bias settings only.

The [Mullard EL34 data sheet](https://frank.pocnet.net/sheets/129/e/EL34.pdf) gives a 25 W anode dissipation limit. At −14 V, the simulated 360 V × 109.5 mA gives about 39.4 W. That example exceeds this limit. It is a model comparison only.

## Key ideas

A push-pull pair receives opposite signals. For matched devices the load sees a difference of two currents, `f(x) − f(−x)`. Constant terms and even powers cancel while odd powers add. Real imbalance leaves residual even harmonics. The operating point above contains no waveform, second tube or output transformer. Use the paired waveforms in the lab to study cancellation.

## Reading the circuit and plots

Compare the two plate currents over one cycle in the interactive lab. Follow their difference near the zero crossing. Reducing idle current can open a gap in which both devices conduct very little. Compare the spectrum before and after the change.

![Lab 2 schematic showing twin EL34 tubes driven out of phase into a center-tapped output transformer that cancels DC flux and H2 distortion.](../../figures/tube-lab-push-pull-diagram.svg)

![Crossover distortion and residual harmonics in single-ended and matched push-pull examples.](../../figures/tube-lab-push-pull-plot.svg)

![Opposite input waveforms, individual tube currents and the difference seen by the load for a matched pair.](../../figures/tube-lab-push-pull-waveforms-diagram.svg)

## Try the interactive lab

[Open lab 2](../../interactive/tube-push-pull-lab.html). Compare presets 2 and 3 at the point where the output crosses zero. Then choose preset 4 to introduce mismatch. Watch the second harmonic reappear when the two halves cease to match.

## Check your understanding

Can you determine the conduction angle from idle current alone?

<details>
<summary>Answer (click to expand)</summary>

No. You also need the signal amplitude and load. Class A conducts for the full cycle, class B for half a cycle per device, and AB lies between those limits. AB1 also requires operation without appreciable positive grid current.

</details>

## Related resources

- [Push-Pull EL34 HiFi Amplifier Cookbook Recipe](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md)
