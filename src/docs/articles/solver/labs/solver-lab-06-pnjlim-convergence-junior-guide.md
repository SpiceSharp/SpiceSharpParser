# Solver lab 6 · Why the solver limits a diode voltage update

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-06-pnjlim-convergence.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [← Lab 5](solver-lab-05-nonlinear-companion-junior-guide.md) · [Lab 7 →](solver-lab-07-homotopy-rescues-junior-guide.md)

A 24 V source drives a diode through 1 kΩ. Start with the bound set by the resistor. Even if the
diode dropped no voltage, the current could only reach 24 mA. Why might an intermediate Newton step
predict an enormous diode current?

## Run the experiment

```spice
Solver Lab 06 - 24V Supply Into Silicon Diode (Protected by pnjlim)
V1 in 0 24
R1 in d 1k
D1 d  0 D1N4148
.MODEL D1N4148 D(IS=2.52n RS=0.568 N=1.752)
.OPTIONS RELTOL=1e-4 ABSTOL=1e-12 GMIN=1e-12 ITL1=100
.OP
.MEAS OP v_diode FIND V(d)  AT=0
.MEAS OP i_loop  FIND I(R1) AT=0
.END
```

**V(d) ≈ 0.740 V** and **I(R1) ≈ 23.26 mA**. The voltage drop across R1 is 23.26 V, consistent with the supply and diode voltage.

![Lab 6 diagram of the convergence trace.](../../../figures/solver-lab-06-pnjlim-convergence-diagram.svg)

## Key ideas

A simplified junction law is `I = Is [exp(Vj / (N VT)) − 1]`. At room temperature, `VT` is about
25.9 mV. A change of only `N VT` in forward voltage multiplies the exponential term by about 2.72.

When the previous junction estimate is near zero, the initial tangent looks almost like an open
circuit. Solving with that tangent can propose a voltage near the full supply. Evaluating the
exponential there can overflow. Even when it stays finite, a raw Newton iteration at very high
forward bias may reduce the voltage by only about `N VT` each time.

### What the limiter changes

The junction limiter, often called `pnjlim`, uses the previous voltage and a critical voltage to
reduce an excessive proposed change before evaluating the next tangent. In this example the junction
and the external terminal can have different voltages because the model also supplies `RS`.

The limiter changes the path taken by the iterations. The final physical check still uses the
original circuit. The [Qucs nonlinear DC notes](https://qucs.sourceforge.net/tech/node16.html)
derive a related limiting method.

## Reading the convergence trace

The illustration uses an example 5 V excursion. Its iteration count depends on the starting point
and device law. The 24 V netlist also includes series resistance and a different emission factor.

![Lab 6 plot of the convergence trace.](../../../figures/solver-lab-06-pnjlim-convergence-plot.svg)

## Try one change

Double the series resistor to 2 kΩ. Expect roughly half the current with a modest decrease in
forward voltage. If the run fails, check model values and the DC path before raising `ITL1`.

## Run the C# example

This arithmetic illustration holds the previous voltage at the critical value and uses a simplified
logarithmic update. It omits the solver's other limiting branches. The illustrative `Is` and `VT`
are separate from the model above.

With 5 V proposed, this simplified update uses about 0.862 V.

```csharp
using System;

double vt = 0.02585;
double isat = 1e-14;
double vcrit = vt * Math.Log(vt / (Math.Sqrt(2.0) * isat));

foreach (double vRaw in new[] { 0.4, 0.7, 5.0, 24.0, 250.0 })
{
    double vUsed = vRaw > vcrit
        ? vcrit + vt * Math.Log(1.0 + (vRaw - vcrit) / vt)
        : vRaw;
    Console.WriteLine($"V_raw = {vRaw,5:F1} V  -->  illustrative V_used = {vUsed:F4} V  (V_crit = {vcrit:F4} V)");
}
```

[Newton iteration](../newton.md) · [Lab 17](solver-lab-17-custom-audio-component-junior-guide.md)
