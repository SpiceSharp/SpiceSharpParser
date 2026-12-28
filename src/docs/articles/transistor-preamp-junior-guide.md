# Junior Guide & Lab: Transistor Preamps (Biasing, Split `R_E`, `Z_in`, Buffers & Quiet Rails)

[Open Interactive Preamp Lab](../interactive/transistor-preamp-lab.html) · [BJT Audio Preamp Cookbook](../../../circuits/cookbook/pure-spice/bjt-audio-preamplifier/README.md) · [Next: Transistor Power Amps & Speakers →](transistor-amp-speaker-power-junior-guide.md) · [BJT Reference](bjt.md)

**A microphone, electric guitar pickup, or vinyl cartridge produces a tiny
whisper — often just `1 mV` to `100 mV` — and collapses the instant you ask it
for heavy current. A speaker power amp wants `1 V` to `5 V` of clean audio.**

The bridge in between is the **Transistor Preamp**. Unlike a speaker power amp
([Transistor Amps & Speakers Guide](transistor-amp-speaker-power-junior-guide.md))
that pushes **amps** of current through an `8 Ω` voice coil on big heatsinks, a
preamp runs cool on **`0.5–3 mA`** and solves four completely different puzzles:
1. **Lock DC bias near `V_CC / 2`** even when two transistors with the exact
   same part number (`2N3904`) have `β = 100` vs. `β = 400`!
2. **Build clean, predictable voltage gain (`10×–50×`)** without turning a
   `15 mV` guitar note into `10%+` fuzzy distortion (**the Split-`R_E` trick!**).
3. **Preserve high input impedance (`Z_in`)** so passive guitar pickups or
   sensors don't lose volume and treble (**BJT vs. Emitter-Follower vs. `1 MΩ`
   JFET!**).
4. **Stay whisper-quiet** — rejecting `120 Hz` power-rail hum and keeping
   thermal/shot noise low!

> **Explore every knob live!** Open the offline
> [Transistor Preamp Interactive Workbench](../interactive/transistor-preamp-lab.html)
> to drag transistor `β` from `80` to `450` and watch naive 1-resistor bias
> slam straight into saturation, sweep `R_E1` from fuzzy full-bypass to
> crystal-clean Split-`R_E`, test `10 kΩ` pickup loading, and kill `120 Hz`
> rail hum with one RC filter!

---

## 1. Preamp vs. Power Amp (The Microscope vs. The Forklift)

| Job | Transistor Preamp (`2N3904`, `BC549C`, `J201`) | Transistor Power Amp (`TIP31/32`, `2SC5200`) |
| --- | --- | --- |
| **Primary goal** | **Voltage gain (`10×–100×`, `20–40 dB`)** + low noise | **Current gain (`1–15 A`)** into `4–8 Ω` speakers |
| **Typical input level** | Tiny: `1 mV` (mic) · `50 mV` (guitar) · `200 mV` (line) | Big: `0.5 V – 2.0 V` (line level from preamp!) |
| **Quiescent current** | **`0.2 – 3 mA`** (tiny plastic TO-92, no heatsink!) | `20 – 100 mA` idle, `1 – 10 A` peaks (big heatsinks!) |
| **Desired `Z_in` / `Z_out`** | High `Z_in` (`10 kΩ – 1 MΩ`), medium `Z_out` (`50 Ω – 5 kΩ`) | Medium `Z_in` (`10 – 47 kΩ`), **ultra-low `Z_out` (`< 0.1 Ω`)** |
| **Power supply ripple?** | **Critical!** `+30 dB` gain amplifies rail hum `30×`! | Moderate (`4,700–10,000 µF` main reservoir caps) |

---

## 2. Inside a Common-Emitter (`CE`) Preamp — And the `β`-Spread Bias Trap

Look at the classic single-supply `+12 V` Common-Emitter preamp (also modeled
in full in the [BJT Audio Preamplifier Cookbook](../../../circuits/cookbook/pure-spice/bjt-audio-preamplifier/README.md)):

### Trap #1: Why Naive Single-Resistor Bias Fails in Real Life

A textbook beginner sometimes wires just **one** big resistor (`R_B = 1.5 MΩ`)
from `+12 V` to the base and ties the emitter straight to ground (`0 V`). At
`β = 170`, `I_B ≈ 7.5 µA`, `I_C = β · I_B ≈ 1.28 mA`, and `V_C ≈ 6.0 V` —
looks fine on paper!

Now buy a bag of ten real `2N3904` transistors. Datasheets specify `β` anywhere
from **`100` to `400`** (and `β` climbs further as the transistor warms up!):
- With `β = 100`: `I_C = 0.75 mA` → `V_C = 8.5 V` (early top-rail clipping!).
- With `β = 400`: `I_C` tries to hit `3.0 mA`, slamming **`V_C` straight down
  into hard saturation (`~0.1 V`)** — your preamp outputs dead silence!

### The Fix: Voltage-Divider Bias (`R1`, `R2`) + Emitter Degeneration (`R_E`)

Instead of relying on tiny, unpredictable base current `I_B`, use a **stiff
voltage divider** (`R1 = 82 kΩ`, `R2 = 18 kΩ`) to pin the base near
**`V_B ≈ 2.1 V`**, and put an emitter resistor **`R_E ≈ 1.04 kΩ`** underneath
the emitter:

1. Because the emitter automatically sits one diode drop below the base
   (`V_E = V_B − 0.67 V ≈ 1.44 V`), emitter current is locked purely by Ohm's
   law:
   ```text
   I_E  =  (V_B − 0.67 V) / R_E  ≈  1.44 V / 1.04 kΩ  ≈  1.38 mA
   ```
2. Notice **`β` vanished from the equation!** Swap a `β = 100` part for a
   `β = 400` part and `V_C = V_CC − I_C · R_C` barely budges from `~5.8 V` to
   `~5.5 V` — right in the center of the `12 V` supply for maximum clean
   headroom! (See the schematic diagram and curve below.)

![Side-by-side schematic comparing a beta-sensitive 1-resistor bias common-emitter stage against a stiff voltage-divider stage with split emitter resistor RE1/RE2 and bypass capacitor CE.](../figures/transistor-preamp-topology-diagram.svg)

---

## 3. The Split-`R_E` Secret: Trading Excess Gain for `20×` Lower Distortion!

Once `R_E = 1.04 kΩ` locks the DC operating point, what happens to **AC audio
gain**?

- **Case 1 — Unbypassed `R_E` (`No C_E`):** The emitter wiggles up and down
  with the base signal, locking gain cleanly to **`|A_v| ≈ (R_C || R_L) /
  (R_E + r_e) ≈ 4.0×`** (`12 dB`). Ultra-clean (`THD < 0.05%`), high `Z_in`,
  but often too little gain for a mic or guitar!
- **Case 2 — Fully Bypassed `R_E` (`C_E = 100 µF` straight across all of `R_E`):**
  At audio frequencies `C_E` shorts the emitter straight to AC ground! Now only
  the transistor's tiny internal dynamic emitter resistance **`r_e = V_T / I_E
  ≈ 25.8 mV / 1.38 mA ≈ 18.6 Ω`** limits gain:
  ```text
  |A_v (full bypass)|  ≈  (R_C || R_L) / r_e  ≈  4.27 kΩ / 18.6 Ω  ≈  230×  (47 dB!)
  ```
  **The Catch:** Because `r_e = 25.8 mV / i_E(t)` shrinks on positive peaks and
  grows on negative valleys, a fully bypassed BJT has a steep **exponential**
  transfer curve! Feed it a modest `15 mVpk` input and output distortion explodes
  past **`10%+` THD** (and input impedance drops down to `β · r_e ≈ 3–5 kΩ`)!
- **Case 3 — Split `R_E` (`R_E1 = 220 Ω` unbypassed + `R_E2 = 820 Ω` bypassed by `C_E = 100 µF`):**
  The **gold standard** of discrete transistor preamps!
  - At **DC**, total resistance is still `220 + 820 = 1,040 Ω` (rock-steady
    `V_C ≈ 5.5 V`!).
  - At **audio**, `C_E` bypasses `820 Ω` while leaving `220 Ω` of linear
    resistor in series with `18.6 Ω` of nonlinear `r_e`:
    ```text
    |A_v (Split RE)|  ≈  (R_C || R_L) / (R_E1 + r_e)  ≈  4.27 kΩ / 239 Ω  ≈  17.9×  (25 dB!)
    ```
  - Because `220 Ω` is `12×` larger than `r_e`, the exponential wiggle of `r_e`
    is swamped out — **slashing THD from `> 10%` down to `< 0.15%`** while
    raising `Z_in` and locking gain independently of temperature and `β`!

![Transistor preamp DC bias stability across transistor beta 80 to 440 comparing naive 1-resistor bias against divider plus RE on the left, and the Split-RE gain versus distortion bars on the right.](../figures/transistor-preamp-plot.svg)

---

## 4. Input Impedance (`Z_in`), Output Buffering & When to Use a JFET Front-End

### Why Guitar Pickups & Piezos Hate Low-`Z_in` BJT Stages

Every real audio source has an internal series impedance `R_s`:
- **Dynamic Microphone:** `150 – 600 Ω` (happy driving a `2 – 5 kΩ` BJT preamp!).
- **Line Output (DAC / Phone / Synth):** `100 – 1,000 Ω` (happy driving `10 – 47 kΩ`).
- **Passive Electric Guitar Pickup:** `~10 kΩ` resistance + `2–5 H` inductance
  (**demands `Z_in ≥ 500 kΩ – 1 MΩ`**, or treble resonance dies and volume drops!).
- **Acoustic Piezo Pickup:** Capacitive (`~1 nF`), **demands `Z_in = 1–10 MΩ`**
  or all bass disappears!

A standard BJT voltage-divider CE preamp has:
```text
Z_in  ≈  R1 || R2 || (β × (R_E1 + r_e))
```
With `R1 = 82 kΩ`, `R2 = 18 kΩ`, `R_E1 = 220 Ω`, `R1 || R2` alone caps `Z_in`
around **`~11–14 kΩ`** — great for line/mic, **way too low** for a `10 kΩ`
guitar pickup (losing nearly half the signal before amplification even starts!).

### Two Clean Hardware Solutions

1. **JFET Front-End (`J201` / `2N5457` / `BF245`) for `1 MΩ` Instruments:**
   An N-channel JFET's gate is a reverse-biased PN junction that draws **picoamps**
   of DC gate current — so you can use a single **`R_G = 1 MΩ`** resistor from
   gate to ground with zero bias error! That gives an effortless **`1.0 MΩ`
   input impedance** (and as a bonus, a JFET's gentle square-law `I_D ∝ (1 −
   V_GS/V_P)²` curve clips warmly like a vacuum triode!).
2. **Emitter-Follower (`Common-Collector`) Output Buffer (`Stage 2`):**
   A Common-Emitter gain stage has a high output impedance **`Z_out ≈ R_C`
   (`4.7 kΩ`)**. If you plug it directly into a heavy `1 kΩ` load (a low-`Z`
   mixer input, tone stack, or power amp), the `4.7 kΩ` + `1 kΩ` voltage divider
   **destroys `82%` of your gain** (`1 / 5.7 = 0.175×`)!
   Putting a single **Emitter-Follower transistor (`Q2`)** right after `Q1`
   gives `A_v ≈ 0.99×` while dividing output impedance by `β` — dropping
   **`Z_out` from `4.7 kΩ` down to `~50 Ω`** so the preamp drives `1 kΩ` loads
   and long cables at full volume!

![Complete quiet 2-stage preamp architecture showing a 10 kOhm guitar pickup into a 1 MOhm JFET front-end, Split-RE gain stage, Emitter-Follower buffer, and overhead 220 Ohm plus 220 uF RC rail hum filter.](../figures/transistor-preamp-chain-diagram.svg)

---

## 5. Keeping Preamps Quiet: `120 Hz` Rail Hum & BJT Noise Basics

Because a preamp amplifies tiny millivolt signals by `20–50 dB`, **anything
sneaking in on the power supply or base node gets blasted straight to the
speaker!**

1. **Isolate the Preamp Power Rail with an RC Decoupler (`220 Ω` + `220 µF`):**
   Never wire a high-gain preamp directly to the noisy `V_CC` rail feeding a
   power amp! Because the preamp draws only `1–3 mA`, dropping `0.3–0.6 V`
   across a simple **`220 Ω` resistor + `220 µF` capacitor** creates a **`3.3 Hz`
   low-pass filter** (`f_c = 1 / (2π · 220 · 220µ)`) that crushes `100/120 Hz`
   power-supply hum by **`> 30 dB` (`> 30×`!)** before it ever touches `R_C` or
   the base divider!

![Transistor preamp output gain versus next-stage load impedance comparing bare common-emitter against an emitter-follower buffer on the left, and 120 Hz power-rail hum rejection with a 220-ohm plus 220-uF RC decoupler on the right.](../figures/transistor-preamp-impedance-hum-plot.svg)
2. **Low-Noise BJT Collector Current (`I_C`) Sweet Spot:**
   - **Too little current (`< 50 µA`):** High internal `r_e` causes higher
     equivalent **voltage noise** (`e_n ∝ 1 / √I_C`).
   - **Too much current (`> 3 mA`):** Higher base current causes higher **shot
     current noise** (`i_n ∝ √I_B`), which turns into big noise voltage across
     high source impedances (`i_n × R_s`)!
   - **Rule of thumb:** Bias low-`Z` mic preamps (`200–600 Ω`) around
     **`I_C ≈ 0.5–1.5 mA`**, and high-`Z` sources (`> 10 kΩ`) around
     **`I_C ≈ 0.1–0.3 mA`** — or use a low-noise **JFET** (`J201` / `LSK170`)!
3. **Bypass-Cap & Coupling-Cap Bandwidth Check:**
   Remember all three low-frequency corners add up:
   - Input: `f_in = 1 / (2π · (R_s + Z_in) · C_in)`
   - Emitter bypass: `f_ce ≈ 1 / (2π · (R_E1 + r_e || R_E2) · C_E)` (needs a
     bigger cap like `47–220 µF` because it faces low emitter impedance!)
   - Output: `f_out = 1 / (2π · (Z_out + R_load) · C_out)`

---

## 6. Guided Exercises in the Interactive Preamp Lab

Open [transistor-preamp-lab.html](../interactive/transistor-preamp-lab.html)
and explore all five guided stories:

1. **The `β`-Spread Bias Trap (`Story 1`):** Switch to **Naive 1-Resistor
   Bias** and slide `β` from `120` to `380`. Watch the Q-point race straight
   down the DC load line into hard saturation (`V_C ≈ 0.2 V`)! Now click
   **Voltage-Divider + Split-`R_E`** and sweep `β` across the exact same range —
   the Q-point barely moves!
2. **Full Bypass vs. Split-`R_E` Sweet Spot (`Story 2`):** Set `R_E1 = 0 Ω`
   (full bypass) with `15 mVpk` input and watch the wave distort asymmetrically
   (`> 10%` THD!). Slide `R_E1` up to `220 Ω` and watch THD collapse below
   `0.2%` while gain locks cleanly at `~18×`!
3. **Guitar Pickup Loading (`Story 3`):** Flip to Tab 2 (**Impedance, Buffers &
   Noise**) with `R_source = 10 kΩ` (guitar pickup). Compare a standard BJT CE
   input (`Z_in ≈ 12 kΩ`, losing nearly half the pickup voltage!) against a
   **`1 MΩ` JFET Front-End** (`99%` signal transfer!).
4. **Heavy Load Collapse (`Story 4`):** Drop next-stage load `R_load` to
   `1 kΩ`. Watch an unbuffered CE stage (`Z_out = 4.7 kΩ`) lose `> 80%` of its
   gain — then enable the **Emitter-Follower Output Buffer (`Z_out ≈ 50 Ω`)**
   and watch full gain snap right back!
5. **Killing `120 Hz` Power-Rail Hum (`Story 5`):** Inject `200 mVpp` of
   `120 Hz` rail hum and toggle the **`220 Ω + 220 µF` RC rail decoupler** ON —
   watching output hum plunge by `> 30 dB`!

---

## 7. Run All Four Preamp Circuits in SPICE & C#

Every netlist below runs in **pure standard SPICE** (core `SpiceSharp-Parser`)
and is automatically verified in the repository test suite.

### A. Naive 1-Resistor Bias Trap vs. Voltage-Divider + `R_E` Across `β = 100..400` (`.STEP` + `.OP`)

Runs two `+12 V` preamps side-by-side while sweeping transistor current gain
`BF` from `100` to `400`:

```spice
Beta-Spread Bias Test: Naive 1-Resistor vs Voltage-Divider + RE
.PARAM beta=170
VCC vcc 0 12

* --- Stage 1: Naive single base resistor (tuned for ~6 V at beta=170) ---
RB_BAD vcc b_bad 1.5MEG
RC_BAD vcc c_bad 4.7k
Q_BAD c_bad b_bad 0 QN_SWEEP

* --- Stage 2: Stiff voltage divider (82k / 18k) + 1.04k emitter resistor ---
R1 vcc b_good 82k
R2 b_good 0 18k
RC_GOOD vcc c_good 4.7k
RE_GOOD e_good 0 1.04k
Q_GOOD c_good b_good e_good QN_SWEEP

.MODEL QN_SWEEP NPN(IS=6.734f BF={beta} VAF=74)
.STEP PARAM beta LIST 100 200 400
.OP
.SAVE V(c_bad) V(c_good)
.MEAS OP vc_naive AVG V(c_bad)
.MEAS OP vc_div   AVG V(c_good)
.END
```

Check the `.STEP` table: as `BF` rises from `100` to `400`, the naive stage's
collector voltage `vc_naive` plummets from **`8.09 V`** straight into hard
saturation at **`0.20 V`** (dead amp!), whereas the voltage-divider stage
`vc_div` holds rock-steady between **`6.11 V` and `5.51 V`**!

### B. Full Bypass (`0 Ω`) vs. Split-`R_E` (`220 Ω`) vs. Unbypassed (`1.04 kΩ`) — Gain & `.FOUR` THD

Drives three identically biased `+12 V` CE preamps with the same `15 mVpk`
(`1 kHz`) audio sine wave into `47 kΩ` loads and measures both output amplitude
and exact harmonic distortion (`.FOUR`):

```spice
Preamp Emitter Degeneration: Full Bypass vs Split-RE vs Unbypassed
VCC vcc 0 12
VIN in 0 SIN(0 15m 1k)

* --- 1. Full Bypass (RE1 = 0, entire 1.04k bypassed by 100 uF -> huge gain, high THD!) ---
CIN1 in b1 10u
R1A vcc b1 82k
R1B b1 0 18k
RC1 vcc c1 4.7k
Q1 c1 b1 e1 QN3904
RE1_FULL e1 0 1.04k
CE1 e1 0 100u
COUT1 c1 out_full 10u
RL1 out_full 0 47k

* --- 2. Split RE (220 Ohm unbypassed + 820 Ohm bypassed -> ~17x clean gain!) ---
CIN2 in b2 10u
R2A vcc b2 82k
R2B b2 0 18k
RC2 vcc c2 4.7k
Q2 c2 b2 e2 QN3904
RE2_AC e2 e2_byp 220
RE2_DC e2_byp 0 820
CE2 e2_byp 0 100u
COUT2 c2 out_split 10u
RL2 out_split 0 47k

* --- 3. Fully Unbypassed (1.04k AC+DC -> ~4x ultra-clean gain!) ---
CIN3 in b3 10u
R3A vcc b3 82k
R3B b3 0 18k
RC3 vcc c3 4.7k
Q3 c3 b3 e3 QN3904
RE3 e3 0 1.04k
COUT3 c3 out_unbyp 10u
RL3 out_unbyp 0 47k

.MODEL QN3904 NPN(IS=6.734f BF=250 VAF=74 RB=10 RE=0.5 CJE=3.6p CJC=4.4p TF=0.3n)
.TRAN 10u 25m 0 10u
.FOUR 1k V(out_full) V(out_split) V(out_unbyp)
.MEAS TRAN pp_full  PP V(out_full)  FROM=20m TO=25m
.MEAS TRAN pp_split PP V(out_split) FROM=20m TO=25m
.MEAS TRAN pp_unbyp PP V(out_unbyp) FROM=20m TO=25m
.END
```

Look at the simulated numbers at `15 mVpk` (`30 mVpp`) input:
- **Full Bypass (`out_full`):** Swings **`~5.90 Vpp`** (`~197×`), **but THD
  explodes to `~11.7%`** due to exponential `r_e` curvature!
- **Split-`R_E` (`out_split`):** Clean **`~0.53 Vpp`** (`~17.6×`) with THD
  slashed **`> 130×` down to `~0.09%`**!
- **Unbypassed (`out_unbyp`):** Modest **`~0.12 Vpp`** (`~4.0×`) with razor-clean
  THD down to **`~0.004%`**!

### C. High-`Z` Pickup Loading (`10 kΩ` Source) & Emitter-Follower Output Buffer Into `1 kΩ` Load (`.AC`)

Demonstrates BOTH sides of preamp impedance matching in one `.AC` sweep:
1. **Input side (`10 kΩ` guitar pickup):** A `1 MΩ` JFET source follower keeps
   **`99.0%`** of the pickup signal (`g_in`), whereas a low-`Z` BJT divider
   drops it to **`58.4%`** (`b_in`)!
2. **Output side (`1 kΩ` heavy load):** A bare `4.7 kΩ` CE stage (`out_raw`)
   collapses to **`3.43×`** under a `1 kΩ` load, whereas adding a 2nd-stage
   Emitter-Follower buffer (`out_buf`) restores **`18.59×`** (**`5.4×` /
   `+14.7 dB` higher output!**)!

```spice
Preamp Impedance Matching: 1 MOhm JFET Input & Emitter-Follower Output Buffer
VCC vcc 0 12

* --- Part 1: 10 kOhm guitar pickup driving BJT divider (14.8k) vs 1 MOhm JFET gate ---
VPICKUP p_raw 0 DC 0 AC 1
RPICK1 p_raw p_bjt 10k
CIN_BJT p_bjt b_in 10u
R1_IN vcc b_in 82k
R2_IN b_in 0 18k
Q_IN vcc b_in e_in QN3904
RE_IN e_in 0 1k

RPICK2 p_raw p_jfet 10k
CIN_J p_jfet g_in 10u
RG_J g_in 0 1MEG
J_IN vcc g_in s_in J2N5457
RS_J s_in 0 2.2k

* --- Part 2: Split-RE CE Preamp into heavy 1 kOhm load (Unbuffered vs Buffered!) ---
VIN2 a_in 0 DC 0 AC 1
CIN_A a_in b_a 10u
RA1 vcc b_a 82k
RA2 b_a 0 18k
RCA vcc c_a 4.7k
QA c_a b_a e_a QN3904
REA1 e_a e_ab 220
REA2 e_ab 0 820
CEA e_ab 0 100u
COUT_RAW c_a out_raw 100u
RL_RAW out_raw 0 1k

CIN_B a_in b_b 10u
RB1 vcc b_b 82k
RB2 b_b 0 18k
RCB vcc c_b 4.7k
QB c_b b_b e_b QN3904
REB1 e_b e_bb 220
REB2 e_bb 0 820
CEB e_bb 0 100u
* Stage 2: Direct-coupled Emitter Follower buffer drops Z_out from 4.7 kOhm to ~50 Ohm!
QBUF vcc c_b e_buf QN3904
RBUF e_buf 0 1k
COUT_BUF e_buf out_buf 100u
RL_BUF out_buf 0 1k

.MODEL QN3904 NPN(IS=6.734f BF=250 VAF=74)
.MODEL J2N5457 NJF(VTO=-1.8 BETA=1.3m LAMBDA=2m)
.AC DEC 20 20 50k
.MEAS AC pickup_bjt  FIND VM(b_in)    AT=1k
.MEAS AC pickup_jfet FIND VM(g_in)    AT=1k
.MEAS AC gain_raw_1k FIND VM(out_raw) AT=1k
.MEAS AC gain_buf_1k FIND VM(out_buf) AT=1k
.END
```

### D. Power-Rail Hum Rejection (PSRR): Direct Dirty `+12 V` Rail vs. `220 Ω + 220 µF` RC Decoupler

Injects `200 mVpk` (`400 mVpp`) of `120 Hz` power-supply ripple onto `vcc_dirty`
with the audio input grounded, comparing output hum directly from the dirty
rail (`hum_direct`) against the same preamp fed through a simple `220 Ω +
220 µF` RC rail filter (`hum_filt`):

```spice
Preamp Power-Rail Hum Rejection: Direct Dirty Rail vs 220 Ohm + 220 uF RC Filter
* Dirty +12 V power rail carrying 200 mVpk (400 mVpp) of 120 Hz rectifier ripple!
VCC_DIRTY vcc_d 0 DC 12 AC 0.2

* --- Preamp 1: Powered straight from dirty rail (no RC decoupler!) ---
R1D vcc_d bd 82k
R2D bd 0 18k
CIN_D 0 bd 10u
RCD vcc_d cd 4.7k
QD cd bd ed QN3904
RED1 ed edb 220
RED2 edb 0 820
CED edb 0 100u
COUTD cd hum_direct 10u
RLD hum_direct 0 47k

* --- Preamp 2: Powered via 220 Ohm + 220 uF RC decoupler (f_c = 3.3 Hz!) ---
RDEC vcc_d vcc_f 220
CDEC vcc_f 0 220u
R1F vcc_f bf 82k
R2F bf 0 18k
CIN_F 0 bf 10u
RCF vcc_f cf 4.7k
QF cf bf ef QN3904
REF1 ef efb 220
REF2 efb 0 820
CEF efb 0 100u
COUTF cf hum_filt 10u
RLF hum_filt 0 47k

.MODEL QN3904 NPN(IS=6.734f BF=250 VAF=74)
.AC DEC 20 20 2k
.MEAS AC hum_unfiltered FIND VM(hum_direct) AT=120
.MEAS AC hum_filtered   FIND VM(hum_filt)   AT=120
.END
```

Notice the result at `120 Hz`: powering directly from the dirty rail leaks
**`~180 mV`** of `120 Hz` hum straight into the preamp output (nearly 1:1
feedthrough!), while a single **`220 Ω + 220 µF`** RC filter knocks it down to
**`~5.0 mV`** — **`31.2 dB` (`36×`) quieter**!

### C# Quickstart: Prove Voltage-Divider `β`-Stability in 20 Lines

```csharp
using System;
using SpiceSharpParser;

const string netlist = """
    Beta Stability Check
    .PARAM beta=170
    VCC vcc 0 12
    RB_BAD vcc b_bad 1.5MEG
    RC_BAD vcc c_bad 4.7k
    Q_BAD c_bad b_bad 0 QN
    R1 vcc b_good 82k
    R2 b_good 0 18k
    RC_GOOD vcc c_good 4.7k
    RE_GOOD e_good 0 1.04k
    Q_GOOD c_good b_good e_good QN
    .MODEL QN NPN(IS=6.734f BF={beta} VAF=74)
    .STEP PARAM beta LIST 100 200 400
    .OP
    .SAVE V(c_bad) V(c_good)
    .MEAS OP vc_naive AVG V(c_bad)
    .MEAS OP vc_div   AVG V(c_good)
    .END
    """;

var result = SpiceCompiler.CompileText(netlist);
foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

var naive = result.Model.Measurements["vc_naive"];
var div = result.Model.Measurements["vc_div"];
for (int i = 0; i < naive.Count; i++)
    Console.WriteLine($"Run {i + 1}: Naive Vc = {naive[i].Value:F2} V | Divider+RE Vc = {div[i].Value:F2} V");
```

---

## 8. Quick Junior FAQ

- **Why is the output of a Common-Emitter preamp upside down (`180°` inverted)?**
  When the input voltage rises, more collector current `I_C` flows through
  `R_C`, increasing the voltage drop `I_C · R_C` — which pulls the collector
  node `V_C = V_CC − I_C · R_C` *down*! For audio listening, inverting a whole
  mono signal is inaudible (as long as both stereo left and right channels have
  the same polarity, or a 2nd CE stage flips it back!).
- **Why does my breadboard preamp oscillate or pick up AM radio?**
  A `2N3904` still has gain past **`100 MHz`**! Long breadboard wires act like
  antennas and parasitic inductors. Always place a **`1 kΩ – 4.7 kΩ` base
  stopper resistor** + **`100–470 pF` RF cap to ground** right at the input,
  keep ground returns short, and put a **`100 nF` ceramic cap** right across
  the preamp's local `V_CC` and `GND` pins!
- **Why does the Split-`R_E` bypass cap `C_E` need to be `100 µF`, while `C_in` is only `1–10 µF`?**
  Because `C_in` works against a high input resistance (`~10–15 kΩ`), so `1 µF`
  already passes down to `~11 Hz`. `C_E`, on the other hand, works against the
  tiny AC emitter resistance (`~220 Ω` or even `18 Ω` when fully bypassed!) —
  requiring **`47–220 µF`** to keep deep `20 Hz` bass flat!
- **Should I build a discrete transistor preamp or just use an op-amp (`NE5532` / `TL072`)?**
  For clean, ultra-low-distortion line/studio preamps, a dual op-amp (`NE5532`
  for mics/line, `TL072`/`OPA2134` for `1 MΩ` guitars) is actually **20+
  matched transistors in one tiny chip** with built-in global feedback! Learning
  discrete 1- and 2-transistor preamps teaches you *what is inside* every
  op-amp, lets you tailor harmonic color (JFET/BJT guitar pedals & vintage mic
  preamps), and makes ultra-low-noise discrete front-ends possible!
- **How do I connect my transistor preamp to a speaker power amp?**
  Put a **logarithmic (`Audio Taper`, `10 kΩ – 50 kΩ` `A`-taper) volume pot**
  after the preamp's output coupling cap `C_out`, ideally buffered by an
  Emitter Follower (`Z_out < 100 Ω`), and feed the wiper straight into the
  [Transistor Power Amp Stage](transistor-amp-speaker-power-junior-guide.md)!
