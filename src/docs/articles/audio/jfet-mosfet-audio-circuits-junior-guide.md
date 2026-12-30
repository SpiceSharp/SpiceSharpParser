# JFET & MOSFET Audio Circuits: Tube-Like Solid-State Stages, Hi-Z Buffers & Power MOSFETs (Junior Guide)

[All Audio Guides](README.md) · [JFET & MOSFET Audio Circuits path](README.md#amplifiers-and-speakers) · [Interactive JFET & MOSFET Workbench](../../interactive/jfet-mosfet-audio-lab.html) · [Fetzer Valve Cookbook Recipe](../../../../circuits/cookbook/pure-spice/jfet-fetzer-valve-preamp/README.md) · [Transistor vs. Tube Audio](transistor-vs-tube-audio-junior-guide.md) · [Transistor Preamps](transistor-preamp-junior-guide.md) · [Transistor Power Amps & Speakers](transistor-amp-speaker-power-junior-guide.md) · [Tube Cathode Follower](../tubes/tube-topology-cathode-follower.md) · [Microphones & Pickups](audio-basics-microphones-pickups.md)

> **Hands-on shortcut:** Open the offline [JFET & MOSFET Audio Workbench](../../interactive/jfet-mosfet-audio-lab.html) to slide `V_TO` spread, toggle source bypass `C_S`, test `10 kΩ–1 MΩ` piezo loading, watch the MOSFET Class B crossover notch vanish in Class AB, and locate the Zero Temperature Coefficient (ZTC) point live.

> **One idea:** A JFET is a voltage-controlled, depletion-mode silicon channel whose **square-law** current curve produces tube-like **second-harmonic (`H2`) warmth** and a **`1 MΩ+` input impedance** with almost zero gate current. A MOSFET adds an insulated gate (**zero DC gate current**, fast switching), making it ideal for **Class A/AB power stages** — provided its temperature coefficient is understood and biased safely.

![Four-card diagram of a 9 V J201 Fetzer-valve stage, a 1 MOhm JFET guitar/piezo input buffer, a 2N5457 source follower beside an ECC88 cathode follower, and a complementary Class AB power MOSFET stage driving an 8 Ohm speaker.](../../figures/jfet-mosfet-audio-diagram.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **Tubes and FETs are both voltage-controlled valves.** A triode uses a grid; a JFET or MOSFET uses a gate. In both, the input voltage controls the output current without needing a steady input current.
2. **A JFET follows a square law above pinch-off.** `I_D = BETA × (V_GS − V_TO)²`. That curved, one-sided transfer characteristic generates mostly **second harmonic (`H2`)** when gently overdriven — the same *even* harmonic family that makes a single-ended triode sound warm.
3. **A JFET gate draws essentially zero DC current.** Its input impedance is set by the external gate resistor (`1 MΩ` or more), so it barely loads a `10 kΩ` guitar pickup or a `10 nF` piezo pickup. A bipolar transistor input divider (`15 kΩ`) can knock a guitar signal down by more than `4 dB`.
4. **A JFET source follower is the solid-state cousin of a tube cathode follower.** Both have gain just under `1×`, non-inverting phase, high input impedance, and output impedance around `1 / g_m`. Because a small JFET runs at a few milliamps instead of `10+ mA` at high voltage, its output impedance is higher (`~252 Ω` here versus `~104 Ω` for an `ECC88`).
5. **A MOSFET gate is insulated by oxide, so it draws zero DC current and switches fast.** A power MOSFET Class AB stage drove `8.84 W` into `8 Ω` at `0.54%` THD with **zero gate current**, while a BJT power stage needs continuous base current and suffers charge-storage turn-off delay.
6. **Thermal stability is a bias decision, not a silicon-versus-glass myth.** A fixed-`V_BE` BJT runs away with temperature (our check: `×1967` current increase); a high-current MOSFET's mobility drops faster than its threshold, so its current **falls** with temperature (`−44%`) and self-limits. Near-threshold MOSFETs and vertical power MOSFETs can still have positive tempco — they need source ballast and bias tracking.

---

<details>
<summary><strong>Plain-English word decoder (click to expand)</strong></summary>

| Word | Plain-English meaning | Why it matters here |
| --- | --- | --- |
| **JFET** | Junction Field-Effect Transistor; a voltage on the reverse-biased gate junction controls a silicon channel. | Normally-on at `V_GS = 0`; needs a negative gate voltage to reduce current. `2N5457` and `J201` are classic audio JFETs. |
| **MOSFET** | Metal-Oxide-Semiconductor FET; an insulated gate controls the channel through an oxide layer. | Zero DC gate current, very high input impedance, fast switching. Power types drive speakers in Class A/AB. |
| **Depletion / enhancement mode** | Depletion: channel conducts at `V_GS = 0` (JFETs). Enhancement: channel is off until `V_GS` exceeds threshold (power MOSFETs). | Explains why a JFET self-biases with a source resistor while a MOSFET needs a positive gate-to-source bias. |
| **Pinch-off (`V_TO` / `V_P`)** | Gate voltage where a JFET channel is nearly off (negative for N-channel). | `J201` model here: `−1.2 V`; `2N5457`: `−1.8 V`. Also sets the square-law scale. |
| **`BETA` / `I_DSS`** | JFET transconductance scale; `I_DSS = BETA × V_TO²` is the drain current at `V_GS = 0`. | `BETA = 0.6 mA/V²` and `V_TO = −1.2 V` give `I_DSS ≈ 0.86 mA` for our `J201`. |
| **Square law** | `I_D = BETA × (V_GS − V_TO)²` in saturation. | A parabolic curve has unequal positive/negative excursions; gently overdriving it produces mostly `H2`. |
| **Transconductance (`g_m`)** | How much drain current changes per volt of gate-to-source change: `ΔI_D / ΔV_GS`. | Sets follower output impedance (`Z_out ≈ 1 / g_m`) and common-source voltage gain (`≈ g_m × R_D`). |
| **Source follower** | JFET with drain tied to the supply and output taken from the source. | Gain `< 1×`, non-inverting, low output impedance — the JFET twin of a cathode follower. |
| **Fetzer Valve** | A `9 V` JFET preamp stage trimmed to mimic a tube gain stage's bias, gain, and soft square-law clipping. | Uses a `1 MΩ` gate, drain load, bypassed source resistor, and (in hardware) trimpots to absorb JFET spread. |
| **`H2` / `H3` / `THD`** | Second harmonic / third harmonic / total harmonic distortion, as `%` of the `1 kHz` fundamental. | `H2` is the warm octave; `H3` is the odd harmonic that becomes harsh when both sides of a stage clip. |
| **Class A / AB / B** | Output-stage bias methods. A: device conducts all cycle. B: each half conducts half a cycle. AB: small idle bias eliminates the crossover dead zone. | Class A is linear but hot; Class AB is efficient and cancels `H2`; Class B is efficient but adds severe crossover distortion. |
| **Thermal runaway** | A device heats up → conducts more → dissipates more → heats further. | Fixed-`V_BE` BJTs do this; high-current MOSFETs self-limit via falling mobility. |
| **Lateral / vertical MOSFET** | Lateral: gate/source/drain along the chip surface (audio MOSFETs like `2SK1058`). Vertical: current flows vertically (switching MOSFETs like `IRFP240`). | Lateral audio parts are optimized for linear operation and negative tempco; vertical parts have low `R_DS(on)` and huge gate charge but often positive tempco at audio bias. |

</details>

---

## Visual Summary: How to Read the Diagram and Four Graphs

- **Diagram (`jfet-mosfet-audio-diagram.svg`):**
  1. **Top-left — JFET common-source / Fetzer Valve:** a `J201` at `9 V` with a `1 MΩ` gate, `22 kΩ` drain, `2.5 kΩ` bypassed source resistor, and `100 nF` input/output coupling. It idles at `V_D = 3.89 V`, `I_D = 0.23 mA`, gives `~15.7×` gain, and produces `H2 = 3.82%` with `H3 = 0.02%` at `0.10 Vpk` drive.
  2. **Top-right — High-Z input buffer:** a `2N5457` source follower with a `1 MΩ` gate resistor. The gate draws essentially no current, so a `10 kΩ` guitar pickup retains `0.990×` of its signal. A `10 nF` piezo sees `0.982×` at `82 Hz` when the input resistance is `1 MΩ`.
  3. **Bottom-left — JFET vs. tube follower:** the same unity-gain buffer role in two technologies. The `2N5457` runs from `+24 V` at `2.6 mA` and holds `0.945×` unloaded (`0.665×` into `600 Ω`); the `ECC88` cathode follower runs from `+220 V` at `10.7 mA` and holds `0.958×` unloaded (`0.816×` into `600 Ω`).
  4. **Bottom-right — Class AB power MOSFET stage:** complementary `NMOS`/`PMOS` source followers on `±20 V` rails with `0.22 Ω` source ballast. It idles at `98 mA`, draws **zero gate current**, and delivers `8.84 W` into `8 Ω` at `0.54%` THD. The inset compares the hotter, lower-efficiency Class A stage.

- **Plot (`jfet-mosfet-audio-plot.svg`):** four SPICE-verified panels:
  1. **Overdrive harmonics:** bars compare `H2` (teal) and `H3` (orange) for the `J201` stage, `ECC83` triode stage, single-ended MOSFET Class A, and push-pull MOSFET Class AB. Single-ended square-law and triode stages favor `H2`; push-pull cancels `H2` and leaves `H3`.
  2. **High-Z loading:** piezo response curves for `10 kΩ`, `100 kΩ`, and `1 MΩ` input resistance. At `82 Hz`, the `1 MΩ` input reaches `0.982` while `10 kΩ` reaches only `0.051`; the inset shows the guitar-pickup comparison.
  3. **Buffer gain into real loads:** source-follower gain from `600 Ω` to `1 MΩ`. The `ECC88` holds up better into heavy loads because its higher current gives lower `Z_out`; both stay near unity into `10 kΩ` and above.
  4. **Thermal stability:** `log10` current vs. temperature. The fixed-`V_BE` BJT climbs `×1967` (orange), the high-current MOSFET falls `−44%` (teal), and the near-threshold MOSFET rises `+29%` (dashed indigo).

![Four-panel SPICE plot: H2/H3 overdrive harmonics for J201, ECC83, and MOSFET Class A/AB stages; piezo and pickup loading into 1 MOhm; JFET source follower vs. ECC88 cathode follower gain from 600 Ohm to 1 MOhm; and MOSFET vs. BJT current across temperature.](../../figures/jfet-mosfet-audio-plot.svg)

---

## 1. The Solid-State Bridge: Triode → JFET → MOSFET

All three devices are **transconductance** devices: an input voltage controls an output current. The difference is how the control terminal behaves and how current scales with voltage.

| Property | Vacuum triode (`ECC83`) | N-channel JFET (`J201`, `2N5457`) | Power MOSFET (`NMOS` / `PMOS`) | NPN / PNP BJT |
| --- | --- | --- | --- | --- |
| Control terminal | Grid | Gate (reverse-biased junction) | Gate (insulated oxide) | Base (forward-biased junction) |
| DC control current | Nearly zero | Nearly zero (pA–nA leakage) | **Essentially zero** | `µA–mA` (sets bias) |
| Typical audio supply | `200–400 V` | `9–24 V` | `±15–60 V` | `±5–60 V` |
| Transfer law (saturation) | `3/2` power law | **Square law** | **Square law** (above threshold) | Exponential (`e^(V_BE/V_T)`) |
| Normally | Depletion (on at `0 V` grid) | **Depletion** (on at `V_GS = 0`) | **Enhancement** (off below `V_TO`) | Off below `0.6–0.7 V` |
| Input impedance | High (`MΩ` with grid leak) | **High** (`R_G`, typically `1 MΩ+`) | **Very high** (gate resistors) | Moderate (set by bias divider) |
| Best audio role | Voltage gain, power | Hi-Z input, warm overdrive, Fetzer preamp | Class A/AB power, Class D switching | Voltage gain, current buffers |

Roughly speaking, a triode and a JFET are both "depletion-like" voltage valves with a curved, one-sided transfer characteristic — but the JFET does it at `9–24 V` and milliamps, with no heater and no output transformer. That is why `J201` and `2N5457` show up in guitar pedals, piezo buffers, and solid-state "tube" preamps.

For full device syntax, see [J — JFET](../jfet.md) and [M — MOSFET](../mosfet.md).

---

## 2. Why a JFET Sounds Triode-Like: Square Law = Warm `H2`

In saturation, a JFET's drain current follows:

```text
I_D = BETA × (V_GS − V_TO)² = I_DSS × (1 − V_GS / V_P)²
I_DSS = BETA × V_TO²
g_m   = 2 × √(BETA × I_D) = 2 × I_DSS / |V_P| × (1 − V_GS / V_P)
```

With `I_DSS = BETA × V_TO²`: our `J201` model (`VTO = −1.2 V`, `BETA = 0.6 mA/V²`) has `I_DSS = 0.864 mA`; our `2N5457` model (`VTO = −1.8 V`, `BETA = 1.3 mA/V²`) has `I_DSS = 4.21 mA`.

Why does a square law sound "warm"? If you bias near the middle of the curve and push the gate positive, `I_D` increases faster and faster (`quadratic`). Push the gate negative and current compresses toward cutoff. The positive and negative half-cycles are **not symmetric**, so the waveform gains a strong second harmonic (`H2`, one octave above the fundamental). Compare that with a symmetrical rail-to-rail clipper, which flattens both peaks equally and produces odd harmonics (`H3`, `H5`, `H7`).

### SPICE Check 1: J201 JFET vs. ECC83 Triode at About `4%` THD

Both stages are driven to similar total harmonic distortion. The JFET produces the same `H2` as the tube — with **61× less `H3`**.

```spice
JFET and Triode Overdrive Harmonics
.INCLUDE "standard-analog.lib"

* --- 1. Fetzer-style J201 JFET stage (9 V, 1 MOhm gate, ~16x gain) ---
VCC vcc 0 9
VIN_J in_j 0 SIN(0 0.10 1k)
CIN_J in_j gj 100n
RG_J gj 0 1MEG
RD_J vcc dj 22k
RS_J sj 0 2.5k
CS_J sj 0 1u
J1 dj gj sj J201
COUT_J dj out_jfet 100n
RL_J out_jfet 0 1MEG

* --- 2. ECC83 triode stage (250 V, 100k grid) ---
VB bplus 0 250
VIN_T in_t 0 SIN(0 1.0 1k)
RG_T in_t gt 100k
RP_T bplus pt 100k
RK_T kt 0 1.5k
CK_T kt 0 22u
X1 pt gt kt ECC83
CC_T pt out_tube 100n
RL_T out_tube 0 1MEG

.MODEL J201 NJF(VTO=-1.2 BETA=0.6m LAMBDA=2m)
.TRAN 10u 20m 0 10u
.FOUR 1k V(out_jfet) V(out_tube)
.MEAS TRAN pp_jfet PP V(out_jfet) FROM=15m TO=20m
.MEAS TRAN pp_tube PP V(out_tube) FROM=15m TO=20m
.END
```

| Stage | Drive | Output swing | `H2` | `H3` | `THD` |
| --- | ---: | ---: | ---: | ---: | ---: |
| `J201` JFET common-source | `0.10 Vpk` | `3.13 Vpp` | **`3.82%`** | **`0.02%`** | **`3.82%`** |
| `ECC83` triode common-cathode | `1.00 Vpk` | `111.1 Vpp` | **`3.82%`** | **`1.41%`** | **`4.07%`** |

**Read the table:** both stages produce essentially the same `H2` at about `4%` THD, but the JFET's square law is remarkably free of harsh `H3`. The tube still wins on voltage swing (`111 Vpp` vs. `3.13 Vpp`) because it runs at `250 V`; the JFET wins on safety and simplicity at `9 V`.

> **Don't overdo it:** Push the same `J201` stage to `0.30 Vpk` and `THD` climbs to `14.67%`, with `H3 = 11.74%` overtaking `H2 = 7.75%`. The gate starts conducting on positive peaks while the channel cuts off on negative peaks — both sides clip and odd harmonics dominate. Warmth lives at *moderate* overdrive, not maximum drive.

---

## 3. `1 MΩ+` Input Impedance: Guitar & Piezo Pickups

A magnetic guitar pickup is a high-impedance source: roughly `5–10 kΩ` of winding resistance plus `2–4 H` of inductance. A piezo pickup behaves like a small capacitor (`5–20 nF`) in series with a voltage source. Both are easily damaged by a low input impedance:

- **Resistive pickup loading:** `V_in = R_in / (R_s + R_in)`. With `R_s = 10 kΩ`, a `1 MΩ` JFET gate keeps `1 M / (10 k + 1 M) = 0.990` (`−0.09 dB`). A `15 kΩ` BJT bias divider keeps only `15 k / (10 k + 15 k) = 0.600` (`−4.4 dB`) — a big level and tone loss.
- **Piezo high-pass loading:** `f_c = 1 / (2π R_in C_s)`, response `|V_out / V_s| = 1 / √(1 + (f_c / f)²)`. With `C_s = 10 nF`, `R_in = 1 MΩ` gives `f_c = 15.9 Hz` (flat across the audio band), while `10 kΩ` gives `f_c = 1.59 kHz` (thin, bass-shy).

### SPICE Check 2: Guitar Pickup Into JFET Gate vs. BJT Divider

```spice
High-Z Guitar Pickup: JFET Gate vs BJT Divider
VSRC_J p_raw_j 0 DC 0 AC 1
RPICK_J p_raw_j p_j 10k
CIN_J p_j gj 10u
RG_J gj 0 1MEG
VSRC_B p_raw_b 0 DC 0 AC 1
RPICK_B p_raw_b p_b 10k
CIN_B p_b b_in 10u
VCC vcc 0 12
R1_B vcc b_in 82k
R2_B b_in 0 18k
.AC DEC 40 20 20k
.MEAS AC pickup_jfet FIND VM(gj) AT=1k
.MEAS AC pickup_bjt FIND VM(b_in) AT=1k
.END
```

| Input network | Effective `R_in` | Signal kept at `1 kHz` | Loss |
| --- | ---: | ---: | ---: |
| JFET gate + `1 MΩ` leak | `1 MΩ` (plus essentially infinite gate) | **`0.9901`** | `−0.09 dB` |
| BJT divider `82 kΩ / 18 kΩ` | `14.8 kΩ` | **`0.5961`** | `−4.49 dB` |

### SPICE Check 3: Piezo Pickup Into Three Input Resistances

```spice
Piezo Pickup Loading vs Input Resistance
.PARAM rin=1Meg
VPIEZO pz_raw 0 DC 0 AC 1
CPZ pz_raw pz 10n
RIN pz 0 {rin}
.STEP PARAM rin LIST 10k 100k 1Meg
.AC DEC 40 20 20k
.MEAS AC piezo_82 FIND VM(pz) AT=82
.MEAS AC piezo_1k FIND VM(pz) AT=1k
.END
```

| Input resistance | `f_c` with `10 nF` | Response at `82 Hz` | Response at `1 kHz` |
| ---: | ---: | ---: | ---: |
| `10 kΩ` | `1.59 kHz` | `0.051` | `0.532` |
| `100 kΩ` | `159 Hz` | `0.458` | `0.988` |
| `1 MΩ` | `15.9 Hz` | **`0.982`** | **`0.9999`** |

**Design rule:** Give JFET audio inputs a `1 MΩ` or larger gate resistor (or a high-value bias divider whose parallel combination stays above `1 MΩ`). With a `1 MΩ` gate resistor, noise stays low and the pickup sees almost no loading.

---

## 4. The Fetzer Valve: A `9 V` JFET Preamp That Mimics a Triode Stage

The **Fetzer Valve** (popularized by Runoff Groove) adapts a `J201` common-source stage to behave like a `12AX7` gain stage: high input impedance, soft square-law clipping, and a bias point adjusted by trimpots to compensate for JFET spread. A typical topology is:

- `9 V` supply, `1 MΩ` gate leak to ground, `100 nF` input and output coupling.
- Drain resistor `R_D` (here `22 kΩ`) sets gain and drain voltage.
- Source resistor `R_S` (`2.5 kΩ`) sets DC self-bias; a bypass capacitor `C_S` (`1 µF`) restores AC gain.
- In hardware, `R_D` and/or `R_S` often include trimpots so each `J201` lands near `V_D ≈ 4.0–4.5 V`.

### SPICE Check 4: Bias, Gain, and `H2` Warmth

```spice
Fetzer Valve J201 Preamp
VCC vcc 0 9
VIN in 0 DC 0 AC 1 SIN(0 0.10 1k)
CIN in g 100n
RG g 0 1MEG
RD vcc d 22k
RS s 0 2.5k
CS s 0 1u
J1 d g s J201
COUT d out 100n
RLOAD out 0 1MEG
.MODEL J201 NJF(VTO=-1.2 BETA=0.6m LAMBDA=2m)
.OP
.MEAS OP vd MAX V(d)
.MEAS OP vs MAX V(s)
.MEAS OP isup MIN I(VCC)
.AC LIN 1 1k 1k
.MEAS AC gain_1k FIND VM(out) AT=1k
.TRAN 10u 20m 0 10u
.FOUR 1k V(out)
.MEAS TRAN pp_out PP V(out) FROM=15m TO=20m
.END
```

| Quantity | SPICE result | Why it happens |
| --- | ---: | --- |
| Drain voltage `V_D` | **`3.895 V`** | `V_CC − I_D × R_D = 9 − 0.232 mA × 22 kΩ` |
| Source voltage `V_S` | **`0.580 V`** | Sets `V_GS = −0.580 V`; confirmed by `V_S / R_S = 0.232 mA` |
| Supply current `I_D` | **`0.232 mA`** | Self-bias intersection of `R_S` and the `J201` square law |
| Small-signal gain at `1 kHz` | **`15.73×`** (`+23.9 dB`) | `g_m × R_D ≈ 0.746 mS × 22 kΩ ≈ 16.4` |
| Output swing at `0.10 Vpk` | **`3.134 Vpp`** | Slight compression from the square law |
| `H2` / `H3` / `THD` | **`3.82%` / `0.02%` / `3.82%`** | Square-law curvature plus gate-bias asymmetry |

That `3.82%` second harmonic with almost no third harmonic is the JFET's version of tube warmth. If you want a cleaner stage, lower the input drive (or add source degeneration); if you want more grit, raise the drive — but watch `H3` climb as both peaks clip.

### Slow-Motion Freeze-Frame: One `1 kHz` Guitar Note Inside the `9 V` Fetzer Valve

Freeze the `0.10 Vpk` `1 kHz` sine wave at three moments. Because `C_S = 1 µF` holds the source nearly pinned at `+0.580 V` during a `1 kHz` cycle, every millivolt at the gate shifts `V_GS` directly — and `I_D = 0.6 mA/V² × (V_GS + 1.2 V)²` bends the two half-cycles differently:

| Moment of `1 kHz` note | Gate `V_G` | Effective `V_GS` | `V_GS − V_TO` | Drain current `I_D` | Drain `V_D = 9 − I_D·22 kΩ` | AC Output `V_out` |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| **Idle (silence)** | `0.000 V` | `−0.580 V` | `0.620 V` | `0.232 mA` | `3.895 V` | `0.000 V` |
| **Positive input peak (`+0.10 V`)** | `+0.100 V` | `−0.480 V` | `0.720 V` | `0.311 mA` (`+0.079 mA`) | `~2.25 V` | **`−1.644 V`** *(steeper drop)* |
| **Negative input valley (`−0.10 V`)** | `−0.100 V` | `−0.680 V` | `0.520 V` | `0.162 mA` (`−0.070 mA`) | `~5.38 V` | **`+1.490 V`** *(gentler rise)* |

Look at those last two numbers: `+0.10 V` in pushes `I_D` up by **`+0.079 mA`**, while `−0.10 V` in only pulls `I_D` down by **`−0.070 mA`**. That **`154 mV` peak asymmetry** (`−1.644 V` vs. `+1.490 V`) IS the `3.82%` second harmonic (`H2`) — no mystery, pure `(a + b)² = a² + 2ab + b²` parabola arithmetic!

### SPICE Check 4b: Why Real JFET Builds Need Trimpots (`V_TO` Part-to-Part Spread)

One big hardware gotcha separates JFETs from BJTs: **pinch-off voltage `V_TO` and `I_DSS` vary by `2:1` to `3:1` from one part to the next in the very same bag**. Watch what happens when we keep `R_D = 22 kΩ` fixed and step `V_TO` across three realistic `J201` samples (`−0.8 V`, `−1.2 V`, `−1.8 V`):

```spice
JFET VTO Spread and Drain Bias Drift
.PARAM vto=-1.2
VCC vcc 0 9
VIN in 0 DC 0 AC 1
CIN in g 100n
RG g 0 1MEG
RD vcc d 22k
RS s 0 2.5k
CS s 0 1u
J1 d g s J201_VAR
COUT d out 100n
RLOAD out 0 1MEG
.MODEL J201_VAR NJF(VTO={vto} BETA=0.6m LAMBDA=2m)
.STEP PARAM vto LIST -0.8 -1.2 -1.8
.OP
.AC LIN 1 1k 1k
.MEAS OP vd_bias MAX V(d)
.MEAS OP vs_bias MAX V(s)
.MEAS AC gain_1k FIND VM(out) AT=1k
.END
```

| Sample `V_TO` | Drain bias `V_D` (fixed `22 kΩ`) | Source `V_S` | `1 kHz` gain | What happens on a real pedalboard |
| ---: | ---: | ---: | ---: | --- |
| `−0.8 V` *(low-`I_DSS` part)* | **`6.08 V`** | `0.332 V` | `12.0×` | Biased high toward `+9 V`; lower gain, early positive-peak clipping |
| `−1.2 V` *(nominal target)* | **`3.89 V`** | `0.580 V` | **`15.7×`** | Sweet spot near mid-supply (`43%` of `9 V`) |
| `−1.8 V` *(high-`I_DSS` part)* | **`1.28 V`** | `0.877 V` | **`0.73×`** | **Crushed into triode!** `V_DS ≈ 0.41 V`, gain collapses below unity |

**Practical takeaway:** Never hard-solder a fixed `R_D` into a discrete JFET preamp unless you pre-measure every transistor's `V_P` and `I_DSS`. Real Fetzer Valve PCBs put a **`25 kΩ–50 kΩ` trimpot** in place of `R_D` and dial each transistor until a multimeter reads `V_D ≈ 4.5 V` (`V_DD / 2`). Try it interactively in Tab 1 of the [JFET & MOSFET Audio Workbench](../../interactive/jfet-mosfet-audio-lab.html) or run the full standalone [Fetzer Valve Cookbook Recipe](../../../../circuits/cookbook/pure-spice/jfet-fetzer-valve-preamp/README.md).

---

## 5. JFET Source Follower vs. Tube Cathode Follower

A source follower takes the output from the **source** with the drain tied to the supply. It looks and behaves like a tube cathode follower:

- **Gain just below `1×`**, non-inverting (`0°`).
- **Very high input impedance** (set by the gate bias network; no grid/gate current).
- **Low output impedance** set by `1 / g_m` in parallel with the source resistor (or active load).
- **Output load sensitivity:** gain `≈ g_m R_L' / (1 + g_m R_L')`, where `R_L'` is the parallel combination of source bias resistance and external load. A lower `g_m` (lower bias current) means a higher `Z_out` and an earlier drop into heavy loads.

### SPICE Check 5: Same Buffer Role, Two Technologies

```spice
JFET Source Follower vs ECC88 Cathode Follower
.INCLUDE "standard-analog.lib"
.PARAM rload=1Meg
VIN in 0 DC 0 AC 1

* --- JFET source follower: +24 V, ~2.6 mA, 1 MOhm gate bias ---
VCCJ vccj 0 24
CINJ in gj 10u
RGJ1 vccj gj 2Meg
RGJ2 gj 0 2Meg
J1 vccj gj sj J2N5457
RSJ sj 0 4.7k
COUTJ sj outj 10u
RLOADJ outj 0 {rload}

* --- ECC88 cathode follower: +220 V, ~10.7 mA, bootstrapped grid ---
VBT b 0 220
CINT in gt 1u
RGT gt bias 470k
X1 b gt kt ECC88
RK1 kt bias 220
RK2 bias 0 10k
COUTT kt outt 47u
RLOADT outt 0 {rload}

.MODEL J2N5457 NJF(VTO=-1.8 BETA=1.3m LAMBDA=2m)
.STEP PARAM rload LIST 1Meg 10k 2k 600
.OP
.AC LIN 1 1k 1k
.MEAS OP vj_dc MAX V(sj)
.MEAS OP vt_dc MAX V(kt)
.MEAS OP iq_j MIN I(VCCJ)
.MEAS OP iq_t MIN I(VBT)
.MEAS AC gain_j FIND VM(outj) AT=1k
.MEAS AC gain_t FIND VM(outt) AT=1k
.END
```

| Load `R_load` | `2N5457` source follower | `ECC88` cathode follower |
| ---: | ---: | ---: |
| `1 MΩ` | **`0.9448×`** | **`0.9580×`** |
| `10 kΩ` | `0.9218×` | `0.9482×` |
| `2 kΩ` | `0.8391×` | `0.9106×` |
| `600 Ω` | **`0.6651×`** | **`0.8162×`** |
| Drop from `1 MΩ` to `600 Ω` | `−3.05 dB` | `−1.39 dB` |
| Estimated `Z_out` | **`≈ 252 Ω`** | **`≈ 104 Ω`** |
| DC bias current | `2.64 mA` at `+24 V` | `10.66 mA` at `+220 V` |

*Output impedance from the table:* `Z_out = R_load × (A_unloaded / A_loaded − 1) = 600 Ω × (0.9448 / 0.6651 − 1) ≈ 252 Ω` for the JFET, and `≈ 104 Ω` for the `ECC88`.

**What the comparison teaches:**

- Both are excellent unity-gain buffers with high input impedance and `0°` phase.
- The JFET buffer is safe, low-voltage, and cheap — perfect for a guitar pedal input or an interstage buffer driving `10 kΩ` and up.
- The tube buffer is stiffer into `600 Ω` because it runs `4×` the current and `9×` the voltage. To match it with JFETs, run more current, parallel devices, bootstrap the source resistor, or follow the JFET with a MOSFET/BJT/op-amp buffer.

For a deeper tube-only walkthrough, see [Tube Cathode Follower](../tubes/tube-topology-cathode-follower.md).

---

## 6. Power MOSFETs: Zero Gate Current, Class A/AB Stages, and Efficiency

An enhancement-mode power MOSFET turns on when `V_GS` exceeds its threshold `V_TO`. In saturation:

```text
I_D = ½ × KP × (V_GS − V_TO)²
g_m = KP × (V_GS − V_TO) = √(2 × KP × I_D)
```

Because the gate is insulated by oxide, **DC gate current is zero**. Input impedance is set entirely by external gate-bias resistors, and the gate looks like a small capacitance at audio frequencies. That is ideal for a power output stage: the driver only has to swing a voltage into a gate capacitor.

### Class A vs. Class AB vs. Class B

| Class | Idle bias | Conduction angle | Efficiency (practical) | Distortion signature | Audio role |
| --- | --- | --- | --- | --- | --- |
| **A** | Large (`I_D > I_peak`) | `360°` (always on) | Low (`~10–30%`) | Lowest crossover; single-ended favors `H2` | Small power, simple, hot |
| **AB** | Small but nonzero | Slightly more than `180°` per device | Good (`~45–65%`) | Push-pull cancels even `H2`; low `H3` | Loudspeaker power amps |
| **B** | Zero | `180°` per device | Highest (theoretical) | Crossover notch; strong `H3`, `H5`, `H7` | Rarely used directly in audio |

### SPICE Check 6: Complementary Class AB vs. Class B Into `8 Ω`

This educational Level-1 MOSFET model uses `VTO = ±2.5 V` and `KP = 0.5 A/V²`. Each device has a `0.22 Ω` source ballast resistor. The Class AB gates are biased `3.05 V` above and below the drive node; the Class B gates are tied directly to the drive node.

```spice
MOSFET Class AB vs Class B Output Stage
VCC_AB vcc_ab 0 20
VEE_AB 0 vee_ab 20
VCC_B vcc_b 0 20
VEE_B 0 vee_b 20
VIN drive 0 DC 0 AC 1 SIN(0 14 1k)

* --- Class AB: gates biased 3.05 V apart from the drive node ---
VGN_AB drive gn_ab DC -3.05
VGP_AB drive gp_ab DC 3.05
M_NA vcc_ab gn_ab sn_a sn_a MN
M_PA vee_ab gp_ab sp_a sp_a MP
RSN_A sn_a out_ab 0.22
RSP_A sp_a out_ab 0.22
RL_AB out_ab 0 8

* --- Class B: both gates tied to drive (zero idle bias) ---
VGN_B drive gn_b DC 0
VGP_B drive gp_b DC 0
M_NB vcc_b gn_b sn_b sn_b MN
M_PB vee_b gp_b sp_b sp_b MP
RSN_B sn_b out_b 0.22
RSP_B sp_b out_b 0.22
RL_B out_b 0 8

.MODEL MN NMOS(LEVEL=1 VTO=2.5 KP=0.5 LAMBDA=0.02)
.MODEL MP PMOS(LEVEL=1 VTO=-2.5 KP=0.5 LAMBDA=0.02)

.OP
.MEAS OP ig_ab_n MAX I(VGN_AB)
.MEAS OP ig_ab_p MAX I(VGP_AB)
.MEAS OP iq_ab MIN I(VCC_AB)
.MEAS OP vout_ab_dc MAX V(out_ab)

.AC LIN 1 1k 1k
.MEAS AC gain_ab FIND VM(out_ab) AT=1k
.MEAS AC gain_b FIND VM(out_b) AT=1k

.TRAN 5u 5m 0 5u
.MEAS TRAN vrms_ab RMS V(out_ab) FROM=3m TO=5m
.MEAS TRAN vrms_b RMS V(out_b) FROM=3m TO=5m
.MEAS TRAN pp_ab PP V(out_ab) FROM=3m TO=5m
.MEAS TRAN pp_b PP V(out_b) FROM=3m TO=5m
.MEAS TRAN isup_ab AVG I(VCC_AB) FROM=3m TO=5m
.MEAS TRAN isup_b AVG I(VCC_B) FROM=3m TO=5m
.FOUR 1k V(out_ab) V(out_b)
.END
```

| Quantity | Class AB stage | Class B stage |
| --- | ---: | ---: |
| Idle current (each device) | **`97.7 mA`** | `≈ 0 mA` |
| Gate current (`I(VGN)`, `I(VGP)`) | **`0 A`** | `0 A` |
| DC output offset | `≈ 0 V` | `≈ 0 V` |
| Small-signal AC gain at `1 kHz` | `0.843×` | `0` (both devices off at `0 V` small signal) |
| Output swing at `14 Vpk` drive | `23.89 Vpp` | `18.57 Vpp` |
| Output RMS into `8 Ω` | **`8.409 V`** | `6.121 V` |
| Output power (`V_rms² / R_L`) | **`8.84 W`** | `4.68 W` |
| Supply average current (per rail) | `0.4776 A` | `0.3211 A` |
| Total DC power (`2 × 20 V × I_avg`) | `19.10 W` | `12.84 W` |
| Efficiency (`P_out / P_DC`) | **`46.3%`** | `36.5%` |
| `THD` at `1 kHz` | **`0.544%`** | **`13.80%`** |
| `H2` / `H3` / `H5` | `0.00%` / `0.54%` / `0.08%` | `0.00%` / `12.02%` / `5.74%` |

**Read the table:**

- **Zero gate current** is confirmed by `ig_ab_n = ig_ab_p = 0`: the driver sees only gate capacitance, not a DC load.
- **Push-pull cancels even harmonics.** Both stages are symmetric, so `H2 ≈ 0`; any distortion appears as odd `H3` (`0.54%` for AB vs. `12.0%` for B).
- **Class B has a crossover dead zone.** With no idle bias, both devices are off near `0 V`, so the output refuses to follow small signals and the `14 Vpk` waveform gets a flat notch on every zero crossing (`13.8%` THD).
- **The efficiency formula uses both rails:** `P_DC = V_CC × I_CC,avg + |V_EE| × I_EE,avg = 2 × 20 V × 0.4776 A ≈ 19.1 W`. The `8.84 W` output is `46%` of that — sensible for a `±20 V` stage swinging to `±12 Vpk`, well below the `±20 V` rail limit.

> **Hardware Rule — Always Fit Gate Stopper Resistors (`100–470 Ω`):**
> In an ideal SPICE schematic you can wire a driver straight to a MOSFET gate, but on a real PCB a power MOSFET has high transconductance (`g_m`), large input capacitance (`C_iss ≈ 0.5–3 nF`), and drain-to-gate feedback capacitance (`C_rss`). Together with just a few centimeters of PCB trace inductance (`20–50 nH`), an undamped gate forms a textbook **VHF parasitic oscillator (`10–50 MHz`)** that can overheat or destroy the output stage even with no audio playing!
> Solder a non-inductive **`100–470 Ω` gate stopper resistor** *directly at each MOSFET's gate lead* (`f_LP = 1 / (2π · 220 Ω · 1.2 nF) ≈ 600 kHz` — invisible to `20 Hz–20 kHz` audio, lethal to `20 MHz` oscillation).

### SPICE Check 7: Class A Single-Ended MOSFET Source Follower

A single-ended Class A stage avoids crossover distortion entirely by keeping one device conducting all the time. Here a `1.2 A` current sink biases the MOSFET, and a `1000 µF` capacitor removes the DC offset before the `8 Ω` load.

```spice
Class A Single-Ended MOSFET Source Follower
VCC vcc 0 20
VG gate 0 DC 4.69 AC 1 SIN(0 6 1k)
M1 vcc gate out out MN
ISINK out 0 1.2
COUT out load 1000u
RLOAD load 0 8
.MODEL MN NMOS(LEVEL=1 VTO=2.5 KP=0.5 LAMBDA=0.02)
.OP
.MEAS OP iq_a MIN I(VCC)
.MEAS OP vout_a_dc MAX V(out)
.AC LIN 1 1k 1k
.MEAS AC gain_a FIND VM(load) AT=1k
.TRAN 5u 5m 0 5u
.MEAS TRAN vrms_a RMS V(load) FROM=3m TO=5m
.MEAS TRAN pp_a PP V(load) FROM=3m TO=5m
.MEAS TRAN isup_a AVG I(VCC) FROM=3m TO=5m
.FOUR 1k V(load)
.END
```

| Quantity | Class A single-ended result |
| --- | ---: |
| Idle current | **`1.20 A`** |
| DC output before coupling capacitor | `0.334 V` |
| Small-signal gain at `1 kHz` | `0.901×` |
| Output RMS into `8 Ω` | `3.825 V` |
| Output power | **`1.83 W`** |
| Supply average current | `1.194 A` |
| Total DC power (`20 V × 1.194 A`) | `23.88 W` |
| Efficiency | **`7.7%`** |
| `THD` / `H2` / `H3` | **`0.485%` / `0.477%` / `0.081%`** |

**The trade is dramatic:** Class A gives a clean, `H2`-dominant waveform with no crossover notch, but the `1.2 A` idle current burns `23.9 W` to deliver `1.83 W` to the speaker (`7.7%` efficiency). Class AB delivered `8.84 W` (`46%` efficiency) with only `0.54%` THD and a `98 mA` idle. That is why loudspeaker amplifiers use Class AB (or Class D), while Class A is reserved for low-power, low-distortion stages.

---

## 7. Thermal Stability: Why Lateral Audio MOSFETs Don't Run Away (and BJTs Do)

A BJT's collector current depends exponentially on `V_BE`, and `V_BE` for a given current falls by about `−2 mV/°C`. If `V_BE` is fixed by a bias network, a hotter transistor draws **more** current, which makes it hotter still: **thermal runaway**. Emitter ballast resistors (`0.22 Ω` here) add local negative feedback, but fixed-`V_BE` bias still climbs steeply.

A MOSFET's temperature behavior is a competition between two effects:

- **Threshold `V_TO` falls with temperature** → tends to increase drain current (positive tempco).
- **Carrier mobility falls with temperature (`KP` drops)** → tends to reduce drain current (negative tempco).

At low gate overdrive (near threshold), the threshold effect dominates: current **rises** with temperature. At high gate overdrive, mobility dominates: current **falls** with temperature. The crossing point is the **zero-temperature-coefficient (ZTC) bias point**. Lateral audio MOSFETs (`2SK1058`/`2SJ162`) are designed and biased so their operating current sits in the negative-tempco region. Vertical switching MOSFETs (`IRFP240`/`IRFP9240`) have very high current density and low `R_DS(on)`, which often puts typical audio bias in the positive-tempco region; they need source ballast and thermal bias tracking.

### SPICE Check 8: Fixed-Bias Current Across `−40 °C` to `125 °C`

```spice
Thermal Stability: MOSFET vs BJT
* --- 1. High-current MOSFET: VGS = 4.0 V (negative tempco) ---
VCCM1 vccm1 0 20
VG1 gate1 0 4.0
M1 vccm1 gate1 0 0 MN
* --- 2. Near-threshold MOSFET: VGS = 2.8 V (positive tempco) ---
VCCM2 vccm2 0 20
VG2 gate2 0 2.8
M2 vccm2 gate2 0 0 MN
* --- 3. Fixed-VBE BJT with 0.22 Ohm emitter ballast ---
VCCQ vccq 0 20
VB base 0 0.65
Q1 vccq base e QN
RE e 0 0.22
.MODEL MN NMOS(LEVEL=1 VTO=2.5 KP=0.5 LAMBDA=0.02)
.MODEL QN NPN(IS=1e-12 BF=100 VAF=100)
.TEMP -40 25 85 125
.OP
.MEAS OP id_high MIN I(VCCM1)
.MEAS OP id_low MIN I(VCCM2)
.MEAS OP ic_bjt MIN I(VCCQ)
.END
```

| Device / bias | `−40 °C` | `25 °C` | `85 °C` | `125 °C` | Change |
| --- | ---: | ---: | ---: | ---: | ---: |
| MOSFET, `V_GS = 4.0 V` (high current) | `1.053 A` | `0.793 A` | `0.652 A` | `0.585 A` | **`−44%` (self-limiting)** |
| MOSFET, `V_GS = 2.8 V` (near threshold) | `28.2 mA` | `31.4 mA` | `34.4 mA` | `36.4 mA` | **`+29%` (positive tempco)** |
| BJT, fixed `V_BE = 0.65 V` + `0.22 Ω` ballast | `0.276 mA` | `53.6 mA` | `312.9 mA` | `543.2 mA` | **`×1967` (runaway)** |

**What the numbers mean:**

- The high-current MOSFET is **self-limiting**: when it gets hot, its current drops from `1.05 A` to `0.59 A`, reducing dissipation. That is why lateral audio MOSFETs can be paralleled with simple source resistors (and why a proper thermal design still checks the SOA).
- The near-threshold MOSFET rises only `+29%` over `165 °C` — mild in this model, but proof that "MOSFET" does not automatically mean "negative tempco." Moving the gate bias higher (more current) crosses through the ZTC point (around `V_GS ≈ 2.9 V`, `~56 mA` in this model) into the safe region.
- The BJT with fixed `V_BE` multiplies its current by nearly **2000×** across the same temperature span. Real designs use `V_BE`-tracking bias diodes/transistors plus emitter ballast to prevent this; never tie a power BJT base to a fixed voltage without thermal feedback.

---

## 8. Switching Speed: Gate Charge vs. Base Storage

A power MOSFET's gate is a capacitor. Switching it is fast: the driver only supplies current `I = C × dV/dt` to charge and discharge the gate. A saturated BJT, by contrast, stores charge in its base region; turning it off requires removing that stored charge (storage time), which can be microseconds for a power device.

### SPICE Check 9: MOSFET vs. BJT Low-Side Switch

Both switches drive a `10 Ω` load from `10 V` with a `5 V` pulse. The MOSFET has a `100 Ω` gate resistor and `1 nF` gate capacitance; the BJT has a `220 Ω` base resistor, `1 nF` base capacitance, and a `100 ns` forward transit time to represent charge storage.

```spice
Switching Speed: MOSFET vs BJT Low-Side Switch
VDD vdd 0 10
VIN in 0 PULSE(0 5 1u 10n 10n 40u 100u)
* --- MOSFET switch: 100 Ohm gate resistor + 1 nF gate capacitance ---
RG in g 100
CGS g 0 1n
M1 out_m g 0 0 MN
RL_M vdd out_m 10
* --- BJT switch: 220 Ohm base resistor + 1 nF base capacitance ---
RB in b 220
CBE b 0 1n
Q1 out_q b 0 QN
RL_Q vdd out_q 10
.MODEL MN NMOS(LEVEL=1 VTO=2.5 KP=2 LAMBDA=0.01)
.MODEL QN NPN(IS=1e-12 BF=100 TF=100n CJE=50p CJC=10p)
.TRAN 1n 100u 0 1n
.MEAS TRAN delay_m TRIG V(in) VAL=2.5 RISE=1 TARG V(out_m) VAL=5 FALL=1
.MEAS TRAN delay_q TRIG V(in) VAL=2.5 RISE=1 TARG V(out_q) VAL=5 FALL=1
.MEAS TRAN off_m TRIG V(in) VAL=2.5 FALL=1 TARG V(out_m) VAL=5 RISE=1
.MEAS TRAN off_q TRIG V(in) VAL=2.5 FALL=1 TARG V(out_q) VAL=5 RISE=1
.END
```

| Transition | MOSFET switch | BJT switch | Speed ratio |
| --- | ---: | ---: | ---: |
| Turn-on delay + output fall | **`101.7 ns`** | `2.97 µs` | **`29×` faster** |
| Turn-off delay + output rise | **`45.0 ns`** | `4.77 µs` | **`106×` faster** |

**Practical interpretation:**

- The MOSFET's speed is limited by the gate resistor and total gate charge (`Q_g`); use a low-impedance gate driver and a small gate resistor for fast switching, but keep enough gate resistance (`10–100 Ω`) to damp gate ringing and EMI.
- The BJT's saturated turn-off is dominated by base charge storage (`T_F`) and junction capacitance. Power BJTs need negative base drive or Baker clamps for fast turn-off, and continuous base current during on-time.
- For **Class D / switching audio** and SMPS work, vertical MOSFETs are the default for their low `R_DS(on)` and fast switching. For **linear Class A/AB audio**, lateral MOSFETs trade some `R_DS(on)` and speed for lower transconductance and better negative tempco linearity.
- The gate's zero DC current does **not** mean zero AC drive requirement: at `100 kHz–1 MHz`, charging and discharging `Q_g` still takes real peak current from the driver. Datasheets specify `Q_g`, `C_iss`, `C_rss`, and `R_g` for this reason.

---

## 9. Practical Design Rules & Datasheet Decoder

| Design goal | Recommended choice | Key rules |
| --- | --- | --- |
| Guitar / piezo input buffer | N-JFET source follower (`2N5457`, `J201`, `LSK170`) | Use `R_G ≥ 1 MΩ`; keep gate-source voltage negative; bypass or bootstrap the source resistor for gain near `1×`. |
| Warm JFET overdrive | `J201` common-source / Fetzer Valve | Bias drain near mid-supply; `1 MΩ` gate; `100 nF–1 µF` coupling; expect `H2` warmth at moderate drive and `H3` if slammed. |
| JFET source follower driving `600 Ω` | Higher idle current or parallel JFETs; follow with BJT/MOSFET/op-amp buffer | `Z_out ≈ 1 / g_m`; at `2.6 mA` it is `~250 Ω`, giving `~0.67×` into `600 Ω`. |
| Low-power Class A speaker stage | MOSFET source follower with current-source/choke load | Expect low efficiency (`~8–20%`), strong `H2` from single-ended asymmetry, and high idle heat. |
| Class AB speaker stage | Complementary lateral MOSFETs (`2SK1058`/`2SJ162`) or vertical parts with thermal tracking | Set idle current to eliminate crossover (`~50–150 mA`); use `0.22–0.47 Ω` source ballast; check `V_GS` tempco and SOA. |
| High-efficiency switching / Class D | Vertical MOSFETs (`IRFP240`/`IRFP9240`, logic-level types) | Drive gate hard (`Q_g`, `C_iss`); keep gate loop short; use gate resistor and bootstrap/high-side driver; account for switching losses. |
| Thermal design | BJTs: emitter ballast + `V_BE` sensor; MOSFETs: verify ZTC region | Measure/check current at cold and hot extremes; a fixed-`V_BE` BJT and a near-threshold vertical MOSFET can both run away. |

### Reading a JFET or MOSFET Datasheet

| Datasheet symbol | What it tells you | Audio rule of thumb |
| --- | --- | --- |
| `V_GS(off)` / `V_GS(th)` | Gate voltage where the channel turns off / starts to conduct | JFET: negative pinch-off; MOSFET: positive threshold. Bias well above threshold for negative tempco (MOSFET) or comfortably above cutoff (JFET). |
| `I_DSS` (JFET) | Drain current at `V_GS = 0` | Sets self-bias resistor roughly `R_S ≈ abs(V_GS) / I_D`; expect large unit-to-unit spread (`3:1` common), so trimpots are normal. |
| `g_fs` / `g_m` | Forward transconductance | Higher `g_m` → more gain and lower follower `Z_out`; JFETs `1–10 mS`, power MOSFETs `1–20 S`. |
| `C_iss`, `C_rss`, `Q_g` | Input/reverse-transfer capacitance and total gate charge | Sets high-frequency loading and switching drive current; `Q_g` matters for Class D and fast switching. |
| `R_DS(on)` | Drain-source on-resistance at a specified `V_GS` | Lower is better for switching/Class D; less critical for linear Class A/AB (use transconductance and SOA instead). |
| `P_D`, `SOA`, derating curve | Safe thermal limits | Always check at the worst-case ambient and signal crest factor; MOSFETs can still fail thermally despite negative tempco if the heatsink is undersized. |

---

## Try It Yourself

1. **Change the JFET model in the Fetzer Valve.** Replace `J201` with `2N5457` (`VTO = −1.8 V`, `BETA = 1.3 mA/V²`) and find a new `R_S`/`R_D` pair that lands `V_D` near `4.0 V`. What happens to the gain and `H2`?
2. **Load the JFET source follower harder.** Change `RLOADJ` and `RLOADT` in SPICE Check 5 from `600 Ω` to `300 Ω`. Predict which buffer drops below `0.5×` first using `Z_out = 252 Ω` vs. `104 Ω`, then verify.
3. **Sweep the Class AB bias.** In SPICE Check 6, change `VGN_AB`/`VGP_AB` from `±3.05 V` to `±2.8 V` and `±3.3 V`. Watch idle current, `H3`, and efficiency move; find the bias that minimizes `THD` without excessive idle heat.
4. **Add pickup inductance.** In SPICE Check 2, insert `L_PICK p_raw_j p_cur 2.5` (and `p_raw_b` likewise) in series with each `10 kΩ` pickup resistance. Does the `1 MΩ` JFET input preserve more high-frequency resonance than the `15 kΩ` BJT divider?
5. **Find the zero-tempco point.** In SPICE Check 8, step `VG2` through `2.8 V`, `2.9 V`, `3.0 V`, and `4.0 V`; which gate voltage gives nearly equal current at `−40 °C` and `125 °C`?
6. **Make a `600 Ω`-capable JFET buffer.** Parallel two `2N5457` source followers (they share the gate input) and halve `R_S` to keep bias. How much does `Z_out` drop, and how much does the `600 Ω` gain recover?

---

## Remember This

- **Square-law = `H2` warmth.** JFETs (`2N5457`, `J201`) and triodes both produce mostly even second harmonic at moderate overdrive; both can produce odd `H3` when pushed into symmetric clipping.
- **High input impedance is a JFET/MOSFET superpower.** Set `R_G` to `1 MΩ+` for guitar and piezo; a `15 kΩ` BJT divider loses `4.5 dB` from a `10 kΩ` pickup.
- **A source follower is a cathode follower's solid-state twin.** Gain `< 1×`, non-inverting, high `Z_in`, and `Z_out ≈ 1/g_m`; higher current buys lower output impedance. Our `2N5457` ran at `2.6 mA` (`Z_out ≈ 252 Ω`); an `ECC88` at `10.7 mA` reached `≈ 104 Ω`.
- **The Fetzer Valve is a `9 V` triode impression.** `J201` + `1 MΩ` gate + `22 kΩ` drain + `2.5 kΩ` bypassed source gave `15.7×` gain and `3.82%` `H2` with only `0.02%` `H3` at `0.10 Vpk`; don't overdrive it into `H3`.
- **MOSFET gates draw zero DC current and switch fast.** Complementary Class AB MOSFETs delivered `8.84 W` into `8 Ω` at `0.54%` THD and `46%` efficiency; Class B suffered `13.8%` crossover THD, and Class A burned `1.2 A` idle for only `1.83 W` (`7.7%` efficiency).
- **Thermal stability depends on bias.** Fixed-`V_BE` BJTs run away (`×1967` over `−40…125 °C`); high-current MOSFETs self-limit (`−44%`), but near-threshold MOSFETs rise (`+29%`). Use emitter/source ballast and thermal bias tracking.
- **Vertical MOSFETs for switching, lateral MOSFETs for linear audio.** Check `Q_g`, `C_iss`, `R_DS(on)`, `SOA`, and the zero-tempco point before choosing a part.

---

## Where to Go Next

- [Interactive JFET & MOSFET Audio Workbench](../../interactive/jfet-mosfet-audio-lab.html) — offline 4-tab simulator for Fetzer Valve `V_TO` spread & `H2`, piezo/pickup loading, Class A/AB/B power MOSFETs, and thermal ZTC curves.
- [JFET Fetzer Valve 9 V Preamp Cookbook Recipe](../../../../circuits/cookbook/pure-spice/jfet-fetzer-valve-preamp/README.md) — standalone pure-SPICE `.cir`, SchemDraw schematic, verified measurements, and response plot.
- [Heat in Tube & Transistor Audio Circuits](audio-thermal-heat-management-junior-guide.md) ([interactive thermal lab](../../interactive/audio-thermal-heat-lab.html)) — heatsink sizing (`T_J = T_A + P·R_θJA`), Class AB's `40%` heat trap, red-plating, and thermal runaway.
- [Transistor vs. Tube Audio](transistor-vs-tube-audio-junior-guide.md) — compare triode, JFET, and BJT clipping, harmonics, and speaker damping in one guide.
- [Transistor Preamps](transistor-preamp-junior-guide.md) — BJT and JFET input stages, impedance matching, and emitter/source followers.
- [Transistor Power Amps & Speakers](transistor-amp-speaker-power-junior-guide.md) — Class AB output stages, thermal stability, and `8 Ω` speaker drive.
- [Tube Cathode Follower](../tubes/tube-topology-cathode-follower.md) — the full tube-side derivation of the unity-gain buffer and `Z_out ≈ 1 / g_m`.
- [Microphones & Pickups](audio-basics-microphones-pickups.md) — source impedance, piezo capacitance, and phantom power.
- [J — JFET](../jfet.md) and [M — MOSFET](../mosfet.md) — device syntax, model parameters, and MNA stamps.
- [Audio Noise & Distortion Troubleshooter](audio-noise-distortion-troubleshooter-junior-guide.md) — trace hiss, hum, and harmonic distortion in your own netlists.
