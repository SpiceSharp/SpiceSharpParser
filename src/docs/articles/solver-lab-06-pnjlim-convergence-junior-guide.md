# Solver Lab 6 Guide: Why Raw Newton Explodes on Diodes — `pnjlim` & Dual Convergence

[Open Interactive Lab 6](../interactive/solver-lab-06-pnjlim-convergence.html) · [All 13 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [← Lab 5: Companion Stamp](solver-lab-05-nonlinear-companion-junior-guide.md) · [Lab 7: Homotopy Rescues →](solver-lab-07-homotopy-rescues-junior-guide.md)

**Try solving the simplest nonlinear circuit in electronics with textbook Newton-Raphson:**
`V1 = 5 V` → `R1 = 1 kΩ` → Silicon Diode `D1` (`Is = 1e-14 A`, `Vt = 25.85 mV`), starting from SPICE's default cold guess **`V₀ = 0.00 V`**.

1. At `V₀ = 0 V`, the diode curve is practically flat ($G_{\text{eq}} = I_S / V_T \approx 0.39\text{ pS}$, an open circuit!).
2. So on **Iteration #1**, the linear matrix sees a `5 V` battery into an open circuit and cheerfully outputs **`V₁ = +5.000 V`**!
3. Plug `V₁ = 5.000 V` into the Shockley diode equation:
   $$I_D = 10^{-14} \cdot e^{5.000 / 0.02585} = 10^{-14} \cdot e^{193.4} \approx \mathbf{1.9 \times 10^{70}\text{ Amps!}}$$
   *(On a `19 V` supply, $e^{19 / 0.02585} = e^{735} = \infty$ — immediate IEEE-754 `double` overflow and `NaN` matrix crash!)*
4. Even worse, if it doesn't overflow `double`, each Newton step down a pure exponential $e^{V / V_T}$ only moves left by **one thermal voltage $V_T = 25.85\text{ mV}$ per iteration** — needing **173 iterations** from `5 V` (and crashing past SPICE's `ITL1 = 100` iteration limit)!

> **Toggle `pnjlim` ON and OFF live!** Open the offline [Solver Lab 6 Interactive Playground](../interactive/solver-lab-06-pnjlim-convergence.html) to watch `173` agonizing crawl steps collapse to **7 iterations** with one 10-line function from 1975 Berkeley SPICE!

---

## 1. How `SpiceSharp`'s `pnjlim` (PN-Junction Step Limiter) Works

Inside `SpiceSharp.Components.Semiconductors.Semiconductor.LimitJunction`, every diode, BJT base-emitter/base-collector junction, and MOSFET bulk diode passes the matrix's raw voltage proposal `V_raw` through **`pnjlim(V_raw, V_old)`** *before* accepting it:

- Define the **critical knee voltage** $V_{\text{crit}}$ where the diode curve bends sharply (radius of curvature is minimum):
  $$V_{\text{crit}} = V_T \ln\!\left(\frac{V_T}{\sqrt{2}\, I_S}\right) \approx 0.6145\text{ V}$$
- Whenever `V_raw > V_crit` and the step jumps by more than `2 · Vt` (`~52 mV`), **compress the overshoot logarithmically**:
  $$V_{\text{used}} = V_{\text{old}} + V_T \ln\!\left(1 + \frac{V_{\text{raw}} - V_{\text{old}}}{V_T}\right)$$

Check what happens to that catastrophic `+5.000 V` jump on Step 1!
Instead of `5.000 V` ($10^{70}\text{ A}$), `pnjlim` maps it smoothly to **`~0.750 V`** (`38 mA`) — right inside the quadratic convergence zone, where Newton finishes to 6-digit accuracy in **6 more steps**!

![Solver Lab 6 figure comparing raw unclamped Newton jumping to 5 V and crawling backward 25.85 mV per step for over 160 iterations against pnjlim logarithmic damping converging cleanly in 7 iterations.](../figures/solver-lab-06-pnjlim-convergence-plot.svg)

---

## 2. Why `SpiceSharp` Uses a Dual Convergence Check (`|ΔV|` AND `|Î − I|`)

When does Newton stop iterating? Beginners often check only whether the voltage stopped moving: $|V_{k+1} - V_k| < \text{tol}$.

On a steep diode curve (or when `pnjlim` damped the voltage step!), **a tiny voltage difference can still hide a huge current mismatch!** Therefore `SpiceSharp` requires **both** tests to pass on every node and nonlinear device ([Convergence System](solver/newton.md)):

| Check | Formula in `SpiceSharp` | Option Knobs (`.OPTIONS`) | Why It's Needed |
| --- | --- | --- | --- |
| **1. Node Voltage Test** | $\|V_{k+1} - V_k\| \le \text{RELTOL} \cdot \max(\|V_{k+1}\|,\|V_k\|) + \text{VNTOL}$ | `RELTOL=1e-3`<br>`VNTOL=1e-6` (`1 µV`) | Ensures node & branch voltages settled |
| **2. Device Current Test** | $\|\hat{I}_{\text{linear}}(V_{k+1}) - I_{\text{true}}(V_{k+1})\| \le \text{RELTOL}\cdot \|I\| + \text{ABSTOL}$ | `RELTOL=1e-3`<br>`ABSTOL=1e-12` (`1 pA`) | Prevents `pnjlim` step-clamping from faking early convergence! |
| **Iteration Budgets** | DC `.OP` limit / DC Sweep / `.TRAN` step limit | `ITL1=100`, `ITL2=50`, `ITL4=10` | Guards against infinite oscillation |

---

## 3. Guided Exercises in Interactive Lab 6

Open [solver-lab-06-pnjlim-convergence.html](../interactive/solver-lab-06-pnjlim-convergence.html) and try:

1. **Inspect Iteration #1 in the Table:** With **Story 1** (`pnjlim ON`), look at Row `1`: `Matrix V_raw = 5.000 V`, `Used V_k = 0.750 V`, converging at step `7`!
2. **Uncheck `Enable pnjlim()`:** Click **Story 2**. Watch `Peak Diode Current` shoot to `1.9×10⁷⁰ A` and watch the solver fail at `ITL1 = 100` because it is still crawling down from `5.0 V` at `25.85 mV` per step!
3. **Test a `15 V` Supply:** Click **Story 3** (`15 V`, `pnjlim OFF` needs `560` iterations!), then check **`Enable pnjlim()`** — `560` steps drop to **`8` steps**!

---

## 4. Run It Yourself in SPICE

Even on a `24 V` industrial supply rail (which would overflow 64-bit `double` to `NaN` on Iteration 1 without `pnjlim`!), `SpiceSharp` converges effortlessly:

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

---

## 5. Beginner FAQ

- **If I write my own custom nonlinear component (like `KorenTriode`), how do I keep Newton from overflowing `exp()`?**
  Use smooth bounded growth functions! For example, `KorenTubeMath` uses an overflow-safe softplus `u > 50 ? u : Math.Log(1.0 + Math.Exp(u))` whose power-law slope is $O(V^{0.4})$ rather than $O(e^{40 V})$ — so it never overflows `double` even at `+500 V`!
- **What if a circuit has positive feedback (like a Schmitt trigger or SRAM flip-flop) where even `pnjlim` oscillates or faces 3 valid DC states?**
  That's when SPICE launches its automatic **Homotopy Continuation Rescue Ladder** — open [Lab 7: `Gmin` Stepping, Source Stepping & `.NODESET` →](solver-lab-07-homotopy-rescues-junior-guide.md)!
