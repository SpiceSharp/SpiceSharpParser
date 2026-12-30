# .IC Statement

Use `.IC` to start a [transient analysis](tran.md) at a known node voltage.
For example, you can start a capacitor discharged even when the supply
is already on. You can use `.IC` with or without `UIC` (use initial
conditions).

## Typical Usage

```spice
Capacitor charging
R1 IN OUT 10k
C1 OUT 0 1u
V1 IN 0 10
.IC V(OUT)=0
.TRAN 10u 50m 10u
.SAVE V(OUT)
.MEAS TRAN v_tau FIND V(OUT) AT=10m
.END
```

The time constant is $RC = 10\,\mathrm{k}\Omega \times 1\,\mu\mathrm{F} = 10$ ms.
The [`.MEAS`](meas.md) line reads the voltage at that time and stores it
as `v_tau`. Expect **6.32 V**, about 63% of the supply.
If you remove `.IC`, the operating-point solve starts the capacitor at 10 V
and there is no charging curve.

## Syntax

```
.IC V(<node1>)=<value> [V(<node2>)=<value> ...]
```

| Parameter | Description |
|-----------|-------------|
| `V(<node>)` | Node name wrapped in `V()` |
| `value` | Initial voltage at that node |

## Examples

```spice
.IC V(OUT)=0 V(MID)=2.5

.IC V(1)=5 V(2)=0 V(3)=3.3
```

## Notes

- `.IC` accepts single-node voltage assignments. It does not set the result of a separate [`.OP`](op.md) analysis.
- For an initial guess to help DC convergence, use [`.NODESET`](nodeset.md).
- With `UIC`, a device can also specify its own initial condition, as in `C1 1 0 1u IC=5`.

<a id="mna-view"></a>

## How UIC changes the initial solution

The `UIC` option changes how the solver initializes the other node
voltages in the [modified nodal analysis](solver/mna.md) (MNA) equations.

| Transient startup | What SpiceSharp does |
|---|---|
| `.TRAN` without `UIC` | Applies the specified voltages while solving the initial operating point, then releases these constraints for the transient. |
| `.TRAN` with `UIC` | Skips the operating-point solve and copies the specified voltages into the initial solution before devices initialize their state. |

In either case, `.IC V(OUT)=0` starts a capacitor from `OUT` to ground at
0 V. For a capacitor between two non-ground nodes, its starting voltage is
the difference between their voltages.

See [.TRAN](tran.md#mna-view) and
[Transient Integration Methods](transient-examples.md#worked-example-8-uic-initial-conditions)
for how initial conditions seed transient history.
