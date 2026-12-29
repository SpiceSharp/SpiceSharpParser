# Solver Lab 4 Guide: Sparse Matrices, `LU` Factorization & The "Beat Markowitz!" Fill-In Game

[Open Interactive Lab 4](../interactive/solver-lab-04-sparse-lu-pivoting.html) · [All 17 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [Deep-Dive Chapters: Sparse Matrix](solver/sparse-matrix.md) · [Factorization](solver/factorization.md) · [← Lab 3: Controlled Sources](solver-lab-03-controlled-sources-junior-guide.md) · [Lab 5: Nonlinear Companion →](solver-lab-05-nonlinear-companion-junior-guide.md)

**Suppose you simulate an integrated circuit or large audio console with `10,000` nodes.**
- A dense `double[10000, 10000]` 2D array consumes **`800 MB` of RAM** and takes $O(N^3) \approx 10^{12}$ math operations per single Newton iteration (several minutes for *one* step!).
- Yet in a real circuit, each wire node only connects to **3 or 4 neighboring parts** — meaning **`99.96%` of the matrix is pure zeros!**

`SpiceSharp.Algebra.SparseMatrix<T>` never allocates those zeros; it stores only nonzero entries in linked row/column lists. **But there is a sneaky trap!** During Gaussian elimination (`A = L · U`), eliminating the wrong node first can create thousands of brand-new nonzeros called **fill-in**, turning your lightning-fast sparse matrix right back into a slow, dense brick!

> **Play the game!** Open the offline
> [Solver Lab 4 Interactive Playground](../interactive/solver-lab-04-sparse-lu-pivoting.html)
> and click the 7 circuit nodes in your own order to try to beat `SpiceSharp`'s
> Markowitz pivot heuristic!

---

## If You're Still Confused, Start With These Six Sentences

1. **Circuit matrices are almost completely empty ("sparse").** In a 10,000-node circuit, `99.96%` of matrix entries are `0.0` because each node only touches 3–4 neighbors.
2. **Storing only nonzeros in linked lists saves `> 1,000×` RAM and time** — as long as elimination doesn't accidentally fill all those zeros back in!
3. **Eliminating a node connects ALL of its remaining neighbors to each other.** On a star circuit, eliminating the busy center hub (`n1`) first wires all 6 leaves into a dense web (`+30` red fill-in entries!); eliminating the 6 leaves first creates **`0` fill-in**!
4. **Markowitz ordering picks the pivot with the smallest `(rowCount − 1) × (colCount − 1)` score.** That simple formula automatically eliminates leaves first and saves busy power rails (`VCC`, `B+`) for last!
5. **Threshold pivoting protects against `0`-diagonal voltage sources and tiny unstable pivots.** Before accepting a low-fill pivot, `SpiceSharp` checks that it isn't tiny compared to the rest of its column (`RelativePivotThreshold`).
6. **`SpiceSharp` runs `OrderAndFactor()` ONCE, then reuses that exact pivot order via `Factor()` forever.** That is why iterations 2, 3, ... and thousands of `.TRAN` steps fly by with zero extra pivot searching!

### What This Lab Is NOT

- **Not changing the circuit's mathematical answer.** Hub-first elimination and Markowitz leaf-first elimination produce the **exact same node voltages** — one just does `7.6×` (or on big chips, `10,000×`!) less work!
- **Not computing a matrix inverse `A⁻¹`.** Even when `A` is `99.9%` empty, its inverse `A⁻¹` is almost `100%` dense! Factoring into sparse triangular `L` and `U` keeps memory tiny and solves in $O(N)$ time.
- **Not blindly chasing minimum fill-in at the expense of accuracy.** If the lowest-Markowitz diagonal cell is `0.0` (like `V1`'s branch row in [Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md)), threshold pivoting rejects it and swaps cleanly!
- **Not re-running Markowitz search on every Newton step.** Once the nonzero pattern and safe pivot order are locked in, `Factor()` just updates the numbers inside the existing linked-list nodes (zero new memory allocations!).
- **Not only for resistors.** The exact same sparse `LU` engine solves asymmetric controlled sources ([Lab 3](solver-lab-03-controlled-sources-junior-guide.md)), nonlinear Newton Jacobians ([Lab 5](solver-lab-05-nonlinear-companion-junior-guide.md)), and complex `.AC` / `.NOISE` matrices ([Lab 8](solver-lab-08-ac-complex-matrix-junior-guide.md) & [Lab 16](solver-lab-16-noise-adjoint-matrix-junior-guide.md))!

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine **7 friends planning a surprise party** in a **star-shaped phone tree**:
- **Alex (`n1`, the Hub)** has all 6 other friends' phone numbers (`n2, n3, n4, n5, n6, n7`).
- None of the 6 outer friends know each other's phone numbers — they only talk to Alex!

Now suppose you need to solve the seating plan by removing one person at a time ("Gaussian elimination"). Whenever you remove someone from the group, **all of their direct contacts have to swap phone numbers with each other** so no information is lost!

- **Disaster Order — Remove Alex (`n1`) First:**
  The instant you remove Alex, all 6 outer friends (`n2..n7`) have to swap numbers with *everybody else*! Previously there were only `6` phone lines; suddenly you just created **`15` new two-way phone lines (`30` new matrix entries!)** — everybody is now calling everybody! On a `1,000`-person star, removing the hub first creates **`999,000` new entries** and melts your laptop!
- **Markowitz Genius Order — Remove the 6 Quiet Leaves (`n2..n7`) First:**
  Friend `n2` ONLY knows Alex! When you remove `n2`, `n2` just hands their note to Alex — **ZERO new phone numbers exchanged!** Do the same for `n3, n4, n5, n6, n7`, and finally finish with Alex last. Total new phone lines created: **ZERO (`0` fill-ins!)**!

That's literally all **Markowitz Pivoting** is: count how many phone contacts each person has, and **always clear out the quiet 1-contact leaves BEFORE touching the busy central hub!**

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every sparse-matrix and `LU` term in Lab 4 decoded in plain English:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **Sparse Matrix** | A matrix where `> 95%` of entries are `0.0`; only nonzero cells are stored in memory! | A contact list storing only people you know, not 8 billion blank rows! |
| **Fill-In (`+F`)** | A brand-new nonzero cell created during Gaussian elimination in a spot that started out as `0.0`! | Two strangers forced to swap phone numbers when their mutual friend leaves. |
| **Clique** | A dense cluster where every remaining neighbor gets wired to every other neighbor after eliminating a hub. | A messy group chat where everyone suddenly replies-all to everyone else. |
| **Markowitz Score** | `(rowNonzeros − 1) × (colNonzeros − 1)` — upper bound on how many fill-ins eliminating that pivot could spawn! | Counting how many new introductions you'd cause by removing someone. |
| **`LU` Factorization** | Splitting `A = L · U` into a **Lower-triangular** (`L`) and **Upper-triangular** (`U`) matrix so solving is super fast! | Pre-chopping ingredients once so cooking (`Solve`) takes seconds. |
| **Forward / Back Substitution** | Solving `L · y = b` top-down, then `U · x = y` bottom-up — pure $O(\text{nonzeros})$ domino math! | Knocking down solved dominoes one variable at a time. |
| **Pivot Element** | The diagonal number `A[k, k]` you divide by during elimination step `k`. | The anchor equation you use to cancel variable `k` from every other row. |
| **Threshold Pivoting** | Refusing to pick a `0` or dangerously tiny pivot (`< RelativePivotThreshold × maxCol`) even if its fill-in score is `0`! | Refusing to stand on a rotten wooden plank just because it's the shortest path. |
| **Schur Complement** | The updated remaining submatrix `A[i,j] -= (A[i,k] / A[k,k]) · A[k,j]` after eliminating pivot `k`. | Handing a departing friend's leftover IOUs to their remaining contacts. |
| **`OrderAndFactor()`** | First-time factorization in `SpiceSharp`: searches for the Markowitz pivot order AND allocates any fill-in nodes once. | Designing the factory floor layout and building the assembly line. |
| **`Factor()`** | Fast repeat factorization: skips pivot search and updates existing `L`/`U` values in place! | Running the already-built assembly line 10,000 times per second. |
| **Doubly Linked Lists** | `SpiceSharp`'s `SparseMatrix<T>` connects each nonzero cell to its `NextInRow` & `NextInColumn` neighbors! | A pegboard with strings linking only the occupied pegs in each row and column. |

</details>

---

## Visual Summary: How to Read Both Lab 4 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 4 Matrix Fill-In Comparison Plot](../figures/solver-lab-04-sparse-lu-pivoting-plot.svg) | **Left:** `7×7` star matrix eliminated **Hub-First (`n1` first)** — all 30 empty white squares explode into orange **`+F` fill-in blocks** (`19 → 49` nonzeros, 100% dense!). **Right:** Exact same `7×7` circuit reordered **Markowitz Leaf-First (`n2..n7` first, hub `n1` last)** — stays at `19` nonzeros with **`0` fill-ins**! | Compare the sheer sea of orange `+F` cells on the left against the clean pale empty background on the right — both represent the **exact same circuit**, just numbered in a smarter elimination order! |
| [Lab 4 Graph Clique & Reuse Lifecycle Diagram](../figures/solver-lab-04-sparse-lu-pivoting-diagram.svg) | **Left:** Graph view showing removing hub `n1` creates a red **6-clique (`+30` edges, `91` ops)** vs. removing leaves `n2..n7` first (`0` new edges, `12` ops = `7.6×` faster!). **Right:** 3-step `SpiceSharp` sparse `LU` pipeline (**Markowitz Score → Threshold Pivoting → `OrderAndFactor()` once, `Factor()` forever**). | Left: visually see *why* fill-in happens — erasing the center of a star draws dashed red lines between every pair of outer nodes! Right: follow how `SpiceSharp` balances sparsity, `0`-diagonal safety, and speed. |

---

## 1. What Is "Fill-In" (In Plain Graph Language)?

Eliminating a node `p` from a circuit equation algebraically replaces `v(p)` everywhere using its neighbors' voltages:

$$A_{\text{new}}[i, j] = A[i, j] - \frac{A[i, p] \cdot A[p, j]}{A[p, p]}$$

Look at what happens whenever **both** `A[i, p] ≠ 0` and `A[p, j] ≠ 0`, even if `A[i, j]` started as **`0.0`**: the subtraction turns `A[i, j]` into a **brand-new nonzero (fill-in!)**! On the circuit graph, **eliminating a node connects all of its remaining neighbors to each other in a clique!**

Compare two elimination orders on a **7-node Star Circuit** where Node 1 (say, a shared `VCC` power rail) connects to 6 leaf nodes (`n2..n7`):

1. **Disaster Order (Eliminate Hub `n1` First):**
   `n1` touches all 6 outer nodes (`n2..n7`). Eliminating `n1` couples every outer node to every other outer node — spawning **`6 × 5 = 30` brand-new red fill-in entries** (`19 → 49` nonzeros, **100% dense**, `91` multiply-adds)!
2. **Markowitz Winner (Eliminate Leaves `n2..n7` First):**
   Leaf `n2` only touches `n1` (1 neighbor!). Eliminating `n2` updates `n1`'s diagonal and creates **`0` new edges**. Repeat for `n3, n4, n5, n6, n7`, and `n1` last → **`0` fill-ins total** (`12` multiply-adds — **`7.6×` less work** even on 7 nodes, and **`> 1,000×` faster** on 1,000-node chips)!

> **Everyday Intuition — Why Power Rails (`VCC`, `B+`) Always Go Last!**
> In any real audio amplifier or motherboard, the `+12 V` or `+250 V` power rail connects to *dozens* of stages at once — it is the ultimate "hub node"! Markowitz automatically sees that `B+` has 20 neighbors (`score = 19 × 19 = 361`), while a local cathode or emitter node only has 2 neighbors (`score = 1 × 1 = 1`), so it effortlessly leaves `B+` for the very end!

![Solver Lab 4 figure comparing hub-first elimination creating 30 red fill-in entries against Markowitz leaf-first elimination creating zero fill-in entries on the exact same 7-node circuit.](../figures/solver-lab-04-sparse-lu-pivoting-plot.svg)

![Solver Lab 4 diagram showing graph clique fill-in versus leaf-first elimination and SpiceSharp's Markowitz plus threshold pivoting reuse flow.](../figures/solver-lab-04-sparse-lu-pivoting-diagram.svg)

---

## 2. How `SpiceSharp` Chooses Pivots: Markowitz Score + Threshold Pivoting

Before factoring `L · U`, `SparseLinearSystem` balances **three goals** at every pivot step `k`:

| Goal | What Could Go Wrong? | How `SpiceSharp` Prevents It |
| --- | --- | --- |
| **1. Minimize Fill-In** | Eliminating a high-degree rail creates $(r_i - 1)(c_i - 1)$ fill-in cells | **Markowitz Score:** Picks candidate pivot minimizing `(rowNonzeros − 1) × (colNonzeros − 1)`! |
| **2. Numerical Stability** | Voltage sources stamp **`0.0` on the diagonal** ([Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md)), or tiny pivots amplify roundoff | **Threshold Pivoting (`RelativePivotThreshold`):** Rejects `0` or tiny pivots (`< 1e-3 × maxCol`) and swaps rows/columns! |
| **3. Fast Reuse Across Newton** | Searching for pivot order on every iteration takes extra time | **`OrderAndFactor()` vs. `Factor()`:** Computes Markowitz order once, then reuses the exact pivot order across Newton & `.TRAN` steps! |

See the deep-dive chapters [Sparse Matrix Internals](solver/sparse-matrix.md) and [Factorization and Pivoting](solver/factorization.md).

---

## Slow-Motion Freeze-Frame: Watch One Elimination Step Create Fill-In vs. Zero Fill-In!

Let's freeze a tiny **4-node Star (`n1` hub connected to `n2, n3, n4`)** with all `1 kΩ` (`1 mS`) resistors plus `1 kΩ` to ground on `n2, n3, n4`:

```text
Initial 4×4 Star Matrix (only 10 nonzeros out of 16 cells):
          n1    n2    n3    n4
   n1  [  +3    -1    -1    -1  ]   <-- Hub n1: 3 off-diag neighbors! Markowitz score = 3 × 3 = 9!
   n2  [  -1    +2     0     0  ]   <-- Leaf n2: 1 off-diag neighbor! Markowitz score = 1 × 1 = 1!
   n3  [  -1     0    +2     0  ]   <-- Leaf n3: Markowitz score = 1 × 1 = 1!
   n4  [  -1     0     0    +2  ]   <-- Leaf n4: Markowitz score = 1 × 1 = 1!
```

### Path A — Bad Order: Eliminate Hub `n1` First (`pivot = +3`)
To cancel `−1` in rows `n2, n3, n4`, we add `(+1/3) × Row n1` to each of rows `n2, n3, n4`!
Look at cell `(n2, n3)` (which started as **`0`**!):
```text
New A[n2, n3] = 0 + (1/3) × (-1) = -0.333   <-- BRAND-NEW FILL-IN!!
New A[n2, n4] = 0 + (1/3) × (-1) = -0.333   <-- BRAND-NEW FILL-IN!!
... All 6 off-diagonal zeros in the 3×3 block turn into -0.333 (100% DENSE)!
```

### Path B — Markowitz Order: Eliminate Leaf `n2` First (`pivot = +2`)
To cancel `−1` in Row `n1`, we add `(+1/2) × Row n2` to Row `n1`:
- Row `n2` ONLY has nonzeros in columns `n1` and `n2` (`0` in `n3` and `n4`!).
- So Row `n1`'s diagonal updates cleanly: `3 + (1/2)×(−1) = +2.5` — and cells `(n1, n3)` and `(n1, n4)` aren't even touched!
- Repeat for Leaf `n3` (`2.5 → 2.0`) and Leaf `n4` (`2.0 → 1.5`) → **ZERO new nonzeros created anywhere!**

---

## What If I Break It? (4 Concrete Everyday Scenarios & What Actually Happens)

### Scenario 1 — The Healthy Sweet Spot: Markowitz + Threshold Pivoting + `Factor()` Reuse
- **What's happening:** `OrderAndFactor()` runs once on Iteration 1, discovers the low-fill safe pivot sequence, and every subsequent Newton & `.TRAN` iteration calls `Factor()` with zero memory allocations.
- **What you measure:** Sparse $O(N)$ scaling — a 500-node circuit solves in sub-millisecond time!

### Scenario 2 — Beginner Mistake #1: Eliminating a High-Fanout Hub First (Ignoring Markowitz)
- **What goes wrong:** Solving in naive netlist order (`1, 2, 3, ...`) when Node `1` happens to be your main `VCC` rail connected to 50 stages!
- **What you actually see:** Eliminating Node `1` immediately fills in a `50 × 50` dense block (`2,450` fill-ins!), blowing up RAM and turning a `0.1 ms` solve into a `15 ms` crawl!
- **The 1-step fix:** Always let `SpiceSharp`'s `SparseRealSolver` / `SparseComplexSolver` run `OrderAndFactor()` — never use naive unpivoted row order on circuit matrices!

### Scenario 3 — Beginner Mistake #2: Setting `RelativePivotThreshold = 0` (Disabling Safety Pivoting!)
- **What goes wrong:** You think *"I'll turn off threshold pivoting to get even fewer fill-ins!"*
- **What you actually see:** The solver divides by a tiny `1e-14` pivot (or hits a `0.0` voltage-source diagonal!), amplifying floating-point rounding noise by `10¹⁴×` and spitting out garbage voltages or `NaN`!
- **The 1-step fix:** Keep `SpiceSharp`'s default threshold (`1e-3`) so every pivot is both sparse AND numerically sturdy!

### Scenario 4 — Beginner Mistake #3: Switching Topology Mid-Run Without Re-Ordering!
- **What goes wrong:** In a strongly nonlinear circuit (like an ideal switch flipping from `100 MΩ` to `0.01 Ω`), a previously large pivot can suddenly shrink close to `0`, making `Factor()` fail!
- **What you actually see:** `SpiceSharp` checks the return status of `Factor()`; if a pivot degrades past threshold, it automatically falls back to `OrderAndFactor()` to pick a fresh safe pivot order and keeps right on going!

---

## 3. Guided Exercises in Interactive Lab 4

Open [solver-lab-04-sparse-lu-pivoting.html](../interactive/solver-lab-04-sparse-lu-pivoting.html) and play:

1. **Watch Hub-First Blow Up:** Click **Story 1**. Every single white cell in the `7×7` matrix turns into an orange `FILL` block (`+30` fill-ins, `91` inner-loop ops).
2. **Watch Markowitz Achieve Zero Fill-In:** Click **Story 2**. Leaves `n2..n7` eliminate first, leaving the `L + U` pattern identical to the original `19`-nonzero matrix (`12` ops — `7.6×` less work even on 7 nodes, and `> 1,000×` faster on 1,000-node circuits!).
3. **Play "Star + Outer Ring" Yourself:** Click **Story 3**, then click node circles on the left canvas one by one. Can you match Markowitz's minimum fill-in score?
4. **Test MNA `0`-Diagonal Voltage-Source Pivoting:** Click **Story 4** (`MNA 0-Diagonal Pivot` topology). Notice branch rows `iV1` and `iV2` start with `0!` on the diagonal — eliminating node `n1` first fills a nonzero Schur-complement pivot onto `iV1`'s diagonal automatically!

---

## 4. Run It Yourself in SPICE & C#

### A. 7-Node Star + Outer-Ring Sparse Matrix Network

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

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Solver Lab 04 - 7-Node...` | **Title line.** Names our 7-node star + outer-ring sparse test network. |
| **2** | `V1 n1 0 10` | **Hub voltage rail (`10 V`):** connects to all 6 outer nodes — highest fanout hub in the matrix! |
| **3–8** | `R12..R17` | **6 radial star spokes** connecting hub `n1` to outer leaves `n2..n7`. |
| **9–11** | `R23, R45, R67` | **3 outer-ring bridges (`4 kΩ`)** pairing `(n2,n3)`, `(n4,n5)`, and `(n6,n7)` — adding extra off-diagonal coupling! |
| **12–14** | `RL2, RL4, RL6` | **3 load resistors (`2 kΩ`)** draining `n2, n4, n6` to Ground (`0`). |
| **15–17** | `.OP` & `.MEAS` | Runs `OrderAndFactor()` once and solves the `8×8` augmented sparse matrix cleanly (`v_n2 ≈ 7.27 V`, `v_n3 ≈ 9.09 V`). |
| **18** | `.END` | **End of netlist.** |

</details>

### B. C# Quickstart: Watch `SparseRealSolver` Solve a Tiny System Directly

```csharp
using System;
using SpiceSharp.Algebra;

var solver = new SparseRealSolver();
// 2-node divider: 1.5*v1 - 0.5*v2 = 10,  -0.5*v1 + 1.0*v2 = 0
solver.GetElement(new MatrixLocation(1, 1)).Value = 1.5;
solver.GetElement(new MatrixLocation(1, 2)).Value = -0.5;
solver.GetElement(new MatrixLocation(2, 1)).Value = -0.5;
solver.GetElement(new MatrixLocation(2, 2)).Value = 1.0;
solver.GetElement(1).Value = 10.0;

solver.OrderAndFactor(); // Runs Markowitz + threshold pivoting once!
var sol = new DenseVector<double>(2);
solver.ForwardSubstitute(sol);
solver.BackwardSubstitute(sol);
Console.WriteLine($"v1 = {sol[1]:F4} V, v2 = {sol[2]:F4} V");
```

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. Why do we factor `A = L · U` instead of computing `A⁻¹` (matrix inverse)?**
  Even when `A` is `99.9%` sparse, **`A⁻¹` is almost `100%` dense** (because changing almost *any* node's current slightly nudges *every* node's voltage)! Factoring into sparse triangular `L` and `U` with Markowitz ordering keeps `L` and `U` sparse so solving stays $O(N)$!
- **2. Does Markowitz ordering guarantee the *mathematically absolute* minimum fill-in on every graph?**
  Finding the absolute global optimum is NP-complete! Markowitz is a greedy heuristic — yet on real planar/hierarchical circuit graphs it routinely lands within a few percent of optimal in microseconds!
- **3. How does `SparseRealSolver` solve `V1`'s `0` diagonal during `OrderAndFactor()`?**
  Threshold pivoting refuses to pick `0.0` as a pivot. Instead, it picks the `+1` in the voltage-source row/column (swapping rows or columns) or eliminates the attached node first so a nonzero Schur-complement pivot appears automatically!
- **4. Why is `L · U` reuse ALSO huge for `.NOISE` analysis ([Lab 16](solver-lab-16-noise-adjoint-matrix-junior-guide.md))?**
  Because `Y = L · U` implies `Yᵀ = Uᵀ · Lᵀ`! Once `.AC` computes `L` and `U` at frequency `f`, `.NOISE` solves the transposed adjoint system `Yᵀ · z = e_out` **without re-factoring the matrix at all**!
- **5. Wait — everything in Track 1 (`Y · v = b` and `L · U`) only works for *linear* equations! How on earth does a linear matrix solve an exponential silicon diode or a curved MOSFET?**
  Welcome to Track 2! Open [Lab 5: Nonlinear Devices & The Norton Companion (`G_eq + I_eq`) →](solver-lab-05-nonlinear-companion-junior-guide.md)!

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** You have a 101-node Star circuit (1 central power hub connected to 100 leaf resistors). How many fill-ins are created if you eliminate the **100 leaves first** vs. the **hub first**?
   - *Peek:* Leaves first = **`0` fill-ins**! Hub first = **`100 × 99 = 9,900` fill-ins** (a dense `100×100` brick)!
2. **Puzzle 2:** A candidate pivot sits in a row with `3` total nonzeros and a column with `4` total nonzeros. What is its Markowitz score `(r − 1) × (c − 1)`?
   - *Peek:* `(3 − 1) × (4 − 1) = 2 × 3 =` **`6`** (meaning eliminating it can create at most `6` fill-in cells!).
3. **Puzzle 3:** Why does `SpiceSharp` call `OrderAndFactor()` on Iteration 1, and `Factor()` on Iterations 2–10?
   - *Peek:* `OrderAndFactor()` performs the expensive pivot-order search and allocates fill-in linked-list nodes **once**; `Factor()` reuses that exact structure to update numbers in place with zero heap allocations!
4. **Puzzle 4:** True or False: Reordering matrix rows/columns with Markowitz changes the solved circuit voltages slightly.
   - *Peek:* **False** (aside from negligible `1e-15` floating-point rounding) — reordering only permutes the sequence of equations; the exact same linear system `Y · v = b` is solved!
