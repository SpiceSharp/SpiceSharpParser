# SpiceSharpParser Detailed Guide

SpiceSharpParser turns SPICE text into a [SpiceSharp](https://github.com/SpiceSharp/SpiceSharp)
circuit, simulations and result collectors. This guide follows a circuit
from a file to a measured result. For device syntax, use the
[article index](src/docs/articles/README.md).

| Task | Section |
| --- | --- |
| Run a file and find its measurements | [Quick example](#quick-example) |
| Track included files, diagnose errors or enforce a warning policy | [Structured compilation](#structured-compilation) |
| Choose an API and read simulation results | [Workflow](#workflow) |
| Look up an analysis, device or modeling technique | [Supported features](#supported-features) |
| Add a text library to a C# circuit | [Reusable text subcircuit libraries](#reusable-text-subcircuit-libraries) |
| Import PSpice or LTspice syntax | [Dialect compatibility](#dialect-compatibility) |
| Use A-devices, digital logic or a 555 timer | [Custom components](#custom-components) |
| Build and test a checkout | [Building from source](#building-from-source) |

## Installation

The core package targets .NET Standard 2.0 and .NET 8. To follow the
examples, start a console project with the .NET 8 SDK.

```shell
dotnet new console -n NetlistDemo
cd NetlistDemo
dotnet add package SpiceSharp-Parser
```

For the [optional models](#custom-components), also run
`dotnet add package SpiceSharpParser.CustomComponents`. The core package
alone can load your own text [subcircuits](src/docs/articles/subckt.md).

## Quick Example

Save this file as `charge.cir` in the project directory. Keep the title
and `.END`. The [netlist walkthrough](src/docs/articles/netlist-basics.md)
explains the node names and units.

```spice
Charge time for two capacitors
V1 IN 0 PULSE(0 5 1m 1u 1u 15m 30m)
R1 IN OUT 1k
C1 OUT 0 {cap}
.STEP PARAM cap LIST 1u 2u
.TRAN 10u 10m 0 5u
.SAVE V(IN) V(OUT)
.MEAS TRAN half_time TRIG V(IN) VAL=2.5 RISE=1 TARG V(OUT) VAL=2.5 RISE=1
.END
```

Replace `Program.cs` with the following code and run `dotnet run -- charge.cir`.
The program checks compilation, runs every simulation, then checks each
measurement. You can reuse it with the [555 netlist](#the-same-555-from-a-text-netlist)
later in this guide.

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;

if (args.Length != 1)
{
    Console.Error.WriteLine("Supply a netlist path.");
    return 1;
}

var result = SpiceCompiler.CompileFile(args[0]);
foreach (var diagnostic in result.Diagnostics)
    Console.Error.WriteLine($"{diagnostic.Code} {diagnostic.Span.FilePath} " +
                            $"{diagnostic.Span.Start} {diagnostic.Message}");

if (!result.Success)
    return 1;

var model = result.Model;
foreach (var simulation in model.Simulations)
    simulation.Execute(model.Circuit);

if (model.Measurements.Count == 0)
{
    Console.Error.WriteLine("No measurements found. Check the .MEAS statements.");
    return 1;
}

var failed = false;
foreach (var group in model.Measurements.Values)
{
    foreach (var measurement in group)
    {
        failed |= !measurement.Success;
        string value = measurement.Success ? measurement.Value.ToString("G6") : "failed";
        Console.WriteLine($"{measurement.SimulationName}  {measurement.Name} = {value}");
    }
}
return failed ? 1 : 0;
```

[`.STEP`](src/docs/articles/step.md) creates two runs. Each
[`.MEAS`](src/docs/articles/meas.md) result is the time in seconds
between the input and output reaching 2.5 V. The delay is approximately
`R × C × ln(2)`.

| Capacitance | Expected `half_time` | In milliseconds |
| --- | ---: | ---: |
| 1 µF | 0.000693 s | 0.693 ms |
| 2 µF | 0.001386 s | 1.386 ms |

To see how a measurement can fail after a successful compile, change only
the target to `TARG V(OUT) VAL=6`. The 5 V drive cannot produce that
crossing. Restore `VAL=2.5` before reusing the example.

## Structured Compilation

Use `SpiceCompiler.CompileFile(path, options)` for files or
`SpiceCompiler.CompileText(text, options)` for a string. Both parse,
preprocess, translate and optionally lint the circuit. Simulation starts
when you call `Execute`.

### Decide whether to run

| Question | What to check |
| --- | --- |
| Can I execute the model? | `result.Success` is true and `result.Model` is available. |
| Does the input pass my application's warning policy? | Check `result.PolicySuccess`. A warning promoted to an error can fail this check while the model remains available. |
| Where did compilation stop? | Inspect `InputModel`, `ExpandedModel` and `TranslatedModel`. These can be missing or partial. Use only `Model` for execution. |
| Did the requested measurement succeed? | After execution check each measurement's `Success` before reading `Value`. |

### Configure diagnostics for CI

This standalone `Program.cs` checks a file using the LTspice preset and
writes SARIF to standard output. Run `dotnet run -- charge.cir` to try the
policy on the same input. Choose the [dialect](#dialect-compatibility)
that matches your own files.

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Diagnostics;

if (args.Length != 1)
{
    Console.Error.WriteLine("Supply a netlist path.");
    return 1;
}

var options = new SpiceCompileOptions
{
    Dialect = SpiceDialect.LTspice,
    DiagnosticPolicy = new SpiceDiagnosticPolicy
    {
        WarningsAsErrors = true,
        SuppressedCodes = { SpiceDiagnosticCodes.IgnoredConstruct },
        SeverityOverrides =
        {
            [SpiceDiagnosticCodes.NoSimulation] = DiagnosticSeverity.Info,
        },
    },
};

var result = SpiceCompiler.CompileFile(args[0], options);
Console.WriteLine(SpiceDiagnosticFormatter.ToSarif(result));
return result.PolicySuccess ? 0 : 1;
```

Use `SpiceDiagnosticFormatter.ToJson(result)` to retain raw and effective
diagnostics, source spans, suggested fixes and include stacks. `ToSarif`
exports effective diagnostics in SARIF 2.1.0. Use the
[diagnostic reference](src/docs/diagnostics.md) to interpret each code.

- `AllDiagnostics` holds the original messages. `Diagnostics` applies
  the policy. `SuppressedDiagnostics` records messages hidden by the policy.
  Raw errors cannot be suppressed or downgraded.
- `Compatibility` groups diagnostics by code, construct and file. Start
  with `BlockerCount`, then inspect `Unsupported` and `Ignored` to find
  constructs that need attention.
- Structural linting runs by default. Set `RunLinter = false` to disable
  it. `ContinueAfterErrors` defaults to true, with a shared budget of 25
  syntax errors across the root file and its dependencies. Change
  `MaximumSyntaxErrors` to adjust the budget. A dependency that cannot
  be recovered can be skipped while sibling files are processed.

### Resolve includes and library sections

`CompileFile` uses the input file's directory by default. For text from an
editor, set `SpiceCompileOptions.WorkingDirectory` to the directory that
contains the circuit's dependencies. A root file access error normally
produces `SSP2001` or `SSP2002`. Set `ThrowOnFileAccessError` to request
an exception.

1. Find the [`.INCLUDE`](src/docs/articles/include.md), `.INC` or file-backed
   [`.LIB`](src/docs/articles/lib.md) occurrence in `result.Dependencies`.
   The list follows discovery order and includes missing files.
2. Compare the requested path, resolved path, resolution status and selected
   library section. Each entry also identifies the directive's source span.
3. For an error inside a file, follow the diagnostic's `IncludeStack` from
   the root to the failing line. Editor integrations can use the same
   directive spans in `RelatedLocations`.

## Workflow

### Which API Should I Use?

| Starting point | API |
| --- | --- |
| Complete text or a file | [`SpiceCompiler`](#structured-compilation) |
| Component values and connections in C# | [`CircuitBuilder`](src/docs/articles/circuit-builder.md) |
| C# source generated from SPICE text | [`SpiceSharpCSharpWriter`](src/docs/articles/csharp-writer.md) |
| Circuit inspection and basic simulation checks | [`CircuitInspector` and `SmokeTester`](src/docs/articles/circuit-inspection.md) |
| Sensitivity and design comparisons | [`SensitivityAnalyzer` and `DesignSpaceExplorer`](src/docs/articles/design-exploration.md) |
| Separate parsing and translation stages | `SpiceNetlistParser.ParseNetlist` and `SpiceSharpReader.ReadResult` |
| One or more `.SUBCKT` definitions | [`SpiceSubcircuitLibrary.LoadFile` or `LoadText`](#reusable-text-subcircuit-libraries) |
| Built-in digital or analog blocks | [`DigitalSubcircuitLibrary` or `AnalogSubcircuitLibrary`](#included-models) |

For a direct parse, check `parsed.ValidationResult.HasError` before
passing `parsed.FinalModel` to the reader. The parser stops at the first
syntax error by default. `ReadResult` returns source-located diagnostics,
a `PartialModel` for inspection and a `Model` when `Success` is true.
The older `Read` method can return a partial model even after a translation
error. API misuse, cancellation and unexpected failures can still throw.

### SpiceSharpModel

Use `model.Title` to identify the input. Run each entry in
`model.Simulations` against `model.Circuit`. A single analysis can emit
many data points, and a sweep can create multiple simulations.

| Output | Where and when to read it |
| --- | --- |
| [`.SAVE`](src/docs/articles/save.md) | Select `model.Exports` for the current simulation and call `Extract()` inside `EventExportData`. |
| [`.PRINT`](src/docs/articles/print.md) | Read the tables in `model.Prints` after execution. |
| [`.PLOT`](src/docs/articles/plot.md) | Read the curves in `model.XyPlots` after execution. |
| [`.MEAS` / `.MEASURE`](src/docs/articles/meas.md) | Read `model.Measurements` by name. Check all entries when sweeping. |
| [`.FOUR`](src/docs/articles/four.md) | Read `model.FourierAnalyses` for harmonics and distortion after a transient run. |
| [`.WAVE`](src/docs/articles/wave.md) | Look for a WAV file after the first transient run finishes. |

For a complete event handler, see [collecting results](src/docs/articles/intro.md#collecting-results).
The [cookbook runner](circuits/README.md#run-a-circuit) shows how to report
measurements and Fourier results from the same file.

### Reusable Text Subcircuit Libraries

`SpiceSubcircuitLibrary` loads include-style text files containing `.SUBCKT`
definitions and adds selected instances to an ordinary programmatic SpiceSharp
`Circuit`. Library files do not need a title or `.END` statement.

Save these two definitions as `digital.lib` in the project directory.

```spice
* digital.lib
.SUBCKT NAND2 A B Y VDD VSS PARAMS: VTH=0.5
RINA A VSS 1G
RINB B VSS 1G
BY Y VSS V={if(V(A,VSS)>VTH*V(VDD,VSS),if(V(B,VSS)>VTH*V(VDD,VSS),0,V(VDD,VSS)),V(VDD,VSS))}
.ENDS NAND2

.SUBCKT RC_FILTER IN OUT GND PARAMS: R=10k C=100p
R1 IN OUT {R}
C1 OUT GND {C}
.ENDS RC_FILTER
```

The pin order after each `.SUBCKT` name is the instance contract. Defaults
declared after `PARAMS:` can be overridden independently for every instance.
Use this `Program.cs` to drive the NAND inputs high and low, connect its
output to a filter and check the DC voltage after the filter.

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Simulations;
using SpiceSharp.Components;
using SpiceSharpParser;
using System.Collections.Generic;

var options = new SpiceCompileOptions
{
    Dialect = SpiceDialect.LTspice,
    ExpandSubcircuits = true,
};

var library = SpiceSubcircuitLibrary.LoadFile("digital.lib", options);
var circuit = new Circuit(
    new VoltageSource("VDD", "vdd", "0", 5.0),
    new VoltageSource("VA", "a", "0", 5.0),
    new VoltageSource("VB", "b", "0", 0.0));

library.AddInstance(
    circuit,
    subcircuitName: "NAND2",
    instanceName: "XU1",
    nodes: new[] { "a", "b", "y", "vdd", "0" });

library.AddInstance(
    circuit,
    "RC_FILTER",
    "XFILTER",
    new[] { "y", "filtered", "0" },
    new Dictionary<string, string>
    {
        ["R"] = "2k",
        ["C"] = "100p",
    });

var op = new OP("op");
var output = new RealVoltageExport(op, "filtered");
foreach (int _ in op.Run(circuit))
    Console.WriteLine($"Filtered output = {output.Value:G6} V");
```

Expect `Filtered output = 5 V`. One NAND input is low, so the gate drives
its output high. At DC the capacitor draws no current and there is no
drop across the filter resistor. Set `VB` to 5 V to bring the output low.

If the library text is already in memory, replace the `LoadFile` call with
`SpiceSubcircuitLibrary.LoadText(libraryText, sourceName: "digital.lib")`.
The loader exposes pin and default-parameter metadata through
`library.Subcircuits`. Nested `.INCLUDE` files, root model definitions, nested
subcircuits, parameter overrides, case-sensitivity settings, and configured
custom reader mappings are retained. Set `ExpandSubcircuits = false` to produce
a native SpiceSharp `Subcircuit` when the instance does not require parameter
expansion. Instance names must start with `X`.

For a library containing [optional components](#custom-components),
add `using SpiceSharpParser.CustomComponents;` and set
`ConfigureReader = settings => settings.UseCustomComponents()` in the
`SpiceCompileOptions` initializer before loading the library.

#### Library Metadata and Failure Handling

| Property | Purpose |
| --- | --- |
| `Subcircuits` | Ordered pins and default parameters for every top-level definition |
| `Dependencies` | Recursively resolved `.INCLUDE` and `.LIB` files |
| `Diagnostics` | Non-fatal parser, compatibility, and reader diagnostics |

Loading or translating an invalid library throws
`SpiceSubcircuitLibraryException` with structured diagnostics. API mistakes
such as an unknown definition, wrong node count, an instance name without the
`X` prefix, or a generated-name collision are rejected before the target
circuit is mutated.

#### What Is Copied into the Target Circuit?

- The selected subcircuit implementation and any nested definitions it uses.
- Required shared `.MODEL`, parameter, function, and global context.
- Custom component entities when the reader configuration enables them.
- No top-level analysis, output, or unrelated circuit components from the
  library file.

See [Loading Subcircuits into Programmatic SpiceSharp Circuits](src/docs/articles/subcircuit-library.md).

## Supported Features

The [statement and device index](src/docs/articles/README.md) links to the
syntax, examples and limitations of each supported family.

| Goal | Start with |
| --- | --- |
| Find bias or sweep a DC source | [`.OP`](src/docs/articles/op.md), [`.DC`](src/docs/articles/dc.md) |
| Measure frequency response or noise | [`.AC`](src/docs/articles/ac.md), [`.NOISE`](src/docs/articles/noise.md) |
| Follow a waveform in time | [`.TRAN`](src/docs/articles/tran.md), [`.IC`](src/docs/articles/ic.md), [`.OPTIONS`](src/docs/articles/options.md) |
| Compare operating conditions or component tolerances | [`.PARAM`](src/docs/articles/param.md), [`.STEP`](src/docs/articles/step.md), [`.MC`](src/docs/articles/mc.md) |
| Define devices and wire a hierarchical design | [`.MODEL`](src/docs/articles/model.md), [`.SUBCKT`](src/docs/articles/subckt.md), [`.GLOBAL`](src/docs/articles/global.md), [`.CONNECT`](src/docs/articles/connect.md) |
| Model a time delay or transfer function | [`BVDelay`](src/docs/articles/voltage-delay.md), [`LAPLACE`](src/docs/articles/laplace.md) |
| Choose how to collect results | [`SpiceSharpModel` output collections](#spicesharpmodel) |

### Dialect Compatibility

Set `SpiceCompileOptions.Dialect` to `SpiceDialect.Spice3` (the default),
`SpiceDialect.PSpice` or `SpiceDialect.LTspice`. This applies the same
operator rules to parsing and translation. Choose the dialect that
matches the original netlist. Schematic and symbol files (`.asc`, `.asy`)
need to be exported to a text netlist before use.

If you need to inspect the two stages separately, this program reads the
[charge example](#quick-example) using a single compatibility preset.

```csharp
using System;
using System.IO;
using SpiceSharpParser;

if (args.Length != 1)
{
    Console.Error.WriteLine("Supply a netlist path.");
    return 1;
}

var compatibility = CompatibilityOptions.LTspice;
var parser = new SpiceNetlistParser();
parser.Settings.Compatibility = compatibility;
var parsed = parser.ParseNetlist(File.ReadAllText(args[0]));
if (parsed.ValidationResult.HasError)
{
    foreach (var error in parsed.ValidationResult)
        Console.Error.WriteLine(error);
    return 1;
}

var reader = new SpiceSharpReader();
reader.Settings.Compatibility = compatibility;
var result = reader.ReadResult(parsed.FinalModel);
foreach (var diagnostic in result.Diagnostics)
    Console.Error.WriteLine(diagnostic);
if (!result.Success)
    return 1;

Console.WriteLine($"Simulations = {result.Model.Simulations.Count}");
return 0;
```

Run `dotnet run -- charge.cir` and expect two simulations. The other
presets are `CompatibilityOptions.None` and `CompatibilityOptions.PSpice`.

| Mode | Boolean NOT | Boolean XOR | Exponentiation |
|------|-------------|-------------|----------------|
| Default / SPICE3f5 | `!` | — | `**` or `^` |
| PSpice compatibility | `!` or `~` | `^` | `**` |
| LTspice compatibility | `!` or `~` | `xor(a,b)` | `**` or `^` |

For PSpice expressions, `~` is unary NOT and binary boolean operators bind in
the order `&`, then `^`, then `|`. In default and LTspice modes, caret remains
an exponent operator. LTspice function-style `xor(a,b)` requires exactly two
arguments.

LTspice mode includes the following features. See the [compatibility matrix](roadmap/ltspice-compatibility-matrix.md) for limitations and test coverage.

- `.backanno` and selected output/viewer options as warning no-ops
- one-argument `.TRAN` with a derived step policy
- scalar expression aliases, `table(...)` / `tbl(...)`, smooth limiters `uplim(...)` / `dnlim(...)`, and deterministic behavioral `rand(x)`, `random(x)`, and `white(x)` waveforms
- source waveforms including `EXP(...)`, finite-cycle `PULSE(... Ncycles)`, finite-cycle `SINE(... Ncycles)`, local two-column `PWL file=<path>` data, PWL `TIME_SCALE_FACTOR` / `VALUE_SCALE_FACTOR`, and simple LTspice `PWL REPEAT FOR` / `REPEAT FOREVER` blocks
- independent-source topology options including `Rser`, `Cpar`, `load`, and `R=<value>`
- parameter aliases such as `tc=<tc1>[,<tc2>]` on resistor and capacitor models, `von` / `voff` on voltage switches and `ion` / `ioff` on current switches
- switch model series options `Vser` and `Lser`
- resistor instance parasitics `Rser`, `Rpar`, and `Cpar`
- capacitor instance parasitics `Rser`, `Lser`, `Rpar`, and `Cpar`
- inductor instance parasitics `Rser`, `Lser`, `Rpar`, `RLshunt`, and `Cpar`

Behavioral `rand(x)`, `random(x)` and `white(x)` use a deterministic hash.
The LTspice comparison tests check ranges, holding intervals and
interpolation. Individual pseudorandom samples can differ across simulators.
The zero-argument `random()` extension is a separate function.

Some options add helper components to the circuit. Review the
[diagnostics](src/docs/diagnostics.md) for ignored metadata, unsupported
constructs and changes to numerical behavior.

### Custom Components

Install the [companion package](src/SpiceSharpParser.CustomComponents/README.md)
to enable native A-devices, ideal diodes and nonlinear passive devices.
For these netlists, add `using SpiceSharpParser.CustomComponents;` to the
[quick example](#quick-example) and replace the `CompileFile` call with
this block.

```csharp
var options = new SpiceCompileOptions
{
    Dialect = SpiceDialect.LTspice,
    ConfigureReader = settings => settings.UseCustomComponents(),
};
var result = SpiceCompiler.CompileFile(args[0], options);
```

For the separate parser and reader APIs, call
`reader.Settings.UseCustomComponents()` before `ReadResult`.
To run a complete example, use the [clock divider](circuits/a-devices/clock-divider.cir)
as the input file.

#### Native LTspice A-device Parsing

The A-device mapping accepts the native eight-terminal form.

```text
A<name> n1 n2 n3 n4 n5 n6 n7 n8 <model> [parameter=value ...] [flag ...]
```

The reader maps native devices to the following portable subcircuits.

| Native model | Library | Portable subcircuit |
| --- | --- | --- |
| `SRFLOP` | `DigitalSubcircuitLibrary` | `DIG_SR_LATCH` |
| `DFLOP` | `DigitalSubcircuitLibrary` | `DIG_DFF` |
| `PHASEDET` | `DigitalSubcircuitLibrary` | `DIG_PHASE_DETECTOR` |
| `COUNTER` | `DigitalSubcircuitLibrary` | `DIG_COUNTER` |
| `SAMPLEHOLD` | `AnalogSubcircuitLibrary` | `ANALOG_SAMPLE_HOLD` |
| `OTA` | `AnalogSubcircuitLibrary` | `ANALOG_OTA` |
| `VARISTOR` | `AnalogSubcircuitLibrary` | `ANALOG_VARISTOR` |
| `MODULATE` / `MODULATOR` | `AnalogSubcircuitLibrary` | `ANALOG_MODULATOR` |

Complete, runnable examples for every supported model are in
[Easy LTspice A-device Examples](src/docs/articles/a-devices.md), including the
checked [runnable circuit pack](circuits/a-devices/README.md).

Terminal 8 is the common node. A terminal position is unused only when it
repeats that common node. When common is not ground, a literal `0` is an active
global-ground connection. Unused outputs are
electrically detached, while an unused `MODULATOR` amplitude terminal selects
the native default amplitude of 1.

Model and parameter names are case-insensitive. Invalid terminal counts,
duplicate parameters, unsupported parameters, and unsupported A-device models
produce source-located reader diagnostics. `MODULATOR` requires both `Mark` and
`Space`. `COUNTER` requires `Cycles`. The reader rejects `SAMPLEHOLD Td`
and sweep-dependent A-device parameters.

`LTspiceADeviceCompatibilityGoldenTests` writes each test's native netlist once,
executes that same netlist in LTspice and SpiceSharpParser, and compares the
resulting `.MEAS` values. The suite includes native-default-only and
long-duration state-retention cases. Set `LTSPICE_EXE` to enable it.

```powershell
$env:LTSPICE_EXE = 'C:\Program Files\ADI\LTspice\LTspice.exe'
dotnet test src/SpiceSharpParser.Tests/SpiceSharpParser.Tests.csproj `
  --filter 'FullyQualifiedName~LTspiceADeviceCompatibilityGoldenTests'
```

#### Ideal diodes and nonlinear passives

Ideal diode models support LTspice-style `Ron`, `Roff`, `Vfwd`, `Vrev`, `Rrev`,
`Ilimit`, `RevIlimit`, `Epsilon`, `RevEpsilon`, `M`, and `N` behavior, while ordinary
diode models still fall back to SpiceSharp's built-in semiconductor diode.

For nonlinear passives, `Q=` describes stored charge as a function of capacitor
terminal voltage, and `Flux=` describes stored flux linkage as a function of inductor
branch current. The local slopes `dQ/dV` and `dFlux/dI` are used for AC small-signal
behavior and transient companion models. `IC=`, `M=`, and `N=` are supported for these
custom passive forms. `N` is a parser extension for explicit series cells.
For a capacitor with `N` cells, each cell sees the terminal voltage divided by `N`.

See [LTspice-Style Ideal Diode](src/docs/articles/ideal-diode.md) for syntax, scaling rules, current-law details, and the optional LTspice-backed golden tests for DC, AC, and transient parity.

See [LTspice-Style Nonlinear Passives](src/docs/articles/nonlinear-passives.md) for
`Q=` / `Flux=` syntax, transient behavior, scaling rules, and optional LTspice-backed
golden tests for AC and transient parity.

#### Digital, Analog, and Functional 555 Subcircuit Libraries

The custom-components package ships separate parameterized libraries backed by
`SpiceSubcircuitLibrary`.

- `DigitalSubcircuitLibrary.LoadBuiltIn()` loads digital, state-machine, and
  functional 555 models from `standard-digital.lib`.
- `AnalogSubcircuitLibrary.LoadBuiltIn()` loads sample/hold, OTA, varistor,
  modulator, [vacuum triodes](src/docs/articles/analog-subcircuits.md#vacuum-triodes) and [power pentodes/beam tetrodes](src/docs/articles/analog-subcircuits.md#vacuum-pentodes-and-beam-tetrodes)
  from `standard-analog.lib`.
- The NuGet package includes both netlists under their respective
  `SpiceSharpParser.CustomComponents/Digital` and `Analog` content folders.

The embedded facades are the simplest path for programmatic SpiceSharp circuits.
The text files are useful for direct `.INCLUDE` use or inspection.

##### Included Models

| Library | What it contains | Pin order and C# method names |
| --- | --- | --- |
| `standard-digital.lib` | 27 definitions covering gates, conditioning, routing, arithmetic, storage, counters, phase detection and a functional 555 | [Digital reference](src/docs/articles/digital-subcircuits.md#included-components) |
| `standard-analog.lib` | Sample/hold, OTA, varistor, modulator, 7 triodes (`ECC83`, `12BH7A`, `ECC82`, `ECC81`, `6SN7GT`, `ECC88`, `300B`), 5 power pentodes/beam tetrodes (`EL84`, `EL34`, `6L6GC`, `6V6GT`, `KT88`), and shared Koren cores | [Analog reference](src/docs/articles/analog-subcircuits.md#included-components) |

##### Logic at a Glance

Outputs have finite drive resistance and capacitance. A high level depends
on supply voltage and load. A disabled tri-state output has a leakage path,
and a released open-drain output needs an external pull-up. See the
[truth tables](src/docs/articles/digital-logic.md#component-logic-reference)
for gate polarity, edge selection and asynchronous input priority.

##### Pure SpiceSharp Gate Example

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharpParser.CustomComponents.Digital;

var circuit = new Circuit(
    new VoltageSource("VDD", "vdd", "0", 5.0),
    new VoltageSource("VA", "a", "0", 5.0),
    new VoltageSource("VB", "b", "0", 5.0),
    new Resistor("RLOAD", "y", "0", 10_000.0));

var digital = DigitalSubcircuitLibrary.LoadBuiltIn();
digital.AddBinaryGate(
    circuit,
    DigitalGateKind.Nand2,
    instanceName: "XU1",
    firstInputNode: "a",
    secondInputNode: "b",
    outputNode: "y",
    positiveSupplyNode: "vdd",
    negativeSupplyNode: "0");

// circuit is still a normal SpiceSharp Circuit.
var op = new SpiceSharp.Simulations.OP("op");
var output = new SpiceSharp.Simulations.RealVoltageExport(op, "y");
foreach (int _ in op.Run(circuit))
{
    Console.WriteLine(output.Value);
}
```

Both inputs are high, so the NAND output is approximately 0 V.
`AddBuffer` and `AddInverter` are unary shortcuts. `AddGate` accepts an ordered
input collection when the kind is selected dynamically. `AddBinaryGate`
handles the remaining six `DigitalGateKind` values.

##### Input Conditioning and Tri-State Routing

This fragment assumes a `Circuit` named `circuit` with a supply at `vdd`
and sources driving `sensor`, `alternate`, `select` and `enable`.
Use the same imports as the preceding gate example.

```csharp
var digital = DigitalSubcircuitLibrary.LoadBuiltIn();

digital.AddSchmittBuffer(
    circuit,
    "XINPUT",
    inputNode: "sensor",
    outputNode: "conditioned",
    positiveSupplyNode: "vdd",
    negativeSupplyNode: "0",
    new DigitalSchmittParameters
    {
        RisingThresholdRatio = 0.65,
        FallingThresholdRatio = 0.35,
    });

digital.AddMultiplexer2(
    circuit,
    "XROUTE",
    data0Node: "conditioned",
    data1Node: "alternate",
    selectNode: "select",
    outputNode: "routed",
    positiveSupplyNode: "vdd",
    negativeSupplyNode: "0");

digital.AddTriStateBuffer(
    circuit,
    "XBUS",
    inputNode: "routed",
    outputEnableNode: "enable",
    outputNode: "bus",
    positiveSupplyNode: "vdd",
    negativeSupplyNode: "0",
    new DigitalTriStateParameters
    {
        OnResistance = 50.0,
        OffResistance = 1e12,
    });
```

OE is active high. When disabled, a tri-state output is an electrical high-Z
node with `ROFF` to VSS and `COUT`. If two enabled drivers disagree,
their finite resistances determine the bus voltage and contention current.

The checked text-netlist equivalent is
[`circuits/digital-milestone-a/milestone-a-routing.cir`](circuits/digital-milestone-a/milestone-a-routing.cir).

##### Comparator, Latch, and Open-Drain Examples

The following fragments use the same `digital` library and `circuit`.
Connect the named inputs to your own sources before simulation.

```csharp
digital.AddComparator(
    circuit,
    "XCMP",
    positiveInputNode: "sense",
    negativeInputNode: "reference",
    outputNode: "comparison",
    positiveSupplyNode: "vdd",
    negativeSupplyNode: "0");

digital.AddSetResetLatch(
    circuit,
    "XLATCH",
    setNode: "set",
    resetNode: "reset",
    outputNode: "q",
    invertedOutputNode: "qb",
    positiveSupplyNode: "vdd",
    negativeSupplyNode: "0");

digital.AddOpenDrain(
    circuit,
    "XDRAIN",
    inputNode: "enable",
    outputNode: "openDrain",
    positiveSupplyNode: "vdd",
    negativeSupplyNode: "0");

// An external pull-up defines the released open-drain level.
circuit.Add(new Resistor("RPULL", "vdd", "openDrain", 10_000.0));
```

##### Functional 555 Astable in Pure SpiceSharp

This C# example builds the oscillator. The [text version](#the-same-555-from-a-text-netlist)
adds initial conditions, transient settings and timing measurements.

```csharp
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharpParser.CustomComponents.Digital;

var timerCircuit = new Circuit(
    new VoltageSource("VCC", "vcc", "0", 5.0),
    new Resistor("RA", "vcc", "discharge", 10_000.0),
    new Resistor("RB", "discharge", "timing", 10_000.0),
    new Capacitor("CT", "timing", "0", 10e-9),
    new Capacitor("CCTRL", "control", "0", 10e-9),
    new Resistor("RLOAD", "out", "0", 10_000.0));

var digital = DigitalSubcircuitLibrary.LoadBuiltIn();
digital.AddTimer555(
    timerCircuit,
    instanceName: "XU1",
    groundNode: "0",
    triggerNode: "timing",
    outputNode: "out",
    resetNode: "vcc",
    controlNode: "control",
    thresholdNode: "timing",
    dischargeNode: "discharge",
    positiveSupplyNode: "vcc");
```

TRIG and THRESH share the timing-capacitor node in the astable topology. RESET
is tied to VCC. The discharge output connects to the RA/RB junction.

##### The Same 555 from a Text Netlist

Save the following as `timer.cir`. Place
[`standard-digital.lib`](src/SpiceSharpParser.CustomComponents/Digital/Netlists/standard-digital.lib)
in the same directory. With the [quick example program](#quick-example),
run `dotnet run -- timer.cir`. This text library uses the core parser.

```spice
Functional 555 astable
.include "standard-digital.lib"

VCC vcc 0 5
RA vcc discharge 10k
RB discharge timing 10k
CT timing 0 10n IC=0
CCTRL control 0 10n IC=3.333333333
RLOAD out 0 10k

* Standard order: GND TRIG OUT RESET CTRL THRESH DISCH VCC
XU1 0 timing out vcc control timing discharge vcc TIMER555

.OPTIONS method=gear
.TRAN 1u 1m 0 10n UIC
.MEAS TRAN period TRIG V(out) VAL=2.5 RISE=2 TARG V(out) VAL=2.5 RISE=3
.MEAS TRAN high_time TRIG V(out) VAL=2.5 RISE=2 TARG V(out) VAL=2.5 FALL=2
.MEAS TRAN low_time TRIG V(out) VAL=2.5 FALL=2 TARG V(out) VAL=2.5 RISE=3
.SAVE V(out) V(timing) V(discharge)
.END
```

Compare the three measurements in seconds with the
[timing estimates](#555-behavior-and-verified-timing). The
[astable timing test](src/SpiceSharpParser.Tests/CustomComponents/DigitalSubcircuitLibraryTests.cs)
also checks the programmatically assembled circuit.

##### Mixing Parsed Netlists and Programmatic Digital Blocks

The built-in digital library can extend a compiled circuit. This example
connects a buffer between two nodes that already exist in the netlist.
The input is high and the output has a 10 kΩ load to ground.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents.Digital;

var result = SpiceCompiler.CompileText("""
    Loaded logic buffer
    VDD vdd 0 5
    V1 logicIn 0 5
    R1 logicOut 0 10k
    .OP
    .SAVE V(logicOut)
    .END
    """);
if (!result.Success)
    throw new InvalidOperationException(string.Join(Environment.NewLine, result.Diagnostics));

var model = result.Model;
var digital = DigitalSubcircuitLibrary.LoadBuiltIn();
digital.AddBuffer(model.Circuit, "XBUF", "logicIn", "logicOut", "vdd", "0");

var op = model.Simulations.Single();
var output = model.Exports.Single();
op.EventExportData += (_, _) => Console.WriteLine($"{output.Extract():F3} V");
op.Execute(model.Circuit);
```

Expect about **4.975 V**. The buffer's 50 Ω output resistance and the
10 kΩ load form a voltage divider. Use `UseCustomComponents()` when the
parsed text itself contains optional device syntax.

##### Per-Instance Electrical Parameters

Pass `DigitalGateParameters` as the last argument to override a gate's
electrical defaults. This fragment assumes a `digital` library and a
`circuit` with the named supply and input.

```csharp
digital.AddBuffer(
    circuit,
    "XBUF",
    "input",
    "output",
    "vdd",
    "0",
    new DigitalGateParameters
    {
        LogicThresholdRatio = 0.7,
        PropagationDelay = 6e-9,
        InputResistance = 1e9,
        OutputResistance = 25.0,
        OutputCapacitance = 4e-12,
    });
```

Consult the parameter tables for [gates](src/docs/articles/digital-subcircuits.md#gate-parameters),
[Schmitt inputs](src/docs/articles/digital-subcircuits.md#schmitt-parameters-and-startup),
[tri-state outputs](src/docs/articles/digital-subcircuits.md#tri-state-parameters-and-bus-semantics)
and [sequential models](src/docs/articles/digital-subcircuits.md#sequential-parameters).
The [model defaults](src/docs/articles/digital-subcircuits.md#model-parameter-defaults)
list the raw SPICE parameter names.

To override the timer delay and resistances, add
`using System.Collections.Generic;` and **replace** the `AddTimer555` call
in the [oscillator](#functional-555-astable-in-pure-spicesharp) with this call.
Reusing `XU1` for a second instance would cause a name collision.

```csharp
digital.AddTimer555(
    timerCircuit,
    "XU1",
    "0", "timing", "out", "vcc",
    "control", "timing", "discharge", "vcc",
    new Dictionary<string, string>
    {
        ["TPD"] = "250n",
        ["ROUT"] = "35",
        ["RDIS"] = "15",
    });
```

##### 555 Behavior and Verified Timing

The functional timer contains a three-resistor divider, two comparators, a
reset-dominant SR latch, a finite-impedance output, and an open-drain discharge
stage. With the control pin at its default steady-state voltage, the
control logic follows these rules.

1. Active-low RESET forces OUT low and enables DISCH.
2. Otherwise, TRIG below one-third VCC sets the latch.
3. Otherwise, THRESH above two-thirds VCC resets the latch.
4. Otherwise, the latch retains its previous state.

Use these first-order estimates for the usual astable connection.

```text
t_high = 0.693 * (RA + RB) * C
t_low  = 0.693 * RB * C
period = 0.693 * (RA + 2*RB) * C
```

The 5 V example uses RA = RB = 10 kΩ and C = 10 nF. The table compares
the measured intervals with the estimates above.

| Measurement | Ideal | SpiceSharp result | Error |
| --- | ---: | ---: | ---: |
| High time | 138.600 µs | 139.106 µs | +0.37% |
| Low time | 69.300 µs | 69.781 µs | +0.69% |
| Period | 207.900 µs | 208.886 µs | +0.47% |
| Frequency | 4.810 kHz | 4.787 kHz | -0.47% |

Switching simulations need a maximum timestep below the modeled propagation
delay and output edge time. The example uses Gear integration and a 10 ns
`tmax`. When using `UIC`, initialize the control bypass near two-thirds VCC if
the startup ramp is not itself under test.

##### Model Scope

These are functional mixed-signal models for logic, timing, topology, and
control experiments. They do not model unknown logic states, metastability,
protection structures, detailed supply current, output-current limits,
temperature drift, noise, or family/vendor-specific input and output curves.
`TIMER555` is not a transistor-level model of a particular NE555 or TLC555.
Use a vendor macro-model when those effects are acceptance criteria.

For measured examples, see the [routing circuit](circuits/digital-milestone-a/documentation.md)
and [clocked-state circuit](circuits/digital-milestone-b/documentation.md).

### Behavioral Modeling

- Use [`B` sources](src/docs/articles/behavioral-source.md) for voltage
  or current expressions, including functions and smooth limiters.
- [`E`](src/docs/articles/vcvs.md) and [`G`](src/docs/articles/vccs.md)
  sources support `VALUE`, `POLY` and tabulated responses. For example,
  `E1 OUT 0 TABLE {V(IN)} = (0,0) (1,3.3) (2,5)` defines three points.
- Use [`LAPLACE`](src/docs/articles/laplace.md) for rational transfer
  functions in `s`. The guide covers `E`, `G`, `F` and `H` sources,
  function calls inside expressions, gain and delay options.

## Documentation

Use the [article index](src/docs/articles/README.md) to look up statements and devices.
For complete designs, see the [circuit cookbook](circuits/README.md).
The [circuit test suite](src/SpiceSharpParser.AIExamples/README.md)
pairs netlists with numerical assertions. The [solver guide](src/docs/articles/spicesharp-architecture.md)
explains how the simulator builds and solves its equations.

## Building from Source

```bash
git clone https://github.com/SpiceSharp/SpiceSharpParser.git
cd SpiceSharpParser

dotnet restore src/SpiceSharp-Parser.sln
dotnet build src/SpiceSharp-Parser.sln

dotnet test src/SpiceSharpParser.Tests/SpiceSharpParser.Tests.csproj --filter "FullyQualifiedName!~GoldenTests"
dotnet test src/SpiceSharpParser.IntegrationTests/SpiceSharpParser.IntegrationTests.csproj
dotnet test src/SpiceSharpParser.AIExamples/SpiceSharpParser.AIExamples.csproj -c Release
```

The first filter excludes the external comparison suites. For an LTspice
comparison, see the [A-device test command](#native-ltspice-a-device-parsing).

To run just the digital and 555 tests, use this filter.

```bash
dotnet test src/SpiceSharpParser.Tests/SpiceSharpParser.Tests.csproj \
  --filter "FullyQualifiedName~DigitalSubcircuitLibraryTests"
```

A Release build also produces the optional package.

```bash
dotnet build src/SpiceSharpParser.CustomComponents/SpiceSharpParser.CustomComponents.csproj \
  --configuration Release
```

That project targets both .NET Standard 2.0 and .NET 8.0. Its generated NuGet
archive includes its README, compiled assemblies, embedded digital and analog
libraries, and content-file copies of `standard-digital.lib` and
`standard-analog.lib`.

## License

SpiceSharpParser is licensed under the [MIT License](LICENSE).
