# .IF / .ELSEIF / .ELSE / .ENDIF Statements

Use `.IF` to choose which statements form the circuit before the
simulation starts. For example, a single parameter can select one
of three resistor values.

## Example

```spice
Choose the upper resistor in a voltage divider
.PARAM mode=2
V1 IN 0 6
.IF (mode == 1)
R1 IN OUT 1k
.ELSEIF (mode == 2)
R1 IN OUT 2k
.ELSE
R1 IN OUT 5k
.ENDIF
R2 OUT 0 1k
.OP
.SAVE V(OUT)
.END
```

Only one `R1` line survives branch selection. Try changing the first
`.PARAM` line and compiling again.

| `mode` | Selected branch | `R1` | Expected `V(OUT)` |
|---|---|---|---|
| 1 | `.IF` | 1 kΩ | 3 V |
| 2 (as written) | `.ELSEIF` | 2 kΩ | 2 V |
| Any other value | `.ELSE` | 5 kΩ | 1 V |

## Syntax

```text
.IF (<condition>)
  <statements>
.ELSEIF (<condition>)
  <statements>
.ELSE
  <statements>
.ENDIF
```

The first true branch wins. You can use several `.ELSEIF` branches, an
optional `.ELSE` fallback and nested `.IF` blocks. Close each block with
`.ENDIF`.

A condition is true when its numeric value is **at least 1**. Both `-1` and
`0.5` are false. To test for any nonzero value, write `.IF (flag != 0)`.
Use comparisons such as `==`, `!=`, `>`, `<`, `>=`, and `<=`. Combine them
with `&&` and `||`.

## When conditions are evaluated

- The parser resolves unconditional [.PARAM](param.md) definitions before
  selecting top-level branches. A parameter in an inactive branch has no
  effect.
- Within a [.SUBCKT](subckt.md), the reader evaluates the condition using
  the parameters of each expanded instance.
- The parser resolves [.INCLUDE](include.md) and [.LIB](lib.md) files
  before selecting branches. A file in an inactive branch must still be
  accessible.

<a id="mna-view"></a>

## Which components enter the equations

Only devices in the selected branch contribute to the modified nodal
analysis (MNA) equations. The solver keeps that selection for the run.
For a value that must change as a signal crosses a threshold, use the
[`if()` function](func.md#built-in-functions) in a
[behavioral source](behavioral-source.md).
