# Solver Lab 7 Guide: Homotopy Rescues — `Gmin` Stepping, Source Stepping & `.NODESET`

[Open Interactive Lab 7](../interactive/solver-lab-07-homotopy-rescues.html) · [All 13 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [← Lab 6: Newton & `pnjlim`](solver-lab-06-pnjlim-convergence-junior-guide.md) · [Lab 8: `.AC` Complex Matrix →](solver-lab-08-ac-complex-matrix-junior-guide.md)

**What does `SpiceSharp` do when direct `.OP` Newton-Raphson fails to converge after `ITL1` iterations — or when a flip-flop latch has *three* mathematically valid DC operating points?**

It doesn't give up right away! Behind the scenes, `BiasingSimulation` runs an automatic **Homotopy (Continuation) Rescue Ladder**:
1. **Deform the hard circuit into an easy circuit** that has **one obvious, rock-solid DC solution**.
2. **Gradually morph the circuit back to reality** in small steps, using each converged solution as a warm-start guess for the next step!

> **Scrub the continuation slider live!** Open the offline [Solver Lab 7 Interactive Playground](../interactive/solver-lab-07-homotopy-rescues.html) to watch a single easy root split (bifurcate) into 3 flip-flop branches on the classic CMOS butterfly diagram, and steer HIGH vs. LOW with `.NODESET`!

---

## 1. SpiceSharp's 3-Rung DC `.OP` Rescue Ladder

Whenever you run `.OP` (or the initial DC operating point before `.AC` and `.TRAN`), `SpiceSharp` tries up to three strategies in sequence ([Analysis Algorithms](solver/analyses.md#core-biasing-algorithm)):

| Rung | Algorithm in `SpiceSharp` | How It Deforms the Circuit | Why It Rescues Hard Circuits |
| :---: | --- | --- | --- |
| **#1** | **Direct Newton-Raphson** | Real circuit (`Gmin = 1e-12 S`, full `100%` supplies) | Fastest (`3–10` iterations on 95% of circuits) |
| **#2** | **Diagonal `Gmin` Stepping** | Temporarily adds huge conductance (`~10⁻² S`, i.e. `100 Ω`!) from every node to Ground, then steps `G_diag → 0` by factors of `10` | Heavy ground shunts kill high loop gain and flatten S-curves into **1 unique root**! |
| **#3** | **Source Stepping (`α: 0% → 100%`)** | Scales all independent `V` and `I` sources by `α = 0` (where `v = 0 V` everywhere is exact!), then ramps `α → 1.0` | Tracks power-up smoothly from `0 V` up to full `VDD`, backing off `Δα` if any step stumbles! |

![Solver Lab 7 figure showing a 3-equilibrium bistable latch S-curve on the left and the continuation homotopy path ramping safely from a unique easy root at alpha=0 to the desired full-power operating point at alpha=1 on the right.](../figures/solver-lab-07-homotopy-rescues-plot.svg)

---

## 2. `.NODESET` vs. `.IC`: How Two-Pass Springs Steer Flip-Flops & Latches

Suppose you simulate two identical cross-coupled inverters or transistors (an SRAM cell or bistable multivibrator) powered by `5 V`:
- By pure symmetry, **`V(Q) = 2.50 V, V(Qbar) = 2.50 V`** satisfies every KCL equation to 16 decimal places!
- In real life, thermal noise instantly tips that razor-edge metastable point into either **`Q = HIGH (4.9 V), Qbar = LOW (0.1 V)`** or **`Q = LOW, Qbar = HIGH`**.

How do you tell SPICE which stable latch state you want *without* permanently forcing the node to an artificial voltage? Use **[`.NODESET`](nodeset.md)**!

1. **Pass 1 (Spring Attached):** `SpiceSharp` attaches a strong Norton guide spring (`G_nodeset` resistor + `G_nodeset · V_target` current source) pulling `Q` into the upper (or lower) valley until Newton converges.
2. **Pass 2 (Spring Deleted!):** `SpiceSharp` **removes the `.NODESET` spring completely** and runs Newton again from that warm start — letting the circuit settle onto its **100% authentic, unforced DC equilibrium**!

*(Compare with `.IC`: `.IC` keeps its strong forcing clamp active during the initial solve, which can leave non-equilibrium currents coiled up like a compressed spring at `t = 0+`!)*

---

## 3. Guided Exercises in Interactive Lab 7

Open [solver-lab-07-homotopy-rescues.html](../interactive/solver-lab-07-homotopy-rescues.html) and try:

1. **Count the 3 Butterfly Intersections:** Click **Story 1**. At `100% VDD`, count the 3 crossings of the Teal and Indigo inverter curves: top-left (`Q LOW`), center (`2.50 V` unstable), and bottom-right (`Q HIGH`).
2. **Scrub `Gmin` & Source Stepping from `0% → 100%`:** Click **Story 2** or **Story 3**, then drag **Continuation Progress** from `0%` up to `100%`. Watch the two curves start with **only 1 intersection** and smoothly fold into 3 intersections around `30%`!
3. **Flip the Latch With `.NODESET`:** Click **`.NODESET V(Q)=0.2 (LOW)`** vs. **`.NODESET V(Q)=4.8 (HIGH)`** on the left card and watch the converged operating point jump cleanly between the two stable corners!

---

## 4. Run It Yourself in SPICE: Steer a Symmetric 4-MOSFET CMOS SRAM Latch

Here is a genuine `SpiceSharp` under-the-hood subtlety ([`.NODESET`](nodeset.md)): during `.OP` iteration 0 (`IterationModes.Junction` / `InitJct`), built-in `MOSFET` and `BJT` models initialize their internal junction voltages to fixed device defaults (`Vto` / `Vcrit`), which can pull a 100%-symmetric latch back to its `2.50 V` midpoint even when `.NODESET` is present. To deterministically power up a symmetric CMOS SRAM latch in **State HIGH (`Q = 5 V, Qb = 0 V`)** vs. **State LOW (`Q = 0 V, Qb = 5 V`)**, use `.IC` with `.TRAN` — which attaches a Pass-1 forcing clamp during the initial operating-point solve and then releases the latch to hold its true self-sustaining DC state across time:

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

---

## 5. Beginner FAQ

- **When a real `.cir` fails `.OP` convergence, what should I check first?**
  90% of `.OP` failures come from: (1) missing DC path to Ground ([Lab 1](solver-lab-01-mna-stamps-junior-guide.md) / [Lab 13](solver-lab-13-parser-compiler-pipeline-junior-guide.md)), (2) unrealistic ideal switches or `if()` behavioral cliffs ([Lab 12](solver-lab-12-behavioral-autodiff-junior-guide.md)), or (3) missing `.NODESET` on a high-gain oscillator/latch.
- **Once `.OP` has found the exact DC operating point, how does `.AC` sweep 1,000 frequencies in less than a millisecond without running a single extra Newton iteration?**
  Welcome to Track 3! Open [Lab 8: `.AC` Small-Signal Linearization & `Complex` Matrices →](solver-lab-08-ac-complex-matrix-junior-guide.md)!
