# H — Current-Controlled Voltage Source (CCVS)

An `H` source converts a measured current to a voltage. In
`H1 OUT 0 Vsense 500`, the first two nodes define the output voltage
`V(OUT,0)`. The gain of 500 volts per ampere is called the
**transimpedance** and has units of ohms.

## Examples

Use a 0 V source in series with the input branch to measure current
without adding a voltage drop. The `H1` line refers to it by name.

```spice
Current-to-voltage conversion
I1 0 CTRL 1m
Vsense CTRL 0 0
H1 OUT 0 Vsense 500
R1 OUT 0 1k
.OP
.SAVE I(Vsense) V(OUT)
.END
```

The 0 V sense source carries 1 mA from `CTRL` to ground. With a
transimpedance of 500 Ω, `H1` sets `OUT` to +0.5 V. Swapping the
terminals of `Vsense` reverses the output polarity.

For the same DC transimpedance with a low-pass response, replace `H1` with

```spice
H1 OUT 0 LAPLACE {I(Vsense)} = {500/(1+s*1u)}
```

## Syntax

### Linear

```
H<name> <out+> <out-> <Vcontrol> <transimpedance>
```

| Parameter | Description |
|-----------|-------------|
| `out+`, `out-` | Output nodes |
| `Vcontrol` | Name of a voltage source sensing the control current |
| `transimpedance` | Gain in ohms ($V_{\text{out}} = R_m I_{\text{ctrl}}$) |

### Polynomial

Supply one sensing source name per input. For a single input,
`POLY(1)` takes the constant, linear and quadratic coefficients in that
order, followed by any higher powers.

```
H<name> <out+> <out-> POLY(<dimension>) <Vcontrols...> <coefficients...>
```

### Laplace

```
H<name> <out+> <out-> LAPLACE {I(<Vcontrol>)} = {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
H<name> <out+> <out-> LAPLACE {I(<Vcontrol>)} {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
H<name> <out+> <out-> LAPLACE = {I(<Vcontrol>)} {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
```

## Notes

- Like the [`F` source](cccs.md), the `H` source reads current through a named [voltage source](voltage-source.md).
- For LAPLACE sources, the transfer must be a proper rational polynomial in `s` with finite DC gain. See [LAPLACE Transfer Sources](laplace.md).

<a id="mna-view"></a>

## How a measured current sets the output voltage

[Modified nodal analysis](solver/mna.md) (MNA) solves for the current through each
voltage source. For `H1` it also enforces a voltage equation.

```text
read I(Vsense)
enforce V(out+,out-) = transimpedance * I(Vsense)
```

The two branch currents serve different purposes.

- the sense-source branch current used as the control variable,
- the `H` source output branch current used to enforce its output voltage.

See [How SpiceSharp Solves Circuits](solver/device-stamps.md#h-current-controlled-voltage-source)
for the matrix entries.
