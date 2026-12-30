# Lab 12 Guide: How Real-Time SPICE `.TRAN` Works (`METHOD=FIXEDTRAP` & Breakpoint-Free `Wave`)

[Open Interactive Lab 12](../../interactive/tube-realtime-tran-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 11: RIAA Phono](tube-riaa-phono-junior-guide.md) · [Lab 13: Newton & Native Koren →](tube-newton-koren-junior-guide.md)

**If you play live electric guitar through a `48 kHz` audio interface, your
computer has only `20.8 microseconds` (`1 ÷ 48,000 s`) to solve the entire
tube amplifier circuit before the next audio sample arrives!**

Beginners often wonder: *"Wait — capacitors and inductors follow differential
equations (`i = C · dV/dt`). How can SPICE do calculus 48,000 times a second in
real time — and why did loading a `.wav` file originally slow SPICE down?"*

This guide explains the two core tricks behind real-time SPICE audio in
`SpiceSharpParser`:
1. **Trapezoidal Companion Models** (`.OPTIONS METHOD=FIXEDTRAP`), which turn
   every capacitor and inductor into a **plain resistor + a 1-sample memory
   current source**!
2. **Breakpoint-Free `O(1)` `Wave` Interpolation**, which stops `wavefile=`
   sources from slamming the solver's brakes 48,000 times per second.

> **Play while you read!** Open the offline
> [Lab 12 Interactive Playground](../../interactive/tube-realtime-tran-lab.html)
> to watch a capacitor transform into its companion resistor, toggle
> `FIXEDTRAP` vs. `EULER`, and **hear** the chime difference with WebAudio!

---

## If You're Still Confused, Start With These Six Sentences

1. **SPICE transient analysis (`.TRAN`) solves a circuit one time step at a
   time.** Capacitors and inductors become companion resistors/current sources,
   and nonlinear tubes are solved with Newton-Raphson at each step.
2. **Offline SPICE often uses variable time steps.** It shrinks the step when
   the waveform changes fast and grows it when things are calm, which is great
   for accuracy but causes timing jitter in live audio.
3. **Real-time audio needs a fixed sample clock.** At `48 kHz` every sample is
   exactly `1 / 48,000 = 20.8 µs` apart; the solver must finish one full circuit
   solve inside that budget.
4. **Trapezoidal integration (`FixedTrap`) preserves resonances better than
   Euler.** Fixed Euler is simple but artificially damps high-`Q` circuits;
   trapezoidal companion models keep a `5 kHz` resonance close to the exact
   analog response.
5. **Breakpoints cause jitter.** A waveform source with sudden corners forces
   extra solver steps; a breakpoint-free `Wave` input plus `METHOD=FIXEDTRAP`
   keeps the step grid uniform for glitch-free audio.
6. **Real-time tube audio is a CPU-budget problem.** Native C# tube stamps,
   fixed-step companion models, and efficient buffers reduce per-sample work so
   the amp can run faster than real time.

### What This Lab Is NOT

- **Not the same as offline adaptive `.TRAN`.** Adaptive stepping is accurate
  but not uniform; real-time audio prioritizes a rock-steady sample clock.
- **Not "Euler and trapezoidal give the same sound."** Fixed Euler adds
  numerical damping that can dull a resonant filter or speaker model.
- **Not "fixed step is always more accurate."** For very high-`Q` or stiff
  circuits, a fixed step may need to be small; the point is jitter-free audio,
  not replacing careful offline analysis.
- **Not zero latency.** Buffering, USB/audio drivers, and block processing add
  latency even when the solver is faster than real time.
- **Not only for guitars.** The same fixed-step approach works for any live
  audio effect, synth filter, or virtual analog model.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

When beginners hear that SPICE simulates vacuum-tube amplifiers in **real time**, they usually freeze up and think: *"Wait — capacitors and inductors obey scary college calculus (`i = C · dV/dt`)! How on earth does my laptop solve calculus 48,000 times EVERY SECOND while I play guitar?"*

Pull up a chair — the actual secret is SO simple you can explain it with a **flipbook cartoon and a sticky note**!

1. **Trick #1 — Turning a Capacitor Into a Plain Resistor + a Sticky Note (`FIXEDTRAP`):**
   - Your computer does **NOT** solve continuous smooth calculus! Instead, it slices time into **48,000 tiny still photographs ("frames") per second**, each lasting just **`20.83 microseconds`**.
   - During ONE super-thin `20.83 µs` movie frame, a capacitor stops acting like complicated calculus and behaves **100% identically** to two dead-simple parts:
     - **One ordinary fixed resistor (`R_eq`)** whose Ohm value NEVER changes for the whole song!
     - **One tiny "memory" current source (`I_hist`)** — basically a sticky note reminding the circuit *"Hey! Here's what my voltage and current were on the frame right before this one!"*
   - That means on every single audio sample, SPICE doesn't do ANY calculus at all — it just solves plain **Ohm's Law (`V = I × R`)**, updates the sticky note, and moves to the next frame!
   - Why is **`FIXEDTRAP` (Trapezoidal)** so much better than **`EULER`**? Because `FIXEDTRAP` writes **BOTH** last frame's voltage AND last frame's current on its sticky note, preserving bright crisp treble and bell-like resonance! **`EULER`** gets lazy and **throws away last frame's current** — which leaks high-frequency sparkle on every tick like stuffing a wool sock into your speaker!

2. **Trick #2 — Removing 48,000 Imaginary Stop Signs (`Breakpoint-Free Wave`):**
   - Imagine driving down a smooth highway, except someone installed a **STOP SIGN every 10 feet** (`48,000` stop signs per second!). Every time you hit a stop sign, you slam on the brakes, shift into 1st gear, creep forward in 3 tiny baby steps, then speed back up — only to slam on the brakes again 10 feet later!
   - That's literally what happened when old SPICE loaded a `.wav` guitar file as a `PWL` (Piecewise-Linear) table — every single audio sample registered a **breakpoint (stop sign)**, forcing SPICE to take `~168,000` slow 1st-order steps per second instead of `48,000` smooth steps!
   - `SpiceSharpParser`'s **`Wave`** source rips out all 48,000 stop signs and reads audio samples straight from a fast array (`samples[index]`) — letting the solver cruise smoothly at **`6.5×` speed**!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every single solver word and math symbol in Lab 12 decoded into plain everyday English:

| Symbol / Word | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`.TRAN`** | **Transient Analysis** — a frame-by-frame time movie simulating real music waveforms second by second. | Filming a guitar string vibrating at `48,000` frames per second. |
| **`48 kHz` / `96 kHz`** | **Audio sample rate** — `48,000` (or `96,000`) voltage snapshots per second. | Frames per second (FPS) of your audio movie. |
| **`dt` (`20.83 µs`)** | **Timestep size** — how long one single frame lasts (`1 ÷ 48,000 = 0.00002083 s = 20.83 microseconds`). | The tiny gap between two adjacent frames on a movie reel. |
| **`i = C · dV/dt`** | **Capacitor law**: current (`i`) equals capacitance (`C`) times how *fast* voltage is changing (`dV/dt`). | Filling a water tank faster requires a faster flow of water! |
| **`n` and `n − 1`** | **`n`** = the brand-new frame we are solving right now; **`n − 1`** = the previous frame we just finished `20.83 µs` ago. | "Right now" (`n`) vs. "one blink ago" (`n − 1`). |
| **`G_eq` & `R_eq`** | **Companion Conductance (`2C / dt`)** and **Companion Resistor (`dt / 2C`)** — the plain resistor standing in for a capacitor during one frame! | A stunt-double resistor that looks and acts just like the capacitor for `20.83 µs`. |
| **`I_hist`** | **History (Memory) Current** (`G_eq·v[n−1] + i[n−1]`) — carries the capacitor's stored charge from frame `n − 1` into frame `n`. | A sticky note passed from the previous movie frame to the current one. |
| **`FIXEDTRAP`** | **Fixed-Timestep Trapezoidal** solver (`G_eq = 2C/dt` constant!). 2nd-order accurate, zero artificial treble loss, ultra-fast! | Smooth cruise control with a complete sticky note (`v` AND `i`). |
| **`EULER`** | **Backward Euler** solver (`G_eq = C/dt`, forgets `i[n−1]`). 1st-order accurate — artificially muffles treble and resonance! | Driving with the parking brake slightly pulled — kills chime and sparkle! |
| **`GEAR` / `BDF2`** | **2nd-order Backward Differentiation** — keeps audio treble sharp while gently calming super-stiff switching spikes or transformer chokes. | Sports suspension: crisp handling on corners, absorbs sharp potholes cleanly! |
| **`PWL` & `Breakpoint`** | **Piecewise-Linear** corner table that forces SPICE to slam on the brakes at every single point. | Putting a highway stop sign every `20.8 µs`! |
| **`O(1)` (`Wave`)** | **"Instant 1-step lookup"** — jumping straight to `samples[index]` in constant time regardless of whether the song is 1 second or 1 hour long! | Opening a book directly to Page 412 instead of flipping pages 1 by 1 from the start. |
| **`Stiff` & `A-Stable`** | **Stiff** = circuit has super-fast (`1.6 pF`) AND super-slow (`22 µF`) caps together. **A-Stable** = never explodes to `∞` even at `48 kHz`! | A bridge that stays rock-steady whether an ant or a semi-truck crosses it. |

</details>

---

## Visual Summary: How to Read the Real-Time `.TRAN` Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Real-time architecture diagram](../../figures/tube-lab-realtime-tran-diagram.svg) | Fixed-step `48 kHz` trapezoidal companion-model loop with `Geq = 2C/h` | Follow one sample period: read input sample → stamp `Geq` and companion sources → Newton-solve tube nonlinearity → write output sample → advance exactly `h = 20.8 µs`. |
| [Accuracy and speed plot](../../figures/tube-lab-realtime-tran-plot.svg) | Left: exact analog `5 kHz` resonance vs. `FixedTrap` vs. artificially damped `FixedEuler`. Right: `6.5×` speedup of breakpoint-free `Wave` + `FixedTrap` | Left: read frequency/time and amplitude — `FixedTrap` tracks the exact resonance closely while `FixedEuler`'s peak is lower and decays faster. Right: bar length shows runtime; shorter is faster. |

**How to read the resonance plot:** the exact analog curve is the reference.
The trapezoidal curve should nearly overlap it in peak height and decay;
Euler's curve peaks lower and dies away sooner — that is numerical damping,
not a real circuit effect. **How to read the speed bars:** the horizontal bars
compare elapsed time for the same audio length; a `6.5×` speedup means the
fixed-step, breakpoint-free path finishes in roughly one-sixth the time, which
is what makes live playback possible.

---

## 1. The Flipbook Analogy: Turning Calculus Into Ohm's Law

Imagine watching a movie at `48,000` frames per second (`dt = 20.83 µs` per
frame). Over one tiny `20.83 µs` slice of time, the current charging a
capacitor `C` (`i = C · dV/dt`) is just the average of its current at the
previous sample `n − 1` and the new sample `n`:

```text
(i[n] + i[n-1]) / 2   =   C * (v[n] - v[n-1]) / dt
```

Rearrange that one line to solve for the new current `i[n]`:

```text
i[n]   =   G_eq * v[n]   -   I_hist
where:
  G_eq    =  2 * C / dt                 (a plain constant conductance = 1 / R_eq!)
  I_hist  =  G_eq * v[n-1]  +  i[n-1]   (known "memory current" from last sample!)
```

**Look closely at what just happened:**
- **Zero calculus at runtime!** Inside step `n`, `G_eq` is just an ordinary
  resistor (`R_eq = dt / 2C`) and `I_hist` is just a known DC current source!
- If `dt` never changes (`.OPTIONS METHOD=FIXEDTRAP`), **every capacitor's
  `G_eq` resistor stays 100% constant for the entire song!**
- Compare that with 1st-order **Backward Euler** (`.OPTIONS METHOD=EULER`),
  which uses `G_eq = C / dt` and forgets `i[n-1]`. Forgetting `i[n-1]` leaks
  high-frequency energy on every tick — acting like a phantom muffler across
  your treble and transformer resonances!

> **Worked Real-World Example — Compute a Real `22 nF` Coupling Cap's Companion Resistor at `48 kHz` (`dt = 20.83 µs`)!**
> Plug a classic guitar coupling cap (`C = 22 nF`) straight into `R_eq = dt / (2·C)`:
> * `R_eq = 20.83 µs ÷ (2 × 22 nF) = 473.5 Ω`!
> * That means during one `48 kHz` audio tick, your entire differential-equation capacitor behaves **identically** to a plain **`473.5 Ω` resistor** in parallel with a little memory current source remembering its previous charge — **zero calculus, pure Ohm's law, `48,000` times per second!**
> * And what does **Euler** vs. **FixedTrap** *sound* like on a bright `5 kHz` cymbal or Telecaster twang? Euler's artificial damping smears the chime like putting a sock over the tweeter, while `FIXEDTRAP` preserves the exact crisp metallic ring!

![Lab 12 plot comparing exact analog 5 kHz audio resonance against FixedTrapezoidal and artificially damped FixedEuler at 48 kHz on the left, and showing the 6.5x speedup of breakpoint-free Wave plus FixedTrap on the right.](../../figures/tube-lab-realtime-tran-plot.svg)

![Lab 12 architecture diagram showing fixed-step 48 kHz trapezoidal companion modeling (Geq = 2C/h) for zero-jitter real-time tube audio.](../../figures/tube-lab-realtime-tran-diagram.svg)

---

## Slow-Motion Freeze-Frame: Solve ONE `22 nF` Capacitor for 3 Audio Frames (Zero Calculus!)

Let's prove with our own bare hands that `FIXEDTRAP` uses **ZERO calculus** — just middle-school arithmetic (`+`, `−`, `×`, `÷`)!

Take a real tone-filter circuit: a **`10 kΩ` (`10,000 Ω`) resistor** feeding our **`22 nF` coupling capacitor** (`C = 22 nF`) to ground at **`48 kHz` (`dt = 20.83 µs`)**.

First, compute our capacitor's **one-time permanent stunt-double resistor** (this NEVER changes for the whole song!):

```text
G_eq  =  2 × C ÷ dt  =  (2 × 22×10⁻⁹) ÷ (20.833×10⁻⁶)  =  0.002112 S  =  2.112 mS
R_eq  =  1 ÷ G_eq    =  473.5 Ohms!
(And our 10 kΩ input resistor has conductance G_R = 1 ÷ 10,000 = 0.100 mS)
```

Now watch an audio wave ramp gently upward from silence (`0.000 V → 1.000 V → 2.000 V`) across three movie frames!

### Frame 0 (`t = 0.00 µs` — Silence / Idle)

- Input voltage: **`Vin[0] = 0.000 V`**.
- Capacitor voltage: **`v[0] = 0.000 V`**, capacitor current: **`i[0] = 0.000 mA`**. Everything is peacefully asleep.

### Frame 1 (`t = 20.83 µs` — Wave Rises to `Vin[1] = +1.000 V`)

1. **Read the sticky note from Frame 0:**
   `I_hist = (2.112 mS × 0.000 V) + 0.000 mA = 0.000 mA`.
2. **Circuit right now is literally TWO plain resistors in series:** `10,000 Ω` on top, `R_eq = 473.5 Ω` on bottom!
   ```text
   Total resistance  =  10,000 + 473.5  =  10,473.5 Ω
   Cap voltage v[1]  =  1.000 V × (473.5 ÷ 10,473.5)  =  0.0452 V  (45.2 mV!)
   Cap current i[1]  =  (1.000 V − 0.0452 V) ÷ 10,000 Ω  =  0.0955 mA  (95.5 µA!)
   ```
   *(Check against exact college calculus: true voltage is **`45.9 mV`** — our 2-line arithmetic landed within **`0.7 mV`**!!)*

### Frame 2 (`t = 41.67 µs` — Wave Keeps Rising to `Vin[2] = +2.000 V`)

1. **Write the fresh sticky note using Frame 1's voltage & current:**
   ```text
   I_hist  =  (G_eq × v[1]) + i[1]
           =  (2.112 mS × 0.0452 V) + 0.0955 mA
           =  0.0955 mA + 0.0955 mA  =  0.1910 mA!
   ```
2. **Balance currents at the capacitor node (current entering from `10 kΩ` = current leaving into `G_eq` minus `I_hist`):**
   ```text
   0.100 × (2.000 − v[2])  =  2.112 × v[2] − 0.1910
   0.2000 − 0.100·v[2]     =  2.112·v[2] − 0.1910
   0.2000 + 0.1910         =  (2.112 + 0.100) × v[2]
   0.3910                  =  2.212 × v[2]
   v[2]  =  0.3910 ÷ 2.212  =  0.1768 V  (176.8 mV!)
   ```
   *(Check against exact college calculus: true voltage is **`178.0 mV`** — dead-on within **`1.2 mV`**!!)*

### Now Compare What `EULER` Does on the EXACT Same Frame 1 & Frame 2!

`EULER` uses `R_eq = dt ÷ C = 947.0 Ω` (`G_eq = 1.056 mS`) and **forgets `i[n−1]`**:
- **Euler Frame 1:** `1.000 × (947 ÷ 10,947) =` **`86.5 mV`** (nearly **DOUBLE** the true `45.9 mV`!).
- **Euler Frame 2:** `I_hist = 1.056 × 0.0865 = 0.0913 mA` → `(0.200 + 0.0913) ÷ (1.056 + 0.100) =` **`252.0 mV`** (way off from the true `178.0 mV`!).

You just saw with your own eyes why `FIXEDTRAP` rings like a crystal-clear real bell while `EULER` smears treble and kills speaker chime!

---

## 2. Why `PWL` Breakpoints Choked Audio (And How `Wave` Fixed It)

Originally, `wavefile="guitar.wav"` loaded audio into a **Piecewise-Linear
(`PWL`)** table of `48,000` sharp corners per second.

In digital-logic SPICE simulations, sharp `PWL` corners are rare (`10` clock
edges), so SPICE registers a **breakpoint** at every corner:
1. Force the timestep to land *exactly* on the corner.
2. Drop integration accuracy down to **1st-order Backward Euler** right after
   the corner (in case the slope jumped!).
3. Shrink `dt` to a tiny fraction of a sample and ramp back up over 3–4
   extra sub-steps.

Doing that **48,000 times every second** meant SPICE was solving `~168,000`
order-1 steps per second of audio instead of `48,000` clean 2nd-order
Trapezoidal steps!

In `SpiceSharpParser`, `Wave` now implements `IWaveform` directly with **`O(1)`
array indexing (`index = (int)(time * sampleRate)`)** and **zero breakpoints**:
- Adaptive `.TRAN` and `.OPTIONS METHOD=FIXEDTRAP` glide smoothly across the
  audio samples at `1:1` speed — **`6.5×` faster** on WAV re-amping!

---

## 3. Quick Cheat-Sheet: Choosing Your `.TRAN` Method for Audio

| `.OPTIONS METHOD=...` | Companion `G_eq` | Treble / Resonance Accuracy | Best Use Case |
| --- | --- | --- | --- |
| **`METHOD=FIXEDTRAP`** | `2C / dt` *(constant!)* | **Exact 2nd-order** (zero artificial damping) | **Real-time 48–192 kHz audio** & uniform `.WAVE` rendering |
| **`METHOD=TRAP`** *(default)* | `2C / dt(t)` *(varies)* | **Exact 2nd-order** with automatic step shrinking | General analog circuits & mixed sharp pulses |
| **`METHOD=GEAR`** | 2nd-order BDF | L-stable Nyquist damping (tames stiff switch/choke ringing without Euler's treble loss — see [Solver Lab 14](../solver/labs/solver-lab-14-bdf2-l-stability-junior-guide.md)) | Stiff switching supplies, chokes & live `DK-MNA Gear / BDF2` |
| **`METHOD=EULER`** | `C / dt` *(1st-order)* | **Heavy treble roll-off / Q loss** | Fast rough sanity checks only (avoid for HiFi audio!) |

---

## What If I Change a Solver Setting? (4 Concrete Everyday Scenarios & What You Actually Hear)

1. **The Healthy Sweet Spot (`.OPTIONS METHOD=FIXEDTRAP` + `Wave` at `48–96 kHz`):**
   - **What you hear & see:** Crisp cymbals, shimmering Telecaster presence (`peak_ring ≈ 1.77 V` on the `5 kHz` resonator!), zero crackles, and **`6.5×` faster** rendering than old `PWL`!
2. **Classic Mistake #1 — Using `.OPTIONS METHOD=EULER` for Guitar or HiFi Audio:**
   - **What you hear:** Everything sounds **dull, lifeless, and muffled** — as if someone tossed a towel over your amp's tweeter and sucked all the sparkle out of your strings (`peak_ring` plunges from `1.77 V` down to `1.31 V`!).
   - **Why:** Backward Euler drops `i[n−1]` on every frame, injecting huge fake electrical damping at high frequencies.
   - **1-Step Fix:** Change `.OPTIONS METHOD=EULER` to **`.OPTIONS METHOD=FIXEDTRAP`** (or `METHOD=GEAR` for stiff chokes/switches)!
3. **Classic Mistake #2 — Feeding a `.wav` Song Into an Old Breakpoint `PWL` Source Instead of `Wave`:**
   - **What you hear & see:** Real-time guitar playback **stutters, pops, and drops audio frames**, and a 3-minute WAV re-amp takes `6.5×` longer than it should!
   - **Why:** `PWL` plants `48,000` breakpoints per second, forcing SPICE to take `~168,000` degraded order-1 steps per second!
   - **1-Step Fix:** Use `SpiceSharpParser`'s native `wavefile=` / `new Wave(samples, sampleRate)` source so SPICE glides smoothly with **zero breakpoints**!
4. **Classic Mistake #3 — Running `FIXEDTRAP` on a Hard Digital Square Wave or Ideal Switch Without Slight Damping:**
   - **What you see:** Tiny alternating `+ / −` sawtooth zig-zag ripples ("trapezoidal ringing") right behind an instantaneous `0 ns` cliff edge!
   - **Why:** Trapezoidal preserves *all* energy — including artificial Nyquist-frequency bounce from mathematically impossible `0 ns` vertical steps!
   - **1-Step Fix:** Give real switches realistic microsecond rise times (`1u` like in our netlist below!), OR switch to **`.OPTIONS METHOD=GEAR`** (2nd-order BDF2), which gently silences Nyquist zig-zags without dulling audio treble!

---

## 4. Guided Exercises in Interactive Lab 12

Open [tube-realtime-tran-lab.html](../../interactive/tube-realtime-tran-lab.html)
and try these four experiments:

1. **See the resistor inside every capacitor:** Drag `Capacitor C` from `10 nF`
   to `47 nF` at `48 kHz`. Watch `R_eq = dt / (2C)` drop from `1.04 kΩ` to
   `222 Ω`!
2. **Hear `FIXEDTRAP` vs. `EULER`:** Click **Story 3**, then click **🔊 Hear
   FixedTrap Chime** followed by **🔊 Hear Euler (Damped!)**. You will
   immediately hear how 1st-order Euler deadens the bell ring!
3. **Spot the `PWL` traffic jam:** Uncheck **Breakpoint-Free `O(1)` Wave** and
   look at the bottom timeline — three orange sub-step ticks appear inside
   every single audio sample!
4. **Test `96 kHz` (`2×`) Hi-Res:** Click **Story 4** (`96 kHz`). Notice the
   teal discrete dots sit dead-center on the true analog differential equation.

---

## 5. Run It Yourself in C# or SPICE

### SPICE Netlist: `FIXEDTRAP` vs. `EULER` on a `5 kHz` Presence Resonator

```spice
Compare exact FixedTrapezoidal ringing on a 5 kHz presence filter
.OPTIONS METHOD=FIXEDTRAP
VIN in 0 PULSE(0 1 0 1u 1u 5m 10m)
R1 in n1 25
L1 n1 out 50m
C1 out 0 20.26n
.TRAN 20.83u 1m
.MEAS TRAN peak_ring MAX V(out) FROM=50u TO=500u
.END
```

With `METHOD=FIXEDTRAP`, `peak_ring` reaches **`~1.77 V`** (matching the true
underdamped analog overshoot), whereas `METHOD=EULER` artificially crushes the
peak down near `~1.31 V`!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

Here is EVERY single line of that `5 kHz` presence-resonator netlist decoded into plain English:

- **Line 1 (`Compare exact FixedTrapezoidal ringing...`):** The **title line** describing our test (ignored as a component by SPICE).
- **Line 2 (`.OPTIONS METHOD=FIXEDTRAP`):** Tells SPICE to lock into our **Fixed-Timestep Trapezoidal** audio engine (keep `G_eq = 2C/dt` constant, zero fake treble loss!). Try changing `FIXEDTRAP` to `EULER` to watch `peak_ring` collapse from `1.77 V` down to `1.31 V`!
- **Line 3 (`VIN in 0 PULSE(0 1 0 1u 1u 5m 10m)`):** Strikes the filter with a clean **`0 V → 1 V` crisp step** (rising cleanly over `1 µs`, staying at `1 V` for `5 ms`) — just like plucking a tight guitar string or hitting a hi-hat cymbal!
- **Line 4 (`R1 in n1 25`):** A small **`25 Ω` damping resistor** between `in` and `n1`, giving the resonant filter a bright, lively musical ring (high `Q`).
- **Line 5 (`L1 n1 out 50m`):** A **`50 mH` (`0.050 H`) inductor** between `n1` and `out`. Just like a capacitor turns into a resistor + sticky note, `FIXEDTRAP` turns `L1` into a companion resistor `R_eq = 2L / dt` + memory source too!
- **Line 6 (`C1 out 0 20.26n`):** A **`20.26 nF` capacitor** from `out` to ground (`0`). Why such a specific number? Because `f = 1 ÷ (2π × √(50 mH × 20.26 nF))` = **EXACTLY `5,000 Hz` (`5.0 kHz`)** — right in the guitar "presence & chime" band!
- **Line 7 (`.TRAN 20.83u 1m`):** Run a **Transient audio movie** for **`1 millisecond`** using exact **`48 kHz` (`20.83 µs`)** fixed frames (`48` total frames)!
- **Line 8 (`.MEAS TRAN peak_ring MAX V(out) FROM=50u TO=500u`):** Automatically measures the tallest resonant overshoot peak on `V(out)` between `50 µs` and `500 µs` (`~1.77 V` with `FIXEDTRAP` vs. `~1.31 V` with damped `EULER`!).
- **Line 9 (`.END`):** Finishes the netlist.

</details>

### C# Quickstart: Zero-Breakpoint In-Memory `Wave` + `FixedTrapezoidal`

You can feed any `double[]` audio buffer straight into a `VoltageSource` using
`Wave` and step `FixedTrapezoidal` at `48 kHz`:

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharp.Simulations.IntegrationMethods;
using SpiceSharpParser.CustomComponents.Analog;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Waveforms.Wave;

const int sampleRate = 48000;
var drySamples = new double[480]; // 10 ms @ 48 kHz
for (int i = 0; i < drySamples.Length; i++)
    drySamples[i] = 0.25 * Math.Sin(2.0 * Math.PI * 1000.0 * i / sampleRate);

var analog = AnalogSubcircuitLibrary.LoadBuiltIn(); // Uses native C# KorenTriode!
var circuit = new Circuit(
    new VoltageSource("VB", "b", "0", 250.0),
    new VoltageSource("VIN", "in", "0", new Wave(drySamples, sampleRate)),
    new Resistor("RP", "b", "p", 100_000.0),
    new Resistor("RK", "k", "0", 1_500.0),
    new Capacitor("CK", "k", "0", 22e-6));
analog.AddEcc83(circuit, "X1", "p", "in", "k");

var tran = new Transient("tran", new FixedTrapezoidal { Step = 1.0 / sampleRate, StopTime = 0.010 });
var vPlate = new RealVoltageExport(tran, "p");
int steps = 0;
foreach (int _ in tran.Run(circuit, Simulation.Exports))
    steps++;

Console.WriteLine($"Solved {steps} uniform 48 kHz steps; final V(p) = {vPlate.Value:F2} V");
```

---

## 6. Beginner FAQ

- **Why not just use explicit Forward Euler so we don't even need a matrix solve?**
  Tube circuits are **stiff**: tiny `1.6 pF` Miller capacitors (`τ ≈ nanoseconds`)
  live right next to `22 µF` cathode capacitors (`τ ≈ milliseconds`). Explicit
  Forward Euler blows up to infinity unless `dt < 1 nanosecond` (`1,000,000 kHz`!),
  whereas **A-stable `FixedTrapezoidal`** stays rock-solid at `48 kHz`!
- **Does `Wave` still work for `.OP` DC bias before `.TRAN` starts?**
  Yes! At `t = 0` (including standalone `.OP`), `Wave` automatically outputs
  `Samples[0]`, matching SPICE `PWL` `t = 0` bias behavior.

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — how can a capacitor's companion resistor (`R_eq = 473.5 Ω`) stay CONSTANT for the entire song when the music is constantly changing?"**
   Look at the formula: **`R_eq = dt ÷ (2 × C)`**! Notice that **voltage (`v`) and current (`i`) do NOT appear anywhere in `R_eq`!** Because `C` (`22 nF`) never changes and `FIXEDTRAP` keeps `dt` (`20.83 µs`) locked at `48 kHz`, `R_eq` stays `473.5 Ω` forever! All the changing music lives inside the sticky note **`I_hist`** (which takes just 1 multiply + 1 add to update each frame!).
2. **"Why is keeping `G_eq` constant such a HUGE speed win for real-time audio?"**
   Because every linear part of your circuit (`RP`, `RK`, tone stack, coupling caps, cathode caps!) enters SPICE's circuit matrix with **100% frozen numbers**! Instead of rebuilding and re-solving the entire linear network from scratch `48,000` times per second, `SpiceSharpParser` can pre-factor the linear matrix ONCE (which even powers Lab 16's ultra-fast Schur/DK-MNA engine!).
3. **"Does an inductor (`L`, like an output transformer or choke!) also have a companion model?"**
   **YES!** Because an inductor obeys `v = L · dI/dt`, `FIXEDTRAP` turns every inductor into a plain constant resistor **`R_eq = 2 × L ÷ dt`** (conductance `G_eq = dt ÷ (2 × L)`) plus a 1-frame sticky-note history source! Zero calculus for inductors too!
4. **"If `48 kHz` is already twice human hearing (`20 kHz`), why does Interactive Lab 12 let me try `96 kHz` (`2×`)?"**
   Two awesome reasons! First, halving `dt` (`20.83 µs → 10.42 µs`) cuts Trapezoidal frequency warping near `10–20 kHz` by **`4×`**, making high treble even truer to real analog! Second, nonlinear tube distortion generates harmonics above `24 kHz` that would bounce back as digital **aliasing** at `48 kHz` unless you oversample (`96 kHz` or `192 kHz` — you'll explore this in Lab 15!).
5. **"In the `5 kHz` resonator netlist, why did a `1.0 V` input step overshoot UP TO `1.77 V`? Where did the extra `0.77 V` come from?!"**
   Think of pushing a child on a playground swing or bouncing a heavy weight on a spring! Energy rushes through inductor `L1` (momentum!), keeps pouring into capacitor `C1` even after `C1` reaches `1.0 V`, and swings right up to **`1.77 V`** before bouncing back and settling at `1.0 V`! That lively springy bounce is literally what creates musical resonance and bright guitar presence!
6. **"Why did `Wave` say `O(1)` array indexing? What does `O(1)` even mean?"**
   In programming, `O(N)` means *"the bigger the file (`N` samples), the slower it takes to find your spot"* (like scrolling through a giant list). **`O(1)`** means **"ALWAYS ONE INSTANT STEP!"** Whether your guitar recording is `1` second long or `3` hours long, computing `index = (int)(time * 48000)` jumps straight to the exact sample in `1` nanosecond!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Guess each answer before reading the solution!

1. **Puzzle 1:** At `48 kHz` (`dt = 20.83 µs`), a `22 nF` capacitor had `R_eq = 473.5 Ω`. If you **DOUBLE** the sample rate to **`96 kHz`** (`dt = 10.42 µs` — half as big!), does `R_eq = dt ÷ (2C)` become **HALF as big (`236.8 Ω`)** or **TWICE as big (`947 Ω`)**?
   - *Answer:* **HALF as big (`236.8 Ω`)!** Shorter `dt` means the capacitor resists sudden voltage changes twice as strongly during that tiny slice, so its companion resistor is half the Ohms (twice the conductance `G_eq`).
2. **Puzzle 2:** You simulate a bright Fender Twin presence circuit and complain that your `5 kHz` sparkle sounds weirdly dull and muffled (`peak_ring = 1.31 V` instead of `1.77 V`). Which `.OPTIONS METHOD=` line did you accidentally leave in your netlist?
   - *Answer:* **`.OPTIONS METHOD=EULER`!** Switch it to **`.OPTIONS METHOD=FIXEDTRAP`** and the crisp `1.77 V` chime returns instantly!
3. **Puzzle 3:** Why did loading a `48 kHz` `.wav` file through a classic `PWL` table run `6.5×` slower than `Wave`?
   - *Answer:* Because `PWL` treated every single one of the `48,000` samples/sec as a sharp **breakpoint (stop sign)**, forcing SPICE to drop to 1st-order Euler and take `~3.5×` extra sub-steps per sample (`~168,000` steps/sec)!
4. **Puzzle 4:** What are the **two** pieces of memory inside `FIXEDTRAP`'s sticky note `I_hist = G_eq·v[n−1] + i[n−1]`?
   - *Answer:* Last frame's **voltage `v[n−1]`** AND last frame's **current `i[n−1]`**! Keeping BOTH is the exact reason `FIXEDTRAP` achieves 2nd-order HiFi accuracy without dulling treble.
