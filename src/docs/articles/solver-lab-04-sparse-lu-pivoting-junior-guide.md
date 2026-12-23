# Solver Lab 4 Guide: Sparse Matrices, `LU` Factorization & The "Beat Markowitz!" Fill-In Game

[Open Interactive Lab 4](../interactive/solver-lab-04-sparse-lu-pivoting.html) · [All 13 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [← Lab 3: Controlled Sources](solver-lab-03-controlled-sources-junior-guide.md) · [Lab 5: Nonlinear Companion →](solver-lab-05-nonlinear-companion-junior-guide.md)

**Suppose you simulate a chip with `10,000` nodes.**
- A dense `double[10000, 10000]` array takes **`800 MB` of RAM** and $O(N^3) \approx 10^{12}$ math operations per Newton step (minutes per step!).
- Yet in a real circuit, each node only connects to **3 or 4 neighbors** — meaning **`99.96%` of the matrix is zero!**

`SpiceSharp.Algebra.SparseMatrix<T>` never allocates those zeros; it stores only nonzero entries in doubly linked row/column lists. **But there is a catch!** During Gaussian elimination (`A = L · U`), eliminating the wrong node first can create thousands of brand-new nonzeros called **fill-in**, turning your fast sparse matrix right back into a slow dense brick!

> **Play the game!** Open the offline [Solver Lab 4 Interactive Playground](../interactive/solver-lab-04-sparse-lu-pivoting.html) and click the 7 circuit nodes in your own order to try to beat `SpiceSharp`'s Markowitz pivot heuristic!

---

## 1. What Is "Fill-In" (In Plain Graph Language)?

Eliminating a node `p` from a circuit equation algebraically replaces `v(p)` everywhere using its neighbors' voltages. On the circuit graph, **eliminating a node connects all of its remaining neighbors to each other in a clique!**

Compare two elimination orders on a **7-node Star Circuit** where Node 1 (say, a shared `VCC` power rail) connects to 6 leaf nodes (`n2..n7`):

1. **Disaster Order (Eliminate Hub `n1` First):**
   `n1` touches all 6 outer nodes (`n2..n7`). Eliminating `n1` couples every outer node to every other outer node — spawning **`6 × 5 = 30` brand-new red fill-in entries** (`19 → 49` nonzeros, **100% dense**)!
2. **Markowitz Winner (Eliminate Leaves `n2..n7` First):**
   Leaf `n2` only touches `n1` (1 neighbor!). Eliminating `n2` updates `n1`'s diagonal and creates **`0` new edges**. Repeat for `n3, n4, n5, n6, n7`, and `n1` last → **`0` fill-ins total!**

![Solver Lab 4 figure comparing hub-first elimination creating 30 red fill-in entries against Markowitz leaf-first elimination creating zero fill-in entries on the exact same 7-node circuit.](../figures/solver-lab-04-sparse-lu-pivoting-plot.svg)

---

## 2. How `SpiceSharp` Chooses Pivots: Markowitz Score + Threshold Pivoting

Before factoring `L · U`, `SparseLinearSystem` balances **two goals** at every pivot step `k`:

| Goal | What Could Go Wrong? | How `SpiceSharp` Prevents It |
| --- | --- | --- |
| **1. Minimize Fill-In** | Eliminating a high-degree rail creates $(r_i - 1)(c_i - 1)$ fill-in cells | **Markowitz Score:** Picks candidate pivot minimizing `(rowNonzeros − 1) × (colNonzeros − 1)`! |
| **2. Numerical Stability** | Voltage sources stamp **`0.0` on the diagonal** ([Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md)), or tiny pivots amplify roundoff | **Threshold Pivoting (`RelativePivotThreshold`):** Rejects `0` or tiny pivots (`< 1e-3 × maxCol`) and swaps rows/columns! |
| **3. Fast Reuse Across Newton** | Searching for pivot order on every iteration takes extra time | **`OrderAndFactor()` vs. `Factor()`:** Computes Markowitz order once, then reuses the exact pivot order across Newton & `.TRAN` steps! |

See the deep-dive chapters [Sparse Matrix Internals](solver/sparse-matrix.md) and [Factorization and Pivoting](solver/factorization.md).

---

## 3. Guided Exercises in Interactive Lab 4

Open [solver-lab-04-sparse-lu-pivoting.html](../interactive/solver-lab-04-sparse-lu-pivoting.html) and play:

1. **Watch Hub-First Blow Up:** Click **Story 1**. Every single white cell in the `7×7` matrix turns into an orange `FILL` block (`+30` fill-ins, `91` inner-loop ops).
2. **Watch Markowitz Achieve Zero Fill-In:** Click **Story 2**. Leaves `n2..n7` eliminate first, leaving the `L + U` pattern identical to the original `19`-nonzero matrix (`12` ops — `7.6×` less work even on 7 nodes, and `>1,000×` faster on 1,000-node circuits!).
3. **Play "Star + Outer Ring" Yourself:** Click **Story 3**, then click node circles on the left canvas one by one. Can you match Markowitz's minimum fill-in score?
4. **Test MNA `0`-Diagonal Voltage-Source Pivoting:** Click **Story 4** (`MNA 0-Diagonal Pivot` topology). Notice branch rows `iV1` and `iV2` start with `0!` on the diagonal — eliminating node `n1` first fills a nonzero Schur-complement pivot onto `iV1`'s diagonal automatically!

---

## 4. Run It Yourself in SPICE

Here is the 7-node star + outer-ring resistor network from the game, solved in one sparse `LU` pass:

```spice
Solver Lab 04 - 7-Node Star and Ring Sparse Matrix Network
V1 n1 0  10
R12 n1 n2 1k
R13 n1 n3 2k
R14 n1 n4 1k
R15 n1 n5 2k
R16 n1 n6 1k
R17 n1 n7 2k
R23 n2 n3 4k
R45 n4 n5 4k
R67 n6 n7 4k
RL2 n2 0  2k
RL4 n4 0  2k
RL6 n6 0  2k
.OP
.MEAS OP v_n2 FIND V(n2) AT=0
.MEAS OP v_n3 FIND V(n3) AT=0
.END
```

---

## 5. Beginner FAQ

- **Why do we factor `A = L · U` instead of computing `A⁻¹` (matrix inverse)?**
  Even when `A` is 99.9% sparse, **`A⁻¹` is almost 100% dense**! Factoring into sparse triangular factors `L` and `U` (with Markowitz ordering) keeps `L` and `U` sparse so forward/back-substitution solves in $O(N)$ time!
- **Wait — everything in Track 1 (`Y · v = b` and `L · U`) only works for *linear* equations! How on earth does a linear matrix solve an exponential silicon diode or a curved MOSFET?**
  Welcome to Track 2! Open [Lab 5: Nonlinear Devices & The Norton Companion (`G_eq + I_eq`) →](solver-lab-05-nonlinear-companion-junior-guide.md)!
