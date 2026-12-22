# SpiceSharpParser.CustomComponents

[![NuGet](https://img.shields.io/nuget/v/SpiceSharpParser.CustomComponents.svg)](https://www.nuget.org/packages/SpiceSharpParser.CustomComponents)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://github.com/SpiceSharp/SpiceSharpParser/blob/main/LICENSE)

`SpiceSharpParser.CustomComponents` extends
[SpiceSharpParser](https://github.com/SpiceSharp/SpiceSharpParser) with
ideal diodes, nonlinear capacitors and inductors, and eight experimental
LTspice A-device families. You can also add **27 digital and 18 analog
subcircuits** directly to a SpiceSharp `Circuit` from C#.

The package targets .NET Standard 2.0 and .NET 8.0.

## Installation

```shell
dotnet add package SpiceSharpParser.CustomComponents
```

The package depends on `SpiceSharp-Parser`, so a separate parser package
reference is not required.

## Run a Clock Divider

In a .NET 8 console project, save this netlist as `divider.cir`. The
10 ns clock drives a divide-by-four counter with 5 V logic levels.

```spice
* Divide a clock by four
VCLOCK clock 0 PULSE(0 5 5n 100p 100p 2n 10n)
VRESET reset 0 0
ACOUNT clock reset 0 0 0 qb q 0 COUNTER Cycles=4 Duty=0.5 Vhigh=5 Vlow=0
RQ q 0 10k
RQB qb 0 10k
.TRAN 100p 42n 0 100p UIC
.SAVE V(clock) V(q) V(qb)
.MEAS TRAN q_at_10n FIND V(q) AT=10n
.MEAS TRAN q_at_30n FIND V(q) AT=30n
.END
```

Replace `Program.cs` with the following code and run `dotnet run` from
the directory containing `divider.cir`.

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;

var options = new SpiceCompileOptions
{
    Dialect = SpiceDialect.LTspice,
    ConfigureReader = settings => settings.UseCustomComponents()
};
var result = SpiceCompiler.CompileFile("divider.cir", options);
foreach (var diagnostic in result.Diagnostics)
    Console.Error.WriteLine($"{diagnostic.Code} {diagnostic.Message}");
if (!result.Success)
    return;

foreach (var simulation in result.Model.Simulations)
    simulation.Execute(result.Model.Circuit);

foreach (var group in result.Model.Measurements.Values)
    foreach (var measurement in group)
        Console.WriteLine(measurement.Success
            ? $"{measurement.Name} = {measurement.Value:G4} V"
            : $"{measurement.Name} failed");
```

Expect about 5 V at 10 ns and 0 V at 30 ns. Add `.PLOT TRAN V(clock) V(q) V(qb)`
or `.PRINT TRAN V(q)` before `.END` to collect the corresponding plot or
table in the model.

The dialect selects the syntax rules. `UseCustomComponents()` registers
the `A`, `C`, `D`, and `L` component mappings and the `D` model mapping.
If you parse and read separately, set the same compatibility options on
the parser and reader, then call `reader.Settings.UseCustomComponents()`
before `reader.Read(...)`. Ordinary diode, capacitor and inductor syntax
continues to use the standard generators.

## Included Components

| Family | Supported forms |
| --- | --- |
| LTspice A-devices | `SRFLOP`, `DFLOP`, `PHASEDET`, `COUNTER`, `SAMPLEHOLD`, `OTA`, `VARISTOR`, and `MODULATOR`/`MODULATE` |
| Ideal diodes | A model such as `.MODEL DFAST D(Ron=1 Roff=1G Vfwd=0.3)` can also specify reverse clamping, smoothing and current limits |
| Nonlinear capacitors | `C1 out 0 Q={1u*x + 100n*x*x*x}` gives charge in coulombs as a function of voltage |
| Nonlinear inductors | `L1 in out Flux={2m*tanh(x)}` gives flux linkage in webers as a function of current |
| Digital subcircuits | Gates, routing, latches, DFF/TFF, four-bit register, synchronous and divide-by-N counters, phase detector, and functional 555 timer |
| Analog subcircuits | Sample-and-hold, operational transconductance amplifier, voltage-controlled varistor, frequency/amplitude modulator, seven vacuum triodes (`ECC83`, `12BH7A`, `ECC82`, `ECC81`, `6SN7GT`, `ECC88`, `300B`), and five power pentodes/beam tetrodes (`EL84`, `EL34`, `6L6GC`, `6V6GT`, `KT88`) |

## A-device Quick Reference

Each supported A-device line has eight terminal positions followed by its
model name. The model determines which positions carry signals.

```text
A<name> n1 n2 n3 n4 n5 n6 n7 n8 <model> [parameter=value ...] [flag ...]
```

| Model | What it does |
| --- | --- |
| `SRFLOP` | Stores one bit using asynchronous set and reset inputs |
| `DFLOP` | Captures a data bit on a clock edge |
| `PHASEDET` | Produces signed current pulses from input-edge timing error |
| `COUNTER` | Counts clock edges and generates a repeating output sequence |
| `SAMPLEHOLD` | Samples an analog voltage and holds the captured value |
| `OTA` | Converts differential input voltages into a limited output current |
| `VARISTOR` | Provides a bidirectional voltage-controlled clamp |
| `MODULATOR` | Generates an amplitude-controlled waveform whose frequency moves between `Space` and `Mark` |

Terminal 8 is common. Repeat its node name for each unused terminal.
With a non-ground common, a literal `0` connects to global ground. The
reader detaches unused outputs and defaults an unused `MODULATOR`
amplitude input to 1.

For `ACOUNT` above, terminals 1 and 2 are the clock and reset. Terminals
3–5 repeat common, terminal 6 is the inverted output and terminal 7 is
the main output. The generated digital rails default to 1 V and 0 V
relative to common for `COUNTER`, `SRFLOP` and `DFLOP`. Set `Vhigh` and
`Vlow` explicitly when matching a different logic supply.

## Programmatic Subcircuit Use

When building a circuit in C#, call `LoadBuiltIn()` directly. This path
requires no reader setup or external library files. Run the following
as a separate `Program.cs` to measure a NAND gate's output.

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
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

var op = new OP("op");
var output = new RealVoltageExport(op, "y");
foreach (int _ in op.Run(circuit))
    Console.WriteLine($"{output.Value:G4} V");
```

With both inputs at 5 V, expect about 0 V at `y`. Set `VB` to 0 V and run
again to get about 4.98 V. The 50 Ω output resistance and 10 kΩ load
account for the drop from 5 V.

Inspect `digital.Library.Subcircuits.Keys` for available model names, or
`digital.Library["DIG_NAND2"].Pins` for pin order. The analog counterpart
is `AnalogSubcircuitLibrary.LoadBuiltIn()` in the
`SpiceSharpParser.CustomComponents.Analog` namespace.

For [vacuum tubes](https://github.com/SpiceSharp/SpiceSharpParser/blob/main/src/docs/articles/analog-subcircuits.md#vacuum-triodes),
use triode helpers such as `analog.AddEcc83(...)`, `analog.AddEcc82(...)`,
`analog.AddEcc81(...)`, `analog.Add6Sn7Gt(...)`, `analog.AddEcc88(...)`,
`analog.Add12Bh7A(...)` and `analog.Add300B(...)` in plate, grid, cathode order,
or power pentode/beam-tetrode helpers (`analog.AddEl84(...)`,
`analog.AddEl34(...)`, `analog.Add6L6Gc(...)`, `analog.Add6V6Gt(...)`,
`analog.AddKt88(...)`) in plate, screen grid, control grid, cathode order.
The [triode amplifier example](https://github.com/SpiceSharp/SpiceSharpParser/blob/main/circuits/vacuum-tubes/ecc83-12bh7a.cir)
and [single-ended EL84 amplifier example](https://github.com/SpiceSharp/SpiceSharpParser/blob/main/circuits/vacuum-tubes/ecc83-el84-single-ended.cir)
use the same models through `.INCLUDE`.

For sequential circuits, `AddDLatch`, `AddDFlipFlop`, `AddToggleFlipFlop`,
`AddRegister4` and `AddCounter4` accept `DigitalSequentialParameters`.
`AddCounter4` exposes a four-bit count and carry. Use `AddCounter` for
the divide-by-N function shown in the netlist.

## Compatibility Notes

- A-device support is experimental and intentionally limited to the eight
  documented families.
- `MODULATOR` requires both `Mark` and `Space`. `COUNTER` requires an integer
  `Cycles` of at least two and accepts `Duty` strictly between zero and one.
- `SAMPLEHOLD Td` is rejected because its native delayed timing semantics are
  not implemented.
- Sweep-dependent A-device parameters are rejected instead of being silently
  frozen at one value.
- The digital and analog libraries model input/output behavior, loading and
  timing. For part-specific transistor behavior, use the device's own model.

## Documentation and Examples

- [Tutorial with a nonlinear capacitor simulation](https://github.com/SpiceSharp/SpiceSharpParser/blob/main/src/SpiceSharpParser.CustomComponents/TUTORIAL.md)
- [Custom-components architecture](https://github.com/SpiceSharp/SpiceSharpParser/blob/main/src/SpiceSharpParser.CustomComponents/ARCHITECTURE.md)
- [A-device guide](https://github.com/SpiceSharp/SpiceSharpParser/blob/main/src/docs/articles/a-devices.md)
- [Runnable A-device examples](https://github.com/SpiceSharp/SpiceSharpParser/tree/main/circuits/a-devices)
- [Digital subcircuit reference](https://github.com/SpiceSharp/SpiceSharpParser/blob/main/src/docs/articles/digital-subcircuits.md)
- [Clocked-state example and guide](https://github.com/SpiceSharp/SpiceSharpParser/tree/main/circuits/digital-milestone-b)
- [Analog subcircuit reference](https://github.com/SpiceSharp/SpiceSharpParser/blob/main/src/docs/articles/analog-subcircuits.md)
- [Ideal diode guide](https://github.com/SpiceSharp/SpiceSharpParser/blob/main/src/docs/articles/ideal-diode.md)
- [Nonlinear passive guide](https://github.com/SpiceSharp/SpiceSharpParser/blob/main/src/docs/articles/nonlinear-passives.md)

## License

MIT. See the repository [license](https://github.com/SpiceSharp/SpiceSharpParser/blob/main/LICENSE).
