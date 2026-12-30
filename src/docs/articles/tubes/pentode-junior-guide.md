# Pentodes · How the screen grid changes current

[Vacuum tubes](README.md) · [Power tubes](power-tubes-junior-guide.md) · [Animated Pentode Lab](../../interactive/pentode-junior-animation.html) · [How Triodes Work](triode-junior-guide.md) · [Tube labs](tube-circuits-junior-labs.md) · [Koren model](koren-tube-model-guide.md)

An EL34 has a control grid (G1) and a screen grid (G2). You can change plate current by changing either grid voltage. The screen also draws current of its own.

## First experiment

Hold the plate at 250 V and the control grid at −13.5 V. Sweep only the screen supply `VS`. Which current changes most in milliamperes?

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
EL34 screen-voltage sweep
.INCLUDE "standard-analog.lib"
VP p 0 250
VS s 0 250
VG g 0 -13.5
X1 p s g 0 EL34
.DC VS 150 300 50
.SAVE I(VP) I(VS)
.END
```

Negate the saved supply currents to get current entering each electrode.

| Screen voltage | Plate current | Screen current |
| ---: | ---: | ---: |
| 150 V | 13.05 mA | 1.94 mA |
| 200 V | 51.17 mA | 7.62 mA |
| 250 V | 99.29 mA | 14.79 mA |
| 300 V | 153.54 mA | 22.87 mA |

Both currents rise. The last row implies **38.4 W of plate dissipation**. The [Mullard EL34 data sheet](https://frank.pocnet.net/sheets/129/e/EL34.pdf) gives a 25 W anode dissipation limit. This sweep deliberately extends beyond that limit to show how the model behaves. It has no overload protection.

## Key ideas

The screen reduces the influence of plate voltage on the current drawn through the control grid region. The suppressor grid (G3) helps return secondary electrons to the plate. A beam power tube uses different physical construction and may use a similar electrical model.

![Three-step diagram showing the evolution from a 3-part Triode to a 4-part Tetrode and finally a 5-part Pentode with internal G3-to-K tie.](../../figures/pentode-evolution-diagram.svg)

The library model exposes four nodes in the order `P G2 G1 K`. The suppressor and heaters are absent from this interface. Consult the manufacturer’s drawing for the physical pins.

## Reading the three connections

![Three-column schematic showing how wiring screen grid G2 to B+, to a 43% OPT tap, or to the plate configures an EL34 for Pentode, Ultra-Linear, or Triode-Strapped mode.](../../figures/pentode-three-modes-diagram.svg)

| Connection | What happens when plate voltage changes? |
| --- | --- |
| Pentode | A separate screen supply holds G2 approximately constant. |
| Triode-connected | The screen follows the plate. A shared supply measures both currents. |
| Ultralinear | A transformer tap returns part of the changing plate voltage to the screen. |

![Two-panel plot comparing EL34 in Pentode, Ultra-Linear (40% tap), and Triode-strapped modes on the left, and the full EL34 pentode plate curve family with a 2.5 kΩ speaker load line and shaded knee zone on the right.](../../figures/pentode-three-modes-plot.svg)

### Worked Example 1 · Track supply current

At 250 V on both plate and screen, the two supplies deliver `99.29 + 14.79 = 114.08 mA`. Tying the two nodes together at that voltage gives the same combined current. With different plate and screen voltages you must compute each operating point separately.

### Worked Example 2 · Calculate screen power

At the 250 V screen setting the grounded cathode makes the screen dissipation `250 V × 0.01479 A ≈ 3.70 W`. The plate receives a separate 24.82 W. Treat those as different thermal loads.

### Worked Example 3 · Compare a data sheet

The [Mullard EL34 characteristics](https://frank.pocnet.net/sheets/129/e/EL34.pdf) list about 100 mA plate and 15 mA screen current at 250 V on both electrodes and **−12.2 V** on G1. The model reaches similar currents here at **−13.5 V**. Matching current at different bias voltages does not establish a fit at the same operating point.

![Two-panel pentode math plot: atan(Vp / KVB) knee and flat plateau on the left, and EL34 pentode versus triode-strapped curves on the right.](../../figures/koren-pentode-plot.svg)

### Worked Example 4 · Interpret a low plate voltage

Change the plate potential to 100 V and leave the screen at 250 V. In the [power tube comparison](power-tubes-junior-guide.md) the plate current falls to about 77 mA while the screen term stays near 14.8 mA. With both electrodes at 100 V the combined current falls below 0.1 mA. The latter connection changes two voltages together.

![Two-panel comparison of 6V6GT, EL84, 6L6GC, EL34, and KT88 plate curves at 250 V on the left, and stacked Plate Ip versus Screen Ig2 current share bars on the right.](../../figures/pentode-five-tubes-plot.svg)

## Guided Exercises in the Animated Pentode Lab

1. Hold the control grid voltage fixed. Compare two screen voltages and follow the current into each electrode.
2. Compare the plate curves for a fixed screen and a screen tied to the plate. Look for the steep low-voltage bend, often called the knee.
3. Try an intermediate screen tap in [lab 17](tube-ultralinear-srpp-junior-guide.md). Compare the change in plate current per volt with both endpoints.

## Compare the connections in C#

At 250 V, compare the sum of the first two reported currents with the third. Repeat at 300 V and explain why the result changes. The model now reports 102.1 mA at the plate and 14.8 mA at the fixed screen, compared with 180.7 mA combined for the tied connection. These simulated points exceed the plate rating.

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

foreach (double vp in new[] { 250.0, 300.0 })
{
    // 1) Pentode mode: G2 tied to steady 250 V screen supply
    var pent = new Circuit(
        new VoltageSource("VP", "p", "0", vp),
        new VoltageSource("VS", "s", "0", 250.0),
        new VoltageSource("VG", "g", "0", -13.5));
    analog.AddEl34(pent, "X1", "p", "s", "g", "0");

    // 2) Triode-strapped mode: G2 connected to plate "p".
    var tri = new Circuit(
        new VoltageSource("VP", "p", "0", vp),
        new VoltageSource("VG", "g", "0", -13.5));
    analog.AddEl34(tri, "X1", "p", "p", "g", "0");

    double ipPent = RunCurrentMa(pent, "VP");
    double ig2Pent = RunCurrentMa(pent, "VS");
    double itotTri = RunCurrentMa(tri, "VP");

    Console.WriteLine($"Vp = {vp:F0} V | Pentode: Ip = {ipPent,5:F1} mA (Ig2 = {ig2Pent:F1} mA) | Triode-strapped total: {itotTri,5:F1} mA");
}

static double RunCurrentMa(Circuit c, string source)
{
    var op = new OP("op");
    var i = new RealPropertyExport(op, source, "i");
    double val = 0;
    foreach (int _ in op.Run(c)) val = -i.Value * 1000.0;
    return val;
}
```

## Model details

The fragment uses cathode-referenced voltages and fitted coefficients from the [Koren guide](koren-tube-model-guide.md). At fixed G1 and G2 only the plate term depends directly on plate voltage. This simplifies the current sharing seen in real devices.

```csharp
// 1. Compute the effective drive from screen and control-grid voltages.
double x  = kp * (1.0 / mu
            + vg1k / Math.Sqrt(1.0 + vg2k * vg2k)
            + vct * vg2k / (1.0 + kvb * kvb + vg2k * vg2k));
double sp = Math.Log(1.0 + Math.Exp(Math.Min(30.0, x))) + Math.Max(x - 30.0, 0.0);
double e1 = Math.Max(vg2k, 0.0) * sp / kp;
double stream = Math.Pow(Math.Max(e1, 0.0), ex);

// 2. The plate term varies with plate voltage. The screen term depends only on the drive.
double ip  = (2.0 / kg1) * stream * Math.Atan(Math.Max(vpk, 0.0) / kvb);
double ig2 = (1.0 / kg2) * stream;
```

## Check your understanding

Can you determine plate dissipation from a shared supply current alone?

<details>
<summary>Answer (click to expand)</summary>

No. The shared reading includes screen current. You need the plate current separately, as well as the voltage across the plate and cathode.

</details>

## Related resources

- [workbench](../../interactive/power-tubes-junior-lab.html)
- [`standard-analog.lib`](../../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib#L104-L120)
- [Single-Ended EL84 Amplifier](../../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir)
- [Push-Pull EL34 HiFi Cookbook Recipe](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md)
