# F — Current-Controlled Current Source (CCCS)

An `F` source copies a current and scales it by a gain. In
`F1 0 OUT Vsense 2`, the first two nodes set the positive output
direction, from ground to `OUT`. `Vsense` names the voltage source
whose current to measure, and `2` doubles that current.

## Examples

A 0 V source works like an ideal ammeter. Insert it in series with the
branch you want to measure so all the branch current passes through it.

```spice
Current gain of two
I1 0 CTRL 1m
Vsense CTRL 0 0
F1 0 OUT Vsense 2
R1 OUT 0 1k
.OP
.SAVE I(Vsense) V(OUT)
.END
```

The 0 V sense source carries 1 mA from `CTRL` to ground. `F1` delivers
2 mA from ground to `OUT`, giving +2 V across `R1`. Reversing the output
nodes of `F1` gives −2 V.

For the same DC gain with a low-pass response, replace `F1` with

```spice
F1 0 OUT LAPLACE {I(Vsense)} = {2/(1+s*1u)}
```

## Syntax

### Linear

```
F<name> <out+> <out-> <Vcontrol> <gain>
```

For a scaled linear gain, use an expression in the gain field, such as
`F1 OUT 0 Vsense {2*3}`. The linear form expects exactly four arguments.
Appending `M=` can leave the source out of the generated circuit.

| Parameter | Description |
|-----------|-------------|
| `out+`, `out-` | Output nodes (current flows from out+ to out-) |
| `Vcontrol` | Name of a voltage source sensing the control current |
| `gain` | Current gain ($I_{\text{out}} = \text{gain}\cdot I_{\text{ctrl}}$) |
| `M=m` | Transfer-function multiplier for the Laplace form |

### Polynomial

Supply one sensing source name per input. For a single input,
`POLY(1)` takes the constant, linear and quadratic coefficients in that
order, followed by any higher powers.

```
F<name> <out+> <out-> POLY(<dimension>) <Vcontrols...> <coefficients...>
```

### Laplace

```
F<name> <out+> <out-> LAPLACE {I(<Vcontrol>)} = {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
F<name> <out+> <out-> LAPLACE {I(<Vcontrol>)} {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
F<name> <out+> <out-> LAPLACE = {I(<Vcontrol>)} {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
```

## Notes

- The controlling current is positive from the first node of the named [voltage source](voltage-source.md) to its second node.
- For LAPLACE sources, the transfer must be a proper rational polynomial in `s` with finite DC gain. See [LAPLACE Transfer Sources](laplace.md).

<a id="mna-view"></a>

## How the output uses the sensed current

[Modified nodal analysis](solver/mna.md) (MNA) already solves for `I(Vsense)`. The solver
uses that value in the current balance at the two output nodes, so `F1`
needs no extra current variable.

```text
read I(Vsense)
compute output current = gain * I(Vsense)
stamp output current into node rows
```

See [How SpiceSharp Solves Circuits](solver/device-stamps.md#f-current-controlled-current-source)
for the matrix entries.
