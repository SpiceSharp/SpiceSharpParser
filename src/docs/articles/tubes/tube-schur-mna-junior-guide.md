# Lab 16 Guide: The Schur-Complement Trick — Shrinking a 30-Node Amp into a `2×2` Tube Puzzle

[Open Interactive Lab 16](../../interactive/tube-schur-mna-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 15: Aliasing & Oversampling](tube-aliasing-oversampling-junior-guide.md) · [Lab 17: Ultra-Linear & SRPP →](tube-ultralinear-srpp-junior-guide.md)

**Look inside a multi-stage guitar or HiFi amplifier netlist:**
It might have `25` resistors and potentiometers, `10` coupling and tone-stack
capacitors, `2` power-supply rails, an output transformer, **and `1` to `4`
vacuum tubes**.

In a traditional SPICE `.TRAN` loop, on *every single Newton-Raphson guess* of
*every single audio sample* (`~150,000` times per second!), SPICE re-clears,
re-stamps, and LU-factorizes the **entire `34 × 34` circuit matrix** — even
though `90%` of the circuit (all resistors, pots, and `G = 2C/dt` companion
conductances!) **didn't change at all**!

This guide explains the **Schur-Complement / Discrete K-Method MNA Reduction**
(implemented in [FastKorenMnaTranSolver.cs](../../../../samples/tube-audio-studio/FastKorenMnaTranSolver.cs))
that shrinks an entire amplifier down to its **nonlinear tube ports** — running
exact `FixedTrapezoidal`, `Gear / BDF2`, and `FixedEuler` SPICE `.TRAN` at
**`1.7%–12.4%` CPU** (up to `~30%` on 5-tube amps) with **`~6 µs` glitch-free
live knob, switch, and Variac B+ rail updates**!

> **Try turning live MNA knobs!** Open the offline
> [Lab 16 Interactive Playground](../../interactive/tube-schur-mna-lab.html) to
> switch between `14×14 → 2×2` and `34×34 → 10×10` amps and watch `Z_pp`
> re-project instantly!

---

## If You're Still Confused, Start With These Six Sentences

1. **SPICE builds a matrix equation for every node in the circuit (`MNA`).**
   At each Newton iteration, the solver needs the voltages that satisfy
   Kirchhoff's laws everywhere.
2. **Most of a tube amp is linear, but the tubes are nonlinear.** Resistors,
   capacitors, inductors, and sources form a large linear block; only the tube
   pins need Newton linearization each iteration.
3. **The Schur complement eliminates the big linear block algebraically.** It
   pre-factors the linear matrix once, then expresses all internal node
   voltages as functions of the small set of tube-port voltages.
4. **Each Newton step only solves the tiny nonlinear port system** (for example
   a `2×2` system for one triode) and reconstructs whatever internal voltages
   are needed. The answer is algebraically exact, not an approximation.
5. **The payoff is speed for large amps.** A `30`-node amplifier can collapse
   to a `2×2` tube puzzle, cutting repeated linear solves and enabling live
   `48 kHz` audio CPU loads of only a few percent.
6. **The tradeoff is setup and port count.** Factoring the linear block and
   building the Schur complement takes work; if nearly every node is nonlinear,
   the reduction is smaller. For small circuits the overhead may not be worth
   it.

### What This Lab Is NOT

- **Not "deleting components."** All the linear components are still in the
  math; their effect is compressed into an equivalent port matrix, not thrown
  away.
- **Not an approximation or a simplified tube model.** The Schur complement is
  exact linear algebra; it changes the order of computation, not the equations
  being solved.
- **Not "`2×2` means the amp only has two nodes."** The amp still has dozens of
  internal nodes; the solver just avoids solving them repeatedly during Newton
  iterations.
- **Not only for audio.** The same technique applies to any circuit with a
  large linear network and a few nonlinear devices.
- **Not always faster for tiny circuits.** If the overhead of factorization
  dominates, a direct small-matrix solve can be simpler and just as fast.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Does the phrase **"Schur-Complement Discrete K-Method MNA Reduction"** sound
like something out of a rocket-science PhD exam? Take a deep breath — the
actual idea is something you already do every single time you **pack a backpack
or split a restaurant bill**!

Imagine you run a busy smoothie shop with `34` stations: `30` boring,
unchanging stations (measuring cups, ice scoop, sink, napkins, cups — they
always follow simple straight-line rules) and **just `2` tricky, unpredictable
blenders** (our vacuum tubes, whose behavior curves and saturates depending on
how much fruit you shove in!).

Now compare two ways of serving `48,000` smoothies per second:

- **The Old Way (Standard SPICE):** Every single time a customer asks for a
  smoothie, you tear down ALL `34` stations, re-measure every shelf, re-wire
  every pipe, and re-calculate the entire shop floor from scratch — **three
  times per smoothie (`144,000` full shop rebuilds per second!)** — just to
  figure out what those `2` blenders are doing! Your CPU sweats buckets and
  your live guitar audio stutters and clicks!
- **The Schur-Complement Trick:** Before you open the doors at 9:00 AM, you sit
  down **once** and mathematically summarize ALL `30` boring, unchanging
  stations into **one single tiny cheat sheet** taped right onto the `2`
  blenders! That cheat sheet simply tells each blender: *"Given today's input
  fruit and what's left over from a millisecond ago, here is the exact pushback
  you will feel from the rest of the shop."*
- Now, when the rush hits (`48,000` times every second), you **never touch the
  `30` boring stations at all!** You only solve a tiny **`2`-blender puzzle**
  — and then one quick line of multiplication tells you the exact output of the
  whole shop!

**Best part of all?** This is **NOT a blurry shortcut or fake approximation!**
It is pure algebra — like simplifying `(5 + 3 + 2 + 10) + x` into `20 + x`
before plugging in `x`! You get the **exact same voltage to 10+ decimal
places** (`89–126 dB` identical to full SPICE!), except it runs **`40×` to
`300×` faster** — so you can play a real, live, zero-latency tube guitar amp on
an ordinary laptop using **`1.7%` CPU**!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every scary math letter in this guide has a completely plain, friendly job:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`MNA`** | **Modified Nodal Analysis** — SPICE's standard grid of equations (a giant spreadsheet) that finds the voltage at every wire in a circuit. | A big Sudoku grid where every wire voltage must obey Ohm's Law. |
| **`N`** (Full Matrix Size) | Total number of wires/unknowns in the whole amplifier (e.g., `N = 14` for a 1-tube preamp, `N = 34` for a big `KT88` amp). | Total number of rooms in a hotel. |
| **`M`** (Port Count) | Total number of **nonlinear tube ports** (`2` per triode, `3` per pentode). Tiny! (`M = 2` to `10`). | Only the `2` VIP rooms whose guests keep changing their minds! |
| **`A` and `A⁻¹`** | `A` is the frozen matrix of all linear resistors & capacitor conductances; `A⁻¹` ("A inverse") is the pre-solved cheat sheet computed ONCE. | Pre-chopping all vegetables before dinner service starts. |
| **`G = 2C / dt`** | A capacitor's "fake resistor" conductance when time steps are locked to fixed `dt` (`FIXEDTRAP`). Because `C` and `dt` don't change, `G` never changes! | Freezing a spring's stiffness because you always check it every exact millisecond. |
| **`s_cap[n]`** | **Capacitor history memory** — the leftover charge/current remembered from the previous audio sample (`n − 1`). | How full a water bucket already was one millisecond ago. |
| **`v0`** | **Open-circuit Thévenin port voltage** — what voltage the rest of the amp would put on the tube pins if you temporarily unplugged the tube. | Water pressure at a closed faucet before you open the valve. |
| **`Z_pp`** | **Port driving-point impedance matrix** (`M × M`) — how much voltage sags at the tube pins for each milliamp the tube draws. | How stiff the pipe resistance feels behind that faucet. |
| **`F(v) = 0`** | The tiny `M × M` nonlinear balance puzzle: "tube pin voltage `v` must equal open-circuit `v0` minus voltage drop `Z_pp × i_tube(v)`." | Adjusting a seesaw until both sides balance dead level! |
| **Newton-Raphson** | A smart "guess, check slope, improve guess" loop that solves curved tube equations in `2–4` rapid hops. | Zeroing in on a hot/cold shower handle in 3 quick tweaks. |
| **`O(N³)` vs. `O(M³)`** | How fast matrix-solving work grows (cubed!). Shrinking `14` to `2` cuts work from `14³ = 2,744` down to `2³ = 8` (**`343×` less work!**). | Sorting `2` cards instead of `14` stacks of cards. |
| **`stackalloc` / Zero GC** | Storing tiny `2×2` or `6×6` arrays directly on the CPU's scratchpad ("stack") instead of asking .NET for new memory — so the Garbage Collector never hiccups live audio! | Writing a phone number on a sticky note instead of filing a folder in a warehouse. |
| **Variac (`SetGlobalRailScale`)** | Turning the wall voltage (`B+` rail) from `50%` (brownout sag) to `115%` — simply scales `v_dc` without erasing any capacitor charge! | Dimming the main house dimmer switch smoothly without unplugging the lamps. |

</details>

---

## Visual Summary: How to Read the Schur-Complement Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Schur matrix diagram](../../figures/tube-lab-schur-mna-diagram.svg) | A `30`-node amplifier matrix split into a pre-factored linear block and a `2×2` nonlinear tube port | Follow the blocks: the large top-left block contains all linear nodes; the small bottom-right block contains the nonlinear tube port; the off-diagonal blocks are the coupling. The Schur complement folds the large block into an equivalent small port matrix. |
| [Matrix size and CPU plot](../../figures/tube-lab-schur-mna-plot.svg) | Left: full MNA matrix size `N` versus reduced nonlinear port count `M` across five amplifiers. Right: live `48 kHz` CPU load bars (`1.7%–12.4%`) | Left: compare the tall `N` bars with the tiny `M` bars — that is the solving work avoided each iteration. Right: lower CPU percentage means more headroom for real-time audio; the bars show all tested amps staying well below 100%. |

**How to read the size comparison:** `N` is the number of full circuit
unknowns; `M` is the number of nonlinear port unknowns after elimination. The
gap between them is the linear work that gets precomputed once instead of
re-solved every Newton iteration. **How to read the CPU plot:** read percentage
vertically; `100%` would mean one core completely busy, so `1.7%–12.4%` leaves
plenty of CPU for other audio tasks and shows why exact reduction makes live
simulation practical.

---

## 1. The Thévenin Black-Box Analogy

Remember **Thévenin's Theorem** from Circuit 101?
*Any tangle of linear resistors and sources connected to two wires behaves
identically to **one open-circuit voltage `V₀` in series with one resistance
`Z`**!*

Now look at an `ECC83` preamp stage at fixed timestep `dt` (`METHOD=FIXEDTRAP`):
- Every resistor (`RP`, `RK`, `RG`, tone stack) is linear.
- Every capacitor (`CK`, `CC`, `CGK`, `CGP`, `CPK`) is **also** a constant
  linear resistor `G = 2C / dt` plus a known history current `s[n]` from the
  previous sample!
- **The ONLY nonlinear physics in the entire amplifier lives across the tube's
  2 port voltages:**
  - Port 1: Grid-to-Cathode voltage `Vgk` (draws nonlinear `Ig(Vgk)`)
  - Port 2: Plate-to-Cathode voltage `Vpk` (draws nonlinear `Ip(Vgk, Vpk)`)

So before audio streaming starts, we factorize the big `N × N` linear MNA
matrix **`A`** **just ONCE** and project `A⁻¹` onto those `M` tube ports (`M = 2`
for one triode, `M = 3` for one pentode):

```text
1. Open-circuit port voltages for this audio sample:
     v0   =   v_dc  +  k_vin * Vin[n]  +  Z_hist * s_cap[n]

2. Tiny M x M nonlinear Newton-Raphson puzzle (solved on the CPU stack!):
     F(v) =   v  -  v0  +  Z_pp * i_tube(v)   =   0

3. Exact output sample & next capacitor memories:
     V(out)    =  v_out_dc  +  k_out * Vin[n]  +  z_out_hist * s_cap[n]  -  z_out_port * i_tube(v)
     v_cap[n]  =  v_cap_dc  +  k_cap * Vin[n]  +  Z_cap_hist * s_cap[n]  -  Z_cap_port * i_tube(v)
```

**Notice three mind-blowing things about those three lines:**
1. **Zero approximations!** Algebraically, solving `F(v) = 0` on the `M` ports
   gives the **exact same node voltages and capacitor charges** as solving the
   full `N × N` SPICE MNA matrix (`89–126 dB` SNR match against generic
   `SpiceSharp` `FixedTrapezoidal`!).
2. **`O(M³)` instead of `O(N³)`:** Shrinking a `14 × 14` single-triode amp to
   `2 × 2` turns a `14×14` sparse LU solve into a **4-number `2×2` formula** —
   running at **`57.7×` real-time (`1.7%` CPU @ `48 kHz`)**!
3. **Zero heap allocations (`stackalloc`):** Because `M ≤ 12`, every vector and
   Jacobian lives on the CPU stack in L1 cache — the .NET Garbage Collector
   never pauses your live WASAPI audio stream!

> **Everyday Intuition — Pre-Chopping Ingredients Before the Dinner Rush!**
> Why is a restaurant chef able to plate a gourmet meal in 2 minutes instead of 2 hours? Because they **pre-chopped all the unchanging vegetables once at 4 PM** — during the rush they only sear the steak!
> * In a `34`-node guitar amp, `90%` of the circuit (all `25` resistors and `10` fixed-step capacitor conductances `G = 2C/dt`) **never changes** while you play!
> * Schur-complement reduction "pre-chops" all `34` linear nodes into one compact matrix **once before audio starts** — leaving only a tiny **`2×2` or `6×6` tube puzzle** to solve at `48,000` times per second (`1.7%` CPU, **zero approximation**!). And twisting a Gain or Tone knob mid-note re-chops in just **`6 microseconds`** — completely glitch-free!

![Lab 16 plot comparing full MNA matrix size N against reduced nonlinear tube port count M across five amplifiers on the left, and showing 1.7% to 12.4% live 48 kHz CPU load on the right.](../../figures/tube-lab-schur-mna-plot.svg)

![Lab 16 matrix diagram showing Schur-complement reduction collapsing a 30-node amplifier matrix into a pre-factored linear block plus a 2x2 tube port.](../../figures/tube-lab-schur-mna-diagram.svg)

---

## 2. What Happens When You Turn a Guitar Knob (or Variac!) Mid-Note?

What if you twist the **Gain**, **Treble**, or **⚡ Variac (`50%–115%` B+)**
knob while holding a ringing guitar chord?
- Changing a potentiometer changes **2 conductance entries** in the linear
  matrix `A` (and sweeping the Variac scales the fixed DC rail entries in
  `v_dc` via `SetGlobalRailScale`) — it does **not** erase the charge
  `v_cap[n − 1]` stored on any capacitor!
- On the audio thread, re-computing `A⁻¹` for a `28 × 28` circuit in
  pre-allocated arrays takes **`~6 microseconds`** (less than a third of *one*
  `48 kHz` audio sample!) while ramping targets smoothly across short sub-steps
  and keeping every coupling and cathode capacitor's voltage `100%` intact —
  **zero clicks, zero pops, zero latency**!

---

## Slow-Motion Freeze-Frame: Follow ONE Audio Sample Inside the `2×2` Solver!

Let's freeze the `48 kHz` clock (`dt = 20.83 µs`) and watch **how the Schur
solver solves a real `ECC83` stage** (like Stage 1 of the netlist below: `B+ =
280 V`, `RP1 = 100 kΩ`, `RK1 = 1.5 kΩ`, `CK1 = 2.2 µF`) — using tiny,
kitchen-table arithmetic!

### Before Audio Starts (Done JUST ONCE at Startup — `0%` Ongoing CPU!)
1. SPICE converts every capacitor into its fixed-step `FIXEDTRAP` equivalent
   conductance `G = 2 × C ÷ dt`:
   ```text
   CK1 = 2.2 µF (0.0000022 F),   dt = 20.833 µs (0.000020833 s)
   G_CK1  =  (2 × 0.0000022) ÷ 0.000020833  =  0.2112 Siemens   (acts like a 4.73 Ω resistor!)

   CC1 = 22 nF (0.000000022 F),  dt = 20.833 µs
   G_CC1  =  (2 × 0.000000022) ÷ 0.000020833  =  0.002112 Siemens (acts like a 473.5 Ω resistor!)
   ```
2. Because `RP1`, `RK1`, `G_CK1`, and `G_CC1` **never change** during your
   guitar solo, the solver builds the `14 × 14` matrix `A` **once**, inverts it
   **once**, and extracts the tiny `2 × 2` Thévenin cheat sheet (`v_dc`,
   `k_vin`, `Z_hist`, `Z_pp`) for the single `ECC83`'s two ports: `(G, K)` and
   `(P, K)`!

### Frame A — Silence / Idle (`Vin[n] = 0.00 V`)
Suppose our pre-computed cheat sheet reports the open-circuit port voltages
(with `CK1` holding cathode `K` steady near `+1.50 V` and `RP1 = 100 kΩ`
connecting plate `P` up to `280 V`):
```text
Open-circuit port voltages (if tube were unplugged):
  v0_gk  =  0.00 V - 1.50 V   =  -1.50 V
  v0_pk  =  280.0 V - 1.50 V  =  278.5 V    (with Z_pp plate pull-down ≈ 100 kΩ)

Now plug the ECC83 tube back in! At Vgk = -1.50 V, the tube draws:
  Ig = 0.00 mA    (grid is negative, so zero grid current!)
  Ip = 1.10 mA    (0.00110 Amps flowing down through RP1 = 100,000 Ω)

Check the 2x2 balance equation  v = v0 - Z_pp × i_tube:
  Vgk  =  -1.50 V  -  0.00 V                      =  -1.50 V
  Vpk  =  278.5 V  -  (100,000 Ω × 0.00110 A)     =  278.5 V - 110.0 V  =  168.5 V!

Check residual F(v) = v - v0 + Z_pp × i:
  168.5 - 278.5 + 110.0 = 0.0 V   -->  EXACT BALANCE! Zero matrix LU needed!
```

### Frame B — Positive Guitar Wave Peak (`Vin[n] = +0.25 V`)
Your guitar string pushes `+0.25 V` onto `in`. Notice we do **NOT** touch the
`14 × 14` circuit matrix!
```text
Step 1 (Update v0 in 1 line of arithmetic!):
  v0_gk  =  -1.50 V  +  (+0.25 V)  =  -1.25 V    (grid is less negative -> tube opens wider!)
  v0_pk  =  278.5 V                               (unchanged open-circuit supply!)

Step 2 (Tiny 2x2 Newton Guess #1 on the CPU stack):
  At Vgk = -1.25 V (and old Vpk = 168.5 V), the ECC83 curve wants Ip ≈ 1.30 mA.
  Pull-down voltage across 100 kΩ:  100,000 × 0.00130 = 130.0 V
  Predicted Vpk = 278.5 - 130.0 = 148.5 V.

Step 3 (Tiny 2x2 Newton Guess #2 — refine for lower plate voltage!):
  Because Vpk dropped from 168.5 V down to 148.5 V, the tube pulls slightly less: Ip = 1.24 mA.
  Pull-down voltage:  100,000 × 0.00124 = 124.0 V
  New Vpk = 278.5 - 124.0 = 154.5 V!
  Error F(v) < 0.00001 V  -->  CONVERGED in 2 tiny 2x2 hops (~0.3 microseconds total!)

Step 4 (Read out the exact audio sample!):
  Plate moved from 168.5 V down to 154.5 V  -->  a -14.0 V swing for +0.25 V in (~56x inverted gain!)
  Then 1 quick multiply updates CK1 and CC1's memory s_cap[n+1] for the next sample!
```

### Frame C — Negative Guitar Wave Valley (`Vin[n] = −0.25 V`)
Now the string swings to `−0.25 V`:
```text
Step 1:  v0_gk = -1.50 V + (-0.25 V) = -1.75 V   (grid is more negative -> tube squeezes shut!)
Step 2:  Tube current shrinks from 1.10 mA down to 0.96 mA.
Step 3:  Pull-down across 100 kΩ:  100,000 × 0.00096 = 96.0 V
         Vpk = 278.5 V - 96.0 V = 182.5 V!
Step 4:  Plate swung UP by +14.0 V (from 168.5 V to 182.5 V) — smooth, exact, 1.7% CPU!
```

Look at the work savings side by side:
- **Full `14×14` SPICE matrix solve:** `14 × 14 × 14 = 2,744` operations per
  Newton guess!
- **Schur `2×2` tube port solve:** `2 × 2 × 2 = 8` operations per Newton guess
  — **`343×` less matrix crunching**, giving the **exact same `154.5 V` and
  `182.5 V`!**

---

## What If I Change Something? (3 Concrete Everyday Scenarios & What You Actually Hear/See)

### Scenario 1 — The Healthy Sweet Spot: Schur `DK-MNA` with Pre-Allocated `stackalloc`
- **What's happening:** A `28`-node, `3`-tube guitar amp collapses into a tiny
  `6 × 6` stack-allocated Newton problem running at `48 kHz` (`~10–11%` CPU) or
  `96 kHz` (`~19%` CPU).
- **What you actually hear & feel:** Instantaneous guitar-pick response
  (zero perceptible latency!), smooth knob turning with zero crackles, and
  identical harmonic warmth (`89–126 dB` match) to a full offline SPICE batch
  run!

### Scenario 2 — Beginner Mistake #1: Re-Solving the Full `34 × 34` Matrix with Heap Allocations Every Sample
- **What goes wrong:** You write a naive real-time SPICE loop that creates `new
  double[34, 34]` arrays inside the audio callback and runs full sparse LU on
  all `34` nodes `3` times per sample (`144,000` times/sec).
- **What you actually hear:** Even if average CPU looks like `60%`, every few
  seconds the .NET Garbage Collector freezes the audio thread for `5–15 ms` to
  clean up millions of discarded arrays — producing loud, ugly **buffer-underrun
  clicks, pops, and robotic stutter-buzzes** right in the middle of your chord!
- **The 1-step fix:** Pre-factor the static linear matrix `A` once via Schur
  reduction, keep `M ≤ 12` Newton scratch vectors on the CPU stack with
  `stackalloc`, and reuse pre-allocated arrays for `s_cap` so the audio callback
  allocates **zero bytes** per sample!

### Scenario 3 — Beginner Mistake #2: Resetting `v_cap` to Zero When the User Turns a Tone or Gain Knob!
- **What goes wrong:** The user twists the **Gain** or **Treble** knob while
  holding a note. Your code re-factors `A` for the new pot resistance — *and
  accidentally resets all capacitor voltages `v_cap[n]` back to `0 V`* (as if
  restarting the amp from cold!).
- **What you actually hear:** A massive, speaker-rattling **`THUMP-POP!`**
  followed by a `0.5`-second fade-in ("motorboating") every time you barely
  nudge a knob — because coupling cap `CC1` was sitting at `+168 V` DC and
  suddenly snapped to `0 V`!
- **The 1-step fix:** Only re-project `A⁻¹` (`~6 µs`!) while keeping the
  existing `v_cap[n − 1]` and `s_cap` state vector **100% untouched** (and
  ramping the pot across short sub-steps). The DC charge on `CC1` stays pinned
  smoothly at `+168 V`, so turning Gain or Variac mid-chord is **silky silent**!

---

## 3. Guided Exercises in Interactive Lab 16

Open [tube-schur-mna-lab.html](../../interactive/tube-schur-mna-lab.html) and try
these three experiments:

1. **Compare `N × N` vs. `M × M` across real amps:** Click through **1. `ECC83`
   Clean (`14×14 → 2×2`)**, **2. Tweed Champ (`22×22 → 5×5`)**, **3. 3-Tube
   Guitar Crunch (`28×28 → 6×6`)**, and **4. `KT88` Ultra-Linear
   (`34×34 → 10×10`)**.
2. **Twist live knobs:** Drag **Preamp Gain** and **FMV Treble** back and forth.
   Watch the orange potentiometer cells flash inside `A` and re-project the
   exact driving-point impedance matrix `Z_pp` in real time!
3. **Check the waveform overlay:** Notice how the Schur-reduced output trace
   sits dead-center inside the generic `SpiceSharp` `FixedTrapezoidal` reference
   halo (`89–126 dB` equivalence).

---

## 4. Run a Multi-Tube `.TRAN` Benchmark in SPICE

Every circuit accelerated by Schur reduction starts from a standard, valid
`SpiceSharpParser` netlist using `.OPTIONS METHOD=FIXEDTRAP`:

```spice
Two-stage ECC83 preamp with FMV tone stack in FixedTrapezoidal .TRAN
.INCLUDE "standard-analog.lib"
.OPTIONS METHOD=FIXEDTRAP
VB b 0 280
VIN in 0 SIN(0 0.25 440)
RIN in g1 10k
RG1 g1 0 1MEG
RP1 b p1 100k
RK1 k1 0 1.5k
CK1 k1 0 2.2u
X1 p1 g1 k1 ECC83
CC1 p1 g2 22n
RGAIN g2 0 220k
RP2 b p2 100k
RK2 k2 0 1.5k
CK2 k2 0 22u
X2 p2 g2 k2 ECC83
COUT p2 out 47n
RLOAD out 0 470k
.TRAN 20.83u 6m
.MEAS TRAN out_pp PP V(out) FROM=2m TO=6m
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

Here is every single wire and part in that 2-tube benchmark netlist — plus a
note showing whether it lives in the **frozen linear matrix `A`** or the **tiny
`4 × 4` nonlinear tube block (`2` triodes × `2` ports = `4` ports!)**:

| Line | SPICE Code | Plain-English Translation & Where Schur Puts It |
| :---: | :--- | :--- |
| **1** | `Two-stage ECC83 preamp...` | **Title line** (the circuit's name tag). |
| **2** | `.INCLUDE "standard-analog.lib"` | **Loads the `ECC83` tube model** from the standard library. |
| **3** | `.OPTIONS METHOD=FIXEDTRAP` | **Locks a constant timestep `dt`!** This is what freezes every capacitor's conductance `G = 2C/dt` inside `A`! |
| **4** | `VB b 0 280` | **`+280 V` DC `B+` power rail** between wire `b` and ground `0` → baked into constant `v_dc`! |
| **5** | `VIN in 0 SIN(0 0.25 440)` | **A `440 Hz` musical "A" guitar note** (`±0.25 V` peak) → enters via pre-computed multiplier `k_vin`! |
| **6** | `RIN in g1 10k` | **`10 kΩ` input grid stopper** between guitar input `in` and Stage 1 grid `g1` → frozen inside linear matrix `A`. |
| **7** | `RG1 g1 0 1MEG` | **`1 MΩ` grid leak resistor** keeping Stage 1 grid `g1` referenced to `0 V` DC → frozen inside `A`. |
| **8** | `RP1 b p1 100k` | **Stage 1 plate load (`100 kΩ`)** from `+280 V` (`b`) to Stage 1 plate `p1` → frozen inside `A`. |
| **9** | `RK1 k1 0 1.5k` | **Stage 1 cathode resistor (`1.5 kΩ`)** from cathode `k1` to ground → frozen inside `A`. |
| **10** | `CK1 k1 0 2.2u` | **Stage 1 cathode bypass cap (`2.2 µF`)** → conductance `G = 0.211 S` frozen in `A`, charge tracked in `s_cap`! |
| **11** | `X1 p1 g1 k1 ECC83` | **Tube #1 (`ECC83`)** — contributes **Ports 1 & 2** `(g1−k1)` and `(p1−k1)` to the tiny nonlinear `4×4` puzzle! |
| **12** | `CC1 p1 g2 22n` | **Coupling cap (`22 nF`)** blocking `+168 V` DC from Stage 1 plate `p1` while passing AC music to Stage 2 grid `g2` → frozen `G` in `A` + memory in `s_cap`. |
| **13** | `RGAIN g2 0 220k` | **Stage 2 gain/grid load (`220 kΩ`)** from `g2` to ground → frozen inside `A` (twist this knob and `A⁻¹` updates in `~6 µs`!). |
| **14** | `RP2 b p2 100k` | **Stage 2 plate load (`100 kΩ`)** from `+280 V` to Stage 2 plate `p2` → frozen inside `A`. |
| **15** | `RK2 k2 0 1.5k` | **Stage 2 cathode resistor (`1.5 kΩ`)** → frozen inside `A`. |
| **16** | `CK2 k2 0 22u` | **Stage 2 full-bass bypass cap (`22 µF`)** → frozen `G = 2.11 S` in `A` + memory in `s_cap`. |
| **17** | `X2 p2 g2 k2 ECC83` | **Tube #2 (`ECC83`)** — contributes **Ports 3 & 4** `(g2−k2)` and `(p2−k2)` to the tiny nonlinear `4×4` puzzle! |
| **18** | `COUT p2 out 47n` | **Output coupling cap (`47 nF`)** blocking DC while delivering AC audio to `out` → frozen `G` in `A` + memory in `s_cap`. |
| **19** | `RLOAD out 0 470k` | **Next-stage load (`470 kΩ`)** representing the power amp or audio interface input → frozen inside `A`. |
| **20** | `.TRAN 20.83u 6m` | **Run `48 kHz` audio (`20.83 µs` per step)** for `6 milliseconds` (`~288` audio samples). |
| **21** | `.MEAS TRAN out_pp PP V(out) FROM=2m TO=6m` | **Measure clean output peak-to-peak swing** on `out` after the first `2 ms` settle. |
| **22** | `.END` | **End of circuit.** |

</details>

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. How many ports does each tube add to `M`?**
  - Every **Triode** (`ECC83`, `ECC82`, `ECC88`, `6SN7GT`, `12BH7A`, `300B`) adds
    **`2` ports**: `(G, K)` and `(P, K)`.
  - Every **Pentode / Beam Tetrode** (`EL84`, `EL34`, `6V6GT`, `6L6GC`, `KT88`)
    adds **`3` ports**: `(G1, K)`, `(G2, K)`, and `(P, K)`.
- **2. Does Schur reduction still include `CGK`, `CGP` (Miller), and `CPK` tube capacitances?**
  **Yes, 100%!** Those three linear inter-electrode capacitances are stamped
  right into the linear matrix `A` (and `Z_hist`), so high-frequency Miller
  roll-off and grid-plate feedthrough are completely exact.
- **3. Wait — why does Schur reduction require `METHOD=FIXEDTRAP` (or `FIXEDB2` / `FIXEDEULER`) instead of normal variable-step SPICE?**
  Look at the capacitor formula: **`G = 2C / dt`**. If `dt` changed size on
  every single step (variable-step SPICE), then `G` would change on every
  single step — forcing us to re-invert the big `N × N` matrix `A` every
  step and losing our speed miracle! Locking `dt` to a fixed audio clock
  (`20.83 µs` at `48 kHz`, `10.42 µs` at `96 kHz`, or `5.21 µs` at `192 kHz`)
  freezes `G` solid so `A⁻¹` stays valid for millions of samples in a row!
- **4. Does "Shrinking `34 × 34` to `10 × 10`" mean you threw away `24` wires of the circuit?**
  **Not a single wire was thrown away!** Every single resistor, capacitor,
  tone-stack pot, and transformer winding is mathematically folded into `v_dc`,
  `k_vin`, `Z_hist`, and `Z_pp` — just like Thévenin's theorem folds `50`
  resistors into one exact `V_th` and `R_th`. You still get the exact voltage
  on every capacitor and output node!
- **5. Why did the guide say "`89–126 dB` SNR match" instead of literally `0.000000000` difference?**
  `100 dB` means the difference is **`0.001%`** (one part in one hundred
  thousand — literally quieter than the thermal jiggling of atoms in a copper
  wire!). That tiny `10⁻⁵` whisper comes solely from tiny floating-point
  rounding order and Newton stopping tolerance (`1e-6`), **not** from any
  circuit shortcut!
- **6. What if my circuit also has nonlinear silicon diodes (like a distortion pedal or rectifier)?**
  Each nonlinear diode simply adds **`1` port** `(Anode, Cathode)` to `M`!
  Even a full tube amp with 2 preamp triodes (`4` ports) + 2 clipping diodes
  (`2` ports) is STILL only a tiny `6 × 6` stack-allocated puzzle!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Guess out loud before peeking at the gentle answers!

1. **Puzzle 1:** You design a classic guitar amp with **two `ECC83` triodes**
   and **one `EL84` pentode** (plus `22` resistors and capacitors, `N = 26`
   total nodes). What is the exact reduced Schur port size **`M × M`**?
   - *Peek:* Each triode adds `2` ports (`2 × 2 = 4`), and each pentode adds
     `3` ports (`1 × 3 = 3`). Total: `4 + 3` = **`7 × 7`**! (`26³ = 17,576`
     shrunk down to `7³ = 343` — **`51×` smaller!**)
2. **Puzzle 2:** You add `10` extra resistors to build a fancy 3-band tone
   stack (`N` jumps from `14` to `24`), without adding any new tubes. Does the
   tiny nonlinear Newton matrix **`M × M`** get any bigger during live audio?
   - *Peek:* **NO!** Resistors are 100% linear, so they get pre-folded into
     `A⁻¹` before audio starts. Your live Newton puzzle stays **`2 × 2`**!
3. **Puzzle 3:** At `48 kHz`, each audio sample lasts **`20.83 µs`**. You turn
   the Treble knob mid-note, which takes **`~6 µs`** to re-invert `A`. Does the
   audio drop out or glitch?
   - *Peek:* **No!** `6 µs` is less than one-third of a single `20.83 µs`
     audio sample — plenty of breathing room left over, and because capacitor
     voltages `v_cap` are preserved intact, there's zero pop or click!
4. **Puzzle 4:** Why is `stackalloc` so important for live audio in C#?
   - *Peek:* Because `stackalloc` puts tiny arrays on the CPU stack instead of
     the managed heap, so the .NET **Garbage Collector** never triggers a
     stop-the-world pause that would cause audible pops and crackles!
