# Explore component values with sensitivity and grid search

Choose two resistors to get **2 V from a 5 V supply** while drawing
**at most 1.5 mA**. A [voltage divider](netlist-basics.md) lets you
try two ways to answer different parts of the problem.

- **Sensitivity.** If one resistor changes by 1%, how far does the
  output move? [`SensitivityAnalyzer`](../../SpiceSharpParser/Analysis/SensitivityAnalyzer.cs)
  changes one value at a time around the starting circuit.
- **Grid search.** Which pair works best?
  [`DesignSpaceExplorer`](../../SpiceSharpParser/Analysis/DesignSpaceExplorer.cs)
  tries each combination, rejects pairs that exceed the current limit
  and chooses the remaining pair closest to 2 V.

Both use named [`.MEAS` results](meas.md). Here `output` is the
voltage we want to match and `current` is the limit we must respect.

## Run the divider example

Follow the [console project setup](intro.md#installation), replace
`Program.cs` with this example and run `dotnet run`. The core
`SpiceSharp-Parser` package is sufficient.

```csharp
using System;
using SpiceSharpParser.Analysis;

const string netlist = """
    Voltage divider
    V1 in 0 5
    R1 in out 1k
    R2 out 0 1k
    .OP
    .SAVE V(out)
    .MEAS OP output MAX V(out)
    .MEAS OP current MAX I(V1)
    .END
    """;

var sensitivity = new SensitivityAnalyzer(netlist)
    .ComputeSensitivity("output", perturbationPct: 1.0);
if (double.IsNaN(sensitivity.NominalValue))
    throw new InvalidOperationException("The nominal output measurement failed.");

Console.WriteLine($"Nominal output = {sensitivity.NominalValue:F3} V");
foreach (var entry in sensitivity.RankedByImpact())
    Console.WriteLine($"{entry.Component} sensitivity = {entry.Sensitivity:F3}");

var search = new DesignSpaceExplorer(netlist)
    .AddParameter("R1", min: 1000, max: 3000, steps: 2)
    .AddParameter("R2", min: 1000, max: 3000, steps: 2)
    .AddObjective("output", target: 2.0)
    .AddConstraint("current", min: -0.0015, max: 0)
    .Explore();

Console.WriteLine($"{search.FeasibleCount}/{search.AllPoints.Count} feasible");
var best = search.Best;
if (best == null || !best.MeasurementValues.TryGetValue("output", out double voltage))
    throw new InvalidOperationException("No feasible point with an output measurement.");

Console.WriteLine($"R1 = {best.ComponentValues["R1"]} ohms, R2 = {best.ComponentValues["R2"]} ohms");
Console.WriteLine($"V(out) = {voltage:F3} V");
```

The program prints the nominal output, sensitivity ranking and best pair.

```text
Nominal output = 2.500 V
R1 sensitivity = -0.500
R2 sensitivity = 0.500
6/9 feasible
R1 = 3000 ohms, R2 = 2000 ohms
V(out) = 2.000 V
```

### Check the winning pair

The [operating point](op.md) gives one sample, so `MAX` returns that
sample. SPICE counts [source current](voltage-source.md#current-measurement)
entering the positive terminal as positive. When the source delivers
power, `I(V1)` is negative. That is why the code allows **−0.0015 to
0 amperes**.

Read the search results by row and column. Each cell gives the output
voltage, or the reason the pair was rejected.

| Upper `R1` | Lower `R2` = 1 kΩ | 2 kΩ | 3 kΩ |
| --- | ---: | ---: | ---: |
| 1 kΩ | Over limit | Over limit | 3.75 V |
| 2 kΩ | Over limit | 2.50 V | 3.00 V |
| 3 kΩ | 1.25 V | **2.00 V** | 2.50 V |

Six of the nine pairs meet the current limit. The winning pair draws
`5 V / (3 kΩ + 2 kΩ) = 1 mA`. The drop across the lower resistor is
`1 mA × 2 kΩ = 2 V`.

## Read the sensitivities

At the original 1 kΩ values, increasing `R1` by 1% lowers the output by
about 0.5%. Increasing `R2` by 1% raises it by about 0.5%.
`RankedByImpact()` sorts by absolute magnitude and preserves the sign.
Use `sensitivity.Sensitivities["R1"].SpecAtMinus` and `SpecAtPlus`
to inspect the actual voltages, approximately 2.5126 V and 2.4876 V.

The default perturbation is ±1%. For fraction `p = perturbationPct / 100`,
the normalized estimate is `(plus - minus) / (2 * p * nominal)`.
Use a small positive perturbation. If the nominal measurement or
component magnitude is at most `1e-15`, the implementation uses the
unnormalized slope when the component change exceeds `1e-15` in magnitude,
and zero otherwise.

The analyzer skips zero-valued components and omits entries if either
perturbed measurement fails. `ComputePartialDerivative` runs the full
analysis and returns the same sensitivity for one component, or `NaN`
if that component has no result.

## Choose the grid and interpret the score

- `steps` counts intervals. Two intervals give three values per resistor,
  so the example evaluates nine circuits. The default is ten intervals.
  Supply a positive integer. Spacing is logarithmic when `min > 0` and
  `max / min > 10`, and linear otherwise.
- Constraints include both endpoints. A missing constraint measurement
  makes the point infeasible. `Best` and `BestValues` are null when no
  point qualifies. With no parameters, the search returns no points.
- Among feasible points, the lowest score wins. Each objective contributes
  `weight * ((value - target) / target)^2`, with default weight 1. For
  targets of magnitude at most `1e-15`, the error is `value - target`.
  A missing objective adds `weight * 1e6`, so check that the winning point
  actually contains the requested measurements.

## Scope and troubleshooting

Both helpers reparse a complete netlist with a title and `.END` using
default parser and reader settings. Use ordinary resistor, inductor or
capacitor instance names and values in ohms, henries or farads.
The explorer records the requested values even if
`CircuitInspector.SetComponentValue` returns false for an unsupported
component. Check that the measurements change across `AllPoints`.

Each helper takes the first successful result for a measurement name.
To inspect every run in a [`.STEP` sweep](meas.md#interaction-with-step),
read the measurement groups directly. If a result is missing, run the base
netlist through [`SpiceCompiler`](intro.md#quick-example) and check its
diagnostics. The helpers can skip failed simulations without reporting
the cause. For explicit value lists or custom compiler settings, generate
each netlist with [`CircuitBuilder`](circuit-builder.md).
