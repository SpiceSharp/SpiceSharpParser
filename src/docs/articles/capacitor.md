# C — Capacitor

`C1 OUT 0 1u` connects a 1 µF capacitor from `OUT` to ground (`0`).
A capacitor stores charge. If you connect a resistor across a charged
capacitor, current flows through the resistor and the voltage falls.

## Discharging a Capacitor

![C1 (1 µF) and R1 (1 kΩ) connect in parallel from OUT to ground. C1 starts at 5 V.](../figures/capacitor-schematic.svg)

```spice
RC discharge
R1 OUT 0 1k
C1 OUT 0 1u
.IC V(OUT)=5
.TRAN 10u 5m 10u UIC
.SAVE V(OUT)
.MEAS TRAN voltage FIND V(OUT) AT=1m
.END
```

[`.IC`](ic.md) sets `OUT` to 5 V. `UIC` tells the [transient analysis](tran.md)
to use that initial condition. The capacitor discharges through `R1`.

![V(OUT) falls exponentially from 5 V to nearly zero over 5 ms. The marked point is 1.84 V at 1 ms.](../figures/capacitor-plot.svg)

The dot marks the [measurement](meas.md) named `voltage`. After one time
constant (`R1 × C1 = 1 ms`), about 37% of the starting voltage remains,
or **1.84 V**. Double `R1` and the same drop will take 2 ms.

Using only `IC=5` on `C1` initializes the stored charge but can leave
the exported node voltage at zero for the sample at exactly `t = 0`.

## Syntax

```
C<name> <node+> <node-> <value> [IC=<initial_voltage>] [TC=<tc1>[,<tc2>]] [M=<m>]
C<name> <node+> <node-> <model_name> L=<length> [W=<width>] [IC=<v>]
C<name> <node+> <node-> {<expression>} [M=<m>] [N=<n>]
C<name> <node+> <node-> Q=<expression> [IC=<initial_voltage>] [M=<m>] [N=<n>]
```

| Parameter | Description |
|-----------|-------------|
| `node+`, `node-` | Positive and negative terminal nodes |
| `value` | Capacitance in farads |
| `IC=v` | Initial voltage across the capacitor (for `UIC`) |
| `TC=tc1[,tc2]` | Temperature coefficients |
| `M=m` | Number of parallel capacitors |
| `N=n` | Series multiplier for behavioral and charge-defined capacitors |
| `model_name` | Reference to a `.MODEL <name> C(...)` definition |
| `L`, `W` | Length and width in meters. A geometry-based capacitor requires `L`. |
| `{expr}` | Capacitance in farads. The reader multiplies it by the terminal voltage to obtain charge. |
| `Q=expr` | Charge in coulombs as a function of terminal voltage `x`. Requires `UseCustomComponents()`. |

## Examples

```spice
* Basic capacitor
C1 OUT 0 1u

* With initial condition
C2 OUT 0 100n IC=5

* Picofarads
C3 A B 10p

* Model-based
C4 IN OUT cmod L=10u W=1u IC=1

* Behavioral, 2 uF when V(CTRL) = 1 V
C5 IN OUT {1u + 1u*V(CTRL)}

* LTspice-style charge-defined capacitor
C6 OUT 0 Q=1u*x
```

See [LTspice-Style Nonlinear Passives](nonlinear-passives.md) for `Q=<expr>`
capacitors.

## Model Definition

```spice
.MODEL cmod C(CJ=1m)
```

`CJ` specifies capacitance per unit area in F/m². Here `C4` has an area
of 10 µm × 1 µm, giving 10 fF at nominal temperature.

## LTspice Capacitor Compatibility

With `CompatibilityOptions.LTspice`, capacitor instance parasitics are
synthesized by the parser as helper components:

```spice
C1 OUT 0 1u Rser=0.1 Lser=1n Rpar=100Meg Cpar=0.2p
```

`Rser=<value>` and `Lser=<value>` add a series helper chain through internal
nodes. `Rpar=<value>` adds a resistor across the original capacitor terminals,
and `Cpar=<value>` adds a capacitor across the original capacitor terminals.
The core capacitor model is not changed.

<a id="mna-view"></a>

## What changes between DC, AC and transient analysis

In [modified nodal analysis](solver/mna.md) (MNA), the solver needs a relation between
capacitor voltage and current. The relation depends on the analysis.

| Analysis | Matrix role |
|----------|-------------|
| `.OP` / DC bias | Ideal open circuit, except initial/history setup. |
| `.AC` | Complex admittance stamp `Y = sC`. |
| `.TRAN` | Companion conductance plus RHS history current. |

In transient analysis, the integration method rewrites:

$$
i = \frac{dQ}{dt}
$$

into a temporary algebraic companion model:

$$
i \approx g_{\text{eq}}V + i_{\text{history}}
$$

For one timestep the capacitor acts like a conductance `g_eq` and a
current source determined by earlier charge values. The solver puts the
conductance in its matrix and the current on the right-hand side (RHS).
It updates the charge history only after accepting the timestep.

For the detailed SpiceSharp `Capacitors.Time` behavior and examples, see
[Transient Integration Methods](transient-components.md#built-in-capacitor-behavior-stack).
