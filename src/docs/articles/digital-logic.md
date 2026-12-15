# Digital truth tables and 555 timer behavior

**Part 2 of 3** · [Overview](digital-subcircuits.md#guide-chapters) · [Previous — Connections and parameters](digital-subcircuits.md) · [Next — Digital circuits in C#](digital-examples.md)

Use the [pin list](digital-subcircuits.md#included-components) to match each node in a netlist to its signal name.
For the [NAND example](digital-subcircuits.md#read-a-gate-connection), find the row with both inputs high in the
[two-input gate table](#two-input-boolean-gates). The NAND column gives `0`, so the output
should be close to the negative supply.

## Component Logic Reference

In the following tables, `0` and `1` are thresholded logic states, `X` means
either input state, and `Z` means the electrical high-impedance approximation
described in the tri-state section.

### Buffer and Inverter

`DIG_BUF` copies A to Y. `DIG_NOT` complements A.

| A | `DIG_BUF` Y | `DIG_NOT` Y |
| ---: | ---: | ---: |
| 0 | 0 | 1 |
| 1 | 1 | 0 |

```text
DIG_BUF: Y = A
DIG_NOT: Y = NOT A
```

Both use the ordinary threshold, delay, input resistance, and finite output
stage described in [logic and electrical conventions](digital-subcircuits.md#logic-and-electrical-conventions).

### Two-Input Boolean Gates

| A | B | AND | NAND | OR | NOR | XOR | XNOR |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | 0 | 0 | 1 | 0 | 1 | 0 | 1 |
| 0 | 1 | 0 | 1 | 1 | 0 | 1 | 0 |
| 1 | 0 | 0 | 1 | 1 | 0 | 1 | 0 |
| 1 | 1 | 1 | 0 | 1 | 0 | 0 | 1 |

```text
DIG_AND2:  Y = A AND B
DIG_NAND2: Y = NOT (A AND B)
DIG_OR2:   Y = A OR B
DIG_NOR2:  Y = NOT (A OR B)
DIG_XOR2:  Y = A XOR B
DIG_XNOR2: Y = NOT (A XOR B)
```

XOR is high when exactly one input is high. XNOR is high when the two inputs
have equal logic states.

### Schmitt Buffer and Inverter

`DIG_SCHMITT_BUF` and `DIG_SCHMITT_NOT` use two thresholds and an internal
remembered state `M`:

| Input condition | Next remembered state `M` |
| --- | ---: |
| `V(A,VSS) > VTH_RISE * VS` | 1 |
| `V(A,VSS) < VTH_FALL * VS` | 0 |
| Between or exactly on the thresholds | Previous `M` |

```text
DIG_SCHMITT_BUF: Y = M
DIG_SCHMITT_NOT: Y = NOT M
```

With the defaults, the rising and falling thresholds are 0.65 and 0.35 of the
supply span: 3.25 V and 1.75 V for a 5 V supply. A rising input must cross the
upper threshold to set the state. It can then move or become noisy anywhere in
the hysteresis band without changing the output. Only a fall below the lower
threshold clears the state.

`RSTATE` and `CMEM` control how quickly the internal state is acquired after a
threshold crossing. Their default time constant is 1 ns. `RHOLD` and `CMEM`
control retention inside the band; their default time constant is 1 second.
Retention is therefore long but not mathematically infinite. A simulation
that remains inside the band for a substantial fraction of that time can see
the stored high state decay.

An operating-point calculation with A initially inside the band has no prior
history. `RHOLD` then resolves `M=0`, so the buffer starts low and the inverter
starts high. This deterministic startup rule is a modeling choice, not a
logic-family power-up guarantee. Typed parameters require
`VTH_RISE > VTH_FALL`.

### Tri-State Buffer and Inverter

OE is active high for both components. `DIG_TRI_NOT` inverts the data but does
not invert OE.

| OE | A | `DIG_TRI_BUF` Y | `DIG_TRI_NOT` Y |
| ---: | ---: | ---: | ---: |
| 0 | X | Z | Z |
| 1 | 0 | 0 | 1 |
| 1 | 1 | 1 | 0 |

Here Z is not a separate logical value. When disabled, the output still has
`ROFF` to VSS and `COUT` to VSS. With the default `ROFF=1 TOhm`, external
bias normally determines the output voltage. For a pull-up `RPULL` to VDD:

```text
V(Y,VSS) approximately equals VS * ROFF / (RPULL + ROFF)
```

When enabled, the selected rail drives Y through `RON`; the very weak `ROFF`
path remains present. Data and OE are thresholded and delayed independently by
the same `TPD`. A data transition while enabled and an enable/disable
transition therefore both take the configured transport delay, followed by
the output RC response.

Finite `RON` makes contention solvable. Two equal drivers commanding opposite
rails settle near half the supply span; ignoring other loads, their contention
current is approximately `VS / (RON_HIGH + RON_LOW)`. This is useful for
topology studies but is not a thermal or damage model. Typed parameters require
`ROFF > RON`.

### 2-to-1 Multiplexer

`DIG_MUX2` is a digital selector, not an analog switch. It thresholds the
selected data input and regenerates a VDD/VSS output.

| S | Selected input | Y |
| ---: | --- | ---: |
| 0 | D0 | D0 |
| 1 | D1 | D1 |

```text
Y = (NOT S AND D0) OR (S AND D1)
```

### 4-to-1 Multiplexer

S0 is the least-significant select bit and S1 is the most-significant bit.

| S1 | S0 | Selected input | Y |
| ---: | ---: | --- | ---: |
| 0 | 0 | D0 | D0 |
| 0 | 1 | D1 | D1 |
| 1 | 0 | D2 | D2 |
| 1 | 1 | D3 | D3 |

Equivalently, the selected index is `2*S1 + S0`. Like `DIG_MUX2`, this block
regenerates logic levels rather than passing an analog voltage.

### One-Bit Full Adder

`DIG_FULL_ADDER` adds A, B, and carry input CIN. SUM is the low-order result
bit and COUT is the carry into the next bit position.

```text
SUM  = A XOR B XOR CIN
COUT = (A AND B) OR (A AND CIN) OR (B AND CIN)
```

| A | B | CIN | SUM | COUT |
| ---: | ---: | ---: | ---: | ---: |
| 0 | 0 | 0 | 0 | 0 |
| 0 | 0 | 1 | 1 | 0 |
| 0 | 1 | 0 | 1 | 0 |
| 0 | 1 | 1 | 0 | 1 |
| 1 | 0 | 0 | 1 | 0 |
| 1 | 0 | 1 | 0 | 1 |
| 1 | 1 | 0 | 0 | 1 |
| 1 | 1 | 1 | 1 | 1 |

COUT is the three-input majority function: it is high when at least two inputs
are high. SUM and COUT have separate delayed, finite-impedance output stages.
In this subcircuit, `COUT` is also the name of the output-capacitance parameter.
Context distinguishes them: the fifth ordered node is the carry pin, while
`COUT=...` after the instance nodes overrides the capacitance applied to both
SUM and the carry output.

### Active-High 2-to-4 Decoder

`DIG_DEC2TO4` converts the two-bit address `(B,A)` into one of four active-high
outputs. A is the least-significant address bit. EN is active high.

| EN | B | A | Y0 | Y1 | Y2 | Y3 |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | X | X | 0 | 0 | 0 | 0 |
| 1 | 0 | 0 | 1 | 0 | 0 | 0 |
| 1 | 0 | 1 | 0 | 1 | 0 | 0 |
| 1 | 1 | 0 | 0 | 0 | 1 | 0 |
| 1 | 1 | 1 | 0 | 0 | 0 | 1 |

```text
Y0 = EN AND NOT B AND NOT A
Y1 = EN AND NOT B AND A
Y2 = EN AND B AND NOT A
Y3 = EN AND B AND A
```

All four outputs have independent delayed, finite-impedance stages. This is a
decoder only; there is no active-low output or demultiplexer polarity hidden
in the model.

### Differential Comparator

`DIG_COMP` does not use `VTH`. Its decision is based directly on the
differential input voltage:

```text
Y = 1 when V(P,N) > VOFF
Y = 0 otherwise
```

`VOFF` is in volts and defaults to zero. At exact equality the output is low.
Positive `VOFF` means P must exceed N by more than that amount; negative
`VOFF` shifts the decision in the opposite direction. The output is still
regenerated to VDD/VSS and uses `TPD`, `ROUT`, and `COUT`.

The comparator has no hysteresis. Use a Schmitt block or external feedback if
a noisy or slowly moving input must not chatter around the decision point.

### Active-High Open-Drain Driver

`DIG_OPEN_DRAIN` can pull Y toward VSS but cannot drive it high.

| A | Output stage | Expected Y with an external pull-up |
| ---: | --- | --- |
| 0 | Released through `ROFF` | High |
| 1 | Pull-down through `RON` | Low |

An external pull-up or another driving element is required to establish a high
level. With a pull-up `RPULL` to VDD, the enabled low is approximately:

```text
V(Y,VSS) approximately equals VS * RON / (RPULL + RON)
```

Multiple open-drain outputs can share a pull-up to form wired-AND logic in
positive logic: the bus is high only when every driver is released. This model
has no `TPD` parameter; its input decision changes the conductance immediately,
while `COUT` and the external network determine the voltage transition.

### Reset-Dominant SR Latch

S and R are active high. R has priority when both controls are asserted.

| S | R | Next Q | Next QB | Meaning |
| ---: | ---: | ---: | ---: | --- |
| 0 | 0 | Previous Q | Previous QB | Hold |
| 1 | 0 | 1 | 0 | Set |
| 0 | 1 | 0 | 1 | Reset |
| 1 | 1 | 0 | 1 | Reset dominates |

Q and QB are generated as complements of one internal remembered state and
then pass through matching delayed output stages. `RSTATE`/`CMEM` control state
acquisition. During hold, the ideal integration state has no artificial
resistive leakage, so it remains stable until another input event.

If an operating-point calculation starts with S=R=0 and no prior state, `IC`
selects the deterministic initial state. The model is functional; it does not
model metastability or an indeterminate forbidden state.

### D Latch

`DIG_D_LATCH` is transparent while active-high EN is asserted. Q follows the
thresholded D input after `TPD`; when EN is low, the stored state is unchanged.
QB is always the complement of the valid stored state.

PRE and CLR are asynchronous and active high. The default `PRE_PRIORITY=0`
makes clear dominant when both controls are asserted. Set `PRE_PRIORITY=1`, or
use `DigitalAsynchronousPriority.Preset`, to make preset dominant. `IC=0` or
`IC=1` selects deterministic startup when neither asynchronous input is active.

### Positive-Edge D and T Flip-Flops

`DIG_DFF` captures D on the positive clock edge. `DIG_TFF` toggles on that edge
when T is high and holds when T is low. Both use the same PRE, CLR, priority,
initialization, threshold, delay, and finite-output conventions as the D latch.

The models use complementary master/slave tracking rather than a timed edge
aperture. They are deterministic functional models: no physical setup time,
hold time, metastability window, or violation waveform is claimed. Use a
transient maximum step below `TPD` and the expected edge time.

### Four-Bit Register

`DIG_REG4` captures D3..D0 on the positive clock edge. D0 and Q0 are the
least-significant bits. Active-high CLR asynchronously stores zero. Active-high
OE controls only the output stage; disabling OE does not erase the stored word.

With OE low, each output retains `COUT` to VSS and `ROFF` to VSS. This is an
electrical high-impedance approximation, so an external pull-up, pull-down, or
bus driver determines the pin voltage. `IC` accepts decimal values 0 through
15 and initializes the complete word.

### Four-Bit Synchronous Up Counter

`DIG_COUNTER4_UP` increments once on each positive clock edge while EN is high.
It holds while EN is low, asynchronously returns to zero while CLR is high, and
rolls over from 15 to 0. Q0 is the least-significant bit.

CARRY is high when EN is high and the stored count is 15. It is a terminal-count
indication suitable for deciding when a following stage should advance; it is
not a narrow pulse. `IC` accepts values 0 through 15.

### Divide-by-N Counter

`DIG_COUNTER` starts with Q high. Each rising clock edge advances the
count modulo `CYCLES`. An active-high RESET returns it to zero. Set
`CYCLES=4` and `DUTY=0.5` for two high and two low counts per cycle.
QB is the complement of Q. See the [clock divider](a-devices.md#counter)
for a complete netlist and the [duty calculation](a-devices.md#counter-duty-cycle)
for noninteger high counts.

### Phase Detector

`DIG_PHASE_DETECTOR` has a current output. A rising edge on A before B
sources current into OUT. An edge on B before A sinks current from OUT.
The next edge on the other input ends the pulse. With a resistive load
to COM, the voltage change is approximately `IOUT * RLOAD` in magnitude
within the clamp limits. See the [phase detector example](a-devices.md#phase-detector).

### Functional 555 Timer

`TIMER555` is composed from the comparator, reset-dominant SR latch, buffer,
and open-drain primitives. Its ordered pins match the standard eight-pin
package:

| Position | Pin | Function in this model |
| ---: | --- | --- |
| 1 | GND | Local reference for all thresholds and outputs |
| 2 | TRIG | Sets the latch when below the lower reference |
| 3 | OUT | Buffered Q output: high while the latch is set |
| 4 | RESET | Active when below half of the VCC-to-GND span |
| 5 | CTRL | Upper threshold reference and divider tap |
| 6 | THRESH | Resets the latch when above CTRL |
| 7 | DISCH | Open-drain pull-down, enabled while OUT is low |
| 8 | VCC | Positive supply and upper output rail |

Three equal `RDIV` resistors form the default references. With CTRL unloaded,
CTRL settles at two-thirds of VCC and the internal lower reference `REFLO`
settles at one-third. Driving CTRL externally moves the upper threshold and,
through the lower divider resistors, the trigger threshold. With an ideal stiff
CTRL voltage, `REFLO` is approximately half of CTRL.

The functional control priority is:

| Priority | Analog condition | Latch action | OUT | DISCH |
| ---: | --- | --- | --- | --- |
| 1 | `V(RESET,GND) < 0.5 * V(VCC,GND)` | Reset | Low | Pulls low |
| 2 | RESET inactive and `V(TRIG,GND) < V(REFLO,GND)` | Set | High | Released |
| 3 | No trigger and `V(THRESH,GND) > V(CTRL,GND)` | Reset | Low | Pulls low |
| 4 | None of the above | Hold | Previous | Pulls low if OUT is low, otherwise released |

RESET therefore overrides TRIG, and TRIG overrides THRESH if both comparator
conditions are true. Comparisons are strict. A floating RESET is pulled toward
GND by `RIN`, so tie RESET high when the timer should operate normally.

OUT is a push-pull functional output with `ROUT` and `COUT`. DISCH is an
open-drain output using `RDIS` when enabled and `ROFF` when released. The timer
parameter `TPD` is passed to multiple internal stages; it is not a single
guaranteed pin-to-pin delay. A trigger or threshold event passes through a
comparator, latch, and possibly output buffer, so the observed OUT delay can be
several `TPD` intervals plus state and output RC response.

**Part 2 of 3** · [Overview](digital-subcircuits.md#guide-chapters) · [Previous — Connections and parameters](digital-subcircuits.md) · [Next — Digital circuits in C#](digital-examples.md)
