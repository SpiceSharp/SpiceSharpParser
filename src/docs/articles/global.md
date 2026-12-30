# .GLOBAL Statement

Use `.GLOBAL` to share a named node such as a supply rail among
[subcircuit](subckt.md) instances without adding a pin to each one.
Node `0` is already global. To join two differently named nodes at the
top level, see [`.CONNECT`](connect.md).

## Syntax

```text
.GLOBAL <node1> [<node2> ...]
```

For example, `.GLOBAL VCC VEE` shares both supply rails. A declaration
alone does not supply a voltage. Connect the rails to sources or other
circuit elements.

## Example

```spice
Two loads sharing the same supply rail
.GLOBAL VCC
V1 VCC 0 6
.SUBCKT pullup PIN
R1 VCC PIN 1k
.ENDS pullup
X1 A pullup
X2 B pullup
R2 A 0 1k
R3 B 0 2k
.OP
.SAVE V(A) V(B)
.END
```

Follow `X1 A pullup`. The external node `A` connects to `PIN`. Inside
the subcircuit, `R1` connects that pin to `VCC`. The `.GLOBAL` declaration
makes this the same `VCC` that `V1` drives to 6 V.

- At `A`, the 1 kΩ pull-up and the 1 kΩ load split the voltage equally.
  Expect **3 V**.
- At `B`, the same pull-up feeds a 2 kΩ load. Expect **4 V**.

Without `.GLOBAL VCC`, the two copies would each have a separate internal
node called `VCC` with no connection to `V1`.

<a id="mna-view"></a>

## Why both subcircuits see the same supply voltage

The two pull-ups share one voltage for `VCC` in the modified nodal
analysis (MNA) equations.
An explicit subcircuit pin mapping takes precedence over a global name.
To supply different voltages to different instances, make the supply a pin
and connect it on each [X line](subcircuit-instance.md).
