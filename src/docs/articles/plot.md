# .PLOT Statement

Use `.PLOT` to collect a series of (x, y) points for each signal you want
to graph. Read the series from `model.XyPlots` after the simulation and
pass them to your plotting library to draw the chart.

## Typical Usage

```spice
RC Step Response
V1 IN 0 PULSE(0 5 0 1n 1n 5m 10m)
R1 IN OUT 1k
C1 OUT 0 100n
.TRAN 1e-6 20e-3
.PLOT TRAN V(OUT) V(IN)
.END
```

Plot time in seconds on the horizontal axis and voltage on the vertical
axis. The two traces should look different.

- `V(IN)` jumps between 0 V and 5 V every 5 ms.
- `V(OUT)` rises and falls gradually as the capacitor charges and
  discharges. It reaches about 3.16 V after the first 100 µs.

Zoom in on the first 0.5 ms to see the charging curve. Over the full
20 ms the two traces nearly overlap.

## Syntax

```
.PLOT [<type>] [<expr1> <expr2> ...] [merge]
```

| Parameter | Description |
|-----------|-------------|
| `type` | Optional analysis filter: `DC`, `AC`, `TRAN`, `NOISE` |
| `expr` | Signal expressions to plot |
| `merge` | Optional keyword — combine all simulations into one plot |

With no expressions, the reader requests node voltages and component currents.
For [`.NOISE`](noise.md), the default series are output and input noise density.
The x-axis is time in seconds for transient plots, frequency in hertz for AC
and noise plots, and the first swept source value for DC plots.

## Examples

```spice
* Plot output voltage during transient
.PLOT TRAN V(OUT)

* Plot multiple signals during AC
.PLOT AC VM(OUT) VM(IN)

* Plot both noise densities
.PLOT NOISE

* Merge all sweep iterations into one plot
.PLOT TRAN V(OUT) merge
```

## Merge Behavior

By default, the reader creates a separate `XyPlot` for each matching simulation
and skips operating-point analyses. With `merge`, it combines the matching
simulations into one plot and labels each series with the simulation name.
This is useful for comparing [`.STEP`](step.md) runs.

## C# API

Save the example as `plot.cir` and run the console program with
`dotnet run -- plot.cir`. Execute the simulations before reading the series.
Each point has numeric `X` and `Y` properties for use with a plotting library.

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var compilation = SpiceCompiler.CompileFile(args[0]);
var model = compilation.Model
    ?? throw new InvalidOperationException(string.Join(Environment.NewLine, compilation.Diagnostics));
foreach (var simulation in model.Simulations)
{
    simulation.Execute(model.Circuit);
}

foreach (var plot in model.XyPlots)
{
    Console.WriteLine(plot.Name);
    foreach (var series in plot.Series)
    {
        Console.WriteLine($"  Series: {series.Name}, Points: {series.Points.Count}");
    }
}
```

<a id="mna-view"></a>

## Where the plotted values come from

The simulator solves the [modified nodal analysis](solver/mna.md) (MNA) equations before
recording each point. Adding `.PLOT` leaves the timestep and convergence
settings unchanged. For more points along a fast edge, reduce the maximum
step in [`.TRAN`](tran.md#syntax).

The plotted expressions use the same node voltages, branch currents and
device properties as [`.SAVE`](save.md) and [`.PRINT`](print.md).
