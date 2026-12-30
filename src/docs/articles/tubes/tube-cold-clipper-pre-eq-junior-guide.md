# Tube lab 18 · Biasing a cold clipper and filtering the input

[Open lab 18](../../interactive/tube-cold-clipper-pre-eq-lab.html) · [All labs](tube-circuits-junior-labs.md) · [← Lab 17: Ultra-Linear & SRPP](tube-ultralinear-srpp-junior-guide.md) · [Lab 19: Output & Power Transformers →](tube-output-power-transformer-junior-guide.md)

## First experiment

Increase the ECC83 cathode resistor from 1.5 kΩ to 39 kΩ. Predict whether the plate moves toward the 300 V supply or toward ground.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
SLO Stage 3 Cold-Clipper Bias Shift (1.5 kOhm vs 39 kOhm)
.INCLUDE "standard-analog.lib"
.PARAM rk3=39k
VB b 0 300
RP3 b p3 100k
RG3 g3 0 470k
RK3 k3 0 {rk3}
X3 p3 g3 k3 ECC83
.STEP PARAM rk3 LIST 1.5k 39k
.OP
.MEAS OP v_plate_dc FIND V(p3) AT=0
.MEAS OP v_cath_dc  FIND V(k3) AT=0
.END
```

**Expected result** — The cathode rises from about 1.55 to 3.64 V. The plate rises from about 196.5 to 290.7 V, leaving little room for a further positive swing. The first experiment measures idle bias only.

## Filtering with plate-to-grid capacitance

```spice
Dumble Stage 2 Plate-to-Grid Miller Snubber Attenuation at 10 kHz
.INCLUDE "standard-analog.lib"
.PARAM csnub=22p
VB b 0 290
VIN in 0 DC 0 AC 1
RDRV in g2 45k
RG2 g2 0 470k
RP2 b p2 100k
CSNUB p2 g2 {csnub}
RK2 k2 0 1.5k
CK2 k2 0 5u
X2 p2 g2 k2 ECC83
.STEP PARAM csnub LIST 0.1p 22p 180p
.AC DEC 10 100 20k
.MEAS AC gain_1k  FIND VM(p2) AT=1k
.MEAS AC gain_10k FIND VM(p2) AT=10k
.END
```

## Key ideas

A more negative grid-to-cathode voltage reduces plate current. In the second experiment increasing plate-to-grid capacitance reduces high-frequency gain through the Miller effect. Compare the 10 kHz magnitudes of 54.5, 14.1 and 1.89 V/V in sweep order. The 1 kHz gain changes too.

## Reading the circuit and plots

Locate the unbypassed cathode resistor on the diagram. Compare the positive and negative headroom on the waveform. The separate frequency plot compares capacitor connections. A plate-to-grid capacitor and a plate-to-cathode capacitor of equal value have different effects.

![Lab 18 plot contrasting the asymmetric SLO 39 kOhm cold-clipper plate waveform against a 1.5 kOhm hot stage on the left, and comparing Plate-to-Cathode versus Plate-to-Grid Miller snubber frequency response on the right.](../../figures/tube-lab-cold-clipper-pre-eq-plot.svg)

![Lab 18 schematic showing a 2.2 nF pre-EQ cap, 39 kOhm unbypassed SLO cold-clipper cathode, and Dumble plate-to-grid Miller snubber capacitor.](../../figures/tube-lab-cold-clipper-pre-eq-diagram.svg)

## Try the interactive lab

[Open lab 18](../../interactive/tube-cold-clipper-pre-eq-lab.html). Compare the idle points in presets 1 and 2. Use presets 3 and 4 to compare filtering before clipping with feedback through the plate-to-grid capacitor. Change the drive last.

## C# example

Read each voltage inside the operating-point loop. The C# example prints the negative grid-to-cathode voltage. The SPICE result above gives the positive cathode voltage relative to ground.

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
foreach (double rk in new[] { 1_500.0, 39_000.0 })
{
    var ckt = new Circuit(
        new VoltageSource("VB", "b", "0", 300.0),
        new Resistor("RP3", "b", "p3", 100_000.0),
        new Resistor("RG3", "g3", "0", 470_000.0),
        new Resistor("RK3", "k3", "0", rk));
    analog.AddEcc83(ckt, "X3", "p3", "g3", "k3");

    var op = new OP("op");
    var vp = new RealVoltageExport(op, "p3");
    var vk = new RealVoltageExport(op, "k3");
    foreach (int _ in op.Run(ckt))
        Console.WriteLine($"RK3={rk / 1000:F1}k -> V(p3)={vp.Value:F1} V, Vgk={-vk.Value:F2} V");
}
```

## Check your understanding

Can two linear AC sweeps predict the final clipping spectrum?

<details>
<summary>Answer (click to expand)</summary>

No. Bias and small-signal bandwidth help explain the circuit. A driven transient and a spectral analysis are needed to measure nonlinear products.

</details>

## Related resources

- [Lab 1](tube-self-bias-junior-guide.md)
