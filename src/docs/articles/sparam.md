# .SPARAM Statement

`.SPARAM` evaluates an expression once when the reader processes the
statement. Every reference to the resulting parameter uses the stored
number. For example, use it when two resistors must
match even though their common resistance is chosen at random.

## Syntax

```text
.SPARAM <name>=<value> [<name2>=<value2> ...]
```

## Example

The four resistors below see the same 1 V. Compare their currents to
see which pair received the same resistance.

```spice
Two independent samples and one shared sample
V1 IN 0 1
.PARAM independent={1k+100*random()}
.SPARAM shared={1k+100*random()}
R1 IN 0 {independent}
R2 IN 0 {independent}
R3 IN 0 {shared}
R4 IN 0 {shared}
.OP
.SAVE @R1[i] @R2[i] @R3[i] @R4[i]
.END
```

Each [`@R1[i]`-style export](save.md) reads a resistor current in amperes.
The resistances range from 1 kΩ to 1.1 kΩ, so all four currents should be
between about 0.909 mA and 1 mA.

- `R1` and `R2` evaluate the [.PARAM](param.md) expression separately.
  Their currents will generally differ.
- `R3` and `R4` use the one number stored by `.SPARAM`. Their currents
  should match even when you repeat the example with a new random draw.

## Evaluation order

All inputs to a scalar expression must be available when the reader
evaluates it. For a value that should follow a changing
[.STEP](step.md) parameter, use a `.PARAM` expression.

<a id="mna-view"></a>

## How the selected values change conductance

In [modified nodal analysis](solver/mna.md) (MNA), each resistor contributes its own
conductance. The two resistors that share a value both contribute
`1/shared` between `IN` and ground.
