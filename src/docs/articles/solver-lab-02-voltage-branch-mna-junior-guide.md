# Solver Lab 2 Guide: Why MNA Is "Modified" — Voltage Sources, Inductors & Extra Branch Rows

[Open Interactive Lab 2](../interactive/solver-lab-02-voltage-branch-mna.html) · [All 17 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [Deep-Dive Chapter: Equations](solver/equations.md) · [← Lab 1: MNA Stamps](solver-lab-01-mna-stamps-junior-guide.md) · [Lab 3: Controlled Sources →](solver-lab-03-controlled-sources-junior-guide.md)

**Here is the puzzle that stumped early circuit simulators in the 1960s:**

In [Lab 1](solver-lab-01-mna-stamps-junior-guide.md), every component had to report **how much current it draws as a function of node voltages**: `I = g · (V_a − V_b)`.

Now plug in an ideal `6 V` battery `V1 n1 0 6`:
- What is its internal resistance? **`R = 0 Ω`**.
- What is its conductance `g = 1 / R`? **`1 / 0 = ∞`** (divide by zero!).
- How much current flows through a `6 V` battery? **The battery itself has no idea!** It supplies `6 mA` into `1 kΩ`, `6 A` into `1 Ω`, or `0 A` into an open switch. Its current depends completely on the *rest* of the circuit!

In 1975, Ho, Ruehli, and Brennan solved this cleanly with **Modified Nodal Analysis (MNA)**: whenever a device fixes a **voltage** instead of a current, **promote its unknown branch current `i_branch` to a brand-new variable in the matrix!**

> **Play while you read!** Open the offline
> [Solver Lab 2 Interactive Playground](../interactive/solver-lab-02-voltage-branch-mna.html)
> to inspect the `+1 / −1` border rows, see why a `0` lands on the diagonal,
> test a DC inductor, and crash the matrix with two parallel batteries!

---

## If You're Still Confused, Start With These Six Sentences

1. **Ordinary Nodal Analysis breaks on ideal voltage sources because `g = 1 / 0 Ω = ∞`.** You cannot write a battery's current from its voltage alone.
2. **The "Modified" in MNA means adding one extra unknown — the source's branch current `i(V1)` — into the solution vector.** The matrix grows from `N × N` to `(N + 1) × (N + 1)`.
3. **The new column puts `+1` / `−1` into KCL, and the new row enforces `v(a) − v(b) = E`.** That lets the solver find every node voltage AND every battery current in one single pass!
4. **A `0` lands right on the main diagonal (`A[3, 3] = 0`).** That is completely normal (because `i(V1)` does not appear in `v(a) − v(b) = E`), and it is why SPICE's linear solver MUST use row/column pivoting ([Lab 4](solver-lab-04-sparse-lu-pivoting-junior-guide.md)).
5. **Inductors (`L`) ALSO add a branch-current row.** At DC (`.OP`), an ideal coil is a `0 V` short-circuit (`v(a) − v(b) = 0`), so stamping `1 / (jωL)` would divide by zero at `ω = 0`!
6. **Two ideal voltage sources in parallel (`6 V || 5 V` or even `6 V || 6 V`) always crash with a Singular Matrix.** Adding a tiny realistic series resistance (`Rser = 0.2 Ω`) puts `−Rser` on the branch diagonal and cures the crash instantly!

### What This Lab Is NOT

- **Not a hack or approximation.** Adding `i(V1)` as a matrix unknown enforces `V(a) − V(b) = E` to full 16-digit IEEE-754 precision (unlike approximating a battery with a sloppy `1 µΩ` Norton resistor, which wrecks numerical conditioning!).
- **Not saying SPICE's negative `I(V1) = −2 mA` is a bug.** SPICE uses the universal Passive Sign Convention: positive current enters pin `+`. A battery pushing `2 mA` *out* of `+` is receiving `−2 mA`!
- **Not only for batteries.** Independent voltage sources (`V`), inductors (`L`), VCVS (`E`), CCVS (`H`), and ideal switches all use MNA branch rows when needed.
- **Not slowing down SPICE noticeably.** Even in a 100-part circuit, you typically only have 2–10 voltage sources and inductors, so the matrix only grows by a tiny handful of rows.
- **Not letting you wire an ideal inductor directly across an ideal battery with zero resistance.** At DC, a `0 V` inductor in parallel with a `6 V` battery is the exact same singular short-circuit loop as `6 V || 0 V`!

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Remember our rooftop water-tank ledger from Lab 1? Every pipe (`R`) knew how to calculate its own flow from the water heights (`Flow = Width × Height_Drop`).

Now imagine installing a **magic constant-height water pump (`V1 = 6 V`)** guaranteed to hold Tank `n1` at **exactly `6.000 feet`**, no matter how much or how little water the house uses!

- **The Problem:** The spreadsheet asks the pump: *"Hey pump, how many gallons per minute are you pumping right now?"* The pump shrugs: *"I have NO idea! If all faucets are closed, I pump `0 GPM`. If someone opens the bathtub, I pump `10 GPM`. My job is ONLY to hold Tank `n1` at `6 feet`!"*
- **The 1975 MNA Genius Trick:** Instead of panicking, the spreadsheet manager adds **one brand-new mystery column** on the right called **`Pump_Flow`** (`i_V1`), and **one brand-new rule row** at the bottom saying:
  > *"Rule #3: Tank `n1` height MUST equal `6.000 feet`!"*
- **Two instant bonuses!**
  1. When the solver finishes the spreadsheet, it not only tells you every tank height (`n1 = 6 V`, `n3 = 4 V`), it ALSO hands you the exact **`Pump_Flow`** (`2 mA`) for FREE!
  2. Now suppose you install a **wide-open copper hose (`Inductor L1`)** connecting Tank `n1` to Tank `n2`. At steady DC, a coil of copper wire has zero resistance — it forces **`Tank n1 height == Tank n2 height`**! So the coil simply adds one more mystery flow column (`i_L1`) and one more rule: **`v(n1) − v(n2) = 0`**!
- **And why do two ideal batteries in parallel crash the spreadsheet?**
  Suppose Pump 1 writes *"Rule #3: Tank `n1` MUST be `6 feet`!"* and Pump 2 writes *"Rule #4: Tank `n1` MUST be `5 feet`!"* The two rules fight head-to-head with infinite force — **Singular Matrix!** Even if BOTH pumps say `6 feet`, how much water comes from Pump 1 vs. Pump 2? `50/50`? `99/1`? Infinite answers = still Singular! Put even a tiny real valve (**`Rser = 0.2 Ω`**) on one pump, and the math settles instantly!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every matrix term, sign rule, and device symbol in Lab 2 decoded in plain English:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **Branch Current (`i(V1)`)** | Unknown current flowing through a voltage-defined device (`V`, `L`, `E`, `H`), added as an extra matrix variable. | The mystery GPM reading on a constant-pressure water pump. |
| **Voltage Constraint Row** | Extra bottom row enforcing `1·v(a) − 1·v(b) = E` (for `V`) or `1·v(a) − 1·v(b) = 0` (for DC `L`). | A strict building-code rule nailed to the bottom of the ledger. |
| **Zero Diagonal (`A[3,3] = 0`)** | Empty `0` in the bottom-right corner of a voltage source's branch row because `v(a) − v(b) = E` doesn't contain `i(V1)`. | A rule about height that doesn't mention flow rate — needs row-swapping to solve! |
| **Passive Sign Convention** | Positive current enters the `+` terminal (Pin 1) and exits the `−` terminal (Pin 2) for EVERY SPICE component. | Checking whether money flows *into* or *out of* the top slot of a piggy bank. |
| **Negative `I(V1) = −2 mA`** | Current is **leaving** the `+` terminal of `V1` — meaning the power supply is **delivering** power to the circuit! | A battery draining (`−2 mA` entering `+` = `+2 mA` pushed out into the load). |
| **DC Inductor (`L` at `.OP`)** | At `0 Hz`, $Z_L = j\omega L = 0\,\Omega$, so `L` acts like an ideal `0 V` short-circuit wire with its own branch row `i(L)`. | A coiled copper hose with zero pressure drop once flow is steady. |
| **`−jωL` (AC Branch Diagonal)** | In `.AC` frequency sweeps, `L`'s branch row stamps `−jωL` on its diagonal (`v(a) − v(b) − jωL·i_L = 0`). | The coil waking up and pushing back against fast AC wiggles! |
| **`Rser` (Series Resistance)** | Small realistic internal resistance of a battery or coil (`0.01–1 Ω`), stamping `−Rser` onto the branch diagonal. | Realistic internal wire resistance inside a real AA battery or transformer winding. |
| **Voltage-Source Loop** | Two ideal `V` sources (or `V` + DC `L`) wired in a closed zero-resistance loop → duplicate matrix rows → Singular! | Two people trying to force the same thermostat knob to `68 °F` and `75 °F` at once. |
| **`0 V` Dummy Ammeter (`Vsense`)** | Writing `Vsense a b 0` inserts a zero-drop wire whose branch current `I(Vsense)` is solved automatically! | Clipping a lossless digital clamp meter onto any wire in your schematic. |
| **Pivoting** | Swapping matrix rows/columns during `LU` factorization so the solver never divides by a `0` diagonal! | Rearranging puzzle equations so you solve the easiest one first. |
| **Augmented Matrix** | The expanded `(N + M) × (N + M)` MNA matrix holding `N` node voltages plus `M` branch currents. | Adding an extra ledger annex for pumps and coils beside the tank table. |

</details>

---

## Visual Summary: How to Read Both Lab 2 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 2 Augmented Matrix & Sweep Plot](../figures/solver-lab-02-voltage-branch-mna-plot.svg) | **Left:** `3×3` augmented MNA matrix for `V1 = 10 V`, `R1 = 1 kΩ`, `R2 = 2 kΩ`, highlighting the orange `+1` branch borders and the red **`0 !`** bottom-right diagonal. **Right:** Solved `V(n2)` (teal, positive) and `I(V1)` (dashed orange, negative!) as `V1` sweeps `0 → 12 V`. | Left: read Row 3 straight across (`+1·v1 + 0·v2 + 0·i_V1 = 10 V`) — it literally locks `v1 = 10 V`! Right: notice `I(V1)` goes *below* zero (`−3.33 mA` at `10 V`), proving the supply is delivering current out of its `+` pin! |
| [Lab 2 Branch Schematic & Crash/Rescue Diagram](../figures/solver-lab-02-voltage-branch-mna-diagram.svg) | **Left:** Runnable schematic of `V1 (6 V)` → `L1 (10 mH)` → `R1 (1 kΩ)` → `R2 (2 kΩ)` showing node voltages (`6 V`, `6 V`, `4 V`) and the negative `I(V1)` sign-convention box. **Right:** Three stacked cards comparing **Ideal `6 V \|\| 5 V` Crash**, **`Rser = 0.2 Ω` Rescue (`5.00 A`)**, and the **`0 V` Ammeter (`Vsense`)** trick! | Left: notice `n1` and `n2` are both `6.0 V` because `L1` is a `0 V` short at DC! Right: see how adding `−0.2` onto the branch diagonal breaks the duplicate-row singularity immediately. |

---

## 1. How One Voltage Source Expands the Matrix by `+1` Row and `+1` Column

Suppose `V1` holds `V(a) − V(b) = E` volts, with unknown branch current `i(V1)` entering the `+` terminal (`a`) and leaving the `−` terminal (`b`):

1. **New Column `i(V1)` in KCL:** Add `+1 · i(V1)` to Node `a`'s KCL row and `−1 · i(V1)` to Node `b`'s KCL row.
2. **New Row for the Voltage Constraint:** Append one extra equation at the bottom of the matrix stating `1 · v(a) − 1 · v(b) + 0 · i(V1) = E`!

```text
               v(a)    v(b)   |  i(V1)        RHS
   KCL a    [   ..      ..    |   +1   ]   [   0   ]
   KCL b    [   ..      ..    |   -1   ] = [   0   ]
   -------------------------------------   ---------
   Eq V1    [   +1      -1    |    0   ]   [   E   ]
```

Look closely at the bottom-right corner: **`0` sits right on the main diagonal!**
That `0` is completely normal in MNA (because `i(V1)` doesn't appear in `v(a) − v(b) = E`), and it means the sparse linear solver **must** be able to swap pivot rows ([Lab 4](solver-lab-04-sparse-lu-pivoting-junior-guide.md)) so it never divides by zero!

> **Everyday Intuition — Why a `0` on the Diagonal Isn't Scary!**
> Write two super-easy equations: `x + y = 5` and `1·x + 0·y = 3`. The second equation has a `0` in front of `y` — does that mean it's impossible to solve? Of course not! You just read the second equation FIRST (`x = 3`), then plug `3` into the first equation (`y = 2`)! Swapping which row you solve first is called **pivoting**, and `SpiceSharp` does it automatically for every voltage source and inductor!

![Solver Lab 2 figure contrasting Augmented MNA adding an extra branch current row and column with a zero diagonal entry on the left against solved divider voltage and negative source current on the right.](../figures/solver-lab-02-voltage-branch-mna-plot.svg)

![Solver Lab 2 diagram showing V1 and DC inductor L1 branch currents, the SPICE negative supply current sign rule, and parallel battery crash versus Rser rescue.](../figures/solver-lab-02-voltage-branch-mna-diagram.svg)

---

## 2. Two Huge Bonus Insights From MNA Branch Rows

### Insight A: Why SPICE Reports Negative Current `I(V1) = −2 mA` on Power Supplies!

Every component in SPICE defines positive current as **entering the first (`+`) node and leaving the second (`−`) node**:
- For a resistor `R1 top 0 3k` at `+6 V`, `2 mA` enters `top` → **`I(R1) = +2 mA`** (absorbing power: `P = V × I = +12 mW`).
- For the supply `V1 top 0 6`, `2 mA` pushes **out** of `top` (`+`) into the circuit, which means **`−2 mA` is entering `+`** → **`I(V1) = −2.00 mA`** (`P = V × I = −12 mW`, meaning it *generates* `12 mW`!).
- **Rule of thumb:** Negative `I(V)` on a positive supply means the battery is **delivering** power; positive `I(V)` means it is being **charged**!

### Insight B: Why Inductors (`L`) Also Allocate a Branch Current Row!

At DC (`.OP`), a coil of wire `L1 a b 10m` has impedance $Z_L = j\omega L = 0\,\Omega$ — it is a **`0 V` short-circuit**! If SPICE tried to stamp `1 / (jωL)` into the conductance block, DC `.OP` would divide by zero. Instead, `SpiceSharp`'s `Inductor` allocates its own branch current unknown `i(L1)` (stamping `v(a) − v(b) = 0` in `.OP`, `v(a) − v(b) − jωL·i(L1) = 0` in `.AC`, and `v(a) − v(b) = dΦ/dt` in `.TRAN`)!

| Device | Extra MNA Branch Row? | Branch Diagonal Entry | Branch RHS Entry |
| --- | :---: | --- | --- |
| **Ideal Voltage Source `V1 a b E`** | **Yes (`+1`)** | `0` | `E` |
| **Battery with `Rser`** | **Yes (`+1`)** | `−Rser` | `E` |
| **Inductor `L1 a b L` (at DC `.OP`)** | **Yes (`+1`)** | `0` (`0 V` wire!) | `0` |
| **Inductor `L1 a b L` (in `.AC`)** | **Yes (`+1`)** | `−jωL` | `0` |

See also the deep-dive chapters [Reading the Circuit Equations](solver/equations.md) and [Inductor Stamps](solver/inductors.md).

---

## Slow-Motion Freeze-Frame: Watch a `5×5` Matrix Solve `V1 + L1 + R1 + R2`!

Let's write out the exact `5×5` augmented matrix for our runnable Lab 2 circuit (`V1 = 6 V` on `n1`, `L1` from `n1→n2`, `R1 = 1 kΩ` from `n2→n3`, `R2 = 2 kΩ` from `n3→0`) in **ohms/siemens** (or `mS` & `mA` — keep units consistent so `+1` stays clean: use `mS`, `V`, `mA`!):

```text
Unknowns:  x = [ v(n1),  v(n2),  v(n3),  i(V1)[mA],  i(L1)[mA] ]ᵀ

             v1     v2     v3   |  i(V1)   i(L1)  |  RHS
KCL n1    [  0.0    0.0    0.0  |   +1      +1    |   0.0 ]   (1) i(V1) + i(L1) = 0
KCL n2    [  0.0   +1.0   -1.0  |    0      -1    |   0.0 ]   (2) 1·v2 - 1·v3 - i(L1) = 0
KCL n3    [  0.0   -1.0   +1.5  |    0       0    |   0.0 ]   (3) -1·v2 + 1.5·v3 = 0
--------------------------------+-----------------+-------
Eq V1     [ +1.0    0.0    0.0  |    0       0    |  +6.0 ]   (4) v1 = 6.0 V
Eq L1     [ +1.0   -1.0    0.0  |    0       0    |   0.0 ]   (5) v1 - v2 = 0  --> v2 = v1!
```

Now trace all 5 unknowns falling like dominoes in 5 baby steps:
1. **Row 4 (`Eq V1`):** Immediately locks **`v(n1) = 6.000 V`**!
2. **Row 5 (`Eq L1`):** `6.000 − v(n2) = 0` → immediately locks **`v(n2) = 6.000 V`**!
3. **Row 3 (`KCL n3`):** `−1.0·(6.000) + 1.5·v(n3) = 0` → **`v(n3) = 6.000 / 1.5 = 4.000 V`**!
4. **Row 2 (`KCL n2`):** `1.0·(6.000) − 1.0·(4.000) − i(L1) = 0` → **`i(L1) = +2.000 mA`** (entering `n1`, leaving `n2`)!
5. **Row 1 (`KCL n1`):** `i(V1) + (+2.000 mA) = 0` → **`i(V1) = −2.000 mA`** (leaving `V1`'s `+` terminal)!

Every single voltage AND both branch currents popped out of ONE single `5×5` matrix solve!

---

## What If I Break It? (4 Concrete Everyday Scenarios & What Actually Happens)

### Scenario 1 — The Healthy Sweet Spot: `V1 = 6 V` Feeding `L1 → R1 → R2`
- **What's happening:** Every ideal voltage constraint (`V1` and DC `L1`) is in **series** with finite resistance (`R1 + R2 = 3 kΩ`), never forming a zero-ohm loop!
- **What you measure:** Exact `v(n1) = 6.0 V`, `v(n2) = 6.0 V`, `v(n3) = 4.0 V`, `I(L1) = +2.0 mA`, `I(V1) = −2.0 mA`.

### Scenario 2 — Beginner Mistake #1: Two Ideal Batteries in Parallel (`V1 n1 0 6` AND `V2 n1 0 5`)
- **What goes wrong:** You wire two ideal voltage sources directly to the exact same node `n1` with `0 Ω` between them.
- **What you actually see:** Rows 3 and 4 of the matrix are `[1, 0, 0, 0] = 6` and `[1, 0, 0, 0] = 5`. Subtracting Row 4 from Row 3 yields **`0 = 1 V`** — impossible! `SpiceSharp` immediately throws a **Singular Matrix** error!
- **The 1-step fix:** Add a realistic small series resistor (`Rser = 0.05–1 Ω`) in series with at least one source — putting `−Rser` on its branch diagonal so the exact circulating current `(6 − 5) / Rser` solves cleanly!

### Scenario 3 — Beginner Mistake #2: Wiring an Ideal Inductor Directly Across a Battery (`V1 n1 0 6` + `L1 n1 0 10m`)
- **What goes wrong:** You want to test an inductor's AC or transient current, so you hook `L1` straight across `V1` with zero winding resistance!
- **What you actually see:** During `.OP` (which `.AC` and `.TRAN` run first!), `L1` stamps `v(n1) = 0 V` while `V1` stamps `v(n1) = 6 V` — the exact same parallel voltage-loop crash (`Singular Matrix`)!
- **The 1-step fix:** Every real coil has copper winding resistance (`DCR`). Add a realistic series resistor (`Rcoil = 0.5 Ω`–`10 Ω`) in series with `L1`!

### Scenario 4 — Beginner Mistake #3: Measuring Power-Supply Current and Panicking Over the Minus Sign!
- **What goes wrong:** You run `.MEAS OP i_v1 FIND I(V1) AT=0` and see **`−0.002 A`**, thinking you wired the battery backwards!
- **What you actually see:** Your battery is wired **100% correctly**! Because positive `I(V1)` is defined as entering pin `+`, a `-2 mA` reading proves your supply is **delivering** `+2 mA` to your circuit!
- **The 1-step fix:** To display positive load current on a plot or measurement, simply negate it (`-I(V1)`) or insert a `0 V` ammeter (`Vsense n1 n1b 0`) oriented with `+` on the supply side so `I(Vsense) = +2.00 mA`!

---

## 3. Guided Exercises in Interactive Lab 2

Open [solver-lab-02-voltage-branch-mna.html](../interactive/solver-lab-02-voltage-branch-mna.html) and try:

1. **Inspect the `3×3` Divider Matrix:** Click **Story 1** (`V1 = 6 V`, `R1 = 1 kΩ`, `R2 = 2 kΩ`). Spot the orange `+1` borders and the yellow `0 (Pivot!)` diagonal cell, and verify `I(V1) = −2.00 mA`.
2. **Swap `R1` for DC Inductor `L1`:** Click **Story 2**. Watch the matrix expand to `4×4` with a second branch row `Eq L1` forcing `v(n1) = v(n2) = 6.00 V` and `I(L1) = +3.00 mA`!
3. **Crash SPICE With a Parallel Voltage Loop:** Click **Story 3** (`V1 = 6 V` in parallel with `V2 = 5 V`). Look at Rows 3 and 4: both have `[+1, 0, 0, 0]` on the left, demanding `v(n1) = 6 V` AND `v(n1) = 5 V` simultaneously (`SINGULAR`)!
4. **Rescue With `Rser = 0.20 Ω`:** Click **Story 4** (or drag the `Rser` slider right). Watch `−0.0002 kΩ` appear on `V2`'s diagonal, solving `5.00 A` of circulating battery current cleanly!

---

## 4. Run It Yourself in SPICE & C#

### A. Voltage Source + DC Inductor Branch Current Check

```spice
Solver Lab 02 - Voltage Source and DC Inductor Branch Currents
V1 n1 0  6
L1 n1 n2 10m
R1 n2 n3 1k
R2 n3 0  2k
.OP
.MEAS OP v_n2 FIND V(n2) AT=0
.MEAS OP v_n3 FIND V(n3) AT=0
.MEAS OP i_v1 FIND I(V1) AT=0
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Solver Lab 02 - Voltage...` | **Title line.** Names the voltage-branch & DC-inductor check. |
| **2** | `V1 n1 0 6` | **Ideal `6 V` supply:** adds branch current `i(V1)` and constraint row `V(n1) = 6.0 V`. |
| **3** | `L1 n1 n2 10m` | **`10 mH` inductor:** adds branch current `i(L1)` and DC short-circuit row `V(n1) − V(n2) = 0`. |
| **4** | `R1 n2 n3 1k` | **`1 kΩ` upper divider resistor** between `n2` (`6 V`) and `n3`. |
| **5** | `R2 n3 0 2k` | **`2 kΩ` lower divider resistor** to Ground (`0`), pulling `n3` to `⅔ × 6 V = 4.000 V`. |
| **6** | `.OP` | **DC Operating Point:** solves the `5×5` augmented matrix in one pass! |
| **7–9** | `.MEAS OP v_n2, v_n3, i_v1` | Verifies `v_n2 = 6.000 V`, `v_n3 = 4.000 V`, and `i_v1 = −0.002 A` (`−2.00 mA`)! |
| **10** | `.END` | **End of netlist.** |

</details>

### B. C# Quickstart: Read Both Node Voltages and Branch Currents Directly

```csharp
using System;
using SpiceSharpParser;

var result = SpiceCompiler.CompileText(@"Solver Lab 02 - Voltage Source and DC Inductor Branch Currents
V1 n1 0  6
L1 n1 n2 10m
R1 n2 n3 1k
R2 n3 0  2k
.OP
.MEAS OP v_n2 FIND V(n2) AT=0
.MEAS OP v_n3 FIND V(n3) AT=0
.MEAS OP i_v1 FIND I(V1) AT=0
.END");

foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

Console.WriteLine($"V(n2)={result.Model.Measurements["v_n2"][0].Value:F3} V, " +
                  $"V(n3)={result.Model.Measurements["v_n3"][0].Value:F3} V, " +
                  $"I(V1)={result.Model.Measurements["i_v1"][0].Value * 1000:F2} mA");
```

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. What if two parallel ideal voltage sources have the *exact same* voltage (`6 V || 6 V`)? Shouldn't that work?**
  No — the matrix is **still singular**! Even though `6 V == 6 V` is not contradictory, how much of the `2 mA` load comes from `V1` versus `V2`? `1 mA + 1 mA`? `100 A − 99.998 A`? Infinitely many answers satisfy KCL, so `det(M) = 0` until at least one source has `Rser > 0`.
- **2. Does a `0 V` voltage source (`Vsense a b 0`) change the circuit?**
  Not at all — and SPICE engineers use `0 V` dummy sources as **ideal zero-ohm ammeters** (and current sensors for `F`/`H` controlled sources in [Lab 3](solver-lab-03-controlled-sources-junior-guide.md)) because MNA automatically solves `I(Vsense)` as a matrix unknown!
- **3. Why doesn't a *capacitor* add an extra branch-current row like an inductor does?**
  Because at DC (`.OP`), a capacitor is an **open circuit (`g = 0`)** — zero division by zero! And in `.AC` (`jωC`) or `.TRAN` (`2C/Δt`), a capacitor easily writes its current as a finite conductance times voltage (`I = Y · V`), so it stamps right into the normal 4 conductance corners with zero extra rows!
- **4. How does a battery with `Rser` modify the branch row?**
  The voltage across the battery terminals is `v(a) − v(b) = E + Rser · i(V1)` (remember `i(V1)` enters `+`, so when delivering current `i(V1) < 0`, terminal voltage drops below `E`!). Moving `Rser · i(V1)` to the left side puts **`−Rser`** right on the branch diagonal cell `A[3, 3]`, replacing the `0`!
- **5. Why can't SPICE just replace every ideal voltage source with a `1 µΩ` Norton resistor behind the scenes?**
  Mixing a `10⁶ S` (`1 µΩ`) stamp next to a `10⁻⁶ S` (`1 MΩ`) stamp spans **12 orders of magnitude** in the same matrix, chewing up floating-point precision! Adding an exact `+1 / −1` branch row keeps the matrix clean and exact to 16 digits!

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** A `12 V` battery `V1 top 0 12` powers a `4 kΩ` load resistor `R1 top 0 4k`. What exact number (including sign!) does SPICE report for `I(V1)`?
   - *Peek:* **`−3.00 mA` (`−0.003 A`)**! `3 mA` leaves pin `+` into `R1`, which means `−3 mA` enters pin `+`.
2. **Puzzle 2:** You wire an ideal `10 mH` inductor `L1` in parallel with an ideal `5 mH` inductor `L2` between nodes `a` and `b`. Will `.OP` succeed or fail?
   - *Peek:* **Fail (Singular Matrix)!** At DC, BOTH inductors stamp `v(a) − v(b) = 0`, forming a zero-ohm inductor loop where DC current could circulate endlessly (`100 A` around the loop!). Give at least one inductor a small series winding resistance!
3. **Puzzle 3:** How many rows and columns does the MNA matrix have for a circuit with `3` non-ground nodes, `4` resistors, `1` capacitor, `1` voltage source, and `1` inductor?
   - *Peek:* **`5 × 5`**! (`3` node voltages + `1` branch current for `V` + `1` branch current for `L`; resistors and capacitors add `0` extra rows!)
4. **Puzzle 4:** Why is cell `A[3, 3] = 0` for an ideal voltage source `V1`, and what would happen if a naive solver tried to divide by `A[3, 3]` without pivoting?
   - *Peek:* Because the constraint `1·v(a) − 1·v(b) = E` has coefficient `0` on `i(V1)`. Dividing by `0` without pivoting would crash with `NaN`/`Infinity` — which is why `SpiceSharp` pivots rows/columns automatically ([Lab 4](solver-lab-04-sparse-lu-pivoting-junior-guide.md))!
