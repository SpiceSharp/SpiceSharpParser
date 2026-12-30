# Solver lab 8 · What an AC sweep measures

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-08-ac-complex-matrix.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [← Lab 7](solver-lab-07-homotopy-rescues-junior-guide.md) · [Lab 9 →](solver-lab-09-adaptive-lte-timesteps-junior-guide.md)

Can a 12 V amplifier have an AC output of 167 V? Run the operating point first, then compare the
collector's DC voltage with its small-signal gain at 10 kHz.

## Run the experiment

```spice
Solver Lab 08 - Common-Emitter BJT Amplifier .OP Freeze and .AC Sweep
VCC vcc 0   12
VIN in  0   DC 0 AC 1
R1  vcc b   47k
R2  b   0   10k
RC  vcc c   3.3k
RE  e   0   1k
CE  e   0   47u
CIN in  b   1u
CL  c   0   220p
Q1  c   b   e Q2N3904
.MODEL Q2N3904 NPN(IS=6.734f BF=250 VAF=74.03 CJC=3.638p CJE=4.493p)
.OP
.AC DEC 20 100 10MEG
.MEAS OP vc_bias  FIND V(c)  AT=0
.MEAS AC gain_10k FIND VM(c) AT=10k
.END
```

**V(c) ≈ 7.43 V DC** and **VM(c) ≈ 166.84 V** in the normalized AC sweep. The excitation is `AC 1`, so the magnitude corresponds to **166.84 V/V**, or about 44.45 dB. A sufficiently small 1 mV input would give a predicted 167 mV output variation.

![Lab 8 diagram of the frequency response.](../../../figures/solver-lab-08-ac-complex-matrix-diagram.svg)

## Key ideas

The DC solution sets the transistor currents and voltages. The simulator then evaluates how currents
and stored charge change for small perturbations around that bias. These slopes form a linear model.

At each frequency `f`, a sinusoidal voltage is represented by a complex number, or **phasor**. Its
magnitude gives amplitude and its argument gives phase relative to the reference.

| Element | Relation between phasor current and voltage |
| --- | --- |
| Resistor | `I = V/R` |
| Capacitor | `I = jωCV` |
| Inductor | `V = jωLI` |

Here `j² = −1` and `ω = 2πf`. Each frequency uses a new complex matrix solve about the same bias.
See [small-signal AC analysis](https://qucs.sourceforge.net/tech/node18.html).

The distinction matters when interpreting `VM(c)`. AC analysis scales linearly even beyond the
supply range. To find clipping, run a transient with a time-dependent input and inspect the
waveform.

## Reading the frequency response

Follow the arrow from the real operating point to the complex matrix. Magnitude is always
nonnegative. It cannot by itself show the phase inversion of a common-emitter amplifier.

![Lab 8 plot of the frequency response.](../../../figures/solver-lab-08-ac-complex-matrix-plot.svg)

## Try one change

Replace `AC 1` with `AC 0.001`. The bias should stay fixed while the AC output becomes about 0.167
V. Divide by the new input amplitude to recover the same gain.

## Run the C# example

The C# example isolates the phasor calculation with a simpler 1 kΩ, 1 µF low-pass filter. Its cutoff
is about 159 Hz. The phase approaches −90° at high frequency. The formatter converts radians to
degrees.

At the sweep point near 158.5 Hz, expect about −2.99 dB and −44.9°.

```csharp
using System;
using System.Numerics;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;

var ckt = new Circuit(
    new VoltageSource("VIN", "in", "0", 0.0).SetParameter("acmag", 1.0),
    new Resistor("R1", "in", "out", 1_000.0),
    new Capacitor("C1", "out", "0", 1e-6));

var ac = new AC("ac", new DecadeSweep(10.0, 10_000.0, 5));
var vOut = new ComplexVoltageExport(ac, "out");
foreach (int _ in ac.Run(ckt, AC.ExportSmallSignal))
{
    Complex ph = vOut.Value;
    double db = 20.0 * Math.Log10(ph.Magnitude);
    double deg = ph.Phase * 180.0 / Math.PI;
    Console.WriteLine($"f = {ac.Frequency,7:F1} Hz -> |H| = {db,6:F2} dB, Phase = {deg,6:F1} deg  ({ph.Real:+0.000;-0.000;0.000}{ph.Imaginary:+0.000;-0.000;+0.000}j)");
}
```

[AC analysis](../../ac.md) · [AC linearization](../analyses.md#ac-small-signal-linearization) · [Lab 4](solver-lab-04-sparse-lu-pivoting-junior-guide.md) · [Lab 5](solver-lab-05-nonlinear-companion-junior-guide.md) · [Lab 16](solver-lab-16-noise-adjoint-matrix-junior-guide.md)
