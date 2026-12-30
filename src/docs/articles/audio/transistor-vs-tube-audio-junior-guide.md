# Comparing transistor and tube amplifiers

[Audio circuits](README.md) · [Interactive comparison](../../interactive/transistor-vs-tube-audio-lab.html) · [Preamp](transistor-preamp-junior-guide.md) · [Speaker drive](transistor-amp-speaker-power-junior-guide.md)

Can two amplifiers with identical open-circuit gain produce different
voltages at the same speaker? Start with [output resistance](#one-speaker-and-two-output-resistances).
Then compare [clipping](#three-clipping-circuits) and [a hybrid amplifier](#one-stage-for-voltage-and-another-for-current).
The first experiment uses the core package alone.

## One speaker and two output resistances

Drive two identical speaker models from one 1 V AC source. Give one
output 0.05 Ω of series resistance and the other 2.5 Ω. Predict which
output changes more between 400 Hz and the resonance near 65 Hz.
Run the [file example](../../../../PROJECT_GUIDE.md#quick-example), or use
the [standalone C# check](#measure-the-change-in-c).

```spice
Clean Speaker Damping Test: 0.05 and 2.5 Ohm sources with the same speaker model
VIN src 0 DC 0 AC 1

* --- 1. Transistor Amp Output (Z_out = 0.05 Ohm -> Damping Factor DF = 160) ---
RZ_SS src spk_ss 0.05
RE_SS spk_ss n1_ss 6.4
LVC_SS n1_ss n2_ss 0.6m
RM_SS n2_ss 0 24
LM_SS n2_ss 0 18m
CM_SS n2_ss 0 333u

* --- 2. Tube Amp Output (Z_out = 2.5 Ohm -> Damping Factor DF = 3.2) ---
RZ_TB src spk_tb 2.5
RE_TB spk_tb n1_tb 6.4
LVC_TB n1_tb n2_tb 0.6m
RM_TB n2_tb 0 24
LM_TB n2_tb 0 18m
CM_TB n2_tb 0 333u

.AC DEC 40 20 20k
.MEAS AC ss_400hz FIND VM(spk_ss) AT=400
.MEAS AC ss_65hz  FIND VM(spk_ss) AT=65
.MEAS AC tb_400hz FIND VM(spk_tb) AT=400
.MEAS AC tb_65hz  FIND VM(spk_tb) AT=65
.END
```

| Source resistance | At 400 Hz | At 65 Hz | 65 Hz relative to 400 Hz |
| ---: | ---: | ---: | ---: |
| 0.05 Ω | 0.992 V | 0.998 V | +0.05 dB |
| 2.5 Ω | 0.721 V | 0.924 V | +2.15 dB |

The 2.5 Ω source delivers **less voltage at both frequencies**. Its
larger relative bass level comes from losing more signal at 400 Hz.
Use `20 log₁₀(0.924 / 0.721)` to reproduce the second ratio.

## Key ideas

- The speaker impedance `Z(f)` varies with frequency. Its terminal voltage
  is `Vsource × Z(f) / (Rsource + Z(f))`. Take the magnitude after doing
  the complex division.
- The damping factor here uses the nominal 8 Ω load divided by source
  resistance. The values are 160 and 3.2. The suffixes `ss` and `tb`
  are labels for two example impedances. There is no transistor or tube
  in this first experiment.
- Output impedance and clipping are separate effects. The first is visible
  in a small-signal AC sweep. The second requires a signal large enough
  to expose nonlinearity. Neither determines listener preference.

![Device terminals and typical paths from a small signal to a speaker load.](../../figures/transistor-vs-tube-architecture-diagram.svg)

### Which terminal controls the current?

| Device | Control | Output path | What to examine |
| --- | --- | --- | --- |
| Triode | Grid voltage relative to cathode | Plate to cathode | Bias and plate load |
| Bipolar transistor | Base-emitter voltage and the associated base current | Collector to emitter | Base drive and available voltage swing |
| JFET | Gate voltage relative to source | Drain to source | Source resistor and pinch-off parameter |
| MOSFET | Insulated gate voltage relative to source | Drain to source | Gate drive and operating region |

Class D describes switching operation of an amplifier. A designer can
use MOSFETs in either switching or linear stages. For the device models,
see [triodes](../tubes/triode-junior-guide.md), [pentodes](../tubes/pentode-junior-guide.md),
[power tubes](../tubes/power-tubes-junior-guide.md) and [the Koren model](../tubes/koren-tube-model-guide.md).

## Three clipping circuits

For this and the hybrid example, save [standard-analog.lib](../../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib)
beside the `.cir` file so [`.INCLUDE`](../include.md) resolves it. These
are simulations of high-voltage stages. They omit the protections
needed in hardware.

The three branches share a frequency and simulation time. They have
**different input amplitudes, bias points and loads**. The first two use
an ECC83 model and a J2N5457 JFET. The third uses two diodes connected to
±8.5 V references. It illustrates symmetric limiting. It contains no BJT
or feedback loop.

```spice
Head-to-Head Overdrive: Koren ECC83, J2N5457 and diode rail clamp
.INCLUDE "standard-analog.lib"

* --- 1. Koren ECC83 Tube Stage (asymmetric clipping) ---
VB bplus 0 250
VIN_T gt_in 0 SIN(0 1.4 1k)
RG_T gt_in gt 100k
RP_T bplus pt 100k
RK_T kt 0 1.5k
CK_T kt 0 22u
X1 pt gt kt ECC83
CC_T pt out_tube 100n
RL_T out_tube 0 1MEG

* --- 2. J2N5457 JFET Stage (asymmetric clipping) ---
VCC_J vcc_j 0 12
VIN_J gj 0 SIN(0 0.55 1k)
RD_J vcc_j dj 3.3k
RS_J sj 0 470
CS_J sj 0 100u
J1 dj gj sj J2N5457
CC_J dj out_jfet 10u
RL_J out_jfet 0 100k

* --- 3. Symmetric diode clamp referenced to +8.5 V and -8.5 V ---
VIN_S s_in 0 SIN(0 18 1k)
RS_CLIP s_in out_ss 1k
VP_CLAMP vp_c 0 8.5
VN_CLAMP 0 vn_c 8.5
D_TOP out_ss vp_c DCLAMP
D_BOT vn_c out_ss DCLAMP
RL_S out_ss 0 100k

.MODEL J2N5457 NJF(VTO=-1.8 BETA=1.3m LAMBDA=2m)
.MODEL DCLAMP  D(IS=1e-12 N=1.0 RS=0.2)

.TRAN 10u 20m 0 10u
.FOUR 1k V(out_tube) V(out_jfet) V(out_ss)
.MEAS TRAN pp_tube PP V(out_tube) FROM=15m TO=20m
.MEAS TRAN pp_jfet PP V(out_jfet) FROM=15m TO=20m
.MEAS TRAN pp_ss   PP V(out_ss)   FROM=15m TO=20m
.END
```

| Circuit | Input peak | Output peak to peak | H2 | H5 | THD |
| --- | ---: | ---: | ---: | ---: | ---: |
| ECC83 stage | 1.4 V | 143.89 V | 5.23% | 0.34% | 6.25% |
| JFET stage | 0.55 V | 8.85 V | 9.42% | 1.69% | 10.43% |
| Diode rail clamp | 18 V | 18.19 V | ≈0% | 4.09% | 22.58% |

H2 and H5 are harmonic amplitudes relative to the fundamental.
[`.FOUR`](../four.md) computes total harmonic distortion (THD) from
harmonics 2 through 9. The clamp's largest distortion component is H3,
about 22.04%. A nearly symmetric transfer characteristic suppresses even
harmonics with a symmetric input. Changing bias or the symmetry of the
circuit can change that result for the same device.

<details>
<summary>Why is the clamp output wider than 17 V peak to peak?</summary>

The voltage references are 17 V apart. For appreciable current to flow,
each diode also needs forward voltage. The output can move beyond each
reference. An ideal limiter fixed at ±8.5 V would give a different result.

</details>

## Reading the plots

![Examples of clipping curves and how output impedance changes the voltage delivered at resonance.](../../figures/transistor-vs-tube-physics-plot.svg)

Read the harmonic panel with the three specific circuits above in mind.
Read the loading panel using just the two resistances in the first
experiment. The [interactive lab](../../interactive/transistor-vs-tube-audio-lab.html)
uses simplified transfer curves for its sliders. Use the SPICE table for
numerical comparisons.

![Three illustrative transfer functions and their corresponding output waveforms.](../../figures/transistor-vs-tube-transfer-waveforms-plot.svg)

A smooth bend compresses a peak gradually. A steep transition to a
flat region introduces more high-order terms for the illustrated drive.
Those shapes depend on the complete stage. To compare two actual designs,
match the output level, load and measurement bandwidth before comparing
the spectra.

## One stage for voltage and another for current

The ECC83 develops voltage across the plate resistor. `CC` blocks its DC
plate voltage. The JFET buffer limits the current drawn from the tube.
A complementary driver and output pair supply current to the 8 Ω load.

![ECC83 plate output, coupling capacitor, JFET buffer and transistor output stage.](../../figures/transistor-vs-tube-hybrid-amp-diagram.svg)

```spice
Hybrid Amplifier: ECC83 Tube Preamp + Transformerless NPN/PNP Class AB Speaker Stage
.INCLUDE "standard-analog.lib"

* --- Stage 1: ECC83 model with +250 V plate supply ---
VB bplus 0 250
VIN in 0 SIN(0 0.12 1k)
RG in g1 1MEG
RP bplus p1 100k
RK k1 0 1.5k
CK k1 0 22u
X1 p1 g1 k1 ECC83
CC p1 buf_in 1u

* --- Stage 2: JFET + Complementary Darlington Class AB OTL Power Stage (+/-15 V, NO OPT) ---
VP vcc 0 15
VN 0 vee 15
* High-Z JFET buffer bridges 100 kOhm tube plate cleanly into the transistor bias string
RJ_G buf_in 0 470k
JBUF vcc buf_in j_out J2N5457
RJ_S j_out vee 4.7k

* 4-diode bias spreads 2x Vbe for Darlington driver + power pair (tiny base current -> zero loading)
RBIAS1 vcc b_top 4.7k
D1 b_top d_m1 DBIAS
D2 d_m1 j_out DBIAS
D3 j_out d_m2 DBIAS
D4 d_m2 b_bot DBIAS
RBIAS2 b_bot vee 4.7k

* Complementary pre-driver + power pair (beta_total = 20,000 -> drives 8 Ohm directly)
QDN vcc b_top dn QN_DRV
QDP vee b_bot dp QP_DRV
RDN dn spk 220
RDP dp spk 220
QNP vcc dn en QN_PWR
QPN vee dp ep QP_PWR
REN en spk 0.33
REP ep spk 0.33
RSPK spk 0 8

.MODEL J2N5457 NJF(VTO=-1.8 BETA=1.3m LAMBDA=2m)
.MODEL QN_DRV  NPN(IS=1e-13 BF=200 VAF=80)
.MODEL QP_DRV  PNP(IS=1e-13 BF=200 VAF=80)
.MODEL QN_PWR  NPN(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
.MODEL QP_PWR  PNP(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
.MODEL DBIAS   D(IS=1e-12 N=1.0 RS=0.5)

.TRAN 10u 10m 0 10u
.MEAS TRAN spk_vrms RMS V(spk) FROM=5m TO=10m
.MEAS TRAN spk_pp   PP  V(spk) FROM=5m TO=10m
.END
```

Expect about 3.19 V RMS and 9.00 V peak to peak from 5 to 10 ms.
For this resistor, the total average power in that window is
`3.19² / 8 ≈ 1.27 W`. A separate average-voltage measurement would be
needed to separate any DC contribution. This single-tone run cannot
establish maximum clean output or thermal stability.

## Measure the change in C#

Use the [console setup](../intro.md#installation) and replace `Program.cs`.
This checks the two-resistance example with no external library.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

const string netlist = """
    Damping Factor Speaker Voicing Check
    VIN src 0 DC 0 AC 1
    RZ_SS src spk_ss 0.05
    RE_SS spk_ss n1_ss 6.4
    LVC_SS n1_ss n2_ss 0.6m
    RM_SS n2_ss 0 24
    LM_SS n2_ss 0 18m
    CM_SS n2_ss 0 333u
    RZ_TB src spk_tb 2.5
    RE_TB spk_tb n1_tb 6.4
    LVC_TB n1_tb n2_tb 0.6m
    RM_TB n2_tb 0 24
    LM_TB n2_tb 0 18m
    CM_TB n2_tb 0 333u
    .AC DEC 40 20 20k
    .MEAS AC ss_400 FIND VM(spk_ss) AT=400
    .MEAS AC ss_65  FIND VM(spk_ss) AT=65
    .MEAS AC tb_400 FIND VM(spk_tb) AT=400
    .MEAS AC tb_65  FIND VM(spk_tb) AT=65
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

double ssBoost = 20.0 * Math.Log10(result.Model.Measurements["ss_65"].Single().Value / result.Model.Measurements["ss_400"].Single().Value);
double tbBoost = 20.0 * Math.Log10(result.Model.Measurements["tb_65"].Single().Value / result.Model.Measurements["tb_400"].Single().Value);
Console.WriteLine($"65 Hz relative to 400 Hz: 0.05 Ω (DF=160) = {ssBoost:+0.00} dB | 2.5 Ω (DF=3.2) = {tbBoost:+0.00} dB");
```

## Check your understanding

Set both output resistances in the first netlist to 0.05 Ω. Should the
two curves remain different because one branch is called `tb`?

<details>
<summary>Predict the result</summary>

Both branches now have the same topology and values, so their curves
coincide. Try changing the resonant resistance on just one side next.
A different speaker can change the curve even with identical sources.

</details>

### Further experiments

- Compare [speaker impedance](speaker-impedance-plots-junior-guide.md) and
  [headphone loading](speaker-headphone-response-junior-guide.md).
- Explore [power tubes](../../interactive/power-tubes-junior-lab.html) and
  [transformers](../../interactive/tube-output-power-transformer-lab.html)
  in the offline labs. The [transformer guide](../tubes/tube-output-power-transformer-junior-guide.md)
  covers model limitations.
- In the [tube lab directory](../tubes/tube-circuits-junior-labs.md), follow
  [feedback](../tubes/tube-nfb-damping-junior-guide.md), [supply sag](../tubes/tube-power-supply-sag-junior-guide.md)
  and [blocking distortion](../tubes/tube-blocking-distortion-junior-guide.md).
  Use the [audio export guide](../tubes/tube-audio-wave-lab.md) to compare
  recordings at matched levels.
