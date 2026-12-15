# Getting Started with SpiceSharpParser

A low-pass filter lets slowly changing signals through and reduces
faster ones. In this example you will apply a 1 V signal at many
frequencies and see how much reaches `OUT`. Expect almost 1 V at 1 Hz
and about 0.16 V at 1 kHz.

The circuit has a resistor (`R1`) and a capacitor (`C1`), hence the name
**RC filter**. The capacitor connects the output to ground.

![A 1 V AC source drives R1 of 1 kΩ. C1 connects OUT to ground, so the output is the voltage across the capacitor.](../figures/ac-schematic.svg)

If this is your first SPICE circuit, the [netlist walkthrough](netlist-basics.md)
explains how the names in the diagram map to lines of text.

## Installation

In a terminal, create a console project and install the parser from NuGet.

```bash
dotnet new console -n FilterDemo
cd FilterDemo
dotnet add package SpiceSharp-Parser
```

For an existing project, run only the last command in the project directory.
In Visual Studio's Package Manager Console, use `Install-Package SpiceSharp-Parser`.

## Quick Example

Replace `Program.cs` with the following code and run `dotnet run`.
The netlist uses a C# 11 raw string literal, available in a .NET 8
console project.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var netlist = """
    Low-pass RC filter
    V1 IN 0 AC 1
    R1 IN OUT 1k
    C1 OUT 0 1u
    .AC DEC 10 1 1MEG
    .SAVE VM(OUT)
    .END
    """;

var result = SpiceCompiler.CompileText(netlist);
foreach (var diagnostic in result.Diagnostics)
    Console.Error.WriteLine($"{diagnostic.Code} {diagnostic.Message}");

if (!result.Success)
    return;

var model = result.Model;
var simulation = model.Simulations.OfType<ACWithEvents>().Single();
var magnitude = model.Exports.Single(e => e.Name == "VM(OUT)");

simulation.EventExportData += (_, _) =>
    Console.WriteLine($"{simulation.Frequency:G6} Hz  {magnitude.Extract():G6} V");
simulation.Execute(model.Circuit);
```

### Check the output

Each line shows a frequency in hertz and the size of the output signal
in volts. Look for these four points.

| Frequency | Approximate output | What it tells you |
| --- | ---: | --- |
| 1 Hz | 0.99998 V | Almost the entire input reaches `OUT`. |
| 100 Hz | 0.84673 V | The output is starting to drop. |
| 1 kHz | 0.15718 V | About 16% of the input remains. |
| 1 MHz | 0.00015915 V | Very little reaches the output. |

Why does it drop? As frequency rises, the capacitor offers an easier
path to ground. More of the input voltage falls across the resistor.

The **cutoff frequency** is where the output falls to about 70.7% of
its low-frequency value. For this circuit $f_c = 1/(2\pi RC)$, or
about 159 Hz. The sweep samples frequencies on either side of the
cutoff, so you may not see a row at exactly 159 Hz.

### Read the netlist inside the program

| Line | What it does |
| --- | --- |
| `Low-pass RC filter` | Names the circuit. Keep this line because the parser treats the first line as a title by default. |
| `V1 IN 0 AC 1` | Drives `IN` with a 1 V alternating signal relative to ground (`0`). |
| `R1 IN OUT 1k` | Connects a 1,000 Ω resistor between the input and output. |
| `C1 OUT 0 1u` | Connects a 1 µF capacitor from the output to ground. |
| `.AC DEC 10 1 1MEG` | Tests ten points per decade, from 1 Hz to 1 MHz. A decade is a tenfold increase, such as 10 to 100 Hz. |
| `.SAVE VM(OUT)` | Requests the magnitude of the output voltage at each frequency. |
| `.END` | Marks the end of the circuit. |

In an [AC sweep](ac.md), `VM(OUT)` measures magnitude, `V(OUT)` gives
the real part and `VP(OUT)` gives phase in radians. To test a different
component value, change only `1u` to `2u` and run again. Doubling the
capacitance halves the cutoff to about 80 Hz. Check the row near
79.4 Hz for an output of about 0.708 V. Restore `1u` for the examples below.

## Workflow Overview

1. **Compile.** `SpiceCompiler.CompileText(netlist)` turns the text into
   a circuit and a list of analyses. Use `CompileFile(path)` for a file.
   Its directory is the default starting point for relative includes.
2. **Check.** Read the [diagnostics](../diagnostics.md). If
   `Success` is false, fix the reported error before using `Model`.
3. **Choose the analysis and signal.** This netlist has one `.AC` line
   and requests one signal. That is why the program can use `Single()`
   to find the analysis and `VM(OUT)`.
4. **Read each point.** `Execute` starts the simulation. Register the
   `EventExportData` handler first so it can call `Extract()` as each
   frequency is calculated. Keep `using SpiceSharpParser.Common;` so
   the program can find the `Execute` extension method.

If you need to inspect parsing and translation separately, follow the
[two-stage example](../../../PROJECT_GUIDE.md#dialect-compatibility).
It checks the parse before passing `FinalModel` to `ReadResult`. The
older `Read` method can return a partial model after a translation error.

### The SpiceSharpModel

| Property | Contents |
| --- | --- |
| `Title` | First line of the netlist with the default settings |
| `Circuit` | SpiceSharp circuit with translated components and models |
| `Simulations` | Analyses to execute, including individual sweep runs |
| `Exports` | Signal readers requested by [.SAVE](save.md) |
| `Prints`, `XyPlots` | Tables from [.PRINT](print.md) and curves from [.PLOT](plot.md) |
| `Measurements` | Results by name from [.MEAS](meas.md) and `.MEASURE` |
| `FourierAnalyses` | Harmonics and distortion from [.FOUR](four.md) |

For audio output, [`.WAVE`](wave.md) writes a file when the first
transient simulation finishes.

### Collecting Results

Read `.SAVE` exports inside `EventExportData`, as in the
[filter example](#quick-example). For tables, plots, measurements, or
Fourier results, run the simulation first and then read the corresponding
collection on `model`.

The [linter](../../SpiceSharpParser/Validation/NetlistLinter.cs) checks
`model.Exports` before execution. If that list is empty, it can report
[`SSP5009`](../diagnostics.md#ssp5009) even for a circuit with
`.PRINT`, `.PLOT`, `.MEAS`, or `.FOUR`. This informational diagnostic
doesn't prevent those directives from producing results.

### Parameter Sweeps (.STEP)

To compare two resistor values, change the resistor line to
`R1 IN OUT {load}` and add `.STEP PARAM load LIST 1k 2k` before `.AC`.
Replace the example from `var simulation = ...` onward with this loop.
Each simulation has its own exports, even when their names match.

```csharp
foreach (var run in model.Simulations.OfType<ACWithEvents>())
{
    var magnitude = model.Exports.Single(e =>
        e.Simulation == run && e.Name == "VM(OUT)");
    run.EventExportData += (_, _) =>
        Console.WriteLine($"{run.Name}  {run.Frequency:G6} Hz  {magnitude.Extract():G6} V");
    run.Execute(model.Circuit);
}
```

![Magnitude versus frequency for a 1 µF filter. The 2 kΩ curve falls sooner than the 1 kΩ curve.](../figures/filter-sweep-plot.svg)

The console now shows two sets of frequencies. At 1 kHz look for
about 0.157 V with 1 kΩ and 0.079 V with 2 kΩ. Doubling the resistance
halves the cutoff frequency. See [.STEP](step.md) for other sweep
targets and [How SpiceSharp solves circuits](spicesharp-architecture.md)
for the solver behind each run.

## Supported Features

Browse the [statement and device index](../index.md) for syntax and
examples. For LTspice or PSpice syntax, pass a `SpiceCompileOptions` with
`Dialect` set to `SpiceDialect.LTspice` or `SpiceDialect.PSpice`.
The default is `SpiceDialect.Spice3`. See the [operator comparison](../../../PROJECT_GUIDE.md#dialect-compatibility)
before using `^` in a vendor expression.

[A-devices](a-devices.md), [ideal diodes](ideal-diode.md), and
[nonlinear passives](nonlinear-passives.md) require the optional
`SpiceSharpParser.CustomComponents` package and its reader mappings.

## Next steps

- [Load a file and check measurements](../../../PROJECT_GUIDE.md#quick-example)
  for two capacitor values.
- [Inspect a loaded divider](circuit-inspection.md) to explain a low output
  voltage, then [compare resistor combinations](design-exploration.md).
- [Build a netlist in C#](circuit-builder.md) or
  [generate C# from a netlist](csharp-writer.md).

---

**[Beginner path · 2 of 7](../learning-paths.md#beginner)** · [← Read a netlist](netlist-basics.md) · [Operating point →](op.md)
