# Audio Amplifier Classes & Topologies: Class A, AB, B, D, Single-Ended, Push-Pull & OTL (Junior Guide)

[Audio circuits](README.md) · [Transistor vs. Tube Audio](transistor-vs-tube-audio-junior-guide.md) · [Transistor Power Amps & Speakers](transistor-amp-speaker-power-junior-guide.md) · [Power Tubes Junior Guide](../tubes/power-tubes-junior-guide.md) · [Push-Pull Lab Guide](../tubes/tube-push-pull-junior-guide.md) · [Audio Specs Decoder](audio-specs-decoder-junior-guide.md)

"Class A", "Class AB", "Class D", "single-ended", "push-pull", "OTL", and
"BTL" are often mixed together as if they were the same kind of label. They are
not: **Class A/AB/B/D describes how long the output devices conduct during one
cycle**, while **single-ended / push-pull / OTL / BTL describes how the output
is wired to the load**. An amplifier has one answer from each group — for
example, "Class AB push-pull transistor OTL" or "Class A single-ended tube with
an output transformer."

This guide connects those labels to waveforms, heat, distortion, and the
speaker or headphone you are driving.

---

## If You're Still Confused, Start With These Six Sentences

1. **The "class" of an amplifier tells you what fraction of the audio cycle each
   output device conducts.** Class A conducts the whole cycle; Class B conducts
   half; Class AB conducts a little more than half; Class D switches ON and OFF
   rapidly and filters the result.
2. **Class A is the simplest and most linear, but it burns a lot of idle heat.**
   Its output device is always on, so even with no music it draws current and
   dissipates power; ideal efficiency is at most `25%` for a resistively loaded
   stage and around `50%` for a transformer-coupled stage.
3. **Class B is efficient but has a crossover notch.** Two devices each handle
   half a cycle; when one hands off to the other, a small dead zone can appear
   around zero volts. Class AB biases both devices slightly on at idle to close
   that notch while keeping most of Class B's efficiency.
4. **Push-pull uses two devices working in opposite phase; single-ended uses one.**
   Push-pull delivers more power and cancels even harmonics when balanced, but
   needs a phase splitter (or complementary devices) and careful bias. Single-
   ended is simpler and gives even-harmonic warmth, but is less efficient and
   usually needs a transformer or big coupling capacitor.
5. **"OTL" and "BTL" describe the output connection.** OTL means Output
   Transformerless (a transistor stage drives the speaker directly, often with
   a big coupling capacitor or split supply). BTL means Bridge-Tied Load: two
   amplifiers drive the two speaker terminals in opposite phase for more voltage
   swing and power.
6. **Class D is an analog switching amplifier, not "digital audio."** Its output
   transistors are either fully ON or fully OFF most of the time, so very little
   power turns into heat; an LC low-pass filter removes the high-frequency
   switching and leaves the audio waveform.

### What This Guide Is NOT

- **Not "Class A is always the best sound."** Class A is simple and linear, but
  expensive, heavy/hot, and low power per device. Class AB and Class D can be
  highly transparent with much higher efficiency.
- **Not "Class D is digital and therefore harsh."** The switching is analog;
  good Class D designs use high switching frequency, proper output filters, and
  feedback to achieve very low distortion.
- **Not "push-pull means tube" or "OTL means transistor."** Both tubes and
  transistors can be wired single-ended or push-pull; OTL/BTL are output
  connection choices.
- **Not "more classes = better."** Class labels are engineering tradeoffs among
  efficiency, linearity, heat, cost, and output impedance — not a quality
  ranking.
- **Not a single answer for every load.** An `8 Ω` speaker, a `300 Ω` headphone,
  and a `4 Ω` subwoofer need different voltage/current capability and
  protection.

---

<details>
<summary><strong>Plain-English Decoder (click to expand)</strong></summary>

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

---

## Comparison Chart: What Each Class/Topology Is Good At

| Class / topology | Typical efficiency | Distortion character | Heat / size | Typical use |
| --- | ---: | --- | --- | --- |
| **Class A single-ended tube** | `~20–35%` | Soft asymmetric `H2`; very simple curve | Hot, heavy iron/OPT | Low-power HiFi, guitar tone, headphone OTL |
| **Class A push-pull** | `~35–50%` | Very linear, lower even harmonics due to cancellation | Hot, more devices | High-end small HiFi, drivers |
| **Class AB tube push-pull** | `~35–60%` | Smooth until clipping; `OPT` contributes speaker interaction | Warm, heavy | Classic guitar/HiFi tube power amps |
| **Class AB transistor OTL/BTL** | `~50–70%` | Clean with feedback; sharp rail clipping if overdriven | Moderate heatsink | HiFi receivers, studio monitors, powered speakers |
| **Class D** | `~80–95%` | Very low THD in good designs; switching artifacts if poorly filtered | Cool, small, SMPS | Subwoofers, PA, compact HiFi, automotive |
| **Class B (unbiased)** | `~70–78%` ideal | Crossover notch → harsh high-order distortion | Moderate | Rarely used directly for audio; mainly a teaching baseline |

> **Read the efficiency numbers as ranges.** They depend on supply voltage,
> load impedance, output level, and how close the signal is to clipping. A
> Class AB amp idling at low volume is much less efficient than its full-power
> rating; a Class D amp stays relatively efficient over a wide range.

---

## Visual Guide: Waveforms and Output Connections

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

**How to read it:** the left bars compare clean `8 Ω` power for the three
topologies; BTL is tallest because both outputs swing. The right panel compares
Class AB's worst-case `40.5%` heat dissipation with Class D's much higher
efficiency — the reason Class D can use tiny heatsinks and SMPS bricks.

---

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

**Where it shines:** low-power single-ended tube amps (`300B`, `EL84`), guitar
amps where even-harmonic warmth is musical, Class A headphone stages, and small
high-linearity preamps/drivers.

**Where it hurts:** battery life, weight, heat, and power per device. A `10 W`
single-ended Class A amp may dissipate `30–60 W` as heat, requiring a large
power supply and careful thermal design.

---

## 2. Class B and Class AB: Push-Pull Teamwork

In Class B, two output devices share the job: one conducts on the positive half
cycle, the other on the negative half (`180°` each). Efficiency is much better,
but around the `0 V` crossing neither device is fully on, creating a flat
**crossover notch**.

**Class AB** solves that by biasing both devices slightly into conduction at
idle so they overlap around the crossing. Each device conducts a bit more than
`180°`, trading a small amount of idle heat for much lower crossover
distortion. In tube amps, the output transformer combines the opposite-phase
currents; in transistor amps, complementary `NPN/PNP` emitter followers do the
same job.

Key design points:

- **Bias stability:** transistor `Vbe` drops with temperature, so Class AB
  transistor stages need thermal tracking (`Vbe multiplier`) and emitter
  ballast resistors (`0.33 Ω`) to prevent thermal runaway.
- **Tube cathode bias or fixed bias:** tubes need a stable idle current; too
  cold causes crossover notch, too hot shortens tube life and risks red plating.
- **Balance matters:** mismatched push-pull halves leave even harmonics and DC
  flux; matched tubes/plate resistors and phase splitters restore cancellation.

---

## 3. Class D: Fast Switches and a Filter

Class D output transistors are driven fully ON or fully OFF at a high frequency
(`200–500 kHz` or more). The duty cycle encodes the audio waveform as pulse
widths. Because a transistor is either nearly `0 V` (ON) or nearly zero current
(OFF), very little power is dissipated in the devices: efficiency can reach
`85–95%`.

An output `LC` low-pass filter removes the high-frequency switching carrier and
reconstructs the audio sine wave. Modern Class D amps use feedback, good output
filters, and careful layout to keep distortion low and EMI under control.

**Class D is not digital.** The switching is an analog technique; "D" simply
follows Classes A, B, and C in naming. It still has analog noise, distortion,
output impedance, and filtering — the numbers just behave differently from
Class AB.

**Where it shines:** subwoofers, powered PA speakers, compact HiFi, automotive
audio, battery-powered gear — anywhere efficiency, weight, and heat matter.

---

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

---

## 5. Worked Example — Same `10 W` Into `8 Ω`, Different Heat

Suppose three amplifiers all deliver **`10 W` RMS into `8 Ω`**:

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

---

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

---

## 7. Wait, I'm Still Confused! (FAQ)

- **Does Class A mean "pure tube"?** No — Class A is a bias condition. There are
  Class A transistor amps, Class A tube amps, and Class A op-amp stages.
- **Does push-pull always cancel all even harmonics?** Only when the two halves
  are well balanced and driven equally. Mismatched tubes, plate resistors, or
  phase-splitter outputs leave residual `H2`.
- **Why do tube amps often use output transformers while transistor amps
  don't?** Tubes are high-voltage/low-current devices with high `rp`; the `OPT`
  transforms the `8 Ω` speaker up to a usable load. Transistors are low-voltage/
  high-current devices and can drive `8 Ω` through an emitter-follower OTL stage.
- **Is Class D really analog?** Yes — it switches between two analog voltage
  levels and uses an analog LC filter. "Digital" refers to the audio source or
  DSP, not the output stage.
- **What does "biasing into Class AB" actually do?** It keeps both output
  devices slightly conducting at idle so the handoff at zero crossing is smooth
  instead of notched. That idle current is why Class AB amps still get warm with
  no music.
- **Can an amp be Class A and push-pull?** Yes — both tubes conduct all the
  time (`Class A`) while working in opposite phase into a push-pull transformer
  (`push-pull`). The two labels are independent.
- **Why does BTL give `4×` power?** Each half swings nearly `V_supply` across
  the load in opposite phase, so peak-to-peak voltage across the speaker is
  about twice that of a single-ended output. Power scales as `V²`, so `2² = 4`.

---

## 8. 30-Second Sanity Check (Predict Before Peeking!)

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

---

## Where to Go Next

- **See the full transistor power-amp designs:** [Transistor Amps, Speakers & Power](transistor-amp-speaker-power-junior-guide.md)
- **See tube output stages and output transformers:** [Power Tubes Junior Guide](../tubes/power-tubes-junior-guide.md) and [Output & Power Transformers](../tubes/tube-output-power-transformer-junior-guide.md)
- **Understand the sound tradeoffs:** [Transistor vs. Tube Audio](transistor-vs-tube-audio-junior-guide.md)
- **Decode power, distortion, and impedance specs:** [Audio Specs Decoder](audio-specs-decoder-junior-guide.md)
- **Learn gain staging and dB:** [Decibels, dBu/dBV/dBFS & Gain Staging](decibels-gain-staging-junior-guide.md)
