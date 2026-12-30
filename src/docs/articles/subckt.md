# .SUBCKT Statement

Define a circuit once between `.SUBCKT` and `.ENDS`. Each
[X line](subcircuit-instance.md) creates a copy, called an *instance*,
and connects its pins to the surrounding circuit.

## Example

The divider has three pins. `P` is the top, `TAP` is the midpoint and
`N` is the bottom. Connect two copies to the same supply and give one
a different lower resistor.

```spice
Compare two voltage dividers
.SUBCKT divider P TAP N PARAMS: top=1k bottom=1k
R1 P TAP {top}
R2 TAP N {bottom}
.ENDS divider

V1 IN 0 6
X1 IN A 0 divider
X2 IN B 0 divider bottom=2k
.OP
.SAVE V(A) V(B)
.END
```

Read the three nodes after each `X` name in the order `P TAP N`.

| Instance | `P` | `TAP` | `N` | Lower resistor | Tap voltage |
|---|---|---|---|---|---|
| `X1` | `IN` | `A` | `0` | 1 kΩ (default) | 3 V |
| `X2` | `IN` | `B` | `0` | 2 kΩ (override) | 4 V |

Each copy has its own `R1` and `R2`. Changing `bottom` on `X2` leaves
`X1` unchanged. Swapping the first and last nodes of `X2` would reverse
the divider and give 2 V at `B`. Pin **order** determines the connections.

## Syntax

```text
.SUBCKT <name> <pin1> [<pin2> ...] [PARAMS: <p1>=<v1> ...]
<circuit statements>
.ENDS [<name>]
```

List the external pins first, followed by any parameter defaults.
Use the same pin order on every `X` line. The `PARAMS:` keyword is
optional when defaults are written as assignments.

## Nested subcircuits

A subcircuit can contain both a local definition and instances of that
definition. In this example, `element` is local to `pair`.

```spice
.SUBCKT pair P N
.SUBCKT element A B
R1 A B 1k
.ENDS element
X1 P MID element
X2 MID N element
.ENDS pair
```

Each `pair` connects two 1 kΩ resistors in series. Its internal node `MID`
is separate from every other instance's `MID`. Node `0` is shared.
Use [.GLOBAL](global.md) for other nodes that should be common to all
instances, such as a supply rail.

<a id="mna-view"></a>

## When a definition adds circuit equations

A definition alone adds no equations to the [modified nodal analysis](solver/mna.md)
(MNA) system. Each instance connects its internal devices to the specified
pins. The two dividers share the supply and ground, and the solver
calculates a separate voltage for each tap.

For definitions stored in a separate file, see [.INCLUDE](include.md)
or [Programmatic Subcircuit Libraries](subcircuit-library.md).

---

**[Intermediate path · 3 of 6](../learning-paths.md#intermediate)** · [← Compare loads](step.md) · [Diode curve →](diode.md)
