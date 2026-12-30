# Tube lab 5 · Coupling stages and measuring bandwidth

[Open lab 5](../../interactive/tube-coupling-bandwidth-lab.html) · [All labs](tube-circuits-junior-labs.md) · [← Lab 4 Guide](tube-guitar-overdrive-junior-guide.md) · [Lab 6 Guide →](tube-nfb-damping-junior-guide.md)

## First experiment

Use the sweep to compare the voltage reaching the second grid at low, middle and high frequencies.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
ECC83 interstage bandwidth check
.INCLUDE "standard-analog.lib"
VB b 0 250
RP1 b p1 100k
VG1 g1 0 DC -1.5 AC 1
X1 p1 g1 0 ECC83
CC p1 g2a 47n
RG g2a 0 470k
RSTOP g2a g2 10k
RP2 b p2 100k
X2 p2 g2 0 ECC83
.AC DEC 25 2 200k
.SAVE VM(g2)
.END
```

**Expected result** — For a unit AC input, `VM(g2)` begins near 15.8 V at 2 Hz, rises to about 54.6 V near the middle of the logarithmic sweep and falls to about 10 V near 200 kHz.

## Key ideas

At low frequencies the coupling capacitor blocks a substantial part of the signal. As a first estimate, ignoring source impedance, `1 / (2π × 470 kΩ × 47 nF) ≈ 7.2 Hz`. Including the output resistance of the previous stage changes that estimate. At high frequencies the series resistance and tube input capacitance limit the response. Grid-to-plate capacitance has a larger effect in an inverting stage through the Miller effect.

## Reading the circuit and plots

Locate the coupling capacitor between the first plate and the next grid. Compare the left and right ends of the frequency plot. Reduce only the coupling capacitance and note which end moves most.

![Lab 5 schematic showing coupling capacitor Cc blocking +172 V DC into Rg for the bass corner and R_stop plus Miller Cin forming the treble corner.](../../figures/tube-lab-coupling-bandwidth-diagram.svg)

![Coupling stages and measuring bandwidth — plot](../../figures/tube-lab-coupling-bandwidth-plot.svg)

## Try the interactive lab

[Open lab 5](../../interactive/tube-coupling-bandwidth-lab.html). Compare the reference in preset 1 with the 2.2 nF capacitor in preset 2. Return to preset 1 before selecting the larger grid stopper in preset 3. Identify which end of the band each change affects.

## C# example

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
var c = new Circuit(
    new VoltageSource("VB", "b", "0", 250.0),
    new Resistor("RP1", "b", "p1", 100_000.0),
    new VoltageSource("VG1", "g1", "0", -1.5),
    new Capacitor("CC", "p1", "g2", 47e-9),      // Blocks the plate DC voltage
    new Resistor("RG2", "g2", "0", 470_000.0));  // Provides a DC path to ground
analog.AddEcc83(c, "X1", "p1", "g1", "0");

var op = new OP("op");
var vp1 = new RealVoltageExport(op, "p1");
var vg2 = new RealVoltageExport(op, "g2");
foreach (int _ in op.Run(c))
    Console.WriteLine($"Before Cc: V(p1) = +{vp1.Value:F1} V DC  |  After Cc: V(g2) = {vg2.Value:F3} V DC");
```

## Check your understanding

How would you isolate the effect of the coupling capacitor?

<details>
<summary>Answer (click to expand)</summary>

Double `CC` alone and repeat the sweep. The lower corner should move downward. Measure that corner relative to the midband gain, not relative to 1 V.

</details>

## Related resources

- [ecc83-12bh7a.cir](../../../../circuits/vacuum-tubes/ecc83-12bh7a.cir)
