# V — Independent Voltage Source

`V1 VCC 0 5` holds `VCC` at 5 V above ground (`0`). The voltage is the
first node's potential minus the second's. Swap them to get −5 V at `VCC`.

## Syntax

```
V<name> <node+> <node-> [DC <dc_value>] [AC <mag> [<phase>]] [<waveform>]
```

| Parameter | Description |
|-----------|-------------|
| `node+`, `node-` | Positive and negative terminal nodes |
| `DC <value>` | Bias voltage in volts (used for `.OP` and `.DC`) |
| `AC <mag> [phase]` | Small-signal magnitude in volts and phase in degrees (used for `.AC`) |
| `waveform` | Time-domain waveform (used for `.TRAN`) |

## DC Source

```spice
V1 VCC 0 5
V2 IN 0 DC 3.3
```

## AC Source

These are alternative definitions of a 1 V small-signal input at 0°.
The `AC` specification drives an [AC sweep](ac.md). Use a `SIN` waveform
for a sinusoid in a [transient analysis](tran.md).

```spice
V1 IN 0 DC 0 AC 1 0
V1 IN 0 AC 1
```

## Typical Usage

The pulse starts at 0 V, waits 1 µs, then rises to 5 V in 10 ns.
It stays high for 5 µs and falls in 10 ns. The pattern repeats every
10 µs. Compare the sharp edges at `IN` with the slower charging and
discharging of the capacitor at `OUT`.

```spice
Pulse response
V1 IN 0 PULSE(0 5 1u 10n 10n 5u 10u)
R1 IN OUT 1k
C1 OUT 0 1n
.TRAN 1n 20u 10n
.SAVE V(OUT) V(IN) I(V1)
.END
```

The rising edge starts at 1 µs. One RC time constant later, at 2 µs,
`V(OUT)` reaches roughly 63% of 5 V, or 3.15 V.

## Current Measurement

Use `I(Vname)` to measure current through a voltage source. Positive
current enters `node+` and exits `node-`, so a supply delivering power
at a positive voltage has a negative current reading.

```spice
.SAVE I(V1)
```

## Waveform Types

Waveforms can be written in function form, for example `PULSE(...)`, or as a
waveform name followed by parameters, for example `PULSE 0 5 0 1n 1n 5u 10u`.
The same waveform syntax is available on [independent current sources](current-source.md).
The following examples show separate source definitions. Choose one
voltage source per node pair to avoid conflicting voltage constraints.
For LTspice-only forms, set [`SpiceCompileOptions.Dialect`](intro.md#supported-features)
to `SpiceDialect.LTspice` when calling `SpiceCompiler`.

### PULSE — Rectangular Pulse Train

```
PULSE(<v1> <v2> <delay> <rise> <fall> <pulse_width> <period>)
PULSE(<v1> <v2> <delay> <rise> <fall> <pulse_width> <period> <Ncycles>)
```

```spice
V1 IN 0 PULSE(0 5 0 10n 10n 500u 1m)
V2 GATE 0 PULSE(0 1 2n 1n 1n 3n 10n 2)
```

The seven-argument form is the normal repeating pulse train. The eight-argument
LTspice finite-cycle form is available only when `CompatibilityOptions.LTspice`
is enabled. In that mode, `<Ncycles>` limits the source to that many periods and
then returns it to `<v1>`. The period and cycle count must be positive.

### SIN / SINE — Sinusoidal

```
SIN(<offset> <amplitude> <frequency> [<delay> [<damping> [<phase>]]])
SINE(<offset> <amplitude> <frequency> [<delay> [<damping> [<phase>]]])
SINE(<offset> <amplitude> <frequency> <delay> <damping> <phase> <Ncycles>)
```

```spice
V1 IN 0 SIN(0 1 1k)
V2 SIG 0 SIN(2.5 2.5 60 0 0 0)
V3 BURST 0 SINE(0 1 1k 0 0 0 3)
```

The seven-argument LTspice finite-cycle form is available only when
`CompatibilityOptions.LTspice` is enabled. In that mode, `<Ncycles>` limits the
source to that many periods after `<delay>`, then returns it to `<offset>`.
The frequency and cycle count must be positive.

### EXP — Exponential Rise/Fall

```
EXP(<v1> <v2> <td1> <tau1> <td2> <tau2>)
```

```spice
V1 IN 0 EXP(0 5 1u 100n 10u 200n)
```

`EXP` starts at `<v1>`, rises toward `<v2>` after `<td1>` with time constant
`<tau1>`, and falls back toward `<v1>` after `<td2>` with time constant
`<tau2>`. Both time constants must be positive.

### PWL — Piecewise Linear

The source interpolates linearly between successive time and voltage
pairs. The file example uses [pwl_reference.txt](../../SpiceSharpParser.IntegrationTests/Resources/pwl_reference.txt)
with `src/SpiceSharpParser.IntegrationTests` as the working directory.
The repeat and scaling examples require LTspice mode.

```
PWL(<t1> <v1> <t2> <v2> ...)
PWL file = "<path>"
PWL TIME_SCALE_FACTOR=<time-factor> VALUE_SCALE_FACTOR=<value-factor> <PwlSpec>
PWL REPEAT FOR <n> (<t1>,<v1>,...) ENDREPEAT
PWL REPEAT FOREVER (<t1>,<v1>,...) ENDREPEAT
```

```spice
V1 IN 0 PWL(0 0 1m 5 2m 5 3m 0)
V2 IN 0 PWL file = "Resources/pwl_reference.txt"
V3 IN 0 PWL REPEAT FOR 3 (1m,1,3m,3) ENDREPEAT
V4 IN 0 PWL REPEAT FOREVER (0,0,+1m,1,+1m,0) ENDREPEAT
V5 IN 0 PWL TIME_SCALE_FACTOR=2 VALUE_SCALE_FACTOR=-3 (0,0,1m,1,2m,0)
```

#### Time and value scale factors

In LTspice mode, `TIME_SCALE_FACTOR` multiplies every PWL time and
`VALUE_SCALE_FACTOR` multiplies every PWL magnitude. The assignments must
precede all inline, file, or repeat PWL specifications. They may appear in
either order, and repeated assignments follow LTspice's last-value-wins rule.

The time factor must be positive and finite. The value factor must be finite.
Zero and negative value factors are valid. Expressions and parameters are
evaluated before scaling. Scaling also changes repeat periods because every
local repeat time is multiplied by the time factor.

#### Relative `+time` points

Prefixing a time with `+` adds it to the preceding time in the repeat
block. The voltages remain absolute.

For example, this source rises from 0 V to 5 V in 1 ms, stays at 5 V for
2 ms, and falls back to 0 V over the next 1 ms:

```spice
V1 OUT 0 PWL REPEAT FOREVER (0,0,+1m,5,+2m,5,+1m,0) ENDREPEAT
```

The relative times expand as follows:

| Time token | Calculation | Absolute point |
| --- | --- | --- |
| `0` | First time is absolute | `(0, 0 V)` |
| `+1m` | `0 + 1 ms` | `(1 ms, 5 V)` |
| `+2m` | `1 ms + 2 ms` | `(3 ms, 5 V)` |
| `+1m` | `3 ms + 1 ms` | `(4 ms, 0 V)` |

It is therefore equivalent to this absolute-time block:

```spice
V1 OUT 0 PWL REPEAT FOREVER (0,0,1m,5,3m,5,4m,0) ENDREPEAT
```

`REPEAT FOREVER` restarts local time at zero every 4 ms. In the second
cycle the source reaches 5 V at 5 ms, stays there until 7 ms and returns
to 0 V at 8 ms.

With `REPEAT FOR 3`, the same 4 ms block is emitted three times. After the
third copy, the source holds the final value. Times must increase after
expansion. Invalid or non-finite relative times produce a `PWL` validation
error.

#### File format and limitations

Inline PWL data uses time/value pairs. File-backed PWL data reads a local text
file with two numeric columns and an optional header row. Leading blank lines
and full-line comments beginning with `;`, `#`, `*`, or `//` are skipped.
Spaces, commas, semicolons, and tabs are recognized from the first meaningful
line. The reader does not support nested repeats, trigger-based PWL
restarts or `SCOPEDATA`.
Missing files, empty files, missing data rows, malformed rows, and unsupported
LTspice PWL variants produce targeted `PWL` validation diagnostics.

### SFFM — Single-Frequency FM

```
SFFM(<offset> <amplitude> <carrier_freq> <mod_index> <signal_freq> [<carrier_phase> [<signal_phase>]])
```

```spice
V1 IN 0 SFFM(0 1 1k 5 100)
```

### AM — Amplitude Modulation

```
AM(<amplitude> <offset> <modulation_freq> <carrier_freq> [<delay> [<carrier_phase> [<signal_phase>]]])
```

```spice
V1 IN 0 AM(1 0 100 10k 0 0 0)
```

### Wave-File Input

To record a simulated signal to a file, use [`.WAVE`](wave.md).

```
wavefile=<path> [chan=<n>] [amplitude=<scale>]
WAVE wavefile=<path> [chan=<n>] [amplitude=<scale>]
```

```spice
V1 LEFT 0 wavefile="input.wav" chan=0 amplitude=0.5
V2 RIGHT 0 WAVE wavefile="input.wav" chan=1
```

These lines read separate channels of a stereo WAV file. The first scales
the left channel by 0.5. The second uses the right channel at its original
amplitude. The reader converts each channel to a PWL waveform.
In LTspice mode, omitting `chan=<n>` selects channel 0. In the default
dialect, supply an explicit channel. Missing
`wavefile=`, missing files, and invalid explicit channel expressions produce
targeted validation diagnostics.

## LTspice Source Compatibility

With `CompatibilityOptions.LTspice`, independent sources also support
`tbl=(expr,x1,y1,...)`, which is lowered to the existing behavioral
`table(...)` expression path:

```spice
V1 OUT 0 tbl=(V(IN), 0,0, 1,5)
```

Common topology-changing LTspice source options are synthesized by the parser
as helper components instead of being passed to the core source model:

```spice
V1 OUT 0 5 Rser=0.2 Cpar=10p
I1 OUT 0 1m load=1k
```

`Rser=<value>` adds a series resistor, `Cpar=<value>` adds a capacitor across
the source terminals, and `load=<value>` adds a resistor across the source
terminals. `R=<value>` maps to series resistance on voltage sources and load
resistance on current sources.

## Behavioral Voltage Source

Use `VALUE` for a calculated output. The second example interpolates
between three input/output pairs. At `V(CTRL) = 1 V`, `V(OUT2) = 3.3 V`.

```spice
V1 OUT 0 VALUE={V(IN)*0.5}
V2 OUT2 0 VALUE={table(V(CTRL),0,0,1,3.3,2,5)}
```

<a id="mna-view"></a>

## Why the solver also finds the source current

In modified nodal analysis (MNA), an ideal voltage source sets the
voltage difference between its terminals.

$$
V(p) - V(n) = V_{\text{source}}
$$

The solver also has to find the current through the source, so it adds
one unknown, `I(V1)` in this example.

The source contributes:

```text
node p KCL row:      +I(V1)
node n KCL row:      -I(V1)
branch row I(V1):    V(p) - V(n) = source value
```

That branch-current unknown is also why `I(V1)` can be saved or used as the
control current for [`F`](cccs.md) and [`H`](ccvs.md) sources.

See [How SpiceSharp Solves Circuits](solver/mna.md#modified-matrix-algorithm-step-by-step)
for a worked voltage-source matrix example.
