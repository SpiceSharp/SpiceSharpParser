# X — Subcircuit Instance

An `X` line places a copy of a [.SUBCKT](subckt.md) in your circuit.
Read it from left to right. The instance name comes first, then the
nodes to connect, then the definition name and any parameter overrides.

## Syntax

```text
X<name> <node1> [<node2> ...] <subcircuit_name> [PARAMS: <param1>=<value1> ...]
```

- Give each instance a unique name in its scope.
- Supply one node per pin in the order used by the definition.
- Place the subcircuit name after the last node. Put any overrides last.
  The `PARAMS:` keyword is optional before the assignments.

For example, the [divider definition](subckt.md#example) declares pins
`P TAP N`. The instance `X2 IN B 0 divider bottom=2k` maps them to `IN`,
`B`, and `0` respectively. It inherits the default value of `top`.

## Example

The [MOSFETs](mosfet.md) below form an inverter. A low input gives
a high output and a high input gives a low output.

```spice
Subcircuit usage
.SUBCKT inverter IN OUT VDD VSS
M1 OUT IN VDD VDD PMOD L=1u W=4u
M2 OUT IN VSS VSS NMOD L=1u W=2u
.ENDS inverter

.MODEL PMOD PMOS(VTO=-0.7 KP=50u)
.MODEL NMOD NMOS(VTO=0.7 KP=110u)

VDD VDD 0 3.3
VIN IN 0 PULSE(0 3.3 0 1n 1n 10n 20n)

X1 IN OUT VDD 0 inverter

.TRAN 0.1n 40n
.SAVE V(IN) V(OUT)
.END
```

Compare `X1 IN OUT VDD 0 inverter` with `.SUBCKT inverter IN OUT VDD VSS`.
The first three pin names happen to match their external nodes. The fourth
pin, `VSS`, connects to ground because the fourth node is `0`.

Check [the transient traces](tran.md) midway through each half-cycle.
At 5 ns, `V(IN)` is near 3.3 V and `V(OUT)` is near 0 V. At 15 ns the
input is low and the output is near 3.3 V. If the output stays fixed,
check the supply and return pin positions.

<a id="mna-view"></a>

## How the reader keeps instances separate

By default, the reader expands an instance and scopes its internal devices
and nodes. The two MOSFETs contribute their own equations to the
[modified nodal analysis](solver/mna.md) (MNA) system. This lets you
use the same internal names in another instance without connecting the two
copies accidentally.

If `SpiceNetlistReaderSettings.ExpandSubcircuits` is `false`, the reader can
keep a SpiceSharp subcircuit for an instance without parameter overrides.
An instance with overrides is still expanded.
