# Solver Lab 5 Guide: Nonlinear Devices & The Norton Companion Stamp (`G_eq + I_eq`)

[Open Interactive Lab 5](../../../interactive/solver-lab-05-nonlinear-companion.html) · [All 17 Solver Labs](README.md) · [Deep-Dive Chapter: Linearization](../linearization.md) · [← Lab 4: Sparse LU](solver-lab-04-sparse-lu-pivoting-junior-guide.md) · [Lab 6: Newton & `pnjlim` →](solver-lab-06-pnjlim-convergence-junior-guide.md)

**Here is the central paradox of SPICE:**
1. Linear algebra (`Y · v = b` and Sparse `LU` from Labs 1–4) can **only** solve straight lines (`a·x + b·y = c`). You literally cannot put $e^{V / V_T}$ or $(V_{GS} - V_{th})^2$ inside a matrix cell!
2. Yet almost every exciting component in electronics — silicon diodes, BJTs, MOSFETs, JFETs, LEDs, and vacuum tubes — has a **curved** $I(V)$ graph!

How does `SpiceSharp` bridge the gap? At the current voltage guess $V_k$, **every nonlinear device disguises itself as a linear resistor $G_{\text{eq}}$ in parallel with an offset current source $I_{\text{eq}}$** — called its **Norton Companion Model**! Solve that temporary linear circuit, update your guess $V_{k+1}$, and repeat 3–6 times until the disguise matches reality to 12 decimal places!

> **Play while you read!** Open the offline
> [Solver Lab 5 Interactive Playground](../../../interactive/solver-lab-05-nonlinear-companion.html)
> to drag voltage guess $V_k$ along a diode, NMOS, or `IdealDiode` curve, watch the
> tangent split into `G_eq` + `I_eq`, and see what breaks immediately if you forget `I_eq`!

---

## If You're Still Confused, Start With These Six Sentences

1. **A matrix (`Y · v = b`) can only hold flat numbers, never curves like `exp(V/Vt)`.** So SPICE replaces every curved device with a temporary **straight tangent line** touching the curve at the current guess `V_k`.
2. **Any straight line `I = G_eq · V + I_eq` is electrically identical to a resistor `G_eq` in parallel with a current source `I_eq`.** That two-part disguise is called the **Norton Companion Model**.
3. **The slope `G_eq = dI/dV` stamps into matrix `Y` like a normal resistor.** The Y-axis intercept **`I_eq = I(V_k) − G_eq · V_k`** stamps into the right-hand side vector `b` like a normal current source!
4. **Forgetting `I_eq` (or flipping its sign!) is the #1 bug in custom SPICE components.** Without `I_eq`, your tangent line is forced through `(0, 0)`, turning a `0.7 V` silicon diode into a plain `10.8 Ω` resistor and outputting `0.13 V` instead of `0.71 V`!
5. **Each linear solve jumps `V_k → V_{k+1}` straight to where the tangent meets the rest of the circuit.** Re-linearize at `V_{k+1}`, solve again, and watch Newton-Raphson lock onto the exact crossing in `3–5` steps!
6. **Every nonlinear model MUST be smooth (`C¹` continuous — no abrupt slope cliffs).** That is why `SpiceSharpParser.CustomComponents.IdealDiode` blends smoothly from `Roff` to `Ron` instead of using a jagged corner!

### What This Lab Is NOT

- **Not a crude "piecewise approximation" that loses accuracy.** Even though each *step* uses a straight tangent, by step 4–5 the tangent touches the curve at the **exact converged operating point**, so the final answer matches the true exponential equation to `10⁻¹²`!
- **Not only for 2-pin diodes.** A 3-pin MOSFET or vacuum triode simply stamps a 2-variable tangent plane (`gm = ∂I/∂V_g` plus `g_ds = ∂I/∂V_d`) alongside its single scalar `I_eq = I_k − gm·V_gk − g_ds·V_dk`!
- **Not yet solving cold-start explosions from `V₀ = 0 V` on `24 V` supplies.** Starting far away on an exponential curve can overshoot wildly — that is why [Lab 6](solver-lab-06-pnjlim-convergence-junior-guide.md) introduces `pnjlim`!
- **Not changing the rest of the circuit's stamps.** Plain resistors (`R1`), voltage sources (`V1`), and controlled sources stamp identically on every Newton iteration while only nonlinear devices refresh `G_eq` and `I_eq`!
- **Not throwing away the Markowitz pivot order on every step.** Because the nonzero pattern of `G_eq` stays in the exact same 4 cells, `SparseRealSolver.Factor()` reuses the exact linked-list order from [Lab 4](solver-lab-04-sparse-lu-pivoting-junior-guide.md)!

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine trying to find the exact spot where a **curved roller-coaster track (the silicon diode)** crosses a **straight wooden boardwalk (the `500 Ω` resistor load line)** — except your calculator **ONLY knows how to intersect two straight lines!**

Here is how `SpiceSharp` cheats like a genius:

1. **Stand on the roller-coaster track at your current guess (`V_k = 0.74 V`).**
2. **Lay a straight wooden plank flat against the track right under your boots** so it matches the exact steepness of the track there (**slope = `G_eq`**).
3. **Describe that plank to your straight-line calculator.** To tell someone where a tilted plank sits in space, **telling them its tilt (`G_eq`) is NOT enough!** You MUST ALSO tell them **where the plank crosses the wall at `V = 0`** (**height = `I_eq`**)!
   - Notice: because the diode shoots steeply upward near `0.74 V`, if you extend that steep wooden plank backward all the way to `V = 0 V`, it plunges **way down into the basement (`I_eq = −65 mA`)!**
   - In electrical terms: Tilt `G_eq` = a **`10.8 Ω` resistor**; Basement intercept `I_eq` = a **`−65 mA` current source** wired in parallel!
4. **Hand that 100% linear disguise to the Matrix Solver!** In one microsecond, the solver finds where your wooden plank crosses the boardwalk (`V_{k+1} = 0.710 V`).
5. **Walk to `0.710 V`, lay a fresh plank, and repeat!** Two steps later (`0.7065 V`), your plank and the roller coaster cross the boardwalk at the **exact same millimeter!**

**Now see what happens if you forget `I_eq` (the #1 custom-component bug!):**
You give the solver the steep tilt (`10.8 Ω`), **but forget to mention the `−65 mA` basement offset** — so the solver nails your plank straight through `(0 V, 0 mA)`! Naturally it predicts `0.13 V` instead of `0.71 V` — completely wrong!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every linearization and companion-model term in Lab 5 decoded in plain English:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **Linearization** | Replacing a curved equation `I = f(V)` with its best-fit straight tangent line at the current guess `V_k`. | Laying a straight wooden plank flat against a curved hill at your feet. |
| **Norton Companion Model** | A parallel resistor (`G_eq`) + current source (`I_eq`) whose `I-V` graph is the exact tangent line at `V_k`. | A 2-part electrical disguise letting a nonlinear part talk to a linear matrix! |
| **Tangent Conductance (`G_eq = dI/dV`)** | Local steepness (derivative) of the device curve at guess `V_k`, stamped into the 4 corners of matrix `Y`. | The tilt angle of your wooden plank. |
| **Norton Intercept (`I_eq = I_k − G_eq·V_k`)** | Where the tangent line crosses the vertical axis (`V = 0`), stamped into the right-hand side vector `b` (`b[a] -= I_eq`). | How far above or below `0` your plank hits the wall at `V = 0`! |
| **Shockley Diode Equation** | $I_D = I_S (e^{V / (n V_T)} - 1)$ — the exponential physics law of every silicon PN junction. | A check valve that stays shut until `~0.6 V`, then opens exponentially! |
| **Thermal Voltage (`V_T ≈ 25.85 mV`)** | $k_B T / q$ at `27 °C` (`300.15 K`); every `+60 mV` across a silicon diode multiplies current by **`10×`**! | The sensitivity scale of a silicon junction at room temperature. |
| **Load Line** | Straight line of the series supply + resistor (`I = (2.5 V − V_d) / 500 Ω`). Operating point = where curve crosses load line! | The straight boardwalk crossing the curved roller coaster. |
| **Newton-Raphson Iteration** | Repeating *Linearize → Stamp → Solve → Move to `V_{k+1}`* until KCL error vanishes. | Taking 3–5 laser-guided tangent hops right onto the exact bullseye. |
| **Quadratic Convergence** | Once close to the root, each Newton step roughly **doubles** the number of accurate decimal digits (`2 → 4 → 8 → 16`)! | Cutting an error from `30 mV` to `3 mV` to `0.03 mV` to `0.000003 mV`! |
| **`C¹` Smooth Continuity** | Both the value `I(V)` AND its derivative `G_eq(V)` change smoothly without sudden jumps or sharp V-corners. | A smoothly sanded ramp so Newton's tangent never jitters back and forth. |
| **Jacobian Matrix** | Fancy name for matrix `Y` during Newton iterations — the table of all local partial derivatives (`G_eq`, `g_m`, `g_ds`). | The complete map of every slope in the entire circuit at guess `V_k`. |
| **`IdealDiode` (`Ron/Roff/Vfwd`)** | `SpiceSharpParser.CustomComponents` LTspice-compatible diode that uses a `C¹` smooth spline across `Vfwd`! | A fast, crash-proof rectifier diode that never traps Newton on a jagged corner. |

</details>

---

## Visual Summary: How to Read Both Lab 5 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 5 Tangent & Norton Plot](../../../figures/solver-lab-05-nonlinear-companion-plot.svg) | **Left:** Silicon diode curve `I(V)` (teal), `500 Ω` load line (slate), and orange tangent line at guess `V_k` plunging below `0` to `I_eq`. **Right:** Exact Norton companion circuit (`G_eq` parallel resistor + `I_eq` parallel current source) and matrix/RHS stamp mapping. | Left: follow the orange dashed tangent downward to `V = 0` — notice why `I_eq` is **negative**! Where that orange tangent crosses the load line is the solver's very next guess `V_{k+1}`! |
| [Lab 5 Circuit Disguise & Missing-`I_eq` Bug Diagram](../../../figures/solver-lab-05-nonlinear-companion-diagram.svg) | **Left:** Visual circuit transformation turning the real curved diode `D1` (`2.5 V`, `500 Ω`) into its linear Norton companion (`G_eq = 92 mS` `\|\|` `I_eq = −65 mA`) at `V_k = 0.74 V`. **Right:** Three comparison cards contrasting **Correct (`G_eq + I_eq` → `0.706 V`)**, **Missing `I_eq` Bug (`0.13 V`!)**, and the **`C¹` Smoothness Rule**. | Left: see how ONE nonlinear part becomes TWO familiar linear Lab-1 parts (`R` + `I`)! Right: memorize the sign rule (`RHS[d] -= I_eq`, so subtracting `−65 mA` injects **`+65 mA`** into `RHS[d]`)! |

---

## 1. Why Every Nonlinear Device Needs TWO Stamps (`G_eq` AND `I_eq`)

Take any curved device $I = f(V)$ and stand at your current voltage guess $V_k$. Draw the **straight tangent line** touching the curve at $(V_k, f(V_k))$:

$$I_{\text{tangent}}(V) = f(V_k) + \underbrace{f'(V_k)}_{G_{\text{eq}}} \cdot (V - V_k)$$

Now expand the parentheses to group the unknown $V$ term separately from the known constants:

$$I_{\text{tangent}}(V) = \underbrace{G_{\text{eq}} \cdot V}_{\text{Resistor } G_{\text{eq}} \to \text{Matrix } Y} + \underbrace{\bigl(f(V_k) - G_{\text{eq}} \cdot V_k\bigr)}_{I_{\text{eq}} \to \text{RHS Vector } b}$$

Look at that two-part circuit!
1. **`G_eq = dI/dV` (Local Slope):** Stamps into the `4` conductance corners of matrix `Y`, **identical to a resistor** from [Lab 1](solver-lab-01-mna-stamps-junior-guide.md)!
2. **`I_eq = I(V_k) − G_eq · V_k` (Y-Axis Intercept at `V = 0`):** Stamps into the known right-hand-side vector `b`, **identical to an independent current source** (`b[a] -= I_eq`, `b[b] += I_eq`)!

> **Everyday Intuition — Why `I_eq` Gets *Subtracted* From `RHS[a]`!**
> Remember Lab 1's KCL rule: `Current LEAVING node a = Known current ENTERING node a`. Since `I_eq` is current *leaving* node `a` through our disguised diode (`G_eq·v + I_eq = I_external`), moving `+I_eq` to the right-hand side flips its sign to **`−I_eq`**! And since `I_eq` is *negative* (`−65 mA`) on a forward diode, `−(−65 mA)` adds **`+65 mA`** to `RHS[d]`, keeping `V(d)` propped up at `~0.71 V`!

![Solver Lab 5 figure showing a nonlinear diode I-V curve linearized at guess Vk into tangent slope Geq and negative Y-axis intercept Ieq, alongside its equivalent parallel Norton companion.](../../../figures/solver-lab-05-nonlinear-companion-plot.svg)

![Solver Lab 5 diagram transforming a curved diode into its parallel Geq and Ieq Norton companion circuit and showing why forgetting Ieq produces 0.13 V instead of 0.71 V.](../../../figures/solver-lab-05-nonlinear-companion-diagram.svg)

---

## 2. The #1 Custom-Component Bug: Forgetting `I_eq` (or Getting Its Sign Backwards!)

| Nonlinear Device (`a → b`) | Matrix `Y` Stamp (`G_eq`) | RHS `b` Stamp (`I_eq = I_k − G_eq·V_k`) | C¹ Smoothness Rule |
| --- | --- | --- | --- |
| **Shockley Diode** | $G_{\text{eq}} = \frac{I_S}{n V_T} e^{V_k / (n V_T)} + G_{\min}$ | `b[a] -= I_eq`, `b[b] += I_eq` | Smooth exponential everywhere |
| **NMOS Square-Law** | $g_m = \partial I_D / \partial V_{GS}$, $g_{ds} = \partial I_D / \partial V_{DS}$ | $I_{\text{eq}} = I_D - g_m V_{GS} - g_{ds} V_{DS}$ | Smooth transition across saturation |
| **[`CustomComponents.IdealDiode`](../../ideal-diode.md)** | Smooth transition between $1/R_{\text{off}}$ and $1/R_{\text{on}}$ | `b[a] -= I_eq`, `b[b] += I_eq` | Smooth spline knee prevents Newton chatter! |
| **2-Pin `CubicResistor` ([Lab 11](solver-lab-11-entity-behavior-lifecycle-junior-guide.md))** | $G_{\text{eq}} = g_1 + 3 g_3 V_k^2$ | $I_{\text{eq}} = -2 g_3 V_k^3$ | Polynomial — infinitely smooth! |

See also [Linearizing Nonlinear Devices](../linearization.md).

---

## Slow-Motion Freeze-Frame: Watch 3 Norton Companion Steps Solve Our `2.5 V / 500 Ω` Diode!

Let's trace our exact runnable circuit (`V1 = 2.5 V`, `R1 = 500 Ω` → `G_R = 2.0 mS`, `D1: Is = 1e-14 A, n = 1, Vt = 25.85 mV`) starting from guess **`V₀ = 0.7400 V`** with baby-step arithmetic!

Notice the linear KCL equation at node `d` on every Newton step is just ONE line:
`(G_R + G_eq) · V_next = G_R · (2.5 V) − I_eq`

### Iteration 1 (`V₀ = 0.7400 V` — Too High!)
```text
1) True diode current at 0.7400 V:
     I(0.74) = 1e-14 × exp(0.74 / 0.02585) = 1e-14 × 2.704e12 = 27.04 mA!
     (Way too high! The 500 Ω resistor only wants (2.5 - 0.74)/500 = 3.52 mA!)
2) Local tangent slope (G_eq = I / Vt):
     G_eq = 27.04 mA / 0.02585 V = 1,046 mS  (acts like a 0.96 Ω resistor!)
3) Y-axis intercept (I_eq = I - G_eq * V):
     I_eq = 27.04 mA - (1,046 mS × 0.7400 V) = 27.04 - 774.0 = -747.0 mA!
4) Solve 1-line linear KCL:
     (2.0 + 1,046) · V₁ = (2.0 × 2.5) - (-747.0) = 5.0 + 747.0 = 752.0 mA
     V₁ = 752.0 / 1,048 = 0.7176 V!   (Jumped straight down toward the true root!)
```

### Iteration 2 (`V₁ = 0.7176 V` — Much Closer!)
```text
1) True diode current:  I(0.7176) = 11.37 mA  (Resistor wants 3.56 mA)
2) Local tangent slope: G_eq      = 440.0 mS
3) Y-axis intercept:    I_eq      = 11.37 - (440.0 × 0.7176) = -304.4 mA
4) Linear solve:        V₂ = (5.0 + 304.4) / (2.0 + 440.0) = 309.4 / 442.0 = 0.7000 V!
```

### Iteration 3 → 4 (`V₂ = 0.7000 V` → Converged at `V* = 0.6889 V`!)
- At `V₂ = 0.7000 V`, `I_D = 5.76 mA` vs `I_R = 3.60 mA` → `V₃ = 0.6904 V` → `V₄ = 0.6889 V` (`I_D = I_R = 3.622 mA` to **7 decimal places**!).
- **Now verify the "Forgot `I_eq`" bug on Iteration 1:** Set `I_eq = 0` in Step 4 above:
  `V₁_broken = 5.0 / 1,048 =` **`0.0048 V`** (nearly zero volts instead of `0.718 V`!!). One omitted RHS term wrecks the entire solve!

---

## What If I Break It? (4 Concrete Everyday Scenarios & What Actually Happens)

### Scenario 1 — The Healthy Sweet Spot: Exact `G_eq` + Exact `I_eq` + Smooth Curve
- **What's happening:** Every Newton step places the straight tangent cleanly onto `(V_k, I(V_k))`, hitting quadratic convergence in `4–6` iterations.
- **What you measure:** Exact operating point (`V(d) = 0.6889 V`, `I = 3.622 mA`) matching KCL to `< 1 pA`.

### Scenario 2 — Beginner Mistake #1: Omitting `I_eq` (or Using `+I_eq` Instead of `−I_eq`!)
- **What goes wrong:** You write `_elements.Add(geq, -geq, -geq, geq)` and skip the RHS entries `(-ieq, ieq)`.
- **What you actually see:** Your custom nonlinear diode acts like a straight resistor pinned to `(0, 0)` — or if you flipped the sign (`+ieq` instead of `-ieq`), Newton blows up to negative megavolts!
- **The 1-step fix:** Always compute `ieq = i - geq * v` and pass **`-ieq`** to `pos` RHS and **`+ieq`** to `neg` RHS!

### Scenario 3 — Beginner Mistake #2: Using a Wrong Derivative `G_eq` (e.g., Forgetting a Factor of `2` or `3`)!
- **What goes wrong:** For `I = g3 · V³`, you accidentally type `geq = g3 * v * v` instead of `3.0 * g3 * v * v`!
- **What you actually see:** Because `I_eq = I − G_eq·V` STILL forces the line through `(V_k, I(V_k))`, the final answer (if it converges!) might still be right — **yet quadratic convergence dies!** Instead of `4` steps, Newton crawls for `40–100` steps or oscillates and crashes past `ITL1 = 100`!
- **The 1-step fix:** Always verify your analytic derivative `G_eq` against `(f(v + 1e-6) − f(v − 1e-6)) / 2e-6` in a unit test!

### Scenario 4 — Beginner Mistake #3: Building a Piecewise Diode With a Sharp Non-Smooth Corner!
- **What goes wrong:** You write `if (v < 0.7) { i = v / 1e8; g = 1e-8; } else { i = (v - 0.7)/2; g = 0.5; }`.
- **What you actually see:** If the true operating point sits right at `0.7000 V`, Newton hops `0.699 → 0.701 → 0.699 → 0.701` forever (2-cycle limit oscillation!) because `g` jumps by **`50,000,000×`** across one floating-point bit!
- **The 1-step fix:** Use a smooth `C¹` transition zone (like `CustomComponents.IdealDiode` or `tanh` / softplus) so `G_eq` bends continuously!

---

## 3. Guided Exercises in Interactive Lab 5

Open [solver-lab-05-nonlinear-companion.html](../../../interactive/solver-lab-05-nonlinear-companion.html) and try:

1. **Step Newton by Hand:** Click **Story 1**, then click **⚡ Take 1 Newton Step (`V_k ← V_{k+1}`)** three times. Watch `V_k` jump `0.7400 → 0.710 → 0.7065 V` as the tangent locks onto the load-line intersection!
2. **Break It! Uncheck `Stamp RHS Intercept I_eq`:** Click **Story 2**. Watch the orange tangent snap onto `(0, 0)` and give a massively wrong `V_{k+1} = 0.13 V` instead of `0.71 V`!
3. **Compare NMOS & Smooth `IdealDiode`:** Click **Story 3** and **Story 4**, dragging `V_k` across the threshold knee to watch `G_eq` and `I_eq` morph smoothly.

---

## 4. Run It Yourself in SPICE & C#

### A. Standard SPICE Diode Companion Solve

```spice
Solver Lab 05 - Silicon Diode and Load Line Operating Point
V1 in  0 2.5
R1 in  d 500
D1 d   0 DMOD
.MODEL DMOD D(IS=1e-14 N=1)
.OP
.MEAS OP v_diode FIND V(d) AT=0
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Solver Lab 05 - Silicon...` | **Title line.** Names our diode load-line `.OP` test. |
| **2** | `V1 in 0 2.5` | **`2.5 V` DC supply** feeding the series resistor. |
| **3** | `R1 in d 500` | **`500 Ω` series resistor** defining the straight load line `I = (2.5 − V(d)) / 500`. |
| **4** | `D1 d 0 DMOD` | **Silicon diode** wired anode (`d`) to cathode (`0`), stamping `G_eq` + `I_eq` on every Newton step! |
| **5** | `.MODEL DMOD D(IS=1e-14 N=1)` | **Classic ideal Shockley diode recipe** (`I_S = 10 fA`, emission factor `N = 1`). |
| **6–7** | `.OP` & `.MEAS` | Iterates Newton-Raphson until KCL balances, verifying `v_diode ≈ 0.689 V`! |
| **8** | `.END` | **End of netlist.** |

</details>

### B. C# Quickstart: Smooth `IdealDiode` From `SpiceSharpParser.CustomComponents`

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;

var result = SpiceCompiler.CompileText(@"Solver Lab 05 - Custom IdealDiode Clamp
V1 in 0 3.0
R1 in d 100
D1 d  0 DIDEAL
.MODEL DIDEAL D(Ron=2 Roff=1e8 Vfwd=0.7)
.OP
.MEAS OP v_clamp FIND V(d) AT=0
.END", new SpiceCompileOptions
{
    Dialect = SpiceDialect.LTspice,
    ConfigureReader = r => r.UseCustomComponents(),
});

foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

Console.WriteLine($"Clamped V(d) = {result.Model.Measurements["v_clamp"][0].Value:F4} V");
```

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. Does a plain linear resistor `R1` also have an `I_eq`?**
  Compute `I_eq` for a linear resistor `I = g · V`! Its slope is `G_eq = g`, so `I_eq = g·V − g·V =` **`0.0`**! Every straight line passing through `(0, 0)` has `I_eq = 0`, which is why plain resistors only stamp `Y` and never touch `RHS`!
- **2. Why is `I_eq` negative for a diode, yet positive for a saturating `tanh(V)` clipper?**
  Draw the tangent! A diode curves **upward** (convex), so its steep tangent extends *below* zero at `V = 0` (`I_eq < 0`). A `tanh(V)` soft clipper flattens out (concave) at high `V`, so its flat tangent extends *above* zero at `V = 0` (`I_eq > 0`)! The single formula **`I_eq = I(V_k) − G_eq · V_k`** handles BOTH signs automatically!
- **3. How does a 3-terminal device like a MOSFET or Triode compute `I_eq`?**
  Exactly the same Taylor expansion with two slopes! For `I_p(V_pk, V_gk)`:
  `I_eq = I_p − g_p · V_pk − g_m · V_gk`! Subtract *every* linearized linear term from the true current `I_p`, and stamp `−I_eq` into the plate RHS and `+I_eq` into the cathode RHS!
- **4. Why add `+ Gmin` (`1e-12 S`) to `G_eq` inside a reverse-biased diode?**
  When a diode is reverse-biased (`V = −5 V`), `exp(−5 / 0.02585)` rounds to **`0.0`** in float64! Adding `Gmin = 1e-12 S` guarantees the diode's diagonal conductance never becomes literally zero (preventing floating-node singular matrices when a diode is off!).
- **5. Wait — in Lab 5 we started from a cozy guess `V_k = 0.74 V`. What happens in a real `.OP` run when SPICE starts cold from `V₀ = 0.00 V` with a `5 V` or `24 V` power supply?**
  Raw Newton shoots straight to `+24.0 V`, where $e^{24 / 0.02585} = 10^{403}\text{ A}$ overflows 64-bit floating-point arithmetic into `NaN`! See how SPICE's legendary `pnjlim` function tames that explosion in [Lab 6: Newton Pitfalls & `pnjlim` →](solver-lab-06-pnjlim-convergence-junior-guide.md)!

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** A custom device obeys `I = 0.01 · V²`. At guess `V_k = 3.0 V`, what are `I(V_k)`, `G_eq = dI/dV`, and `I_eq = I − G_eq·V_k`?
   - *Peek:* `I = 0.01 × 9 = 0.09 A`; `G_eq = 0.02 × 3 = 0.06 S`; `I_eq = 0.09 − (0.06 × 3) =` **`−0.09 A`**!
2. **Puzzle 2:** You check your custom diode's `Load()` method and realize you wrote `_elements.Add(geq, -geq, -geq, geq, ieq, -ieq)` instead of `(..., -ieq, ieq)`. What happens?
   - *Peek:* The sign of the Norton offset is backwards — instead of matching `I(V_k)` at `V_k`, the tangent shoots to the wrong side of the origin and Newton diverges or converges to a totally bogus voltage!
3. **Puzzle 3:** Why does `SpiceSharp` still solve the **exact** exponential diode equation even though every single Newton iteration only solves a straight-line Norton companion?
   - *Peek:* Because at convergence (`V_{k+1} == V_k`), the tangent equation `I_k + G_eq·(V_{k+1} − V_k)` simplifies identically to **`I_k = I_true(V_k)`** — the linearization error vanishes completely!
4. **Puzzle 4:** What is the `I_eq` of a `1 kΩ` linear resistor at `V_k = 10 V`?
   - *Peek:* **`0.0 A`**! (`I = 10 mA`, `G_eq = 1 mS`, `I_eq = 10 mA − 1 mS × 10 V = 0`!)
