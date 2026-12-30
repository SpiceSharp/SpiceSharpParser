# G — Voltage-Controlled Current Source (VCCS)

A `G` source converts voltage to current. Read `G1 OUT 0 IN 0 1m`
from left to right. The output current flows from `OUT` to ground for a
positive input `V(IN,0)`. The final `1m` means 1 mA per volt. This gain
is called **transconductance** and is measured in siemens.

## Examples

`G1` draws 1 mA from `OUT` to ground. The return current flows through
`R1` from ground to `OUT`, so `V(OUT)` is −1 V. Swap the output nodes
of `G1` for +1 V.

```spice
Transconductance and load polarity
V1 IN 0 1
G1 OUT 0 IN 0 1m
R1 OUT 0 1k
.OP
.SAVE V(OUT)
.END
```

## Syntax

### Linear

```
G<name> <out+> <out-> <ctrl+> <ctrl-> <transconductance>
```

Positive output current flows from `out+` to `out-`. To multiply the
linear gain, use an expression such as `G1 OUT 0 IN 0 {1m*2}`. Appending
`M=` to a linear source can leave it out of the generated circuit.

| Parameter | Description |
|-----------|-------------|
| `out+`, `out-` | Output nodes |
| `ctrl+`, `ctrl-` | Controlling voltage nodes |
| `transconductance` | Gain in siemens ($I_{\text{out}} = g_m V_{\text{ctrl}}$) |
| `M=m` | Transfer-function multiplier for the Laplace form |

### Polynomial

Supply one pair of control nodes per input. For a single input,
`POLY(1)` takes the constant, linear and quadratic coefficients in that
order, followed by any higher powers.

```
G<name> <out+> <out-> POLY(<dimension>) <ctrl_nodes...> <coefficients...>
```

### Behavioral

```
G<name> <out+> <out-> VALUE={<expression>}
G<name> <out+> <out-> TABLE {<expression>} = (<x1>,<y1>) (<x2>,<y2>) ...
```

### Laplace

```
G<name> <out+> <out-> LAPLACE {<input>} = {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
G<name> <out+> <out-> LAPLACE {<input>} {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
G<name> <out+> <out-> LAPLACE = {<input>} {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
```

`<input>` is `V(node)` or `V(node1,node2)`. `<transfer>` is a rational polynomial in `s`. It maps the controlling voltage to output current, so its units are transconductance.

Examples:

```spice
* First-order transconductance low-pass
.PARAM gm=1m
.PARAM fc=1k
.PARAM wc={2*PI*fc}
GLOW OUT 0 LAPLACE {V(IN)} = {gm*wc/(s+wc)}

* Differential input
GDIFF DIFF 0 LAPLACE {V(INP,INN)} = {gm/(1+s*1u)}
```

Use these rules when writing a transfer function.

- The source-level `G ... LAPLACE` form takes `V(node)` or `V(node1,node2)` as its input.
- `F` and `H` LAPLACE forms use current input and are documented separately.
- Function-style `VALUE={LAPLACE(...)}` and `B ... I={LAPLACE(...)}` forms accept scalar input expressions and may create internal helper sources.
- Explicit internal-state options are not supported yet.
- Transfers must be proper, finite rational polynomials in `s` with non-singular DC gain.

For Laplace sources, the reader multiplies the numerator by the finite
value of `M`, which can be positive, negative or zero. Use either `TD=` or
`DELAY=` to specify a finite, non-negative delay in seconds.

For the transfer-function math, current-source sign convention, frequency response, and phase examples, see [LAPLACE Transfer Sources](laplace.md).

### More source forms

These are alternative source lines. Choose one and connect a load at its output.

```spice
* Linear VCCS: 0.1 S transconductance
G1 OUT 0 IN 0 0.1

* Behavioral
G2 OUT 0 VALUE={V(IN)*0.01}

* Table lookup with current values in amperes
GT OUT 0 TABLE {V(IN)} = (0,0) (1,1m) (2,1.5m)

* Laplace
G3 OUT 0 LAPLACE {V(IN)} = {1m/(1+s*1u)}

* Laplace with multiplier and delay
G3D OUTD 0 LAPLACE {V(IN)} = {1m/(1+s*1u)} M=2 DELAY=1n

* Laplace with zero multiplier
G3OFF OUTOFF 0 LAPLACE {V(IN)} = {1m/(1+s*1u)} M=0

* Equivalent supported spellings
G4 OUT 0 LAPLACE {V(IN)} {1m/(1+s*1u)}
G5 OUT 0 LAPLACE = {V(IN)} {1m/(1+s*1u)}
```

<a id="mna-view"></a>

## How control voltage sets the output current

[Modified nodal analysis](solver/mna.md) (MNA) includes the controlled current directly
in each output node's current balance. No extra current variable is needed.

For a linear source the relationship is

$$
I(out+ \to out-) = g_m(V(ctrl+) - V(ctrl-))
$$

The matrix entries connect the output rows to the control-voltage columns.

Laplace `G` sources keep the same current-output MNA shape, but the effective
transconductance is frequency-shaped or time-domain dynamic.

See [How SpiceSharp Solves Circuits](solver/device-stamps.md#g-voltage-controlled-current-source)
for the matrix entries.
