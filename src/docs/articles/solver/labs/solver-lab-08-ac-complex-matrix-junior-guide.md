# Solver Lab 8 Guide: `.AC` Small-Signal Linearization & `Complex` Matrices

[Open Interactive Lab 8](../../../interactive/solver-lab-08-ac-complex-matrix.html) · [All 17 Solver Labs](README.md) · [Deep-Dive Chapters: `.AC` Sweep](../../ac.md) · [AC Math](../analyses.md#ac-small-signal-linearization) · [← Lab 7: Homotopy Rescues](solver-lab-07-homotopy-rescues-junior-guide.md) · [Lab 9: Adaptive `.TRAN` Timesteps →](solver-lab-09-adaptive-lte-timesteps-junior-guide.md)

**Have you ever noticed how `.AC DEC 50 10 100MEG` sweeps 350 frequencies across an entire transistor or vacuum-tube amplifier in less than 2 milliseconds — faster than a single cycle of `.TRAN`?**

And have you ever seen a beginner write `V1 in 0 AC 1000` on a `5 V` op-amp or `12 V` transistor stage and scratch their head when SPICE cheerfully reports **`V(out) = 15,000 Volts`** with **zero clipping**?

Both mysteries have the exact same under-the-hood answer: **`.AC` never simulates sine waves in time, and never runs Newton-Raphson during the frequency sweep!** Instead, `SpiceSharp` freezes all nonlinear tangent slopes at the `.OP` DC bias point, swaps its real-number `SparseLinearSystem<double>` for a **complex-number `SparseLinearSystem<Complex>`**, and solves **one** linear matrix $Y(j\omega)\cdot \mathbf{v} = \mathbf{b}$ per frequency!

> **Play while you read!** Open the offline
> [Solver Lab 8 Interactive Playground](../../../interactive/solver-lab-08-ac-complex-matrix.html)
> to watch real conductances `gm, gL` combine with imaginary susceptances `jωC` inside
> a live `2×2 Complex` matrix, spin the output phasor on the complex plane, and test
> the hilarious `AC 1000` trap!

---

## If You're Still Confused, Start With These Six Sentences

1. **`.AC` runs in TWO separate stages: Stage 1 is a real DC `.OP`, and Stage 2 is a pure linear `Complex` sweep.** You never run Newton-Raphson inside Stage 2!
2. **Stage 1 finds the exact DC bias point and freezes every nonlinear device's tangent slopes (`gm`, `gds`, `C_junction`).** If Stage 1 leaves your transistor cut off (`gm = 0`), Stage 2 produces `-200 dB` dead silence at every frequency!
3. **In Stage 2, every constant DC power rail (`VCC = 12 V`, `B+ = 250 V`) becomes a `0 V` AC ground.** Because a DC battery never wiggles with frequency, its AC voltage difference is `0.000 V`!
4. **Every capacitor stamps `+jωC` into 4 complex matrix corners, and every inductor stamps `−jωL` onto its branch diagonal.** The imaginary unit `j` (`90°` phase rotation!) encodes phase lag and lead cleanly without a single `sin()` or `cos()` waveform!
5. **Because Stage 2 is 100% linear, `.AC` can NEVER clip, saturate, or show harmonic distortion!** Writing `AC 1000` literally just multiplies every output phasor by `1,000×` (`15,000 V` on a `12 V` amp!).
6. **Always write `AC 1` on your test source.** With a `1 V` (`0 dBV`) stimulus, `VM(out)` and `VDB(out)` directly equal the circuit's voltage gain with zero extra division!

### What This Lab Is NOT

- **Not simulating time-domain sine waves.** `.AC` never steps through `t = 0, 1 µs, 2 µs...` — it jumps straight to the steady-state amplitude and phase at frequency `f` via complex phasors!
- **Not able to measure clipping, THD, slew-rate limiting, or class-B crossover distortion.** For any large-signal distortion, you MUST run `.TRAN` + `.FOUR` ([Lab 9](solver-lab-09-adaptive-lte-timesteps-junior-guide.md))!
- **Not ignoring DC bias.** Even though DC batteries become `0 V` AC grounds in Stage 2, their DC voltages in Stage 1 set the exact `gm` and junction capacitances frozen into Stage 2!
- **Not limited to `1 V` inputs mathematically — `AC 1` is just a clean normalization trick.** Remember `.AC` assumes an *infinitesimally small* wiggle around the DC point, then scales that tangent linearly up to whatever `AC` number you typed!
- **Not slow.** Solving `1` sparse `Complex` `LU` factorization per frequency (reusing the Markowitz order from [Lab 4](solver-lab-04-sparse-lu-pivoting-junior-guide.md)!) sweeps `20 Hz → 20 kHz` in under a millisecond!

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine testing how a **guitar amplifier responds to 300 different musical notes** from `20 Hz` (deep bass) to `20 kHz` (sparkly treble).

- **The Slow Way (`.TRAN`):** Play a real `20 Hz` note, wait 50 milliseconds for it to settle, measure its peak, then play `22 Hz`, wait, measure... Doing 300 notes takes forever!
- **The `.AC` Genius Shortcut (2-Step Freeze & Spin!):**
  1. **Step 1 — Turn the Guitar OFF and Take a Still Photograph (`.OP`):**
     Turn on the `12 V` power supply with zero music playing. Let SPICE run full nonlinear Newton-Raphson until every transistor settles into its cozy resting DC current. Now **photograph the exact local slope (`gm`) of every transistor** right at that resting spot and **freeze it in place!** From now on, every curved transistor is replaced by a permanent straight-line amplifier!
  2. **Step 2 — Use Spinning Clock Hands ("Phasors" / Complex Numbers!):**
     Every pure sine wave at frequency `f` only has TWO numbers: **how tall it is (Magnitude)** and **how early/late its peaks arrive (Phase Angle)**! Mathematicians pack both numbers into one single arrow (**a Complex Number `a + j·b`**):
     - A **Resistor** doesn't shift timing (`0°`) → pure real number **`g + j·0`**.
     - A **Capacitor** pushes current `90°` ahead of voltage, stronger at high pitches → pure imaginary number **`0 + j·(2πf·C)`**!
     - An **Inductor** lags `90°` behind, resisting high pitches → **`0 − j·(2πf·L)`**!
  3. **Solve ONE Table per Pitch!** At `100 Hz`, `1 kHz`, `10 kHz`..., plug `f` into `j·2πf·C`, solve the complex spreadsheet **ONCE** (no Newton loop!), and read the output arrow's length (`VM(out)`) and angle (`VP(out)`)!

**And now you instantly understand the hilarious `AC 1000` bug!** Because Step 1 froze every transistor into an infinitely long straight tangent ruler, feeding `AC 1000 V` into a `12 V` amplifier just slides `1,000×` further up that imaginary ruler and prints **`15,000 Volts`** — it literally forgot the `12 V` ceiling even existed!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every complex-phasor and `.AC` term in Lab 8 decoded in plain English:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **Phasor (`a + j·b`)** | One complex number encoding BOTH the amplitude (`√(a² + b²)`) AND phase angle (`atan2(b, a)`) of a sine wave at frequency `f`. | A clock hand whose length is volume and angle is timing shift! |
| **Imaginary Unit `j` (`√−1`)** | Electrical engineers write `j` (not `i`, so it doesn't clash with current!): multiplying by `j` rotates a phasor **`+90°`**! | Turning a clock hand a quarter-turn counter-clockwise. |
| **Angular Frequency (`ω = 2πf`)** | Frequency in radians per second (`1 kHz` → `ω = 6,283 rad/s`). | How fast the clock hand spins in radians every second. |
| **Laplace Variable (`s = jω`)** | `CState.Laplace` inside `SpiceSharp` during `.AC`: `new Complex(0, 2 * Math.PI * f)`. | A neat one-letter badge carrying frequency and `+90°` twist together. |
| **Susceptance (`jωC`)** | A capacitor's frequency-dependent AC conductance! Zero at DC (`0 Hz`), huge at `10 MHz`! | A turnstile that swings wider open the faster you push it! |
| **Reactance (`jωL`)** | An inductor's frequency-dependent AC impedance! Zero at DC (`0 Ω`), huge at `10 MHz`! | A heavy flywheel that lets slow pushes pass but blocks rapid jabs! |
| **Small-Signal Linearization** | Freezing every transistor/tube at its `.OP` DC tangent slopes (`gm`, `gds`) before `.AC` sweeps. | Approximating a small wiggle on a hill using the flat slope right under your feet. |
| **AC Ground (`VCC → 0 V`)** | Constant DC voltage sources have `0 V` AC wiggle, so Stage 2 sets their RHS to `0` (`V_ac(vcc) = 0`). | A brick wall that never budges when sound waves hit it! |
| **Decibel Gain (`VDB(out)`)** | $20 \log_{10}(\lvert V(\text{out})\rvert)$ — `+20 dB` = `10×` gain, `−3.01 dB` = `0.707×` (half power cutoff pole!). | Audio volume ruler matching human hearing! |
| **Miller Effect (`C_gd` / `C_bc`)** | A tiny capacitor bridging input and inverting output (`−A_v`) stamps `−jωC` off-diagonally, looking `(1 + \|A_v\|)×` bigger! | Pushing a revolving door whose other side swings `15×` harder back at you! |
| **`IFrequencyBehavior`** | `SpiceSharp` C# interface implementing `InitializeParameters()` (freeze slopes!) and `Load()` (stamp `ElementSet<Complex>`). | The worker coat a part puts on specifically for `.AC` frequency sweeps! |
| **`AC 1` Stimulus** | Putting `AC 1` on `VIN` sets `b_ac = 1 + j0`, so `VM(out)` equals gain `\|V(out)/V(in)\|` directly! | Testing a scale with an exact `1.000 kg` calibration weight. |

</details>

---

## Visual Summary: How to Read Both Lab 8 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 8 Real-to-Complex Pipeline & Bode Plot](../../../figures/solver-lab-08-ac-complex-matrix-plot.svg) | **Left:** Transition from Stage 1 real `.OP` (`ElementSet<double>`) to Stage 2 complex `Y(jω)` (`ElementSet<Complex>`). **Right:** Classic Bode magnitude (`dB`) and phase (`degrees`) curve showing flat midband gain rolling off past the `−3 dB` pole (`−45°` phase shift). | Left: notice that real conductances (`g`, `gm`) populate the real part while capacitors (`jωC`) populate the imaginary part! Right: whenever imaginary `ωC` catches up to real `G`, gain drops **`−3.01 dB`** and phase shifts **`45°`**! |
| [Lab 8 Two-Stage Hand-Off & Complex Phasor Wheel](../../../figures/solver-lab-08-ac-complex-matrix-diagram.svg) | **Left:** Detailed 2-stage flow inside `FrequencySimulation` (`InitializeParameters()` bridging Stage 1 DC `.OP` into Stage 2 `ElementSet<Complex>`). **Right:** Argand Complex Phasor Wheel (`Re` vs. `Im`) tracking an inverting amplifier from `1 kHz` (`−180°`, full gain) through `f_c` (`−3 dB`, `+45°` rotation) to `10×f_c` (`−20 dB`), plus the **`AC 1000` Trap** card! | Right: watch the arrow shrink and swing clockwise along the dashed semicircle as frequency climbs — that single spinning arrow IS the entire Bode plot! |

---

## 1. The Two-Stage Pipeline Inside `SpiceSharp`'s `FrequencySimulation`

When you execute `.AC`, `SpiceSharp` performs two distinct stages ([Analysis Algorithms](../analyses.md#ac-small-signal-linearization)):

1. **Stage 1 — Full Nonlinear DC `.OP` (`ElementSet<double>`):**
   - `SpiceSharp` sets `ω = 0` (capacitors open, inductors `0 V` shorts, `AC` stimulus ignored) and runs full real-valued Newton-Raphson ([Labs 5–7](solver-lab-05-nonlinear-companion-junior-guide.md)) to find the exact DC bias point of every diode, BJT, MOSFET, and tube.
   - Then `IFrequencyBehavior.InitializeParameters()` **freezes the tangent slopes** at that DC bias point (`gm = ∂Ic/∂Vbe`, `g_pi`, `g_o`, junction capacitances `C_je(V)`, `C_jc(V)`).
2. **Stage 2 — Pure Linear Complex Sweep (`ElementSet<Complex>`):**
   - All DC batteries and DC bias currents turn **OFF** (`12 V` DC rail becomes a `0 V` AC ground!).
   - For each frequency $f$, `SpiceSharp` sets $s = j\omega = 0 + j(2\pi f)$, stamps resistors (`g`), frozen transconductances (`gm`), capacitors (`+jωC`), and inductors (`−jωL` on their branch diagonal), and runs **one single `Complex` `LU` solve**!

> **Everyday Intuition — Why One Complex Matrix Automatically Discovers the Miller Effect!**
> In an inverting common-emitter BJT (or triode!), a tiny `3.6 pF` collector-to-base capacitor `C_jc` simply stamps its standard 4-corner `+jωC, −jωC, −jωC, +jωC` between base and collector. Because `Q1` stamps `+gm` pushing collector `−100×` opposite the base, solving the `2×2 Complex` matrix automatically multiplies `C_jc` by `(1 + |A_v|)` — **SPICE never needs a special "Miller formula"!**

![Solver Lab 8 figure showing Stage 1 real DC operating-point tangent freezing feeding Stage 2 complex Y(jw) matrix solving and Bode magnitude/phase output.](../../../figures/solver-lab-08-ac-complex-matrix-plot.svg)

![Solver Lab 8 diagram showing the FrequencySimulation two-stage hand-off on the left and the complex phasor wheel plus AC 1000 linear trap on the right.](../../../figures/solver-lab-08-ac-complex-matrix-diagram.svg)

---

## 2. How Every Device Stamps Into `SparseMatrix<Complex>`

| Device | Real `.OP` Behavior | `.AC` `Complex` Stamp ($s = j 2\pi f$) | Physical Effect on Phasor |
| --- | --- | --- | --- |
| **Resistor `R`** | Conductance $g = 1/R$ | `new Complex(1/R, 0)` | Pure real (`0°` phase shift) |
| **Capacitor `C`** | Open circuit (`0`) | `new Complex(0, 2πf · C)` (4 corners!) | `+jωC` pulls phase toward `−90°` at high $f$ |
| **Inductor `L`** | `0 V` branch row | Branch diagonal `new Complex(0, −2πf · L)` | Blocks high frequencies (`+90°` impedance) |
| **Nonlinear Transistor / Tube** | Curved $I(V)$ via Newton | **Frozen real slopes** `gm`, `gds` + `jωC_junction` | Linear gain — **never clips** at any `AC` amplitude! |

---

## Slow-Motion Freeze-Frame: Solve ONE Complex `1×1` RC Pole at `f = f_c` by Hand!

Take a `1 kΩ` resistor (`g = 1.0 mS`) feeding a `1 µF` capacitor (`f_c = 1 / (2π · 1k · 1µ) = 159.15 Hz`) driven by **`VIN = AC 1`** (`1 + j0`):

### At `f = 159.15 Hz` (`ω = 2π × 159.15 = 1,000 rad/s`):
```text
1) Resistor conductance:      g   = 1 / 1,000 Ω         = 1.000 mS  (pure REAL!)
2) Capacitor susceptance:     jωC = j × 1,000 × 1e-6 F  = j·1.000 mS (pure IMAGINARY!)
3) Single-node Complex KCL:
     (g + jωC) · V(out) = g · V(in)
     (1.0 + j1.0) · V(out) = 1.0 · (1.0 + j0)
4) Divide complex numbers (multiply top & bottom by conjugate 1 - j1):
     V(out) = 1 / (1 + j1) = (1 - j1) / (1² + 1²) = 0.500 - j0.500!

Read Magnitude & Phase straight off (0.500 - j0.500):
  • Magnitude VM(out) = √(0.5² + (-0.5)²) = √0.5 = 0.7071 V  -->  20·log10(0.7071) = -3.01 dB!
  • Phase     VP(out) = atan2(-0.5, 0.5)  = -45.0°!
```
Zero sine waves simulated, zero Newton iterations — ONE complex division gave exact `-3.01 dB` and `-45.0°`!

---

## What If I Break It? (4 Concrete Everyday Scenarios & What Actually Happens)

### Scenario 1 — The Healthy Sweet Spot: Properly Biased Class-A BJT (`V(c) ≈ 6 V`) + `AC 1`
- **What's happening:** Stage 1 `.OP` biases `Q1` squarely in the middle of the `12 V` rail (`I_c ≈ 1.4 mA`, `g_m ≈ 54 mS`), and Stage 2 sweeps `100 Hz → 10 MHz` cleanly!
- **What you measure:** High midband gain (`~100×` / `+40 dB` at `10 kHz`) rolling off cleanly at high frequencies due to `CL = 220 pF` and Miller `C_jc`!

### Scenario 2 — Beginner Mistake #1: Writing `AC 1000` Expecting to See Clipping!
- **What goes wrong:** You want to test overdrive distortion, so you crank `VIN in 0 DC 0 AC 1000` and run `.AC`.
- **What you actually see:** `.AC` happily reports **`VM(c) = 100,000 Volts`** with zero distortion and zero warnings!
- **The 1-step fix:** Keep **`AC 1`** for frequency-response Bode plots, and switch to **`.TRAN` + `.FOUR`** whenever you want to measure clipping or harmonics!

### Scenario 3 — Beginner Mistake #2: Seeing `-200 dB` (Dead Zero Gain!) in `.AC`!
- **What goes wrong:** You forget bias resistor `R1` (or wire `VCC` backwards), leaving `Q1` cut off (`I_c = 0 A`) or slammed into saturation (`V_ce = 0.05 V`) during Stage 1 `.OP`!
- **What you actually see:** Stage 1 finishes with `g_m = 0.000 S`, Stage 2 freezes `g_m = 0`, and your entire Bode plot sits flat at **`−200 dB` (dead silent)**!
- **The 1-step fix:** Always print or `.MEAS OP` your DC bias voltages (`vc_bias`) right beside `.AC` — if DC bias is wrong, `.AC` is guaranteed to be wrong!

### Scenario 4 — Beginner Mistake #3: Forgetting the `AC 1` Keyword on `VIN`!
- **What goes wrong:** You write `VIN in 0 SIN(0 1 1k)` and run `.AC` without adding `AC 1`!
- **What you actually see:** `SIN(...)` is ONLY for `.TRAN`! In `.AC`, `VIN`'s AC stimulus defaults to **`0 V`**, so every single node in your circuit reads **`0.000 V` (`-∞ dB`)**!
- **The 1-step fix:** Always include **`AC 1`** on your `.AC` stimulus source (e.g., `VIN in 0 DC 0 AC 1` or `SIN(0 1 1k) AC 1`)!

---

## 3. Guided Exercises in Interactive Lab 8

Open [solver-lab-08-ac-complex-matrix.html](../../../interactive/solver-lab-08-ac-complex-matrix.html) and try:

1. **Inspect Midband vs. Cutoff (`−3 dB` Pole):** Click **Story 1** (`1 kHz`), then **Story 2** (`~190 kHz`). Watch the imaginary `j·b` numbers in `Y[1,1]` and `Y[2,2]` grow until they match the real conductances — rotating the orange phasor by `45°` and dropping gain by `3.01 dB`!
2. **X-Ray the Miller Effect:** Click **Story 3** (`C_gd = 40 pF`). Look at off-diagonal cells `Y[1,2]` and `Y[2,1]`: stamping `−jωC_gd` couples the `−15×` inverting output right back into Node 1, multiplying effective input capacitance by `1 + 15 = 16×`!
3. **Trigger the `AC 1000` Trap:** Click **Story 4** (`AC = 1000 V`). Watch `.AC` report `|Vout| = 14,990 V` with `0` Newton iterations — reminding you to use `.TRAN` + `.FOUR` whenever you want clipping or harmonic distortion!

---

## 4. Run It Yourself in SPICE & C#

### A. Common-Emitter BJT Amplifier `.OP` Freeze & `.AC` Sweep

```spice
Solver Lab 08 - Common-Emitter BJT Amplifier .OP Freeze and .AC Sweep
VCC vcc 0   12
VIN in  0   DC 0 AC 1
R1  vcc b   47k
R2  b   0   10k
RC  vcc c   3.3k
RE  e   0   1k
CE  e   0   47u
CIN in  b   1u
CL  c   0   220p
Q1  c   b   e Q2N3904
.MODEL Q2N3904 NPN(IS=6.734f BF=250 VAF=74.03 CJC=3.638p CJE=4.493p)
.OP
.AC DEC 20 100 10MEG
.MEAS OP vc_bias  FIND V(c)  AT=0
.MEAS AC gain_10k FIND VM(c) AT=10k
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Solver Lab 08 - Common...` | **Title line.** Names our classic `2N3904` common-emitter amplifier. |
| **2** | `VCC vcc 0 12` | **`12 V` DC supply:** powers `Q1` in Stage 1 `.OP`, then becomes a **`0 V` AC ground** in Stage 2 `.AC`! |
| **3** | `VIN in 0 DC 0 AC 1` | **`AC 1` probe source:** `0 V` DC (blocked by `CIN` anyway), `1 V` AC phasor so `VM(c)` equals gain directly! |
| **4–5** | `R1 47k`, `R2 10k` | **Base voltage divider** holding `V(b) ≈ 2.0 V` in Stage 1 so `Q1` biases cleanly in Class A! |
| **6–8** | `RC 3.3k`, `RE 1k`, `CE 47u` | Collector load + emitter stabilizer + `47 µF` AC bypass cap (open in `.OP`, near short in `.AC`!). |
| **9–10** | `CIN 1u`, `CL 220p` | Input DC-blocking cap (`1 µF`) and output load capacitance (`220 pF`, setting the high-frequency roll-off!). |
| **11–12** | `Q1` & `.MODEL Q2N3904` | Real `2N3904` NPN BJT with junction caps `CJC = 3.64 pF` (Miller cap!) and `CJE = 4.49 pF`. |
| **13–16** | `.OP`, `.AC`, `.MEAS` | Checks Stage 1 collector DC bias (`vc_bias`) and Stage 2 midband voltage gain at `10 kHz` (`gain_10k`)! |
| **17** | `.END` | **End of netlist.** |

</details>

### B. C# Quickstart: Read Complex Voltage Phasors Directly From `SpiceSharp.Simulations.AC`

```csharp
using System;
using System.Numerics;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;

var ckt = new Circuit(
    new VoltageSource("VIN", "in", "0", 0.0).SetParameter("acmag", 1.0),
    new Resistor("R1", "in", "out", 1_000.0),
    new Capacitor("C1", "out", "0", 1e-6));

var ac = new AC("ac", new DecadeSweep(10.0, 10_000.0, 5));
var vOut = new ComplexVoltageExport(ac, "out");
foreach (int _ in ac.Run(ckt, Simulation.Exports))
{
    Complex ph = vOut.Value;
    double db = 20.0 * Math.Log10(ph.Magnitude);
    double deg = ph.Phase * 180.0 / Math.PI;
    Console.WriteLine($"f = {ac.Frequency,7:F1} Hz -> |H| = {db,6:F2} dB, Phase = {deg,6:F1} deg  ({ph.Real:+0.000}{ph.Imaginary:+0.000}j)");
}
```

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. Why does `VCC` become `0 V` AC ground in Stage 2 if it's `+12 V` in Stage 1?**
  Because `.AC` solves for the **tiny wiggling change (`Δv`)** on top of the DC bias! Since an ideal `12 V` battery never changes (`12.000 V − 12.000 V = 0.000 V`), its AC change `Δv(vcc)` is strictly **`0 V`**!
- **2. Does `.AC` reuse the same Markowitz pivot order across all 350 frequencies?**
  Yes! Just like Newton iterations in [Lab 4](solver-lab-04-sparse-lu-pivoting-junior-guide.md), `OrderAndFactor()` runs once at the first frequency, and every remaining frequency calls fast `Factor()` on `SparseComplexSolver`!
- **3. What happens if I have TWO `AC` sources in the same circuit (say, a differential preamp with `AC 1 0` and `AC 1 180`)?**
  Because Stage 2 is 100% linear, **superposition holds automatically!** You can stamp any combination of `AC <mag> <phase_deg>` sources — e.g., `AC 1 0` (`+1 + j0`) and `AC 1 180` (`−1 + j0`) to measure balanced differential gain, or both `AC 1 0` to measure Common-Mode Rejection Ratio (`CMRR`)!
- **4. Why did `SpiceSharp` need a `Complex` solver at all — couldn't it split real and imaginary into a `2N × 2N` real matrix?**
  You *can* do that mathematically, yet native `SparseComplexSolver` (`System.Numerics.Complex`) keeps the exact same `N × N` topology and Markowitz graph as real `.OP` — making `Complex` `LU` AND `.NOISE` Adjoint `Yᵀ` ([Lab 16](solver-lab-16-noise-adjoint-matrix-junior-guide.md)) super clean and fast!
- **5. Okay, `.AC` freezes slopes at one DC point — how does `.TRAN` simulate real time-domain clipping, pulses, and capacitors charging step by step?**
  Open [Lab 9: Adaptive `.TRAN` Timesteps, LTE Rejections & Breakpoints →](solver-lab-09-adaptive-lte-timesteps-junior-guide.md)!

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** A single-stage tube preamp has midband gain `50×` and runs on a `250 V` `B+` supply. You put `VIN in 0 DC 0 AC 10` and run `.AC`. What output magnitude `VM(out)` does `.AC` report?
   - *Peek:* **`500 V`** (bigger than the `250 V` supply!), because `.AC` is a pure linear tangent sweep that never clips!
2. **Puzzle 2:** You write `VIN in 0 SIN(0 1 1k)` and `.AC DEC 20 20 20k`, and every node comes back `0.000 V`. What single 4-character token did you forget?
   - *Peek:* **`AC 1`** on the `VIN` line! (`SIN(...)` is ignored by `.AC`!)
3. **Puzzle 3:** At the exact `-3 dB` cutoff frequency of an RC low-pass filter (`ω = 1 / (R·C)`), how do the real conductance `1/R` and imaginary susceptance `ωC` compare?
   - *Peek:* They are **exactly equal** (`1/R == ωC`), putting the complex denominator at `1 + j1` (`|H| = 1/√2 = −3.01 dB`, phase `−45°`)!
4. **Puzzle 4:** In Stage 1 (`.OP`) vs. Stage 2 (`.AC`), what happens to a `47 µF` cathode/emitter bypass capacitor `CE`?
   - *Peek:* In Stage 1 `.OP` (`ω = 0`), `CE` is an **open circuit** (`0` current, keeping DC bias stable); in Stage 2 `.AC` (`10 kHz`), `jωC ≈ j·2.95 S` (`0.34 Ω` near-short!), unlocking full AC gain!
