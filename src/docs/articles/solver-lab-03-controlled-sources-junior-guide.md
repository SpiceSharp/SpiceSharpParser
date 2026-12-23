# Solver Lab 3 Guide: Controlled Sources (`G, E, F, H`), Asymmetric Matrices & Op-Amp Feedback

[Open Interactive Lab 3](../interactive/solver-lab-03-controlled-sources.html) · [All 13 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [← Lab 2: Voltage Branches](solver-lab-02-voltage-branch-mna-junior-guide.md) · [Lab 4: Sparse LU & Fill-In →](solver-lab-04-sparse-lu-pivoting-junior-guide.md)

**Why can't you build an amplifier out of resistors, capacitors, and inductors alone?**

Because every passive component is **bilateral**: its stamp hits symmetric cells (`Y[a, b] == Y[b, a]`). Pushing on Node `a` pushes Node `b`, and pushing on Node `b` pushes right back on Node `a`.

An **amplifier** (a transistor, vacuum tube, or op-amp) is a **one-way street**: wiggling the **control port** (gate/grid/input) unleashes huge current or voltage at the **output port**, while wiggling the output port does *not* push DC current backward into the input! Inside `SpiceSharp`, that one-way street stamps **off-diagonal entries on one side of the matrix without matching entries on the mirror side** (`M[out, in] ≠ M[in, out]`).

> **Play while you read!** Open the offline [Solver Lab 3 Interactive Playground](../interactive/solver-lab-03-controlled-sources.html) to switch across all four SPICE controlled sources (`G, E, F, H`), see the orange asymmetric cells light up, and watch negative feedback lock an op-amp's closed-loop gain onto `1 / β` purely through linear matrix algebra!

---

## 1. The 4 SPICE Controlled Sources & Their MNA Stamps

Every active semiconductor model inside SPICE (BJTs, MOSFETs, JFETs, op-amps, and Koren tubes) is built out of four fundamental building blocks:

| SPICE Letter | Name | Senses → Drives | Extra Branch Row? | Where Gain Stamps in MNA Matrix |
| :---: | --- | --- | :---: | --- |
| **`G`** | **[VCCS](vccs.md)** (Transconductance `gm`) | Voltage → Current | **No (`+0`)** | `±gm` in rows `(out+, out−)` × cols `(ctrl+, ctrl−)` |
| **`E`** | **[VCVS](vcvs.md)** (Voltage Gain `A`) | Voltage → Voltage | **Yes (`+1`: `i_E`)** | Branch row: `v(out+) − v(out−) − A·(v(c+) − v(c−)) = 0` |
| **`F`** | **[CCCS](cccs.md)** (Current Gain `β`) | Current → Current | **No (`+0`*)** | `±β` in rows `(out+, out−)` × existing col `i(Vsense)` |
| **`H`** | **[CCVS](ccvs.md)** (Transresistance `Rm`) | Current → Voltage | **Yes (`+1`: `i_H`)** | Branch row: `v(out+) − v(out−) − Rm·i(Vsense) = 0` |

*\*Note: In SPICE, `F` and `H` measure current through a named voltage source `Vsense` — which already created column `i(Vsense)` in [Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md)! See [Device Stamps](solver/device-stamps.md) for full 4-pin tables.*

![Solver Lab 3 figure showing how VCCS G and VCVS E stamp unilateral off-diagonal entries that break matrix symmetry and solve closed-loop op-amp feedback directly.](../figures/solver-lab-03-controlled-sources-plot.svg)

---

## 2. How Matrix Algebra "Discovers" Op-Amp Negative Feedback Automatically

Think about a non-inverting op-amp built with `E1 out 0 in fb 10000` (`A = 10,000`), `Rf = 9 kΩ`, and `Rg = 1 kΩ` (feedback fraction $\beta = R_g / (R_g + R_f) = 0.10$):

- SPICE has **no special rule** saying *"op-amps have a virtual short $V(+) \approx V(-)$"*!
- SPICE simply stamps the resistor divider into the KCL row for `fb` (`v(fb) = 0.10 · v(out)`) and stamps `E1`'s branch equation into Row `i(E1)`:
  $$v(\text{out}) - A \cdot v(\text{in}) + A \cdot v(\text{fb}) = 0$$
- When `SparseLinearSystem` solves both rows together, Gaussian elimination combines them into:
  $$v(\text{out}) \cdot (1 + \beta A) = A \cdot v(\text{in}) \implies \frac{v(\text{out})}{v(\text{in})} = \frac{A}{1 + \beta A} = \frac{10000}{1 + 1000} = 9.99001 \approx 10.00\times!$$

The famous feedback formula $\frac{A}{1 + \beta A}$ isn't programmed anywhere in C# — **it emerges automatically from solving the asymmetric MNA matrix!**

---

## 3. Guided Exercises in Interactive Lab 3

Open [solver-lab-03-controlled-sources.html](../interactive/solver-lab-03-controlled-sources.html) and try:

1. **Spot the Asymmetric Cell (`G` VCCS):** Click **Story 1**. Notice `+10.00` at `[Row 2, Col 1]` while `[Row 1, Col 2]` is `0`. That single asymmetry is why SPICE uses general **Sparse `LU`** factorization instead of symmetric Cholesky factorization!
2. **Sweep Op-Amp Open-Loop Gain `A`:** Click **Story 2** (`E · VCVS`), then drag the **Open-Loop Gain `A`** slider from `10` up to `10,000`. Watch `V(out)/V(in)` lock onto `1/β = 10.00×` while `V(+) − V(−)` shrinks to `0.50 mV`!
3. **Inspect `F` (CCCS) & `H` (CCVS):** Click the **`F · CCCS`** and **`H · CCVS`** tabs to see how current-controlled devices read directly from column `i(Vin)`.
4. **Break It! Swap `+` and `−` Op-Amp Inputs:** Click **Story 4** (checks *Swap Op-Amp Inputs*). Watch `1 + βA` flip into `1 − βA` (positive feedback!): in a linear matrix it solves an inverted unstable mathematical root, whereas a real rail-limited op-amp slams straight into `VCC` or `VEE`!

---

## 4. Run It Yourself in SPICE

```spice
Solver Lab 03 - Non-Inverting Op-Amp Feedback via VCVS E1
V1 in  0  0.5
Rf out fb 9k
Rg fb  0  1k
RL out 0  2k
E1 out 0  in fb 10000
.OP
.MEAS OP v_out FIND V(out) AT=0
.MEAS OP v_fb  FIND V(fb)  AT=0
.END
```

- Ideal closed-loop gain is $1 + 9\text{ k}\Omega / 1\text{ k}\Omega = 10\times$, so for `0.5 V` input, `v_out = 4.9950 V` and `v_fb = 0.4995 V` (virtual-short difference `0.5 mV`)!

---

## 5. Beginner FAQ

- **Why do vacuum-tube and MOSFET models use `G` (VCCS) instead of `E` (VCVS)?**
  Look at our table above: `G` adds **zero extra matrix rows**, whereas `E` adds `+1` branch row and puts a `0` on the diagonal! Keeping matrices smaller and better-conditioned makes `.TRAN` faster — which is why native `KorenTriode` and `Mosfet` stamp transconductance `gm` directly as a VCCS!
- **Now that we have an asymmetric `N × N` matrix with `0`s on voltage-source diagonals, how does `SpiceSharp` solve it fast without wasting 99% of RAM on zeros?**
  Head to [Lab 4: Sparse Matrices, LU Fill-In & The Markowitz Game →](solver-lab-04-sparse-lu-pivoting-junior-guide.md)!
