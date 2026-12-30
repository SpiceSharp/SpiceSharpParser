# Analog Audio Signal Chain, Levels & Impedance: From Microphone to Speaker (Junior Guide)

[Audio circuits](README.md) · [Audio Circuits Handbook](audio-circuits-spice-junior-handbook.md) · [Decibels & Gain Staging](decibels-gain-staging-junior-guide.md) · [Audio Specs Decoder](audio-specs-decoder-junior-guide.md) · [Audio Cables, Ground Loops & Balanced XLR](audio-grounding-balanced-hum-junior-guide.md) · [Speaker Impedance `Z(f)` & Crossovers](speaker-impedance-plots-junior-guide.md)

A microphone produces a few **millivolts**, a guitar pickup is a **fragile, high-impedance** source, a studio line signal is about **`1.23 V RMS`**, and a speaker amplifier must deliver **volts and amps** into an `8 Ω` load. They all travel through the same kind of wire, yet every connection obeys the same three questions:

- **What is the voltage level here?**
- **What is the source impedance (`Z_out`) and the load impedance (`Z_in`)?**
- **What happens to bass, treble, and headroom at this interface?**

This guide connects the whole analog chain — microphone, guitar pickup, preamp, line stage, power amp and speaker — with practical numbers, worked examples, plots and SPICE checks.

![Four-panel figure showing audio signal levels in dBu, voltage bridging loss versus Z_in over Z_out, coupling-capacitor bass corners for 10 kΩ/100 kΩ/1 MΩ inputs, and cable-capacitance treble roll-off for microphone, line and guitar source impedances.](../../figures/audio-signal-chain-levels-plot.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **Every audio block has an input impedance, an output impedance, a voltage gain, and a maximum clean level.** The source is tiny and often fragile; the preamp raises voltage; the power amp supplies speaker current; the speaker converts current back into air motion.
2. **Decibels compare levels using a reference.** `0 dBu = 0.775 V RMS`, `0 dBV = 1.000 V RMS`, and pro `+4 dBu` (`1.23 V RMS`) is about `11.8 dB` — nearly `3.9×` — hotter than consumer `−10 dBV` (`0.316 V RMS`).
3. **Audio voltage transfer uses bridging, not maximum-power matching.** Keep the load much higher than the source: `Z_in ≥ 10 × Z_out`. At `1:1` you lose `6 dB`; at `10:1` you lose only `0.83 dB`; at `100:1` you lose about `0.04 dB`.
4. **A coupling capacitor blocks DC and forms a high-pass filter with the input impedance.** `f_c = 1 / (2π R C)`; a `100 nF` capacitor into `10 kΩ` turns down bass below `159 Hz`, while the same capacitor into `1 MΩ` stays flat down to `1.6 Hz`.
5. **Cable capacitance forms a low-pass filter with the source impedance.** `f_c = 1 / (2π R_source C_cable)`. A low-impedance microphone (`150 Ω`) survives long cables; a `10 kΩ` guitar pickup with `100 pF/m` cable reaches a `20 kHz` corner at only about `8 m`.
6. **Different jobs need different impedance rules.** Line inputs should be high impedance, line outputs low impedance, headphone outputs low enough for the headphone (`Z_out ≤ Z_load / 8`), and speaker amplifiers must have very low output impedance and real current capability.

### What This Guide Is NOT

- **Not "impedance matching means equal impedances."** In analog audio we usually want **voltage bridging** (`Z_in ≫ Z_out`). Equal impedances are for maximum *power* transfer, radio/RF, or loudspeaker power matching — not line-level voltage signals.
- **Not "higher impedance is always better."** High `Z_in` avoids loading a pickup, but extremely high impedances pick up more stray electric field and thermal noise, and require careful layout.
- **Not only a cable story.** Bad levels, wrong input impedance, too-small coupling capacitors, clipping stages, and power-amp current limits cause just as many problems as the cable itself.
- **Not "all `8 Ω` speakers look like `8 Ω`."** A speaker's impedance changes with frequency; see the [Speaker Impedance Guide](speaker-impedance-plots-junior-guide.md).
- **Not a wiring-safety guide.** Never connect a speaker output to a line input, never short speaker terminals, and never defeat mains safety earth. Use proper isolation and fuses.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine passing a whispered message down a relay team inside a house.

1. **The microphone is a shy whisper.** A dynamic microphone makes only about `0.8 mV` for a normal voice (`−60 dBu`). If you connect it to a heavy, low-impedance load, the microphone's tiny voltage collapses before the preamp sees it. The preamp needs a high input impedance so it senses the whisper without draining it, then lifts it by about `1000×` (`+60 dB`) to line level.
2. **A guitar pickup is a coffee straw feeding a firehose.** The pickup has thousands of ohms of wire resistance plus a big magnetic coil, so its source impedance is high (`~5–10 kΩ` and rising with frequency). Plug it into a `10 kΩ` input and you lose half your voltage (`−6 dB`) and dull the treble. Plug it into a `1 MΩ` input and the pickup barely notices the load — that is why instrument inputs are high impedance.
3. **A coupling capacitor is a springy one-way door.** It blocks steady DC voltage (so the `+4.5 V` bias of one stage does not fight the next stage) but lets the AC music wiggle through. The door's springiness (`C`) together with the next stage's input impedance (`R`) determines how low a bass note can pass. Too small a capacitor + too low an input impedance = thin, bass-shy sound.
4. **A cable is a long, skinny sponge.** The center wire and outer shield form a capacitor (`~100 pF` per metre). A strong, low-impedance source (microphone or buffered line output) fills and empties that tiny sponge instantly, so treble survives. A weak, high-impedance guitar pickup cannot refill it fast enough, so high notes leak away and the sound gets dull — especially with a long cable.
5. **The power amplifier is the moving crew.** It takes a line-level blueprint (`~1 V RMS`) and delivers real current into a heavy `8 Ω` speaker (`10 W` needs `8.9 V RMS` and `1.12 A RMS`). At this end of the chain we do **not** want a high-impedance source: the amplifier's output impedance must be very low (`≪ 8 Ω`) so the speaker receives the voltage the amplifier intends.

The whole guide is just those five ideas, with numbers attached so you can predict what a circuit will do before you build it.

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

| Term | Plain-English meaning | Why you care |
| --- | --- | --- |
| **`Z_in`** | Input impedance of the next block: how much AC current it draws for a given signal voltage. | Too low ↔ loads the source, drops voltage, and can thin bass/treble. |
| **`Z_out`** | Output impedance of the source block: its internal AC resistance. | Too high ↔ weak drive, cable-capacitance loss, and frequency response changes with load. |
| **Voltage bridging** | `Z_in ≫ Z_out` so the load receives nearly the full unloaded source voltage. | The normal rule for line-level audio inputs and outputs. |
| **Loading** | A low `Z_in` forms a voltage divider with `Z_out`, reducing the signal. | Example: `10 kΩ` source into `10 kΩ` input loses `6 dB`. |
| **`dBu`** | Voltage decibel relative to `0.775 V RMS` (originally `1 mW` into `600 Ω`). | Pro line level is `+4 dBu = 1.228 V RMS`. |
| **`dBV`** | Voltage decibel relative to exactly `1.000 V RMS`. | Consumer line level is `−10 dBV = 0.316 V RMS`. |
| **`V_rms`, `V_pk`, `V_pp`** | RMS heating-equivalent voltage; peak voltage; peak-to-peak voltage. For a sine: `V_pk = 1.414 V_rms`, `V_pp = 2 V_pk`. | Headroom is set by **peak** voltage, while meters and specs usually quote RMS. |
| **Coupling capacitor** | Series capacitor that blocks DC but passes AC. | Forms a high-pass corner with the next stage's `R_in`. |
| **`f_c`** | Cutoff frequency where a first-order filter is down `−3 dB` (`70.7%` voltage). | `f_c = 1 / (2π R C)` for a single RC. |
| **Cable capacitance** | Capacitance between signal wire and shield, typically `30 pF/ft` (`~100 pF/m`). | Forms a low-pass with `R_source`; matters most for high-impedance pickups. |
| **Buffer** | Unity-gain (`1×`) stage with very high `Z_in` and low `Z_out`. | Makes a fragile pickup or long cable behave like a strong low-impedance source. |
| **Line level** | Nominal level between gear: consumer `−10 dBV`, pro `+4 dBu`. | Mismatched levels cause clipping or excess noise if not trimmed. |
| **Speaker-level signal** | High-current output from a power amplifier, often several volts and amps. | Never plug into a line input; it will destroy the input stage. |

</details>

---

## Visual Summary: How to Read the Four-Panel Plot

| Panel | Axes | What it shows | What it means |
| --- | --- | --- | --- |
| **1. Signal levels** | `dBu` vs. source/output type (bar positions) | Dynamic mic `−60 dBu`, guitar nominal `−30 dBu`, consumer line `−7.8 dBu` (`−10 dBV`), pro line `+4 dBu`, and speaker outputs at `10 W` (`+21 dBu`) and `50 W` (`+28 dBu`) | Each block changes both voltage and the required impedance. The chain spans about `88 dB` (`~25,000×` voltage) from mic to speaker. |
| **2. Voltage bridging** | `Z_in / Z_out` ratio vs. load voltage relative to unloaded source (`dB`) | Curve rising from `−20.8 dB` at `0.1:1` through `−6.0 dB` at `1:1`, `−0.83 dB` at `10:1`, and `≈ 0 dB` at `100:1` | The dashed `−1 dB` guideline is a practical minimum. A `10:1` impedance ratio is good; `100:1` is essentially unloaded. |
| **3. Coupling-capacitor bass corner** | Log frequency (`20 Hz–20 kHz`) vs. gain (`dB`) for `100 nF` into `10 kΩ`, `100 kΩ` and `1 MΩ` | Orange curve rolls off below `159 Hz` (`10 kΩ`); teal curve reaches down to `15.9 Hz` (`100 kΩ`); indigo stays flat to `1.6 Hz` (`1 MΩ`) | The capacitor value alone does not set the corner — it interacts with the input impedance. To keep bass, either enlarge `C` or raise `Z_in`. |
| **4. Cable capacitance** | Cable length (`m`) vs. log cutoff frequency for `100 pF/m` cable and `150 Ω`, `1 kΩ`, `10 kΩ` sources | Mic curve stays above `200 kHz` even at `50 m`; line stays above `30 kHz`; guitar `10 kΩ` crosses `20 kHz` at about `8 m` and reaches `3.2 kHz` at `50 m` | Low source impedance + short cable = treble survives. A buffer close to the pickup converts a high-impedance source into a low-impedance one. |

> **Read every panel together:** level tells you how much gain you need;
> impedance tells you whether the load will steal that voltage; capacitance
> tells you whether treble will survive the cable; and the power-amp numbers
> tell you why the last stage must deliver current, not just voltage.

---

## 1. The Whole Chain on One Page

Here is a typical practice/theory signal chain:

```text
microphone / guitar / line source
        │  tiny or line-level voltage, source impedance Z_out
        ▼
preamp / buffer / DI
        │  high Z_in, controlled gain, low Z_out
        ▼
EQ / effects / mixer
        │  line level, bridging inputs, headroom
        ▼
power amplifier
        │  low Z_out, high current capability
        ▼
speaker / headphone
           converts current into air motion
```

At each boundary ask **three questions**:

1. **Is the level in the right range?** A microphone needs roughly `40–60 dB` of gain; a line source needs `0 dB` (or trim); a speaker needs a power amp.
2. **Is the next input impedance much higher than the source impedance?** Aim for `≥ 10×`, ideally `≥ 100×` for pickups and line outputs.
3. **Is the next stage's maximum input voltage higher than the signal peaks?** A stage with `+20 dBu` max input can accept `7.75 V RMS`; a stage that clips at `+4 dBu` cannot accept a hot line signal without a pad.

### Typical levels and impedances

| Source or load | Nominal level | Typical `Z_out` or `Z_in` | Practical rule |
| --- | ---: | ---: | --- |
| **Dynamic microphone** | `1–10 mV` (`−60` to `−40 dBu`) | `150–600 Ω` source | Preamp `Z_in ≥ 1.5–10 kΩ`, `40–60 dB` gain; balanced cable preferred. |
| **Electric guitar pickup** | `50–300 mV` peaks (`−30` to `−12 dBu`) | `5–10 kΩ` rising with frequency | Instrument input `Z_in ≥ 1 MΩ`; keep cable short or use a buffer. |
| **Consumer line (`RCA`)** | `−10 dBV` = `0.316 V RMS` | `100 Ω–2 kΩ` source; `≥ 10 kΩ` load | Expect `~12 dB` less voltage than pro line; check input sensitivity. |
| **Pro line (`XLR`/`TRS`)** | `+4 dBu` = `1.228 V RMS` | `50–600 Ω` source; `≥ 10 kΩ` load | Balanced receivers reject common-mode hum; leave headroom for peaks. |
| **Headphone output** | `0.1–5 V RMS` depending on headphones | `0.1–10 Ω` source; `16–600 Ω` load | Follow `Z_out ≤ Z_headphone / 8` to avoid frequency-response skew. |
| **Speaker output** | `10 W / 8 Ω` = `8.94 V RMS`, `1.12 A RMS` | Amplifier `Z_out < 0.1 Ω` (solid state) or `1–3 Ω` (tube) | Needs real current and a power amp; never feed a line input. |

### Decoding the dB references

- `0 dBu = 0.775 V RMS` (from `1 mW` into `600 Ω`).
- `0 dBV = 1.000 V RMS`.
- Therefore `+4 dBu` is:

```text
V = 0.775 × 10^(4/20) = 1.228 V RMS
  = 20 log10(1.228 / 1.000) = +1.78 dBV
```

Consumer `−10 dBV` is `10^(−10/20) = 0.316 V RMS`. The difference between
`+4 dBu` and `−10 dBV` is:

```text
20 log10(1.228 / 0.316) = 11.78 dB   (3.88× voltage)
```

So a consumer source feeding a fixed `+4 dBu`-sensitive input is about `12 dB`
too quiet; a pro source feeding a `−10 dBV` input is about `12 dB` too hot and
may clip unless trimmed or padded.

> **Worked Example 1 — Microphone Preamp Gain:** A dynamic microphone outputs
> `0.775 mV RMS` (`−60 dBu`) and we want `+4 dBu` (`1.228 V RMS`) at the
> preamp output.
>
> `Gain = 1.228 / 0.000775 = 1585×`
>
> `Gain (dB) = 20 log10(1585) = 64.0 dB`
>
> That is why microphone preamps have `60–70 dB` of gain. If the first stage
> only has `40 dB` (`100×`), the output is `77.5 mV` (`−20 dBu`) and the next
> stage must supply the remaining `24 dB` — which also amplifies any noise
> picked up after the first stage.

---

## 2. Impedance Bridging: Why Inputs Should Be Much Higher Than Sources

When a source with output impedance `Z_out` drives a load `Z_in`, the two form
a voltage divider:

```text
V_load / V_source = Z_in / (Z_out + Z_in)

Loss (dB) = 20 log10( Z_in / (Z_out + Z_in) )
```

| `Z_in / Z_out` | Fraction of source voltage reaching load | Loss | Verdict |
| ---: | ---: | ---: | --- |
| `0.1:1` | `0.091` | `−20.8 dB` | Severe loading; almost all voltage lost |
| `0.5:1` | `0.333` | `−9.5 dB` | Bad; input is dragging the source down |
| `1:1` | `0.500` | `−6.0 dB` | Half the voltage lost; maximum *power* transfer, not voltage transfer |
| `10:1` | `0.909` | `−0.83 dB` | Good bridging; practical minimum |
| `100:1` | `0.990` | `−0.04 dB` | Essentially unloaded |
| `1000:1` | `0.999` | `−0.004 dB` | Effectively ideal voltage sensing |

### Why the `10×` rule works

A `10×` impedance ratio gives only `0.83 dB` loss and ensures the load's
impedance variations (for example, a microphone's or transformer's rising
impedance with frequency) do not change the voltage much. A `100×` ratio is
even better for fragile, high-impedance pickups.

> **Worked Example 2 — Guitar Pickup Into Two Inputs:** A guitar pickup has a
> midband source impedance of `10 kΩ`.
>
> - Into `10 kΩ`: `10k / (10k + 10k) = 0.5` → `−6.02 dB` (half the voltage!).
> - Into `100 kΩ`: `100k / 110k = 0.909` → `−0.83 dB`.
> - Into `1 MΩ`: `1M / 1.01M = 0.990` → `−0.086 dB` (essentially no loading).
>
> This is why guitar amplifiers and DI inputs use `1 MΩ` (or higher) input
> impedance. A `10 kΩ` line input might "work" with a pedal driving it, but it
> will load a passive pickup and change its tone.

### The power-amp exception

At the speaker end, we do **not** want `Z_in = 100 × Z_out`; the speaker is an
`8 Ω` load and the amplifier's output impedance must be a small fraction of it:

- Solid-state amplifier `Z_out = 0.05 Ω`: `0.05 / 8 = 0.6%` of load → damping
  factor `8 / 0.05 = 160`, response stays flat.
- Tube amplifier `Z_out ≈ 1–3 Ω`: damping factor `~3–8`; the speaker's impedance
  curve becomes part of the tone (see [Audio Specs Decoder](audio-specs-decoder-junior-guide.md)).

So the rules are:

- **Line-level and instrument interfaces:** high `Z_in`, low `Z_out` (voltage bridging).
- **Power-amplifier to speaker:** very low `Z_out` relative to `8 Ω` (voltage source/current drive), with real current capability.

### SPICE check: loading a source

```spice
* Compare a 10 kΩ source feeding a 1 MΩ input
Vsig IN 0 AC 1
Rsource IN OUT 10k
Rin OUT 0 1Meg
.AC DEC 10 20 20k
.PRINT AC VM(OUT)
.END
```

At midband, `VM(OUT) ≈ 0.990` (`−0.086 dB`). Change `Rin` to `10k` and
`VM(OUT)` drops to `0.500` (`−6.02 dB`). Change `Rin` to `100k` and it becomes
`0.909` (`−0.83 dB`). This one-line `.AC` sweep is the fastest way to check any
source/load interface before soldering anything.

---

## 3. Coupling Capacitors and Bass Corners

A coupling capacitor in series with the signal blocks DC bias voltage between
stages. But it also forms a high-pass filter with the resistance it sees. For a
first-order estimate, use the next stage's input resistance `R_in`:

```text
f_c = 1 / (2π R_in C)

C = 1 / (2π f_c R_in)
```

The actual resistance is `R_out + R_in`; when `R_in ≫ R_out`, using `R_in` alone
is accurate enough for a junior check.

| Coupling capacitor | Into `10 kΩ` input | Into `100 kΩ` input | Into `1 MΩ` input |
| ---: | ---: | ---: | ---: |
| `10 nF` | `1.59 kHz` | `159 Hz` | `15.9 Hz` |
| `100 nF` | `159 Hz` | `15.9 Hz` | `1.59 Hz` |
| `1 µF` | `15.9 Hz` | `1.59 Hz` | `0.159 Hz` |
| `10 µF` | `1.59 Hz` | `0.159 Hz` | `0.016 Hz` |

> **Worked Example 3 — A Guitar Amp Coupling Cap:** A `22 nF` coupling cap
> feeds the next stage.
>
> - Into a `1 MΩ` input: `f_c = 1 / (2π × 1M × 22n) = 7.23 Hz` — deep bass passes.
> - Into a `10 kΩ` input: `f_c = 1 / (2π × 10k × 22n) = 723 Hz` — bass and
>   lower mids are rolled off, making the sound thin and nasal.
>
> If you need `10 Hz` into `10 kΩ`, solve for `C`:
> `C = 1 / (2π × 10 × 10k) = 1.59 µF`; a `2.2 µF` film cap gives `f_c ≈ 7.2 Hz`.

### SPICE check: coupling-capacitor bass corner

```spice
* 100 nF coupling capacitor into a 10 kΩ input
V1 IN 0 AC 1
C1 IN OUT 100n
Rin OUT 0 10k
.AC DEC 20 10 20k
.PRINT AC VDB(OUT)
.END
```

Look for the `−3 dB` point in `VDB(OUT)`: it lands at about `159 Hz`. Replace
`Rin` with `1Meg` and the `−3 dB` point moves down to about `1.6 Hz`. Replace
`C1` with `1u` and the `10 kΩ` corner moves to about `15.9 Hz`.

**Remember the interaction:** a coupling capacitor is not automatically "big
enough" because it is `100 nF`; it must be chosen against the input impedance it
drives. This is also why a stage's input impedance and its coupling cap are
designed together.

---

## 4. Output Impedance, Cables and Treble Loss

Every cable has capacitance between its signal conductor and shield. A typical
shielded instrument cable is about `30 pF/ft`, or `100 pF/m`. Together with the
source's output impedance, that capacitance forms a low-pass filter:

```text
f_c = 1 / (2π R_source C_cable)

C_cable ≈ 100 pF/m × length (m)
```

| Cable length (`100 pF/m`) | `C_cable` | `150 Ω` mic source | `1 kΩ` line source | `10 kΩ` guitar source |
| ---: | ---: | ---: | ---: | ---: |
| `5 m` | `500 pF` | `2.12 MHz` | `318 kHz` | `31.8 kHz` |
| `10 m` | `1 nF` | `1.06 MHz` | `159 kHz` | `15.9 kHz` |
| `25 m` | `2.5 nF` | `424 kHz` | `63.7 kHz` | `6.37 kHz` |
| `50 m` | `5 nF` | `212 kHz` | `31.8 kHz` | `3.18 kHz` |

The pattern is dramatic:

- **A `150 Ω` microphone** is a firehose; even `50 m` of cable puts the low-pass
  corner at `212 kHz`, far above the `20 kHz` audio band.
- **A `1 kΩ` line output** stays above `30 kHz` even at `50 m`, so normal studio
  runs are fine.
- **A `10 kΩ` guitar pickup** loses treble at `10 m` (`15.9 kHz` corner) and is
  clearly dull at `25–50 m`. Real pickups are even harder to drive because
  their inductance makes source impedance rise with frequency, pushing the
  corner lower still.

> **Worked Example 4 — The `8 m` Guitar Cable Limit:** A pickup has
> `R_source = 10 kΩ`; the cable is `100 pF/m`.
>
> Set `f_c = 20 kHz` and solve for length:
>
> `L = 1 / (2π × R_source × f_c × 100 pF/m)`
>
> `L = 1 / (2π × 10,000 × 20,000 × 100×10⁻¹²) = 7.96 m`
>
> Beyond about `8 m`, the cable's own low-pass corner is below the top of the
> audio band. A close-to-guitar buffer lowers `R_source` to `~100 Ω`, moving the
> corner up by `100×` and making long cable runs harmless.

### SPICE check: cable capacitance

```spice
* 10 kΩ source driving 10 m of 100 pF/m cable
V1 IN 0 AC 1
Rsource IN OUT 10k
Ccable OUT 0 1n
.AC DEC 20 100 100k
.PRINT AC VDB(OUT)
.END
```

The `−3 dB` point is at about `15.9 kHz`. Change `Ccable` to `500p` (`5 m`) and
the corner moves to `31.8 kHz`; change it to `5n` (`50 m`) and the corner drops
to `3.18 kHz`.

**Why a buffer helps:** a buffer has high input impedance (so it does not load
the pickup) and low output impedance (so it drives the cable). It turns a
fragile high-impedance source into a strong low-impedance one without changing
the voltage.

---

## 5. The Last Interface: Line Level to Speaker Power

At the speaker end, the question changes from "protect the voltage" to "deliver
current into a low impedance."

> **Worked Example 5 — `50 W` Into `8 Ω`:**
>
> `V_rms = √(P × R) = √(50 × 8) = 20.0 V RMS`
>
> `V_pk = 20.0 × 1.414 = 28.3 V peak`
>
> `I_rms = V_rms / R = 20.0 / 8 = 2.50 A RMS`
>
> `I_pk = 28.3 / 8 = 3.54 A peak`
>
> The power amplifier needs supply rails comfortably above `±28.3 V` after
> output-device drop, and its output devices, wiring and power supply must
> handle `2.5 A RMS` continuously. That is why a line-level op-amp (`~20 mA`
> output) cannot drive a speaker directly.

For a headphone output, the same impedance-divider idea applies: the headphone
is the load, so a low output impedance (`Z_out ≤ Z_headphone / 8`) keeps its
frequency response even. A `30 Ω` laptop jack can dramatically change a
`16 Ω` multi-driver IEM; a `0.5 Ω` dongle will not.

---

## 6. Building a Clean Chain: Practical Checklist

| Stage boundary | What to check | Good target |
| --- | --- | --- |
| **Mic → preamp** | Input impedance, gain, phantom power, balanced wiring | `Z_in ≥ 1.5–10 kΩ`, `40–60 dB` gain, headroom for peaks |
| **Guitar → pedal/amp** | `Z_in` and cable length | `Z_in ≥ 1 MΩ`; buffer if cable > `5–8 m` |
| **Consumer line → pro input** | Level difference (`−10 dBV` vs `+4 dBu`) | Add about `+12 dB` gain or trim; leave headroom |
| **Pro line → consumer input** | Hot signal may clip input | Use a `−12 dB` pad or input trim |
| **Preamp → EQ/effects** | Output `Z_out` vs next `Z_in`; headroom | `Z_out ≤ Z_in / 10`; `10–20 dB` headroom |
| **EQ/effects → power amp** | Nominal level and maximum output | Drive power amp to full power with preamp at normal setting, not max |
| **Power amp → speaker** | Load impedance, current, `Z_out` | `Z_out ≪ 8 Ω`; check minimum load and ventilation |
| **Headphone amp → headphones** | `Z_out` vs headphone impedance; noise floor | `Z_out ≤ Z_headphone / 8`; quiet on sensitive IEMs |

### Common mistakes and what they do

| Mistake | What you hear or measure | Fix |
| --- | --- | --- |
| Plugging a guitar into a `10 kΩ` line input | `−6 dB` level loss, thinner bass, dull treble | Use a `1 MΩ` instrument input or DI/buffer |
| Too-small coupling capacitor into a low-Z input | Bass rolls off early (`159 Hz` or higher) | Increase `C` or raise `Z_in` |
| Long guitar cable without a buffer | Treble rolls off and sounds "blanketed" | Shorter cable, lower-capacitance cable, or on-guitar buffer |
| Consumer `−10 dBV` into a fixed `+4 dBu` input | About `12 dB` too quiet; turn up gain → hiss | Add gain or use an input with enough sensitivity |
| Pro `+4 dBu` into `−10 dBV` input | Clips or distorts even at "normal" source level | Use a pad/trim or interface with proper headroom |
| Driving an `8 Ω` speaker from a line output | Very low volume, distortion, overheating | Use a power amplifier rated for the speaker load |
| Assuming `Z_in` higher is always better | More pickup/EMI noise, possible instability | Follow the intended interface; use proper shielding and layout |

---

## 7. One-Page Cheat Sheet

| Task | Formula or rule | Quick example |
| --- | --- | --- |
| Convert `dBu` to volts | `V_rms = 0.775 × 10^(dBu/20)` | `+4 dBu = 1.23 V RMS` |
| Convert `dBV` to volts | `V_rms = 1.000 × 10^(dBV/20)` | `−10 dBV = 0.316 V RMS` |
| Bridging loss | `20 log10(Z_in / (Z_out + Z_in))` | `10:1 = −0.83 dB`; `100:1 = −0.04 dB` |
| Coupling-cap bass corner | `f_c = 1 / (2π R_in C)` | `100 nF` into `10 kΩ` = `159 Hz`; into `1 MΩ` = `1.6 Hz` |
| Cable-cap treble corner | `f_c = 1 / (2π R_source C_cable)` | `10 kΩ` + `100 pF/m` reaches `20 kHz` at about `8 m` |
| Speaker power | `P = V_rms² / R`; `V_rms = √(P R)` | `50 W / 8 Ω` = `20 V RMS`, `2.5 A RMS` |
| Interface rule | `Z_in ≥ 10 × Z_out` for voltage bridging; `Z_out ≤ Z_load / 8` for headphones | Mic/line/pickup inputs high-Z, outputs low-Z |
| Headroom rule | Peak voltage must stay below the next stage's clipping limit | Leave `10–20 dB` for musical peaks |

## 8. 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** A `10 kΩ` microphone-preamp input is fed by a `1 kΩ` source.
   What fraction of the source voltage reaches the input, and what is the loss
   in dB?
   <details><summary>Peek at the answer</summary>
   `10k / (10k + 1k) = 0.909`; loss = `20 log10(0.909) =` <strong>−0.83 dB</strong>.
   That is the `10:1` bridging ratio — good.
   </details>

2. **Puzzle 2:** You have a `100 nF` coupling capacitor and need the bass corner
   below `20 Hz`. What minimum input impedance do you need?
   <details><summary>Peek at the answer</summary>
   `R = 1 / (2π f_c C) = 1 / (2π × 20 × 100×10⁻⁹) ≈` <strong>`79.6 kΩ`</strong>.
   Use `100 kΩ` or higher (or use a larger capacitor into a lower impedance).
   </details>

3. **Puzzle 3:** A `10 kΩ` guitar pickup drives `10 m` of `100 pF/m` cable.
   What is the cable's low-pass corner, and what happens if you add a buffer
   with `Z_out = 100 Ω`?
   <details><summary>Peek at the answer</summary>
   `C = 1 nF`; `f_c = 1 / (2π × 10k × 1n) ≈` <strong>`15.9 kHz`</strong> — audible
   treble loss. With a `100 Ω` buffer output: `f_c = 1 / (2π × 100 × 1n) ≈`
   <strong>`1.59 MHz`</strong>, far above the audio band.
   </details>

4. **Puzzle 4:** You want `50 W` RMS into `8 Ω`. What RMS voltage and RMS
   current does the amplifier deliver?
   <details><summary>Peek at the answer</summary>
   `V_rms = √(50 × 8) =` <strong>`20 V RMS`</strong>; `I_rms = 20 / 8 =`
   <strong>`2.5 A RMS`</strong>. Peak values are about `28.3 V` and `3.54 A`.
   </details>

---

## 9. Wait, I'm Still Confused! (FAQ)

- **Why do microphones use `150–600 Ω` while line inputs are `10 kΩ` or more?**
  The microphone's low source impedance helps reject hum and drive cables; the
  preamp's high input impedance keeps loading negligible (`10×` or more).
- **Is `600 Ω` still a real standard?** It comes from old telephone/studio
  matching systems. Modern line outputs are mostly `50–200 Ω` and inputs are
  `10 kΩ` or higher, but you will still see `600 Ω` in specs and passive
  attenuators.
- **Why not use `1 MΩ` inputs everywhere?** Very high impedances are useful for
  pickups, but they also pick up more electrostatic noise and require careful
  guarding/shielding. Line-level gear uses `10–100 kΩ` as a practical balance.
- **Why does my guitar sound dull through a long cable, but my microphone does
  not?** Because the guitar pickup's source impedance is tens of thousands of
  ohms while a microphone is hundreds of ohms. The same cable capacitance forms
  a much lower-frequency filter with the pickup.
- **Does a buffer change the tone?** A clean unity-gain buffer should not
  intentionally change tone; it prevents the cable and next-stage load from
  changing it. Some buffers have a slight input capacitance or gain, so check
  the actual circuit.
- **What is the difference between `Z_in` and `R_in`?** At low audio frequencies
  they are often nearly the same. `Z_in` is the general AC impedance; `R_in` is
  the resistive part. Coupling-capacitor corners are calculated with the
  resistive part; cable capacitance and inductive pickups require the full
  complex impedance for exact work.
- **Why do power amplifiers care about `Z_out` if speakers are `8 Ω`?** The
  amplifier's output impedance forms a divider with the speaker's frequency-
  dependent impedance, and it affects damping of the speaker's mechanical
  resonance. Low `Z_out` keeps voltage delivery flat and controlled.

---

## Where to Go Next

- **See the complete audio chain with SPICE:** [Audio Circuits Handbook](audio-circuits-spice-junior-handbook.md)
- **Use decibels and gain staging correctly:** [Decibels, `dBu/dBV/dBFS` & Gain Staging](decibels-gain-staging-junior-guide.md)
- **Decode power, distortion and damping specs:** [Audio Specs Decoder](audio-specs-decoder-junior-guide.md)
- **Hunt hum and cable loss:** [Audio Cables, Ground Loops & Balanced XLR](audio-grounding-balanced-hum-junior-guide.md)
- **Understand real speaker impedance:** [Speaker Plots, Impedance `Z(f)` & Crossovers](speaker-impedance-plots-junior-guide.md)
- **Shape tone with filters and EQ:** [Analog Audio Filters, EQ & Tone Controls](audio-filters-eq-tone-controls-junior-guide.md)
- **Find hiss, hum and distortion:** [Audio Noise, Hiss, Hum & Distortion Troubleshooter](audio-noise-distortion-troubleshooter-junior-guide.md)
