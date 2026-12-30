# J — JFET

A junction field-effect transistor (JFET) uses the voltage between gate
and source to control drain current. Write **drain, gate, source** in that
order. In `J1 D G 0 J2N3819`, the source is grounded, so `V(G)` is the
gate-to-source voltage and `J2N3819` is the [model name](model.md).

## Measuring the Transfer Curve

A transfer curve shows how drain current responds to gate voltage.
This [DC sweep](dc.md) holds the drain at 5 V and changes the gate
from −4 V to 0 V in 0.5 V steps. With this
n-channel model, current begins to rise above the −3 V pinch-off voltage.

```spice
JFET transfer curve
VDS D 0 5
VGS G 0 0
J1 D G 0 J2N3819
.MODEL J2N3819 NJF(VTO=-3 BETA=1.304m LAMBDA=2.25m IS=33.57f CGS=2.414p CGD=0.3p)
.DC VGS -4 0 0.5
.SAVE I(VDS)
.END
```

At −3 V the channel is nearly off. At −2 V it carries about 1.32 mA,
and at 0 V about **11.87 mA**. The [source current](voltage-source.md#current-measurement)
`I(VDS)` is negative because current leaves the positive terminal of
the drain supply.

![Nine DC sweep samples show the drain current increasing from nearly zero at −3 V to 1.32 mA at −2 V and 11.87 mA at 0 V.](../figures/jfet-plot.svg)

The plot uses `-I(VDS)` to show current entering the drain. Each dot is
one 0.5 V step. Notice how the same gate voltage change has a larger
effect as the gate approaches 0 V.

## Common Model Parameters

| Parameter | Description |
|-----------|-------------|
| `VTO` | Pinch-off voltage |
| `BETA` | Transconductance coefficient |
| `LAMBDA` | Channel-length modulation |
| `IS` | Gate junction saturation current |
| `CGS` | Gate-source capacitance |
| `CGD` | Gate-drain capacitance |
| `RD` | Drain resistance |
| `RS` | Source resistance |

## Syntax

```
J<name> <drain> <gate> <source> <model_name> [<area>] [OFF] [IC=<vds>[,<vgs>]]
```

| Parameter | Description |
|-----------|-------------|
| `drain` | Drain node |
| `gate` | Gate node |
| `source` | Source node |
| `model_name` | Name of an `NJF` (n-channel) or `PJF` (p-channel) model |
| `area` | Area factor |
| `OFF` | Initial guess: device is off |
| `IC=vds[,vgs]` | Initial drain and gate voltages relative to the source for `UIC` |

## Examples

```spice
J1 DRAIN GATE SOURCE J2N3819
J2 D G S J2N3819 2.0
```

<a id="mna-view"></a>

## How gate and drain voltages affect the next iteration

The JFET's current depends on both gate and drain voltages. In modified
nodal analysis (MNA), the solver approximates this nonlinear response
near the current voltage estimate and updates the approximation with
each Newton iteration.

| Term | MNA role |
|------|----------|
| Channel conductance | Matrix slope between drain and source. |
| Transconductance | Change in drain current per volt of gate voltage. |
| Gate junction conductance | The gate junction contributes terms like those of a diode. |
| Gate capacitances | AC admittance terms or transient companion terms. |

The matrix coefficients change as the operating point moves. `.AC` uses the
small-signal derivatives from the solved operating point, while `.TRAN` also
integrates any capacitance terms.

For the deeper solver picture, see
[How SpiceSharp Solves Circuits](solver/device-stamps.md#j-jfet).

For audio design, see [JFET & MOSFET Audio Circuits: tube-like stages, Hi-Z buffers & power MOSFETs](audio/jfet-mosfet-audio-circuits-junior-guide.md).
