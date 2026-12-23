# Solver Lab 9 Guide: Inside `.TRAN` — Integration Companions, Adaptive LTE Timesteps & Breakpoints

[Open Interactive Lab 9](../interactive/solver-lab-09-adaptive-lte-timesteps.html) · [All 13 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [← Lab 8: `.AC` Complex Matrix](solver-lab-08-ac-complex-matrix-junior-guide.md) · [Lab 10: Charge & Flux Conservation →](solver-lab-10-charge-flux-conservation-junior-guide.md)

**When you write `.TRAN 10u 5m`, do you think SPICE steps forward by `10 µs` on a fixed metronome (`0, 10 µs, 20 µs, ...`)?**

**Surprise — it doesn't!** In standard SPICE (`Trapezoidal` or `Gear`), that first number (`10u`) is only a plotting/initial hint. Under the hood, `SpiceSharp` runs an **adaptive timestep accordion** that constantly stretches `dt` during quiet flat intervals, slams on the brakes at sharp `PULSE`/`PWL` corners (**breakpoints**), and even **throws away already-converged Newton solutions** if curvature error (**Local Truncation Error, `LTE`**) is too high!

> **Watch steps get accepted and rejected live!** Open the offline [Solver Lab 9 Interactive Playground](../interactive/solver-lab-09-adaptive-lte-timesteps.html) to see green accepted steps, red `✕` LTE rollbacks, purple `◆` breakpoints — and turn breakpoints OFF to watch SPICE leap clean over a narrow pulse without ever noticing it existed!

---

## 1. How a Capacitor Turns Into a Resistor + Current Source at Every Timestep!

How does a real-valued DC matrix solve differential equations like $i_C(t) = C \frac{dv(t)}{dt}$?

Over a tiny step from known time $t_n$ to candidate time $t_{n+1} = t_n + \Delta t$, the **Trapezoidal Rule** averages the current at the start and end of the step:

$$\frac{v_{n+1} - v_n}{\Delta t} \approx \frac{i_{n+1} + i_n}{2 C} \implies i_{n+1} = \underbrace{\left(\frac{2C}{\Delta t}\right)}_{G_{\text{eq}}} v_{n+1} - \underbrace{\left(\frac{2C}{\Delta t} v_n + i_n\right)}_{I_{\text{history}}}$$

Look! At time $t_{n+1}$, **the capacitor is just a resistor $G_{\text{eq}} = 2C / \Delta t$ in parallel with a known history current source!**
- When $\Delta t$ is tiny (`1 ns`), $G_{\text{eq}} = 2C / \Delta t$ is huge — the capacitor resists sudden voltage jumps.
- When $\Delta t \to \infty$ (steady DC), $G_{\text{eq}} \to 0$ — the capacitor becomes an open circuit!

![Solver Lab 9 figure showing adaptive timestep expansion on smooth regions, forced stops at waveform breakpoints, and red LTE step rejection rollbacks on sharp transient corners.](../figures/solver-lab-09-adaptive-lte-timesteps-plot.svg)

---

## 2. The Two Nested Loops Inside `Transient` + Integration Methods Compared

At every candidate time $t_n + \Delta t$, `SpiceSharp` runs **two** checks ([Transient Details](solver/transient.md) & [Choosing Timesteps](solver/timesteps.md)):

1. **Inner Loop — Newton-Raphson KCL Balance:** Iterates `Load() → Factor() → Solve()` up to `ITL4` (default `10`) iterations. If Newton fails to converge, `SpiceSharp` rejects the step and shrinks $\Delta t \leftarrow \Delta t / 8$!
2. **Outer Check — Local Truncation Error (`ITruncatable`):** Even *after* Newton converges, `SpiceSharp` fits a polynomial through the last 3–4 accepted capacitor charges to estimate `LTE` ($\propto \Delta t^3 |v'''|$ for Trapezoidal). If `LTE` exceeds `TRTOL × tol`, `SpiceSharp` **rolls back history** (`Reject()`) and retries with smaller $\Delta t$!

| `.OPTIONS METHOD=...` | Companion $G_{\text{eq}}$ | Numerical Damping | LTE Rollbacks? | Best Use Case |
| --- | :---: | --- | :---: | --- |
| **`TRAP` (`Trapezoidal`, default)** | $2C / \Delta t$ | **Zero** (preserves LC Q!) | **Yes** | Oscillators, filters, general analog SPICE |
| **`GEAR` (2nd-order BDF)** | $\frac{3}{2} C / \Delta t$ | **Damps stiff ringing** | **Yes** | Switching power converters, stiff edges |
| **`FIXEDTRAP` (`FixedTrapezoidal`)** | Constant $2C / \Delta t$ | **Zero** | **No (`0` rollbacks!)** | Live `48 kHz` real-time `.TRAN` audio (`Wave` PCM)! |

### Why Breakpoints (`IBreakpointMethod`) Are Essential

Suppose a `PULSE` stays at `0 V` for `2 ms`, fires a `0.4 ms` spike, and returns to `0 V`. During the quiet `2 ms`, adaptive `dt` doubles repeatedly up to `2.2 ms` — **jumping from `1.4 ms` straight to `3.6 ms` and completely missing the spike!** To prevent that, `Pulse` and `Pwl` register exact corner timestamps in a sorted **Breakpoint Table** so `SpiceSharp` always lands squarely on every pulse edge! *(And as we saw in our core `.TRAN` optimization, `Wave` PCM intentionally does NOT register 240,000 audio samples as breakpoints when stepped uniformly!)*

---

## 3. Guided Exercises in Interactive Lab 9

Open [solver-lab-09-adaptive-lte-timesteps.html](../interactive/solver-lab-09-adaptive-lte-timesteps.html) and try:

1. **Count Accepted vs. Rejected Steps:** In **Story 1**, spot the purple `◆` breakpoints at `2.00 ms` and `2.60 ms` and the red `✕` LTE rejections right where the exponential bends sharpest.
2. **Break It! Skip a Narrow Pulse:** Click **Story 2** (unchecks *Enforce Breakpoint Stops* with `MaxStep = 2.20 ms`). Watch SPICE step right over the `0.45 ms` pulse and report `Peak = 0.00 V`!
3. **See Trapezoidal Ringing vs. Damping:** Click **Story 3**, then toggle between **Adaptive Trapezoidal** (sawtooth bounce!) and **Backward Euler** (smoothly damped).
4. **Test `FixedTrapezoidal` Audio Pacing:** Click **Story 4** — constant `dt`, `0` LTE rejections!

---

## 4. Run It Yourself in SPICE (Adaptive `TRAP` vs. `METHOD=FIXEDTRAP`)

```spice
Solver Lab 09 - Narrow Pulse Captured by Adaptive Breakpoints and LTE
V1 in  0   PULSE(0 5 2m 20u 20u 0.6m 10m)
R1 in  out 1k
C1 out 0   0.42u
.TRAN 50u 6m
.MEAS TRAN v_peak MAX V(out)
.END
```

---

## 5. Beginner FAQ

- **Why did SPICE crash with `"Timestep too small"`?**
  When both Newton (`ITL4`) and `LTE` keep rejecting a step until $\Delta t < 10^{-18}\text{ s}$, a device usually has a **discontinuous jump** or missing parasitic capacitance! Adding tiny realistic junction/stray capacitance (`1 pF`) gives `2C / dt` a strong diagonal anchor as $\Delta t$ shrinks, letting Newton converge instantly!
- **Wait — what if capacitor `C(V)` itself changes with voltage (like a varactor diode or MOSFET gate)? Can we just plug `C(V)` into `2·C(V) / dt`?**
  **NO!** Doing `I = C(V_prev) · (V_n − V_{n-1}) / dt` violates conservation of charge and invents **fake perpetual DC voltage out of zero-mean AC**! Witness that famous 1978 SPICE bug live in [Lab 10: Charge & Flux Conservation →](solver-lab-10-charge-flux-conservation-junior-guide.md)!
