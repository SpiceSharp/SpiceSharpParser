# Solver Lab 3 Guide: Controlled Sources (`G, E, F, H`), Asymmetric Matrices & Op-Amp Feedback

[Open Interactive Lab 3](../../../interactive/solver-lab-03-controlled-sources.html) · [All 17 Solver Labs](README.md) · [Deep-Dive Chapter: Device Stamps](../device-stamps.md) · [← Lab 2: Voltage Branches](solver-lab-02-voltage-branch-mna-junior-guide.md) · [Lab 4: Sparse LU & Fill-In →](solver-lab-04-sparse-lu-pivoting-junior-guide.md)

**Why can't you build an amplifier out of resistors, capacitors, and inductors alone?**

Because every passive component is **bilateral**: its stamp hits symmetric mirror cells (`Y[a, b] == Y[b, a]`). Pushing on Node `a` pushes Node `b`, and pushing on Node `b` pushes right back on Node `a` with the exact same strength.

An **amplifier** (a transistor, vacuum tube, or op-amp) is a **one-way street**: wiggling the **control port** (gate/grid/input) unleashes huge current or voltage at the **output port**, while wiggling the output port does *not* push DC current backward into the input! Inside `SpiceSharp`, that one-way street stamps **off-diagonal entries on one side of the matrix without matching entries on the mirror side** (`M[out, in] ≠ M[in, out]`).

> **Play while you read!** Open the offline
> [Solver Lab 3 Interactive Playground](../../../interactive/solver-lab-03-controlled-sources.html)
> to switch across all four SPICE controlled sources (`G, E, F, H`), see the orange
> asymmetric cells light up, and watch negative feedback lock an op-amp's closed-loop
> gain onto `1 / β` purely through linear matrix algebra!

---

## If You're Still Confused, Start With These Six Sentences

1. **Every active amplifier in SPICE is built from 4 one-way controlled sources:** `G` (VCCS), `E` (VCVS), `F` (CCCS), and `H` (CCVS).
2. **One-way gain breaks matrix symmetry (`M[out, in] ≠ M[in, out]`).** Raising the input changes output current (`+gm`), yet raising the output pushes `0` current back into the input!
3. **Breaking symmetry is why SPICE uses general Sparse `LU` instead of symmetric Cholesky.** Any circuit with a transistor, tube, or op-amp has an asymmetric matrix.
4. **Voltage-output sources (`E` and `H`) add `+1` extra MNA branch row, while current-output sources (`G` and `F`) add `0` extra rows.** That is why fast tube and MOSFET models stamp transconductance `gm` as a `G` (VCCS) instead of `E`!
5. **SPICE has ZERO hard-coded "op-amp virtual short" rules.** Stamping `E1` (`A = 10,000`) plus feedback divider `Rf / Rg` makes `V(out)/V(in) = A / (1 + βA) = 9.99×` pop out purely from solving the matrix!
6. **Swapping an op-amp's `+` and `−` inputs flips `(1 + βA)` into `(1 − βA)`.** In an ideal linear matrix that gives a bogus inverted unstable root; in real hardware it slams the output straight into the power rail!

### What This Lab Is NOT

- **Not a nonlinear transistor model yet.** `G, E, F, H` are pure **linear** gain blocks — they never saturate or clip at power rails (nonlinear curves start in [Lab 5](solver-lab-05-nonlinear-companion-junior-guide.md)!).
- **Not saying `F` and `H` can sense current through a resistor directly.** In classic SPICE syntax, `F` and `H` read the branch-current column of a named **voltage source** `Vsense` (often a `0 V` dummy ammeter from [Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md)!).
- **Not magic op-amp intelligence.** `SpiceSharp` does not "recognize" a non-inverting amplifier pattern; it just solves the same `M · x = b` linear algebra for every circuit!
- **Not restricted to DC.** The exact same asymmetric stamps work identically in `.AC` (with complex numbers) and `.TRAN` (at every time step)!
- **Not creating energy from nothing.** Controlled sources represent powered active stages (like a BJT powered by `VCC` or a tube powered by `B+`), hiding the supply rail so you can study gain and feedback cleanly.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine two neighbors living next door (**Input Node** and **Output Node**):

- **A Resistor (`R`) is a two-way doorway between their yards.** If Neighbor A throws a ball over the fence, it lands in Yard B; if Neighbor B throws a ball back, it lands in Yard A. On our matrix spreadsheet, Row A blames Col B AND Row B blames Col A by the exact same amount (`−g` in both mirror spots!).
- **A Controlled Source (`G` or `E`) is a one-way intercom microphone!**
  - A tiny microphone sits in Yard A (listening to Input Voltage without touching or draining a single microamp from Yard A!).
  - A giant stadium loudspeaker blasts inside Yard B (**`10,000×` louder!**).
  - If Neighbor A whispers into the mic, Yard B shakes with thunder (`M[out, in] = big!`).
  - If Neighbor B shouts at the loudspeaker, Neighbor A hears **nothing** (`M[in, out] = 0!`).
  - That's why the matrix is now **lopsided (asymmetric)** — one side of the diagonal has huge numbers, and the mirror side is zero!

Now watch the miracle of **Op-Amp Negative Feedback** with zero special rules:
- You wire a tiny listening wire (`Rf = 9 kΩ`, `Rg = 1 kΩ`) bringing **`10%` (`β = 0.10`)** of the stadium loudspeaker's volume back to the op-amp's `−` microphone!
- The op-amp screams: *"Output = `10,000 × (Input − 10% of Output)`!"*
- Think about that single sentence! If `Input = 0.500 V`, what could `Output` possibly be?
  - If `Output` tried to be `4.0 V`, `10%` is `0.40 V`, difference is `0.10 V`, times `10,000` = `1,000 V` (way too loud — pushes Output UP!).
  - If `Output` tried to be `5.5 V`, `10%` is `0.55 V`, difference is `−0.05 V`, times `10,000` = `−500 V` (way too negative — pulls Output DOWN!).
  - The **ONLY** peace treaty where both sides agree is **`Output = 4.9950 V`**, so `10%` is **`0.4995 V`**, leaving a whisper-tiny difference of **`0.0005 V` (`0.5 mV`)** that multiplied by `10,000` equals **`4.9950 V`!**
- Nobody taught `SpiceSharp` electronics textbooks — plain matrix algebra solved that peace treaty in one microsecond!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every letter, matrix symbol, and feedback term in Lab 3 decoded in plain English:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`G` (VCCS)** | **Voltage-Controlled Current Source** (`I_out = gm · V_ctrl`). Adds **0 extra rows**! | A faucet knob turned by a remote voltmeter — controls water flow! |
| **`E` (VCVS)** | **Voltage-Controlled Voltage Source** (`V_out = A · V_ctrl`). Adds **+1 branch row**. | An ideal op-amp or remote-controlled power supply. |
| **`F` (CCCS)** | **Current-Controlled Current Source** (`I_out = β · I(Vsense)`). Adds **0 extra rows**. | A BJT's collector current (`Ic = β · Ib`) multiplying base current! |
| **`H` (CCVS)** | **Current-Controlled Voltage Source** (`V_out = Rm · I(Vsense)`). Adds **+1 branch row**. | A transimpedance amplifier turning photodiode current into volts. |
| **Transconductance (`gm`)** | Output current per volt of input (`mA/V` or `mS`), the heart of tubes, MOSFETs, and BJTs! | How strongly pressing the gas pedal (`V`) increases engine torque (`I`). |
| **Asymmetric Matrix (`M ≠ Mᵀ`)** | A matrix where `M[row, col]` does NOT equal its diagonal mirror `M[col, row]`. | A one-way street or one-way intercom mirror! |
| **Open-Loop Gain (`A`)** | The raw, huge gain of an op-amp (`10,000×` to `1,000,000×`) *before* feedback is attached. | A sports car with no cruise control — wildly sensitive to the pedal! |
| **Feedback Fraction (`β`)** | Fraction of output voltage fed back to the inverting `−` input (`Rg / (Rg + Rf) = 0.10`). | The speedometer sensor feeding `10%` of your speed back to cruise control. |
| **Closed-Loop Gain (`A / (1 + βA)`)** | Final rock-steady gain once feedback locks in; approaches `1 / β = 10.0×` as `A` gets huge! | Cruise control locking cleanly at `60 mph` regardless of hills or engine wear. |
| **Virtual Short (`V+ ≈ V−`)** | Because `A` is huge (`10,000×`), `V(+) − V(−)` only needs `0.5 mV` to produce `5 V` output! | Barely tapping a power-steering wheel (`0.5 mm`) turns the whole car! |
| **Positive Feedback (`1 − βA`)** | Swapping `+` and `−` makes the output reinforce itself instead of self-correcting → unstable! | Holding a stage microphone right in front of its own speaker (screech!). |
| **Cholesky vs. General `LU`** | Cholesky only works on symmetric positive-definite matrices; SPICE MUST use general `LU` because `G/E/F/H` break symmetry! | A universal wrench (`LU`) vs. a specialty socket that only fits symmetric bolts. |

</details>

---

## Visual Summary: How to Read Both Lab 3 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 3 Controlled-Source Stamps & Feedback Plot](../../../figures/solver-lab-03-controlled-sources-plot.svg) | **Left:** Four stacked summary cards comparing `G`, `E`, `F`, and `H` equations and whether they add an extra branch row. **Right:** Closed-loop gain `A / (1 + βA)` plotted against `log10(Open-Loop Gain A)` from `1×` to `100,000×` for `β = 0.10`, `0.20`, and `0.50`. | Left: spot which devices stay lean (`G, F` = `+0` rows) vs. expand MNA (`E, H` = `+1` row). Right: watch all three curves climb steeply and then flatten onto razor-sharp horizontal ceilings (`10×`, `5×`, `2×`) once `β·A ≫ 1`! |
| [Lab 3 One-Way Blocks & Op-Amp Schematic](../../../figures/solver-lab-03-controlled-sources-diagram.svg) | **Left:** 2×2 diagram of all four one-way `Ctrl → Out` controlled sources. **Right:** Runnable non-inverting op-amp schematic (`E1`, `A = 10,000`, `Rf = 9 kΩ`, `Rg = 1 kΩ`, `RL = 2 kΩ`) showing solved node voltages (`in = 0.500 V`, `fb = 0.4995 V`, `out = 4.995 V`). | Left: note the one-way arrows — output never pushes back on `Ctrl`! Right: follow the orange feedback divider (`9k` + `1k`) carrying `10%` of `4.995 V` back to the `−` pin so `V(+) − V(−) = 0.50 mV`! |

---

## 1. The 4 SPICE Controlled Sources & Their MNA Stamps

Every active semiconductor model inside SPICE (BJTs, MOSFETs, JFETs, op-amps, and Koren tubes) is built out of four fundamental building blocks:

| SPICE Letter | Name | Senses → Drives | Extra Branch Row? | Where Gain Stamps in MNA Matrix |
| :---: | --- | --- | :---: | --- |
| **`G`** | **[VCCS](../../vccs.md)** (Transconductance `gm`) | Voltage → Current | **No (`+0`)** | `±gm` in rows `(out+, out−)` × cols `(ctrl+, ctrl−)` |
| **`E`** | **[VCVS](../../vcvs.md)** (Voltage Gain `A`) | Voltage → Voltage | **Yes (`+1`: `i_E`)** | Branch row: `v(out+) − v(out−) − A·(v(c+) − v(c−)) = 0` |
| **`F`** | **[CCCS](../../cccs.md)** (Current Gain `β`) | Current → Current | **No (`+0`*)** | `±β` in rows `(out+, out−)` × existing col `i(Vsense)` |
| **`H`** | **[CCVS](../../ccvs.md)** (Transresistance `Rm`) | Current → Voltage | **Yes (`+1`: `i_H`)** | Branch row: `v(out+) − v(out−) − Rm·i(Vsense) = 0` |

*\*Note: In SPICE, `F` and `H` measure current through a named voltage source `Vsense` — which already created column `i(Vsense)` in [Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md)! See [Device Stamps](../device-stamps.md) for full 4-pin tables.*

> **Everyday Intuition — Why `G` (VCCS) Is the Secret Superpower Behind Fast Tube & Transistor Models!**
> Look at the table above: `G` stamps its `+gm` straight into existing node rows — **ZERO extra branch rows and ZERO `0`s on the diagonal!** That is why `SpiceSharp`'s built-in `Mosfet`, `Bjt`, and our native `KorenTriode` / `KorenPentode` all stamp their gain as voltage-controlled current sources (`gm = ∂I/∂V_ctrl`)!

![Solver Lab 3 figure showing the four SPICE controlled sources on the left and closed-loop op-amp feedback gain A/(1+beta*A) locking onto 1/beta on the right.](../../../figures/solver-lab-03-controlled-sources-plot.svg)

![Solver Lab 3 diagram showing the four one-way controlled sources and the runnable non-inverting VCVS op-amp feedback schematic.](../../../figures/solver-lab-03-controlled-sources-diagram.svg)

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

## Slow-Motion Freeze-Frame: Watch the `5×5` Op-Amp Matrix Solve `V(out) = 4.9950 V`!

Let's inspect the exact MNA matrix for our runnable Lab 3 op-amp (`V1 = 0.5 V`, `Rf = 9 kΩ → g_f = 1/9 mS`, `Rg = 1 kΩ → g_g = 1.0 mS`, `RL = 2 kΩ → g_L = 0.5 mS`, `E1 = 10,000`):

```text
Unknowns:  [ v(in),   v(fb),   v(out),   i(V1),   i(E1) ]ᵀ

              in       fb         out     |  i(V1)  i(E1)  |  RHS
KCL in     [  0        0           0      |   +1      0    |   0   ]  (1) i(V1) = 0 (∞ input Z!)
KCL fb     [  0     g_f+g_g     -g_f      |    0      0    |   0   ]  (2) (10/9)·v(fb) - (1/9)·v(out) = 0
KCL out    [  0      -g_f      g_f+g_L    |    0     +1    |   0   ]  (3) output current supplied by E1
------------------------------------------+----------------+-------
Eq V1      [ +1        0           0      |    0      0    |  0.5  ]  (4) v(in) = 0.500 V
Eq E1      [ -10000  +10000       +1      |    0      0    |   0   ]  (5) ASYMMETRIC GAIN ROW!!
```

Look closely at **Row 5 (`Eq E1`)** versus **Column `i(E1)`**!
- Column `i(E1)` only has `+1` in `KCL out` (zero entries in `KCL in` and `KCL fb` — `E1`'s input pins draw **0.000 pA**!).
- Row `Eq E1` has huge **`−10,000`** on `in` and **`+10,000`** on `fb`! Notice `M[Eq E1, in] = −10,000`, while its mirror `M[in, Eq E1] = 0` — **pure one-way asymmetry!**

Now trace the 4 exact arithmetic steps:
1. **Row 4:** `v(in) = 0.5000 V`.
2. **Row 2:** `(10/9)·v(fb) = (1/9)·v(out)` → **`v(fb) = 0.10 · v(out)`**.
3. **Substitute both into Row 5:** `−10,000·(0.5000) + 10,000·(0.10·v(out)) + 1·v(out) = 0`
   - Combine `v(out)` terms: `(1,000 + 1)·v(out) = 5,000`
   - **`v(out) = 5,000 ÷ 1,001 = 4.995005 V`**!
4. **Back to Row 2:** **`v(fb) = 0.10 × 4.995005 = 0.4995005 V`** — matching `v(in) = 0.5000 V` within **`0.50 mV`**!

---

## What If I Break It? (4 Concrete Everyday Scenarios & What Actually Happens)

### Scenario 1 — The Healthy Sweet Spot: Negative Feedback (`E1 out 0 in fb 10000`)
- **What's happening:** Output feeds `10%` back into the inverting (`−`) control terminal (`fb`), giving denominator `1 + βA = 1,001`.
- **What you measure:** Rock-steady `v(out) = 4.995 V` (`9.99×` gain) and `i(V1) = 0.000 A` (infinite input impedance!).

### Scenario 2 — Beginner Mistake #1: Swapping `+` and `−` Pins (`E1 out 0 fb in 10000` → Positive Feedback!)
- **What goes wrong:** You accidentally type `fb in` instead of `in fb` on the `E1` line!
- **What you actually see:** The denominator flips from `1 + 1,000 = +1,001` to **`1 − 1,000 = −999`**! The linear matrix cheerfully prints **`V(out) = −5,000 / 999 = −5.005 V`** — a deceptive, physically unstable equilibrium! In a real `.TRAN` circuit with supply rails, any `1 nV` noise instantly slams the output straight into `+VCC` or `−VEE`!
- **The 1-step fix:** Double-check pin order: `E<name> <out+> <out-> <ctrl+> <ctrl-> <gain>`. Always connect feedback resistors to **`<ctrl->`**!

### Scenario 3 — Beginner Mistake #2: Forgetting `RL` or Connecting Two `E` Outputs Together!
- **What goes wrong:** You wire two VCVS (`E1` and `E2`) outputs directly onto the same node `out` without summing resistors!
- **What you actually see:** Just like two parallel batteries in [Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md), both `E1` and `E2` add voltage constraint rows on node `out`, fighting each other → **Singular Matrix**!
- **The 1-step fix:** Never tie ideal `E` outputs directly together — mix them through summing resistors (e.g., two `10 kΩ` resistors meeting at a summing node).

### Scenario 4 — Beginner Mistake #3: Setting Open-Loop Gain `A = 1e15` Thinking "Bigger Is Always Better"!
- **What goes wrong:** You try to make an "ultra-ideal" op-amp by typing `E1 out 0 in fb 1e15`.
- **What you actually see:** In 64-bit `double` math (~`15.9` digits), `1 + 0.1 × 1e15` loses nearly all precision in the `+1` term — rounding errors creep into `v(out)` and can make `LU` poorly conditioned!
- **The 1-step fix:** Realistic op-amp open-loop DC gains are **`1e4` to `1e6`** (`80 dB` to `120 dB`) — already accurate to `0.01%–0.0001%` with rock-solid numerical conditioning!

---

## 3. Guided Exercises in Interactive Lab 3

Open [solver-lab-03-controlled-sources.html](../../../interactive/solver-lab-03-controlled-sources.html) and try:

1. **Spot the Asymmetric Cell (`G` VCCS):** Click **Story 1**. Notice `+10.00` at `[Row 2, Col 1]` while `[Row 1, Col 2]` is `0`. That single asymmetry is why SPICE uses general **Sparse `LU`** factorization instead of symmetric Cholesky factorization!
2. **Sweep Op-Amp Open-Loop Gain `A`:** Click **Story 2** (`E · VCVS`), then drag the **Open-Loop Gain `A`** slider from `10` up to `10,000`. Watch `V(out)/V(in)` lock onto `1/β = 10.00×` while `V(+) − V(−)` shrinks to `0.50 mV`!
3. **Inspect `F` (CCCS) & `H` (CCVS):** Click the **`F · CCCS`** and **`H · CCVS`** tabs to see how current-controlled devices read directly from column `i(Vin)`.
4. **Break It! Swap `+` and `−` Op-Amp Inputs:** Click **Story 4** (checks *Swap Op-Amp Inputs*). Watch `1 + βA` flip into `1 − βA` (positive feedback!): in a linear matrix it solves an inverted unstable mathematical root, whereas a real rail-limited op-amp slams straight into `VCC` or `VEE`!

---

## 4. Run It Yourself in SPICE & C#

### A. Non-Inverting Op-Amp Feedback via VCVS `E1`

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

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Solver Lab 03 - Non-Inverting...` | **Title line.** Names the VCVS op-amp feedback circuit. |
| **2** | `V1 in 0 0.5` | **Input voltage (`0.500 V`):** drives the non-inverting (`+`) pin `in`. |
| **3** | `Rf out fb 9k` | **Feedback resistor (`9 kΩ`):** connects `out` back to `fb`. |
| **4** | `Rg fb 0 1k` | **Ground-leg resistor (`1 kΩ`):** forms a `1 / (9 + 1) = 10%` feedback divider (`β = 0.10`, ideal gain `10×`). |
| **5** | `RL out 0 2k` | **Load resistor (`2 kΩ`):** draws `~2.5 mA` from `E1` without affecting `V(out)` (ideal `0 Ω` output!). |
| **6** | `E1 out 0 in fb 10000` | **VCVS Op-Amp:** enforces `V(out) − 0 = 10,000 × (V(in) − V(fb))` via 1 asymmetric branch row! |
| **7–9** | `.OP` & `.MEAS` | Verifies `v_out = 4.9950 V` and `v_fb = 0.4995 V` (`0.50 mV` virtual-short gap!). |
| **10** | `.END` | **End of netlist.** |

</details>

### B. C# Quickstart: Verify Gain Convergence From `A = 10` to `A = 10,000`

```csharp
using System;
using SpiceSharpParser;

foreach (double gain in new[] { 10.0, 100.0, 1_000.0, 10_000.0 })
{
    var res = SpiceCompiler.CompileText($@"Op-Amp Gain Sweep A={gain}
V1 in 0 0.5
Rf out fb 9k
Rg fb 0 1k
RL out 0 2k
E1 out 0 in fb {gain}
.OP
.MEAS OP v_out FIND V(out) AT=0
.END");

    foreach (var sim in res.Model.Simulations)
        sim.Execute(res.Model.Circuit);

    double vOut = res.Model.Measurements["v_out"][0].Value;
    Console.WriteLine($"A={gain,6:F0} -> V(out)={vOut:F4} V  (Closed-Loop Gain = {vOut / 0.5:F3}x)");
}
```

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. Why do vacuum-tube and MOSFET models use `G` (VCCS) instead of `E` (VCVS)?**
  Look at our table above: `G` adds **zero extra matrix rows**, whereas `E` adds `+1` branch row and puts a `0` on the diagonal! Keeping matrices smaller and better-conditioned makes `.TRAN` faster — which is why native `KorenTriode` and `Mosfet` stamp transconductance `gm` directly as a VCCS!
- **2. Why did `KCL in` show `i(V1) = 0` in our freeze-frame matrix?**
  Because ideal `E` and `G` sense voltage with **infinite input impedance** — they read `V(in)` without drawing a single femtoamp of current into their control pins!
- **3. How do I use `F` (CCCS) or `H` (CCVS) if I want to sense the current flowing through a resistor `R1`?**
  Insert a `0 V` dummy ammeter right in series with `R1` (`Vsense a b 0`), then write `F1 out 0 Vsense 50`! `F1` reads column `i(Vsense)` directly out of the MNA matrix!
- **4. Does `RL = 2 kΩ` change the op-amp's voltage gain in this ideal circuit?**
  Not at all! Because `E1` is an ideal voltage source (`R_out = 0 Ω`), `E1` supplies whatever current `RL` and `Rf` demand while keeping `V(out)` locked at `4.9950 V`. (Add a `50 Ω` output resistor between `E1` and `out` to model real op-amp output impedance!)
- **5. Now that we have an asymmetric `N × N` matrix with `0`s on voltage-source diagonals, how does `SpiceSharp` solve it fast without wasting 99% of RAM on zeros?**
  Head to [Lab 4: Sparse Matrices, LU Fill-In & The Markowitz Game →](solver-lab-04-sparse-lu-pivoting-junior-guide.md)!

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** Which two of the four controlled sources (`G, E, F, H`) add **zero** extra branch rows to the MNA matrix?
   - *Peek:* **`G` (VCCS) and `F` (CCCS)** — because both drive *currents* straight into existing KCL node rows! (`E` and `H` drive voltages, so each adds `+1` branch row!)
2. **Puzzle 2:** In our non-inverting op-amp (`Rf = 9 kΩ`, `Rg = 1 kΩ`, `β = 0.10`), if open-loop gain `A` drops from `10,000` down to only `10`, what is the closed-loop gain `A / (1 + βA)`?
   - *Peek:* `10 / (1 + 0.10 × 10) = 10 / 2 =` **`5.00×`** (only half of the `10×` target — showing why op-amps need huge open-loop gain `A`!).
3. **Puzzle 3:** Why does adding even ONE transistor or `G` VCCS stop a solver from using fast symmetric Cholesky factorization?
   - *Peek:* Because `G` stamps `+gm` at `[out, ctrl]` while leaving `[ctrl, out] = 0`, destroying matrix symmetry (`M ≠ Mᵀ`)!
4. **Puzzle 4:** Why does SPICE's `.OP` still return a finite (wrong!) number `−5.005 V` when you accidentally wire an ideal `E1` op-amp with positive feedback (`1 − βA`)?
   - *Peek:* Because `1 − 1000 = −999` is mathematically **nonzero** (`det(M) ≠ 0`), so linear algebra finds the exact unstable mathematical balance point — even though real noise in `.TRAN` would instantly kick it away to the rails!
