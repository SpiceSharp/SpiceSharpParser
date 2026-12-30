# Analog Special-Function Subcircuit Library

Choose an analog block by the signal you want to produce.

| Goal | Model | Runnable netlist |
| --- | --- | --- |
| Capture a voltage and keep it steady | Sample-and-hold | [Sample a sensor](a-devices.md#sample-and-hold) |
| Turn input voltages into an output current | Operational transconductance amplifier (OTA) | [Limit a current](a-devices.md#operational-transconductance-amplifier) |
| Clamp a voltage in both directions | Voltage-controlled varistor | [Clamp near 2 V](a-devices.md#voltage-controlled-varistor) |
| Change a sine wave's frequency and amplitude | Modulator | [Generate a 1.5 kHz tone](a-devices.md#frequency-and-amplitude-modulator) |
| Amplify a signal and drive a cathode follower | Vacuum triodes (`ECC83`, `12BH7A`, `ECC82`, `ECC81`, `6SN7GT`, `ECC88`, `300B`) | [Two-stage amplifier](../../../circuits/vacuum-tubes/ecc83-12bh7a.cir) · [300B SET HiFi cookbook](../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md) · [Characteristic curves](tubes/vacuum-tube-characteristics.md) |
| Drive a transformer-coupled speaker load | Power pentodes and beam tetrodes (`EL84`, `EL34`, `6L6GC`, `6V6GT`, `KT88`) | [Single-ended EL84 amplifier](../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir) · [Push-pull EL34 HiFi cookbook](../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md) · [Interactive HTML explorer](../interactive/vacuum-tubes-explorer.html) |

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
| `AddEcc82` | `ECC82` | P, G, K | One low-gain medium-mu triode section (12AU7 / 12AU7A) |
| `AddEcc81` | `ECC81` | P, G, K | One high-transconductance triode section (12AT7) |
| `Add6Sn7Gt` | `6SN7GT` | P, G, K | One medium-mu octal triode section |
| `AddEcc88` | `ECC88` | P, G, K | One frame-grid high-transconductance triode section (6DJ8 / 6922) |
| `Add300B` | `300B` | P, G, K | Directly-heated power triode |
| `Library.AddInstance` | `KOREN_TRIODE` | P, G, K | Parameterized core shared by all triodes |
| `AddEl84` | `EL84` | P, G2, G1, K | Miniature power pentode (6BQ5) |
| `AddEl34` | `EL34` | P, G2, G1, K | Octal power pentode (6CA7) |
| `Add6L6Gc` | `6L6GC` | P, G2, G1, K | Octal beam power tetrode |
| `Add6V6Gt` | `6V6GT` | P, G2, G1, K | Octal beam power tetrode |
| `AddKt88` | `KT88` | P, G2, G1, K | High-power octal beam tetrode (6550) |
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

> **New to triodes and power tubes?** Start with the
> [Power Tubes Junior Guide & Lab](tubes/power-tubes-junior-guide.md)
> ([workbench](../interactive/power-tubes-junior-lab.html)) — it explains power
> triodes, pentodes, output transformers, ultra-linear/triode-strapped wiring,
> and push-pull from zero. Then read the illustrated
> [How Triodes Work — Beginner's Visual & Animated Guide](tubes/triode-junior-guide.md)
> or open the offline [Animated Triode Junior Lab](../interactive/triode-junior-animation.html)
> to watch live electron flow in Cutoff, Class A, and Overdrive and compare a
> Gain Stage against a Cathode Follower.

Each small-signal preset models **one section** of a warmed-up double triode
(`ECC83`, `12BH7A`, `ECC82`, `ECC81`, `6SN7GT`, `ECC88`), and `300B` models a
single directly-heated power triode. Connect the **plate (anode), grid and
cathode** in that order (`P, G, K`). Use two instances with different names to
model both halves of a dual triode. All control voltages are relative to the
cathode, so it can sit above ground.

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

In C#, add sections to a circuit that already contains the supply sources.
The library loads the definitions from the assembly.

```csharp
analog.AddEcc83(circuit, "XA", "pa", "ga", "0");
analog.Add12Bh7A(circuit, "XB", "pb", "gb", "0");
analog.AddEcc82(circuit, "XC", "pc", "gc", "0");
analog.Add300B(circuit, "XD", "pd", "gd", "0");
```

The [amplifier example](../../../circuits/vacuum-tubes/ecc83-12bh7a.cir)
drives the 12BH7A grid directly from the ECC83 plate. The unbypassed
1.5 kΩ cathode resistor reduces the first stage's gain. The follower's
18 kΩ cathode resistor sets its idle current near 9.1 mA. The simulation
gives 162.1 V at the first plate, 164.4 V at the output and an inverting
gain of about 29.76 V/V at 1 kHz. A 40 mV peak-to-peak input produces
1.19 V peak-to-peak at the output.

![AC gain and 1 kHz transient output of the ECC83 and 12BH7A two-stage amplifier. The voltage gain stays flat near 29.76 V/V across the audio band, and a 40 mV peak-to-peak input produces 1.19 V peak-to-peak around the 164.4 V DC output bias.](../figures/tube-ecc83-12bh7a-plot.svg)

#### Triode model and accuracy

All triode presets use [Norman Koren's triode equation (4)](https://www.normankoren.com/Audio/Tubemodspice_article.html)
with a [contact potential](https://www.normankoren.com/Audio/Tube_params.html)
added to the grid voltage. For a plain-English, step-by-step walkthrough of how
the model works and what each parameter controls, see
[How the Koren tube model works](#how-the-koren-tube-model-works). The
coefficients were fitted to typical operating points and plate curves from
Philips, RCA and Western Electric datasheets. The table compares typical
datasheet values with simulated values at each tube's standard Class A
operating point.

| Tube (equivalents) | Plate / grid bias | Plate current, typical / model | Transconductance, typical / model | Plate resistance, typical / model |
| --- | ---: | ---: | ---: | ---: |
| `ECC83` (12AX7) | 250 V / −2 V | 1.20 / 1.195 mA | 1.60 / 1.64 mS | 62.5 / 61.3 kΩ |
| `12BH7A` | 250 V / −10.5 V | 11.5 / 11.69 mA | 3.10 / 3.22 mS | 5.30 / 5.38 kΩ |
| `ECC82` (12AU7 / 12AU7A) | 250 V / −8.5 V | 10.5 / 10.48 mA | 2.20 / 2.26 mS | 7.70 / 7.71 kΩ |
| `ECC81` (12AT7) | 250 V / −2 V | 10.0 / 10.22 mA | 5.50 / 5.52 mS | 10.9 / 11.05 kΩ |
| `6SN7GT` | 250 V / −8 V | 9.00 / 9.01 mA | 2.60 / 2.66 mS | 7.70 / 7.69 kΩ |
| `ECC88` (6DJ8 / 6922) | 90 V / −1.3 V | 15.0 / 14.86 mA | 12.5 / 12.59 mS | 2.64 / 2.67 kΩ |
| `300B` | 300 V / −61 V | 60.0 / 59.25 mA | 5.50 / 5.46 mS | 700 / 709 Ω |

![Plate characteristic families for all seven built-in triodes with orange markers at each typical datasheet operating point, plus the ECC83 transfer curve and positive-grid conduction at 250 V.](../figures/triode-curves-plot.svg)

For detailed `ECC83` plots (plate vs. grid voltage, constant-current contours,
load line and small-signal $g_m$/$r_p$/$\mu$), multi-voltage transfer curves,
cross-tube comparisons, and the animated HTML explorer, see
[Vacuum Tube Characteristics and Curves](tubes/vacuum-tube-characteristics.md) and
[vacuum-tubes-explorer.html](../interactive/vacuum-tubes-explorer.html).

Use the following parameters to tune a single section. For example,
`XA pa ga 0 ECC83 CGP=2p` increases grid-to-plate capacitance. In C# pass
a dictionary of parameter names and SPICE values as the last argument.

| Model | Plate-current coefficients | Grid current and capacitances |
| --- | --- | --- |
| `ECC83` | `MU=105.6 EX=1.356 KG1=1381 KP=665 KVB=3288 VCT=0.421` | `IG1=500u CGK=1.6p CGP=1.6p CPK=0.33p` |
| `12BH7A` | `MU=20.2 EX=1.70 KG1=2500 KP=80 KVB=300 VCT=2.2` | `IG1=650u CGK=3.2p CGP=2.6p CPK=0.5p` |
| `ECC82` | `MU=20.5 EX=1.20 KG1=1075 KP=84.6 KVB=100 VCT=-0.29` | `IG1=500u CGK=1.6p CGP=1.5p CPK=0.4p` |
| `ECC81` | `MU=95 EX=1.66 KG1=720 KP=143 KVB=266 VCT=0.97` | `IG1=500u CGK=2.2p CGP=1.5p CPK=0.5p` |
| `6SN7GT` | `MU=21.2 EX=1.29 KG1=1345 KP=160 KVB=100 VCT=0.12` | `IG1=600u CGK=3.0p CGP=4.0p CPK=1.2p` |
| `ECC88` | `MU=43.8 EX=1.15 KG1=115 KP=124 KVB=1500 VCT=-0.27` | `IG1=800u CGK=3.3p CGP=1.4p CPK=1.8p` |
| `300B` | `MU=4.07 EX=1.23 KG1=573 KP=43.5 KVB=4000 VCT=-6.0` | `IG1=1m CGK=9.0p CGP=15p CPK=4.3p` |
| `KOREN_TRIODE` | `MU=100 EX=1.4 KG1=1060 KP=600 KVB=300 VCT=0` | `IG1=500u CGK=1.6p CGP=1.6p CPK=0.33p` |

For voltages in volts and currents in amperes, `KOREN_TRIODE` evaluates:

```text
x   = KP * (1/MU + (Vgk + VCT) * (KVB + Vpk²)^(-0.5))
sp  = ln(1 + exp(min(30, x))) + max(x - 30, 0)
Ip  = (2/KG1) * (max(Vpk, 0) * sp / KP)^EX
Ig  = IG1 * max(Vgk, 0)^1.5
```

How the updated triode formulation works in `SpiceSharpParser`:

- **Cathode-referenced helper node (`BX X K`):** The intermediate variable `x` is
  computed on an internal voltage source `BX X K` using the explicit reciprocal
  power `(KVB + Vpk²)^(-0.5)` rather than division by `sqrt(...)`. This keeps
  `SpiceSharpBehavioral` symbolic partial derivatives with respect to `Vpk`,
  `Vgk`, and moving cathodes (`K`) exact for `.AC` small-signal and Newton
  iterations.
- **Overflow-safe, tie-continuous softplus (`sp`):** For `x > 30`,
  `ln(1 + exp(x))` equals `x` to IEEE-754 double precision (`exp(-30) ≈ 9.4e-14`),
  so splicing at `30` prevents `exp(x)` overflow under heavy positive-grid
  overdrive. Placing the constant `30` **first** in `min(30, V(X,K))` ensures
  that at the exact tie `V(X,K) = 30`, `min` selects the active `V(X,K)` branch
  (derivative `1`) while `max(V(X,K) - 30, 0)` selects `0` (derivative `0`),
  preventing a zero-derivative Jacobian hole (`0 + 0 = 0`).
- **Reverse blocking, grid conduction, and DC connectivity:** `max(Vpk, 0)`
  blocks reverse plate current when `Vpk <= 0`. `IG1 * max(Vgk, 0)^1.5` models
  smooth positive-grid current onset (`IG1` is the current at `+1 V` and can be
  set to `0`). `1 TΩ` resistors (`RPK`, `RGK`) provide DC paths in deep cutoff,
  and `CGK`, `CGP`, `CPK` model fixed interelectrode capacitances (add socket
  and wiring capacitance separately).
- **Wrapper presets, `.STEP PARAM`, and multiplicity:** Each named triode
  (`ECC83`, `300B`, etc.) wraps `KOREN_TRIODE` via caller-scoped instance
  parameters, so parameter overrides, expressions (such as `KG1={KG1*2}`),
  `.STEP PARAM` sweeps, and parallel multipliers (`M=2`) propagate cleanly into
  the inner core. `MU` is a fitted Koren coefficient (the local amplification
  factor varies with bias), and the model omits heater behavior, section-to-section
  coupling, noise, aging, and thermal limits.

### Vacuum pentodes and beam tetrodes

> **New to pentodes?** Read the illustrated
> [How Pentodes Work — Beginner's Visual & Animated Guide](tubes/pentode-junior-guide.md)
> or open the offline [Animated Pentode Junior Lab](../interactive/pentode-junior-animation.html)
> to watch live electron flow through `G1`, `G2`, and `G3` and compare Pentode,
> Ultra-Linear, and Triode-strapped wiring.

Power pentodes (`EL84`, `EL34`) and beam power tetrodes (`6L6GC`, `6V6GT`,
`KT88`) expose four pins in **plate, screen grid, control grid, cathode**
order (`P, G2, G1, K`), matching LTspice's built-in `tetrode` symbol.
Suppressor grids or beam-forming plates are tied internally to the cathode.
All control voltages are relative to the cathode.

To wire a tube in triode-connected mode, connect `G2` to `P` (directly or
through a stopper resistor). In ultra-linear mode, connect `G2` to a tap on
the output transformer primary.

```spice
Pentode bias check
.INCLUDE "standard-analog.lib"
VP p 0 250
VS s 0 250
VG g 0 -13.5
X1 p s g 0 EL34
.OP
.SAVE I(VP) I(VS)
.END
```

Expect about −99.3 mA through `VP` and −14.79 mA through `VS`. In C#, add
power tubes with the matching helpers:

```csharp
analog.AddEl84(circuit, "X1", "p", "s", "g", "0");
analog.AddEl34(circuit, "X2", "p2", "s2", "g2", "0");
analog.Add6L6Gc(circuit, "X3", "p3", "s3", "g3", "0");
analog.Add6V6Gt(circuit, "X4", "p4", "s4", "g4", "0");
analog.AddKt88(circuit, "X5", "p5", "s5", "g5", "0");
```

The [single-ended EL84 amplifier example](../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir)
RC-couples an ECC83 voltage amplifier into a parafeed Class A1 EL84 stage
driving an 8 Ω speaker through a 5.2 kΩ : 8 Ω output transformer. The DC
operating point places the ECC83 plate at 171.1 V, the EL84 plate-to-cathode
voltage at 249.9 V, the cathode at 7.28 V and the idle plate current at
48.4 mA. At 1 kHz the stage delivers a speaker gain of 52.43 V/V and
5.15 V peak-to-peak across 8 Ω from a 100 mV peak-to-peak input.

![AC speaker gain and 1 kHz transient waveform across the 8 Ω load of the single-ended ECC83 and EL84 amplifier. Gain reaches 52.43 V/V at 1 kHz, delivering 5.15 V peak-to-peak from a 100 mV peak-to-peak input.](../figures/tube-ecc83-el84-plot.svg)

#### Pentode model and accuracy

All five power tubes share `KOREN_PENTODE`, which adapts Norman Koren's
pentode equations with a low-screen-voltage contact-potential roll-off, an
overflow-safe and tie-continuous softplus transition, and non-singular
denominators (see [How the Koren tube model works](#how-the-koren-tube-model-works)
for a plain-English walkthrough):

```text
x   = KP * (1/MU + Vg1k * (1 + Vg2k²)^(-0.5) + VCT * Vg2k * (1 + KVB² + Vg2k²)^(-1))
sp  = ln(1 + exp(min(30, x))) + max(x - 30, 0)
E1  = max(Vg2k, 0) * sp / KP
Ip  = (2/KG1) * max(E1, 0)^EX * atan(max(Vpk, 0) / KVB)
Ig2 = (1/KG2) * max(E1, 0)^EX
Ig1 = IG1 * max(Vg1k, 0)^1.5
```

How the updated pentode formulation works:

- **Split screen-voltage terms for `Vg1k` and `VCT`:** In textbook Koren
  pentode equations, `(Vg1k + VCT) / Vg2k` diverges as `Vg2k -> 0`. Replacing
  the denominator with `sqrt(1 + Vg2k²)` alone prevents division by zero, but
  makes `VCT / sqrt(1 + Vg2k²)` dominate `1/MU` and `Vg1k` at low screen
  voltages (`0.5–15 V`) — causing spurious below-cutoff conduction when
  `VCT > 0` (`EL34`, `6L6GC`) and a zero-bias dead zone when `VCT < 0`
  (`6V6GT`, `EL84`). Splitting the contact potential into
  `VCT * Vg2k / (1 + KVB² + Vg2k²)` solves both:
  - At normal screen supplies (`Vg2k >> KVB`, e.g. `180–400 V`),
    `Vg2k / (1 + KVB² + Vg2k²) -> 1 / Vg2k`, preserving Koren's bias shift and
    keeping all five power tubes within `≤ 1.8%` of their 250 V datasheet specs.
  - As `Vg2k -> 0+`, the `VCT` term rolls off smoothly as `O(Vg2k) -> 0` while
    `1 + KVB² + Vg2k²` remains strictly positive even if `KVB = 0`. Negative
    `Vg1k` therefore stays cleanly cut off at low `Vg2k`, and `Vg1k = 0`
    conducts smoothly and monotonically down to `0+ V` with no dead zone.
- **Helper stages and tie-continuous softplus (`BX`, `BE1`):** `BX X K` uses
  separate reciprocal powers (`**(-0.5)` and `**(-1)`) and `BE1 E1 K` uses
  `min(30, V(X,K))` + `max(V(X,K) - 30, 0)` so `SpiceSharpBehavioral` computes
  exact, continuous `.AC` and Newton derivatives with respect to `Vg1k`, `Vg2k`,
  and `Vpk` across `X = 30`, overdrive, and triode-strapped (`G2 = P`) or
  ultra-linear operation.
- **Plate knee, screen current, and leakage:** `atan(max(Vpk, 0) / KVB)` shapes
  the pentode knee and plate resistance `rp` while blocking reverse plate
  current for `Vpk <= 0`. `BSCREEN` scales with `E1^EX / KG2`, `BGRID` models
  positive control-grid loading (`IG1 * max(Vg1k, 0)^1.5`), and `1 TΩ`
  resistors (`RPK`, `RG2K`, `RG1K`) preserve DC connectivity in cutoff.
  Overriding parameters on wrapped presets (`EL34`, `EL84`, etc.), `.STEP PARAM`
  sweeps, and parallel multiplicity (`M=2`) propagate cleanly into
  `KOREN_PENTODE`.

The table compares typical manufacturer datasheet values (Mullard/Philips,
RCA and GEC) with simulated values at `Va = Vg2 = 250 V`.

| Tube (equivalents) | Grid bias | Plate current, typical / model | Screen current, typical / model | Transconductance, typical / model | Plate resistance, typical / model |
| --- | ---: | ---: | ---: | ---: | ---: |
| `EL84` (6BQ5) | −7.3 V | 48.0 / 48.21 mA | 5.50 / 5.53 mA | 11.3 / 11.32 mS | 38.0 / 37.8 kΩ |
| `EL34` (6CA7) | −13.5 V | 100 / 99.29 mA | 14.9 / 14.79 mA | 11.0 / 10.99 mS | 15.0 / 15.1 kΩ |
| `6L6GC` | −14 V | 72.0 / 71.77 mA | 5.00 / 4.94 mA | 6.00 / 5.89 mS | 22.5 / 22.8 kΩ |
| `6V6GT` | −12.5 V | 45.0 / 45.69 mA | 4.50 / 4.53 mA | 4.10 / 4.09 mS | 50.0 / 49.7 kΩ |
| `KT88` (6550) | −15 V | 140 / 140.2 mA | 3.00 / 3.01 mA | 11.5 / 11.51 mS | 12.0 / 12.0 kΩ |

![Plate characteristic families at a 250 V screen supply for all five built-in power pentodes and beam tetrodes with orange markers at each datasheet operating point, plus a pentode versus triode-strapped comparison for the EL34.](../figures/pentode-curves-plot.svg)

| Model | Plate and screen coefficients | Grid current and capacitances |
| --- | --- | --- |
| `EL84` | `MU=19.1 EX=1.328 KG1=567 KG2=1795 KP=238 KVB=49 VCT=-0.17` | `IG1=1m CGK=10.8p CGP=0.5p CPK=6.5p` |
| `EL34` | `MU=10.8 EX=1.296 KG1=650 KG2=1629 KP=114 KVB=58.9 VCT=2.1` | `IG1=1.5m CGK=15p CGP=1.1p CPK=8p` |
| `6L6GC` | `MU=8.0 EX=1.60 KG1=4368 KG2=23405 KP=85 KVB=54.3 VCT=2.31` | `IG1=1.5m CGK=10p CGP=0.6p CPK=6.5p` |
| `6V6GT` | `MU=9.0 EX=1.266 KG1=1757 KG2=6279 KP=92 KVB=39.9 VCT=-1.26` | `IG1=1m CGK=9p CGP=0.7p CPK=7.5p` |
| `KT88` | `MU=8.0 EX=1.345 KG1=832 KG2=14244 KP=89 KVB=52.9 VCT=0.08` | `IG1=2m CGK=16p CGP=1.2p CPK=12p` |
| `KOREN_PENTODE` | `MU=10.8 EX=1.296 KG1=650 KG2=1629 KP=114 KVB=58.9 VCT=2.1` | `IG1=1m CGK=15p CGP=1.1p CPK=8p` |

**Model boundaries:** As in Koren's standard pentode formulation, screen
current `Ig2` depends on `Vg2k` and `Vg1k` and does not surge when `Vpk` drops
below the plate knee; `KVB` governs both knee sharpness and high-voltage plate
slope via `atan(Vpk / KVB)`; and `KOREN_PENTODE` models `CGK`, `CGP`, and `CPK`
without separate `C(G1,G2)` or `C(P,G2)` capacitances (so triode-strapped
Miller capacitance stays at `CGP` unless external `G1–G2` capacitance is
added). Secondary-emission kinks, heater behavior, tube noise, aging, and
thermal limits are omitted.

### How the Koren tube model works

> **New to vacuum-tube models?** For a full visual, beginner-friendly tutorial
> with a 60-second dictionary, amplifier story plot, 12-tube map, Softplus and
> parameter-knob plots, C# quickstart, and runnable starter experiments, read
> the [Beginner's Visual Guide to the Koren Vacuum-Tube Model](tubes/koren-tube-model-guide.md)
> or drag live knobs in the offline
> [Koren Junior Interactive Playground](../interactive/koren-junior-playground.html).

The formulas in [`standard-analog.lib`](../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib)
look intimidating at first glance, but the idea underneath is only a few simple
steps.

#### 1. Start with the 1930s textbook tube

Think of a vacuum triode as an electron faucet from the hot **cathode (`K`)**
to the positive **plate (`P`)**, with a wire-mesh **grid (`G`)** sitting very
close to the cathode:

- Raising the plate voltage (`Vpk`) **pulls** electrons across.
- Making the grid negative (`Vgk < 0`) **pushes** electrons back.
- Because the grid is much closer to the cathode than the plate is, `1 V` on the
  grid has **`MU` times more leverage** than `1 V` on the plate (for an
  `ECC83`, `MU ≈ 100`, so `−1 V` on the grid offsets `+100 V` on the plate).

The classic 1930s Child–Langmuir equation captures this in two lines:

```text
E1 = Vpk / MU + Vgk        (effective control voltage)
Ip = k * max(E1, 0)^1.5    (plate current)
```

That two-line model gets the basic physics right, but it has two problems in
SPICE: `max(E1, 0)` slams into a **sharp corner** at cutoff (real tubes curve
smoothly to zero, and Newton solvers struggle with sudden slope jumps), and
real tubes bend more gently at low plate voltage with exponents other than
exactly `1.5`.

#### 2. How `KOREN_TRIODE` smooths it (3 steps)

Norman Koren kept the same structure (`E1` → power law → `Ip`) and only changed
how `E1` is computed so the cutoff corner is smooth and matches real datasheets:

1. **Compute an "ON / OFF score" `x` (`BX X K`):**
   Take `Vpk / MU + Vgk`, factor out `Vpk` to get `Vpk * (1/MU + Vgk / Vpk)`,
   and make three small tweaks inside the parentheses:
   - Add a tiny voltage offset `VCT` to `Vgk` ("contact potential") to slide
     the whole curve family slightly left or right.
   - Replace `Vpk` in the denominator with `sqrt(KVB + Vpk²)` so it never
     divides by zero at `Vpk = 0` and gently bends the low-voltage curves.
   - Multiply by `KP`, a cutoff-sharpness knob.

   This gives `x = KP * (1/MU + (Vgk + VCT) / sqrt(KVB + Vpk²))`.
   Big positive `x` means **clearly ON**; `x ≈ 0` is the **cutoff knee**;
   negative `x` means **OFF**.

2. **Round the cutoff corner with Softplus (`ln(1 + exp(x))`):**
   The function `sp(x) = ln(1 + exp(x))` is simply a smooth version of
   `max(x, 0)`:
   - For large positive `x`, `sp(x) ≈ x`.
   - At `x = 0`, `sp(0) = 0.693` (rounded corner instead of a hard brick wall).
   - For negative `x`, `sp(x)` fades smoothly toward `0` and never goes negative.

   Multiplying back by `Vpk / KP` gives `E1 = (Vpk / KP) * sp(x)`. When the
   tube is clearly ON, `sp(x) ≈ x`, so the two `KP`s cancel and `E1` reduces
   right back to the textbook `Vpk / MU + Vgk + VCT`. That means `KP` barely
   changes the ON region — it mainly controls how sharp or soft the cutoff bend
   is.

3. **Turn `E1` into current (`BPLATE`), plus grid diode and capacitances:**
   - `Ip = (2 / KG1) * E1^EX`, with `max(Vpk, 0)` so current never flows
     backwards when `Vpk <= 0`. Larger `KG1` means **less** current (the `2`
     is kept from Koren's original `PWR + PWRS` SPICE syntax so published `KG1`
     values drop straight in).
   - `BGRID` models the grid acting like a small diode (`IG1 * Vgk^1.5`) only
     when driven positive (`Vgk > 0`).
   - `RPK` and `RGK` (`1 TΩ`) prevent floating-node errors when the tube is cut
     off, and `CGK`, `CGP`, `CPK` are the physical metal-to-metal capacitances.

#### 3. Concrete numbers: tracing `ECC83` by hand

Using `ECC83` (`MU=105.6`, `EX=1.356`, `KG1=1381`, `KP=665`, `KVB=3288`,
`VCT=0.421`) at its datasheet operating point `Vpk = 250 V`, `Vgk = −2 V`:

1. `sqrt(3288 + 250²) = 256.5 V` (just a slightly softened `250 V`).
2. `x = 665 * (1/105.6 + (−2 + 0.421) / 256.5) = +2.20` (positive → ON).
3. `sp = ln(1 + exp(2.20)) = 2.31` (just above `2.20`).
4. `E1 = 250 * 2.31 / 665 = 0.868 V` (close to the textbook `250/105.6 − 2 + 0.421 = 0.788 V`, slightly smoothed).
5. `Ip = (2 / 1381) * 0.868^1.356 = 1.195 mA` (Philips datasheet: `1.20 mA`).

Push the grid down to `Vgk = −4 V` and `x` drops to `−2.98`, `sp` shrinks to
`0.0495`, `E1 = 0.0186 V`, and `Ip = 6.5 µA` — a smooth cutoff tail instead of
a sudden zero.

#### 4. How `KOREN_PENTODE` adds a screen grid (2 extra ideas)

A pentode adds a **screen grid (`G2`)** held at a steady positive voltage (such
as `+250 V`) between the control grid (`G1`) and the plate (`P`):

1. **The screen replaces the plate as the electron accelerator:** Because `G2`
   shields the cathode from the plate, `BX` and `BE1` use `Vg2k` instead of
   `Vpk`. (This is why wiring `G2` to `P` automatically turns a pentode into a
   triode.) The contact potential `VCT` is split into
   `VCT * Vg2k / (1 + KVB² + Vg2k²)` so it matches `VCT / Vg2k` at normal
   screen voltages (`180–400 V`) and smoothly fades to `0` near `Vg2k = 0 V`.
2. **The plate collects electrons through an `atan` knee, and the screen takes
   a fixed slice:**
   - `BPLATE` multiplies `(2 / KG1) * E1^EX` by `atan(Vpk / KVB)`. When
     `Vpk >> KVB`, `atan(...)` flattens near `π/2 ≈ 1.57`, giving the flat,
     high-resistance pentode curves. When `Vpk` drops below `KVB` (the knee),
     `atan` drops smoothly toward `0`.
   - `BSCREEN` intercepts `(1 / KG2) * E1^EX` of the stream.

For `EL34` at `Vpk = 250 V`, `Vg2k = 250 V`, `Vg1k = −13.5 V`: `x = +5.31`,
`E1 = 11.65 V`, `atan(250 / 58.9) = 1.339` (~85% of the `π/2` ceiling), giving
`Ip = 99.3 mA` and `Ig2 = 14.8 mA` (Mullard datasheet: `100 mA` and `14.9 mA`).

#### 5. Why the SPICE netlist has a few extra tricks

Two expressions in `standard-analog.lib` exist purely to keep SPICE
numerically bulletproof:

- `**(-0.5)` instead of `/ sqrt(...)`: keeps `SpiceSharpBehavioral`'s symbolic
  partial derivatives exact for `.AC` analysis and Newton convergence.
- `ln(1 + exp(min(30, x))) + max(x - 30, 0)`: prevents `exp(x)` from
  overflowing to `Infinity` under heavy positive-grid overdrive. Above `x = 30`,
  `ln(1 + exp(x))` already equals `x` to 13+ digits, so it switches to a
  straight line; placing `30` first in `min(30, x)` keeps the derivative equal
  to `1` even right on the `x = 30` boundary.

#### 6. Parameter cheat sheet

| Parameter | Plain-English meaning | Effect of increasing it |
| --- | --- | --- |
| `MU` | Grid leverage (amplification factor) | More voltage gain; smaller grid swing needed for the same plate change |
| `KG1` | Overall plate-current divider | **Less** plate current across the whole graph |
| `KG2` | Screen-current divider *(pentode only)* | **Less** screen current |
| `EX` | Power-law exponent (near `1.5`) | Steeper curve rise as effective voltage increases |
| `KP` | Cutoff-knee sharpness | Sharper cutoff bend (smaller `KP` = softer, longer cutoff tail) |
| `KVB` | Low-voltage curve bend / pentode knee | Triode: softer low-`Vpk` curves; pentode: higher knee voltage and lower plate resistance `rp` |
| `VCT` | Small grid-voltage offset (contact potential) | Shifts curves slightly more ON (`VCT > 0`) or more OFF (`VCT < 0`) |
| `IG1` | Positive-grid diode current at `Vgk = +1 V` | More grid current when overdriven (`Vgk > 0`); `0` disables it |
| `CGK`, `CGP`, `CPK` | Physical interelectrode capacitances | Lower high-frequency bandwidth (especially `CGP` via Miller effect) |

## Parameters and Defaults

For tube parameters see [Triode model and accuracy](#triode-model-and-accuracy)
and [Pentode model and accuracy](#pentode-model-and-accuracy).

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
