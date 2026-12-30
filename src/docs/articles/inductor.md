# L — Inductor

`L1 OUT 0 1m` connects a 1 mH inductor between `OUT` and ground.
Positive `I(L1)` flows from `OUT` to ground. An inductor stores energy
in a magnetic field, so its current changes gradually under a finite voltage.

## RL Step Response

Apply 1 V to a resistor and an inductor in series. The source stays
constant while the current rises from zero.

![A 1 V supply drives R1 (10 Ω) in series with L1 (1 mH). The two meet at OUT, and L1 returns to ground.](../figures/inductor-schematic.svg)

```spice
RL step response
V1 IN 0 1
R1 IN OUT 10
L1 OUT 0 1m IC=0
.TRAN 1u 500u 1u UIC
.SAVE I(L1)
.MEAS TRAN current FIND I(L1) AT=100u
.END
```

`IC=0` sets the initial current. `UIC` tells the [transient analysis](tran.md)
to start from that value. Once the current settles, the ideal inductor
has no voltage drop and `1 V / 10 Ω = 100 mA` flows through `R1`.

![I(L1) rises from zero toward 100 mA. The marked point is 63.21 mA at 100 µs.](../figures/inductor-plot.svg)

The dot marks one time constant (`L1 / R1 = 100 µs`). The measurement
`current` should be **63.2 mA**, about 63% of the final value. The curve
flattens as the voltage drop across `R1` grows, leaving less voltage
across `L1`.

## Syntax

```
L<name> <node+> <node-> <value> [IC=<initial_current>] [M=<m>] [N=<n>]
L<name> <node+> <node-> Flux=<expression> [IC=<initial_current>] [M=<m>] [N=<n>]
```

| Parameter | Description |
|-----------|-------------|
| `node+`, `node-` | Positive and negative terminal nodes |
| `value` | Inductance in henries |
| `IC=i` | Initial current in amperes from `node+` to `node-` for `UIC` |
| `M=m` | Number of parallel branches |
| `N=n` | Number of series inductors per branch |
| `Flux=expr` | Flux linkage as a function of current `x` in amperes. Requires `UseCustomComponents()`. |

For a linear inductor, the effective inductance is `value * N / M`. Both
multipliers default to 1.

## Examples

```spice
* Basic inductor
L1 IN OUT 10u

* With initial current
L2 A B 1m IC=100m

* Three 10 uH coils in series per branch, two branches in parallel (15 uH)
L3 IN OUT 10u M=2 N=3

* LTspice-style flux-defined inductor
L4 IN OUT Flux=2m*x IC=10m
```

See [LTspice-Style Nonlinear Passives](nonlinear-passives.md) for
`Flux=<expr>` inductors.

## Mutual Inductance

Inductors can be magnetically coupled using the `K` statement:

```spice
L1 A 0 10u
L2 B 0 10u
K1 L1 L2 0.95
```

See the [K — Mutual Inductance](mutual-inductance.md) article.

## LTspice Inductor Compatibility

With `CompatibilityOptions.LTspice`, inductor instance parasitics are
synthesized by the parser as helper components:

```spice
L1 IN OUT 10u Rser=0.2 Lser=10n Rpar=100Meg RLshunt=1G Cpar=0.5p
```

`Rser=<value>` and `Lser=<value>` add a series helper chain through internal
nodes. `Rpar=<value>` and `RLshunt=<value>` add resistors across the original
inductor terminals, and `Cpar=<value>` adds a capacitor across the original
inductor terminals. The core inductor model is not changed.

These LTspice instance parasitics are supported only in LTspice compatibility
mode. Without that mode, they remain ordinary unsupported inductor parameters.
`Flux=<expr>` is separate from parasitic synthesis and still requires
`UseCustomComponents()`.

<a id="mna-view"></a>

## Why the solver keeps track of inductor current

[Modified nodal analysis](solver/mna.md) (MNA) solves for the current through an inductor,
such as `I(L1)`, alongside the node voltages.

| Analysis | Matrix role |
|----------|-------------|
| `.OP` / DC bias | Ideal short branch relation with unknown current. |
| `.AC` | Branch equation using `V = sL I`. |
| `.TRAN` | Branch companion coefficient plus RHS history term. |

In transient analysis, the integration method rewrites:

$$
v = \frac{d\Phi}{dt}
$$

into a temporary branch equation:

$$
v \approx r_{\text{eq}}I(L1) + v_{\text{history}}
$$

The node equations include `I(L1)` in the current balance. The extra
branch equation relates the voltage across the inductor to that current
and a voltage calculated from earlier steps.

For the detailed SpiceSharp `Inductors.Time` behavior and examples, see
[Transient Integration Methods](transient-components.md#built-in-inductor-behavior-stack).
