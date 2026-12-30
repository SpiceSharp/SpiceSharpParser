# Lab 15 Guide: Oversampling (`1×` / `2×` / `4×`) & Aliasing — Why Tube Harmonics Fold Into "Digital Fizz"

[Open Interactive Lab 15](../../interactive/tube-aliasing-oversampling-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 14: Blocking Distortion](tube-blocking-distortion-junior-guide.md) · [Lab 16: Schur MNA Trick →](tube-schur-mna-junior-guide.md)

**Almost every beginner in digital audio asks this question at least once:**
*"Human ears can only hear up to `20 kHz`, and a `48 kHz` soundcard already
captures everything up to `24 kHz`. So why on earth would running SPICE `.TRAN`
at `96 kHz` (`2×`) or `192 kHz` (`4×`) make a `3.5 kHz` guitar note sound
cleaner?!"*

The answer is **nonlinear harmonic folding (aliasing)** — the #1 culprit behind
harsh, metallic "digital fizz" in naive amp simulators!

> **See & hear it live!** Open the offline
> [Lab 15 Interactive Playground](../../interactive/tube-aliasing-oversampling-lab.html),
> drag the pitch slider, and click **🔊 Hear High Bend Sweep** at `1×` vs. `4×`!

---

## If You're Still Confused, Start With These Six Sentences

1. **Digital sampling can represent frequencies only up to half the sample
   rate.** That limit is the Nyquist frequency: `24 kHz` for a `48 kHz` audio
   stream.
2. **Tube clipping creates harmonics above the original note.** A `3.5 kHz`
   note clipped hard produces `H2 = 7 kHz`, `H3 = 10.5 kHz`, `H7 = 24.5 kHz`,
   and beyond — some land above Nyquist.
3. **Frequencies above Nyquist fold back into the audible band as aliases.**
   An `8 kHz` component sampled at `48 kHz` is fine, but an `28 kHz` component
   folds to `48 − 28 = 20 kHz`; higher products create non-harmonic "digital
   fizz."
4. **Oversampling moves Nyquist higher during the nonlinear calculation.** At
   `2×` (`96 kHz`) Nyquist is `48 kHz`; at `4×` (`192 kHz`) it is `96 kHz`.
   The tube clipping is computed at the higher rate, then an anti-alias filter
   removes everything above the audio band before downsampling.
5. **More oversampling means fewer audible aliases but more CPU.** `4×`
   suppresses most folded fizz, `2×` is a good compromise, and both are much
   better than naive `1×` at `48 kHz` for high-gain tube models.
6. **Aliasing is a sampling artifact, not "tube sound."** A real analog tube
   produces harmonics continuously; a digital model at too low a rate can fold
   them back into frequencies the original circuit never made.

### What This Lab Is NOT

- **Not quantization noise.** Quantization is the low-level "stair-step"
  error from finite bit depth; aliasing is frequency folding from too-low
  sample rate around nonlinearities.
- **Not "digital audio is inherently harsh."** With proper oversampling and
  anti-alias filtering, the same digital model can match the analog harmonic
  structure closely.
- **Not "higher sample rate always fixes it by itself."** You must oversample
  *around the nonlinearity* and filter before downsampling; simply recording at
  a high rate without filtering still leaves high-frequency products.
- **Not free.** Oversampling multiplies solver work; the lab shows why `2×/4×`
  is a CPU-versus-fizz tradeoff.
- **Not a substitute for a good model.** Aliasing reduction cleans up sampling
  artifacts, but the underlying tube curve, bias, and speaker filter still
  determine the tone.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Pull up a chair and forget every intimidating word like "Nyquist," "aliasing,"
or "decimation" for two minutes. Let's talk about **flip-books and ceiling
fans**.

Imagine you are filming a fast-spinning ceiling fan with your phone camera.
Your phone does not record smooth, continuous time like your eyeballs do.
Instead, it takes **snapshots** — say, `48` photos every second.

- If the ceiling fan spins **slowly** (maybe `3` turns per second), your `48`
  photos per second catch every blade smoothly moving forward. No problem!
- Now imagine someone turns the fan up to **insane speed** (`32` turns per
  second — way faster than half your camera's photo rate!). Between Snapshot 1
  and Snapshot 2, a blade spins almost all the way around, landing *slightly
  behind* where it started. When you play the video back, your brain gets
  tricked into seeing the fan spinning **slowly backwards** at `16` turns per
  second!

**That fake backwards spin is literally what audio engineers call "aliasing."**

Now connect that to your electric guitar and a vacuum tube:
1. A clean high guitar bend plays at `3,500` wiggles per second (`3.5 kHz`).
   Your `48,000`-snapshots-per-second soundcard (`48 kHz`) can easily capture
   `3,500` wiggles per second.
2. **Here is the surprise twist:** the moment your guitar note hits a
   **distorting vacuum tube**, the tube *smashes* the smooth sine wave into a
   rich, sharp rock-and-roll wave. Smashing a wave automatically creates a whole
   staircase of **faster companion wiggles** (called *harmonics*): `2×` faster,
   `3×` faster, `7×` faster, `9×` faster, `11×` faster!
3. The `9th` companion wiggle spins at `31,500` wiggles per second — **too fast
   for a `48,000`-snapshot camera!** Just like the ceiling fan blade, that
   ultra-fast wiggle gets photographed out of sync and **reappears inside your
   headphones as a fake backwards note at `16,500` wiggles per second** — right
   in the middle of human hearing!
4. Worse still, that fake note is **not in the musical key of your song!** It
   doesn't even follow your finger when you bend the string up — it bends
   **downward** like a tiny sci-fi laser gun hiding behind your guitar solo!

**How do you fix a blurry ceiling-fan video?**
You switch your phone to **slow-motion mode** (`4×` faster: `192,000` snapshots
per second!). Now even the crazy-fast `31,500`-wiggle harmonic is captured
cleanly, moving forward. Once the tube finishes distorting the wave, you gently
**erase** all the super-high ultrasonic wiggles above `20,000` (which human
ears can't hear anyway), and *then* save a normal `48,000`-snapshot audio file
for your headphones. **Zero fake backwards notes. Pure, warm tube tone!**

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Whenever a funny symbol or abbreviation pops up in this lab, glance back right
here — nothing is secret!

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`fs`** (Sample Rate) | How many audio snapshots per second your computer takes (e.g., `48 kHz` = `48,000` snapshots/sec). | Frames per second (`fps`) on a video camera. |
| **`dt`** (Time Step) | The tiny gap of time between two neighboring snapshots (`dt = 1 ÷ fs`). At `48 kHz`, `dt = 20.83 µs`. | The shutter interval between consecutive photos. |
| **`µs`** (Microsecond) | One-millionth of a second (`0.000001 s`). A `48 kHz` snapshot happens every `20.83 µs`. | A blink of an eye lasts about `150,000 µs`! |
| **`kHz`** (Kilohertz) | One thousand wave cycles (wiggles) per second (`3.5 kHz = 3,500` wiggles/sec). | Musical pitch — higher `kHz` = higher squeakier note. |
| **`f_Nyquist`** (`fs ÷ 2`) | The strict speed limit of a digital system: **half** the sample rate (`24 kHz` at `48 kHz`). | The fastest a fan can spin before looking backwards on camera. |
| **`H1, H2, H3...`** | **Harmonics** (overtones): exact whole-number multiples of your note (`H1 = 1×`, `H2 = 2×`, `H9 = 9×`). | A guitar string vibrating in halves, thirds, and ninths all at once. |
| **Linear vs. Nonlinear** | **Linear** parts (resistors/EQ) only resize waves; **nonlinear** parts (tubes/diodes) bend waves and invent new harmonics. | A magnifying glass (linear) vs. a funhouse mirror (nonlinear). |
| **Aliasing (Foldback)** | High harmonics above `f_Nyquist` bouncing backward into audible frequencies as ugly out-of-tune ghosts. | Movie wagon wheels looking like they spin backwards. |
| **Oversampling (`2×`/`4×`)** | Temporarily running the tube math `2×` (`96 kHz`) or `4×` (`192 kHz`) faster so high harmonics don't bounce. | Filming in `4×` slow-motion before exporting normal video. |
| **Decimation / Anti-Alias Filter** | A gentle treble-trimming filter that erases ultrasonic frequencies (`> 20 kHz`) *before* dropping back to `48 kHz`. | Sweeping wood shavings off the table before closing the box. |
| **`dBc`** | "Decibels relative to the Carrier (main note)." More negative = quieter junk! `-27 dBc` is loud fizz; `-74 dBc` is dead silent. | Measuring how quiet background hiss is compared to the singer. |
| **`CGP` (Miller Cap)** | Tiny `1.6 pF` hidden capacitance between a tube's Grid and Plate that naturally softens super-high ultrasonic screech. | Built-in tiny shock absorber inside the glass tube. |
| **`1×`, `2×`, `4×`** | Speed multipliers relative to standard `48 kHz` studio audio (`1× = 48 kHz`, `2× = 96 kHz`, `4× = 192 kHz`). | Playing a race car track at 1×, 2×, or 4× camera shutter speed. |
| **`.TRAN` / `.FOUR`** | SPICE commands: `.TRAN` runs a time movie of voltages; `.FOUR` breaks that movie into harmonic loudness bars (`H1, H2, H3...`). | `.TRAN` = oscilloscope screen; `.FOUR` = spectrum analyzer bar graph. |
| **`METHOD=FIXEDTRAP`** | Tells SPICE to step at one rigid, metronome-steady `dt` (matching a real soundcard clock) using the Trapezoidal rule. | Marching to a strict drumbeat instead of taking random stride lengths. |

</details>

---

## Visual Summary: How to Read the Aliasing & Oversampling Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Aliasing signal-flow diagram](../../figures/tube-lab-aliasing-oversampling-diagram.svg) | `48 kHz` clipping with foldback compared with `4×` `192 kHz` oversampled clipping plus anti-alias filter | Follow the signal through the nonlinear clipper: at `48 kHz`, high harmonics reflect below Nyquist; at `4×`, the harmonics stay above the audio band until the filter removes them. |
| [Spectrum and suppression plot](../../figures/tube-lab-aliasing-oversampling-plot.svg) | Left: true teal tube harmonics vs. folded orange alias spikes for a clipped `3.5 kHz` note at `48 kHz`. Right: audible fizz suppression with `2×` and `4×` oversampling | Left: read frequency horizontally and level vertically; true harmonics sit at `n × 3.5 kHz`, while aliases appear at mirrored frequencies (`fs − n·f0`). Right: bar height shows how many dB of audible fizz are removed; `>45 dB` means aliases are far below the musical harmonics. |

**How to read the left spectrum:** ideal harmonics are evenly spaced multiples
of the note (`3.5, 7, 10.5, 14 kHz...`). When a harmonic crosses Nyquist
(`24 kHz`), it folds back to `48 kHz − frequency` and lands somewhere between
the true harmonics. In the plot, the teal peaks are the real tube products and
the orange peaks are folded aliases. **How to read the right panel:** compare
the orange `1×` alias level against the higher-rate bars; the bigger the dB
drop, the cleaner the high-gain tone.

---

## 1. The Racquetball Wall Analogy (`f_Nyquist = fs ÷ 2`)

Linear circuits (resistors, capacitors, EQ filters) **never invent new
frequencies** — put a `3.5 kHz` sine wave in, and only `3.5 kHz` comes out.

A **nonlinear vacuum tube** is completely different! When an `ECC83` clips a
high `3.5 kHz` electric guitar bend, it manufactures a whole staircase of
overtones (`H2`, `H3`, `H4`, `H5`, ...):
- `H1 = 3.5 kHz`, `H2 = 7.0 kHz`, `H3 = 10.5 kHz`, ..., `H6 = 21.0 kHz` — all
  safely below `48 kHz`'s **`24.0 kHz` Nyquist speed limit**!
- **Wait — what happens to `H7`, `H8`, `H9`, `H10`, `H11`?!**
  In a real glass vacuum tube, `H7 (24.5 kHz)` and `H9 (31.5 kHz)` simply float
  harmlessly above human hearing (`> 20 kHz`).
  **In a `48 kHz` digital simulation, `24 kHz` acts like a hard concrete
  racquetball wall!** Every harmonic above `24 kHz` **bounces backward** into
  your audible `0–20 kHz` hearing range:

```text
f_aliased  =  | 48 kHz - f_true |

  H7  = 24.5 kHz  -->  bounces back to  23.5 kHz
  H8  = 28.0 kHz  -->  bounces back to  20.0 kHz  (audible!)
  H9  = 31.5 kHz  -->  bounces back to  16.5 kHz  (loud & out of tune!)
  H10 = 35.0 kHz  -->  bounces back to  13.0 kHz  (clashes with your chord!)
  H11 = 38.5 kHz  -->  bounces back to   9.5 kHz  (right in your ear's peak sensitivity!)
```

Even worse: when you bend your guitar string **up** in pitch (`3.5 → 3.7 kHz`),
the true harmonics move **up**, while the bounced alias ghosts move **down**
(`16.5 → 14.7 kHz`) — creating an unmistakable, metallic **"laser-siren fizz"**
underneath your note!

> **Everyday Intuition — Car Wheels Spinning "Backwards" in a Movie!**
> You have seen aliasing with your own eyes: in a `24 fps` movie, a speeding car's spoked wheels spin faster than half the camera's frame rate — so your brain sees the wheels **spinning slowly backwards**! A `48 kHz` audio sample rate does the exact same optical illusion to high `30 kHz` tube harmonics: it folds them **backwards into `18 kHz` and `13 kHz`**, where they clash out-of-tune with your guitar solo! Running SPICE at `4×` (`192 kHz` "slow-motion camera") captures every harmonic cleanly before smoothly filtering out everything above `20 kHz`!

![Lab 15 plot showing true teal tube harmonics versus folded orange alias spikes for a clipped 3.5 kHz note at 48 kHz on the left, and showing over 45 dB of audible fizz suppression with 2x and 4x oversampling on the right.](../../figures/tube-lab-aliasing-oversampling-plot.svg)

![Lab 15 signal-flow diagram comparing 48 kHz aliasing foldback against 4x oversampled 192 kHz tube clipping with anti-alias filtering.](../../figures/tube-lab-aliasing-oversampling-diagram.svg)

---

## 2. How `2×` (`96 kHz`) and `4×` (`192 kHz`) Oversampling Cures Fizz

Oversampling pushes that Nyquist racquetball wall **far out into ultrasonic
space** before downsampling back to your `48 kHz` headphones:

1. **Step SPICE `.TRAN` at `2×` (`96 kHz`, `dt = 10.42 µs`) or `4×` (`192 kHz`,
   `dt = 5.21 µs`):**
   - At `4×` (`192 kHz`), Nyquist is all the way out at **`96 kHz`**!
   - Now `H7 (24.5 kHz)`, `H9 (31.5 kHz)`, all the way up to **`H27 (94.5 kHz)`**
     never hit the wall at all — and by `H28`, the tube's smooth `C¹` curve and
     `1.6 pF` Miller capacitance (`CGP`) have naturally rolled harmonics down
     into silence!
2. **Low-Pass Filter at `~20 kHz` (Anti-Alias Decimation Filter):**
   Shave off everything above `20 kHz` *while still at `192 kHz`*.
3. **Keep Every `4th` Sample (`192 kHz → 48 kHz`):**
   Nothing is left above `24 kHz` to fold back — leaving **pure, silky-smooth
   analog tube harmonics**!

| Live `.TRAN` Rate Mode in `TubeAudioStudio` | Internal SPICE Step `dt` | Nyquist Wall | Audible Alias Fizz (`3.5 kHz` bend) | 3-Tube Crunch CPU (`DK-MNA`) |
| --- | --- | --- | --- | --- |
| **`¼× Eco` / `½× Safe` (`12 / 24 kHz`)** | `83.3 / 41.7 µs` | `6 / 12 kHz` | Economy / pure `SpiceSharp` 5-tube fallback | `~3% / ~6%` |
| **`1× Native` (`48 kHz`)** | `20.83 µs` | `24 kHz` | `~ −27 dBc` *(audible on high bends)* | `~10–11%` |
| **`Auto / 2× Hi-Res` (`96 kHz`)** | `10.42 µs` | `48 kHz` | `~ −51 dBc` *(clean studio default!)* | `~19%` |
| **`4× Ultra` (`192 kHz`)** | `5.21 µs` | `96 kHz` | **`< −74 dBc` *(virtually alias-free!)* ** | `~36–37%` |

---

## Slow-Motion Freeze-Frame: Follow ONE High Guitar Note Step-by-Step!

Let's freeze time and trace **one single screaming lead-guitar bend** —
`3.5 kHz` (around the `22nd` fret on your high E string, bent slightly up!) —
through the exact same `ECC83` tube at `1×` (`48 kHz`) vs. `4×` (`192 kHz`),
doing every single subtraction in baby steps!

### Frame A — Before the Tube (Pure Clean String: Silence / Idle & Clean Peak)
- At **Idle (Silence)**, your guitar input is `0.0 V`. The tube rests calmly at
  its DC bias (`V(b) = 250 V`, `V(p) ≈ 155 V`, `V(k) ≈ 1.4 V`). Zero harmonics,
  zero aliasing!
- Now you pick a clean **`3.5 kHz`** note (`2.5 V` peak wave entering `RSTOP`).
  Before the tube bends the wave, ONLY **one** frequency exists: `H1 = 3.5 kHz`.
  Even at `1×` (`48 kHz`), `3.5 kHz` is way below the `24.0 kHz` wall. Clean!

### Frame B — Inside the Clipping Tube at `1× (48 kHz)`: Watch the Wall Bounce!
Because `2.5 V` peak is huge for an `ECC83` (which only has about `1.4 V` of
headroom!), the positive peak hits grid conduction and the negative valley
approaches cutoff. Clipping both ends manufactures harmonics `H1` through `H13`:

```text
Step 1: Find the Nyquist "brick wall" at 1x (48 kHz):
        f_Nyquist  =  48.0 kHz ÷ 2  =  24.0 kHz

Step 2: Multiply our 3.5 kHz guitar note to list its harmonics:
        H1  =   1 × 3.5  =   3.5 kHz   (<= 24.0? YES -> stays at  3.5 kHz, musical!)
        H2  =   2 × 3.5  =   7.0 kHz   (<= 24.0? YES -> stays at  7.0 kHz, musical!)
        H6  =   6 × 3.5  =  21.0 kHz   (<= 24.0? YES -> above human ears, harmless!)
        H7  =   7 × 3.5  =  24.5 kHz   (OVER 24.0! Bounces: 48.0 - 24.5 = 23.5 kHz)
        H9  =   9 × 3.5  =  31.5 kHz   (OVER 24.0! Bounces: 48.0 - 31.5 = 16.5 kHz -> FIZZ!)
        H10 =  10 × 3.5  =  35.0 kHz   (OVER 24.0! Bounces: 48.0 - 35.0 = 13.0 kHz -> CLASH!)
        H11 =  11 × 3.5  =  38.5 kHz   (OVER 24.0! Bounces: 48.0 - 38.5 =  9.5 kHz -> HARSH!)
        H13 =  13 × 3.5  =  45.5 kHz   (OVER 24.0! Bounces: 48.0 - 45.5 =  2.5 kHz -> LOWER THAN YOUR NOTE!!)

Step 3: Now bend the guitar string UP just a tiny bit: 3.5 kHz --> 3.7 kHz!
        True H9 moves UP:    9 × 3.7  =  33.3 kHz  (went UP by +1.8 kHz)
        Aliased H9 moves DOWN: 48.0 - 33.3 = 14.7 kHz (went DOWN from 16.5 to 14.7 kHz!)
        Your ears hear a real note going UP while a ghostly alien whistle slides DOWN!
```

Look at **`H13`** in Step 2! Even though `H13` (`45.5 kHz`) was way above what
dogs can hear, subtracting `48.0 − 45.5` landed it at **`2.5 kHz`** — actually
*lower* in pitch than the `3.5 kHz` guitar note you played, sitting dead-center
in the guitar speaker's loudest frequency zone!

### Frame C — Same Clipping Tube at `4× (192 kHz)`: Why the Ghost Vanishes!
Now switch your SPICE step from `20.83 µs` (`48 kHz`) to `5.208 µs` (`192 kHz`):

```text
Step 1: Find the NEW Nyquist wall at 4x (192 kHz):
        f_Nyquist  =  192.0 kHz ÷ 2  =  96.0 kHz   (4x farther away!)

Step 2: Check where those EXACT SAME troublemaker harmonics land now:
        H9  =   9 × 3.5  =  31.5 kHz   (<= 96.0? YES! Stays cleanly at 31.5 kHz!)
        H11 =  11 × 3.5  =  38.5 kHz   (<= 96.0? YES! Stays cleanly at 38.5 kHz!)
        H13 =  13 × 3.5  =  45.5 kHz   (<= 96.0? YES! Stays cleanly at 45.5 kHz!)
        H27 =  27 × 3.5  =  94.5 kHz   (<= 96.0? YES! Even the 27th harmonic doesn't bounce!)

Step 3: What about H28 = 28 × 3.5 = 98.0 kHz?
        First, 192.0 - 98.0 = 94.0 kHz — STILL way above 20 kHz hearing!
        Second, our 68 kOhm grid stopper + ~100 pF Miller cap already forms a low-pass filter:
          f_c = 1 ÷ (2 × 3.1416 × 68,000 × 0.000000000100) ≈ 23,400 Hz (23.4 kHz)
        So by 98 kHz, H28 is already shrunk down into microscopic silence!

Step 4: Run the 20 kHz anti-alias low-pass filter BEFORE dropping back to 48 kHz:
        Everything above 20 kHz (H6 through H28) gets swept cleanly into the trash.
        Now keep every 4th sample (192 kHz ÷ 4 = 48 kHz).
        Audible alias junk drops from -27 dBc (4.5% loud) to < -74 dBc (0.02% — invisible!).
```

---

## What If I Change a Setting? (3 Concrete Everyday Scenarios & What You Actually Hear)

### Scenario 1 — The Healthy Sweet Spot: `Auto / 2× (96 kHz)` or `4× Ultra (192 kHz)`
- **What's happening:** Every loud overtone (`H2`–`H13` at `2×`, or `H2`–`H27` at
  `4×`) stays strictly below the Nyquist wall, gets smoothed by the anti-alias
  filter, and exits cleanly at `48 kHz`.
- **What you actually hear:** Warm, creamy, organic vacuum-tube crunch. When
  you bend a high note on the `19th` fret, the tone blooms smoothly upward with
  zero metallic ringing underneath.
- **CPU cost:** `~19%` CPU at `2×` (great everyday default!) or `~36–37%` at
  `4×` for critical studio solos.

### Scenario 2 — Beginner Mistake #1: Running High-Gain Lead Guitar at `1× (48 kHz)` or `½× (24 kHz)`
- **What goes wrong:** You think *"My ears stop at `18 kHz`, so `48 kHz` is
  plenty — I'll save CPU!"* You crank a 3-tube metal distortion preset and play
  a high solo (`3.0–4.0 kHz`).
- **What you actually hear:** A gritty, glassy, **sandpaper-and-tin-can
  "digital fizz"** sitting on top of your tone! Worse, on sustained string
  bends you hear creepy, faint **descending "laser-siren" whistles** sliding
  downward against your note (`−27 dBc` alias spikes!). At `½×` (`24 kHz`,
  `12 kHz` wall), even normal mid-neck chords sound crunchy and robotic like an
  old `1990s` phone!
- **The 1-step fix:** Flip the sample rate multiplier from `1×` to **`2× (96 kHz)`**
  (saves `~24 dB` of fizz instantly!) or **`4× (192 kHz)`** for extreme
  high-gain lead tracks.

### Scenario 3 — Beginner Mistake #2: Trying to "EQ Away" Fizz AFTER Clipping at `1×`
- **What goes wrong:** You hear harsh fizz at `1× (48 kHz)`, so you slap a steep
  guitar-cabinet speaker filter (`4.5 kHz` low-pass) *after* the tube stage
  hoping it will erase the fizz.
- **What you actually hear:** The top-end hiss gets darker, **yet the ugly
  out-of-tune metallic grit is STILL there!** Why? Because `H13` (`45.5 kHz`)
  already folded all the way down to **`2.5 kHz`** — right inside the middle of
  the guitar speaker! Once two frequencies sit on top of each other at `2.5 kHz`,
  no EQ knob on Earth can untangle the real guitar note from the folded ghost!
- **The 1-step fix:** Prevent aliasing **before/during** clipping: oversample
  the nonlinear tube stage itself (`2×` or `4×`), and keep a realistic grid
  stopper resistor (`10 kΩ–68 kΩ`) right in front of the tube grid so its
  natural Miller capacitance rolls off unneeded ultrasonic energy.

---

## 3. Guided Exercises in Interactive Lab 15

Open [tube-aliasing-oversampling-lab.html](../../interactive/tube-aliasing-oversampling-lab.html)
and try these four experiments:

1. **Watch aliases move backward:** Select **`1× (48 kHz)`** and slowly drag
   **Note Fundamental Pitch `f₀`** from `2,500 Hz` up to `4,500 Hz`. Watch the
   teal true harmonics march right while the orange `H8↩`, `H9↩`, `H10↩` stems
   march *left* across your spectrum!
2. **Take the blind ear test:** Click **Story 1 (`1×`)** → **🔊 Hear High Bend
   Sweep**. Hear that descending robotic whistle underneath the upward pitch
   bend? Now click **Story 3 (`4× 192 kHz`)** → **🔊 Hear High Bend Sweep** —
   the robotic whistle is **100% gone**!
3. **Check low bass notes:** Click **Story 4 (`330 Hz`)**. Even at `1×`, `H20`
   is only `6.6 kHz`, explaining why aliasing mostly bites high lead notes and
   cymbal/treble transients.

---

## 4. Run It Yourself in SPICE (`.TRAN` + `.FOUR` Harmonic Roll-Off Check)

Notice how `ECC83`'s built-in Miller capacitance (`CGP = 1.6 pF` × gain ≈
`100 pF` input Miller cap) plus a `68 kΩ` grid stopper naturally tames ultrasonic
harmonics when simulated at `192 kHz` (`dt = 5.208 µs`):

```spice
High-note 3.5 kHz ECC83 overdrive simulated at 4x Ultra (192 kHz) FixedTrap
.INCLUDE "standard-analog.lib"
.OPTIONS METHOD=FIXEDTRAP
VB b 0 250
VIN in 0 SIN(0 2.5 3500)
RSTOP in g 68k
RP b p 100k
RK k 0 1.5k
CK k 0 22u
X1 p g k ECC83
.TRAN 5.208u 4m
.FOUR 3500 V(p)
.MEAS TRAN p_pp PP V(p) FROM=2m TO=4m
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

Never stare at a SPICE netlist feeling lost — here is what **every single line**
above actually builds on our virtual breadboard:

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `High-note 3.5 kHz ECC83...` | **Title line.** SPICE always treats Line 1 as the circuit's name tag (not a part!). |
| **2** | `.INCLUDE "standard-analog.lib"` | **Open the parts drawer.** Loads the built-in `ECC83` (`12AX7`) vacuum-tube recipe so SPICE knows how an `ECC83` behaves. |
| **3** | `.OPTIONS METHOD=FIXEDTRAP` | **Lock the metronome clock.** Forces SPICE to take rock-steady, fixed-size snapshots (just like a real digital audio plugin!). |
| **4** | `VB b 0 250` | **High-voltage power supply (`B+`).** Connects a steady `+250 V` DC battery between wire `b` and ground (`0`). |
| **5** | `VIN in 0 SIN(0 2.5 3500)` | **Our screaming guitar string.** Feeds a `3,500 Hz` (`3.5 kHz`) sine wave swinging `±2.5 V` peak between wire `in` and ground (`0`) — loud enough to overdrive the tube hard! |
| **6** | `RSTOP in g 68k` | **Grid stopper resistor (`68 kΩ`).** Sits between `in` and the tube's Grid (`g`). Teams up with the tube's tiny Miller capacitance (`~100 pF`) to tame ultrasonic screech above `~23 kHz`! |
| **7** | `RP b p 100k` | **Plate load resistor (`100 kΩ`).** Connects `250 V` (`b`) down to the tube's Plate (`p`). As the tube pulls more or less current through `RP`, the voltage on wire `p` swings wildly — that's our amplified audio! |
| **8** | `RK k 0 1.5k` | **Cathode bias resistor (`1.5 kΩ`).** Lifts the tube's Cathode (`k`) about `+1.4 V` above ground, automatically giving the tube a healthy idle resting point (`Vgk ≈ −1.4 V`). |
| **9** | `CK k 0 22u` | **Cathode bypass capacitor (`22 µF`).** Acts like an AC express lane around `RK`, unlocking the `ECC83`'s full high gain (`~60×`) so it clips deeply! |
| **10** | `X1 p g k ECC83` | **The star of the show!** Plugs in one `ECC83` vacuum triode with Plate on wire `p`, Grid on wire `g`, and Cathode on wire `k`. |
| **11** | `.TRAN 5.208u 4m` | **Run the `4×` slow-motion movie!** Takes a snapshot every `5.208 µs` (`192 kHz`!) for `4 milliseconds` total (about `14` full cycles of our `3.5 kHz` guitar note). |
| **12** | `.FOUR 3500 V(p)` | **Measure the harmonic staircase!** Runs a Fourier breakdown on the output wave `V(p)` at base pitch `3,500 Hz`, printing the exact loudness of `H1, H2, H3... H9` and total distortion (`THD`). |
| **13** | `.MEAS TRAN p_pp PP V(p) FROM=2m TO=4m` | **Measure peak-to-peak swing.** Waits `2 ms` for startup transients to settle, then measures the total peak-to-peak output voltage swing on wire `p`. |
| **14** | `.END` | **Finish flag.** Tells SPICE "that's the whole schematic — start simulating!" |

</details>

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. Does a `4.5 kHz` guitar speaker cabinet filter AFTER a `48 kHz` clipper remove aliasing?**
  **No!** Once `H9 (31.5 kHz)` has already folded backward to `16.5 kHz` (or
  `H13 = 45.5 kHz` has folded all the way down to **`2.5 kHz`** right inside the
  speaker's passband!), no filter afterward can ever separate the folded fake
  tone from your real music. You must prevent folding *inside* the nonlinear
  step by oversampling first!
- **2. Wait — if my headphones only accept `48 kHz`, doesn't dropping back from `192 kHz` to `48 kHz` just bring the aliasing right back?**
  **Great question — and here is the secret ingredient!** If you simply threw
  away 3 out of 4 samples *without* filtering first, YES, the aliasing would
  come right back! That is why **Step 2 (the `~20 kHz` anti-alias low-pass
  filter)** happens *while you are still at `192 kHz`*. It gently deletes `H7`,
  `H8`, `H9`, `H10`, etc. first — and **zero times anything is zero!** Once
  nothing is left above `24 kHz`, dropping back down to `48 kHz` is 100% pure
  and alias-free!
- **3. Why didn't I hear any aliasing when I played a clean bass guitar at `1× (48 kHz)`?**
  Two reasons! First, a **clean** (unclipped) amplifier is linear — it creates
  almost NO new high harmonics. Second, a low guitar string (`82 Hz` low E, or
  `330 Hz` high E open) starts so low in pitch that even its `20th` harmonic
  (`20 × 330 Hz = 6.6 kHz`) is STILL way below `24 kHz`! Aliasing bites hardest
  when **high pitch** (`2–4 kHz` solos, cymbals) meets **heavy distortion**
  (cascaded high-gain stages).
- **4. Does `4×` oversampling make the amp sound "brighter" or "hi-fi" than a real tube amp?**
  **Nope — the exact opposite!** A real glass vacuum tube lives in continuous
  analog time (infinite sample rate!) and NEVER creates folded alias fizz.
  Running at `4×` simply removes the *fake digital harshness* so the simulation
  matches a real physical glass tube sitting in your room.
- **5. Why doesn't everyone just run `16×` or `64×` oversampling all the time?**
  Every doubling of the sample rate doubles the number of math steps per second
  (`1× ≈ 10%` CPU → `2× ≈ 19%` → `4× ≈ 36%` → `16×` would need `145%` CPU and
  stutter/drop out!). Because a tube's smooth curve + Miller cap already rolls
  harmonics off naturally, **`2×` (`96 kHz`, `−51 dBc`)** is usually
  indistinguishable for rhythm guitar and **`4×` (`192 kHz`, `< −74 dBc`)** is
  virtually perfect for screaming leads — going higher wastes CPU for zero
  audible improvement!
- **6. Why did the netlist use `.TRAN 5.208u` instead of `.TRAN 5u`?**
  Check the baby math: `1 second ÷ 192,000 samples = 0.00000520833 seconds =
  5.208 µs`! Choosing `5.208u` matches an exact `4×` multiple of a standard
  `48 kHz` (`20.833 µs`) studio soundcard clock.

---

## 30-Second Sanity Check (Predict Before Peeking!)

Test your intuition right now — cover the answers, guess out loud, then peek!

1. **Puzzle 1:** You run an `ECC83` amp at **`1× (48 kHz)`** and play a
   distorted **`4.0 kHz`** note. Its `8th` harmonic is `8 × 4.0 = 32.0 kHz`.
   Where does that fake alias ghost land in your headphones?
   - *Peek:* `48.0 kHz − 32.0 kHz` = **`16.0 kHz`**! Right inside your audible
     treble range!
2. **Puzzle 2:** You now switch that exact same amp to **`2× (96 kHz)`**. What
   is the new Nyquist wall, and does that `32.0 kHz` `8th` harmonic bounce
   anymore?
   - *Peek:* New Nyquist wall = `96.0 ÷ 2` = **`48.0 kHz`**. Since `32.0 kHz`
     is safely below `48.0 kHz`, it **does NOT bounce at all!** The `20 kHz`
     anti-alias filter quietly sweeps it away before returning to `48 kHz`.
3. **Puzzle 3:** You play a distorted note at `1× (48 kHz)` and bend your
   string **UP** in pitch. Which direction does the folded `H9` alias ghost
   move — **UP** or **DOWN**?
   - *Peek:* **DOWN!** As the real `H9` climbs higher past `24 kHz`, `48 − H9`
     gets *smaller*, creating that telltale sci-fi descending whistle!
4. **Puzzle 4:** You add a clean linear EQ pedal (resistors + capacitors only,
   no clipping) running at `1× (48 kHz)`. Do you need `4×` oversampling to stop
   aliasing inside a purely linear EQ?
   - *Peek:* **No!** Linear parts never invent new frequencies — if nothing
     above `24 kHz` goes in, nothing above `24 kHz` can ever come out! Only
     **nonlinear** parts (tubes, diodes, transistors clipping) invent new
     ultrasonic harmonics that need oversampling.
