# Lab 11 Guide: Vinyl Phono Preamp & RIAA Equalization (`3180 / 318 / 75 µs`)

[Open Interactive Lab 11](../../interactive/tube-riaa-phono-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 10 Guide](tube-soa-dissipation-junior-guide.md) · [Lab 12: Real-Time `.TRAN` →](tube-realtime-tran-junior-guide.md)

**Plug a vinyl turntable directly into a normal HiFi "AUX / Line" input and two
terrible things happen at once: first it's almost completely silent (`5 mV`
instead of `1000 mV`!), and second, when you crank the volume all the way up,
it sounds razor-thin, tinny, and screechy with ZERO bass!**

Why? Because **vinyl grooves are physically impossible to cut flat!** Every
vinyl record ever pressed since 1954 deliberately shrinks bass by **`−20 dB`**
and boosts treble by **`+20 dB`** using a worldwide standard called the **RIAA
curve** — and a tube **Phono Preamp** uses two `ECC83` gain stages plus a
famous 4-part RC filter to mirror that curve right back to **dead-flat `0.0 dB`
HiFi music!**

> **Play while you read!** Open the offline
> [Lab 11 Interactive Animation](../../interactive/tube-riaa-phono-lab.html) to
> watch the spinning vinyl groove turn flat music into the RIAA curve, click
> **Bypass RIAA** to hear why a raw turntable sounds tinny, and detune `T1 /
> T2 / T3` to see how even a small capacitor drift tilts your sound!

---

## If You're Still Confused, Start With These Six Sentences

1. **Vinyl cannot carry a flat audio signal directly.** Low frequencies need
   wide groove swings and high frequencies get noisy, so the recording process
   applies a standard **RIAA recording curve** (cutting bass and boosting
   treble).
2. **The phono preamp applies the exact inverse playback curve.** It boosts
   bass and cuts treble so the combined record-plus-playback response is flat
   (`0 dB`) from `20 Hz` to `20 kHz`.
3. **Three time constants define the RIAA shape:** `3180 µs` (about `50 Hz`),
   `318 µs` (about `500 Hz`), and `75 µs` (about `2.12 kHz`). Resistors and
   capacitors in the EQ network set those corners.
4. **A moving-magnet cartridge is tiny and needs a specific load.** It produces
   only a few millivolts and expects roughly `47 kΩ`; the first tube stage must
   amplify that without adding much noise or hum.
5. **Passive RIAA EQ often sits between two gain stages.** Because the passive
   network loses signal, the preamp needs extra gain; component tolerance or
   drift in the EQ capacitors tilts the bass or treble response.
6. **Low noise is half the design.** With a few-millivolt input, heater hum,
   power-supply ripple, grounding, and microphonics matter as much as the tube's
   gain.

### What This Lab Is NOT

- **Not a flat line-level preamp.** A RIAA phono stage deliberately has a
  frequency-dependent response; "flat" is the combined result after the record
  curve.
- **Not "just bass boost."** The RIAA curve has distinct bass, mid, and treble
  corners; getting one time constant wrong changes a whole region.
- **Not optional for vinyl.** Without the playback EQ, records sound thin and
  bright and hiss much more.
- **Not a tone control.** The RIAA curve is a standardized inverse, not a
  preference knob; tone controls come later in the signal chain.
- **Not "any capacitor will do."** RIAA accuracy depends on tight, stable
  resistor/capacitor values; drifting capacitors change the bass and treble
  corners.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Have you ever wondered why every stereo receiver from the 1970s had a special jack labeled **"PHONO"** — and why plugging a record player into **"CD / AUX"** sounds like an old broken megaphone?

Let's explain the entire **RIAA Phono Preamp** at the kitchen table using **packing a suitcase for a flight**!

Imagine a music recording studio trying to pack a whole band (giant kick drums, human voices, and delicate sparkling cymbals) into microscopic grooves carved into a 12-inch circle of plastic:

1. **The Giant Winter Coat Problem (Deep `20 Hz` Bass):** Deep bass waves make the cutting needle swing wildly left and right like a bulldozer! If the factory cut bass at full normal loudness, each groove would be so wide that an LP could barely hold **3 minutes of music**, and your turntable needle would jump right out of the canyon!
   - **The Factory Trick:** Vacuum-seal the giant winter coats **`10×` smaller (`−20 dB`)** before carving the plastic! Now `22` minutes of music fit cleanly on each side of the record!
2. **The Tiny Jewelry & Lint Problem (High `20 kHz` Treble & Surface Hiss):** Tiny specks of dust and plastic grain rubbing against your diamond needle create constant high-pitched *"sssshhhh"* hiss and crackle.
   - **The Factory Trick:** Turn the delicate treble **`10×` LOUDER (`+20 dB`)** when carving the record so it towers way above the vinyl dust noise!
3. **Your Tube Phono Preamp (Unpacking the Suitcase at Home!):**
   - First, a turntable needle produces a **whisper-tiny `5 mV` voltage** (`200×` quieter than a phone or CD player!). So your phono preamp uses **two `ECC83` vacuum-tube stages** to boost that whisper up to a healthy **`0.5 V`**.
   - Second, right between those two tubes sits a clever **4-part passive RIAA filter (`R1, R2, C1, C2`)** that does the **exact mirror image** of the factory: it fluffs the `20 Hz` bass back **`10×` louder (`+20 dB`)** AND turns the `20 kHz` treble back **`10×` quieter (`−20 dB`)**!
   - **The Magic Bonus:** When the preamp turns the `20 kHz` treble down `10×` back to normal, **all the vinyl plastic hiss gets turned down `10×` right along with it!** You get thunderous bass, silky vocals, sparkling cymbals, AND a quiet vinyl background!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every single phono term and RIAA number explained in friendly everyday words:

| Symbol / Word | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`RIAA`** | **Recording Industry Association of America** — the worldwide 1954 standard tilt curve used on virtually every modern LP record. | A universal "folding & unfolding recipe" so every record plays flat on every turntable on Earth. |
| **`MM` vs. `MC`** | **`MM` = Moving Magnet** (`~5 mV`, standard HiFi cartridge, loves a `47 kΩ` load); **`MC` = Moving Coil** (`~0.3 mV`, `10×` quieter audiophile cartridge needing an extra step-up boost). | A normal voice (`MM`) vs. a super-delicate whisper (`MC`) that needs a quiet megaphone first. |
| **`47 kΩ`** | The universal **input resistor** wired right across an `MM` cartridge so its magnetic coil sounds flat and balanced. | Matching the exact stiffness of shock absorbers to a car's springs so it rides smoothly. |
| **`τ` (Tau) & `µs`** | **RC Time Constant (`τ = R × C`)** measured in **microseconds (`µs` = millionths of a second)**. Sets the exact bend frequency `f = 1 ÷ (2π × τ)`. | How quickly a leaky water cup empties — bigger `τ` = slower (bass); smaller `τ` = faster (treble)! |
| **`T1` (`3180 µs`)** | **Bass Pole (`50.05 Hz`)** — stops bass boost from climbing forever below `50 Hz`, preventing warped-record rumble from blowing your speakers! | Putting a height limit on the bass staircase so floor footsteps don't shake the house down. |
| **`T2` (`318 µs`)** | **Midband Zero (`500.5 Hz`)** — levels the curve into a calm vocal shelf around `500 Hz – 2 kHz`. Notice `3180 ÷ 318 = 10` (`20 dB`!). | The flat landing halfway down a staircase right where human singing voices live. |
| **`T3` (`75 µs`)** | **Treble Pole (`2122 Hz`)** — gently slopes treble downward by `−20 dB` up to `20 kHz`, scrubbing away vinyl surface hiss! | A gentle downhill ski slope that tucks high-frequency plastic crackle safely out of sight. |
| **`Pole` vs. `Zero`** | A **Pole** bends a frequency graph **DOWNWARD**; a **Zero** bends a frequency graph **UPWARD** (flattening a downward slope back out!). | Turning downhill (`Pole`) vs. leveling back out onto a flat road (`Zero`). |
| **`dB` Multipliers** | **`+20 dB` = `10×`** voltage; **`+40 dB` = `100×`**; **`+60 dB` = `1,000×`**; **`−20 dB` = `1/10` (`0.1×`)**. | Counting zeros: every `20 dB` simply multiplies (or divides) voltage by **`10`**! |
| **`Passive RIAA`** | Placing the `R1/R2/C1/C2` EQ filter *between* two tube stages using plain resistors and caps (no global feedback loop). | Shaping dough cleanly with wooden molds between two rollers instead of looping it backward. |
| **`R_out` (`~38 kΩ`)** | **Output impedance of `ECC83` Stage 1** (`RP1 ∥ rp ≈ 100 kΩ ∥ 62 kΩ ≈ 38 kΩ`). Because it sits right in series with `R1`, it counts as PART of `R1`! | Remembering that the faucet pipe itself already adds resistance before your garden hose (`R1`) starts! |
| **`±1%` Polypropylene** | High-precision audio film capacitors whose exact value barely drifts — keeping RIAA accuracy within **`±0.2 dB`**! | Using a precision digital kitchen scale instead of guessing "a handful of flour". |

</details>

---

## Visual Summary: How to Read the RIAA Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [RIAA preamp schematic](../../figures/tube-lab-riaa-phono-diagram.svg) | Dual-`ECC83` phono preamp with `47 kΩ` cartridge input and the passive `3180/318/75 µs` RIAA network | Trace the signal: cartridge input → first gain stage → passive RC EQ network → second gain stage → line output. Notice where the frequency-shaping capacitors sit relative to the gain stages. |
| [RIAA mirror diagram](../../figures/tube-lab-riaa-eq-curve-diagram.svg) | Log-frequency plot of the vinyl cutting curve, the complementary playback curve, and their `0 dB` sum | The recording curve and playback curve are mirror images around the flat line: where recording cuts bass, playback boosts it; where recording boosts treble, playback cuts it. |
| [RIAA response and drift plot](../../figures/tube-lab-riaa-phono-plot.svg) | Left: cut, playback, and combined flat response. Right: RIAA accuracy error when a bass or treble capacitor drifts | Left: read `0 dB` flat between `20 Hz` and `20 kHz` after combining. Right: any deviation from `0 dB` is an audible EQ error; the curve shows which frequencies tilt for a given capacitor change. |

**How to read the RIAA response plot:** the horizontal axis is log frequency
and the vertical axis is relative level in dB. The playback curve rises toward
low frequencies (bass boost) and falls toward high frequencies (treble cut).
The combined line is flat because the two curves cancel. On the drift plot,
the middle of the audio band stays near `0 dB`; a bass capacitor error tilts
the left end, while a treble capacitor error tilts the right end.

---

## 1. The Tiny-Groove Analogy (Why Vinyl Has to Cheat!)

Think of a microscopic diamond needle riding inside a tiny plastic canyon:
1. **The Bass Problem (`20 – 100 Hz`):** Deep bass notes have HUGE physical
   wiggles! If you cut full-volume bass into a record, each groove would swing
   so wide that a 12-inch LP could only hold **3 minutes of music** — AND the
   needle would literally jump right out of the groove!
   - **Solution at the record factory:** Shrink bass by **`−20 dB`** (`10×`
     narrower groove!) during cutting.
2. **The Treble Problem (`2 – 20 kHz`):** Tiny plastic dust and surface friction
   create constant high-frequency hiss/crackle.
   - **Solution at the record factory:** Boost treble by **`+20 dB`** (`10×`
     louder!) while cutting the master disc. When your phono preamp turns
     treble back **down** by `−20 dB` on playback, **the vinyl surface hiss gets
     turned down by `−20 dB` along with it!** (Genius noise reduction from 1954!)

![Lab 11 plot showing vinyl recording cut, ECC83 RIAA playback mirror curve, and dead-flat 0 dB combined output on the left, plus RIAA accuracy errors when bass or treble capacitors drift on the right.](../../figures/tube-lab-riaa-phono-plot.svg)

![Lab 11 schematic of a dual-ECC83 vinyl phono preamp with a 47 kOhm cartridge input and passive 3180/318/75 us RIAA equalization network.](../../figures/tube-lab-riaa-phono-diagram.svg)

---

## 2. The Three Magic RIAA Numbers (`3180 / 318 / 75 µs`)

You don't need complicated math to understand the entire RIAA standard — it is
built from just **three RC time constants (`τ = R × C`)** that set **three
corner frequencies (`f = 1 ÷ (2π × τ)`)**:

| RIAA Constant | Time Constant (`τ`) | Corner Frequency (`f`) | What it does during **Playback** |
| --- | ---: | ---: | --- |
| **`T1` (Bass Pole)** | **`3180 µs`** | **`50.05 Hz`** | Levels off the `+20 dB` deep bass boost below `50 Hz` so sub-sonic rumble doesn't explode. |
| **`T2` (Mid Zero)** | **`318 µs`** | **`500.5 Hz`** | Creates a gentle flat shelf through the middle vocal octave (`500 Hz – 2.1 kHz`). |
| **`T3` (Treble Pole)** | **`75 µs`** | **`2122 Hz`** | Smoothly rolls treble back down by `−20 dB` up to `20 kHz` — scrubbing out record hiss! |

Multiply the vinyl recording curve by the playback RIAA curve:

```text
Vinyl Cut (dB)  +  Phono Preamp RIAA (dB)  =  0.0 dB Dead-Flat Music!
```

And at `1 kHz` (the reference `0 dB` point), a typical Moving-Magnet (MM) phono
preamp provides **`~40 dB` (`100×`) of gain** so a `5 mV` cartridge becomes a
strong **`0.5 V`** line-level signal ready for your main amplifier!

> **Worked Real-World Example — Tracing a `5 mV` Turntable Across Bass, Mid & Treble (Why There Is a `40 dB` Swing Inside RIAA!):**
> Play a record containing three equal-loudness test tones (`20 Hz` kick drum, `1 kHz` vocal, `20 kHz` hi-hat):
> * On the **vinyl plastic**, the cutting lathe shrunk `20 Hz` to **`0.5 mV`** (`−20 dB`), kept `1 kHz` at **`5 mV`** (`0 dB`), and boosted `20 kHz` to **`50 mV`** (`+20 dB`)!
> * Inside your **Tube Phono Preamp**, Stage 1 + RIAA + Stage 2 gives **`+60 dB` (`1,000×`)** at `20 Hz`, **`+40 dB` (`100×`)** at `1 kHz`, and **`+20 dB` (`10×`)** at `20 kHz`!
> * Multiply them together: `0.5 mV × 1000 = 0.50 V`, `5 mV × 100 = 0.50 V`, `50 mV × 10 = 0.50 V` — **all three tones come out dead-flat `0.50 V`**, while vinyl crackle hiss got cut `10×` quieter!

---

![Log-frequency RIAA mirror diagram showing how the vinyl lathe cutting curve and the complementary tube phono playback curve sum to a flat 0 dB audio response from 20 Hz to 20 kHz.](../../figures/tube-lab-riaa-eq-curve-diagram.svg)

## 3. Classic Dual-`ECC83` Passive RIAA Architecture

Why do audiophiles love a **two-stage `ECC83` passive RIAA preamp**? Look how
cleanly it ties together everything you learned in Labs 1–10:

```text
5 mV Cartridge (47 kΩ load)
   → ECC83 Stage #1 (+35 dB raw gain, Lab 1 self-bias!)
   → 4-Part Passive RIAA RC Filter (R1, R2, C1, C2 — drops ~20 dB at 1 kHz!)
   → ECC83 Stage #2 (+28 dB recovery gain → ~40–43 dB total at 1 kHz!)
   → 0.5 V Line Output (into your HiFi Volume Pot from Lab 9!)
```

- **Why TWO `ECC83` stages?** Because the passive RIAA filter throws away
  `~20 dB` (`10×`) of gain at `1 kHz` in order to leave `+20 dB` of headroom
  for boosting `20 Hz` bass! Stage 1 supplies `+35 dB`, the RIAA filter loses
  `−20 dB` at `1 kHz` (`0 dB` at `20 Hz`), and Stage 2 adds `+28 dB` back →
  landing right around **`+40 to +43 dB`** at `1 kHz` (`+60 dB` at `20 Hz`!).
- **Why `±1%` precision capacitors & resistors matter:** Look at Panel 2 of the
  plot above! Using sloppy `±20%` ceramic caps can bend bass or treble off by
  `2–4 dB`, completely changing the tonal balance of every record you own.
  Audiophile phono preamps use `±1%` metal-film resistors and `±1–2%`
  polypropylene/polystyrene capacitors to stay inside **`±0.2 dB`** from
  `20 Hz` to `20 kHz`!

---

## Slow-Motion Freeze-Frame: Follow THREE Notes From ONE Vinyl Groove Pin-by-Pin!

Imagine one vinyl record playing THREE equally loud studio test notes at the exact same time: a **`20 Hz` Kick Drum**, a **`1 kHz` Singer's Voice**, and a **`20 kHz` Cymbal Shimmer**! Let's pause time at every stage of our Lab 11 circuit and do tiny baby-step arithmetic!

### Freeze-Frame A: Leaving the Turntable Cartridge (`in`, Loaded by `RIN = 47 kΩ`)

Because the record factory pre-tilted the plastic groove using the RIAA cutting curve, the three originally-equal notes leave your `MM` cartridge at **wildly unequal voltages**:
- **`20 Hz` Kick Drum:** **`0.5 mV`** (`10×` quieter than `1 kHz` = `−20 dB`!).
- **`1 kHz` Singer's Voice:** **`5.0 mV`** (the `0 dB` reference!).
- **`20 kHz` Cymbal Shimmer:** **`50.0 mV`** (`10×` louder than `1 kHz` = `+20 dB`!).

### Freeze-Frame B: Exiting `ECC83` Stage 1 (`p1`, Raw Gain `+35 dB ≈ 56×`!)

Stage 1 (`X1`, `RP1 = 100 kΩ`, `RK1 = 1.5 kΩ`, `CK1 = 100 µF`) amplifies ALL THREE frequencies equally by **`~56×`**:

```text
  20 Hz Kick Drum  :   0.5 mV × 56  =    28 mV  (0.028 V)
   1 kHz Voice     :   5.0 mV × 56  =   280 mV  (0.280 V)
  20 kHz Cymbal    :  50.0 mV × 56  = 2,800 mV  (2.800 V!)
```

Notice why `ECC83` Stage 1 runs from a tall **`250 V` supply**! Even on loud records with big `20 kHz` clicks (`2.8 V` at `p1`), `250 V` gives Stage 1 massive clean headroom so loud treble spikes never distort!

### Freeze-Frame C: Passing Through the 4-Part Passive RIAA Filter (`r_in → r_out`)

Now watch how **`R1 (200 kΩ) + Stage 1 R_out (~38 kΩ) = ~238 kΩ`** on top, working against **`R2 (26.1 kΩ)`, `C1 (12.2 nF)`, and `C2 (3.3 nF)`** down to ground, sorts all three notes back to EQUAL height using capacitor reactance (`X_C = 1 ÷ (2π × f × C)`):

```text
1) 20 Hz Kick Drum (28 mV entering):
   X_C1 = 1 ÷ (2π × 20 × 12.2 nF) = 652 kΩ   (HUGE — nearly disconnected!)
   X_C2 = 1 ÷ (2π × 20 ×  3.3 nF) = 2,411 kΩ (2.4 MΩ — totally invisible!)
   Result: Almost NOTHING drains to ground! Nearly all of the 28 mV walks right
           past R1 into r_out  ->  ~22 to 26 mV! (Saved all the bass!)

2) 1 kHz Singer's Voice (280 mV entering):
   X_C1 = 1 ÷ (2π × 1,000 × 12.2 nF) = 13.0 kΩ!
   So R2 (26.1 kΩ) + C1 (13.0 kΩ) acts like ~29 kΩ draining to ground,
   in parallel with C2 (48.2 kΩ) -> combined bottom impedance ~26 kΩ!
   Voltage divider:  26 kΩ ÷ (238 kΩ + 26 kΩ) = 26 ÷ 264 ≈ 0.098 (almost 1/10 = -20 dB!)
   Result: 280 mV × 0.098  =  ~27.5 mV!  (Voice now matches the 20 Hz kick drum!)

3) 20 kHz Cymbal + Vinyl Surface Hiss (2,800 mV entering):
   X_C2 = 1 ÷ (2π × 20,000 × 3.3 nF) = ONLY 2.41 kΩ!! (A wide-open drain to ground!)
   Voltage divider:  2.41 kΩ ÷ (238 kΩ + 2.41 kΩ) = 2.41 ÷ 240.4 ≈ 0.010 (1/100 = -40 dB!)
   Result: 2,800 mV × 0.010  =  ~28.0 mV!  (Cymbal matches BOTH bass & voice —
           AND 20 kHz vinyl dust hiss just got crushed 10× quieter relative to vocals!)
```

### Freeze-Frame D: Exiting `ECC83` Stage 2 (Recovery Gain `+25–28 dB`, `~18–25×`)

Every single note enters Stage 2 at the **exact same `~25–28 mV`**! Stage 2 calmly boosts all three frequencies equally by `~18–20×` → delivering **`~0.50 V` at `20 Hz`, `~0.50 V` at `1 kHz`, and `~0.50 V` at `20 kHz` — dead-flat `±0.0 dB` studio master music!**

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

1. **The Healthy Sweet Spot (`RIN = 47 kΩ`, `R1 = 200 kΩ`, `R2 = 26.1 kΩ`, `C1 = 12.2 nF ±1%`, `C2 = 3.3 nF ±1%`):**
   - **What you hear:** Warm, punchy, lifelike vinyl playback — tight kick drums, natural vocals, silky cymbals, and whisper-quiet background between tracks (`±0.2 dB` RIAA accuracy!).
2. **Classic Mistake #1 — Skipping the Phono Preamp (Plugging a Turntable Straight Into a Normal `AUX` Input):**
   - **What you hear:** Almost silent until you crank the volume knob to `10` (bringing up huge hiss!), and then the music sounds **horribly tinny, screechy, and harsh like a cheap transistor radio with ZERO bass!**
   - **Why:** You're listening straight to the pre-warped vinyl curve (`−20 dB` bass, `+20 dB` treble) at `5 mV` instead of `500 mV`!
   - **1-Step Fix:** Always route a turntable through a dedicated RIAA phono preamp before your line-level amp!
3. **Classic Mistake #2 — Doubling Treble Cap `C2` (`3.3 nF → 6.6 nF`, or Using Cheap `±20%` Caps):**
   - **What you hear:** **Dull, lifeless cymbals, muffled vocals, and overly thick dark tone** (`−4.1 dB` lost at `20 kHz`!).
   - **Why:** Doubling `C2` doubles `T3` from `75 µs` to `150 µs`, cutting the treble corner frequency in half (`2122 Hz → 1061 Hz`) so treble gets drained to ground an octave too early!
   - **1-Step Fix:** Measure `C1` (`12.2 nF`) and `C2` (`3.3 nF`) with a capacitance meter (or buy `±1%` polypropylene/polystyrene film caps) before soldering!
4. **Classic Mistake #3 — Designing `R1` Without Counting Stage 1's `R_out (~38 kΩ)`:**
   - **What you hear:** Slightly **bloated upper bass and darkened highs** (`1.5–2 dB` tilt across the whole album).
   - **Why:** The passive RIAA filter doesn't know where `R_out` ends and `R1` begins — it only sees their sum (`R_out + R1`). If your calculator asked for `238 kΩ` total and you soldered a `238 kΩ` resistor without subtracting Stage 1's `38 kΩ`, the filter actually sees `276 kΩ` (`+16%` too big)!
   - **1-Step Fix:** Always subtract the driving tube's output impedance (`~38 kΩ` for an `ECC83` with `100 kΩ` plate load) from your calculated `R1` — just like `238 kΩ − 38 kΩ = 200 kΩ` in our netlist!

---

## 4. Guided Exercises in Interactive Lab 11

Open [tube-riaa-phono-lab.html](../../interactive/tube-riaa-phono-lab.html) and
run all four experiments:

1. **Exact RIAA Match (`Story 1`):** Notice the orange Vinyl Cut curve and teal
   RIAA Preamp curve form a perfect X crossing right at `1 kHz` — and their sum
   (thick navy line) stays razor-flat at **`±0.0 dB`**!
2. **No RIAA Preamp (`Story 2`):** Check **Bypass RIAA EQ** (simulating
   plugging a turntable straight into a normal Line input!). Watch the navy
   combined output drop **`−20 dB` in the bass** and spike **`+20 dB` in the
   treble** — instant tinny megaphone sound!
3. **Wrong Bass Cap (`Story 3`):** Push `T1` up by `+50%` (`4770 µs`). Watch
   the navy playback line hump up **`+2.9 dB`** at `20 Hz` — boomy, muddy vinyl
   bass!
4. **Wrong Treble Cap (`Story 4`):** Double `T3` from `75 µs` → `150 µs`. Watch
   highs drop **`−4.1 dB` at `20 kHz`** (and notice the whole curve tilts by
   `6 dB` from bass to treble!) — dull, lifeless cymbals!

---

## 5. Run It Yourself in SPICE (Verify Exact Passive RIAA Transfer in `.AC`!)

Run this compact SpiceSharpParser netlist to measure your passive RIAA filter's
exact `dB` gain at `20 Hz`, `1 kHz`, and `20 kHz` — and check whether it hits
the official **`+19.3 dB` (`20 Hz`) / `0.0 dB` (`1 kHz`) / `−19.6 dB` (`20 kHz`)**
RIAA targets!

```spice
Passive RIAA network driven by ECC83 Stage 1 (R_out ~ 38 kOhm included in R1!)
.INCLUDE "standard-analog.lib"

* Stage 1: ECC83 phono input stage (47 kOhm standard MM cartridge load!)
VB b 0 250
VIN in 0 AC 5m
RIN in 0 47k
RK1 k1 0 1.5k
CK1 k1 0 100u
RP1 b p1 100k
X1 p1 in k1 ECC83

* Coupling cap + 4-part passive RIAA network (tuned for Stage 1 Rout ~ 38 kOhm)
CC1 p1 r_in 470n
R1 r_in r_out 200k     ; R1 + Rout (~38k) sets main bass/treble charging impedance
R2 r_out r_mid 26.1k   ; Forms 318 us midband zero with C1
C1 r_mid 0 12.2n       ; Sets 3180 us bass pole + 318 us mid zero
C2 r_out 0 3.3n        ; Sets 75 us treble roll-off!
RLOAD r_out 0 1Meg     ; Stage 2 ECC83 grid-leak resistor

.AC DEC 25 20 20k
.PRINT AC VDB(r_out)
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

Here is EVERY single line of our passive RIAA phono netlist translated into plain English:

- **Line 1 (`Passive RIAA network driven by ECC83 Stage 1...`):** The **title line** explaining the circuit (not a component).
- **Line 2 (`.INCLUDE "standard-analog.lib"`):** Loads the built-in vacuum-tube library so SPICE knows the real physics of our `ECC83` triode.
- **Line 5 (`VB b 0 250`):** Quiet **`250 V` DC `B+` power supply** between node `b` and ground (`0`).
- **Line 6 (`VIN in 0 AC 5m`):** Simulates a **Moving-Magnet (`MM`) vinyl phono cartridge** generating a tiny **`5 mV` (`0.005 V`)** AC test signal between input node `in` and ground (`0`).
- **Line 7 (`RIN in 0 47k`):** The industry-standard **`47 kΩ` MM cartridge loading resistor** from `in` to ground (`0`), keeping the cartridge's magnetic coil resonance smooth and flat.
- **Line 8–9 (`RK1 k1 0 1.5k` and `CK1 k1 0 100u`):** Stage 1's **self-bias cathode resistor (`1.5 kΩ`)** and giant **`100 µF` cathode bypass capacitor** (large enough to keep full gain all the way down below `20 Hz` deep bass!).
- **Line 10 (`RP1 b p1 100k`):** Stage 1's **`100 kΩ` plate load resistor** connecting `+250 V` (`b`) to the tube's plate (`p1`).
- **Line 11 (`X1 p1 in k1 ECC83`):** Stage 1 **`ECC83` preamp triode** (Plate = `p1`, Grid = `in`, Cathode = `k1`). Supplies `~+35 dB` (`~56×`) clean voltage gain!
- **Line 14 (`CC1 p1 r_in 470n`):** Large **`470 nF` (`0.47 µF`) coupling capacitor** blocking `+160 V` DC plate voltage from entering the RIAA network while passing `20 Hz` bass effortlessly.
- **Line 15 (`R1 r_in r_out 200k`):** Top **`200 kΩ` RIAA series resistor** — together with Stage 1's `~38 kΩ` output impedance (`200 kΩ + 38 kΩ = 238 kΩ`), it feeds both RIAA capacitor branches.
- **Line 16 (`R2 r_out r_mid 26.1k`):** The **`26.1 kΩ` midband shelf resistor** sitting in series with `C1` (`26.1 kΩ × 12.2 nF = 318.4 µs` — literally **`T2 = 318 µs`**!).
- **Line 17 (`C1 r_mid 0 12.2n`):** The **`12.2 nF` bass/mid RIAA capacitor** from `r_mid` to ground (`0`), creating both the `50 Hz` (`3180 µs`) bass pole and the `500 Hz` (`318 µs`) mid zero!
- **Line 18 (`C2 r_out 0 3.3n`):** The **`3.3 nF` treble RIAA capacitor** from `r_out` straight to ground (`0`), setting the **`75 µs` (`2122 Hz`) treble roll-off** that removes record hiss!
- **Line 19 (`RLOAD r_out 0 1Meg`):** Represents Stage 2 `ECC83`'s **`1 MΩ` grid-leak resistor** loading the output of the RIAA filter.
- **Line 21 (`.AC DEC 25 20 20k`):** Sweep AC frequencies from **`20 Hz` to `20 kHz`** (`25` points per decade).
- **Line 22 (`.PRINT AC VDB(r_out)`):** Print output level in `dB` at `r_out` — compare `20 Hz` and `20 kHz` against `1 kHz` to verify **`+19.3 dB / 0.0 dB / −19.6 dB`** exact RIAA playback accuracy!
- **Line 23 (`.END`):** Ends the SPICE netlist.

</details>

---

## 6. Quick Junior FAQ

- **What is the difference between a `MM` (Moving Magnet) and `MC` (Moving Coil) phono cartridge?**
  - **MM (`~3 – 6 mV`, `47 kΩ` load):** Standard hi-fi cartridge — needs
    `~40 dB` gain (two `ECC83` stages handle this easily!).
  - **MC (`~0.2 – 0.5 mV`, `100 Ω` load):** Ultra-low output audiophile
    cartridge — `10×` quieter than MM! Needs an extra **`1:10` step-up
    transformer** (or an ultra-quiet `JFET`/triode head amp) in front of the
    `ECC83` phono stage so tube hiss doesn't drown out the music.
- **Why does my vinyl phono preamp need a `47 kΩ` input resistor instead of `1 MΩ`?**
  Moving-Magnet cartridges are tiny electromagnetic coils with huge inductance
  (`~500 mH`). Every MM cartridge manufacturer tunes its stylus + coil resonance
  to sound flat specifically when loaded by **`47 kΩ` in parallel with
  `100–250 pF`** (tonearm cable + `ECC83` Miller capacitance)!

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — if the RIAA filter is made ONLY of passive resistors and capacitors (which can NEVER boost anything!), how does it 'boost' bass by `+20 dB`?"**
   AHA!! That is the BEST beginner lightbulb moment in audio electronics! A passive filter truly **cannot** boost `20 Hz` — instead, it leaves `20 Hz` **alone (`0 dB` loss)** while cutting `1 kHz` down by **`−20 dB`** and cutting `20 kHz` down by **`−40 dB`**! Then Stage 2 adds **`+28 dB`** of flat gain back across ALL frequencies — so *relative to `1 kHz`*, `20 Hz` ends up **`+20 dB` higher** and `20 kHz` ends up **`−20 dB` lower**!
2. **"Why do we need a HUGE `100 µF` cathode cap (`CK1`) and `470 nF` coupling cap (`CC1`) here when guitar amps used `22 µF` and `22 nF`?"**
   Because a vinyl phono preamp MUST stay ruler-flat all the way down to **`20 Hz`** (sub-bass!), whereas a guitar's lowest string is `82 Hz`! Smaller caps would roll off deep `20–40 Hz` vinyl bass and ruin our exact `±0.2 dB` RIAA accuracy!
3. **"Why is the official RIAA target at `20 Hz` `+19.3 dB` instead of `+20.0 dB`, and `−19.6 dB` at `20 kHz` instead of `−20.0 dB`?"**
   Because the smooth RC curves are still gently bending near `20 Hz` (just below the `50 Hz` corner `T1`) and near `20 kHz` (almost `10×` above the `2122 Hz` corner `T3`). At `10 Hz` it reaches `+19.8 dB`, and at `20 Hz` the exact textbook RIAA curve passes through **`+19.3 dB`** (`20 Hz`), **`0.0 dB`** (`1 kHz`), and **`−19.6 dB`** (`20 kHz`)!
4. **"Why is `12.2 nF` (`C1`) such a weird number? Can I buy a `12.2 nF` capacitor at a store?"**
   Great practical catch! Standard store values are `12 nF` (`0.012 µF`) or `10 nF`! Real DIY tube builders hit `12.2 nF` by wiring two precision film capacitors **in parallel** (capacitors in parallel ADD directly!): **`10 nF + 2.2 nF = 12.2 nF`** — exact to `0.1%`!
5. **"Does a tube phono preamp have noticeable background hiss because it has `+40` to `+60 dB` (`1,000×`!) of gain?"**
   It CAN if you're careless! Because `5 mV` gets amplified `100×` to `1,000×`, every bit of power-supply hum or cheap resistor noise gets magnified `1,000×` too! That's why phono preamps ALWAYS use ultra-clean `B+` filtering (Lab 8!), DC-heated `6.3 V` filaments (zero `50/60 Hz` AC heater hum!), low-noise metal-film resistors, and quiet selected `ECC83` / `12AX7` tubes.
6. **"Why does the RIAA curve level off below `50 Hz` (`T1 = 3180 µs`) instead of keeping boosting bass forever?"**
   Because slightly warped vinyl records and turntable motor bearings create tiny `2–15 Hz` wobbles (**sub-sonic rumble**). Leveling off at `50 Hz` stops those invisible wobbles from getting boosted `+40 dB` and slamming your woofer cones back and forth!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Guess each answer before reading the solution!

1. **Puzzle 1:** At `1 kHz`, your `MM` turntable outputs `5 mV` and your phono preamp has `+40 dB` (`100×`) gain. What voltage leaves the phono preamp at `1 kHz`?
   - *Answer:* `5 mV × 100 = 500 mV =` **`0.50 V`** — right in the sweet spot for a HiFi amplifier!
2. **Puzzle 2:** Look at the two RIAA time constants **`T1 = 3180 µs`** and **`T2 = 318 µs`**. Why is `T1` **exactly `10×` bigger** than `T2`?
   - *Answer:* Because a **`10×`** span in frequency (`50 Hz` to `500 Hz`) creates an exact **`10×` (`20 dB`)** change in voltage — undoing the factory's `−20 dB` bass cut!
3. **Puzzle 3:** You accidentally install **`C2 = 6.6 nF`** instead of **`3.3 nF`** (`2×` too big!). Will your vinyl records sound **too bright** or **too dark/muffled**?
   - *Answer:* **Too dark / muffled (`−4.1 dB` at `20 kHz`)!** A bigger `C2` drains treble to ground twice as easily, cutting highs an octave too early.
4. **Puzzle 4:** Why does cutting treble by **`−20 dB`** during playback make vinyl records sound **quieter and cleaner** instead of dull?
   - *Answer:* Because the record factory boosted the *music's* treble by **`+20 dB`**, while plastic dust hiss was added *after* cutting (`0 dB`)! Cutting treble by `−20 dB` brings music right back to `0 dB` flat while pushing dust hiss **`10×` quieter (`−20 dB`)**!

---
- **Congratulations — you finished all 11 core analog vacuum-tube labs!**
  Continue into **Labs 12–18** starting with
  [Lab 12: Real-Time `.TRAN` & `FIXEDTRAP`](tube-realtime-tran-junior-guide.md)
  to learn how real-time `48–192 kHz` SPICE audio, native Koren stamps,
  blocking bloom, Schur MNA reduction, Ultra-Linear/SRPP, and SLO/Dumble
  voicing work — or head back to the
  [All tube labs](tube-circuits-junior-labs.md) and our full-amp
  [EL34 Push-Pull HiFi Amplifier Cookbook](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md)!
