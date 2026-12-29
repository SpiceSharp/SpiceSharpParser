# Phase, Polarity & Summing: Why Two Signals Can Cancel (Very Easy Audio Basics)

[All Very Easy Audio Basics](../index.md#very-easy-audio-basics) · [Previous: Volume Potentiometers ←](audio-basics-volume-potentiometers.md) · [Next: Negative Feedback →](audio-basics-negative-feedback.md)

> **One idea:** When two audio signals are added, their peaks either line up and add, or oppose and cancel. A **polarity flip** is a 180° reversal at every frequency. A **time delay** produces a different phase shift at every frequency, creating a comb of peaks and notches.

![Two-panel plot: comb response for a direct signal plus a copy delayed by 1 ms, and summed RMS voltages of 1.000 V, 0.000 V and 1.414 V at 250 Hz, 500 Hz and 1 kHz.](../figures/audio-basics-phase-summing-plot.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **Phase tells you where one wave sits in its cycle relative to another.** Two waves with peaks at the same time are in phase.
2. **A polarity flip multiplies a signal by −1.** It is a 180° reversal at every frequency.
3. **Equal copies add or cancel depending on their relative sign.** In phase they double (+6 dB); one inverted copy cancels the other.
4. **A time delay gives a different phase shift at every frequency.** The shift is `360° × frequency × delay`; 1 ms is 180° at 500 Hz but 360° at 1 kHz.
5. **Direct plus delayed creates a comb filter.** With 1 ms delay, the first null is 500 Hz and the first peak is 1 kHz.
6. **Check relative polarity in stereo and parallel paths.** A single inverted track usually sounds normal by itself, but summing it with its twin can erase the sound.

---

<details>
<summary><strong>Plain-English word decoder (click to expand)</strong></summary>

| Word | Plain-English meaning | Example in this guide |
| --- | --- | --- |
| **Phase** | Where one sine wave sits in its cycle relative to another, measured in degrees or radians. | A 250 Hz wave delayed by 1 ms is shifted by 90°. |
| **Polarity** | Whether a signal is multiplied by `+1` or `−1`. | Swapping the `+` and `−` wires of one speaker reverses its polarity. |
| **In phase** | Two waves peak at the same time. | Two identical 1 kHz signals add to twice the amplitude. |
| **Out of phase / inverted** | Two waves have equal size and opposite sign. | Two identical signals, one inverted, add to zero. |
| **Summing** | Adding two or more signals into one node, as in a mixer or a speaker crossover. | A passive mixer joins two 1 kΩ resistors at one node. |
| **Delay** | A fixed travel time `T` before a copy arrives. | A reflection, an extra cable, or a digital delay pedal. |
| **Comb filter** | A sum of a signal and a delayed copy; peaks and notches repeat like the teeth of a comb. | 1 ms delay gives a null at 500 Hz and peaks at 1 kHz, 2 kHz, and so on. |

</details>

---

## 1. Adding Signals: The Two Extreme Cases

![Diagram comparing in-phase addition (+6 dB) and 180-degree polarity cancellation (0 V) against direct-plus-1 ms delay comb filtering.](../figures/audio-basics-phase-summing-diagram.svg)

Take two identical 1 kHz sine waves, each with a peak amplitude of 1 V. In a summing node:

```text
Two identical signals in phase:   V_sum = V1 + V2 = 2 V peak   (+6 dB)
One signal inverted:              V_sum = V1 − V1 = 0 V peak   (cancellation)
```

In real circuits the cancellation is never perfect to infinite decimal places, because resistors, cables, and speakers have tolerances. But if the two paths carry the **same waveform with equal amplitude and a 180° shift**, the result is a deep null.

**Where you hear this every day:**

- A stereo pair with one speaker wired backwards loses its center image and bass, because left and right copies of the center signal cancel in the room.
- A dry guitar signal mixed with an inverted effects path can cancel; the same signal mixed with a slightly delayed path produces a comb filter.
- Balanced XLR inputs subtract pin 3 from pin 2. Audio appears as a difference between the pins and is kept; equal hum on both pins is cancelled. See the [Grounding & Balanced XLR Guide](audio-grounding-balanced-hum-junior-guide.md).

A single inverted waveform by itself usually sounds the same to a listener. The cancellation only matters when it is summed with another copy of the same signal.

---

## 2. SPICE Check: In Phase vs Inverted

```spice
* In-phase vs inverted sum
V1 A 0 AC 1
V2 B 0 AC 1
E_INV C 0 B 0 -1
E_SUM1 sum_in 0 VALUE={V(A)+V(B)}
E_SUM2 sum_out 0 VALUE={V(A)+V(C)}
R1 sum_in 0 1Meg
R2 sum_out 0 1Meg
.AC LIN 1 1k 1k
.MEAS AC in_phase FIND VM(sum_in) AT=1k
.MEAS AC inverted FIND VM(sum_out) AT=1k
.END
```

`E_INV` copies `B` with a gain of `−1`. The results are exact:

| Signal | SPICE result | Meaning |
| --- | ---: | --- |
| `in_phase` | 2.000 V | Two 1 V AC sources add |
| `inverted` | 0.000 V | Equal and opposite signals cancel |

---

## 3. Delay Is Not the Same as Polarity

A polarity flip reverses sign at **all** frequencies. A fixed time delay `T` shifts a sine wave by:

```text
phase shift = 360° × f × T
```

With `T = 1 ms`:

| Frequency | Phase shift from 1 ms delay | `cos(phase / 2)` | Sum of direct + delayed amplitude |
| ---: | ---: | ---: | ---: |
| 250 Hz | 90° | 0.707 | 1.414 V peak |
| 500 Hz | 180° | 0.000 | 0.000 V peak |
| 1 kHz | 360° | 1.000 | 2.000 V peak |
| 1.5 kHz | 540° | 0.000 | 0.000 V peak |
| 2 kHz | 720° | 1.000 | 2.000 V peak |

For two equal-amplitude sine waves with a delay `T`, the summed magnitude is:

```text
|H(f)| = 2 × |cos(π × f × T)|
```

The first **null** is at `f = 1 / (2T)` and the first **peak** is at `f = 1 / T`. With `T = 1 ms`, the first null is 500 Hz and the first peak is 1 kHz. Repeating peaks and nulls form a **comb filter**.

### SPICE Check: One Delay, Three Frequencies

```spice
* Same 1 ms delay at three frequencies
V_A1 a1 0 SIN(0 1 250 0 0 0)
V_B1 b1 0 SIN(0 1 250 1m 0 0)
V_A2 a2 0 SIN(0 1 500 0 0 0)
V_B2 b2 0 SIN(0 1 500 1m 0 0)
V_A3 a3 0 SIN(0 1 1k 0 0 0)
V_B3 b3 0 SIN(0 1 1k 1m 0 0)
E_S1 s1 0 VALUE={V(a1)+V(b1)}
E_S2 s2 0 VALUE={V(a2)+V(b2)}
E_S3 s3 0 VALUE={V(a3)+V(b3)}
R1 s1 0 10k
R2 s2 0 10k
R3 s3 0 10k
.TRAN 5u 10m 0 5u
.MEAS TRAN rms_250 RMS V(s1) FROM=2m TO=10m
.MEAS TRAN rms_500 RMS V(s2) FROM=2m TO=10m
.MEAS TRAN rms_1k RMS V(s3) FROM=2m TO=10m
.SAVE V(s1) V(s2) V(s3)
.END
```

Each pair contains the same 1 V-peak sine source, with the second copy delayed by 1 ms. The `.MEAS` window runs from 2 ms to 10 ms, an exact whole number of cycles for all three frequencies:

| Pair | Ideal RMS (1 V-peak source) | SPICE `RMS` result | What happened |
| --- | ---: | ---: | --- |
| 250 Hz | 1.000 V | 1.000 V | 90° shift; the waves add at 45° to `√2` peak |
| 500 Hz | 0.000 V | 0.000 V | 180° shift; the delayed copy is inverted |
| 1 kHz | 1.414 V | 1.414 V | 360° shift; the waves add directly |

A single 1 V-peak sine has `0.707 V RMS`; two in phase have `2.000 V peak` = `1.414 V RMS`, and two 90° apart have `1.414 V peak` = `1.000 V RMS`.

### Why the Plot Looks Like a Comb

The figure on this page plots `2 × |cos(π f T)|` for `T = 1 ms`. The notches at 500 Hz, 1.5 kHz, and 2.5 kHz are as deep as the ideal model allows, while the peaks at 1 kHz, 2 kHz, and 3 kHz are +6 dB above one source. In a real room, a reflection arrives later and weaker than the direct sound, so its notches are shallower and may shift with listener position.

---

## 4. Try It Yourself

1. Change the delay in the second netlist from `1m` to `2m`. Which frequency hits the first null?
2. Change the 500 Hz sources so one has amplitude `0.5` instead of `1`. What is the residual RMS instead of zero?
3. Change the 1 kHz delayed source amplitude from `1` to `0.8`. What peak amplitude does the sum reach? Compare `1.8 V` with the in-phase `2.0 V`.

## 5. Remember This

- A polarity flip is one number: multiply by `−1`. It reverses every frequency equally.
- A time delay creates frequency-dependent phase: `360° × f × T`.
- Two equal copies add to `+6 dB` in phase, `0 V` at 180°, and `+3 dB` at 90° relative to one source.
- A direct signal plus a delayed copy creates comb filtering: first null at `1 / (2T)`, first peak at `1 / T`.
- Check relative polarity in stereo pairs and parallel signal paths; do not blame "phase" for every tone change without asking whether it is polarity or delay.

## Where to Go Next

- [Filters, EQ & Tone Controls](audio-filters-eq-tone-controls-junior-guide.md) — crossover phase and polarity in speakers.
- [Audio Cables, Ground Loops & Balanced XLR](audio-grounding-balanced-hum-junior-guide.md) — subtraction of common-mode hum.
- [Volume Knobs & Potentiometers](audio-basics-volume-potentiometers.md) — the previous basics article.
- [Negative Feedback Without Fear](audio-basics-negative-feedback.md) — what happens when an amplifier compares output and input.
