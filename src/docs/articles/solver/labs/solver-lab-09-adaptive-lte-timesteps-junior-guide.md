# Solver lab 9 · When a transient solver takes a smaller step

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-09-adaptive-lte-timesteps.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [← Lab 8](solver-lab-08-ac-complex-matrix-junior-guide.md) · [Lab 10 →](solver-lab-10-charge-flux-conservation-junior-guide.md)

A short 5 V pulse charges a capacitor. The pulse is only a little longer than the RC time constant.
Predict whether the output can reach 5 V before the input falls.

## Run the experiment

```spice
Solver Lab 09 - Narrow Pulse Captured by Adaptive Breakpoints and LTE
V1 in  0   PULSE(0 5 2m 20u 20u 0.6m 10m)
R1 in  out 1k
C1 out 0   0.42u
.TRAN 50u 6m
.MEAS TRAN v_peak MAX V(out)
.END
```

**V(out) peaks near 3.84 V**. The time constant is 1 kΩ × 0.42 µF = 420 µs. A rectangular step held for 600 µs would reach `5 × (1 − exp(−600/420)) ≈ 3.80 V`. The finite rise and fall add charging time.

![Lab 9 diagram of the timestep history.](../../../figures/solver-lab-09-adaptive-lte-timesteps-diagram.svg)

## Key ideas

The first number in `.TRAN 50u 6m` gives the initial step setting for this adaptive analysis. The
solver can use other intervals. Three mechanisms affect where results appear.

1. **Breakpoints** indicate known waveform events. Here the leading edge starts at 2 ms and ends at 2.02 ms.
2. **Convergence** asks whether the circuit equations at the proposed time have a sufficiently accurate solution. A nonlinear circuit can require several Newton iterations.
3. **Local truncation error (LTE)** estimates the integration error in that step. A converged candidate can still fail the error check. The solver can retry from the last accepted state with a smaller interval.

For a capacitor with a constant C, a trapezoidal update gives `i_new = (2C/h)(v_new − v_old) −
i_old` for step size h. A change in h changes both the coefficient in the matrix and the history
contribution. A failed trial must not replace the accepted history.

## Reading the timestep history

Distinguish accepted points from trial points. The lab's example of a missed pulse removes
breakpoint information deliberately. A built-in pulse source supplies that information.

![Lab 9 plot of the timestep history.](../../../figures/solver-lab-09-adaptive-lte-timesteps-plot.svg)

## Try one change

Try `.TRAN 50u 6m 0 2u`. Compare the peak with the original result. A larger point count is useful
only if it resolves a feature you need or improves agreement as the bound decreases.

## Run the C# example

The direct SpiceSharp example reports both accepted and rejected steps. The counts depend on solver
settings and implementation. Use the peak voltage for the physical comparison.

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

[Transient analysis](../transient.md) · [Time steps](../timesteps.md) · [Lab 14](solver-lab-14-bdf2-l-stability-junior-guide.md) · [Lab 12](solver-lab-12-behavioral-autodiff-junior-guide.md) · [Lab 15](solver-lab-15-live-adaptive-tran-junior-guide.md)
