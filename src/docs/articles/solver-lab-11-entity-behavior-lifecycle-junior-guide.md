# Solver Lab 11 Guide: Inside `SpiceSharp` C# — Entities, States & Behavior Lifecycle

[Open Interactive Lab 11](../interactive/solver-lab-11-entity-behavior-lifecycle.html) · [All 13 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [← Lab 10: Charge & Flux](solver-lab-10-charge-flux-conservation-junior-guide.md) · [Lab 12: Behavioral Auto-Diff →](solver-lab-12-behavioral-autodiff-junior-guide.md)

**If you open `SpiceSharp`'s C# source code expecting to find `Resistor.Solve()` or `Diode.Current`, you won't find either method on `Resistor` or `Diode`!**

Instead, `Resistor`, `Diode`, `Capacitor`, and our custom `KorenTriode` are completely **stateless blueprints (`Entity`)**. All the real matrix stamping lives on separate worker classes called **Behaviors (`IBehavior`)**!

Why did `SpiceSharp`'s authors split `Entity` from `IBehavior`? And how does `SpiceSharp` run millions of Newton iterations per second in C# with **zero garbage-collector (`GC`) heap allocations**?

> **Step through `Execute(circuit)` like a C# debugger!** Open the offline [Solver Lab 11 Interactive Playground](../interactive/solver-lab-11-entity-behavior-lifecycle.html) to click phase-by-phase through `.OP`, `.TRAN`, and `.AC` and inspect the exact C# lines running at each step!

---

## 1. The 3-Layer C# Architecture: Blueprint → Worker → Matrix Cache

| Layer in `SpiceSharp` | Example C# Type | Lifetime & Mutability | Why It Exists |
| --- | --- | --- | --- |
| **1. `Entity` + `ParameterSet`** | `Resistor`, `Diode`, `KorenTriode` | Lives inside `Circuit`; **stateless** during simulation | Two threads can run `.AC` and `.TRAN` on the **same `Circuit`** in parallel! |
| **2. `IBehavior` Workers** | `BiasingBehavior`, `TimeBehavior`, `FrequencyBehavior` | Created fresh per `sim.Execute(circuit)` call | An `.OP` run doesn't even allocate `Time` or `Complex` memory for capacitors! |
| **3. `ElementSet<T>` Cache** | `ElementSet<double>`, `ElementSet<Complex>` | Bound **once** in behavior constructor | Stores direct C# references to the 4 `SparseMatrix` nodes so `Load()` is $O(1)$ with **0 allocations**! |

![Solver Lab 11 figure showing the SpiceSharp execution lifecycle from CreateBehaviors and cached ElementSet pointer binding through Temperature, inner Newton Load/Solve/IsConvergent loops, and EventExportData.](../figures/solver-lab-11-entity-behavior-lifecycle-plot.svg)

---

## 2. Which Behavior Interface Runs When?

When you write a custom component in `SpiceSharpParser.CustomComponents` (see [Behavior Architecture](solver/behaviors.md) and [Models & Extension Points](solver/models.md#custom-component-extension-points)), you implement only the interfaces your physics needs:

1. **`ITemperatureBehavior.Temperature()`:** Runs **once** before solving (or once per `.TEMP` sweep point). Pre-computes thermal voltage $V_T = kT/q$ or temperature-scaled resistance outside the hot loop.
2. **`IBiasingBehavior.Load()`:** **The hot inner loop!** Called on **every single Newton iteration** of `.OP`, `.DC`, `.TRAN`, and Stage 1 of `.AC`. Reads current guesses (`_vPos.Value`) and calls `_elements.Add(...)`. **Never allocate `new` objects or look up dictionaries here!**
3. **`IConvergenceBehavior.IsConvergent()`:** Runs after each `Solver.Solve()` to verify $|\hat{I} - I(V_{\text{new}})| \le \text{tol}$ ([Lab 6](solver-lab-06-pnjlim-convergence-junior-guide.md)).
4. **`ITimeBehavior.InitializeStates()`:** Seeds $Q(0)$ / $\Phi(0)$ at $t = 0$ before `.TRAN` begins ([Lab 9](solver-lab-09-adaptive-lte-timesteps-junior-guide.md) & [Lab 10](solver-lab-10-charge-flux-conservation-junior-guide.md)).
5. **`IFrequencyBehavior.InitializeParameters()` & `Load()`:** Snapshots DC derivatives (`gm, gds`) after Stage 1 `.OP`, then stamps `ElementSet<Complex>` at each frequency $s = j2\pi f$ ([Lab 8](solver-lab-08-ac-complex-matrix-junior-guide.md)).

---

## 3. Guided Exercises in Interactive Lab 11

Open [solver-lab-11-entity-behavior-lifecycle.html](../interactive/solver-lab-11-entity-behavior-lifecycle.html) and try:

1. **Step Through `.OP` (Phases 1 → 5):** Watch `new ElementSet<double>(state.Solver, ...)` happen **once** in Phase 1, followed by zero-allocation `_elements.Add(...)` inside the Phase 3–4 Newton loop!
2. **Switch to `Transient (.TRAN)`:** Step through `CreateDerivative()` → `InitializeStates()` → `Integrate() + Load()` → `Method.Evaluate()` (`Accept` vs `Reject`).
3. **Switch to `Frequency (.AC)`:** Watch Stage 1 real `Op()` hand off frozen slopes to Stage 2 `ElementSet<Complex>`.

---

## 4. Run It Yourself: Write a Complete Custom Nonlinear C# Component in 35 Lines!

Here is a complete, zero-allocation custom **Cubic Soft-Clipping Resistor** ($I = G_1 V + G_3 V^3$) written directly against `SpiceSharp`'s `Component` + `IBiasingBehavior` API:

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

And here is a runnable SPICE netlist exercising `ITemperatureBehavior`, `IBiasingBehavior`, and `ITimeBehavior` together:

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

---

## 5. Beginner FAQ

- **Writing a C# `IBiasingBehavior` gives maximum speed, so how does SPICE let users type arbitrary math formulas like `B1 out 0 I={V(a)^2 * sin(V(b))}` in a text `.cir` file without writing C#?**
  `SpiceSharpBehavioral` parses your formula into an AST, **symbolically differentiates** it with respect to every referenced voltage/current, and compiles IL delegates at runtime! See how in [Lab 12: Behavioral `B`-Sources & Symbolic Auto-Diff →](solver-lab-12-behavioral-autodiff-junior-guide.md)!
