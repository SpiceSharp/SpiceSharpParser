# .MODEL Statement

A `.MODEL` line names a set of device properties. Several devices can
share those properties while connecting to different nodes. For example,
two diodes made from the same model can carry different currents.

```spice
.MODEL name type (parameter=value ...)
```

## Share a diode model

![A 5 V supply feeds two parallel branches. R1 (1 kΩ) meets D1 at A and R2 (10 kΩ) meets D2 at B. Both diodes use SmallSignal.](../figures/model-schematic.svg)

```spice
Two bias currents, one diode model
.MODEL SmallSignal D (IS=1e-14 N=1)
V1 IN 0 5
R1 IN A 1k
R2 IN B 10k
D1 A 0 SmallSignal
D2 B 0 SmallSignal
.OP
.SAVE V(A) V(B)
.END
```

Trace each branch from `IN` to ground, then compare the two diode lines.

- `SmallSignal` is the model name. Both `D1` and `D2` refer to this name.
- `D` selects the diode equations. `IS` sets the saturation current in
  amperes and `N` is the emission coefficient, which affects how sharply
  current rises with forward voltage.
- The device lines supply the connections. The anodes are at `A` and
  `B`, and both cathodes connect to ground (`0`).

The 1 kΩ branch supplies more current. With the default temperature,
expect about **0.693 V** at `A` and **0.634 V** at `B`.
Change `IS` in the model and both operating points change. Change `R1`
and only the first branch changes in this circuit.

## Match the type to the instance

| Instance | Model type | Parameter reference |
| --- | --- | --- |
| `R` | `R`, `RES` | [Resistor](resistor.md) |
| `C` | `C` | [Capacitor](capacitor.md) |
| `D` | `D` | [Diode](diode.md) or [optional ideal diode](ideal-diode.md) |
| `Q` | `NPN`, `PNP` | [Bipolar transistor](bjt.md) |
| `J` | `NJF`, `PJF` | [JFET](jfet.md) |
| `M` | `NMOS`, `PMOS` | [MOSFET levels and geometry](mosfet.md) |
| `S` | `SW`, `VSWITCH` | [Voltage-controlled switch](voltage-switch.md) |
| `W` | `CSW`, `ISWITCH` | [Current-controlled switch](current-switch.md) |

Keep instance parameters such as a MOSFET's `L` and `W` on the device
line. Check the device reference before importing a parameter set. Support
depends on the type, level and enabled reader extensions.

## Use a model from a file

Move only the `.MODEL` line into `diodes.lib` next to the circuit. Replace
that line in the circuit with `.INCLUDE "diodes.lib"` and compile the circuit
with `SpiceCompiler.CompileFile`. The two diode lines and both operating
voltages stay the same.

For a file containing named sections, select the section with
[`.LIB`](lib.md). If a model is missing, check the [file path](include.md),
section, model name and scope. A file that defines a [`.SUBCKT`](subckt.md)
provides a circuit with pins. Instantiate it with [`X`](subcircuit-instance.md).

To copy model parameters during preprocessing, check the scope restrictions
on [`.APPENDMODEL`](appendmodel.md).
