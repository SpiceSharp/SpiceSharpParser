# Lesson 6 · Measure the onset of clipping

[← Lesson 5](05-preamp.md) · [Handbook](../audio-circuits-spice-junior-handbook.md) · [Run this example](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) · [Lesson 7 →](07-output.md)

Turn up the gain of a stage with two opposite-facing diodes in its feedback path. Does doubling the nominal gain still double the output peak?

Save the following as `06-clipping.cir` and run `dotnet run -- 06-clipping.cir` with the [handbook program](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c).

```spice
* Lab 6: Sweep the drive resistor from 5 kOhm to 100 kOhm
.SUBCKT OPAMP_OD INP INM OUT
RIN INP INM 10MEG
E1 INT 0 INP INM 100k
ROUT INT OUT 50
.ENDS

.MODEL D1N4148 D(IS=2.52n N=1.752 RS=0.568)
.PARAM r_drive=5k

VIN in 0 SIN(0 40m 1k)

* Non-inverting soft feedback clipper: linear gain = 1 + r_drive / 1k
XOD in fb out OPAMP_OD
R_F out fb {r_drive}
R_G fb 0 1k
D1 out fb D1N4148
D2 fb out D1N4148
R_L out 0 100k

.STEP PARAM r_drive LIST 5k 25k 100k
.TRAN 10u 10m 0 10u
.MEAS TRAN out_pk MAX V(out) FROM=5m TO=10m
.FOUR 1k V(out)
.SAVE V(in) V(out)
.END
```

## Compare peaks with harmonics

| `r_drive` | Gain if the diodes stayed off | Measured peak | THD |
| --- | ---: | ---: | ---: |
| 5 kΩ | 6 | 0.239 V | 0.11% |
| 25 kΩ | 26 | 0.454 V | 20.00% |
| 100 kΩ | 101 | 0.473 V | 30.38% |

With the diodes off, the approximate gain is `1 + R_F / R_G`. At the first setting the prediction is `6 × 40 mV = 0.240 V`. At larger swings the diodes conduct more current, increasing feedback near each peak. The output peak barely grows between the last two settings, while the waveform changes shape.

The [Fourier report](../../four.md) measures harmonics of the 1 kHz tone. SpiceSharpParser combines harmonics 2 through 9 for this THD result. It does not include broadband noise. The op-amp model here has no supply limits. The diodes produce the compression.

## Change one thing

Reduce `40m` to `4m` in the source. Predict which setting is closest to the linear gain again. Compare the three THD values before drawing a conclusion from peak voltage alone.

[Compare clipping circuits](../guitar-pedals-clipping-junior-guide.md) · [How Fourier analysis works](../../four-theory.md)

---

[← Lesson 5](05-preamp.md) · [Handbook](../audio-circuits-spice-junior-handbook.md) · [Run this example](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) · [Lesson 7 →](07-output.md)
