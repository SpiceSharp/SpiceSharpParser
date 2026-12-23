# Solver Lab 2 Guide: Why MNA Is "Modified" — Voltage Sources, Inductors & Extra Branch Rows

[Open Interactive Lab 2](../interactive/solver-lab-02-voltage-branch-mna.html) · [All 13 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [← Lab 1: MNA Stamps](solver-lab-01-mna-stamps-junior-guide.md) · [Lab 3: Controlled Sources →](solver-lab-03-controlled-sources-junior-guide.md)

**Here is the problem that stumped early circuit simulators in the 1960s:**

In [Lab 1](solver-lab-01-mna-stamps-junior-guide.md), every component had to report **how much current it draws as a function of node voltages**: `I = g · (V_a − V_b)`.

Now plug in an ideal `6 V` battery `V1 n1 0 6`:
- What is its internal resistance? **`R = 0 Ω`**.
- What is its conductance `g = 1 / R`? **`1 / 0 = ∞`** (divide by zero!).
- How much current flows through a `6 V` battery? **The battery itself has no idea!** It supplies `6 mA` into `1 kΩ`, `6 A` into `1 Ω`, or `0 A` into an open switch. Its current depends completely on the *rest* of the circuit!

In 1975, Ho, Ruehli, and Brennan solved this cleanly with **Modified Nodal Analysis (MNA)**: whenever a device fixes a voltage instead of a current, **promote its unknown branch current `i_branch` to a brand-new variable in the matrix!**

> **Play while you read!** Open the offline [Solver Lab 2 Interactive Playground](../interactive/solver-lab-02-voltage-branch-mna.html) to inspect the `+1 / −1` border rows, see why a `0` lands on the diagonal, test a DC inductor, and crash the matrix with two parallel batteries!

---

## 1. How One Voltage Source Expands the Matrix by `+1` Row and `+1` Column

Suppose `V1` holds `V(a) − V(b) = E` volts, with unknown current `i(V1)` entering the `+` terminal (`a`) and leaving the `−` terminal (`b`):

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

![Solver Lab 2 figure contrasting Pure Nodal divide-by-zero on R=0 against Augmented MNA adding an extra branch current row and column with a zero diagonal entry.](../figures/solver-lab-02-voltage-branch-mna-plot.svg)

---

## 2. Two Huge Bonus Insights From MNA Branch Rows

### Insight A: Why SPICE Reports Negative Current `I(V1) = −2 mA` on Power Supplies!

Every component in SPICE defines positive current as **entering the first (`+`) node and leaving the second (`−`) node**:
- For a resistor `R1 top 0 3k` at `+6 V`, `2 mA` enters `top` → `I(R1) = +2 mA` (absorbing power).
- For the supply `V1 top 0 6`, `2 mA` pushes **out** of `top` (`+`) into the circuit, which means **`−2 mA` is entering `+`** → `I(V1) = −2.00 mA`!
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

## 3. Guided Exercises in Interactive Lab 2

Open [solver-lab-02-voltage-branch-mna.html](../interactive/solver-lab-02-voltage-branch-mna.html) and try:

1. **Inspect the `3×3` Divider Matrix:** Click **Story 1** (`V1 = 6 V`, `R1 = 1 kΩ`, `R2 = 2 kΩ`). Spot the orange `+1` borders and the yellow `0 (Pivot!)` diagonal cell, and verify `I(V1) = −2.00 mA`.
2. **Swap `R1` for DC Inductor `L1`:** Click **Story 2**. Watch the matrix expand to `4×4` with a second branch row `Eq L1` forcing `v(n1) = v(n2) = 6.00 V` and `I(L1) = +3.00 mA`!
3. **Crash SPICE With a Parallel Voltage Loop:** Click **Story 3** (`V1 = 6 V` in parallel with `V2 = 5 V`). Look at Rows 3 and 4: both have `[+1, 0, 0, 0]` on the left, demanding `v(n1) = 6 V` AND `v(n1) = 5 V` simultaneously (`SINGULAR`)!
4. **Rescue With `Rser = 0.20 Ω`:** Click **Story 4** (or drag the `Rser` slider right). Watch `−0.0002 kΩ` appear on `V2`'s diagonal, solving `5.00 A` of circulating battery current cleanly!

---

## 4. Run It Yourself in SPICE & C#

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

- Because `L1` stamps `V(n1) − V(n2) = 0`, `v_n2 = 6.000 V`.
- The `1 kΩ + 2 kΩ` divider produces `v_n3 = 4.000 V`.
- Total current leaving `V1`'s `+` pin is `6 V / 3 kΩ = 2 mA`, so `i_v1 = −0.002 A` (`−2 mA`)!

---

## 5. Beginner FAQ

- **What if two parallel ideal voltage sources have the *exact same* voltage (`6 V || 6 V`)? Shouldn't that work?**
  No — the matrix is **still singular**! Even though `6 V == 6 V` is not contradictory, how much of the `2 mA` load comes from `V1` versus `V2`? `1 mA + 1 mA`? `100 A − 99.998 A`? Infinitely many answers satisfy KCL, so `det(M) = 0` until at least one source has `Rser > 0`.
- **Does a `0 V` voltage source (`Vsense a b 0`) change the circuit?**
  Not at all — and SPICE engineers use `0 V` dummy sources as **ideal zero-ohm ammeters** (and current sensors for `F`/`H` controlled sources in [Lab 3](solver-lab-03-controlled-sources-junior-guide.md)) because MNA automatically solves `I(Vsense)` as a matrix unknown!
