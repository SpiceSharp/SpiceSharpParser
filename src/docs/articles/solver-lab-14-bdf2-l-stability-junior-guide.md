# Solver Lab 14 Guide: `FixedTrapezoidal` vs. `Gear / BDF2` vs. `FixedEuler` — A-Stability, L-Stability & Choke Ringing

[Open Interactive Lab 14](../interactive/solver-lab-14-bdf2-l-stability.html) · [All 15 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [← Lab 13: Compiler Pipeline](solver-lab-13-parser-compiler-pipeline-junior-guide.md) · [Lab 15: Live Adaptive `.TRAN` →](solver-lab-15-live-adaptive-tran-junior-guide.md)

**Back in [Solver Lab 9](solver-lab-09-adaptive-lte-timesteps-junior-guide.md), `FixedTrapezoidal` looked like the unbeatable hero of real-time SPICE audio: 2nd-order accurate, zero treble damping, and A-stable!**

Then you drop a stiff power-supply choke (`20 H`), a fast cathode-bypass switch (`RSW_CK` slamming from `10 MΩ` down to `0.05 Ω`), or a sharp rectifier diode into a fixed-step `48 kHz` audio circuit — and suddenly **`FixedTrapezoidal` explodes into a sawtooth `+ − + −` Nyquist zigzag!**

Why? Because **A-stability alone is NOT enough for stiff circuits** — you need **L-stability**, and that's why `SpiceSharp` (and `TubeAudioStudio`'s `DK-MNA Gear / BDF2` engine!) implements **2nd-order Gear / BDF2** alongside `FixedTrapezoidal` and `FixedEuler`!

> **Trigger Trap ringing and cure it live!** Open the offline
> [Solver Lab 14 Interactive Playground](../interactive/solver-lab-14-bdf2-l-stability.html)
> to sweep stiffness `s = Δt / τ`, watch `FixedTrap` bounce `+−+−` while `Gear / BDF2`
> drops cleanly to `0 V`, and ear-test a `5 kHz` audio chime to hear `FixedEuler` kill treble Q!

---

## 1. The Test Equation $\dot{y} = -y / \tau$ & Amplification Factor $R(z)$

Every RC filter, switch closure, and choke transient obeys the decay equation $\dot{y} = \lambda y$ where $\lambda = -1/\tau$ and the dimensionless **stiffness ratio** is $s = \Delta t / \tau = -z$. After one discrete step of size $\Delta t$, any numerical integrator multiplies the state by its **stability amplification factor** $R(-s)$:

- **A-Stable** means $|R(-s)| \le 1$ for all $s > 0$ — the solution never blows up to $\infty$.
- **L-Stable** means A-stable **AND** $\lim_{s \to \infty} |R(-s)| = 0$ — infinitely fast transients decay to **zero immediately**, just like real physics!

Now compare all three methods side-by-side when a switch suddenly makes $\tau \ll \Delta t$ (for example, $s = \Delta t / \tau = 12$):

| Integration Method | Capacitor Companion $G_C$ | Inductor Companion $G_L$ | Order | Limit $R(-\infty)$ | Stiff Switch ($s=12$) | `5 kHz` Audio Q @ `48 kHz` |
| :--- | :---: | :---: | :---: | :---: | :--- | :--- |
| **`FixedTrapezoidal`** | $2C / \Delta t$ | $\Delta t / (2L)$ | **2nd** | **`−1.0` (A only!)** | **Rings `+−+−` (`R = −0.714`)!** | **`100%` (Exact treble!)** |
| **`Gear / BDF2`** | $3C / (2\Delta t)$ | $2\Delta t / (3L)$ | **2nd** | **`0.0` (L-stable!)** | **Zero ringing (`\|r\| = 0.192`)!** | **`~96%` (Crisp treble!)** |
| **`FixedEuler`** | $C / \Delta t$ | $\Delta t / L$ | 1st | **`0.0` (L-stable)** | Zero ringing (`R = +0.077`) | `~44%` (Dulls treble Q!) |

![Solver Lab 14 plot showing FixedTrapezoidal Nyquist zigzag ringing on a stiff switch step versus L-stable Gear/BDF2 and FixedEuler on the left, and stability amplification factor |R(-s)| as stiffness grows on the right.](../figures/solver-lab-14-bdf2-l-stability-plot.svg)

---

## 2. Exact Companion Stamps (What `FastKorenMnaTranSolver` & `SpiceSharp` Stamp)

Every linear capacitor and inductor becomes a constant conductance $G$ plus a one-line history current $s_{\text{hist}}$:

1. **`FixedTrapezoidal` (2-point average slope):**
   - Capacitor: $i_n = \frac{2C}{\Delta t} v_n - \left(\frac{2C}{\Delta t} v_{n-1} + i_{n-1}\right)$
   - Why it rings: Because $R(-s) = \frac{1 - s/2}{1 + s/2}$, whenever $s > 2$ the numerator turns **negative**, flipping sign on every single sample!
2. **`FixedEuler` (1-point backward slope):**
   - Capacitor: $i_n = \frac{C}{\Delta t} v_n - \frac{C}{\Delta t} v_{n-1}$
   - Why it dulls audio: Its 1st-order truncation error adds fake numerical series resistance that eats high-frequency resonance peaks!
3. **`Gear / BDF2` (3-point backward differentiation formula):**
   - Capacitor: $i_n = \frac{3C}{2\Delta t} v_n - \frac{C}{2\Delta t}\left(4 v_{n-1} - v_{n-2}\right)$
   - Inductor: $i_n = \frac{2\Delta t}{3L} v_n - \frac{-4 i_{n-1} + i_{n-2}}{3}$
   - Look at the magic: remembering **just two previous states** ($n-1$ and $n-2$) achieves **2nd-order audio accuracy AND true L-stability** ($|r(-s)| = 1/\sqrt{3 + 2s} \to 0$)!
   - In `TubeAudioStudio`, `DK-MNA FixedTrap` matches pure `SpiceSharp FixedTrap` to `89–126 dB`, `DK-MNA FixedEuler` matches `SpiceSharp FixedEuler` to `99–130 dB`, and **`DK-MNA Gear / BDF2`** even runs **`4× Ultra (192 kHz)`** live at just `36.7%` CPU!

---

## 3. Guided Exercises in Interactive Lab 14

Open [solver-lab-14-bdf2-l-stability.html](../interactive/solver-lab-14-bdf2-l-stability.html) and try:

1. **Watch the `s = 2` cliff:** In **Story 1**, drag **Stiffness Ratio `s = Δt / τ`** smoothly across `s = 2.0`. Below `2.0`, `FixedTrap` is positive and smooth; the instant `s > 2.0`, `R(-s)` crosses `0` into negative territory and spawns `+ − + −` ringing!
2. **Hear why Euler isn't a free lunch:** Click **Story 2 (`5 kHz Audio RLC`)** and press **▶ Ear-Test 5 kHz Chime**. Notice `FixedEuler` loses over half the resonance peak while `Gear / BDF2` rings right beside `FixedTrap`!
3. **Oversample to conquer both:** Click **Story 4 (`192 kHz / 4× Ultra`)**. Quartering `Δt` shrinks stiffness `4×`, pulling `Gear / BDF2` and `FixedTrap` straight onto the dotted continuous analog curve!

---

## 4. Run It Yourself in SPICE & C#

### A. Trigger Real `FixedTrapezoidal` Ringing on a Stiff `2 µs` RC Switch (`s = 10`)

Watch `V(c)` drop to `+0.167 V` on Step 1 (`t = 40 µs`) and then plunge to an **unphysical negative voltage (`−0.111 V`)** on Step 2 (`t = 60 µs`), bouncing `+0.074 V → −0.049 V` (`× −0.667` every step!) inside a passive discharging RC circuit!

```spice
Solver Lab 14A - Stiff Switch Flip with METHOD=FIXEDTRAP (Trap Ringing!)
V1 in 0 PULSE(1 0 20u 1n 1n 1m 2m)
R1 in c 10
C1 c  0 0.2u
.OPTIONS METHOD=FIXEDTRAP
.TRAN 20u 200u
.MEAS TRAN v_ring_step1 FIND V(c) AT=40u
.MEAS TRAN v_ring_step2 FIND V(c) AT=60u
.END
```

### B. Same Exact Stiff Switch Solved with L-Stable `METHOD=GEAR` & `METHOD=EULER`

```spice
Solver Lab 14B - Stiff Switch Flip with L-Stable METHOD=GEAR (Zero Ringing!)
V1 in 0 PULSE(1 0 20u 1n 1n 1m 2m)
R1 in c 10
C1 c  0 0.2u
.OPTIONS METHOD=GEAR
.TRAN 20u 200u
.MEAS TRAN v_clean_step1 FIND V(c) AT=40u
.END
```

```spice
Solver Lab 14C - 5 kHz Audio RLC Resonance Damped by FixedEuler vs FixedTrap
V1 in 0 PULSE(0 1 0 1u 1u 2m 4m)
R1 in n1 251
L1 n1 c  50m
C1 c  0  20.26n
.OPTIONS METHOD=EULER
.TRAN 20.833u 1m
.MEAS TRAN v_peak_euler MAX V(c)
.END
```

### C# Quickstart: Prove `FixedTrapezoidal` Rings Negative While `FixedEuler` & `Gear` Stay Clean

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharp.Simulations.IntegrationMethods;

Circuit MakeStiffRc() => new(
    new VoltageSource("V1", "in", "0", new Pulse(1.0, 0.0, 20e-6, 1e-9, 1e-9, 1e-3, 2e-3)),
    new Resistor("R1", "in", "c", 10.0),
    new Capacitor("C1", "c", "0", 0.2e-6));

double SampleAt60us(TimeParameters method)
{
    var tran = new Transient("tran", method);
    var vc = new RealVoltageExport(tran, "c");
    double best = 0, bestDiff = double.MaxValue;
    foreach (int _ in tran.Run(MakeStiffRc(), Simulation.Exports))
    {
        double diff = Math.Abs(tran.Time - 60e-6);
        if (diff < bestDiff) { bestDiff = diff; best = vc.Value; }
    }
    return best;
}

Console.WriteLine($"FixedTrap  @ 60us = {SampleAt60us(new FixedTrapezoidal { Step = 20e-6, StopTime = 120e-6 }):+0.000} V  (rings negative: -0.111 V!)");
Console.WriteLine($"FixedEuler @ 60us = {SampleAt60us(new FixedEuler       { Step = 20e-6, StopTime = 120e-6 }):+0.000} V  (L-stable!)");
Console.WriteLine($"Gear/BDF2  @ 60us = {SampleAt60us(new Gear             { InitialStep = 20e-6, MaxStep = 20e-6, StopTime = 120e-6 }):+0.000} V  (L-stable!)");
```

---

## 5. Beginner FAQ

- **How does `Gear / BDF2` start on Step 1 when $v_{n-2}$ doesn't exist yet?**
  Both `SpiceSharp`'s `Gear` and `TubeAudioStudio`'s `FastKorenMnaTranSolver` automatically take **one `FixedEuler` (BDF1) step** at $n = 1$ (since $v_0$ comes straight from `.OP`!), and switch to 2nd-order `BDF2` from $n = 2$ onward!
- **When should I pick `FixedTrap` vs. `Gear / BDF2` in real-time audio?**
  Pick **`FixedTrap`** for pure passive/smooth audio filters at `1×` where you want zero numerical damping at `10–20 kHz`. Pick **`Gear / BDF2`** whenever your circuit has heavy inductors/chokes, ideal switches, diode rectifiers, or stiff star-ground bypass caps — especially at `2×` or `4×` oversampling where `Gear / BDF2` has both `> 99%` treble fidelity and bulletproof L-stability!
