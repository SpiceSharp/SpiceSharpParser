# S — Voltage Switch

`S1 OUT 0 CTRL 0 SW_MOD OFF` switches the path between `OUT` and ground.
The next pair, `CTRL 0`, senses `V(CTRL) − V(0)`. The switch starts open
and uses the thresholds and resistances defined in `SW_MOD`.

## Example

```spice
Voltage-controlled pull-down
VDD VCC 0 5
R1 VCC OUT 1k
Vctrl CTRL 0 0
S1 OUT 0 CTRL 0 SW_MOD OFF
.MODEL SW_MOD SW(VT=2.5 VH=0.5 RON=1 ROFF=1MEG)
.DC Vctrl 0 5 0.5
.SAVE V(OUT)
.END
```

With `VT=2.5` and `VH=0.5`, the switch closes above 2.5 + 0.5 = 3 V
and opens below 2.5 − 0.5 = 2 V. In between, it keeps its previous
state. This is called **hysteresis**.

On the upward sweep, the switch stays open at 3 V. At the next sweep point, 3.5 V, it closes
and pulls `OUT` from about 5 V to 5 mV. A downward sweep from 5 V would
reopen it below 2 V.

For the return sweep, replace the `.DC` line with `.DC Vctrl 5 0 -0.5`.
Read the upper panel from left to right and the lower panel from right
to left. Each dot is one simulated operating point.

![At a control voltage of 2.5 V the rising sweep gives about 5 V at OUT and the falling sweep gives about 5 mV.](../figures/voltage-switch-plot.svg)

Compare the highlighted points at 2.5 V. On the way up, the switch is
still open and `R1` pulls the output high. On the way down, the switch
is still closed and holds the output near ground.

## Syntax

```
S<name> <node1> <node2> <ctrl+> <ctrl-> <model_name> [ON|OFF] [M=<m>]
```

| Parameter | Description |
|-----------|-------------|
| `node1`, `node2` | Switch terminal nodes |
| `ctrl+`, `ctrl-` | Controlling voltage nodes |
| `model_name` | Name of a `SW` or `VSWITCH` model |
| `ON` / `OFF` | Initial state for `SW` |
| `M=m` | Number of parallel switches |

## Choosing the Model

| Model | Control parameters | Behavior |
|-------|--------------------|----------|
| `SW` | `VT`, `VH` (V) | Closes above `VT + abs(VH)` and opens below `VT - abs(VH)`. At and between those limits it retains its previous state. |
| `VSWITCH` | `VON`, `VOFF` (V) | Interpolates log resistance smoothly between the off and on endpoints. Equal endpoints select `RON` at or above the threshold. |

Both models specify `RON` and `ROFF` in ohms. To make the example transition
smoothly from 2 to 3 V, replace its switch and model lines with

```spice
S1 OUT 0 CTRL 0 SW_MOD
.MODEL SW_MOD VSWITCH(VON=3 VOFF=2 RON=1 ROFF=1MEG)
```

## LTspice Compatibility

With `CompatibilityOptions.LTspice`, the `SW` model accepts `Vser` and
`Lser`. These model parameters add series elements to the switch
conduction path and leave the `S` instance pin count unchanged.

Conceptually, when both are present the reader synthesizes:

```text
node1 -- Vser -- Lser -- controlled switch -- node2
```

- `Vser=<value>` adds a fixed series voltage source. The synthesized source is
  oriented from `node1` toward the internal switch node, so positive `Vser`
  behaves like a fixed voltage drop before the switch resistance:
  `V(node1) - V(internal) = Vser`.
- `Lser=<value>` adds a series inductor in the switch path. This can affect
  transient simulations because the helper inductor stores energy.
- If both options are present, `Vser` is placed before `Lser`, then the switch.

The core switch model still supplies the controlled `RON` / `ROFF` resistance.
`Ilimit` remains unsupported and produces a targeted diagnostic.

For a current-controlled input, see the [W switch](current-switch.md).

<a id="mna-view"></a>

## How the control voltage changes conductance

In [modified nodal analysis](solver/mna.md) (MNA), the control voltage determines the
resistance. The solver then treats the switch like a resistor between
`node1` and `node2`.

Conceptually:

```text
read V(ctrl+, ctrl-)
choose R between RON and ROFF
stamp g = M / R into the node matrix
```

The switch has no stored energy, so it does not own integration history. It can
still make `.TRAN` harder because a sharp control edge can change the matrix
conductance suddenly, which may force smaller timesteps or extra Newton
iterations.

For the shared switch stamp, see
[How SpiceSharp Solves Circuits](solver/device-stamps.md#s-and-w-controlled-switches).
