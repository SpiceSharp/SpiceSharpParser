# Complementary BJT Class AB Audio Power Amplifier

This circuit is a `±15 V` split-rail, output-transformerless (OTL) complementary
Class AB audio power stage driving an `8 Ω` loudspeaker load. Two silicon bias
diodes (`D1`, `D2`) hold the NPN (`Q1`) and PNP (`Q2`) output emitter followers
lightly conducting at idle (`99.2 mA`) so the classic Class B crossover dead
zone disappears while zero DC offset appears across the voice coil.

| Property | Value |
| --- | --- |
| Requires | `SpiceSharp-Parser` |
| Dialect | Portable-style SPICE |
| Analyses | OP, AC, TRAN, FOUR |
| Difficulty | Medium |
| Verified with | SpiceSharpParser repository tests |

## Design Targets

| Target | Value |
| --- | ---: |
| Supply rails | `±15 V` split DC supply |
| Load impedance | `8 Ω` loudspeaker |
| Nominal input | `6 V` peak at `1 kHz` (`47 Ω` source) |
| Quiescent idle current | `80 to 120 mA` (Class AB) |
| Speaker DC offset | Within `±10 mV` |
| Audio passband | Flat `20 Hz` to `20 kHz` |
| Distortion at `1 kHz` | Below `0.5%` THD |

## Schematic

![Complementary BJT Class AB audio power amplifier schematic](schematic.svg)

All 13 netlist components and node names match
[`bjt-class-ab-audio-amplifier.cir`](bjt-class-ab-audio-amplifier.cir). `RBIAS1`,
`D1`, `D2`, and `RBIAS2` establish the `±0.75 V` base bias spread across `Q1`
and `Q2`, while `RE1` and `RE2` (`0.33 Ω`) provide local emitter ballast
stabilization.

## Runnable Netlist

The complete netlist is in
[`bjt-class-ab-audio-amplifier.cir`](bjt-class-ab-audio-amplifier.cir). Its
output core is:

```spice
RBIAS1 vcc b_top 330
D1 b_top input DBIAS
D2 input b_bot DBIAS
RBIAS2 b_bot vee 330
Q1 vcc b_top e_n QPOWER_N
Q2 vee b_bot e_p QPOWER_P
RE1 e_n speaker 0.33
RE2 speaker e_p 0.33
RLOAD speaker 0 8
```

## How It Works

`Q1` (NPN) pushes current from `+15 V` into the `8 Ω` speaker during positive
half-cycles, and `Q2` (PNP) pulls current from the speaker down to `−15 V`
during negative half-cycles. Without bias diodes, both transistors stay off
between `−0.65 V` and `+0.65 V`, creating harsh Class B crossover distortion.

Placing two matched silicon diodes (`D1`, `D2`) between the bases pre-opens
both base-emitter junctions by roughly `1.50 V` total (`+0.748 V` and
`−0.748 V`). Because the upper and lower halves are symmetric across `±15 V`,
the resting speaker voltage balances at `0.000 V` with no bulky output coupling
capacitor or output transformer required.

## Design Calculations

The quiescent bias-string current through `RBIAS1` and `RBIAS2` is:

$$
I_{\text{bias}} = \frac{15\text{ V} - 0.75\text{ V}}{330\ \Omega} \approx 43.2\text{ mA}
$$

At `43 mA`, `D1` and `D2` develop `±0.748 V`, setting `I_q ≈ 99.2 mA` through
the `0.33 Ω` emitter ballast resistors (`32.7 mV` quiescent drop per resistor).

The AC input divider formed by `RS = 47 Ω` against `RBIAS1 || RBIAS2 = 165 Ω`
(in parallel with the reflected emitter load `β · (8 + 0.33) ≈ 1 kΩ`) predicts:

$$
A_v \approx \frac{141\ \Omega}{47\ \Omega + 141\ \Omega} \times \frac{8\ \Omega}{8\ \Omega + 0.33\ \Omega + r_e} \approx 0.72\text{ V/V}
$$

With a `6 V` peak input, the output swings `±4.29 V` (`8.58 Vpp`, `3.04 Vrms`),
delivering `P = V_{\text{rms}}^2 / 8\ \Omega \approx 1.16\text{ W}` into `8 Ω`.

## Simulation Setup

`.OP` checks quiescent idle current, base bias voltages, and speaker DC offset.
`.AC` sweeps `10 Hz` to `1 MHz` (`40` points/decade) with a `1 V` small-signal
source to verify flatness across the audio band. `.TRAN` runs `10 ms` of a
`6 V` peak `1 kHz` sine with a `2 µs` maximum timestep, measuring settled
peak-to-peak, RMS, and DC average from `6 ms` to `10 ms`. `.FOUR 1k V(speaker)`
computes harmonic distortion through the ninth harmonic.

![Verified Class AB BJT amplifier response summary](response.svg)

## Verified Measurements

| Measurement | Expected range | Verified result |
| --- | ---: | ---: |
| Quiescent idle current (`idle_current`) | 80 to 120 mA | 99.15 mA |
| Speaker DC offset (`dc_offset`) | −10 to +10 mV | 0.000 mV |
| Top base bias (`top_bias`) | 0.70 to 0.80 V | 0.748 V |
| Bottom base bias (`bot_bias`) | −0.80 to −0.70 V | −0.748 V |
| Gain at 20 Hz (`gain_20hz`) | 0.70 to 0.76 V/V | 0.723 V/V |
| Gain at 1 kHz (`gain_1khz`) | 0.70 to 0.76 V/V | 0.723 V/V |
| Gain at 20 kHz (`gain_20khz`) | 0.70 to 0.76 V/V | 0.723 V/V |
| Speaker peak-to-peak (`speaker_pp`) | 8.2 to 9.0 V | 8.585 V |
| Speaker RMS (`speaker_rms`) | 2.9 to 3.2 V | 3.040 V |
| Speaker DC average (`speaker_avg`) | −10 to +10 mV | 0.000 mV |

The `.FOUR` harmonic analysis verifies **0.205% THD** at `1 kHz`, well below
the `0.5%` target.

## Experiments

- **Observe Class B crossover distortion:** Replace `D1` and `D2` with short
  wires (`b_top` and `b_bot` tied directly to `input`) and re-run `.FOUR` to
  watch THD jump above `3%`.
- **Replace `RBIAS1`/`RBIAS2` with current sources or a `V_be` multiplier:**
  Reducing driver loading raises midband voltage gain toward `0.94 V/V` and
  lets you dial `I_q` smoothly between `20 mA` and `100 mA`.
- **Test a reactive loudspeaker load:** Replace `RLOAD` with a `6.4 Ω + 0.5 mH`
  voice-coil model and inspect high-frequency phase margin.

## Model Boundary

This recipe models an open-loop complementary output stage using matched
idealized NPN/PNP power models (`BF = 120`) at constant room temperature
(`27 °C`). Real hardware requires thermally coupling `D1`/`D2` (or a `V_be`
multiplier transistor) onto the output heatsink to prevent thermal runaway,
adding a voltage-gain preamp stage and global negative feedback loop, and
sizing power-supply rails and heatsinks for peak dissipation.

## Running and Testing

Run the automated cookbook verification test from the repository root:

```powershell
dotnet test src\SpiceSharpParser.Tests\SpiceSharpParser.Tests.csproj --filter "FullyQualifiedName~CircuitCookbookTests"
```
