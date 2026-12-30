# R — Resistor

`R1 IN OUT 1k` connects a 1 kΩ resistor between `IN` and `OUT`. By
Ohm's law, if `IN` is 1 V above `OUT`, 1 mA flows from `IN` to `OUT`.
Swapping the nodes changes the sign of the reported current.

## Voltage-Controlled Divider

A pair of equal resistors splits the input voltage in half. Here the
upper resistor `R1` varies with `V(CTRL)`, while `R2` stays at 1 kΩ.

```spice
Voltage-controlled divider
V1 IN 0 1
V2 CTRL 0 0
R1 IN OUT {1k*(1+V(CTRL))}
R2 OUT 0 1k
.DC V2 0 1 0.5
.SAVE V(OUT)
.END
```

The [DC sweep](dc.md) changes the control voltage. At each step,
`V(OUT) = V(IN) × R2 / (R1 + R2)`.

| `V(CTRL)` | `R1` | `V(OUT)` |
| --- | --- | --- |
| 0 V | 1 kΩ | 0.500 V |
| 0.5 V | 1.5 kΩ | 0.400 V |
| 1 V | 2 kΩ | 0.333 V |

For a fixed divider, change the `R1` line to `R1 IN OUT 1k` and run the
sweep again. The output should stay at 0.5 V.

## Syntax

```
R<name> <node+> <node-> <value> [TC=<tc1>[,<tc2>]] [M=<m>] [N=<n>]
R<name> <node+> <node-> <model_name> [L=<length>] [W=<width>]
R<name> <node+> <node-> {<expression>} [M=<m>] [N=<n>]
```

| Parameter | Description |
|-----------|-------------|
| `node+`, `node-` | Positive and negative terminal nodes |
| `value` | Resistance in ohms |
| `TC=tc1[,tc2]` | Temperature coefficients (linear, quadratic) |
| `M=m`, `N=n` | Parallel and series multipliers. Effective resistance is `value * N / M`. |
| `model_name` | Reference to a `.MODEL` definition |
| `{expr}` | Resistance in ohms, which can depend on a circuit voltage |

## Examples

```spice
* Basic resistor
R1 IN OUT 1k

* With engineering notation
R2 A B 4.7MEG

* Temperature-dependent
R3 IN OUT 10k TC=0.001,0.0001

* Model-based with geometry
R4 IN OUT rmod L=10u W=2u

* 1 kOhm at V(CTRL) = 0 V, 2 kOhm at V(CTRL) = 1 V
R5 IN OUT {1k * (1 + V(CTRL))}
```

Use `MEG` for a factor of one million. The suffix `M` means milli, so
`4.7M` would give 4.7 milliohms.

## Model Definition

```spice
.MODEL rmod R(RSH=100 NARROW=0.1u)
```

Here `RSH` is the sheet resistance in ohms per square. The model subtracts
`NARROW` from both the length and the width. For `R4` above, the resistance
at nominal temperature is `100 * (10 - 0.1) / (2 - 0.1)`, about 521 Ω.

## Temperature Dependence

The `TC` values describe how resistance varies from its nominal value
`R₀` at the reference temperature `Tnom`. The first coefficient gives
the linear change and the second adds a quadratic correction.

$$
R(T) = R_0 \left[1 + TC_1(T - T_{\text{nom}}) + TC_2(T - T_{\text{nom}})^2\right]
$$

## LTspice Resistor Compatibility

With `CompatibilityOptions.LTspice`, resistor instance parasitics are synthesized
by the parser as helper components:

```spice
R1 IN OUT 1k Rser=0.5 Rpar=10Meg Cpar=0.2p
```

`Rser=<value>` adds a series resistor through an internal node. `Rpar=<value>`
adds a resistor across the original resistor terminals, and `Cpar=<value>` adds
a capacitor across the original resistor terminals. The core resistor model is
not changed.

<a id="mna-view"></a>

## How resistance becomes conductance in the matrix

In modified nodal analysis (MNA), the solver balances the currents at each
node. It converts the resistance to conductance, measured in siemens.

$$
g = \frac{1}{R}
$$

For a resistor between nodes `p` and `n`, the current is:

$$
i = g(V(p)-V(n))
$$

That contributes only matrix coefficients:

```text
Y[p,p] += g
Y[p,n] -= g
Y[n,p] -= g
Y[n,n] += g
```

No extra branch-current unknown is needed, and no integration history is owned
by a resistor. In transient analysis, resistors still matter because they set
RC and RL time constants and damping.

See [How SpiceSharp Solves Circuits](solver/mna.md#modified-nodal-analysis)
for the full matrix assembly algorithm.
