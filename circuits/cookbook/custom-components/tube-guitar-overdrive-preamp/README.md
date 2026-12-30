# Classic ECC83 Guitar Overdrive Preamp with Cathode-Follower FMV Tone Stack

This circuit models the classic three-triode rock guitar preamplifier topology
made famous by vintage Marshall and Fender Bassman amps. A self-biased `ECC83`
input stage with a tight `2.2 µF` bass-shelf capacitor drives an interstage
gain divider and `68 kΩ` grid stopper into a second `ECC83` overdrive stage.
A direct-coupled `12BH7A` cathode follower buffers the overdriven signal into
a classic passive FMV (Fender/Marshall/Vox) tone stack, delivering a `−7.4 dB`
mid-scoop at 1 kHz, `+5.2 dB` treble bite at 4 kHz, and asymmetric 35.8 V p-p
blues-rock crunch (`36.0%` THD, `H2 = 20.4%`, `H3 = 28.5%`) at a 150 mV peak
guitar input.

| Property | Value |
| --- | --- |
| Requires | `SpiceSharpParser.CustomComponents` (`standard-analog.lib`) |
| Dialect | Portable SPICE with `.INCLUDE` |
| Analyses | OP, AC, TRAN, FOUR |
| Difficulty | Intermediate |
| Tubes | `ECC83` (×2), `12BH7A` (×1) |
| Verified with | SpiceSharpParser 3.4.x repository tests |
| External cross-check | Marshall JCM800 / Fender 5F6-A Bassman cathode-follower FMV topology |

## Design Targets

| Target | Value |
| --- | ---: |
| Supply (`B+`) | 280 V |
| Guitar input impedance (`RG1`) | 1 MΩ (standard passive pickup load) |
| Nominal guitar strum input | 150 mV peak at 1 kHz |
| `ECC83` & `12BH7A` plate dissipation | ≤ 0.25 W per stage (well under ratings) |
| FMV bass peak (100 Hz) | 380 to 440 V/V (~52 dB) |
| FMV mid-scoop depth (100 Hz → 1 kHz) | At least 6 dB cut at 1 kHz |
| FMV treble recovery (1 kHz → 4 kHz) | At least 4 dB boost at 4 kHz |
| Asymmetric overdrive swing (`out_pp`) | 32 to 40 V p-p (positive > |negative|) |
| Grid-diode clamping (`grid2_pos_peak`) | Clamped near +1.45 to +1.60 V (`Vgk2 ≈ +0.05 V`) |
| 1 kHz overdrive THD (`150 mVpk`) | 28 to 44 percent (rich H2 + H3 decay) |

## Schematic

![Classic ECC83 guitar overdrive preamp with cathode-follower FMV tone stack schematic](schematic.svg)

Every displayed component ID and electrical node matches
[`tube-guitar-overdrive-preamp.cir`](tube-guitar-overdrive-preamp.cir). Stage 2
(`X2`) couples directly from plate `p2` into the `12BH7A` cathode follower `X3`,
whose low-impedance cathode (`k3`) drives the orange passive FMV tone stack
(`RSLOPE`, `CT`, `CB`, `CM`, `RTREB1`/`RTREB2`, `RBASS`, `RMID`).

## Runnable Netlist

The complete circuit is in
[`tube-guitar-overdrive-preamp.cir`](tube-guitar-overdrive-preamp.cir). The
overdrive stage, direct-coupled follower, and FMV tone stack are:

```spice
* Stage 2: ECC83 asymmetric overdrive stage (cutoff rounding + grid-diode clamping)
CC1 p1 gain_in 22n
RGAIN1 gain_in g2a 390k
RGAIN2 g2a 0 110k
RSTOP2 g2a g2 68k
RP2 bplus p2 100k
RK2 k2 0 1.5k
CK2 k2 0 22u
X2 p2 g2 k2 ECC83

* Stage 3: Direct-coupled 12BH7A cathode follower driving the passive tone stack
RK3 k3 0 100k
X3 bplus p2 k3 12BH7A

* Classic Marshall/Fender passive FMV tone stack (classic rock mid-scoop voicing)
RSLOPE k3 ts_top 33k
CT k3 ts_treb 470p
CB ts_top ts_bm 22n
CM ts_top ts_mid 22n
RTREB1 ts_treb out 125k
RTREB2 out ts_bm 125k
RBASS ts_bm ts_mid 500k
RMID ts_mid 0 3.3k
```

The checked-in file includes `standard-analog.lib`, the `ECC83` input stage
(`X1`), `1 MΩ` output load (`RLOAD`), and all `.OP`, `.AC`, `.TRAN`, `.MEAS`,
`.FOUR`, `.SAVE`, and `.PLOT` directives.

## How It Works

1. **Input gain stage (`X1`, `ECC83`):** Biased at `Vp1 = 182.7 V`, `Vk1 = 1.46 V`
   (`0.97 mA`). Its `2.2 µF` cathode bypass capacitor (`CK1`) forms a classic
   `~48 Hz` guitar bass shelf — tightening muddy sub-bass while passing full
   `~58×` gain across guitar strings (`82 Hz – 5 kHz`).
2. **Gain divider & grid stopper (`RGAIN1`, `RGAIN2`, `RSTOP2`):** Models a
   `500 kΩ` preamp Gain pot dialed to `22%` (`390 kΩ / 110 kΩ`) followed by a
   `68 kΩ` grid stopper (`RSTOP2`). At `150 mVpk` input, `X1` sends `~1.9 Vpk`
   into `X2`'s `−1.46 V` grid bias. On positive swings, `X2`'s grid-to-cathode
   diode (`BGRID`) turns on across `RSTOP2`, clamping `V(g2)` smoothly near
   `+1.51 V` (`Vgk2 ≈ +0.05 V`) while negative swings round off softly into
   cutoff — producing authentic asymmetric overdrive!
3. **Direct-coupled cathode follower (`X3`, `12BH7A`):** Direct coupling `p2`
   (`182.7 V`) straight to `X3`'s grid eliminates one interstage coupling
   capacitor and lowers the driving impedance into the passive tone stack from
   `~38 kΩ` down to `~600 Ω`, preventing severe tone-stack loading loss.
4. **Passive FMV tone stack (`RSLOPE` through `RMID`):** `CT`, `CB`, and `CM`
   block `k3`'s `+188.2 V` DC while splitting audio into interacting treble and
   bass/mid paths. At `100 Hz`, bass passes around `RBASS`; near `700–1000 Hz`,
   `CM` shunts midrange energy through `RMID = 3.3 kΩ` to ground (carving the
   signature `−7.4 dB` mid-scoop!); and above `2 kHz`, `CT = 470 pF` lifts
   treble back up `+5.2 dB` for singing pick attack while `X2`'s Miller input
   capacitance gently smooths harsh fizz above `10 kHz`.

## Design Calculations

### Stage 1 cathode bass shelf and interstage Miller smoothing

With `RK1 = 1.5 kΩ` and `CK1 = 2.2 µF`:

$$
f_{k1} = \frac{1}{2\pi R_{K1} C_{K1}}
= \frac{1}{2\pi (1.5\text{ k}\Omega)(2.2\ \mu\text{F})} = 48.2\text{ Hz}
$$

The interstage gain divider (`390 kΩ ∥ 110 kΩ = 85.8 kΩ`) plus `RSTOP2 = 68 kΩ`
presents $R_{\text{drive}} \approx 154\text{ k}\Omega$ to `X2`'s `~95 pF` Miller
input capacitance, naturally rolling off upper fizz near:

$$
f_{\text{Miller}} = \frac{1}{2\pi R_{\text{drive}} C_{\text{in2}}}
\approx \frac{1}{2\pi (154\text{ k}\Omega)(95\text{ pF})} \approx 10.9\text{ kHz}
$$

### Cathode follower operating point

With `X3` (`12BH7A`, `B+ = 280 V`) driven directly by `Vp2 = 182.75 V` over
`RK3 = 100 kΩ`, the follower stabilizes at `Vk3 = 188.20 V` (`Vgk3 = −5.46 V`,
`Vpk3 = 91.80 V`, `Ik3 = 1.882 mA`), dissipating only `0.173 W` (`< 5%` of
`12BH7A`'s `3.5 W` rating) while keeping `V_hk = 188 V` within `12BH7A`'s
`200 V` heater-to-cathode envelope.

### FMV mid-scoop voicing

At `100 Hz`, small-signal gain peaks at `407.2 V/V` (`52.20 dB`). Through the
mid-scoop valley at `1 kHz`, gain drops to `174.2 V/V` (`44.82 dB`, a `−7.38 dB`
cut), before recovering to `315.6 V/V` (`49.98 dB`, `+5.16 dB`) at `4 kHz`.

## Simulation Setup

`.OP` verifies all three DC tube stages. `.AC` sweeps 20 Hz to 50 kHz at 40
points per decade to map the FMV mid-scoop and Miller roll-off. `.TRAN` runs
20 cycles at 1 kHz (`2 µs` maximum step) with a realistic `150 mVpk` guitar
pickup amplitude, measuring settled positive peak, negative peak, total swing,
and Stage 2 positive grid clamping over `16 ms` to `20 ms`. `.FOUR 1k V(out)`
computes harmonics `H2`–`H9` and THD.

![Verified classic ECC83 guitar overdrive preamp and FMV tone stack response](response.svg)

## Verified Measurements

| Measurement | Expected range | Verified result |
| --- | ---: | ---: |
| Stage 1 plate bias (`stage1_plate_bias`) | 172 to 195 V | 182.75 V |
| Stage 1 cathode bias (`stage1_cathode_bias`) | 1.35 to 1.60 V | 1.46 V |
| Stage 2 plate bias (`stage2_plate_bias`) | 172 to 195 V | 182.75 V |
| Stage 2 cathode bias (`stage2_cathode_bias`) | 1.35 to 1.60 V | 1.46 V |
| Follower cathode bias (`follower_cathode_bias`) | 178 to 198 V | 188.20 V |
| Follower current (`follower_current`) | 1.70 to 2.05 mA | 1.882 mA |
| Small-signal gain at 100 Hz (`gain_100hz`) | 380 to 440 V/V | 407.21 V/V (`52.20 dB`) |
| Small-signal gain at 500 Hz (`gain_500hz`) | 170 to 205 V/V | 187.61 V/V (`45.46 dB`) |
| Small-signal gain at 1 kHz (`gain_1khz`) | 158 to 192 V/V | 174.17 V/V (`44.82 dB`) |
| Small-signal gain at 4 kHz (`gain_4khz`) | 290 to 345 V/V | 315.62 V/V (`49.98 dB`) |
| Small-signal gain at 10 kHz (`gain_10khz`) | 230 to 280 V/V | 255.48 V/V (`48.15 dB`) |
| Settled overdrive swing (`out_pp`) | 32 to 40 V p-p | 35.78 V p-p |
| Positive peak (`out_pos_peak`) | +18 to +23 V | +20.23 V |
| Negative peak (`out_neg_peak`) | −18 to −13 V | −15.55 V |
| Stage 2 positive grid clamp (`grid2_pos_peak`) | +1.45 to +1.60 V | +1.505 V |

The `.FOUR 1k V(out)` analysis measures **35.97% THD** at `150 mVpk` input,
dominated by musical **H2 (20.35%)** and **H3 (28.54%)**, decaying rapidly
through **H4 (4.14%)**, **H5 (4.67%)**, **H6 (4.18%)**, and **H7 (0.90%)**.

## Experiments

- Drop `VIN` from `150 mVpk` to `20 mVpk` (light finger-picking!) and observe
  THD fall below `1%` — demonstrating touch-sensitive tube dynamics.
- Increase `RMID` from `3.3 kΩ` to `25 kΩ` (Mid knob on 10!) and watch the
  `1 kHz` mid-scoop flatten out for cutting lead solos.
- Add a `500 pF` bright capacitor across `RGAIN1` (`390 kΩ`) to hear the
  classic Marshall Bright Channel treble lift (see
  [Lab 9: Volume Pots & Bright Caps](../../../../src/docs/articles/tubes/tube-volume-bright-cap-junior-guide.md)).
- Listen to this overdrive topology directly as a stereo WAV file in
  [Hear Your Tubes with `.WAVE`](../../../../src/docs/articles/tubes/tube-audio-wave-lab.md)!

## Model Boundary

The Koren tube models capture smooth cutoff rounding, positive-grid diode
clamping (`BGRID`), and Miller capacitance, while omitting power-supply sag,
guitar speaker cabinet resonance (`~80 Hz` peak + `~4.5 kHz` speaker roll-off),
heater-to-cathode breakdown, and microphonic feedback. Add a cabinet low-pass
filter or power stage when listening to high-gain `.WAVE` exports.

## Running and Testing

Set up the [cookbook console program](../../../README.md#run-a-circuit)
once, then run this command from the repository root:

```powershell
dotnet run --project artifacts/CookbookDemo -- "$PWD/circuits/cookbook/custom-components/tube-guitar-overdrive-preamp/tube-guitar-overdrive-preamp.cir" --custom
```

This netlist uses portable SPICE `.INCLUDE` syntax, so it runs identically
with or without `--custom`. After editing this recipe, run the
[cookbook checks](../../../README.md#verify-the-cookbook).
