# .CONNECT Statement

Suppose one part of a netlist calls a connection `TOP` and another calls
it `BOTTOM`. Use `.CONNECT TOP BOTTOM` to join them while keeping both
names available for voltage measurements.

```spice
.CONNECT node1 node2
```

Place `.CONNECT` at the top level. Inside a [subcircuit](subckt.md) the
reader can accept the statement without creating the connection. Use a
shared node name or an explicit zero-volt source there.

The reader requires exactly two nodes. It inserts an ideal zero-volt
[voltage source](voltage-source.md) between them. The solver enforces
equal voltage at the two terminals.

## Example

```spice
Join two halves of a divider
V1 IN 0 9
R1 IN TOP 1k
.CONNECT TOP BOTTOM
R2 BOTTOM 0 2k
.OP
.SAVE V(TOP) V(BOTTOM) V(TOP,BOTTOM)
.END
```

The path from `IN` to ground has 3 kΩ in total. The 9 V supply therefore
drives 3 mA through both resistors. The three [.SAVE](save.md) signals
give a quick check of the connection.

| Signal | What it measures | Expected reading |
|---|---|---|
| `V(TOP)` | Voltage after the 3 V drop across `R1` | 6 V |
| `V(BOTTOM)` | Voltage across `R2` | 6 V |
| `V(TOP,BOTTOM)` | Difference between the joined nodes | 0 V |

## Choosing a connection

- When you control both component lines, using a common node name is
  sufficient. It also avoids adding a voltage source to the circuit.
- To measure current, replace the `.CONNECT` line with `Vsense TOP BOTTOM 0`
  and add `I(Vsense)` to [`.SAVE`](save.md). Here the reading is +3 mA
  from `TOP` to `BOTTOM`.
- To make a supply name visible inside several subcircuits, see
  [`.GLOBAL`](global.md).

Avoid placing the connector across another ideal voltage source or in a
loop of ideal shorts. The branch currents can become indeterminate.
