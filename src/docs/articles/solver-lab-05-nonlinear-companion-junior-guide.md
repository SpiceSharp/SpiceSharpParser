# Solver Lab 5 Guide: Nonlinear Devices & The Norton Companion Stamp (`G_eq + I_eq`)

[Open Interactive Lab 5](../interactive/solver-lab-05-nonlinear-companion.html) · [All 13 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [← Lab 4: Sparse LU](solver-lab-04-sparse-lu-pivoting-junior-guide.md) · [Lab 6: Newton & `pnjlim` →](solver-lab-06-pnjlim-convergence-junior-guide.md)

**Here is the central paradox of SPICE:**
1. Linear algebra (`Y · v = b`) can **only** solve straight lines (`a·x + b·y = c`). You literally cannot put $e^{V / V_T}$ or $(V_{GS} - V_{th})^2$ inside a matrix cell!
2. Almost every interesting device in electronics — diodes, BJTs, MOSFETs, LEDs, vacuum tubes — has a **curved** $I(V)$ graph!

How does `SpiceSharp` bridge the two? At the current voltage guess $V_k$, **every nonlinear device disguises itself as a linear resistor $G_{\text{eq}}$ in parallel with an offset current source $I_{\text{eq}}$** — called its **Norton Companion Model**!

> **Play while you read!** Open the offline [Solver Lab 5 Interactive Playground](../interactive/solver-lab-05-nonlinear-companion.html) to drag voltage guess $V_k$ along a diode, NMOS, or `IdealDiode` curve, watch the tangent split into `G_eq` + `I_eq`, and see what breaks if you forget `I_eq`!

---

## 1. Why Every Nonlinear Device Needs TWO Stamps (`G_eq` AND `I_eq`)

Take any curved device $I = f(V)$ and stand at your current voltage guess $V_k$. Draw the **straight tangent line** touching the curve at $(V_k, f(V_k))$:

$$I_{\text{tangent}}(V) = f(V_k) + \underbrace{f'(V_k)}_{G_{\text{eq}}} \cdot (V - V_k)$$

Now expand the parentheses to group the unknown $V$ term separately from the known constants:

$$I_{\text{tangent}}(V) = \underbrace{G_{\text{eq}} \cdot V}_{\text{Resistor } G_{\text{eq}} \to \text{Matrix } Y} + \underbrace{\bigl(f(V_k) - G_{\text{eq}} \cdot V_k\bigr)}_{I_{\text{eq}} \to \text{RHS Vector } b}$$

Look at that two-part circuit!
1. **`G_eq = dI/dV` (Local Slope):** Stamps into the `4` conductance corners of matrix `Y`, **identical to a resistor** from [Lab 1](solver-lab-01-mna-stamps-junior-guide.md)!
2. **`I_eq = I(V_k) − G_eq · V_k` (Y-Axis Intercept at `V = 0`):** Stamps into the known right-hand-side vector `b`, **identical to an independent current source**!

![Solver Lab 5 figure showing a nonlinear diode I-V curve linearized at guess Vk into tangent slope Geq and negative Y-axis intercept Ieq, alongside its equivalent parallel resistor-plus-current-source Norton companion circuit.](../figures/solver-lab-05-nonlinear-companion-plot.svg)

---

## 2. The #1 Custom-Component Bug: Forgetting `I_eq` (or Getting Its Sign Backwards!)

Look at the orange tangent line on a forward-biased silicon diode at $V_k = 0.74\text{ V}$:
- The diode conducts $+3.5\text{ mA}$, and its slope is super steep ($G_{\text{eq}} \approx 92\text{ mS}$, or $10.8\,\Omega$).
- Follow that steep straight tangent line backward to $V = 0\text{ V}$: **it plunges far below zero to $I_{\text{eq}} \approx -65\text{ mA}$!**
- If you stamp `G_eq` into `Y` and **forget to stamp `−I_eq` into `b`**, you just modeled a `10.8 Ω` resistor passing through `(0, 0)` instead of a `0.7 V` diode — your simulation will output the completely wrong voltage even if you start right on the exact answer!

| Nonlinear Device (`a → b`) | Matrix `Y` Stamp (`G_eq`) | RHS `b` Stamp (`I_eq = I_k − G_eq·V_k`) | C¹ Smoothness Rule |
| --- | --- | --- | --- |
| **Shockley Diode** | $G_{\text{eq}} = \frac{I_S}{n V_T} e^{V_k / (n V_T)} + G_{\min}$ | `b[a] -= I_eq`, `b[b] += I_eq` | Smooth exponential everywhere |
| **NMOS Square-Law** | $g_m = \partial I_D / \partial V_{GS}$, $g_{ds} = \partial I_D / \partial V_{DS}$ | Subtract linearized terms from $I_D$ | Smooth transition across saturation |
| **[`CustomComponents.IdealDiode`](ideal-diode.md)** | Smooth transition between $1/R_{\text{off}}$ and $1/R_{\text{on}}$ | `b[a] -= I_eq`, `b[b] += I_eq` | Smooth spline knee prevents Newton chatter! |

See also [Linearizing Nonlinear Devices](solver/linearization.md).

---

## 3. Guided Exercises in Interactive Lab 5

Open [solver-lab-05-nonlinear-companion.html](../interactive/solver-lab-05-nonlinear-companion.html) and try:

1. **Step Newton by Hand:** Click **Story 1**, then click **⚡ Take 1 Newton Step (`V_k ← V_{k+1}`)** three times. Watch `V_k` jump `0.7400 → 0.710 → 0.7065 V` as the tangent locks onto the load-line intersection!
2. **Break It! Uncheck `Stamp RHS Intercept I_eq`:** Click **Story 2**. Watch the orange tangent snap onto `(0, 0)` and give a massively wrong `V_{k+1} = 0.13 V` instead of `0.71 V`!
3. **Compare NMOS & Smooth `IdealDiode`:** Click **Story 3** and **Story 4**, dragging `V_k` across the threshold knee to watch `G_eq` and `I_eq` morph smoothly.

---

## 4. Run It Yourself in SPICE & C#

### Standard SPICE Diode Companion Solve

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

### C# Quickstart: Smooth `IdealDiode` From `SpiceSharpParser.CustomComponents`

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

## 5. Beginner FAQ

- **Wait — in Lab 5 we started from a cozy guess `V_k = 0.74 V`. What happens in a real `.OP` run when SPICE starts cold from `V₀ = 0.00 V` with a `5 V` or `24 V` power supply?**
  Raw Newton shoots straight to `+24.0 V`, where $e^{24 / 0.02585} = 10^{403}\text{ A}$ overflows 64-bit floating-point arithmetic into `NaN`! See how SPICE's legendary `pnjlim` function tames that explosion in [Lab 6: Newton Pitfalls & `pnjlim` →](solver-lab-06-pnjlim-convergence-junior-guide.md)!
