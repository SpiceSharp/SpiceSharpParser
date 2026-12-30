# .SAVE Statement

Use `.SAVE` to choose signals to read from C# as a simulation runs.
Each entry in `model.Exports` is a reader for the **current value**.
Call `Extract()` during `EventExportData` and keep the values you need.
The directive by itself writes no file.

For a table you can read after the run, use [`.PRINT`](print.md).
For a single result such as the peak voltage, use [`.MEAS`](meas.md).

## Typical Usage

```spice
RC Circuit
V1 IN 0 PULSE(0 5 0 1n 1n 500u 1m)
R1 IN OUT 1k
C1 OUT 0 1u
.TRAN 1e-6 2e-3
.SAVE V(OUT) V(IN) I(V1)
.END
```

The pulse source switches between 0 V and 5 V. The capacitor charges
gradually through the resistor. At the end of the first 500 µs pulse,
expect `V(OUT)` near **1.97 V**. The three exports let you compare that
voltage with the input and the source current. The [C# example](#c-api)
reads just the output voltage.

## Syntax

```
.SAVE
.SAVE [<type>] <expr1> [<expr2> ...]
```

| Parameter | Description |
|-----------|-------------|
| `type` | Optional analysis filter: `OP`, `TRAN`, `AC`, `DC` |
| `expr` | Signal expressions to save |

Bare `.SAVE` requests node voltages and component currents for every simulation.
Specify at least one expression when using a filter.

## Signal Expressions

| Expression | Description |
|------------|-------------|
| `V(node)` | Voltage at node (referenced to ground) |
| `V(node1, node2)` | Voltage difference between two nodes |
| `I(V1)`, `I(R1)` | Current through a component that exposes it |
| `@device[param]` | Device property, such as `@R1[i]` |
| `VM(node)`, `VP(node)` | AC magnitude and phase in radians |
| `name` | Expression defined with [`.LET`](let.md) |

In [AC analysis](ac.md), plain `V(node)` and `I(device)` return the real
component. Use `VM(node)` and `IM(device)` for magnitudes.

## Examples

```spice
* Save specific signals
.SAVE V(OUT) V(IN) I(V1)

* Request all node voltages and component currents
.SAVE

* Save only during transient analysis
.SAVE TRAN V(OUT)

* Save voltage difference
.SAVE V(OUT, IN)
```

## C# API

Save the example as `save.cir` and run the console program with
`dotnet run -- save.cir`. In a netlist with multiple analyses or [`.STEP`](step.md)
points, the same signal name may appear several times. Select the export for
the current simulation.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var compilation = SpiceCompiler.CompileFile(args[0]);
var model = compilation.Model
    ?? throw new InvalidOperationException(string.Join(Environment.NewLine, compilation.Diagnostics));
foreach (var sim in model.Simulations)
{
    var vout = model.Exports.Single(e => e.Simulation == sim && e.Name == "V(OUT)");
    sim.EventExportData += (_, _) => Console.WriteLine($"{sim.Name} {vout.Extract()} V");
    sim.Execute(model.Circuit);
}
```

<a id="mna-view"></a>

## When the simulator reads an export

Once the solver finishes a point, `.SAVE` reads the solution of the
[modified nodal analysis](solver/mna.md) (MNA) equations. The choice of exports leaves
the equations unchanged.

| Expression | Where it comes from |
|------------|---------------------|
| `V(node)` | Node-voltage unknown in the MNA solution vector. |
| `V(a,b)` | Difference between two node-voltage unknowns. |
| `I(Vsource)` | Branch-current unknown added for a voltage source. |
| `@device[param]` | Device behavior property computed from the solved state. |

For example, `I(V1)` is available because an ideal voltage source adds a
branch-current unknown to MNA.
