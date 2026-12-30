# Audio Noise, Hiss, Hum & Distortion: A Junior Troubleshooting Guide

[Audio circuits](README.md) · [Audio Specs Decoder](audio-specs-decoder-junior-guide.md) · [Decibels & Gain Staging](decibels-gain-staging-junior-guide.md) · [Audio Cables, Ground Loops & Balanced XLR](audio-grounding-balanced-hum-junior-guide.md) · [Guitar Pedals & Diode Clipping](guitar-pedals-clipping-junior-guide.md) · [Transistor vs. Tube Audio](transistor-vs-tube-audio-junior-guide.md)

You turn up the volume with no music playing and hear **"shhhhhh"**. You plug in
a guitar and hear **"bzzzzzz"**. You push the amp a little harder and the clean
vocal turns **fuzzy and harsh**. These are three different problems:

- **Noise** is unwanted signal added to the music: hiss, hum, buzz, whine, clicks.
- **Distortion** is the music changing shape because a circuit is nonlinear:
  new harmonics appear and the waveform squashes or clips.
- **Interfaces and grounding** determine whether hum enters the signal path in
  the first place.

This guide helps you identify each one from its frequency fingerprint, measure
it with `SNR`, `THD` and `SINAD`, and track it down without swapping parts at
random.

![Four-panel figure showing a noise spectrum with 50/60 Hz hum and 100/120 Hz ripple spikes over a broadband hiss floor; harmonic bar spectra for clean, soft and hard clipping; SINAD versus signal level with a sweet spot; and a symptom-frequency map for hum, ripple, switching whine, hiss and crackle.](../../figures/audio-noise-distortion-plot.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **Noise is anything present when the music should be silent.** Hiss is
   broadband thermal/amplifier noise; hum is steady `50/60 Hz` mains pickup;
   buzz is usually `100/120 Hz` rectifier ripple with harmonics; whine is
   switching-supply or digital interference; crackle is a bad contact or
   component.
2. **Thermal noise sets a physical floor.** Every resistor produces white noise
   with density `e_n = √(4 k T R)` volts per √Hz; a `10 kΩ` resistor in a
   `20 kHz` bandwidth produces about `1.82 µV RMS` at room temperature. Lower
   resistance and narrower bandwidth reduce it.
3. **Distortion is nonlinearity.** A circuit that amplifies `1 V` differently
   from `2 V` creates harmonics `2f, 3f, 4f...`; `THD` measures their combined
   RMS level relative to the fundamental, and **harmonic order matters** — `H2`
   is an octave, `H3` is a twelfth, and high-order odd harmonics sound harsh.
4. **SINAD combines noise and distortion into one number.** `SINAD` is the
   signal-to-noise-and-distortion ratio; as signal level rises, SNR improves
   while distortion eventually explodes at clipping, so SINAD versus level has
   a **sweet spot** (around `−10 dBFS` in the plotted example).
5. **Frequency fingerprints narrow the search.** Measure the noise with a
   spectrum analyzer or FFT: `50/60 Hz` points to ground loops/magnetic hum;
   `100/120 Hz` points to power-supply ripple; `1–8 kHz+` points to switching
   supplies or digital noise; a flat floor points to thermal/amplifier hiss.
6. **Troubleshoot in order:** short the input, isolate stages, swap cables/gear,
   use star grounding and balanced connections, check supply decoupling, then
   measure `THD`/`SINAD`. **Never lift the mains safety earth** — fix loops on
   the signal side with isolation, DI boxes, or proper layout.

### What This Guide Is NOT

- **Not "all hum is a ground loop."** Hum can come from a transformer's magnetic
  field, power-supply ripple, heater wiring, a dimmer switch, or a nearby
  computer; ground loops are only one cause.
- **Not "lower THD always sounds better."** A `1%` residual made mostly of
  low-order `H2/H3` sounds very different from `0.1%` of high-order `H7/H9`
  spray; crossover distortion and intermodulation can be audible even when a
  single-tone THD number looks small.
- **Not "noise is only an analog problem."** Digital converters add quantization
  and aliasing; a noisy USB supply or computer ground can inject whine and buzz
  right into an analog stage.
- **Not "a filter fixes every noise problem."** Filtering after a noisy stage
  cannot remove noise that is already at the same frequencies as the music.
  Fix the source and gain staging first.
- **Not a substitute for electrical safety.** Mains wiring, power-supply
  capacitors, and high-voltage tube amps can be lethal. Work safely and never
  defeat protective earth.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

1. **Hiss = the quiet ocean surf inside every resistor.** Electrons jiggle
   randomly with heat, creating a tiny broadband fizz called **thermal noise**.
   It is white (roughly equal energy per Hz), so it sounds like steady
   `"shhhhhh"`. A high-gain microphone preamp amplifies both the microphone and
   its own input noise; that is why the first stage's noise matters most.
2. **Hum = a `50/60 Hz` bass note from the wall.** Mains wiring and transformers
   radiate a steady magnetic/electric wiggle at `50 Hz` (Europe/Asia) or `60 Hz`
   (North America). Single-coil guitar pickups and unshielded signal wires act
   like antennas; a ground loop adds a `50/60 Hz` voltage difference between two
   chassis grounds. You hear a smooth low hum, often with `100/120 Hz` and higher
   harmonics on top.
3. **Buzz = the full-wave rectified version of hum.** A linear power supply
   charges its filter capacitors at twice the mains frequency: `100 Hz` or
   `120 Hz`. When those charging pulses leak into the signal ground or through
   limited power-supply rejection, you hear a raspy buzz at `100/120 Hz` plus
   harmonics (`200/240`, `300/360` ...).
4. **Whine = a tiny mosquito switching power supply.** Switch-mode supplies
   (phone chargers, laptop bricks, LED dimmers, USB power) switch at tens of
   kilohertz or burst at audible frequencies; their harmonics can fold down into
   `1–8 kHz` and higher, sounding like a thin whine or chirp that may change
   with load. Keep switching supplies away from high-impedance audio and use
   proper filtering/decoupling.
5. **Distortion = a funhouse mirror for waveforms.** A clean amplifier copies a
   sine wave faithfully. A soft clipper gently rounds the peak — adding low-order
   harmonics (`H2`, `H3`) like a warm guitar amp. A hard clipper slices the top
   flat, adding lots of odd harmonics (`H3`, `H5`, `H7`) and sounding harsh.
   Crossover distortion creates a tiny flat spot at every zero crossing, adding
   high-order fizz even at low volume.
6. **SINAD is a ladder between the floor and the ceiling.** Turn the signal down
   and it sinks into the fixed hiss floor; turn it up and it hits the clipping
   ceiling and distortion blooms. The best SINAD is a **sweet spot** where the
   signal is comfortably above the noise but has not reached clipping.

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

| Term | Plain-English meaning | What to watch for |
| --- | --- | --- |
| **Noise floor** | The steady background noise level with no signal. | Fixed by source/amplifier thermal noise, gain, and bandwidth. |
| **SNR** | Signal-to-Noise Ratio: signal level minus noise level in dB. | Improve it with more clean gain early and lower-noise input devices. |
| **THD** | Total Harmonic Distortion: combined RMS harmonics relative to the fundamental. | A single number hides harmonic order and measurement bandwidth. |
| **THD+N** | Distortion plus noise relative to the signal. | At low level it is mostly noise; at high level mostly distortion. |
| **SINAD** | Signal-to-Noise-and-Distortion ratio: inverse of THD+N in dB. | `1%` THD+N ≈ `40 dB` SINAD; `0.1%` ≈ `60 dB`; `0.01%` ≈ `80 dB`. |
| **IMD** | Intermodulation Distortion: new sum/difference tones when two or more frequencies pass through a nonlinear stage. | Easy to hear as harshness or "mud" on chords and two-tone tests. |
| **Johnson / thermal noise** | White noise from thermal agitation in any resistance: `e_n = √(4 k T R B)`. | Sets the minimum noise of resistors and source impedances. |
| **`1/f` noise** | Flicker noise that rises at low frequencies. | Important in FET/op-amp inputs, carbon resistors, and precision DC-coupled stages. |
| **Ground loop** | Unwanted closed ground path between two pieces of gear. | Causes `50/60 Hz` hum and harmonics; fix with star grounding or signal isolation. |
| **PSRR** | Power-Supply Rejection Ratio: how well a circuit ignores supply ripple. | Limited PSRR lets `100/120 Hz` ripple reach the audio output. |
| **Common-mode / CMRR** | Noise identical on both balanced wires; CMRR is how well the receiver cancels it. | Balanced XLR/TRS cancels injected hum when impedances are matched. |
| **Clipping** | Output stops following the input because it hits a supply rail or device limit. | Adds harmonics, compresses dynamics, and can damage tweeters. |
| **Crossover distortion** | Notch at the zero crossing of a push-pull stage. | Bias/Class AB adjustment; high-order odd harmonics at low levels. |
| **Quantization noise** | Rounding error in analog-to-digital conversion (`~6 dB` per bit ideal). | Digital `16-bit` ≈ `96 dB` ideal dynamic range; real converters are lower. |
| **A-weighting** | Frequency weighting that roughly follows human hearing sensitivity. | Makes low-frequency hum/noise count less in `dBA`; check whether a spec is weighted. |

</details>

---

## Visual Summary: How to Read the Four-Panel Noise & Distortion Plot

| Panel | Axes | What it shows | What it means |
| --- | --- | --- | --- |
| **1. Noise spectrum** | Log frequency (`10 Hz–20 kHz`) vs. relative level (`dB`) | Teal floor with `1/f` rise at low frequency; orange spikes at `50/60 Hz`; red spikes at `100/120 Hz` and harmonics | Read spike frequencies, not just total loudness. `50/60 Hz` = mains hum; `100/120 Hz` = rectified ripple; flat floor = broadband hiss. |
| **2. Harmonic recipe** | Harmonic number `1–7` (`1 = 1 kHz`) vs. level relative to fundamental (`dB`) | Teal bars (clean), orange bars (soft/asymmetric clipping, mostly `H2/H3`), red bars (hard/symmetric clipping, `H3/H5/H7` strong) | Two amps can share a THD number and sound completely different. Odd high-order harmonics usually sound harsher than low-order `H2`. |
| **3. SINAD vs. level** | Signal level relative to clipping (`dBFS`) vs. SINAD (`dB`) | Blue curve rises through the noise-limited region, peaks around `≈ 88 dB` near `−10 dBFS`, then falls sharply in the clipping region | This curve is an illustrative amplifier model (`−100 dBFS` noise floor plus a chosen distortion curve), not a universal law. Use the sweet spot concept: hot enough to beat the noise floor, low enough to avoid clipping. Raising gain past the peak makes distortion worse, not better. |
| **4. Symptom fingerprints** | Log frequency bands (`10 Hz–100 kHz`) vs. symptom category | Rows for `50/60 Hz` hum + harmonics, `100/120 Hz` ripple + harmonics, `1–20 kHz` switching whine, broadband `20 Hz–20 kHz` hiss, and random crackle/pops | Match what you hear/measure to a row. A `50/60 Hz` hum needs grounding/shielding; `100/120 Hz` needs power-supply filtering; `1–8 kHz` whine needs switching/digital-noise control; flat hiss needs low-noise input stages or gain staging. |

> **The key distinction:** noise is *added* even when the signal is zero;
> distortion appears *because* the signal is present. The first is a floor, the
> second is a ceiling — and SINAD measures the usable space between them.

---

## 1. Noise: Thermal, Flicker, and Interference

### Thermal (Johnson) noise

Every resistor at absolute temperature `T` produces white noise:

```text
Voltage noise density: e_n = √(4 k T R)   V/√Hz

Total RMS noise in bandwidth B:
V_noise = √(4 k T R B)
```

At room temperature (`T ≈ 300 K`), `4 k T ≈ 1.66 × 10⁻²⁰ J`. For a `20 kHz`
audio bandwidth (`B = 20,000 Hz`):

| Source resistance `R` | Noise density `e_n` | RMS noise in `20 kHz` bandwidth |
| ---: | ---: | ---: |
| `100 Ω` | `1.29 nV/√Hz` | `0.182 µV RMS` |
| `1 kΩ` | `4.07 nV/√Hz` | `0.576 µV RMS` |
| `10 kΩ` | `12.9 nV/√Hz` | `1.82 µV RMS` |
| `100 kΩ` | `40.7 nV/√Hz` | `5.76 µV RMS` |
| `1 MΩ` | `129 nV/√Hz` | `18.2 µV RMS` |

> **Worked Example 1 — Thermal Noise of a `10 kΩ` Source:**
>
> `V_noise = √(4 × 1.38×10⁻²³ × 300 × 10,000 × 20,000)`
>
> `= √(3.312 × 10⁻¹²) = 1.82 × 10⁻⁶ V =` **`1.82 µV RMS`**
>
> For a `1 kΩ` resistor the value is `10×` smaller in power, so the RMS voltage
> is `√10` smaller: `0.576 µV RMS`. The table above lists the complete set.

The important intuition: **lower source resistance means less thermal noise**,
but very low resistance draws more current from a voltage source and can load
the previous stage. A `1 MΩ` guitar input has high thermal noise, but a guitar
pickup's own high impedance dominates; a low-impedance microphone benefits from
a low-noise preamp with a suitable input impedance.

### Flicker (`1/f`) noise and shot noise

- **Flicker (`1/f`) noise** rises as frequency falls; it matters below a few
  hundred Hz in JFET/CMOS op-amps, carbon resistors, and some transistors. It
  is why "low-noise" audio op-amps publish a `1/f` corner and a low-frequency
  noise curve.
- **Shot noise** comes from discrete charge carriers crossing a junction; it is
  white and proportional to current. It matters in very-low-noise microphone
  inputs and RF/optical circuits.
- **Excess resistor noise** can appear in carbon-composition or contaminated
  resistors under DC current; metal film resistors are quieter and more stable
  for audio.

### Interference noise

Interference is not generated inside the resistor; it enters through fields,
cables, grounds, or supplies:

| Fingerprint | Typical cause | First things to check |
| --- | --- | --- |
| **`50 Hz` or `60 Hz` plus low harmonics** | Ground loop, magnetic transformer field, single-coil pickup, unshielded wire | Star/balanced grounding, cable routing, pickup orientation, DI/isolation |
| **`100 Hz` or `120 Hz` plus harmonics** | Full-wave rectifier ripple, tired filter capacitors, ground return shared with charging pulses | Reservoir capacitors, regulator, PSRR, star grounding, decoupling |
| **`1–8 kHz`+ steady or changing whine** | Switch-mode supply, USB/computer ground, LED dimmer, display/backlight | Separate supply, filtering, ferrite, routing, ground isolation |
| **Broadband hiss** | Thermal/op-amp/transistor noise, high gain, high source resistance | First-stage noise, gain staging, input impedance, bandwidth |
| **Crackle, pops, intermittent rustle** | Bad cable/jack contact, dirty potentiometer, failing capacitor, arcing | Wiggle test, contact cleaner, inspect solder joints, replace suspects |
| **Motorboating / slow thump** | Low-frequency oscillation from poor supply decoupling or feedback | Supply bypassing, layout, ground returns, feedback compensation |

### SPICE check: resistor noise through an RC filter

```spice
* Thermal noise of a 1 kΩ resistor filtered by 1 µF
V1 IN 0 AC 1
R1 IN OUT 1k
C1 OUT 0 1u
.NOISE V(OUT) V1 DEC 1 10 1k
.PRINT NOISE
.END
```

`.PRINT NOISE` reports output noise density and input-referred noise density in
`V²/Hz`; take the square root for `V/√Hz`. In this example the input-referred
density stays flat (the resistor's `4kTR`), while the output density falls at
high frequency because the capacitor shunts noise to ground. See the
[`.NOISE` article](../noise.md) for the full output table and C# API.

---

## 2. Distortion: Harmonics, Clipping and IMD

A memoryless nonlinear stage can be written as a power series:

```text
v_out = a1 v_in + a2 v_in² + a3 v_in³ + ...
```

- The `a2` (even-order) term creates **even harmonics** (`H2`, `H4`...) and
  asymmetric waveform shapes. Single-ended triode stages and asymmetric soft
  clippers often produce significant `H2`.
- The `a3` (odd-order) term creates **odd harmonics** (`H3`, `H5`...) and
  symmetric squashing. Push-pull stages cancel much of the even-order term and
  hard clipping produces strong odd harmonics.
- Higher-order terms and sharp corners (hard clipping, crossover notches)
  create high-order harmonics (`H5`, `H7`, `H9`...) that sound harsh and can
  intermodulate down into the midrange.

**THD** combines the harmonics:

```text
THD = √(H2² + H3² + H4² + ...) / H1 × 100%
```

> **Worked Example 2 — THD from Two Harmonics:** Suppose a `1 kHz` test tone
> produces `H2 = 2%` and `H3 = 1%` relative to the fundamental (`H4... ≈ 0`).
>
> `THD = √(2² + 1²) = √5 = 2.24%`
>
> In dB relative to the fundamental: `20 log10(0.0224) = −33.0 dB`.
>
> If instead `H2 = 0.5%` and `H3 = 0.5%`, `THD = √(0.25 + 0.25) = 0.707%`
> (`−43.0 dB`). The first example has more than three times the distortion
> energy of the second — and if the `2.24%` were mostly high-order `H7/H9`, it
> would sound much worse than a `2%` `H2`-dominated tube stage.

### THD+N and SINAD

`THD+N` includes both harmonics and noise relative to the fundamental. `SINAD`
is the same ratio expressed as a positive dB number:

```text
SINAD (dB) = 20 log10( V_signal / V_noise+distortion )
           = −20 log10( THD+N fraction )
```

| THD+N | SINAD | What it sounds like in a clean chain |
| ---: | ---: | --- |
| `10%` | `20 dB` | Obviously distorted/rough |
| `1%` | `40 dB` | Audible fuzz on pure tones; often acceptable on guitar |
| `0.1%` | `60 dB` | Clean for most listening, but measurable |
| `0.01%` | `80 dB` | High-fidelity clean |
| `0.001%` | `100 dB` | Excellent modern converter/amp territory |

At low signal levels, `THD+N` is dominated by **noise**; at high levels it is
dominated by **clipping distortion**. That is why a single `THD+N` number at one
level can mislead you.

### Intermodulation distortion (IMD)

When two tones `f1` and `f2` pass through a nonlinear stage, new frequencies
appear at combinations such as:

- `f2 − f1` (difference tone)
- `f1 + f2` (sum tone)
- `2f1 − f2` and `2f2 − f1` (third-order products)

A standard test uses `19 kHz + 20 kHz`; the `1 kHz` difference product lands
right in the audible midrange even though both test tones are near the top of
hearing. IMD is often more audible on complex music than single-tone THD
because difference products fall inside the musical band.

### SPICE check: measure harmonics with `.FOUR`

```spice
* Asymmetric diode clipper measured at 1 kHz
V1 IN 0 SIN(0 1 1k)
R1 IN OUT 1k
D1 OUT 0 DCLIP
.MODEL DCLIP D(IS=1e-12 N=1)
.TRAN 10u 20m 0
.FOUR 1k V(OUT)
.END
```

The diode conducts on positive peaks and leaves negative peaks rounded, so the
output contains both even and odd harmonics. `.FOUR` reports `H1` plus harmonics
`H2–H9` and THD over the last complete period. Change `D1` to a pair of
back-to-back diodes (symmetric clipping) and watch the harmonic recipe shift
toward odd harmonics. See [`.FOUR`](../four.md) for the full output model and C#
API.

---

## 3. SINAD vs. Level and Gain Staging

Panel 3 of the plot shows an **illustrative** amplifier model's SINAD as signal
level changes (noise floor `−100 dBFS` plus a simple distortion curve):

- **Low level (`−60` to `−25 dBFS`):** the signal is small relative to the fixed
  noise floor; SNR dominates. Raising the signal improves SINAD.
- **Sweet spot (`≈ −10 dBFS` in this example):** signal is well above the noise
  floor and peaks are still below clipping; SINAD reaches about `88 dB`.
- **Near clipping (`−4` to `0 dBFS`):** peaks hit the supply rails or device
  limits; distortion rises faster than signal; SINAD drops.

The exact sweet-spot level depends on the real circuit's noise floor, supply
rails, load, and distortion profile; use the shape, not the exact `88 dB`
number, as your guide.

> **Worked Example 3 — Gain Staging with Two Stages:** A microphone produces
> `1 mV` RMS. Stage 1 has `20 dB` (`10×`) gain and `10 µV` input-referred noise.
> A noisy second stage has `100 µV` input-referred noise.
>
> - **Stage 1 first:** signal becomes `10 mV`; stage 1 noise at its output is
>   `10 × 10 µV = 100 µV`; stage 2 adds `100 µV` input-referred. Total noise
>   `√(100² + 100²) = 141 µV`; SNR at the stage-2 input is
>   `20 log10(10 mV / 141 µV) = 37 dB`.
> - **Skip stage 1 / put gain late:** signal stays `1 mV` into stage 2, whose
>   `100 µV` noise gives `20 log10(1 mV / 100 µV) = 20 dB` SNR.
>
> Putting clean gain first improves SNR by about `17 dB`. That is the Friis
> principle: the first stage's noise and gain dominate the whole chain.

At the same time, do not overdo first-stage gain: a `10 mV` peak signal with
`20 dB` gain becomes `100 mV`; if stage 1 runs from a `±50 mV` rail or clips at
`80 mV`, it already distorts. Leave `10–20 dB` headroom for musical peaks and
use a pad/attenuator when a hot source would overdrive the first stage.

---

## 4. Hum, Buzz, Whine and Crackle: A Diagnostic Method

### Start with the input shorted

Disconnect the source and short the input jack (or turn the source off and
unplug the cable). Then listen again:

- **Noise disappears:** problem is before the input — source, cable, pickup,
  or ground loop between gear.
- **Noise remains:** problem is inside the amplifier/preamp — power supply,
  grounding, shielding, noisy device, or layout.

### Isolate by stage

1. Turn all gains down and verify the noise is not coming from the power amp's
   own idle noise (some hiss is normal; excessive hiss may be a noisy input
   stage).
2. Swap cables one at a time; wiggle connectors to test intermittent contacts.
3. Unplug chargers/USB supplies and move cables away from transformers and
   dimmers. If a `1–8 kHz` whine or buzz changes, you found the interference
   source.
4. For `50/60 Hz` hum, check whether it changes when you connect/disconnect a
   second ground path. Use a balanced/isolated signal path or DI ground-lift
   (which lifts the *audio* ground only, never the mains safety earth).
5. For `100/120 Hz` buzz, inspect the power supply: reservoir capacitor ESR and
   value, regulator stability, decoupling near op-amps, and star-ground returns.
6. For crackle/pops, test with a known-good cable and clean dirty pots/jacks;
   inspect solder joints and electrolytic capacitors for bulging/leakage.

### How ground bounce creates hum

> **Worked Example 4 — Ground Bounce:** A power amplifier returns `2 A RMS` of
> speaker current through a shared ground wire with `0.02 Ω` resistance.
>
> `V_bounce = I × R = 2 A × 0.02 Ω = 40 mV RMS`
>
> Compare `40 mV` with a `0.775 mV` microphone signal — the ground bounce is
> **52× larger** (`~34 dB` above the mic!). Even if the wire is only in the
> power-amp return, sharing it with the preamp ground injects that voltage
> directly into the sensitive input reference. Star grounding gives the power
> amp its own return path to the supply star point and keeps the preamp ground
> quiet.

### How power-supply ripple leaks

> **Worked Example 5 — PSRR:** A `+15 V` rail has `100 mV RMS` of `120 Hz`
> ripple. An amplifier with `60 dB` power-supply rejection at `120 Hz` reduces
> that ripple by `1000×`:
>
> `V_out,ripple = 100 mV / 1000 = 100 µV RMS`
>
> If the audio signal is `1 V RMS`, the ripple is `−80 dB` relative to the
> signal; if the signal is only `10 mV RMS`, the same ripple is only `−40 dB`
> relative to the signal and may be audible. Better supply filtering/regulation
> or higher PSRR fixes the source; star grounding prevents the ripple from
> sharing the audio reference.

### Noise-fingerprint cheat sheet

| What you measure/hear | Most likely culprit | Repair direction |
| --- | --- | --- |
| **Smooth `50/60 Hz` hum** | Ground loop, transformer magnetic field, single-coil pickup | Balanced/isolated connection, star ground, distance/orientation, humbucker |
| **Raspy `100/120 Hz` buzz + harmonics** | Rectifier ripple, bad reservoir cap, ground return carrying charging pulses | Power-supply servicing, larger/good ESR capacitors, regulator, star ground |
| **High-pitched `1–8 kHz` whine** | Switching supply, USB/digital noise, LED dimmer | Separate/linear supply, filtering, ferrite, routing, isolation |
| **Broadband hiss** | Thermal/op-amp/transistor noise, high gain, wide bandwidth | Lower-noise first stage, gain staging, bandwidth limit, lower source impedance |
| **Crackle/pops independent of signal** | Bad cable/jack, dirty pot, failing capacitor, arcing | Clean/replace connections, inspect capacitors/grounds |
| **Distortion only when loud** | Clipping/headroom, speaker/amp power limit | Lower gain, more headroom, check load impedance and supplies |
| **Distortion at all levels, harsh** | Crossover notch (bad bias), faulty device, oscillation | Check Class AB bias, inspect output stage, scope for oscillation |

---

## 5. Worked Diagnostic Examples

> **Worked Example 6 — SNR Calculation:** A line output delivers `1 V RMS` and
> its noise floor is `10 µV RMS`.
>
> `SNR = 20 log10(1 / 10×10⁻⁶) = 20 log10(100,000) = 100 dB`
>
> If the same noise floor stays fixed but the music averages `100 mV RMS`, SNR
> drops to `20 log10(0.1 / 10×10⁻⁶) = 80 dB`. This is why quiet passages reveal
> hiss even when loud passages hide it.

> **Worked Example 7 — THD to SINAD:** A stage has `H2 = 2%` and `H3 = 1%`
> (noise negligible at the test level). `THD = √(2² + 1²) = 2.24%`.
>
> `SINAD ≈ 20 log10(1 / 0.0224) = 33.0 dB`
>
> If noise were `0.05%` (`−66 dB`) and distortion `2.24%` (`−33 dB`), the
> combined THD+N would be `√(0.0224² + 0.0005²) ≈ 2.24%` — distortion dominates.
> At a much lower signal level, noise dominates instead and SINAD falls.

> **Worked Example 8 — Noise Budget:** A `10 kΩ` source contributes `1.82 µV
> RMS` of thermal noise in `20 kHz` bandwidth. The preamp adds `5 µV RMS`
> input-referred noise. Total input-referred noise:
>
> `√(1.82² + 5²) = √(3.31 + 25) = 5.32 µV RMS`
>
> With `40 dB` (`100×`) gain, output noise is `532 µV RMS`. For a `1 mV` input
> signal, output signal is `100 mV`; SNR is
> `20 log10(0.1 / 0.000532) = 45.5 dB`. Notice that the preamp's `5 µV` noise
> dominates the resistor's `1.82 µV`; improving the resistor alone would barely
> help.

---

## 6. Measurement and Troubleshooting Checklist

| Step | What to do | What it tells you |
| --- | --- | --- |
| 1 | Short the input and listen/measure noise | Separates input/cable noise from amplifier internal noise |
| 2 | Measure noise spectrum (FFT/scope FFT) | `50/60`, `100/120`, `1–8 kHz`, broadband, or crackle fingerprint |
| 3 | Change source/cable/ground one at a time | Confirms or eliminates ground loop, cable, or device |
| 4 | Check supply rails with a scope (AC-coupled) | `100/120 Hz` ripple amplitude and high-frequency switching noise |
| 5 | Run a `1 kHz` sine at low level, mid level, and near clipping | See where distortion starts; measure THD/SINAD vs level |
| 6 | Run a two-tone test (`19 kHz + 20 kHz` or `1 kHz + 1.2 kHz`) | Reveals IMD products that single-tone THD can miss |
| 7 | Inspect layout/grounding | Star ground, decoupling, return currents, cable routing, shields |
| 8 | Fix the source, then re-measure | Verify SNR/SINAD improved at the actual listening level |

### Using SPICE to separate noise and distortion

- **`.NOISE`** answers: "How much noise reaches the output, and what is the
  input-referred noise?" It includes the circuit's frequency response and each
  device's noise model. Use it to compare resistor values, op-amp noise, and
  bandwidth.
- **`.FOUR`** answers: "How much harmonic distortion is in the last cycle of a
  transient run?" Use a clean sine source and inspect the harmonic table.
- **`.AC`** answers: "What is the bandwidth and supply rejection?" Use it to see
  where a filter rolls off noise or where PSRR falls.
- **`.TRAN`** answers: "Does it clip, ring, oscillate, or have a crossover
  notch?" Zoom around peaks and zero crossings; use a long enough run for
  steady state before `.FOUR`.

### Common mistakes

| Mistake | Why it hurts | Better approach |
| --- | --- | --- |
| Cranking gain at the end of a chain to overcome a quiet first stage | Amplifies noise from every earlier stage | Put clean gain early; trim later |
| Adding a low-pass filter after a noisy gain stage | Noise inside the passband remains; signal also loses treble | Fix first-stage noise/gain staging; filter out-of-band noise only |
| Using a narrow notch to "fix" hum without finding the ground loop | Hum harmonics drift/change; notch removes music too | Fix grounding/shielding/supply first |
| Measuring THD at one level/frequency | Misses clipping headroom, IMD, and frequency-dependent behavior | Measure THD/SINAD vs level and frequency; add two-tone IMD |
| Lifting the mains safety earth to kill hum | Creates a lethal shock hazard and is illegal/dangerous | Use balanced/isolation/DI ground lift on the signal side only |
| Blaming "bad tubes/op-amps" before checking supplies | Ripple, decoupling, and bias cause most noise/distortion | Measure rails and operating points first |
| Comparing THD numbers without bandwidth/level/load | `THD 0.01%` at `1 kHz, 1 W` ≠ `THD 0.01%` at `20 kHz, full power` | Compare same frequency, level, load, and measurement bandwidth |

---

## 7. One-Page Cheat Sheet

| Task | Formula or rule | Quick example |
| --- | --- | --- |
| Thermal noise | `V_n = √(4 k T R B)` | `10 kΩ` in `20 kHz` = `1.82 µV RMS` |
| SNR | `20 log10(V_signal / V_noise)` | `1 V` signal, `10 µV` noise = `100 dB` SNR |
| THD | `√(H2² + H3² + ...) / H1 × 100%` | `2%` H2 + `1%` H3 = `2.24%` THD |
| SINAD | `20 log10(V_signal / V_noise+distortion)` | `1%` THD+N = `40 dB` SINAD; `0.01%` = `80 dB` |
| Ground bounce | `V = I × R` | `2 A × 0.02 Ω` = `40 mV` |
| Power-supply rejection | `V_out,ripple = V_ripple / 10^(PSRR/20)` | `100 mV` ripple, `60 dB` PSRR = `100 µV` |
| Fingerprint | `50/60 Hz` hum; `100/120 Hz` ripple; `1–8 kHz` whine; flat hiss; crackle | Measure the spectrum before replacing parts |

## 8. 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** You hear a steady `100 Hz` buzz with harmonics `200 Hz`,
   `300 Hz`. Is it most likely a `50 Hz` ground loop or `60 Hz`? What supply
   problem does it point to?
   <details><summary>Peek at the answer</summary>
   `100 Hz` is twice `50 Hz` — the signature of a **full-wave rectified `50 Hz`
   supply** (a `60 Hz` supply would give `120 Hz`). Check reservoir capacitors,
   regulator, and ground returns carrying charging pulses.
   </details>

2. **Puzzle 2:** A `1 kΩ` resistor and a `100 kΩ` resistor are both at room
   temperature in a `20 kHz` bandwidth. Which produces more thermal noise, and
   by what factor?
   <details><summary>Peek at the answer</summary>
   Noise voltage scales with `√R`, so the `100 kΩ` resistor produces `√100 =`
   <strong>`10×`</strong> the voltage noise of the `1 kΩ` resistor (`5.76 µV`
   vs. `0.576 µV RMS`).
   </details>

3. **Puzzle 3:** A test tone has `H2 = 3%` and `H3 = 4%`; harmonic `H4+` is
   negligible. What are THD and approximate SINAD?
   <details><summary>Peek at the answer</summary>
   `THD = √(3² + 4²) = 5%`; `SINAD = 20 log10(1 / 0.05) =` <strong>`26.0 dB`</strong>.
   The fourth harmonic is not always dominant — `H3 = 4%` contributes more than
   `H2 = 3%`.
   </details>

4. **Puzzle 4:** While music plays, you hear crackling that changes when you
   wiggle the guitar cable. What should you check first, and which noise
   category does it belong to?
   <details><summary>Peek at the answer</summary>
   It is **crackle/pop** noise from an intermittent cable/jack or dirty contact,
   not thermal hiss or mains hum. Swap the cable, clean/tighten the jack, then
   inspect solder joints before touching circuit components.
   </details>

---

## 9. Wait, I'm Still Confused! (FAQ)

- **Why do I hear hiss even with the volume at zero or no music?** The
  amplifier has its own thermal/device noise floor; with no signal, that noise
  is all you hear. Some hiss is normal; excessive hiss often means a noisy
  first stage or too much gain after it.
- **Why does hum get louder when I touch the guitar strings?** Your body is
  coupling mains electric field into the high-impedance pickup/strings; a
  properly grounded bridge/shielding gives that current a safe path and reduces
  hum. Reversing the AC plug polarity in some vintage amps (only where safe and
  legal) or using a DI/isolation transformer can help, but never defeat safety
  earth.
- **Why does `THD` improve with negative feedback?** Negative feedback reduces
  gain error and distortion by the loop gain, but it also reduces gain and can
  affect stability. At high frequency, loop gain falls and distortion can rise
  again.
- **Why does clipping sound different on tubes and transistors?** Tube stages
  often clip asymmetrically and softly, producing more low-order `H2`; hard
  transistor rail clipping produces sharp corners and strong odd high-order
  harmonics. The exact spectrum depends on the circuit, bias, and feedback.
- **What is the difference between SNR and SINAD?** SNR includes only noise;
  SINAD includes noise plus distortion. At low signal levels they are close; at
  high levels distortion makes SINAD much worse.
- **Is `A-weighted` noise better?** A-weighting approximates human hearing at
  low levels; it discounts low-frequency hum and high-frequency hiss. It can
  make numbers look better, so compare weighted specs only with other weighted
  specs and check the measurement conditions.
- **Why does the `1–8 kHz` whine change when I move my phone charger?** It is
  radiated or conducted interference from a switching supply; changing distance,
  cable routing, filters, or using a linear supply can move the noise outside
  the audio path.

---

## Where to Go Next

- **Decode SNR, THD and damping specs:** [Audio Specs Decoder](audio-specs-decoder-junior-guide.md)
- **Set gain and headroom correctly:** [Decibels, `dBu/dBV/dBFS` & Gain Staging](decibels-gain-staging-junior-guide.md)
- **Fix hum and ground loops safely:** [Audio Cables, Ground Loops & Balanced XLR](audio-grounding-balanced-hum-junior-guide.md)
- **Understand deliberate distortion in guitar pedals:** [Guitar Pedals & Diode Clipping](guitar-pedals-clipping-junior-guide.md)
- **See how tubes and transistors distort differently:** [Transistor vs. Tube Audio](transistor-vs-tube-audio-junior-guide.md)
- **Build a clean signal chain:** [Analog Audio Signal Chain, Levels & Impedance](analog-audio-signal-chain-levels-junior-guide.md)
- **Shape frequency response with filters:** [Analog Audio Filters, EQ & Tone Controls](audio-filters-eq-tone-controls-junior-guide.md)
