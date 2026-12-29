# Paraphase Phase Splitter: Two Triodes, Opposite Phases, One Trim Resistor (Easy Tube Circuits)

[All Easy Tube Circuits](../index.md#easy-tube-amp-and-preamp-circuits) · [Previous: Choke Loading & Parafeed ←](tube-topology-choke-parafeed.md) · [Next: Parallel Single-Ended 300B →](tube-topology-parallel-single-ended.md)

> **One idea:** A push-pull power stage needs two equal, opposite-phase signals (`+` and `−`). A **paraphase phase splitter** builds them with two ordinary inverting triodes: `V1` amplifies and inverts the input to make **Output A**, and a tiny voltage divider taps `1 / gain` of Output A into `V2`, which inverts it *back* to make a matched **Output B**!

![Schematic of a two-triode ECC83 paraphase phase splitter with voltage divider R_top and trim resistor R_bot feeding the second triode.](../figures/tube-topology-paraphase-diagram.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **Push-pull output tubes work like a two-person seesaw.** Tube A must get `+signal` (`0°`) while Tube B gets `−signal` (`−180°`) of the exact same size.
2. **A single common-cathode triode already flips a signal upside down (`−180°`).** So `V1`'s plate immediately gives you **Output A** with huge voltage gain (`65.0×`).
3. **Feed a tiny slice of Output A into an identical second triode `V2`.** Because `V2` flips the signal a second time, `−180° + (−180°) = 0°` — giving you **Output B** in the exact opposite phase!
4. **How big should that tapped slice be?** Exactly **`1 / gain_of_V2`**! If `V2` amplifies by `68×`, divide Output A down by `68` (`R_top = 1 MΩ`, `R_bot = 14.9 kΩ`), and `V2` boosts it right back up to match Output A (`64.9×`)!
5. **At `R_bot = 14.9 kΩ`, Output A and Output B match within `0.09%`.** Their phases sit at `−180.0°` and `−0.6°` — almost textbook mirror images!
6. **The main tradeoff is tube aging.** Unlike a cathodyne (auto-balanced `0%` error) or long-tailed pair (self-balancing), a basic paraphase depends on `V2`'s exact gain, so swapping tubes may require re-trimming `R_bot`.

---

<details>
<summary><strong>Plain-English word decoder (click to expand)</strong></summary>

| Word | Plain-English meaning | Why it matters here |
| --- | --- | --- |
| **Phase splitter (phase inverter)** | A circuit that turns one audio input into two equal, opposite-phase (`0°` and `−180°`) outputs. | Required to drive any push-pull power amplifier cleanly. |
| **Paraphase splitter** | Two inverting triodes in series, with an attenuator divider between `V1`'s plate and `V2`'s grid. | Simple vintage circuit (Tweed Fender Deluxe, early HiFi amps) with high `65×` gain! |
| **Balance error** | Percentage difference between Output A and Output B amplitudes. | Keeping error `< 1%` ensures the push-pull stage cancels even-harmonic `H2` distortion. |
| **Divider tap (`R_top / R_bot`)** | Two resistors scaling Output A down by `R_bot / (R_top + R_bot)` before `V2`'s grid. | Must equal `1 / A_v2` so Output B lands right on Output A's amplitude. |
| **Phase inversion (`−180°`)** | Flipping a wave upside down: positive peaks become negative valleys. | Two inversions in a row return the wave to `0°`, exactly opposite the first output! |
| **Floating paraphase** | An upgraded cousin that adds a shared feedback resistor so balance self-corrects better as tubes age. | Solves the single-resistor trim sensitivity of the classic paraphase. |

</details>

---

## Visual Summary: How to Read the Schematic and Plot

- **Schematic (`tube-topology-paraphase-diagram.svg`):** Follow the orange signal from `In` into `V1` (`ECC83`), out to **Out A (`−180°`, `65.0×`)**, then sideways through `C_div` (`1 µF`) and the `1 MΩ / 14.9 kΩ` divider (`÷68` tap!) into `V2`, emerging as teal **Out B (`0°`, `64.9×`)**.
- **SPICE Plot (`tube-topology-paraphase-plot.svg`):** Left panel sweeps `R_bot` across `14 kΩ`, `14.9 kΩ`, and `16 kΩ`: Out A stays rock-steady at `65.0×` while Out B crosses right through it at `14.9 kΩ` (`0.09%` error!). Right panel overlays the two normalized 1 kHz waves — exact mirror images `180°` apart!

![Two-panel SPICE plot showing paraphase Output A and Output B amplitudes across 14 kOhm, 14.9 kOhm and 16 kOhm divider resistors on the left, and the 180-degree opposite waveforms at 14.9 kOhm on the right.](../figures/tube-topology-paraphase-plot.svg)

---

## 1. The One-Line Balance Equation

Let `A_v1` be `V1`'s gain and `A_v2` be `V2`'s gain. For `|Out B| = |Out A|`, the divider ratio must cancel `V2`'s gain:

```text
Out B = Out A × [ R_bot / (R_top + R_bot) ] × (−A_v2)

For |Out B| = |Out A|:
    R_bot / (R_top + R_bot)  =  1 / A_v2
```

With `ECC83` (`B+ = 300 V`, `RP = 150 kΩ`, `RK = 2.2 kΩ` bypassed), each stage has unloaded gain `A_v2 ≈ 68.1×`. With `R_top = 1 MΩ`:

```text
R_bot ≈ 1 MΩ / (68.1 − 1) ≈ 14.9 kΩ
```

Wait — why is `Out A` slightly lower (`65.0×`) than `68.1×`? Because the `1 MΩ` divider loads `V1`'s `150 kΩ` plate slightly (`150 kΩ || 1 MΩ = 130 kΩ`), which is automatically handled when SPICE solves the full network!

---

## 2. SPICE Check 1: Stepping `R_bot` to Dial In `0.09%` Balance

```spice
* ECC83 Paraphase Phase Splitter balance trim
.INCLUDE "standard-analog.lib"
.PARAM rdiv=15k
VB b 0 300
VIN in 0 DC 0 AC 1
RP1 b a 150k
X1 a in k1 ECC83
RK1 k1 0 2.2k
CK1 k1 0 100u
CDIV a div 1u
RTOP div g2 1Meg
RBOT g2 0 {rdiv}
RP2 b b_out 150k
X2 b_out g2 k2 ECC83
RK2 k2 0 2.2k
CK2 k2 0 100u
.STEP PARAM rdiv LIST 14k 14.9k 16k
.AC LIN 1 1k 1k
.MEAS AC va FIND VM(a) AT=1k
.MEAS AC vb FIND VM(b_out) AT=1k
.MEAS AC pa FIND VP(a) AT=1k
.MEAS AC pb FIND VP(b_out) AT=1k
.END
```

| `R_bot` (`rdiv`) | `Out A` (`va`) | `Out B` (`vb`) | Amplitude error | Phase A / Phase B |
| ---: | ---: | ---: | ---: | ---: |
| `14.0 kΩ` | `64.96×` | `61.03×` | −6.0% (too small) | `−180.0°` / `−0.5°` |
| **`14.9 kΩ`** | **`64.96×`** | **`64.90×`** | **−0.09% (balanced!)** | **`−180.0°` / `−0.6°`** |
| `16.0 kΩ` | `64.96×` | `69.62×` | +7.2% (too big) | `−180.0°` / `−0.6°` |

## 3. SPICE Check 2: `.TRAN` Mirror-Image Cancellation Test (`1 kHz`)

Let's feed a real `0.2 V` peak `1 kHz` sine wave into our balanced `14.9 kΩ` paraphase and add `V(out_a) + V(out_b)` with a behavioral source `BSUM`: if the two outputs are truly opposite, their sum should nearly vanish!

```spice
* ECC83 Paraphase Phase Splitter 1 kHz transient check
.INCLUDE "standard-analog.lib"
VB b 0 300
VIN in 0 SIN(0 0.2 1k)
RP1 b a 150k
X1 a in k1 ECC83
RK1 k1 0 2.2k
CK1 k1 0 100u
CDIV a div 1u
RTOP div g2 1Meg
RBOT g2 0 14.9k
RP2 b b_out 150k
X2 b_out g2 k2 ECC83
RK2 k2 0 2.2k
CK2 k2 0 100u
CA a out_a 1u
RA out_a 0 1Meg
CB b_out out_b 1u
RB out_b 0 1Meg
BSUM sum 0 V={V(out_a)+V(out_b)}
.TRAN 25u 10m 6m 25u
.MEAS TRAN a_rms RMS V(out_a) FROM=6m TO=10m
.MEAS TRAN b_rms RMS V(out_b) FROM=6m TO=10m
.MEAS TRAN sum_rms RMS V(sum) FROM=6m TO=10m
.END
```

SPICE measures:
- `a_rms = 8.77 V RMS` (`~24.8 V` peak-to-peak!)
- `b_rms = 8.35 V RMS`
- `sum_rms = 0.45 V RMS` — **`95%` cancellation** even at nearly `25 Vpp` swing! (Notice why `b_rms` is slightly lower than `a_rms` here: `RA` (`1 MΩ`) slightly loads node `a`, reducing the input to `V2`, and `V1`'s own mild `H2` distortion enters `V2` too — a classic real-world quirk of basic paraphase splitters!)

---

## 4. Try It Yourself

1. In Check 1, lower `CDIV` from `1u` to `1n` and measure at `20 Hz`. Notice how phase shift in `CDIV` spoils the `180°` alignment in the bass!
2. In Check 1, override `X2`'s `MU` parameter (`X2 b_out g2 k2 ECC83 MU=90`) to simulate an aging tube. How much does Output B drop?
3. Compare this paraphase (`65×` gain, manual trim) against the [Cathodyne & Long-Tailed Pair (Lab 7)](tube-phase-splitter-junior-guide.md) to see why modern HiFi and guitar amps mostly moved to the Long-Tailed Pair.

## 5. Remember This

- A **paraphase phase splitter** uses two inverting triodes (`−180°` + `−180°` = `0°`) and a precision divider (`1 / A_v2`) to produce two huge, opposite-phase outputs (`65×` gain!).
- Trimming `R_bot` to `14.9 kΩ` balances `Out A` and `Out B` to within **`0.09%`** at `1 kHz`.
- Because `V2` is fed from `V1`'s output, any bass phase shift in `C_div` or gain drift in `V2` directly changes balance.

## Where to Go Next

- [Parallel Single-Ended 300B Power Amp](tube-topology-parallel-single-ended.md) — double single-ended Class A power without needing a phase splitter at all!
- [Phase Splitters: Cathodyne & Long-Tailed Pair (Lab 7)](tube-phase-splitter-junior-guide.md) — compare all three classic phase-splitter topologies.
- [Push-Pull & Class AB1 (Lab 2)](tube-push-pull-junior-guide.md) — see how two balanced push-pull power tubes turn opposite phases into `0.00%` `H2` power!
