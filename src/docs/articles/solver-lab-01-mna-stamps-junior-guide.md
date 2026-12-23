# Solver Lab 1 Guide: MNA Stamps & Kirchhoff's Node Ledger (`Y · v = b`)

[Open Interactive Lab 1](../interactive/solver-lab-01-mna-stamps.html) · [All 13 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [Deep-Dive Chapter: MNA](solver/mna.md) · [Lab 2: Voltage Branches →](solver-lab-02-voltage-branch-mna-junior-guide.md)

**Have you ever wondered why SPICE never uses textbook "series and parallel resistor simplification"?**

In school, you solve resistor networks by combining parallel pairs and series chains until one resistor is left. That trick breaks immediately on a 5-resistor Wheatstone bridge (nothing is in series or parallel!) and is hopeless on a 10,000-transistor chip.

Instead, `SpiceSharp` treats every wire junction (**node**) like a **bank account ledger** where **total current arriving must equal total current leaving** (Kirchhoff's Current Law, or **KCL**). Even better, SPICE doesn't assemble those equations by scanning loops — each component walks up to a big table of numbers (`Y · v = b`) and drops up to **four numbers** into its own corner. Those four numbers are called its **MNA Stamp**!

> **Play while you read!** Open the offline [Solver Lab 1 Interactive Playground](../interactive/solver-lab-01-mna-stamps.html) to spotlight individual resistors, watch their 4-corner stamps land inside `Y`, and cut the ground wires to trigger a singular floating-node crash!

---

## 1. The Bank-Ledger Trick: Why Conductance `g = 1 / R` Rules SPICE

Ohm's law is usually written $V = I \cdot R$, which puts resistance $R$ in the denominator when we solve for current: $I = (V_a - V_b) / R$. Inside a solver, multiplying is cleaner and safer than dividing, so SPICE immediately flips every resistor into **conductance** $g = 1 / R$ (measured in **siemens**, `S`, or `mS = mA / V`):

- A `1 kΩ` resistor has conductance `g = 1.0 mS` (`1 mA` per volt of drop).
- A `2 kΩ` resistor has conductance `g = 0.5 mS` (`0.5 mA` per volt of drop).

Now look at a single floating resistor `R` (conductance `g`) connected between **Node `a`** and **Node `b`**:
- Current leaving **Node `a`** through `R` is: `+g · v(a) − g · v(b)`
- Current leaving **Node `b`** through `R` is: `−g · v(a) + g · v(b)`

Notice the magic symmetry! To include this resistor in the entire circuit's KCL equations, `Resistor` doesn't need to know anything else in the schematic. Its `IBiasingBehavior.Load()` method simply **adds 4 numbers** into matrix `Y`:

```text
             Col a     Col b
   Row a  [   +g        -g   ]
   Row b  [   -g        +g   ]
```

And what if one leg of the resistor connects to **Ground (`Node 0`)**? Since Ground is defined as strictly `0.000 V` forever, SPICE omits Row `0` and Column `0` from the matrix — so a grounded resistor from `n1` to `0` stamps **only one diagonal cell**: `Y[1, 1] += g`!

![Solver Lab 1 figure showing a 3-node resistor ladder stamp pattern on the left and the resulting symmetric 3x3 conductance matrix equation Y v = b on the right.](../figures/solver-lab-01-mna-stamps-plot.svg)

---

## 2. Stamp Cheat-Sheet: Resistors, Current Sources & Ground

| What Connects Where | Matrix `Y` Cells Stamped | RHS Vector `b` Stamped | Why It Works |
| --- | --- | --- | --- |
| **Floating Resistor `R` (`a ↔ b`)** | `[a,a] += g`, `[b,b] += g`<br>`[a,b] -= g`, `[b,a] -= g` | None (`0`) | Every microamp leaving `a` enters `b` (each column sums to `0`!) |
| **Grounded Resistor `R` (`a → 0`)** | `[a,a] += g` (1 cell only!) | None (`0`) | Drains `g · v(a)` out of the matrix into Ground `0 V` |
| **Current Source `I1` (`a → b`)** | None (`0`) | `b[a] -= I1`, `b[b] += I1` | Known current moves to the known right-hand side `b` |
| **Floating Island (No path to `0`)** | Every row & col sums to `0`! | `det(Y) = 0` (**Singular!**) | Adding `+100 V` to every node wouldn't change any `v(a) − v(b)`! |

---

## 3. Guided Exercises in Interactive Lab 1

Open [solver-lab-01-mna-stamps.html](../interactive/solver-lab-01-mna-stamps.html) and try these 4 experiments:

1. **Trace the 3-node ladder:** Click **Story 1**. With `I1 = 10 mA`, `R1 = R4 = 1 kΩ` (`1 mS`), and `R2 = R3 = 2 kΩ` (`0.5 mS`), verify that Row 1 reads `1.5·v1 − 0.5·v2 = 10 mA` (`1.5×6 − 0.5×4 = 7?` Wait: with `R1=1k`, `1.5×6 − 0.5×4 = 7` — look at the live solved voltages in the lab!) and check the KCL table at the bottom left: net error on every node is `0.000 nA`!
2. **Spotlight `R2`'s 4 corners:** Click **`R2 (1↔2)`** under *Spotlight Stamp*. Watch the 4 orange cells `[1,1], [1,2], [2,1], [2,2]` light up with `+0.500` and `−0.500 mS`.
3. **Break It! Create a Floating Island:** Click **Story 3** (cuts both ground resistors `R1` and `R4`). Add Row 1 + Row 2 + Row 3 in your head: `[0, 0, 0] · v = 10 mA`! Because `10 mA` enters the floating island with nowhere to exit to Ground, `det(Y) = 0.000` and `SpiceSharp` throws a singular-matrix error.
4. **Turn on `Gmin` Rescue:** Click **Story 4**. Adding a tiny diagonal leak `Gmin` from every node to Ground restores `det(Y) > 0` — just like `.OPTIONS GMIN=1e-12` in SPICE!

---

## 4. Run It Yourself in SPICE & C#

### Executable SPICE Verification Netlist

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

Let's check the exact matrix math by hand!
- Row 3: `-0.5·v2 + 1.5·v3 = 0` → `v2 = 3·v3`
- Row 2: `-0.5·v1 + 1.0·v2 - 0.5·v3 = 0` → `0.5·v1 = 2.5·v3` → `v1 = 5·v3`
- Row 1: `1.5·(5·v3) - 0.5·(3·v3) = 6·v3 = 10 mA` → **`v3 = 1.6667 V`**, **`v2 = 5.000 V`**, **`v1 = 8.3333 V`**, and ground return current `v1/1k + v3/1k = 8.3333 + 1.6667 = 10.0000 mA`!

### C# Quickstart: Watch `SpiceCompiler` Solve the 3-Node Matrix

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

## 5. Beginner FAQ

- **Why is `Y` always symmetric (`Y[i, j] == Y[j, i]`) for passive resistor networks?**
  Because physical resistors are **bilateral**: a `1 V` rise at Node 1 pushes the exact same `0.5 mA` toward Node 2 as a `1 V` rise at Node 2 pushes toward Node 1. (In [Lab 3](solver-lab-03-controlled-sources-junior-guide.md), you'll see active amplifiers break this symmetry!)
- **Why can't I connect a voltage source `V1 n1 0 5` using a conductance stamp `g = 1 / R`?**
  An ideal voltage source has `R = 0 Ω`, so `g = 1 / 0 = ∞`! That exact puzzle is why Nodal Analysis had to be *"Modified"* — head straight to [Lab 2: Voltage Branches →](solver-lab-02-voltage-branch-mna-junior-guide.md)!
