# K — Mutual Inductance

Use `K1 L1 L2 0.99` to couple two [inductors](inductor.md). A change in
current in one winding induces a voltage in the other. The `K` line
references component names, so define the winding nodes on `L1` and `L2`.

## Transformer Turns Ratio

Here the primary `L1` is 100 mH and the secondary `L2` is 1 mH.
The inductance ratio is 100, so the turns ratio is its square root, 10.

$$
n = \sqrt{\frac{L_1}{L_2}}
$$

```spice
Transformer with a 10 to 1 turns ratio
V1 DRIVE 0 AC 1
R1 DRIVE IN 1
L1 IN 0 100m
L2 OUT 0 1m
K1 L1 L2 0.999
.AC DEC 1 1k 10k
.SAVE AC VM(IN) VM(OUT)
.END
```

With the secondary unloaded, the expected voltage ratio is `k / n`.
At 1 kHz, the primary sees almost 1 V and the secondary about 99.9 mV.
The coefficient `0.999` allows a small amount of leakage. Even with perfect
coupling, the finite primary inductance still draws magnetizing current.

## Syntax

```
K<name> <L1_name> <L2_name> <coupling_coefficient>
```

| Parameter | Description |
|-----------|-------------|
| `L1_name` | Name of the first inductor |
| `L2_name` | Name of the second inductor |
| `coupling_coefficient` | Dimensionless coupling factor `k`. Use a value from −1 to 1 for a physical pair. |

A coefficient of zero means no coupling. A value of 1 gives perfect
coupling with the first node of each winding at the same polarity.
Reverse the nodes of one winding to reverse the induced voltage. To see
the change in an [AC sweep](ac.md), compare `VP(OUT)` (phase) as well
as `VM(OUT)` (magnitude).

## Examples

```spice
* Simple transformer coupling
L1 PRI_A PRI_B 10m
L2 SEC_A SEC_B 10m
K1 L1 L2 0.99

* Loosely coupled inductors
L3 A 0 100u
L4 B 0 100u
K2 L3 L4 0.5
```

<a id="mna-view"></a>

## How the two winding currents are coupled

In [modified nodal analysis](solver/mna.md) (MNA), mutual inductance couples the equations
for the two winding currents. Each coupled inductor
already has a branch-current unknown, such as `I(L1)` and `I(L2)`. The `K`
statement adds terms that make one branch equation depend on the other branch
current.

For two inductors:

$$
M = k\sqrt{L_1L_2}
$$

In AC analysis, the branch equations conceptually become:

$$
\begin{aligned}
V_1 &= sL_1I_1 + sMI_2 \\
V_2 &= sMI_1 + sL_2I_2
\end{aligned}
$$

Here `s = j2πf` in AC analysis. The terms containing `M` couple the
currents in different branches. In transient analysis, the solver tracks
flux linkage, which depends on both winding currents.

For the deeper branch-equation and `UpdateFlux` discussion, see
[How SpiceSharp Solves Circuits](solver/inductors.md#k-mutual-inductance).
