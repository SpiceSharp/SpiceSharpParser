# .OP Statement

Use `.OP` to find the steady voltages and currents for one set of source
values. This is the **DC operating point**. It tells you, for example,
whether a voltage divider supplies the voltage you expect before you
connect a load.

## Example

The [first netlist](netlist-basics.md) uses a 6 V supply. Here we use
12 V and check the result against the voltage-divider formula.

![A 12 V supply feeds 1 kΩ and 2 kΩ resistors in series. OUT is 8 V above ground.](../figures/op-schematic.svg)

```spice
Voltage divider
V1 VCC 0 12
R1 VCC OUT 1k
R2 OUT 0 2k
.OP
.SAVE V(OUT)
.END
```

Expect **8 V at OUT**. The two resistors carry the same current,
$12\,\mathrm{V}/3\,\mathrm{k}\Omega = 4\,\mathrm{mA}$. The 2 kΩ resistor
connects OUT to ground, so the voltage across it is 8 V.

Try changing `R2` to `1k`. Equal resistors split the 12 V supply evenly,
so the result should fall to 6 V.

## Syntax

```
.OP
```

The statement takes no parameters. Add [`.SAVE V(OUT)`](save.md) to
read the voltage in C# or [`.PRINT OP V(OUT)`](print.md) to collect it
in a one-row table.

## Typical Usage

- **Check a bias point.** In an amplifier, inspect the transistor's terminal
  voltages and current before applying a signal.
- **Change the input.** Use [`.DC`](dc.md) to repeat the operating-point
  calculation across a range of source values.
- **Check a charging curve.** Use [`.TRAN`](tran.md) for the time it takes
  to reach steady state. A DC operating point alone has no time axis.

## C# API

Save the example as `divider.cir` and run the console program with
`dotnet run -- divider.cir`. The output event fires once for this operating
point. Selecting `V(OUT)` by name also works with the first netlist,
which saves both voltage and current.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var compilation = SpiceCompiler.CompileFile(args[0]);
var model = compilation.Model
    ?? throw new InvalidOperationException(string.Join(Environment.NewLine, compilation.Diagnostics));
var sim = model.Simulations.Single();
var vout = model.Exports.Single(e => e.Name == "V(OUT)");
sim.EventExportData += (s, args) =>
{
    Console.WriteLine($"V(OUT) = {vout.Extract()} V");
};
sim.Execute(model.Circuit);
```

<a id="mna-view"></a>

## Which voltages and currents the solver finds

In **modified nodal analysis (MNA)** the solver finds node voltages and
selected branch currents together. At steady DC, an ideal capacitor is an
open circuit and an ideal inductor has zero voltage across it. A node
connected only through capacitors can therefore lack a DC path to ground.

For nonlinear devices, Newton iteration refines an initial guess until
successive solutions agree within the configured tolerances. In the
equation below, `Y` is the circuit matrix, `x` contains the unknowns and
`rhs` is the right-hand side containing source terms.

```text
load DC/Newton matrix
solve Y*x = rhs
update nonlinear device guesses
repeat until convergence
```

For the full matrix algorithm, see
[How SpiceSharp Solves Circuits](solver/mna.md#modified-matrix-algorithm-step-by-step).

---

**[Beginner path · 3 of 7](../learning-paths.md#beginner)** · [← Run a simulation](intro.md) · [DC sweep →](dc.md)
