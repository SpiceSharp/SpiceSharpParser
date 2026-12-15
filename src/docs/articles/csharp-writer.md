# Generate C# from a netlist

The [voltage divider](netlist-basics.md) fits in a few lines of SPICE.
What would the same circuit look like in C#?
[`SpiceSharpCSharpWriter`](../../SpiceSharpParser/SpiceSharpCSharpWriter.cs)
generates a class you can inspect, then lets you run the circuit and
check that it still gives **4 V**.

Use this workflow for **trusted netlists**. The methods that build the
circuit and simulations compile and run generated C# in your process.
If you only need the netlist's own `.SAVE` or `.MEAS` results, use
the [compiler workflow](intro.md#workflow-overview).

## Generate and check a divider

In a [.NET 8 console project](intro.md#installation), replace `Program.cs`
with the example below and run `dotnet run`. The program first prints
the generated class, then prints a single voltage.

```csharp
using System;
using System.Linq;
using SpiceSharp.Simulations;
using SpiceSharpParser;

var parser = new SpiceNetlistParser();
var parsed = parser.ParseNetlist("""
    Divider for code generation
    V1 IN 0 6
    R1 IN OUT 1k
    R2 OUT 0 2k
    .OP
    .END
    """);

if (parsed.ValidationResult.HasError)
{
    foreach (var error in parsed.ValidationResult)
        Console.Error.WriteLine(error);
    return 1;
}

var writer = new SpiceSharpCSharpWriter();
var netlist = parsed.FinalModel;
var source = writer.WriteCreateCircuitClass("Divider", netlist);
Console.WriteLine(source.ToFullString());

var circuit = writer.CreateCircuit(netlist);
var op = writer.CreateSimulations(netlist).OfType<OP>().Single();
var output = new RealVoltageExport(op, "OUT");
foreach (int _ in op.Run(circuit))
    Console.WriteLine($"V(OUT) = {output.Value:G6} V");
return 0;
```

### Read the generated class

1. Find `CreateCircuit`. Look for the source `V1` and the two resistors.
   The node `OUT` connects `R1` and `R2`.
2. Find `CreateSimulations`. The `.OP` line in the input requests one
   [operating point](op.md), which is why the program selects one `OP`.
3. Check the last line of output. `RealVoltageExport` reads the voltage
   at `OUT` when the simulation runs. You should see **`V(OUT) = 4 V`**.

Try changing `R2 OUT 0 2k` to `R2 OUT 0 1k`. The resistors now divide
the supply equally and the last line should read `V(OUT) = 3 V`.

## Choose the output

| Method | Result |
| --- | --- |
| `WriteCreateCircuitClass(name, netlist)` | A Roslyn syntax node. Use `ToFullString()` for the C# source. Choose a valid C# class name. |
| `CreateCircuitAssembly(name, netlist)` | An in-memory assembly, or `null` if compilation fails during emission. |
| `CreateCircuit(netlist)` | An `EntityCollection` created by invoking the generated factory. |
| `CreateSimulations(netlist)` | A list of SpiceSharp simulations ready for the caller to run. |

The default `validateClass` check examines syntax. To verify the generated
circuit, compile the code and compare a known operating point or waveform.
The last two methods each generate and compile an assembly. If you only
want to inspect the source, stop after printing it.

For dialect-specific behavioral expressions, set the same
[compatibility preset](../../../PROJECT_GUIDE.md#dialect-compatibility)
on `parser.Settings.Compatibility` before parsing and `writer.Compatibility`
before generation. The writer has its own set of supported statements.
Check the [writer integration tests](../../SpiceSharpParser.IntegrationTests/ModelWriters/CSharpWriterTests.cs)
for examples.

For the reverse workflow, [`CircuitBuilder`](circuit-builder.md) creates
SPICE text from C# component and analysis calls.
