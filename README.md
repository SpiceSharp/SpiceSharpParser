# SpiceSharpParser

[![NuGet](https://img.shields.io/nuget/v/SpiceSharp-Parser.svg)](https://www.nuget.org/packages/SpiceSharp-Parser)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=SpiceSharp_SpiceSharpParser&metric=coverage)](https://sonarcloud.io/summary/new_code?id=SpiceSharp_SpiceSharpParser)

SpiceSharpParser translates SPICE netlists into
[SpiceSharp](https://github.com/SpiceSharp/SpiceSharp) circuits and simulations.
The core library targets .NET Standard 2.0 and .NET 8 and supports selected
PSpice and LTspice syntax.

[Learning paths](src/docs/learning-paths.md) · [Documentation index](src/docs/index.md) · [Project guide](PROJECT_GUIDE.md) ·
[Circuit cookbook](circuits/README.md) · [Diagnostic codes](src/docs/diagnostics.md)

## Quick Start

Create a .NET 8 console project and install the core package.

```shell
dotnet new console -n DividerDemo
cd DividerDemo
dotnet add package SpiceSharp-Parser
```

Replace `Program.cs` with this program and run `dotnet run`.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var result = SpiceCompiler.CompileText("""
    Voltage divider
    V1 IN 0 6
    R1 IN OUT 1k
    R2 OUT 0 2k
    .OP
    .SAVE V(OUT)
    .END
    """);

foreach (var diagnostic in result.Diagnostics)
    Console.Error.WriteLine($"{diagnostic.Code} {diagnostic.Message}");

if (!result.Success)
    return;

var model = result.Model;
var simulation = model.Simulations.Single();
var output = model.Exports.Single(e => e.Name == "V(OUT)");
simulation.EventExportData += (_, _) =>
    Console.WriteLine($"V(OUT) = {output.Extract():G6} V");
simulation.Execute(model.Circuit);
```

Expect **`V(OUT) = 4 V`**. The 6 V source drives 2 mA through 3 kΩ in
series. The 2 kΩ resistor drops 4 V. Try changing `R2` to `1k` to get 3 V.

The first line is the title, `0` is ground and `.OP` requests one operating
point. `.SAVE` selects the signal to read in the output event. For more,
follow the [netlist walkthrough](src/docs/articles/netlist-basics.md) or
[run an AC sweep](src/docs/articles/intro.md).

## Choose an API

| I want to… | Start here |
| --- | --- |
| Load a file, resolve includes and report errors | [`SpiceCompiler.CompileFile`](PROJECT_GUIDE.md#structured-compilation) |
| Generate and edit a netlist in C# | [`CircuitBuilder`](src/docs/articles/circuit-builder.md) |
| Generate C# source from a netlist | [`SpiceSharpCSharpWriter`](src/docs/articles/csharp-writer.md) |
| Explain an unexpected voltage | [Inspect a circuit and check its DC bias](src/docs/articles/circuit-inspection.md) |
| Inspect parsing and translation separately | [`SpiceNetlistParser` and `SpiceSharpReader`](PROJECT_GUIDE.md#workflow) |
| Use a `.SUBCKT` in an existing SpiceSharp circuit | [`SpiceSubcircuitLibrary`](src/docs/articles/subcircuit-library.md) |
| Compare parameter values and measure results | [`.STEP`](src/docs/articles/step.md) and [`.MEAS`](src/docs/articles/meas.md) |
| Find component values that meet a target | [Sensitivity and grid search](src/docs/articles/design-exploration.md) |
| Read samples, tables, plots or harmonics | [Collecting results](src/docs/articles/intro.md#collecting-results) |

## Installation

In an existing project, run `dotnet add package SpiceSharp-Parser`.
For [ideal diodes](src/docs/articles/ideal-diode.md),
[nonlinear passives](src/docs/articles/nonlinear-passives.md),
[digital logic and timers](src/docs/articles/digital-subcircuits.md),
[vacuum tubes (triodes, pentodes and beam tetrodes)](src/docs/articles/analog-subcircuits.md#vacuum-triodes),
[other analog models](src/docs/articles/analog-subcircuits.md) or supported
LTspice A-devices, add the companion package.

```shell
dotnet add package SpiceSharpParser.CustomComponents
```

Follow the [package setup](src/SpiceSharpParser.CustomComponents/README.md)
to enable the corresponding reader mappings or load a built-in library.

## Optional LTspice A-devices

The [A-device guide](src/docs/articles/a-devices.md) covers eight-terminal
devices such as `DFLOP`, `COUNTER`, `SAMPLEHOLD` and `OTA`. Use the
[runnable examples](circuits/a-devices/README.md) to check pin order,
timing and expected measurements.

## Documentation

- Look up syntax and examples by [statement or device](src/docs/articles/README.md).
- Explore [audio circuits](src/docs/articles/audio/README.md), [vacuum tubes](src/docs/articles/tubes/README.md)
  or [interactive solver labs](src/docs/articles/solver/labs/README.md).
- Check [dialect settings](PROJECT_GUIDE.md#dialect-compatibility) and the
  [LTspice compatibility matrix](roadmap/ltspice-compatibility-matrix.md)
  before importing vendor models.
- Browse [measured circuit designs](circuits/README.md) or run the
  [circuit examples with numerical assertions](src/SpiceSharpParser.AIExamples/README.md).

## Build from Source

From a checkout with the .NET 8 SDK installed, run the following commands.

```shell
dotnet restore src/SpiceSharp-Parser.sln
dotnet build src/SpiceSharp-Parser.sln
```

The [build and test guide](PROJECT_GUIDE.md#building-from-source) lists the
test projects and optional package build.

## License

SpiceSharpParser is licensed under the [MIT License](LICENSE).
