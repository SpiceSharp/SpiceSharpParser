# T — Lossless Transmission Line

A `T` line carries a signal between two pairs of nodes. For example,
`T1 IN 0 OUT 0 Z0=50 TD=1n` connects `IN` and `OUT` with a 50 Ω line.
Both ends use ground as their reference. A pulse takes 1 ns to travel
from one end to the other, and a reflection takes another 1 ns to return.

## Typical Usage

A matched load has the same resistance as the line's characteristic
impedance `Z0`. Compare `V(LINE_IN)` and `V(LINE_OUT)` in this circuit.

![V1 drives LINE_IN through a 50 Ω source resistor. The 50 Ω line T1 ends at LINE_OUT with a 50 Ω load to ground.](../figures/transmission-line-schematic.svg)

```spice
Transmission line with matched load
V1 IN 0 PULSE(0 1 0 0.1n 0.1n 5n 20n)
RS IN LINE_IN 50
T1 LINE_IN 0 LINE_OUT 0 Z0=50 TD=1n
RL LINE_OUT 0 50
.TRAN 0.01n 10n 0.01n
.SAVE V(LINE_IN) V(LINE_OUT)
.END
```

`RS` and the 50 Ω line divide the 1 V pulse in half. The matched load
absorbs the pulse without a reflection.

![Both pulses reach 0.5 V. The rising edge at LINE_OUT crosses 0.25 V about 1 ns after the edge at LINE_IN.](../figures/transmission-line-plot.svg)

The dots mark the halfway point of each rising edge. Their horizontal
separation is the line delay, **1 ns**. The third number in
[`.TRAN`](tran.md) caps the internal step at 10 ps, giving at least ten
steps across each 100 ps edge.

## Syntax

```
T<name> <port1+> <port1-> <port2+> <port2-> Z0=<impedance> TD=<delay>
```

| Parameter | Description |
|-----------|-------------|
| `port1+`, `port1-` | Port 1 (input) nodes |
| `port2+`, `port2-` | Port 2 (output) nodes |
| `Z0` or `ZO` | Characteristic impedance in ohms |
| `TD` | One-way propagation delay in seconds |

## Examples

```spice
* 50-ohm line with 1ns delay
T1 IN 0 OUT 0 Z0=50 TD=1e-9

* Impedance matching
T2 A 0 B 0 Z0=75 TD=5e-9
```

## Notes

- The lossless model assumes zero series resistance and zero shunt conductance.
- Choose a maximum time step small enough to resolve both the line delay and the fastest edge.
- To copy a voltage after a delay without modeling a return wave, use [BVDelay](voltage-delay.md).

<a id="mna-view"></a>

## How the equations connect the two ports

In [modified nodal analysis](solver/mna.md) (MNA), each end of the line contributes an
equation relating its voltage and current. During a transient solve, the
equation uses the wave that left the other end one `TD` earlier.

The solver puts the terms for the current timestep into the matrix and
the known delayed values on the right-hand side. It records new waveform
history only when it accepts the timestep.

For the detailed equations, see
[How SpiceSharp Solves Circuits](solver/device-stamps.md#t-lossless-transmission-line).
