# Lesson 1 · Set the output of a volume control

[Handbook](../audio-circuits-spice-junior-handbook.md) · [Run this example](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) · [Lesson 2 →](02-filters.md)

A 1 kHz sine wave reaches a volume control. Its peak voltage is 1 V. The top section of the control is 6 kΩ and the bottom section is 4 kΩ. What peak voltage will you measure at the wiper?

The wiper is node `out`. With no other load, the same current flows through both resistors. The bottom resistor takes 4 of the 10 kΩ, so expect **0.4 V peak**.

Save the following as `01-volume.cir` and run `dotnet run -- 01-volume.cir` with the [handbook program](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c).

```spice
* Lab 1: A 1 kHz sine wave through a 0.4 voltage divider
VIN in 0 SIN(0 1 1k)
R_TOP in out 6k
R_BOT out 0 4k

.TRAN 10u 5m 0 10u
.MEAS TRAN in_pk  MAX V(in)  FROM=2m TO=5m
.MEAS TRAN out_pk MAX V(out) FROM=2m TO=5m
.SAVE V(in) V(out)
.END
```

## Read the result

Look for `in_pk ≈ 1 V` and `out_pk ≈ 0.4 V`. The simulator samples the waveform at discrete times. A sample just beside a peak can give 0.39994 V. This agrees with the prediction to three significant figures.

| Line | How to read it |
| --- | --- |
| `VIN in 0 SIN(0 1 1k)` | Voltage at `in` relative to ground, with zero DC offset, 1 V peak amplitude and 1,000 cycles per second |
| `R_TOP` and `R_BOT` | The wiper divides the resistive track into two parts. |
| `.TRAN 10u 5m 0 10u` | Follow five cycles over 5 ms, with a maximum step of 10 µs. |
| `.MEAS TRAN … MAX` | Find each maximum between 2 and 5 ms. |
| `.SAVE` | Make both voltages available to an application that records samples. |

## Follow one cycle

A microphone converts pressure changes to an electrical signal. This source models just one tone. One cycle takes `1 / 1000 Hz = 1 ms`. At the positive peak, 1 V across 10 kΩ gives 0.1 mA, which produces 0.4 V across 4 kΩ. At the negative peak both current and voltage reverse. The output ranges from −0.4 to +0.4 V, or 0.8 V peak to peak.

For a sine wave centered on zero, divide the peak by √2 to get the root mean square (RMS) voltage. The output is about 0.283 V RMS. Its voltage gain in decibels is `20 log₁₀(0.4 / 1) ≈ −7.96 dB`. This says how much the voltage changed. Perceived loudness also depends on the speaker, frequency and listener.

## Change one thing

Add `R_LOAD out 0 4k`. The two 4 kΩ resistors in parallel now act like 2 kΩ. Predict `2 / (6 + 2) = 0.25 V`, then run again. The next stage can change the setting you thought you had.

[Compare linear and audio tapers](../audio-basics-volume-potentiometers.md) · [Read a netlist](../../netlist-basics.md)

---

[Handbook](../audio-circuits-spice-junior-handbook.md) · [Run this example](../audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) · [Lesson 2 →](02-filters.md)
