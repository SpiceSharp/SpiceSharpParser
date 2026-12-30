# Guitar pedals and diode clipping

[Audio circuits](README.md) · [Interactive lab](../../interactive/guitar-pedals-clipping-lab.html) · [Run the examples](audio-circuits-spice-junior-handbook.md#run-the-labs-in-c)

Two circuits use the same diodes and the same 1 kHz input. One feeds the diodes back to the amplifier input. The other places them across the output. Compare the peaks and the harmonic spectrum.

## Key ideas

- A conducting diode passes progressively more current as its forward voltage increases. There is no single turn-on voltage for all currents.
- In the feedback path, diode conduction reduces gain. After a series resistor, the diodes divert current from the load.
- Compare waveforms at a stated drive level. The examples isolate parts of pedal circuits and omit supply clipping, slew limits and loudspeaker response.

[1. Move the diodes](#experiment-1) · [2. Break the symmetry](#experiment-2) · [3. Shape the frequency response](#experiment-3)

<a id="experiment-1"></a>

## 1. Move the diodes

Look for `DS1` and `DS2` across the feedback resistor. Compare them with `DH1` and `DH2` from the second output to ground.

```spice
* Soft Feedback Clipping (Tube Screamer) vs Hard Shunt Clipping (RAT)
.SUBCKT OPAMP_IDEAL INP INM OUT
RIN INP INM 10MEG
E1 INT 0 INP INM 100k
ROUT INT OUT 50
.ENDS

.MODEL D1N4148 D(IS=2.52n N=1.752 RS=0.568)

VIN in 0 SIN(0 0.2 1k)

* 1. Soft Feedback Clipper (diodes across Rf = 47k, Rg = 1k -> linear gain 48x)
XSOFT in s_fb soft_out OPAMP_IDEAL
RF_S soft_out s_fb 47k
RG_S s_fb 0 1k
DS1 soft_out s_fb D1N4148
DS2 s_fb soft_out D1N4148
RL_S soft_out 0 100k

* 2. Hard Shunt-to-Ground Clipper (clean 48x stage -> 4.7k -> diodes to GND)
XCLN in c_fb clean_amp OPAMP_IDEAL
RF_C clean_amp c_fb 47k
RG_C c_fb 0 1k
R_SER clean_amp hard_out 4.7k
DH1 hard_out 0 D1N4148
DH2 0 hard_out D1N4148
RL_H hard_out 0 100k

.TRAN 10u 10m 0 10u
.MEAS TRAN soft_pk MAX V(soft_out) FROM=5m TO=10m
.MEAS TRAN hard_pk MAX V(hard_out) FROM=5m TO=10m
.FOUR 1k V(soft_out) V(hard_out)
.SAVE V(in) V(soft_out) V(hard_out)
.END
```

| Circuit | Positive peak | THD at this drive |
| --- | ---: | ---: |
| Feedback pair | 0.709 V | 26.7% |
| Shunt pair | 0.614 V | 36.1% |

When the feedback diodes conduct, the non-inverting input still contributes to the output swing. In the shunt circuit, the excess voltage falls mainly across `R_SER`. The numerical difference applies to these particular loads, currents and source amplitudes.

## Reading the plots and diagrams

![Feedback and shunt diode paths in the two clipping circuits.](../../figures/guitar-pedals-clipping-diagram.svg)

Find the portion of the waveform where the slope changes. Then inspect the spectrum at multiples of 1 kHz. The harmonic amplitudes quantify spectral changes. Judgments about tone require listening at matched levels. Try the [interactive pedal lab](../../interactive/guitar-pedals-clipping-lab.html).

![Input and output waveforms and harmonics for different diode models.](../../figures/guitar-pedals-diodes-plot.svg)

<a id="experiment-2"></a>

## 2. Break the symmetry

Compare the three symmetric diode pairs with two silicon diodes in one direction and one in the other.

```spice
* Diode Flavors & Asymmetric 2-vs-1 Even-Harmonic (H2) Generation
.MODEL DGE D(IS=1u N=1.3 RS=15)
.MODEL D1N4148 D(IS=2.52n N=1.752 RS=0.568)
.MODEL DLED D(IS=1e-18 N=2.2 RS=4)

VIN src 0 SIN(0 5 1k)

* 1. Germanium (low ~0.3 V clip)
R_GE src ge_out 4.7k
DGE1 ge_out 0 DGE
DGE2 0 ge_out DGE

* 2. Symmetric Silicon (classic ~0.65 V clip, near-zero H2)
R_SI src si_out 4.7k
DSI1 si_out 0 D1N4148
DSI2 0 si_out D1N4148

* 3. Red LED (high ~1.7 V headroom)
R_LED src led_out 4.7k
DLED1 led_out 0 DLED
DLED2 0 led_out DLED

* 4. Asymmetric Silicon (2 diodes positive vs 1 diode negative -> strong H2)
R_ASYM src asym_out 4.7k
DA_P1 asym_out asym_mid D1N4148
DA_P2 asym_mid 0 D1N4148
DA_N1 0 asym_out D1N4148

.TRAN 10u 10m 0 10u
.MEAS TRAN ge_pk   MAX V(ge_out)   FROM=5m TO=10m
.MEAS TRAN si_pk   MAX V(si_out)   FROM=5m TO=10m
.MEAS TRAN led_pk  MAX V(led_out)  FROM=5m TO=10m
.MEAS TRAN asym_p  MAX V(asym_out) FROM=5m TO=10m
.MEAS TRAN asym_n  MIN V(asym_out) FROM=5m TO=10m
.FOUR 1k V(ge_out) V(si_out) V(led_out) V(asym_out)
.SAVE V(ge_out) V(si_out) V(led_out) V(asym_out)
.END
```

Check `ge_pk`, `si_pk` and `led_pk`. The three model parameter sets give different voltages at the simulated current. Compare `asym_p` with the absolute value of `asym_n`. Unequal peaks break the half-cycle symmetry, allowing even harmonics to appear.

**Try it.** Replace the two positive series diodes with one diode from `asym_out` to ground using the same model. Look for a reduction in the second harmonic. Match input amplitude and simulation duration for both runs.

<a id="experiment-3"></a>

## 3. Shape the frequency response

This AC example isolates filtering. It omits the clipping diodes so you can examine the linear response separately.

```spice
* Tube Screamer Small-Signal Pre-EQ + Post-LPF: The 720 Hz Mid-Hump
.SUBCKT OPAMP_IDEAL INP INM OUT
RIN INP INM 10MEG
E1 INT 0 INP INM 100k
ROUT INT OUT 50
.ENDS

VIN in 0 DC 0 AC 1

* Non-inverting clipping stage (small-signal AC):
* High-pass pole at f = 1 / (2*pi*4.7k*47n) = 720.5 Hz
XTS in fb stage_out OPAMP_IDEAL
R_DRIVE stage_out fb 51k
C_FB stage_out fb 51p
R_G fb cg_node 4.7k
C_G cg_node 0 47n

* Post-clipping RC treble roll-off at f = 1 / (2*pi*1k*220n) = 723.4 Hz
R_LP stage_out out 1k
C_LP out 0 220n
RL out 0 100k

.AC DEC 25 20 20k
.MEAS AC ts_80hz  FIND VM(out) AT=80
.MEAS AC ts_720hz FIND VM(out) AT=720
.MEAS AC ts_10k   FIND VM(out) AT=10k
.SAVE VM(stage_out) VM(out)
.END
```

With a 1 V AC input, convert each measured magnitude to decibels. Expect about +4.18 dB at 80 Hz, +15.46 dB at 720 Hz and −1.47 dB at 10 kHz. The feedback network reduces low-frequency gain and the output RC network attenuates high frequencies.

Doubling `C_G` lowers the nominal corner set by `R_G` and `C_G`. Repeat the sweep and compare the low-frequency response with the original. A transient analysis is needed to examine clipping.

## Check experiment 2 in C#

Save the **experiment 2** netlist as `guitar.cir` beside `Program.cs` in the [console project](../intro.md#installation). Replace `Program.cs` with this code and run `dotnet run`. The program reads the saved file from the current directory.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var result = SpiceCompiler.CompileFile("guitar.cir");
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

var asymFour = result.Model.FourierAnalyses
    .First(f => f.SignalName.Contains("asym_out", StringComparison.OrdinalIgnoreCase));
var h2 = asymFour.Harmonics.First(h => h.HarmonicNumber == 2).Magnitude;
Console.WriteLine($"Asymmetric THD = {asymFour.TotalHarmonicDistortionPercent:F1}%, H2 = {h2:F3} V");
```

## Check your understanding

The SI pair and the asymmetric pair produce similar positive peaks. Is that enough to conclude that they produce the same spectrum?

<details>
<summary>Check the reasoning</summary>

No. Check the negative peaks and the second harmonic, too. Two waveforms can share a maximum while differing over the rest of the cycle.

</details>

Continue with [op-amp feedback](opamp-audio-junior-guide.md) or [tube overdrive](../tubes/tube-guitar-overdrive-junior-guide.md).
