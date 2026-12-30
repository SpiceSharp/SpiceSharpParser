# .MC Statement

How much could the output voltage change if a resistor has a ±5% tolerance?
Monte Carlo analysis (`.MC`) repeats a simulation with random variations
and records the minimum and maximum of one output in each run.

## Example

![A 6 V divider with two nominally equal 1 kΩ resistors. R1 varies by up to 5% while R2 stays fixed.](../figures/mc-schematic.svg)

```spice
Voltage divider with a 5 percent resistor tolerance
V1 IN 0 6
R1 IN OUT {rtop}
R2 OUT 0 1k
.PARAM rtop={1k*(0.95+0.1*random())}
.OPTIONS SEED=42
.OP
.MC 100 OP V(OUT) MAX
.SAVE V(OUT)
.END
```

The nominal resistance is 1 kΩ, giving 3 V at `OUT`. The expression
`0.95+0.1*random()` multiplies that resistance by a factor between 0.95
and 1.05. With the default uniform distribution, equal intervals within
this range are equally likely.

Expect **100 operating points** with output voltages between about
**2.93 V and 3.08 V**. The highest resistance gives the lowest voltage.
If every result is identical, check that a component actually uses the
random expression. The `.MC` line alone introduces no variation.

![Histogram of 100 trials with outputs from 2.927 to 3.075 V. Each bar counts results in a 20 mV interval.](../figures/mc-plot.svg)

Read the histogram from left to right. The first bar counts the eight
runs between 2.92 V and 2.94 V. The numbers above all eight bars add up
to 100. Try changing `SEED` to draw a new sample. The counts can change
even though the tolerance stays the same.

## Reading results

Execute all entries in `model.Simulations`. The reader provides
`model.MonteCarloResult.Min` and `.Max` keyed by simulation. Call
`model.MonteCarloResult.GetPlot(10)` to group the selected statistic into
a histogram. Each bin counts the runs whose values fall within one
interval. Identical values produce a single bin.

For [.OP](op.md), each run produces a single sample. Its minimum and
maximum are equal. `YMAX` would therefore give zero for every run. Use
`YMAX` to measure a range *within* a run, such as the peak-to-peak voltage
of a [transient](tran.md) waveform.

- `.MC` collects the requested output even if you omit [.SAVE](save.md).
- `.OPTIONS SEED=42` sets the random generator seed. The optional `SEED`
  on `.MC` records a value in `MonteCarloResult.Seed`. Use the options
  setting when you need to repeat a sequence.
- Each repetition includes all combinations of [.STEP](step.md) and
  [.TEMP](temp.md) values.

## Syntax

```text
.MC <runs> <analysis> <output> <function> [SEED=<integer>]
```

| Argument | Meaning |
|---|---|
| `runs` | Number of repetitions |
| `analysis` | Name of an analysis in the netlist, such as `OP` or `TRAN` |
| `output` | An export such as `V(OUT)` or a [.LET](let.md) expression name |
| `function` | `MAX` for the maximum, `MIN` for the minimum, or `YMAX` for the absolute difference between them |

<a id="mna-view"></a>

## What changes between Monte Carlo runs

For each run, the solver uses `1/rtop` as the conductance between `IN`
and `OUT` in the [modified nodal analysis](solver/mna.md) (MNA) equations.
For model tolerances using `DEV` and `LOT`, see
[.DISTRIBUTION](distribution.md).

---

**[Intermediate path · 6 of 6](../learning-paths.md#intermediate)** · [← CMOS inverter](mosfet.md) · [Intermediate challenge →](../learning-paths.md#intermediate-challenge)
