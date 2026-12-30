# From amplifier voltage to headphone and speaker response

[Audio circuits](README.md) · [Interactive response lab](../../interactive/speaker-headphone-response-lab.html) · [Impedance plots](speaker-impedance-plots-junior-guide.md)

Can changing a headphone amplifier alter the balance of bass and treble
even at moderate levels? Test the [electrical effect](#change-the-source-resistance)
first. Then examine [a compensation network](#model-a-baffle-step-network)
and [ringing after a step](#measure-overshoot).

## Change the source resistance

One 1 V AC source drives four independent networks. The first is a fixed
32 Ω resistor. The last two model the same in-ear monitor (IEM) driven
through 0.5 Ω and 30 Ω. Predict which output changes most between 400 Hz
and 5 kHz. Run the [file example](../../../../PROJECT_GUIDE.md#quick-example)
to read the values.

```spice
Headphone Output Impedance (1/8th Rule): Planar vs 300-Ohm Dynamic vs 16-Ohm Multi-BA IEM
VIN src 0 DC 0 AC 1

* --- 1. 32-Ohm Planar Magnetic driven by 30 Ohm jack (flat resistor -> 0.00 dB skew) ---
RZ_PL src hp_planar 30
RPL   hp_planar 0 32

* --- 2. 300-Ohm Dynamic (approximate 100 Hz resonance) driven by 30 Ohm jack ---
RZ_DY src hp_dyn 30
RDY_E hp_dyn n_dy 300
RDY_M n_dy 0 220
LDY_M n_dy 0 0.65
CDY_M n_dy 0 3.9u

* --- 3. 16-Ohm Multi-BA IEM driven by 0.5 Ohm solid-state amp (clean) ---
RZ_IEM_LO src iem_clean 0.5
RBA1_L iem_clean b1l 12
LBA1_L b1l 0 1.4m
RBA2_L iem_clean b2l 48
CBA2_L b2l 0 2.2u

* --- 4. Same 16-Ohm Multi-BA IEM driven by 30 Ohm jack (measure the voltage ratio at 5 kHz and 400 Hz) ---
RZ_IEM_HI src iem_warped 30
RBA1_H iem_warped b1h 12
LBA1_H b1h 0 1.4m
RBA2_H iem_warped b2h 48
CBA2_H b2h 0 2.2u

.AC DEC 40 20 20k
.MEAS AC planar_400  FIND VM(hp_planar)  AT=400
.MEAS AC planar_5k   FIND VM(hp_planar)  AT=5k
.MEAS AC dyn_400     FIND VM(hp_dyn)     AT=400
.MEAS AC dyn_100     FIND VM(hp_dyn)     AT=100
.MEAS AC iem_lo_400  FIND VM(iem_clean)  AT=400
.MEAS AC iem_lo_5k   FIND VM(iem_clean)  AT=5k
.MEAS AC iem_hi_400  FIND VM(iem_warped) AT=400
.MEAS AC iem_hi_5k   FIND VM(iem_warped) AT=5k
.END
```

| Load model | Source | At 400 Hz | At 5 kHz | Relative change |
| --- | ---: | ---: | ---: | ---: |
| 32 Ω resistor | 30 Ω | 0.516 V | 0.516 V | 0.00 dB |
| IEM | 0.5 Ω | 0.962 V | 0.988 V | +0.23 dB |
| Same IEM | 30 Ω | 0.296 V | 0.554 V | +5.45 dB |

Divide the 5 kHz voltage by the 400 Hz voltage, then take `20 log₁₀`
of that ratio. The largest relative change occurs in the last row,
even though both voltages are smaller than in the row above. The
300 Ω dynamic model uses a different comparison. Its 100 Hz output
is 0.945 V against 0.924 V at 400 Hz, or about +0.20 dB.

## Key ideas

- A fixed resistor and a resistive source form a constant divider.
  `32 / (32 + 30) = 0.516` explains the first row at every frequency.
- With a complex load, voltage division depends on frequency. The
  IEM model uses two electrical branches to illustrate this interaction.
  The nominal impedance in a product name does not specify the curve.
- The one-eighth rule is a starting estimate. A resistive source equal
  to one eighth of a resistive load leaves `8/9` of the voltage, a loss
  of about 1.02 dB. That loss can be constant. To predict tonal change,
  inspect the load across the band.

For a manufacturer's discussion of amplifier output impedance and
headphone loading, see [Benchmark's HPA2 application note](https://benchmarkmedia.com/blogs/application_notes/37983617-the-hpa2-headphone-power-amplifier).

## Reading the plots

![Electrical signal path, ear coupling and speaker radiation paths.](../../figures/speaker-headphone-ear-target-diagram.svg)

The netlist reports volts at the terminals. A microphone measures
pressure. Between the two lie the driver, enclosure, fit, ear or room.
The same terminal voltage can produce different sound pressure.

![Illustrative headphone response targets and voltage changes from output resistance.](../../figures/headphone-target-and-zout-plot.svg)

Read a headphone curve against the target for the **same measurement
fixture**. A raw pressure plot can include an ear-related rise in the
midrange. A compensated plot subtracts a reference curve. A flat trace
on the latter means agreement with that reference.

<details>
<summary>How do I compare sensitivity per volt and per milliwatt?</summary>

At a frequency where a load is approximately resistive, 1 V RMS across
32 Ω produces `1² / 32 = 31.25 mW`. To express a sensitivity specified
at 1 mW on a 1 V basis, add `10 log₁₀(31.25) ≈ 14.95 dB`. Use the same
frequency and fixture for both numbers. The conversion assumes linear
operation and tells you nothing about the fit of an earpiece.

</details>

## Model a baffle-step network

A loudspeaker's radiation changes as wavelength becomes large compared
with the enclosure front. One passive compensation approach attenuates
the upper band. Here a parallel resistor and inductor sit **in series**
with an 8 Ω load.

```spice
Passive Speaker Baffle-Step Compensation Network (6.8 Ohm || 2.2 mH into 8 Ohm Woofer)
VAMP amp_in 0 DC 0 AC 1
* At low bass, L_BSC shorts around R_BSC (0 dB loss); above f_bs (~500 Hz), R_BSC drops mids ~5.3 dB
R_BSC amp_in woof 6.8
L_BSC amp_in woof 2.2m
RWOOF woof 0 8

.AC DEC 40 20 20k
.MEAS AC bsc_100hz FIND VM(woof) AT=100
.MEAS AC bsc_500hz FIND VM(woof) AT=500
.MEAS AC bsc_4k    FIND VM(woof) AT=4k
.END
```

| Frequency | Load voltage | Explanation |
| --- | ---: | --- |
| 100 Hz | 0.955 V | Low inductor reactance bypasses most of the series resistance. |
| 500 Hz | 0.670 V | Both branches carry appreciable current. |
| 4 kHz | 0.543 V | Most series current goes through the resistor. |

The change from 100 Hz to 4 kHz is −4.90 dB. At very high frequency the
inductor approaches an open circuit and the divider tends to
`8 / (8 + 6.8) = 0.541`. This attenuates higher frequencies. The model
contains no cabinet geometry and no acoustic boost.

![On-axis and off-axis speaker curves, room effects, step response and decay.](../../figures/speaker-room-spinorama-csd-plot.svg)

The on-axis trace represents one listening direction. Compare off-axis
traces to see how radiation changes with angle. A dip that moves when the
microphone moves can result from interference in the room. A decay plot
shows which frequencies persist after excitation stops. These panels
illustrate acoustic measurements beyond the electrical model.

## Measure overshoot

The two circuits below use identical inductors and capacitors. Only the
series resistance changes. The test source rises from 0 to 1 V at 50 µs.
Which branch will oscillate longer?

```spice
Speaker Step Response: Comparing two RLC networks at 4 kHz
VSTEP in 0 PULSE(0 1 0.05m 1u 1u 5m 10m)

* --- 1. Damped model (f0 = 4 kHz, Q = 0.71) ---
L_DAMP in n_d 1m
R_DAMP n_d out_damped 35.5
C_DAMP out_damped 0 1.58u

* --- 2. High-Q model (f0 = 4 kHz, Q = 6.0) ---
L_RING in n_r 1m
R_RING n_r out_ring 4.19
C_RING out_ring 0 1.58u

.TRAN 2u 2m 0 2u
.MEAS TRAN peak_damped MAX V(out_damped) FROM=0.05m TO=1m
.MEAS TRAN peak_ring   MAX V(out_ring)   FROM=0.05m TO=1m
.END
```

The 35.5 Ω network reaches 1.044 V, about 4.4% overshoot. The 4.19 Ω
network reaches 1.769 V, about 77% overshoot. Both have a natural
frequency close to 4 kHz. For these series RLC networks
`Q = √(L/C) / R`, so the smaller resistance gives less damping. This is
a model of a resonant mode. It cannot identify the material of a cone.

## Calculate the IEM response in C#

Use the [console setup](../intro.md#installation) and replace `Program.cs`.
This program extracts just the two IEM branches from the first test.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

const string netlist = """
    IEM Output Impedance Skew Check
    VIN src 0 DC 0 AC 1
    RZ_LO src iem_lo 0.5
    R1L iem_lo b1l 12
    L1L b1l 0 1.4m
    R2L iem_lo b2l 48
    C2L b2l 0 2.2u
    RZ_HI src iem_hi 30
    R1H iem_hi b1h 12
    L1H b1h 0 1.4m
    R2H iem_hi b2h 48
    C2H b2h 0 2.2u
    .AC DEC 40 20 20k
    .MEAS AC lo_400 FIND VM(iem_lo) AT=400
    .MEAS AC lo_5k  FIND VM(iem_lo) AT=5k
    .MEAS AC hi_400 FIND VM(iem_hi) AT=400
    .MEAS AC hi_5k  FIND VM(iem_hi) AT=5k
    .END
    """;

var result = SpiceCompiler.CompileText(netlist);
if (!result.Success)
    throw new InvalidOperationException(string.Join(Environment.NewLine, result.Diagnostics));

foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

foreach (var group in result.Model.Measurements.Values)
    foreach (var m in group)
        if (!m.Success)
            throw new InvalidOperationException($"Measurement failed for {m.Name} in {m.SimulationName}");

double skewLo = 20.0 * Math.Log10(result.Model.Measurements["lo_5k"].Single().Value / result.Model.Measurements["lo_400"].Single().Value);
double skewHi = 20.0 * Math.Log10(result.Model.Measurements["hi_5k"].Single().Value / result.Model.Measurements["hi_400"].Single().Value);
Console.WriteLine($"Multi-BA IEM 400 Hz -> 5 kHz Skew: 0.5 Ω amp = {skewLo:+0.00} dB | 30 Ω amp = {skewHi:+0.00} dB");
```

## Check your understanding

If you increase the input voltage until the two IEMs match at 400 Hz,
will the 5 kHz levels also match?

<details>
<summary>Compare the ratios</summary>

Scaling the entire input changes both frequencies by the same factor.
The difference after matching at 400 Hz is still about
`5.45 − 0.23 = 5.22 dB` at 5 kHz in these linear models.

</details>

Try the same approach with a [speaker load](transistor-vs-tube-audio-junior-guide.md)
or follow the [tube headphone stage](../tubes/tube-ultralinear-srpp-junior-guide.md).
