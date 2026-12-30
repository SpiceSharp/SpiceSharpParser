# Dual-ECC83 Passive RIAA Vinyl Phono Preamplifier

This circuit is a two-stage `ECC83` (`12AX7`) vacuum-tube Moving-Magnet (MM)
vinyl phono preamplifier using a precision four-part passive RIAA equalization
network between stages. On a 270 V supply, it lifts a standard 5 mV peak MM
phono cartridge to 0.882 V peak-to-peak line level (88.15 V/V or 38.90 dB at
1 kHz), tracks the official 1954 RIAA curve (`3180 / 318 / 75 µs`) within
±0.19 dB across the entire 20 Hz to 20 kHz audio band, and holds 1 kHz harmonic
distortion to 0.0192% THD using local cathode feedback in Stage 2.

| Property | Value |
| --- | --- |
| Requires | `SpiceSharpParser.CustomComponents` (`standard-analog.lib`) |
| Dialect | Portable SPICE with `.INCLUDE` |
| Analyses | OP, AC, TRAN, FOUR |
| Difficulty | Intermediate |
| Tubes | `ECC83` (×2) |
| Verified with | SpiceSharpParser 3.4.x repository tests |
| External cross-check | Official 1954 RIAA (`3180 / 318 / 75 µs`) Lipshitz network equations |

## Design Targets

| Target | Value |
| --- | ---: |
| Supply (`B+`) | 270 V |
| Cartridge input impedance (`RIN`) | 47 kΩ (standard MM load) |
| Nominal MM input | 5 mV peak at 1 kHz |
| `ECC83` plate dissipation per half | ≤ 0.25 W (1.2 W datasheet max) |
| 1 kHz closed-band voltage gain | 80 to 100 V/V (~38–40 dB) |
| RIAA tracking accuracy (20 Hz–20 kHz) | Within ±0.25 dB of ideal 1954 curve |
| Settled 1 kHz line swing (`out_pp`) | 0.80 to 0.95 V p-p into 100 kΩ |
| 1 kHz THD at 5 mV peak input | Below 0.1 percent |

## Schematic

![Dual-ECC83 passive RIAA vinyl phono preamplifier schematic](schematic.svg)

Every displayed component ID and electrical node matches
[`tube-riaa-phono-preamp.cir`](tube-riaa-phono-preamp.cir). The teal passive
RIAA network (`R1`, `R2`, `C1`, `C2`) sits directly between Stage 1 coupling
capacitor `CC1` and Stage 2 grid `g2`, eliminating feedback-loop stability
compromises while Stage 2's unbypassed `RK2` provides linear local feedback.

## Runnable Netlist

The complete circuit is in
[`tube-riaa-phono-preamp.cir`](tube-riaa-phono-preamp.cir). The active tube
stages and passive RIAA filter are:

```spice
* Stage 1: ECC83 low-noise input stage (full cathode bypass for flat deep bass)
RP1 bplus p1 100k
RK1 k1 0 1.5k
CK1 k1 0 100u
X1 p1 in1 k1 ECC83

* Precision 4-part passive RIAA equalization network (3180 us / 318 us / 75 us)
CC1 p1 riaa_in 1u
R1 riaa_in g2 249k
R2 g2 riaa_mid 31.6k
C1 riaa_mid 0 10n
C2 g2 0 3.3n
RG2 g2 0 1Meg

* Stage 2: ECC83 recovery stage with local cathode feedback (unbypassed RK2)
RP2 bplus p2 100k
RK2 k2 0 1.5k
X2 p2 g2 k2 ECC83
```

The checked-in file includes `standard-analog.lib`, the 47 kΩ cartridge load
(`RIN`), line output coupling (`CC2 = 1 µF`, `RLOAD = 100 kΩ`), and all `.OP`,
`.AC`, `.TRAN`, `.MEAS`, `.FOUR`, `.SAVE`, and `.PLOT` directives.

## How It Works

1. **MM cartridge interface (`RS`, `RIN`):** Standard Moving-Magnet cartridges
   are tuned for a `47 kΩ` resistive termination (`RIN`). `RS = 1 kΩ` models
   cartridge winding resistance and RF grid stopping.
2. **Stage 1 (`X1`, `ECC83`):** Self-biased at `Vp1 = 175.9 V`, `Vk1 = 1.41 V`,
   `Ip1 = 0.94 mA` (`0.16 W` plate heat). A generous `CK1 = 100 µF` cathode
   bypass capacitor places the cathode pole near `1 Hz`, preserving full `+19.3 dB`
   deep-bass boost down to `20 Hz`. Stage 1 delivers `~60×` raw voltage gain
   with an effective output resistance $R_{\text{out1}} = r_p \parallel R_{P1}
   \approx 38.3\text{ k}\Omega$.
3. **Four-part passive RIAA equalizer (`R1`, `R2`, `C1`, `C2`):** Vinyl discs
   are cut with bass attenuated by `−20 dB` (so the stylus stays in the groove)
   and treble boosted by `+20 dB` (to push music above surface noise). The
   shunt-series RC network applies the exact inverse (`3180 µs`, `318 µs`, and
   `75 µs` time constants), attenuating 1 kHz by `~22 dB` while leaving full
   headroom for 20 Hz bass.
4. **Stage 2 (`X2`, `ECC83` with local feedback):** Leaving `RK2 = 1.5 kΩ`
   unbypassed introduces `~6 dB` of local cathode negative feedback. That trims
   total 1 kHz phono gain neatly to `88.2 V/V` (`38.9 dB`), reduces Stage 2's
   Miller input capacitance so `C2 = 3.3 nF` tracks 20 kHz accurately, and
   pushes 1 kHz THD down to `0.0192%`.

## Design Calculations

### Exact passive RIAA network equations (including `R_out1` and `RG2`)

Let $R_s = R_{\text{out1}} + R_1$ be the total series driving resistance feeding
the shunt RIAA branches, and let $R_p = R_s \parallel R_{G2}$ be the equivalent
parallel resistance loading `C1` and `C2`. Matching the network transfer
function directly to the 1954 RIAA standard ($T_1 = 3180\ \mu\text{s}$,
$T_2 = 318\ \mu\text{s}$, $T_3 = 75\ \mu\text{s}$):

$$
H_{\text{RIAA}}(s) = \frac{1 + s T_2}{(1 + s T_1)(1 + s T_3)}
= \frac{1 + s R_2 C_1}{1 + s\bigl(R_p(C_1 + C_2) + R_2 C_1\bigr) + s^2(R_p R_2 C_1 C_2)}
$$

Equating coefficients yields three exact closed-form identities:

$$
R_2 C_1 = T_2 = 318\ \mu\text{s}, \qquad
R_p C_{2,\text{tot}} = \frac{T_1 T_3}{T_2} = 750\ \mu\text{s}, \qquad
R_p C_1 = T_1 + T_3 - T_2 - 750\ \mu\text{s} = 2187\ \mu\text{s}
$$

Choosing a standard **`C1 = 10 nF`** film capacitor sets:
- $R_2 = 318\ \mu\text{s} / 10\text{ nF} = 31.8\text{ k}\Omega \rightarrow$ **`31.6 kΩ`** (standard E96 1%).
- $R_p = 2187\ \mu\text{s} / 10\text{ nF} = 218.7\text{ k}\Omega$. With $R_{G2} = 1\text{ M}\Omega$, we need $R_s = 280.0\text{ k}\Omega$. Subtracting Stage 1's output impedance $R_{\text{out1}} \approx 38.3\text{ k}\Omega$ gives $R_1 \approx 242\text{ k}\Omega \rightarrow$ **`249 kΩ`** (standard E96 1%, compensating `CC1`'s tiny low-end phase shift).
- $C_{2,\text{tot}} = 750\ \mu\text{s} / 223\text{ k}\Omega = 3.36\text{ nF}$. Subtracting Stage 2's unbypassed `~45 pF` Miller capacitance leaves **`C2 = 3.3 nF`** (standard E12!).

### Quiescent bias and plate dissipation

Both `ECC83` stages share identical DC resistors (`RP = 100 kΩ`, `RK = 1.5 kΩ`
on `270 V B+`), idling at `Vp = 175.88 V`, `Vk = 1.41 V`, and `Ip = 0.941 mA`:

$$
P_a = (V_p - V_k) \times I_p = 174.47\text{ V} \times 0.941\text{ mA} = 0.164\text{ W}
$$

That is only `13.7%` of `ECC83`'s `1.2 W` maximum plate dissipation rating.

## Simulation Setup

`.OP` verifies every quiescent DC node and plate current. `.AC` sweeps 10 Hz
to 100 kHz at 40 points per decade with a 1 V AC source and measures exact
gains at eight RIAA checkpoints (`20, 50, 100, 500, 1000, 2122, 10000, 20000 Hz`).
`.TRAN` runs 20 cycles at 1 kHz (`2 µs` maximum step) at the nominal `5 mVpk`
MM cartridge level and measures settled output swing over the last four cycles
(`16 ms` to `20 ms`). `.FOUR 1k V(out)` evaluates harmonics `H2`–`H9` and THD.

![Verified dual-ECC83 passive RIAA phono preamplifier response](response.svg)

## Verified Measurements

| Measurement | Expected range | Verified result |
| --- | ---: | ---: |
| Stage 1 plate bias (`stage1_plate_bias`) | 165 to 188 V | 175.88 V |
| Stage 1 cathode bias (`stage1_cathode_bias`) | 1.30 to 1.55 V | 1.41 V |
| Stage 1 plate current (`stage1_plate_current`) | 0.85 to 1.05 mA | 0.941 mA |
| Stage 2 plate bias (`stage2_plate_bias`) | 165 to 188 V | 175.88 V |
| Stage 2 cathode bias (`stage2_cathode_bias`) | 1.30 to 1.55 V | 1.41 V |
| Stage 2 plate current (`stage2_plate_current`) | 0.85 to 1.05 mA | 0.941 mA |
| Gain at 20 Hz (`gain_20hz`, ideal `+19.27 dB` rel) | 770 to 850 V/V | 809.62 V/V (`+19.26 dB`, `−0.01 dB` err) |
| Gain at 50 Hz (`gain_50hz`, ideal `+16.96 dB` rel) | 590 to 655 V/V | 621.06 V/V (`+16.96 dB`, `−0.00 dB` err) |
| Gain at 100 Hz (`gain_100hz`, ideal `+13.11 dB` rel) | 380 to 420 V/V | 398.08 V/V (`+13.09 dB`, `−0.02 dB` err) |
| Gain at 500 Hz (`gain_500hz`, ideal `+2.65 dB` rel) | 112 to 127 V/V | 119.41 V/V (`+2.64 dB`, `−0.02 dB` err) |
| Gain at 1 kHz (`gain_1khz`, `0 dB` ref) | 82 to 95 V/V | 88.15 V/V (`38.90 dB`) |
| Gain at 2122 Hz (`gain_2122hz`, ideal `−2.99 dB` rel) | 60 to 68 V/V | 63.85 V/V (`−2.80 dB`, `+0.19 dB` err) |
| Gain at 10 kHz (`gain_10khz`, ideal `−13.75 dB` rel) | 17.5 to 19.6 V/V | 18.49 V/V (`−13.57 dB`, `+0.19 dB` err) |
| Gain at 20 kHz (`gain_20khz`, ideal `−19.62 dB` rel) | 8.8 to 10.0 V/V | 9.40 V/V (`−19.45 dB`, `+0.18 dB` err) |
| Settled 1 kHz line swing (`out_pp`) | 0.84 to 0.92 V p-p | 0.882 V p-p |
| Settled output DC offset (`out_avg`) | −20 to +20 mV | −6.09 mV |

The `.FOUR 1k V(out)` analysis measures **0.0192% THD** at 0.882 V peak-to-peak
line output, with **H2 = 0.0191%** and **H3 = 0.0013%**.

## Experiments

- Add a `100 µF` bypass capacitor across `RK2` to boost 1 kHz gain from
  `38.9 dB` to `~45 dB` and observe how Stage 2's higher Miller capacitance
  pulls 20 kHz slightly downward.
- Change `C1` from `10 nF` to `15 nF` (`+50%`) or double `C2` to `6.8 nF` to
  reproduce the RIAA tolerance drift plots from
  [Lab 11: Vinyl Phono & RIAA Guide](../../../../src/docs/articles/tubes/tube-riaa-phono-junior-guide.md).
- Raise `VIN` from `5 mVpk` to `50 mVpk` (loud `+20 dB` vinyl groove transient)
  to verify overload headroom before Stage 1 or Stage 2 clips.
- Add `.WAVE "phono-out.wav" 16 44100 V(out)` (see
  [Hear Your Tubes with `.WAVE`](../../../../src/docs/articles/tubes/tube-audio-wave-lab.md))
  to listen directly to simulated RIAA equalization.

## Model Boundary

The Koren `ECC83` subcircuits omit thermal Johnson/shot noise, 50/60 Hz heater
hum, power-supply ripple, microphonics, cartridge coil inductance (`~500 mH`),
and real capacitor dielectric absorption. Use this recipe to verify DC biasing,
passive RIAA pole/zero placement, Miller loading, overload headroom, and
small-signal harmonic distortion.

## Running and Testing

Set up the [cookbook console program](../../../README.md#run-a-circuit)
once, then run this command from the repository root:

```powershell
dotnet run --project artifacts/CookbookDemo -- "$PWD/circuits/cookbook/custom-components/tube-riaa-phono-preamp/tube-riaa-phono-preamp.cir" --custom
```

This netlist uses portable SPICE `.INCLUDE` syntax, so it runs identically
with or without `--custom`. After editing this recipe, run the
[cookbook checks](../../../README.md#verify-the-cookbook).
