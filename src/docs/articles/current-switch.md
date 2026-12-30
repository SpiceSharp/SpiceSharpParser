# W — Current Switch

`W1 OUT 0 Vsense ISMOD OFF` switches the path between `OUT` and ground.
The current through `Vsense` controls the switch. It starts open and
uses the thresholds and resistances defined in `ISMOD`.

## Example

```spice
Current-controlled pull-down
VDD VCC 0 5
R1 VCC OUT 1k
Ictrl 0 CTRL 0
Vsense CTRL 0 0
W1 OUT 0 Vsense ISMOD OFF
.MODEL ISMOD CSW(IT=1m IH=0.1m RON=1 ROFF=1MEG)
.DC Ictrl 0 2m 0.2m
.SAVE I(Vsense) V(OUT)
.END
```

The 0 V source measures current from `CTRL` to ground. `IT=1m` sets
the center of the switching range. `IH=0.1m` places the two thresholds
0.1 mA on either side of it.

On the upward sweep, 1.2 mA is the first point above 1.1 mA. The switch
closes and pulls `OUT` from about 5 V to 5 mV. On a downward sweep it
would stay closed until the current fell below 0.9 mA. This dependence
on the previous state is called **hysteresis**.

## Syntax

```
W<name> <node1> <node2> <Vcontrol> <model_name> [ON|OFF] [M=<m>]
```

| Parameter | Description |
|-----------|-------------|
| `node1`, `node2` | Switch terminal nodes |
| `Vcontrol` | Name of voltage source sensing the control current |
| `model_name` | Name of a `CSW` or `ISWITCH` model |
| `ON` / `OFF` | Initial state for `CSW` |
| `M=m` | Number of parallel switches |

## Choosing the Model

| Model | Control parameters | Behavior |
|-------|--------------------|----------|
| `CSW` | `IT`, `IH` (A) | Closes above `IT + abs(IH)` and opens below `IT - abs(IH)`. At and between those limits it retains its previous state. |
| `ISWITCH` | `ION`, `IOFF` (A) | Interpolates log resistance smoothly between the off and on endpoints. Equal endpoints select `RON` at or above the threshold. |

Both models specify `RON` and `ROFF` in ohms. To make the example transition
smoothly from 0.9 to 1.1 mA, replace its switch and model lines with

```spice
W1 OUT 0 Vsense ISMOD
.MODEL ISMOD ISWITCH(ION=1.1m IOFF=0.9m RON=1 ROFF=1MEG)
```

## LTspice Compatibility

With `CompatibilityOptions.LTspice`, a `CSW` model accepts `Vser` and
`Lser`. These model parameters add series elements to the switch
conduction path and leave the `W` instance pin count unchanged.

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

For a voltage-controlled input, see the [S switch](voltage-switch.md).

<a id="mna-view"></a>

## How the sensed current sets the switch resistance

[Modified nodal analysis](solver/mna.md) (MNA) already solves for the current through
the named voltage source. The switch uses that current to choose its
resistance.

Conceptually:

```text
read I(Vcontrol)
choose R between RON and ROFF
stamp g = M / R into the node matrix
```

The switch itself has no capacitor-like or inductor-like history. Its transient
importance comes from topology changes: when the control current crosses the
threshold, the effective conductance can move quickly between `1/RON` and
`1/ROFF`.

For the shared switch stamp, see
[How SpiceSharp Solves Circuits](solver/device-stamps.md#s-and-w-controlled-switches).
