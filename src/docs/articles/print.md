# .PRINT Statement

Use `.PRINT` to collect a table of results in memory. After the simulation,
read `model.Prints` to display the rows or write them to a file. The
[C# example](#c-api) prints the column names and rows to the console.

## Typical Usage

```spice
Resistor IV
V1 IN 0 0
R1 IN 0 10
.DC V1 -5 5 0.5
.PRINT DC V(IN) I(V1)
.END
```

The [DC sweep](dc.md) produces 21 rows. The first column holds the swept
value of `V1`. Here `V(IN)` matches it because `V1` sets the voltage
between IN and ground.

| Sweep | `V(IN)` | `I(V1)` |
|---:|---:|---:|
| −5 V | −5 V | +0.5 A |
| 0 V | 0 V | 0 A |
| +5 V | +5 V | −0.5 A |

At +5 V the source delivers 0.5 A to the resistor. The reported current
is negative because it leaves the source's positive terminal.

## Output Format

Each matching simulation execution appends a separate `Print` table to `model.Prints` for each `.PRINT` statement. Row indices start at zero in every table. Running the same simulation again leaves earlier tables unchanged.

The first column contains time in seconds for TRAN, frequency in hertz for
AC and NOISE, or the innermost sweep value for [DC](dc.md). The remaining
columns contain the requested signals. OP tables contain only signal columns.

An empty signal list requests node voltages and component currents, except for
[`.PRINT NOISE`](noise.md), which requests output and input noise densities.
Without an analysis filter, the reader removes columns containing only `NaN`
(*not a number*).
With a filter, the table retains those columns.

## Syntax

```
.PRINT [<type>] [<expr1> <expr2> ...]
```

| Parameter | Description |
|-----------|-------------|
| `type` | Optional analysis filter (`DC`, `AC`, `NOISE`, `TRAN`, `OP`) |
| `expr` | Signal expressions to output |

## Examples

```spice
* Print voltages for all analysis types
.PRINT V(OUT) V(IN)

* Print only during transient analysis
.PRINT TRAN V(OUT) I(V1)

* Print during AC analysis
.PRINT AC VM(OUT) VP(OUT)

* Print output and input noise densities at each frequency
.PRINT NOISE
```

## C# API

Save the example as `print.cir` and run the console program with
`dotnet run -- print.cir`. Expect 21 rows, including both sweep endpoints.

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var compilation = SpiceCompiler.CompileFile(args[0]);
var model = compilation.Model
    ?? throw new InvalidOperationException(string.Join(Environment.NewLine, compilation.Diagnostics));

foreach (var simulation in model.Simulations)
{
    simulation.Execute(model.Circuit);
}

foreach (var print in model.Prints)
{
    Console.WriteLine(print.Name);
    Console.WriteLine(string.Join(", ", print.ColumnNames));
    foreach (var row in print.Rows)
    {
        Console.WriteLine(string.Join(", ", row.Columns));
    }
}
```

<a id="mna-view"></a>

## When the simulator adds a row

At each accepted output point, `.PRINT` reads the solution of the modified
nodal analysis (MNA) equations. It stores a row without changing the
equations.

For example, `V(OUT)` reads a node-voltage unknown, while `I(V1)` reads the
branch-current unknown that MNA created for voltage source `V1`.
