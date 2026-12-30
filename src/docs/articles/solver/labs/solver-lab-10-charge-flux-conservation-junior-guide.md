# Solver lab 10 · Charge and flux in nonlinear components

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-10-charge-flux-conservation.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [← Lab 9](solver-lab-09-adaptive-lte-timesteps-junior-guide.md) · [Lab 11 →](solver-lab-11-entity-behavior-lifecycle-junior-guide.md)

A sine current has zero average over a period. Will the voltage across a nonlinear capacitor return
to its starting value? Track both the peak and the residual after five periods.

This netlist needs the [nonlinear passive models](../../nonlinear-passives.md). Install
`SpiceSharpParser.CustomComponents` and enable its reader mappings as in the C# example below.

## Run the experiment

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

The supplied run gives **v_peak ≈ 0.520 V** and **v_end ≈ 0.0042 V**. The small final value depends
on integration accuracy and leakage through Rbleed. The arithmetic for an isolated, exactly
integrated capacitor gives a useful benchmark.

![Lab 10 diagram of the charge history.](../../../figures/solver-lab-10-charge-flux-conservation-diagram.svg)

## Key ideas

The expression uses `x` for capacitor voltage in volts. With charge in microcoulombs,

```text
Q(v) = v + 0.35 v²
dQ/dv = 1 + 0.70 v   (µF)
```

During the first positive half-cycle the source supplies about `2 Ipk / (2πf) = 0.637 µC`. Ignoring
the bleed resistor, the positive solution of `v + 0.35 v² = 0.637` is about 0.536 V. The difference
from the numerical peak is a reason to check step size and tolerances.

### Why use charge as the stored quantity?

The continuous-time identity `i = dQ/dt = (dQ/dv) dv/dt` is valid. For a finite step, `Q(v₂) −
Q(v₁)` generally differs from `C(v₁)(v₂ − v₁)`. Successive differences of Q cancel at shared
endpoints. The latter approximation can accumulate drift if capacitance changes during a step.

For an inductor the corresponding quantities are flux linkage `Φ(i)` and voltage `dΦ/dt`. The
differential slope matters in both cases. This polynomial is a local example. Its slope becomes
negative for voltages below roughly −1.43 V.

## Reading the charge history

Look for the change in the cycle-end value. The comparison uses a deliberately coarse update to
expose drift. A small end voltage can coexist with appreciable error at the peak.

![Lab 10 plot of the charge history.](../../../figures/solver-lab-10-charge-flux-conservation-plot.svg)

## Try one change

Change the analysis to `.TRAN 10u 5m 0 1u`. Compare peak voltage and the residual separately. Keep
the final time at an integer number of periods. With the smaller maximum step, the peak moved to
about 0.539 V while the residual remained near 5 mV. Do not infer the order of convergence from just
two runs.

## Run the C# example

The C# version shows how to enable the charge model. It uses a different initial step setting and
reads only the residual.

Here the residual is about 6 mV. Match the time settings before comparing runs.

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

if (!res.Success)
    throw new InvalidOperationException(string.Join(Environment.NewLine, res.Diagnostics));

foreach (var sim in res.Model.Simulations)
    sim.Execute(res.Model.Circuit);

foreach (var group in res.Model.Measurements.Values)
    foreach (var measurement in group)
        if (!measurement.Success)
            throw new InvalidOperationException(measurement.Name);

Console.WriteLine($"After 5 full cycles, V(out) = {res.Model.Measurements["v_end"][0].Value:F5} V");
```

[Nonlinear state](../nonlinear-transient.md) · [Lab 8](solver-lab-08-ac-complex-matrix-junior-guide.md)
