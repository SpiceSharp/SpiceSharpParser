# .PRINT Statement

The `.PRINT` statement specifies signals to print as tabular data during simulation. Results are stored in the `Prints` collection of the `SpiceSharpModel`.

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
.PRINT AC V(OUT)

* Print output and input noise densities at each frequency
.PRINT NOISE
```

## MNA View

`.PRINT` is an output request, not a device. It does not stamp the matrix.
During each accepted output point, it reads expressions from the solved MNA
state and stores them as table rows.

For example, `V(OUT)` reads a node-voltage unknown, while `I(V1)` reads the
branch-current unknown that MNA created for voltage source `V1`.

## Output Format

Each matching simulation execution appends a separate `Print` table to `model.Prints` for each `.PRINT` statement. Row indices start at zero in every table. Running the same simulation again leaves earlier tables unchanged.

The first column contains time for TRAN, frequency in hertz for AC and NOISE, or the sweep value for DC. The remaining columns contain the requested signals. OP tables contain only signal columns.

## Typical Usage

```spice
Resistor IV
V1 IN 0 0
R1 IN 0 10
.DC V1 -5 5 0.5
.PRINT DC V(IN) I(V1)
.END
```

## C# API

```csharp
using SpiceSharpParser.Common;

var model = reader.Read(parseResult.FinalModel);

foreach (var simulation in model.Simulations)
{
    simulation.Execute(model.Circuit);
}

foreach (var print in model.Prints)
{
    Console.WriteLine(print.Name);
    foreach (var row in print.Rows)
    {
        Console.WriteLine(string.Join(", ", row.Columns));
    }
}
```
