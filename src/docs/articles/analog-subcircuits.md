# Analog subcircuits and pin order

[SPICE reference](README.md) · [Run the modulator](#run-the-modulator) · [Pin table](#included-components) · [Model defaults](#parameters-and-defaults) · [Tube bias checks](analog-tube-models.md)

Choose an analog block by the signal you want to produce.

| Goal | Model | Runnable netlist |
| --- | --- | --- |
| Capture a voltage and keep it steady | Sample-and-hold | [Sample a sensor](a-devices.md#sample-and-hold) |
| Turn input voltages into an output current | Operational transconductance amplifier (OTA) | [Limit a current](a-devices.md#operational-transconductance-amplifier) |
| Clamp a voltage in both directions | Voltage-controlled varistor | [Clamp near 2 V](a-devices.md#voltage-controlled-varistor) |
| Change a sine wave's frequency and amplitude | Modulator | [Generate a 1.5 kHz tone](a-devices.md#frequency-and-amplitude-modulator) |
| Amplify a signal and drive a cathode follower | Vacuum triodes (`ECC83`, `12BH7A`, `ECC82`, `ECC81`, `6SN7GT`, `ECC88`, `300B`) | [Two-stage amplifier](../../../circuits/vacuum-tubes/ecc83-12bh7a.cir) · [300B SET HiFi cookbook](../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md) · [Characteristic curves](tubes/vacuum-tube-characteristics.md) |
| Drive a transformer-coupled speaker load | Power pentodes and beam tetrodes (`EL84`, `EL34`, `6L6GC`, `6V6GT`, `KT88`) | [Single-ended EL84 amplifier](../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir) · [Push-pull EL34 HiFi cookbook](../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md) · [Interactive HTML explorer](../interactive/vacuum-tubes-explorer.html) |

## Choose a way to load the library

- **From a netlist**, place [`standard-analog.lib`](../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib) beside the `.cir` file. Put `.INCLUDE "standard-analog.lib"` after the title and use an [`X` instance](subcircuit-instance.md) with the pins in the order shown below. The core parser reads these subcircuits directly.
- **From C#**, install the [optional package](../../SpiceSharpParser.CustomComponents/README.md)
and load the library once. The [modulator example](#run-the-modulator)
below shows the full program.

```csharp
using SpiceSharpParser.CustomComponents.Analog;

AnalogSubcircuitLibrary analog = AnalogSubcircuitLibrary.LoadBuiltIn();
```

The assembly embeds [`standard-analog.lib`](../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib), and the NuGet package copies the
same file to
`contentFiles/any/any/SpiceSharpParser.CustomComponents/Analog`.

## Run the modulator

In a [console project](intro.md#installation) with the optional package,
replace `Program.cs` with this program. The frequency control (`FM`)
is halfway between 0 V and 1 V, so the frequency is halfway between
1 kHz (`SPACE`) and 2 kHz (`MARK`). The amplitude control (`AM`) sets
the peak to 2 V.

```csharp
using System;
using System.Collections.Generic;
using SpiceSharp.Simulations;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharpParser.CustomComponents.Analog;

var circuit = new Circuit(
    new VoltageSource("VFM", "fm", "0", 0.5),
    new VoltageSource("VAM", "am", "0", 2.0),
    new Resistor("RLOAD", "out", "0", 100_000.0));
var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
analog.AddModulator(
    circuit,
    "XVCO",
    "fm",
    "am",
    "out",
    "0",
    new Dictionary<string, string>
    {
        ["SPACE"] = "1k",
        ["MARK"] = "2k",
    });

var transient = new Transient("tone", 1e-6, 400e-6);
var output = new RealVoltageExport(transient, "out");
double peak = double.NegativeInfinity;
foreach (int _ in transient.Run(circuit))
    peak = Math.Max(peak, output.Value);
Console.WriteLine($"Peak = {peak:F2} V");
```

Run `dotnet run`. Expect `Peak = 2.00 V`. A 1.5 kHz sine wave reaches
its first positive peak after a quarter of a cycle, about 167 µs.
The 400 µs run includes that peak. Try reducing `VAM` to 1 V and
check that the printed peak halves.

## Included Components

| API | Subcircuit | Ordered pins | Function |
| --- | --- | --- | --- |
| `AddSampleHold` | `ANALOG_SAMPLE_HOLD` | INP, INN, CLK, SH, OUT, COM | Differential track or rising-edge sample |
| `AddOperationalTransconductanceAmplifier` | `ANALOG_OTA` | IN1N, IN1P, IN2P, IN2N, RAIL, OUT, COM | Four-quadrant transconductance stage |
| `AddVoltageControlledVaristor` | `ANALOG_VARISTOR` | CONTROL_P, CONTROL_N, OUT, COM | Bidirectional controlled clamp |
| `AddModulator` | `ANALOG_MODULATOR` | FM, AM, OUT, COM | MARK/SPACE oscillator with amplitude input |
| `AddEcc83` | `ECC83` | P, G, K | One high-gain triode section (12AX7) |
| `Add12Bh7A` | `12BH7A` | P, G, K | One medium-gain triode section |
| `AddEcc82` | `ECC82` | P, G, K | One low-gain medium-mu triode section (12AU7 / 12AU7A) |
| `AddEcc81` | `ECC81` | P, G, K | One high-transconductance triode section (12AT7) |
| `Add6Sn7Gt` | `6SN7GT` | P, G, K | One medium-mu octal triode section |
| `AddEcc88` | `ECC88` | P, G, K | One frame-grid high-transconductance triode section (6DJ8) |
| `Add300B` | `300B` | P, G, K | Directly-heated power triode |
| `Library.AddInstance` | `KOREN_TRIODE` | P, G, K | Parameterized core shared by all triodes |
| `AddEl84` | `EL84` | P, G2, G1, K | Miniature power pentode (6BQ5) |
| `AddEl34` | `EL34` | P, G2, G1, K | Octal power pentode (6CA7) |
| `Add6L6Gc` | `6L6GC` | P, G2, G1, K | Octal beam power tetrode |
| `Add6V6Gt` | `6V6GT` | P, G2, G1, K | Octal beam power tetrode |
| `AddKt88` | `KT88` | P, G2, G1, K | High-power octal beam tetrode |
| `Library.AddInstance` | `KOREN_PENTODE` | P, G2, G1, K | Parameterized core shared by all pentodes and beam tetrodes |

Read the pins from left to right. `COM` is the reference node, usually
ground. For example, `AddModulator` takes frequency control, amplitude
control, output and common, in that order. The library version takes
four nodes. The [native A-device line](a-devices.md#read-the-eight-terminals)
uses eight positions, including placeholders for unused terminals.

Enable `UseCustomComponents()` to read native `SAMPLEHOLD`, `OTA`,
`VARISTOR`, `MODULATE` or `MODULATOR` lines. The reader translates them
to these functional models. Detailed waveforms can differ between solvers.

## Behavior

### Sample/hold

The input is the difference between `INP` and `INN`. Two controls
decide when the output follows it.

- **Track.** When `V(SH,COM)` exceeds `REF`, the output follows the input.
- **Sample.** With `SH` low, the clock captures the input as
  `V(CLK,COM)` rises through `REF`. The output holds that sample until
  the next capture or a return to tracking.

`VHIGH` and `VLOW` limit the voltage the model can drive.

### Operational transconductance amplifier

The OTA computes a control value from both differential inputs. The order of the first pair matters because the model subtracts its voltage from `REF`.

```text
RAW = (REF - V(IN1N,IN1P)) * V(IN2P,IN2N)
```

`LINEAR=1` selects direct `G*RAW + IOFFSET` operation. The default limited mode
uses `ISRC`, `ISINK`, and `ASYM` to shape the output current. The RAIL pin
exposes `VLOW` relative to COM. If you pass `IOUT` to
`AddOperationalTransconductanceAmplifier`, it supplies the default
`ISRC=IOUT` and `ISINK=-IOUT`. Explicit limits take precedence.

### Voltage-controlled varistor

The magnitude of `V(CONTROL_P,CONTROL_N)` sets the positive and negative clamp
level. Beyond either level, `RCLAMP` determines the incremental resistance.
Inside the window, `ROFF` supplies leakage.

### Modulator

FM interpolates linearly from `SPACE` at 0 V to `MARK` at 1 V. The
frequency extrapolates outside that range. The amplitude is
`V(AM,COM) + AMDEFAULT`. The library defaults to `AMDEFAULT=0`.
The [native A-device mapping](a-devices.md#frequency-and-amplitude-modulator)
sets it to 1 when the AM terminal is unused.

### Vacuum triodes

Use `P G K` for the plate, control grid and cathode. Each ECC83 instance represents one section. [Run the ECC83 and 12BH7A bias check](analog-tube-models.md#vacuum-triodes) and compare the two supply currents.

#### Triode model and accuracy

Check [triode parameters and operating points](analog-tube-models.md#triode-model-and-accuracy) before changing an instance. A preset’s `MU` is a fitted coefficient. The gain of the loaded stage also depends on its bias and surrounding components.

### Vacuum pentodes and beam tetrodes

Use `P G2 G1 K`. The screen precedes the control grid. [Run the EL34 bias check](analog-tube-models.md#vacuum-pentodes-and-beam-tetrodes) to measure both plate and screen current.

#### Pentode model and accuracy

[Compare the five power-tube presets](analog-tube-models.md#pentode-model-and-accuracy) and check where the simplified screen-current model applies.

### How the Koren tube model works

[Calculate ECC83 plate current by hand](analog-tube-equations.md) or [vary the bias in the interactive model](../interactive/koren-junior-playground.html).

## Parameters and Defaults

For tube parameters see [Triode model and accuracy](#triode-model-and-accuracy)
and [Pentode model and accuracy](#pentode-model-and-accuracy).

| Subcircuit | Parameters and defaults |
| --- | --- |
| `ANALOG_SAMPLE_HOLD` | `REF=0.5 VHIGH=10 VLOW=-10 TPD=0 RIN=1G ROUT=1k COUT=500f RTRACK=1 CMEM=10p` |
| `ANALOG_OTA` | `G=1 REF=0 IOUT=10u ISRC=10u ISINK=-10u IOFFSET=0 POWERUP=1 ASYM=0 LINEAR=0 ROUT=1T COUT=0 VHIGH=2 VLOW=0 RCLAMP=1` |
| `ANALOG_VARISTOR` | `RCLAMP=1 ROFF=1T COUT=1p` |
| `ANALOG_MODULATOR` | `MARK=1k SPACE=1k ROUT=1 COUT=1p CPHASE=1 AMDEFAULT=0` |

## LTspice A-device Compatibility

The optional `LTspiceADeviceCompatibilityGoldenTests` suite executes each
native A-device netlist unchanged in both LTspice and SpiceSharpParser, then
compares their `.MEAS` results. Its analog cases cover `SAMPLEHOLD`, `OTA`,
`VARISTOR`, and `MODULATOR`. Set `LTSPICE_EXE` to the LTspice executable path
to enable the tests. They are skipped when it is unset.
