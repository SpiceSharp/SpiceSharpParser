# .LET Statement

Use `.LET` to calculate a result such as gain or power at every sample.
Give the calculation a name, then request that name in
[.SAVE](save.md), [.PRINT](print.md), [.PLOT](plot.md), or [.MC](mc.md).

## Syntax

```text
.LET <name> {<expression>}
.LET <name> "<expression>"
```

Supply one name and one braced or quoted expression per statement.
Separate them with whitespace and omit the equals sign.

## Example

```spice
Gain and load power at the operating point
V1 IN 0 6
R1 IN OUT 1k
R2 OUT 0 2k
.LET gain {V(OUT)/V(IN)}
.LET power {V(OUT)*I(R2)}
.OP
.SAVE V(OUT) gain power
.END
```

Read the three outputs in the order listed on `.SAVE`.

| Output | How to check it | Expected value |
|---|---|---|
| `V(OUT)` | The 2 kΩ load gets two thirds of the 6 V input. | 4 V |
| `gain` | Divide the output voltage by the input voltage. | 0.6667 |
| `power` | Multiply 4 V by the 2 mA flowing from `OUT` to ground. | 0.008 W (8 mW) |

Use the bare names `gain` and `power`. Writing `V(gain)` would ask for
the voltage at a node named `gain`. The gain expression assumes the
input voltage is nonzero.

## Choosing a directive

- Use [.PARAM](param.md) to supply expressions for circuit values.
- Use [.SPARAM](sparam.md) to evaluate a value once and reuse it.
- Use `.LET` for an output calculated from the solution at each sample.

<a id="mna-view"></a>

## When the expression reads the solution

[Modified nodal analysis](solver/mna.md) (MNA) supplies the node voltages. The reader
uses those voltages and the resistor current to calculate gain and
power after the solve, without adding any circuit equations.
