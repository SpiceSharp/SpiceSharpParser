# Solver Lab 9 Guide: Inside `.TRAN` — Integration Companions, Adaptive LTE Timesteps & Breakpoints

[Open Interactive Lab 9](../interactive/solver-lab-09-adaptive-lte-timesteps.html) · [All 17 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [Deep-Dive Chapters: Transient](solver/transient.md) · [Timesteps](solver/timesteps.md) · [← Lab 8: `.AC` Complex Matrix](solver-lab-08-ac-complex-matrix-junior-guide.md) · [Lab 10: Charge & Flux Conservation →](solver-lab-10-charge-flux-conservation-junior-guide.md)

**When you write `.TRAN 10u 5m`, do you think SPICE steps forward by `10 µs` on a rigid metronome (`0, 10 µs, 20 µs, ...`)?**

**Surprise — it doesn't!** In standard SPICE (`Trapezoidal` or `Gear`), that first number (`10u`) is only an initial/printing hint. Under the hood, `SpiceSharp` runs an **adaptive timestep accordion** that constantly stretches `Δt` during quiet flat intervals, slams on the brakes at sharp `PULSE`/`PWL` corners (**breakpoints**), and even **throws away already-converged Newton solutions** if the curve bent too sharply during that step (**Local Truncation Error, `LTE`**)!

> **Watch steps get accepted and rejected live!** Open the offline
> [Solver Lab 9 Interactive Playground](../interactive/solver-lab-09-adaptive-lte-timesteps.html)
> to see green accepted steps, red `✕` LTE rollbacks, purple `◆` breakpoints — and turn
> breakpoints OFF to watch SPICE leap clean over a narrow pulse without ever noticing it existed!

---

## If You're Still Confused, Start With These Six Sentences

1. **A matrix (`Y · v = b`) cannot directly solve differential equations like `i = C · dv/dt`.** So at every candidate timestep `Δt`, `.TRAN` turns every capacitor into a temporary resistor (`G_eq = 2C / Δt`) in parallel with a known history current source (`I_hist`)!
2. **At every candidate time `t + Δt`, `SpiceSharp` runs TWO nested guard checks:** an inner **Newton-Raphson KCL loop** (`≤ ITL4`) AND an outer **Local Truncation Error (`LTE`) curvature check**!
3. **Even if Newton converges cleanly, `SpiceSharp` will STILL reject the step if `LTE` is too large.** It rolls capacitor/inductor history backward (`Reject()`), shrinks `Δt`, and retries!
4. **During calm flat periods, `SpiceSharp` stretches `Δt` larger and larger to fly through dead time fast.** That adaptive accordion can make `.TRAN` `50×` faster than tiny fixed steps!
5. **Without Breakpoints, stretched steps can jump clean over a narrow `PULSE` or `PWL` spike!** That is why `Pulse` and `Pwl` register exact corner timestamps (`IBreakpointMethod`) so SPICE always lands squarely on every corner.
6. **Three integration engines fit three jobs:** `TRAP` (2nd-order, zero damping, default), `GEAR` (L-stable, damps stiff switching), and `FIXEDTRAP` (zero rollbacks for `48 kHz` real-time audio!).

### What This Lab Is NOT

- **Not stepping on a uniform clock when you write `.TRAN 10u 5m`.** The exported timestamps (`tran.Time`) are uneven (`0, 2 µs, 7 µs, 19 µs, 45 µs...`) unless you explicitly select a fixed-step method (`METHOD=FIXEDTRAP` / `FIXEDEuler`) or resample!
- **Not saying "a rejected step is a bug or crash."** Healthy adaptive `.TRAN` runs routinely reject `5%–20%` of candidate steps right after sharp switching edges — that is how SPICE guarantees waveform accuracy!
- **Not skipping `.OP` before `t = 0`.** Unless you pass `UIC` (*Use Initial Conditions*), `.TRAN` ALWAYS solves a DC `.OP` first (`UseDc = true`) to find resting capacitor voltages and inductor currents at `t = 0`!
- **Not free of stiff ringing under `TRAP`.** When `Δt / τ > 2`, Trapezoidal can bounce `+ − + −` on stiff switches — we dissect that exact phenomenon in [Lab 14](solver-lab-14-bdf2-l-stability-junior-guide.md)!
- **Not yet safe for *nonlinear* `C(V)` capacitors without state integration.** Naively plugging `C(V_prev)` into `2C/Δt` creates fake free energy — see [Lab 10](solver-lab-10-charge-flux-conservation-junior-guide.md)!

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine driving a sports car down a **20-mile desert highway** that is ruler-straight for 10 miles, suddenly hits a **hairpin S-turn**, and then goes ruler-straight again!

- **Rigid Fixed-Step Driver:** Drives `10 mph` for the ENTIRE 20 miles just in case a curve shows up (`2` hours wasted!). Or drives `100 mph` everywhere and flies right off the hairpin cliff!
- **Adaptive `.TRAN` Driver (`SpiceSharp`):**
  1. **On the straightaways:** Floors the gas pedal! Every calm frame where the steering wheel barely moves (`LTE ≈ 0`), `SpiceSharp` stretches its step size (`Δt` grows `10 µs → 20 µs → 40 µs → 80 µs`) and blasts through the boring flat parts in milliseconds!
  2. **The Hairpin Rollback (`LTE` Rejection!):** Suddenly the road curves sharply! Even if the wheels grip (`Newton converges`), your GPS dashboard screams: *"Whoa, stepping `80 µs` across that tight bend cut the corner by `50 mV` (`LTE > TRTOL`)!"* So `SpiceSharp` hits **Rewind (`Reject()`)**, backs up to before the turn, cuts speed (`Δt ← Δt / 4`), and hugs the hairpin smoothly!
  3. **The Calendar Reminder (`Breakpoint Table ◆`):** Suppose there's a tiny **1-second speed bump (`0.6 ms` pulse)** hiding two miles down a flat highway! If your car is cruising in giant `2.2 ms` leaps, you might jump from `1.4 ms` straight to `3.6 ms` and **NEVER EVEN FEEL THE SPEED BUMP!** So `PULSE` and `PWL` pin purple warning flags (`◆`) on your GPS map at `2.00 ms` and `2.60 ms`, forcing the car to brake and land dead-on every corner!

And how does a capacitor join the linear matrix at each movie frame?
Over one short `Δt` snapshot, the **Trapezoidal Rule** says: *"How much current flows right now equals `(2C / Δt) × V_now` minus whatever charge momentum you carried in from the last frame (`I_history`)!"* That turns every capacitor into a plain resistor + current source — so our trusty Lab 1–5 matrix solver solves the entire movie frame in microseconds!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every transient-integration term in Lab 9 decoded in plain English:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **Companion Conductance (`2C / Δt`)** | Temporary resistor value a capacitor stamps into `Y` during a Trapezoidal step of width `Δt`. | Stiffness of a shock absorber — stiffer (`bigger G`) on fast tiny steps! |
| **History Current (`I_hist`)** | Known RHS current (`(2C/Δt)·v_n + i_n`) carrying a capacitor's past voltage & current into the new frame. | The momentum you carry forward from the previous movie frame. |
| **Trapezoidal Rule (`TRAP`)** | 2nd-order integrator averaging slope at start (`i_n`) and end (`i_{n+1}`) of `Δt`; zero artificial damping! | Estimating distance traveled by averaging starting speed and ending speed. |
| **Gear / BDF2 (`GEAR`)** | 2nd-order backward-differentiation method using 2 past points; strongly damps stiff numerical ringing! | A shock absorber with built-in damping so stiff bumps never bounce. |
| **`FixedTrapezoidal` (`FIXEDTRAP`)** | Constant-`Δt` Trapezoidal engine with ZERO LTE rejections — built for locked `48 kHz` real-time audio! | A studio drum machine locked strictly to `48,000` ticks per second. |
| **Local Truncation Error (`LTE`)** | Estimated curvature error (`∝ Δt³ · \|v'''\|`) caused by approximating a smooth curve over finite step `Δt`. | How far a straight chord cuts inside a curved racetrack corner! |
| **`TRTOL` (default `7.0`)** | Tolerance multiplier controlling how strict `LTE` rejection is (smaller = tighter accuracy, more steps). | Setting your lane-departure alert from "strict" (`1.0`) to "relaxed" (`7.0`). |
| **Step Rejection / Rollback** | Throwing away a candidate step (`t + Δt`), rewinding capacitor states back to `t_n`, and retrying smaller `Δt`. | Hitting Ctrl+Z on a rushed brushstroke and repainting it slower! |
| **Breakpoint (`◆`)** | Exact timestamp (`PULSE` rise/fall corners, `PWL` vertices) stored in `IBreakpointMethod` so SPICE never steps over them! | Pinning mandatory stop-signs on a highway map before speed bumps. |
| **`MaxStep` (`TMAX`)** | Optional 4th argument of `.TRAN TSTEP TSTOP TSTART TMAX` capping the biggest step the accordion may take! | Putting a `65 mph` electronic speed governor on your adaptive car. |
| **`Timestep Too Small`** | Fatal SPICE error when repeated Newton/LTE rejections shrink `Δt < 10⁻¹⁸ s` (usually a discontinuous jump!). | Shrinking your magnifying glass down to sub-atomic scale and still hitting a cliff! |
| **`ITruncatable`** | `SpiceSharp` C# interface implemented by capacitors/inductors to report their `LTE`-recommended maximum next `Δt`! | Every energy-storing part voting on *"How big a step is safe next?"* |

</details>

---

## Visual Summary: How to Read Both Lab 9 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 9 Adaptive Steps, Breakpoints & LTE Rollbacks Plot](../figures/solver-lab-09-adaptive-lte-timesteps-plot.svg) | Time-domain RC pulse trace showing sparse stretched steps on flat regions, purple `◆` breakpoints forcing exact landings at `2.0 ms` and `2.6 ms`, and red `✕` LTE rejections right where the charging exponential curves sharpest! | Follow the horizontal spacing between dots: wide gaps during calm flat stretches, tight clusters right after `2.0 ms` where `v'''` is huge, then widening again once the curve flattens out! |
| [Lab 9 Nested Guard Loops & Breakpoint-Skip Diagram](../figures/solver-lab-09-adaptive-lte-timesteps-diagram.svg) | **Left:** Capacitor companion formula (`2C/Δt \|\| I_hist`) feeding the two nested `.TRAN` loops (**Inner Newton `≤ ITL4` → Outer `LTE` Check → Accept or Rollback `Δt/8`**). **Right:** Top red panel showing **Breakpoints OFF** leaping `1.4 → 3.6 ms` (Peak = `0.00 V` missed!) vs. bottom teal panel showing **Breakpoints ON** (`◆` exact corner capture!). | Right: compare the dashed red jump over the gray pulse against the solid teal curve landing on all 4 purple diamonds — one missing breakpoint can erase an entire pulse! |

---

## 1. How a Capacitor Turns Into a Resistor + Current Source at Every Timestep!

How does a real-valued DC matrix solve differential equations like $i_C(t) = C \frac{dv(t)}{dt}$?

Over a tiny step from known time $t_n$ to candidate time $t_{n+1} = t_n + \Delta t$, the **Trapezoidal Rule** averages the current at the start and end of the step:

$$\frac{v_{n+1} - v_n}{\Delta t} \approx \frac{i_{n+1} + i_n}{2 C} \implies i_{n+1} = \underbrace{\left(\frac{2C}{\Delta t}\right)}_{G_{\text{eq}}} v_{n+1} - \underbrace{\left(\frac{2C}{\Delta t} v_n + i_n\right)}_{I_{\text{history}}}$$

Look! At time $t_{n+1}$, **the capacitor is just a resistor $G_{\text{eq}} = 2C / \Delta t$ in parallel with a known history current source!**
- When $\Delta t$ is tiny (`1 ns`), $G_{\text{eq}} = 2C / \Delta t$ is huge — the capacitor resists sudden voltage jumps.
- When $\Delta t \to \infty$ (steady DC), $G_{\text{eq}} \to 0$ — the capacitor becomes an open circuit!

> **Everyday Intuition — Why Adding a Tiny `1 pF` Capacitor Fixes `"Timestep Too Small"`!**
> Look at $G_{\text{eq}} = 2C / \Delta t$! When Newton gets stuck on a hard switching corner, `.TRAN` shrinks $\Delta t$ toward picoseconds (`10⁻¹² s`). With `C = 1 pF`, $2C / \Delta t$ grows to **`2.0 S` (`0.5 Ω`!)**, pinning the node voltage tightly to its previous known value `v_n` so Newton instantly converges! Without *any* capacitance on a jumping node, shrinking `Δt` doesn't calm the jump at all!

![Solver Lab 9 figure showing adaptive timestep expansion on smooth regions, forced stops at waveform breakpoints, and red LTE step rejection rollbacks on sharp transient corners.](../figures/solver-lab-09-adaptive-lte-timesteps-plot.svg)

![Solver Lab 9 diagram showing the Trapezoidal capacitor companion and nested Newton plus LTE rollback flowchart on the left and Breakpoints ON versus OFF pulse skipping on the right.](../figures/solver-lab-09-adaptive-lte-timesteps-diagram.svg)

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

---

## Slow-Motion Freeze-Frame: Step One `RC` Capacitor Forward by `Δt = 100 µs` by Hand!

Take `V1 = 5.0 V` (stepped ON at `t = 0+`), `R1 = 1 kΩ` (`G_R = 1.0 mS`), and `C1 = 0.42 µF` starting discharged (`v₀ = 0.000 V`, `i₀ = 0.000 mA`):

### Step 1 (`t₀ = 0 → t₁ = 100 µs`, `Δt = 100 µs`):
```text
1) Capacitor Trapezoidal Companion Conductance:
     G_eq   = 2 × 0.42 µF / 100 µs = 8.40 mS   (acts like a 119 Ω resistor!)
2) History Current from t₀ = 0 (v₀ = 0, i₀ = 0):
     I_hist = (8.40 mS × 0.0 V) + 0.0 mA = 0.00 mA
3) Linear 1-Node KCL at out:
     (G_R + G_eq) · v₁ = G_R · (5.0 V) + I_hist
     (1.0 + 8.40) · v₁ = 5.00 mA  -->  v₁ = 5.00 / 9.40 = 0.5319 V!
4) Update Capacitor Current for next frame's history:
     i₁ = (5.0 V - 0.5319 V) / 1 kΩ = 4.468 mA!
```

### Step 2 (`t₁ = 100 µs → t₂ = 200 µs`, `Δt = 100 µs`):
```text
1) Same G_eq = 8.40 mS!
2) New History Current carries Step 1's voltage AND current forward:
     I_hist = (8.40 mS × 0.5319 V) + 4.468 mA = 4.468 + 4.468 = 8.936 mA!
3) Linear 1-Node KCL at out:
     9.40 · v₂ = 5.00 + 8.936 = 13.936 mA  -->  v₂ = 13.936 / 9.40 = 1.4826 V!
```
Compare against the exact continuous exponential $5(1 - e^{-0.2 / 0.42}) = \mathbf{1.896\text{ V}}$! Notice why Step 1 started at `t = 0+` with `i₀ = 0` instead of `5 mA` (which is why SPICE takes a tiny **Order-1 Backward Euler** step right at a `PULSE` breakpoint corner before switching to 2nd-order Trapezoidal!) — catching that exact jump is why `IBreakpointMethod` drops to Order 1 at every purple diamond `◆`!

---

## What If I Break It? (4 Concrete Everyday Scenarios & What Actually Happens)

### Scenario 1 — The Healthy Sweet Spot: Adaptive `TRAP` + Breakpoints ON
- **What's happening:** Stretches `Δt` over the flat `0 → 2 ms` lead-in, lands dead-on `2.00 ms` and `2.60 ms` breakpoints (`◆`), tightens `Δt` via LTE right through the sharp charging curve, and nails `v_peak` accurately!
- **What you measure:** Exact pulse peak (`~3.77 V`) in just a few dozen total steps!

### Scenario 2 — Beginner Mistake #1: Setting a Giant `MaxStep` on a Narrow `SIN` or `B`-Source Spike (No Breakpoints!)
- **What goes wrong:** `PULSE` and `PWL` register breakpoints automatically, **but a custom `B`-source `V={5 * exp(-((TIME-2m)/20u)^2)}` does NOT register breakpoints!**
- **What you actually see:** If `.TRAN 1m 10m` lets `Δt` stretch to `1 ms`, SPICE steps from `1.5 ms → 2.5 ms` and **misses your `20 µs` Gaussian spike completely (`0.000 V`)!**
- **The 1-step fix:** Pass an explicit 4th argument **`TMAX`** (`.TRAN 10u 10m 0 5u`) whenever you have fast non-`PULSE` events or high-frequency `.FOUR` sine waves!

### Scenario 3 — Beginner Mistake #2: Triggering `"Timestep Too Small"` on an Ideal Switch or Behavioral `if()`!
- **What goes wrong:** An instant zero-rise-time jump (`0 ns` edge or hard `if()` cliff) forces `LTE` and Newton to keep rejecting steps until `Δt < 10⁻¹⁸ s`!
- **What you actually see:** Simulation aborts halfway through with **`TimestepTooSmallException`**.
- **The 1-step fix:** Give switches smooth hysteresis/rise times (`1 ns–10 µs`), replace `if()` with smooth `tanh()` ([Lab 12](solver-lab-12-behavioral-autodiff-junior-guide.md)), and add tiny realistic `1 pF–10 pF` stray capacitance to sharp switching nodes!

### Scenario 4 — Beginner Mistake #3: Registering `48,000` Breakpoints Per Second on a `WAV` Audio File!
- **What goes wrong:** Treating every single PCM audio sample of a 5-second `.WAV` file as a hard SPICE breakpoint!
- **What you actually see:** SPICE slams to Order 1 and restarts the integrator `240,000` times — making `.TRAN` **`3×–5×` slower**!
- **The 1-step fix:** For audio streaming, use zero-breakpoint interpolation (`Wave` / `LiveAdaptiveWaveform` in [Lab 15](solver-lab-15-live-adaptive-tran-junior-guide.md)) or `METHOD=FIXEDTRAP`!

---

## 3. Guided Exercises in Interactive Lab 9

Open [solver-lab-09-adaptive-lte-timesteps.html](../interactive/solver-lab-09-adaptive-lte-timesteps.html) and try:

1. **Count Accepted vs. Rejected Steps:** In **Story 1**, spot the purple `◆` breakpoints at `2.00 ms` and `2.60 ms` and the red `✕` LTE rejections right where the exponential bends sharpest.
2. **Break It! Skip a Narrow Pulse:** Click **Story 2** (unchecks *Enforce Breakpoint Stops* with `MaxStep = 2.20 ms`). Watch SPICE step right over the `0.45 ms` pulse and report `Peak = 0.00 V`!
3. **See Trapezoidal Ringing vs. Damping:** Click **Story 3**, then toggle between **Adaptive Trapezoidal** (sawtooth bounce!) and **Backward Euler** (smoothly damped).
4. **Test `FixedTrapezoidal` Audio Pacing:** Click **Story 4** — constant `Δt`, `0` LTE rejections!

---

## 4. Run It Yourself in SPICE & C#

### A. Narrow Pulse Captured by Adaptive Breakpoints & LTE

```spice
Solver Lab 09 - Narrow Pulse Captured by Adaptive Breakpoints and LTE
V1 in  0   PULSE(0 5 2m 20u 20u 0.6m 10m)
R1 in  out 1k
C1 out 0   0.42u
.TRAN 50u 6m
.MEAS TRAN v_peak MAX V(out)
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Solver Lab 09 - Narrow...` | **Title line.** Names our narrow-pulse breakpoint & LTE test. |
| **2** | `V1 in 0 PULSE(0 5 2m 20u 20u 0.6m 10m)` | **Narrow `0.6 ms` pulse:** sits at `0 V` for `2 ms`, rises in `20 µs`, holds `5 V` for `0.6 ms`, falls in `20 µs` — registering exact breakpoints `◆` at every corner! |
| **3–4** | `R1 1k`, `C1 0.42u` | **RC time constant `τ = 0.42 ms`:** charges up to `~3.8 V` during the `0.6 ms` pulse, then decays cleanly! |
| **5** | `.TRAN 50u 6m` | **Adaptive transient run:** starts near `50 µs` and runs to `6 ms`, dynamically stretching and shrinking `Δt` via LTE! |
| **6** | `.MEAS TRAN v_peak MAX V(out)` | Verifies that breakpoints caught the pulse cleanly (`v_peak ≈ 3.84 V`, NOT `0.00 V`!). |
| **7** | `.END` | **End of netlist.** |

</details>

### B. C# Quickstart: Inspect Accepted vs. Rejected Timesteps in `Transient.Statistics`

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;

var ckt = new Circuit(
    new VoltageSource("V1", "in", "0", new Pulse(0, 5, 2e-3, 20e-6, 20e-6, 0.6e-3, 10e-3)),
    new Resistor("R1", "in", "out", 1_000.0),
    new Capacitor("C1", "out", "0", 0.42e-6));

var tran = new Transient("tran", 50e-6, 6e-3);
var vOut = new RealVoltageExport(tran, "out");
double peak = 0;
foreach (int _ in tran.Run(ckt, Simulation.Exports))
    peak = Math.Max(peak, vOut.Value);

Console.WriteLine($"Peak V(out) = {peak:F3} V | Accepted = {tran.Statistics.Accepted}, Rejected = {tran.Statistics.Rejected}");
```

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. Why did SPICE crash with `"Timestep too small"`?**
  When both Newton (`ITL4`) and `LTE` keep rejecting a step until $\Delta t < 10^{-18}\text{ s}$, a device usually has a **discontinuous jump** or missing parasitic capacitance! Adding tiny realistic junction/stray capacitance (`1 pF`) gives `2C / dt` a strong diagonal anchor as $\Delta t$ shrinks, letting Newton converge instantly!
- **2. Why does `Pulse` drop the integrator to Order 1 right at a breakpoint?**
  Because at a sharp corner (`t = 2.00 ms`), the 2nd and 3rd time derivatives jump discontinuously (`v''' = ∞`)! Using a 2nd-order Trapezoidal formula across a sharp corner averages the *flat* slope before `2.00 ms` with the *steep* slope after `2.00 ms`, causing overshoot! One single Backward-Euler step right after the corner clears the kink cleanly!
- **3. How does `.TRAN` handle `TSTART` (the optional 3rd parameter in `.TRAN 10u 5m 1m`)?**
  SPICE STILL simulates from `t = 0` all the way to `5 ms` — it simply waits until `t = 1 ms` before exporting/recording waveform points, which is awesome for letting startup transients die out before running `.FOUR` THD analysis!
- **4. Why is `.TRAN` `100×` slower than `.AC` on the exact same amplifier?**
  `.AC` only runs `1` linear Complex solve per frequency (`~60` solves total, zero Newton!). `.TRAN` runs `1,000+` timesteps, each taking `2–5` nonlinear Newton solves (`~3,000+` matrix solves!).
- **5. Wait — what if capacitor `C(V)` itself changes with voltage (like a varactor diode or MOSFET gate)? Can we just plug `C(V)` into `2·C(V) / dt`?**
  **NO!** Doing `I = C(V_prev) · (V_n − V_{n-1}) / dt` violates conservation of charge and invents **fake perpetual DC voltage out of zero-mean AC**! Witness that famous 1978 SPICE bug live in [Lab 10: Charge & Flux Conservation →](solver-lab-10-charge-flux-conservation-junior-guide.md)!

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** A `1 µF` capacitor runs under Trapezoidal `.TRAN` with timestep `Δt = 10 µs`. What conductance `G_eq = 2C / Δt` (and equivalent resistance `1 / G_eq`) does it stamp into matrix `Y`?
   - *Peek:* `G_eq = 2 × 1e-6 / 10e-6 =` **`0.20 S`** (acts like a **`5.0 Ω`** resistor for that `10 µs` step!).
2. **Puzzle 2:** True or False: In adaptive `.TRAN`, if Newton-Raphson converges in 2 iterations on a candidate step, `SpiceSharp` ALWAYS accepts that step.
   - *Peek:* **False!** Even after Newton converges, the outer **Local Truncation Error (`LTE`)** check can still **reject** the step, rewind history, and retry a smaller `Δt` if curvature error exceeded `TRTOL`!
3. **Puzzle 3:** Why did `V1 PULSE(0 5 2m 20u 20u 0.6m 10m)` NOT get skipped even when `MaxStep` was left unset?
   - *Peek:* Because `Pulse` automatically inserts its four corner times (`2.00 ms`, `2.02 ms`, `2.62 ms`, `2.64 ms`) into `SpiceSharp`'s **Breakpoint Table**, forcing the solver to land dead-on each corner!
4. **Puzzle 4:** Why does `METHOD=FIXEDTRAP` have `0` LTE rollbacks?
   - *Peek:* Because `FixedTrapezoidal` uses a locked constant `Δt` (no adaptive resizing or truncation rejections), trading elastic step control for deterministic real-time audio pacing!
