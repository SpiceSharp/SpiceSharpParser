# Solver lab 5 · Following a diode operating point with Newton's method

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-05-nonlinear-companion.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [← Lab 4](solver-lab-04-sparse-lu-pivoting-junior-guide.md) · [Lab 6 →](solver-lab-06-pnjlim-convergence-junior-guide.md)

A 2.5 V supply feeds a diode through 500 Ω. If you guessed 0.7 V across the diode, what current
would the resistor provide? Compare that guess with the operating point.

## Run the experiment

```spice
Solver Lab 05 - Silicon Diode and Load Line Operating Point
V1 in  0 2.5
R1 in  d 500
D1 d   0 DMOD
.MODEL DMOD D(IS=1e-14 N=1)
.OP
.MEAS OP v_diode FIND V(d) AT=0
.END
```

**V(d) ≈ 0.6884 V**. The resistor supplies about (2.5 − 0.6884) / 500 = **3.62 mA**. At the operating point the diode must draw the same current.

![Lab 5 diagram of the diode tangent.](../../../figures/solver-lab-05-nonlinear-companion-diagram.svg)

## Key ideas

At a trial voltage `Vk` the solver replaces a curved current law `I(V)` with its tangent. That
tangent has two parts.

```text
g   = dI/dV at Vk
Ieq = I(Vk) − g Vk
I(V) ≈ g V + Ieq
```

The conductance g and current Ieq in parallel form a **Norton companion**. They agree with both the
current and slope of the original device at the trial voltage. For this diode the linearized node
equation is

```text
(1/500 + g) Vnext = 2.5/500 − Ieq
```

At the next voltage, recompute both terms. Repeat until the changes and device errors are
sufficiently small. A slope alone would force every tangent through the origin, changing the
solution. See the [nonlinear DC derivation](https://qucs.sourceforge.net/tech/node16.html).

## Reading the diode tangent

Look at the intercept of the tangent and the direction of the equivalent current source. Distinguish
the tangent at one guess from the final intersection with the load line.

![Lab 5 plot of the diode tangent.](../../../figures/solver-lab-05-nonlinear-companion-plot.svg)

## Try one change

Increase R1 to 1 kΩ. The available current falls and the diode voltage should fall slightly.
Recompute the resistor current from the measured voltage to check the direction of change.

## Run the C# example

This second example uses a different, piecewise-linear diode. Install
`SpiceSharpParser.CustomComponents`. With 100 Ω in series, a 0.7 V knee and 2 Ω on-resistance, the
estimate is `0.7 + 2 × (3 − 0.7)/102 ≈ 0.745 V`.

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;

var result = SpiceCompiler.CompileText(@"Solver Lab 05 - Custom IdealDiode Clamp
V1 in 0 3.0
R1 in d 100
D1 d  0 DIDEAL
.MODEL DIDEAL D(Ron=2 Roff=1e8 Vfwd=0.7)
.OP
.MEAS OP v_clamp FIND V(d) AT=0
.END", new SpiceCompileOptions
{
    Dialect = SpiceDialect.LTspice,
    ConfigureReader = r => r.UseCustomComponents(),
});

if (!result.Success)
    throw new InvalidOperationException(string.Join(Environment.NewLine, result.Diagnostics));

foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

foreach (var group in result.Model.Measurements.Values)
    foreach (var measurement in group)
        if (!measurement.Success)
            throw new InvalidOperationException(measurement.Name);

Console.WriteLine($"Clamped V(d) = {result.Model.Measurements["v_clamp"][0].Value:F4} V");
```

[Device linearization](../linearization.md) · [Lab 1](solver-lab-01-mna-stamps-junior-guide.md) · [Ideal diode](../../ideal-diode.md) · [Lab 11](solver-lab-11-entity-behavior-lifecycle-junior-guide.md)
