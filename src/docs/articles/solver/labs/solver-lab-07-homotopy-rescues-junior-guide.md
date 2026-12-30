# Solver Lab 7 Guide: Homotopy Rescues — `Gmin` Stepping, Source Stepping & `.NODESET`

[Open Interactive Lab 7](../../../interactive/solver-lab-07-homotopy-rescues.html) · [All 17 Solver Labs](README.md) · [Deep-Dive Chapters: Analyses](../analyses.md) · [`.NODESET`](../../nodeset.md) · [← Lab 6: Newton & `pnjlim`](solver-lab-06-pnjlim-convergence-junior-guide.md) · [Lab 8: `.AC` Complex Matrix →](solver-lab-08-ac-complex-matrix-junior-guide.md)

**What does `SpiceSharp` do when direct `.OP` Newton-Raphson fails to converge after `ITL1` iterations — or when a flip-flop latch has *three* mathematically valid DC operating points?**

It doesn't throw up its hands and quit on the first stumble! Behind the scenes, `BiasingSimulation` climbs an automatic **Homotopy (Continuation) Rescue Ladder**:
1. **Deform the hard circuit into an easy circuit** that has **one obvious, rock-solid DC solution**.
2. **Gradually morph the circuit back to reality** in smooth steps, using each converged answer as a warm-start guess for the very next step!

> **Scrub the continuation slider live!** Open the offline
> [Solver Lab 7 Interactive Playground](../../../interactive/solver-lab-07-homotopy-rescues.html)
> to watch a single easy root split (bifurcate) into 3 flip-flop branches on the classic
> CMOS butterfly diagram, and steer HIGH vs. LOW with `.NODESET`!

---

## If You're Still Confused, Start With These Six Sentences

1. **Direct Newton-Raphson can fail or stall on high-gain feedback loops, latches, and oscillators.** Even with `pnjlim()` ([Lab 6](solver-lab-06-pnjlim-convergence-junior-guide.md)), cold-starting from `0 V` can land in the wrong basin or bounce forever.
2. **Homotopy solves a hard circuit by starting from an easy version and smoothly morphing it back to reality.** Each tiny step starts only millivolts away from the previous converged answer, so Newton converges effortlessly!
3. **`Gmin` Stepping (Rung 2) temporarily wires strong `100 Ω` (`10⁻² S`) bleed resistors from every node to Ground**, flattening wild S-curves into ONE unique root, then gently shrinks `G_diag → 10⁻¹² S` by powers of `10`!
4. **Source Stepping (Rung 3) turns all supplies down to `0%` (`V = 0 V` everywhere is trivially exact!)**, then slowly cranks a dimmer knob `α: 0% → 100%`, backing off `Δα` if any step stumbles!
5. **A symmetric latch (SRAM cell) has THREE exact DC solutions:** `HIGH (5V, 0V)`, `LOW (0V, 5V)`, and a razor-edge unstable balance point right in the middle (`2.5V, 2.5V`)!
6. **`.NODESET` uses a two-pass guide spring (Pass 1 pulls you into a valley; Pass 2 DELETES the spring!),** whereas `.IC` keeps its clamp active at `t = 0+` in `.TRAN` to deterministically launch symmetric CMOS latches!

### What This Lab Is NOT

- **Not leaving fake `100 Ω` shunts in your final answer.** During `Gmin` stepping, the final step ALWAYS removes the extra diagonal conductance (`G_diag = 0`), so the final converged answer solves your 100% unmodified circuit!
- **Not turning `.NODESET` into a permanent voltage source.** If you write `.NODESET V(q)=4.8` on a circuit whose real steady state is `3.1 V`, Pass 2 deletes the spring and SPICE STILL reports the honest `3.1 V`!
- **Not curing truly broken schematics.** Homotopy cannot rescue a `6 V || 5 V` parallel voltage loop ([Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md)) or a disconnected floating island ([Lab 1](solver-lab-01-mna-stamps-junior-guide.md)).
- **Not running on easy circuits.** 95% of everyday circuits pass Rung 1 (Direct Newton) in `3–10` iterations and never even touch Rung 2 or Rung 3!
- **Not random guessing.** Continuation follows a smooth mathematical path (`H(x, α) = 0`) guaranteed to track real physical power-up!

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine balancing a marble inside a **W-shaped wooden bowl** (our CMOS flip-flop latch!):
- The **left valley** is **State LOW (`Q = 0 V, Qb = 5 V`)**.
- The **right valley** is **State HIGH (`Q = 5 V, Qb = 0 V`)**.
- Right in the exact center is a **razor-sharp hilltop (`2.5 V, 2.5 V`)** — mathematically balanced, yet the tiniest breeze knocks the marble into either valley!

Now suppose you're trying to power up a tricky high-gain circuit in pitch darkness and direct Newton keeps missing the valleys and tumbling off the table! Here are `SpiceSharp`'s two genius **Continuation Tricks**:

1. **Trick A — `Gmin` Stepping (Fill the Bowl With Thick Honey, Then Drain It!):**
   Temporarily connect a heavy `100 Ω` drain resistor from every node to Ground. That kills all wild loop gain and squashes the tricky W-shaped bowl into ONE simple U-shaped bowl with a single easy bottom! Drop the marble in — instant convergence! Now drain the honey `10×` at a time (`1 kΩ → 10 kΩ → 100 kΩ → ... → removed!`), gently tracking the marble into a real valley!
2. **Trick B — Source Stepping (Use a Slow Dimmer Switch `0% → 100%`!):**
   Unplug the `5 V` battery (`α = 0%`). With zero power, **every voltage in the entire circuit is guaranteed to be `0.000 V`!** Now slowly twist the dimmer knob up (`5% → 15% → 30% → ... → 100%`). Because every step is just a tiny nudge from the last answer, Newton warm-starts cleanly all the way to full power!

And how do you **choose** whether the marble lands in the **HIGH valley** or the **LOW valley**?
- **`.NODESET` (The Temporary Guide Finger):** In **Pass 1**, you gently push the marble toward the right valley (`Q = 4.8 V`) with a soft spring. Once it settles near the right valley, **Pass 2 lifts your finger completely off the table** so the marble rolls freely to the 100% true unforced bottom (`5.000 V`)!
- **`.IC` (Hold-Until-Go-Time in `.TRAN`):** Clamps the marble firmly at `Q = 5 V, Qb = 0 V` right at `t = 0`, then releases it at `t = 0+` as `.TRAN` begins — guaranteed to hold HIGH even when MOSFET `InitJct` defaults try to pull symmetric `.OP` back to the `2.5 V` hilltop!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every continuation and latch term in Lab 7 decoded in plain English:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **Homotopy (Continuation)** | Solving a hard equation by deforming it into an easy 1-root problem (`α = 0`) and stepping back to reality (`α = 1`). | Turning a dimmer switch slowly from `0%` to `100%` instead of slamming full power on cold! |
| **Bistable Latch (SRAM Cell)** | Two cross-coupled inverters with positive feedback — stores 1 bit of memory (`HIGH` or `LOW`) forever! | A light toggle switch that snaps firmly into ON or OFF. |
| **Metastable Equilibrium** | The mathematically exact `2.5 V / 2.5 V` razor-edge midpoint between `HIGH` and `LOW` — unstable in real hardware! | Balancing a pencil straight up on its sharpened tip. |
| **Bifurcation** | The exact power-supply level (`~30% VDD`) where 1 unique DC solution splits into 3 branches (`LOW`, `Mid`, `HIGH`)! | One highway smoothly splitting into a 3-lane fork in the road. |
| **Butterfly Curve** | Classic plot overlaying Inverter 1's `V_out(V_in)` and Inverter 2's mirrored curve — their crossings are the DC roots! | Two mirrored S-curves forming butterfly wings with 3 crossing dots. |
| **`Gmin` Stepping** | Rung 2 rescue: stamps temporary large diagonal conductance to Ground, then steps it down by factors of `10` to `0`. | Pouring thick honey into a vibrating mechanism to calm it, then draining it away. |
| **Source Stepping (`α`)** | Rung 3 rescue: scales all independent `V` and `I` sources by `α` from `0.0 → 1.0` with adaptive backoff if a step fails. | Bringing up a fragile prototype on a benchtop Variac dimmer dial! |
| **`.NODESET V(n)=val`** | Two-pass DC hint: attaches a temporary Norton spring in Pass 1, then **deletes the spring** in Pass 2! | Pointing a hiker into the right valley, then letting them walk on their own. |
| **`.IC V(n)=val`** | Initial condition for `.TRAN`: clamps node voltage strongly during the `t = 0` start, then releases at `t = 0+`! | Holding a pendulum at `45°` before yelling "Start the stopwatch!" |
| **`IterationModes.Junction`** | SPICE's first cold-start pass (`InitJct`) that initializes BJT/MOSFET internal junctions to safe starter voltages (`Vto`/`Vcrit`). | Pre-warming an engine to safe idle before stepping on the gas. |
| **Basin of Attraction** | Region of starting guesses from which Newton naturally rolls down into one specific valley (`HIGH` vs `LOW`). | The watershed area draining rain into the left lake vs. right lake. |
| **Warm Start** | Using the previous continuation step's converged voltages as Guess 0 for the next step (converging in `2–3` tries!). | Starting a search right where you stood one second ago. |

</details>

---

## Visual Summary: How to Read Both Lab 7 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 7 Bistable S-Curve & Homotopy Path Plot](../../../figures/solver-lab-07-homotopy-rescues-plot.svg) | **Left:** Bistable latch butterfly / S-curve showing all 3 crossings (`LOW`, unstable midpoint, `HIGH`). **Right:** Continuation bifurcation path tracking `V(Q)` cleanly as `α` ramps from `0%` (1 easy root) up to `100%` (3 roots). | Left: count the intersections — at full power there are 3 mathematically legal answers! Right: follow the smooth teal track from `α = 0` up to `α = 1`, noticing how it steers smoothly past the bifurcation fork without ever losing convergence! |
| [Lab 7 CMOS Latch & 3-Rung Rescue Ladder Diagram](../../../figures/solver-lab-07-homotopy-rescues-diagram.svg) | **Left:** Cross-coupled CMOS SRAM latch (`Inverter 1 ↔ Inverter 2`) above its **double-well energy landscape** (`LOW` valley, red `2.5 V` hilltop, `HIGH` valley). **Right:** `SpiceSharp`'s **3-Rung Rescue Ladder** (`Direct Newton → Gmin Stepping → Source Stepping`) + Two-Pass `.NODESET` summary box. | Left: picture every `.OP` solve as dropping a marble onto that double-well curve! Right: trace the exact escalation sequence `BiasingSimulation` follows automatically when direct Newton fails. |

---

## 1. SpiceSharp's 3-Rung DC `.OP` Rescue Ladder

Whenever you run `.OP` (or the initial DC operating point before `.AC` and `.TRAN`), `SpiceSharp` tries up to three strategies in sequence ([Analysis Algorithms](../analyses.md#core-biasing-algorithm)):

| Rung | Algorithm in `SpiceSharp` | How It Deforms the Circuit | Why It Rescues Hard Circuits |
| :---: | --- | --- | --- |
| **#1** | **Direct Newton-Raphson** | Real circuit (`Gmin = 1e-12 S`, full `100%` supplies) | Fastest (`3–10` iterations on ~95% of circuits) |
| **#2** | **Diagonal `Gmin` Stepping** | Temporarily adds huge conductance (`~10⁻² S`, i.e. `100 Ω`!) from every node to Ground, then steps `G_diag → 0` by factors of `10` | Heavy ground shunts kill high loop gain and flatten S-curves into **1 unique root**! |
| **#3** | **Source Stepping (`α: 0% → 100%`)** | Scales all independent `V` and `I` sources by `α = 0` (where `v = 0 V` everywhere is exact!), then ramps `α → 1.0` | Tracks power-up smoothly from `0 V` up to full `VDD`, backing off `Δα` if any step stumbles! |

> **Everyday Intuition — Why Rung 2 (`Gmin`) Runs Before Rung 3 (`Source Stepping`)!**
> In `Gmin` stepping, all power supplies are ALREADY at `100%`, so transistors stay biased near their real operating regions while the shunts gently turn off (`10⁻² → 10⁻³ → ... → 0`, usually just `10` quick steps!). Source stepping is the heavier "ultimate parachute" for circuits that still refuse to converge — ramping smoothly from `0%` power up to `100%`!

![Solver Lab 7 figure showing a 3-equilibrium bistable latch S-curve on the left and the continuation homotopy path ramping safely from alpha=0 to alpha=1 on the right.](../../../figures/solver-lab-07-homotopy-rescues-plot.svg)

![Solver Lab 7 diagram showing the symmetric CMOS SRAM latch double-well energy landscape on the left and SpiceSharp's three-rung homotopy ladder plus two-pass NODESET springs on the right.](../../../figures/solver-lab-07-homotopy-rescues-diagram.svg)

---

## 2. `.NODESET` vs. `.IC`: How Two-Pass Springs Steer Flip-Flops & Latches

Suppose you simulate two identical cross-coupled inverters or transistors (an SRAM cell or bistable multivibrator) powered by `5 V`:
- By pure symmetry, **`V(Q) = 2.50 V, V(Qbar) = 2.50 V`** satisfies every KCL equation to 16 decimal places!
- In real life, thermal noise instantly tips that razor-edge metastable point into either **`Q = HIGH (5.0 V), Qbar = LOW (0.0 V)`** or **`Q = LOW, Qbar = HIGH`**.

How do you tell SPICE which stable latch state you want *without* permanently forcing the node to an artificial voltage? Use **[`.NODESET`](../../nodeset.md)** or **[`.IC`](../../ic.md)**!

| Directive | Pass 1 (Initial Solve) | Pass 2 / `t = 0+` | Best Use Case |
| --- | --- | --- | --- |
| **`.NODESET V(q)=4.8`** | Attaches Norton guide spring (`G_ns` + `G_ns·4.8`) pulling `q` toward `4.8 V` | **Deletes spring completely!** Re-solves unforced `.OP` from that warm start | Steering `.OP` bias hints without altering true DC equilibrium |
| **`.IC V(q)=5 V(qb)=0`** | Clamps `q = 5 V, qb = 0 V` firmly at `t = 0` | Releases clamp as `.TRAN` marches into `t > 0` | Deterministically launching symmetric CMOS latches & oscillators in `.TRAN`! |

---

## Slow-Motion Freeze-Frame: Watch a `.NODESET` Guide Spring Work in Two Passes!

Suppose our latch's true HIGH valley sits at `V(q) = 5.00 V, V(qb) = 0.00 V`, and we write **`.NODESET V(q)=4.2`** (not even exact — just pointing into the right valley!):

```text
Pass 1 (Guide Spring ATTACHED: G_ns = 1.0 S resistor + 4.2 A current source at node q):
  • Matrix stamps:   Y[q, q] += 1.0 S,   RHS[q] += 4.2 A
  • That strong 1 Ω spring overpowers the metastable 2.5 V symmetry and pulls q -> ~4.20 V!
  • Inverter 2 sees q = 4.20 V (HIGH!) and immediately drives qb -> 0.01 V (LOW)!
  • Pass 1 converges cleanly at (q = 4.20 V, qb = 0.01 V) — firmly INSIDE the HIGH valley!

Pass 2 (Guide Spring DELETED! G_ns = 0, RHS spring = 0):
  • SpiceSharp removes the 1 Ω spring completely and warm-starts Newton from (4.20 V, 0.01 V).
  • Inverter 1 sees qb = 0.01 V (LOW!) and drives q all the way up to 5.0000 V!
  • Inverter 2 sees q = 5.0000 V and locks qb at 0.0000 V!
  • Pass 2 converges in 2 iterations to the 100% authentic, unforced equilibrium: (5.0000 V, 0.0000 V)!
```

---

## What If I Break It? (4 Concrete Everyday Scenarios & What Actually Happens)

### Scenario 1 — The Healthy Sweet Spot: Symmetric CMOS Latch With `.IC V(q)=5 V(qb)=0`
- **What's happening:** `.IC` breaks the exact symmetry cleanly at `t = 0`, and `.TRAN` releases the clamp so the latch sustains `Q = 5.00 V, Qb = 0.00 V` purely through its own MOSFET feedback!
- **What you measure:** Rock-solid `v_q = 5.000 V` and `v_qb = 0.000 V` at `t = 20 µs` (and swapping `.IC V(q)=0 V(qb)=5` flips cleanly to `0.000 V / 5.000 V`!).

### Scenario 2 — Beginner Mistake #1: Running a 100%-Symmetric Latch With ZERO `.IC` / `.NODESET`!
- **What goes wrong:** Every transistor `MP1 == MP2` and `MN1 == MN2` has identical floating-point parameters down to bit 53!
- **What you actually see:** Because digital simulation has zero thermal noise, SPICE sits dead-still on the razor-edge hilltop **`V(q) = 2.500 V, V(qb) = 2.500 V`** forever (or oscillates unpredictably on rounding bits)!
- **The 1-step fix:** Always seed symmetric latches, flip-flops, and ring/LC oscillators with `.IC` (or a tiny `1%` asymmetry / startup pulse)!

### Scenario 3 — Beginner Mistake #2: Using `.IC` With an Impossible Voltage on a Voltage Source Node!
- **What goes wrong:** You write `V1 in 0 5` AND `.IC V(in)=0`!
- **What you actually see:** At `t = 0`, `.IC`'s strong forcing clamp fights the `5 V` voltage source head-on — injecting a giant fake `1,000 A` current spike at `t = 0+`!
- **The 1-step fix:** Only put `.IC` on internal state nodes (like capacitor plates or latch outputs `q`, `qb`), NEVER directly across an ideal voltage source!

### Scenario 4 — Beginner Mistake #3: Expecting `.NODESET` Alone to Override MOSFET `InitJct` on a 100%-Symmetric Latch!
- **What goes wrong:** You put `.NODESET V(q)=4.8` on a perfectly identical 4-MOSFET latch during `.OP`.
- **What you actually see:** During `IterationModes.Junction` (Iteration 0), `SpiceSharp`'s `MOSFET` initializes internal `Vgs` / `Vds` to fixed device defaults, which can drag a 100%-symmetric latch right back to `2.50 V`!
- **The 1-step fix:** For symmetric MOSFET/BJT latches, use **`.IC V(q)=5 V(qb)=0`** with `.TRAN` (or add a tiny realistic mismatch like `W=2.01u` on `MN1`)!

---

## 3. Guided Exercises in Interactive Lab 7

Open [solver-lab-07-homotopy-rescues.html](../../../interactive/solver-lab-07-homotopy-rescues.html) and try:

1. **Count the 3 Butterfly Intersections:** Click **Story 1**. At `100% VDD`, count the 3 crossings of the Teal and Indigo inverter curves: top-left (`Q LOW`), center (`2.50 V` unstable), and bottom-right (`Q HIGH`).
2. **Scrub `Gmin` & Source Stepping from `0% → 100%`:** Click **Story 2** or **Story 3**, then drag **Continuation Progress** from `0%` up to `100%`. Watch the two curves start with **only 1 intersection** and smoothly fold into 3 intersections around `30%`!
3. **Flip the Latch With `.NODESET`:** Click **`.NODESET V(Q)=0.2 (LOW)`** vs. **`.NODESET V(Q)=4.8 (HIGH)`** on the left card and watch the converged operating point jump cleanly between the two stable corners!

---

## 4. Run It Yourself in SPICE & C#

### A. Steer a Symmetric 4-MOSFET CMOS SRAM Latch Into State HIGH

```spice
Solver Lab 07 - Symmetric 4-MOSFET CMOS SRAM Latch Steered Into HIGH State
VDD vdd 0 5
MP1 q  qb vdd vdd PMOS_LATCH L=1u W=4u
MN1 q  qb 0   0   NMOS_LATCH L=1u W=2u
MP2 qb q  vdd vdd PMOS_LATCH L=1u W=4u
MN2 qb q  0   0   NMOS_LATCH L=1u W=2u
.MODEL PMOS_LATCH PMOS(VTO=-0.8 KP=60u LAMBDA=0.02)
.MODEL NMOS_LATCH NMOS(VTO=0.8  KP=120u LAMBDA=0.02)
.IC V(q)=5 V(qb)=0
.TRAN 1u 20u
.MEAS TRAN v_q  FIND V(q)  AT=20u
.MEAS TRAN v_qb FIND V(qb) AT=20u
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Solver Lab 07 - Symmetric...` | **Title line.** Names our 4-MOSFET CMOS SRAM memory cell. |
| **2** | `VDD vdd 0 5` | **`5 V` digital power rail.** |
| **3–4** | `MP1, MN1` | **Inverter 1:** reads `qb` on its gates, drives `q` HIGH (`5 V`) or LOW (`0 V`). |
| **5–6** | `MP2, MN2` | **Inverter 2 (100% identical!):** reads `q` on its gates, drives `qb` opposite! |
| **7–8** | `.MODEL PMOS_LATCH / NMOS_LATCH` | Matched Level-1 CMOS models (`\|VTO\| = 0.8 V`, PMOS `2×` wider to balance hole vs. electron mobility!). |
| **9** | `.IC V(q)=5 V(qb)=0` | **Initial-condition steer:** launches the latch cleanly into the HIGH valley at `t = 0`, then lets go! |
| **10–12** | `.TRAN` & `.MEAS` | Runs `20 µs` unforced to prove the latch holds `v_q = 5.000 V, v_qb = 0.000 V` on its own! |
| **13** | `.END` | **End of netlist.** |

</details>

### B. C# Quickstart: Verify Both Stable Basins (HIGH vs. LOW)

```csharp
using System;
using SpiceSharpParser;

string MakeLatch(int qInit, int qbInit) => $@"CMOS Latch Q={qInit}
VDD vdd 0 5
MP1 q  qb vdd vdd PMOS_LATCH L=1u W=4u
MN1 q  qb 0   0   NMOS_LATCH L=1u W=2u
MP2 qb q  vdd vdd PMOS_LATCH L=1u W=4u
MN2 qb q  0   0   NMOS_LATCH L=1u W=2u
.MODEL PMOS_LATCH PMOS(VTO=-0.8 KP=60u LAMBDA=0.02)
.MODEL NMOS_LATCH NMOS(VTO=0.8  KP=120u LAMBDA=0.02)
.IC V(q)={qInit} V(qb)={qbInit}
.TRAN 1u 20u
.MEAS TRAN v_q  FIND V(q)  AT=20u
.MEAS TRAN v_qb FIND V(qb) AT=20u
.END";

foreach (var (q0, qb0) in new[] { (5, 0), (0, 5) })
{
    var res = SpiceCompiler.CompileText(MakeLatch(q0, qb0));
    foreach (var sim in res.Model.Simulations) sim.Execute(res.Model.Circuit);
    Console.WriteLine($"Init ({q0}V,{qb0}V) -> Held at 20us: Q={res.Model.Measurements["v_q"][0].Value:F2} V, Qb={res.Model.Measurements["v_qb"][0].Value:F2} V");
}
```

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. When a real `.cir` fails `.OP` convergence, what should I check first?**
  90% of `.OP` failures come from: (1) missing DC path to Ground ([Lab 1](solver-lab-01-mna-stamps-junior-guide.md) / [Lab 13](solver-lab-13-parser-compiler-pipeline-junior-guide.md)), (2) unrealistic ideal switches or `if()` behavioral cliffs ([Lab 12](solver-lab-12-behavioral-autodiff-junior-guide.md)), or (3) missing `.NODESET` / `.IC` on a high-gain oscillator or latch.
- **2. Can I tune `Gmin` stepping or source stepping from `.OPTIONS`?**
  Yes! Options like `GMINSTEPS` and `SRCSTEPS` control how many continuation steps SPICE takes if Rung 1 fails (setting `GMINSTEPS=0` disables Rung 2; `SRCSTEPS=0` disables Rung 3).
- **3. Why do oscillators often sit dead flat in `.TRAN` unless you use `.IC` or a `UIC` / startup ramp?**
  For the exact same reason as our symmetric latch! An LC or Wien-bridge oscillator has a mathematically exact `0 V` DC balance point. Starting `.TRAN` from `.OP` puts it dead-center on that equilibrium with zero noise to kick-start oscillation — adding `.IC V(out)=0.1` or ramping `VCC` from `0 → 12 V` via `PWL` kicks it right to life!
- **4. How do I tell if `.NODESET` actually changed my circuit's physics?**
  It **cannot**! Because Pass 2 completely removes the `.NODESET` spring before finalizing `.OP`, the final output ALWAYS satisfies the unmodified circuit's KCL equations — `.NODESET` can only select *which* valid solution you land on!
- **5. Once `.OP` has found the exact DC operating point, how does `.AC` sweep 1,000 frequencies in less than a millisecond without running a single extra Newton iteration?**
  Welcome to Track 3! Open [Lab 8: `.AC` Small-Signal Linearization & `Complex` Matrices →](solver-lab-08-ac-complex-matrix-junior-guide.md)!

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** Why does Source Stepping start at `α = 0` (`0%` supply voltages) instead of `α = 50%`?
   - *Peek:* Because at `α = 0`, all independent sources are `0 V / 0 A`, so **`v = 0.000 V` everywhere is guaranteed to be an exact, effortless starting solution**!
2. **Puzzle 2:** You put `.NODESET V(out)=10` on a simple `1 kΩ + 1 kΩ` voltage divider powered by `6 V` (true answer `3.0 V`). What does `.OP` report for `V(out)`?
   - *Peek:* **`3.000 V`**! Pass 1 pulls `out` near `10 V`, then Pass 2 **deletes the spring** and solves the unmodified divider right back to `3.000 V`!
3. **Puzzle 3:** In `Gmin` stepping, why do heavy temporary ground shunts (`100 Ω` at every node) make a tricky multi-root latch turn into a single easy root?
   - *Peek:* Heavy ground shunts load down every inverter's output, dropping the loop gain below `1×` — and without loop gain `> 1`, positive feedback cannot fold into 3 roots!
4. **Puzzle 4:** What are the 3 rungs of `SpiceSharp`'s `.OP` rescue ladder, in exact order?
   - *Peek:* **1. Direct Newton-Raphson → 2. Diagonal `Gmin` Stepping → 3. Source Stepping (`α: 0% → 100%`)**!
