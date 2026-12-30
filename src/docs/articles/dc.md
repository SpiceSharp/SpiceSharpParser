# .DC Statement

Use `.DC` to vary a voltage or current source and see how the rest of the
circuit responds. Each step computes a fresh [DC operating point](op.md).
The horizontal axis is the source value. For a waveform over time, use
[`.TRAN`](tran.md).

## Typical Usage

![A swept voltage source and a 10 Ω resistor connect between node in and ground.](../figures/dc-schematic.svg)

```spice
IV Characteristic
V1 in 0 0
R1 in 0 10
.DC V1 -10 10 1
.SAVE V(in) I(V1)
.END
```

Here `V1` drives a 10 Ω resistor. The sweep replaces its initial value
of 0 V with 21 values from −10 V through +10 V. Look at three of the
results.

| Swept voltage | `I(V1)` |
|---:|---:|
| −10 V | +1 A |
| 0 V | 0 A |
| +10 V | −1 A |

![Twenty-one simulated points on a descending line from −10 V and +1 A to +10 V and −1 A.](../figures/dc-plot.svg)

**Why is the current negative at +10 V?** A positive source current flows
into the source's positive terminal. At +10 V the source supplies 1 A to
the resistor, so the current leaves that terminal.

## Syntax

```
.DC <source> <start> <stop> <step> [<source2> <start2> <stop2> <step2> ...]
```

| Parameter | Description |
|-----------|-------------|
| `source` | Independent voltage or current source, such as `V1` or `I1` |
| `start` | First value in volts or amperes |
| `stop` | Limit, included if a step lands on it |
| `step` | Nonzero increment, negative for a descending sweep |

For example, `.DC V1 0 1 0.3` stops at 0.9 V. The next step would exceed 1 V.

Repeat the four arguments for each additional source. The last source changes
fastest. For nested sweeps, [`.PRINT`](print.md) and [`.MEAS`](meas.md) use the
last source as their independent variable. [`.PLOT`](plot.md) uses the first.

## Examples

```spice
* Single sweep: V1 from -5V to 5V in 0.1V steps
.DC V1 -5 5 0.1

* Sweep V2 from 0 to 3 V at each value of V1
.DC V1 0 5 0.1 V2 0 3 1

* Descending current sweep from 1 mA to 0 A
.DC I1 1m 0 -0.1m
```

You can use [`.STEP`](step.md) parameters in the sweep limits. For example,
`.STEP PARAM n LIST 1 2` and `.DC V1 0 {n} 1` give two points in the first
simulation and three in the second.

## Diode IV Curve

Replace the resistor with a [diode](diode.md). Its current grows rapidly
as the forward voltage increases. Plot `-I(V1)` as the forward diode
current when processing the samples in C#.

```spice
Diode characteristic
D1 OUT 0 1N914
V1 OUT 0 0
.model 1N914 D(Is=2.52e-9 Rs=0.568 N=1.752)
.DC V1 -1 1 10e-3
.SAVE I(V1)
.END
```

## C# API

Save either complete example as `sweep.cir` and run the console program with
`dotnet run -- sweep.cir`.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var compilation = SpiceCompiler.CompileFile(args[0]);
var model = compilation.Model
    ?? throw new InvalidOperationException(string.Join(Environment.NewLine, compilation.Diagnostics));
var sim = model.Simulations.OfType<DcWithEvents>().Single();
var export = model.Exports.Single(e => e.Name == "I(V1)");
sim.EventExportData += (s, args) =>
{
    Console.WriteLine($"{sim.GetCurrentSweepValue()[0]} V, {export.Extract()} A");
};
sim.Execute(model.Circuit);
```

<a id="mna-view"></a>

## What the solver recalculates at each sweep point

**Modified nodal analysis (MNA)** solves for the node voltages and selected
branch currents at each step. For each source value, the circuit matrix
`Y` and the right-hand side `rhs` determine the solution `x`.

```text
for each sweep value:
  set swept source value
  load DC/Newton matrix
  solve Y*x = rhs
  export requested values
```

A fixed resistor contributes the same conductance at every point. A diode's
conductance depends on its voltage. Newton iteration updates the matrix
of local slopes (the Jacobian) and the right-hand side until the nonlinear
solution converges.

See [How SpiceSharp Solves Circuits](solver/mna.md#modified-nodal-analysis)
for the shared MNA format.

---

**[Beginner path · 4 of 7](../learning-paths.md#beginner)** · [← Operating point](op.md) · [Capacitor charging →](tran.md)
