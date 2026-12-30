# Negative Feedback Without Fear: Stable Gain, Wider Bandwidth, Less Distortion (Very Easy Audio Basics)

[All Very Easy Audio Basics](README.md#audio-basics) · [Previous: Phase, Polarity & Summing ←](audio-basics-phase-polarity-summing.md) · [Next: Clean Power for Audio →](audio-basics-power-supply-ripple.md)

> **One idea:** Negative feedback compares the output with the input, subtracts a controlled fraction of the output, and lets a high-gain amplifier correct its own error. That trades excess gain for a stable gain, lower distortion, and wider bandwidth.

![Two-panel plot: closed-loop gain stays near 10 while open-loop gain changes from 100 to 10000, and negative feedback moves an open-loop 10 Hz corner to about 1 kHz.](../../figures/audio-basics-negative-feedback-plot.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **Negative feedback subtracts a scaled copy of the output from the input.** The amplifier then responds only to the small difference.
2. **Closed-loop gain is `A / (1 + Aβ)`.** `A` is the raw amplifier gain and `β` is the fraction fed back.
3. **When `Aβ` is much greater than 1, gain is almost `1 / β`.** That makes gain depend on stable resistors instead of transistor or tube variations.
4. **Feedback reduces distortion.** The loop measures the output error and uses excess gain to correct it.
5. **Feedback widens bandwidth by the same factor that it lowers gain.** Gain and bandwidth trade against each other through the gain-bandwidth product.
6. **Feedback has limits.** It cannot repair clipping against the supply rails, and too much phase shift at high frequency can turn it into oscillation.

---

<details>
<summary><strong>Plain-English word decoder (click to expand)</strong></summary>

| Word | Plain-English meaning | Example in this guide |
| --- | --- | --- |
| **Open-loop gain (`A`)** | Gain of the amplifier before any output-to-input feedback is connected. | `A = 1000` means a 1 mV input would ideally produce 1 V. |
| **Feedback factor (`β`)** | The fraction of the output returned to the subtracting input. | `β = 0.1` returns one tenth of the output. |
| **Loop gain (`Aβ`)** | How much gain is available inside the feedback loop. | `A = 1000`, `β = 0.1` gives `Aβ = 100`. |
| **Closed-loop gain** | The final gain with feedback connected: `A / (1 + Aβ)`. | `1000 / 101 ≈ 9.90`. |
| **Non-inverting amplifier** | An op-amp circuit whose feedback divider sets `1 + R_f / R_g`. | `R_f = 9 kΩ`, `R_g = 1 kΩ` gives a target gain of 10. |
| **Decibel (dB)** | `20 × log10(voltage gain)`. | Gain `10` is `+20 dB`; gain `1000` is `+60 dB`. |
| **Bandwidth** | The frequency range where gain stays within 3 dB of its low-frequency value. | A 10 Hz open-loop pole becomes a 1 kHz closed-loop corner with `Aβ` around 100. |
| **Distortion (THD)** | Energy added at harmonics instead of the original sine frequency. | A clipped sine has high THD; feedback reduces the error that causes it. |

</details>

---

## 1. The Cruise-Control Idea

Driving a car at a constant speed is hard if you only set the gas pedal once: hills and headwinds change the speed. Cruise control watches the speedometer, compares actual speed with the target, and gently adjusts the pedal. The engine still does the work, but the result follows the **setting**, not every quirk of the engine.

An audio amplifier with negative feedback works the same way:

![Two-panel schematic: cruise-control negative feedback loop subtracting beta times V_out from V_in, and a 10x non-inverting op-amp using 9 kOhm and 1 kOhm feedback resistors.](../../figures/audio-basics-negative-feedback-diagram.svg)

The feedback network sends `β × V_out` back to the **subtracting** input. When the output is too large, the difference at the input gets smaller and the amplifier pulls back. When `Aβ` is much larger than 1, the output settles at whatever value makes the input difference small — and that value is set by `β`.

---

## 2. The Four Sentences That Cover 90% of It

1. Open-loop gain is `A`. Feedback factor is `β`.
2. The error that drives the amplifier is `V_in − β × V_out`.
3. Therefore `V_out = A × (V_in − β × V_out)`, which rearranges to:

   ```text
   V_out / V_in = A / (1 + A × β)
   ```

4. When `A × β ≫ 1`, the `A` cancels from top and bottom:

   ```text
   V_out / V_in ≈ 1 / β
   ```

For the common non-inverting op-amp circuit, `R_f` goes from output to the `−` input, and `R_g` goes from the `−` input to ground:

```text
β = R_g / (R_f + R_g)
closed-loop gain = 1 + R_f / R_g
```

For `R_f = 9 kΩ` and `R_g = 1 kΩ`, `β = 0.1` and the target gain is `10`. The amplifier only needs `A ≫ 10` for that formula to be accurate.

---

## 3. SPICE Check 1: Gain Stops Depending on the Amplifier

```spice
* Feedback gain desensitization
.PARAM A=1k
VIN in 0 DC 1
E_OPEN open 0 in 0 {A}
R_OPEN open 0 10k
E_AMP out 0 in fb {A}
R_FB out fb 9k
R_G fb 0 1k
R_LOAD out 0 10k
.STEP PARAM A LIST 100 1k 10k
.OP
.MEAS OP open_gain MAX V(open)
.MEAS OP closed_gain MAX V(out)
.SAVE V(open) V(out)
.END
```

`R_FB` and `R_G` set `β = 1 kΩ / (9 kΩ + 1 kΩ) = 0.1`. `E_AMP` is a simple voltage-controlled voltage source with gain `A`; its inverting-like input is the difference between `in` and `fb`.

| Open-loop gain `A` | `open_gain` | `closed_gain` | Formula `A / (1 + 0.1A)` |
| ---: | ---: | ---: | ---: |
| 100 | 100 | 9.0909 | 9.0909 |
| 1,000 | 1,000 | 9.9010 | 9.9010 |
| 10,000 | 10,000 | 9.9900 | 9.9900 |

Without feedback, a 100× change in `A` (1,000 to 100,000) would be a 100× change in gain. With `β = 0.1`, `A` changing from 1,000 to 10,000 changes the closed-loop gain only from **9.90 to 9.99** — under 1%.

**The trade is visible in the table:** the closed-loop gain is capped near 10 even when the raw amplifier has a gain of 10,000. We gave up 60 dB of excess gain to make the answer depend on two stable resistors instead of a transistor's wildly varying gain.

---

## 4. SPICE Check 2: Feedback Reduces Distortion

Real amplifiers bend their transfer curve near the supply rails. Here is a deliberately simple soft-clipping amplifier:

```spice
* Feedback distortion reduction
VIN in 0 SIN(0 0.3 1k)
B_OPEN open 0 V={5*tanh(1000*V(in))}
R_OPEN open 0 10k
B_AMP out 0 V={5*tanh(1000*V(in,fb))}
R_FB out fb 9k
R_G fb 0 1k
R_LOAD out 0 10k
.TRAN 2u 6m 0 2u
.FOUR 1k V(open) V(out)
.MEAS TRAN out_pk MAX V(out) FROM=2m TO=6m
.SAVE V(open) V(out)
.END
```

`tanh` gives a smooth saturation at about `±5 V`, with a small-signal gain around `5000`. The open-loop copy is driven directly by `in`. The closed-loop copy puts the same nonlinear amplifier inside the `9 kΩ / 1 kΩ` feedback loop.

| Output | Peak voltage | `.FOUR` THD | What the curve does |
| --- | ---: | ---: | --- |
| Open-loop `V(open)` | ≈5.0 V (clipped) | **42.9%** | Driven far past its knee into a near-square wave |
| Closed-loop `V(out)` | **2.993 V** | **0.0081%** | The loop holds the output near the 10× target and works hard to cancel the bend |

The closed-loop THD is more than **5,000× lower** than the open-loop THD. The loop does not make the transistor linear; it measures the output error and uses the excess gain to correct it.

This is why an audio op-amp with 100 dB of open-loop gain can produce a clean 20 dB line stage. The remaining 80 dB of loop gain is excess "fuel" used to suppress distortion, supply ripple, and component variations.

---

## 5. SPICE Check 3: Feedback Trades Gain for Bandwidth

A real amplifier's gain falls at high frequency. Model it with an op-amp gain of 1000 and a single low-pass pole at 10 Hz:

```spice
* Feedback bandwidth
VIN in 0 AC 1
E_OPEN raw1 0 in 0 1000
R_P1 raw1 open 1k
C_P1 open 0 15.915u
R_L1 open 0 1Meg
E_AMP raw2 0 in fb 1000
R_P2 raw2 out 1k
C_P2 out 0 15.915u
R_FB out fb 9k
R_G fb 0 1k
R_L2 out 0 1Meg
.AC DEC 20 1 100k
.MEAS AC open_10 FIND VM(open) AT=10
.MEAS AC open_1k FIND VM(open) AT=1k
.MEAS AC closed_10 FIND VM(out) AT=10
.MEAS AC closed_1k FIND VM(out) AT=1k
.SAVE VM(open) VM(out)
.END
```

`1 kΩ × 15.915 µF` gives `f_p = 1 / (2πRC) ≈ 10 Hz`, so the open-loop gain-bandwidth product is `1000 × 10 Hz = 10 kHz`.

| Frequency | Open-loop gain (`open`) | Closed-loop gain (`out`) |
| ---: | ---: | ---: |
| 10 Hz | 706.8 V (the −3 dB corner) | 9.89 V (still flat) |
| 1 kHz | 10.0 V | 7.03 V (the new −3 dB corner is about 1 kHz) |

Feedback reduced the gain by about **101×** (`1 + Aβ = 101`) and moved the corner up by about the same factor. A **10 kHz gain-bandwidth product** can therefore deliver either `×1000` up to 10 Hz or `×10` up to about 1 kHz. It cannot deliver both at once. This is the same gain-bandwidth trade-off described in the [Op-Amp Guide](opamp-audio-junior-guide.md).

---

## 6. When Feedback Bites Back

Feedback is not automatically "good". Remember these limits:

- **It only corrects what stays inside the loop.** If the output stage clips against the supply rail, no amount of feedback can invent missing voltage.
- **Too much phase shift at high frequency turns negative feedback positive.** Op-amps need internal compensation; discrete amplifiers need care with layout, capacitance, and compensation capacitors. Otherwise they can oscillate.
- **Feedback reduces gain and raises the noise floor** if the circuit is poorly designed. Clean gain staging still matters; see [Decibels & Gain Staging](decibels-gain-staging-junior-guide.md).
- **Guitar amplifiers sometimes use little or no global feedback on purpose.** A looser speaker damping and more gradual overload can be part of the intended sound. Feedback is a design choice, not a moral rule.

## 7. Try It Yourself

1. In the first netlist, change `R_FB` from `9k` to `99k` and `R_G` to `1k`. What is the new target gain, and how close is `A = 100` to it?
2. In the distortion netlist, lower `R_FB` to `3k` (stronger feedback, target gain 4). Does THD fall further? What happens to the output peak?
3. In the bandwidth netlist, change `R_FB` from `9k` to `999Meg` (almost no feedback). What happens to the DC gain and the −3 dB corner?

## 8. Remember This

- Closed-loop gain is `A / (1 + Aβ)`, approximately `1 / β` when `Aβ ≫ 1`.
- Feedback makes gain depend on stable resistors instead of variable device gain.
- Excess loop gain is spent reducing distortion and widening bandwidth.
- Gain-bandwidth product stays roughly constant: lower gain buys proportionally more bandwidth.
- Check clipping, phase margin, and noise before adding more feedback.

## Where to Go Next

- [Op-Amps, Active Filters & Baxandall Tone Controls](opamp-audio-junior-guide.md) — the two golden rules in real audio chips.
- [Transistor Preamps](transistor-preamp-junior-guide.md) — local emitter feedback in a discrete stage.
- [Tube Negative Feedback & Damping](../tubes/tube-nfb-damping-junior-guide.md) — feedback around a tube amplifier and its speaker-load effect.
- [Audio Amplifiers: Classes & Topologies](audio-amplifier-classes-junior-guide.md) — why output stages still need heat sinks.
