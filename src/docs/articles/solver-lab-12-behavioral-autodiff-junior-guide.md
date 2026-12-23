# Solver Lab 12 Guide: How Behavioral `B`-Sources Work — Symbolic AST Auto-Diff vs. Finite Differences

[Open Interactive Lab 12](../interactive/solver-lab-12-behavioral-autodiff.html) · [All 13 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [← Lab 11: Behavior Lifecycle](solver-lab-11-entity-behavior-lifecycle-junior-guide.md) · [Lab 13: Compiler Pipeline →](solver-lab-13-parser-compiler-pipeline-junior-guide.md)

**Suppose you type a wild custom equation directly into a SPICE netlist ([Behavioral `B` Sources](behavioral-source.md)):**

```spice
B1 out 0 I={V(a)^2 * sin(V(b))}
```

Remember [Lab 5](solver-lab-05-nonlinear-companion-junior-guide.md): Newton-Raphson **cannot** solve a nonlinear source unless it knows the **exact partial derivative** (Jacobian slope) with respect to **every** voltage and current inside the formula:
- Column `V(a)` needs $\dfrac{\partial I}{\partial V(a)} = 2\,V(a)\sin(V(b))$
- Column `V(b)` needs $\dfrac{\partial I}{\partial V(b)} = V(a)^2\cos(V(b))$

Nobody pre-programmed your formula into `SpiceSharp`! How does `SpiceSharpBehavioral` figure out those exact derivatives — and why doesn't it just approximate derivatives numerically with $\frac{f(V + h) - f(V)}{h}$?

> **Inspect the AST & V-shaped Finite-Difference Error Curve live!** Open the offline [Solver Lab 12 Interactive Playground](../interactive/solver-lab-12-behavioral-autodiff.html) to view the symbolic derivative trees, drag perturbation step `h` from `10⁻²` down to `10⁻¹⁵`, and see why native C# components beat behavioral trees by `3.1×`!

---

## 1. Why Numerical Finite Differences `(f(V + h) − f(V)) / h` Fail in SPICE

You might think: *"Why build a symbolic calculus engine? Just pick a tiny step $h = 10^{-12}\text{ V}$ and compute $(f(V+h) - f(V)) / h$!"*

Try dragging `h` in Lab 12 and watch the **V-shaped error trap** of 64-bit IEEE-754 floating-point math (`~15.9` decimal digits of precision):
- **If `h` is too big ($10^{-3}\text{ V}$):** Secant truncation error $O(h \cdot f'')$ gives the wrong slope on steep diode/transistor knees, breaking quadratic Newton convergence!
- **If `h` is too small ($10^{-13}\text{ V}$):** $f(V + h)$ and $f(V)$ agree in their top 13 digits! Subtracting two nearly equal floating-point numbers wipes out 13 digits of precision (**catastrophic cancellation**), filling the Jacobian with random bit-noise!
- **Even at the "best" `h ≈ 10⁻⁸`:** You *still* lose **half of all 64-bit digits** (`~10⁻⁸` error) — and in circuits spanning microvolts (`10⁻⁶ V`) to kilovolts (`10³ V`), no single fixed `h` works everywhere!

**Symbolic Automatic Differentiation** walks the parsed expression tree **once** at setup time using exact calculus rules (product rule, chain rule, quotient rule), giving **full 16-digit machine precision (`~2×10⁻¹⁶`)** at every voltage with zero `h` tuning!

![Solver Lab 12 figure showing an expression AST differentiated symbolically into exact partial derivative trees on the left, and the finite-difference V-shaped floating-point error curve versus the flat 10^-16 symbolic auto-diff baseline on the right.](../figures/solver-lab-12-behavioral-autodiff-plot.svg)

---

## 2. When Behavioral `B`-Sources Shine vs. When to Upgrade to Native C#

| Feature | Behavioral `B`-Source (`I={...}` / `V={...}`) | Native C# Component (e.g. `KorenTriode`, `IdealDiode`) |
| --- | --- | --- |
| **Authoring speed** | **Seconds** — type any math right in `.cir`! | Minutes — write a 40-line `IBiasingBehavior` ([Lab 11](solver-lab-11-entity-behavior-lifecycle-junior-guide.md)) |
| **Derivative accuracy** | **16-digit exact** symbolic AST derivatives | **16-digit exact** hand-fused analytic derivatives |
| **Common Subexpression Reuse (CSE)** | Separate value & derivative trees may recompute `exp(x)` / `log(...)` multiple times | **Fused:** computes `exp` & `log` **once** in local `double` variables (`3.1×` faster `.TRAN`!) |
| **Hard `if(V(a)>0, 1, 0)` cliffs** | Derivative is `0` on both sides with an `∞` cliff — **blinds Newton!** | Smooth `C¹` spline / softplus transitions (`pnjlim` / limiting hooks available!) |

---

## 3. Guided Exercises in Interactive Lab 12

Open [solver-lab-12-behavioral-autodiff.html](../interactive/solver-lab-12-behavioral-autodiff.html) and try:

1. **Inspect Multi-Variable Jacobian Trees:** In **Story 1** (`V(a)² · sin(V(b))`), see how `B1` stamps two separate Jacobian columns (`∂I/∂V(a)` and `∂I/∂V(b)`).
2. **Drag `log₁₀(h)` Left to `−15`:** Click **Story 2** and drag `h` toward `10⁻¹⁵ V` to watch finite-difference error explode upward by 7 orders of magnitude while Symbolic AD stays rock-solid at `10⁻¹⁶`!
3. **Spot Duplicate `exp` / `log` Subtrees:** Click **Story 3** (`log(1 + exp(V(a)))^1.4`) to see why fusing `KorenTubeMath` in C# ([Tube Lab 13](tube-newton-koren-junior-guide.md)) cut `.TRAN` runtime by `3.1×`!
4. **Test the `if()` Cliff Trap:** Click **Story 4** (`if(V(a) > 0.5, 1, 0)`). Notice `∂I/∂V(a) = 0.000` — always replace sharp `if()` jumps in analog behavioral models with smooth `0.5*(1 + tanh((V(a)-0.5)/0.02))`!

---

## 4. Run It Yourself in SPICE: Multi-Variable Behavioral `B`-Source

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

Notice `B1`'s current depends on `V(a)`, `V(b)`, **and its own output voltage `V(out)`** (`0.05·V(out)` acts as a `-50 mS` active conductance against `RL = 100 Ω = 10 mS`, solved effortlessly in 1–2 Newton steps via `∂I/∂V(out)`)!

---

## 5. Beginner FAQ

- **We've seen how `SpiceSharp` stamps matrices, factors `LU`, runs Newton, steps `.TRAN`, and differentiates `B`-sources — how does `SpiceSharpParser` turn a raw `.cir` text file with `.INCLUDE`, `.PARAM`, `.IF`, and nested `.SUBCKT` hierarchies into that flat `SpiceSharp.Circuit` in the first place?**
  Time for our grand finale — open [Lab 13: Inside `SpiceSharpParser` & The 5-Stage `SpiceCompiler` Pipeline →](solver-lab-13-parser-compiler-pipeline-junior-guide.md)!
