# .STEP Statement

Use `.STEP` to repeat an analysis for each value of a parameter, independent
source, model parameter, or temperature. Include an analysis such as
[.OP](op.md), [.DC](dc.md), [.AC](ac.md), or [.TRAN](tran.md) in the netlist.

## Example

Try three values of the lower resistor in a voltage divider. The name
`load` appears twice. `R2` uses its value, and `.STEP` supplies the list
of values to try.

![The input stays at 6 V and R1 at 1 kΩ. Only the lower resistor R2 changes.](../figures/step-schematic.svg)

```spice
Sweep the lower resistor in a voltage divider
V1 IN 0 6
R1 IN OUT 1k
R2 OUT 0 {load}
.STEP PARAM load LIST 1k 2k 5k
.OP
.SAVE V(OUT)
.PRINT OP V(OUT)
.END
```

Each run solves the divider once. A separate [.PARAM](param.md) definition
is optional because the sweep supplies `load` directly.

| `load` | Fraction of the 6 V input across `R2` | `V(OUT)` |
|---|---|---|
| 1 kΩ | 1 / (1 + 1) | 3 V |
| 2 kΩ | 2 / (1 + 2) | 4 V |
| 5 kΩ | 5 / (1 + 5) | 5 V |

![Three simulated operating points. Loads of 1, 2 and 5 kΩ produce 3, 4 and 5 V respectively.](../figures/step-plot.svg)

Each bar represents a separate run. For an example with a whole
frequency curve per run, see the [two-filter comparison](intro.md#parameter-sweeps-step).

## Combine sweeps

To repeat the divider test at two supply voltages, add
`.STEP V1 LIST 3 6`. The reader creates six simulations, one for each
combination of resistance and voltage.

## Sweep analysis limits

You can use swept parameters in [.TRAN](tran.md) time settings,
[.AC](ac.md) and [.NOISE](noise.md) frequency ranges and point counts,
and [.DC](dc.md) sweep limits and increments. The reader evaluates these
expressions for each combination of parameter values and temperature.

```spice
.PARAM tfin=3m
.STEP PARAM tfin LIST 1m 2m
.TRAN 1u {tfin}
```

The two transient runs stop at 1 ms and 2 ms. Removing `.STEP` restores
the 3 ms default.

## Read each run

In C#, execute every entry in `model.Simulations` and inspect
`model.Prints` for the [.PRINT](print.md) tables. To read saved signals
as the simulation runs, [select each run's own exports](intro.md#parameter-sweeps-step).
A single simulation can itself contain many points, for example a full
frequency sweep in an AC analysis.

For a complete C# program, see the [two-capacitor sweep](../../../PROJECT_GUIDE.md#quick-example).
To rank component combinations against a target and a current limit, see
[design exploration](design-exploration.md).

## Syntax

Choose `LIST` for specific values, `LIN` for equal increments, or `DEC`
and `OCT` for equal ratios. A decade spans a factor of ten and an octave
a factor of two. Use positive start and stop values for logarithmic sweeps.

For a named parameter, put the sweep type **after the parameter name**.

```text
.STEP PARAM <name> [LIN] <start> <stop> <increment>
.STEP PARAM <name> DEC <start> <stop> <points_per_decade>
.STEP PARAM <name> OCT <start> <stop> <points_per_octave>
.STEP PARAM <name> LIST <value1> <value2> ...
```

For an independent source, `TEMP`, or a model parameter, put `LIN`, `DEC`, or
`OCT` **before the target**. Keep `LIST` after the target. For a model,
the target contains both the model type and `model_name(parameter)`.

```text
.STEP [LIN] <target> <start> <stop> <increment>
.STEP DEC <target> <start> <stop> <points_per_decade>
.STEP OCT <target> <start> <stop> <points_per_octave>
.STEP <target> LIST <value1> <value2> ...
```

| Example | What changes |
|---|---|
| `.STEP PARAM load DEC 100 10k 5` | `{load}` in expressions, with five steps per decade |
| `.STEP V1 1 5 0.5` | DC value of voltage source `V1`, in 0.5 V increments |
| `.STEP TEMP -40 80 20` | [Temperature](temp.md) in degrees Celsius |
| `.STEP D DFAST(N) LIST 1 1.5 2` | Emission coefficient `N` of diode model `DFAST` |

Use `PARAM` to target only the named parameter when a source has the same
name. For example, `.STEP PARAM V1 LIST 1 2` changes the value used by
`{V1}` and leaves the voltage source `V1` unchanged.

See [.ST](st.md) for a shorter form that puts `LIST` before the target.

<a id="mna-view"></a>

## What changes between sweep runs

Each run uses the ordinary equations for its devices. In this example the
conductance from `OUT` to ground is `1/load`. Changing it alters the
diagonal entry for `OUT` in the [modified nodal analysis](solver/mna.md) (MNA) matrix.

---

**[Intermediate path · 2 of 6](../learning-paths.md#intermediate)** · [← Parameters](param.md) · [Reuse a subcircuit →](subckt.md)
