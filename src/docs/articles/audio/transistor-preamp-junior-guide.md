# A transistor preamp in four measurements

[Audio circuits](README.md) · [Interactive preamp](../../interactive/transistor-preamp-lab.html) · [BJT reference](../bjt.md) · [Power amplifiers](transistor-amp-speaker-power-junior-guide.md)

You have a 12 V supply and a transistor of uncertain current gain. Can
you keep its collector near 6 V so that the signal has room to swing
both ways? First set the [bias](#set-the-idle-voltage), then compare
[gain and distortion](#choose-the-gain), [loading](#check-both-ends-of-the-preamp)
and [supply noise](#trace-hum-from-the-supply).

## Set the idle voltage

Run this netlist with the [file example](../../../../PROJECT_GUIDE.md#quick-example).
Both circuits share the same supply and collector resistance. Each step
changes the model's forward current gain parameter `BF`. Predict which
collector voltage will move more.

```spice
Beta-Spread Bias Test: Naive 1-Resistor vs Voltage-Divider + RE
.PARAM beta=170
VCC vcc 0 12

* --- Stage 1: Naive single base resistor (tuned for ~6 V at beta=170) ---
RB_BAD vcc b_bad 1.5MEG
RC_BAD vcc c_bad 4.7k
Q_BAD c_bad b_bad 0 QN_SWEEP

* --- Stage 2: Stiff voltage divider (82k / 18k) + 1.04k emitter resistor ---
R1 vcc b_good 82k
R2 b_good 0 18k
RC_GOOD vcc c_good 4.7k
RE_GOOD e_good 0 1.04k
Q_GOOD c_good b_good e_good QN_SWEEP

.MODEL QN_SWEEP NPN(IS=6.734f BF={beta} VAF=74)
.STEP PARAM beta LIST 100 200 400
.OP
.SAVE V(c_bad) V(c_good)
.MEAS OP vc_naive AVG V(c_bad)
.MEAS OP vc_div   AVG V(c_good)
.END
```

| `BF` | Single base resistor, `vc_naive` | Divider and emitter resistor, `vc_div` |
| ---: | ---: | ---: |
| 100 | 8.09 V | 6.11 V |
| 200 | 4.53 V | 5.73 V |
| 400 | 0.20 V | 5.51 V |

At `BF=400` the first transistor is close to saturation. Its collector
has almost no room to move downward. The second collector changes by
only 0.60 V across the entire sweep.

## Key ideas

- **Bias** is the operating point before the signal arrives. Use [`.OP`](../op.md) to check it first.
- **Emitter feedback** stabilizes the current. An increase in current raises
  the voltage across `RE_GOOD`. With a nearly fixed base voltage, the
  base-emitter voltage falls and opposes that increase.
- **Loading** changes the voltage delivered by the previous stage. Evaluate
  each stage with its intended source and load attached.

![Bias network, collector load and emitter resistors in a common-emitter preamp.](../../figures/transistor-preamp-topology-diagram.svg)

<details>
<summary>Estimate the DC voltage before running SPICE</summary>

Ignore base current on the first pass. The divider gives
`12 × 18 / (82 + 18) = 2.16 V`. With an estimated 0.70 V base-emitter
drop, the emitter current is `(2.16 − 0.70) / 1.04 kΩ ≈ 1.40 mA`.
Approximating collector current by that value gives
`12 − 1.40 mA × 4.7 kΩ ≈ 5.4 V`.

Base current loads the divider. Its equivalent resistance is
`82 kΩ ∥ 18 kΩ = 14.76 kΩ`, so even 10 µA lowers the base voltage by
about 0.15 V. This helps explain why the simulated collector voltage
changes with `BF`. Device current gain also varies with operating point.

</details>

## Choose the gain

The three stages use the same total DC emitter resistance. A bypass
capacitor diverts some of the changing signal current around that
resistance. Predict which stage will have the largest output and which
will produce the fewest harmonics.

```spice
Preamp Emitter Degeneration: Full Bypass vs Split-RE vs Unbypassed
VCC vcc 0 12
VIN in 0 SIN(0 15m 1k)

* --- 1. Full Bypass (RE1 = 0, entire 1.04k bypassed by 100 uF -> huge gain, high THD) ---
CIN1 in b1 10u
R1A vcc b1 82k
R1B b1 0 18k
RC1 vcc c1 4.7k
Q1 c1 b1 e1 QN3904
RE1_FULL e1 0 1.04k
CE1 e1 0 100u
COUT1 c1 out_full 10u
RL1 out_full 0 47k

* --- 2. Split RE (220 Ohm unbypassed + 820 Ohm bypassed -> ~17x clean gain) ---
CIN2 in b2 10u
R2A vcc b2 82k
R2B b2 0 18k
RC2 vcc c2 4.7k
Q2 c2 b2 e2 QN3904
RE2_AC e2 e2_byp 220
RE2_DC e2_byp 0 820
CE2 e2_byp 0 100u
COUT2 c2 out_split 10u
RL2 out_split 0 47k

* --- 3. Fully Unbypassed (1.04k AC+DC -> ~4x gain) ---
CIN3 in b3 10u
R3A vcc b3 82k
R3B b3 0 18k
RC3 vcc c3 4.7k
Q3 c3 b3 e3 QN3904
RE3 e3 0 1.04k
COUT3 c3 out_unbyp 10u
RL3 out_unbyp 0 47k

.MODEL QN3904 NPN(IS=6.734f BF=250 VAF=74 RB=10 RE=0.5 CJE=3.6p CJC=4.4p TF=0.3n)
.TRAN 10u 25m 0 10u
.FOUR 1k V(out_full) V(out_split) V(out_unbyp)
.MEAS TRAN pp_full  PP V(out_full)  FROM=20m TO=25m
.MEAS TRAN pp_split PP V(out_split) FROM=20m TO=25m
.MEAS TRAN pp_unbyp PP V(out_unbyp) FROM=20m TO=25m
.END
```

| Emitter resistance left unbypassed | Output peak to peak | Peak-to-peak ratio | Total harmonic distortion |
| --- | ---: | ---: | ---: |
| None | 5.898 V | 197 | 11.73% |
| 220 Ω | 0.529 V | 17.6 | 0.089% |
| 1.04 kΩ | 0.120 V | 4.0 | 0.0044% |

The input is 15 mV **peak**, or 30 mV peak to peak. Dividing by 15 mV
would overstate each ratio by a factor of two. The fully bypassed
waveform is visibly nonlinear, so its peak ratio is a poor estimate of
small-signal gain. [`.FOUR`](../four.md) measures the harmonic content.

### Estimate the split stage by hand

At 1 kHz, the 100 µF capacitor has about 1.6 Ω reactance. It effectively
bypasses the lower 820 Ω resistor. The collector sees the parallel
combination of 4.7 kΩ and 47 kΩ, about 4.27 kΩ. Near 1.3 mA, the
transistor's incremental emitter resistance is roughly
`26 mV / 1.3 mA = 20 Ω` at room temperature. That gives

`gain ≈ −4270 / (220 + 20) = −17.8`.

The negative sign means an increase in input voltage lowers the
collector voltage. A 15 mV peak input should yield approximately
267 mV peak, close to the 0.529 V peak-to-peak result. This estimate
ignores finite transistor output resistance and assumes a light load.
For the feedback mechanism see [Analog Devices' common-emitter lab](https://wiki.analog.com/university/courses/electronics/electronics-lab-ce-loop-gain).

## Reading the plots

![Collector voltage versus gain parameter, and gain and distortion with three bypass arrangements.](../../figures/transistor-preamp-plot.svg)

Read across the collector-voltage curves at a fixed `BF`. Then compare
the three bypass choices at the same input level. Maximum gain and
minimum distortion occur at opposite ends of this experiment.

![Source, input impedance, common-emitter stage and output buffer.](../../figures/transistor-preamp-chain-diagram.svg)

## Check both ends of the preamp

This AC sweep tests two independent questions. The first pair of networks
models a source with 10 kΩ series resistance. The second compares a common-
emitter stage driving 1 kΩ directly with the same stage followed by an
emitter follower.

```spice
Preamp Impedance Matching: 1 MOhm JFET Input & Emitter-Follower Output Buffer
VCC vcc 0 12

* --- Part 1: 10 kOhm guitar pickup driving BJT divider (14.8k) vs 1 MOhm JFET gate ---
VPICKUP p_raw 0 DC 0 AC 1
RPICK1 p_raw p_bjt 10k
CIN_BJT p_bjt b_in 10u
R1_IN vcc b_in 82k
R2_IN b_in 0 18k
Q_IN vcc b_in e_in QN3904
RE_IN e_in 0 1k

RPICK2 p_raw p_jfet 10k
CIN_J p_jfet g_in 10u
RG_J g_in 0 1MEG
J_IN vcc g_in s_in J2N5457
RS_J s_in 0 2.2k

* --- Part 2: Split-RE CE Preamp into heavy 1 kOhm load (Unbuffered vs Buffered) ---
VIN2 a_in 0 DC 0 AC 1
CIN_A a_in b_a 10u
RA1 vcc b_a 82k
RA2 b_a 0 18k
RCA vcc c_a 4.7k
QA c_a b_a e_a QN3904
REA1 e_a e_ab 220
REA2 e_ab 0 820
CEA e_ab 0 100u
COUT_RAW c_a out_raw 100u
RL_RAW out_raw 0 1k

CIN_B a_in b_b 10u
RB1 vcc b_b 82k
RB2 b_b 0 18k
RCB vcc c_b 4.7k
QB c_b b_b e_b QN3904
REB1 e_b e_bb 220
REB2 e_bb 0 820
CEB e_bb 0 100u
* Stage 2: Direct-coupled Emitter Follower buffer reduces loading on the collector
QBUF vcc c_b e_buf QN3904
RBUF e_buf 0 1k
COUT_BUF e_buf out_buf 100u
RL_BUF out_buf 0 1k

.MODEL QN3904 NPN(IS=6.734f BF=250 VAF=74)
.MODEL J2N5457 NJF(VTO=-1.8 BETA=1.3m LAMBDA=2m)
.AC DEC 20 20 50k
.MEAS AC pickup_bjt  FIND VM(b_in)    AT=1k
.MEAS AC pickup_jfet FIND VM(g_in)    AT=1k
.MEAS AC gain_raw_1k FIND VM(out_raw) AT=1k
.MEAS AC gain_buf_1k FIND VM(out_buf) AT=1k
.END
```

| Measurement at 1 kHz | Without the high-impedance buffer | With the buffer |
| --- | ---: | ---: |
| Fraction of source voltage at the input | 58.4% at the BJT base | 99.0% at the JFET gate |
| Gain into the 1 kΩ load | 3.43 | 18.59 |

The 1 MΩ gate resistor and 10 kΩ source predict `1000 / 1010 = 0.990`.
This test measures the **gate** voltage. It does not measure source-
follower gain or model the inductance of a real pickup.

At the output, the emitter follower supplies load current. Its own voltage
gain is close to one. The larger overall gain comes from relieving the
collector of the 1 kΩ load.

## Trace hum from the supply

The input signal is grounded through a capacitor. The only AC excitation
is 0.2 V on the supply. Compare the output before and after adding a
220 Ω resistor and a 220 µF local reservoir capacitor.

```spice
Preamp Power-Rail Hum Rejection: Direct Dirty Rail vs 220 Ohm + 220 uF RC Filter
* Dirty +12 V power rail carrying 200 mVpk (400 mVpp) of 120 Hz rectifier ripple
VCC_DIRTY vcc_d 0 DC 12 AC 0.2

* --- Preamp 1: Powered straight from dirty rail (no RC decoupler) ---
R1D vcc_d bd 82k
R2D bd 0 18k
CIN_D 0 bd 10u
RCD vcc_d cd 4.7k
QD cd bd ed QN3904
RED1 ed edb 220
RED2 edb 0 820
CED edb 0 100u
COUTD cd hum_direct 10u
RLD hum_direct 0 47k

* --- Preamp 2: Powered via 220 Ohm + 220 uF RC decoupler (f_c = 3.3 Hz) ---
RDEC vcc_d vcc_f 220
CDEC vcc_f 0 220u
R1F vcc_f bf 82k
R2F bf 0 18k
CIN_F 0 bf 10u
RCF vcc_f cf 4.7k
QF cf bf ef QN3904
REF1 ef efb 220
REF2 efb 0 820
CEF efb 0 100u
COUTF cf hum_filt 10u
RLF hum_filt 0 47k

.MODEL QN3904 NPN(IS=6.734f BF=250 VAF=74)
.AC DEC 20 20 2k
.MEAS AC hum_unfiltered FIND VM(hum_direct) AT=120
.MEAS AC hum_filtered   FIND VM(hum_filt)   AT=120
.END
```

At 120 Hz, the output drops from 180.4 mV to 4.96 mV. The improvement is
`20 log₁₀(180.4 / 4.96) ≈ 31.2 dB`. This is the change between circuits.
To calculate supply rejection for either one, reference its output to
the applied 200 mV ripple. Also check the DC voltage lost in the resistor
before using the filter with a different stage.

![Input loading, buffered gain into 1 kΩ and coupling of supply ripple to the output.](../../figures/transistor-preamp-impedance-hum-plot.svg)

## Repeat the bias sweep in C#

Use the [console setup](../intro.md#installation) and replace `Program.cs`.
Each row corresponds to a value of `beta` in the order listed by `.STEP`.

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;

const string netlist = """
    Beta Stability Check
    .PARAM beta=170
    VCC vcc 0 12
    RB_BAD vcc b_bad 1.5MEG
    RC_BAD vcc c_bad 4.7k
    Q_BAD c_bad b_bad 0 QN
    R1 vcc b_good 82k
    R2 b_good 0 18k
    RC_GOOD vcc c_good 4.7k
    RE_GOOD e_good 0 1.04k
    Q_GOOD c_good b_good e_good QN
    .MODEL QN NPN(IS=6.734f BF={beta} VAF=74)
    .STEP PARAM beta LIST 100 200 400
    .OP
    .SAVE V(c_bad) V(c_good)
    .MEAS OP vc_naive AVG V(c_bad)
    .MEAS OP vc_div   AVG V(c_good)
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

var naive = result.Model.Measurements["vc_naive"];
var div = result.Model.Measurements["vc_div"];
for (int i = 0; i < naive.Count; i++)
    Console.WriteLine($"Run {i + 1}: Naive Vc = {naive[i].Value:F2} V | Divider+RE Vc = {div[i].Value:F2} V");
```

## Check your understanding

In the [preamp lab](../../interactive/transistor-preamp-lab.html), compare
a 1 µF bypass capacitor with 100 µF. Which change should be easiest to
see at the low-frequency end?

<details>
<summary>Check the direction of change</summary>

At 100 Hz, 1 µF presents about 1.59 kΩ, whereas 100 µF presents about
15.9 Ω. The smaller capacitor leaves more emitter feedback at low
frequencies, so the low-frequency gain falls. The DC bias stays similar
because both capacitors are open circuits in the steady-state model.

</details>

Next, compare the [complete preamp design](../../../../circuits/cookbook/pure-spice/bjt-audio-preamplifier/README.md)
with the [speaker output stage](transistor-amp-speaker-power-junior-guide.md).
