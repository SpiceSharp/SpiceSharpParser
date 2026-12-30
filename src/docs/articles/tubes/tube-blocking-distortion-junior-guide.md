# Lab 14 Guide: Static Waveshaper + FIR vs. Full `.TRAN` — Grid-Current Blocking Distortion & Bloom

[Open Interactive Lab 14](../../interactive/tube-blocking-distortion-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 13: Newton & Native Koren](tube-newton-koren-junior-guide.md) · [Lab 15: Aliasing & Oversampling →](tube-aliasing-oversampling-junior-guide.md)

**If you open the `.NET 10` [Tube Audio Studio](../../../../samples/tube-audio-studio/README.md),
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
> [Lab 14 Interactive Playground](../../interactive/tube-blocking-distortion-lab.html)
> and click **🔊 Hear Full `.TRAN` (Blooms!)** vs. **🔊 Hear Static LUT (Flat)**!

---

## If You're Still Confused, Start With These Six Sentences

1. **A coupling capacitor (`Cc`) sits between two stages and blocks DC.** Its
   voltage cannot jump instantly: if the charge on one plate changes, the other
   plate moves with it.
2. **At normal levels the grid stays negative, so almost no grid current
   flows.** The coupling cap keeps its charge and the next stage stays at its
   normal bias point.
3. **A hard pick attack can drive the grid positive.** Then the grid-cathode
   junction acts like a diode, pulling current and charging `Cc` to a new
   voltage. After the peak passes, the capacitor remains charged and biases the
   grid *more negative* than normal.
4. **That temporary bias shift is "blocking distortion."** The tube is pushed
   toward cutoff, so the next notes sound weak, compressed, or fuzzy until the
   charge leaks away through the grid resistor (`Rg`).
5. **The recovery time is set by the `Rg × Cc` time constant** (plus nonlinear
   grid-conduction effects). A large `Cc` recovers slowly and creates a long
   "bloom" or "fart"; a smaller `Cc` recovers quickly but may lose bass.
6. **Static waveshapers miss this memory effect.** A pure static curve maps
   each input voltage to an output voltage instantly; full `.TRAN` includes the
   capacitor charging and recovery, which is why blocking distortion sounds
   different from simple clipping.

### What This Lab Is NOT

- **Not ordinary symmetrical clipping.** Clipping changes the wave shape for
  the duration of the peak; blocking distortion changes the *bias point* and
  affects the notes that follow.
- **Not permanent damage.** The capacitor discharges through `Rg` and the stage
  recovers; the problem is the temporary shift and ugly recovery.
- **Not "just use a bigger coupling cap."** Bigger `Cc` extends bass but also
  stores more charge and lengthens blocking recovery;  it is a tradeoff with
  `Rg` and the desired bass response.
- **Not "blocking" in the sense of no signal.** Signal still passes, but the
  tube is temporarily biased toward cutoff, so gain and headroom collapse.
- **Not fully captured by a static lookup curve.** The effect depends on
  history and time constants; you need a transient or stateful model.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine two different artists painting your guitar sound:

1. **Artist #1 — The Frozen Camera (`Fast Koren LUT + FIR`):**
   - A **Static Waveshaper (`LUT` = Lookup Table)** is like a fixed funhouse mirror: every single time **`+5 V`** walks in, it outputs the **exact same clipped voltage**, whether it's the very first millisecond of your guitar pick striking the string OR half a second later while the chord is fading out!
   - It is **blazingly fast** (`~1.5%` CPU!) and sounds awesome for clean HiFi stereo or mild warmth — **but it has ZERO memory** of what happened 5 milliseconds ago!

2. **Artist #2 — The Real Physical Tube Circuit (`Full SPICE .TRAN`):**
   - Between Stage 1 and Stage 2 of almost every classic tube guitar amp sits a **coupling capacitor (`CC`)** connected to Stage 2's control grid (`g2`) and a big drain resistor (`RG = 470 kΩ`).
   - Think of **`CC`** as a **rainwater bucket** with two completely different pipes attached to it:
     - **A Wide One-Way Trapdoor Fill Pipe (Stage 2's Grid Diode):** As long as you pick your guitar **gently** (`< 1.3 V`), Stage 2's grid stays below its cathode (`+1.32 V`) and the trapdoor stays **100% locked shut!** Zero extra water enters the bucket — so Artist #1 (Static LUT) and Artist #2 (Full `.TRAN`) sound **virtually identical!**
     - **Now SLAM a Loud Guitar Chord (`+6 V` pick attack!):** The upward wave pushes Stage 2's grid ABOVE `+1.32 V`, **flinging open the one-way trapdoor!** Electricity rushes into the grid and rapidly fills `CC` with **extra trapped negative charge** in just **`~2 milliseconds`**!
     - **A Tiny Drinking-Straw Drain (`RG = 470 kΩ`):** Half a wave later, the guitar wave swings downward — **SLAMMING the one-way trapdoor shut!** Now all that extra negative voltage trapped on `CC` can ONLY trickle out slowly through the tiny `470 kΩ` resistor (`10–68 ms`)!
   - **What you FEEL under your fingers:** For the first `15–40 ms` after your pick hits the string, that trapped negative charge pushes Stage 2 temporarily **colder toward cutoff** — softening the harsh pick click and pinching the attack. Then, as the tiny `470 kΩ` straw slowly empties the bucket, the tube's warmth and sustain **swell ("bloom") back open**! If `CC` is WAY too huge (`100 nF`), the amp momentarily chokes almost completely silent — that's famous vintage **"blocking distortion"**!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every single overdrive and solver term in Lab 14 explained in plain everyday English:

| Symbol / Word | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`LUT` (Lookup Table)** | **Static Waveshaper (`y = f(x)`)** — a pre-computed table mapping every input voltage to ONE fixed output voltage (zero memory!). | A fixed funhouse mirror that bends every input identically regardless of past notes. |
| **`FIR` Filter** | **Finite Impulse Response** — a super-fast digital tone/speaker cabinet filter (`1920` taps) reproducing exact linear EQ & speaker acoustics. | A precision digital stencil that shapes bass, mids, and cabinet airiness with zero CPU lag. |
| **`Full .TRAN` / `DK-MNA`** | **Full Dynamic SPICE Transient simulation** solving every tube, grid diode, and capacitor charge (`Q = C · V`) sample-by-sample in real time! | Tracking every single drop of water entering and leaving every bucket `48,000–192,000` times per second! |
| **`CC` (`22 nF`)** | **Coupling Capacitor** connecting Stage 1's high-voltage plate (`+160 V`) to Stage 2's `0 V` grid. Blocks DC, passes AC music — and stores blocking charge! | The rainwater bucket that catches charge during hard strums and slowly empties afterward. |
| **`R_stop` (`68 kΩ`)** | **Grid-Stopper Resistor** wired right in front of Stage 2's grid (`g2`). Limits harsh grid-current spikes AND blocks radio interference! | A partial throttle valve keeping the one-way trapdoor from flooding `CC` too violently. |
| **`RG` (`470 kΩ`)** | **Grid-Leak Resistor** wired from `g2_pre` to ground (`0`). Anchors DC bias at `0 V` AND sets how slowly `CC` drains after overdrive! | The tiny drinking straw slowly draining trapped negative charge back to `0 V`. |
| **`IG1` (Grid Current)** | Positive current flowing **INTO** the control grid whenever `V(g2)` rises above `V(k2)` (`+1.32 V`). Normally `0 µA` on clean notes; jumps to `~100–500 µA` on hard overdrive! | Water rushing through the one-way trapdoor when pressure exceeds `+1.32 V`. |
| **Grid Diode** | The natural physical one-way valve formed between a hot cathode emitting electrons and a positive grid catching them! | A spring-loaded check valve: open wide when `V(g2) > V(k2)`, slammed shut when `V(g2) < V(k2)`. |
| **Blocking Distortion** | Extreme temporary bias shift (`−3 V` to `−6 V`) that pushes Stage 2 briefly into **cutoff** (momentary choking / "splatty" fuzz) after a huge pick attack! | Stuffing a giant gulp into a pipe so fast that it momentarily backs up and coughs before flowing smoothly. |
| **Dynamic Bias Bloom** | The beloved musical swelling sensation as trapped negative charge drains off `CC` over `10–40 ms` and the note opens back up into singing sustain! | A brass horn player hitting a tight crisp attack and then letting the note swell warm and loud. |
| **`τ = RG × CC`** | **Recovery Time Constant** (in milliseconds) controlling how fast `63%` of the trapped blocking bias drains back to normal! | How many milliseconds the bucket needs to empty through the drinking straw (`1.5 ms` = tight metal; `10 ms` = sweet rock; `68 ms` = squishy vintage Tweed!). |
| **`Cutoff`** | When the grid goes so negative (`< −4 V` on an `ECC83`) that plate current shuts all the way down to `0 mA` — flattening the bottom of the waveform! | Slamming the water faucet completely OFF (`0` flow). |

</details>

---

## Visual Summary: How to Read the Blocking-Distortion Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Blocking schematic](../../figures/tube-lab-blocking-distortion-diagram.svg) | Coupling capacitor `Cc` between stages, grid resistor `Rg`, and the grid-cathode diode path | Trace the charge path during a positive grid peak: current flows through the grid-cathode junction and charges `Cc`. Then trace the discharge path through `Rg` after the peak. |
| [Bias-shift and recovery plot](../../figures/tube-lab-blocking-distortion-plot.svg) | Left: `Cc` charging negatively during a `4.5 Vpk` pick burst and recovering over `25 ms`. Right: the `ECC83` transfer curve shifted horizontally by the changed bias | Left: read time horizontally and capacitor voltage vertically — watch the sudden charge during the burst, then the slow exponential recovery. Right: the same transfer curve is shifted left/right; the tube is no longer centered on the same operating point. |

**How to read the recovery waveform:** the time axis is in milliseconds; the
grid-burst happens first and charges `Cc` almost instantly through the low
forward resistance of the grid diode. After the burst ends, the only discharge
path is `Rg`, so the voltage decays slowly. In the right panel, that voltage
shift moves the entire transfer curve horizontally — the input signal now
hits a different part of the curve, reducing gain and creating asymmetric
clipping until the bias returns.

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

![Lab 14 plot showing coupling capacitor CC charging negatively during a 4.5 Vpk guitar pick burst and blooming back over 25 ms on the left, and showing the resulting horizontal bias shift of the ECC83 transfer curve on the right.](../../figures/tube-lab-blocking-distortion-plot.svg)

![Lab 14 schematic illustrating how positive-grid diode conduction charges Cc negatively during hard strums and slowly recovers through Rg.](../../figures/tube-lab-blocking-distortion-diagram.svg)

---

## 2. Why Capacitor Size Shapes "Tight Rock" vs. Vintage "Farty" Blocking

| Coupling Cap `CC` & `RG` | Recovery Time `τ = RG × CC` | What Guitarists Feel & Hear |
| --- | --- | --- |
| **`100 nF` + `680 kΩ`** *(1950s Tweed)* | **`~68 ms`** *(very slow!)* | Huge bass; hard strums can briefly choke/"splat" into cutoff (**blocking distortion**) before blooming back! |
| **`22 nF` + `470 kΩ`** *(Classic Blues/Plexi)* | **`~10 ms`** *(sweet spot)* | Chewy, touch-sensitive compression and singing note bloom without choking. |
| **`4.7–10 nF` + `220 kΩ`** *(Modern High-Gain)* | **`~1–2 ms`** *(instant)* | Razor-tight, crisp palm-muted chugs that never mush out on fast 16th-note riffs! |

> **Everyday Intuition — The One-Way Water Check-Valve & Puddle Drain:**
> Picture `CC` as a bucket filled rapidly through a wide firehose (the grid diode turning ON for `1 ms` when you strike a loud chord), yet forced to drain slowly back through a tiny drinking straw (the `470 kΩ` resistor `RG`, taking `10–68 ms`)! While the bucket is still draining, the tube sits pushed temporarily colder — **squashing the harsh pick click and then swelling ("blooming") open into singing sustain** as the bucket empties! That exact time-dependent "feel under your fingers" is why guitarists can instantly tell a real dynamic `.TRAN` tube sim apart from a frozen static waveshaper!

---

## Slow-Motion Freeze-Frame: Follow ONE Hard Guitar Strum (`±6 V`, `250 Hz`) Pin-by-Pin!

Let's hit **PAUSE** on time and walk pin-by-pin through our exact Lab 14 SPICE netlist (`s1` → `RSTOP1 (47 kΩ)` → `cc_in` → `CC (22 nF)` → `g2_pre` → `RG (470 kΩ)` / `RSTOP2 (68 kΩ)` → `g2` → `X2 (ECC83)` → `k2 (+1.32 V)`) with baby-step arithmetic!

### Freeze-Frame A: Silence / Gentle Picking (`VDRIVE = 160 V ± 1.0 V`)

- Left side of `CC` (`cc_in`) rests at **`+160.0 V`** (Stage 1's resting plate voltage).
- Right side of `CC` (`g2_pre` and `g2`) rests at **`0.00 V`** (pulled peacefully to ground by `RG = 470 kΩ`).
- So at idle, `CC (22 nF)` stores a calm **`160.0 V − 0.0 V = 160.0 V`** across its plates.
- Stage 2's cathode (`k2`, with `RK2 = 1.5 kΩ`) rests at **`+1.32 V`** (because `0.88 mA × 1.5 kΩ = 1.32 V`).
- **Gentle pick peak (`+1.0 V`):** `V(g2)` rises to `+1.00 V`. Check `Vgk`:
  `Vgk = V(g2) − V(k2) = +1.00 V − 1.32 V = −0.32 V` (STILL NEGATIVE!).
- **Verdict:** Grid diode stays **100% CLOSED (`IG1 = 0 µA`)**! `CC`'s stored voltage stays frozen at `160.0 V`, so **Static LUT** and **Full `.TRAN`** match like twin photographs!

### Freeze-Frame B: Hard Pick Positive Peak (`VDRIVE` Jumps `+6.0 V` Up to `+166.0 V`!)

WHAM! You dig hard into the guitar string! `VDRIVE` leaps from `160.0 V` up to **`166.0 V`**:

```text
1) Without grid conduction, g2 would try to jump to:  166.0 V − 160.0 V  =  +6.0 V!
2) THE TRAPDOOR OPENS! The instant V(g2) crosses cathode k2 (+1.32 V),
   the grid starts pulling electrons like a forward diode (IG1 ≈ 100–300 µA)!
3) RSTOP2 (68 kΩ) cushions the surge, clamping V(g2) right around +2.0 V
   (that's why our SPICE .MEAS reports max_grid_clamp ≈ +2.0 V!).
4) Meanwhile, that fast grid current rapidly charges coupling cap CC UPWARD
   by ~2.5 V:  160.0 V  ->  162.5 V  (in just ~2 milliseconds!)
```

### Freeze-Frame C: Hard Pick Negative Valley (`2 ms` Later, `VDRIVE` Swings Down to `+154.0 V`!)

Now watch what happens just `2 milliseconds` later (`½` cycle of a `250 Hz` note = `1 ÷ 500 = 2.0 ms`) when `VDRIVE` swings `−6.0 V` downward to **`154.0 V`**:

```text
1) The instant g2 dips below +1.32 V, the grid diode SLAMS SHUT (0 µA)!
2) Remember: CC STILL has 162.5 V trapped across it (NOT 160.0 V)!
3) Subtract CC's stored voltage from the left side (154.0 V):
     V(g2_pre) tries to plunge to:  154.0 V − 162.5 V  =  −8.5 V!
   (After slight circuit loading/bleed, V(g2) plunges below −6.5 V -> min_grid_swing < −6.5 V!)
4) Check Stage 2's grid-to-cathode voltage:
     Vgk  =  V(g2) − V(k2)  =  −6.5 V − 1.32 V  =  −7.82 V!
```

**WHOA!! Look at that asymmetry on a symmetrical `±6.0 V` input!**
- The positive tip got **clamped flat at `+2.0 V`**!
- The negative valley got **shoved all the way down below `−6.5 V`** — deep into Stage 2 **cutoff (`0 mA`)**, pinching the initial attack!

### Freeze-Frame D: Singing Sustain & "Bloom" (`10–30 ms` Later!)

As the hard pick attack settles into a ringing sustained chord, that extra **`2.5 V`** trapped on `CC` slowly bleeds back to `0 V` through **`RG = 470 kΩ`**:

```text
Recovery time constant:  τ = RG × CC = 470,000 Ω × 22×10⁻⁹ F = 0.01034 s = 10.3 ms!
  At t = 10.3 ms (1τ):  63% drained -> bias shift relaxes from −2.5 V -> −0.92 V!
  At t = 20.6 ms (2τ):  86% drained -> bias shift relaxes to   −0.34 V!
  At t = 30.9 ms (3τ):  95% drained -> bias shift relaxes to   −0.12 V -> FULL LUSH SUSTAIN!
```

As Stage 2's bias glides smoothly back up toward `0 V`, the tube wakes back out of cutoff and the guitar chord **blooms open under your fingers!**

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

1. **The Healthy Classic Blues/Rock Sweet Spot (`CC = 22 nF`, `RG = 470 kΩ`, `RSTOP2 = 68 kΩ`):**
   - **What you hear & feel:** `τ = 10.3 ms` — soft pick hits stay sparkling clean, hard strums compress warmly for a split second and then **bloom into singing sustain** without ever choking!
2. **Classic Mistake #1 — Vintage Oversized Coupling Cap + Tiny Grid Stopper (`CC = 100 nF`, `RG = 680 kΩ`, `RSTOP2 = 15 kΩ`):**
   - **What you hear & feel:** `τ = 68 ms`! Strike a loud low-E power chord and the amp briefly **chokes, sputters, and "farts out" almost silent** (`−5 V` bias plunge!) before slowly fading back in! (Fun for raw 1950s Neil Young Tweed grit; terrible for tight modern rock!)
   - **1-Step Fix:** Shrink `CC` from `100 nF` down to **`22 nF`** (or **`6.8–10 nF`** for modern metal!) and keep `RSTOP2` around `47–68 kΩ`.
3. **Classic Mistake #2 — Leaving Out `RSTOP2` (`0 Ω` Directly Into `g2`):**
   - **What you hear:** Two nasty surprises at once! First, with no `68 kΩ` throttle resistor, positive grid peaks slam `CC` much harder and deeper into harsh blocking distortion. Second, the un-filtered `ECC83` grid diode accidentally **demodulates local AM radio stations right out of your guitar speaker!**
   - **1-Step Fix:** Always keep a **`10 kΩ – 68 kΩ` grid-stopper resistor (`RSTOP2`)** soldered as physically close to the tube's grid pin as possible!
4. **Classic Mistake #3 — Using Slow `47 nF + 1 MΩ` (`τ = 47 ms`) in a Fast High-Gain Metal Preamp:**
   - **What you hear:** Fast palm-muted 16th-note chugs (`~60 ms` apart) hit the amp BEFORE the previous note's trapped blocking charge finishes draining → **muddy, sluggish, blurred mush!**
   - **1-Step Fix:** Swap to **`6.8 nF` + `220 kΩ`** (`τ = 1.5 ms`!) — `CC` recovers in a single millisecond so every rapid palm-muted pick hit stays razor-tight and articulated!

---

## 3. Guided Exercises in Interactive Lab 14

Open [tube-blocking-distortion-lab.html](../../interactive/tube-blocking-distortion-lab.html)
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

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

Here is EVERY single line of our blocking-distortion `.TRAN` netlist translated into plain English:

- **Line 1 (`Measure ECC83 coupling-capacitor blocking bias shift...`):** The **title line** describing our test (not a component).
- **Line 2 (`.INCLUDE "standard-analog.lib"`):** Imports SpiceSharpParser's built-in `ECC83` tube model — including its real physical positive-grid diode current `IG1`!
- **Line 3 (`.OPTIONS METHOD=FIXEDTRAP`):** Uses our crisp 2nd-order fixed-step trapezoidal audio solver from [Lab 12](tube-realtime-tran-junior-guide.md).
- **Line 4 (`VB b 0 250`):** Steady **`250 V` DC `B+` supply** between node `b` and ground (`0`).
- **Line 6 (`VDRIVE s1 0 SIN(160 6.0 250)`):** Simulates **Stage 1's plate** driving a hard guitar strum! It sits at **`+160 V` DC** (normal resting plate voltage) and swings **`±6.0 V` up and down** (`154 V` to `166 V`) at **`250 Hz`** (`1` cycle every `4 ms`).
- **Line 7 (`RSTOP1 s1 cc_in 47k`):** Models **Stage 1's output impedance (`47 kΩ`)** sitting between `s1` and the left side of `CC` (`cc_in`).
- **Line 8 (`CC cc_in g2_pre 22n`):** The **`22 nF` coupling capacitor** — our "rainwater bucket"! Blocks `+160 V` DC from reaching Stage 2 while storing the negative blocking charge during hard pick hits!
- **Line 9 (`RG g2_pre 0 470k`):** The **`470 kΩ` grid-leak resistor** — our "drinking straw" draining trapped blocking bias back to `0 V` over `τ = 470 kΩ × 22 nF = 10.3 ms`!
- **Line 10 (`RSTOP2 g2_pre g2 68k`):** The **`68 kΩ` grid-stopper resistor** between `g2_pre` and Stage 2's actual grid pin (`g2`), cushioning positive grid-diode surges (`max_grid_clamp ≈ +2.0 V`).
- **Line 11–13 (`RP2 b p2 100k`, `RK2 k2 0 1.5k`, `CK2 k2 0 22u`):** Stage 2's classic self-biased `ECC83` support parts (`100 kΩ` plate load, `1.5 kΩ` cathode resistor setting `V(k2) ≈ +1.32 V`, and `22 µF` cathode bypass capacitor).
- **Line 14 (`X2 p2 g2 k2 ECC83`):** Stage 2 **`ECC83` triode** (`Plate = p2`, `Grid = g2`, `Cathode = k2`).
- **Line 15 (`.TRAN 25u 25m`):** Run a **`25 millisecond` time-movie** (`~6` full cycles of our `250 Hz` guitar note!) at `25 µs` (`40 kHz`) fixed steps so we watch `CC` charge up on cycles 1–2 and settle into its shifted negative blocking bias!
- **Line 16 (`.MEAS TRAN max_grid_clamp MAX V(g2) FROM=4m TO=25m`):** Measures the highest positive tip `V(g2)` reaches after cycle 1 (`~+2.0 V` instead of `+6.0 V`, proving the grid diode clamped it!).
- **Line 17 (`.MEAS TRAN min_grid_swing MIN V(g2) FROM=4m TO=25m`):** Measures the lowest negative valley `V(g2)` plunges to (below **`−6.5 V`** instead of `−6.0 V`, proving `CC` picked up self-rectified negative blocking bias!).
- **Line 18 (`.END`):** Finishes the netlist.

Notice what `.MEAS` reveals on a symmetrical `±6 V` input drive:
- **`max_grid_clamp` clamps near `+2.0 V`** (stopped by `IG1` grid diode conduction + `RSTOP2`),
- while **`min_grid_swing` plunges below `−6.5 V`** because `CC` picked up over
  `−2 V` of self-rectified negative blocking bias!

</details>

---

## 5. Beginner FAQ

- **When should I use `Fast Koren + FIR` vs. `Live Full SPICE .TRAN`?**
  - **`Fast Koren + FIR`** renders a **5-minute stereo song in ~2.2 seconds**
    (`~140×` real-time) and uses `< 2%` CPU — unbeatable for clean/mild-warmth
    HiFi (`300B`, `RIAA Phono`, `ECC82 Console`) or instant full-album previews!
  - **`Live Full SPICE .TRAN`** captures every dynamic capacitor charge shift
    (`CC` blocking bloom, `CK` cathode shift, power-rail sag, Miller slew) for
    100% authentic touch-sensitive guitar and push-pull power-amp feel!

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — why does a POSITIVE surge on the grid charge `CC` to make the grid go MORE NEGATIVE afterward? That sounds backward!"**
   Great question — let's check the direction of charge with plain subtraction! At idle, `CC` has `+160.0 V` on its left (`cc_in`) and `0.0 V` on its right (`g2_pre`), so the gap across `CC` is **`160.0 V`**. During the `+6 V` positive peak, the left rises to `+166.0 V`, while the grid diode holds the right stuck near `+3.5 V` (`g2_pre`) — stretching the gap across `CC` from `160.0 V` UP to **`162.5 V`**! Once the peak ends and the left drops back to `160.0 V`, the right side is forced to **`160.0 V − 162.5 V = −2.5 V`**! Storing a *bigger* voltage across `CC` pushes the right side **NEGATIVE**!
2. **"Does the cathode bypass capacitor `CK2 (22 µF)` ALSO shift dynamically during overdrive, just like `CC`?"**
   **YES!** During loud asymmetric overdrive, average plate current changes, which shifts the DC voltage on `CK2` (`+1.32 V` nudges up or down over `τ = RK2 × CK2 = 1.5 kΩ × 22 µF = 33 ms`) — adding a second layer of organic compression! Full `.TRAN` captures BOTH `CC` and `CK2` automatically!
3. **"Wait — is blocking distortion GOOD or BAD for electric guitar?"**
   A **little bit (`10 ms`, `22 nF + 470 kΩ`)** is pure musical gold — that's the legendary chewy "bloom" and touch-sensitivity of classic Plexi, Tweed, and Vox amps! **Too much (`68 ms`, `100 nF + 680 kΩ`)** makes bass chords splutter, fart out, and drop silent for a heartbeat — which most rock/metal players hate!
4. **"Why did our `.MEAS` commands start measuring at `FROM=4m` instead of `FROM=0`?"**
   Because the very first cycle (`0 ms → 4 ms`) is when `CC` is still ramping up from its calm `0 V` idle charge to its shifted negative blocking charge! Starting `.MEAS` at `4 ms` measures the steady shifted overdrive state cleanly!
5. **"If `Full .TRAN` is so authentic, why does Tube Audio Studio even include `Fast Koren LUT + FIR`?"**
   Speed and convenience! For a clean HiFi `300B` amp, a vinyl `RIAA` phono stage (Lab 11), or gently warmed studio tracks where grids never hit `+1.32 V`, **`Fast Koren LUT + FIR` sounds 99.9% identical to Full `.TRAN` while using `< 2%` CPU** and rendering a full 5-minute stereo song in **2 seconds**! Then whenever you crank up guitar overdrive or push-pull power-amp sag, one click switches live to **`DK-MNA` / Full `.TRAN`**!
6. **"Why does `RSTOP2 (68 kΩ)` make `max_grid_clamp` sit around `+2.0 V` instead of `+1.32 V`?"**
   Because the vacuum-tube grid diode isn't an instant zero-ohm brick wall — it has a smooth few-kilohm forward resistance (just like a gentle valve!), so as `~100–300 µA` flows into the grid, `V(g2)` rises smoothly about `0.5–0.8 V` above `V(k2) (+1.32 V)`, landing cleanly near **`+2.0 V`**!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Guess each answer before reading the solution!

1. **Puzzle 1:** You pick your electric guitar super softly (`0.5 Vpk` entering Stage 2, whose cathode sits at `+1.32 V`). How much blocking bias shift happens on `CC`, and will `Static LUT` and `Full .TRAN` sound different?
   - *Answer:* **`0.00 V` blocking shift!** Because `+0.5 V` never crosses `+1.32 V`, grid current is `0 µA`, so `Static LUT` and `Full .TRAN` sound virtually identical!
2. **Puzzle 2:** Calculate the recovery time constant `τ = RG × CC` for a modern tight rock amp using **`CC = 10 nF`** and **`RG = 220 kΩ`**. Will it feel razor-tight or slow and spongy?
   - *Answer:* `220,000 Ω × 10×10⁻⁹ F = 0.0022 s =` **`2.2 ms`** — **razor-tight!** Ready for lightning-fast palm-muted rock riffs!
3. **Puzzle 3:** In our Lab 14 netlist (`±6.0 V` symmetrical input), `max_grid_clamp` stops near **`+2.0 V`** while `min_grid_swing` plunges below **`−6.5 V`**. Why did the negative swing go *deeper* than `−6.0 V`?
   - *Answer:* Because during the positive peak, grid diode current charged `CC` up by an extra **`~2+ V`**, shifting the entire waveform's DC center **downward** by `−2 V` on the negative half-wave!
4. **Puzzle 4:** Your vintage `1950s` Tweed amp splutters and briefly cuts out ("farts") whenever you hit a hard low-E chord. What **1 component change** cures heavy blocking distortion without losing classic tone?
   - *Answer:* Reduce coupling capacitor **`CC`** (e.g., from `100 nF` down to **`22 nF`**) and/or add a **`47–68 kΩ` grid-stopper (`R_stop`)** right at the grid pin to tame grid current and shorten recovery time `τ = RG × CC`!
