# Koren tube models · From voltage to current

[Vacuum tubes](README.md) · [Interactive model](../../interactive/koren-junior-playground.html) · [How Triodes Work](triode-junior-guide.md) · [How Pentodes Work](pentode-junior-guide.md) · [Tube labs](tube-circuits-junior-labs.md) · [12-Tube Explorer](../../interactive/vacuum-tubes-explorer.html)

A tube model predicts current from terminal voltages. A circuit simulator must also find voltages that satisfy the rest of the circuit. You can check the two steps separately.

## First experiment

Fix the plate at 250 V and the grid at −2 V relative to the cathode. This removes the load resistor so that a single model evaluation predicts the result.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
ECC83 hand-calculation check
.INCLUDE "standard-analog.lib"
VP p 0 250
VG g 0 -2
X1 p g 0 ECC83
.OP
.SAVE I(VP)
.END
```

Read `I(VP) ≈ −1.1948 mA`. The plate draws **1.1948 mA**. The [JJ ECC83S data sheet](https://www.jj-electronic.com/images/stories/product/preamplifying_tubes/pdf/ecc83s.pdf) lists a typical 1.2 mA at 250 V and −2 V. This checks one operating point. The library parameters describe a fit, and individual tubes vary.

## Key ideas

[Norman Koren’s model article](https://normankoren.com/Audio/Tubemodspice_article.html) explains the model family. The equations below follow the [actual library definitions](../../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib). Other implementations can use different parameter values and equations.

| Parameter | Effect in this library |
| --- | --- |
| `MU` | Contributes to the relative influence of the grid and other electrodes. It does not specify the gain of a loaded stage. |
| `KP` | Changes how abruptly current rises near cutoff. |
| `EX` | Exponent in the fitted current law. |
| `KG1` | Divides the plate current term. |
| `KG2` | Divides the screen current term in a pentode. |
| `KVB`, `VCT` | Shape the low-voltage region and shift the control term. The two device families use them differently. |

![Diagram comparing the electrodes inside a triode and a pentode alongside the 4-step Koren calculation pipeline with ECC83 numbers.](../../figures/koren-tube-analogy-diagram.svg)

### Change one parameter

```spice
Sweep KG1 on ECC83
.INCLUDE "standard-analog.lib"
.PARAM scale=1
VP p 0 250
VG g 0 -2
X1 p g 0 ECC83 KG1={1381*scale}
.STEP PARAM scale LIST 0.5 1 2
.OP
.SAVE I(VP)
.END
```

| `scale` | `KG1` | Plate current |
| ---: | ---: | ---: |
| 0.5 | 690.5 | 2.390 mA |
| 1 | 1381 | 1.195 mA |
| 2 | 2762 | 0.597 mA |

Doubling `KG1` halves the predicted plate current **at fixed terminal voltages**. A resistor feeding the plate lets that voltage change. The same parameter sweep in an amplifier will generally give different ratios.

## Reading the amplifier and device plots

Start at the input grid. As it becomes less negative, the tube draws more current, the resistor drops more voltage and the plate voltage falls. The circuit in the C# example below has a 100 kΩ resistor. At −1.5 V grid bias the plate settles near 172.3 V. That implies a current of `(250 − 172.3) / 100000 ≈ 0.777 mA`.

![ECC83 load line and the corresponding inverted output waveform for a ±0.5 V grid signal.](../../figures/koren-amplifier-story-plot.svg)

Use the family map to identify which model and terminals to use. Compare curves with the same electrode voltages and units.

![Beginner's visual roster of all 12 built-in SpiceSharpParser tubes grouped into preamps, drivers, and speaker power tubes with Class A plate current bars.](../../figures/koren-tube-family-map-diagram.svg)

## Compare pentode and triode-connected currents

```spice
EL34 pentode vs triode at 250 V
.INCLUDE "standard-analog.lib"
VP1 p1 0 250
VS1 s1 0 250
VG1 g1 0 -13.5
XPENT p1 s1 g1 0 EL34
VP2 p2 0 250
VG2 g2 0 -13.5
XTRI p2 p2 g2 0 EL34
.OP
.SAVE I(VP1) I(VS1) I(VP2)
.END
```

The first EL34 gives about 99.29 mA plate current and 14.79 mA screen current. In the second EL34 the plate and screen share one supply. Expect about **114.08 mA combined**. They have the same electrode voltages at this one point. If you change both plate sources to 200 V, only the second screen will follow.

## Model equations

The following fragments use volts and return amperes. They isolate current terms. A complete device also includes the grid branch, leakage paths and capacitances.

### From a simple power law to a smooth transition

```csharp
// Simplified law with a hard cutoff in effective voltage
double effectiveVolts = vp / mu + vg;
double ip = k * Math.Pow(Math.Max(effectiveVolts, 0.0), 1.5);
```

Here `vp` and `vg` are cathode-referenced. The clipped drive has a corner at zero. The current itself has zero slope there for the exponent 1.5. Koren’s formulation smooths the drive with `log(1 + exp(x))`, often called softplus. It approaches zero for large negative inputs and approaches `x` for large positive inputs.

![Two-panel comparison: sharp max(x, 0) versus smooth Softplus on the left, and the 1930s textbook curve versus Koren's ECC83 curve on the right.](../../figures/koren-softplus-plot.svg)

### Triode current

```csharp
// Plate current term of KOREN_TRIODE in standard-analog.lib
double ComputeTriodePlateCurrent(
    double vp, double vg, double vk,
    double mu = 105.6, double ex = 1.356, double kg1 = 1381.0,
    double kp = 665.0, double kvb = 3288.0, double vct = 0.421)
{
    double vpk = vp - vk;   // All voltages are measured relative to cathode K
    double vgk = vg - vk;

    // Step 1 (SPICE line BX): dimensionless input
    double denom = Math.Sqrt(kvb + vpk * vpk);
    double x = kp * (1.0 / mu + (vgk + vct) / denom);

    // Step 2 (inside BPLATE): overflow-safe Softplus ≈ ln(1 + exp(x))
    double sp = Math.Log(1.0 + Math.Exp(Math.Min(30.0, x))) + Math.Max(x - 30.0, 0.0);

    // Step 3 (inside BPLATE): smooth effective control voltage E1 (volts)
    double e1 = Math.Max(vpk, 0.0) * sp / kp;

    // Step 4 (inside BPLATE): fitted power law → plate current (amps)
    return (2.0 / kg1) * Math.Pow(e1, ex);
}
```

For the first experiment, call `ComputeTriodePlateCurrent(250, -2, 0)`. Compare the output in amperes with the **negated** source current. To study sensitivity, change one fitted constant at a time and hold the electrode voltages fixed.

![Six-panel chart on ECC83 showing the individual effect of varying MU, KG1, EX, KP, KVB, and VCT one at a time.](../../figures/koren-triode-knobs-plot.svg)

### Pentode plate and screen currents

```csharp
// DC plate and screen terms of KOREN_PENTODE in standard-analog.lib
(double ip, double ig2) ComputePentodeCurrents(
    double vp, double vg2, double vg1, double vk,
    double mu = 10.8, double ex = 1.296, double kg1 = 650.0, double kg2 = 1629.0,
    double kp = 114.0, double kvb = 58.9, double vct = 2.1)
{
    double vpk = vp - vk, vg2k = vg2 - vk, vg1k = vg1 - vk;

    // Compute the effective drive from the screen and grid voltages.
    double x = kp * (1.0 / mu
        + vg1k / Math.Sqrt(1.0 + vg2k * vg2k)
        + vct * vg2k / (1.0 + kvb * kvb + vg2k * vg2k));
    double sp = Math.Log(1.0 + Math.Exp(Math.Min(30.0, x))) + Math.Max(x - 30.0, 0.0);
    double e1 = Math.Max(vg2k, 0.0) * sp / kp;
    double stream = Math.Pow(Math.Max(e1, 0.0), ex);

    // Only the plate current term depends directly on vpk.
    double ip  = (2.0 / kg1) * stream * Math.Atan(Math.Max(vpk, 0.0) / kvb);
    double ig2 = (1.0 / kg2) * stream;
    return (ip, ig2);
}
```

At fixed screen and control-grid voltages this approximation changes only the plate current as plate voltage varies. The screen current term stays constant. A real device can exhibit more complex current sharing, especially near the knee.

![Two-panel pentode plot: atan(Vp / KVB) collector curve on the left, and EL34 pentode mode versus triode-strapped mode intersecting at 250 V on the right.](../../figures/koren-pentode-plot.svg)

### Why the exponential is limited

For `x > 30`, the implementation adds `x − 30` to the softplus value at 30. This keeps the exponential finite while closely following the high-drive asymptote. It is a numerical precaution. It imposes no thermal or electrical device ratings.

![Exponential limiting at the transition and behavior of the screen term near zero voltage.](../../figures/koren-safety-tricks-plot.svg)

## Solve the loaded stage in C#

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

// Build the exact 3-part amplifier: 250 V supply + 100 kΩ resistor + ECC83 tube
foreach (double vg in new[] { -2.0, -1.5, -1.0 })
{
    var circuit = new Circuit(
        new VoltageSource("VB", "bplus", "0", 250.0),
        new Resistor("RP", "bplus", "plate", 100_000.0),
        new VoltageSource("VG", "grid", "0", vg));
    analog.AddEcc83(circuit, "X1", "plate", "grid", "0");

    var op = new OP("op");
    var vp = new RealVoltageExport(op, "plate");
    var ib = new RealPropertyExport(op, "VB", "i");

    foreach (int _ in op.Run(circuit))
        Console.WriteLine($"Vg = {vg,5:F1} V  ->  Vp = {vp.Value,6:F1} V,  Ip = {-ib.Value * 1000:F2} mA");
}
```

## Check your understanding

Why does the grid voltage alone fail to predict the plate current?

<details>
<summary>Answer (click to expand)</summary>

The triode current law also depends on the plate-to-cathode voltage. In a loaded stage the plate voltage itself depends on current. The solver finds the intersection of the device curve and the load line.

</details>

## Related resources

- [Newton's method](../solver/newton.md)
- [`standard-analog.lib`](../../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib#L54-L67)
- [Animated Pentode Junior Lab](../../interactive/pentode-junior-animation.html)
- [console project](../intro.md#installation)
- [Analog Special-Function Subcircuit Library](../analog-subcircuits.md#vacuum-triodes)
