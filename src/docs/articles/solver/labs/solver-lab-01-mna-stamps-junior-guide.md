# Solver Lab 1 Guide: MNA Stamps & Kirchhoff's Node Ledger (`Y · v = b`)

[Open Interactive Lab 1](../../../interactive/solver-lab-01-mna-stamps.html) · [All 17 Solver Labs](README.md) · [Deep-Dive Chapter: MNA](../mna.md) · [Lab 2: Voltage Branches →](solver-lab-02-voltage-branch-mna-junior-guide.md)

**Have you ever wondered why SPICE never uses textbook "series and parallel resistor simplification"?**

In school, you solve resistor networks by combining parallel pairs and series chains until one single resistor is left. That trick breaks immediately on a 5-resistor Wheatstone bridge (nothing is in series or parallel!) and is completely hopeless on a 10,000-transistor audio chip or a multi-stage tube amplifier.

Instead, `SpiceSharp` treats every wire junction (**node**) like a **bank account ledger** where **total current arriving must equal total current leaving** (Kirchhoff's Current Law, or **KCL**). Even better, SPICE does not assemble those equations by tracing messy loops across the schematic — each component simply walks up to one shared table of numbers (`Y · v = b`) and drops up to **four numbers** into its own corner. Those four numbers are called its **MNA Stamp**!

> **Play while you read!** Open the offline
> [Solver Lab 1 Interactive Playground](../../../interactive/solver-lab-01-mna-stamps.html)
> to spotlight individual resistors, watch their 4-corner stamps land inside `Y`,
> and cut the ground wires to trigger a real singular floating-node crash!

---

## If You're Still Confused, Start With These Six Sentences

1. **Every wire junction (`n1`, `n2`, `n3`) is one unknown voltage.** Ground (`0`) is defined as `0.000 V` forever, so SPICE never needs a row or column for Ground.
2. **SPICE converts every resistor into conductance `g = 1 / R`.** Multiplying by conductance (`I = g · V`) avoids dividing by resistance and lets every resistor drop plain additive numbers into a single matrix `Y`.
3. **A floating resistor between nodes `a` and `b` stamps exactly 4 corners:** `+g` on the two diagonals `(a, a)` and `(b, b)`, and `−g` on the two cross-cells `(a, b)` and `(b, a)`.
4. **A grounded resistor from node `a` to `0` stamps only 1 cell:** `+g` on diagonal `(a, a)`. Because node `0` is omitted, that single `+g` anchors the matrix to Ground so it can actually be solved!
5. **Known current sources go to the right-hand side vector `b`.** Because a `10 mA` current source does not depend on node voltage, it adds `0` entries to `Y` and simply deposits `+10 mA` into `b[n1]`.
6. **If a group of nodes has NO DC path to Ground, `det(Y) = 0` (Singular Matrix).** Without a ground anchor, shifting every node up by `+100 V` changes zero resistor currents — so there is no unique voltage answer!

### What This Lab Is NOT

- **Not a textbook mesh/loop-current method.** SPICE never searches for closed loops in your schematic; it only writes local node-by-node current balances (KCL).
- **Not limited to tiny 3-node circuits.** The exact same 4-corner `(+g, −g, −g, +g)` stamp scales cleanly to a 100,000-node integrated circuit without changing a single line of resistor code.
- **Not yet handling ideal `0 Ω` voltage sources.** Because `g = 1 / 0 = ∞`, ideal batteries and DC inductors need an extra branch-current row — that is [Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md).
- **Not changing the physics of Ohm's Law.** Writing `I = g · (v_a − v_b)` is mathematically 100% identical to `I = (v_a − v_b) / R`; conductance simply organizes all equations into one clean matrix `Y · v = b`.
- **Not "Gmin magically fixes broken schematics."** Adding `.OPTIONS GMIN=1e-12` only keeps the math from dividing by zero; a genuinely floating wire can still drift to megavolts or give meaningless bias voltages!

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Does **"Assembling a Symmetric Conductance Matrix `Y · v = b` via Modified Nodal Analysis Stamps"** sound like an intimidating university textbook? Relax — let's translate the entire mechanism into a **neighborhood water-pipe ledger**!

Imagine three rooftop water tanks (**Node `n1`, Node `n2`, Node `n3`**) connected by pipes of different widths, plus a garden hose (**`I1 = 10 mA`**) pouring water steadily into Tank `n1`, and two drain pipes (**`R1` and `R4`**) emptying down into the **ground-level swimming pool (Ground `0`)**:

- **The Water Height in each tank is its Voltage (`v1, v2, v3`).** Higher water pushes harder!
- **The Width of each pipe is its Conductance (`g = 1 / R`).** A wide pipe (`1 kΩ` → `1.0 mS`) lets lots of water flow per foot of height difference; a narrower pipe (`2 kΩ` → `0.5 mS`) lets half as much flow.
- **Kirchhoff's Current Law (KCL) is just common sense:** Once the water heights settle steady, every tank's **water pouring IN must equal water draining OUT** — otherwise the tank would keep filling up or emptying out!

Now here is `SpiceSharp`'s genius accounting trick:
- Instead of hiring one master plumber to crawl over the whole roof tracing complicated pipe loops, SPICE puts a **3-row spreadsheet (`Y`)** on the table — one row per tank (`n1, n2, n3`) — and tells **each individual pipe** to walk up and write its own 4 numbers onto the sheet!
- Pipe `R2` connects Tank `n1` to Tank `n2` with width `0.5`. It doesn't know or care what else is on the roof! It simply writes:
  - In Tank `n1`'s row: *"`+0.5` drains out of `n1`, minus `0.5` pushed back from `n2`."*
  - In Tank `n2`'s row: *"`−0.5` arrives from `n1`, plus `0.5` drains out of `n2`."*
- Notice that **every single pipe connecting two tanks adds `+0.5` and `−0.5` symmetrically!**
- What happens if you **close BOTH drain pipes (`R1` and `R4`) to the swimming pool** while keeping the `10 mA` garden hose running? Water pours into the sealed rooftop tanks with **nowhere to exit**! Even if you turn the hose off, are all three tanks at `0 feet`, `50 feet`, or `5,000 feet`? Nobody can tell — the spreadsheet refuses to solve (**Singular Matrix, `det(Y) = 0`**)!
- Open even a tiny pinhole leak to the pool (**`Gmin = 1e-12 S`**, a `1 TΩ` resistor), and the heights become mathematically defined again!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every math symbol, matrix label, and SPICE word in Lab 1 decoded in one friendly sentence:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **Node (`n1`, `n2`, `0`)** | A shared copper wire junction where component pins touch; every point on that wire has the exact same voltage. | One water tank shared by all pipes screwed into it. |
| **Ground (`0`)** | The universal `0.000 V` reference wire; omitted from the matrix because its voltage is already known. | Sea level (`0 ft`) that every mountain height is measured from. |
| **KCL (Kirchhoff's Current Law)** | Sum of currents leaving any node must equal sum of currents entering that node (`Net = 0`). | Every dollar deposited into a pass-through checking account must leave it. |
| **Conductance (`g = 1 / R`)** | How *easily* current flows through a resistor, measured in **siemens (`S`)** or **millisiemens (`mS = mA/V`)**. | Pipe diameter — bigger conductance means wider pipe! |
| **Matrix `Y`** | The `N × N` grid of conductance coefficients multiplying the unknown node voltages (`Y · v = b`). | The master ledger linking every tank's height to every pipe's flow. |
| **Unknown Vector `v`** | The list of node voltages `[v1, v2, v3]ᵀ` that `SpiceSharp` is solving to discover. | The mystery water heights we want the computer to find. |
| **RHS Vector `b`** | Right-hand side column of **known independent currents** injected into each node (e.g., `+10 mA` at `n1`). | Known garden hoses pumping steady water into each tank. |
| **MNA Stamp** | The tiny fixed pattern of numbers (`+g, −g, −g, +g`) a component adds to `Y` and `b` using only its own pins. | A rubber ink stamp each part presses onto its own corner of the ledger. |
| **Diagonal Cell `Y[i, i]`** | Sum of conductances of **every resistor touching node `i`**. Always positive for passive resistor circuits! | Total width of all pipes attached to Tank `i`. |
| **Off-Diagonal Cell `Y[i, j]`** | Negative conductance (`−g`) of resistors directly bridging node `i` and node `j` (`0` if not directly wired!). | A direct connecting pipe between Tank `i` and Tank `j`. |
| **Symmetric Matrix (`Y = Yᵀ`)** | Mirror cells match (`Y[1,2] == Y[2,1]`) because passive resistors push identically in both directions. | A two-way street with the exact same speed limit going North and South. |
| **Singular Matrix (`det(Y) = 0`)** | Matrix rows are redundant or contradictory, so no unique solution exists (usually a floating node with no DC path to `0`). | Trying to solve `x − y = 0` alone — could be `(1,1)`, `(50,50)`, or `(999,999)`! |
| **`.OPTIONS GMIN=1e-12`** | Tiny default `1 TΩ` (`10⁻¹² S`) safety leak SPICE can place to ground to keep floating nodes from crashing `det(Y)`. | A microscopic safety pinhole at the bottom of every tank. |
| **`ElementSet<double>`** | `SpiceSharp`'s pre-cached direct pointers to a resistor's 4 matrix cells so stamping takes `0` heap allocations! | Four bookmarked cells in Excel so you never search by row/column name again. |

</details>

---

## Visual Summary: How to Read Both Lab 1 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 1 MNA Stamp & Sweep Plot](../../../figures/solver-lab-01-mna-stamps-plot.svg) | **Left:** Color-coded `2×2` conductance matrix `Y · v = b` showing positive teal diagonals (`+g₁+g₃`, `+g₁+g₂`), negative orange off-diagonals (`−g₁`), and RHS `b`. **Right:** Solved voltages `V(n1)` and `V(n2)` as load `R2` sweeps from `0.5 kΩ` to `10 kΩ`. | Left: read each row as one node's KCL equation (`Row 1`: `1.33·v1 − 1.00·v2 = 6 mA`). Right: increasing `R2` shrinks `g2 = 1/R2` in cell `Y[2,2]`, lifting both node voltages smoothly upward. |
| [Lab 1 Ladder Schematic & Floating-Island Diagram](../../../figures/solver-lab-01-mna-stamps-diagram.svg) | **Left:** Full runnable 3-node ladder schematic (`I1 = 10 mA`, `R1 = 1 kΩ`, `R2 = 2 kΩ`, `R3 = 2 kΩ`, `R4 = 1 kΩ`) with node voltage badges (`8.33 V`, `5.00 V`, `1.67 V`) and exact branch currents. **Right:** Three stacked cards contrasting a Healthy Grounded Ladder, a Cut-Ground Floating-Island Crash (`det(Y) = 0`), and `.OPTIONS GMIN` rescue. | Left: verify KCL right on the schematic — `10.0 mA` enters `n1`, `8.33 mA` drops through `R1`, and `1.67 mA` marches right through `R2 → R3 → R4` (`8.33 + 1.67 = 10.00 mA`!). Right: compare why grounded resistors break the zero-sum row trap. |

**How to read any MNA matrix figure:** Look at the **diagonal cells** first (teal) — every resistor connected to a node adds a **positive** `+g` there. Next look at the **off-diagonal cells** (orange) — a nonzero `−g` at `(row i, col j)` simply means *"there is a physical resistor wired directly between node `i` and node `j`."* If two nodes aren't directly connected (like `n1` and `n3` in our 3-node ladder), cell `(1, 3)` stays strictly **`0`**!

---

## 1. The Bank-Ledger Trick: Why Conductance `g = 1 / R` Rules SPICE

Ohm's law is usually taught as $V = I \cdot R$, which puts resistance $R$ in the denominator when we solve for current: $I = (V_a - V_b) / R$. Inside a linear solver, multiplying is cleaner and safer than dividing, so SPICE immediately flips every resistor into **conductance** $g = 1 / R$ (measured in **siemens**, `S`, or **millisiemens**, `mS = mA / V`):

- A `1 kΩ` resistor has conductance **`g = 1.0 mS`** (`1.0 mA` per volt of drop).
- A `2 kΩ` resistor has conductance **`g = 0.5 mS`** (`0.5 mA` per volt of drop).
- A `10 kΩ` resistor has conductance **`g = 0.1 mS`** (`0.1 mA` per volt of drop).

Now look at a single floating resistor `R` (conductance `g`) wired between **Node `a`** and **Node `b`**:
- Current **leaving Node `a`** through `R` is: `+g · v(a) − g · v(b)`
- Current **leaving Node `b`** through `R` is: `−g · v(a) + g · v(b)`

Notice the magic modularity! To insert itself into the entire circuit's KCL equations, `SpiceSharp`'s `Resistor` does **not** need to inspect any other part in the schematic. Its `IBiasingBehavior.Load()` method simply **adds 4 numbers** into matrix `Y`:

```text
             Col a     Col b
   Row a  [   +g        -g   ]
   Row b  [   -g        +g   ]
```

And what if one leg of the resistor connects to **Ground (`Node 0`)**? Since Ground is permanently nailed to `0.000 V`, SPICE drops Row `0` and Column `0` from the matrix completely — so a grounded resistor from `n1` to `0` stamps **only ONE single diagonal cell**: `Y[1, 1] += g`!

> **Everyday Intuition — Why Every Part Only Needs to Know Its Own Two Wires!**
> Imagine organizing a 10,000-person potluck dinner. You don't ask one person to memorize all 10,000 dishes before writing the grocery list! Instead, you put ONE whiteboard on the wall and let each guest walk up, add `+1` to the dishes they bring, and walk away. In `SpiceSharp`, every resistor is a guest with a 4-corner rubber stamp: it stamps `+g, −g, −g, +g` onto its two rows/columns and walks away — and the finished matrix `Y` automatically obeys Kirchhoff's Current Law at every single node in the entire circuit!

![Solver Lab 1 figure showing a 3-node resistor ladder stamp pattern on the left and the resulting symmetric conductance matrix equation Y v = b on the right.](../../../figures/solver-lab-01-mna-stamps-plot.svg)

![Solver Lab 1 schematic of the 3-node resistor ladder showing node voltages, branch currents, and floating-island singular matrix behavior.](../../../figures/solver-lab-01-mna-stamps-diagram.svg)

---

## 2. Stamp Cheat-Sheet: Resistors, Current Sources & Ground

| What Connects Where | Matrix `Y` Cells Stamped | RHS Vector `b` Stamped | Why It Works |
| --- | --- | --- | --- |
| **Floating Resistor `R` (`a ↔ b`)** | `[a,a] += g`, `[b,b] += g`<br>`[a,b] -= g`, `[b,a] -= g` | None (`0`) | Every microamp leaving `a` enters `b` (notice each row & col of this stamp sums to `0`!) |
| **Grounded Resistor `R` (`a → 0`)** | `[a,a] += g` (**1 cell only!**) | None (`0`) | Drains `g · v(a)` out of the matrix into Ground `0 V` — breaks the zero-sum singularity! |
| **Current Source `I1` (`a → b`)** | None (`0`) | `b[a] -= I1`, `b[b] += I1` | Known independent current moves straight to the known right-hand side `b` |
| **Current Source `I1` (`0 → n1`)** | None (`0`) | `b[n1] += I1` | Pumps `+I1` straight into `n1` from Ground (Row `0` is omitted!) |
| **Floating Island (No path to `0`)** | Every row & col sums to `0`! | `det(Y) = 0` (**Singular!**) | Adding `+100 V` to every node wouldn't change any `v(a) − v(b)`! |

---

## Slow-Motion Freeze-Frame: Build Our `3×3` Ladder Matrix Stamp by Stamp!

Let's freeze time inside `SpiceSharp` and watch EVERY single component of our runnable 3-node ladder (`I1 = 10 mA`, `R1 = 1 kΩ`, `R2 = 2 kΩ`, `R3 = 2 kΩ`, `R4 = 1 kΩ`) stamp into a blank `3×3` matrix (in **millisiemens `mS`** and **milliamperes `mA`**, since `1 mS × 1 V = 1 mA`!).

### Frame 0 — Clear Matrix `Y` and RHS `b` to All Zeros
```text
        Col v1   Col v2   Col v3  |  RHS b
Row n1 [  0.0      0.0      0.0   |   0.0  ]
Row n2 [  0.0      0.0      0.0   |   0.0  ]
Row n3 [  0.0      0.0      0.0   |   0.0  ]
```

### Frame 1 — `I1 0 n1 10m` & Grounded Resistors `R1 (n1→0, 1 mS)` and `R4 (n3→0, 1 mS)`
- `I1` pumps `+10.0 mA` into `n1` → `b[1] += 10.0`.
- `R1` touches ONLY `n1` and Ground → `Y[1,1] += 1.0`.
- `R4` touches ONLY `n3` and Ground → `Y[3,3] += 1.0`.
```text
        Col v1   Col v2   Col v3  |  RHS b
Row n1 [ +1.0      0.0      0.0   |  +10.0 ]   <-- R1 & I1 landed!
Row n2 [  0.0      0.0      0.0   |    0.0 ]   <-- Still blank!
Row n3 [  0.0      0.0     +1.0   |    0.0 ]   <-- R4 landed!
```

### Frame 2 — Floating Resistors `R2 (n1↔n2, 0.5 mS)` and `R3 (n2↔n3, 0.5 mS)`
- `R2` stamps its 4 corners into rows/cols `(1, 2)`: `+0.5` on `(1,1)` & `(2,2)`, `−0.5` on `(1,2)` & `(2,1)`.
- `R3` stamps its 4 corners into rows/cols `(2, 3)`: `+0.5` on `(2,2)` & `(3,3)`, `−0.5` on `(2,3)` & `(3,2)`.
```text
        Col v1   Col v2   Col v3  |  RHS b
Row n1 [ +1.5     -0.5      0.0   |  +10.0 ]   <-- 1.5*v1 - 0.5*v2           = 10 mA
Row n2 [ -0.5     +1.0     -0.5   |    0.0 ]   <-- -0.5*v1 + 1.0*v2 - 0.5*v3 =  0 mA
Row n3 [  0.0     -0.5     +1.5   |    0.0 ]   <--          -0.5*v2 + 1.5*v3 =  0 mA
```
Notice cell `(1, 3)` and `(3, 1)` are strictly **`0.0`** because no single resistor connects `n1` directly to `n3`!

### Frame 3 — Solve `Y · v = b` by Hand in 3 Lines!
```text
1) From Row 3:  -0.5·v2 + 1.5·v3 = 0           -->  v2 = 3·v3
2) Plug into Row 2:  -0.5·v1 + 1.0·(3·v3) - 0.5·v3 = 0  -->  0.5·v1 = 2.5·v3  -->  v1 = 5·v3
3) Plug into Row 1:  1.5·(5·v3) - 0.5·(3·v3) = 10  -->  6·v3 = 10 mA  -->  v3 = 10 / 6 = 1.6667 V!

Final Exact Voltages:
  • v3 = 1.6667 V
  • v2 = 3 × 1.6667 = 5.0000 V
  • v1 = 5 × 1.6667 = 8.3333 V

KCL Sanity Check on Ground Return:
  • Current through R1 = 8.3333 V / 1 kΩ = 8.3333 mA
  • Current through R4 = 1.6667 V / 1 kΩ = 1.6667 mA
  • Total leaving into Ground = 8.3333 + 1.6667 = 10.0000 mA  ==  I1! (0.0000 nA error!)
```

---

## What If I Break It? (4 Concrete Everyday Scenarios & What Actually Happens)

### Scenario 1 — The Healthy Sweet Spot: Grounded Resistor Network (`R1 = 1 kΩ`, `R4 = 1 kΩ`)
- **What's happening:** Every node has a clean resistive DC path to Ground `0`, so matrix `Y` is symmetric positive-definite (`det(Y) > 0`).
- **What you measure:** Exact voltages (`v1 = 8.333 V`, `v2 = 5.000 V`, `v3 = 1.667 V`) solved in **1 single linear solve** (`0` Newton iterations needed!).

### Scenario 2 — Beginner Mistake #1: Deleting Both Ground Resistors (`R1` & `R4` Removed → Floating Island!)
- **What goes wrong:** You wire `I1`, `R2`, and `R3` cleanly, yet forget to connect any DC return path from `n1..n3` to node `0`!
- **What you actually see:** Add all 3 rows of `Y` together:
  - Col 1: `+0.5 − 0.5 + 0 = 0`
  - Col 2: `−0.5 + 1.0 − 0.5 = 0`
  - Col 3: `0 − 0.5 + 0.5 = 0`
  - Right-hand side: `10 + 0 + 0 = 10 mA`!
  The rows literally claim **`0 = 10 mA`**! `det(Y) = 0.000`, and `SpiceSharp` throws a **Singular Matrix** error!
- **The 1-step fix:** Ensure every isolated section (like a transformer secondary or capacitor-coupled grid) has at least one DC path to Ground `0` (e.g., a `1 MΩ`–`100 MΩ` bleed/grid-leak resistor).

### Scenario 3 — Beginner Mistake #2: Relying on `.OPTIONS GMIN=1e-12` to Hide a Missing Ground Wire!
- **What goes wrong:** You have a floating `10 mA` island and try to "fix" the singular error by trusting `Gmin = 1e-12 S` (`1 TΩ`!).
- **What you actually see:** The solver no longer crashes — **instead, it pushes `10 mA` through `1 TΩ`, reporting `V(n1) = 10,000,000,000 Volts` (10 Gigavolts!!)**!
- **The 1-step fix:** Never treat `Gmin` as a real circuit wire! Run `CircuitInspector` / `SmokeTester` ([Lab 13](solver-lab-13-parser-compiler-pipeline-junior-guide.md)) to locate and properly ground every floating island.

### Scenario 4 — Beginner Mistake #3: Typing `R2 n1 n2 0` (Zero-Ohm Resistor!)
- **What goes wrong:** You try to make a wire jumper by setting a resistor's value to `0` ohms.
- **What you actually see:** Conductance `g = 1 / 0 = ∞`! Either `SpiceSharp` rejects `R = 0` outright or injects `Infinity`/`NaN` into the matrix.
- **The 1-step fix:** For an ideal `0 Ω` jumper or ammeter, use a **`0 V` voltage source** (`Vjump n1 n2 0`), which adds a clean branch-current row instead of dividing by zero — see [Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md)!

---

## 3. Guided Exercises in Interactive Lab 1

Open [solver-lab-01-mna-stamps.html](../../../interactive/solver-lab-01-mna-stamps.html) and try these 4 experiments:

1. **Trace the 3-node ladder:** Click **Story 1**. With `I1 = 10 mA`, `R1 = R4 = 1 kΩ` (`1 mS`), and `R2 = R3 = 2 kΩ` (`0.5 mS`), verify that Row 1 reads `1.5·v1 − 0.5·v2 = 10 mA` (`1.5 × 8.333 − 0.5 × 5.000 = 12.50 − 2.50 = 10.00 mA`!) and check the KCL table at the bottom left: net error on every node is `0.000 nA`!
2. **Spotlight `R2`'s 4 corners:** Click **`R2 (1↔2)`** under *Spotlight Stamp*. Watch the 4 orange cells `[1,1], [1,2], [2,1], [2,2]` light up with `+0.500` and `−0.500 mS`.
3. **Break It! Create a Floating Island:** Click **Story 3** (cuts both ground resistors `R1` and `R4`). Add Row 1 + Row 2 + Row 3 in your head: `[0, 0, 0] · v = 10 mA`! Because `10 mA` enters the floating island with nowhere to exit to Ground, `det(Y) = 0.000` and `SpiceSharp` throws a singular-matrix error.
4. **Turn on `Gmin` Rescue:** Click **Story 4**. Adding a tiny diagonal leak `Gmin` from every node to Ground restores `det(Y) > 0` — just like `.OPTIONS GMIN=1e-12` in SPICE!

---

## 4. Run It Yourself in SPICE & C#

### A. Executable SPICE Verification Netlist

```spice
Solver Lab 01 - 3-Node Resistor Ladder MNA Stamp Check
I1 0  n1 10m
R1 n1 0  1k
R2 n1 n2 2k
R3 n2 n3 2k
R4 n3 0  1k
.OP
.MEAS OP v_n1 FIND V(n1) AT=0
.MEAS OP v_n2 FIND V(n2) AT=0
.MEAS OP v_n3 FIND V(n3) AT=0
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Solver Lab 01 - 3-Node...` | **Title line.** SPICE always treats Line 1 as the circuit name (never put a resistor on Line 1!). |
| **2** | `I1 0 n1 10m` | **Independent current source (`10 mA`):** pushes `10 mA` from Ground (`0`) *into* node `n1`, stamping `+0.010` into `RHS[n1]`. |
| **3** | `R1 n1 0 1k` | **Grounded `1 kΩ` resistor (`g = 1.0 mS`):** stamps `+1 mS` onto diagonal cell `Y[n1, n1]` ONLY! |
| **4** | `R2 n1 n2 2k` | **Floating `2 kΩ` resistor (`g = 0.5 mS`):** stamps all 4 corners `(+0.5, −0.5, −0.5, +0.5)` between `n1` and `n2`. |
| **5** | `R3 n2 n3 2k` | **Floating `2 kΩ` resistor (`g = 0.5 mS`):** stamps all 4 corners `(+0.5, −0.5, −0.5, +0.5)` between `n2` and `n3`. |
| **6** | `R4 n3 0 1k` | **Grounded `1 kΩ` resistor (`g = 1.0 mS`):** stamps `+1 mS` onto diagonal cell `Y[n3, n3]` ONLY! |
| **7** | `.OP` | **Operating Point analysis:** assembles `Y · v = b` and solves for steady DC node voltages. |
| **8–10** | `.MEAS OP v_n1 ... v_n3` | **Automated checks:** reads back `8.3333 V`, `5.0000 V`, and `1.6667 V`! |
| **11** | `.END` | **End of netlist.** |

</details>

### B. C# Quickstart: Watch `SpiceCompiler` Solve the 3-Node Matrix

```csharp
using System;
using SpiceSharpParser;

var result = SpiceCompiler.CompileText(@"3-Node MNA Ladder
I1 0 n1 10m
R1 n1 0 1k
R2 n1 n2 2k
R3 n2 n3 2k
R4 n3 0 1k
.OP
.MEAS OP v_n1 FIND V(n1) AT=0
.MEAS OP v_n2 FIND V(n2) AT=0
.MEAS OP v_n3 FIND V(n3) AT=0
.END");

foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

Console.WriteLine($"V(n1)={result.Model.Measurements["v_n1"][0].Value:F4} V, " +
                  $"V(n2)={result.Model.Measurements["v_n2"][0].Value:F4} V, " +
                  $"V(n3)={result.Model.Measurements["v_n3"][0].Value:F4} V");
```

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. Why is `Y` always symmetric (`Y[i, j] == Y[j, i]`) for passive resistor networks?**
  Because physical resistors are **bilateral**: a `1 V` rise at Node 1 pushes the exact same `0.5 mA` toward Node 2 as a `1 V` rise at Node 2 pushes toward Node 1. (In [Lab 3](solver-lab-03-controlled-sources-junior-guide.md), you'll see active amplifiers break this symmetry!)
- **2. Why is the sign `−g` on off-diagonal cells instead of `+g`?**
  Each row writes **total current LEAVING node `i`**. Raising `v(i)` pushes MORE current out of node `i` (`+g · v(i)`), whereas raising neighbor `v(j)` pushes current BACK IN (reducing current leaving `i` → `−g · v(j)`)!
- **3. Why did `I1 0 n1 10m` put `+10 mA` in `b[n1]` when the cheat-sheet said `b[a] -= I1, b[b] += I1`?**
  Match the pins! In SPICE, `I1 <from_a> <to_b> <amps>` sends current **from `a` to `b`**. Here `a = 0` (Ground, omitted!) and `b = n1`, so `b[n1] += 10 mA` — current is entering `n1`!
- **4. What if two resistors are wired in parallel between the exact same nodes `n1` and `n2`?**
  They both stamp `+g` and `−g` onto the exact same 4 cells using **`+=`** (addition, not overwrite!), so `Y[1,2]` automatically becomes `−(g_A + g_B)` — parallel conductances add automatically with zero special code!
- **5. Why can't I connect a voltage source `V1 n1 0 5` using a conductance stamp `g = 1 / R`?**
  An ideal voltage source has `R = 0 Ω`, so `g = 1 / 0 = ∞`! That exact puzzle is why Nodal Analysis had to be *"Modified"* — head straight to [Lab 2: Voltage Branches →](solver-lab-02-voltage-branch-mna-junior-guide.md)!

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** A `4 kΩ` resistor (`g = 0.25 mS`) is wired between node `n2` and Ground `0`. How many cells in matrix `Y` does it modify, and by how much?
   - *Peek:* **Exactly ONE cell** (`Y[n2, n2] += +0.25 mS`), because Ground (`0`) has no row or column in `Y`!
2. **Puzzle 2:** In our 3-node ladder (`n1`–`n2`–`n3`), why is cell `Y[1, 3]` equal to `0.0` even though current flows from `n1` to `n3`?
   - *Peek:* Matrix `Y` only stamps **direct 1-hop component connections**. Because no single resistor directly bridges `n1` to `n3`, `Y[1, 3] = 0` (the coupling happens through `n2` when `LU` solves the system!).
3. **Puzzle 3:** Suppose you cut `R1` (leaving only `R4` connected to Ground). Does the matrix become singular?
   - *Peek:* **No!** As long as at least **one** DC path connects the island to Ground (`n1 → R2 → n2 → R3 → n3 → R4 → 0`), `det(Y) > 0` and all 10 mA happily drain down through `R4` (`v3 = 10 V`, `v2 = 30 V`, `v1 = 50 V`)!
4. **Puzzle 4:** Why does SPICE write `I = g · V` instead of `V = I · R` inside `Resistor.Load()`?
   - *Peek:* Because each row of `Y · v = b` sums **currents** in terms of **unknown node voltages `v`**, so multiplying voltages by conductance `g = 1/R` puts every resistor's contribution directly into matrix `Y`!
