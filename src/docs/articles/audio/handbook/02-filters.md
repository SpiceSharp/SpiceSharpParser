# Lesson 2 · Choose which frequencies pass

[← Lesson 1](01-volume.md) · [Handbook](../audio-circuits-spice-junior-handbook.md) · [Run this example](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) · [Lesson 3 →](03-loading.md)

A coupling capacitor should pass bass while blocking DC. Try three values and compare the voltage at 50 Hz. The same source also drives a separate low-pass filter. Predict which output changes when you vary `ccoup`.

Save the following as `02-filters.cir` and run `dotnet run -- 02-filters.cir` with the [handbook program](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c).

```spice
* Lab 2: High-Pass Coupling Cap Sweep (.STEP) & Low-Pass Tone Knob (.AC)
.PARAM ccoup=1u

VIN in 0 DC 0 AC 1

* 1. High-pass coupling network, swept from 10 nF to 1 uF
C_HP in hp_out {ccoup}
R_HP hp_out 0 10k

* 2. Low-Pass Treble Tone Knob (10k + 4.7n -> fc = 3.39 kHz)
R_LP in lp_out 10k
C_LP lp_out 0 4.7n

.STEP PARAM ccoup LIST 10n 100n 1u
.AC DEC 25 20 20k
.MEAS AC hp_50hz  FIND VM(hp_out) AT=50
.MEAS AC hp_1k    FIND VM(hp_out) AT=1k
.MEAS AC lp_100hz FIND VM(lp_out) AT=100
.MEAS AC lp_10k   FIND VM(lp_out) AT=10k
.SAVE VM(hp_out) VM(lp_out)
.END
```

## Compare the two branches

| `ccoup` | `hp_50hz` | `hp_1k` | Approximate high-pass cutoff |
| --- | ---: | ---: | ---: |
| 10 nF | 0.031 V | 0.532 V | 1,592 Hz |
| 100 nF | 0.300 V | 0.987 V | 159 Hz |
| 1 µF | 0.953 V | 1.000 V | 15.9 Hz |

The high-pass branch takes its output across `R_HP`. A larger series capacitor presents less impedance at a given frequency, so more bass reaches the resistor. For an ideal source and this unloaded RC network, the cutoff is `1 / (2πRC)`. At that frequency the output is about 70.7% of the passband value, a drop of roughly 3 dB.

The low-pass branch takes its output across `C_LP`. At higher frequencies the capacitor provides an easier path to ground. All three runs give `lp_100hz ≈ 1.000 V` and `lp_10k ≈ 0.321 V`. Only the other branch contains `{ccoup}`.

## Change one thing

Double `C_LP` to `9.4n`. Its cutoff falls from about 3.39 kHz to 1.69 kHz. Check that the 10 kHz output falls while the high-pass measurements stay fixed.

[Read an AC sweep](../../ac.md) · [Explore tone controls](../audio-filters-eq-tone-controls-junior-guide.md)

---

[← Lesson 1](01-volume.md) · [Handbook](../audio-circuits-spice-junior-handbook.md) · [Run this example](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) · [Lesson 3 →](03-loading.md)
