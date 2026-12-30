# Solver Lab 10 Guide: Charge & Flux Conservation — Why `C(V) · dV/dt` Creates Fake Free Energy!

[Open Interactive Lab 10](../../../interactive/solver-lab-10-charge-flux-conservation.html) · [All 17 Solver Labs](README.md) · [Deep-Dive Chapters: Nonlinear Passives](../../nonlinear-passives.md) · [Nonlinear Transient](../nonlinear-transient.md) · [← Lab 9: Adaptive Timesteps](solver-lab-09-adaptive-lte-timesteps-junior-guide.md) · [Lab 11: C# Behavior Lifecycle →](solver-lab-11-entity-behavior-lifecycle-junior-guide.md)

**Imagine connecting a pure zero-DC AC sine-wave current source to a capacitor — and watching the capacitor's DC voltage climb `+1 V, +2 V, +3 V, +4 V...` forever, creating free electrical energy out of thin air!**

In the 1970s, early SPICE MOSFET models actually suffered from this exact bug! Chip designers noticed switched-capacitor filters and DRAM charge pumps drifting wildly upward until Donald Ward and Robert Dutton (1978) proved why: **multiplying a voltage-dependent capacitance $C(V)$ by $\Delta V / \Delta t$ does NOT conserve electric charge in discrete computer timesteps!**

> **Watch the fake DC voltage ratchet live!** Open the offline
> [Solver Lab 10 Interactive Playground](../../../interactive/solver-lab-10-charge-flux-conservation.html)
> to compare naive `C(V_prev) · ΔV/dt` (red trace climbing relentlessly!) against
> `SpiceSharp`'s charge-conserving `dQ(V)/dt` (teal trace with **`0.0000 V` drift**
> even at 6 ultra-coarse steps per cycle!).

---

## If You're Still Confused, Start With These Six Sentences

1. **In continuous calculus (`Δt → 0`), `dQ/dt` and `C(V) · dV/dt` are mathematically identical.** That is why textbooks write `I = C · dV/dt` without worrying!
2. **In discrete computer timesteps (`Δt > 0`), `I = C(V_prev) · ΔV / Δt` breaks conservation of charge!** When `C` is smaller at `0 V` and larger at `+1 V`, injecting `+1 µC` lifts voltage by `+1.00 V`, yet removing `−1 µC` only drops it by `−0.71 V` — leaving **`+0.29 V` of fake DC energy** after every single cycle!
3. **Integrating the conserved state `Q(V)` directly fixes the bug completely (`0.0000 V` drift!).** Because `(Q₁ − Q₀) + (Q₂ − Q₁) + ... + (Q_N − Q_{N-1})` **telescopes** identically to `Q_N − Q₀`, zero net charge injected guarantees zero net voltage drift — even at 6 coarse steps per cycle!
4. **The exact same rule governs saturating iron-core inductors and audio transformers (`Flux = Φ(I)`).** Integrating `V = dΦ(I)/dt` conserves magnetic flux linkage, whereas naive `L(I_prev) · ΔI/Δt` ratchets fake DC magnetizing current!
5. **In `SpiceSharp`, `IDerivative` stores `Q(V)` (or `Φ(I)`) as its state variable and uses the chain rule `C_inc = dQ/dV` ONLY for the Newton Jacobian slope.** That gives you BOTH exact charge conservation AND fast quadratic Newton convergence!
6. **With `UseCustomComponents()` (`SpiceDialect.LTspice`), you can write `C1 out 0 Q=1u*x+0.35u*x*x` and `L1 out 0 Flux=1m*x-100u*x*x*x` directly in `.cir` netlists!**

### What This Lab Is NOT

- **Not a problem for plain constant linear capacitors (`C1 out 0 1u`).** When capacitance `C` is constant (`α = 0`), `Q(V) = C · V` is linear, so `dQ/dt` and `C · ΔV/Δt` produce the exact same numbers!
- **Not curable merely by shrinking `Δt` a little bit.** Shrinking `Δt` makes the naive ratchet climb *slower*, yet over `10,000` audio or RF cycles it STILL drifts steadily away from reality — whereas `Q(V)` has **exact `0.0000 V` drift at ANY step size**!
- **Not restricted to exotic varactor diodes.** Every real MOSFET gate (`C_gs(V), C_gd(V)`), BJT junction (`C_je(V)`), ceramic MLCC capacitor (DC bias derating!), and saturating guitar-amp output transformer is nonlinear!
- **Not harder to code in `SpiceSharp`.** `IDerivative.GetContributions(dQdV, v)` handles both the telescoping state integral AND the Newton tangent automatically!
- **Not violating energy conservation when the waveform looks asymmetric.** On a nonlinear capacitor `Q = 1u·V + 0.35u·V²`, the *positive* peak (`+0.31 V`) and *negative* peak (`−0.39 V`) look slightly asymmetric, yet every full cycle returns identically to `0.0000 V`!

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine pouring water into a **V-shaped funnel bucket** (narrow at the bottom, wide at the top!) — our **nonlinear capacitor `C(V)`** whose "width" grows larger as voltage rises!

- **Water volume inside the bucket = Electric Charge `Q(V)`** (in microcoulombs).
- **Water depth = Voltage `V`** (in volts).
- **Width of the bucket at depth `V` = Capacitance `C(V)`** (`1.0 µF` narrow at the bottom, `1.4 µF` wide near the top!).

Now pour **exactly `+1 cup` of water IN**, then immediately scoop **exactly `−1 cup` of water OUT**. Common sense says the bucket MUST return to the **exact same water level (`0.00 V`)**!

1. **The Broken Naive Computer Formula (`ΔHeight = ΔWater ÷ Width_where_you_started`):**
   - **Pour `+1 cup` IN (starting at narrow bottom, width `1.0`):** Depth jumps up `1 ÷ 1.0 = +1.00 inch`!
   - **Scoop `−1 cup` OUT (starting at wide top, width `1.4`!):** Depth drops only `−1 ÷ 1.4 = −0.71 inch`!
   - **Where are you now?!** At **`+0.29 inch`**, even though you added `+1 cup` and removed `−1 cup`!! Repeat 10 times and your bucket overflows **`+2.9 inches` of phantom water created out of thin air!**
2. **The Ward-Dutton / `SpiceSharp` Genius Fix (`Track Total Cups Q(V)`!):**
   - Never estimate depth changes using the old width! Instead, keep track of the **exact total cups of water `Q(Height)`** inside the bucket!
   - Add `+1 cup` → `Q` goes `0 → 1`. Scoop `−1 cup` → `Q` goes `1 → 0`.
   - Ask the bucket: *"What depth holds `0` cups?"* → **`0.0000 inches` EVERY SINGLE TIME!**

That is literally the 1978 Ward-Dutton charge-conservation breakthrough — **track the conserved water (`Q` or magnetic flux `Φ`), NOT the local bucket width (`C` or `L`)!**

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every charge/flux conservation term in Lab 10 decoded in plain English:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **Charge `Q(V)`** | Total electric charge (coulombs) stored on a capacitor as a function of its voltage `V` (in LTspice syntax: `x`). | Total cups of water sitting inside a V-shaped bucket at height `V`. |
| **Incremental Capacitance `C_inc = dQ/dV`** | Local slope of `Q(V)` — how much extra charge enters per extra volt; stamped as the Newton Jacobian! | How wide the V-shaped bucket is right at the current waterline. |
| **Magnetic Flux Linkage `Φ(I)`** | Total magnetic flux (weber-turns) stored in a coil/transformer core as a function of current `I` (syntax: `x`). | The magnetic counterpart of charge `Q(V)` inside an iron core! |
| **Incremental Inductance `L_inc = dΦ/dI`** | Local slope of `Φ(I)` — drops steeply when an iron core saturates at high current! | How easily the iron core accepts *one more unit* of magnetic field. |
| **Ward-Dutton Law (1978)** | Landmark SPICE paper proving transient simulators MUST integrate conserved `Q(V)` (not `C(V)·dV/dt`) to prevent DC drift! | The rule that accounting must balance total dollars, not approximate exchange rates! |
| **Telescoping Sum** | `(Q₁ − Q₀) + (Q₂ − Q₁) + ... + (Q_N − Q_{N-1}) = Q_N − Q₀` — every middle step cancels identically! | Climbing up 5 stairs and down 5 stairs lands you on the exact floor you started on. |
| **DC Ratchet (Fake Free Energy)** | Unphysical upward (or downward) DC voltage drift produced by non-conservative `C(V_prev)·ΔV/Δt` under pure AC drive! | A broken odometer that ticks `+1.0` forward and `−0.7` backward on a round trip. |
| **`Q=<expr>` / `Flux=<expr>`** | LTspice-compatible `SpiceSharpParser.CustomComponents` syntax defining nonlinear charge or saturating flux! | Writing the exact bucket-volume recipe right on a `C1` or `L1` netlist line. |
| **Varactor / Junction Cap** | Voltage-variable semiconductor capacitor (`C_j(V)`) used in tuners, VCOs, and MOSFET gates. | A squishy capacitor whose plate spacing effectively changes with voltage. |
| **Core Saturation (`Flux`)** | When high audio bass current fills all magnetic domains in an iron transformer, `dΦ/dI` collapses and current spikes! | A sponge completely soaked full of water that can't absorb another drop. |
| **`IDerivative` (`CreateDerivative`)** | `SpiceSharp`'s universal state integrator that differentiates `Q(V)` or `Φ(I)` cleanly under Trap, Gear, & Euler! | A smart ledger that remembers past `Q` values and handles all integration rules! |
| **Electromagnetic Duality** | Swapping `(V ↔ I)`, `(Q ↔ Φ)`, and `(C ↔ L)` turns every capacitor equation into the exact matching inductor equation! | Mirror-twin laws of electricity and magnetism! |

</details>

---

## Visual Summary: How to Read Both Lab 10 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 10 Charge Ratchet vs. `dQ/dt` Conservation Plot](../../../figures/solver-lab-10-charge-flux-conservation-plot.svg) | Five full AC sine cycles comparing red/orange **Naive `C(V_prev)·ΔV/Δt`** climbing steadily upward cycle after cycle against teal **`SpiceSharp` `dQ(V)/dt`** oscillating cleanly around `0.0000 V` with zero DC drift! | Look at the zero crossings at `1 ms, 2 ms, 3 ms, 4 ms, 5 ms`: the teal curve returns dead-on `0.000 V` every cycle, while the naive curve ratchets higher and higher on pure zero-mean AC! |
| [Lab 10 Ratchet Arithmetic & `Q(V) ↔ Φ(I)` Duality Diagram](../../../figures/solver-lab-10-charge-flux-conservation-diagram.svg) | **Left:** One-cycle baby-step breakdown showing `+1 µC` up (`+1.00 V`) and `−1 µC` down (`−0.71 V`) leaving **`+0.29 V` fake drift**, right above the teal telescoping sum (`0.0000 V` exact!). **Right:** Side-by-side duality cards for **Nonlinear Capacitor `Q = f(x)`** and **Saturating Inductor `Flux = f(x)`** with runnable syntax! | Left: follow the 3 red boxes across the top to see the exact arithmetic behind the 1978 SPICE bug in 5 seconds! Right: compare how `x` means voltage `V` on `C` and current `I` on `L`. |

---

## 1. Why `I = C(V_prev) · ΔV / Δt` Pumps Fake DC Voltage

By the chain rule of calculus, if stored charge is $Q(V)$, continuous current is:

$$i(t) = \frac{dQ(V(t))}{dt} = \underbrace{\frac{dQ}{dV}}_{C_{\text{inc}}(V)} \cdot \frac{dV}{dt}$$

In continuous calculus ($\Delta t \to 0$), $\frac{dQ}{dt}$ and $C(V)\frac{dV}{dt}$ look identical. **In discrete computer timesteps ($\Delta t > 0$), they are wildly different!**

Suppose capacitance increases with voltage ($C(0\text{ V}) = 1.0\,\mu\text{F}$, $C(+1\text{ V}) = 1.4\,\mu\text{F}$), and we inject $+1\,\mu\text{C}$ on the half-cycle up and remove $-1\,\mu\text{C}$ on the half-cycle back down:
- **Naive `ΔV = ΔQ / C(V_prev)`:**
  - Starting at $0\text{ V}$ ($C = 1.0\,\mu\text{F}$), $+1\,\mu\text{C}$ raises voltage to **`+1.00 V`**.
  - Starting from $+1.00\text{ V}$ (where $C$ is now larger, $1.4\,\mu\text{F}$!), removing $-1\,\mu\text{C}$ only drops voltage by $-1 / 1.4 = -0.71\text{ V}$ — landing at **`+0.29 V` instead of `0.00 V`**! Every AC cycle ratchets voltage higher and higher!
- **`SpiceSharp` State-Function `Q(V_n) − Q(V_{n-1}) = ΔQ`:**
  - Over $N$ steps of a periodic cycle, the discrete changes **telescope** identically:
    $$\sum_{n=1}^{N} \bigl(Q(V_n) - Q(V_{n-1})\bigr) = Q(V_N) - Q(V_0) = 0 \implies \mathbf{V_N = V_0 \text{ (Zero Drift!)}}$$

![Solver Lab 10 figure comparing the telescoping zero-drift charge integral dQ(V)/dt against the non-conservative naive C(V) dV/dt voltage ratchet over multiple AC cycles.](../../../figures/solver-lab-10-charge-flux-conservation-plot.svg)

![Solver Lab 10 diagram illustrating the +0.29 V single-cycle naive ratchet bug versus telescoping Q(V) conservation and Q(V) to Flux(I) electromagnetic duality.](../../../figures/solver-lab-10-charge-flux-conservation-diagram.svg)

---

## 2. Capacitive Charge `Q(V)` & Inductive Flux `Φ(I)` Side by Side

By electromagnetic duality, the exact same rule governs saturating iron-core inductors and audio transformers ([LTspice-Style Nonlinear Passives](../../nonlinear-passives.md) & [Nonlinear Devices With History](../nonlinear-transient.md)):

| Quantity | Charge-Conserving Capacitor (`Q=`) | Flux-Conserving Inductor (`Flux=`) |
| --- | --- | --- |
| **SPICE Syntax (`UseCustomComponents()`)** | `C1 out 0 Q=1u*x+0.35u*x*x` | `L1 out 0 Flux=1m*x-100u*x*x*x` |
| **Independent Variable `x`** | Branch voltage $V = V(\text{node}+) - V(\text{node}-)$ | Branch current $I$ entering `node+` |
| **Conserved State Tracked in `IDerivative`** | Electric charge $Q(V)$ [coulombs] | Magnetic flux linkage $\Phi(I)$ [weber-turns] |
| **Exact Time Equation** | $I = \dfrac{dQ(V)}{dt}$ | $V = \dfrac{d\Phi(I)}{dt}$ |
| **Newton Jacobian Slope** | $C_{\text{inc}}(V) = \dfrac{dQ}{dV}$ | $L_{\text{inc}}(I) = \dfrac{d\Phi}{dI}$ |

---

## Slow-Motion Freeze-Frame: Trace `Q(V) = 1µ·V + 0.35µ·V²` Inside One `.TRAN` Newton Step!

Suppose our runnable circuit (`C1 out 0 Q=1u*x+0.35u*x*x`) is stepping forward with `Δt = 25 µs` (Backward Euler example `ag0 = 1 / Δt = 40,000 s⁻¹` for crystal-clear arithmetic!), coming from previous accepted state `V_prev = 0.0 V` (`Q_prev = 0.0 µC`), and our current Newton guess is **`V_k = 0.50 V`**:

```text
1) Evaluate EXACT conserved charge Q(V_k):
     Q(0.50 V) = (1.0 µF × 0.50) + (0.35 µF × 0.25) = 0.500 µC + 0.0875 µC = 0.5875 µC!

2) Evaluate local incremental capacitance C_inc = dQ/dV = 1.0 µF + 0.70 µF · V_k:
     C_inc(0.50 V) = 1.0 µF + (0.70 µF × 0.50) = 1.35 µF!

3) Compute EXACT charge-conserving current I_k = (Q(V_k) − Q_prev) / Δt:
     I_k = (0.5875 µC − 0.0000 µC) / 25 µs = 23.50 mA!

4) Compute Newton companion slope & RHS offset (Lab 5 Norton Companion!):
     G_eq = ag0 × C_inc = 40,000 × 1.35 µF = 54.0 mS
     I_eq = I_k − G_eq × V_k = 23.50 mA − (54.0 mS × 0.50 V) = 23.50 − 27.00 = -3.50 mA!

5) Notice the magic!
   • Even though G_eq uses C_inc(0.50 V) to aim the Newton tangent fast,
   • The converged current ALWAYS enforces I = (Q(V_n) − Q(V_{n-1})) / Δt!
   • So when the sine current returns total ΔQ to 0 at t = 5.00 ms, Q(V_end) == Q(0) == 0 -> V_end == 0.0000 V!
```

---

## What If I Break It? (4 Concrete Everyday Scenarios & What Actually Happens)

### Scenario 1 — The Healthy Sweet Spot: Conserved `Q(V)` (`C1 out 0 Q=1u*x+0.35u*x*x`)
- **What's happening:** `NonlinearCapacitor` integrates `Q(V)` via `IDerivative` and stamps exact `dQ/dV` into the Jacobian.
- **What you measure:** After 5 full `1 kHz` cycles (`t = 5.00 ms`), `V(out)` returns cleanly to **`~0.000 V`** (zero fake energy ratchet!).

### Scenario 2 — Beginner Mistake #1: Hand-Coding a Nonlinear Cap Using `g = 2 * C(v) / dt` With Voltage History!
- **What goes wrong:** You write a custom C# component that plugs `C(v)` into the linear `2C/dt` voltage formula instead of integrating `Q(v)`!
- **What you actually see:** Drive it with a pure zero-DC sine wave and watch `V(out)` climb `+0.3 V, +0.6 V, +0.9 V...` like a broken perpetual-motion machine — completely corrupting switched-capacitor filters and tube bias!
- **The 1-step fix:** Always store **`_q.Value = Q(v)`** inside `IDerivative` and call `_q.Derive()` + `_q.GetContributions(dQdV, v)`!

### Scenario 3 — Beginner Mistake #2: Writing a Non-Monotonic `Q(V)` Curve (`dQ/dV < 0` Negative Capacitance!)
- **What goes wrong:** You write `Q=1u*x - 2u*x*x`, so above `x = 0.25 V`, `C_inc = 1u − 4u·x` flips **negative**!
- **What you actually see:** Negative differential capacitance turns the capacitor into an explosive energy-injecting instability — voltages shoot to `±10⁶ V` or crash `.TRAN`!
- **The 1-step fix:** Always verify **`dQ/dV > 0`** (and **`dΦ/dI > 0`** for inductors) across the entire operating range — for saturating curves, use smooth monotonic functions like **`Flux = L_sat * x + (L_0 - L_sat) * I_sat * tanh(x / I_sat)`**!

### Scenario 4 — Beginner Mistake #3: Forgetting `UseCustomComponents()` When Running `Q=` or `Flux=` Netlists!
- **What goes wrong:** You compile `C1 out 0 Q=1u*x+0.35u*x*x` with default `SpiceCompiler.CompileText(...)` without enabling `SpiceDialect.LTspice` and `ConfigureReader = r => r.UseCustomComponents()`.
- **What you actually see:** Standard SPICE3 syntax expects a plain numeric capacitance on `C1` and reports a parse/model error!
- **The 1-step fix:** Pass `Dialect = SpiceDialect.LTspice` and `ConfigureReader = r => r.UseCustomComponents()` in `SpiceCompileOptions`!

---

## 3. Guided Exercises in Interactive Lab 10

Open [solver-lab-10-charge-flux-conservation.html](../../../interactive/solver-lab-10-charge-flux-conservation.html) and try:

1. **Watch the Fake Energy Pump:** In **Story 1**, watch the red naive curve climb to `+1.4 V` DC from a pure zero-mean AC sine current while the teal `dQ/dt` curve returns to `0.0000 V` on every cycle!
2. **Coarse-Step Stress Test (`6` steps/cycle):** Click **Story 2**. Even at ultra-coarse `dt`, `SpiceSharp`'s `Q(V)` state formulation still exhibits **`0.0000 V` net drift**!
3. **Verify Linear Equivalence (`α = 0`):** Click **Story 3** (`α = 0`). Both traces overlap *only* when capacitance is constant.
4. **Flip to Magnetic `Flux=` Mode:** Click **Story 4** to see why saturating transformers must integrate flux $\Phi(I)$ rather than $L(I)\cdot \Delta I/\Delta t$.

---

## 4. Run It Yourself in SPICE & C# (`NonlinearCapacitor` `Q=`)

### A. Charge-Conserving Nonlinear Capacitor Under Zero-Mean AC Drive

```spice
Solver Lab 10 - Charge-Conserving Nonlinear Capacitor Under Zero-Mean AC Drive
I1 0   out SIN(0 2m 1k)
Rbleed out 0 10MEG
C1 out 0   Q=1u*x+0.35u*x*x
.IC V(out)=0
.TRAN 25u 5m
.MEAS TRAN v_peak MAX V(out)
.MEAS TRAN v_end  FIND V(out) AT=5m
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Solver Lab 10 - Charge...` | **Title line.** Names our Ward-Dutton charge-conservation test. |
| **2** | `I1 0 out SIN(0 2m 1k)` | **Pure zero-DC AC current source (`2 mApk` at `1 kHz`):** injects exact `+ΔQ` on positive halves and exact `−ΔQ` on negative halves! |
| **3** | `Rbleed out 0 10MEG` | **High-resistance DC ground anchor (`10 MΩ`):** prevents a singular DC `.OP` while barely draining any signal! |
| **4** | `C1 out 0 Q=1u*x+0.35u*x*x` | **Nonlinear charge-defined capacitor:** `x = V(out)`, so incremental capacitance `C(V) = 1 µF + 0.7 µF·V` varies strongly with voltage! |
| **5** | `.IC V(out)=0` | Starts cleanly discharged at `0.000 V` at `t = 0`. |
| **6–8** | `.TRAN 25u 5m` & `.MEAS` | Runs 5 complete `1 kHz` cycles and verifies `v_end ≈ 0.000 V` (zero runaway DC ratchet!). |
| **9** | `.END` | **End of netlist.** |

</details>

### B. C# Quickstart: Verify Zero DC Drift on `NonlinearCapacitor`

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;

var res = SpiceCompiler.CompileText(@"Charge Conservation Check
I1 0 out SIN(0 2m 1k)
Rbleed out 0 10MEG
C1 out 0 Q=1u*x+0.35u*x*x
.IC V(out)=0
.TRAN 10u 5m
.MEAS TRAN v_end FIND V(out) AT=5m
.END", new SpiceCompileOptions
{
    Dialect = SpiceDialect.LTspice,
    ConfigureReader = r => r.UseCustomComponents(),
});

foreach (var sim in res.Model.Simulations)
    sim.Execute(res.Model.Circuit);

Console.WriteLine($"After 5 full cycles, V(out) = {res.Model.Measurements["v_end"][0].Value:+0.0000} V (Zero Ratchet!)");
```

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. Wait — if `I1` is `SIN(0 2m 1k)`, shouldn't `V(out)` swing symmetrically above and below `0 V`?**
  No! Because `I1` starts at `sin(0) = 0` and pushes **positive** charge for the entire first half-cycle (`0 → 0.5 ms`), `Q(t)` rises from `0 → +0.637 µC` and then returns from `+0.637 µC → 0` at `t = 1.0 ms` (`0 → +peak → 0`, never negative!). What proves conservation is that at `t = 1 ms, 2 ms, 3 ms, 4 ms, 5 ms`, `V(out)` returns cleanly to **`0.000 V`** instead of ratcheting upward to `+1.4 V`!
- **2. How does `Q=` behave during `.AC` small-signal analysis?**
  Just like any nonlinear device in [Lab 8](solver-lab-08-ac-complex-matrix-junior-guide.md): Stage 1 `.OP` finds the DC bias voltage `V_dc`, evaluates `C_inc = dQ/dV` at `V_dc`, and Stage 2 `.AC` stamps `jω · C_inc(V_dc)` into the complex matrix!
- **3. How does `Flux=` model guitar-amp output transformer core saturation?**
  Write `Flux = L_sat * x + (L_0 - L_sat) * I_sat * tanh(x / I_sat)`! For small currents (`|I| ≪ I_sat`), `dΦ/dI ≈ L_0` (full inductance); when heavy bass pushes `|I| > I_sat`, `tanh` flattens so `dΦ/dI` drops cleanly toward `L_sat` — reproducing warm transformer bass compression with exact flux conservation!
- **4. How does `SpiceSharp` combine `IDerivative` integration with Newton-Raphson in C#?**
  Inside `Load()`, the component sets `_qCap.Value = Q(V_k)`, calls `_qCap.Derive()`, and asks `_qCap.GetContributions(dQdV, V_k)` for the exact chain-rule Jacobian `G_eq = ag0 · (dQ/dV)` and history `Rhs`! Let's step inside `SpiceSharp`'s C# code right now in [Lab 11: Entities, States & Behavior Lifecycle →](solver-lab-11-entity-behavior-lifecycle-junior-guide.md)!

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** A nonlinear capacitor has `Q(V) = 2 µF · V + 0.5 µF · V²`. What is its incremental capacitance `C_inc(V) = dQ/dV` at `V = 2.0 V`?
   - *Peek:* `dQ/dV = 2 µF + 1.0 µF · V` → at `V = 2.0 V`, `C_inc =` **`4.0 µF`**!
2. **Puzzle 2:** Why does `Q(V)` state integration still conserve charge with `0.0000 V` drift even if you take only `6` super-coarse steps per cycle?
   - *Peek:* Because the sum of discrete differences `(Q₁ − Q₀) + (Q₂ − Q₁) + ... + (Q₆ − Q₅)` **telescopes identically** to `Q₆ − Q₀`, regardless of how coarse `Δt` is!
3. **Puzzle 3:** In LTspice `Flux=` syntax (`L1 out 0 Flux=10m*x`), what physical quantity does the symbol `x` represent?
   - *Peek:* **Inductor branch current `I`** (in amperes) — whereas in `Q=` syntax on a capacitor, `x` represents **capacitor voltage `V`** (in volts)!
4. **Puzzle 4:** Why is `C(V) = 1 µF` (constant) immune to the 1978 Ward-Dutton charge-ratchet bug?
   - *Peek:* When `C` is constant, `C(V_prev)` is the same on the way up and on the way down, so `C · (V_n − V_{n-1}) == Q(V_n) − Q(V_{n-1})` identically!
