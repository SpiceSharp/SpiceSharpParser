# D — Diode

Write the **anode first and cathode second**. In `D1 OUT 0 1N914`,
the anode connects to `OUT`, the cathode connects to ground, and `1N914`
selects the [diode model](model.md). Raising `OUT` above ground drives
current from anode to cathode.

## Typical Usage

Sweep the voltage across the diode from −1 V to +1 V in 10 mV steps.
The current stays small under reverse bias and rises rapidly as the
forward voltage increases.

![V1 sweeps the diode anode at OUT, with the cathode grounded. The source and diode share both nodes.](../figures/diode-schematic.svg)

```spice
Diode IV Characteristic
D1 OUT 0 1N914
V1 OUT 0 0
.model 1N914 D(Is=2.52e-9 Rs=0.568 N=1.752)
.DC V1 -1 1 10e-3
.SAVE I(V1)
.END
```

At +1 V the diode conducts about **282 mA**. The saved value `I(V1)` is
about −282 mA because current leaves the voltage source's positive
terminal. Plot `-I(V1)` for the anode-to-cathode current.

![The simulated diode current stays near zero on this scale for negative voltage, then climbs to 282 mA at +1 V.](../figures/diode-plot.svg)

The reverse leakage is too small to see on this milliampere scale.
Compare the bend in this curve with the [straight line for a resistor](dc.md#typical-usage).

## Syntax

```
D<name> <anode> <cathode> <model_name> [<area>] [OFF] [IC=<vd>]
```

| Parameter | Description |
|-----------|-------------|
| `anode` | Anode node (positive terminal) |
| `cathode` | Cathode node (negative terminal) |
| `model_name` | Name of a diode model defined with `.MODEL <name> D(...)` |
| `area` | Junction area relative to the model's reference device |
| `OFF` | Initial guess: device is off |
| `IC=vd` | Initial diode voltage for `UIC` |

## Examples

```spice
D1 ANODE CATHODE 1N914
D2 IN OUT 1N914 2.0
D3 A B 1N914 OFF
```

## Model Definition

The example above uses the standard diode. For a model with `Ron`,
`Roff` or `Vfwd`, enable `UseCustomComponents()` from the optional
package and see the [ideal diode guide](ideal-diode.md).

See [`.MODEL`](model.md) for a complete example comparing two diodes
that share a model and operate at different currents.

```spice
.MODEL 1N914 D(Is=2.52e-9 Rs=0.568 N=1.752 Cjo=4e-12 M=0.4 tt=20e-9)
```

## Common Model Parameters

| Parameter | Description | Default |
|-----------|-------------|---------|
| `Is` | Saturation current | 1e-14 A |
| `Rs` | Series resistance | $0\,\Omega$ |
| `N` | Emission coefficient | 1 |
| `Cjo` | Zero-bias junction capacitance | 0 F |
| `M` | Grading coefficient | 0.5 |
| `Vj` | Junction potential | 1 V |
| `tt` | Transit time | 0 s |
| `BV` | Reverse breakdown voltage | $\infty$ |
| `IBV` | Current at breakdown | 1e-3 A |

<a id="mna-view"></a>

## How the solver approximates the diode curve

In [modified nodal analysis](solver/mna.md) (MNA), the solver needs to relate voltage
and current. The diode curve is nonlinear, so each Newton iteration
uses the tangent at the current voltage estimate.

$$
i \approx g_d v + i_{\text{eq}}
$$

where `g_d` is the local slope `dI/dV`, and `i_eq` is the equivalent current
source that makes the straight-line approximation touch the diode curve at the
current guess.

The solver adds `g_d` to the matrix like a resistor's conductance and
puts the equivalent current on the right-hand side. On the next Newton iteration, both values
may change because the diode voltage guess changed.

Junction capacitance and transit-time charge add AC/transient dynamic terms when
the selected diode model includes them.

For a worked Newton linearization example, see
[How SpiceSharp Solves Circuits](solver/linearization.md#example-diode-linearization).

---

**[Intermediate path · 4 of 6](../learning-paths.md#intermediate)** · [← Reuse a subcircuit](subckt.md) · [CMOS inverter →](mosfet.md)
