# Lab 13 Guide: How Newton-Raphson & Native `KorenTriode` Solve a Nonlinear Tube in 3 Guesses

[Open Interactive Lab 13](../../interactive/tube-newton-koren-lab.html) · [Power Tubes Junior Guide](power-tubes-junior-guide.md) · [How Triodes Work](triode-junior-guide.md) · [How Pentodes Work](pentode-junior-guide.md) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 12: Real-Time `.TRAN`](tube-realtime-tran-junior-guide.md) · [Lab 14: Blocking Distortion →](tube-blocking-distortion-junior-guide.md)

**Here is the classic chicken-and-egg puzzle of every vacuum-tube circuit:**
- To find the **plate current `Ip`** through an `ECC83`, you need to know its
  **plate voltage `Vp`**.
- To find the **plate voltage `Vp = 250 V − Ip × 100 kΩ`**, you need to know
  its **plate current `Ip`**!

And unlike a plain resistor, the Norman Koren tube equation has `sqrt`, `exp`,
`log`, and a `1.356` power law inside it — there is **no algebra formula** you
can rearrange on paper to isolate `Vp`!

This guide shows how SPICE breaks that chicken-and-egg loop in **2 to 3
lightning-fast tangent guesses** using **Newton-Raphson**, and why compiling
tubes into native C# `KorenTriode` / `KorenPentode` components runs **`3.1×`
faster** than expanding behavioral subcircuits.

> **Play while you read!** Open the offline
> [Lab 13 Interactive Playground](../../interactive/tube-newton-koren-lab.html) to
> step through `Guess 0 → Guess 1 → Guess 2 → Converged` on a live `ECC83` load
> line and X-ray the MNA matrix stamp!

---

## If You're Still Confused, Start With These Six Sentences

1. **A tube is nonlinear:** its plate current `Ip` depends on both plate voltage
   `Vp` and grid voltage `Vgk` through a curve (`sqrt`, `exp`, `log`, power law).
   You cannot rearrange that equation into a simple `Vp = ...` formula.
2. **The resistor around the tube is linear:** `Ip = (250 − Vp) / 100 kΩ` is a
   straight line called the **load line**. The real operating point is where the
   tube curve crosses that line.
3. **Newton-Raphson finds the crossing by using tangent lines.** Guess a voltage
   `Vp`, compute how far the tube and resistor currents disagree, draw the
   straight tangent along the tube curve at that guess, and jump to where the
   tangent meets the load line. Repeat.
4. **Quadratic convergence means each guess roughly doubles the correct decimal
   digits.** The mismatch falls from `~2300 µA` to `~170 µA` to `~2 µA` to
   `< 0.001 µA` in about three jumps.
5. **In live audio, the previous sample is the best first guess.** At `48 kHz`
   samples are only `20.8 µs` apart, so warm-starting from the last plate
   voltage lets Newton converge in `1–2` iterations instead of cold-starting
   every time.
6. **Native `KorenTriode` / `KorenPentode` is the same math in one C# component.**
   It computes the tube current and its exact slopes `gp` and `gm` together,
   eliminating the 8–11 tiny behavioral parts and extra matrix rows — about
   `3.1×` faster without changing the answer.

### What This Lab Is NOT

- **Not a different tube model.** The native C# component implements the same
  Koren equation and includes the same `CGK`/`CGP`/`CPK` capacitances; it only
  computes and stamps them more efficiently.
- **Not "Newton guesses randomly."** Each step uses the exact local slope
  (`gp`, `gm`) computed analytically from the model; that is why convergence is
  so fast.
- **Not "3 guesses is always guaranteed."** Starting far away or using a model
  with a sharp derivative jump can make Newton overshoot or oscillate. SPICE
  uses voltage limiting, source stepping, and smooth `C¹` curves to stay
  reliable.
- **Not only for tubes.** Diodes, BJTs, MOSFETs, and behavioral nonlinear
  sources all use Newton-Raphson in SPICE; tubes are just a vivid example
  because their curves are easy to draw.
- **Not "more matrix rows = more accurate."** Native and behavioral stamps solve
  the same circuit equations; the matrix row count only measures bookkeeping
  and speed.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

In Lab 12, we learned how SPICE turns capacitors and inductors into plain resistors (`V = I × R`). That solves every **linear** part in a snap! **Vacuum tubes, however, are stubbornly curved ("nonlinear"):** double the voltage on an `ECC83`, and the current does NOT simply double — it bends along a curvy formula filled with square roots, exponentials, logarithms, and fractional powers (`1.356`)!

So how on earth does SPICE solve that impossible chicken-and-egg puzzle (`Ip` depends on `Vp`, and `Vp` depends on `Ip`!) inside **`20.8 microseconds`**?

Imagine walking through **thick mountain fog** trying to find the exact spot where a **curved dirt trail (the `ECC83` tube)** crosses a **straight railroad track (the `100 kΩ` resistor)**:

1. **You can't see through the fog**, so you make a wild starting guess (`Guess 0 = 240 V`). You check your compass: *"Oops, I'm `85 Volts` away from the railroad track!"*
2. **The Newton-Raphson Laser Pointer Trick:** Instead of walking 1 inch at a time (which would take forever!), you lay a **straight laser pointer** flat along the dirt trail right under your boots (pointing in the exact slope of the curve at your current spot). Because the laser beam is a **straight line**, basic high-school algebra instantly tells you where the laser beam crosses the straight railroad track!
3. **You teleport straight to that laser crossing (`Guess 1`)!** You're not quite exact yet (because the dirt trail curved slightly away from the straight laser beam), **but your error just plunged from `85 Volts` down to `2.1 Volts`!**
4. **Shine the laser TWO MORE TIMES:**
   - Shot #2 shrinks `2.1 Volts` down to **`3.8 millivolts` (`0.0038 V`)**!
   - Shot #3 shrinks `3.8 millivolts` down to **`< 0.0001 millivolts`** — **MORE ACCURATE THAN ANY VOLTMETER ON EARTH!**

Now what is the second half of Lab 13 — **Native `KorenTriode` & `KorenPentode` (`3.1×` faster!)**?
- Imagine solving a recipe using **11 separate tiny kitchen helpers** passing sticky notes to each other (`BX`, `BE1`, `BPLATE`, `BSCREEN`, `BGRID`, `3` resistors, `3` caps), adding **`4` extra blank scratchpad rows** to SPICE's math table for EVERY SINGLE TUBE!
- Turning on **`UseCustomComponents()`** replaces all `11` tiny helpers with **ONE single native C# math block** that computes the tube current AND its exact laser-pointer slopes (`gp`, `gm`) in one breath, with **ZERO extra scratchpad rows** — running a 4-tube `KT88` power amp **`3.1×` faster** (`2.7×` faster than real-time `48 kHz` audio)!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every math word and matrix term in Lab 13 translated into friendly kitchen-table English:

| Symbol / Word | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **Nonlinear Circuit** | A circuit whose current-vs-voltage graph is a **curve** (tubes, diodes, transistors) instead of a straight line (resistors). | A curvy mountain road vs. a ruler-straight railroad track. |
| **Newton-Raphson** | Fast iterative root-finder that replaces a curve with a straight tangent line, jumps to the intersection, and repeats `2–3` times until exact! | Aiming a laser pointer along the hill's slope in fog and teleporting straight to the crossing. |
| **Load Line** | The straight-line rule of the `100 kΩ` plate resistor (`I_res = (250 − Vp) ÷ 100 kΩ`). | The straight railroad track the tube curve must cross! |
| **Tangent Line** | A straight ruler touching a curve at ONE spot, matching its exact steepness right there. | The straight beam of your laser pointer hugging the trail under your boots. |
| **`∂` (`∂Ip / ∂Vpk`)** | **"Partial derivative"** — scary symbol, simple meaning: *"How much does `Ip` change if I wiggle ONLY `Vpk` by `1 Volt` while holding everything else still?"* | Checking the steepness of a hill going North while standing still East–West. |
| **`gp` (`∂Ip/∂Vpk`)** | **Plate Conductance** (slope of the tube's `Ip` vs. `Vp` curve, measured in `mA/V` or `S`). Acts like a temporary resistor (`rp = 1 ÷ gp`) during each Newton shot! | How steep the tube curve tilts right under your boots. |
| **`gm` (`∂Ip/∂Vgk`)** | **Transconductance** — how strongly wiggling the grid (`Vgk`) by `1 V` changes plate current (`Ip`). Drives the tube's voltage gain! | How sensitive the gas pedal (`grid`) is to your foot. |
| **`KCL`** | **Kirchhoff's Current Law** — electricity cannot magically appear or vanish at a wire junction: `Current IN from resistor MUST equal Current OUT into tube!` | Every drop of water arriving at a pipe tee MUST leave through the exit pipe. |
| **Warm Start (`Vp[n−1]`)** | Starting Newton's Guess `0` at **the previous audio sample's voltage** (just `20.8 µs` ago!), so it's already almost right and finishes in `1–2` shots! | Searching for your car keys where you saw them 2 seconds ago instead of searching the whole city. |
| **`C¹` Continuous** | A curve whose **slope NEVER jumps sharply** (no jagged V-shaped corners!). Essential so Newton's laser pointer never bounces forever! | A smooth skate-park ramp instead of a jagged stair step. |
| **Softplus (`log(1+eˣ)`)** | Smooth math blender that turns a sharp `max(0, x)` corner into a silky-smooth curve (used in Koren's tube equation!). | Sanding off a sharp wooden edge until it feels completely smooth to your fingertips. |
| **`MNA` Matrix** | **Modified Nodal Analysis** — SPICE's grid/spreadsheet of equations solving ALL node voltages (`V(p)`, `V(g)`, `V(k)`) simultaneously! | A giant Sudoku-style balance table that makes every wire in the circuit obey Ohm's law at once. |
| **Matrix Stamp (`3×3` / `4×4`)** | The exact handful of numbers a component writes ("stamps") into the `MNA` spreadsheet (`3` pins for a triode, `4` pins for a pentode). | Stamping a part's exact footprint directly onto the circuit's balance sheet. |
| **`UseCustomComponents()`** | One-line C# switch telling `SpiceCompiler` to swap slow 11-part behavioral tubes for ultra-fast native C# `KorenTriode` / `KorenPentode` classes! | Swapping a box of 11 gears for one precision drop-in motor (same exact circuit file!). |

</details>

---

## Visual Summary: How to Read the Lab 13 Graphs

The two Lab 13 figures show both halves of the story: **how Newton finds the
tube's operating point** and **why the native C# stamp is faster**.

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 13 Newton & native component plot](../../figures/tube-lab-newton-koren-plot.svg) | **Left:** horizontal `Vp` (`0–260 V`) vs. vertical `Ip` (`0–2.6 mA`). **Right:** horizontal bars for entities and `4-tube KT88` runtime | Left: teal curve = true `ECC83` current at `Vgk = −1.5 V`; dashed navy line = `100 kΩ` load line from `(0 V, 2.5 mA)` to `(250 V, 0 mA)`. Orange segments start at `Guess 0 = 240 V`, draw the vertical current mismatch, then fire a tangent to the next guess. Teal dot = converged crossing (`~155 V`, `~0.95 mA`). Right: `11` behavioral entities vs. `1` native component, and `116.7 ms` vs. `37.4 ms` (`3.1×` faster). |
| [Lab 13 Newton diagram](../../figures/tube-lab-newton-koren-diagram.svg) | Block diagram of the Newton companion-model loop and the native `KorenTriode`/`KorenPentode` stamp | Follow the loop: **guess `Vp` → evaluate `Ip`, `gp`, `gm` → replace tube curve with tangent line (`gp` resistor + current source) → solve linear circuit → update `Vp` → check KCL error**. If not small, repeat; if small, stamp the final operating point. |
| Error table (from the live lab) | Iteration number, guess voltage, tube current, and KCL error in `µA` | Watch the KCL error shrink superlinearly: `#0` starts at `~2,287 µA`, `#1` drops to `~174 µA`, `#2` to `~2 µA`, and `#3` to `< 0.001 µA`. That is **quadratic convergence**: each shot roughly doubles the number of correct digits. |

**Why the guide walkthrough and live lab numbers differ slightly:** the guide
freeze-frame uses `Vgk = −1.5 V`, `Vp₀ = 240 V` and `100 kΩ` to keep the
hand arithmetic clean; the live lab defaults to `Vgk = −1.35 V`,
`Vp₀ = 245 V`, and uses the exact `KorenTubeMath` formula at every slider
position. Both follow the same Newton tangent loop and converge to the same
kind of result; neither is a different model.

> **Read any Newton figure by asking two questions:** (1) Where does the
> tangent line touch the curve (current guess)? (2) Where does that tangent
> cross the load line (next guess)? The answer to (2) is the next point you
> draw, so you can watch the error collapse step by step.

---

## 1. The Laser-Pointer Tangent Trick (Newton-Raphson in Plain English)

Suppose we don't know `Vp` yet, so we start with a rough guess — say
**`Vp₀ = 240 V`** (or in real-time `.TRAN`, **the previous audio sample's
voltage `Vp[n − 1]`!**):

1. **Check the mismatch:** At `Vp₀ = 240 V` and `Vgk = −1.5 V`:
   - The `100 kΩ` resistor from `+250 V` wants to supply
     `(250 − 240) / 100 kΩ = 0.10 mA`.
   - The `ECC83` tube at `240 V` actually wants to draw **`1.66 mA`**!
   - They disagree by `1.56 mA` (Kirchhoff's Current Law isn't balanced yet).
2. **Replace the curved tube with a straight tangent line at `240 V`:**
   At `Vp₀ = 240 V`, we know the tube's exact slope (**plate conductance
   `gp = ∂Ip/∂Vpk`**) and grid sensitivity (**transconductance
   `gm = ∂Ip/∂Vgk`**):
   ```text
   Ip(Vp)   ≈   Ip(Vp0)  +  gp * (Vp - Vp0)   =   gp * Vp  +  I_eq
   ```
   Look! A straight line `gp * Vp + I_eq` is just **a linear resistor `gp` in
   parallel with a current source `I_eq`**!
3. **Solve the straight-line intersection:** Two straight lines (the tangent
   and the `100 kΩ` load line) cross at a single point `Vp₁` that linear matrix
   algebra finds in one shot!
4. **Repeat 2–3 times:** Because the Koren curve is smooth (`C¹` continuous
   everywhere, even across `X = 30` overdrive!), **the number of accurate
   digits doubles on every single guess**:
   - `Guess 0`: off by `~85 V`
   - `Guess 1`: off by `~2.1 V`
   - `Guess 2`: off by `~3.8 mV`
   - `Guess 3`: off by **`< 0.0001 mV`** — **DONE!**

And during `48 kHz` audio `.TRAN`, adjacent audio samples are only `20.8 µs`
apart, so starting from the previous sample's voltage (`warm start`) usually
converges in **1 to 2 guesses**!

> **Everyday Intuition — Guessing a Secret Number by Aiming Along the Slope (Why 3 Guesses Reach `0.0001 mV`!):**
> Imagine trying to find where a curved hill meets a straight highway in the fog:
> * **Slow brute-force search:** Walk 1 foot at a time — takes `1,000` steps!
> * **Newton-Raphson:** Shine a laser pointer straight along the hill's slope right under your boots (`gp = ∂Ip/∂Vp`) and teleport straight to where that beam hits the highway! On step 1 you jump from `85 V` error down to `2 V`; step 2 jumps to `4 mV`; step 3 lands within **`0.0001 mV`** — faster than an eye blink!
> * And compiling that curve into one native C# `KorenTriode` / `KorenPentode` class replaces **11 tiny behavioral parts** with **1 lean math block** — making a full 4-tube `KT88` power amp run **`2.7×` faster than real time**!

![Lab 13 plot showing three Newton-Raphson tangent shots converging onto the ECC83 100 kOhm load-line operating point on the left, and comparing 11 behavioral subcircuit entities against 1 native C# KorenPentode component on the right.](../../figures/tube-lab-newton-koren-plot.svg)

![Lab 13 architecture diagram showing the Newton-Raphson tangent companion loop accelerated by native C# Koren triode and pentode stamps.](../../figures/tube-lab-newton-koren-diagram.svg)

---

## Slow-Motion Freeze-Frame: Watch 3 Laser Shots Nail `Vp = 155.0 V` With Baby-Step Math!

Let's freeze time inside ONE single `.OP` solve of our exact circuit (`VB = 250 V`, `RP = 100 kΩ`, `Vgk = −1.5 V`, `X1 = ECC83`) and watch EVERY addition, subtraction, and division — ZERO magic steps!

First, note our `100 kΩ` resistor's straight-line slope (conductance):
`G_load = 1 ÷ 100 kΩ = 0.0100 mA/V` (every `1 V` drop in `Vp` lets the resistor supply `0.0100 mA` more current!).

### Laser Shot 0: Wild Starting Guess (`Vp₀ = 240.0 V` — Off by `~85 V`!)

```text
1) How much current does the 100 kΩ resistor supply at 240.0 V?
     I_res   =  (250.0 V − 240.0 V) ÷ 100 kΩ  =  10.0 V ÷ 100 kΩ  =  0.10 mA

2) How much current does the ECC83 tube demand at 240.0 V (Vgk = −1.5 V)?
     I_tube  =  1.66 mA

3) Check KCL mismatch (does IN equal OUT?):
     Mismatch  =  1.66 mA − 0.10 mA  =  +1.56 mA!  (HUGE mismatch! Tube wants 16× more!)

4) Aim the laser pointer along the tube's slope (gp ≈ 0.0088 mA/V) to meet the resistor (G_load = 0.0100 mA/V):
     Combined slope  =  0.0088 + 0.0100  =  0.0188 mA/V
     Laser jump ΔVp  =  −1.56 mA ÷ 0.0188 mA/V  =  −83.0 V!

5) Teleport to Guess 1:
     Vp₁  =  240.0 V − 83.0 V  =  157.0 V!   (Error just collapsed from 85 V -> ~2.1 V!!)
```

### Laser Shot 1: Already Super Close (`Vp₁ ≈ 157.1 V` — Only `~2.1 V` Off!)

```text
1) Resistor current at 157.1 V:
     I_res   =  (250.0 V − 157.1 V) ÷ 100 kΩ  =  92.9 V ÷ 100 kΩ  =  0.929 mA

2) ECC83 tube current at 157.1 V:
     I_tube  =  0.967 mA

3) New KCL mismatch:
     Mismatch  =  0.967 mA − 0.929 mA  =  +0.038 mA  (38 µA — ALREADY 41× SMALLER!)

4) Aim the laser pointer again (local gp ≈ 0.0080 mA/V + G_load 0.0100 mA/V = 0.0180 mA/V):
     Laser jump ΔVp  =  −0.038 mA ÷ 0.0180 mA/V  =  −2.11 V!

5) Teleport to Guess 2:
     Vp₂  =  157.1 V − 2.11 V  =  154.996 V!  (Error just collapsed from 2.1 V -> ~3.8 mV!!)
```

### Laser Shot 2 → Shot 3: Bullseye (`< 0.0001 mV` — CONVERGED!)

- At `Vp₂ ≈ 154.996 V`, the resistor and tube now disagree by a microscopic **`~0.07 µA`** (`0.00007 mA`!).
- One last tiny laser nudge (`+0.0038 V`) locks `Vp₃` to within **`< 0.0001 mV`** (`0.0000001 V`)!
- Both KCL currents match to **7+ decimal places** (`I_res = I_tube ≈ 0.950 mA`), and Newton rings the dinner bell: **SOLVED!**

### Bonus Freeze-Frame: What Happens `20.8 µs` Later During Live `48 kHz` Audio?

On the very next audio sample (`20.8 µs` later), your guitar wave moved `Vgk` by only `0.005 V`, so the new answer is `155.3 V` — just **`0.3 V`** away from `155.0 V`! Because SPICE **warm-starts** at `155.0 V` (instead of wild `240 V`), Newton finishes in **just 1 or 2 shots** — making `48,000` nonlinear tube solves per second effortlessly fast!

---

## 2. Why Native C# `KorenTriode` & `KorenPentode` Are `3.1×` Faster

In portable SPICE netlists (`standard-analog.lib` without custom components),
a single pentode like `EL34` or `KT88` has to be built out of **11 separate
SPICE elements**:
- `5` behavioral sources (`BX`, `BE1`, `BPLATE`, `BSCREEN`, `BGRID`)
- `3` `1 TΩ` DC-path resistors (`RPK`, `RG2K`, `RG1K`)
- `3` inter-electrode capacitors (`CGK`, `CGP`, `CPK`)

On every Newton iteration, those 11 elements added **4 extra internal MNA rows**
(`X`, `E1`, and their voltage-source branches) and evaluated expression trees
that recomputed `exp`, `log`, `pow`, and `atan` multiple times.

When you enable `UseCustomComponents()` (or call
`AnalogSubcircuitLibrary.LoadBuiltIn()`), `KorenTubeSubcircuitGenerator`
automatically replaces all 11 parts with **one native C# `KorenTriode` (`3×3`
stamp) or `KorenPentode` (`4×4` stamp)**:

| Metric (per tube, per Newton iteration) | Behavioral `.SUBCKT` | Native `KorenTriode` / `KorenPentode` |
| --- | --- | --- |
| **Circuit entities per tube** | `8` (triode) / `11` (pentode) | **`1` component** |
| **Extra internal MNA matrix rows** | `+2` (triode) / `+4` (pentode) | **`0` internal rows** |
| **Transcendental math calls** | ~15–25 tree delegates | **`1 Sqrt + 1 Exp + 1 Log + 1 Pow`** |
| **Sparse matrix `ElementSet.Add` calls** | `8–11` virtual calls | **`1` fused stamp (DC + `CGK`/`CGP`/`CPK`)** |
| **4-Tube `KT88` `.TRAN` (`100 ms` @ `48 kHz`)** | `116.7 ms` | **`37.4 ms` (`3.1×` faster = `2.7×` real-time!)** |

---

## What If I Change Something? (4 Concrete Everyday Scenarios & What You Actually See)

1. **The Healthy Sweet Spot (`ConfigureReader = r => r.UseCustomComponents()` + Smooth Koren Tubes):**
   - **What you see & hear:** Every `ECC83`, `EL34`, `300B`, and `KT88` compresses into **1 lean native C# component** with **0 extra matrix rows**. A full 4-tube `KT88` amp simulates `100 ms` of audio in just **`37.4 ms`** (`2.7×` faster than real time!) — zero crackles, instant convergence in `1–3` Newton shots!
2. **Classic Mistake #1 — Forgetting `r => r.UseCustomComponents()` in Your C# Live Audio App:**
   - **What you see & hear:** Your waveforms and numbers are STILL 100% accurate — **but CPU usage triples (`37.4 ms → 116.7 ms`)!** Because `116.7 ms > 100 ms`, a live 4-tube amp falls behind real time and starts **popping and dropping audio frames**!
   - **Why:** Without `UseCustomComponents()`, SPICE expands every pentode into `11` separate behavioral parts with `4` extra internal MNA rows and dozens of expression-tree callbacks per Newton step!
   - **1-Step Fix:** Add that single line `ConfigureReader = reader => reader.UseCustomComponents()` to `SpiceCompileOptions` (zero edits needed to your `.cir` file!).
3. **Classic Mistake #2 — Writing a Custom Behavioral Model With a Sharp `IF(V(g,k) > 0, ...)` Cliff:**
   - **What you see:** Right when a loud guitar chord hits `0 V` on the grid, SPICE stalls for 100 iterations, shrinks the timestep to picoseconds, and throws **`"Timestep too small / Did not converge!"`**!
   - **Why:** A sharp `IF()` creates a sudden cliff where the slope (`gp` or `gm`) jumps discontinuously — Newton's laser pointer bounces back and forth across the cliff forever!
   - **1-Step Fix:** Always use smooth `C¹` math (`log(1 + exp(x))` softplus or `tanh`, just like Norman Koren's equation!) so derivatives bend smoothly everywhere.
4. **Classic Mistake #3 — Leaving a Tube Grid Completely "Floating" (No Resistor to Ground):**
   - **What you see:** SPICE immediately refuses to start `.OP` with a **`"Singular Matrix"`** error!
   - **Why:** Remember how MNA builds a balance table for every node? A wire connected only to a capacitor and a high-impedance grid has NO DC path to `0 V`, so `V(g)` could equally be `+5 V` or `−500 V` — the matrix has infinite solutions!
   - **1-Step Fix:** Always attach a **`470 kΩ – 1 MΩ` grid-leak resistor** from every AC-coupled grid to ground (`0`)!

---

## 3. Guided Exercises in Interactive Lab 13

Open [tube-newton-koren-lab.html](../../interactive/tube-newton-koren-lab.html)
and work through the four guided stories. Each story loads a complete setup and
shows a checkpoint task; the checkpoint turns green when your controls match
the idea. You can also jump directly with `?story=three`, `?story=warm`,
`?story=overdrive`, or `?story=matrix` in the lab URL.

| Story | What it sets up | What to do | Checkpoint proves |
| --- | --- | --- | --- |
| **1. Cold Start (`three`)** | `Vp₀ = 245 V`, `Vgk = −1.35 V`, `Rp = 100 kΩ`, Native C# ON | Drag **Show Up To Newton Step #** through `1 → 2 → 3` and watch the orange tangent segments walk onto the load line | A cold, far-away guess converges in about 3 updates |
| **2. Audio Warm-Start (`warm`)** | `Vp₀ = 165 V`, right next to the `~163 V` answer | Set `Vp₀` within `10 V` of the operating point and watch the KCL error collapse in only `1–2` iterations | Using the previous audio sample as the first guess saves Newton iterations |
| **3. Grid Overdrive (`overdrive`)** | `Vgk = +2.2 V`, deep into positive-grid conduction | Drag `Vgk` above `+1.5 V`, then check that the smooth `X = 30` softplus still converges cleanly | Smooth `C¹` derivatives handle strong nonlinear curvature |
| **4. Matrix X-Ray (`matrix`)** | `UseCustomComponents()` OFF | Uncheck the native toggle to reveal the `5×5` behavioral matrix with `X_int` and `I_BX`, then check it again to collapse to the clean `3×3` stamp | Native C# removes extra internal nodes and speeds up `.TRAN` |

Extra experiments:

1. **Step through Newton one shot at a time:** Drag **Show Up To Newton Step #**
   from `1 → 2 → 3`. Watch the orange tangent line slide down the `ECC83` curve
   and snap onto the purple `100 kΩ` load line!
2. **Slam the grid to `+2.2 V` overdrive:** Click **Story 3**. Even deep inside
   positive-grid compression near the low-voltage knee, the smooth `X = 30`
   softplus derivative converges cleanly without oscillating.
3. **X-ray the MNA matrix:** Uncheck **`r.UseCustomComponents()`** on the left
   card to see the extra orange `X_int` and `I_BX` rows appear in the `5×5`
   matrix, then check it again to collapse back to the `3×3` native stamp!

---

## 4. Run It Yourself in C# or SPICE

### C# Quickstart: Compile Any Tube Netlist with Native `KorenTriode` / `KorenPentode`

Pass `ConfigureReader = r => r.UseCustomComponents()` to `SpiceCompiler` — your
standard `.INCLUDE "standard-analog.lib"` netlist stays 100% unchanged, while
every `ECC83`, `300B`, `EL84`, `EL34`, `6L6GC`, `6V6GT`, and `KT88` compiles to
native C# components automatically:

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.CustomComponents;

var options = new SpiceCompileOptions
{
    ConfigureReader = reader => reader.UseCustomComponents(),
};

var result = SpiceCompiler.CompileText(@"
Native KorenTriode ECC83 Operating Point
.INCLUDE ""standard-analog.lib""
VB b 0 250
RP b p 100k
VG g 0 -1.5
X1 p g 0 ECC83
.OP
.MEAS OP v_plate FIND V(p) AT=0
.END", options);

foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

var triode = result.Model.Circuit.OfType<KorenTriode>().Single();
Console.WriteLine($"Entity: {triode.Name} ({result.Model.Circuit.Count} total entities), V(p) = {result.Model.Measurements["v_plate"][0].Value:F2} V");
```

### SPICE Verification Netlist (`.OP` + `.AC` Small-Signal Derivatives)

Because `TriodeFrequency` and `PentodeFrequency` stamp the exact same analytic
`gm`, `gp`, `gpg2`, `g2m`, and `CGK`/`CGP`/`CPK` derivatives, `.AC` matches
`.OP` and `.TRAN` to 15 digits:

```spice
ECC83 operating point and 1 kHz small-signal gain
.INCLUDE "standard-analog.lib"
VB b 0 250
RP b p 100k
VIN g 0 DC -1.5 AC 1
X1 p g 0 ECC83
.OP
.AC LIN 2 1k 2k
.MEAS OP vp_dc FIND V(p) AT=0
.MEAS AC gain_1k FIND VM(p) AT=1k
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

Here is EVERY single line of our `.OP` + `.AC` verification netlist translated into plain English:

- **Line 1 (`ECC83 operating point and 1 kHz small-signal gain`):** The **title line** naming the test (not a component).
- **Line 2 (`.INCLUDE "standard-analog.lib"`):** Imports the built-in `ECC83` tube definition (automatically upgraded to native C# `KorenTriode` whenever `UseCustomComponents()` is enabled!).
- **Line 3 (`VB b 0 250`):** Connects a steady **`250 V` DC `B+` supply** between node `b` and ground (`0`).
- **Line 4 (`RP b p 100k`):** Connects our **`100 kΩ` plate load resistor** from `+250 V` (`b`) to the tube's plate (`p`) — creating the straight railroad-track load line!
- **Line 5 (`VIN g 0 DC -1.5 AC 1`):** A clever **two-in-one source** on the grid (`g` to `0`)! During `.OP`, it holds the grid at **`−1.5 V` DC** (our exact resting bias point!). Then during `.AC`, it adds a tiny **`1 V` small-signal AC wiggle** right around `−1.5 V` so we can measure the exact voltage gain!
- **Line 6 (`X1 p g 0 ECC83`):** Places our **`ECC83` triode** (`Plate = p`, `Grid = g`, `Cathode = 0`).
- **Line 7 (`.OP`):** Runs **Newton-Raphson** (just like our 3 laser shots above!) to find the exact resting DC plate voltage `V(p)` (`~155 V`) and exact local slopes `gp` and `gm`!
- **Line 8 (`.AC LIN 2 1k 2k`):** Runs a tiny **2-point linear AC frequency check** at `1 kHz` and `2 kHz`, using the EXACT analytic `gm`, `gp`, and `CGK`/`CGP`/`CPK` derivatives stamped by `TriodeFrequency`!
- **Line 9 (`.MEAS OP vp_dc FIND V(p) AT=0`):** Saves the converged DC plate voltage `V(p)` into a named measurement `vp_dc`.
- **Line 10 (`.MEAS AC gain_1k FIND VM(p) AT=1k`):** Saves the AC **Voltage Magnitude (`VM`)** at the plate at `1 kHz` into `gain_1k`! Because our AC input was `1 V`, `VM(p)` directly equals the stage's exact small-signal gain (`~60×`!).
- **Line 11 (`.END`):** Finishes the netlist.

</details>

---

## 5. Beginner FAQ

- **Do I have to rewrite my `.cir` files to use `KorenTriode`?**
  No! Keep writing standard `X1 p g k ECC83` or `X2 p g2 g1 k EL34` with
  `.INCLUDE "standard-analog.lib"`. Without `UseCustomComponents()`, the
  portable behavioral subcircuits run anywhere; with `UseCustomComponents()`,
  they automatically upgrade to native C#.
- **Why does derivative continuity (`C¹`) matter so much for Newton-Raphson?**
  If a model uses a sharp `if (x > 0)` corner where the slope suddenly jumps,
  Newton's tangent line can bounce back and forth across the corner forever
  ("non-convergence"). Smooth `log(1 + exp(x))` transitions guarantee the slope
  changes smoothly everywhere.

---

## Wait, I'm Still Confused! (8 Honest Beginner Questions)

1. **"Wait — why did Newton-Raphson's error drop SO insanely fast (`85 V → 2.1 V → 3.8 mV → 0.0001 mV`) instead of just cutting in half each time?"**
   That magical property is called **quadratic convergence**! Cutting an error in half (`bisection`) takes `20` steps to shrink an error by a million times. With Newton's laser pointer, **the number of correct decimal digits roughly DOUBLES on every single shot** (`1 digit → 2 digits → 4 digits → 8 digits → 16 digits!`) — which is why 3 shots easily nail `0.0001 mV`!
2. **"What does `gp * Vp + I_eq` mean? Why is there an `I_eq` next to `gp * Vp`?"**
   Remember high-school straight lines: **`y = m · x + b`**! A straight line tilted at slope `m` (`gp`) usually does NOT pass through `(0, 0)` — it crosses the vertical axis at some offset `b` (`I_eq = Ip(Vp₀) − gp · Vp₀`)! Physically in SPICE, `gp` is just a plain resistor across the tube pins, and `I_eq` is a plain parallel current source shifting that straight line up or down to kiss the tube curve right at `Vp₀`!
3. **"Wait — if Native `KorenTriode` replaces 8 parts (or 11 parts for `KorenPentode`) with 1 component, does it lose ANY accuracy or drop the inter-electrode Miller capacitors (`CGK`, `CGP`, `CPK`)?"**
   **ZERO accuracy lost!** Look at the table in Section 2: `KorenTriode` and `KorenPentode` compute the **exact same Norman Koren equation** AND include `CGK`, `CGP`, and `CPK` fused straight into their `3×3` / `4×4` stamp — matching the 11-part behavioral `.SUBCKT` down to **15 decimal digits** while running `3.1×` faster!
4. **"What happens if `Vp₀` starts on a crazy awful guess like `−500 V` or `+5,000 V`?"**
   On a real multi-stage tube amp, starting from a wild guess could make the first laser shot overshoot way too far (`e.g. +10,000 V`)! That's why SPICE adds smart guardrails called **voltage limiting / damping** (clamping each single Newton jump to a reasonable size) and **source stepping** (gently ramping `VB` from `0 V` up to `250 V`) so `.OP` reliably locks onto the true bias point!
5. **"Why did the `.AC` netlist say `DC -1.5 AC 1`? Isn't `1 V` AC way too huge for a tube biased at `−1.5 V`?"**
   Awesome catch!! In real life (and in `.TRAN`), `1 V` AC on an `ECC83` grid WOULD clip loudly! **In `.AC` analysis, however, SPICE freezes the circuit into its pure linear tangent slopes (`gp`, `gm`) at `−1.5 V`!** Because a linear circuit scales proportionally (`1 V` in → `60 V` out has the exact same ratio as `1 mV` in → `60 mV` out!), setting `AC 1` is a convenient shortcut so `VM(p)` directly reads out the exact gain (`60`) without dividing!
6. **"Why does `KorenPentode` need a `4×4` stamp while `KorenTriode` only needs a `3×3` stamp?"**
   Simply count the pins! A **triode (`ECC83`)** has **3 pins** (`Plate, Grid, Cathode` → `3×3` table). A **pentode (`EL34` / `KT88`)** has **4 pins** (`Plate, Screen Grid g2, Control Grid g1, Cathode` → `4×4` table). Zero hidden internal nodes in either one!
7. **"What is the difference between the Koren equation, Newton-Raphson, and native `KorenTriode`?"**
   They are three separate layers. The **Koren equation** is the *device law* that predicts `Ip` from `Vp`, `Vg`, and the tube parameters. **Newton-Raphson** is the *solver method* that finds the circuit voltage where that curve crosses the load line. Native **`KorenTriode` / `KorenPentode`** is the *implementation* that computes both the Koren current and its analytic slopes in one C# component instead of 8–11 behavioral parts. Changing the implementation does not change the device law or the converged answer.
8. **"Why does the lab table report KCL error in `µA`? Is a voltage error measured in amps?"**
   At the tube's plate node, Kirchhoff's Current Law says the current supplied by the resistor must equal the current consumed by the tube: `(250 − Vp) / 100 kΩ = Ip(Vp, Vg)`. The mismatch `Ip − I_resistor` is a current, so it is naturally measured in amps (or `µA`). A tiny current mismatch means the node voltage is almost exactly at the solution; the voltage error is roughly `mismatch ÷ (gp + 1/Rp)`.

---

## 30-Second Sanity Check (Predict Before Peeking!)

Guess each answer before reading the solution!

1. **Puzzle 1:** On our `250 V` + `100 kΩ` `ECC83` circuit, at `Vp = 240 V`, the `100 kΩ` resistor supplies **`0.10 mA`** while the `ECC83` wants **`1.66 mA`**. To bring them into agreement, must the true plate voltage `Vp` move **HIGHER** (above `240 V`) or **LOWER** (below `240 V`)?
   - *Answer:* **LOWER (below `240 V`)!** Lowering `Vp` makes the resistor push MORE current `(250 − Vp) ÷ 100 kΩ` AND makes the tube draw LESS current — bringing them smoothly together at `~155 V` (`0.95 mA` each!).
2. **Puzzle 2:** During a `48 kHz` real-time `.TRAN` guitar simulation, why does Newton-Raphson usually converge in just **`1–2` iterations** per sample instead of `3–5`?
   - *Answer:* **Warm starting!** Starting from the previous audio sample's voltage (`Vp[n−1]`, only `20.8 µs` ago) places `Guess 0` right next to the final answer before Shot #1 even fires!
3. **Puzzle 3:** How many extra internal MNA matrix rows does a native C# **`KorenPentode`** (`EL34` / `KT88`) add compared to the 11-element behavioral `.SUBCKT` (`+4` extra rows)?
   - *Answer:* **`0` extra internal rows!** Everything is fused directly into the `4×4` pin stamp (`p, g2, g1, k`).
4. **Puzzle 4:** Why should you NEVER write a raw sharp `if (x > 0)` cliff inside a custom nonlinear SPICE device model?
   - *Answer:* Because a sudden jump in slope breaks **`C¹` continuity**, making Newton-Raphson's straight tangent line bounce back and forth across the corner without converging!
5. **Puzzle 5 (One Newton Shot on Paper):** At `Vp₀ = 240 V`, the tube wants `1.66 mA` and the resistor supplies `0.10 mA`. Suppose the tube's local `gp = 0.0088 mA/V` and the load conductance is `1/Rp = 0.0100 mA/V`. What is the first Newton voltage jump, and what is `Vp₁`?
   - *Answer:* Combined slope = `0.0088 + 0.0100 = 0.0188 mA/V`; mismatch = `1.66 − 0.10 = +1.56 mA`; jump = `−1.56 / 0.0188 = −83.0 V`; so `Vp₁ = 240 − 83 =` **`157 V`**. One tangent shot already cuts the error from `85 V` to about `2 V`!
6. **Puzzle 6 (Name the Three Layers):** You write `X1 p g 0 ECC83` and set `ConfigureReader = r => r.UseCustomComponents()`. Which part is the device law, which part is the solver, and which part is the compiled implementation?
   - *Answer:* **Koren equation** = device law for `Ip(Vp, Vg)`; **Newton-Raphson** = solver that finds the load-line crossing using `gp` and `gm`; **native `KorenTriode`** = optimized C# implementation that evaluates the same equation and analytic derivatives in one component stamp.
