# Inspect a circuit and check its DC bias

Two equal resistors across 6 V should give 3 V at their midpoint.
Why might you measure only 2 V? A third resistor connected to the
output gives current another path to ground.

```text
 IN (6 V) ─── R1 (10 kΩ) ─── OUT ──┬── R2 (10 kΩ) ──── 0
                                   └── Rload (10 kΩ) ─ 0
```

Use `CircuitInspector` to see which components share the output node.
Then run `SmokeTester.QuickCheck` to calculate the **DC bias**, the
steady voltages when the circuit has settled.

## Find the extra load

In the [console project](intro.md#installation), replace `Program.cs`
with this code and run `dotnet run`. The netlist is embedded in the
program and needs only the core parser package.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Analysis;

var netlist = """
    Divider with a load
    V1 IN 0 6
    R1 IN OUT 10k
    R2 OUT 0 10k
    Rload OUT 0 10k
    .OP
    .SAVE V(OUT)
    .END
    """;

var result = SpiceCompiler.CompileText(netlist);
if (!result.Success)
{
    foreach (var diagnostic in result.AllDiagnostics)
        Console.Error.WriteLine($"{diagnostic.Code} {diagnostic.Message}");
    return;
}

var inspector = new CircuitInspector(result.Model);
var connected = inspector.GetComponentsConnectedTo("OUT").OrderBy(name => name);
Console.WriteLine($"At OUT: {string.Join(", ", connected)}");

void PrintBias()
{
    var check = SmokeTester.QuickCheck(inspector.Model);
    if (!check.IsPass || !check.NodeVoltages.TryGetValue("OUT", out double volts)
        || !double.IsFinite(volts))
        throw new InvalidOperationException(check.DiagnosticSummary());

    double load = inspector.GetComponentValue("Rload");
    Console.WriteLine($"Load = {load} ohms, V(OUT) = {volts:G6} V");
}

PrintBias();
if (!inspector.SetComponentValue("Rload", 100_000))
    throw new InvalidOperationException("Could not change the load.");
PrintBias();
```

```text
At OUT: R1, R2, Rload
Load = 10000 ohms, V(OUT) = 2 V
Load = 100000 ohms, V(OUT) = 2.85714 V
```

### Why the voltage changes

`Rload` and `R2` connect to the same two nodes. They are in parallel,
so they act like a single resistor of lower resistance. For two equal
resistors in parallel, the resistance halves.

| Load | Resistance from `OUT` to ground | Voltage at `OUT` |
| --- | ---: | ---: |
| No extra resistor | 10 kΩ | 3 V |
| 10 kΩ | 5 kΩ | 2 V |
| 100 kΩ | About 9.09 kΩ | About 2.86 V |

For the first run, the [divider calculation](netlist-basics.md#check-the-answer)
is `6 V × 5 / (10 + 5) = 2 V`. A larger load resistance draws less
current and brings the output closer to 3 V. Both runs pass the
operating-point check. Only your design requirements can tell you
whether either voltage is acceptable.

## Inspect the translated circuit

- `GetNodes()` lists distinct node names, including ground when connected.
  `GetComponentsConnectedTo(node)` matches node names case-insensitively.
- Use `GetComponentNames()` to find valid instance names before calling
  `GetComponentInfo(name)`. An unknown name can throw. The returned info
  includes the component type, pin order and, for supported semiconductor
  devices, the [model name](model.md).
- `GetComponentValue` and `SetComponentValue` work with ordinary resistors,
  capacitors and inductors in ohms, farads and henries. The setter changes
  the model in place. The original text stays unchanged. For independent
  versions, [rebuild the netlist](circuit-builder.md). For a parameter
  sweep, use [.STEP](step.md).

## Interpret the check

`QuickCheck(model)` runs the structural linter and creates a fresh DC
operating-point simulation. It collects node voltages without requiring
an explicit `.OP` or `.SAVE`. Ground is omitted from `NodeVoltages`.
Run the [configured simulations](intro.md#collecting-results) separately
for sweeps, transient waveforms and measurements.

`IsPass` requires a model without validation errors, no lint errors and
a converged operating point. Warnings can remain. Check `DiagnosticSummary()`
if the operating point fails.

For [structured diagnostics](../diagnostics.md), dialect settings
or custom components, compile first as above. The `QuickCheck(string)`
overload uses the default parser and reader.

Treat `DeviceRegions` as estimates. The [BJT](bjt.md) check uses a fixed
0.5 V junction threshold. The [MOSFET](mosfet.md) check assumes a 0.7 V
threshold unless you pass another value to `GetMOSFETRegion`. These tests
assume NPN and NMOS polarity and do not account for PNP or PMOS operation.
