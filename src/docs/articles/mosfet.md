# M — MOSFET

A MOSFET (metal-oxide-semiconductor field-effect transistor) uses gate
voltage to control current between drain and source. List **drain, gate,
source, bulk** before the [model name](model.md). Even if the source
and bulk share a connection, write that node twice.

## Typical Usage

Here `M1` connects the output to the 3.3 V supply and `M2` connects
it to ground. Both gates read `IN`. The [pulse source](voltage-source.md)
drives the input from 0 to 3.3 V and back every 20 ns.

```spice
CMOS inverter
VDD VDD 0 3.3
VIN IN 0 PULSE(0 3.3 0 1n 1n 10n 20n)
M1 OUT IN VDD VDD PMOS_MODEL L=0.5u W=2u
M2 OUT IN 0 0 NMOS_MODEL L=0.5u W=1u
CLOAD OUT 0 0.1p
.MODEL PMOS_MODEL PMOS(VTO=-0.7 KP=50u)
.MODEL NMOS_MODEL NMOS(VTO=0.7 KP=110u)
.TRAN 0.1n 40n
.SAVE V(OUT) V(IN)
.END
```

Compare `V(IN)` with `V(OUT)` during the [transient analysis](tran.md).
The output moves in the opposite direction from the input.

![Two simulated clock cycles. As IN rises to 3.3 V, OUT drops to 0 V. As IN falls, OUT returns to 3.3 V.](../figures/mosfet-plot.svg)

| Input | Conducting device | What happens to `CLOAD` |
| --- | --- | --- |
| 0 V | `M1`, the PMOS | Charges toward 3.3 V |
| 3.3 V | `M2`, the NMOS | Discharges toward 0 V |

## Syntax

```
M<name> <drain> <gate> <source> <bulk> <model_name> [L=<length>] [W=<width>] [M=<m>] [IC=<vds>[,<vgs>[,<vbs>]]]
```

| Parameter | Description |
|-----------|-------------|
| `drain` | Drain node |
| `gate` | Gate node |
| `source` | Source node |
| `bulk` | Bulk/substrate node |
| `model_name` | Name of an `NMOS` or `PMOS` model |
| `L=length` | Channel length in meters |
| `W=width` | Channel width in meters |
| `M=m` | Multiplier (parallel devices) |
| `IC=vds[,vgs[,vbs]]` | Initial junction voltages for `UIC` |

The `0 0` on `M2` grounds both source and bulk. The `VDD VDD` on `M1`
ties both to the supply. Use assignments after the model name. A bare
`OFF` flag produces a reader error.

## Examples

```spice
M1 OUT IN 0 0 NMOS_MODEL L=1u W=10u
M2 OUT IN VDD VDD PMOS_MODEL L=0.5u W=20u
M3 D G S B my_nmos L=0.18u W=2u M=4
```

## Model Definition

### NMOS

```spice
.MODEL NMOS_MODEL NMOS(VTO=0.7 KP=110u GAMMA=0.4 LAMBDA=0.04 PHI=0.65)
```

### PMOS

```spice
.MODEL PMOS_MODEL PMOS(VTO=-0.7 KP=50u GAMMA=0.57 LAMBDA=0.05 PHI=0.65)
```

### Common Model Parameters

| Parameter | Description |
|-----------|-------------|
| `VTO` | Threshold voltage |
| `KP` | Transconductance parameter |
| `GAMMA` | Body-effect parameter |
| `LAMBDA` | Channel-length modulation |
| `PHI` | Surface potential |
| `TOX` | Oxide thickness |
| `CBD` | Bulk-drain junction capacitance |
| `CBS` | Bulk-source junction capacitance |

## Model Levels

The built-in models support `LEVEL=1` (Shichman-Hodges), `LEVEL=2` and
`LEVEL=3`. Omitting `LEVEL` selects Level 1.

```spice
.MODEL my_nmos NMOS(LEVEL=1 VTO=0.7 KP=110u)
.MODEL my_nmos2 NMOS(LEVEL=2 VTO=0.7 KP=110u)
.MODEL my_nmos3 NMOS(LEVEL=3 VTO=0.7 KP=110u)
```

<a id="mna-view"></a>

## How the solver updates the drain current

In [modified nodal analysis](solver/mna.md) (MNA), each Newton iteration uses the current
estimate of the four terminal voltages to approximate how the device
currents respond to small voltage changes.

| Term | MNA role |
|------|----------|
| Output conductance | Matrix slope between drain and source. |
| Gate transconductance | Change in drain current per volt of gate-to-source voltage. |
| Body-effect transconductance | Change in drain current per volt of bulk-to-source voltage. |
| Bulk junction conductance | Current and conductance from the bulk junction diodes. |
| Terminal charges/capacitances | AC admittance terms or transient companion terms. |

In a simple DC model the gate oxide blocks current. In `.AC` and `.TRAN`,
the gate capacitances can still draw current as the gate voltage changes.

For the deeper solver picture, see
[How SpiceSharp Solves Circuits](solver/device-stamps.md#m-mosfet).

For audio design, see [JFET & MOSFET Audio Circuits: tube-like stages, Hi-Z buffers & power MOSFETs](audio/jfet-mosfet-audio-circuits-junior-guide.md).

---

**[Intermediate path · 5 of 6](../learning-paths.md#intermediate)** · [← Diode curve](diode.md) · [Test a tolerance →](mc.md)
