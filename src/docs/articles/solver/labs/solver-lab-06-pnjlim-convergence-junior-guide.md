# Solver Lab 6 Guide: Why Raw Newton Explodes on Diodes — `pnjlim` & Dual Convergence

[Open Interactive Lab 6](../../../interactive/solver-lab-06-pnjlim-convergence.html) · [All 17 Solver Labs](README.md) · [Deep-Dive Chapter: Convergence System](../newton.md) · [← Lab 5: Companion Stamp](solver-lab-05-nonlinear-companion-junior-guide.md) · [Lab 7: Homotopy Rescues →](solver-lab-07-homotopy-rescues-junior-guide.md)

**Try solving the simplest nonlinear circuit in electronics with textbook Newton-Raphson:**
`V1 = 5 V` → `R1 = 1 kΩ` → Silicon Diode `D1` (`Is = 1e-14 A`, `Vt = 25.85 mV`), starting from SPICE's default cold guess **`V₀ = 0.00 V`**.

1. At `V₀ = 0 V`, the diode curve is practically flat ($G_{\text{eq}} = I_S / V_T \approx 0.39\text{ pS}$, an open circuit!).
2. So on **Iteration #1**, the linear matrix sees a `5 V` battery into an open circuit and cheerfully outputs **`V₁ = +5.000 V`**!
3. Plug `V₁ = 5.000 V` into the Shockley diode equation:
   $$I_D = 10^{-14} \cdot e^{5.000 / 0.02585} = 10^{-14} \cdot e^{193.4} \approx \mathbf{1.9 \times 10^{70}\text{ Amps!}}$$
   *(On a `19 V` or `24 V` supply, $e^{24 / 0.02585} = e^{928} = \infty$ — immediate IEEE-754 `double` overflow and `NaN` matrix crash!)*
4. Even worse, if it doesn't overflow `double`, each Newton step sliding down a pure exponential $e^{V / V_T}$ only moves left by **one thermal voltage $V_T = 25.85\text{ mV}$ per iteration** — needing **173 iterations** from `5 V` (and crashing straight past SPICE's `ITL1 = 100` iteration limit)!

> **Toggle `pnjlim` ON and OFF live!** Open the offline
> [Solver Lab 6 Interactive Playground](../../../interactive/solver-lab-06-pnjlim-convergence.html)
> to watch `173` agonizing crawl steps collapse to **7 iterations** with one
> legendary 10-line function from 1975 Berkeley SPICE!

---

## If You're Still Confused, Start With These Six Sentences

1. **Cold-starting a silicon diode at `0 V` tricks raw Newton into jumping straight to the full supply voltage (`5 V` or `24 V`).** Because the diode is nearly OFF at `0 V`, Iteration 1 thinks the diode is an open circuit!
2. **An exponential curve explodes violently above `0.8 V`.** At `+5 V`, `exp(5 / 0.02585)` yields **`1.9 × 10⁷⁰ Amps`**; at `+24 V`, it overflows 64-bit floating-point (`> 1.8 × 10³⁰⁸`) straight to **`Infinity` / `NaN`**!
3. **Even without overflowing, sliding back down an exponential takes forever (`173+` steps).** The tangent to `e^(V/Vt)` ALWAYS hits the X-axis exactly **`1 · Vt = 25.85 mV`** to the left — forcing a snail's crawl that crashes `ITL1 = 100`!
4. **SPICE's `pnjlim()` function intercepts wild voltage proposals and compresses them logarithmically.** Whenever `V_raw` shoots past `V_crit ≈ 0.614 V`, `pnjlim()` maps `+5.0 V` smoothly down to `~0.75 V`, landing right inside the 7-step quadratic convergence zone!
5. **`SpiceSharp` NEVER stops iterating just because `|ΔV|` looks small.** If `pnjlim()` clamped a jump, `|V_new − V_old|` can look artificially tiny even when diode current is wildly wrong!
6. **That is why `SpiceSharp` enforces a Dual Convergence Gate:** BOTH node voltages (`|ΔV| ≤ RELTOL·|V| + VNTOL`) AND every nonlinear device's branch current (`|Î_linear − I_true| ≤ RELTOL·|I| + ABSTOL`) must pass before Newton declares victory!

### What This Lab Is NOT

- **Not changing the final converged voltage of the diode.** `pnjlim()` ONLY damps intermediate Newton guesses; once `|V_raw − V_old| < 2·Vt`, `pnjlim()` steps completely out of the way so the final answer is 100% exact!
- **Not a dumb hard ceiling like `Math.Min(v, 0.8)`.** A hard clamp breaks whenever a high-current power diode genuinely operates at `1.1 V` or `1.4 V`! Logarithmic compression lets `V` climb smoothly as high as needed without overflowing.
- **Not only for 2-pin diodes.** Every BJT base-emitter / base-collector junction and MOSFET bulk diode in `SpiceSharp` calls the exact same `Semiconductor.LimitJunction()` (`pnjlim`) helper!
- **Not able to rescue multi-state flip-flops or positive-feedback latches by itself.** When a circuit has 3 distinct DC roots or gets trapped in a valley, SPICE escalates to Homotopy Continuation ([Lab 7](solver-lab-07-homotopy-rescues-junior-guide.md))!
- **Not needed on linear resistors.** Linear circuits converge in 1 step and never overshoot.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine driving a rocket car down a desert highway toward a **brick wall located at mile `0.70`** (the silicon diode's `0.7 V` turn-on wall!).

- **At mile `0.00` (cold start):** The road ahead looks completely flat and empty (`0.39 pS` open circuit!). Your autopilot floors the gas pedal and aims straight for **mile `24.00`** (the `24 V` battery)!
- **Without `pnjlim()`:** You blast **23.3 miles INSIDE the brick wall**, where the wall pushes back with **`10⁴⁰³` tons of force** — instantly disintegrating the computer into `NaN`! And even on a gentler `5.00`-mile overshoot, the autopilot only knows how to reverse **one tiny inch (`25.85 mV`) per turn** — taking **173 turns** to back out of the brick wall and giving up in frustration at turn `100` (`ITL1`)!
- **With `pnjlim()` (The Logarithmic Shock Absorber):**
  SPICE places a smart spring bumper right at **mile `0.614` (`V_crit`)**. The instant the autopilot tries to jump past `0.614`, the bumper says:
  > *"Whoa, `5.00 V` is way too fast! Let's take the **logarithm** of that jump instead and gently set you down at **`0.750 V`**!"*
  At `0.750 V`, you're barely `0.05 V` past the real operating point — the diode's real slope wakes up, and **6 tiny hops later** you are parked dead-on the exact answer to 10 decimal places!

And why does `SpiceSharp` need a **Dual Referee** (`|ΔV|` AND `|Î − I|`)?
Suppose the bumper slows your car down so you only move `0.1 mm` on one turn. If a lazy referee only checks *"Did the car move less than `1 mm`?"*, the referee waves the checkered flag while you're still miles off in current! Adding **Gate 2 (`IConvergenceBehavior`)** forces the referee to ALSO check: *"Does the wall's real force (`I_true`) actually match our linear prediction (`Î`)?"* Only when BOTH agree does Newton stop!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every convergence knob and math term in Lab 6 decoded in plain English:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`pnjlim()` (`LimitJunction`)** | 1975 Berkeley SPICE function that logarithmically compresses wild positive Newton voltage jumps on PN junctions. | A smart logarithmic shock absorber stopping a rocket car at a brick wall. |
| **Critical Voltage (`V_crit`)** | $V_T \ln(V_T / (\sqrt{2} I_S)) \approx 0.6145\text{ V}$ — exact knee where the diode's exponential curve bends sharpest! | The "Watch Out — Steep Curve Ahead!" road sign right before the wall. |
| **IEEE-754 `double` Overflow** | Numbers above `~1.8 × 10³⁰⁸` (i.e. `exp(709.8)`) overflow into `+Infinity`, turning matrix math into `NaN`! | A car odometer exploding past `999,999` into error symbols. |
| **Exponential Crawl (`−1 · V_T`)** | For `e^(V/Vt)`, `V − f(V)/f'(V) = V − Vt` — raw Newton only crawls left by `25.85 mV` per step! | Backing out of a 5-meter snowbank one millimeter per pull. |
| **`RELTOL` (default `1e-3`)** | Relative convergence tolerance (`0.1%`): allows up to `0.1%` error on large voltages and currents. | Measuring a `100 V` rail to within `0.1 V` (tighten to `1e-4` for audio!). |
| **`VNTOL` (default `1e-6 V`)** | Absolute voltage tolerance (`1 µV`): floor so voltages near `0.000 V` can still converge! | Letting a scale stop once it is within `1 microvolt` of zero. |
| **`ABSTOL` (default `1e-12 A`)** | Absolute current tolerance (`1 pA`): floor so tiny microamp/picoamp branches can still converge! | Letting a water meter stop once leakage is under `1 trillionth of an amp`. |
| **`ITL1` (default `100`)** | Maximum Newton iterations allowed during `.OP` DC operating point before escalating or failing. | Maximum tries allowed on a math test before calling for help. |
| **`ITL2` (default `50`)** | Maximum Newton iterations per step during a `.DC` transfer sweep. | Tighter try budget because the previous DC step is already a warm start! |
| **`ITL4` (default `10`)** | Maximum Newton iterations per timestep during `.TRAN` before rejecting & shrinking `Δt / 8`! | Quick cutoff so `.TRAN` shrinks `dt` instead of spinning forever. |
| **`IConvergenceBehavior`** | `SpiceSharp` C# interface where nonlinear devices run Gate 2 (`\|Î − I_true\| ≤ tol`) after every solve! | The second quality inspector checking currents, not just voltages. |
| **Softplus (`log(1 + e^u)`)** | Overflow-safe smooth ramp used in `KorenTriode` so tube equations grow gently and never overflow `double`! | A smooth skateboard ramp that stays tame even at `+500 V`! |

</details>

---

## Visual Summary: How to Read Both Lab 6 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 6 `pnjlim` vs. Raw Newton Convergence Plot](../../../figures/solver-lab-06-pnjlim-convergence-plot.svg) | Iteration-by-iteration comparison of diode voltage `V_k` starting from `V₀ = 0 V` on a `5 V` supply: orange dashed **Raw Newton** spikes straight to `+5.00 V` and crawls down in a boring straight ramp (`−25.85 mV` per step, crashing `ITL1 = 100`!), while teal **`pnjlim()`** bends neatly to `0.75 V` and locks onto the exact root in **7 steps**! | Notice the dramatic flat staircase slope of Raw Newton (`−25.85 mV/step`): from `5.0 V` down to `0.7 V` is `4.3 V ÷ 0.02585 V = 166+` steps BEFORE quadratic convergence even starts! |
| [Lab 6 Compression Curve & Dual-Gate Diagram](../../../figures/solver-lab-06-pnjlim-convergence-diagram.svg) | **Left:** Exact `pnjlim()` mapping curve (`V_raw` `0 → 24 V` on X vs. `V_used` on Y): 1:1 straight line up to `V_crit = 0.614 V`, then logarithmic shelf mapping `5 V → 0.747 V` and even `24 V → 0.790 V`! **Right:** 3-box **Dual Convergence Gate** (**Gate 1 `\|ΔV\|` → Gate 2 `\|Î − I\|` → `ITL1/2/4` Budget**). | Left: see why `24 V` never overflows `exp()` — `pnjlim()` turns a catastrophic `24.0 V` proposal into a calm `0.79 V` test! Right: remember BOTH Gate 1 AND Gate 2 must return `true`! |

---

## 1. How `SpiceSharp`'s `pnjlim` (PN-Junction Step Limiter) Works

Inside `SpiceSharp.Components.Semiconductors.Semiconductor.LimitJunction`, every diode, BJT base-emitter/base-collector junction, and MOSFET bulk diode passes the matrix's raw voltage proposal `V_raw` through **`pnjlim(V_raw, V_old)`** *before* accepting it:

- Define the **critical knee voltage** $V_{\text{crit}}$ where the diode curve bends sharpest (radius of curvature is minimum):
  $$V_{\text{crit}} = V_T \ln\!\left(\frac{V_T}{\sqrt{2}\, I_S}\right) \approx 0.6145\text{ V}$$
- Whenever `V_raw > V_crit` and the step jumps by more than `2 · Vt` (`~52 mV`), **compress the overshoot logarithmically**:
  $$V_{\text{used}} = V_{\text{old}} + V_T \ln\!\left(1 + \frac{V_{\text{raw}} - V_{\text{old}}}{V_T}\right)$$

Check what happens to that catastrophic `+5.000 V` jump on Step 1!
Instead of `5.000 V` ($1.9 \times 10^{70}\text{ A}$), `pnjlim` maps it smoothly to **`~0.750 V`** (`38 mA`) — right inside the quadratic convergence zone, where Newton finishes to 6-digit accuracy in **6 more steps**!

> **Everyday Intuition — Why Logarithms Beat Hard Clamps Every Time!**
> Why take `ln(...)` instead of simply clamping at `0.8 V`? Because `ln()` is the **exact mathematical inverse of `exp()`**! When the matrix says *"Current needs to grow `100×` larger"* (`V_raw` jumps wildly), `V_T · ln(...)` advances the diode voltage by the **exact handful of millivolts** needed to make `exp(V / V_T)` grow gently — without EVER overflowing `double` AND without blocking a real `1.2 V` high-current diode!

![Solver Lab 6 figure comparing raw unclamped Newton jumping to 5 V and crawling backward 25.85 mV per step against pnjlim logarithmic damping converging cleanly in 7 iterations.](../../../figures/solver-lab-06-pnjlim-convergence-plot.svg)

![Solver Lab 6 diagram showing the pnjlim logarithmic compression curve from 0 to 24 V on the left and the Dual Convergence Gate pipeline on the right.](../../../figures/solver-lab-06-pnjlim-convergence-diagram.svg)

---

## 2. Why `SpiceSharp` Uses a Dual Convergence Check (`|ΔV|` AND `|Î − I|`)

When does Newton stop iterating? Beginners often check only whether the voltage stopped moving: $|V_{k+1} - V_k| < \text{tol}$.

On a steep diode curve (or when `pnjlim` damped the voltage step!), **a tiny voltage difference can still hide a huge current mismatch!** Therefore `SpiceSharp` requires **both** tests to pass on every node and nonlinear device ([Convergence System](../newton.md)):

| Check | Formula in `SpiceSharp` | Option Knobs (`.OPTIONS`) | Why It's Needed |
| --- | --- | --- | --- |
| **1. Node Voltage Test** | $\|V_{k+1} - V_k\| \le \text{RELTOL} \cdot \max(\|V_{k+1}\|,\|V_k\|) + \text{VNTOL}$ | `RELTOL=1e-3`<br>`VNTOL=1e-6` (`1 µV`) | Ensures node & branch voltages settled |
| **2. Device Current Test** | $\|\hat{I}_{\text{linear}}(V_{k+1}) - I_{\text{true}}(V_{k+1})\| \le \text{RELTOL}\cdot \|I\| + \text{ABSTOL}$ | `RELTOL=1e-3`<br>`ABSTOL=1e-12` (`1 pA`) | Prevents `pnjlim` step-clamping from faking early convergence! |
| **Iteration Budgets** | DC `.OP` limit / DC Sweep / `.TRAN` step limit | `ITL1=100`, `ITL2=50`, `ITL4=10` | Guards against infinite oscillation |

---

## Slow-Motion Freeze-Frame: Watch `5 V` Through `1 kΩ` Into a Diode — Raw vs. `pnjlim()`!

Trace our exact circuit (`V1 = 5.0 V`, `R1 = 1 kΩ`, `D1: Is = 1e-14 A, Vt = 25.85 mV`) starting cold at **`V₀ = 0.000 V`**:

### Iteration 1 — Matrix Proposes `V_raw = +5.000 V`!
```text
• Without pnjlim():
    V_used = 5.000 V  -->  I_D = 1e-14 × exp(193.42) = 1.9 × 10^70 Amps!
    Next Newton step:  V₂ = 5.000 - 0.02585 = 4.97415 V  (172 MORE steps to go!)
    Iteration 100:     Still stuck at V = 2.44 V  -->  CRASHES ITL1 = 100!

• WITH pnjlim():
    V_raw (5.000 V) > V_crit (0.6145 V)  -->  Triggers logarithmic limiter!
    V_used = 0.6145 + 0.02585 × ln(1 + (5.000 - 0.6145) / 0.02585)
           = 0.6145 + 0.02585 × ln(170.65)
           = 0.6145 + 0.02585 × 5.140
           = 0.7474 V!!   (Safe 36 mA — NO overflow, NO 173-step crawl!)
```

### Iterations 2 → 7 — Quadratic Lock-On!
```text
• Iter 2: V = 0.7474 V  -->  0.7222 V  (error shrinking fast!)
• Iter 3: V = 0.7222 V  -->  0.7014 V
• Iter 4: V = 0.7014 V  -->  0.6911 V
• Iter 5: V = 0.6911 V  -->  0.6897 V  (within 0.1 mV!)
• Iter 6: V = 0.6897 V  -->  0.68967 V (Gate 1 |ΔV| PASS, Gate 2 |Î - I| PASS!)
• Iter 7: CONVERGED!  I_R = I_D = 4.3103 mA!
```
**Result:** One 10-line logarithm cut **`173+` failed iterations** down to **`7` exact iterations** — and handles even a **`24 V`** or **`500 V`** supply without breaking a sweat!

---

## What If I Break It? (4 Concrete Everyday Scenarios & What Actually Happens)

### Scenario 1 — The Healthy Sweet Spot: `pnjlim()` ON + Dual Convergence Gate
- **What's happening:** Every wild initial jump (`5 V`, `24 V`, `250 V`) is compressed gently near `V_crit`, then quadratic Newton converges in `6–8` steps and verifies BOTH voltage and current KCL!
- **What you measure:** Exact `V(d)` and `I(R1)` to `0.01%` or better on the very first attempt.

### Scenario 2 — Beginner Mistake #1: Writing `Math.Exp(v / vt)` in a Custom Component With No Limiter!
- **What goes wrong:** You build a custom diode or BJT model in C# and skip `pnjlim` / `C¹` linear continuation!
- **What you actually see:** It works fine on `1 V` test benches — then the first time someone feeds `24 V` into it, Iteration 1 hits `Math.Exp(928) = double.PositiveInfinity`, poisoning the matrix with `NaN`!
- **The 1-step fix:** Either call `Semiconductor.LimitJunction()` (for PN junctions) or cap the exponent smoothly with **`C¹` linear tangent continuation** above `|x| > 20` (just like `AudioSoftClipper` in [Lab 17](solver-lab-17-custom-audio-component-junior-guide.md)!)!

### Scenario 3 — Beginner Mistake #2: Setting `.OPTIONS RELTOL=1e-12` Everywhere!
- **What goes wrong:** You think *"Tighter tolerance is always better — let's ask for `12` digits of accuracy!"*
- **What you actually see:** Floating-point rounding noise near `1e-15` prevents Newton from ever satisfying `1e-12` on large circuits, causing unnecessary `ITL1` / `ITL4` failures and `10×` slower `.TRAN` runs!
- **The 1-step fix:** Keep `RELTOL = 1e-3` (default) for fast exploratory runs, and tighten to **`1e-4` or `1e-5`** for high-precision audio THD / `.FOUR` measurements!

### Scenario 4 — Beginner Mistake #3: Skipping `IConvergenceBehavior` on a Steep Custom Nonlinear Part!
- **What goes wrong:** You implement `IBiasingBehavior` on a steep exponential part, use a step damper, and skip `IConvergenceBehavior.IsConvergent()`.
- **What you actually see:** Gate 1 (`|ΔV|`) passes early while your step damper is still walking down the knee, leaving ugly stair-step KCL current errors in `.TRAN` audio waveforms!
- **The 1-step fix:** Always implement `IConvergenceBehavior.IsConvergent()` comparing `|iPred − iNow| <= reltol * max(|iPred|, |iNow|) + abstol`!

---

## 3. Guided Exercises in Interactive Lab 6

Open [solver-lab-06-pnjlim-convergence.html](../../../interactive/solver-lab-06-pnjlim-convergence.html) and try:

1. **Inspect Iteration #1 in the Table:** With **Story 1** (`pnjlim ON`), look at Row `1`: `Matrix V_raw = 5.000 V`, `Used V_k = 0.750 V`, converging at step `7`!
2. **Uncheck `Enable pnjlim()`:** Click **Story 2**. Watch `Peak Diode Current` shoot to `1.9×10⁷⁰ A` and watch the solver fail at `ITL1 = 100` because it is still crawling down from `5.0 V` at `25.85 mV` per step!
3. **Test a `15 V` Supply:** Click **Story 3** (`15 V`, `pnjlim OFF` needs `560` iterations!), then check **`Enable pnjlim()`** — `560` steps drop to **`8` steps**!

---

## 4. Run It Yourself in SPICE & C#

### A. `24 V` Industrial Supply Into a Silicon Diode (Protected by `pnjlim`!)

Even on a `24 V` supply rail (which would instantly overflow 64-bit `double` to `NaN` on Iteration 1 without `pnjlim`!), `SpiceSharp` converges effortlessly:

```spice
Solver Lab 06 - 24V Supply Into Silicon Diode (Protected by pnjlim)
V1 in 0 24
R1 in d 1k
D1 d  0 D1N4148
.MODEL D1N4148 D(IS=2.52n RS=0.568 N=1.752)
.OPTIONS RELTOL=1e-4 ABSTOL=1e-12 GMIN=1e-12 ITL1=100
.OP
.MEAS OP v_diode FIND V(d)  AT=0
.MEAS OP i_loop  FIND I(R1) AT=0
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Solver Lab 06 - 24V...` | **Title line.** Names our high-voltage `pnjlim` stress test. |
| **2** | `V1 in 0 24` | **`24 V` supply:** would produce `exp(928) = Infinity` without `pnjlim()`! |
| **3** | `R1 in d 1k` | **`1 kΩ` current-limiting resistor** setting loop current to `~(24 − 0.75) / 1k ≈ 23.2 mA`. |
| **4–5** | `D1 d 0 D1N4148` & `.MODEL` | **Real `1N4148` silicon switching diode** (`IS = 2.52 nA`, bulk resistance `RS = 0.568 Ω`, `N = 1.752`). |
| **6** | `.OPTIONS RELTOL=1e-4 ...` | Sets tight `0.01%` relative tolerance, `1 pA` absolute floor, and `100`-step DC iteration budget. |
| **7–9** | `.OP` & `.MEAS` | Solves cleanly in `< 10` iterations, measuring `v_diode ≈ 0.74 V` and `i_loop ≈ 23.3 mA`! |
| **10** | `.END` | **End of netlist.** |

</details>

### B. C# Quickstart: Test `pnjlim` Compression Numbers Yourself

```csharp
using System;

double vt = 0.02585;
double isat = 1e-14;
double vcrit = vt * Math.Log(vt / (Math.Sqrt(2.0) * isat));

foreach (double vRaw in new[] { 0.4, 0.7, 5.0, 24.0, 250.0 })
{
    double vUsed = vRaw > vcrit
        ? vcrit + vt * Math.Log(1.0 + (vRaw - vcrit) / vt)
        : vRaw;
    Console.WriteLine($"V_raw = {vRaw,5:F1} V  -->  pnjlim V_used = {vUsed:F4} V  (V_crit = {vcrit:F4} V)");
}
```

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. Why did `V_crit` have `√2` inside `V_T · ln(V_T / (√2 · I_S))`?**
  From calculus! The curvature $\kappa(V) = f'' / (1 + (f')^2)^{3/2}$ of $I_S e^{V/V_T}$ hits its **exact mathematical maximum** (the sharpest bend of the knee!) right where $f'(V) = 1/\sqrt{2}$, which solves to $V_{\text{crit}} = V_T \ln(V_T / (\sqrt{2} I_S))$!
- **2. Why does raw Newton crawl down an exponential at EXACTLY `−1 · V_T` per step?**
  Do the 1-line calculus! For $f(V) = I_S e^{V/V_T}$, its derivative is $f'(V) = f(V) / V_T$. Plug that into Newton's formula: $V_{\text{next}} = V - f(V)/f'(V) = V - V_T$! No matter how huge `V` is (`5 V` or `500 V`), raw Newton ONLY inches left by `25.85 mV` per turn!
- **3. If I write my own custom nonlinear component (like `KorenTriode`), how do I keep Newton from overflowing `exp()`?**
  Use smooth bounded growth functions! For example, `KorenTubeMath` uses an overflow-safe softplus `u > 50 ? u : Math.Log(1.0 + Math.Exp(u))` whose power-law slope is $O(V^{0.4})$ rather than $O(e^{40 V})$ — so it never overflows `double` even at `+500 V`!
- **4. Does `pnjlim()` also limit *negative* (reverse-bias) voltage jumps?**
  No need on standard reverse bias (`exp(−50 / 0.02585) = 0`, totally harmless!), except SPICE gently limits huge negative jumps if a diode has a reverse Zener breakdown (`BV`) knee!
- **5. What if a circuit has positive feedback (like a Schmitt trigger or SRAM flip-flop) where even `pnjlim` oscillates or faces 3 valid DC states?**
  That's when SPICE launches its automatic **Homotopy Continuation Rescue Ladder** — open [Lab 7: `Gmin` Stepping, Source Stepping & `.NODESET` →](solver-lab-07-homotopy-rescues-junior-guide.md)!

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** Without `pnjlim()`, roughly how many Newton iterations would it take to crawl down from `V₁ = 10.7 V` to `0.7 V` along a silicon diode (`V_T = 25.85 mV`)?
   - *Peek:* `(10.7 − 0.7) / 0.02585 ≈` **`387` iterations** (crashing nearly `4×` past `ITL1 = 100`!).
2. **Puzzle 2:** Why is checking ONLY `|V_{k+1} − V_k| < 1 µV` unsafe when `pnjlim()` is active?
   - *Peek:* Because if `pnjlim()` heavily damps a step (or on a super-steep knee where `1 µV` changes current by milliamps!), Gate 1 can pass falsely while KCL currents are still way off — Gate 2 (`|Î − I_true|`) catches that!
3. **Puzzle 3:** Does `pnjlim()` change the final converged voltage of `D1` by even `1 nanovolt`?
   - *Peek:* **No!** Once Newton gets within `2 · V_T` (`~52 mV`) of the root, `pnjlim()` stops clamping completely and lets pure exact Newton finish to machine precision!
4. **Puzzle 4:** What `.OPTIONS` parameter limits how many Newton tries `.TRAN` allows on a single timestep before giving up and shrinking `Δt / 8`?
   - *Peek:* **`ITL4`** (default `10`; `ITL1 = 100` is for `.OP`, and `ITL2 = 50` is for `.DC`)!
