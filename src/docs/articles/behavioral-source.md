# B — Arbitrary Behavioral Source

Use a `B` source to calculate an output from a formula. For example,
`B1 HALF 0 V={V(IN)*0.5}` sets `HALF` to half the voltage at `IN`.
Use `V=` to set the voltage across the two nodes or `I=` to drive
current from the first node to the second.

## Syntax

Names starting with `BVDelay` select the [delayed voltage source](voltage-delay.md).
Use a different `B` name for an expression.

```
B<name> <node+> <node-> V={<expression>}
B<name> <node+> <node-> I={<expression>}
```

| Parameter | Description |
|-----------|-------------|
| `node+`, `node-` | Terminal nodes |
| `V={expr}` | Behavioral voltage source |
| `I={expr}` | Behavioral current source |

## Examples

This circuit sweeps the input from −2 V to +2 V. The first source halves
the input voltage. The second delivers 1 mA per volt of input into a
1 kΩ load, so `V(COPY)` follows the input. Reversing the terminals of
`B2` reverses the sign of `V(COPY)`.

```spice
Behavioral voltage and current outputs
VIN IN 0 0
B1 HALF 0 V={V(IN)*0.5}
B2 0 COPY I={V(IN)*1m}
RLOAD COPY 0 1k
.DC VIN -2 2 1
.SAVE V(IN) V(HALF) V(COPY)
.END
```

Check three points in the [DC sweep](dc.md). The last column follows
from multiplying the current delivered to `COPY` by 1 kΩ.

| `V(IN)` | `V(HALF)` | Current from `0` to `COPY` | `V(COPY)` |
| ---: | ---: | ---: | ---: |
| −2 V | −1 V | −2 mA | −2 V |
| 0 V | 0 V | 0 mA | 0 V |
| 2 V | 1 V | 2 mA | 2 V |

The lines below are independent examples. Choose one output source at a
time, supply its input nodes, and define `.PARAM tau=1u` for examples
that use `tau`. The `white` example requires LTspice mode.

```spice
* Voltage source: half the input
B1 OUT 0 V={V(IN)*0.5}

* Current source: proportional to voltage
B2 OUT 0 I={V(CTRL)*1m}

* Full-wave rectifier
B3 OUT 0 V={abs(V(IN))}

* Conditional (comparator)
B4 OUT 0 V={if(V(IN)>2.5, 5, 0)}

* Multiplier
B5 OUT 0 V={V(A)*V(B)}

* Laplace low-pass voltage output
B6 OUT 0 V={LAPLACE(V(IN), 1/(1+s*tau))}

* Mixed expression with an internal Laplace helper
B7 OUT 0 V={1 + 2*LAPLACE(V(IN), 1/(1+s))}

* Laplace call-local multiplier and delay
B8 OUT 0 V={LAPLACE(2*V(IN), 1/(1+s*tau), M=2, TD=1n)}

* LTspice-compatible deterministic noise-like waveform
B9 OUT 0 V={white(time*100k)}
```

## Expressions

The expression can use:

- Node voltages: `V(node)`, `V(node1, node2)`
- Branch currents: `I(Vsource)`
- Mathematical functions: `abs()`, `sqrt()`, `exp()`, `log()`, `sin()`, `cos()`, `if()`, `min()`, `max()`, etc.
- Arithmetic operators: `+`, `-`, `*`, `/`, `**` (power)
- Parameters defined with `.PARAM`

Default expressions follow SPICE3f5 and accept `^` or `**` for exponentiation.
With `CompatibilityOptions.PSpice`, unary `~` is boolean NOT, `^` becomes
boolean XOR, and `**` remains exponentiation; the boolean precedence order is
`&`, then `^`, then `|`. With `CompatibilityOptions.LTspice`, expressions also
accept unary `~` as a boolean-NOT alias and `xor(a,b)` as two-argument boolean
XOR, while `^` remains an exponent operator. LTspice mode also supports
`rand(x)`, `random(x)`, and `white(x)` in behavioral expressions:

- `rand(x)` holds a deterministic value in `[0, 1)` for each integer interval.
- `random(x)` uses the same values with LTspice's delayed cubic transition envelope.
- `white(x)` uses a full-interval cubic transition and is centered in `[-0.5, 0.5)`.

The argument is commonly a scaled `time`, such as `white(time*100k)`. These
functions are stateless functions of their argument, so solver retries and
timestep choices do not consume a random stream. SpiceSharpParser preserves the
LTspice ranges and interpolation shapes but uses its own deterministic hash; the
exact pseudorandom sequence is not numerically identical to LTspice. The existing
zero-argument `random()` parser extension remains available and continues to use
the configured simulation randomizer.

## Supported ABM Forms

SpiceSharpParser supports these analog behavioral modeling (ABM) constructs.

| Form | Description |
|------|-------------|
| `E/G ... VALUE={expr}` | Expression-based [voltage](vcvs.md) or [current](vccs.md) output |
| `E/G ... TABLE {expr} = (x1,y1) (x2,y2)` | Lookup table with piecewise-linear interpolation |
| `POLY(n)` | Polynomial transfer function |
| `E ... LAPLACE {V(...)} = {H(s)}` | Voltage-controlled voltage transfer function |
| `G ... LAPLACE {V(...)} = {H(s)}` | Voltage-controlled current transfer function |
| `F ... LAPLACE {I(...)} = {H(s)}` | Current-controlled current transfer function |
| `H ... LAPLACE {I(...)} = {H(s)}` | Current-controlled voltage transfer function |
| `E/G/F/H ... LAPLACE {input} {H(s)}` | Alternate supported LAPLACE spelling |
| `E/G/F/H ... LAPLACE = {input} {H(s)}` | Alternate supported LAPLACE spelling |
| `VALUE={LAPLACE(input,H(s))}` | Function-style Laplace transfer |
| `B ... V={LAPLACE(input,H(s))}` | Function-style voltage-output Laplace transfer |
| `B ... I={LAPLACE(input,H(s))}` | Function-style current-output Laplace transfer |

`LAPLACE` support covers source-level `E` and `G` voltage-controlled sources with `V(node)` or `V(node1,node2)` input, plus `F` and `H` current-controlled sources with `I(source)` input. Function-style `LAPLACE(input, transfer)` is also supported in `VALUE`, `B ... V=`, and `B ... I=` expressions with direct probes or arbitrary scalar input expressions.

When `LAPLACE(...)` is part of a larger expression, or when its input is not a direct probe, SpiceSharpParser creates internal helper voltage sources and rewrites the behavioral expression to reference those helper node voltages. The helpers are implementation details, but may be visible through low-level circuit inspection APIs.

For LAPLACE sources, `M=` is a finite constant multiplier and may be positive, negative, or zero. `TD=` and `DELAY=` are supported aliases for a finite constant non-negative runtime delay parameter; use only one delay option and assignment syntax. Function-style calls may also pass `M=`, `TD=`, and `DELAY=` inline, and those options apply only to that call.

For the transfer-function math, DC gain, frequency response, and worked examples, see [LAPLACE Transfer Sources](laplace.md).

<a id="mna-view"></a>

## How a behavioral current differs from a behavioral voltage

In modified nodal analysis (MNA), the output type determines how the
solver uses the expression.

| Form | MNA role |
|------|----------|
| `B... I={expr}` | Current-output source; stamps current into node KCL rows. |
| `B... V={expr}` | Voltage-output source; adds a branch-current unknown and branch equation. |
| Nonlinear expression | Uses local derivatives/Jacobian terms when the expression depends on solved variables. |
| `LAPLACE(...)` expression | May introduce helper state or helper sources before matrix loading. |

This is why current-output behavioral sources are often easier numerically than
ideal voltage-output behavioral sources. A voltage output imposes a constraint
and needs a branch current, just like an independent voltage source.

For more on rows, columns, RHS, and branch-current unknowns, see
[How SpiceSharp Solves Circuits](solver/mna.md#modified-nodal-analysis).

---

**[Advanced path · 1 of 5](../learning-paths.md#advanced)** · [Transfer functions →](laplace-basics.md)
