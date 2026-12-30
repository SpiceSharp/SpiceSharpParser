# Amplifier classes and speaker connections

[Audio circuits](README.md) · [Power stages](transistor-amp-speaker-power-junior-guide.md) · [Push-pull experiment](../tubes/tube-push-pull-junior-guide.md)

Class AB and BTL can describe the same amplifier. The first describes how the output devices conduct. The second describes how the load connects. Read those two parts of a specification separately.

## First calculation

Compare the two speaker terminals in the [bridge experiment](transistor-amp-bridge.md). If each has a 5 V peak sine and they move in opposite directions, what does the speaker see?

The differential voltage reaches **10 V peak**. An 8 Ω resistive load draws 1.25 A peak and receives 6.25 W on average. Each channel carries the full load current and operates as if it were driving 4 Ω. Both terminals are active.

## Key ideas

Class A, B and AB describe the fraction of a cycle for which each output device conducts. A Class D stage switches its output devices. Single-ended, push-pull, output transformerless (OTL) and bridge-tied load (BTL) describe circuit arrangements.

## Model limits

The efficiency examples assume specific operating conditions. Supply losses, idle power, waveform, output swing and load change the result. For a numerical comparison, [sweep the drive level](audio-thermal-heat-management-junior-guide.md#2-find-the-drive-level-with-the-largest-loss).

<details>
<summary>Terms and symbols</summary>

| Term | Plain-English meaning | Why it matters |
| --- | --- | --- |
| **Class A** | Output device conducts for `360°` of the signal cycle. | Best linearity/simplest bias, but high idle heat and low efficiency. |
| **Class B** | Two devices each conduct `180°`, one per half-cycle. | Efficient, but crossover notch around zero if unbiased. |
| **Class AB** | Each device conducts slightly more than `180°` so they overlap. | Main HiFi/power-amp compromise: low crossover distortion + good efficiency. |
| **Class D** | Output devices switch fully ON/OFF at high frequency (PWM). | Very high efficiency (`80–95%`), small/cool; needs output filter/EMI care. |
| **Single-ended** | One output device drives the load through a transformer or coupling cap. | Simple, warm even harmonics, lower power; transformer/cap blocks DC. |
| **Push-pull** | Two devices drive the load in opposite phase. | More power; cancels even harmonics when balanced; needs phase splitting/complementary pair. |
| **OTL** | Output Transformerless: no heavy output transformer. | Saves iron/weight; transistor OTL still needs coupling cap or split rails. |
| **BTL** | Bridge-Tied Load: two outputs drive both speaker terminals oppositely. | Up to `4×` the power of a single-ended output for the same supply rails, no output coupling cap. |
| **Efficiency** | Audio output power divided by DC supply power. | Remaining power becomes heat; efficiency drives heatsink, power-supply, and battery life. |
| **Conduction angle** | Portion of the `360°` cycle during which a device carries current. | Class A `360°`, Class B `180°`, Class AB `180°–360°`, Class D switches. |
| **Crossover distortion** | Notch when push-pull devices hand off near `0 V`. | Fixed by Class AB bias; visible in zoomed waveform plots. |

</details>

## Reading the diagrams

![Push-pull tube schematic showing two EL34 tubes driven out of phase into a center-tapped output transformer.](../../figures/tube-lab-push-pull-diagram.svg)

**Single-ended vs. push-pull:** one device must both source and sink the load
current in a single-ended stage; two devices split the job in push-pull. The
center-tapped transformer combines opposite-phase currents and cancels DC core
flux — which is why push-pull output transformers do not need the big air gap
of single-ended designs.

![Push-pull waveform and harmonic comparison plotted from simulated EL34 stages.](../../figures/tube-lab-push-pull-plot.svg)

**How to read it:** the left panel compares smooth `Class AB1` bias with a cold
`Class B` crossover notch. Zoom around the zero crossing: a dead flat spot is
crossover distortion. The right panel shows single-tube versus matched push-pull
`H2/H4` bars — the symmetric pair cancels even harmonics, leaving odd residual.

![Three transformerless transistor output topologies: capacitor-coupled, split-rail OTL, and bridge-tied load.](../../figures/transistor-amp-otl-topologies-diagram.svg)

**How to read it:** trace the speaker current loop. In capacitor-coupled OTL,
the output cap blocks DC and the speaker sits at ground; in split-rail OTL, the
speaker sits at `0 V` between `+` and `−` rails; in BTL, both ends of the speaker
are driven in opposite phase, nearly doubling voltage swing and giving up to
`4×` the power for the same rails.

![Transistor amplifier output power across topologies and Class AB heat versus Class D efficiency.](../../figures/transistor-amp-speaker-power-plot.svg)

Compare the load powers under the stated assumptions. The drive level for greatest heat in a linear output stage differs from the level that delivers the most power to the load.

## 1. Class A: Always On, Simple and Hot

In Class A, the output device is biased so it conducts for the entire signal
cycle (`360°`). There is no handoff between two devices, so there is no
crossover notch and the transfer curve can be very linear.

**The cost is heat.** Even with silence, the device carries its idle current
through its supply voltage. For a simple resistively loaded stage, maximum
theoretical efficiency is `25%`; a transformer-coupled Class A stage can reach
about `50%` at full swing because the transformer lets the output voltage swing
above `B+` while reducing DC loss. Real single-ended tube amps often run
`15–30%`; transistor Class A runs similarly unless carefully optimized.

A Class A stage can be useful in a small preamp or headphone driver. In a power amplifier the idle current sets a substantial cooling requirement. For example, a stage delivering 10 W at 25% efficiency draws 40 W and dissipates the remaining 30 W.

## 2. Class B and Class AB: Push-Pull Teamwork

In an ideal complementary Class B stage each device conducts for 180° of a sine cycle. Real devices need a control voltage before they pass appreciable current. If both turn off near zero, the output develops a **crossover notch**.

Class AB uses idle current to overlap conduction around that handoff. Compare the [biased and unbiased MOSFET stages](jfet-mosfet-audio-circuits-junior-guide.md#6-how-output-bias-changes-mosfet-distortion-and-efficiency) at the same input level.

- **Bias stability.** At a given current a BJT typically needs less base-emitter voltage as temperature rises. Tracking the bias and adding emitter resistance can reduce changes in idle current. [Test the temperature sweep](audio-thermal-heat-management-junior-guide.md#5-measure-bias-sensitivity-to-temperature).
- **Tube bias.** Check the idle current and the driven plate and screen dissipation. A higher bias can reduce a crossover notch while increasing heat.
- **Balance.** Unequal drive or mismatched devices can leave even harmonics in the output. In a push-pull transformer, unequal DC currents can also leave a net magnetic field.

## 3. Class D: Fast Switches and a Filter

A Class D stage switches between supply levels. With pulse-width modulation, the fraction of time spent high changes with the input. The output filter or load attenuates the switching components. The remaining low-frequency voltage drives the speaker.

A conducting switch has a small voltage drop. An open switch carries little current. Most losses come from on-resistance, switching transitions, gate drive and the output filter. Efficiency therefore varies with output power.

Class D describes the switching stage. The input and modulation can be analog or digital. [Analog Devices explains Class D topologies and filter choices](https://www.analog.com/en/resources/analog-dialogue/articles/class-d-audio-amplifiers.html).

## 4. Single-Ended, Push-Pull, OTL and BTL

These labels answer **how the output is wired**, not how long devices conduct:

- **Single-ended + transformer:** one tube/transistor drives an output
  transformer. Simple, good even harmonics, needs an air-gapped transformer (for
  tube DC) or coupling capacitor; lower power.
- **Push-pull + transformer:** two devices drive opposite ends of a center-tapped
  primary. Cancels even harmonics/DC flux, delivers more power; needs phase
  splitter or complementary drive.
- **OTL (Output Transformerless):** the output devices drive the speaker through
  a coupling capacitor or split supply instead of iron. Common in transistor
  amps and tube headphone amps; speaker OTL requires many parallel tubes or
  high-current transistors.
- **BTL (Bridge-Tied Load):** two amplifier channels drive both speaker
  terminals in opposite phase. For the same supply rails, BTL can swing almost
  twice the voltage across the load → up to `4×` the power of a single-ended
  channel, with no output coupling capacitor. It requires two matched channels
  and a floating load.

## 5. Worked Example — Same `10 W` Into `8 Ω`, Different Heat

Assume the efficiencies below at one operating point. Three amplifiers each deliver **`10 W` average into `8 Ω`**:

| Design | Efficiency at `10 W` | DC power drawn | Heat to remove |
| --- | ---: | ---: | ---: |
| Single-ended Class A tube | `25%` | `10 / 0.25 = 40 W` | `30 W` |
| Class AB transistor | `60%` | `10 / 0.60 ≈ 16.7 W` | `6.7 W` |
| Class D | `90%` | `10 / 0.90 ≈ 11.1 W` | `1.1 W` |

The speaker receives the same `10 W` in all three cases, but the Class A amp
needs a `40 W`-capable power supply and removes `30 W` of heat; the Class D amp
needs about `11 W` of supply and removes `1.1 W`. That is why a `100 W` Class D
amp can fit in a tiny box while a `10 W` single-ended Class A amp needs a large
chassis, transformers, and ventilation.

> **But wait — efficiency is not the whole story.** At low output power, Class
> AB efficiency is much lower than its full-power rating (it still burns idle
> bias), and Class D's switching losses/filter can dominate at very low power.
> Also, a high-efficiency amp can still sound poor if its distortion spectrum,
> noise, output impedance, or speaker interaction is wrong.

## 6. Choosing the Right Class/Topology

| If your goal is... | Start with... | Why |
| --- | --- | --- |
| **Clean studio monitors / subwoofer** | Class AB or Class D transistor, low `Z_out` | Tight damping, flat response, high clean power, efficiency |
| **Portable / battery / small box** | Class D with isolated SMPS or battery | High efficiency, low heat, lightweight |
| **Classic guitar tone** | Class A single-ended or Class AB push-pull tube | Soft clipping, speaker interaction, touch-sensitive overdrive |
| **HiFi tube warmth** | Class A single-ended (`300B`) or Class AB push-pull (`EL34`, `KT88`) | Low/medium power with even harmonics or UL/NFB tuning |
| **High-impedance headphones** | Class A or AB OTL / SRPP | Voltage swing with low output impedance; no speaker transformer |
| **Low-impedance / multi-BA IEMs** | Low-noise Class AB/Class D with `Z_out < 1 Ω` | Avoid frequency-response skew and hiss; check `1/8th` rule |
| **Maximum power from a fixed supply** | BTL Class AB or Class D | Bridge swings nearly twice the voltage across the load |

There is no universal "best class." The right choice is the one whose
efficiency, linearity, output impedance, heat, size, and distortion character
fit the job.

## Common questions

- **Does Class A mean "pure tube"?** No — Class A is a bias condition. There are
  Class A transistor amps, Class A tube amps, and Class A op-amp stages.
- **Does push-pull always cancel all even harmonics?** Only when the two halves
  are well balanced and driven equally. Mismatched tubes, plate resistors, or
  phase-splitter outputs leave residual `H2`.
- **Why do tube amps often use output transformers while transistor amps
  don't?** Tubes are high-voltage/low-current devices with high `rp`; the `OPT`
  transforms the `8 Ω` speaker up to a usable load. Transistors are low-voltage/
  high-current devices and can drive `8 Ω` through an emitter-follower OTL stage.
- **Does Class D require a digital source?** An analog input can drive a pulse-width modulator. Check the input interface separately from the output class.

- **What does "biasing into Class AB" actually do?** It keeps both output
  devices slightly conducting at idle so the handoff at zero crossing is smooth
  instead of notched. That idle current is why Class AB amps still get warm with
  no music.
- **Can an amp be Class A and push-pull?** Yes — both tubes conduct all the
  time (`Class A`) while working in opposite phase into a push-pull transformer
  (`push-pull`). The two labels are independent.
- **When can a bridge give four times the power?** Two opposite outputs can double the voltage across the load. Because `P = V_rms²/R`, this gives four times the power if neither channel hits its current, voltage or thermal limit.

## Check your understanding

1. **Puzzle 1:** Which output device(s) conduct for the full `360°` audio cycle:
   Class A, Class AB, Class B, or Class D?
   <details><summary>Peek at the answer</summary>
   <strong>Class A</strong> conducts the entire cycle. Class B conducts half,
   Class AB slightly more than half, and Class D switches ON/OFF.
   </details>

2. **Puzzle 2:** A `10 W` single-ended Class A amplifier is `25%` efficient. How
   much DC power does it draw and how much heat does it produce?
   <details><summary>Peek at the answer</summary>
   `10 / 0.25 = 40 W` DC input; `40 − 10 =` <strong>`30 W`</strong> of heat. That
   is why Class A needs a big power supply and heatsinking.
   </details>

3. **Puzzle 3:** Why does an unbiased Class B push-pull stage sound harsh around
   quiet passages, and how does Class AB fix it?
   <details><summary>Peek at the answer</summary>
   Around the zero crossing, neither transistor/tube is fully conducting, so a
   dead zone creates a crossover notch (high-order odd harmonics). Class AB
   biases both devices slightly on so their conduction overlaps and the notch
   disappears.
   </details>

4. **Puzzle 4:** You have a single `+24 V` supply and need more power into an
   `8 Ω` speaker without a transformer. Which output connection can nearly
   double the voltage swing across the load?
   <details><summary>Peek at the answer</summary>
   <strong>Bridge-Tied Load (BTL)</strong> — two channels drive the speaker in
   opposite phase, giving up to `4×` the power of a single-ended channel from
   the same supply rails.
   </details>

## Where to Go Next

- **See the full transistor power-amp designs:** [Transistor Amps, Speakers & Power](transistor-amp-speaker-power-junior-guide.md)
- **See tube output stages and output transformers:** [Power Tubes Junior Guide](../tubes/power-tubes-junior-guide.md) and [Output & Power Transformers](../tubes/tube-output-power-transformer-junior-guide.md)
- **Understand the sound tradeoffs:** [Transistor vs. Tube Audio](transistor-vs-tube-audio-junior-guide.md)
- **Decode power, distortion, and impedance specs:** [Audio Specs Decoder](audio-specs-decoder-junior-guide.md)
- **Learn gain staging and dB:** [Decibels, dBu/dBV/dBFS & Gain Staging](decibels-gain-staging-junior-guide.md)
