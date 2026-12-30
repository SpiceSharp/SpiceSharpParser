# Solver lab 2 · Why a voltage source adds a current unknown

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-02-voltage-branch-mna.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [← Lab 1](solver-lab-01-mna-stamps-junior-guide.md) · [Lab 3 →](solver-lab-03-controlled-sources-junior-guide.md)

A 6 V supply drives a 1 kΩ and 2 kΩ divider through an ideal inductor. Predict the current in the
supply and decide which direction SPICE counts as positive.

## Run the experiment

```spice
Solver Lab 02 - Voltage Source and DC Inductor Branch Currents
V1 n1 0  6
L1 n1 n2 10m
R1 n2 n3 1k
R2 n3 0  2k
.OP
.MEAS OP v_n2 FIND V(n2) AT=0
.MEAS OP v_n3 FIND V(n3) AT=0
.MEAS OP i_v1 FIND I(V1) AT=0
.END
```

**6 V at n2**, **4 V at n3** and **−2 mA through V1**. The resistors carry 6 V / 3 kΩ = 2 mA. The current leaves the positive supply terminal, so the current measured into that terminal is negative.

![Lab 2 diagram of the voltage and current signs.](../../../figures/solver-lab-02-voltage-branch-mna-diagram.svg)

## Key ideas

An ideal voltage source specifies the voltage across its terminals. The rest of the circuit
determines its current. Modified nodal analysis (MNA) adds that current as an unknown and adds a row
for the specified voltage.

The ideal inductor obeys `v = L di/dt`. At steady DC its voltage is zero even though a current
flows. Keep its current as another unknown. Define `iL` from `n1` to `n2`.

| Constraint | Equation | Interpretation |
| --- | --- | --- |
| Supply | `v1 = 6` | Known node voltage |
| DC inductor | `v1 − v2 = 0` | Equal terminal voltages |
| n1 | `iV1 + iL = 0` | Supply and inductor currents have opposite signs |
| n2 | `(v2 − v3)/1000 = iL` | R1 carries the inductor current |
| n3 | `(v3 − v2)/1000 + v3/2000 = 0` | The same current continues through R2 |

In a transient, the inductor's current history matters. The DC constraint alone cannot tell you how
fast the current rises.

## Reading the voltage and current signs

Locate the extra column for branch current and the row for voltage. A zero on the diagonal of a
constraint row is normal. The solver can pivot on a different entry.

![Lab 2 plot of the voltage and current signs.](../../../figures/solver-lab-02-voltage-branch-mna-plot.svg)

## Try one change

Double the inductance. The DC result stays the same. In the interactive lab, connect unequal ideal
voltage sources across the same nodes. One node cannot simultaneously equal 5 V and 6 V. Include
source resistance only when it represents a real part of the model.

## Run the C# example

Read the current in amperes and multiply by 1,000 for the display. The source power is 6 V × (−2 mA)
= −12 mW, consistent with the two resistors dissipating 12 mW in total.

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var result = SpiceCompiler.CompileText(@"Solver Lab 02 - Voltage Source and DC Inductor Branch Currents
V1 n1 0  6
L1 n1 n2 10m
R1 n2 n3 1k
R2 n3 0  2k
.OP
.MEAS OP v_n2 FIND V(n2) AT=0
.MEAS OP v_n3 FIND V(n3) AT=0
.MEAS OP i_v1 FIND I(V1) AT=0
.END");

if (!result.Success)
    throw new InvalidOperationException(string.Join(Environment.NewLine, result.Diagnostics));

foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

foreach (var group in result.Model.Measurements.Values)
    foreach (var measurement in group)
        if (!measurement.Success)
            throw new InvalidOperationException(measurement.Name);

Console.WriteLine($"V(n2)={result.Model.Measurements["v_n2"][0].Value:F3} V, " +
                  $"V(n3)={result.Model.Measurements["v_n3"][0].Value:F3} V, " +
                  $"I(V1)={result.Model.Measurements["i_v1"][0].Value * 1000:F2} mA");
```

[Reading the equations](../equations.md) · [Lab 4](solver-lab-04-sparse-lu-pivoting-junior-guide.md) · [Inductor equations](../inductors.md)
