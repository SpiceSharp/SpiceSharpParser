# Lab 17 Guide: `43%` Ultra-Linear Screen Taps (`KT88` / `EL34`) & `SRPP` Totem-Pole Stages (`ECC88`)

[Open Interactive Lab 17](../../interactive/tube-ultralinear-srpp-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 16: Schur MNA Trick](tube-schur-mna-junior-guide.md) · [Lab 18: Cold-Clippers & Pre-EQ →](tube-cold-clipper-pre-eq-junior-guide.md)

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
> [Lab 17 Interactive Playground](../../interactive/tube-ultralinear-srpp-lab.html)
> and slide the **Screen Transformer Tap** continuously from `0%` Pentode →
> **`43%` Ultra-Linear** → `100%` Triode!

---

## If You're Still Confused, Start With These Six Sentences

1. **Ultra-Linear (UL) is a wiring trick for the screen grid (`G2`).** Instead
   of tying `G2` to a fixed `+250 V` supply (pentode) or directly to the plate
   (triode-strapped), you connect it to a tapping point on the output
   transformer primary — historically around `43%`.
2. **That tap makes the screen voltage move partly with the plate.** It is
   local negative feedback: when the plate swings down, `G2` also moves down
   partway, reducing the pentode's excessive `rp` and distortion while keeping
   most of its power.
3. **Think of UL as a dimmer switch between pentode and triode.** `0%` tap =
   full pentode (flat curves, high `rp`, max power); `100%` = triode-strapped
   (sloping curves, low `rp`, about half power); `~43%` is the classic HiFi
   compromise.
4. **The SRPP is a different trick: two triodes stacked like a totem pole.**
   The bottom tube is a common-cathode gain stage; the top tube acts as an
   active load/source-follower above it. The output is taken from their shared
   midpoint.
5. **SRPP gives low output impedance and symmetric drive from a single supply.**
   That makes it a favorite for OTL headphone amps and line/driver stages where
   you need to drive a few hundred ohms without a transformer.
6. **Both circuits are tradeoffs.** UL needs a special tapped output
   transformer; SRPP needs bias and heater/cathode voltage ratings that allow
   the upper tube to sit at a high DC potential.

### What This Lab Is NOT

- **Not "Ultra-Linear = triode-strapped."** Triode-strapping ties `G2` all the
  way to the plate (`100%`); UL uses a partial tap (`~43%`), so the screen
  follows only part of the plate swing.
- **Not "`43%` is magic for every tube and transformer."** The best tap depends
  on the tube, transformer, and tradeoff between power, distortion, and
  damping; `43%` is a well-known starting point.
- **Not "SRPP is just two tubes in parallel."** The tubes are stacked in series
  DC-wise and work in push-pull/active-load fashion; paralleling would halve
  impedance and double current capability differently.
- **Not "OTL means no capacitor or no transformer anywhere."** OTL removes the
  output transformer, but headphone OTL stages still need coupling capacitors
  or split supplies and careful DC protection.
- **Not "lower distortion always wins."** UL and SRPP change output impedance
  and available voltage/current; choose based on the load and speaker/headphone.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Today's lab teaches **two famous audio shortcuts** that sound impossibly fancy
— **"43% Ultra-Linear"** and **"SRPP Totem-Pole"** — yet both solve everyday
problems using pure common sense!

### Story 1: The `43%` Ultra-Linear Compromise (Muscle Car vs. Luxury Sedan)
Imagine you are buying a car with a magical sliding lever on the dashboard:
- Push the lever all the way left (**`0%` Pure Pentode**): you get a roaring
  **`50`-horsepower drag racer** (`~50 W` loud!), *but* the suspension is
  stiff and bumpy (higher distortion and loose bass control, `r_p ≈ 12 kΩ`).
- Push the lever all the way right (**`100%` Triode-Strapped**): you get a
  whisper-smooth **Rolls-Royce ride** (silky low distortion and razor-tight
  bass grip, `r_p ≈ 650 Ω`), *but* someone stole **half your engine** (`~24 W`)!
- Now slide the lever almost halfway to **`43%` ("Ultra-Linear")**: you stumble
  onto a wild engineering miracle! You keep **`~88%` of your drag-racer power**
  (`~44 W`!), yet you *already* get almost the entire Rolls-Royce smoothness
  and `5×` tighter bass grip (`r_p ≈ 2.4 kΩ`)! You simply tap the output
  transformer wire `43%` of the way out from the power rail and feed that gentle
  echo back into the tube's Screen Grid (`G2`) as automatic built-in cruise
  control!

### Story 2: The `SRPP` Totem Pole (Two Lumberjacks on a Crosscut Saw!)
Now imagine you want to power **`300 Ω` studio headphones** straight from a
small preamp tube — **without** bolting on a heavy, expensive iron output
transformer ("OTL = Output Transformerless").
- An **ordinary 1-tube stage** is like **one lumberjack using a spring-return
  saw**: the tube can *pull* hard downward, while a lazy `12 kΩ` plate resistor
  weakly *pushes* back up. Plugging in heavy `300 Ω` headphones immediately
  overwhelms that lazy resistor and kills the volume (`27×` gain collapses to
  `~3×`!).
- An **`SRPP` stage** throws the lazy plate resistor in the trash and **stacks
  a SECOND identical tube right on top of the first tube** like a two-person
  totem pole! Between them sits a tiny `220 Ω` "tattle-tale" resistor
  (`R_sense`) that whispers to the top tube what the bottom tube is doing:
  - When the bottom tube **pulls down**, `R_sense` tells the top tube *"Let go
    and get out of the way!"*
  - When the bottom tube **relaxes**, `R_sense` tells the top tube *"Push hard
    right now!"*
- Just like **two lumberjacks taking turns pulling opposite ends of a crosscut
  saw**, they work in perfect active push-pull from **one single input wire**
  — blasting clean, lush volume straight into `300–600 Ω` headphones with ZERO
  iron transformer!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`G2`** (Screen Grid) | The extra positive mesh inside a pentode (`KT88`/`EL34`) that accelerates electrons toward the Plate (`P`) for big wattage. | A turbocharger fan blowing air faster into an engine. |
| **Screen Tap `k` (`0%–100%`)** | What fraction of the Plate's AC voltage swing gets fed back onto Screen Grid `G2`. `0%` = Pentode, `43%` = Ultra-Linear, `100%` = Triode. | A dimmer blend knob mixing Pentode muscle with Triode smoothness. |
| **`r_p`** (Plate Resistance) | How "spongy" (high `Ω`) or "stiff" (low `Ω`) the tube's output looks to the speaker. Lower `r_p` = tighter, punchier bass! | Soft marshmallow shocks (`12 kΩ`) vs. firm sports-car shocks (`650 Ω`). |
| **`g_out`** (`1 / r_p`) | Output **conductance** (measured in Siemens) — just `1` divided by `r_p`. Bigger `g_out` = tighter grip on the speaker! | How wide open a pipe is (`r_p` is how narrow it is). |
| **`ESCR`** | A SPICE **Voltage-Controlled Voltage Source (`E` element)** — an ideal math wire that copies `k × (V(p) − V(b))` onto `g2` like a perfect transformer tap. | A mathematical photocopy machine for voltage! |
| **`THD`** | **Total Harmonic Distortion** — percentage of extra overtones added to a pure sine wave. Lower = cleaner HiFi silk. | How much fuzzy grit colors a pure flute tone. |
| **`SRPP`** | **Shunt-Regulated Push-Pull** — two identical triodes stacked vertically (`XHI` on top of `XLO`) sharing `B+`, taking turns pushing and pulling! | Two lumberjacks sharing one crosscut saw. |
| **`OTL`** | **Output Transformerless** — a tube amplifier that drives headphones or speakers directly through a capacitor, with NO heavy iron output transformer. | Direct-drive electric wheels with no metal gearbox. |
| **`RSENSE`** (`220 Ω`) | The tiny current-sensing resistor between Upper Cathode (`out`) and Lower Plate (`p_lo`) that automatically steers the upper tube! | A bathroom scale under the top person's feet that tells them when to push. |
| **`V_hk`** | **Heater-to-Cathode Voltage** — the DC voltage gap between a tube's glowing `6.3 V` filament and its cathode metal sleeve. Too much (`> 180 V`) arcs through insulation! | How far apart two high-voltage power lines can sit before sparking. |
| **`.STEP PARAM`** | SPICE command that automatically runs the entire simulation multiple times while swapping one part value (e.g., `tap = 0`, `0.43`, `1.0`). | Running 3 science experiments back-to-back with one click. |

</details>

---

## Visual Summary: How to Read the Ultra-Linear & SRPP Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [UL and SRPP schematic](../../figures/tube-lab-ultralinear-srpp-diagram.svg) | Left: `43%` Ultra-Linear output-transformer screen tap. Right: `ECC88` SRPP totem-pole OTL headphone stage | Left: `G2` connects to a partial primary tap instead of the fixed screen supply or the plate. Right: two triodes stack vertically; input drives the lower grid, output is taken between the tubes. |
| [Tap sweep and SRPP load plot](../../figures/tube-lab-ultralinear-srpp-plot.svg) | Left: `KT88` screen tap swept from `0%` pentode through `43%` Ultra-Linear to `100%` triode. Right: `ECC88` SRPP vs. single common-cathode drive into a `300 Ω` headphone load | Left: move along the tap-percentage axis and watch the tradeoff between pentode power and triode linearity; the `43%` region is the compromise point. Right: compare output level and distortion into `300 Ω`; the SRPP holds up better than a bare common-cathode stage. |

**How to read the tap sweep:** at `0%` the screen is fixed (`pentode`): flat
plate curves, high `rp`, high output power. At `100%` the screen is tied to
the plate (`triode`): steeper curves, low `rp`, lower power. In between, the
screen follows part of the plate swing; UL finds the point where distortion and
output impedance drop significantly without losing all the pentode power.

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

![Lab 17 plot sweeping KT88 screen transformer tap from 0% pentode through the 43% Ultra-Linear sweet spot to 100% triode on the left, and comparing ECC88 SRPP totem-pole gain against a single common-cathode stage into 300 Ohm headphones on the right.](../../figures/tube-lab-ultralinear-srpp-plot.svg)

![Lab 17 side-by-side schematics of a 43% Ultra-Linear OPT screen-tap output stage and a stacked SRPP totem-pole OTL headphone amplifier.](../../figures/tube-lab-ultralinear-srpp-diagram.svg)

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

> **Worked Real-World Examples — Where You Hear Both Classics in Action:**
> * **`43%` Ultra-Linear `KT88` (Dynaco ST-70 / McIntosh / Modern HiFi):** Picture a tug-of-war between **Pentode muscle (`50 W`)** and **Triode silk (`0.9 kΩ`)**. Tapping the output transformer at **`43%`** lets you keep **`~44 W`** (`88%` of peak power!) while gaining tight, articulate bass and ultra-low distortion — the exact reason `43%` Ultra-Linear became the #1 audiophile push-pull standard for 70 years!
> * **`ECC88 SRPP` Headphone OTL (`300 Ω` Sennheiser HD600 / Beyerdynamic DT880):** Because the two stacked triodes actively push AND pull in tandem (like two lumberjacks on opposite ends of a crosscut saw!), an `SRPP` stage delivers nearly **`3×` more clean volume** into `300 Ω` headphones than an ordinary single-triode preamp — with **zero heavy iron transformer**! *(Just remember the `1/8th` rule from our [Headphone Guide](../audio/speaker-headphone-response-junior-guide.md): `SRPP` shines on `250–600 Ω` dynamic headphones, not `16 Ω` multi-BA earbuds!)*

---

## Slow-Motion Freeze-Frame: Follow ONE Musical Note Pin-by-Pin!

Let's freeze time in **both** circuits with simple kitchen-table arithmetic so
you can literally *see* every volt and milliamp moving!

### Part A — Freeze-Frame Inside the `43%` Ultra-Linear `KT88` (`B+ = 350 V`)

Watch what happens to Screen Grid `G2` when a loud bass-drum hit swings the
`KT88` Plate (`P`) down by `−100 V` (from `350 V` down to `250 V`):

```text
Formula:  V(G2)  =  350 V  +  tap × (V(Plate) - 350 V)

Frame 1 — SILENCE / IDLE (V(Plate) = 350 V, swing = 0 V):
  Every mode (0%, 43%, 100%):  V(G2) = 350 + tap × 0 = 350 V   (identical idle resting point!)

Frame 2 — LOUD DRUM HIT DOWN (V(Plate) drops -100 V to 250 V):
  • 0% Pure Pentode:     V(G2) = 350 + 0.00 × (-100) = 350 -  0 = 350 V  (zero feedback -> high 12 kΩ r_p!)
  • 43% Ultra-Linear:    V(G2) = 350 + 0.43 × (-100) = 350 - 43 = 307 V  (gentle -43 V brake -> 2.4 kΩ r_p, ~88% power!)
  • 100% Triode-Strapped: V(G2) = 350 + 1.00 × (-100) = 350 - 100 = 250 V (hard -100 V brake -> silky 650 Ω, but loses ~52% power!)

Frame 3 — OPPOSITE WAVE PEAK UP (Transformer kicks V(Plate) +100 V up to 450 V):
  • 43% Ultra-Linear:    V(G2) = 350 + 0.43 × (+100) = 350 + 43 = 393 V  (screen lifts symmetrically!)
```

Look at Frame 2 for **`43%` Ultra-Linear**: when the plate dives by `100 V`,
the screen stays healthy at **`307 V`** (still plenty of positive pull to keep
massive `~44 W` output!), *yet* that `−43 V` dip acts like instant local
negative feedback that straightens out the `KT88`'s curves `3×` cleaner and
tightens speaker bass grip `5×`!

### Part B — Freeze-Frame Inside the `ECC88` `SRPP` Totem Pole (`B+ = 200 V`, `600 Ω` Load)

Now trace **one gentle `±0.4 V` musical note** entering the bottom `ECC88`
(`XLO`) and driving a `600 Ω` studio load (`RLOAD`), remembering that `RSENSE =
220 Ω` sits between Upper Cathode (`out`) and Lower Plate (`p_lo`, which is
also Upper Grid!):

```text
Frame 1 — SILENCE / IDLE (Vin = 0.0 V):
  • B+ = 200 V splits evenly across the two identical stacked triodes -> V(out) = 100.0 V DC!
  • Both tubes carry the exact same idle DC current: I_hi = 9.0 mA, I_lo = 9.0 mA.
  • Current into headphones (blocked by COUT at DC): 9.0 mA - 9.0 mA = 0.0 mA.
  • Drop across RK_LO (220 Ω):  0.009 A × 220 Ω = 1.98 V  -> Lower Vgk = 0.0 - 1.98 = -1.98 V.
  • Drop across RSENSE (220 Ω): 0.009 A × 220 Ω = 1.98 V  -> V(p_lo) = 100.0 - 1.98 = 98.02 V.
  • Upper Vgk = V(grid_hi) - V(cathode_hi) = V(p_lo) - V(out) = 98.02 - 100.0 = -1.98 V!
    (Both stacked tubes self-bias to the EXACT same -1.98 V automatically!)

Frame 2 — POSITIVE INPUT PEAK (Vin swings UP to +0.4 V on Lower Grid):
  • Lower tube XLO sees less negative grid (-1.98 + 0.4 = -1.58 V) -> XLO OPENS WIDE!
  • Lower current I_lo surges from 9.0 mA UP to 13.8 mA!
  • Every milliamp entering XLO must pass through RSENSE (220 Ω):
      New drop across RSENSE = 0.0138 A × 220 Ω = 3.04 V  -->  Upper Vgk drops to -3.04 V!
  • Seeing -3.04 V (much more negative!), Upper tube XHI THROTTLES SHUT: I_hi drops to 4.5 mA!
  • Check the current balance at node "out":
      Top tube pushes 4.5 mA IN, bottom tube demands 13.8 mA DOWN.
      Missing current = 4.5 mA - 13.8 mA = -9.3 mA  -->  PULLED directly out of your 600 Ω load!
  • Headphone voltage swing: -0.0093 A × 600 Ω = -5.58 V!  (5.58 ÷ 0.4 = 13.95x clean inverted gain!)

Frame 3 — NEGATIVE INPUT VALLEY (Vin swings DOWN to -0.4 V on Lower Grid):
  • Lower tube XLO sees more negative grid (-1.98 - 0.4 = -2.38 V) -> XLO SQUEEZES SHUT!
  • Lower current I_lo falls from 9.0 mA DOWN to 4.2 mA!
  • Tiny drop across RSENSE: 0.0042 A × 220 Ω = 0.92 V  -->  Upper Vgk jumps UP to -0.92 V!
  • Seeing -0.92 V, Upper tube XHI OPENS WIDE: I_hi surges UP to 13.5 mA!
  • Check the current balance at node "out":
      Top tube pushes 13.5 mA IN, bottom tube only drinks 4.2 mA.
      Leftover current = 13.5 mA - 4.2 mA = +9.3 mA  -->  PUSHED straight into your 600 Ω load!
  • Headphone voltage swing: +0.0093 A × 600 Ω = +5.58 V!
```

Pause and admire that magic! With **zero phase-splitter tube** and **zero
output transformer**, one tiny `220 Ω` resistor turns two stacked triodes into
an automatic, synchronized push-pull team!

---

## What If I Change a Part? (3 Concrete Everyday Scenarios & What You Actually Hear)

### Scenario 1 — The Healthy Sweet Spot: `43%` Ultra-Linear `KT88` OR `ECC88 SRPP` on `300–600 Ω` Headphones
- **What's happening:** In Ultra-Linear, `G2` gets `43%` screen feedback (`r_p`
  drops to `~2.4 kΩ`, power stays at `~88%`). In `SRPP`, `RSENSE = 220 Ω` keeps
  both stacked triodes pushing and pulling in tandem (`~450 Ω` output impedance).
- **What you actually hear:** Authority and clarity! Kick drums hit with tight,
  controlled punch (`43%` UL) and cymbals shimmer effortlessly with zero fuzzy
  edge; `300 Ω` studio headphones driven by `ECC88 SRPP` sound lush, open, and
  surprisingly loud with deep bass extension.

### Scenario 2 — Beginner Mistake #1: Plugging `16 Ω` Earbuds into an `ECC88 SRPP` OTL Amp!
- **What goes wrong:** You think *"Hey, `SRPP` has a low `~450 Ω` output
  impedance, so I can plug my `16 Ω` in-ear monitors right in!"*
- **What you actually hear:** Quiet, **hollow, tinny, distorted mush with zero
  bass!** Do the baby voltage-divider math: `450 Ω` output impedance feeding a
  `16 Ω` earbud forms a divider of `16 ÷ (450 + 16) = 0.034` — **`96.6%` of
  your tube's music gets lost inside the tube before reaching your ears!** And
  the `22 µF` output cap (`COUT`) into `16 Ω` has a high-pass cutoff of `1 ÷
  (2π × 16 × 22 µF) = 452 Hz`, chopping off ALL bass below `450 Hz`!
- **The 1-step fix:** Pair `ECC88 SRPP` OTL amps with high-impedance **`250 Ω –
  600 Ω` dynamic headphones** (like Sennheiser HD600/650 or Beyerdynamic
  DT880 `600 Ω`), OR add an output transformer / solid-state buffer for `16–32 Ω`
  headphones!

### Scenario 3 — Beginner Mistake #2: Forgetting to Elevate the `6.3 V` Heaters in Real `SRPP` Hardware (or Wiring `G2` to `100%` Expecting Full Pentode Volume!)
- **What goes wrong (Two classic real-world oopsies):**
  - *In `SRPP` hardware:* You ground one leg of the `6.3 V` heater transformer
    to `0 V` while Upper Cathode `out` sits at `+100 V DC` (or `+150 V DC` on a
    `300 V` rail!). That pushes heater-to-cathode voltage `V_hk` right past the
    `ECC88`'s insulation limit!
    - **What you actually hear:** Loud **`50/60 Hz` mains hum**, crackling static
      ticks, and eventually a dead shorted `ECC88` tube!
    - **The 1-step fix:** Wire a simple two-resistor voltage divider from `B+` to
      lift the `6.3 V` heater reference to **`+50 V DC`** (halfway between
      `0 V` and `+100 V`), keeping both tubes comfortably at `|V_hk| ≤ 50 V`!
  - *In `KT88` speaker amp:* You flip a Pentode/Triode switch to **`100%`
    Triode** for a live rock gig expecting the same headroom as `43%`
    Ultra-Linear.
    - **What you actually hear:** Silky warm midrange at quiet volumes, *but*
      the amp runs out of clean headroom nearly **half as loud** (`−3 dB` max
      power drop) and compresses early on big bass hits.
    - **The 1-step fix:** Switch back to the **`43%` Ultra-Linear tap** to
      reclaim `~88%` of full pentode wattage while keeping low distortion and
      tight speaker damping!

---

## 3. Guided Exercises in Interactive Lab 17

Open [tube-ultralinear-srpp-lab.html](../../interactive/tube-ultralinear-srpp-lab.html)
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

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Netlist A: `KT88` Ultra-Linear Sweep) (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Compare KT88 output conductance...` | **Title line.** Names our experiment. |
| **2** | `.INCLUDE "standard-analog.lib"` | **Opens the tube drawer** so SPICE recognizes the `KT88` beam-tetrode model. |
| **3** | `.PARAM tap=0.43` | **Creates a tunable knob called `tap`** defaulting to `0.43` (`43%` Ultra-Linear). |
| **4** | `VB b 0 350` | **High-voltage `B+` supply (`+350 V` DC)** on wire `b`. |
| **5** | `* Drive plate with 1 V AC...` | **Comment line** (starts with `*`, ignored by SPICE — notes for humans!). |
| **6** | `VP p b DC 0 AC 1` | **Clever `r_p` test meter!** Connects Plate `p` to `b` (`+350 V` DC) and wiggles Plate `p` by exactly `1.0 V` AC so measuring its AC current (`I ÷ 1 V`) directly gives `g_out = 1 / r_p`! |
| **7** | `ESCR g2 b p b {tap}` | **Virtual `43%` transformer tap!** Sets the voltage between `g2` and `b` equal to `{tap}` times the voltage between `p` and `b` (`V(g2) = 350 + tap × (V(p) − 350)`). |
| **8** | `VG1 g1 0 -28` | **Fixed grid bias (`−28 V` DC)** on Control Grid `g1` — typical Class AB/A idle bias for a `KT88`! |
| **9** | `X1 p g2 g1 0 KT88` | **The `KT88` power tube!** Pins in order: Plate `p`, Screen Grid `g2`, Control Grid `g1`, Cathode grounded at `0`. |
| **10** | `.STEP PARAM tap LIST 0 0.43 1.0` | **Runs the circuit 3 times automatically:** once at `0%` Pentode, once at `43%` Ultra-Linear, and once at `100%` Triode! |
| **11** | `.AC LIN 2 1k 2k` | **Runs a tiny AC sweep** at `1 kHz` and `2 kHz` to measure small-signal plate conductance. |
| **12** | `.MEAS AC g_out FIND IR(VP) AT=1k` | **Records the real AC current `IR(VP)` at `1 kHz`.** Flip its sign and take `1 ÷ \|g_out\|` to get `r_p` in Ohms! |
| **13** | `.END` | **End of netlist.** |

When you inspect `-g_out` across the 3 steps, `r_p = 1 / |g_out|` drops from
**`~12 kΩ` (Pentode)** → **`~2.4 kΩ` (`43%` Ultra-Linear)** → **`~650 Ω`
(Triode)**!

</details>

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

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Netlist B: `ECC88` `SRPP` Totem Pole) (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `ECC88 (6DJ8) SRPP...` | **Title line.** Names our OTL headphone/line driver. |
| **2** | `.INCLUDE "standard-analog.lib"` | **Loads the `ECC88` (`6DJ8`) high-transconductance dual-triode model.** |
| **3** | `VB b 0 200` | **`+200 V` DC power rail** on wire `b` (splits `~100 V` across top tube + `~100 V` across bottom tube!). |
| **4** | `VIN in 0 DC 0 AC 1 SIN(0 0.8 1000)` | **Audio input source:** `0 V` DC, `1 V` AC test wave for `.AC` gain measurement (plus `0.8 V / 1 kHz` sine if you run `.TRAN`). |
| **5** | `RG1 in 0 470k` | **Input grid leak resistor (`470 kΩ`)** referencing the lower tube's grid to `0 V` DC. |
| **6–9** | `RK_LO`, `CK_LO`, `XLO` | **Bottom half of the totem pole!** `RK_LO` (`220 Ω`) sets `~9 mA` idle current, `CK_LO` (`47 µF`) bypasses it for full bass gain, and `XLO` amplifies the input signal. |
| **10–11** | `RSENSE out p_lo 220` | **The magic `220 Ω` sense resistor!** Connects Upper Cathode (`out`) to Lower Plate (`p_lo`), turning lower-tube current changes into opposite push-pull commands for the upper tube! |
| **12–13** | `XHI b p_lo out ECC88` | **Top half of the totem pole!** Plate tied to `+200 V` (`b`), Grid sensing `p_lo`, Cathode driving `out` directly! |
| **14** | `COUT out load 22u` | **Large `22 µF` DC-blocking output cap.** Blocks the `+100 V` DC midpoint from frying your headphones while passing bass down to `1 ÷ (2π × 600 × 22 µF) = 12 Hz`! |
| **15** | `RLOAD load 0 600` | **Represents `600 Ω` studio headphones** (or a `600 Ω` pro-audio line input). |
| **16–17** | `.OP` and `.AC LIN 2 1k 2k` | **Runs DC operating point** (to check midpoint voltage) **and `1 kHz` AC gain check**. |
| **18–19** | `.MEAS OP v_mid_dc` & `gain_600ohm` | **Verifies `V(out) ≈ 100 V` DC** (dead-center headroom!) and measures **`> 14×` clean AC gain** right into `600 Ω`! |
| **20** | `.END` | **End of netlist.** |

Notice `v_mid_dc` automatically centers right near **`~100 V` (`B+ / 2`)** for
maximum symmetrical headroom, delivering **`> 14×` clean gain** straight into a
heavy `600 Ω` load!

</details>

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. Caution on `SRPP` Heater-to-Cathode Voltage (`V_hk`)!**
  In hardware, the upper `ECC88` cathode sits at `+100 V` DC above ground!
  Most small dual triodes (`ECC88`, `ECC83`) have a maximum heater-to-cathode
  insulation rating of `100–180 V`. Real `SRPP` builders lift the `6.3 V` heater
  supply to **`+50 V` DC** with a two-resistor voltage divider from `B+` so
  both upper and lower cathodes stay safely within `±50 V` of the heater!
- **2. Why specifically `43%` for Ultra-Linear — why not `50%` or `20%`?**
  David Hafler and Herbert Keroes literally tested taps from `0%` to `100%` in
  `1951` and plotted distortion vs. power! Around `20%` (`6L6GC` / `EL84`
  sometimes use `20–40%`), distortion hasn't hit its bottom valley yet; above
  `50%`, power starts falling off fast toward triode territory (`50%` power).
  Right at **`43%`** for `KT88` / `EL34` / `6550` tubes, the **3rd-harmonic
  distortion curve hits a deep natural minimum** while output power is STILL
  near `~88%`!
- **3. Can I turn ANY regular guitar output transformer into an Ultra-Linear amp?**
  **No — the transformer itself MUST be manufactured with physical `43%` tap
  wires coming out of the primary winding!** You cannot add a `43%` tap to a
  finished sealed transformer from the outside; you have to buy an output
  transformer specifically wound with **UL (Ultra-Linear) screen taps**.
- **4. Why does `SRPP` use an `ECC88` (`6DJ8`) tube instead of a super-common `ECC83` (`12AX7`)?**
  Compare their internal plate resistances! An `ECC83` has a huge `r_p ≈ 62 kΩ`
  and tiny `1 mA` current — it simply doesn't have the muscle to push `10 mA`
  into `300–600 Ω` headphones! An `ECC88` (`6DJ8`) was invented for high-speed
  TV/radio circuits: it happily cruises at `9–15 mA` with a super-low `r_p ≈
  2.5 kΩ` and huge transconductance (`g_m ≈ 12.5 mA/V`) — making it a natural
  OTL muscle tube!
- **5. If `SRPP` has two tubes pushing and pulling, why did we ONLY feed the audio signal into the BOTTOM tube?**
  Because `RSENSE` (`220 Ω`) automatically converts the bottom tube's changing
  current into an **exact inverted drive signal** for the top tube's grid! That
  eliminates an entire extra phase-splitter tube — giving you genuine
  push-pull current drive inside **one single glass `ECC88` bottle**!
- **6. Wait — in `SRPP`, if `V(out)` sits at `+100 V` DC, won't `+100 V` destroy my expensive `300 Ω` headphones?!**
  **YES, if you forgot `COUT`!** That is why **`COUT` (`22 µF`, rated `250 V`
  DC)** is mandatory! A capacitor blocks `100%` of steady DC voltage (`+100 V`
  stays safely on the left leg of `COUT`) while passing `100%` of the AC music
  waves straight to your headphones (`0.0 V` DC on the right leg of `COUT`)!
  (Real OTL amps also put a `100 kΩ` bleed resistor across the output jack so
  `COUT` charges gently before you plug in headphones — no scary turn-on thump!)

---

## 30-Second Sanity Check (Predict Before Peeking!)

Guess out loud before peeking!

1. **Puzzle 1:** A `43%` Ultra-Linear `KT88` sits at `B+ = 400 V`. On a loud
   cymbal/bass hit, the Plate swings down by **`−200 V`** (to `200 V`). What
   voltage does Screen Grid `G2` drop to?
   - *Peek:* `400 V + 0.43 × (−200 V) = 400 V − 86 V` = **`314 V`**! Still
     high enough for big output current, yet `−86 V` of feedback keeps it super
     clean!
2. **Puzzle 2:** Compare `r_p` of a `KT88` in `0%` Pentode (`~12 kΩ`) vs. `43%`
   Ultra-Linear (`~2.4 kΩ`). Which mode gives **tighter, less boomy speaker
   bass**, and roughly how many times tighter?
   - *Peek:* **`43%` Ultra-Linear!** `12 kΩ ÷ 2.4 kΩ` = **`5×` lower output
     resistance** (`5×` better speaker bass damping!).
3. **Puzzle 3:** In the `ECC88 SRPP` circuit (`B+ = 200 V`), the input note
   swings **negative** (`−0.4 V`), squeezing the bottom tube `XLO` *toward
   OFF*. Does the **top tube `XHI`** turn **MORE ON** or **MORE OFF**?
   - *Peek:* **MORE ON!** Less bottom current means a *smaller* voltage drop
     across `RSENSE`, making upper `Vgk` *less negative*, so `XHI` opens wide
     and pushes positive current straight into your headphones!
4. **Puzzle 4:** Why should you choose `300 Ω` headphones instead of `16 Ω`
   earbuds for an `ECC88 SRPP` OTL amp (`Z_out ≈ 450 Ω`)?
   - *Peek:* Because `16 Ω` is way smaller than `450 Ω` — `96%` of your audio
     voltage would vanish inside the amp (and bass would get chopped off!),
     whereas `300–600 Ω` headphones let `SRPP` shine cleanly at `> 14×` gain!
