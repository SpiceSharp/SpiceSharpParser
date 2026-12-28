# Lab 16 Guide: The Schur-Complement Trick — Shrinking a 30-Node Amp into a `2×2` Tube Puzzle

[Open Interactive Lab 16](../interactive/tube-schur-mna-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 15: Aliasing & Oversampling](tube-aliasing-oversampling-junior-guide.md) · [Lab 17: Ultra-Linear & SRPP →](tube-ultralinear-srpp-junior-guide.md)

**Look inside a multi-stage guitar or HiFi amplifier netlist:**
It might have `25` resistors and potentiometers, `10` coupling and tone-stack
capacitors, `2` power-supply rails, an output transformer, **and `1` to `4`
vacuum tubes**.

In a traditional SPICE `.TRAN` loop, on *every single Newton-Raphson guess* of
*every single audio sample* (`~150,000` times per second!), SPICE re-clears,
re-stamps, and LU-factorizes the **entire `34 × 34` circuit matrix** — even
though `90%` of the circuit (all resistors, pots, and `G = 2C/dt` companion
conductances!) **didn't change at all**!

This guide explains the **Schur-Complement / Discrete K-Method MNA Reduction**
(implemented in [FastKorenMnaTranSolver.cs](../../../samples/tube-audio-studio/FastKorenMnaTranSolver.cs))
that shrinks an entire amplifier down to its **nonlinear tube ports** — running
exact `FixedTrapezoidal`, `Gear / BDF2`, and `FixedEuler` SPICE `.TRAN` at
**`1.7%–12.4%` CPU** (up to `~30%` on 5-tube amps) with **`~6 µs` glitch-free
live knob, switch, and Variac B+ rail updates**!

> **Try turning live MNA knobs!** Open the offline
> [Lab 16 Interactive Playground](../interactive/tube-schur-mna-lab.html) to
> switch between `14×14 → 2×2` and `34×34 → 10×10` amps and watch `Z_pp`
> re-project instantly!

---

## 1. The Thévenin Black-Box Analogy

Remember **Thévenin's Theorem** from Circuit 101?
*Any tangle of linear resistors and sources connected to two wires behaves
identically to **one open-circuit voltage `V₀` in series with one resistance
`Z`**!*

Now look at an `ECC83` preamp stage at fixed timestep `dt` (`METHOD=FIXEDTRAP`):
- Every resistor (`RP`, `RK`, `RG`, tone stack) is linear.
- Every capacitor (`CK`, `CC`, `CGK`, `CGP`, `CPK`) is **also** a constant
  linear resistor `G = 2C / dt` plus a known history current `s[n]` from the
  previous sample!
- **The ONLY nonlinear physics in the entire amplifier lives across the tube's
  2 port voltages:**
  - Port 1: Grid-to-Cathode voltage `Vgk` (draws nonlinear `Ig(Vgk)`)
  - Port 2: Plate-to-Cathode voltage `Vpk` (draws nonlinear `Ip(Vgk, Vpk)`)

So before audio streaming starts, we factorize the big `N × N` linear MNA
matrix **`A`** **just ONCE** and project `A⁻¹` onto those `M` tube ports (`M = 2`
for one triode, `M = 3` for one pentode):

```text
1. Open-circuit port voltages for this audio sample:
     v0   =   v_dc  +  k_vin * Vin[n]  +  Z_hist * s_cap[n]

2. Tiny M x M nonlinear Newton-Raphson puzzle (solved on the CPU stack!):
     F(v) =   v  -  v0  +  Z_pp * i_tube(v)   =   0

3. Exact output sample & next capacitor memories:
     V(out)    =  v_out_dc  +  k_out * Vin[n]  +  z_out_hist * s_cap[n]  -  z_out_port * i_tube(v)
     v_cap[n]  =  v_cap_dc  +  k_cap * Vin[n]  +  Z_cap_hist * s_cap[n]  -  Z_cap_port * i_tube(v)
```

**Notice three mind-blowing things about those three lines:**
1. **Zero approximations!** Algebraically, solving `F(v) = 0` on the `M` ports
   gives the **exact same node voltages and capacitor charges** as solving the
   full `N × N` SPICE MNA matrix (`89–126 dB` SNR match against generic
   `SpiceSharp` `FixedTrapezoidal`!).
2. **`O(M³)` instead of `O(N³)`:** Shrinking a `14 × 14` single-triode amp to
   `2 × 2` turns a `14×14` sparse LU solve into a **4-number `2×2` formula** —
   running at **`57.7×` real-time (`1.7%` CPU @ `48 kHz`)**!
3. **Zero heap allocations (`stackalloc`):** Because `M ≤ 12`, every vector and
   Jacobian lives on the CPU stack in L1 cache — the .NET Garbage Collector
   never pauses your live WASAPI audio stream!

![Lab 16 plot comparing full MNA matrix size N against reduced nonlinear tube port count M across five amplifiers on the left, and showing 1.7% to 12.4% live 48 kHz CPU load on the right.](../figures/tube-lab-schur-mna-plot.svg)

![Lab 16 matrix diagram showing Schur-complement reduction collapsing a 30-node amplifier matrix into a pre-factored linear block plus a 2x2 tube port.](../figures/tube-lab-schur-mna-diagram.svg)

---

## 2. What Happens When You Turn a Guitar Knob (or Variac!) Mid-Note?

What if you twist the **Gain**, **Treble**, or **⚡ Variac (`50%–115%` B+)**
knob while holding a ringing guitar chord?
- Changing a potentiometer changes **2 conductance entries** in the linear
  matrix `A` (and sweeping the Variac scales the fixed DC rail entries in
  `v_dc` via `SetGlobalRailScale`) — it does **not** erase the charge
  `v_cap[n − 1]` stored on any capacitor!
- On the audio thread, re-computing `A⁻¹` for a `28 × 28` circuit in
  pre-allocated arrays takes **`~6 microseconds`** (less than a third of *one*
  `48 kHz` audio sample!) while ramping targets smoothly across short sub-steps
  and keeping every coupling and cathode capacitor's voltage `100%` intact —
  **zero clicks, zero pops, zero latency**!

---

## 3. Guided Exercises in Interactive Lab 16

Open [tube-schur-mna-lab.html](../interactive/tube-schur-mna-lab.html) and try
these three experiments:

1. **Compare `N × N` vs. `M × M` across real amps:** Click through **1. `ECC83`
   Clean (`14×14 → 2×2`)**, **2. Tweed Champ (`22×22 → 5×5`)**, **3. 3-Tube
   Guitar Crunch (`28×28 → 6×6`)**, and **4. `KT88` Ultra-Linear
   (`34×34 → 10×10`)**.
2. **Twist live knobs:** Drag **Preamp Gain** and **FMV Treble** back and forth.
   Watch the orange potentiometer cells flash inside `A` and re-project the
   exact driving-point impedance matrix `Z_pp` in real time!
3. **Check the waveform overlay:** Notice how the Schur-reduced output trace
   sits dead-center inside the generic `SpiceSharp` `FixedTrapezoidal` reference
   halo (`89–126 dB` equivalence).

---

## 4. Run a Multi-Tube `.TRAN` Benchmark in SPICE

Every circuit accelerated by Schur reduction starts from a standard, valid
`SpiceSharpParser` netlist using `.OPTIONS METHOD=FIXEDTRAP`:

```spice
Two-stage ECC83 preamp with FMV tone stack in FixedTrapezoidal .TRAN
.INCLUDE "standard-analog.lib"
.OPTIONS METHOD=FIXEDTRAP
VB b 0 280
VIN in 0 SIN(0 0.25 440)
RIN in g1 10k
RG1 g1 0 1MEG
RP1 b p1 100k
RK1 k1 0 1.5k
CK1 k1 0 2.2u
X1 p1 g1 k1 ECC83
CC1 p1 g2 22n
RGAIN g2 0 220k
RP2 b p2 100k
RK2 k2 0 1.5k
CK2 k2 0 22u
X2 p2 g2 k2 ECC83
COUT p2 out 47n
RLOAD out 0 470k
.TRAN 20.83u 6m
.MEAS TRAN out_pp PP V(out) FROM=2m TO=6m
.END
```

---

## 5. Beginner FAQ

- **How many ports does each tube add to `M`?**
  - Every **Triode** (`ECC83`, `ECC82`, `ECC88`, `6SN7GT`, `12BH7A`, `300B`) adds
    **`2` ports**: `(G, K)` and `(P, K)`.
  - Every **Pentode / Beam Tetrode** (`EL84`, `EL34`, `6V6GT`, `6L6GC`, `KT88`)
    adds **`3` ports**: `(G1, K)`, `(G2, K)`, and `(P, K)`.
- **Does Schur reduction still include `CGK`, `CGP` (Miller), and `CPK` tube capacitances?**
  **Yes, 100%!** Those three linear inter-electrode capacitances are stamped
  right into the linear matrix `A` (and `Z_hist`), so high-frequency Miller
  roll-off and grid-plate feedthrough are completely exact.
