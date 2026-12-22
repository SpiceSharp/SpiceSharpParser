# Analog Special-Function Subcircuit Library

Choose an analog block by the signal you want to produce.

| Goal | Model | Runnable netlist |
| --- | --- | --- |
| Capture a voltage and keep it steady | Sample-and-hold | [Sample a sensor](a-devices.md#sample-and-hold) |
| Turn input voltages into an output current | Operational transconductance amplifier (OTA) | [Limit a current](a-devices.md#operational-transconductance-amplifier) |
| Clamp a voltage in both directions | Voltage-controlled varistor | [Clamp near 2 V](a-devices.md#voltage-controlled-varistor) |
| Change a sine wave's frequency and amplitude | Modulator | [Generate a 1.5 kHz tone](a-devices.md#frequency-and-amplitude-modulator) |
| Amplify a signal and drive a cathode follower | ECC83 and 12BH7A vacuum triodes | [Two-stage amplifier](../../../circuits/vacuum-tubes/ecc83-12bh7a.cir) |

To add a block to a C# circuit, install the [optional package](../../SpiceSharpParser.CustomComponents/README.md)
and load the library once. The [modulator example](#run-the-modulator)
below shows the full program.

```csharp
using SpiceSharpParser.CustomComponents.Analog;

AnalogSubcircuitLibrary analog = AnalogSubcircuitLibrary.LoadBuiltIn();
```

The assembly embeds [`standard-analog.lib`](../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib), and the NuGet package copies the
same file to
`contentFiles/any/any/SpiceSharpParser.CustomComponents/Analog`.

## Included Components

| API | Subcircuit | Ordered pins | Function |
| --- | --- | --- | --- |
| `AddSampleHold` | `ANALOG_SAMPLE_HOLD` | INP, INN, CLK, SH, OUT, COM | Differential track or rising-edge sample |
| `AddOperationalTransconductanceAmplifier` | `ANALOG_OTA` | IN1N, IN1P, IN2P, IN2N, RAIL, OUT, COM | Four-quadrant transconductance stage |
| `AddVoltageControlledVaristor` | `ANALOG_VARISTOR` | CONTROL_P, CONTROL_N, OUT, COM | Bidirectional controlled clamp |
| `AddModulator` | `ANALOG_MODULATOR` | FM, AM, OUT, COM | MARK/SPACE oscillator with amplitude input |
| `AddEcc83` | `ECC83` | P, G, K | One high-gain triode section (12AX7) |
| `Add12Bh7A` | `12BH7A` | P, G, K | One medium-gain triode section |
| `Library.AddInstance` | `KOREN_TRIODE` | P, G, K | Parameterized core shared by both tubes |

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

The OTA combines the two differential pairs:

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
level. Beyond either level, `RCLAMP` determines the incremental resistance;
inside the window, `ROFF` supplies leakage.

### Modulator

FM interpolates linearly from `SPACE` at 0 V to `MARK` at 1 V. The
frequency extrapolates outside that range. The amplitude is
`V(AM,COM) + AMDEFAULT`. The library defaults to `AMDEFAULT=0`.
The [native A-device mapping](a-devices.md#frequency-and-amplitude-modulator)
sets it to 1 when the AM terminal is unused.

### Vacuum triodes

Each instance models **one section** of a warmed-up double triode. Connect
the **plate (anode), grid and cathode** in that order. Use two instances
with different names to model both halves. All control voltages are relative
to the cathode, so it can sit above ground.

With `standard-analog.lib` beside your netlist, the core parser can run this
bias check directly. The supply currents are negative because the sources
deliver power. Expect about −1.195 mA through `VPA` and −11.69 mA through `VPB`.

```spice
Triode bias check
.INCLUDE "standard-analog.lib"
VPA pa 0 250
VGA ga 0 -2
XA pa ga 0 ECC83
VPB pb 0 250
VGB gb 0 -10.5
XB pb gb 0 12BH7A
.OP
.SAVE I(VPA) I(VPB)
.END
```

In C#, add the same sections to a circuit that already contains the four
voltage sources. The library loads the definitions from the assembly.

```csharp
analog.AddEcc83(circuit, "XA", "pa", "ga", "0");
analog.Add12Bh7A(circuit, "XB", "pb", "gb", "0");
```

The [amplifier example](../../../circuits/vacuum-tubes/ecc83-12bh7a.cir)
drives the 12BH7A grid directly from the ECC83 plate. The unbypassed
1.5 kΩ cathode resistor reduces the first stage's gain. The follower's
18 kΩ cathode resistor sets its idle current near 9.1 mA. The simulation
gives 162.1 V at the first plate, 164.4 V at the output and an inverting
gain of about 29.76 V/V at 1 kHz. A 40 mV peak-to-peak input produces
1.19 V peak-to-peak at the output.

#### Model and accuracy

Both presets use [Norman Koren's triode equation (4)](https://www.normankoren.com/Audio/Tubemodspice_article.html)
with a [contact potential](https://www.normankoren.com/Audio/Tube_params.html)
added to the grid voltage. The coefficients were fitted to typical operating
points and readings from the [Philips ECC83 curves](https://www.r-type.org/pdfs/ecc83.pdf)
and [RCA 12BH7-A curves](https://frank.yueksel.org/sheets/049/1/12BH7A.pdf).
The table compares typical values with the simulated values at a 250 V
plate-to-cathode voltage.

| Tube | Grid bias | Plate current, typical / model | Transconductance, typical / model | Plate resistance, typical / model |
| --- | ---: | ---: | ---: | ---: |
| ECC83 | −2 V | 1.20 / 1.195 mA | 1.60 / 1.64 mS | 62.5 / 61.3 kΩ |
| 12BH7A | −10.5 V | 11.5 / 11.69 mA | 3.10 / 3.22 mS | 5.30 / 5.38 kΩ |

Use the following parameters to tune a single section. For example,
`XA pa ga 0 ECC83 CGP=2p` increases grid-to-plate capacitance. In C# pass
a dictionary of parameter names and SPICE values as the last argument.

| Model | Plate-current coefficients | Grid current and capacitances |
| --- | --- | --- |
| `ECC83` | `MU=105.6 EX=1.356 KG1=1381 KP=665 KVB=3288 VCT=0.421` | `IG1=500u CGK=1.6p CGP=1.6p CPK=0.33p` |
| `12BH7A` | `MU=20.2 EX=1.70 KG1=2500 KP=80 KVB=300 VCT=2.2` | `IG1=650u CGK=3.2p CGP=2.6p CPK=0.5p` |
| `KOREN_TRIODE` | `MU=100 EX=1.4 KG1=1060 KP=600 KVB=300 VCT=0` | `IG1=500u CGK=1.6p CGP=1.6p CPK=0.33p` |

For voltages in volts and currents in amperes, the model evaluates

```text
x  = KP * (1/MU + (Vgk + VCT) / sqrt(KVB + Vpk²))
Ip = (2/KG1) * (max(Vpk, 0) * ln(1 + exp(x)) / KP)^EX
Ig = IG1 * max(Vgk, 0)^1.5
```

`MU` is a fitted coefficient. The local amplification factor depends on
bias. Grid loading under positive drive is approximate. `IG1` sets the
current at +1 V and can be set to zero. A 1 TΩ resistor from each of
plate and grid to cathode supplies a DC path even in cutoff. The three
fixed capacitances model coupling between electrodes. Add socket and
wiring capacitance separately. The models omit heater behavior, coupling
between sections, tube noise, aging and thermal limits.

## Parameters and Defaults

For tube parameters see [Model and accuracy](#model-and-accuracy).

| Subcircuit | Parameters and defaults |
| --- | --- |
| `ANALOG_SAMPLE_HOLD` | `REF=0.5 VHIGH=10 VLOW=-10 TPD=0 RIN=1G ROUT=1k COUT=500f RTRACK=1 CMEM=10p` |
| `ANALOG_OTA` | `G=1 REF=0 IOUT=10u ISRC=10u ISINK=-10u IOFFSET=0 POWERUP=1 ASYM=0 LINEAR=0 ROUT=1T COUT=0 VHIGH=2 VLOW=0 RCLAMP=1` |
| `ANALOG_VARISTOR` | `RCLAMP=1 ROFF=1T COUT=1p` |
| `ANALOG_MODULATOR` | `MARK=1k SPACE=1k ROUT=1 COUT=1p CPHASE=1 AMDEFAULT=0` |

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

## LTspice A-device Compatibility

The optional `LTspiceADeviceCompatibilityGoldenTests` suite executes each
native A-device netlist unchanged in both LTspice and SpiceSharpParser, then
compares their `.MEAS` results. Its analog cases cover `SAMPLEHOLD`, `OTA`,
`VARISTOR`, and `MODULATOR`. Set `LTSPICE_EXE` to the LTspice executable path
to enable the tests; they are skipped when it is unset.
