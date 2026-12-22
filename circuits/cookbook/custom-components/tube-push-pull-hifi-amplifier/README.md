# Balanced Push-Pull EL34 HiFi Amplifier

This circuit is a three-stage push-pull Class AB1 vacuum-tube HiFi power
amplifier driving an 8 Ω speaker load. An `ECC83` voltage amplifier feeds a
direct-coupled `ECC82` long-tailed-pair phase splitter, which drives a matched
pair of `EL34` power pentodes in parafeed push-pull. Global negative feedback
from the speaker terminal to the input cathode flattens the 20 Hz to 20 kHz
audio band within ±0.15 dB and holds 1 kHz harmonic distortion to 0.0565% at
5.23 W into 8 Ω (scaling cleanly past 12 W).

| Property | Value |
| --- | --- |
| Requires | `SpiceSharpParser.CustomComponents` (`standard-analog.lib`) |
| Dialect | Portable SPICE with `.INCLUDE` |
| Analyses | OP, AC, TRAN, FOUR |
| Difficulty | Advanced |
| Tubes | `ECC83`, `ECC82` (×2), `EL34` (×2) |
| Verified with | SpiceSharpParser 3.4.x repository tests |
| External cross-check | Operating points matched to Philips/Mullard datasheets |

## Design Targets

| Target | Value |
| --- | ---: |
| Supply (`B+`) | 360 V |
| Speaker load | 8 Ω |
| Output transformer impedance | 4.0 kΩ plate-to-plate : 8 Ω |
| Nominal input | 0.5 V peak at 1 kHz |
| `EL34` idle plate dissipation | ≤ 25 W per tube (~73 mA at 340 V) |
| Closed-loop voltage gain at 1 kHz | 17 to 20 V/V (~25 dB) |
| Audio band flatness (20 Hz–20 kHz) | Within ±0.3 dB |
| Full −3 dB bandwidth | Below 10 Hz to above 60 kHz |
| 1 kHz THD at 5 W (`0.5 Vpk` input) | Below 0.2 percent (H2 cancelled) |

## Schematic

![Balanced push-pull EL34 HiFi vacuum-tube amplifier schematic](schematic.svg)

Every displayed component ID and node matches
[`tube-push-pull-hifi-amplifier.cir`](tube-push-pull-hifi-amplifier.cir). The
parafeed chokes `LCH1`/`LCH2` carry DC plate current while `CC3A`/`CC3B`
couple pure AC push-pull signal into `LP1`/`LP2`/`LS`. The orange return loop
shows global negative feedback (`RFB`, `CFB`) from `speaker` back to `k1`.

## Runnable Netlist

The complete circuit is in
[`tube-push-pull-hifi-amplifier.cir`](tube-push-pull-hifi-amplifier.cir). The
three active tube stages are:

```spice
* Stage 1: ECC83 input + NFB cathode summing
RP1 bplus p1 220k
RK1 k1 0 1.2k
XPRE p1 in1 k1 ECC83

* Stage 2: Direct-coupled ECC82 long-tailed-pair phase splitter
RREF p1 g2b 470k
CREF g2b 0 1u
RTAIL kpi 0 22k
RP2A bplus pia 22k
RP2B bplus pib 23.5k
XPI1 pia p1 kpi ECC82
XPI2 pib g2b kpi ECC82

* Stage 3: Matched EL34 Class AB1 push-pull output stage
RSCR bplus screen 4.3k
CSCR screen 0 47u
RKOUT kout 0 100
CKOUT kout 0 220u
XOUT1 pa screen g3a kout EL34
XOUT2 pb screen g3b kout EL34
```

The checked-in file includes `standard-analog.lib`, the critically-damped
parafeed output transformer (`4.0 kΩ a-a : 8 Ω`), global negative feedback
(`RFB = 22 kΩ`, `CFB = 68 pF`), and all `.OP`, `.AC`, `.TRAN`, `.MEAS`,
`.FOUR`, `.SAVE`, and `.PLOT` directives.

## How It Works

1. **Input & feedback summing (`XPRE`, `ECC83`):** `VIN` drives the grid
   (`in1`) while speaker feedback returns to the unbypassed cathode (`k1`)
   through `RFB`. Comparing input at the grid against feedback at the cathode
   reduces closed-loop gain from 454 V/V open-loop to 18.34 V/V (~27.9 dB of
   global negative feedback).
2. **Direct-coupled phase splitter (`XPI1`/`XPI2`, `ECC82`):** `XPRE` plate
   (`p1`, 146.2 V DC) directly drives `XPI1` grid; `RREF`/`CREF` holds `XPI2`
   grid at the same DC potential while AC-grounding it. The 22 kΩ shared tail
   resistor `RTAIL` forces equal and opposite AC currents in `XPI1` and `XPI2`.
   Trimming `RP2B` slightly higher (`23.5 kΩ` vs. `22 kΩ`) compensates the
   finite tail impedance so `pia` and `pib` deliver balanced anti-phase drive
   to the output grids. Direct coupling also eliminates one low-frequency RC
   pole inside the global feedback loop.
3. **Matched `EL34` push-pull output (`XOUT1`/`XOUT2`):** Both `EL34`
   pentodes share cathode self-bias (`RKOUT = 100 Ω`, `CKOUT = 220 µF`,
   setting `Vk = 16.72 V`) and a decoupled screen rail (`RSCR = 4.3 kΩ`,
   `CSCR = 47 µF`, setting `Vg2-k = 253.6 V`). Each tube idles at `73.2 mA`
   and `339.6 V` plate-to-cathode (`24.8 W`, just under `EL34`'s 25 W limit).
4. **Parafeed push-pull transformer (`LCH1`/`LCH2`, `CC3A`/`CC3B`, `LP1`/`LP2`/`LS`):**
   Each primary half reflects `2.0 kΩ` (`4.0 kΩ` plate-to-plate) from the 8 Ω
   speaker load. Because the two `EL34` tubes operate 180° out of phase, even-
   order distortion (`H2`, `H4`) cancels in the transformer while odd-order
   fundamental power sums constructively. `LS 0 speaker 160m` sets the exact
   non-inverting phase polarity required for negative feedback at `k1`.

## Design Calculations

### Output transformer turns ratio

For a `4.0 kΩ` plate-to-plate primary (`2.0 kΩ` per half-primary in Class A
balance) feeding an 8 Ω speaker:

$$
N_{\text{half}} = \sqrt{\frac{R_{aa}/4}{R_L}} = \sqrt{\frac{1000}{8}} = 11.18,
\qquad
\frac{L_{P1}}{L_S} = N_{\text{half}}^2 = 125
$$

Choosing `LP1 = LP2 = 20 H` gives `LS = 20 / 125 = 160 mH`. With
`K = 0.9997`, primary leakage inductance per half is
$(1 - 0.9997^2) \times 20\text{ H} \approx 12\text{ mH}$, placing the
open-loop transformer high-frequency roll-off well above the audio band.

### Closed-loop voltage gain and feedback depth

With `RK1 = 1.2 kΩ` and `RFB = 22 kΩ`, the feedback network sets the ideal
closed-loop gain near:

$$
A_{v,\text{CL}} \approx 1 + \frac{R_{\text{FB}}}{R_{K1}}
= 1 + \frac{22\text{ k}\Omega}{1.2\text{ k}\Omega} = 19.33\ \text{V/V}
$$

Measured open-loop gain at 1 kHz is `454.0 V/V` (`53.1 dB`), giving a
closed-loop gain of `18.34 V/V` (`25.27 dB`) and `27.9 dB` of global NFB.

### Output stage DC bias and power

With `VBPLUS = 360 V`, `RCH = 50 Ω`, and `RKOUT = 100 Ω` carrying total
cathode current from both tubes ($2 \times (73.2 + 10.4)\text{ mA} = 167.2\text{ mA}$):

$$
V_k = 167.2\text{ mA} \times 100\ \Omega = 16.72\ \text{V},
\qquad
V_{ak} = 360 - 3.66 - 16.72 = 339.6\ \text{V}
$$

Plate dissipation per `EL34` is $P_a = 339.6 \times 0.0732 = 24.85\ \text{W}$.
At the nominal `0.5 Vpk` input (`18.29 Vpp` = `9.15 Vpk` across `8 Ω`):

$$
P_{\text{out}} = \frac{V_{\text{pk}}^2}{2 R_L} = \frac{9.15^2}{16} = 5.23\ \text{W}
$$

## Simulation Setup

`.OP` verifies every quiescent bias point across all three stages. `.AC`
sweeps 1 Hz to 500 kHz at 40 points per decade with a 1 V AC source so
`VM(speaker)` directly equals closed-loop voltage gain. `.TRAN` runs 10 cycles
at 1 kHz (`2 µs` maximum timestep) and measures settled peak-to-peak swing
and DC offset over the last four cycles (`6 ms` to `10 ms`). `.FOUR 1k
V(speaker)` evaluates harmonics `H2`–`H9` and `THD` over the final cycle.

![Verified balanced push-pull EL34 HiFi amplifier response](response.svg)

## Verified Measurements

| Measurement | Expected range | Verified result |
| --- | ---: | ---: |
| `ECC83` plate bias (`pre_plate_bias`) | 130 to 165 V | 146.25 V |
| `ECC82` LTP plate A (`pi_plate_a_bias`) | 265 to 300 V | 282.62 V |
| `ECC82` LTP plate B (`pi_plate_b_bias`) | 265 to 300 V | 281.03 V |
| `EL34` plate-to-cathode (`out_plate_bias`) | 325 to 355 V | 339.62 V |
| `EL34` screen-to-cathode (`out_screen_bias`) | 240 to 270 V | 253.55 V |
| `EL34` cathode bias (`out_cathode_bias`) | 15 to 19 V | 16.72 V |
| `EL34` idle plate current (`out_plate_current`) | 65 to 82 mA | 73.16 mA |
| Gain at 20 Hz (`gain_20hz`) | 17 to 20 V/V | 18.53 V/V |
| Gain at 1 kHz (`gain_1khz`) | 17 to 20 V/V | 18.34 V/V |
| Gain at 20 kHz (`gain_20khz`) | 16.5 to 19.5 V/V | 18.04 V/V |
| Lower −3 dB frequency (`lower_3db`) | 1.5 to 6 Hz | 3.06 Hz |
| Upper −3 dB frequency (`upper_3db`) | 70 to 180 kHz | 111.48 kHz |
| Settled 1 kHz speaker swing (`speaker_pp`) | 17.5 to 19.2 V p-p | 18.29 V p-p |
| Settled speaker DC offset (`speaker_avg`) | −50 to +50 mV | −9.54 mV |

The `.FOUR 1k V(speaker)` analysis measures **0.0565% THD** at 5.23 W into
8 Ω, with **H2 cancelled to 0.0038%** (−88.4 dBc), **H3 at 0.0563%**
(−65.0 dBc), **H4 at 0.0003%**, and **H5 at 0.0023%**.

## Experiments

- Comment out `RFB` and `CFB` to inspect open-loop gain (`454 V/V`) and see
  how global negative feedback reduces distortion and extends bandwidth.
- Raise `VIN` from `0.5 Vpk` (`5.23 W`) to `0.75 Vpk` (`12.5 W`) and
  `0.90 Vpk` (`18 W`) to map THD versus output power into 8 Ω.
- Connect each `EL34` screen (`screen`) directly to its plate (`pa` / `pb`)
  to compare triode-strapped push-pull operation against pentode mode.
- Change `RP2B` from `23.5 kΩ` to `22 kΩ` and watch `H2` rise slightly as
  phase-splitter balance degrades.
- Compare the harmonic spectrum with the zero-feedback
  [single-ended 300B triode amplifier](../tube-300b-set-hifi-amplifier/README.md).

## Model Boundary

The parafeed output topology separates DC choke current from the AC mutual
inductance to avoid a known SpiceSharp 3.2.3 transient startup impulse on
DC-biased `MutualInductance` elements (see `discoveries.md`, Discovery 8).

The Koren tube models omit heater warm-up, power-supply ripple and sag,
tube aging, thermal limits, transformer core saturation/hysteresis, screen
current rise below the pentode knee, and real speaker reactive impedance.
Use this circuit to verify biasing, phase-splitter balance, feedback
stability, bandwidth, and push-pull even-harmonic cancellation.

## Running and Testing

Set up the [cookbook console program](../../../README.md#run-a-circuit)
once, then run this command from the repository root:

```powershell
dotnet run --project artifacts/CookbookDemo -- "$PWD/circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/tube-push-pull-hifi-amplifier.cir" --custom
```

This netlist uses portable SPICE `.INCLUDE` syntax, so it runs identically
with or without `--custom`. After editing this recipe, run the
[cookbook checks](../../../README.md#verify-the-cookbook).
