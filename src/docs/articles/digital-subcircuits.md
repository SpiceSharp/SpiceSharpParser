# Digital and 555 Subcircuit Library

**Part 1 of 3** · [All chapters](#guide-chapters) · [Next — Logic reference](digital-logic.md)

The optional [CustomComponents package](../../SpiceSharpParser.CustomComponents/README.md)
provides 27 reusable blocks, from simple logic gates to a 555 timer.
Their pins carry voltages. A logic high on a 5 V supply is close to
5 V, and a load can pull it lower.

## Read a gate connection

Consider a NAND gate powered from 5 V. It drives the output low only
when both inputs are high. This line connects one gate from
[`standard-digital.lib`](../../SpiceSharpParser.CustomComponents/Digital/Netlists/standard-digital.lib).

```spice
XU1 left right out supply 0 DIG_NAND2
```

Match the five nodes to the [pin table](#included-components) by position.

| Pin | Node here | Connection |
| --- | --- | --- |
| `A`, `B` | `left`, `right` | Two logic inputs |
| `Y` | `out` | Output to measure |
| `VDD` | `supply` | Positive supply, 5 V here |
| `VSS` | `0` | Ground |

For a complete simulation, run the [NAND gate program](../../../PROJECT_GUIDE.md#pure-spicesharp-gate-example).
It uses the same pin order in C#. Both inputs start at 5 V, so the
output reads about 0 V. Change one input to 0 V to make the output
go high. With the example's 10 kΩ load, expect about 4.975 V.

For other blocks, check the [truth tables](digital-logic.md#component-logic-reference)
and [parameter defaults](#model-parameter-defaults). For a timer, try
the [555 oscillator](../../../PROJECT_GUIDE.md#the-same-555-from-a-text-netlist).
The [subcircuit guide](subcircuit-library.md) explains how to load
definitions from your own library.

## Included Components

| API or kind | Subcircuit | Ordered pins |
| --- | --- | --- |
| DigitalGateKind.Buffer | DIG_BUF | A, Y, VDD, VSS |
| DigitalGateKind.Inverter | DIG_NOT | A, Y, VDD, VSS |
| DigitalGateKind.And2 | DIG_AND2 | A, B, Y, VDD, VSS |
| DigitalGateKind.Nand2 | DIG_NAND2 | A, B, Y, VDD, VSS |
| DigitalGateKind.Or2 | DIG_OR2 | A, B, Y, VDD, VSS |
| DigitalGateKind.Nor2 | DIG_NOR2 | A, B, Y, VDD, VSS |
| DigitalGateKind.Xor2 | DIG_XOR2 | A, B, Y, VDD, VSS |
| DigitalGateKind.Xnor2 | DIG_XNOR2 | A, B, Y, VDD, VSS |
| AddSchmittBuffer | DIG_SCHMITT_BUF | A, Y, VDD, VSS |
| AddSchmittInverter | DIG_SCHMITT_NOT | A, Y, VDD, VSS |
| AddTriStateBuffer | DIG_TRI_BUF | A, OE, Y, VDD, VSS |
| AddTriStateInverter | DIG_TRI_NOT | A, OE, Y, VDD, VSS |
| AddMultiplexer2 | DIG_MUX2 | D0, D1, S, Y, VDD, VSS |
| AddMultiplexer4 | DIG_MUX4 | D0, D1, D2, D3, S0, S1, Y, VDD, VSS |
| AddFullAdder | DIG_FULL_ADDER | A, B, CIN, SUM, COUT, VDD, VSS |
| AddDecoder2To4 | DIG_DEC2TO4 | A, B, EN, Y0, Y1, Y2, Y3, VDD, VSS |
| AddComparator | DIG_COMP | P, N, Y, VDD, VSS |
| AddOpenDrain | DIG_OPEN_DRAIN | A, Y, VDD, VSS |
| AddSetResetLatch / AddSetResetFlipFlop | DIG_SR_LATCH | S, R, Q, QB, VDD, VSS |
| AddDLatch | DIG_D_LATCH | D, EN, PRE, CLR, Q, QB, VDD, VSS |
| AddDFlipFlop | DIG_DFF | D, CLK, PRE, CLR, Q, QB, VDD, VSS |
| AddToggleFlipFlop | DIG_TFF | T, CLK, PRE, CLR, Q, QB, VDD, VSS |
| AddRegister4 | DIG_REG4 | D0, D1, D2, D3, CLK, CLR, OE, Q0, Q1, Q2, Q3, VDD, VSS |
| AddCounter4 | DIG_COUNTER4_UP | CLK, EN, CLR, Q0, Q1, Q2, Q3, CARRY, VDD, VSS |
| AddPhaseDetector | DIG_PHASE_DETECTOR | A, B, OUT, COM |
| AddCounter | DIG_COUNTER | CLK, RESET, Q, QB, VDD, VSS |
| AddTimer555 | TIMER555 | GND, TRIG, OUT, RESET, CTRL, THRESH, DISCH, VCC |

The TIMER555 ordering matches the standard package pin numbers 1 through 8.
RESET is active low. The SR latch is active high and reset dominant.

The digital A-device-derived entries are portable functional models based on
LTspice's public special-function behavior. With `UseCustomComponents()`
enabled, SpiceSharpParser accepts native eight-terminal A-device lines for
`SRFLOP`, `DFLOP`, `PHASEDET`, and `COUNTER`, then expands them through this
library. The other digital models remain programmatic subcircuit interfaces.
These functional models do not promise solver-identical waveforms.

Sample/hold, OTA, varistor, and modulator models are provided separately by
[AnalogSubcircuitLibrary](analog-subcircuits.md).

## Logic and Electrical Conventions

### When is a pin high?

For an ordinary logic input, measure the input and supply relative to
`VSS`. With `VDD=5 V`, `VSS=0 V` and the default threshold ratio
`VTH=0.5`, the threshold is 2.5 V.

| Input voltage | Logic state | Reason |
| --- | --- | --- |
| 2.4 V | 0 | Below the threshold |
| 2.5 V | 0 | The input must be strictly above the threshold |
| 2.6 V | 1 | Above the threshold |

In general, let `VS = V(VDD,VSS)` and `VX = V(X,VSS)`. The input is high
when `VX > VTH * VS`. The threshold follows the supply, and `VDD` must
be above `VSS`. An input resistance `RIN` connects the pin to `VSS`,
so an unconnected input tends toward low. The model uses electrical
voltages and currents throughout.

### Why does a high output fall short of the supply?

Most outputs drive through a resistance `ROUT`. With a load `RL` to
`VSS`, those resistances form a [voltage divider](netlist-basics.md).
In the NAND example a high output is about
`5 V × 10000 / (50 + 10000) = 4.975 V`. In general the voltage above
`VSS` is approximately `VS * RL / (ROUT + RL)`.

### When does the output change?

- `TPD` is the propagation delay before the internal drive changes.
  [`BVDelay`](voltage-delay.md) shifts pulses in time, including pulses
  shorter than `TPD`.
- `COUT` and any external capacitance `CL` take time to charge through
  `ROUT`. For a lightly loaded output, the approximate 10% to 90%
  rise time is `2.2 * ROUT * (COUT + CL)`.
- Use a [maximum transient step](tran.md#syntax) small enough to resolve
  both the delay and the edge. A short pulse may end before the output
  capacitance has fully charged.

### Which analysis should I use?

- [`.OP`](op.md) and [`.DC`](dc.md) calculate steady logic levels.
  Propagation delay has no effect on a steady output.
- [`.TRAN`](tran.md) shows switching delays, output edges, latch memory
  and 555 oscillation. Use a rising and falling input ramp to see the
  different switching thresholds of a Schmitt input.
- At startup a Schmitt input between its two thresholds has no previous
  state. `RHOLD` pulls its stored state low. The SR latch uses its `IC`
  setting when both controls are inactive.
- `.AC` and `.NOISE` describe small changes around one operating point.
  They cannot tell you when a logic output switches.

The VDD/VSS pins define thresholds and output levels, but these functional
behavioral models do not reproduce realistic supply current. Do not use the
current through the VDD source as an IC power-consumption prediction.

## Gate Parameters

Pass `DigitalGateParameters` to a gate method to override its defaults.
The C# snippets on this page assume a `Circuit` named `circuit` and a
loaded `digital` library. See [how to create both](digital-examples.md#programmatic-spicesharp-use).
In this example, a 5 V supply puts the switching threshold at 3.5 V.

```csharp
digital.AddBuffer(
    circuit,
    "XBUF",
    "input",
    "output",
    "vcc",
    "0",
    new DigitalGateParameters
    {
        LogicThresholdRatio = 0.7,
        PropagationDelay = 6e-9,
        InputResistance = 1e9,
        OutputResistance = 25.0,
        OutputCapacitance = 4e-12,
    });
```

| Property | SPICE parameter | Default | Meaning |
| --- | --- | --- | --- |
| LogicThresholdRatio | VTH | 0.5 | Threshold fraction of the VDD-to-VSS span |
| PropagationDelay | TPD | 10 ns | Transport delay |
| InputResistance | RIN | 1 GOhm | Resistance from each input to VSS |
| OutputResistance | ROUT | 50 ohms | Series output resistance |
| OutputCapacitance | COUT | 5 pF | Output capacitance to VSS |

For a positive supply span, an input is high when V(A,VSS) is greater than
VTH times V(VDD,VSS). With a capacitive load CL, the approximate 10%-to-90%
edge time is 2.2 times ROUT times (COUT + CL).

Multiplexers, the full adder, and the decoder use these same gate parameters.
`DIG_MUX2` selects D0 for S=0 and D1 for S=1. `DIG_MUX4` treats S0 as the
least-significant select bit. The decoder uses A as its least-significant
address bit, has an active-high EN input, and drives all outputs low while
disabled.

## Schmitt Parameters and Startup

Pass `DigitalSchmittParameters` to either Schmitt add method:

| Property | SPICE parameter | Default | Meaning |
| --- | --- | ---: | --- |
| RisingThresholdRatio | VTH_RISE | 0.65 | Low-to-high threshold fraction |
| FallingThresholdRatio | VTH_FALL | 0.35 | High-to-low threshold fraction |
| PropagationDelay | TPD | 10 ns | Transport delay |
| InputResistance | RIN | 1 GOhm | Input loading to VSS |
| OutputResistance | ROUT | 50 ohms | Series output resistance |
| OutputCapacitance | COUT | 5 pF | Output capacitance to VSS |
| StateResistance | RSTATE | 1 kOhm | State acquisition resistance |
| HoldResistance | RHOLD | 1 TOhm | State retention and DC path |
| StateCapacitance | CMEM | 1 pF | State storage capacitance |

The rising ratio must be greater than the falling ratio. Between thresholds,
the model retains its previous state. If an operating-point calculation starts
inside the band without prior history, RHOLD resolves the buffer low and the
inverter high. This is deterministic functional initialization, not a physical
power-up guarantee.

## Tri-State Parameters and Bus Semantics

Pass `DigitalTriStateParameters` to either tri-state add method:

| Property | SPICE parameter | Default | Meaning |
| --- | --- | ---: | --- |
| LogicThresholdRatio | VTH | 0.5 | Data and OE switching fraction |
| PropagationDelay | TPD | 10 ns | Data and enable transport delay |
| InputResistance | RIN | 1 GOhm | Input loading to VSS |
| OnResistance | RON | 50 ohms | Enabled drive resistance |
| OffResistance | ROFF | 1 TOhm | Disabled leakage resistance |
| OutputCapacitance | COUT | 5 pF | Output capacitance to VSS |

OE is active high for both models; the inverter changes data polarity only.
The disabled output is represented electrically by ROFF and COUT. External
bias therefore controls the bus, and two enabled opposing drivers settle to a
finite contention voltage. `OffResistance` must be greater than
`OnResistance`.

Both typed parameter objects validate ratios, finite values, positive passive
values, and parameter relationships before the target circuit is changed.

## Sequential Parameters

`AddDLatch`, the typed `AddDFlipFlop` overload, `AddToggleFlipFlop`,
`AddRegister4`, and `AddCounter4` accept `DigitalSequentialParameters`.

| Property | SPICE parameter | Default | Applies to |
| --- | --- | ---: | --- |
| LogicThresholdRatio | VTH | 0.5 | All sequential models |
| PropagationDelay | TPD | 10 ns | All sequential models |
| InputResistance | RIN | 1 GOhm | All sequential models |
| OutputResistance | ROUT | 50 Ohm | All sequential models |
| DisabledOutputResistance | ROFF | 1 TOhm | Four-bit register only |
| OutputCapacitance | COUT | 5 pF | All sequential models |
| StateResistance | RSTATE | Model-specific | All sequential models |
| StateCapacitance | CMEM | 1 pF | All sequential models |
| InitialValue | IC | 0 | 0..1 or 0..15 by model |
| AsynchronousPriority | PRE_PRIORITY | Clear | D latch, DFF, and TFF |

Ratios must be strictly between zero and one. Resistances and capacitances must
be positive, delay must be nonnegative, and register `ROFF` must be greater than
`ROUT`. Validation occurs before the circuit is mutated. The existing raw DFF
overload remains available for advanced SPICE-expression overrides.

## Model Parameter Defaults

Gate, Schmitt, tri-state, and sequential facade methods use the typed parameter
classes described above. Comparator, SR latch, open-drain, phase detector,
divide-by-N counter, and timer methods accept an
`IReadOnlyDictionary<string, string>` of raw SPICE values. Import
`System.Collections.Generic` for the dictionary in this example.

```csharp
digital.AddComparator(
    circuit,
    "XCMP",
    "sense",
    "reference",
    "comparison",
    "vcc",
    "0",
    new Dictionary<string, string>
    {
        ["VOFF"] = "10m",
        ["TPD"] = "25n",
    });
```

| Subcircuit | Parameters and defaults |
| --- | --- |
| DIG_SCHMITT_BUF, DIG_SCHMITT_NOT | VTH_RISE=0.65, VTH_FALL=0.35, TPD=10n, RIN=1G, ROUT=50, COUT=5p, RSTATE=1k, RHOLD=1T, CMEM=1p |
| DIG_TRI_BUF, DIG_TRI_NOT | VTH=0.5, TPD=10n, RIN=1G, RON=50, ROFF=1T, COUT=5p |
| DIG_MUX2, DIG_MUX4, DIG_FULL_ADDER, DIG_DEC2TO4 | VTH=0.5, TPD=10n, RIN=1G, ROUT=50, COUT=5p |
| DIG_COMP | VOFF=0, TPD=10n, RIN=1G, ROUT=50, COUT=5p |
| DIG_OPEN_DRAIN | VTH=0.5, RIN=1G, RON=10, ROFF=1T, COUT=5p |
| DIG_SR_LATCH | VTH=0.5, TPD=10n, RIN=1G, ROUT=50, COUT=5p, RSTATE=1k, CMEM=1p, IC=0 |
| DIG_D_LATCH, DIG_DFF, DIG_TFF | VTH=0.5, TPD=10n, RIN=1G, ROUT=50, COUT=5p, RSTATE=10, CMEM=1p, IC=0, PRE_PRIORITY=0 |
| DIG_REG4 | VTH=0.5, TPD=10n, RIN=1G, ROUT=50, ROFF=1T, COUT=5p, RSTATE=10, CMEM=1p, IC=0 |
| DIG_COUNTER4_UP | VTH=0.5, TPD=10n, RIN=1G, ROUT=50, COUT=5p, RSTATE=1m, CMEM=1p, IC=0 |
| DIG_PHASE_DETECTOR | REF=0.5, IOUT=100u, VHIGH=10, VLOW=-10, RIN=1G, ROUT=1T, RCLAMP=1, COUT=1p, RSTATE=10, CMEM=1p |
| DIG_COUNTER | CYCLES=2, DUTY=0.5, VTH=0.5, RIN=1G, ROUT=50, COUT=5p, RSTATE=1m, CMEM=1p |
| TIMER555 | TPD=100n, RIN=1G, ROUT=20, COUT=2n, RDIS=10, ROFF=1T, RDIV=5k |

VOFF is the comparator differential offset. RON and RDIS set enabled
pull-down resistance; ROFF sets leakage in the released state. RSTATE and CMEM
set state-transition dynamics. The SR latch, DFF, phase detector, and counter
use ideal integration state during hold rather than an artificial retention
resistor. TIMER555's COUT intentionally shapes the
otherwise ideal behavioral output edge; it is not a physical pin capacitance.

## Scope and Limitations

These are functional mixed-signal models. TIMER555 is suitable for topology,
timing, priority, and control-loop experiments, but it is not a transistor-level
model of a particular NE555 or TLC555. It does not reproduce supply current,
output-current limits, saturation curves, exact input bias, temperature drift,
noise, recovery behavior, or every data-sheet tolerance. The digital blocks do
not model unknown states, metastability, protection structures, or logic-family
input/output curves. Use a vendor macro-model or transistor model when those
effects are acceptance criteria.

The architecture and one-third/two-thirds thresholds follow the
[TI NE555 data sheet](https://www.ti.com/lit/ds/symlink/ne555.pdf) and the
[TI TLC555 data sheet](https://www.ti.com/lit/ds/symlink/tlc555m.pdf). The
Schmitt and tri-state functional contracts are informed by the
[TI SN74HC14 data sheet](https://www.ti.com/lit/ds/symlink/sn74hc14.pdf) and
[TI SN74HC125 data sheet](https://www.ti.com/lit/ds/symlink/sn74hc125.pdf).
These generic models do not claim either device's exact voltage or timing
limits. The
underlying primitives are supported by SpiceSharp's
[behavioral components](https://spicesharp.github.io/SpiceSharp/api/index.html)
and
[voltage delay](https://spicesharp.github.io/SpiceSharp/api/SpiceSharp.Components.VoltageDelay.html).

## Guide chapters

1. **[Connections and parameters](#read-a-gate-connection)**\
   [NAND example](#read-a-gate-connection) · [Pin order](#included-components) · [Logic levels](#logic-and-electrical-conventions) · [Parameter defaults](#model-parameter-defaults)
2. **[Digital truth tables and 555 timer behavior](digital-logic.md)**\
   <a id="component-logic-reference"></a>[Table notation](digital-logic.md#component-logic-reference) ·
   <a id="buffer-and-inverter"></a>[Buffers and inverters](digital-logic.md#buffer-and-inverter) ·
   <a id="two-input-boolean-gates"></a>[Two-input gates](digital-logic.md#two-input-boolean-gates) ·
   <a id="schmitt-buffer-and-inverter"></a>[Schmitt inputs](digital-logic.md#schmitt-buffer-and-inverter) ·
   <a id="tri-state-buffer-and-inverter"></a>[Tri-state outputs](digital-logic.md#tri-state-buffer-and-inverter) ·
   <a id="2-to-1-multiplexer"></a>[2-to-1 multiplexer](digital-logic.md#2-to-1-multiplexer) ·
   <a id="4-to-1-multiplexer"></a>[4-to-1 multiplexer](digital-logic.md#4-to-1-multiplexer) ·
   <a id="one-bit-full-adder"></a>[Full adder](digital-logic.md#one-bit-full-adder) ·
   <a id="active-high-2-to-4-decoder"></a>[Decoder](digital-logic.md#active-high-2-to-4-decoder) ·
   <a id="differential-comparator"></a>[Comparator](digital-logic.md#differential-comparator) ·
   <a id="active-high-open-drain-driver"></a>[Open drain](digital-logic.md#active-high-open-drain-driver) ·
   <a id="reset-dominant-sr-latch"></a>[SR latch](digital-logic.md#reset-dominant-sr-latch) ·
   <a id="d-latch"></a>[D latch](digital-logic.md#d-latch) ·
   <a id="positive-edge-d-and-t-flip-flops"></a>[D and T flip-flops](digital-logic.md#positive-edge-d-and-t-flip-flops) ·
   <a id="four-bit-register"></a>[Register](digital-logic.md#four-bit-register) ·
   <a id="four-bit-synchronous-up-counter"></a>[Up counter](digital-logic.md#four-bit-synchronous-up-counter) ·
   <a id="divide-by-n-counter"></a>[Divide-by-N counter](digital-logic.md#divide-by-n-counter) ·
   <a id="phase-detector"></a>[Phase detector](digital-logic.md#phase-detector) ·
   <a id="functional-555-timer"></a>[555 timer](digital-logic.md#functional-555-timer)
3. **[Building digital circuits and a 555 oscillator in C#](digital-examples.md)**\
   <a id="programmatic-spicesharp-use"></a>[Build the timer](digital-examples.md#programmatic-spicesharp-use) ·
   <a id="555-astable-configuration-and-timing"></a>[555 timing](digital-examples.md#555-astable-configuration-and-timing) ·
   <a id="milestone-a-routing-example"></a>[Routing](digital-examples.md#milestone-a-routing-example) ·
   <a id="milestone-b-clocked-state-example"></a>[Clocked state](digital-examples.md#milestone-b-clocked-state-example) ·
   <a id="mixing-with-spicesharpparser-custom-components"></a>[Custom components](digital-examples.md#mixing-with-spicesharpparser-custom-components) ·
   <a id="ltspice-a-device-compatibility"></a>[LTspice tests](digital-examples.md#ltspice-a-device-compatibility)

**Part 1 of 3** · [All chapters](#guide-chapters) · [Next — Logic reference](digital-logic.md)
