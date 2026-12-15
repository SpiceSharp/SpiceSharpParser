# Building digital circuits and a 555 oscillator in C#

**Part 3 of 3** · [Overview](digital-subcircuits.md#guide-chapters) · [Previous — Logic reference](digital-logic.md)

The first circuit uses a 555 as an **astable oscillator**. Its output
switches repeatedly without an external clock. Two resistors and a
capacitor set the period. After building it, compare the [expected pulse
widths](#555-astable-configuration-and-timing) with a transient simulation.

For logic circuits, try [routing a signal](#milestone-a-routing-example) or [storing a bit on a clock edge](#milestone-b-clocked-state-example).
Both examples link to complete netlists you can run separately.

## Programmatic SpiceSharp Use

```csharp
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharpParser.CustomComponents.Digital;

var circuit = new Circuit(
    new VoltageSource("VCC", "vcc", "0", 5.0),
    new Resistor("RA", "vcc", "discharge", 10_000.0),
    new Resistor("RB", "discharge", "timing", 10_000.0),
    new Capacitor("CT", "timing", "0", 10e-9),
    new Capacitor("CCTRL", "control", "0", 10e-9),
    new Resistor("RLOAD", "out", "0", 10_000.0));

var digital = DigitalSubcircuitLibrary.LoadBuiltIn();
digital.AddTimer555(
    circuit,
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

This example builds the [astable timer circuit](#555-astable-configuration-and-timing).
The following snippets show calls for other circuits. They assume an existing
`Circuit` named `circuit`, the imports above, and a loaded `digital` library.
Supply the named rails and input signals in the surrounding circuit.

`AddBuffer` and `AddInverter` are unary shortcuts. `AddBinaryGate` handles the six
two-input kinds. Dedicated methods expose the Schmitt, tri-state, multiplexer,
adder, decoder, comparator, open-drain, sequential, and timer contracts. The
Library property exposes the underlying SpiceSubcircuitLibrary, including pins
and default parameters.

## 555 Astable Configuration and Timing

Run the [astable example](../../../PROJECT_GUIDE.md#the-same-555-from-a-text-netlist)
to compare the simulated pulse widths with the estimates below.

The [555 reference](digital-logic.md#functional-555-timer) describes the timer's divider, control
priority, staged delays, output, and discharge behavior. For the usual astable
connection, the ideal timing estimates are:

```text
t_high = 0.693 * (RA + RB) * C
t_low  = 0.693 * RB * C
period = 0.693 * (RA + 2*RB) * C
```

With RA=10 kohm, RB=10 kohm, and C=10 nF, the expected high time is 138.6 us,
low time is 69.3 us, period is 207.9 us, and frequency is about 4.81 kHz.
The [astable timer test](../../SpiceSharpParser.Tests/CustomComponents/DigitalSubcircuitLibraryTests.cs)
checks the high time, low time, and period against these estimates.

Use a transient maximum step comfortably below TPD and the output edge time.
The test uses Gear integration and a 10 ns maximum step. When UIC is used,
initializing the control bypass capacitor near two-thirds VCC avoids an
artificial startup ramp.

## Milestone A Routing Example

This example conditions a slow or noisy input, selects it, and drives a shared
bus only while the active-high enable is asserted:

```csharp
digital.AddSchmittBuffer(
    circuit,
    "XINPUT",
    "sensor",
    "conditioned",
    "vdd",
    "0",
    new DigitalSchmittParameters
    {
        RisingThresholdRatio = 0.65,
        FallingThresholdRatio = 0.35,
    });

digital.AddMultiplexer2(
    circuit,
    "XROUTE",
    "conditioned",
    "alternate",
    "select",
    "routed",
    "vdd",
    "0");

digital.AddTriStateBuffer(
    circuit,
    "XBUS",
    "routed",
    "enable",
    "bus",
    "vdd",
    "0");
```

The directly executable netlist is
[`circuits/digital-milestone-a/milestone-a-routing.cir`](../../../circuits/digital-milestone-a/milestone-a-routing.cir).
It includes the shipped source library and verifies conditioned, disabled-bus,
and enabled-bus voltages with `.MEAS`.

## Milestone B Clocked-State Example

```csharp
var sequential = new DigitalSequentialParameters
{
    InitialValue = 0,
    AsynchronousPriority = DigitalAsynchronousPriority.Clear,
    PropagationDelay = 5e-9,
};

digital.AddToggleFlipFlop(
    circuit,
    "XTFF",
    "toggle",
    "clock",
    "preset",
    "clear",
    "q",
    "qb",
    "vdd",
    "0",
    sequential);

digital.AddCounter4(
    circuit,
    "XCOUNT",
    "clock",
    "enable",
    "clear",
    new[] { "q0", "q1", "q2", "q3" },
    "carry",
    "vdd",
    "0");
```

The runnable
[`milestone-b-clocked-state.cir`](../../../circuits/digital-milestone-b/milestone-b-clocked-state.cir)
uses every Milestone B block. Its `.SAVE` and `.PLOT` directives expose the
same signals, and its `.MEAS` samples are accompanied by `.PRINT` waveforms.

## Mixing with SpiceSharpParser Custom Components

Adding digital models to a `Circuit` through the library requires no extra
reader mappings. If the rest of the circuit uses custom components, enable
the mappings when reading its netlist. Here `parsedNetlist` is the
`FinalModel` from a successful parse. Import `SpiceSharpParser`,
`SpiceSharpParser.CustomComponents` and `SpiceSharpParser.CustomComponents.Digital`.

```csharp
var reader = new SpiceSharpReader();
reader.Settings.UseCustomComponents();
var result = reader.ReadResult(parsedNetlist);
if (!result.Success)
    return;

var digital = DigitalSubcircuitLibrary.LoadBuiltIn();
digital.AddTimer555(
    result.Model.Circuit,
    "XU1",
    "0",
    "trigger",
    "out",
    "reset",
    "control",
    "threshold",
    "discharge",
    "vcc");
```

For a user-authored library that contains custom ideal diodes or nonlinear
passives, [configure the reader when loading the library](subcircuit-library.md#custom-components).

## LTspice A-device Compatibility

The optional `LTspiceADeviceCompatibilityGoldenTests` suite executes each
native A-device netlist unchanged in both LTspice and SpiceSharpParser, then
compares their `.MEAS` results. Its digital cases cover `SRFLOP`, `DFLOP`,
`PHASEDET`, and `COUNTER`. Set `LTSPICE_EXE` to the LTspice executable path to
enable the tests; they are skipped when it is unset.

**Part 3 of 3** · [Overview](digital-subcircuits.md#guide-chapters) · [Previous — Logic reference](digital-logic.md)
