# Generate netlists with CircuitBuilder

What happens to a voltage divider when you swap one resistor?
[`CircuitBuilder`](../../SpiceSharpParser/Builder/CircuitBuilder.cs) lets
you describe the circuit once in C# and generate a new netlist for
each value you want to test.

This example uses the [6 V divider](netlist-basics.md). The upper
resistor stays at 1 kΩ. The lower resistor, `R2`, changes from 2 kΩ to
1 kΩ. The output should drop from 4 V to 3 V.

## Compare two loads

Follow the [console setup](intro.md#installation), replace `Program.cs`
with the following code and run `dotnet run`.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Builder;
using SpiceSharpParser.Common;

var builder = CircuitBuilder.Create("Divider with a variable load")
    .VoltageSource("V1", "IN", "0", dc: 6)
    .Resistor("R1", "IN", "OUT", 1000)
    .Resistor("R2", "OUT", "0", 2000)
    .OP()
    .Save("V(OUT)");

foreach (double load in new[] { 2000.0, 1000.0 })
{
    builder.SetValue("R2", load);
    var result = SpiceCompiler.CompileText(builder.ToNetlist());
    if (!result.Success)
    {
        foreach (var diagnostic in result.Diagnostics)
            Console.Error.WriteLine($"{diagnostic.Code} {diagnostic.Message}");
        return;
    }

    var model = result.Model;
    var output = model.Exports.Single(e => e.Name == "V(OUT)");
    var op = model.Simulations.Single();
    op.EventExportData += (_, _) =>
        Console.WriteLine($"R2 = {load} ohms, V(OUT) = {output.Extract():G6} V");
    op.Execute(model.Circuit);
}
```

```text
R2 = 2000 ohms, V(OUT) = 4 V
R2 = 1000 ohms, V(OUT) = 3 V
```

### Follow the first run

The builder produces ordinary SPICE text. Add
`Console.WriteLine(builder.ToNetlist());` just after `SetValue` to see
what reaches the compiler.

| C# call | SPICE text | Effect |
| --- | --- | --- |
| `.VoltageSource("V1", "IN", "0", dc: 6)` | `V1 IN 0 DC 6` | Hold the input at 6 V. |
| `.Resistor("R2", "OUT", "0", 2000)` | `R2 OUT 0 2k` | Connect the lower resistor from the output to ground. |
| `.OP()` | `.OP` | Calculate steady voltages and currents. |
| `.Save("V(OUT)")` | `.SAVE V(OUT)` | Make the output voltage available to the program. |

On the second run, `SetValue("R2", 1000)` changes the resistor line to
`R2 OUT 0 1k`. Both resistors now have the same value, so each drops
half of the 6 V supply.

`ToNetlist()` adds the title and `.END`. Between them it groups the
components, models, controls, analyses and outputs in that order.

## Choose standard resistor values

The [`StandardValues` utility](../../SpiceSharpParser/Utilities/StandardValues.cs)
can supply the values for the same loop. Add
`using SpiceSharpParser.Utilities;` and replace the `foreach` line with
`foreach (double load in StandardValues.GetValuesInRange(1000, 1500, StandardValues.E12Multipliers))`.
The range includes both endpoints. You should get 3 V, about 3.273 V and
3.6 V for 1 kΩ, 1.2 kΩ and 1.5 kΩ respectively.

To select one value near a positive target, use `NearestE12`, `NearestE24`
or `NearestE96`. For a comparison that varies more than one component,
see [design exploration](design-exploration.md).

## Choosing an API

- Supply full names such as `R1` and `V1`, and numeric values in base
  units. The builder formats values using SPICE scale factors and up to
  six significant digits.
- `SetValue` changes the fourth field of a component line. Use it for
  simple `R`, `L` and `C` values. To change a source, call its builder
  method again with the same name. The component lookup ignores case.
- `RawLine` adds a control line. For a parameter sweep inside a single
  netlist, see [`.STEP`](step.md).
- When setting a nonzero `start` in `Tran`, supply `maxStep` too. For
  example, `.Tran(1e-6, 0.01, start: 0.002, maxStep: 1e-6)` emits
  four time values. With only three, the [transient reader](tran.md)
  treats the third value as the maximum step.
- `Build()` calls the parser and reader directly and returns a
  `SpiceSharpModel`. Use `ToNetlist()` with
  [`SpiceCompiler`](../../../PROJECT_GUIDE.md#structured-compilation)
  for structured diagnostics, dialect settings and custom reader mappings.
  Both approaches leave simulation execution to the caller.
- To add a netlist definition to an existing SpiceSharp `Circuit`, use a
  [subcircuit library](subcircuit-library.md).
- To start with SPICE text and generate C# source, use
  [`SpiceSharpCSharpWriter`](csharp-writer.md).
