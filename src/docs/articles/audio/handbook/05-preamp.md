# Lesson 5 · Measure a transistor preamplifier

[← Lesson 4](04-bias.md) · [Handbook](../audio-circuits-spice-junior-handbook.md) · [Run this example](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) · [Lesson 6 →](06-clipping.md)

A microphone signal peaks at 20 mV. A gain of about 12 should produce a peak near 0.24 V. Check the resting voltages, small-signal gain and actual waveform separately.

Save the following as `05-preamp.cir` and run `dotnet run -- 05-preamp.cir` with the [handbook program](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c).

```spice
* Lab 5: Complete Single-Transistor Class-A Audio Preamp (.OP + .AC + .TRAN + .FOUR)
.MODEL QN3904 NPN(IS=1e-14 BF=200 VAF=100 CJE=4.5p CJC=3.5p TF=0.3n)

V_CC vcc 0 DC 12
VIN in 0 DC 0 AC 1 SIN(0 20m 1k)

* Input coupling & voltage-divider base bias
C_IN in base 2.2u
R1 vcc base 100k
R2 base 0   18k

* NPN transistor with collector load & split-emitter feedback
Q1 col base emit QN3904
R_C vcc col 4.7k
R_E1 emit e_mid 330
R_E2 e_mid 0 680
C_E  e_mid 0 47u

* Output coupling into next stage (47 kOhm load)
C_OUT col out 2.2u
R_LOAD out 0 47k

.OP
.AC DEC 25 20 20k
.TRAN 10u 10m 0 10u
.FOUR 1k V(out)

.MEAS OP   vc_dc    AVG V(col)
.MEAS OP   ve_dc    AVG V(emit)
.MEAS AC   gain_1k  FIND VM(out) AT=1k
.MEAS AC   gain_40  FIND VM(out) AT=40
.MEAS TRAN out_pk   MAX V(out)   FROM=5m TO=10m
.SAVE V(col) V(emit) V(out)
.END
```

## Check the stage in order

| Analysis | What to read | Result in this model |
| --- | --- | --- |
| `.OP` | Resting collector and emitter voltages | 6.92 V and 1.10 V |
| `.AC` | Output magnitude for a 1 V small-signal input | 11.16 V at 40 Hz and 11.98 V at 1 kHz |
| `.TRAN` | Output peak for the 20 mV sine input | 0.241 V |
| `.FOUR` | Total harmonic distortion at 1 kHz | About 0.087% |

`AC 1` normalizes the frequency response. It asks for a linearized calculation at the operating point. The time-domain source uses `SIN(0 20m 1k)`. Multiplying 20 mV by 11.98 predicts about 0.240 V, close to the measured peak. An AC magnitude above the supply would still be possible in the linear calculation.

`R1` and `R2` bias the base. Increasing base drive increases collector current and the drop across `R_C`, so the collector voltage falls. A magnitude plot alone hides this inversion. `R_E1` provides feedback. At audio frequencies `C_E` bypasses part of the emitter resistance.

## Change one thing

Remove `C_E`. The DC bias should barely move because the capacitor carries no steady DC current. The AC gain should fall because both emitter resistors now oppose changes in current. Compare `gain_1k` before and after.

[Transistor preamps](../transistor-preamp-junior-guide.md) · [BJT syntax](../../bjt.md)

---

[← Lesson 4](04-bias.md) · [Handbook](../audio-circuits-spice-junior-handbook.md) · [Run this example](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) · [Lesson 6 →](06-clipping.md)
