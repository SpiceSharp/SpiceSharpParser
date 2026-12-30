# .TEMP Statement

Use `.TEMP` to check a circuit under cold, room-temperature and hot
conditions. Enter temperatures in degrees Celsius.

## Example

![A 5 V supply feeds OUT through R1 (1 kΩ). Diode D1 has its anode at OUT and its cathode at ground.](../figures/temp-schematic.svg)

```spice
Diode forward voltage at three temperatures
V1 IN 0 5
R1 IN OUT 1k
D1 OUT 0 DTEST
.MODEL DTEST D(Is=2.52e-9 Rs=0.568 N=1.752)
.TEMP -40 25 85
.OP
.SAVE V(OUT)
.END
```

The series resistor limits current through the [diode](diode.md). With
the supply fixed at 5 V, the diode's forward voltage falls as it warms.

![Three operating points show V(OUT) falling from 0.770 V at −40 °C to 0.657 V at 25 °C and 0.549 V at 85 °C.](../figures/temp-plot.svg)

Each dot represents a separate operating point. From −40 °C to 85 °C,
the diode's forward voltage drops by about **221 mV**.

In C#, [run each simulation](intro.md#parameter-sweeps-step) to see all
three temperatures.

## Syntax

```text
.TEMP <temp1> [<temp2> ...]
```

For example, `.TEMP 85` requests one run at 85 °C. With `.TEMP -40 25 85`,
the reader creates three simulations for each analysis.

## Interaction with .OPTIONS TEMP

The [.OPTIONS](options.md) setting `TEMP` supplies one operating temperature.
A `.TEMP` list replaces that setting. `TNOM` specifies the nominal temperature
at which the model parameters were specified. To check a part at 85 °C
using parameters measured at 25 °C, use `.TEMP 85` and `.OPTIONS TNOM=25`.

## Notes

- SpiceSharp uses kelvins internally. The `TEMP` variable in netlist
  expressions reports the operating temperature in degrees Celsius.
- To sweep a regularly spaced range, replace the `.TEMP` line with
  [`.STEP TEMP -40 80 20`](step.md). This requests seven temperatures in
  20 °C increments. A `.STEP TEMP` sweep replaces the `.TEMP` list.

<a id="mna-view"></a>

## How temperature changes the device equations

The solver uses the device parameters at the requested temperature
when it assembles the modified nodal analysis (MNA) equations.

| Device | Temperature can change |
|--------|------------------------|
| Resistor | Effective resistance and conductance. |
| Diode/BJT | Saturation currents, junction voltages, and derivatives. |
| MOSFET/JFET | Model currents and local small-signal slopes. |

For details on how devices contribute to the matrix, see
[How SpiceSharp Solves Circuits](solver/mna.md#modified-matrix-algorithm-step-by-step).
