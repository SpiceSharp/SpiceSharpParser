# Lesson 8 · Trace a complete audio signal chain

[← Lesson 7](07-output.md) · [Handbook](../audio-circuits-spice-junior-handbook.md) · [Run this example](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) · [More projects](../README.md)

Start with a 50 mV input. One buffer, two stages with nominal voltage gain of ten and a current driver feed a model of a loudspeaker. Predict 5 V at the end if the filters and output stage had no loss. Which node first departs from that estimate?

Save the following as `08-system.cir` and run `dotnet run -- 08-system.cir` with the [handbook program](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c).

```spice
* Lab 8: Complete 4-Stage Audio Chain (Source -> Buffer -> Preamp -> Driver -> Class-AB -> 8-Ohm Speaker)
.SUBCKT OPAMP_AUDIO INP INM OUT
RIN INP INM 10MEG
E1 INT 0 INP INM 100k
ROUT INT OUT 50
.ENDS

.MODEL QPWR_N NPN(IS=1e-13 BF=100 VAF=80 RB=1 RC=0.2 RE=0.1)
.MODEL QPWR_P PNP(IS=1e-13 BF=100 VAF=80 RB=1 RC=0.2 RE=0.1)
.MODEL D1N4148 D(IS=2.52n N=1.752 RS=0.568)

V_POS vpos 0 DC 15
V_NEG vneg 0 DC -15

* 50 mV guitar/line source with 10 kOhm source impedance
V_SIG sig_raw 0 DC 0 AC 50m SIN(0 50m 1k)
R_SRC sig_raw in_jack 10k

* STAGE 1: High-Z Unity Buffer
XBUF in_jack s1_buf s1_buf OPAMP_AUDIO

* STAGE 2: Active +20 dB (10x) Preamp with 16 Hz HPF & 22 kHz LPF
C_HP s1_buf s2_in 1u
R_HP s2_in 0 10k
XPRE s2_in s2_fb s2_out OPAMP_AUDIO
R_F2 s2_out s2_fb 9k
R_G2 s2_fb 0 1k
R_LP s2_out s3_in 1k
C_LP s3_in 0 7.2n

* STAGE 3: Driver with a nominal gain of 10
XDRV s3_in s3_fb s3_drv OPAMP_AUDIO
R_F3 s3_drv s3_fb 9k
R_G3 s3_fb 0 1k

* STAGE 4: Class-AB Push-Pull Power Amp Stage
R_BP vpos b_top 1k
D_B1 b_top s3_drv D1N4148
D_B2 s3_drv b_bot D1N4148
R_BN b_bot vneg 1k
Q_N vpos b_top e_n QPWR_N
Q_P vneg b_bot e_p QPWR_P
R_EN e_n spk 0.33
R_EP e_p spk 0.33

* Nominal 8 Ohm speaker model with a motional resonance
R_VOICE spk n_le 6.8
L_VOICE n_le n_res 0.5m
R_MECH  n_res 0 28
L_MECH  n_res 0 15m
C_MECH  n_res 0 400u

.AC DEC 25 20 20k
.TRAN 10u 6m 0 10u
.FOUR 1k V(spk)

.MEAS AC   s1_1k   FIND VM(s1_buf) AT=1k
.MEAS AC   s2_1k   FIND VM(s2_out) AT=1k
.MEAS AC   spk_1k  FIND VM(spk)    AT=1k
.MEAS AC   spk_50  FIND VM(spk)    AT=50
.MEAS TRAN spk_pk  MAX  V(spk)     FROM=3m TO=6m
.SAVE V(s1_buf) V(s2_out) V(spk)
.END
```

## Work from the input toward the speaker

You may see diagnostic `SSP5006` about large capacitors. This example already limits the maximum step to 10 µs with the fourth number in `.TRAN 10u 6m 0 10u`. To check the accuracy, halve that last number and compare the peak and THD across runs.

| Probe | What it checks | Expected result |
| --- | --- | ---: |
| `s1_1k` | Buffer output at 1 kHz | 0.0500 V |
| `s2_1k` | First gain stage at 1 kHz | 0.500 V |
| `spk_1k` | Small-signal speaker voltage at 1 kHz | 4.670 V |
| `spk_50` | Small-signal speaker voltage at 50 Hz | 4.625 V |
| `spk_pk` | Time-domain peak at 1 kHz | 4.577 V |

Each 9 kΩ feedback resistor works with a 1 kΩ resistor for a nominal gain of `1 + 9/1 = 10`. The coupling and low-pass networks shape that response. The final transistor pair has finite output resistance and drives a frequency-dependent load.

The AC calculation uses the slope at the DC operating point. The transient run follows the full swing, including the changing conduction of the transistor pair. Its peak can differ from the AC prediction. The Fourier report gives about 0.09% THD for this particular input.

## Change one thing

Change `C_HP` from `1u` to `100n`. The nominal high-pass cutoff moves from 15.9 Hz to 159 Hz. Expect the 50 Hz output to fall more than the 1 kHz output. If the buffer reading changes substantially, check which capacitor you edited.

[Diagnose noise or distortion](../audio-noise-distortion-troubleshooter-junior-guide.md) · [Run a complete amplifier recipe](../../../../../circuits/cookbook/pure-spice/bjt-class-ab-audio-amplifier/README.md)

---

[← Lesson 7](07-output.md) · [Handbook](../audio-circuits-spice-junior-handbook.md) · [Run this example](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) · [More projects](../README.md)
