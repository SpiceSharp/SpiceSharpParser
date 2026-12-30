# Driving a speaker with a transistor amplifier

[Audio circuits](README.md) · Part 1 of 4 · [Interactive workbench](../../interactive/transistor-amp-speaker-power-lab.html) · [Next — Output coupling](transistor-amp-coupling.md)

A preamp can produce a large voltage into a high resistance. A speaker
might demand half an ampere at just 4 V. What happens when one output
transistor hands that current over to the other as the signal crosses zero?

| Lesson | Change | Measure |
| --- | --- | --- |
| 1. [Class B and Class AB](#compare-the-output-stages) | Add two bias diodes | Distortion at 1 kHz |
| 2. [Output coupling](transistor-amp-coupling.md) | Sweep a series capacitor | Response at 40 Hz |
| 3. [Bridge drive](transistor-amp-bridge.md) | Drive both speaker terminals | Power into 8 Ω |
| 4. [Supply ripple and heat](transistor-amp-supply.md) | Change the reservoir capacitors | Rail ripple and peak recharge current |

## Compare the output stages

Both circuits use the same 1 kHz input, ±15 V supplies and 8 Ω resistive
load. In the first, the bases share an input. In the second, diodes spread
the base voltages apart. Predict which output will have a smaller notch
at the zero crossing.

Run the complete netlist with the [file example](../../../../PROJECT_GUIDE.md#quick-example).
To print harmonic distortion directly, use the [C# example](#check-the-spectrum-in-c).

```spice
Class B vs Class AB Complementary OTL Speaker Stage (+/-15 V, 8 Ohm)
* Symmetric split power rails (+15 V and -15 V -> 0 V midpoint, no OPT, no Cout)
VP vcc 0 15
VN 0 vee 15
VIN in 0 SIN(0 6 1k)

* --- Stage 1: Pure Class B (bases tied together -> +/-0.65 V dead-zone notch) ---
QNB vcc in eb_n QN_PWR
QPB vee in eb_p QP_PWR
REB1 eb_n out_b 0.33
REB2 eb_p out_b 0.33
RSPK_B out_b 0 8

* --- Stage 2: Diode-Biased Class AB (2 silicon diodes + 0.33 Ohm ballast) ---
RBIAS1 vcc b_top 330
D1 b_top in DBIAS
D2 in b_bot DBIAS
RBIAS2 b_bot vee 330
QNA vcc b_top ea_n QN_PWR
QPA vee b_bot ea_p QP_PWR
REA1 ea_n out_ab 0.33
REA2 ea_p out_ab 0.33
RSPK_AB out_ab 0 8

.MODEL QN_PWR NPN(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05 CJE=80p CJC=40p TF=10n)
.MODEL QP_PWR PNP(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05 CJE=80p CJC=40p TF=10n)
.MODEL DBIAS  D(IS=1e-12 N=1.0 RS=0.5)

.TRAN 10u 5m 0 10u
.FOUR 1k V(out_b) V(out_ab)
.MEAS TRAN vrms_b  RMS V(out_b)  FROM=2m TO=5m
.MEAS TRAN vrms_ab RMS V(out_ab) FROM=2m TO=5m
.MEAS TRAN dc_ab   AVG V(out_ab) FROM=2m TO=5m
.END
```

| Output | RMS voltage | Power into 8 Ω | Total harmonic distortion |
| --- | ---: | ---: | ---: |
| Class B, `out_b` | 3.464 V | 1.50 W | 6.46% |
| Class AB, `out_ab` | 3.992 V | 1.99 W | 0.0295% |

[`.FOUR`](../four.md) measures harmonics of the 1 kHz signal over the final
period. [`.MEAS`](../meas.md) measures RMS over three periods. For a resistor,
divide the square of the RMS voltage by the resistance to get average power.
These runs use equal input drive. For an equal-power comparison, adjust
one input until both outputs have the same RMS voltage.

## Key ideas

- The upper NPN supplies current on the positive half-cycle. The lower PNP
  sinks it on the negative half-cycle. Each acts as an emitter follower,
  so this stage mainly supplies current.
- In Class B, both devices conduct very little near zero input. The output
  pauses while the input changes direction. This is crossover distortion.
  A quoted 0.65 V base-emitter drop is an approximation that varies with
  current and temperature.
- In Class AB, the diode pair allows a small idle current. The two devices
  overlap in conduction and the transition is smoother. The 0.33 Ω emitter
  resistors oppose increases in current.

![Complementary emitter followers with a diode bias string, emitter resistors and thermal paths.](../../figures/transistor-amp-class-ab-thermal-diagram.svg)

The model holds device temperature fixed. It cannot certify thermal
tracking or a safe idle current. See the [Analog Devices output-stage lab](https://wiki.analog.com/university/courses/engineering_discovery/lab-15-output-stage)
for a treatment of bias and thermal feedback.

## Reading the plots

![Class B and AB near a zero crossing, alongside supply ripple versus capacitance.](../../figures/transistor-amp-crossover-ripple-plot.svg)

Follow the output through zero. A notch there indicates poor handover.
A flat region at the top or bottom of a large waveform instead suggests a
limit on output swing. The ripple panel belongs to [lesson 4](transistor-amp-supply.md).

![Comparison of output configurations and a theoretical dissipation curve.](../../figures/transistor-amp-speaker-power-plot.svg)

The power chart compares configurations under its stated assumptions.
The heat curve uses a fraction of ideal sine-wave output power. The
[bridge experiment](transistor-amp-bridge.md) shows why the measured power
ratio can differ from the ideal one.

## Check the spectrum in C#

Use the [console setup](../intro.md#installation) and replace `Program.cs`.
This compact version omits the output transistors' capacitances and transit
time. Compare the direction and size of the change in distortion. Use the
full netlist above for the table values.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

const string netlist = """
    Class B vs Class AB Crossover Check
    VP vcc 0 15
    VN 0 vee 15
    VIN in 0 SIN(0 6 1k)
    QNB vcc in eb_n QN_PWR
    QPB vee in eb_p QP_PWR
    REB1 eb_n out_b 0.33
    REB2 eb_p out_b 0.33
    RSPK_B out_b 0 8
    RBIAS1 vcc b_top 330
    D1 b_top in DBIAS
    D2 in b_bot DBIAS
    RBIAS2 b_bot vee 330
    QNA vcc b_top ea_n QN_PWR
    QPA vee b_bot ea_p QP_PWR
    REA1 ea_n out_ab 0.33
    REA2 ea_p out_ab 0.33
    RSPK_AB out_ab 0 8
    .MODEL QN_PWR NPN(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
    .MODEL QP_PWR PNP(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
    .MODEL DBIAS  D(IS=1e-12 N=1.0 RS=0.5)
    .TRAN 10u 5m 0 10u
    .FOUR 1k V(out_b) V(out_ab)
    .END
    """;

var result = SpiceCompiler.CompileText(netlist);
if (!result.Success)
    throw new InvalidOperationException(string.Join(Environment.NewLine, result.Diagnostics));

foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

foreach (var report in result.Model.FourierAnalyses)
{
    if (!report.Success)
        throw new InvalidOperationException(report.ErrorMessage);
    Console.WriteLine($"{report.SignalName}: THD = {report.TotalHarmonicDistortionPercent:F2}%");
}
```

## What changes with a real speaker?

![Voice coil and a series resistor-capacitor branch connected across the speaker.](../../figures/transistor-amp-speaker-zobel-diagram.svg)

The example uses a fixed resistance. Voice-coil inductance can make a
speaker draw less current at high frequencies. A series resistor and
capacitor across the load can compensate some of that rise. Follow the
[speaker impedance sweep](speaker-impedance-plots-junior-guide.md) to
compare the two loads before using `V²/R` at another frequency.

## Check your understanding

In the workbench, switch off Class AB bias and lower the drive. Why does
the notch become a larger fraction of the output even as the peak falls?

<details>
<summary>Explain the change</summary>

The voltage interval where neither transistor conducts strongly occupies
more of a small signal. In the workbench that interval has a fixed width.
The SPICE model uses the nonlinear junction currents instead.

</details>

Continue with [output coupling](transistor-amp-coupling.md). For the stages
around this one, see the [BJT reference](../bjt.md), [transistor preamp](transistor-preamp-junior-guide.md),
[Class AB cookbook circuit](../../../../circuits/cookbook/pure-spice/bjt-class-ab-audio-amplifier/README.md)
and [transistor and tube comparison](transistor-vs-tube-audio-junior-guide.md).
