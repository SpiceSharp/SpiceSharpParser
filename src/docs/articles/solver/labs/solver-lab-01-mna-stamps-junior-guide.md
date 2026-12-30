# Solver lab 1 · How a resistor changes the matrix

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-01-mna-stamps.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [Lab 2 →](solver-lab-02-voltage-branch-mna-junior-guide.md)

A 10 mA source feeds a 1 kΩ resistor to ground. With just that resistor, Ohm's law gives 10 V. Now
add a second path to ground through three resistors in series. Will the source node rise or fall?

The diagram labels the three junctions `n1`, `n2` and `n3`. Start at `n1` and trace both paths to
ground before looking at the matrix.

## Run the experiment

```spice
Solver Lab 01 - 3-Node Resistor Ladder MNA Stamp Check
I1 0  n1 10m
R1 n1 0  1k
R2 n1 n2 2k
R3 n2 n3 2k
R4 n3 0  1k
.OP
.MEAS OP v_n1 FIND V(n1) AT=0
.MEAS OP v_n2 FIND V(n2) AT=0
.MEAS OP v_n3 FIND V(n3) AT=0
.END
```

**V(n1) = 8.3333 V**, **V(n2) = 5 V** and **V(n3) = 1.6667 V**. The second path lowers the resistance seen by the source.

| Path from n1 | Resistance | Current |
| --- | ---: | ---: |
| R1 | 1 kΩ | 8.333 mA |
| R2, R3 and R4 in series | 5 kΩ | 1.667 mA |

Both currents leave the source node. Their sum is 10 mA, just what enters it. This is Kirchhoff's
current law (KCL).

![Lab 1 diagram of the resistor ladder.](../../../figures/solver-lab-01-mna-stamps-diagram.svg)

## Key ideas

### Start with one row

Write the current balance at `n1`. Let `v1` and `v2` denote the voltages at `n1` and `n2`, measured
from ground.

```text
current through R1 + current through R2 = current injected by I1
v1 / 1000          + (v1 − v2) / 2000   = 0.010 A
```

The reciprocal of resistance is **conductance**. In millisiemens (mS), R1 contributes 1 and R2
contributes 0.5. Multiplying mS by volts gives mA. Collecting terms gives `1.5 v1 − 0.5 v2 = 10`.

### Add one component at a time

A **stamp** is the set of numbers one component adds to the equations. R1 connects to the known 0 V
reference, so it only adds 1 to the `n1` diagonal. R2 joins two unknowns. Write its current in both
directions.

| Equation | Coefficient of v1 | Coefficient of v2 |
| --- | ---: | ---: |
| Current leaving n1 through R2 | +0.5 | −0.5 |
| Current leaving n2 through R2 | −0.5 | +0.5 |

R3 repeats this pattern between `n2` and `n3`. R4 adds 1 to the `n3` diagonal. The known source
current goes on the right. The result is a short way to write three simultaneous equations.

```text
      Y (mS)          v (V)       b (mA)
[ 1.5  −0.5   0   ]   [ v1 ]       [ 10 ]
[−0.5   1.0  −0.5 ] × [ v2 ]   =   [  0 ]
[ 0    −0.5   1.5 ]   [ v3 ]       [  0 ]
```

The middle row gives `v2 = (v1 + v3)/2`. This agrees with the equal resistors on either side of
`n2`. This network needs only node voltages. [Modified nodal
analysis](https://qucs.sourceforge.net/tech/node14.html) also allows branch currents when voltage
constraints require them.

## Reading the resistor ladder

Match each resistor to its entries in the matrix. The minus signs describe how raising a neighboring
voltage reduces the current leaving this node.

![Lab 1 plot of the resistor ladder.](../../../figures/solver-lab-01-mna-stamps-plot.svg)

## Try one change

Delete the R1 line in the netlist. All 10 mA must now flow through 5 kΩ, so `n1` rises to 50 V.
The interactive lab opens R1 and R4 together. The network then loses its DC return path. There is no steady solution for the
injected current. Restore a physical return path before changing solver tolerances.

## Run the C# example

The program runs the same ladder and prints the three node voltages. The measurement names come from
the `.MEAS` lines.

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var result = SpiceCompiler.CompileText(@"3-Node MNA Ladder
I1 0 n1 10m
R1 n1 0 1k
R2 n1 n2 2k
R3 n2 n3 2k
R4 n3 0 1k
.OP
.MEAS OP v_n1 FIND V(n1) AT=0
.MEAS OP v_n2 FIND V(n2) AT=0
.MEAS OP v_n3 FIND V(n3) AT=0
.END");

if (!result.Success)
    throw new InvalidOperationException(string.Join(Environment.NewLine, result.Diagnostics));

foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

foreach (var group in result.Model.Measurements.Values)
    foreach (var measurement in group)
        if (!measurement.Success)
            throw new InvalidOperationException(measurement.Name);

Console.WriteLine($"V(n1)={result.Model.Measurements["v_n1"][0].Value:F4} V, " +
                  $"V(n2)={result.Model.Measurements["v_n2"][0].Value:F4} V, " +
                  $"V(n3)={result.Model.Measurements["v_n3"][0].Value:F4} V");
```

[Modified nodal analysis](../mna.md) · [Lab 13](solver-lab-13-parser-compiler-pipeline-junior-guide.md) · [Lab 3](solver-lab-03-controlled-sources-junior-guide.md)
