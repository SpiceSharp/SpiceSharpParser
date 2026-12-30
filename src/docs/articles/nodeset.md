# .NODESET Statement

Use `.NODESET` to suggest a starting voltage when the solver has trouble
finding a [DC operating point](op.md). The suggestion is a **guess**.
Always check the final voltage. To start a transient at a specific
voltage, use [`.IC`](ic.md).

## Syntax

```
.NODESET V(<node1>)=<value> [V(<node2>)=<value> ...]
```

| Parameter | Description |
|-----------|-------------|
| `V(<node>)` | Node name wrapped in `V()` |
| `value` | Suggested initial voltage |

## Example

```spice
.NODESET V(OUT)=5 V(MID)=2.5
```

Here the solver starts with suggestions of 5 V at OUT and 2.5 V at MID.
It can move both values as it solves the circuit.

## Typical Usage

In a symmetric circuit, a starting guess alone cannot guarantee a particular
state. Inspect both outputs after the solve.

```spice
Bistable circuit
R1 VCC OUT1 10k
R2 VCC OUT2 10k
Q1 OUT1 OUT2 0 NPN_MODEL
Q2 OUT2 OUT1 0 NPN_MODEL
V1 VCC 0 5
.model NPN_MODEL NPN(Is=1e-14 Bf=100)
.NODESET V(OUT1)=5 V(OUT2)=0.2
.OP
.SAVE V(OUT1) V(OUT2)
.END
```

With the default settings, this example can converge to about 0.633 V at
both outputs despite the asymmetric guesses. To study startup from a specific
pair of voltages, use [`.IC`](ic.md) with a [transient analysis](tran.md).

<a id="mna-view"></a>

## How the initial guess affects convergence

In [modified nodal analysis](solver/mna.md) (MNA), Newton iteration refines the voltage
guesses until the circuit equations are satisfied within the solver's
tolerances. Choose the statement based on when the voltage should apply.

| Statement | MNA effect |
|-----------|------------|
| `.NODESET` | Initial guess for Newton, solver may move away from it. |
| [`.IC`](ic.md) without `UIC` | Constrains the initial operating-point solve for `.TRAN`. |
| `.IC` with `UIC` | Seeds the transient state directly, skipping the initial operating-point solve. |
| Voltage source | Actual branch equation that forces a voltage. |

Use `.NODESET` for convergence help in circuits with multiple possible
operating points, such as latches and bistable transistor circuits.

For the Newton loop, see
[How SpiceSharp Solves Circuits](solver/linearization.md#example-diode-linearization).
