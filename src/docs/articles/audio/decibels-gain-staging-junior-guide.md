# Decibels, gain staging and headroom

[Audio circuits](README.md) · [Interactive lab](../../interactive/decibels-gain-staging-lab.html) · [Run the examples](audio-circuits-spice-junior-handbook.md#run-the-labs-in-c)

Two preamps deliver the same 1 V output. One also amplifies an unwanted signal 30 dB more than the other. To find out why, first measure what a change of 6 dB means.

## Key ideas

- A decibel expresses a ratio. A voltage ratio of 2 gives `20 log₁₀(2) ≈ 6.02 dB`. A power ratio of 2 gives `10 log₁₀(2) ≈ 3.01 dB`.
- Cascaded voltage gains multiply. Their decibel values add.
- **Headroom** is the margin from your signal level to clipping. Check each stage. A later attenuator cannot repair a waveform that clipped earlier.

[1. Convert a voltage ratio](#experiment-1) · [2. Move gain between stages](#experiment-2) · [3. Match two line levels](#experiment-3)

<a id="experiment-1"></a>

## 1. Convert a voltage ratio

Compare the three sources and two dividers. Predict the output of the 9 kΩ and 1 kΩ pair before running the AC analysis.

```spice
* Decibel Proof: +6 dB (2x V = 4x P), +20 dB (10x V = 100x P), and -6/-20 dB Pads
V_0DB  v0  0 DC 0 AC 1
R_0DB  v0  0 100

V_6DB  v6  0 DC 0 AC 2
R_6DB  v6  0 100

V_20DB v20 0 DC 0 AC 10
R_20DB v20 0 100

* Passive -6.02 dB (0.5x) and -20.00 dB (0.1x) attenuator pads from 1 V source
R_PAD6A v0 pad6 1k
R_PAD6B pad6 0 1k

R_PAD20A v0 pad20 9k
R_PAD20B pad20 0 1k

.AC LIN 5 900 1100
.MEAS AC v0_1k   FIND VM(v0)   AT=1k
.MEAS AC v6_1k   FIND VM(v6)   AT=1k
.MEAS AC v20_1k  FIND VM(v20)  AT=1k
.MEAS AC pad6_1k FIND VM(pad6) AT=1k
.MEAS AC pad20_1k FIND VM(pad20) AT=1k
.SAVE VM(v0) VM(v6) VM(v20) VM(pad6) VM(pad20)
.END
```

Read `v0_1k`, `v6_1k` and `v20_1k`. The magnitudes are 1, 2 and 10 V. The equal divider gives 0.5 V (−6.02 dB) and the 9:1 resistor pair gives 0.1 V (−20 dB). Doubling voltage across the **same resistance** quadruples power. A power ratio alone does not determine perceived loudness.

## Reading the plots and diagrams

![Signal and noise levels at each amplifier stage.](../../figures/decibels-gain-staging-diagram.svg)

Find the noise floor and clipping limit first. The signal must clear the floor while its peaks stay below the limit. In the [gain lab](../../interactive/decibels-gain-staging-lab.html) move 10 dB of gain from the output to the input. Check every stage meter before interpreting the final level.

![Headroom and noise floor for different distributions of the same total gain.](../../figures/decibels-snr-headroom-plot.svg)

<a id="experiment-2"></a>

## 2. Move gain between stages

Both paths amplify 10 mV to 1 V. Introduce a 1 mV disturbance **after** the first stage. Which path applies less gain to the disturbance?

```spice
* Gain Staging Proof: Same +40 dB (100x) Total Gain, 30 dB Better SNR
* Input signal = 10 mV; Stage-2 internal input noise = 1 mV

* --- CASE A: BAD (Starved Stage 1 = 1x / 0 dB, Hot Stage 2 = 100x / +40 dB) ---
VSIG_BAD sig_b0 0 DC 0 AC 10m
E_B1_S sig_b1 0 sig_b0 0 1
E_B2_S out_sig_bad 0 sig_b1 0 100
R_BS out_sig_bad 0 10k

VNOISE_BAD noi_b1 0 DC 0 AC 1m
E_B2_N out_noi_bad 0 noi_b1 0 100
R_BN out_noi_bad 0 10k

* --- CASE B: OPTIMAL (Strong Stage 1 = 31.623x / +30 dB, Gentle Stage 2 = 3.1623x / +10 dB) ---
VSIG_OPT sig_g0 0 DC 0 AC 10m
E_G1_S sig_g1 0 sig_g0 0 31.6228
E_G2_S out_sig_opt 0 sig_g1 0 3.16228
R_GS out_sig_opt 0 10k

VNOISE_OPT noi_g1 0 DC 0 AC 1m
E_G2_N out_noi_opt 0 noi_g1 0 3.16228
R_GN out_noi_opt 0 10k

.AC LIN 5 900 1100
.MEAS AC sig_bad FIND VM(out_sig_bad) AT=1k
.MEAS AC noi_bad FIND VM(out_noi_bad) AT=1k
.MEAS AC sig_opt FIND VM(out_sig_opt) AT=1k
.MEAS AC noi_opt FIND VM(out_noi_opt) AT=1k
.SAVE VM(out_sig_bad) VM(out_noi_bad) VM(out_sig_opt) VM(out_noi_opt)
.END
```

| First and second gain | Output signal | Output disturbance | Signal-to-disturbance ratio |
| --- | ---: | ---: | ---: |
| 0 dB then 40 dB | 1 V | 100 mV | 20 dB |
| 30 dB then 10 dB | 1 V | 3.16 mV | 50 dB |

The disturbance sees only the second stage. The two `VNOISE` sources are deterministic AC test signals. This comparison isolates one mechanism. A physical noise estimate also needs source noise, amplifier noise and the measurement bandwidth. See [noise analysis](../noise.md).

**Try it.** Increase both disturbance sources to 2 mV. Each ratio falls by about 6 dB. The difference stays 30 dB. At high input levels the first amplifier might clip, a limit these linear controlled sources omit.

![Equal signal gains with different levels of amplified interference.](../../figures/decibels-gain-staging-comparison-diagram.svg)

<a id="experiment-3"></a>

## 3. Match two line levels

A consumer source rated at −10 dBV supplies about 0.316 V RMS. A +4 dBu input expects about 1.228 V RMS. Convert both to volts before comparing them.

```spice
* Consumer (-10 dBV = 0.31623 Vrms) to Pro (+4 dBu = 1.228 Vrms) +11.78 dB Stage
.SUBCKT OPAMP_IDEAL INP INM OUT
RIN INP INM 10MEG
E1 INT 0 INP INM 100k
ROUT INT OUT 50
.ENDS

* Input: -10.00 dBV = 0.31623 Vrms
V_CONS in 0 DC 0 AC 0.31623

* Non-inverting gain = 1 + 28.84k / 10k = 3.884x (+11.79 dB)
XMATCH in fb pro_out OPAMP_IDEAL
RF pro_out fb 28.84k
RG fb 0 10k
RL pro_out 0 10k

.AC LIN 5 900 1100
.MEAS AC cons_in FIND VM(in)      AT=1k
.MEAS AC pro_v   FIND VM(pro_out) AT=1k
.SAVE VM(in) VM(pro_out)
.END
```

Expect `cons_in ≈ 0.316 V` and `pro_v ≈ 1.228 V`. The required voltage gain is `1.228 / 0.316 ≈ 3.88`, or +11.78 dB. The non-inverting stage sets `1 + 28.84k / 10k = 3.884`.

| Unit | Reference |
| --- | --- |
| dBV | 1 V RMS |
| dBu | About 0.775 V RMS |
| dBFS | Digital full scale. Use the converter's calibration to relate it to volts. |
| dB SPL | Sound pressure relative to 20 µPa in air |

An interface calibrated to +22 dBu at full scale places +4 dBu 18 dB below that reference. That calibration is an example, not a universal recording level.

## Check experiment 2 in C#

Save the **experiment 2** netlist as `decibels.cir` beside `Program.cs` in the [console project](../intro.md#installation). Replace `Program.cs` with this code and run `dotnet run`. The program reads the saved file from the current directory.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var result = SpiceCompiler.CompileFile("decibels.cir");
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

double snrBad = 20.0 * Math.Log10(
    result.Model.Measurements["sig_bad"].Single().Value /
    result.Model.Measurements["noi_bad"].Single().Value);
double snrOpt = 20.0 * Math.Log10(
    result.Model.Measurements["sig_opt"].Single().Value /
    result.Model.Measurements["noi_opt"].Single().Value);
Console.WriteLine($"Late gain SNR = {snrBad:F1} dB, Early gain SNR = {snrOpt:F1} dB (Gain = +{snrOpt - snrBad:F1} dB)");
```

## Check your understanding

A stage halves voltage across the same load. What happens to power?

<details>
<summary>Check the calculation</summary>

Power falls to one quarter. Both changes correspond to −6.02 dB, using the appropriate formula for each ratio.

</details>

Next, compare [audio specifications](audio-specs-decoder-junior-guide.md) or [op-amp gain and bandwidth](opamp-audio-junior-guide.md).
