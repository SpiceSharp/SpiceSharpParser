# Solver Lab 12 Guide: How Behavioral `B`-Sources Work — Symbolic AST Auto-Diff vs. Finite Differences

[Open Interactive Lab 12](../../../interactive/solver-lab-12-behavioral-autodiff.html) · [All 17 Solver Labs](README.md) · [Deep-Dive Chapter: Behavioral Sources](../../behavioral-source.md) · [← Lab 11: Behavior Lifecycle](solver-lab-11-entity-behavior-lifecycle-junior-guide.md) · [Lab 13: Compiler Pipeline →](solver-lab-13-parser-compiler-pipeline-junior-guide.md)

**Suppose you type a wild custom equation directly into a SPICE netlist ([Behavioral `B` Sources](../../behavioral-source.md)):**

```spice
B1 out 0 I={V(a)^2 * sin(V(b))}
```

Remember [Lab 5](solver-lab-05-nonlinear-companion-junior-guide.md): Newton-Raphson **cannot** solve a nonlinear source unless it knows the **exact partial derivative** (Jacobian slope) with respect to **every** voltage and current inside the formula:
- Column `V(a)` needs $\dfrac{\partial I}{\partial V(a)} = 2\,V(a)\sin(V(b))$
- Column `V(b)` needs $\dfrac{\partial I}{\partial V(b)} = V(a)^2\cos(V(b))$

Nobody pre-programmed your custom equation into `SpiceSharp`! How does `SpiceSharpBehavioral` discover those exact derivatives automatically — and why doesn't it just fudge slopes numerically with $\frac{f(V + h) - f(V)}{h}$?

> **Inspect the AST & V-shaped Finite-Difference Error Curve live!** Open the offline
> [Solver Lab 12 Interactive Playground](../../../interactive/solver-lab-12-behavioral-autodiff.html)
> to view the symbolic derivative trees, drag perturbation step `h` from `10⁻²` down
> to `10⁻¹⁵`, and see why native C# components still beat behavioral trees by `3.1×`!

---

## If You're Still Confused, Start With These Six Sentences

1. **Every behavioral `B`-source formula needs exact partial derivatives (`∂I/∂V(a)`, `∂I/∂V(b)`, ...) for Newton's Jacobian matrix.** Without exact slopes, Newton-Raphson stalls or diverges!
2. **Approximating slopes numerically with `(f(V + h) − f(V)) / h` falls into a V-shaped floating-point error trap.** Big `h` (`10⁻³`) has huge curvature error; tiny `h` (`10⁻¹⁴`) wipes out 14 digits via **catastrophic cancellation** — even the best `h ≈ 10⁻⁸` loses half of float64 precision!
3. **`SpiceSharpBehavioral` uses Symbolic Automatic Differentiation instead.** At setup time, it parses your text into an Abstract Syntax Tree (AST), applies exact calculus rules (product, chain, quotient rules) symbolically, and compiles fast .NET IL delegates!
4. **Symbolic Auto-Diff delivers full 16-digit precision (`~2 × 10⁻¹⁶`) at every voltage with zero `h` tuning!** It works seamlessly from nanovolts (`10⁻⁹ V`) to kilovolts (`10³ V`).
5. **Never put sharp `if(V(a) > 0.5, 1, 0)` cliffs inside an analog `B`-source!** On both flat shelves, the symbolic derivative is **`0.000`** — leaving Newton completely blind at the cliff! Always replace `if()` with smooth `0.5 * (1 + tanh((V(a) - 0.5) / 0.02))`!
6. **Use `B`-sources for rapid prototyping, and upgrade to Native C# (`KorenTriode`, `AudioSoftClipper`) for real-time speed.** Because native C# fuses value + derivatives into a single `exp`/`log` pass (Common Subexpression Elimination), it runs **`~3.1×` faster** than behavioral subcircuits!

### What This Lab Is NOT

- **Not slow text-parsing on every Newton step.** `SpiceSharpBehavioral` parses and differentiates your formula **ONCE** during compilation/binding, then executes compiled C# / IL delegates inside `Load()`!
- **Not "finite differences are always useless."** Finite differences are awesome inside *unit tests* to double-check your hand-written C# derivatives — they are just too inaccurate and fragile inside SPICE's core nonlinear Jacobian!
- **Not limited to 1 or 2 variables.** If your `B`-source references `V(a)`, `V(b)`, `V(out)`, AND `I(V1)`, `SpiceSharpBehavioral` automatically creates and stamps **4 separate Jacobian columns**!
- **Not immune to `exp()` overflow if you write `I={exp(100 * V(in))}`.** Behavioral sources don't automatically inject `pnjlim()` — always use smooth bounded functions (`tanh`, softplus, `min/max` clamped smoothly) in custom formulas!
- **Not only for DC `.OP`.** The exact same compiled symbolic derivatives ALSO power `.AC` small-signal sweeps (stamping the frozen `∂I/∂V` into `Complex` `Y`!) and `.TRAN`!

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Suppose you want to measure the exact **steepness of a mountain trail** under your boots using a 15-digit digital altimeter!

- **The Clumsy Finite-Difference Way (`(Height(x + h) − Height(x)) ÷ h`):**
  1. **Take a giant 100-foot stride (`h` too big):** You step clean over a dip and onto the next hill — measuring the wrong steepness!
  2. **Take a microscopic 1-billionth-of-an-inch shuffle (`h` too small):** Your altimeter reads `4,123.56789012345` feet before the shuffle and `4,123.56789012345` feet after! Subtracting two almost-identical numbers leaves pure electronic static (**catastrophic cancellation**) — your calculated slope is wild random garbage!
  3. **No stride size `h` is ever exact!** Even the absolute best stride loses half of your altimeter's digits!
- **The Symbolic Auto-Diff Way (`SpiceSharpBehavioral`):**
  Instead of shuffling your boots back and forth, `SpiceSharpBehavioral` reads the **mathematical blueprint** of your mountain (`V(a)^2 * sin(V(b))`) **ONCE** at startup, applies first-year calculus rules directly to the tree, and builds two brand-new exact formulas (`2 * V(a) * sin(V(b))` and `V(a)^2 * cos(V(b))`), compiled straight into native CPU machine code! Now at ANY altitude — `1 nanovolt` or `10,000 volts` — it hands Newton the **exact 16-digit slope** in one shot!

**And why does `if(V(a) > 0.5, 1, 0)` wreck even a genius calculus engine?**
Draw a stair step! To the left of `0.5 V`, the floor is totally flat (`slope = 0`). To the right of `0.5 V`, the top step is totally flat (`slope = 0`). Right AT `0.5 V`, it's a vertical cliff (`slope = ∞`). Wherever Newton lands, the derivative tells it *"Flat ground! Zero slope!"* — leaving Newton completely blind! Sanding that stair step into a smooth **`tanh()` wheelchair ramp** gives Newton a gentle non-zero slope everywhere so it cruises right to the answer!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every auto-diff and expression-compiler term in Lab 12 decoded in plain English:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **Behavioral Source (`B1`)** | SPICE component (`I={...}` or `V={...}`) defined by an arbitrary math expression of circuit voltages & currents. | A programmable "write-your-own-equation" circuit block! |
| **AST (Abstract Syntax Tree)** | Tree structure representing math operations (`*` at root, `^` on left, `sin` on right) parsed from text. | A family tree showing which math operations feed into which! |
| **Symbolic Auto-Diff** | Walking an AST with exact calculus rules (`d(u·v) = u'v + uv'`) to produce exact derivative ASTs! | A robotic calculus tutor deriving exact slope formulas automatically. |
| **Finite Difference (`(f(x+h)−f(x))/h`)** | Numerical slope estimate using two nearby evaluations separated by tiny step `h`. | Measuring hill steepness by stepping forward `h` inches and subtracting altitudes. |
| **Truncation Error (`O(h·f'')`)** | Error when finite-difference step `h` is too LARGE — secant chord disagrees with true tangent on curves! | Measuring a hairpin turn's slope across a 100-foot straight jump. |
| **Catastrophic Cancellation** | Precision wipeout when subtracting two nearly identical float64 numbers (`h` too SMALL, e.g. `10⁻¹⁴`)! | Weighing a feather by weighing a truck with and without the feather! |
| **Float64 Machine Epsilon (`2.2×10⁻¹⁶`)** | Smallest relative gap between adjacent 64-bit IEEE-754 `double` numbers (~`15.9` decimal digits). | The finest tick mark printed on a 64-bit computer ruler. |
| **IL Delegate Compilation** | Turning an AST into compiled .NET Intermediate Language (`Expression.Compile()`) for fast native execution. | Translating a slow recipe script into muscle memory before cooking! |
| **CSE (Common Subexpression Reuse)** | Computing `exp(x)` or `log(y)` **once** and reusing it for both `I` and `∂I/∂V` — why native C# beats `B`-sources `3.1×`! | Chopping onions once for both the soup AND the sauce instead of twice! |
| **Derivative Cliff (`if()`)** | Discontinuous step function whose derivative is `0` on both sides and `∞` at the jump — blinds Newton! | A vertical brick stair-step with zero ramp to tell you which way to walk. |
| **Smooth `tanh()` Blending** | `0.5 * (1 + tanh((V - Vth) / w))` — `C∞` smooth S-ramp transitioning `0 → 1` across width `w`! | Sanding a jagged cliff into a silky-smooth ramp Newton loves! |
| **Self-Dependence (`∂I/∂V(out)`)** | When `B1 out 0`'s formula mentions its *own* output node `V(out)` — stamps straight onto diagonal `Y[out, out]`! | A faucet whose flow automatically responds to pressure right at its own spout! |

</details>

---

## Visual Summary: How to Read Both Lab 12 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 12 AST Auto-Diff & V-Shaped Error Plot](../../../figures/solver-lab-12-behavioral-autodiff-plot.svg) | **Left:** Parsed AST of `V(a)² · sin(V(b))` splitting symbolically into exact partial derivative trees `∂I/∂V(a)` and `∂I/∂V(b)`. **Right:** Log-log plot of relative derivative error vs. step size `log10(h)` from `10⁻¹⁵` to `10⁻¹`, showing the classic **orange V-shaped finite-difference trap** bottoming out at `~10⁻⁸` vs. the **flat teal `10⁻¹⁶` Symbolic Auto-Diff baseline**! | Right: see why finite differences can NEVER win! Moving right increases truncation error; moving left triggers catastrophic cancellation; Symbolic AD sits `8` orders of magnitude lower across the entire board! |
| [Lab 12 Compilation Pipeline & `if()` Cliff Diagram](../../../figures/solver-lab-12-behavioral-autodiff-diagram.svg) | **Left:** 3-stage compilation pipeline (`Netlist Text → Symbolic Product/Chain Rule Walker → Compiled IL Delegates vs. Native C# 3.1× CSE`). **Right:** Plot comparing the dashed red **`if(V > 0.5, 1, 0)` cliff** (`∂I/∂V = 0` blind spot!) against the smooth teal **`0.5*(1 + tanh((V-0.5)/0.05))` ramp**! | Right: notice that anywhere left or right of `0.5 V`, the red `if()` line is completely horizontal (`slope = 0`), giving Newton ZERO hint that a threshold exists `1 mV` away — while the teal `tanh()` curve gently guides Newton straight across `0.5 V`! |

---

## 1. Why Numerical Finite Differences `(f(V + h) − f(V)) / h` Fail in SPICE

You might think: *"Why build a symbolic calculus engine? Just pick a tiny step $h = 10^{-12}\text{ V}$ and compute $(f(V+h) - f(V)) / h$!"*

Look at the **V-shaped error trap** of 64-bit IEEE-754 floating-point math (`~15.9` decimal digits of precision):
- **If `h` is too big ($10^{-3}\text{ V}$):** Secant truncation error $O(h \cdot f'')$ gives the wrong slope on steep diode/transistor knees, destroying quadratic Newton convergence!
- **If `h` is too small ($10^{-13}\text{ V}$):** $f(V + h)$ and $f(V)$ agree in their top 13 digits! Subtracting two nearly equal floating-point numbers wipes out 13 digits of precision (**catastrophic cancellation**), filling the Jacobian with random bit-noise!
- **Even at the "best" `h ≈ 10⁻⁸`:** You *still* lose **half of all 64-bit digits** (`~10⁻⁸` error) — and in circuits spanning microvolts (`10⁻⁶ V`) to kilovolts (`10³ V`), no single fixed `h` works everywhere!

**Symbolic Automatic Differentiation** walks the parsed expression tree **once** at setup time using exact calculus rules (product rule, chain rule, quotient rule), giving **full 16-digit machine precision (`~2×10⁻¹⁶`)** at every voltage with zero `h` tuning!

![Solver Lab 12 figure showing an expression AST differentiated symbolically into exact partial derivative trees on the left, and the finite-difference V-shaped error curve versus the flat 10^-16 symbolic auto-diff baseline on the right.](../../../figures/solver-lab-12-behavioral-autodiff-plot.svg)

![Solver Lab 12 diagram showing the behavioral AST compilation pipeline on the left and a sharp if() derivative cliff versus a smooth tanh() ramp on the right.](../../../figures/solver-lab-12-behavioral-autodiff-diagram.svg)

---

## 2. When Behavioral `B`-Sources Shine vs. When to Upgrade to Native C#

| Feature | Behavioral `B`-Source (`I={...}` / `V={...}`) | Native C# Component (e.g. `KorenTriode`, `AudioSoftClipper`) |
| --- | --- | --- |
| **Authoring speed** | **Seconds** — type any math right in `.cir`! | Minutes — write a 40-line `IBiasingBehavior` ([Lab 11](solver-lab-11-entity-behavior-lifecycle-junior-guide.md)) |
| **Derivative accuracy** | **16-digit exact** symbolic AST derivatives | **16-digit exact** hand-fused analytic derivatives |
| **Common Subexpression Reuse (CSE)** | Separate value & derivative trees may recompute `exp(x)` / `log(...)` multiple times | **Fused:** computes `exp` & `log` **once** in local `double` variables (`3.1×` faster `.TRAN`!) |
| **Hard `if(V(a)>0, 1, 0)` cliffs** | Derivative is `0` on both sides with an `∞` cliff — **blinds Newton!** | Smooth `C¹` spline / softplus transitions (`pnjlim` / limiting hooks available!) |

---

## Slow-Motion Freeze-Frame: Watch Symbolic Auto-Diff Solve Our Runnable `B1` Circuit!

Look at our runnable Lab 12 circuit (`Va = 1.2 V`, `Vb = 1.0 V`, `RL = 100 Ω` → `G_RL = 0.010 S`, `B1 out 0 I={V(a)*V(a)*sin(V(b)) + 0.05*V(out)}`):

### Step 1 — Setup Time (Runs ONCE Before Solving!):
`SpiceSharpBehavioral` scans the AST of `V(a)*V(a)*sin(V(b)) + 0.05*V(out)` and discovers **three** circuit variables (`V(a)`, `V(b)`, `V(out)`), generating **three** exact derivative delegates:
```text
• Value I       = V(a)^2 * sin(V(b)) + 0.05 * V(out)
• ∂I / ∂V(a)    = 2 * V(a) * sin(V(b))     --> stamps into Column a!
• ∂I / ∂V(b)    = V(a)^2 * cos(V(b))       --> stamps into Column b!
• ∂I / ∂V(out)  = +0.05 S                  --> stamps straight onto diagonal Y[out, out]!!
```

### Step 2 — Solve `KCL` at `out` (`I(RL) + I(B1) = 0`):
```text
1) Known driving term from Va = 1.2 V and Vb = 1.0 rad (sin(1.0) = 0.841471):
     I_drive = (1.2)^2 × 0.841471 = 1.44 × 0.841471 = +1.21172 A!
2) Total conductance at node out (RL + B1's self-conductance!):
     G_total = G_RL + ∂I/∂V(out) = 0.010 S + 0.050 S = 0.060 S!
3) KCL balance:  0.060 · V(out) + 1.21172 = 0
     V(out) = -1.21172 / 0.060 = -20.1953 V!!
```
Notice how `B1` automatically discovered its own `+0.05 S` (`20 Ω`) self-conductance from `0.05*V(out)` and converged to **16 exact digits in 1 Newton step**!

---

## What If I Break It? (4 Concrete Everyday Scenarios & What Actually Happens)

### Scenario 1 — The Healthy Sweet Spot: Smooth Analytic `B`-Source (`V(a)^2 * sin(V(b)) + 0.05*V(out)`)
- **What's happening:** Every operation (`*`, `sin`, `+`) is infinitely smooth (`C∞`), so symbolic delegates give exact 16-digit slopes across all 3 Jacobian columns!
- **What you measure:** Instant convergence (`V(out) = −20.1953 V`) in `1–2` Newton iterations!

### Scenario 2 — Beginner Mistake #1: Putting a Hard `if(V(in) > 0.5, 5, 0)` Comparator Inside a Feedback Loop!
- **What goes wrong:** You build an op-amp comparator or limiter using `B1 out 0 V={if(V(in) > 0.5, 5, 0)}` and feed `out` back to `in`!
- **What you actually see:** Because `∂V/∂V(in) == 0` everywhere except the vertical cliff, Newton bounces back and forth across `0.5 V` and throws **`ConvergenceException`** or **`Timestep too small`**!
- **The 1-step fix:** Replace hard `if()` with **`V={2.5 * (1 + tanh((V(in) - 0.5) / 0.01))}`** — crisp `10 mV` transition that stays `C∞` smooth!

### Scenario 3 — Beginner Mistake #2: Dividing by Zero (`1 / V(a)`) or Taking `sqrt(V(a))` When `V(a)` Dips Negative During Newton!
- **What goes wrong:** Even if the *final* answer has `V(a) = +2 V`, cold-starting at `V₀ = 0 V` evaluates `1 / 0 = ∞` or `sqrt(-0.1) = NaN` on Iteration 1!
- **What you actually see:** Instant `NaN` matrix poisoning on Iteration 1!
- **The 1-step fix:** Guard denominators with smooth floors (`1 / sqrt(V(a)*V(a) + 1e-6)`) and wrap `sqrt` / `pow` arguments in smooth positive softplus (`log(1 + exp(x))`)!

### Scenario 4 — Beginner Mistake #3: Running 5 Complex Behavioral Tube Subcircuits Live at `48 kHz`!
- **What goes wrong:** Each behavioral tube expands into `8–11` separate `B`-sources whose separate value and derivative ASTs recompute `exp`, `log`, and `pow` dozens of times per Newton step!
- **What you actually see:** `100%` accurate audio, yet CPU usage is **`3.1×` heavier** than native C# `KorenTriode` / `KorenPentode`!
- **The 1-step fix:** Prototype freely in `B`-sources, then enable `UseCustomComponents()` (or write a fused C# `Component` like [Lab 11](solver-lab-11-entity-behavior-lifecycle-junior-guide.md) / [Lab 17](solver-lab-17-custom-audio-component-junior-guide.md)) for production speed!

---

## 3. Guided Exercises in Interactive Lab 12

Open [solver-lab-12-behavioral-autodiff.html](../../../interactive/solver-lab-12-behavioral-autodiff.html) and try:

1. **Inspect Multi-Variable Jacobian Trees:** In **Story 1** (`V(a)² · sin(V(b))`), see how `B1` stamps two separate Jacobian columns (`∂I/∂V(a)` and `∂I/∂V(b)`).
2. **Drag `log₁₀(h)` Left to `−15`:** Click **Story 2** and drag `h` toward `10⁻¹⁵ V` to watch finite-difference error explode upward by 7 orders of magnitude while Symbolic AD stays rock-solid at `10⁻¹⁶`!
3. **Spot Duplicate `exp` / `log` Subtrees:** Click **Story 3** (`log(1 + exp(V(a)))^1.4`) to see why fusing `KorenTubeMath` in C# ([Tube Lab 13](../../tubes/tube-newton-koren-junior-guide.md)) cut `.TRAN` runtime by `3.1×`!
4. **Test the `if()` Cliff Trap:** Click **Story 4** (`if(V(a) > 0.5, 1, 0)`). Notice `∂I/∂V(a) = 0.000` — always replace sharp `if()` jumps in analog behavioral models with smooth `0.5*(1 + tanh((V(a)-0.5)/0.02))`!

---

## 4. Run It Yourself in SPICE & C#

### A. Multi-Variable Behavioral `B`-Source With Symbolic Auto-Diff

```spice
Solver Lab 12 - Multi-Variable Behavioral Current Source With Symbolic Auto-Diff
Va a   0   1.2
Vb b   0   1.0
RL out 0   100
B1 out 0   I={V(a)*V(a)*sin(V(b)) + 0.05*V(out)}
.OP
.MEAS OP v_out FIND V(out) AT=0
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Solver Lab 12 - Multi...` | **Title line.** Names our 3-variable symbolic auto-diff check. |
| **2–3** | `Va a 0 1.2`, `Vb b 0 1.0` | Fixed test voltages (`1.2 V` and `1.0 V`) feeding our formula. |
| **4** | `RL out 0 100` | `100 Ω` (`10 mS`) load resistor grounding node `out`. |
| **5** | `B1 out 0 I={...}` | **Behavioral current source:** pushes current from `out → 0` depending on `V(a)`, `V(b)`, AND its own node `V(out)`! |
| **6–7** | `.OP` & `.MEAS` | Solves via compiled symbolic Jacobian delegates, verifying `v_out = −20.1953 V`! |
| **8** | `.END` | **End of netlist.** |

</details>

### B. C# Quickstart: See the V-Shaped Float64 Finite-Difference Error Trap Yourself!

```csharp
using System;

double x = 1.2;
double exactSlope = 2.0 * x * Math.Sin(1.0); // Exact symbolic derivative of x^2 * sin(1)
foreach (int exp in new[] { -2, -5, -8, -11, -14, -15 })
{
    double h = Math.Pow(10.0, exp);
    double fd = ((x + h) * (x + h) * Math.Sin(1.0) - x * x * Math.Sin(1.0)) / h;
    double relErr = Math.Abs(fd - exactSlope) / Math.Abs(exactSlope);
    Console.WriteLine($"h = 1e{exp,3} -> Rel Error = {relErr:E2}");
}
```

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. Does `B1 out 0 V={...}` (voltage behavioral source) add an extra MNA branch row like `E1` does?**
  Yes! Just like [Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md) and [Lab 3](solver-lab-03-controlled-sources-junior-guide.md), `B1 out 0 V={...}` adds `+1` branch-current row, whereas `B1 out 0 I={...}` (current behavioral source) stamps directly into existing KCL rows with **`0` extra rows** — so prefer `I={...}` whenever you can!
- **2. Can a `B`-source depend on simulation `TIME` in `.TRAN`?**
  Yes! Writing `B1 out 0 V={sin(2*pi*1000*TIME)}` works seamlessly — and as you'll see in [Lab 13](solver-lab-13-parser-compiler-pipeline-junior-guide.md), `SpiceSharpParser` binds `"TIME"` once to a zero-allocation `() => method.Time` delegate!
- **3. Wait — what if my `B`-source uses `V(a)` inside `.AC` analysis?**
  `SpiceSharpBehavioral` evaluates your compiled symbolic derivatives (`∂I/∂V(a)`) at the Stage 1 `.OP` DC voltages, freezes them, and stamps them directly into the Stage 2 `Complex` matrix — so even arbitrary nonlinear `B`-sources automatically work in `.AC` sweeps!
- **4. We've seen how `SpiceSharp` stamps matrices, factors `LU`, runs Newton, steps `.TRAN`, and differentiates `B`-sources — how does `SpiceSharpParser` turn a raw `.cir` text file with `.INCLUDE`, `.PARAM`, `.IF`, and nested `.SUBCKT` hierarchies into that flat `SpiceSharp.Circuit` in the first place?**
  Open [Lab 13: Inside `SpiceSharpParser` & The 5-Stage `SpiceCompiler` Pipeline →](solver-lab-13-parser-compiler-pipeline-junior-guide.md)!

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** Why does finite-difference error suddenly shoot UPWARD when you make perturbation step `h` tiny (`10⁻¹⁴` instead of `10⁻⁸`)?
   - *Peek:* **Catastrophic floating-point cancellation!** `f(x + 10⁻¹⁴)` and `f(x)` match in almost every float64 digit, so subtracting them destroys precision and leaves bit-noise!
2. **Puzzle 2:** How many Jacobian columns does `B1 out 0 I={V(a) * V(b) + V(c)}` stamp?
   - *Peek:* **Three columns** — one each for `∂I/∂V(a) = V(b)`, `∂I/∂V(b) = V(a)`, and `∂I/∂V(c) = 1`!
3. **Puzzle 3:** Why does `B1 out 0 I={if(V(in) > 0.5, 1, 0)}` frequently break Newton convergence, and what is the 1-line fix?
   - *Peek:* Its derivative is `0` everywhere except a vertical cliff at `0.5 V`! Replace it with smooth **`I={0.5 * (1 + tanh((V(in) - 0.5) / 0.02))}`**!
4. **Puzzle 4:** Why is a native C# `KorenTriode` component **`3.1×` faster** than an identical behavioral `.SUBCKT` even though both compute the exact same 16-digit derivatives?
   - *Peek:* Native C# eliminates extra internal matrix rows and uses **Common Subexpression Reuse (CSE)** — computing `sqrt`, `exp`, `log`, and `pow` **once** for both current and derivatives!
