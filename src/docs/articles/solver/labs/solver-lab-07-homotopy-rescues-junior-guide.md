# Solver lab 7 · How a latch chooses a state

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-07-homotopy-rescues.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [← Lab 6](solver-lab-06-pnjlim-convergence-junior-guide.md) · [Lab 8 →](solver-lab-08-ac-complex-matrix-junior-guide.md)

Two inverters feed each other. Either output can be high while the other is low. Use initial
voltages to pick one state, then reverse them and check whether the latch holds the other.

## Run the experiment

```spice
Solver Lab 07 - Symmetric 4-MOSFET CMOS SRAM Latch Steered Into HIGH State
VDD vdd 0 5
MP1 q  qb vdd vdd PMOS_LATCH L=1u W=4u
MN1 q  qb 0   0   NMOS_LATCH L=1u W=2u
MP2 qb q  vdd vdd PMOS_LATCH L=1u W=4u
MN2 qb q  0   0   NMOS_LATCH L=1u W=2u
.MODEL PMOS_LATCH PMOS(VTO=-0.8 KP=60u LAMBDA=0.02)
.MODEL NMOS_LATCH NMOS(VTO=0.8  KP=120u LAMBDA=0.02)
.IC V(q)=5 V(qb)=0
.TRAN 1u 20u
.MEAS TRAN v_q  FIND V(q)  AT=20u
.MEAS TRAN v_qb FIND V(qb) AT=20u
.END
```

At 20 µs, **V(q) ≈ 5 V** and **V(qb) ≈ 0 V**. Reverse the two initial values to read approximately 0
V and 5 V. Values a few nanovolts from the rails are normal here.

![Lab 7 diagram of the latch states.](../../../figures/solver-lab-07-homotopy-rescues-diagram.svg)

## Key ideas

Each CMOS inverter has a p-channel path to the supply and an n-channel path to ground. A high
voltage on q turns on the n-channel device driving qb. The low qb then turns on the p-channel device
driving q. This feedback reinforces the initial state.

### Three different startup tools

| Tool | Purpose | Effect on the final equations |
| --- | --- | --- |
| [`.IC`](../../ic.md) here | Choose initial voltages for a transient | Without `UIC`, apply those voltages during startup and release them for the transient |
| [`.NODESET`](../../nodeset.md) | Suggest node voltages for the DC solve | Remove the temporary guidance and check the resulting operating point |
| Continuation, also called homotopy | Approach a difficult operating point through a sequence of easier solves | Restore the intended circuit at the end |

With source stepping, the solver gradually increases independent source strength. Conductance
stepping temporarily modifies conductances and reduces that aid toward the target. Each solution
provides a starting point for the next. See [the biasing
loop](../analyses.md#core-biasing-algorithm) and [convergence
aids](https://qucs.sourceforge.net/tech/node29.html).

A perfectly symmetric DC calculation can reach a balanced intermediate state. Solving the DC
equations does not establish that the state is stable under disturbances.

## Reading the latch states

The diagram uses a landscape to distinguish the two stable states and the balanced state. It
illustrates how feedback reinforces either state. Treat the continuation trace as a
separate convergence exercise.

![Lab 7 plot of the latch states.](../../../figures/solver-lab-07-homotopy-rescues-plot.svg)

## Try one change

Delete `.IC` and inspect both outputs. Compare that run with deliberately asymmetric initial
voltages. Neither this symmetric model nor an exact DC solution predicts the power-on state of a
physical memory cell.

## Run the C# example

The two runs differ only in their startup voltages. Check both measured nodes after each run.

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;

string MakeLatch(int qInit, int qbInit) => $@"CMOS Latch Q={qInit}
VDD vdd 0 5
MP1 q  qb vdd vdd PMOS_LATCH L=1u W=4u
MN1 q  qb 0   0   NMOS_LATCH L=1u W=2u
MP2 qb q  vdd vdd PMOS_LATCH L=1u W=4u
MN2 qb q  0   0   NMOS_LATCH L=1u W=2u
.MODEL PMOS_LATCH PMOS(VTO=-0.8 KP=60u LAMBDA=0.02)
.MODEL NMOS_LATCH NMOS(VTO=0.8  KP=120u LAMBDA=0.02)
.IC V(q)={qInit} V(qb)={qbInit}
.TRAN 1u 20u
.MEAS TRAN v_q  FIND V(q)  AT=20u
.MEAS TRAN v_qb FIND V(qb) AT=20u
.END";

foreach (var (q0, qb0) in new[] { (5, 0), (0, 5) })
{
    var res = SpiceCompiler.CompileText(MakeLatch(q0, qb0));
    if (!res.Success)
        throw new InvalidOperationException(string.Join(Environment.NewLine, res.Diagnostics));

    foreach (var sim in res.Model.Simulations)
        sim.Execute(res.Model.Circuit);

    foreach (var group in res.Model.Measurements.Values)
        foreach (var measurement in group)
            if (!measurement.Success)
                throw new InvalidOperationException(measurement.Name);

    Console.WriteLine($"Init ({q0}V,{qb0}V) -> Held at 20us: Q={res.Model.Measurements["v_q"][0].Value:F2} V, Qb={res.Model.Measurements["v_qb"][0].Value:F2} V");
}
```

[Analysis algorithms](../analyses.md) · [Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md) · [Lab 1](solver-lab-01-mna-stamps-junior-guide.md) · [Lab 13](solver-lab-13-parser-compiler-pipeline-junior-guide.md) · [Lab 12](solver-lab-12-behavioral-autodiff-junior-guide.md)
