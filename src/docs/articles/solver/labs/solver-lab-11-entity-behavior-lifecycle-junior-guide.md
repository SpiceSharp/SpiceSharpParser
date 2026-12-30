# Solver lab 11 · From a component to its simulation behavior

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-11-entity-behavior-lifecycle.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [← Lab 10](solver-lab-10-charge-flux-conservation-junior-guide.md) · [Lab 12 →](solver-lab-12-behavioral-autodiff-junior-guide.md)

A resistor, diode and capacitor share a node. Which parts of the calculation must run once, at each
trial voltage, or at each time step? Start with a measured voltage at 50 °C.

## Run the experiment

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

**V(out) ≈ 0.640 V at 0.8 ms**. At that time the input is on its 3.3 V plateau. The diode conducts, so the capacitor does not charge to the full input voltage.

![Lab 11 diagram of the simulation lifecycle.](../../../figures/solver-lab-11-entity-behavior-lifecycle-diagram.svg)

## Key ideas

The **entity** stores the component definition. A **behavior** supplies the equations needed for a
particular simulation. The simulation owns shared state, including the voltage solution and the
matrix.

| Stage | What happens here |
| --- | --- |
| Create and bind | `CreateBehaviors` selects implementations. A binding context resolves node names and shared state. |
| Temperature | Device models evaluate temperature-dependent parameters. Here `.TEMP 50` selects the circuit temperature. |
| Bias and iteration | A device's `Load` method adds its terms to the current linear system. The diode slope changes as the trial voltage changes. |
| Time integration | Capacitor charge history contributes to the current equations. A rejected candidate can be retried. |
| Export | Read voltages when the simulation reports an output point. |

### Implement one current law

The example below builds a separate DC circuit with a nonlinear resistor. Its current is `i = g1 v +
g3 v³`. At each trial voltage, compute the slope `g1 + 3 g3 v²` and the current intercept `i − slope
× v`.

The constructor maps two terminals to the four matrix locations and two right-hand-side locations.
`ElementSet` keeps those locations available between iterations. It is the numerical values that
must be recomputed in `Load`.

## Reading the simulation lifecycle

Follow one component through binding and then repeated loads. The cubic resistor is a smaller DC
example. It has no junction capacitance or diode temperature law.

![Lab 11 plot of the simulation lifecycle.](../../../figures/solver-lab-11-entity-behavior-lifecycle-plot.svg)

## Try one change

Double C1 and compare an early point on the rising edge with the value at 0.8 ms. Expect a larger
difference near the edge. For the cubic resistor, verify the current-balance residual printed below.

## Run the C# example

This complete example implements DC biasing only. The 2 V supply drives a 100 Ω resistor in series
with the cubic device. Check `(2 − v)/100 ≈ 0.005 v + 0.010 v³`.

Expect about 0.879615 V and a residual close to zero amperes.

```csharp
using SpiceSharp;
using SpiceSharp.Algebra;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.Simulations;

var ckt = new Circuit(
    new VoltageSource("V1", "in", "0", 2.0),
    new Resistor("R1", "in", "out", 100.0),
    new CubicResistor("RCUB", "out", "0", 0.005, 0.010));

var op = new OP("op");
var output = new RealVoltageExport(op, "out");
foreach (int _ in op.Run(ckt, Simulation.Exports))
{
    double v = output.Value;
    double residual = (2.0 - v) / 100 - 0.005 * v - 0.010 * v * v * v;
    System.Console.WriteLine($"V(out) = {v:F6} V, residual = {residual:E2} A");
}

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
            double ieq = i - geq * v; // Tangent intercept
            _elements.Add(geq, -geq, -geq, geq, -ieq, ieq);
        }
    }
}
```

[Simulation behaviors](../behaviors.md) · [Component extensions](../models.md#custom-component-extension-points) · [Lab 17](solver-lab-17-custom-audio-component-junior-guide.md) · [Lab 6](solver-lab-06-pnjlim-convergence-junior-guide.md) · [Lab 9](solver-lab-09-adaptive-lte-timesteps-junior-guide.md) · [Lab 8](solver-lab-08-ac-complex-matrix-junior-guide.md) · [Lab 15](solver-lab-15-live-adaptive-tran-junior-guide.md)
