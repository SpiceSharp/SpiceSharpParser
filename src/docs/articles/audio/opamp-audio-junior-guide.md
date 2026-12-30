# Op-amp feedback, tone controls and bandwidth

[Audio circuits](README.md) · [Interactive lab](../../interactive/opamp-audio-lab.html) · [Run the examples](audio-circuits-spice-junior-handbook.md#run-the-labs-in-c)

What can you learn from four circuits that use the same op-amp model? Start with a buffer and end with a mixer. Then use feedback to change bass response and compare two ways to get 60 dB of gain.

## Key ideas

- In linear operation, strong negative feedback keeps the two input voltages close. Follow the feedback path before calculating the gain.
- A virtual ground is a node held near the reference voltage by feedback. It cannot replace a physical current return.
- The first two simulations use a high-gain linear model. The third introduces a frequency limit. All three omit output saturation.

[1. Predict four outputs](#experiment-1) · [2. Adjust the bass control](#experiment-2) · [3. Split the gain](#experiment-3)

<a id="experiment-1"></a>

## 1. Predict four outputs

The first source supplies 1 V and the second supplies 0.5 V in phase. Which outputs invert the signal?

```spice
* Op-Amp Core Topologies: Buffer, Non-Inverting (+11x), Inverting (-10x), 2-Ch Mixer
.SUBCKT OPAMP_IDEAL INP INM OUT
RIN INP INM 10MEG
E1 INT 0 INP INM 100k
ROUT INT OUT 50
.ENDS

VIN1 in1 0 DC 0 AC 1
VIN2 in2 0 DC 0 AC 0.5

* 1. Unity Buffer: Gain = 1.000x (0.00 dB)
XBUF in1 buf buf OPAMP_IDEAL
RL_BUF buf 0 10k

* 2. Non-Inverting Amp: Gain = 1 + 10k/1k = 11.00x (+20.83 dB)
XNI in1 ni_fb ni_out OPAMP_IDEAL
RF_NI ni_out ni_fb 10k
RG_NI ni_fb 0 1k

* 3. Inverting Amp: Gain = -10k/1k = -10.00x (+20.00 dB, 180 deg)
XINV 0 inv_sum inv_out OPAMP_IDEAL
RIN_I in1 inv_sum 1k
RF_I inv_sum inv_out 10k

* 4. Two-Channel Virtual-Ground Summing Mixer: Vout = -(1.0 + 0.5) = -1.500 V
XMIX 0 mix_sum mix_out OPAMP_IDEAL
RCH1 in1 mix_sum 10k
RCH2 in2 mix_sum 10k
RF_MIX mix_sum mix_out 10k

.AC DEC 20 20 20k
.MEAS AC buf_1k  FIND VM(buf)     AT=1k
.MEAS AC ni_1k   FIND VM(ni_out)  AT=1k
.MEAS AC inv_1k  FIND VM(inv_out) AT=1k
.MEAS AC mix_1k  FIND VM(mix_out) AT=1k
.MEAS AC vg_1k   FIND VM(mix_sum) AT=1k
.SAVE VM(buf) VM(ni_out) VM(inv_out) VP(inv_out) VM(mix_out) VM(mix_sum)
.END
```

| Circuit | Approximate transfer | Expected magnitude |
| --- | --- | ---: |
| Buffer | `V1` | 1 V |
| Non-inverting | `(1 + 10k/1k) × V1` | 11 V |
| Inverting | `−(10k/1k) × V1` | 10 V |
| Mixer | `−(V1 + V2)` | 1.5 V |

The inverting stage and the mixer reverse polarity. `VM(...)` reports magnitude, so the minus signs disappear. Inspect phase or the real part to see the inversion. The summing node `mix_sum` should be within 1 mV of ground in this example.

## Reading the plots and diagrams

![Four feedback configurations with the input and output nodes labeled.](../../figures/opamp-topologies-diagram.svg)

Trace the path from the output back to the minus input. For the mixer, the two 10 kΩ input resistors carry about 100 µA and 50 µA. The 10 kΩ feedback resistor carries their sum, giving an output near −1.5 V. Use the [op-amp lab](../../interactive/opamp-audio-lab.html) to vary the resistor ratio.

![Bass control curves and the roll-off of one or two gain stages.](../../figures/opamp-baxandall-gbw-plot.svg)

<a id="experiment-2"></a>

## 2. Adjust the bass control

The parameter `wb` changes two feedback resistances together. Predict which position gives a flat magnitude response.

```spice
* Active Baxandall Bass Control: Cut (wb=0), Flat (wb=0.5), Boost (wb=1.0)
.SUBCKT OPAMP_IDEAL INP INM OUT
RIN INP INM 10MEG
E1 INT 0 INP INM 100k
ROUT INT OUT 50
.ENDS

.PARAM wb=0.5

VIN in 0 DC 0 AC 1
R1 in b_left 10k
R2 b_right out 10k
Rb1 b_left vg {47k * (1 - wb) + 100}
Rb2 vg b_right {47k * wb + 100}
Cb b_left b_right 47n

XEQ 0 vg out OPAMP_IDEAL
RL out 0 10k

.STEP PARAM wb LIST 0 0.5 1
.AC DEC 20 20 20k
.MEAS AC bass_40hz FIND VM(out) AT=40
.MEAS AC mid_1k    FIND VM(out) AT=1k
.MEAS AC treb_10k  FIND VM(out) AT=10k
.SAVE VM(out)
.END
```

At 40 Hz, `wb = 0, 0.5, 1` gives about −13.93, 0 and +13.93 dB respectively. At 10 kHz all three gains are close to 0 dB. The capacitor increasingly bypasses the adjustable network at high frequencies.

**Try it.** Double `Cb` and compare the curves. The transition should move to a lower frequency. Plot the whole sweep if a single 40 Hz reading hides the shift.

![Input currents meeting at the summing node and returning through the feedback resistor.](../../figures/opamp-virtual-ground-mixer-diagram.svg)

<a id="experiment-3"></a>

## 3. Split the gain

A single-pole op-amp has a 10 MHz gain-bandwidth product. One non-inverting stage with a gain of 1,000 has a nominal bandwidth near 10 kHz. Two stages of about 31.6 each should do better at 20 kHz.

```spice
* Finite 10 MHz GBW Op-Amp: Single +60 dB Stage vs. Two Cascaded +30 dB Stages
.SUBCKT OPAMP_10M INP INM OUT
RIN INP INM 10MEG
G1 0 pole INP INM 1
RP pole 0 100k
CP pole 0 15.91549n
EOUT int 0 pole 0 1
ROUT int OUT 50
.ENDS

VIN in 0 DC 0 AC 1m

* Case A: Single +20 dB (10x) stage -> f_-3dB = 1.0 MHz (flat at 20 kHz)
XA in fa out_20db OPAMP_10M
RFA out_20db fa 9k
RGA fa 0 1k

* Case B: Single +60 dB (1000x) stage -> f_-3dB = 10 kHz (loses treble at 20 kHz)
XB in fb out_60db_1stg OPAMP_10M
RFB out_60db_1stg fb 999k
RGB fb 0 1k

* Case C: Two cascaded +30 dB (31.623x each) stages -> total +60 dB, flat at 20 kHz
XC1 in fc1 mid_30db OPAMP_10M
RFC1 mid_30db fc1 30.623k
RGC1 fc1 0 1k

XC2 mid_30db fc2 out_60db_2stg OPAMP_10M
RFC2 out_60db_2stg fc2 30.623k
RGC2 fc2 0 1k

.AC DEC 25 20 200k
.MEAS AC g20_20k     FIND VM(out_20db)      AT=20k
.MEAS AC g60_1s_100  FIND VM(out_60db_1stg) AT=100
.MEAS AC g60_1s_20k  FIND VM(out_60db_1stg) AT=20k
.MEAS AC g60_2s_100  FIND VM(out_60db_2stg) AT=100
.MEAS AC g60_2s_20k  FIND VM(out_60db_2stg) AT=20k
.SAVE VM(out_20db) VM(out_60db_1stg) VM(out_60db_2stg)
.END
```

Use `20 log₁₀(V20k / V100)` for each path. The simulation gives about −6.92 dB for one stage and −0.03 dB for two. The 1 mV input is deliberate. Output magnitude in volts differs from the dimensionless gain by a factor of 1,000.

For a dominant-pole voltage-feedback amplifier, estimate bandwidth by dividing gain-bandwidth product by **noise gain**. In the inverting circuit, signal gain is `−Rf/Rin` and noise gain is `1 + Rf/Rin`. Actual bandwidth depends on the device and load. See [Analog Devices MT-033](https://www.analog.com/media/en/training-seminars/tutorials/mt-033.pdf).

## Check experiment 3 in C#

Save the **experiment 3** netlist as `opamp.cir` beside `Program.cs` in the [console project](../intro.md#installation). Replace `Program.cs` with this code and run `dotnet run`. The program reads the saved file from the current directory.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var result = SpiceCompiler.CompileFile("opamp.cir");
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

double gain100 = result.Model.Measurements["g60_1s_100"].Single().Value;
double gain20k = result.Model.Measurements["g60_1s_20k"].Single().Value;
Console.WriteLine($"Single-stage 20 kHz droop = {20.0 * Math.Log10(gain20k / gain100):F2} dB");
```

## Check your understanding

An inverting amplifier has `Rf = 10 kΩ` and `Rin = 10 kΩ`. What gain sets its approximate bandwidth?

<details>
<summary>Check the calculation</summary>

The signal gain is −1. The noise gain is 2. For the 10 MHz single-pole model, the estimate is about 5 MHz.

</details>

Next, compare [tone controls](audio-filters-eq-tone-controls-junior-guide.md) and [diode clipping](guitar-pedals-clipping-junior-guide.md).
