# Q — Bipolar Junction Transistor (BJT)

In a bipolar junction transistor, changing the voltage between base
and emitter controls the collector current. Write the nodes
in **collector, base, emitter** order. In `Q1 OUT BASE EMIT QN3904`,
`QN3904` names the [model](model.md) that supplies the device parameters.

## Typical Usage

This amplifier takes a 1 mV signal at `IN` and produces a larger,
inverted signal at the collector (`OUT`). As the base voltage rises,
more current flows through `R1`. The drop across `R1` grows, so the
collector voltage falls.

![CIN connects the signal to the base of Q1. R2 and R3 set the base voltage, R1 connects the collector to 12 V and RE connects the emitter to ground.](../figures/bjt-schematic.svg)

```spice
Common-emitter amplifier
VCC VCC 0 12
V1 IN 0 DC 0 AC 1m
CIN IN BASE 1u
R1 VCC OUT 4.7k
R2 VCC BASE 82k
R3 BASE 0 18k
RE EMIT 0 1k
Q1 OUT BASE EMIT QN3904
.MODEL QN3904 NPN(Is=6.734f Bf=416.4 Cje=3.638p Cjc=4.493p)
.AC DEC 10 10 10MEG
.SAVE AC VM(OUT) VP(OUT)
.END
```

`R2` and `R3` set the steady base voltage, also called the bias. `RE`
helps set the emitter current. `CIN` passes the changing input signal
while blocking the source's DC voltage.

At 1 kHz, expect an output magnitude `VM(OUT)` near **4.61 mV**. The
phase `VP(OUT)` is about −3.13 radians, close to a half-turn (180°).
That gives a gain near `-R1/RE = -4.7`. See [AC exports](ac.md#typical-usage)
for magnitude and phase conventions.

![With a 1 mV input, the output rises from 3.07 mV at 10 Hz to 4.61 mV at 1 kHz, then falls to 3.71 mV at 10 MHz.](../figures/bjt-plot.svg)

The flat middle of the curve is the amplifier's **midband**. Frequencies
in this range get nearly the same gain. To see the effect of `CIN`,
reduce it to `100n` and compare the low-frequency end of the sweep.

## Syntax

```
Q<name> <collector> <base> <emitter> [<substrate>] <model_name> [<area>] [OFF] [IC=<vbe>[,<vce>]]
```

| Parameter | Description |
|-----------|-------------|
| `collector` | Collector node |
| `base` | Base node |
| `emitter` | Emitter node |
| `substrate` | Optional fourth node. Defaults to the emitter node. |
| `model_name` | Name of an `NPN` or `PNP` model |
| `area` | Area factor |
| `OFF` | Initial guess: device is off |
| `IC=vbe[,vce]` | Initial junction voltages for `UIC` |

## Examples

```spice
Q1 C B E QN3904
Q2 OUT BASE 0 QN3904 2.0
Q3 C B E QP3906 IC=-0.7,-5.0
```

Start the model name with a letter. A name such as `2N3904` can be read
as a number, which prevents the BJT reader from finding the model.

## Model Definition

### NPN

```spice
.MODEL QN3904 NPN(Is=6.734f Bf=416.4 Br=0.7374 Cje=3.638p Cjc=4.493p)
```

### PNP

```spice
.MODEL QP3906 PNP(Is=1.41f Bf=180 Br=4 Cje=9.7p Cjc=18p)
```

### Common Model Parameters

| Parameter | Description |
|-----------|-------------|
| `Is` | Transport saturation current |
| `Bf` | Ideal forward current gain (β) |
| `Br` | Ideal reverse current gain |
| `Nf` | Forward current emission coefficient |
| `Nr` | Reverse current emission coefficient |
| `Cje` | Base-emitter zero-bias capacitance |
| `Cjc` | Base-collector zero-bias capacitance |
| `Vaf` | Forward Early voltage |
| `Var` | Reverse Early voltage |
| `Rb` | Base resistance |
| `Rc` | Collector resistance |
| `Re` | Emitter resistance |

<a id="mna-view"></a>

## How the solver updates transistor currents

In [modified nodal analysis](solver/mna.md) (MNA), the solver balances currents at each
terminal. Each Newton iteration approximates the transistor's nonlinear
response by a straight line near the current voltage estimate.

| Term | MNA role |
|------|----------|
| Junction conductances | Matrix coefficients between transistor terminals. |
| Controlled current slopes | How collector current changes with base-emitter voltage (transconductance). |
| Equivalent currents | Right-hand-side terms that match the estimated current at the chosen voltage. |
| Junction capacitances and charge | AC admittance terms or transient companion terms. |

In `.OP` and `.DC`, the solver uses the derivatives of terminal currents
with respect to terminal voltages. In `.AC`, those operating-point derivatives
become the small-signal model. In `.TRAN`, charge-storage effects are integrated
through the same companion-model machinery used by capacitors.

For the deeper solver picture, see
[How SpiceSharp Solves Circuits](solver/device-stamps.md#q-bipolar-junction-transistor).
To learn practical discrete transistor audio design step-by-step, start with
the [Transistor Preamps Junior Guide](audio/transistor-preamp-junior-guide.md)
([interactive workbench](../interactive/transistor-preamp-lab.html)) for
`β`-proof biasing, Split-`R_E` linearity, `1 MΩ` JFET front-ends, buffers, and
hum rejection — then continue to the
[Transistor Amps, Speakers & Power Junior Guide](audio/transistor-amp-speaker-power-junior-guide.md)
([interactive workbench](../interactive/transistor-amp-speaker-power-lab.html))
for transformerless speaker output stages (`OTL`, `BTL`, Class AB) and safe
`SMPS` / battery power.
