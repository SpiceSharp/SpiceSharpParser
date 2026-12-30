# I — Independent Current Source

Positive current flows through the source from the first node to the
second. `I1 0 OUT 1m` delivers 1 mA to `OUT`. Use `I1 OUT 0 1m` to
draw 1 mA from `OUT` instead.

## Checking the Current Direction

![The arrow in I1 points up from ground to OUT. The 1 mA current returns to ground through R1 (1 kΩ).](../figures/current-source-schematic.svg)

```spice
Current into a grounded resistor
I1 0 OUT 1m
R1 OUT 0 1k
.OP
.SAVE V(OUT)
.END
```

Follow the arrow through `I1` and back through `R1`. Current enters
the resistor at `OUT`, so `V(OUT) = 1 mA × 1 kΩ = +1 V`. Reversing
the two source nodes gives −1 V.

## Syntax

```
I<name> <node+> <node-> [DC <dc_value>] [AC <mag> [<phase>]] [<waveform> [M=<m>]]
```

| Parameter | Description |
|-----------|-------------|
| `node+`, `node-` | Current flows from node+ through the source to node- |
| `DC <value>` | DC current in amperes. The `DC` keyword is optional. |
| `AC <mag> [phase]` | Small-signal current in amperes and phase in degrees |
| `waveform` | Time-domain waveform (`PULSE`, `SIN` / `SINE`, `EXP`, `PWL`, `SFFM`, `AM`, wave-file input) |
| `M=m` | Parallel multiplier after a parenthesized waveform |

## Examples

```spice
* DC current source: 1mA
I1 VCC OUT DC 1m

* AC current source
I2 IN 0 AC 1m 0

* Pulse current source
I3 A B PULSE(0 10m 0 1n 1n 5u 10u)

* Sinusoidal current
I4 IN 0 SIN(0 5m 1k)

* Four parallel 1 mA pulses
I5 A B PULSE(0 1m 0 1n 1n 1u 2u) M=4
```

For a DC-only source, put the factor in the value, as in
`I5 A B DC {1m*4}`. A trailing `M=4` on a DC-only line produces an
unsupported waveform error.

## Waveform Types

Current sources support the same waveform types as voltage sources:

- `PULSE` — Rectangular pulse train
- `SIN` / `SINE` — Sinusoidal
- `EXP` — Exponential rise/fall
- `PWL` — Piecewise linear
- `SFFM` — Single-frequency FM
- `AM` — Amplitude modulation
- `wavefile=<path> [chan=<n>] [amplitude=<scale>]` / `WAVE` — Wave-file input; LTspice mode defaults to channel 0

See the [V — Voltage Source](voltage-source.md) article for waveform syntax,
LTspice finite-cycle `PULSE` and `SINE`, wave-file
diagnostics, and LTspice source-option notes.

## Behavioral Current Source

For a current that depends on a circuit voltage, use a behavioral
expression. Here `V(CTRL) = 1 V` draws 1 mA from `OUT` to ground.

```spice
I1 OUT 0 VALUE={V(CTRL)*1m}
```

<a id="mna-view"></a>

## Where a known current enters the equations

In modified nodal analysis (MNA), the current is already known. The
solver puts it on the right-hand side (RHS) of the two current balance
equations without adding an unknown.

For current defined from `p` to `n`:

```text
rhs[p] -= I
rhs[n] += I
```

If the source value is time-dependent, such as `PULSE`, `SIN`, or `PWL`, the RHS
value is recomputed at each transient candidate time. The source itself does not
own integration history; it simply provides a value for the current solve.

See [How SpiceSharp Solves Circuits](solver/mna.md#modified-nodal-analysis)
for how RHS values fit into `Y*x = rhs`.
