# Lab 17 Guide: `43%` Ultra-Linear Screen Taps (`KT88` / `EL34`) & `SRPP` Totem-Pole Stages (`ECC88`)

[Open Interactive Lab 17](../interactive/tube-ultralinear-srpp-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 16: Schur MNA Trick](tube-schur-mna-junior-guide.md) · [Lab 18: Cold-Clippers & Pre-EQ →](tube-cold-clipper-pre-eq-junior-guide.md)

**Earlier in the [Pentode Guide](pentode-junior-guide.md), you met the classic
power-tube dilemma:**
- **Pure Pentode (`G2` tied to fixed `+350 V`):** Massive output wattage
  (`~50 W` from a pair of `KT88`s!), *but* high plate resistance (`~12 kΩ`,
  loose speaker bass damping) and more odd-harmonic distortion.
- **Triode-Strapped (`G2` tied straight to `Plate P`):** Silky-low distortion
  and super-tight `~650 Ω` output resistance, *but* you lose roughly **half your
  wattage**!

Then you look at two legendary HiFi schematics we added to `TubeAudioStudio` —
the **`KT88 43% Ultra-Linear Push-Pull`** and the **`ECC88 SRPP Headphone OTL`**
— and discover two brilliant ways engineers got **both** power and finesse!

> **Morph a `KT88` live!** Open the offline
> [Lab 17 Interactive Playground](../interactive/tube-ultralinear-srpp-lab.html)
> and slide the **Screen Transformer Tap** continuously from `0%` Pentode →
> **`43%` Ultra-Linear** → `100%` Triode!

---

## 1. The `43%` Ultra-Linear Sweet Spot (Alan Blumlein & David Hafler)

Instead of wiring Screen Grid `G2` to `0%` AC signal (fixed `B+` = Pentode) or
`100%` AC signal (`Plate P` = Triode), what if you add a **tap `43%` of the way
from `B+` toward `Plate P`** on your output transformer winding?

```text
V(G2)   =   B+   +   0.43 * (V(Plate) - B+)
```

Every time `V(Plate)` swings down by `−100 V` during a loud drum hit, `V(G2)`
automatically swings down by **`−43 V`** in sympathy:
- That **`43%` local negative feedback onto the screen grid** tilts the flat
  pentode curves into clean, evenly spaced lines — **slashing open-loop
  distortion `3×` and dropping plate resistance `~5×`** for tight speaker
  control!
- Yet unlike `100%` triode strapping (where `G2` plunges so low at peak swing
  that it starves the tube of current), at `43%` the screen still holds plenty
  of positive voltage — **keeping `~85–90%` of full pentode output power**!

| `KT88` Screen Tap `k` | Mode Name | Output Power | Plate Resistance `r_p` | Open-Loop Distortion |
| --- | --- | --- | --- | --- |
| **`0%`** (`G2 = B+`) | **Pure Pentode / Beam** | `100%` *(highest W)* | High (`~12 kΩ`) | Higher (`H3`-rich) |
| **`43%`** *(Hafler Tap)* | **Ultra-Linear Sweet Spot** | **`~88%` *(near full W!)* ** | **Low (`~2.4 kΩ`)** | **Minimum valley!** |
| **`100%`** (`G2 = Plate`) | **Triode-Strapped** | `~48%` *(half W)* | Lowest (`~650 Ω`) | Very low (`H2`/silk) |

![Lab 17 plot sweeping KT88 screen transformer tap from 0% pentode through the 43% Ultra-Linear sweet spot to 100% triode on the left, and comparing ECC88 SRPP totem-pole gain against a single common-cathode stage into 300 Ohm headphones on the right.](../figures/tube-lab-ultralinear-srpp-plot.svg)

![Lab 17 side-by-side schematics of a 43% Ultra-Linear OPT screen-tap output stage and a stacked SRPP totem-pole OTL headphone amplifier.](../figures/tube-lab-ultralinear-srpp-diagram.svg)

---

## 2. `SRPP` (`ECC88` Shunt-Regulated Push-Pull): Two Triodes on a Totem Pole!

What if you want to drive **`300 Ω` studio headphones** or a long studio cable
*without* buying a heavy iron output transformer (**OTL = Output
Transformerless**)?

A single common-cathode triode with a `12 kΩ` plate resistor falls flat on its
face into a `300 Ω` headphone load (the `300 Ω` headphones short out the `12 kΩ`
resistor, collapsing gain from `27×` down to `~3×`!).

**`SRPP` stacks two sections of one dual-triode (`ECC88` / `6DJ8`) vertically
like a totem pole** between `B+` and ground, with a small current-sense resistor
`R_sense` (`220 Ω`) between Upper Cathode and Output:
1. **When Lower Triode pulls current DOWN** (positive input half-wave): more
   current through `R_sense` makes Upper Triode's `Vgk` *more negative*,
   throttling Upper Triode OFF so it gets out of the way!
2. **When Lower Triode relaxes** (negative input half-wave): less current
   through `R_sense` lets Upper Triode **push active current OUT into your
   headphones**!

Result: **automatic single-input push-pull drive** with `~450 Ω` low output
impedance, high linearity, and zero transformer iron!

---

## 3. Guided Exercises in Interactive Lab 17

Open [tube-ultralinear-srpp-lab.html](../interactive/tube-ultralinear-srpp-lab.html)
and try these three experiments:

1. **Morph pentode curves into triode curves:** Slowly drag **KT88 Screen
   Transformer Tap** from `0%` → `43%` → `100%` while watching the left curve
   family! Notice how flat horizontal pentode lines gradually tilt upward into
   classic triode curves.
2. **Find the `43%` Hafler valley:** Look at the middle graph at `43%`: the
   orange `THD` and purple `r_p` curves have already plunged most of the way to
   triode territory while the teal `Power %` curve is still sitting near `88%`!
3. **Plug in `300 Ω` headphones:** Click **Story 4** and drag **Headphone Load**
   down to `300 Ω` — `ECC88 SRPP` delivers nearly **`3×` more clean voltage**
   than a single common-cathode triode!

---

## 4. Run Both Topologies in SPICE!

### A. `KT88` `43%` Ultra-Linear vs. Pure Pentode (`.STEP PARAM tap`)

Using a simple voltage-controlled voltage source (`ESCR`) to model an ideal
transformer tap `k` (`0.0` = Pentode, `0.43` = Ultra-Linear, `1.0` = Triode):

```spice
Compare KT88 output conductance in 0% Pentode vs 43% Ultra-Linear vs 100% Triode
.INCLUDE "standard-analog.lib"
.PARAM tap=0.43
VB b 0 350
* Drive plate with 1 V AC to measure small-signal output conductance (1 / r_p)
VP p b DC 0 AC 1
ESCR g2 b p b {tap}
VG1 g1 0 -28
X1 p g2 g1 0 KT88
.STEP PARAM tap LIST 0 0.43 1.0
.AC LIN 2 1k 2k
.MEAS AC g_out FIND IR(VP) AT=1k
.END
```

When you inspect `-g_out` across the 3 steps, `r_p = 1 / |g_out|` drops from
**`~12 kΩ` (Pentode)** → **`~2.4 kΩ` (`43%` Ultra-Linear)** → **`~650 Ω`
(Triode)**!

### B. `ECC88` `SRPP` Totem-Pole Driving a `600 Ω` Studio Line / Headphone Load

```spice
ECC88 (6DJ8) SRPP Totem-Pole OTL Headphone / Studio Line Driver
.INCLUDE "standard-analog.lib"
VB b 0 200
VIN in 0 DC 0 AC 1 SIN(0 0.8 1000)
RG1 in 0 470k
* Lower ECC88 section (amplifies input)
RK_LO k_lo 0 220
CK_LO k_lo 0 47u
XLO p_lo in k_lo ECC88
* Current-sense resistor feeds Upper ECC88 cathode (out) and Lower plate (p_lo)
RSENSE out p_lo 220
* Upper ECC88 section (active push-pull totem-pole follower!)
XHI b p_lo out ECC88
COUT out load 22u
RLOAD load 0 600
.OP
.AC LIN 2 1k 2k
.MEAS OP v_mid_dc FIND V(out) AT=0
.MEAS AC gain_600ohm FIND VM(load) AT=1k
.END
```

Notice `v_mid_dc` automatically centers right near **`~100 V` (`B+ / 2`)** for
maximum symmetrical headroom, delivering **`> 14×` clean gain** straight into a
heavy `600 Ω` load!

---

## 5. Beginner FAQ

- **Caution on `SRPP` Heater-to-Cathode Voltage (`V_hk`)!**
  In hardware, the upper `ECC88` cathode sits at `+100 V` DC above ground!
  Most small dual triodes (`ECC88`, `ECC83`) have a maximum heater-to-cathode
  insulation rating of `100–180 V`. Real `SRPP` builders lift the `6.3 V` heater
  supply to **`+50 V` DC** with a two-resistor voltage divider from `B+` so
  both upper and lower cathodes stay safely within `±50 V` of the heater!
