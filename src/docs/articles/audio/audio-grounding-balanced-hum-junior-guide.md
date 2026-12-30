# Trace hum in balanced inputs and shared returns

[Audio circuits](README.md) · [Interactive lab](../../interactive/audio-grounding-hum-lab.html) · [Run the examples](audio-circuits-spice-junior-handbook.md#run-the-labs-in-c)

A receiver picks up the same 60 Hz voltage on both input wires. An ideal differential input rejects it. How much gets through when one resistor differs from its intended value?

## Key ideas

- A differential receiver responds to the voltage **between** two conductors. The part they share is the common-mode voltage.
- A balanced connection depends on matched impedances to the reference. Opposite signal polarities alone do not ensure good rejection.
- Signal return, cable shield and protective earth have different jobs. Never lift the mains safety earth to diagnose hum. These experiments use simulated low-voltage signals. See [Rane's interconnection guide](https://www.ranecommercial.com/legacy/pdf/ranenotes/Sound_System_Interconnection.pdf).

[1. Measure common-mode leakage](#experiment-1) · [2. Find the shared resistance](#experiment-2) · [3. Separate cable loading from hum](#experiment-3)

<a id="experiment-1"></a>

## 1. Measure common-mode leakage

Drive both inputs with 1 V. Only `R4` varies. A smaller error in the resistor ratio should reduce the residual at `bal_out`.

```spice
* Balanced Differential Receiver CMRR vs. Resistor Tolerance (5%, 1%, 0.1%)
.SUBCKT OPAMP_IDEAL INP INM OUT
RIN INP INM 10MEG
E1 INT 0 INP INM 100k
ROUT INT OUT 50
.ENDS

.PARAM tol=0.01

* Pure 1.0 V Common-Mode 60 Hz Hum injected identically into Hot and Cold wires
V_HUM cm 0 DC 0 AC 1

* Unbalanced reference receives about 99% of the input voltage
R_UNB cm unbal_out 1k
RL_UNB unbal_out 0 100k

* Balanced Differential Op-Amp Receiver (R1=R2=R3=10k, R4 mismatched by tol)
R1 cm inv_n 10k
R2 inv_n bal_out 10k
R3 cm noninv_n 10k
R4 noninv_n 0 {10k * (1 + tol)}
XDIFF noninv_n inv_n bal_out OPAMP_IDEAL
RL_BAL bal_out 0 10k

.STEP PARAM tol LIST 0.05 0.01 0.001
.AC LIN 5 50 70
.MEAS AC unb_60hz FIND VM(unbal_out) AT=60
.MEAS AC bal_60hz FIND VM(bal_out)   AT=60
.SAVE VM(unbal_out) VM(bal_out)
.END
```

| `R4` error | Approximate residual | Rejection relative to 1 V |
| --- | ---: | ---: |
| 5% | 24.4 mV | 32.3 dB |
| 1% | 4.98 mV | 46.1 dB |
| 0.1% | 0.50 mV | 66.0 dB |

This is one mismatch pattern. The common-mode rejection ratio (CMRR) is `20 log₁₀(|differential gain / common-mode gain|)`. Here the differential gain is near one, so the final column approximates CMRR. For an exact value, measure both gains. See [Analog Devices on difference amplifiers](https://www.analog.com/en/resources/analog-dialogue/articles/deeper-look-into-difference-amplifiers.html).

## Reading the plots and diagrams

![Balanced and single-ended connections with their current return paths.](../../figures/audio-grounding-balanced-diagram.svg)

Follow the current back to its source. A conductor labeled ground can develop a voltage when it carries current through a nonzero impedance. In the [hum lab](../../interactive/audio-grounding-hum-lab.html), vary receiver mismatch separately from return resistance.

![Common-mode rejection and the effect of cable capacitance on a pickup.](../../figures/audio-cmrr-cable-loss-plot.svg)

<a id="experiment-2"></a>

## 2. Find the shared resistance

A 2 A alternating current passes through 0.2 Ω. Predict the voltage on the preamp return if the power stage uses the same path.

```spice
* Daisy-Chain Shared Ground Resistance (0.2 Ohm) vs. Star Grounding at 120 Hz
* Power-amp return carries 2.0 A of 120 Hz rectifier ripple current

* 1. DAISY-CHAIN: Preamp shares the 0.2 Ohm ground wire with the 2 A power amp
I_PWR_D 0 gnd_dirty DC 0 AC 2
R_SHARED gnd_dirty 0 0.2
* Preamp (20x gain) amplifies the voltage between input-ref (0) and its local gnd_dirty
E_PRE_D daisy_out 0 0 gnd_dirty 20
RL_D daisy_out 0 10k

* 2. STAR GROUND: Power amp and Preamp have SEPARATE 0.2 Ohm wires to node 0 (Star)
I_PWR_S 0 gnd_pwr DC 0 AC 2
R_PWR_STAR gnd_pwr 0 0.2
* Preamp has its own clean 0.2 Ohm wire carrying only tiny 1 mA bias (0 A AC ripple)
R_PRE_STAR gnd_pre 0 0.2
E_PRE_S star_out 0 0 gnd_pre 20
RL_S star_out 0 10k

.AC LIN 5 100 140
.MEAS AC gnd_bounce FIND VM(gnd_dirty) AT=120
.MEAS AC daisy_hum  FIND VM(daisy_out) AT=120
.MEAS AC star_hum   FIND VM(star_out)  AT=120
.SAVE VM(gnd_dirty) VM(daisy_out) VM(star_out)
.END
```

Expect `gnd_bounce ≈ 0.4 V` and `daisy_hum ≈ 8 V` with a gain of 20. The separate return in this model carries no power-stage current, so `star_hum` is near zero. Real layouts can still couple magnetically or capacitively.

**Try it.** Halve `R_SHARED`. The two affected readings should halve. The controlled source has no supply limits, so treat its output as a measure of coupling.

![Four resistors that set the two gains of a differential receiver.](../../figures/audio-cmrr-diff-amp-diagram.svg)

<a id="experiment-3"></a>

## 3. Separate cable loading from hum

A passive pickup has winding resistance and inductance. Change only the cable capacitance and check the response at 6 kHz.

```spice
* Passive Guitar Pickup (10 kOhm + 3.0 H) Driving Short vs. Long Shielded Cables
.PARAM ccab=600p

V_PICKUP in 0 DC 0 AC 1
R_PU in n1 10k
L_PU n1 out 3.0
C_CABLE out 0 {ccab}
R_POT out 0 250k

.STEP PARAM ccab LIST 120p 600p 1500p
.AC DEC 30 50 20k
.MEAS AC v_200hz FIND VM(out) AT=200
.MEAS AC v_6khz  FIND VM(out) AT=6k
.SAVE VM(out)
.END
```

The simulated levels at 6 kHz relative to 1 V are about +2.78, −4.34 and −14.68 dB for 120, 600 and 1,500 pF respectively. The inductance and capacitance produce a resonance, which explains how a passive network can show a voltage peak. Compare `v_200hz` before concluding that the entire signal has lost level.

## Check experiment 1 in C#

Save the **experiment 1** netlist as `balanced.cir` beside `Program.cs` in the [console project](../intro.md#installation). Replace `Program.cs` with this code and run `dotnet run`. The program reads the saved file from the current directory.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var result = SpiceCompiler.CompileFile("balanced.cir");
if (!result.Success)
{
    Console.Error.WriteLine(string.Join(Environment.NewLine, result.Diagnostics));
    return;
}

foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

if (result.Model.Measurements.Values.SelectMany(group => group).Any(m => !m.Success) ||
    result.Model.FourierAnalyses.Any(report => !report.Success))
{
    Console.Error.WriteLine("A measurement or Fourier calculation failed. Check the analysis range.");
    return;
}

foreach (var m in result.Model.Measurements["bal_60hz"])
{
    double rejectionDb = 20.0 * Math.Log10(1.0 / m.Value);
    Console.WriteLine($"{m.SimulationName}  rejection = {rejectionDb:F1} dB");
}
```

## Check your understanding

If the hum follows power-stage current, which experiment would you repeat first?

<details>
<summary>Check the reasoning</summary>

Start with experiment 2. A voltage that grows in proportion to the return current is consistent with shared impedance. A resistor mismatch in the receiver can independently convert common-mode pickup to differential output.

</details>

Next, trace [noise and distortion](audio-noise-distortion-troubleshooter-junior-guide.md) or compare [microphones and pickups](audio-basics-microphones-pickups.md).
