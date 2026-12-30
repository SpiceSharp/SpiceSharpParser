# Tube lab 10 · Plate and screen dissipation at idle

[Open lab 10](../../interactive/tube-soa-dissipation-lab.html) · [All labs](tube-circuits-junior-labs.md) · [← Lab 9 Guide](tube-volume-bright-cap-junior-guide.md) · [Lab 11 Guide →](tube-riaa-phono-junior-guide.md)

## First experiment

Calculate plate dissipation from the DC operating point, then inspect the screen separately. The example uses a 25 W plate reference and a 70% comparison threshold.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
EL34 idle plate and screen dissipation
.INCLUDE "standard-analog.lib"
VP p 0 350
VG2 g2 0 250
VG1 g1 0 -18.8
X1 p g2 g1 0 EL34
.OP
.MEAS OP plate_watts PARAM {-I(VP) * V(p)}
.MEAS OP screen_watts PARAM {-I(VG2) * V(g2)}
.END
```

**Expected result** — The EL34 model gives about 16.96 W at the plate and 1.72 W at the screen. The plate value is about 68% of 25 W. The comparison threshold is a teaching choice. It cannot certify hardware safety.

The [Mullard EL34 data sheet](https://frank.pocnet.net/sheets/129/e/EL34.pdf) gives a 25 W anode dissipation limit.

## Key ideas

Multiply each electrode’s voltage relative to the cathode by its current. Here the cathode is grounded. The sources supply current so the measurements negate SPICE’s source-current sign. For a signal, average the instantaneous product over a representative interval. Multiplying average voltage by average current can miss correlations between them.

## Reading the circuit and plots

On the voltage-current graph, locate the curve given by `I = 25 W / V`. For example, at 350 V it crosses 71.4 mA. The curve shows only a constant plate power. It is not a complete safe operating area.

![Plate and screen dissipation at idle — plot](../../figures/tube-lab-soa-dissipation-plot.svg)

![Lab 10 schematic of an EL34 highlighting plate dissipation Pa, screen grid dissipation Pg2, the protective 1 kOhm screen stopper, and 1-ohm cathode bias probe.](../../figures/tube-lab-soa-dissipation-diagram.svg)

![Plate and screen dissipation at idle — signal path](../../figures/tube-lab-soa-thermal-diagram.svg)

## Try the interactive lab

[Open lab 10](../../interactive/tube-soa-dissipation-lab.html). In presets 1 and 2, calculate the plate power using the indicated voltage and current before looking at the warning. The colors and labels reflect the lab’s thresholds. They do not establish safe hardware operation.

## C# example

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
var c = new Circuit(
    new VoltageSource("VP", "p", "0", 350.0),
    new VoltageSource("VG2", "g2", "0", 250.0),
    new VoltageSource("VG1", "g1", "0", -18.8));
analog.AddEl34(c, "X1", "p", "g2", "g1", "0");

var op = new OP("op");
var vp = new RealVoltageExport(op, "p");
var ip = new RealPropertyExport(op, "VP", "i"); // Current leaving VP is negative
foreach (int _ in op.Run(c))
{
    double plateWatts = vp.Value * (-ip.Value);
    double pct = plateWatts / 25.0 * 100.0;
    Console.WriteLine($"EL34 Plate Heat: {plateWatts:F1} W ({pct:F0}% of 25 W max) -> {(pct <= 70 ? "below example target" : "above example target")}");
}
```

## Check your understanding

Does a point below the plate-dissipation line mean the tube is safe?

<details>
<summary>Answer (click to expand)</summary>

No. Check separate voltage, peak current, screen, thermal, insulation and time-dependent limits against the exact manufacturer’s data. This electrical model does not simulate damage, startup faults or permitted transient overloads.

</details>

## Related resources

- [Lab 2](tube-push-pull-junior-guide.md)
- [Lab 5](tube-coupling-bandwidth-junior-guide.md)
