# Loading Subcircuits into Programmatic SpiceSharp Circuits

Suppose a SPICE file already describes a voltage divider and you want to
use it in a C# circuit. Load the file once with `SpiceSubcircuitLibrary`,
then connect a copy of the divider to your own voltage source. This
example splits 10 V into **5 V**.

Three names play different roles. `parts.lib` is the file, `DIVIDER` is
a [subcircuit definition](subckt.md) in it, and `XU1` is the particular
[instance](subcircuit-instance.md) you add to the circuit.

## Library File

Save these definitions as `parts.lib` in the directory where you run the
console application. Like [`.INCLUDE`](include.md) files, libraries need
no title or `.END` statement.

```spice
.SUBCKT DIVIDER IN OUT REF
RUP IN OUT 1k
RDOWN OUT REF 1k
.ENDS DIVIDER

.SUBCKT RC_FILTER IN OUT REF PARAMS: R=1k C=10n
R1 IN OUT {R}
C1 OUT REF {C}
.ENDS RC_FILTER
```

The file may also contain root `.MODEL`, `.PARAM`, `.FUNC`, `.GLOBAL`,
`.CONNECT`, `.DISTRIBUTION`, `.OPTIONS`, and `.LET` statements. Nested
`.INCLUDE` and `.LIB` dependencies are expanded while the library is loaded.
Top-level circuit components and simulation/output controls are not copied
into programmatic circuits.

## Loading and Instantiating

Save the program below as `Program.cs` in a [console project](intro.md#installation)
and run `dotnet run` from the directory containing `parts.lib`. The
order of the names in `nodes` must match the order on the `.SUBCKT` line.

| Position | Pin in `DIVIDER` | Node in the C# circuit |
| --- | --- | --- |
| 1 | `IN` | `source`, the positive terminal of the 10 V source |
| 2 | `OUT` | `out`, the junction between the two resistors |
| 3 | `REF` | `0`, ground |

The file also defines `RC_FILTER`. Loading the file makes it available.
Only a call to `AddInstance` places a copy in the circuit.

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser;

var library = SpiceSubcircuitLibrary.LoadFile("parts.lib");
var circuit = new Circuit(
    new VoltageSource("V1", "source", "0", 10.0));

library.AddInstance(
    circuit,
    subcircuitName: "DIVIDER",
    instanceName: "XU1",
    nodes: new[] { "source", "out", "0" });

var op = new OP("op");
var voltage = new RealVoltageExport(op, "out");
foreach (int _ in op.Run(circuit))
    Console.WriteLine($"{voltage.Value} V");
```

The two equal resistors split 10 V equally, so the program prints `5 V`.
For an in-memory library, pass the definition text to
`SpiceSubcircuitLibrary.LoadText` in place of the `LoadFile` call.

The target remains an ordinary SpiceSharp `Circuit`, so simulations and
exports can be created entirely in C#. `AddInstance` returns the entities
actually added, including shared model entities installed by the first
instance. Later instances from the same library reuse those shared entities.

Instance names must begin with `X`, and the node count must match the
`.SUBCKT` pin count. Validation occurs before the target circuit is changed.
An existing entity with a generated instance or model name is reported as a
collision.

## Parameters

To filter the divider output, add `using System.Collections.Generic;`
and insert this call before creating `op`. It connects `RC_FILTER` between
`out` and a new node named `filtered`.

```csharp
library.AddInstance(
    circuit,
    "RC_FILTER",
    "XFILTER",
    new[] { "out", "filtered", "0" },
    new Dictionary<string, string>
    {
        ["R"] = "10k",
        ["C"] = "100p",
    });
```

The dictionary changes `R` from 1 kΩ to 10 kΩ and `C` from 10 nF to
100 pF for this instance. Other instances keep their own values.

If you change the voltage export from `out` to `filtered`, the operating
point still reads 5 V. At steady DC, the capacitor draws no current, so
the filter resistor has no voltage drop. Use an [AC sweep](ac.md) to
see the filter reduce high-frequency signals.

## Native Hierarchy

Subcircuits are expanded by default. To keep the divider as a native
SpiceSharp `Subcircuit`, replace the `LoadFile` line in the first
example with this block. Leave the existing `AddInstance` call in place.

```csharp
var options = new SpiceCompileOptions
{
    ExpandSubcircuits = false,
};

var library = SpiceSubcircuitLibrary.LoadFile("parts.lib", options);
```

Parameter overrides may still require expansion.

## Custom Components

For libraries that also contain [ideal diodes](ideal-diode.md) or
[nonlinear passives](nonlinear-passives.md), install the optional
`SpiceSharpParser.CustomComponents` package and configure the reader at
load time.

```csharp
using SpiceSharpParser;
using SpiceSharpParser.CustomComponents;

var options = new SpiceCompileOptions
{
    Dialect = SpiceDialect.LTspice,
    ConfigureReader = settings => settings.UseCustomComponents(),
};

var library = SpiceSubcircuitLibrary.LoadFile("parts.lib", options);
```

The resulting target contains normal SpiceSharp entities plus any custom
entity types used by the selected definitions.

## Metadata and Diagnostics

`library.Subcircuits` is a case-aware dictionary of `SpiceSubcircuitInfo`
objects containing ordered pin names and default parameter expressions.
`library.Dependencies` reports recursively loaded files, and
`library.Diagnostics` retains non-fatal load diagnostics.

Source or translation errors throw `SpiceSubcircuitLibraryException`; its
`Diagnostics` property contains the structured diagnostics. API mistakes such
as an unknown definition, wrong pin count, invalid instance name, or target
name collision use standard argument, key, or operation exceptions.
