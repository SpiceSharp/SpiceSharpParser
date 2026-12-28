# Lab 14 Guide: Static Waveshaper + FIR vs. Full `.TRAN` — Grid-Current Blocking Distortion & Bloom

[Open Interactive Lab 14](../interactive/tube-blocking-distortion-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 13: Newton & Native Koren](tube-newton-koren-junior-guide.md) · [Lab 15: Aliasing & Oversampling →](tube-aliasing-oversampling-junior-guide.md)

**If you open the `.NET 10` [Tube Audio Studio](../../../samples/tube-audio-studio/README.md),
you can hot-swap live between two fundamentally different classes of real-time
SPICE engine (across 9 selectable engine modes):**
1. **`⚡ Fast Koren LUT + Minimum-Phase FIR`** (`~1.5%` CPU — solves SPICE `.OP`,
   `.DC`, and `.AC`, then runs a `1×–8×`-oversampled Koren waveshaper +
   1920-tap cabinet/EQ FIR filter).
2. **`🚀 DK-MNA` & `🔬 Pure SpiceSharp` Live Full `.TRAN` (8 modes)** (`~2%–38%`
   CPU — `FixedTrap`, `Gear/BDF2`, `FixedEuler`, adaptive LTE `Trap`/`Gear`, and
   `Behavioral B-Src`, solving every capacitor, inductor, and grid current
   cycle-by-cycle at `¼×`–`4×` `192 kHz`!).

Beginners ask a great question: *"Wait — if both use the exact same Koren tube
curve and frequency response, why do guitarists hear and feel a difference on
hard pick attacks?"*

The answer is **circuit memory inside the nonlinear loop** — most famously
**coupling-capacitor blocking distortion and dynamic bias bloom**!

> **Hear it yourself!** Open the offline
> [Lab 14 Interactive Playground](../interactive/tube-blocking-distortion-lab.html)
> and click **🔊 Hear Full `.TRAN` (Blooms!)** vs. **🔊 Hear Static LUT (Flat)**!

---

## 1. How a Loud Guitar Pick Attack Temporarily Re-Biases Your Tube!

Look at what sits between Stage 1's plate and Stage 2's grid in almost every
tube guitar amp (`Fender Tweed`, `Marshall Plexi`, `Vox AC30`):
- **Coupling capacitor `CC`** (`10 nF – 47 nF`)
- **Grid-stopper resistor `R_stop`** (`68 kΩ`)
- **Grid-leak resistor `RG`** (`470 kΩ` to ground)
- **Stage 2 Grid-to-Cathode path**, which acts like a **one-way vacuum diode**
  (`IG1 ≈ 500 µA` at `+1 V`) whenever `V(Grid)` rises above `V(Cathode)`!

Now follow a loud guitar strum millisecond by millisecond:

1. **Gentle picking (`< 1.3 Vpk`):** Stage 2's grid stays negative relative to
   its cathode (`+1.32 V`). Grid current is **`0 µA`**. `CC` holds a steady DC
   voltage, so **Fast Waveshaper + FIR** and **Full `.TRAN`** sound practically
   identical!
2. **Hard pick attack (`+5 Vpk` surge from Stage 1):**
   - On the **positive half-waves**, `V(Grid)` tries to swing above `+1.32 V`.
   - The grid immediately **conducts current (`~300 µA`)** like a forward-biased
     diode, rapidly **charging coupling capacitor `CC` negative** through the
     low-resistance path (`R_plate + R_stop`)!
   - On the **negative half-waves**, the grid diode shuts OFF! Now that trapped
     negative charge on `CC` has only one slow escape route: bleeding through
     the big **`470 kΩ` grid-leak resistor `RG`**!
3. **Dynamic Bias Shift & "Bloom":**
   - Because `CC` charges fast (`~1.5 ms`) and discharges slow
     (`τ = RG × CC ≈ 10–45 ms`), Stage 2's DC grid bias **slides `−2 V` to
     `−4 V` colder right during the pick hit**!
   - For the first `15–40 ms`, the waveform pinches asymmetrically toward
     cutoff (punchy compression); then as `CC` bleeds back toward `0 V`, the
     tube's gain and warmth **swell ("bloom") back open** while the chord
     sustains!

A **memoryless waveshaper (`y = f(x)`) + linear FIR filter** has a frozen
bias point (`Q` never moves!), whereas **Full SPICE `.TRAN`** tracks the exact
charge `Q = C · V` on every coupling and cathode-bypass capacitor on every
single audio sample!

![Lab 14 plot showing coupling capacitor CC charging negatively during a 4.5 Vpk guitar pick burst and blooming back over 25 ms on the left, and showing the resulting horizontal bias shift of the ECC83 transfer curve on the right.](../figures/tube-lab-blocking-distortion-plot.svg)

![Lab 14 schematic illustrating how positive-grid diode conduction charges Cc negatively during hard strums and slowly recovers through Rg.](../figures/tube-lab-blocking-distortion-diagram.svg)

---

## 2. Why Capacitor Size Shapes "Tight Rock" vs. Vintage "Farty" Blocking

| Coupling Cap `CC` & `RG` | Recovery Time `τ = RG × CC` | What Guitarists Feel & Hear |
| --- | --- | --- |
| **`100 nF` + `680 kΩ`** *(1950s Tweed)* | **`~68 ms`** *(very slow!)* | Huge bass; hard strums can briefly choke/"splat" into cutoff (**blocking distortion**) before blooming back! |
| **`22 nF` + `470 kΩ`** *(Classic Blues/Plexi)* | **`~10 ms`** *(sweet spot)* | Chewy, touch-sensitive compression and singing note bloom without choking. |
| **`4.7–10 nF` + `220 kΩ`** *(Modern High-Gain)* | **`~1–2 ms`** *(instant)* | Razor-tight, crisp palm-muted chugs that never mush out on fast 16th-note riffs! |

---

## 3. Guided Exercises in Interactive Lab 14

Open [tube-blocking-distortion-lab.html](../interactive/tube-blocking-distortion-lab.html)
and try these four experiments:

1. **Confirm clean equivalence:** Click **Story 1** (`1.1 Vpk` gentle picking).
   Notice `Peak Bias Shift = 0.00 V` — the dashed static curve and solid `.TRAN`
   curve lie right on top of each other!
2. **Watch and hear note bloom:** Click **Story 2** (`5.0 Vpk`), then compare
   **🔊 Hear Full `.TRAN` (Blooms!)** vs. **🔊 Hear Static LUT (Flat)**. Watch
   the orange DC bias trace dip to `−2.85 V` during the attack and recover!
3. **Trigger vintage Tweed blocking:** Click **Story 3** (`CC = 100 nF`,
   `R_stop = 15 kΩ`). See how `−V(CC)` plunges below `−5 V`, pinching the plate
   waveform nearly silent right after the attack!
4. **Tighten up for fast rock:** Click **Story 4** (`CC = 6.8 nF`,
   `RG = 220 kΩ`). Recovery drops to `1.5 ms` — instant bounce-back!

---

## 4. Run It Yourself in SPICE (`.TRAN` Blocking Bias Shift Measurement)

Run this 2-stage coupled `ECC83` transient simulation to measure the negative
DC bias shift (`min_grid_bias`) stored on `CC` right after an overdrive burst:

```spice
Measure ECC83 coupling-capacitor blocking bias shift during overdrive
.INCLUDE "standard-analog.lib"
.OPTIONS METHOD=FIXEDTRAP
VB b 0 250
* 5 Vpk 250 Hz burst representing Stage 1 plate swing into coupling cap CC
VDRIVE s1 0 SIN(160 6.0 250)
RSTOP1 s1 cc_in 47k
CC cc_in g2_pre 22n
RG g2_pre 0 470k
RSTOP2 g2_pre g2 68k
RP2 b p2 100k
RK2 k2 0 1.5k
CK2 k2 0 22u
X2 p2 g2 k2 ECC83
.TRAN 25u 25m
.MEAS TRAN max_grid_clamp MAX V(g2) FROM=4m TO=25m
.MEAS TRAN min_grid_swing MIN V(g2) FROM=4m TO=25m
.END
```

Notice what `.MEAS` reveals on a symmetrical `±6 V` input drive:
- **`max_grid_clamp` clamps near `+2.0 V`** (stopped by `IG1` grid diode conduction + `RSTOP2`),
- while **`min_grid_swing` plunges below `−6.5 V`** because `CC` picked up over
  `−2 V` of self-rectified negative blocking bias!

---

## 5. Beginner FAQ

- **When should I use `Fast Koren + FIR` vs. `Live Full SPICE .TRAN`?**
  - **`Fast Koren + FIR`** renders a **5-minute stereo song in ~2.2 seconds**
    (`~140×` real-time) and uses `< 2%` CPU — unbeatable for clean/mild-warmth
    HiFi (`300B`, `RIAA Phono`, `ECC82 Console`) or instant full-album previews!
  - **`Live Full SPICE .TRAN`** captures every dynamic capacitor charge shift
    (`CC` blocking bloom, `CK` cathode shift, power-rail sag, Miller slew) for
    100% authentic touch-sensitive guitar and push-pull power-amp feel!
