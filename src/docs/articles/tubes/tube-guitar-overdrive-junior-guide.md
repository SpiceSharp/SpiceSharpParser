# Lab 4 Guide: How Guitar Tube Overdrive & Passive Tone Stacks Work

[Open Interactive Lab 4](../../interactive/tube-guitar-overdrive-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 3 Guide](tube-transformer-junior-guide.md) · [Lab 5 Guide: Coupling & Bandwidth →](tube-coupling-bandwidth-junior-guide.md)

**Why do electric guitarists still love 70-year-old `ECC83` (`12AX7`) preamp
tubes — and why does twisting the Bass, Mid, and Treble knobs on a tube amp
feel so different from a digital EQ?**

This guide breaks down the **two distinct ways a tube clips a wave** (warm
cutoff rounding vs. crunchy positive-grid clamping) and explains the classic
**passive FMV (Fender/Marshall/Vox) tone stack** in plain English.

> **Play while you read!** Open the offline
> [Lab 4 Interactive Amp Panel](../../interactive/tube-guitar-overdrive-lab.html)
> to crank Gain from Clean → Blues Crunch → High-Gain Lead and watch the real
> 6-node passive tone stack scoop out `500 Hz` live!

---

## If You're Still Confused, Start With These Six Sentences

1. **A guitar pickup makes a tiny signal (`~50 mV`), and a tube preamp makes it
   large enough to distort the next stage.** Gain stages are cascaded so each
   one adds voltage and changes the waveform.
2. **"Overdrive" simply means pushing a stage beyond its linear region.** The
   tube's curved transfer characteristic rounds the peaks softly instead of
   clipping them flat.
3. **Different tube stages create different distortion recipes.** A hot,
   bypassed gain stage compresses smoothly and adds warmth; a cold/unbypassed
   stage (`39 kΩ`) biases the tube near cutoff so only one side conducts,
   producing asymmetric crunch; a positive-grid diode clips harder.
4. **The passive FMV tone stack (`Bass / Mid / Treble`) is frequency-dependent
   and interactive.** Its resistors, capacitors, and pot positions form a
   voltage divider that can scoop around `500 Hz`; turning one knob changes
   the load seen by the other knobs.
5. **Where the tone stack sits matters.** Pre-EQ before clipping decides which
   frequencies get distorted; post-EQ after clipping shapes the already-
   distorted spectrum and cannot undo intermodulation already created.
6. **A guitar amp is a system, not one magic tube.** Pickup impedance, gain
   staging, cathode bypass, grid stoppers, tone stack, cabinet/cabinet filter,
   and speaker all shape what you hear.

### What This Lab Is NOT

- **Not "a distortion pedal inside the amp."** The overdrive comes from the
  actual tube curves and stage biasing; a pedal only imitates or precedes it.
- **Not "more gain always sounds better."** Too much gain compresses the
  signal, raises noise, and makes the tone stack behave differently.
- **Not "all tube stages clip the same."** Bypassed hot stages, unbypassed cold
  stages, and grid-conduction stages have distinctly different waveforms and
  harmonic spectra.
- **Not "the tone stack is a neutral EQ."** A passive FMV stack is interactive,
  lossy, and has a built-in mid scoop; its input impedance also loads the stage
  before it.
- **Not "if it measures clean, it sounds the same."** Guitar speakers and
  cabinets roll off highs and color the midrange; the same amp into a full-range
  monitor sounds different.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Ask any electric guitarist why they carry a heavy 50-pound vacuum-tube amp up a flight of stairs when a feather-light tiny digital pedal fits in a backpack, and they will give you two words: **"feel" and "overdrive."**

Picture pushing a child on a playground swing inside a room with **two totally different walls**:
* On the **left side** (the quiet/negative half of your guitar note), there is a **giant, fluffy beanbag chair**. When you play softly, you never touch it (`Sparkling Clean!`). When you dig into the strings a little harder, the swing brushes gently into the soft beanbag and rounds off smoothly instead of slamming (`Warm Blues Crunch!` — rich in smooth, musical 2nd-harmonic **`H2`**!).
* On the **right side** (the loud/positive half of your guitar note), there is a **rubber bumper pad guarded by a clever spring (`R_grid = 220 kΩ`)**. If you play at clean or blues volume, you never reach it. When you crank the Gain knob to 10 and slam a power chord, the wave hits `0 V`, the tube's internal one-way check valve (**grid diode**) pops open, and the `220 kΩ` resistor absorbs almost ALL the excess push — gently clamping the wave flat right near `0 V` (`Singing High-Gain Lead!` — packed with thick, sustaining odd harmonics **`H3` & `H5`**!).

Compare that to a cheap solid-state distortion pedal: a plain transistor slams both sides straight into razor-sharp concrete walls at the exact same instant — sounding fizzy, harsh, and flat. A vacuum tube gives you **two DIFFERENT cushions at two DIFFERENT volumes**:
* **Pick softly** → crystal clean!
* **Dig in slightly** → warm, round blues crunch (beanbag side first!).
* **Crank it full blast** → thick, singing violin-like sustain (both sides working together!).

Now, what about those three famous knobs right next to Gain — **Bass, Mid, and Treble**?

Imagine three water drains wired together in the **same kitchen sink**:
* None of those three passive knobs has a water pump inside — they can ONLY **drain water OUT** (which is why a classic passive guitar tone stack loses about `10 dB` of loudness and needs another `ECC83` tube to boost volume back up!).
* Because all three knobs share pipes inside the same passive network, turning the **Mid** knob down doesn't just scoop out `500 Hz` — it also affects how Bass and Treble behave!
* And why does every classic Fender and Marshall amp scoop out a valley around **`500 Hz`** even with all knobs at `5`? Because raw electric guitar speakers sound boxy and "honky" right around `500 Hz` — carving that little valley out automatically leaves room for the singer's voice and makes your guitar sound wide, sparkling, and album-ready!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every guitar-amp term and symbol in Lab 4 explained with zero jargon assumed:

| Symbol or Term | Plain-English Translation | Everyday Analogy |
| --- | --- | --- |
| **`ECC83` / `12AX7`** | The #1 dual-triode preamp tube inside almost every Fender, Marshall, Mesa, and Vox guitar amp ever built! | The legendary paint-brush of rock & blues guitar tone. |
| **Overdrive / Clipping** | Driving a tube harder than its clean room allows, intentionally squashing the wave's tops and bottoms to add rich harmonics. | Pushing a paint roller hard enough to leave bold, textured brush strokes. |
| **Cutoff Rounding** | When the grid goes deeply negative (`< −2.5 V`), tube current tapers softly to zero instead of hitting a sharp cliff. | Gently rolling up a curved skateboard ramp instead of hitting a curb. |
| **`BGRID` (Grid Diode)** | When the grid tries to go *above* `0 V`, electrons suddenly flow from Cathode to Grid just like a one-way diode! | A pressure-relief valve that pops open whenever pressure exceeds `0 V`. |
| **`R_grid` (Grid Stopper)** | A resistor (`100 kΩ – 220 kΩ`) placed right in front of Grid `G`. Invisible below `0 V`, but acts like a huge cushion above `0 V`! | A shock-absorber spring that only engages when you hit the bumper. |
| **Clamping** | Holding a voltage flat at a ceiling (here, `+3.0 V` pushed in gets clamped to `+0.089 V` right at the grid pin!). | A doorway frame stopping a tall wave right at ceiling height. |
| **`H2` (Even Harmonic)** | Extra tone at `2×` the note's pitch (one octave higher) created when ONE half of a wave rounds more than the other. | Warm, sweet blues shimmer that thickens single notes. |
| **`H3`, `H5` (Odd Harmonics)** | Extra tones at `3×` and `5×` pitch created when a wave flattens symmetrically into a square-ish shape. | Singing, gritty rock & metal sustain that cuts through drums. |
| **`THD` (%)** | Total Harmonic Distortion — how much of the output wave consists of newly added harmonics (`< 2%` = clean; `> 15%` = crunchy!). | A "grit meter" from sparkling glass (`1%`) to roaring fuzz (`35%`). |
| **FMV Tone Stack** | The iconic 3-knob passive **Fender / Marshall / Vox** Bass-Mid-Treble EQ circuit using just 3 capacitors, 1 slope resistor, and 3 knobs. | The classic car radio EQ built entirely from passive parts (no chips!). |
| **Passive vs. Active** | **Passive** parts (resistors/capacitors) only subtract energy; **Active** parts (tubes/op-amps) add gain using power! | Sunglasses (passive: only dim light) vs. a flashlight (active: adds brightness). |
| **Slope Resistor** | The key resistor (`33 kΩ` Marshall, `100 kΩ` Fender) at the front of the tone stack that slides the mid-scoop frequency left or right! | Sliding the valley left (`400 Hz` shimmer) or right (`600 Hz` rock bark). |
| **Mid-Scoop (`~500 Hz`)** | A deep dip in the midrange frequencies (`−8 dB` to `−19 dB`) that removes nasal "cardboard box" honk. | Clearing space in the middle of the room so vocals and snare pop out. |
| **`µA` (microamp)** | One millionth of an amp (`0.000001 A`). Tiny current — yet across `220 kΩ`, just `13.2 µA` drops nearly `3 V`! | A tiny trickle through a super-narrow straw creating big back-pressure. |
| **`nF` / `pF`** | Nanofarad (`10⁻⁹ F`) and picofarad (`10⁻¹² F`) — tiny capacitors sized to steer guitar mids (`22 nF`) and treble (`470 pF`). | Mini water filters sorting high-pitched sparkles from deep bass thumps. |

</details>

---

## Visual Summary: How to Read the Guitar Overdrive Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Signal flow diagram](../../figures/tube-lab-guitar-rig-signal-flow-diagram.svg) | Voltage buildup from `50 mV` pickup through `V1A`, Volume/Bright, `V1B` crunch, `V2A` cold clipper, `V2B` cathode follower, and FMV tone stack | Follow the voltage labels: each stage increases signal level; the tone stack then removes some bands and loads the preceding stage. Notice where each stage adds distortion. |
| [Overdrive schematic](../../figures/tube-lab-overdrive-tone-diagram.svg) | `ECC83` grid-stopper overdrive stage feeding a three-knob passive FMV tone stack | Trace the signal path through the coupling cap, grid stopper, plate load, and then the tone stack's capacitor/resistor branches. |
| [Waveform and tone plot](../../figures/tube-lab-overdrive-tone-plot.svg) | Left: clean, blues crunch, and flat grid-diode lead waveforms. Right: Marshall/Fender FMV curves with the `500 Hz` mid-scoop | Left: read time horizontally and voltage vertically — clean is a sine, blues crunch is rounded/asymmetric, lead is flatter. Right: read frequency horizontally and dB vertically; the dip near `500 Hz` is the mid scoop, and the curves shift as knobs turn. |

**How to connect the two panels:** clipping in the time domain *creates* the
harmonic content you see as tone; the tone stack then filters those harmonics.
A waveform that clips symmetrically looks "fizzy" because it creates odd
harmonics; an asymmetric clip looks "warm" because it creates even harmonics.
The passive tone stack cannot add missing harmonics back — it can only shape
what the stages already produced.

---

## 1. Two Different Cushions: Warm Crunch vs. High-Gain Grit

When you drive an `ECC83` softly (`±0.2 V`), it stays right in the linear
middle of Class A and outputs a sparkling clean sine wave. As you turn the
**Gain** knob up, the wave runs into **two very different walls** on its two
halves:

1. **Bottom half — Soft Cutoff Rounding (`Vg < −2.5 V`):**
   Remember Koren's Softplus curve! As the grid swings negative toward cutoff,
   plate current tapers gently into a smooth curve instead of slamming into a
   hard corner. Because only one side rounds off gently, you get lots of
   **even 2nd-harmonic (`H2`, one octave up)** → **warm blues crunch**!
2. **Top half — Positive-Grid Diode Clamping (`Vg > 0 V`):**
   When the input wave swings above `0 V`, `ECC83`'s `BGRID` diode
   (`IG1 * Vgk^1.5`) wakes up and starts pulling current through the **grid
   stopper resistor (`R_grid`, typically `100–220 kΩ`)**!
   - Even if the previous stage pushes **`+3.0 V`**, the `220 kΩ` grid stopper
     drops **`2.91 V`** of it, clamping the actual grid pin right near
     **`+0.089 V`**!
   - That flat ceiling squares off the top half of the wave and unleashes
     strong **odd harmonics (`H3`, `H5`)** → thick, singing **high-gain lead**
     sustain!

![Lab 4 guitar lab plot showing ECC83 clean, blues crunch, and flat grid-diode lead clipping waveforms on the left, and exact Marshall/Fender passive FMV tone-stack curves with the 500 Hz mid-scoop on the right.](../../figures/tube-lab-overdrive-tone-plot.svg)

![Lab 4 schematic showing an ECC83 grid-stopper overdrive stage feeding a 3-knob passive FMV guitar tone stack.](../../figures/tube-lab-overdrive-tone-diagram.svg)

---

## 2. Why Do Guitar Tone Knobs Interact (and Scoop Out `500 Hz`)?

Look at the right panel above — that curve comes straight from solving the real
6-node Marshall/Fender passive RC tone stack (`33 kΩ` slope resistor, `470 pF`
treble cap, two `22 nF` bass/mid caps, and three passive potentiometers).

Three beginner surprises about passive tone stacks:
1. **They ALWAYS lose volume (~`−10 dB`):** Because there are no active chips
   inside, passive resistors and capacitors can only *subtract* frequencies —
   which is why guitar amps put an extra `ECC83` stage right before or after
   the tone stack to make up the loss!
2. **All three knobs affect each other:** Because Bass, Mid, and Treble share
   wires, turning **Mid** down also lowers the overall curve, and setting
   **Bass = 0, Mid = 0, Treble = 0** cuts almost all signal to silence!
3. **The iconic `~500 Hz` Mid-Scoop:** Setting `Bass = 8, Mid = 1, Treble = 8`
   carves a deep **`−19 dB` valley right around `500 Hz`** while keeping deep
   bass and crisp sparkle high — clearing sonic space for vocals and snare
   drums in a band mix!

> **Worked Real-World Example — Why "All Knobs at 5" Is NEVER Flat on a Fender/Marshall Amp!**
> On a studio HiFi EQ ([Op-Amp Baxandall Guide](../audio/opamp-audio-junior-guide.md)), putting Bass = 5, Mid = 5, Treble = 5 draws a ruler-flat line. On a classic guitar FMV tone stack, **`5 / 5 / 5` STILL has an `~8 dB` scoop around `500 Hz`!** Want the *closest* thing to flat on a Fender Blackface? Turn **Bass = 0, Mid = 10, Treble = 0**! And notice how swapping just one resistor (`33 kΩ` Marshall slope vs. `100 kΩ` Fender slope) shifts the scoop frequency from `~600 Hz` (British rock bark!) down to `~400 Hz` (American shimmering scoop!).

---

## Slow-Motion Freeze-Frame: Follow ONE Cranking Guitar Chord Pin-by-Pin!

Let's freeze time inside our exact `ECC83` overdrive stage (`VB = 250 V`, `RP = 100 kΩ`, grid stopper **`RG = 220 kΩ`**, cathode at `0 V`, resting DC bias **`−1.50 V`**) as a hot overdrive signal swings **`Vsrc`** from **`−1.50 V`** idle way up to **`+3.00 V`** (positive peak) and way down to **`−4.50 V`** (negative valley)!

### Frame 1: Total Silence (Idle / Resting DC State at `Vsrc = −1.50 V`)
Before your pick hits the strings, `Vsrc` rests steadily at `−1.50 V`:

```text
  Source Vsrc:    Sitting quietly at bias                -->  Vsrc = −1.500 V
  Grid Diode:     Negative voltage = diode 100% OFF!     -->  Ig   =   0.0 µA
  Drop on 220k:   0.0 µA × 220,000 Ω = 0.000 V lost!
  Actual Grid g:  −1.500 V − 0.000 V                     -->  Vg   = −1.500 V  (zero loss!)
  Plate Current:  ECC83 rests calmly at                  -->  Ip   =  0.78 mA  (0.000777 A)
  RP Drop:        0.000777 A × 100,000 Ω = 77.7 V dropped!
  Plate Output:   250.0 V − 77.7 V                       -->  Vp   = +172.3 V  (clean resting point!)
```

Notice something super cool: **as long as the grid stays negative, the `220 kΩ` grid stopper is 100% INVISIBLE (`0.0 µA × 220 kΩ = 0.000 V`)!** Clean quiet notes pass right through untouched!

### Frame 2: Screaming Positive Peak (`Vsrc` slams UP to `+3.000 V`!)
Now you crank Gain to 10 and smash a loud power chord! The previous stage fires **`+3.000 V`** into the left side of `RG = 220 kΩ`:

```text
  Source Vsrc:    Blasts WAY above 0 V!                  -->  Vsrc = +3.000 V
  Grid Diode:     Grid tries to go positive -> BGRID diode wakes up instantly!
                  Diode pulls tiny current into Grid:    -->  Ig   =  13.2 µA  (0.00001323 A)
  Drop on 220k:   Wait — watch Ohm's Law work its magic across 220,000 Ω!
                  0.00001323 A × 220,000 Ω  =  2.911 V SWALLOWED BY RG!
  Actual Grid g:  3.000 V − 2.911 V  =  +0.089 V!        -->  Vg   = +0.089 V  (CLAMPED FLAT!)
  Plate Output:   Because Grid pin stops dead at +0.089 V, tube opens fully to ~1.8 mA:
                  RP drop ≈ 0.0018 A × 100,000 Ω ≈ 180 V
                  250.0 V − 180 V ≈ +70 V                -->  Vp   ≈  +70 V   (FLAT CLIPPED FLOOR!)
```

**LOOK AT THAT BABY-STEP MIRACLE:** Only `13.2` *millionths* of an amp flowing through `220 kΩ` swallowed **`2.911 V` out of `+3.000 V`**, pinning the Grid cleanly at **`+0.089 V`**! That is why swapping `R_grid` changes how hard and crunchy your high-gain lead tone clips!

### Frame 3: Deep Negative Valley (`Vsrc` swings DOWN to `−4.500 V`)
Half a cycle later, the guitar wave swings deeply negative:

```text
  Source Vsrc:    Swings deeply negative                 -->  Vsrc = −4.500 V
  Grid Diode:     Negative voltage = diode OFF again!    -->  Ig   =   0.0 µA
  Drop on 220k:   0.0 µA × 220,000 Ω = 0.000 V lost!
  Actual Grid g:  FULL −4.500 V hits the Grid pin!       -->  Vg   = −4.500 V
  Plate Current:  Past −2.5 V, Koren's Softplus curve gently tapers Ip smoothly down:
                  0.78 mA -> 0.15 mA -> 0.02 mA (NO harsh wall!)
  RP Drop:        0.00002 A × 100,000 Ω = 2.0 V dropped!
  Plate Output:   250.0 V − 2.0 V = +248.0 V             -->  Vp   ≈ +248 V   (SOFT ROUNDED CREST!)
```

Look at the two halves of the plate wave side-by-side:
* **Top of plate wave (negative grid valley):** Silky, gradual, beanbag rounding up near `+248 V` → **warm `H2` blues creaminess!**
* **Bottom of plate wave (positive grid peak):** Flat, squashed grid-diode clamping near `+70 V` → **thick, sustaining `H3` & `H5` lead roar!**

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

1. **Scenario 1 — The Classic Rock Sweet Spot (`RG = 220 kΩ`, Marshall `33 kΩ` slope, Tone knobs `6 / 5 / 6`):**
   * **What happens:** Clean picking stays below `0 V` (sparkling chime!); medium strumming rounds the cutoff side (warm blues!); cranked solos trigger smooth grid-diode clamping across `220 kΩ` (fat singing sustain!).
   * **What you actually hear:** Touch-sensitive classic rock tone that cleans up just by rolling your guitar's volume knob back from `10` to `7`!
2. **Scenario 2 — Beginner Mod: Shrinking `R_grid` from `220 kΩ` Down to `1 kΩ` (Almost Zero Grid Stopper):**
   * **What goes wrong:** Now `13.2 µA × 1,000 Ω = 0.013 V` — almost ZERO clamping cushion! Worse, the previous tube stage gets slammed directly into the conducting grid diode, AND stray radio interference (AM stations!) can sneak right into your high-gain preamp!
   * **What you actually hear:** Harsher, more brittle distortion, less smooth sustain compression, and annoying radio hiss/buzz on high gain!
   * **1-Step Fix:** Keep a healthy `68 kΩ – 220 kΩ` grid stopper right next to the tube socket pin (classic Fender inputs use `68 kΩ`, Marshall high-gain stages use `220 kΩ – 470 kΩ`!).
3. **Scenario 3 — Classic Beginner Surprise: Setting Guitar Tone Knobs to `Bass = 0, Mid = 0, Treble = 0`:**
   * **What goes wrong:** Unlike a home stereo where `0` means "neutral," in a passive Fender/Marshall tone stack turning ALL THREE knobs to `0` shorts every audio path straight to ground!
   * **What you actually hear:** **Total dead silence!** Beginners often panic thinking they broke their new tube amp when all three EQ knobs were simply rolled down to zero!
   * **1-Step Fix:** Start with **Bass = 5, Mid = 5, Treble = 5** (or `Bass = 4, Mid = 7, Treble = 6` to cut clearly through a loud drummer!).
4. **Scenario 4 — Tone-Stack Surgery: Swapping the `33 kΩ` Marshall Slope Resistor to `100 kΩ` (Fender Value):**
   * **What goes wrong (or right!):** Raising the slope resistor shifts the `~500 Hz` scoop downward from `~600 Hz` to `~400 Hz` and deepens the valley slightly.
   * **What you actually hear:** Instantly transforms your amp's personality from **punchy, woody British Marshall midrange bark** into **shimmering, glassy, scooped American Fender Twin clean sparkle** — by swapping ONE ten-cent resistor!

---

![Voltage buildup diagram tracing a 50 mV guitar pickup through V1A clean boost, Volume/Bright, V1B crunch, V2A cold-clipper, V2B cathode follower, and the passive FMV tone stack.](../../figures/tube-lab-guitar-rig-signal-flow-diagram.svg)

## 3. Guided Exercises in Interactive Lab 4

Open [tube-guitar-overdrive-lab.html](../../interactive/tube-guitar-overdrive-lab.html)
and try:

1. **Sparkling Clean:** Click **Preset 1**. Watch the orange output wave trace
   almost directly over the dashed pure sine (`THD < 2%`).
2. **Warm Blues Crunch:** Click **Preset 2**. Look at the harmonic bars at the
   bottom right: **teal `H2`** rises tall while **orange `H3`** stays polite!
3. **High-Gain Lead:** Click **Preset 3**. Watch the flat top shelf form from
   positive-grid clamping across `R_grid = 220 kΩ` while orange **`H3` & `H5`**
   shoot upward! Try dragging `R_grid` down to `10 kΩ` and watch the diode
   clamping soften!
4. **Sculpt the Tone Stack:** Click **Preset 4 (`Scoop 8/1/8`)** to see the
   deep `500 Hz` valley, then push **Mid** up to `10` to watch the valley fill
   back in!

---

## 4. Run It Yourself in C# or SPICE

### C# Quickstart (`Program.cs`): Measure Grid-Diode Clamping Across `220 kΩ`!

See how `BGRID` inside `ECC83` clamps a `+3.0 V` overdrive pulse down to just
`+0.089 V` right at the grid pin:

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

foreach (double vSrc in new[] { -1.5, 0.0, 3.0 })
{
    var c = new Circuit(
        new VoltageSource("VP", "p", "0", 250.0),
        new VoltageSource("VSRC", "src", "0", vSrc),
        new Resistor("RG", "src", "g", 220_000.0)); // 220 kΩ grid stopper!
    analog.AddEcc83(c, "X1", "p", "g", "0");

    var op = new OP("op");
    var vg = new RealVoltageExport(op, "g");
    var ig = new RealPropertyExport(op, "VSRC", "i");
    foreach (int _ in op.Run(c))
        Console.WriteLine($"Vsrc = {vSrc,5:+0.0;-0.0} V  ->  Actual Grid Vg = {vg.Value,6:+0.000;-0.000} V  (Ig = {-ig.Value * 1e6,5:F1} µA)");
}
```

**Expected output:**
```text
Vsrc =  -1.5 V  ->  Actual Grid Vg = -1.500 V  (Ig =   0.0 µA)
Vsrc =  +0.0 V  ->  Actual Grid Vg = +0.000 V  (Ig =   0.0 µA)
Vsrc =  +3.0 V  ->  Actual Grid Vg = +0.089 V  (Ig =  13.2 µA)
```

#### Quick Plain-English C# Decoder
* `foreach (double vSrc in new[] { -1.5, 0.0, 3.0 })` — Tests three freeze-frames in one second: normal resting bias (`−1.5 V`), right at the cliff (`0.0 V`), and heavy overdrive (`+3.0 V`).
* `new Resistor("RG", "src", "g", 220_000.0)` — Inserts our `220 kΩ` grid stopper between source wire `"src"` and actual tube Grid pin `"g"`.
* `analog.AddEcc83(c, "X1", "p", "g", "0");` — Plugs in `ECC83` with its built-in `BGRID` positive-grid diode model!
* `var vg = new RealVoltageExport(op, "g");` — Measures the *real* voltage surviving on Grid pin `"g"` AFTER `RG` takes its cut!
* `Ig = {-ig.Value * 1e6}` — Converts current in Amps into microamps (`µA`, multiply by `1,000,000`!). Notice `0.0 µA` at `−1.5 V` and `0.0 V`, then suddenly `13.2 µA` waking up at `+3.0 V`!

### Quick SPICE `.FOUR` Overdrive Netlist

```spice
ECC83 grid-diode overdrive check
.INCLUDE "standard-analog.lib"
VB b 0 250
RP b p 100k
RG src g 220k
VIN src 0 DC -1.5 SIN(-1.5 2.2 1k)
X1 p g 0 ECC83
.TRAN 5u 4m 2m 5u
.FOUR 1k V(p)
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

Here is every single line of the overdrive netlist above translated into friendly kitchen-table English:

```text
Line 1:  ECC83 grid-diode overdrive check
         -> Title line at the top of the netlist.

Line 2:  .INCLUDE "standard-analog.lib"
         -> Loads our vacuum tube library so SPICE has the exact ECC83 + BGRID diode equations.

Line 3:  VB b 0 250
         -> Main +250 V B+ power supply from wire "b" down to Ground "0".

Line 4:  RP b p 100k
         -> 100 kΩ plate load resistor sitting between +250 V ("b") and Plate ("p").

Line 5:  RG src g 220k
         -> Our 220 kΩ grid stopper resistor standing between input wire "src" and Grid pin "g"!
            Invisible when Vg < 0 V; acts like a diode-clamping cushion the instant Vg > 0 V!

Line 6:  VIN src 0 DC -1.5 SIN(-1.5 2.2 1k)
         -> Our test overdrive signal on wire "src":
            Rests at −1.5 V DC bias, and swings ±2.2 V at 1,000 Hz (1 kHz) —
            so it blasts UP to +0.7 V (triggering positive-grid clamping!)
            and swings DOWN to −3.7 V (triggering soft cutoff rounding!).

Line 7:  X1 p g 0 ECC83
         -> Plugs in tube X1 (ECC83): Plate="p", Grid="g", Cathode="0" (Ground).

Line 8:  .TRAN 5u 4m 2m 5u
         -> Simulates 4 milliseconds of real-time audio waves every 5 microseconds,
            saving the clean steady waves from 2 ms to 4 ms (2 full cycles of 1 kHz!).

Line 9:  .FOUR 1k V(p)
         -> Breaks the plate wave V(p) into musical harmonics (1 kHz fundamental, 2 kHz H2,
            3 kHz H3, 4 kHz H4, 5 kHz H5...) and prints total distortion THD %!

Line 10: .END
         -> Tells SPICE we're done describing the amp — hit PLAY!
```

</details>

---

## 5. Quick Junior FAQ

- **Why do guitar preamps cascade 2, 3, or 4 `ECC83` stages in a row?**
  One `ECC83` gives `~60×` boost — enough to turn a `100 mV` guitar pickup into
  `~6 V`, which just kisses blues crunch on Stage 2. Adding Stage 3 & Stage 4
  drives Stage 4 with `> 50 V` of signal for ultra-saturated metal distortion!
- **What is "blocking distortion"?**
  When a strong positive grid pulse charges the coupling capacitor *before*
  `R_grid` via grid-diode current, that extra negative charge briefly shifts
  the tube's bias deeper into cutoff for a few milliseconds after a loud chord!
- **Does `ECC83` in `SpiceSharpParser` handle big positive overdrive safely?**
  Yes! Our `min(30, V(X,K))` overflow-safe Softplus splice keeps `ECC83`
  smooth and convergence-safe even past `+100 V` on the grid!

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — why does `RG = 220 kΩ` NOT reduce my clean guitar volume at all if it's such a HUGE resistor?!"**
   Because when the grid is negative (`Vg < 0 V`), an `ECC83` grid draws **literally `0.000000 A` of current!** Multiply ANY resistor — even `220,000 Ω` — by zero current, and Ohm's law gives `0 × 220,000 = 0.000 V` lost! (Only very high treble frequencies see a tiny roll-off with Miller capacitance — which we master in Lab 5!)
2. **"Why do guitarists call `H2` 'warm' and `H3` 'gritty'?"**
   Listen on a piano! Play a middle **C** (`262 Hz`). Its **2nd harmonic (`H2`, `524 Hz`)** is the exact same note **C one octave higher** — totally consonant, sweet, and lush! Its **3rd harmonic (`H3`, `786 Hz`)** is a **G** (an octave + a fifth up) — powerful, punchy, and slightly edgier, especially when stacked on full chords!
3. **"Wait: if a passive FMV tone stack loses `10 dB` of volume (`~3×` smaller voltage!), why didn't Fender and Marshall use an active op-amp EQ instead?"**
   First, op-amps didn't exist in 1958! Second, an `ECC83` has TWO triodes inside one cheap glass bottle — so adding a spare "makeup gain" tube stage cost almost nothing! Third, guitarists fell completely in love with the unique organic scoop and interactive feel of those three passive knobs — so builders still use that exact 1958 circuit today!
4. **"Why is the Mid-Scoop (`~500 Hz`) SO important for electric guitar?"**
   A raw electric guitar pickup plus a `12-inch` paper speaker naturally piles up a ton of honky, nasal sound right around `400–600 Hz` — like singing through a cardboard paper-towel tube! The passive FMV tone stack's natural `~500 Hz` valley clears away that cardboard honk automatically!
5. **"What is a 'cold clipper' stage (`V2A`) shown in the guitar rig diagram above?"**
   In classic Marshall JCM800 and Soldano high-gain amps, one `ECC83` stage uses an extra-big cathode resistor (`10 kΩ` or `39 kΩ` instead of `1.5 kΩ`)! That biases the tube WAY down near cutoff (`~−2.8 V`), so it hits the **soft cutoff beanbag** immediately on one side while waiting longer for the grid diode — creating iconic super-asymmetric harmonic sizzle!
6. **"Why does rolling down my guitar's own Volume knob make a tube amp clean up magically?"**
   Because your guitar's Volume knob sits BEFORE the first `ECC83`! Rolling it down shrinks the `±3.0 V` wave back down inside the `±0.2 V` linear middle zone — stepping away from BOTH the grid-diode bumper AND the cutoff beanbag instantly, without touching a single amp switch!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Guess first before checking the answers!

1. **Puzzle 1:** You drive our `ECC83` (`RG = 220 kΩ`) with `Vsrc = −1.000 V`. What is the exact voltage on the actual Grid pin `g`, and how much current `Ig` flows through `RG`?
   * **Answer:** Because `−1.000 V` is **negative**, the grid diode is completely OFF (`Ig = 0.0 µA`), zero volts drop across `220 kΩ`, and the Grid pin sits at **`Vg = −1.000 V`**!
2. **Puzzle 2:** You are playing clean jazz on a Fender Blackface amp and want the **flattest possible frequency response** (removing the classic `500 Hz` mid-scoop as much as possible). Should you set Bass / Mid / Treble to `5 / 5 / 5` or `0 / 10 / 0`?
   * **Answer:** **`Bass = 0, Mid = 10, Treble = 0`**! At `5 / 5 / 5`, a passive Fender tone stack STILL scoops out `~8 dB` around `500 Hz`! Pushing Mid all the way up fills that valley back in flat!
3. **Puzzle 3:** On an oscilloscope, you see an `ECC83` plate wave whose **top** is softly rounded while its **bottom** is still pure clean sine. Did you just enter **Warm Blues Crunch** (mostly `H2`) or **Full High-Gain Grid-Diode Lead** (heavy `H3`/`H5`)?
   * **Answer:** **Warm Blues Crunch (mostly `H2`)!** Remember the plate flips the wave upside-down: the softly rounded TOP of the plate wave comes from the negative grid gently kissing cutoff (one-sided rounding = sweet, warm `H2`!). Once you crank Gain higher, the bottom of the plate wave flattens from positive-grid clamping and unleashes screaming `H3`/`H5`!
