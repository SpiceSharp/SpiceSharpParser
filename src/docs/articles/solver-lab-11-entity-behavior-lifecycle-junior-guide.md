# Solver Lab 11 Guide: Inside `SpiceSharp` C# — Entities, States & Behavior Lifecycle

[Open Interactive Lab 11](../interactive/solver-lab-11-entity-behavior-lifecycle.html) · [All 17 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [Deep-Dive Chapters: Behaviors](solver/behaviors.md) · [Models & Extensions](solver/models.md#custom-component-extension-points) · [← Lab 10: Charge & Flux](solver-lab-10-charge-flux-conservation-junior-guide.md) · [Lab 12: Behavioral Auto-Diff →](solver-lab-12-behavioral-autodiff-junior-guide.md)

**If you open `SpiceSharp`'s C# source code expecting to find `Resistor.Solve()` or `Diode.Current`, you won't find either method on `Resistor` or `Diode`!**

Instead, `Resistor`, `Diode`, `Capacitor`, and our custom `KorenTriode` are completely **stateless blueprints (`Entity`)**. All the real matrix stamping, temperature physics, and transient history live on separate worker classes called **Behaviors (`IBehavior`)**!

Why did `SpiceSharp`'s authors split `Entity` from `IBehavior`? And how does `SpiceSharp` execute millions of Newton iterations per second in C# with **zero garbage-collector (`GC`) heap allocations**?

> **Step through `Execute(circuit)` like a C# debugger!** Open the offline
> [Solver Lab 11 Interactive Playground](../interactive/solver-lab-11-entity-behavior-lifecycle.html)
> to click phase-by-phase through `.OP`, `.TRAN`, and `.AC` and inspect the exact C#
> lines running at each step!

---

## If You're Still Confused, Start With These Six Sentences

1. **A `SpiceSharp` `Entity` (`Resistor`, `Diode`, `CubicResistor`) is only an inert blueprint.** It stores pin names and parameter values, holds ZERO simulation state, and performs ZERO math!
2. **When `sim.Execute(circuit)` runs, each entity builds fresh `IBehavior` worker objects via `CreateBehaviors(sim)`.** Splitting blueprints from workers means two threads can safely run `.AC` and `.TRAN` on the **exact same `Circuit`** at the same time!
3. **Simulations only allocate the behaviors they actually need.** Running `.OP` never allocates `Complex` `.AC` memory or `IDerivative` `.TRAN` history buffers!
4. **Each behavior implements one or more focused C# interfaces:** `ITemperatureBehavior` (once before solving), `IBiasingBehavior` (every Newton step!), `IConvergenceBehavior`, `ITimeBehavior`, `IFrequencyBehavior`, and `INoiseBehavior`.
5. **The secret behind `SpiceSharp`'s zero-GC C# speed is `ElementSet<double>`.** Each behavior resolves and caches direct object references to its 4 sparse-matrix cells **once in its constructor**, so `Load()` runs in $O(1)$ with **zero `new` allocations** and **zero dictionary lookups**!
6. **Writing your own custom nonlinear C# component (`CubicResistor`) takes only ~35 lines of code** — and unlocks the full 5-behavior stack we build in [Lab 17](solver-lab-17-custom-audio-component-junior-guide.md)!

### What This Lab Is NOT

- **Not forcing you to write C# for everyday circuits.** For quick experiments, you can always type text netlists or behavioral `B`-sources ([Lab 12](solver-lab-12-behavioral-autodiff-junior-guide.md)); custom C# components are for reusable models and maximum real-time audio speed!
- **Not storing voltages inside `Circuit` components.** After `.OP` finishes, `Resistor` still has no `.Voltage` property — you read results through **Exports** (`RealVoltageExport`, `RealCurrentExport`) or `Behavior` properties!
- **Not safe to call `new MatrixLocation(...)` or `new double[4]` inside `Load()`.** `Load()` runs tens of thousands of times per second; heap allocations inside `Load()` cause GC stutters in live audio!
- **Not restricted to 2-pin components.** `KorenTriode` (`3` pins, `3×3` stamp) and `KorenPentode` (`4` pins, `4×4` stamp) use the exact same `Component` + `ElementSet<double>` pattern!
- **Not yet wiring all 5 behaviors (`.TEMP`, `.AC`, `.TRAN`, `.NOISE`) together.** Here we master the minimal `CubicResistor` foundation; [Lab 17](solver-lab-17-custom-audio-component-junior-guide.md) stacks all 5 layers into a complete production audio component!

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine running a **busy restaurant kitchen** where two different chefs want to cook from the **exact same recipe book (`Circuit`)** at the exact same time — Chef A is making a quick DC appetizer (`.OP`), while Chef B is making a complex frequency banquet (`.AC`)!

- **What would happen if you wrote your scratchpad calculations directly on the recipe cards (`Entity`)?**
  Total chaos! Chef A's notes would overwrite Chef B's numbers, and you could never run two simulations at once!
- **How `SpiceSharp` solves it cleanly (Blueprint → Worker → Bookmarked Cells!):**
  1. **The Recipe Card (`Entity` — `Resistor`, `CubicResistor`):** Laminated in plastic! Only says *"Connects pin `out` to pin `0`; `g1 = 0.005`, `g3 = 0.010`."* Never gets scribbled on!
  2. **The Live Chef (`IBehavior` — `Biasing`, `Time`, `Frequency`):** The moment you press `Execute()`, each card hires a fresh temporary chef wearing the exact apron for TODAY'S job (`IBiasingBehavior` for `.OP`, `ITimeBehavior` for `.TRAN`). When the meal ends, the temporary chef goes home and the laminated recipe card is still spotless!
  3. **The Zero-GC Speed Trick (`ElementSet<double>`):** Before cooking begins (in the chef's **constructor**), the chef walks to the giant sparse matrix chalkboard **ONCE**, places **4 permanent sticky bookmarks** on cells `(p,p), (p,n), (n,p), (n,n)` and **2 bookmarks** on RHS `(p, n)`. Now during the frantic dinner rush (`Load()` called 100,000 times per second!), the chef never searches the chalkboard or grabs new scratch paper (`0` heap allocations!) — they just tap those 6 bookmarked spots directly in nanoseconds!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every `SpiceSharp` C# class and lifecycle hook in Lab 11 decoded in plain English:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`Entity` / `Component`** | Stateless C# circuit element holding name, pin connections, and `ParameterSet`. Lives inside `Circuit`. | A laminated recipe card sitting safely in the binder. |
| **`ParameterSet<T>`** | Holds a component's configurable knobs (`Resistance`, `Is`, `N`), cloned cleanly for each simulation! | The ingredient quantities printed on the recipe card. |
| **`Behavior` / `IBehavior`** | Stateful per-simulation worker object executing the actual physics & matrix stamping for one entity. | The temporary chef hired for one specific simulation run. |
| **`BehaviorContainer`** | A dictionary-like bag storing all behaviors belonging to one component inside a simulation (`sim.EntityBehaviors["R1"]`). | One chef's locker holding all the hats they wear during this shift. |
| **`CreateBehaviors(sim)`** | Method `SpiceSharp` calls on every `Entity` at simulation startup to ask which `IBehavior` workers to register. | Calling roll at the start of a shift to assign each station its worker. |
| **`ISimulationState`** | Shared workbench inside a simulation (`IBiasingSimulationState`, `ITimeSimulationState`, `IComplexSimulationState`). | The shared kitchen counter holding the matrix chalkboard and clock. |
| **`IVariable<double>`** | Handle to a solved node voltage (`_vPos.Value`) or branch current inside the simulation state! | A live digital voltmeter wire clipped directly onto node `out`. |
| **`ElementSet<double>`** | Pre-cached direct pointers to a component's matrix & RHS cells — enables $O(1)$, **zero-GC** `_elements.Add(...)`! | Permanent bookmarks clipped straight onto your 4 matrix cells. |
| **`ITemperatureBehavior`** | Runs `Temperature()` ONCE before solving (or per `.TEMP` point) to precompute temperature math outside the hot loop. | Preheating the oven and checking the thermometer before cooking starts. |
| **`IBiasingBehavior.Load()`** | **The hot inner loop!** Called on EVERY Newton iteration to stamp `G_eq` and `I_eq` into the real matrix! | Updating the matrix balance weights at 100,000 iterations/sec. |
| **`RealVoltageExport`** | Lightweight C# reader (`vOut.Value`) that pulls a node's voltage cleanly during `sim.Run(ckt, Simulation.Exports)`. | A probe tip recording voltages onto your oscilloscope screen. |
| **Zero-GC (Zero Allocation)** | Writing `Load()` with zero `new` heap objects so .NET's Garbage Collector never pauses a live `48 kHz` audio stream! | Never stopping mid-song to wash dishes! |

</details>

---

## Visual Summary: How to Read Both Lab 11 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 11 Execution Lifecycle Plot](../figures/solver-lab-11-entity-behavior-lifecycle-plot.svg) | End-to-end simulation timeline from `CreateBehaviors()` and `ElementSet` pointer binding through `Temperature()`, the hot inner Newton `Load() → Factor() → Solve() → IsConvergent()` loop, and `EventExportData`. | Notice the big dashed divider separating **One-Time Setup** (where allocations & lookups happen once) from the **Hot Inner Loop** (where ZERO allocations are allowed!). |
| [Lab 11 3-Layer C# Memory & `CubicResistor` Trace Diagram](../figures/solver-lab-11-entity-behavior-lifecycle-diagram.svg) | **Left:** 3 stacked layers (`Layer 1 Entity Blueprint → Layer 2 IBiasing/ITime/IFrequency Workers → Layer 3 Cached ElementSet<double> Pointers`). **Right:** Mini schematic of our runnable `CubicResistor` (`2 V`, `100 Ω`, `I = g1·V + g3·V³`) above the exact 5-line C# execution trace inside `Load()`. | Right: trace lines 1→5 straight down — reading `v`, computing `i`, slope `geq`, intercept `ieq`, and firing `_elements.Add(geq, -geq, -geq, geq, -ieq, ieq)` in one zero-GC call! |

---

## 1. The 3-Layer C# Architecture: Blueprint → Worker → Matrix Cache

| Layer in `SpiceSharp` | Example C# Type | Lifetime & Mutability | Why It Exists |
| --- | --- | --- | --- |
| **1. `Entity` + `ParameterSet`** | `Resistor`, `Diode`, `KorenTriode` | Lives inside `Circuit`; **stateless** during simulation | Two threads can run `.AC` and `.TRAN` on the **same `Circuit`** in parallel! |
| **2. `IBehavior` Workers** | `BiasingBehavior`, `TimeBehavior`, `FrequencyBehavior` | Created fresh per `sim.Execute(circuit)` call | An `.OP` run doesn't even allocate `Time` or `Complex` memory for capacitors! |
| **3. `ElementSet<T>` Cache** | `ElementSet<double>`, `ElementSet<Complex>` | Bound **once** in behavior constructor | Stores direct C# references to the 4 `SparseMatrix` nodes so `Load()` is $O(1)$ with **0 allocations**! |

![Solver Lab 11 figure showing the SpiceSharp execution lifecycle from CreateBehaviors and cached ElementSet pointer binding through Temperature, inner Newton loops, and EventExportData.](../figures/solver-lab-11-entity-behavior-lifecycle-plot.svg)

![Solver Lab 11 diagram showing the three-layer C# Entity-Behavior-ElementSet architecture on the left and the five-line CubicResistor hot-loop trace on the right.](../figures/solver-lab-11-entity-behavior-lifecycle-diagram.svg)

---

## 2. Which Behavior Interface Runs When?

When you write a custom component in `SpiceSharpParser.CustomComponents` (see [Behavior Architecture](solver/behaviors.md) and [Models & Extension Points](solver/models.md#custom-component-extension-points)), you implement only the interfaces your physics needs:

1. **`ITemperatureBehavior.Temperature()`:** Runs **once** before solving (or once per `.TEMP` sweep point). Pre-computes thermal voltage $V_T = kT/q$ or temperature-scaled resistance outside the hot loop.
2. **`IBiasingBehavior.Load()`:** **The hot inner loop!** Called on **every single Newton iteration** of `.OP`, `.DC`, `.TRAN`, and Stage 1 of `.AC`. Reads current guesses (`_vPos.Value`) and calls `_elements.Add(...)`. **Never allocate `new` objects or look up dictionaries here!**
3. **`IConvergenceBehavior.IsConvergent()`:** Runs after each `Solver.Solve()` to verify $|\hat{I} - I(V_{\text{new}})| \le \text{tol}$ ([Lab 6](solver-lab-06-pnjlim-convergence-junior-guide.md)).
4. **`ITimeBehavior.InitializeStates()`:** Seeds $Q(0)$ / $\Phi(0)$ at $t = 0$ before `.TRAN` begins ([Lab 9](solver-lab-09-adaptive-lte-timesteps-junior-guide.md) & [Lab 10](solver-lab-10-charge-flux-conservation-junior-guide.md)).
5. **`IFrequencyBehavior.InitializeParameters()` & `Load()`:** Snapshots DC derivatives (`gm, gds`) after Stage 1 `.OP`, then stamps `ElementSet<Complex>` at each frequency $s = j2\pi f$ ([Lab 8](solver-lab-08-ac-complex-matrix-junior-guide.md)).

---

## Slow-Motion Freeze-Frame: Trace `CubicResistor` From `new Circuit(...)` to `V(out) = 0.8794 V`!

Watch our exact `CubicResistor` test circuit (`V1 = 2.0 V`, `R1 = 100 Ω` → `G_R = 0.010 S`, `RCUB: g1 = 0.005 S, g3 = 0.010 A/V³`) execute step-by-step inside C#:

```text
Phase 1 — Startup (Runs ONCE):
  • op.Run(ckt) calls RCUB.CreateBehaviors(op).
  • Biasing constructor asks IBiasingSimulationState for node handles ("out" -> idx 2, "0" -> idx 0).
  • new ElementSet<double>(solver, [(2,2),(2,0),(0,2),(0,0)], [2,0]) caches direct matrix pointers!
    (Note: SpiceSharp automatically maps Ground index 0 to a harmless dummy Element so you never need 'if (n != 0)' checks!)

Phase 2 — Newton Iter 1 (Starting from cold guess v = 0.000 V):
  • Load(): i = 0, geq = 0.005 S, ieq = 0  -->  (0.010 + 0.005)·v1 = 0.020  -->  v1 = 1.3333 V!

Phase 3 — Newton Iter 2 (v = 1.3333 V):
  • Load():
      i   = 0.005*(1.3333) + 0.010*(1.3333)^3 = 0.00667 + 0.02370 = 0.03037 A
      geq = 0.005 + 3*0.010*(1.3333)^2        = 0.005 + 0.05333   = 0.05833 S
      ieq = 0.03037 - 0.05833*(1.3333)        = -0.04741 A
      _elements.Add(0.05833, ..., -(-0.04741), ...)
  • Linear solve: (0.010 + 0.05833)·v2 = 0.020 + 0.04741  -->  v2 = 0.9865 V!

Phase 4 — Newton Iter 3 → 5 (Quadratic lock-on!):
  • v3 = 0.8901 V  -->  v4 = 0.8795 V  -->  v5 = 0.879385 V!
  • KCL Check: Resistor current = (2.0 - 0.879385)/100 = 11.20615 mA
               CubicResistor    = 0.005*(0.879385) + 0.010*(0.879385)^3 = 4.39693 + 6.80922 = 11.20615 mA!
  • Residual = 0.000000000 A  -->  RealVoltageExport reads 0.8794 V!
```

---

## What If I Break It? (4 Concrete Everyday Scenarios & What Actually Happens)

### Scenario 1 — The Healthy Sweet Spot: Cached `ElementSet<double>` in Constructor + Pure Math in `Load()`
- **What's happening:** Every matrix cell pointer is resolved once at startup; `Load()` executes pure arithmetic and one `Elements.Add(...)` call.
- **What you measure:** Exact 15-digit KCL convergence with **0 bytes allocated per iteration**!

### Scenario 2 — Beginner Mistake #1: Calling `state.Solver.GetElement(...)` Inside `Load()`!
- **What goes wrong:** Instead of caching `ElementSet<double>` in the constructor, you look up matrix locations on every single `Load()` call!
- **What you actually see:** Still gives the right voltage — **but runs `5×–10×` slower** and triggers constant .NET GC pauses during `48 kHz` audio streaming!
- **The 1-step fix:** ALWAYS construct `new ElementSet<double>(state.Solver, locs, rhs)` **once in the behavior constructor** and store it in a `private readonly` field!

### Scenario 3 — Beginner Mistake #2: Checking `if (n == 0)` Wrong or Passing Negative Indices to `MatrixLocation`!
- **What goes wrong:** You try to manually filter out Ground (`0`) when building your `MatrixLocation[]` array and mismatch the argument count passed to `_elements.Add(...)`!
- **What you actually see:** Either an `ArgumentException` or silent mis-stamping into the wrong matrix row!
- **The 1-step fix:** Always pass all 4 locations `(p,p), (p,n), (n,p), (n,n)` and both RHS indices `[p, n]` directly to `ElementSet` — `SpiceSharp`'s `SparseSolver` automatically maps index `0` to a safe throwaway trash element!

### Scenario 4 — Beginner Mistake #3: Storing Simulation State on the `Component` Class Itself!
- **What goes wrong:** You store `private double _lastV;` as a field on `CubicResistor` instead of inside `private sealed class Biasing`!
- **What you actually see:** Everything looks fine in a single-threaded test, then crashes with subtle race-condition corruption the moment two simulations run in parallel on the same `Circuit`!
- **The 1-step fix:** Keep `Component` 100% immutable/stateless; put EVERY mutable runtime variable (`_lastV`, `_qCap`, `_elements`) inside the `Behavior` class!

---

## 3. Guided Exercises in Interactive Lab 11

Open [solver-lab-11-entity-behavior-lifecycle.html](../interactive/solver-lab-11-entity-behavior-lifecycle.html) and try:

1. **Step Through `.OP` (Phases 1 → 5):** Watch `new ElementSet<double>(state.Solver, ...)` happen **once** in Phase 1, followed by zero-allocation `_elements.Add(...)` inside the Phase 3–4 Newton loop!
2. **Switch to `Transient (.TRAN)`:** Step through `CreateDerivative()` → `InitializeStates()` → `Integrate() + Load()` → `Method.Evaluate()` (`Accept` vs `Reject`).
3. **Switch to `Frequency (.AC)`:** Watch Stage 1 real `Op()` hand off frozen slopes to Stage 2 `ElementSet<Complex>`.

---

## 4. Run It Yourself: Write a Complete Custom Nonlinear C# Component in 35 Lines!

### A. Complete Zero-Allocation Custom `CubicResistor` (`I = g1·V + g3·V³`)

```csharp
using SpiceSharp;
using SpiceSharp.Algebra;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.Simulations;

public sealed class CubicResistor : Component
{
    private readonly double _g1, _g3;
    public CubicResistor(string name, string pos, string neg, double g1, double g3)
        : base(name, 2)
    {
        Connect(pos, neg);
        _g1 = g1; _g3 = g3;
    }

    public override void CreateBehaviors(ISimulation simulation)
    {
        var behaviors = new BehaviorContainer(Name);
        var ctx = new ComponentBindingContext(this, simulation, behaviors);
        behaviors.Add(new Biasing(Name, ctx, _g1, _g3));
        simulation.EntityBehaviors.Add(behaviors);
    }

    private sealed class Biasing : Behavior, IBiasingBehavior
    {
        private readonly double _g1, _g3;
        private readonly IVariable<double> _vPos, _vNeg;
        private readonly ElementSet<double> _elements;

        public Biasing(string name, IComponentBindingContext ctx, double g1, double g3)
            : base(name)
        {
            _g1 = g1; _g3 = g3;
            var state = ctx.GetState<IBiasingSimulationState>();
            _vPos = state.GetSharedVariable(ctx.Nodes[0]);
            _vNeg = state.GetSharedVariable(ctx.Nodes[1]);
            int p = state.Map[_vPos], n = state.Map[_vNeg];
            _elements = new ElementSet<double>(
                state.Solver,
                new[] { new MatrixLocation(p, p), new MatrixLocation(p, n),
                        new MatrixLocation(n, p), new MatrixLocation(n, n) },
                new[] { p, n });
        }

        public void Load()
        {
            double v = _vPos.Value - _vNeg.Value;
            double i = _g1 * v + _g3 * v * v * v;
            double geq = _g1 + 3.0 * _g3 * v * v;
            double ieq = i - geq * v; // Norton RHS offset!
            _elements.Add(geq, -geq, -geq, geq, -ieq, ieq);
        }
    }
}
```

### B. Runnable SPICE Netlist Exercising `ITemperatureBehavior`, `IBiasingBehavior` & `ITimeBehavior` Together

```spice
Solver Lab 11 - Temperature, Biasing, and Time Behaviors Working Together
.TEMP 50
V1 in  0   PULSE(0 3.3 0 10u 10u 1m 2m)
R1 in  out 1k TC=0.002
D1 out 0   DSIL
C1 out 0   100n
.MODEL DSIL D(IS=1e-14 N=1)
.TRAN 50u 1.5m
.MEAS TRAN v_high FIND V(out) AT=0.8m
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Solver Lab 11 - Temp...` | **Title line.** Names our multi-behavior lifecycle check. |
| **2** | `.TEMP 50` | **Runs `ITemperatureBehavior.Temperature()` at `50 °C` (`323.15 K`)!** Shifts both `R1` (via `TC=0.002`) and `D1`'s thermal voltage `V_T`! |
| **3** | `V1 in 0 PULSE(...)` | `3.3 V` square pulse driving the circuit in `.TRAN`. |
| **4** | `R1 in out 1k TC=0.002` | Resistor whose `ITemperatureBehavior` raises resistance by `+4.6%` at `50 °C` (`+23 °C × 0.002/°C`)! |
| **5–7** | `D1`, `C1`, `.MODEL DSIL` | Diode (`ITemperature` + `IBiasing` + `IConvergence`) in parallel with `100 nF` capacitor (`ITimeBehavior`)! |
| **8–9** | `.TRAN 50u 1.5m` & `.MEAS` | Exercises all three behavior layers together and reads the clamped `50 °C` output voltage at `0.8 ms`! |
| **10** | `.END` | **End of netlist.** |

</details>

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. Why doesn't `CubicResistor` crash if I drop it into a `.TRAN` simulation when it only implemented `IBiasingBehavior`?**
  Because `Transient` ALWAYS runs every `IBiasingBehavior` on every Newton iteration of every timestep! A purely resistive (memoryless) component like `CubicResistor` automatically works in `.OP`, `.DC`, AND `.TRAN`! (You only need `ITimeBehavior` if your part stores energy like a capacitor/inductor, and `IFrequencyBehavior` if you want `.AC` support — see [Lab 17](solver-lab-17-custom-audio-component-junior-guide.md)!)
- **2. What happens to index `0` (Ground) when `ElementSet<double>` builds `(0, 0)`?**
  `SpiceSharp`'s solver treats index `0` as a built-in sink ("trash element") that ignores writes and reads `0.0`! That lets every 2-pin behavior unconditionally stamp 4 matrix entries and 2 RHS entries with zero `if (n != 0)` branches!
- **3. How does `SpiceSharp` allow `sim.Run(circuit, Simulation.Exports)` to stream samples lazily in C#?**
  `sim.Run(...)` is a C# `IEnumerable<int>` iterator (`yield return`)! Each time your `foreach` loop asks for the next step (or `enumerator.MoveNext()` in [Lab 15](solver-lab-15-live-adaptive-tran-junior-guide.md)), the simulation advances one step and pauses so you can read `RealVoltageExport.Value` with zero buffering!
- **4. Writing a C# `IBiasingBehavior` gives maximum speed, so how does SPICE let users type arbitrary math formulas like `B1 out 0 I={V(a)^2 * sin(V(b))}` in a text `.cir` file without writing C#?**
  `SpiceSharpBehavioral` parses your formula into an AST, **symbolically differentiates** it with respect to every referenced voltage/current, and compiles IL delegates at runtime! See how in [Lab 12: Behavioral `B`-Sources & Symbolic Auto-Diff →](solver-lab-12-behavioral-autodiff-junior-guide.md)!

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** Why does `SpiceSharp` keep `Resistor` stateless and create a separate `BiasingBehavior` inside `CreateBehaviors(sim)`?
   - *Peek:* So one `Circuit` blueprint can safely run multiple simulations (`.OP`, `.AC`, `.TRAN`) in parallel without mutable state colliding, and `.OP` never wastes RAM on `.AC`/`.TRAN` data!
2. **Puzzle 2:** Where MUST `new ElementSet<double>(state.Solver, ...)` be called — in the behavior **constructor** or inside **`Load()`**?
   - *Peek:* **Once in the constructor!** Calling it inside `Load()` would allocate heap memory on every Newton iteration and destroy real-time speed!
3. **Puzzle 3:** In `CubicResistor.Load()`, what exact derivative `geq` corresponds to `i = g1·v + g3·v³`, and what is `ieq = i − geq·v`?
   - *Peek:* `geq = g1 + 3·g3·v²`, and `ieq = (g1·v + g3·v³) − (g1·v + 3·g3·v³) =` **`−2·g3·v³`**!
4. **Puzzle 4:** Why don't you need `if (n != 0)` checks before passing Ground node `0` into `ElementSet<double>`?
   - *Peek:* `SpiceSharp`'s solver maps index `0` automatically to a safe sink/trash element, keeping `Load()` completely branch-free!
