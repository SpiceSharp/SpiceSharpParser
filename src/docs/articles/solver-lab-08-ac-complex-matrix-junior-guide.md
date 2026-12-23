# Solver Lab 8 Guide: `.AC` Small-Signal Linearization & `Complex` Matrices

[Open Interactive Lab 8](../interactive/solver-lab-08-ac-complex-matrix.html) · [All 13 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [← Lab 7: Homotopy Rescues](solver-lab-07-homotopy-rescues-junior-guide.md) · [Lab 9: Adaptive `.TRAN` Timesteps →](solver-lab-09-adaptive-lte-timesteps-junior-guide.md)

**Have you ever noticed how `.AC DEC 50 10 100MEG` sweeps 350 frequencies across an entire transistor or vacuum-tube amplifier in less than 2 milliseconds — faster than a single cycle of `.TRAN`?**

And have you ever seen a beginner write `V1 in 0 AC 1000` on a `5 V` op-amp and scratch their head when SPICE cheerfully reports **`V(out) = 15,000 Volts`** with **zero clipping**?

Both mysteries have the exact same under-the-hood answer: **`.AC` never simulates sine waves in time, and never runs Newton-Raphson during the frequency sweep!** Instead, `SpiceSharp` swaps its real-number `SparseLinearSystem<double>` for a **complex-number `SparseLinearSystem<Complex>`** and solves **one** frozen tangent matrix $Y(j\omega)\cdot \mathbf{v} = \mathbf{b}$ per frequency!

> **Play while you read!** Open the offline [Solver Lab 8 Interactive Playground](../interactive/solver-lab-08-ac-complex-matrix.html) to watch real conductances `gm, gL` combine with imaginary susceptances `jωC` inside a live `2×2 Complex` matrix, spin the output phasor on the complex plane, and test the `AC 1000` trap!

---

## 1. The Two-Stage Pipeline Inside `SpiceSharp`'s `FrequencySimulation`

When you execute `.AC`, `SpiceSharp` performs two distinct stages ([Analysis Algorithms](solver/analyses.md#ac-small-signal-linearization)):

1. **Stage 1 — Full Nonlinear DC `.OP` (`ElementSet<double>`):**
   - `SpiceSharp` sets `ω = 0` (capacitors open, inductors `0 V` shorts, `AC` stimulus ignored) and runs full real-valued Newton-Raphson ([Labs 5–7](solver-lab-05-nonlinear-companion-junior-guide.md)) to find the exact DC bias point of every diode, BJT, MOSFET, and tube.
   - Then `IFrequencyBehavior.InitializeParameters()` **freezes the tangent slopes** at that DC bias point (`gm = ∂Id/∂Vgs`, `gds = ∂Id/∂Vds`, junction capacitances `Cgs(V)`, `Cgd(V)`).
2. **Stage 2 — Pure Linear Complex Sweep (`ElementSet<Complex>`):**
   - All DC batteries and DC bias currents turn **OFF** (`5 V` DC rail becomes a `0 V` AC ground!).
   - For each frequency $f$, `SpiceSharp` sets $s = j\omega = 0 + j(2\pi f)$, stamps resistors (`g`), frozen transconductances (`gm`), capacitors (`+jωC`), and inductors (`−jωL` on their branch diagonal), and runs **one single `Complex` `LU` solve**!

![Solver Lab 8 figure showing Stage 1 real DC operating-point tangent freezing feeding Stage 2 complex Y(jw) matrix solving and Bode magnitude/phase output.](../figures/solver-lab-08-ac-complex-matrix-plot.svg)

---

## 2. How Every Device Stamps Into `SparseMatrix<Complex>`

| Device | Real `.OP` Behavior | `.AC` `Complex` Stamp ($s = j 2\pi f$) | Physical Effect on Phasor |
| --- | --- | --- | --- |
| **Resistor `R`** | Conductance $g = 1/R$ | `new Complex(1/R, 0)` | Pure real (`0°` phase shift) |
| **Capacitor `C`** | Open circuit (`0`) | `new Complex(0, 2πf · C)` (4 corners!) | `+jωC` pulls phase toward `−90°` at high $f$ |
| **Inductor `L`** | `0 V` branch row | Branch diagonal `new Complex(0, −2πf · L)` | Blocks high frequencies (`+90°` impedance) |
| **Nonlinear Transistor / Tube** | Curved $I(V)$ via Newton | **Frozen real slopes** `gm`, `gds` + `jωC_junction` | Linear gain — **never clips** at any `AC` amplitude! |

### Why You Should Almost Always Write `AC 1`!

Because Stage 2 is 100% linear (`Y(jω) · v = b`), multiplying `AC 1` by `1,000` (`AC 1000`) literally just multiplies the solved vector `v` by `1,000`! Setting `AC 1` (`0 dBV`) makes `VM(out)` and `VDB(out)` directly equal the circuit's **voltage gain** $|V(\text{out}) / V(\text{in})|$ without dividing!

---

## 3. Guided Exercises in Interactive Lab 8

Open [solver-lab-08-ac-complex-matrix.html](../interactive/solver-lab-08-ac-complex-matrix.html) and try:

1. **Inspect Midband vs. Cutoff (`−3 dB` Pole):** Click **Story 1** (`1 kHz`), then **Story 2** (`~190 kHz`). Watch the imaginary `j·b` numbers in `Y[1,1]` and `Y[2,2]` grow until they match the real conductances — rotating the orange phasor by `45°` and dropping gain by `3.01 dB`!
2. **X-Ray the Miller Effect:** Click **Story 3** (`C_gd = 40 pF`). Look at off-diagonal cells `Y[1,2]` and `Y[2,1]`: stamping `−jωC_gd` couples the `−15×` inverting output right back into Node 1, multiplying effective input capacitance by `1 + 15 = 16×`!
3. **Trigger the `AC 1000` Trap:** Click **Story 4** (`AC = 1000 V`). Watch `.AC` report `|Vout| = 14,990 V` with `0` Newton iterations — reminding you to use `.TRAN` + `.FOUR` whenever you want clipping or harmonic distortion!

---

## 4. Run It Yourself in SPICE

```spice
Solver Lab 08 - Common-Emitter BJT Amplifier .OP Freeze and .AC Sweep
VCC vcc 0   12
VIN in  0   DC 0 AC 1
R1  vcc b   47k
R2  b   0   10k
RC  vcc c   3.3k
RE  e   0   1k
CE  e   0   47u
CIN in  b   1u
CL  c   0   220p
Q1  c   b   e Q2N3904
.MODEL Q2N3904 NPN(IS=6.734f BF=250 VAF=74.03 CJC=3.638p CJE=4.493p)
.OP
.AC DEC 20 100 10MEG
.MEAS OP vc_bias  FIND V(c)  AT=0
.MEAS AC gain_10k FIND VM(c) AT=10k
.END
```

---

## 5. Beginner FAQ

- **What if my `.AC` plot shows `-200 dB` (essentially zero gain) when I expected `+30 dB`?**
  Check your **Stage 1 DC `.OP` bias** (`vc_bias` above)! If a missing bias resistor left your transistor cut off (`gm = 0`) or slammed hard against `0 V` saturation in `.OP`, then Stage 2 freezes `gm ≈ 0` across every frequency!
- **Okay, `.AC` freezes slopes at one DC point — how does `.TRAN` simulate real time-domain clipping, pulses, and capacitors charging step by step?**
  Open [Lab 9: Adaptive `.TRAN` Timesteps, LTE Rejections & Breakpoints →](solver-lab-09-adaptive-lte-timesteps-junior-guide.md)!
