# .ST Statement

Use `.ST` to try several values of an existing component. For example,
you can change a resistor directly without replacing its value with a
named parameter.

## Example

```spice
Sweep the resistance of R1
V1 IN 0 1
R1 IN 0 100
.ST LIST @R1[resistance] 100 200 400
.OP
.SAVE I(R1)
.END
```

`@R1[resistance]` selects the resistance of `R1`. The list gives the
values in ohms. Each time the resistance doubles, the current halves.
Expect **10 mA, 5 mA and 2.5 mA** through `R1`. Multiple sweeps run
every combination of their values.

## Syntax

Put the sweep type **before the target**, including for `LIST`. In a
linear sweep, the final number is the increment. For logarithmic sweeps
it sets the number of steps per factor of ten (`DEC`) or two (`OCT`).

```text
.ST [LIN] <target> <start> <stop> <increment>
.ST DEC <target> <start> <stop> <points_per_decade>
.ST OCT <target> <start> <stop> <points_per_octave>
.ST LIST <target> <value1> <value2> ...
```

| Example | Target |
|---|---|
| `.ST gain 1 5 1` | Named parameter used as `{gain}` |
| `.ST LIST V1 1 2 3` | DC value of independent source `V1` |
| `.ST LIST @R1[resistance] 100 200 400` | Resistance of device `R1` |
| `.ST LIST DFAST(N) 1 1.5 2` | Emission coefficient of model `DFAST` |
| `.ST TEMP 30 100 1` | [Temperature](temp.md) in degrees Celsius |

For an explicit named parameter sweep, use [.STEP](step.md). For example,
`.STEP PARAM gain LIST 1 2 3` changes only the parameter even if a source
shares its name. The `.ST` form is `.ST LIST gain 1 2 3` and has no `PARAM`
keyword.

<a id="mna-view"></a>

## Which values the solver uses at each operating point

For each operating point, [modified nodal analysis](solver/mna.md) (MNA) uses the selected
conductance `1/R` in the equation for node `IN`.
