# Microphones & Pickups in SPICE: Dynamic, Condenser, Piezo & Phantom Power (Very Easy Audio Basics)

[All Very Easy Audio Basics](../index.md#very-easy-audio-basics) · [Previous: Clean Power for Audio ←](audio-basics-power-supply-ripple.md) · [Next: Audio Transformers →](audio-basics-audio-transformers.md)

> **One idea:** Every microphone or pickup turns motion into a small AC voltage, but they do not look the same to the preamp. A **dynamic mic** is a low-impedance voltage source, a **piezo pickup** is a tiny voltage behind a small capacitance that needs a very high input impedance, and a **condenser mic** needs DC power and an internal impedance converter.

![Three-panel plot: dynamic microphone output versus input impedance ratio, piezo pickup frequency response into 10 kOhm through 1 MOhm loads, and 48 V phantom supply voltage versus total microphone current.](../figures/audio-basics-microphones-pickups-plot.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **Microphones and pickups turn motion into voltage, but their electrical models differ.** The preamp has to match the source, not just amplify whatever arrives.
2. **A dynamic mic is a low-impedance voltage source.** Its coil resistance forms a divider with the preamp input, so higher input impedance preserves more of the signal.
3. **A piezo pickup is a voltage source behind a small capacitance.** Its bass corner is `1 / (2π R_in C)`; a 10 kΩ input can lose over 20 dB at 100 Hz, while a 1 MΩ buffer stays flat.
4. **A magnetic guitar pickup is high-impedance and inductive.** It also needs a 1 MΩ-class input; a buffer prevents long cables from dulling the treble.
5. **A condenser microphone needs DC power and an internal buffer.** Studio condensers commonly use 48 V phantom power; electrets need only a small supply for their built-in FET.
6. **Phantom power arrives through two 6.8 kΩ resistors on pins 2 and 3.** It is common-mode DC, while audio is the difference between the pins; turn phantom off for ribbon microphones.

---

<details>
<summary><strong>Plain-English word decoder (click to expand)</strong></summary>

| Word | Plain-English meaning | Why it matters here |
| --- | --- | --- |
| **Transducer** | A device that converts one form of energy into another. | A microphone converts air motion into voltage; a speaker does the reverse. |
| **Dynamic microphone** | A small coil attached to a diaphragm moving inside a magnet. | Low impedance, no power needed, robust; works like a tiny generator. |
| **Condenser microphone** | A capacitor capsule whose capacitance changes with sound pressure. | Very high impedance inside; needs a buffer and usually DC polarizing voltage. |
| **Electret microphone** | A condenser capsule with a permanent trapped charge. | Needs no 48 V polarizing voltage, but still needs a small DC supply for its FET buffer. |
| **Piezo pickup** | A ceramic or crystal element that makes voltage when it bends. | Very high impedance and capacitive; sounds thin unless buffered. |
| **Phantom power (`P48`)** | 48 V DC sent on both balanced audio pins through `6.8 kΩ` resistors. | Powers active microphones without an extra cable. |
| **Impedance converter / buffer** | A stage with very high input impedance and low output impedance. | Lets a fragile high-impedance capsule or piezo drive a cable and preamp. |
| **Source resistance** | The internal AC resistance of a microphone or pickup. | Forms a voltage divider with the preamp's input impedance. |

</details>

---

## 1. Three Sources, Three Personalities

![Three-panel schematic comparing electrical models of a 600 ohm dynamic microphone, a 10 nF capacitive piezo pickup into a 1-10 megohm buffer, and 48 V phantom power through matched 6.8 kOhm resistors.](../figures/audio-basics-microphones-pickups-diagram.svg)

| Source | Simple electrical model | Typical source impedance | Needs DC power? | Input impedance it wants |
| --- | --- | --- | --- | --- |
| **Dynamic mic** | Voltage source in series with a resistor (and a small coil inductance) | 150–600 Ω | No | Higher than the mic; `≥ 10×` gives less than 1 dB loss |
| **Condenser mic** | High-impedance capacitive capsule + internal JFET/impedance converter | Low at the XLR output, after the buffer | Usually yes (`P48` or plug-in power) | Standard mic preamp input |
| **Piezo pickup** | Voltage source in series with capacitance, often a few nF, plus very high leakage resistance | High and capacitive | No, unless it has an active preamp | 1–10 MΩ buffer close to the pickup |
| **Magnetic guitar pickup** | Voltage source + `~3 H` inductance + `~5–10 kΩ` resistance | High and inductive | No | `1 MΩ` instrument input |

The rest of this page builds the three most useful SPICE checks: dynamic-mic loading, piezo bass loss, and phantom-power voltage droop.

---

## 2. SPICE Check 1: Loading a Dynamic Microphone

A dynamic microphone is roughly a voltage source in series with its coil resistance. When it drives a preamp input resistance, the two form a voltage divider:

```text
V_mic,loaded = V_mic,open × R_in / (R_mic + R_in)
```

```spice
* Dynamic microphone source resistance versus preamp input impedance
.PARAM rmic=600 rin=10k
V_MIC src 0 DC 0 AC 1
R_MIC src mic {rmic}
R_IN mic 0 {rin}
.STEP PARAM rin LIST 600 2k 10k 1Meg
.AC LIN 1 1k 1k
.MEAS AC v_mic FIND VM(mic) AT=1k
.END
```

The `1 V AC` source is only a test signal; real microphones produce a few millivolts. With a 600 Ω source, the `.STEP` sweeps the preamp input impedance:

| Preamp `R_in` | Ratio `R_in / R_mic` | SPICE `v_mic` | Loss relative to open circuit |
| ---: | ---: | ---: | ---: |
| 600 Ω | 1× | 0.500 V | −6.0 dB |
| 2 kΩ | 3.3× | 0.769 V | −2.3 dB |
| 10 kΩ | 16.7× | 0.943 V | −0.5 dB |
| 1 MΩ | 1,667× | 0.999 V | −0.005 dB |

**The `10×` guideline:** raising `R_in` to ten times the source resistance puts the divider at `10/11 = 0.909`, only **−0.8 dB** down. Many real mic preamps use 1–2 kΩ and rely on a little extra gain; a 10 kΩ input is even gentler. A microphone preamp with a 600 Ω input would lose half the mic's open-circuit voltage before the first gain stage, which is a bad start for signal-to-noise ratio.

For a dynamic mic, cable capacitance matters less than it does for a guitar pickup because the microphone's impedance is low. A 150 Ω mic driving a 600 pF cable still reaches a high cutoff (`1 / (2π × 150 Ω × 600 pF) ≈ 1.8 MHz`). That is why microphone cables can be long while passive guitar cables cannot.

---

## 3. SPICE Check 2: Why a Piezo Pickup Loses Bass

A piezo element behaves like a voltage source behind a capacitor. A small ceramic disc might present only `10 nF`. Its output into a resistive input is a high-pass filter:

```text
f_c = 1 / (2π × R_in × C_piezo)
```

```spice
* Piezo pickup: 10 nF source capacitance into four input impedances
.PARAM cpiezo=10n
V_PIEZO src 0 DC 0 AC 1
C_PIEZO src out {cpiezo}
R_BIAS out 0 100Meg
R_LOAD out 0 {rin}
.STEP PARAM rin LIST 10k 100k 1Meg 10Meg
.AC DEC 20 20 20k
.MEAS AC v_100 FIND VM(out) AT=100
.MEAS AC v_1k FIND VM(out) AT=1k
.END
```

`R_BIAS` represents the piezo's own very high leakage resistance; the preamp load is `R_LOAD`.

| Preamp `R_in` | High-pass corner `f_c` | At 100 Hz | At 1 kHz | What you hear |
| ---: | ---: | ---: | ---: | --- |
| 10 kΩ | 1.59 kHz | 0.0627 V (−24 dB) | 0.532 V (−5.5 dB) | Thin, nasal, almost no bass |
| 100 kΩ | 159 Hz | 0.532 V (−5.5 dB) | 0.988 V (−0.1 dB) | Still bass-shy |
| 1 MΩ | 15.9 Hz | 0.987 V (−0.1 dB) | 1.000 V (0.0 dB) | Full audio band |
| 10 MΩ | 1.59 Hz | 0.9998 V (0.0 dB) | 1.000 V (0.0 dB) | Essentially unloaded |

At 10 kΩ the piezo is down about **5.5 dB even at 1 kHz**, and almost 24 dB down at 100 Hz. Plugging a raw piezo straight into a normal 10 kΩ line input destroys its bass and level. The fix is a **high-impedance buffer** (1–10 MΩ input, low output impedance) placed as close to the piezo as possible. This is why acoustic guitar piezo systems have an onboard or belt-pack preamp.

The same idea applies to guitar magnetic pickups, which are inductive rather than capacitive; the [Signal Chain Guide](analog-audio-signal-chain-levels-junior-guide.md) shows their resonance and cable-capacitance roll-off.

---

## 4. SPICE Check 3: How 48 V Phantom Power Works

A balanced condenser microphone receives **48 V DC** through two matched **6.8 kΩ** resistors, one on pin 2 and one on pin 3. The microphone draws DC current equally from both pins and returns it through pin 1 (ground). The audio signal stays differential between pins 2 and 3; the microphone's internal circuit blocks the DC from the audio path.

Each leg carries half the microphone's total current:

```text
V_pin = 48 V − (I_total / 2) × 6.8 kΩ
```

```spice
* 48 V phantom feed: voltage falls as total mic current rises
.PARAM imic=4m
V_P48 p48 0 DC 48
R_HOT p48 hot 6.8k
R_COLD p48 cold 6.8k
I_HOT hot 0 {imic/2}
I_COLD cold 0 {imic/2}
.STEP PARAM imic LIST 2m 4m 7m
.OP
.MEAS OP v_hot MAX V(hot)
.MEAS OP v_cold MAX V(cold)
.MEAS OP v_diff MAX V(hot,cold)
.SAVE V(hot) V(cold)
.END
```

| Total mic current | Current per leg | SPICE `v_hot` and `v_cold` | Differential `v_diff` |
| ---: | ---: | ---: | ---: |
| 2 mA | 1.0 mA | 41.2 V | 0 V |
| 4 mA | 2.0 mA | 34.4 V | 0 V |
| 7 mA | 3.5 mA | 24.2 V | 0 V |

Two things are worth noticing:

- **The pins carry the same DC voltage.** Phantom power is common-mode: both pins sit at the same positive voltage. The microphone's audio is a small difference between them, which the preamp amplifies.
- **More current means less voltage at the mic.** A typical microphone drawing 2–4 mA sees about 41–34 V. At 7 mA it sees only about 24 V; some microphones stop working or become noisy below their specified minimum voltage.

**Phantom safety:** turn phantom power off for microphones that do not need it — especially ribbon microphones, which can be damaged by DC current through their delicate ribbon. Check the microphone manual before enabling `P48`. Dynamic microphones usually ignore phantom power, but off is the safer default.

---

## 5. Try It Yourself

1. In the dynamic-mic netlist, change `rmic` to `150`. What input impedance gives less than 1 dB loss?
2. In the piezo netlist, add a second RC stage (1 MΩ + 100 pF) to model a short cable after the buffer. Does the high-impedance source still behave well?
3. In the phantom netlist, change `LIST 2m 4m 7m` to `LIST 10m 14m 16m`. Why does `v_hot` fall near zero and then become negative? What is unrealistic about that operating point?

## 6. Remember This

- Model a dynamic mic as a voltage source plus its coil resistance; keep preamp `Z_in` higher to avoid divider loss.
- Model a piezo as a voltage source behind capacitance; its bass corner is `1 / (2π R_in C)`, so use a 1–10 MΩ buffer.
- Condenser mics need DC power and an internal impedance converter; electrets need a small DC supply rather than 48 V polarizing voltage.
- Phantom power is 48 V through two 6.8 kΩ resistors on pins 2 and 3; each leg carries half the total mic current.
- Never enable phantom power on unknown or ribbon microphones without checking compatibility.

## Where to Go Next

- [Analog Audio Signal Chain, Levels & Impedance](analog-audio-signal-chain-levels-junior-guide.md) — where microphones, pickups, line levels and speakers meet.
- [Audio Cables, Ground Loops & Balanced XLR](audio-grounding-balanced-hum-junior-guide.md) — why balanced wiring rejects hum and how phantom fits in.
- [Transistor Preamps](transistor-preamp-junior-guide.md) — JFET and BJT buffers for high-impedance sources.
- [Audio Circuits with SPICE Handbook](audio-circuits-spice-junior-handbook.md) — build a complete microphone-to-speaker chain.
