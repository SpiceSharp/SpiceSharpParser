# E — Voltage-Controlled Voltage Source (VCVS)

An `E` source sets a voltage from another voltage. For example,
`E1 OUT 0 IN 0 2` puts twice the input voltage at `OUT`. The first pair
of nodes describes the output, the second pair describes the input, and
`2` is the voltage gain. A 0.5 V input produces 1 V.

## Examples

Use `TABLE` when the gain changes with the input. Each pair is an
input voltage followed by its output. The source draws a straight line
between adjacent points.

```spice
Piecewise-linear voltage transfer
V1 IN 0 0
E1 OUT 0 TABLE {V(IN)} = (0,0) (1,3.3) (2,5)
R1 OUT 0 1k
.DC V1 0 2 0.5
.SAVE V(OUT)
.END
```

The [DC sweep](dc.md) includes `V(IN) = 1.5 V`, halfway between the
last two inputs. The output is halfway between 3.3 V and 5 V, or
**4.15 V**. To compare with a constant gain, replace the `E1` line with
`E1 OUT 0 IN 0 2`. The same input now gives 3 V.

## Syntax

### Linear

```
E<name> <out+> <out-> <ctrl+> <ctrl-> <gain>
```

| Parameter | Description |
|-----------|-------------|
| `out+`, `out-` | Output nodes |
| `ctrl+`, `ctrl-` | Controlling voltage nodes |
| `gain` | Voltage gain ($V_{\text{out}} = \text{gain}\cdot V_{\text{ctrl}}$) |

### Polynomial

Supply one pair of control nodes per input. For a single input,
`POLY(1)` takes the constant, linear and quadratic coefficients in that
order, followed by any higher powers.

```
E<name> <out+> <out-> POLY(<dimension>) <ctrl_nodes...> <coefficients...>
```

### Behavioral

```
E<name> <out+> <out-> VALUE={<expression>}
E<name> <out+> <out-> TABLE {<expression>} = (<x1>,<y1>) (<x2>,<y2>) ...
```

### Laplace

```
E<name> <out+> <out-> LAPLACE {<input>} = {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
E<name> <out+> <out-> LAPLACE {<input>} {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
E<name> <out+> <out-> LAPLACE = {<input>} {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
```

`<input>` is `V(node)` or `V(node1,node2)`. `<transfer>` is a rational polynomial in `s`. Coefficients are evaluated from constants and `.PARAM` values, and are stored in ascending powers of `s`.

Examples:

```spice
* First-order low-pass, H(s)=1/(1+s*tau)
.PARAM tau=1u
ELOW OUT 0 LAPLACE {V(IN)} = {1/(1+s*tau)}

* Differential input, H(s)=wc/(s+wc)
.PARAM fc=1k
.PARAM wc={2*PI*fc}
EDIFF DIFF 0 LAPLACE {V(INP,INN)} = {wc/(s+wc)}
```

Use these rules when writing a transfer function.

- The source-level `E ... LAPLACE` form takes `V(node)` or `V(node1,node2)` as its input.
- `F` and `H` LAPLACE forms use current input and are documented separately.
- Function-style `VALUE={LAPLACE(...)}` and `B ... V={LAPLACE(...)}` forms accept scalar input expressions and may create internal helper sources.
- Explicit internal-state options are not supported yet.
- Transfers must be proper, finite rational polynomials in `s` with non-singular DC gain.

For Laplace sources, the reader multiplies the numerator by the finite
value of `M`, which can be positive, negative or zero. Use either `TD=` or
`DELAY=` to specify a finite, non-negative delay in seconds.

For the transfer-function math, DC gain, frequency response, and phase examples, see [LAPLACE Transfer Sources](laplace.md).

### More source forms

The lines below are alternatives. Choose one to avoid placing ideal
voltage sources in parallel.

```spice
* Linear VCVS with gain of 100
E1 OUT 0 IN 0 100

* Behavioral expression
E2 OUT 0 VALUE={V(IN)*100 + V(BIAS)}

* Polynomial
E3 OUT 0 POLY(1) IN 0 0 1 0.5

* Laplace low-pass
E5 OUT 0 LAPLACE {V(IN)} = {1/(1+s*1u)}

* Laplace with multiplier and delay
E5D OUTD 0 LAPLACE {V(IN)} = {1/(1+s*1u)} M=2 TD=1n

* Laplace with negative multiplier
E5INV OUTINV 0 LAPLACE {V(IN)} = {1/(1+s*1u)} M=-1

* Equivalent supported spellings
E6 OUT 0 LAPLACE {V(IN)} {1/(1+s*1u)}
E7 OUT 0 LAPLACE = {V(IN)} {1/(1+s*1u)}
```

<a id="mna-view"></a>

## Why a controlled voltage adds an unknown current

[Modified nodal analysis](solver/mna.md) (MNA) treats the output as a voltage source.
The solver determines the current needed to maintain the requested voltage.

For a linear source the relationship is

$$
V(out+) - V(out-) = A(V(ctrl+) - V(ctrl-))
$$

The solver adds three contributions.

- the branch current in each output node's current balance,
- a branch row that enforces the controlled voltage equation,
- control-voltage coefficients in that branch row.

Laplace `E` sources keep the same voltage-output MNA shape, but the gain is
frequency-shaped or time-domain dynamic.

See [How SpiceSharp Solves Circuits](solver/device-stamps.md#e-voltage-controlled-voltage-source)
for the matrix entries.
