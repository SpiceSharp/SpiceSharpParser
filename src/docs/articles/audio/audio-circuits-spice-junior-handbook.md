# Audio Circuits with SPICE: The Complete Zero-to-Hero Junior Handbook

[Audio circuits](README.md)

Welcome! If you love music, speakers, guitar pedals, synthesizers, or hi-fi amplifiers — and you have ever opened an audio schematic and thought *"I have no idea what these squiggly lines do"* — **this handbook was written for you.**

You do **not** need an electrical engineering degree, expensive bench oscilloscopes, or a closet full of fried transistors to learn audio electronics. With **SPICE** (and `SpiceSharpParser`), your computer becomes a **complete, unbreakable electronics workbench**:

* You can wire up a volume knob, tone control, transistor preamp, overdrive pedal, or speaker amplifier in **10 lines of plain text**.
* You can probe **any wire** with a virtual multimeter (`.OP`), frequency-response analyzer (`.AC`), oscilloscope (`.TRAN`), and distortion meter (`.FOUR`).
* You can swap parts in half a second, intentionally break circuits to see *why* they fail, and **never let out the magic smoke**.

> **Interactive Companion Workbench:** Open [audio-circuits-spice-handbook-lab.html](../../interactive/audio-circuits-spice-handbook-lab.html) right in your browser (works **100% offline**, zero installs!) while you read. You can twist virtual knobs, explore RC filters & volume pots, build a 5-stage signal chain, and watch waveforms react live!

![The Complete Audio Signal Chain](../../figures/audio-handbook-signal-chain-diagram.svg)

> **Need an even gentler start?** Try the **Very Easy Audio Basics** mini-series first: [volume pots](audio-basics-volume-potentiometers.md) · [phase & summing](audio-basics-phase-polarity-summing.md) · [negative feedback](audio-basics-negative-feedback.md) · [clean power](audio-basics-power-supply-ripple.md) · [microphones & pickups](audio-basics-microphones-pickups.md) · [audio transformers](audio-basics-audio-transformers.md).
>
> **Choose your path (you do not have to read this 17,000-word handbook front to back):**
> - **First pass (about 30 minutes):** [Chapters 1–6](#chapter-1-what-is-sound-and-how-does-it-become-electricity) — sound, SPICE, parts, analyses, filters, impedance.
> - **Build a real chain:** [Chapters 7–11](#chapter-7-dc-biasing--the-elevator-analogy--single-supply-audio) — biasing, gain stages, clipping, power amps, speakers.
> - **Measure and debug:** [Chapters 12–13](#chapter-12-the-top-10-beginner-spice--audio-bugs-and-exact-fixes) — top beginner bugs and C# automation.
> - **Reference:** [Chapter 14 glossary](#chapter-14-plain-english-junior-audio--spice-glossary) and [Chapter 15 guide roadmap](#chapter-15-where-to-go-next--your-complete-audio-lab-roadmap).
>
> The beginner layers below are collapsible: open the kitchen-table story and decoder when you need them, or jump straight to the chapter you need.

---

## If You're Still Confused, Start With These Six Sentences

1. **Sound is a pressure wave in air, and a microphone turns that pressure into
   an electrical voltage wiggle.** An audio signal is just a time-varying
   voltage; its frequency tells you the pitch and its amplitude tells you how
   loud the wiggle is.
2. **A complete audio chain is: source → preamp/gain → tone/effects → power
   amp → speaker.** Each block has a job: the source is tiny, the preamp raises
   voltage, the power amp supplies current, and the speaker converts current
   back into air motion.
3. **A power supply is not an afterthought.** It provides the DC energy that the
   active devices control; ripple, sag, and grounding show up directly in the
   audio output.
4. **SPICE is a set of measuring scopes for that chain.** `.OP` finds the DC
   resting point, `.AC` plots frequency response, `.TRAN` shows the waveform in
   time, and `.FOUR` measures harmonic distortion.
5. **Real parts have limits.** Resistors have tolerances/noise, capacitors block
   DC but pass AC with a frequency corner, diodes/tubes/transistors bend curves
   and clip, and amplifiers run out of headroom at their supply rails.
6. **Build up in layers: passive RC filters → diode clippers → single gain
   stages → complete amps → measurements, plots, and listening.** Each chapter
   adds one block you can test by itself before combining it.

### What This Handbook Is NOT

- **Not a collection of independent recipes.** Every chapter builds toward the
  same signal-chain model; filters, gain, bias, impedance, distortion, and
  supplies all interact.
- **Not "just make the signal bigger."** Amplifiers also change impedance,
  bandwidth, noise, distortion, and speaker damping; a gain number alone does
  not describe an audio block.
- **Not one-analysis-fits-all.** `.OP` cannot show bass roll-off, `.AC` cannot
  show clipping over time, and `.TRAN` alone does not give a compact distortion
  spectrum; the four analyses answer different questions.
- **Not ideal textbook parts.** Real audio design lives in tolerances,
  headroom, thermal limits, grounding, and component parasitics.
- **Not a substitute for safety or measurement.** Simulations teach the
  principles; real mains and high-voltage hardware require proper safety and
  verification.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Before we look at a single formula or line of SPICE, take a deep breath and grab a cup of coffee. If you have ever stared at a circuit diagram and thought *"I still don't understand how these tiny parts actually make music louder,"* this kitchen-table story will snap the whole puzzle together in two minutes.

Imagine a song traveling through an audio system like **a tiny whisper being passed down a friendly relay team inside a house**:

1. **The Source (Microphone or Guitar Pickup) = A Shy Whisper:**
   When you pluck a guitar string, a magnet turns that tiny vibration into a super-delicate back-and-forth electrical wiggle (often just **`0.05 V`**, one-thirtieth of a AA battery!). Because it is so delicate, if you make it push through a heavy door right away, it runs out of breath and loses volume and sparkle.
2. **The Buffer (Stage 1) = A Feather-Light Sensor Door:**
   Our first teammate stands right at the input jack holding a feather-light door (**high input impedance, `10 MΩ`**). The guitar barely has to breathe to swing it open, and our teammate faithfully copies the exact same wiggle with strong arms (**low output impedance, `50 Ω`**) so the rest of the circuit can work effortlessly!
3. **Filters & Volume Knobs = Sifters & Faucet Taps:**
   Along the hallway, simple **resistors** and **capacitors** act like sieves: one doorway lets deep bass pass while trimming harsh hiss (**low-pass tone knob**), another blocks steady DC battery voltage while letting wiggling AC music cross (**coupling capacitor**), and a **volume knob** simply taps off whatever percentage of loudness you want.
4. **DC Biasing = The Elevator Trick:**
   Real music wiggles BOTH **up (`+`)** and **down (`−`)**, like a kid bouncing on a trampoline. If your circuit only runs on a `+9 V` battery (floor `0 V`, ceiling `+9 V`), you can't bounce *below* the floor! So we use a coupling capacitor to put the wave onto an **elevator parked at Floor `+4.5`**, let it bounce happily between `+3.5` and `+5.5`, and step it back down to Floor `0` at the exit!
5. **Preamp & Overdrive = The Musical Faucet & Soft Cushion:**
   A **transistor** or **op-amp** connects to your power supply and uses your tiny whisper to smoothly open and close a much larger electrical faucet — turning `0.05 V` into a bold **`5.0 V`** wave (`100×` taller!). If you want sparkling hi-fi, you stay well away from the walls; if you want singing guitar overdrive, you place two tiny **diode cushions** in the way to gently round off the tallest wave peaks!
6. **Power Amp & Speaker = The Tag-Team Movers:**
   A delicate preamp can shout tall voltage, *but a real `8 Ω` speaker is heavy* — it wants big electrical current (`amps`, not `milliamps`) to shove a paper cone back and forth against room air! So our final teammates — two beefy **push-pull transistors** (`NPN` pushes forward, `PNP` pulls back) — grab the `5.0 V` blueprint and deliver real muscle straight into the speaker!

Every single chapter below simply zooms in on one member of that relay team, one tiny baby step at a time. Zero genius required!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (Your Master Cheat Sheet) (click to expand)</strong></summary>

Whenever a symbol pops up later in this handbook, glance right back here — nothing is ever assumed:

| Symbol / Code | Say It Out Loud | Plain-English Meaning | Everyday Kitchen Analogy |
| --- | --- | --- | --- |
| **`V` (Volts)** | "Volts" | Electrical pushing pressure between two points | Water pressure inside a garden hose |
| **`I` (Amps / `mA`)** | "Current" | How much electricity actually flows per second (`1 A = 1,000 mA`) | Gallons of water pouring out of the hose per minute |
| **`R` (Ohms `Ω`)** | "Resistance" | How hard a part squeezes back against flowing current | Pinching the garden hose narrower |
| **`P` (Watts `W`)** | "Power" | Real work or heat delivered per second (`P = V × I`) | How hard the water jet actually pushes a water wheel |
| **`f` (`Hz` / `kHz`)** | "Frequency (Hertz)" | How many full wave cycles happen per second (`1 kHz = 1,000/s`) | Pitch — slow `50 Hz` = rumble; fast `10 kHz` = cymbal sparkle |
| **`AC` vs. `DC`** | "Alternating / Direct" | **AC** = back-and-forth music wiggle · **DC** = steady battery voltage | **DC** = depth of the pool · **AC** = ripples moving up & down on top |
| **`0` or `GND`** | "Ground / Node Zero" | The `0.000 V` reference wire every voltage is measured from | Sea level — all heights are measured above `0` |
| **`Vpk`, `Vpp`, `Vrms`** | Peak, Peak-to-Peak, RMS | `Vpk` = center-to-top (`1 V`) · `Vpp` = bottom-to-top (`2 V`) · `Vrms` = effective heating average (`0.707 × Vpk`) | Wave crest above calm water (`Vpk`) vs. trough-to-crest (`Vpp`) |
| **`dB`** | "Decibels" | Easy addition scale for gain/loss: `+6 dB = 2× V`, `+20 dB = 10× V`, `−3 dB = 70.7% V` | Volume-knob steps that match how human ears hear loudness |
| **`X_C` & `X_L`** | Capacitive / Inductive Reactance | A capacitor's or coil's "AC resistance" at a specific frequency (measured in `Ω`) | How stiff a doorway (`C`) or heavy flywheel (`L`) feels at slow vs. fast speeds |
| **`f_c`** | Cutoff Frequency | Frequency where an RC filter drops volume to `70.7%` (`−3 dB`): `f_c = 1 / (2π R C)` | The doorway's threshold where bass or treble starts rolling gently down |
| **`Z`, `Z_in`, `Z_out`** | Impedance (Input / Output) | Total AC opposition at a jack: keep **`Z_in ≥ 10 × Z_out`**! | `Z_in` = how light the door is · `Z_out` = how strong the person pushing is |
| **`\|\|`** | "In parallel with" | Two resistors side by side: `R1 \|\| R2 = (R1 × R2) / (R1 + R2)` | Opening two checkout lanes at once (always lowers total resistance!) |
| **`A_v`** | Voltage Gain | Multiplier from input to output (`A_v = V_out / V_in`, e.g., `10×` = `+20 dB`) | Zoom level on a camera lens |
| **`β` (or `BF`)** | "Beta" | Transistor current multiplier (`I_C = β × I_B`, typically `100–300`) | How wide a faucet opens for a tiny nudge of the handle |
| **`r_e`** | "Little r-e" | Tiny internal emitter resistance inside a BJT (`25.8 mV / I_E`) | Small stretchy spring inside the valve |
| **`THD` & `H1/H2/H3`** | Total Harmonic Distortion & Overtones | `%` of new frequency multiples added (`H1` = note, `H2` = warm octave, `H3` = rock crunch) | Adding rich overtones (or unwanted grit) to a pure whistle |
| **`1MEG` vs. `1M`** | **SPICE Trap #1!** | **`1MEG` = `1,000,000 Ω`** · **`1M` = `0.001 Ω` (milliohm short!)** | Mixing up a million-dollar bill with one-tenth of a penny! |
| **`.OP / .AC / .TRAN / .FOUR`** | Your 4 SPICE X-Ray Scopes | `.OP` = DC meter · `.AC` = tone curve · `.TRAN` = live wave · `.FOUR` = distortion % | Multimeter, frequency sweeper, oscilloscope, and purity meter |

</details>

---

## Table of Contents

1. [Chapter 1: What Is Sound, and How Does It Become Electricity?](#chapter-1-what-is-sound-and-how-does-it-become-electricity)
2. [Chapter 2: Reading SPICE Netlists Like a Street Map (Zero Fear!)](#chapter-2-reading-spice-netlists-like-a-street-map-zero-fear)
3. [Chapter 3: The Five Essential Audio Parts (Water & Spring Analogies)](#chapter-3-the-five-essential-audio-parts-water--spring-analogies)
4. [Chapter 4: Your 4 SPICE X-Ray Scopes (`.OP`, `.AC`, `.TRAN`, `.FOUR`)](#chapter-4-your-4-spice-x-ray-scopes-op-ac-tran-four)
5. [Chapter 5: Shaping Tone — High-Pass, Low-Pass & Bass/Treble RC Filters](#chapter-5-shaping-tone--high-pass-low-pass--basstreble-rc-filters)
6. [Chapter 6: Impedance (`Z`) — Why Connecting Two Good Circuits Can Ruin Both!](#chapter-6-impedance-z--why-connecting-two-good-circuits-can-ruin-both)
7. [Chapter 7: DC Biasing — "The Elevator Analogy" & Single-Supply Audio](#chapter-7-dc-biasing--the-elevator-analogy--single-supply-audio)
8. [Chapter 8: Building Real Gain — Your First Transistor Preamp & Op-Amp Stage](#chapter-8-building-real-gain--your-first-transistor-preamp--op-amp-stage)
9. [Chapter 9: Turning Clean Gain Into Musical Overdrive (and Reading Harmonics)](#chapter-9-turning-clean-gain-into-musical-overdrive-and-reading-harmonics)
10. [Chapter 10: Powering Audio Circuits & Driving Real `8 Ω` Speakers](#chapter-10-powering-audio-circuits--driving-real-8-ω-speakers)
11. [Chapter 11: Putting It All Together — A Complete 4-Stage Audio System in SPICE!](#chapter-11-putting-it-all-together--a-complete-4-stage-audio-system-in-spice)
12. [Chapter 12: The Top 10 Beginner SPICE & Audio Bugs (And Exact Fixes)](#chapter-12-the-top-10-beginner-spice--audio-bugs-and-exact-fixes)
13. [Chapter 13: Running & Automating Audio SPICE in C# (`SpiceSharpParser`)](#chapter-13-running--automating-audio-spice-in-c-spicesharpparser)
14. [Chapter 14: Plain-English Junior Audio + SPICE Glossary](#chapter-14-plain-english-junior-audio--spice-glossary)
15. [Chapter 15: Where to Go Next — Your Complete Audio Lab Roadmap](#chapter-15-where-to-go-next--your-complete-audio-lab-roadmap)

---

## Visual Summary: How to Read the Audio Handbook Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Complete audio signal chain](../../figures/audio-handbook-signal-chain-diagram.svg) | Source, preamp, tone/effects, power amp, speaker, and power supply connected as one chain | Trace the signal left-to-right from tiny source voltage to speaker current; then trace the power supply rails feeding each active block. Ask "what is the input impedance, output impedance, and job of this block?" at each stage. |
| [Four beginner audio superpowers](../../figures/audio-handbook-rc-pot-bias-diagram.svg) | RC filter, voltage-divider/potentiometer, biasing, and coupling-capacitor building blocks | Match each mini-circuit to the job it performs: frequency shaping, level control, DC operating point, and DC blocking/AC coupling. These four ideas reappear in every later chapter. |
| [Four SPICE analysis scopes](../../figures/audio-handbook-four-analyses-plot.svg) | `.OP`, `.AC`, `.TRAN`, and `.FOUR` outputs side by side | Each panel answers a different question: DC bias (`.OP`), frequency response (`.AC`), waveform over time (`.TRAN`), and harmonic spectrum/THD (`.FOUR`). Read the axes: volts/amps for `.OP`, dB vs. log frequency for `.AC`, volts vs. time for `.TRAN`, harmonic bars vs. % for `.FOUR`. |

**How to choose an analysis:** use `.OP` first to confirm every transistor/tube
is biased in its intended region; use `.AC` to check bandwidth, coupling
corners, and tone controls; use `.TRAN` to see clipping, bias shift, and
transient behavior; use `.FOUR` to quantify the harmonic recipe. If a circuit
looks wrong, start with `.OP` before trusting the other plots.

## Chapter 1: What Is Sound, and How Does It Become Electricity?

Before touching a single resistor, pause for 30 seconds and picture what an **audio signal** really is.

When you pluck a guitar string or speak into a microphone, the air molecules around you squeeze together (**high pressure**) and pull apart (**low pressure**) hundreds or thousands of times every second. A microphone diaphragm or magnetic guitar pickup turns that back-and-forth air wiggle into a tiny **back-and-forth electrical voltage** called **AC (Alternating Current)**.

Every audio wave has just **three simple properties**:

1. **Amplitude (Volts, `V`):** How tall the wave is → **Loudness!**
   * A quiet microphone outputs roughly **`0.002 V` (`2 mV`)**.
   * An electric guitar pickup outputs roughly **`0.05 V` to `0.30 V` (`50–300 mV`)**.
   * A headphone jack or studio line output sits around **`0.5 V` to `2.0 V`**.
   * A living-room `50 W` speaker amplifier swings **`±28 V`**!
2. **Frequency (Hertz, `Hz`):** How many full back-and-forth cycles happen per second → **Pitch!**
   * **`20 Hz` to `60 Hz`:** Deep sub-bass rumble (kick drum thump, pipe organ).
   * **`82 Hz`:** Electric guitar's thickest low-E string.
   * **`261.6 Hz`:** Middle C on a piano.
   * **`1,000 Hz` (`1 kHz`):** The universal audio test tone (right in the middle of human speech!).
   * **`2 kHz` to `5 kHz`:** Vocal clarity and ear sensitivity peak (human ears hear this band best).
   * **`10 kHz` to `20 kHz`:** Cymbal shimmer, "air", and sparkle (the upper edge of young human hearing).
3. **Waveform Shape (Harmonics):** Why a piano and a distorted electric guitar playing the exact same `440 Hz` note sound totally different! A pure whistle is a smooth **sine wave**. Adding extra multiples of that frequency (`2× = 880 Hz`, `3× = 1,320 Hz`, `5× = 2,200 Hz`) creates musical **timbre** — or **harmonic distortion** when an amplifier bends the wave.

### Volts, Amps, Ohms, and Watts (The 4-Sentence Crash Course)
Think of electricity like water flowing through a garden hose:
* **Voltage (`V`, Volts):** Water **pressure** pushing electrons forward.
* **Current (`I`, Amperes / `mA`):** How much water **flows** per second.
* **Resistance (`R`, Ohms `Ω`):** How **narrow** the pipe is — higher Ohms = less current flows.
* **Ohm's Law & Power:** Two equations run 90% of all audio electronics:

$$V = I \times R \qquad \text{and} \qquad P = V \times I = \frac{V^2}{R}$$

*Example:* If your amplifier puts **`8 V` RMS** across an **`8 Ω`** speaker, current is $I = 8 / 8 = 1\text{ A}$, and power delivered to the speaker is $P = 8 \times 1 = \mathbf{8\text{ Watts}}$.

#### Wait — What Is the Difference Between `Vpk`, `Vpp`, and `Vrms`? (Zero Confusion!)
Beginners trip over these three labels constantly, so let's make them unforgettable using one `1 kHz` wave swinging up to `+1.0 V` and down to `−1.0 V`:
* **Peak Voltage (`Vpk`):** Height from `0 V` center line up to the very top crest = **`1.000 Vpk`**. (SPICE's `SIN(0 1 1k)` ALWAYS uses **Peak**!)
* **Peak-to-Peak Voltage (`Vpp`):** Full distance from the very bottom valley (`−1.0 V`) to the very top crest (`+1.0 V`) = **`2.000 Vpp`** (always `2 × Vpk`).
* **RMS Voltage (`Vrms`, Root-Mean-Square):** Since a sine wave spends time near `0 V` as well as at the peaks, how strong of a steady DC battery would produce the *exact same heating power* in a speaker? For any sine wave, multiply Peak by **`0.707`**:
  ```text
  Vrms  =  0.707 x Vpk  =  0.707 x 1.000 V  =  0.707 Vrms
  (And backwards: 8 Vrms across a speaker swings up to 8 / 0.707 = +/-11.31 Vpk!)
  ```

### Lab 1 — Your Very First Audio Signal & Volume Knob (Pure SPICE)

Here is the simplest audio circuit in the world: a **`1 V` peak, `1 kHz` sine wave** passing through a **volume knob** (two resistors forming a **voltage divider**). Don't worry about memorizing the syntax yet — we will decode every single word right below!

```spice
* Lab 1: First Audio Sine Wave & 40% Volume Knob (Voltage Divider)
VIN in 0 SIN(0 1 1k)
R_TOP in out 6k
R_BOT out 0 4k

.TRAN 10u 5m 0 10u
.MEAS TRAN in_pk  MAX V(in)  FROM=2m TO=5m
.MEAS TRAN out_pk MAX V(out) FROM=2m TO=5m
.SAVE V(in) V(out)
.END
```

**What SPICE calculates:**
* `in_pk` = **`1.000 V`** (full `1 kHz` input wave).
* `out_pk` = **`0.400 V`** (exact `40%` of the input, because $\frac{4\text{ k}\Omega}{6\text{ k}\Omega + 4\text{ k}\Omega} = 0.40$ — a **`−7.96 dB`** volume reduction!).

#### Slow-Motion Freeze-Frame: Follow ONE Musical Note Through Lab 1 (Baby-Step Math!)
Hit PAUSE on our `1 kHz` wave at three frozen moments — watch Ohm's Law do all the work:

```text
Total path resistance = R_TOP (6,000 Ohm) + R_BOT (4,000 Ohm) = 10,000 Ohm (10 kOhm)

(a) Silence / Zero-Crossing (V(in) = 0.000 V):
    Current I   = 0.000 V / 10,000 Ohm = 0.000 mA
    V(out)      = 0.000 mA x 4,000 Ohm = 0.000 V!

(b) Positive Wave Peak (V(in) = +1.000 V):
    Current I   = +1.000 V / 10,000 Ohm = +0.0001 A = +0.100 mA
    Drop across R_TOP (6k) = 0.100 mA x 6,000 Ohm = 0.600 V
    Remaining voltage at out (across R_BOT = 4k):
    V(out)      = 1.000 V - 0.600 V = +0.400 V!  (Check: 0.100 mA x 4k = +0.400 V!)

(c) Negative Wave Valley (V(in) = -1.000 V):
    Current I   = -1.000 V / 10,000 Ohm = -0.100 mA  (flows backwards!)
    V(out)      = -0.100 mA x 4,000 Ohm = -0.400 V!

In Decibels:  20 x log10(0.400 / 1.000) = 20 x (-0.3979) = -7.96 dB!
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 1) (click to expand)</strong></summary>

| SPICE Line | Plain-English Translation |
| --- | --- |
| `* Lab 1: First Audio Sine Wave...` | Comment/title line (`*` tells SPICE *"This is a note for humans, skip it!"*). |
| `VIN in 0 SIN(0 1 1k)` | Voltage source named `VIN` between wire **`in`** (`+`) and Ground **`0`** (`−`), generating a `SIN` wave with **`0 V`** DC offset, **`1 V`** peak amplitude, and **`1 kHz`** (`1,000` cycles/sec) frequency. |
| `R_TOP in out 6k` | Top half of our volume pot: a `6,000 Ω` (`6k`) resistor connecting wire `in` to wire `out`. |
| `R_BOT out 0 4k` | Bottom half of our volume pot: a `4,000 Ω` (`4k`) resistor connecting wire `out` down to Ground `0`. |
| `.TRAN 10u 5m 0 10u` | **Virtual Oscilloscope!** Simulate `5 ms` (`5` full `1 kHz` waves), sampling every `10 µs`, starting at `0`, with max step `10 µs` so the curve stays silky-smooth. |
| `.MEAS TRAN in_pk MAX V(in) FROM=2m TO=5m` | Automatically finds the highest (`MAX`) peak of wire `in` between `2 ms` and `5 ms` and prints it as `in_pk`. |
| `.MEAS TRAN out_pk MAX V(out) FROM=2m TO=5m` | Automatically finds the highest (`MAX`) peak of wire `out` between `2 ms` and `5 ms` (`0.400 V`). |
| `.SAVE V(in) V(out)` | Tells SPICE to save both waveforms so we can plot or inspect them. |
| `.END` | Marks the end of the circuit file. |

</details>

#### What If I Change a Part in Lab 1? (3 Quick Experiments)
1. **Healthy `40%` Setting (`R_TOP = 6k`, `R_BOT = 4k`):** Clean, crystal-clear `-7.96 dB` volume cut (`0.400 V` peak) — zero distortion, flat at every frequency!
2. **Turning the Knob Almost All the Way Down (`R_TOP = 9.5k`, `R_BOT = 500`):** Total is still `10 kΩ`, so `500 / 10,000 = 0.050 V` (`−26 dB`) — a quiet late-night bedroom whisper!
3. **Classic SPICE Typo (`R_BOT out 0 1M` instead of `1MEG`):** You wanted a `1,000,000 Ω` bottom resistor (almost `100%` full volume!), but SPICE reads `1M` as **`0.001 Ω` (one milliohm!)** → `0.001 / (6,000 + 0.001) = 0.000000167 V` (**dead silence!**). Always type **`1MEG`**!

---

## Chapter 2: Reading SPICE Netlists Like a Street Map (Zero Fear!)

Look back at Lab 1. A SPICE **netlist** is not a scary programming language — it is literally just a **shopping list of parts and which numbered pins they touch!**

### Kitchen-Table Story: Wiring Lego Bricks by Bus-Stop Name
Imagine three bus stops in a tiny town named **`in`**, **`out`**, and **`0`**. Now read Lab 1's three part lines out loud as bus routes:
* `VIN in 0 ...` → *"Connect a musical battery between bus stop **`in`** and bus stop **`0`**."*
* `R_TOP in out 6k` → *"Lay a `6 kΩ` resistor road from bus stop **`in`** to bus stop **`out`**."*
* `R_BOT out 0 4k` → *"Lay a `4 kΩ` resistor road from bus stop **`out`** to bus stop **`0`**."*

**Notice the secret:** Any two parts that mention the **same word** (`out`) are automatically soldered together onto the exact same copper wire! You don't need coordinates, angles, or drawing tools — matching node names *IS* the wiring!

```text
  [VIN: 1 Vpk] ---> (wire "in") ---[ R_TOP: 6k ]--- (wire "out") ---> Probe here!
        |                                                |
        |                                          [ R_BOT: 4k ]
        |                                                |
        +------------------- (wire "0" = Ground) --------+
```

Every component line follows the exact same pattern:

```text
[Part Name]   [Pin 1 Node]   [Pin 2 Node]   [Value]
   R_TOP           in            out          6k
```

* The **very first letter** tells SPICE *what kind of part* it is:
  * **`R`** = Resistor (`R1`, `R_LOAD`)
  * **`C`** = Capacitor (`C1`, `C_IN`)
  * **`L`** = Inductor / Coil (`L_COIL`)
  * **`D`** = Diode (`D1`)
  * **`Q`** = Bipolar Transistor (`Q1`) · **`J`** = JFET (`J1`) · **`M`** = MOSFET (`M1`)
  * **`V`** = Voltage Source (`VIN`, `V_BAT`) · **`I`** = Current Source
  * **`E` / `G`** = Controlled Sources (used to model ideal op-amps and amplifiers!)
  * **`X`** = Subcircuit (a reusable mini-circuit like an op-amp chip `X1`)
* Lines starting with **`*`** are plain-English **comments** (SPICE ignores them — write lots of notes to your future self!).
* Lines starting with **`.`** (a dot) are **commands** telling SPICE *what experiment to run* (`.OP`, `.AC`, `.TRAN`, `.MEAS`, `.FOUR`, `.STEP`) and `.END` marks the bottom of the file.

### Node `0` Is Ground ("Sea Level")
Voltage is always measured *between two points* — just like altitude is measured above **sea level**. In SPICE, **node `0` is always `0.000 V` Ground**. Every single circuit **must** have a node `0`, and every wire must have a way to reach node `0` (at least through a big resistor like `1MEG`), or SPICE won't know what altitude that wire sits at!

### The SPICE Unit Suffix Table (Watch Out for `M` vs. `MEG`!)

SPICE is **case-insensitive** (`1k` and `1K` are identical). That leads to the **#1 most famous beginner trap in all of electronics simulation**:

| Suffix | Meaning | Multiplier | Audio Example |
| --- | --- | --- | --- |
| **`p`** | pico (`10⁻¹²`) | `0.000000000001` | `100p` = `100 pF` (tiny RF / cable capacitance) |
| **`n`** | nano (`10⁻⁹`) | `0.000000001` | `47n` = `47 nF` (guitar tone / EQ capacitor) |
| **`u`** | micro (`10⁻⁶`) | `0.000001` | `10u` = `10 µF` (audio coupling / bypass cap) |
| **`m`** | **milli (`10⁻³`)** | `0.001` | `10m` = `10 mV` or `10 ms` (**NOT mega!**) |
| **`k`** | kilo (`10³`) | `1,000` | `10k` = `10,000 Ω` (standard preamp resistor) |
| **`MEG`** | **mega (`10⁶`)** | **`1,000,000`** | **`1MEG` = `1,000,000 Ω` (guitar input resistor!)** |

> [!WARNING]
> **The #1 SPICE Trap:** If you type `R_IN in 0 1M` thinking you wrote a 1-megaohm guitar input resistor, SPICE reads **`1M` as `0.001 Ω` (one milliohm — a dead short circuit!)** and kills your entire signal! Always write **`1MEG`** for megaohms!

---

## Chapter 3: The Five Essential Audio Parts (Water & Spring Analogies)

Every audio device ever built — from a `$20` DIY guitar boost to a `$50,000` mastering console — is assembled from just **five families of parts**. Master what each one *feels* like physically, and schematics will suddenly make instant visual sense.

![The 4 Beginner Audio Superpowers](../../figures/audio-handbook-rc-pot-bias-diagram.svg)

### 1. Resistors (`R`) & Potentiometers ("The Volume Knob")
A resistor narrows the electrical pipe. In audio, resistors do three jobs:
1. **Set current & bias voltages** (like watering plants at the right trickle).
2. **Set amplifier gain** (the ratio of two resistors sets exact gain, e.g., $1 + R_f/R_g$).
3. **Divide volume:** A **potentiometer ("pot")** is simply **two resistors in series sharing a movable middle wiper** (`R_TOP` + `R_BOT` = constant total value, say `100 kΩ`).

> **Why Audio Volume Knobs Use "Log" (`A-Taper`) Instead of "Linear" (`B-Taper`):**
> Turn a **Linear (`B`)** pot halfway (`50%`), and the output voltage is `50%` — which is only **`−6 dB` quieter** (`20 × log10(0.50) = −6.02 dB`)! So the knob goes from silent to "almost full blast" in the first `20%` of rotation. An **Audio / Logarithmic (`A`)** pot only outputs `~15%` voltage (`20 × log10(0.15) = −16.5 dB`) at halfway, matching how human ears perceive smooth, even loudness from `0` to `10`!

### 2. Capacitors (`C`) — "The Frequency-Dependent Doorway"
Picture a **flexible rubber sheet stretched across the inside of a water pipe**:
* Steady **DC water pressure** pushes the rubber once and then **STOPS completely** — **capacitors block DC 100%!**
* Back-and-forth **AC wiggles** flex the rubber back and forth easily — **capacitors pass AC!**
* **Fast wiggles (High Frequencies / Treble)** breeze right through with almost zero opposition, while **slow wiggles (Deep Bass)** feel heavy opposition (**capacitive reactance**):

$$X_C = \frac{1}{2\pi f C}$$

Let's plug a super-common **`1 µF` (`0.000001 F`)** audio capacitor into that formula at four real musical notes so you can literally *see* the doorway opening wider as pitch rises:

```text
Constant: 2 x pi = 6.2832    and    C = 1 uF = 0.000001 F
* At 0 Hz (Steady DC):       X_C = INFINITY  (100% brick wall — DC is blocked!)
* At 20 Hz (Sub-Bass):       X_C = 1 / (6.2832 x 20 x 0.000001)    = 7,958 Ohm  (noticeable!)
* At 100 Hz (Bass Guitar):   X_C = 1 / (6.2832 x 100 x 0.000001)   = 1,592 Ohm  (getting easier)
* At 1,000 Hz (Vocals):      X_C = 1 / (6.2832 x 1,000 x 0.000001) =   159 Ohm  (nearly wide open!)
* At 10,000 Hz (Cymbals):    X_C = 1 / (6.2832 x 10,000 x 0.000001)=  15.9 Ohm  (practically a straight wire!)
```

Look how intuitive that is! Every time frequency multiplies by **`10×`**, the capacitor's opposition divides by **`10×`**!

Because of this single behavior, capacitors are the Swiss Army knife of audio:
* **In series with the signal (Coupling Cap):** Blocks DC bias between stages while letting AC music cross.
* **From signal to ground (Tone / Filter Cap):** Dumps treble (or radio interference) straight to ground while leaving bass intact!
* **From power rail to ground (Filter / Bypass Cap):** Acts as a local water reservoir keeping power rails smooth and hum-free.

### 3. Inductors (`L`) — "The Heavy Flywheel"
An inductor (a coil of wire) is the **exact opposite** of a capacitor! Picture a heavy metal water wheel in the pipe:
* Steady **DC** and slow **bass** spin the wheel easily (**passes DC & bass!**).
* Fast **treble** wiggles try to reverse the heavy wheel too quickly — the wheel fights back (**blocks treble!**):

$$X_L = 2\pi f L$$

Let's plug a real **`0.5 mH` (`0.0005 H`)** speaker voice-coil inductance into that formula:
```text
* At 0 Hz (DC):            X_L = 0.00 Ohm   (straight copper wire!)
* At 100 Hz (Bass):        X_L = 6.2832 x 100 x 0.0005    =  0.31 Ohm  (tiny!)
* At 1,000 Hz (Mids):      X_L = 6.2832 x 1,000 x 0.0005  =  3.14 Ohm  (starting to matter)
* At 10,000 Hz (Treble):   X_L = 6.2832 x 10,000 x 0.0005 = 31.42 Ohm  (4x larger than the 8 Ohm speaker!)
```
That's why woofers naturally fade out on super-high notes (and why tweeters take over above `2–3 kHz`)!

In audio, you meet inductors inside **electric guitar pickups** (`~3 H` coil), **speaker voice coils** (`~0.5 mH`), **speaker crossovers** (keeping treble out of the woofer), and **transformers**.

### 4. Diodes (`D`) — "The One-Way Spring Valve"
A diode lets current flow in **only one direction** — and only once the forward pressure pushes past its built-in spring threshold (**`~0.6 V`** for silicon `1N4148`, **`~0.3 V`** for germanium, **`~1.7 V`** for a red LED).
* **How to read a real diode in your hand:** The tiny painted band (stripe) marks the **Cathode (`−`, exit)**; the unstriped end is the **Anode (`+`, entrance)**. Current flows **from Anode toward the stripe** (just like the arrow in the schematic symbol!).
* **Why different diode materials sound totally different in guitar pedals:**
  * **Germanium (`~0.3 V`):** Soft, spongy, quiet vintage fuzz — clips early and gently!
  * **Silicon `1N4148` (`~0.6 V`):** Classic crisp Tube-Screamer / RAT overdrive!
  * **Red LED (`~1.7 V`):** Almost `3×` taller headroom — loud, open, punchy rock crunch (and you can literally see the LED glow brighter every time you strum hard!).
* In **power supplies**, diodes convert wall AC into steady DC.
* In **guitar pedals**, two opposite-facing diodes slice the tips off loud waves to create smooth overdrive or aggressive distortion!

### 5. Transistors (`Q`/`J`) & Op-Amps (`X`) — "The Musical Faucet"
Passive parts (`R`, `C`, `L`) can only **cut** or **reshape** a signal — they can never make it bigger. **Active parts** (transistors, tubes, and op-amp ICs) connect to a **DC power supply** (`+9 V`, `+12 V`, or `±15 V`) and use your tiny input audio signal to smoothly open and close a much larger faucet valve — sculpting a **giant, faithful copy** of your music using energy from the power supply!

Here is the plain-English family tree of the four active "faucets" you will meet across audio electronics:

| Active Part | SPICE Letter | Plain-English Personality | Best Everyday Audio Job |
| --- | --- | --- | --- |
| **NPN / PNP BJT** (`2N3904`, `TIP31`) | **`Q`** | Current-controlled valve (`I_C = β × I_B`); needs `~0.65 V` to crack open | Quiet mic preamps, vintage pedals, Class-AB speaker output stages |
| **JFET** (`2N5457`, `J201`) | **`J`** | Voltage-controlled garden hose; feather-light `1 MΩ+` Gate input; clips warmly like a tube | Electric guitar buffers, piezo pickups, warm amp-in-a-box pedals |
| **Op-Amp Chip** (`TL072`, `NE5532`) | **`X`** | 20+ matched transistors inside one tiny 8-pin chip; two resistors set exact gain (`1 + R_f/R_g`) | Clean mixers, EQ tone controls, headphone amps, distortion pedals |
| **Vacuum Tube** (`12AX7`, `EL34`) | **`X`** | Glowing glass heater-valve running on `150–400 V`; ultra-soft musical saturation | Classic guitar amps and lush vintage studio compressors |

For the full solid-state bridge from JFET square-law warmth and `1 MΩ+` buffers to the Fetzer Valve and Class A/AB power MOSFET stages, see [JFET & MOSFET Audio Circuits](jfet-mosfet-audio-circuits-junior-guide.md).

---

## Chapter 4: Your 4 SPICE X-Ray Scopes (`.OP`, `.AC`, `.TRAN`, `.FOUR`)

When audio engineers test a circuit in SPICE, they don't guess — they run **four complementary X-ray scans**, each answering one crystal-clear question:

![Your 4 SPICE X-Ray Scopes](../../figures/audio-handbook-four-analyses-plot.svg)

| SPICE Command | Real-World Bench Tool | Plain-English Question It Answers | Typical Audio Command |
| --- | --- | --- | --- |
| **`.OP`** | DC Digital Multimeter | *"Are all my DC bias voltages healthy and centered before any music arrives?"* | `.OP` |
| **`.AC`** | Audio Frequency Sweeper | *"Is my frequency response flat from `20 Hz` to `20 kHz`, or did I lose bass/treble?"* | `.AC DEC 25 20 20k` |
| **`.TRAN`** | Live Oscilloscope | *"What does the actual voltage wave look like over time? Does it clip?"* | `.TRAN 10u 10m 0 10u` |
| **`.FOUR`** | Spectrum / THD Analyzer | *"How much harmonic distortion (`THD%`) did my circuit add, and is it even (`H2`) or odd (`H3/H5`)?"* | `.FOUR 1k V(out)` |

Plus two superpower helper commands you will love:
* **`.MEAS`** — Automatically reads exact numbers off your simulation (`MAX`, `AVG`, `FIND ... AT=1k`) so you don't have to squint at tables!
* **`.STEP PARAM`** — Re-runs your whole circuit automatically for 3 or 5 different part values (like sweeping a capacitor or volume knob) in one shot!

<details>
<summary><strong>Plain-English Decoder: What Do All Those Numbers After `.AC` and `.TRAN` Mean? (click to expand)</strong></summary>

Beginners often copy `.TRAN 10u 10m 0 10u` like a magic spell without knowing why there are four numbers. Let's demystify EVERY single argument right now:

```text
1) .AC DEC 25 20 20k
       |   |  |  |
       |   |  |  +--> Stop frequency: 20,000 Hz (top of human hearing)
       |   |  +-----> Start frequency: 20 Hz (bottom of human hearing)
       |   +--------> 25 test points per decade (each x10 jump: 20->200, 200->2k, 2k->20k)
       +------------> DEC = logarithmic "decade" spacing (matches how ears hear octaves!)

2) .TRAN 10u 10m 0 10u
         |   |   |  |
         |   |   |  +--> MAX TIMESTEP (TMAX): NEVER take a step bigger than 10 us!
         |   |   |       (Crucial! Keeps 1 kHz waves smooth so .FOUR THD is accurate!)
         |   |   +-----> Start saving data at t = 0 seconds
         |   +---------> Total simulation time: 10 ms (= 10 full waves of a 1 kHz tone!)
         +-------------> Print / suggested step size: every 10 microseconds

3) .FOUR 1k V(out)
         |   |
         |   +--> Which wire to analyze for distortion
         +------> Fundamental frequency: 1 kHz (checks 1k, 2k, 3k, 4k... up to 9k!)
```

Think of these 4 commands like **taking your circuit for a 4-part doctor's checkup**: **`.OP`** checks its resting pulse before exercise, **`.AC`** gives it a low-to-high pitch hearing test, **`.TRAN`** watches its heartbeat live on a monitor, and **`.FOUR`** tests the blood sample for purity (harmonic distortion)!

</details>

---

## Chapter 5: Shaping Tone — High-Pass, Low-Pass & Bass/Treble RC Filters

Put **one resistor (`R`)** and **one capacitor (`C`)** together, and you have built an **RC Filter** — the foundation of every tone knob, bass-cut switch, crossover, and coupling network in audio!

Every single first-order RC filter obeys **one golden equation** for its **Cutoff Frequency (`f_c`)**:

$$f_c = \frac{1}{2\pi R C}$$

At the cutoff frequency $f_c$:
* The output voltage drops to **`70.7%`** of full strength (**`−3.01 dB`** — half power).
* Past $f_c$, the filter gently slopes down at **`−6 dB per octave`** (`−20 dB per decade`, meaning cutting/doubling frequency by `10×` cuts voltage by `10×`).

### Quick Mental Shortcut: Which Way Does It Filter?
Picture two water doors in a hallway:
* **Capacitor IN SERIES (`C` → `R` to ground) = HIGH-PASS FILTER:** Remember a capacitor's rubber sheet fights *slow* bass wiggles and breezes through *fast* treble! Putting `C` straight in the doorway blocks DC and deep bass while letting mids and treble walk right in!
  * *Audio rule of thumb:* For a coupling cap feeding a `10 kΩ` stage, pick $f_c \le 16\text{ Hz}$ (`1 µF` into `10 kΩ` → `15.9 Hz`) so even the deepest `20 Hz` bass passes untouched!
* **Capacitor TO GROUND (`R` → `C` to ground) = LOW-PASS FILTER:** Now the capacitor is a **trapdoor in the floor leading straight to Ground (`0 V`)!** Slow bass ignores the trapdoor and walks straight to the output, while fast treble slips right down the trapdoor into Ground! (This is literally how a **passive guitar tone knob** works!)

Let's plug EVERY capacitor value in Lab 2 into $f_c = \frac{1}{2\pi R C}$ step by step (with $2\pi = 6.2832$ and $R = 10,000\ \Omega$):

```text
1. High-Pass Cap = 10 nF (0.000000010 F):
   f_c = 1 / (6.2832 x 10,000 x 0.000000010) = 1 / 0.00062832 = 1,592 Hz!  (Cuts ALL bass & lower vocals!)

2. High-Pass Cap = 100 nF (0.000000100 F — 10x bigger):
   f_c = 1,592 Hz / 10 = 159.2 Hz!  (Still cuts deep bass guitar & kick drum!)

3. High-Pass Cap = 1 uF (0.000001000 F — 10x bigger again):
   f_c = 159.2 Hz / 10 = 15.92 Hz!  (Below 20 Hz human hearing — deep studio-flat bass!)

4. Low-Pass Tone Knob (R = 10,000 Ohm, C = 4.7 nF = 0.0000000047 F):
   f_c = 1 / (6.2832 x 10,000 x 0.0000000047) = 1 / 0.0002953 = 3,386 Hz (~3.39 kHz — smooth warm treble rolloff!)
```

### Lab 2 — Coupling Cap Bass-Loss Sweep (`.STEP`) & Passive Treble Tone Knob (`.AC`)

Watch what happens when a beginner accidentally picks a **`10 nF`** coupling cap instead of a **`1 µF`** cap into a `10 kΩ` preamp input, while also testing a **`3.4 kHz` Low-Pass Tone Knob**:

```spice
* Lab 2: High-Pass Coupling Cap Sweep (.STEP) & Low-Pass Tone Knob (.AC)
.PARAM ccoup=1u

VIN in 0 DC 0 AC 1

* 1. High-Pass Coupling Network (swept: 10n = thin AM radio, 100n = weak bass, 1u = full sub-bass!)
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

**What SPICE proves:**
* With **`10 nF`** ($f_c = 1,592\text{ Hz}$): `50 Hz` deep bass collapses to **`0.031 V` (`−30.1 dB`)** — completely gone!
* With **`100 nF`** ($f_c = 159\text{ Hz}$): `50 Hz` bass is still down at **`0.300 V` (`−10.5 dB`)** — thin and hollow!
* With **`1 µF`** ($f_c = 15.9\text{ Hz}$): `50 Hz` bass comes through at **`0.953 V` (`−0.42 dB`)** — full, warm, studio-flat!
* Meanwhile, the `10 kΩ + 4.7 nF` Low-Pass Tone Knob passes `100 Hz` cleanly at **`1.000 V`** while gently rolling `10 kHz` harsh fizz down to **`0.321 V` (`−9.87 dB`)**.

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 2) (click to expand)</strong></summary>

| SPICE Line(s) | Plain-English Translation |
| --- | --- |
| `.PARAM ccoup=1u` | Declares a variable knob named `ccoup` (default `1 µF`) so `.STEP` can swap three caps automatically! |
| `VIN in 0 DC 0 AC 1` | A **`1.000 V` AC** tone-sweep source (`0 V` DC). Using `AC 1` means `0.953 V` directly equals `95.3%`! |
| `C_HP in hp_out {ccoup}` & `R_HP hp_out 0 10k` | **High-Pass Filter:** Capacitor in series (`in` → `hp_out`) with `{ccoup}` plugged in from `.PARAM`, then a `10 kΩ` resistor from `hp_out` to Ground `0`. |
| `R_LP in lp_out 10k` & `C_LP lp_out 0 4.7n` | **Low-Pass Filter:** `10 kΩ` resistor in series (`in` → `lp_out`), then a `4.7 nF` trapdoor capacitor dumping fast treble from `lp_out` straight to Ground `0`. |
| `.STEP PARAM ccoup LIST 10n 100n 1u` | Runs the entire `.AC` sweep THREE times — once each for `10 nF`, `100 nF`, and `1 µF`! |
| `.AC DEC 25 20 20k` | Sweeps pitch from `20 Hz` to `20 kHz` at `25` points per decade. |
| `.MEAS AC hp_50hz FIND VM(hp_out) AT=50` *(etc.)* | Reads the exact AC Voltage Magnitude (`VM`) at `50 Hz`, `1 kHz`, `100 Hz`, and `10 kHz` so we see bass/treble retention in black and white! |

</details>

#### What If I Change a Part in Lab 2? (3 Everyday Tone Scenarios & What You Actually Hear)
1. **Healthy Sweet Spot (`C_HP = 1 µF`, `C_LP = 4.7 nF`):** Full, punchy sub-bass (`−0.4 dB` at `50 Hz`) with smooth vintage jazz warmth on top (`−9.9 dB` at `10 kHz`).
2. **Beginner Mistake — Grabbing `10 nF` (`103` ceramic disc) Instead of `1 µF` for `C_HP`:** All low-end punch vanishes (`−30 dB` at `50 Hz`) — your guitar or hi-fi suddenly sounds like **music playing through a tiny 1960s AM pocket radio!** *1-Step Fix:* Raise `C_HP` by `100×` to **`1 µF`** (or raise `R_HP` to `1 MΩ`!).
3. **Beginner Mistake — Putting a Huge `100 nF` Cap on the `10 kΩ` Low-Pass Tone Knob (`C_LP`):** Cutoff drops to **`159 Hz`** — vocals, snare drum, and guitar pick attack all dive down the trapdoor, sounding like **someone threw three thick winter blankets over your speaker!** *1-Step Fix:* Drop `C_LP` back to **`2.2 nF – 4.7 nF`** for natural treble control.

---

## Chapter 6: Impedance (`Z`) — Why Connecting Two Good Circuits Can Ruin Both!

Have you ever plugged a passive guitar straight into a cheap recording input and noticed it suddenly sounded **quiet, muffled, and lifeless** — even though both the guitar and the recorder worked fine separately?

Welcome to **Impedance (`Z`)** — simply **AC resistance** (combining `R`, `C`, and `L` at audio frequencies). Every output has an internal **Output Impedance ($Z_{\text{out}}$)**, and every input has an **Input Impedance ($Z_{\text{in}}$)**. When you plug Box A into Box B, their impedances silently form a **voltage divider**:

$$V_{\text{received}} = V_{\text{source}} \times \frac{Z_{\text{in}}}{Z_{\text{out}} + Z_{\text{in}}}$$

### The Golden Rule of Audio Connections: **The `10×` Bridging Rule**
To pass audio cleanly from one stage to the next without losing volume or treble, always make the receiving input **at least `10×` higher impedance** than the driving output:

$$Z_{\text{in}} \ge 10 \times Z_{\text{out}}$$

* **Good Match (Bridging):** A `100 Ω` op-amp output feeding a `10 kΩ` input (`100×` ratio) delivers **`99.0%`** of the signal!
* **Bad Match (Loading Down):** A `50 kΩ` high-Z pickup feeding a `10 kΩ` input throws away **`83.3%` (`−15.6 dB`)** of your signal right at the jack!
* **The Hero Circuit — The Unity Buffer (`Gain = 1×`):** It doesn't boost voltage at all — instead, it has a **huge `Z_in` (`≥ 1 MΩ`)** so it doesn't load down your guitar, and a **tiny `Z_out` (`< 100 Ω`)** so it can effortlessly drive long cables and low-impedance pedals!

#### Real-World Story: Why a `20-Foot` Guitar Cable Steals Your Treble (And How a Buffer Brings It Back!)
Every guitar cable acts like a tiny capacitor wired straight from your signal wire to Ground (`~30 pF` per foot → a `20-foot` cable has **`600 pF`** of hidden capacitance!). Now connect your guitar (`Z_out ≈ 50 kΩ` with volume rolled down slightly) straight into that `20-foot` cable. Look what your pickup + cable secretly built — a **Low-Pass Treble-Cutting Filter** (just like Chapter 5!):

```text
WITHOUT a Buffer (50 kOhm guitar -> 600 pF cable):
  f_c = 1 / (6.2832 x 50,000 Ohm x 0.000000000600 F)
      = 1 / 0.0001885 = 5,305 Hz (5.3 kHz!!) -> Bye-bye glassy sparkle & string shimmer!

WITH a 50 Ohm Unity Buffer right at the guitar / first pedal (50 Ohm -> 600 pF cable):
  f_c = 1 / (6.2832 x 50 Ohm x 0.000000000600 F)
      = 5,305,000 Hz (5.3 MHz!! — 1,000x higher!) -> 100% of your sparkle arrives intact!
```

That's why pro pedalboards put a tiny `1×` Unity Buffer right at the start of a long cable run!

### Lab 3 — Impedance Loading Disaster vs. Unity Buffer Rescue (`.AC`)

```spice
* Lab 3: High-Z Source (50 kOhm) Loading Disaster vs. Unity Buffer Rescue
.SUBCKT OPAMP_BUF INP INM OUT
RIN INP INM 10MEG
E1 INT 0 INP INM 100k
ROUT INT OUT 50
.ENDS

* High-Z source (e.g. passive pickup + volume pot = 50 kOhm Zout)
V_SRC src 0 DC 0 AC 1

* CASE A: Plugged directly into a 10 kOhm low-Z pedal input -> Disaster!
R_ZOUT_A src direct_out 50k
R_LOAD_A direct_out 0 10k

* CASE B: Same 50 kOhm source -> Unity Buffer (10 MOhm Zin, 50 Ohm Zout) -> 10 kOhm pedal!
R_ZOUT_B src buf_in 50k
XBUF buf_in buf_out buf_out OPAMP_BUF
R_LOAD_B buf_out 0 10k

.AC DEC 20 20 20k
.MEAS AC direct_1k FIND VM(direct_out) AT=1k
.MEAS AC buf_1k    FIND VM(buf_out)    AT=1k
.SAVE VM(direct_out) VM(buf_out)
.END
```

**What SPICE proves:**
* **Direct (`direct_1k`):** **`0.1667 V`** (**`−15.56 dB`** of your tone vanished before the circuit even started!).
* **Buffered (`buf_1k`):** **`1.000 V`** (**`0.00 dB`** — virtually 100% preserved, even though the buffer's voltage gain is only `1×`!).

#### Baby-Step Math Behind Lab 3's Rescue!
```text
CASE A (Direct connection: 50 kOhm pickup -> 10 kOhm pedal):
  Total resistance = 50 kOhm + 10 kOhm = 60 kOhm
  Fraction received = 10 kOhm / 60 kOhm = 0.1667  (ONLY 16.7% survives! 83.3% LOST!)
  In dB: 20 x log10(0.1667) = -15.56 dB!

CASE B (With Unity Buffer in between):
  Step 1 (Pickup -> Buffer input):
    Buffer has 10 MOhm (10,000 kOhm) internal Rin — and with 100,000x negative feedback,
    its effective input impedance looks like BILLIONS of ohms!
    Fraction reaching buf_in = 99.9999% (~1.000 V!)
  Step 2 (Buffer output -> 10 kOhm pedal):
    Buffer's 50 Ohm Rout divided by 100,000x feedback drops to 0.0005 Ohm!
    Fraction reaching 10 kOhm load = 10,000 / 10,000.0005 = 1.0000 V (100% preserved!)
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 3) (click to expand)</strong></summary>

| SPICE Line(s) | Plain-English Translation |
| --- | --- |
| `.SUBCKT OPAMP_BUF INP INM OUT` ... `.ENDS` | Defines a reusable mini-chip named **`OPAMP_BUF`** with 3 external pins: **`INP`** (`+` non-inverting input), **`INM`** (`−` inverting input), and **`OUT`** (output). |
| `RIN INP INM 10MEG` | Inside the op-amp: a gigantic `10 MΩ` input resistance between `+` and `−` so it never loads down your guitar. |
| `E1 INT 0 INP INM 100k` | **Voltage-Controlled Voltage Source (`E`)** — the magic engine of an op-amp! Reads `(V(INP) − V(INM))`, multiplies that tiny difference by **`100,000×` (`100k`)**, and outputs it on internal node `INT`. |
| `ROUT INT OUT 50` | Realistic `50 Ω` output resistance inside the op-amp chip between `INT` and `OUT`. |
| `V_SRC src 0 DC 0 AC 1` | `1.000 V` AC test guitar pickup signal. |
| `R_ZOUT_A src direct_out 50k` & `R_LOAD_A direct_out 0 10k` | **Case A (No Buffer):** `50 kΩ` pickup impedance feeding straight into the `10 kΩ` pedal input → loses `83.3%` immediately! |
| `R_ZOUT_B src buf_in 50k` | **Case B:** Exact same `50 kΩ` pickup impedance feeding wire `buf_in`. |
| `XBUF buf_in buf_out buf_out OPAMP_BUF` | Calls up one instance (`X`) of our `OPAMP_BUF` chip! Look closely at the 3 pins: `INP = buf_in`, **`INM = buf_out`**, **`OUT = buf_out`**! Wiring `OUT` straight back to `INM` tells the op-amp: *"Force `buf_out` to match `buf_in` to 0.001% — `1×` Unity Buffer!"* |
| `R_LOAD_B buf_out 0 10k` | Exact same `10 kΩ` pedal load — now receiving a spotless **`1.000 V`**! |
| `.MEAS AC direct_1k` & `buf_1k` | Measures exact `1 kHz` output voltage of Case A (`0.1667 V`) vs. Case B (`1.000 V`). |

</details>

---

## Chapter 7: DC Biasing — "The Elevator Analogy" & Single-Supply Audio

Here is the single biggest "Aha!" moment for beginners learning audio circuits:

**Audio is AC** — it swings both **positive (`+1 V`)** and **negative (`−1 V`)** around `0 V`.
**A `+9 V` battery (or `+12 V` wall adapter) is DC** — it only has voltages between **`0 V` and `+9 V`**. It is physically impossible for a transistor powered only by `0 V` and `+9 V` to output `−1 V`!

So how on earth does a `+9 V` guitar pedal amplify both halves of your guitar wave cleanly?

### The Elevator Analogy
Imagine a musician bouncing up and down by `±1` floor:
1. Outside the building (at the input jack), they bounce around **Floor `0` (`0 V`)**.
2. They pass through the **Input Coupling Capacitor (`C_in`)**, which puts them on an **elevator parked at Floor `+4.5` (`+4.5 V` DC Bias, `Vref`)**!
3. Inside the `+9 V` circuit, they bounce cleanly between **`+3.5 V` and `+5.5 V`** — plenty of room above `0 V` and below `+9 V`!
4. At the exit, the **Output Coupling Capacitor (`C_out`)** strips away the `+4.5 V` DC elevator so the signal steps cleanly back to **Floor `0` (`±1 V` around `0 V` DC)**!

### Lab 4 — Single-Supply `+9 V` Mid-Rail Biasing & AC Coupling (`.TRAN` + `.MEAS`)

```spice
* Lab 4: Single-Supply +9 V "DC Elevator" Biasing & AC Coupling
V_BAT vcc 0 DC 9
VIN in 0 SIN(0 1 1k)

* Create +4.5 V mid-rail bias ("the elevator") using two equal 10k resistors
R_TOP vcc mid 10k
R_BOT mid 0   10k

* Input coupling cap lifts the +/-1 V AC wave onto +4.5 V DC
C_IN in mid 2.2u

* Output coupling cap strips +4.5 V DC back off so output swings cleanly around 0 V!
C_OUT mid out 2.2u
R_LOAD out 0 10k

.TRAN 20u 10m 0 20u
.MEAS TRAN mid_avg AVG V(mid) FROM=5m TO=10m
.MEAS TRAN mid_max MAX V(mid) FROM=5m TO=10m
.MEAS TRAN mid_min MIN V(mid) FROM=5m TO=10m
.MEAS TRAN out_avg AVG V(out) FROM=5m TO=10m
.MEAS TRAN out_max MAX V(out) FROM=5m TO=10m
.SAVE V(in) V(mid) V(out)
.END
```

**What SPICE proves:**
* `V(mid)` sits centered at **`mid_avg = +4.50 V`** and swings cleanly between **`+3.50 V`** and **`+5.50 V`** (zero clipping against `0 V` or `+9 V`!).
* `V(out)` returns cleanly to **`out_avg ≈ 0.00 V`** DC with **`out_max ≈ +0.99 V`** AC! *(Bonus SPICE insight: notice `.TRAN` starts from `.OP`, so SPICE automatically pre-charges `C_IN` and `C_OUT` to `+4.50 V` at `t = 0` — no messy startup jump!)*

#### Slow-Motion Freeze-Frame: Riding the `+4.5 V` DC Elevator Pin-by-Pin!
Pause Lab 4 at three exact moments to see *how* `C_IN` and `C_OUT` lift the wave up to `+4.5 V` and gently set it back down on `0 V`:

```text
First, find the Elevator Floor (R_TOP = 10k, R_BOT = 10k across V_BAT = 9.00 V):
  V_elevator = 9.00 V x 10k / (10k + 10k) = 9.00 V x 0.50 = +4.50 V!
  Both capacitors silently hold 4.50 V of DC stored across their plates!

(a) Silence / Idle (V(in) = 0.00 V):
    in  =  0.00 V
    mid = +4.50 V  (parked safely halfway between 0 V floor and +9 V ceiling!)
    out =  0.00 V  (C_OUT subtracts 4.50 V -> 4.50 V - 4.50 V = 0.00 V!)

(b) Positive Wave Peak (V(in) = +1.00 V):
    in  = +1.00 V
    mid = +4.50 V + 1.00 V = +5.50 V!  (Still 3.50 V safely below the +9.00 V ceiling!)
    out = +5.50 V - 4.50 V = +1.00 V   (~+0.99 V after tiny 2.2 uF impedance at 1 kHz!)

(c) Negative Wave Valley (V(in) = -1.00 V):
    in  = -1.00 V
    mid = +4.50 V - 1.00 V = +3.50 V!  (Still 3.50 V safely ABOVE the 0.00 V floor — NEVER negative!)
    out = +3.50 V - 4.50 V = -1.00 V   (~-0.99 V clean negative swing restored at output!)
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 4) (click to expand)</strong></summary>

| SPICE Line(s) | Plain-English Translation |
| --- | --- |
| `V_BAT vcc 0 DC 9` | A standard `+9 V` guitar-pedal battery between `vcc` (`+`) and Ground `0` (`−`). |
| `VIN in 0 SIN(0 1 1k)` | `1 V` peak, `1 kHz` pure AC musical signal centered around `0 V`. |
| `R_TOP vcc mid 10k` & `R_BOT mid 0 10k` | Two equal `10 kΩ` resistors cutting `+9 V` cleanly in half to park wire `mid` at **`+4.50 V`**! |
| `C_IN in mid 2.2u` | Input coupling cap (`2.2 µF`) lifting the `±1 V` audio wave onto the `+4.50 V` elevator without letting `+4.50 V` leak backward into `VIN`. |
| `C_OUT mid out 2.2u` & `R_LOAD out 0 10k` | Output coupling cap (`2.2 µF`) stripping `+4.50 V` DC back off so `R_LOAD` (`10 kΩ`, the next pedal) receives pure `±1 V` centered at `0.00 V`! |
| `.TRAN 20u 10m 0 20u` | Virtual oscilloscope running for `10 ms` (`10` complete waves) at `20 µs` resolution. |
| `.MEAS TRAN mid_avg / mid_max / mid_min` | Measures the average (`+4.50 V`), top (`+5.50 V`), and bottom (`+3.50 V`) of wire `mid`. |
| `.MEAS TRAN out_avg / out_max` | Confirms wire `out` is centered cleanly at `0.00 V` DC with full `+0.99 V` AC peak! |

</details>

#### What If I Change a Part in Lab 4? (3 Everyday Bias Scenarios)
1. **Healthy Equal Divider (`R_TOP = 10k`, `R_BOT = 10k`):** Parked dead center at `+4.50 V` → you can swing up to nearly **`±4.5 V` (`9 Vpp`)** before ever bumping into `0 V` or `+9 V`!
2. **Beginner Mistake — Wrong Resistor (`R_TOP = 10k`, `R_BOT = 1k`):** Elevator parks way down on **Floor `+0.82 V`** (`9 × 1 / 11`). Quiet notes pass, then a `1.0 V` note tries to dip to `0.82 − 1.00 = −0.18 V`, slamming into the `0 V` floor and turning your clean guitar into **ugly one-sided farting distortion!** *1-Step Fix:* Make `R_TOP` and `R_BOT` equal!
3. **Beginner Mistake — Forgetting `C_OUT` (Wiring `mid` Straight to the Output Jack):** You send steady **`+4.50 V` DC** straight down your guitar cable into the next amp — creating a **giant "THUMP / POP!"** every time you stomp the footswitch, and potentially throwing off the next pedal's bias! *1-Step Fix:* Always keep `C_OUT` (`1–10 µF`) at the output!

---

## Chapter 8: Building Real Gain — Your First Transistor Preamp & Op-Amp Stage

Now that you know DC Biasing, Coupling Caps, and Impedance, you are ready to build a **real, working Class-A NPN Transistor Audio Preamp** — the classic circuit inside vintage Neve studio preamps, Fuzz/Boost pedals, and transistor radios!

### How a Common-Emitter NPN Transistor Preamp Works (5 Parts!)
1. **Voltage-Divider Bias (`R1`, `R2`):** Sets a rock-solid DC voltage at the transistor's **Base** (`~1.8 V`).
2. **Emitter Resistor (`R_E`):** The transistor's Base-Emitter diode drops `~0.65 V`, pinning the **Emitter** at `~1.15 V` — which locks the idle current at $I_E = 1.15\text{ V} / 1\text{ k}\Omega \approx 1.15\text{ mA}$ regardless of transistor manufacturing spread!
3. **Collector Resistor (`R_C = 4.7 kΩ`):** Drops $1.15\text{ mA} \times 4.7\text{ k}\Omega \approx 5.4\text{ V}$ from the `+12 V` rail, parking the **Collector** right in the sweet spot near **`+6.6 V`** (maximum clean headroom up and down!).
4. **Split Emitter Bypass (`R_E1 = 330 Ω`, `R_E2 = 680 Ω` bypassed by `C_E = 47 µF`):** At DC, both resistors (`1,010 Ω`) stabilize the bias; at AC audio frequencies, `C_E` shorts `R_E2` to ground, giving crisp, low-distortion voltage gain:

$$A_v \approx -\frac{R_C \parallel R_{\text{load}}}{R_{E1} + r_e} \approx -\frac{4.27\text{ k}\Omega}{330 + 22} \approx \mathbf{-12.1\times \ (+21.7\text{ dB})}$$

5. **Input & Output Coupling Caps (`C_IN`, `C_OUT`):** Keep all DC bias safely inside the stage!

### Lab 5 — Complete Single-Transistor Class-A Audio Preamp (All 4 SPICE Scopes!)

This single netlist runs **`.OP`**, **`.AC`**, **`.TRAN`**, and **`.FOUR`** on a real `QN3904` transistor preamp amplifying a **`20 mV`** microphone/guitar signal!

```spice
* Lab 5: Complete Single-Transistor Class-A Audio Preamp (.OP + .AC + .TRAN + .FOUR)
.MODEL QN3904 NPN(IS=1e-14 BF=200 VAF=100 CJE=4.5p CJC=3.5p TF=0.3n)

V_CC vcc 0 DC 12
VIN in 0 DC 0 AC 1 SIN(0 20m 1k)

* Input coupling & voltage-divider base bias
C_IN in base 2.2u
R1 vcc base 100k
R2 base 0   18k

* NPN transistor with collector load & split-emitter feedback (low distortion!)
Q1 col base emit QN3904
R_C vcc col 4.7k
R_E1 emit e_mid 330
R_E2 e_mid 0 680
C_E  e_mid 0 47u

* Output coupling into next stage (47 kOhm load)
C_OUT col out 2.2u
R_LOAD out 0 47k

.OP
.AC DEC 25 20 20k
.TRAN 10u 10m 0 10u
.FOUR 1k V(out)

.MEAS OP   vc_dc    AVG V(col)
.MEAS OP   ve_dc    AVG V(emit)
.MEAS AC   gain_1k  FIND VM(out) AT=1k
.MEAS AC   gain_40  FIND VM(out) AT=40
.MEAS TRAN out_pk   MAX V(out)   FROM=5m TO=10m
.SAVE V(col) V(emit) V(out)
.END
```

**What SPICE proves across all 4 scopes:**
* **`.OP` (DC Health):** `vc_dc` sits right at **`+6.92 V`** (near the center of the `+12 V` rail!) and `ve_dc` = **`+1.10 V`** (`1.09 mA` idle current).
* **`.AC` (Tone Flatness):** Midrange gain at `1 kHz` is **`11.98×` (`+21.6 dB`)**, and `40 Hz` bass stays strong at **`11.16×`** (`−0.61 dB`).
* **`.TRAN` (Scope):** Our tiny `20 mV` input grows cleanly to **`0.241 V` peak** (`out_pk`).
* **`.FOUR` (Purity):** Total Harmonic Distortion (`THD`) is just **`0.09%`** — clean studio hi-fi from a single `$0.05` transistor!

#### Slow-Motion Freeze-Frame: Follow ONE `20 mV` Note Pin-by-Pin Through Lab 5!
Let's trace EVERY single resistor, capacitor, and pin of our Lab 5 transistor preamp with ZERO skipped arithmetic steps!

```text
=== (a) SILENCE / IDLE (V(in) = 0.000 V — Checking DC Health!) ===
  1. Divider open-circuit V_TH = 12.0 V x 18k / (100k + 18k) = 216 / 118 = 1.831 V
     (Tiny 5.5 uA Base current drops 0.08 V across 100k||18k -> Base sits at V(base) = +1.75 V!)
  2. Emitter sits one silicon diode (~0.65 V) below Base:
     V(emit) = 1.75 V - 0.65 V = +1.10 V!  (Matches SPICE ve_dc = +1.10 V!)
  3. Total DC emitter resistance = R_E1 (330 Ohm) + R_E2 (680 Ohm) = 1,010 Ohm
  4. Idle Emitter Current I_E = 1.10 V / 1,010 Ohm = 1.089 mA (~1.09 mA!)
  5. Bypass junction e_mid = 1.089 mA x 680 Ohm = +0.740 V
     -> C_E (47 uF) charges to +0.740 V and holds e_mid ROCK-FROZEN during audio!
  6. Collector current I_C ~ 1.083 mA drops: 1.083 mA x 4.7 kOhm = 5.09 V across R_C
  7. Collector V(col) = 12.00 V - 5.09 V = +6.91 V (~+6.92 V! Matches SPICE vc_dc!)
  8. Output V(out) = 0.000 V! (C_OUT stores +6.92 V DC so R_LOAD sees 0 V!)

=== (b) POSITIVE WAVE PEAK (V(in) = +20.0 mV = +0.020 V!) ===
  1. C_IN pushes +20 mV onto Base: V(base) = 1.750 V + 0.020 V = +1.770 V
  2. At 1 kHz, C_E (47 uF) acts like a straight wire (X_C = 3.4 Ohm), bypassing R_E2 (680 Ohm)!
     So AC current ONLY faces R_E1 (330 Ohm) + internal r_e (25.8 mV / 1.09 mA = 23.7 Ohm) = 353.7 Ohm!
  3. Extra AC current: Delta_I = +20.0 mV / 353.7 Ohm = +0.0565 mA (+56.5 uA MORE!)
     New current: 1.089 mA + 0.0565 mA = 1.146 mA
  4. Emitter voltage: V(emit) = 0.740 V (frozen e_mid) + (1.146 mA x 330 Ohm) = 0.740 + 0.378 = +1.118 V
  5. AC Collector load = R_C || R_LOAD = (4.7k x 47k) / (4.7k + 47k) = 4,273 Ohm
  6. Extra current pulls Collector DOWN by: -(0.0565 mA x 4,273 Ohm) = -0.241 V (-241 mV!)
     New Collector voltage: V(col) = 6.920 V - 0.241 V = +6.679 V!
  7. Output after C_OUT: V(out) = 6.679 V - 6.920 V = -0.241 V! (12.0x taller & inverted!)

=== (c) NEGATIVE WAVE VALLEY (V(in) = -20.0 mV = -0.020 V!) ===
  1. Base dips to: V(base) = 1.750 V - 0.020 V = +1.730 V
  2. Current drops by -0.0565 mA -> 1.089 - 0.0565 = 1.033 mA
  3. Emitter dips to: 0.740 V + (1.033 mA x 330 Ohm) = +1.081 V
  4. LESS current through R_C means LESS drop, so Collector RISES by +0.241 V:
     V(col) = 6.920 V + 0.241 V = +7.161 V!
  5. Output after C_OUT: V(out) = +0.241 V! (Matches SPICE out_pk = 0.241 V to the millivolt!)
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 5) (click to expand)</strong></summary>

| SPICE Line(s) | Plain-English Translation |
| --- | --- |
| `.MODEL QN3904 NPN(IS=1e-14 BF=200 VAF=100 CJE=4.5p CJC=3.5p TF=0.3n)` | Defines a realistic `2N3904` NPN silicon transistor (`BF=200` current gain, `VAF=100` Early voltage, tiny picofarad high-frequency junction capacitances). Notice the name starts with letter **`Q`** (`2N3904` starting with a digit would fail!). |
| `V_CC vcc 0 DC 12` | Steady `+12 V` DC power supply. |
| `VIN in 0 DC 0 AC 1 SIN(0 20m 1k)` | Dual-purpose audio test source! `.AC` uses **`AC 1`** (so `VM(out)` directly reads exact voltage gain like `11.98×`!), while `.TRAN` uses **`SIN(0 20m 1k)`** (a real `20 mV` peak guitar/mic note!). |
| `C_IN in base 2.2u`, `R1 vcc base 100k`, `R2 base 0 18k` | Input coupling cap (`2.2 µF`) + voltage-divider bias parking Base cleanly at `+1.75 V`. |
| `Q1 col base emit QN3904` | The NPN transistor itself — pins ALWAYS in order **`Collector Base Emitter`**! |
| `R_C vcc col 4.7k` | Collector load resistor turning Collector current changes into big output voltage swings. |
| `R_E1 emit e_mid 330`, `R_E2 e_mid 0 680`, `C_E e_mid 0 47u` | **Split-Emitter Trick:** Both resistors (`1,010 Ω`) stabilize DC bias; `C_E` (`47 µF`) bypasses `680 Ω` for AC audio while leaving `330 Ω` in place to lock gain at `12×` and keep distortion below `0.1%`! |
| `C_OUT col out 2.2u` & `R_LOAD out 0 47k` | Output coupling cap stripping `+6.92 V` DC off before feeding the `47 kΩ` next stage. |
| `.OP`, `.AC`, `.TRAN`, `.FOUR 1k V(out)` | Runs ALL FOUR SPICE X-ray scopes in one single pass! |
| `.MEAS OP/AC/TRAN ...` | Automatically prints our 5 key health numbers (`vc_dc`, `ve_dc`, `gain_1k`, `gain_40`, `out_pk`). |

</details>

#### What If I Change a Part in Lab 5? (3 Quick Preamp Swaps)
1. **Healthy Sweet Spot (`R_E1 = 330 Ω`, `R_E2 = 680 Ω`, `C_E = 47 µF`):** Clean `+21.6 dB` (`12×`) studio gain, `0.09%` THD, deep `40 Hz` bass!
2. **Delete `C_E` Completely:** Now all `1,010 Ω` stays active for audio → gain drops from `12×` down to `4,273 / (1,010 + 23.7) = 4.1×` (`+12 dB`, quiet but ultra-clean `0.01%` THD!).
3. **Move `C_E` Straight onto Pin `emit` (Bypassing `R_E1` Too!):** Gain rockets up to `4,273 / 23.7 ≈ 180×`, turning our gentle `20 mV` note into **giant `> 10%` THD gritty fuzz** (see our dedicated [Transistor Preamps Guide](transistor-preamp-junior-guide.md) for the full deep dive!).

> **Compare with an Op-Amp:** Want even higher input impedance (`MΩ`), exact resistor-ratio gain (`1 + R_f/R_g`), and `< 0.001%` THD? Swap those 8 discrete parts for one `$0.60` `TL072` or `NE5532` op-amp chip — see our dedicated [Op-Amps & Active Filters Guide](opamp-audio-junior-guide.md)!

---

## Chapter 9: Turning Clean Gain Into Musical Overdrive (and Reading Harmonics)

In hi-fi, you stop before the wave ever bends. In **guitar pedals, tube amps, and warm analog tape**, gently bending the wave peaks is how we create rich, singing **overdrive**!

When you feed a pure `1 kHz` sine wave into a nonlinear circuit (like antiparallel diodes or an overdriven transistor/tube), the bent wave is mathematically equal to your original `1 kHz` note **plus new higher-frequency multiples called Harmonics**:
* **`H1` (`1 kHz`):** Your original note (**Fundamental**).
* **`H2` (`2 kHz`, one octave up — Even):** Sounds **warm, lush, vocal, and thick** (created by *asymmetric* clipping where top and bottom halves bend differently).
* **`H3` (`3 kHz`, octave + fifth — Odd):** Classic **rock crunch** (created by *symmetric* soft clipping).
* **`H5, H7, H9` (High Odd):** **Bite, buzz, and fizz** (created by sharp flat-topped hard clipping).

**THD (Total Harmonic Distortion)** combines all those added overtones into one percentage:
* **`< 0.1%` THD:** Crystal-clear hi-fi (inaudible distortion).
* **`1% – 5%` THD:** Subtle analog "warmth" / edge of breakup.
* **`15% – 40%+` THD:** Full guitar overdrive and rock crunch!

### Lab 6 — Twisting the Drive Knob: Clean → Warm Overdrive → Heavy Crunch (`.STEP` + `.FOUR`)

Sweep the **Drive potentiometer (`r_drive`)** from **`5 kΩ`** (`6×` clean boost) → **`25 kΩ`** (`26×` blues breakup) → **`100 kΩ`** (`101×` full rock saturation) on a classic Tube-Screamer-style soft diode feedback clipper:

```spice
* Lab 6: Dynamic Drive Sweep — Clean (5k) -> Warm OD (25k) -> Heavy Crunch (100k)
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

**What SPICE proves:**
* **`r_drive = 5 kΩ` (`6×` clean boost):** Output reaches **`0.239 V`** — well below the diode knee, staying sparkling clean at **`THD = 0.11%`**!
* **`r_drive = 25 kΩ` (`26×` medium drive):** Diodes gently round off the wave peaks at **`0.454 V`** → **`THD = 20.0%`** (warm blues overdrive!).
* **`r_drive = 100 kΩ` (`101×` full drive):** Diodes clamp smoothly at **`0.473 V`** → **`THD = 30.4%`** (full singing rock saturation!).

#### Kitchen-Table Story + Baby-Step Math Behind Lab 6 ("The Soft Cushion vs. The Brick Wall")
Picture a bouncy rubber ball (`40 mV` guitar note) bouncing up and down inside a non-inverting op-amp whose normal gain is **`1 + r_drive / 1 kΩ`**. Two opposite-facing silicon diodes (`D1`, `D2`) sit right across the feedback resistor `R_F` — like **soft foam cushions hung roughly `0.45 V` above and below the feedback node**:

```text
1. Drive Knob at 5 kOhm (Clean Boost):
   Linear Gain = 1 + (5,000 / 1,000) = 6x!
   Expected peak = 0.040 V x 6 = 0.240 V (and voltage across D1/D2 = 0.240 - 0.040 = 0.200 V).
   Silicon diodes barely wake up below ~0.40 V -> D1 & D2 stay ASLEEP!
   Result: Spotless 0.239 V sine wave, THD = 0.11% (sparkling clean!)

2. Drive Knob at 25 kOhm (Warm Blues Overdrive):
   Linear Gain TRIES to be = 1 + (25,000 / 1,000) = 26x -> tries to swing to 1.040 V!
   Once (V(out) - V(fb)) climbs past ~0.41 V, D1 (on positive waves) and D2 (on negative waves)
   smoothly turn ON and short around R_F — collapsing gain smoothly from 26x down to 1x at the tips!
   Result: Softly rounded 0.454 V peaks, THD = 20.0% (creamy Tube-Screamer warmth!)

3. Drive Knob at 100 kOhm (Full Rock Crunch):
   Linear Gain TRIES to be = 1 + (100,000 / 1,000) = 101x -> tries to swing to 4.040 V!
   Diodes clamp much earlier in the cycle around 0.473 V -> THD climbs to 30.4%!
```

*(Bonus secret! Notice WHY feedback diodes sound warmer than diodes slammed straight to ground: even when `D1/D2` conduct completely, the op-amp's gain never drops below **`1×`** — so a tiny layer of your clean guitar pick attack ALWAYS mixes gently right underneath the overdrive!)*

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 6) (click to expand)</strong></summary>

| SPICE Line(s) | Plain-English Translation |
| --- | --- |
| `.SUBCKT OPAMP_OD INP INM OUT` ... `.ENDS` | Our trusty clean op-amp building block (`10 MΩ` input, `100,000×` open-loop gain, `50 Ω` output). |
| `.MODEL D1N4148 D(IS=2.52n N=1.752 RS=0.568)` | Real-world **`1N4148`** silicon switching diode — the exact `$0.02` glass diode soldered inside millions of classic overdrive pedals! (`IS` = reverse leakage, `N` = curve smoothness, `RS` = tiny internal resistance). |
| `.PARAM r_drive=5k` | Creates our virtual **Drive knob** starting at `5 kΩ`. |
| `VIN in 0 SIN(0 40m 1k)` | `40 mV` peak, `1 kHz` electric guitar note. |
| `XOD in fb out OPAMP_OD` | Wires the op-amp with `+` input on `in`, `−` feedback pin on `fb`, and output on `out`. |
| `R_F out fb {r_drive}` & `R_G fb 0 1k` | The feedback divider setting linear voltage gain = `1 + R_F / R_G` (`6×`, `26×`, `101×`). |
| `D1 out fb D1N4148` & `D2 fb out D1N4148` | **Antiparallel soft-clipping diodes!** Notice the node order flips (`out fb` vs. `fb out`) — `D1` catches the **positive** wave crests and `D2` catches the **negative** wave valleys! |
| `R_L out 0 100k` | Standard `100 kΩ` next-stage / volume-pot load. |
| `.STEP PARAM r_drive LIST 5k 25k 100k` | Twists the Drive knob to 3 settings automatically and runs `.TRAN` + `.FOUR` on each one! |

</details>

#### What If I Change a Part in Lab 6? (3 Classic Guitar-Pedal Mods!)
1. **Symmetric Soft Clip (`D1` + `D2` both `1N4148`):** Top and bottom clip identically → rich odd **`H3`** rock crunch (classic Ibanez Tube Screamer).
2. **Asymmetric Tube-Warmth Mod (Add a 2nd diode `D1B` in series with `D1`!):** Now positive peaks clip at `~0.9 V` while negative peaks clip at `~0.45 V`! That uneven clipping injects warm, vocal even **`H2`** harmonics (classic Boss SD-1 / tube-amp sweetness!).
3. **Swap `1N4148` Silicon Diodes for Red LEDs (`~1.7 V` forward threshold):** Headroom triples (`0.47 V` → `~1.7 V`), creating louder, punchier, open Marshall-amp crunch! (Explore all of these live in our [Guitar Pedals & Clipping Guide](guitar-pedals-clipping-junior-guide.md)!)

---

## Chapter 10: Powering Audio Circuits & Driving Real `8 Ω` Speakers

Here is a surprise that trips up almost every first-time builder:

You build an awesome preamp that outputs a huge **`5 V` peak** clean sine wave. You connect an **`8 Ω` bookshelf speaker** directly to the preamp output, expecting loud music... **and you hear almost NOTHING!**

Why? Remember Chapter 6's Impedance Divider! Your preamp has an output resistance around **`1 kΩ`** (designed to deliver `~1 mA`), while an `8 Ω` speaker wants **`625 mA` (`0.625 A`)** at `5 V`! Connecting `1 kΩ` to `8 Ω` leaves only $\frac{8}{1008} = \mathbf{0.8\%}$ of your voltage!

### The Solution: A Class-AB Push-Pull Power Stage (Current Amplifier)
To drive a real speaker without wasting huge heat, audio power amps use **two complementary emitter-follower transistors working as a tag-team**:
* The **NPN transistor (`Q_NPN`)** pushes current **into** the speaker on the positive half of the wave.
* The **PNP transistor (`Q_PNP`)** pulls current **out of** the speaker on the negative half of the wave.
* **Two silicon bias diodes (`D1`, `D2`)** hold the two transistors *barely cracked open* (`~15–30 mA` idle current) right at `0 V`, completely erasing the ugly **`±0.7 V` Class-B "crossover notch"**!

### Power Supply & Electrical Safety Basics
* **Audio Power Rails:** Small pedals run safely on a **`+9 V` battery** or isolated `9 V` wall wart. Desktop speaker amps run on **`±12 V` to `±35 V` DC** (from a step-down transformer + bridge rectifier + big `4,700–10,000 µF` filter capacitors, or a certified isolated switching PSU).
* **Safety Rule:** Never connect an audio circuit directly to un-isolated `120 V / 230 V` wall mains, and **never** lift the 3rd safety-earth prong on a grounded wall plug!

### Lab 7 — Preamp vs. Class-AB Push-Pull Stage Driving an `8 Ω` Speaker (`.TRAN`)

```spice
* Lab 7: Why Speakers Need a Power Stage — 1 kOhm Preamp vs. Class-AB Push-Pull into 8 Ohms
.MODEL QPWR_N NPN(IS=1e-13 BF=100 VAF=80 RB=1 RC=0.2 RE=0.1)
.MODEL QPWR_P PNP(IS=1e-13 BF=100 VAF=80 RB=1 RC=0.2 RE=0.1)
.MODEL D1N4148 D(IS=2.52n N=1.752 RS=0.568)

V_POS vpos 0 DC 12
V_NEG vneg 0 DC -12
VIN src 0 SIN(0 5 1k)

* CASE A: Preamp (1 kOhm Zout) tries to drive an 8 Ohm speaker directly -> Collapse!
R_PRE src direct_spk 1k
R_SPK_A direct_spk 0 8

* CASE B: Complementary Class-AB Push-Pull Output Stage (2 bias diodes + 0.33 Ohm ballast)
R_BP vpos b_top 1k
D_B1 b_top src D1N4148
D_B2 src b_bot D1N4148
R_BN b_bot vneg 1k

Q_N vpos b_top e_n QPWR_N
Q_P vneg b_bot e_p QPWR_P
R_EN e_n ab_spk 0.33
R_EP e_p ab_spk 0.33
R_SPK_B ab_spk 0 8

.TRAN 10u 6m 0 10u
.MEAS TRAN direct_pk MAX V(direct_spk) FROM=3m TO=6m
.MEAS TRAN ab_pk     MAX V(ab_spk)     FROM=3m TO=6m
.FOUR 1k V(ab_spk)
.SAVE V(direct_spk) V(ab_spk)
.END
```

**What SPICE proves:**
* **Direct from Preamp (`direct_pk`):** **`0.0397 V`** (`0.0001 W` — practically dead silent!).
* **Through Class-AB Stage (`ab_pk`):** **`4.58 V` peak** (**`1.31 W` RMS** clean power into `8 Ω`, with **`THD = 0.22%`**!).

#### Slow-Motion Freeze-Frame: Follow ONE `5.0 V` Wave Into a Real `8 Ω` Speaker (Lab 7)!
Picture **two strong movers (`Q_N` and `Q_P`) holding opposite ends of a heavy speaker cone rope**, while two little bias diodes (`D_B1`, `D_B2`) keep the slack pulled tight so there's zero "clunk" when they trade shifts at `0 V`:

```text
First — WHY did Case A (Preamp straight into 8 Ohm speaker) collapse to 0.0397 V?
  Divider math:  V(direct_spk) = 5.00 V x 8 Ohm / (1,000 Ohm + 8 Ohm)
                               = 40 / 1,008 = 0.0397 V!!  (99.2% LOST inside the preamp!)

Now watch Case B (Class-AB Push-Pull Stage) at 3 frozen moments:

=== (a) SILENCE / IDLE (V(src) = 0.00 V) ===
  * R_BP pulls top diode D_B1 up to ~+0.65 V -> b_top sits at +0.65 V (barely cracking Q_N ON!)
  * R_BN pulls bottom diode D_B2 down to ~-0.65 V -> b_bot sits at -0.65 V (barely cracking Q_P ON!)
  * Because Q_N (+0.65 V drop) and Q_P (-0.65 V drop) balance each other perfectly:
    Speaker wire ab_spk sits dead silent at 0.000 V! (Zero DC flowing through your speaker!)

=== (b) POSITIVE WAVE PEAK (V(src) = +5.00 V) ===
  * b_top rises to ~+5.65 V; Q_N turns strongly ON while Q_P gently rests OFF!
  * Q_N's Emitter follows ~0.7 V below b_top, minus a tiny drop across R_EN (0.33 Ohm) & base drive:
    V(ab_spk) = +4.58 V!
  * Speaker current pushed by Q_N:  I_spk = +4.58 V / 8 Ohm = +0.573 A (+573 mA!)
    (Look at Q_N's Base: it only needed 573 mA / 100 = 5.7 mA from the driver — 100x current boost!)

=== (c) NEGATIVE WAVE VALLEY (V(src) = -5.00 V) ===
  * b_bot drops to ~-5.65 V; Q_P turns strongly ON while Q_N rests OFF!
  * Q_P pulls -573 mA OUT of the 8 Ohm speaker -> V(ab_spk) = -4.58 V!

=== EXACT SPEAKER POWER (Baby-Step Math!) ===
  Step 1: Convert 4.58 V peak to RMS:  V_rms = 4.58 V x 0.7071 = 3.239 Vrms
  Step 2: Square it and divide by 8:   P = (3.239 x 3.239) / 8 = 10.49 / 8 = 1.31 Watts RMS!
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 7) (click to expand)</strong></summary>

| SPICE Line(s) | Plain-English Translation |
| --- | --- |
| `.MODEL QPWR_N NPN(...)` & `.MODEL QPWR_P PNP(...)` | Matched **power transistor pair** (`BF=100`, sturdy low internal resistances `RC=0.2`, `RE=0.1` so they can handle amps of speaker current without collapsing!). |
| `V_POS vpos 0 DC 12` & `V_NEG vneg 0 DC -12` | **Dual split power supply (`±12 V`)!** Having both `+12 V` and `−12 V` lets the speaker sit right at `0.00 V` DC without needing a giant output coupling capacitor! |
| `VIN src 0 SIN(0 5 1k)` | `5 V` peak, `1 kHz` audio wave coming out of our preamp/driver. |
| `R_PRE src direct_spk 1k` & `R_SPK_A direct_spk 0 8` | **Case A:** Pretends our `1 kΩ` preamp tries to drive an `8 Ω` speaker directly → collapses to `0.0397 V`! |
| `R_BP vpos b_top 1k`, `D_B1 b_top src`, `D_B2 src b_bot`, `R_BN b_bot vneg 1k` | **The 2-Diode Class-AB Bias Ladder!** Holds `b_top` exactly `+0.65 V` above `src` and `b_bot` exactly `−0.65 V` below `src`, pre-canceling the transistors' `±0.65 V` turn-on dead zones! |
| `Q_N vpos b_top e_n QPWR_N` & `Q_P vneg b_bot e_p QPWR_P` | Our complementary tag-team movers: `Q_N` pushes current from `+12 V` into `e_n`; `Q_P` pulls current from `e_p` down to `−12 V`! |
| `R_EN e_n ab_spk 0.33` & `R_EP e_p ab_spk 0.33` | Tiny **`0.33 Ω` emitter ballast resistors**! In real hardware, these prevent hot transistors from hogging runaway current and melting (**thermal runaway protection**). |
| `R_SPK_B ab_spk 0 8` | Our `8 Ω` bookshelf speaker connected cleanly between `ab_spk` and Ground `0`! |

</details>

#### What If I Change a Part in Lab 7? (3 Real-World Power Amp Lessons!)
1. **Healthy Class-AB (`D_B1` + `D_B2` + `0.33 Ω` ballast):** Clean `4.58 Vpk` (`1.31 W`), crisp `0.22%` THD, runs cool at idle!
2. **Delete Both Bias Diodes (`b_top` and `b_bot` tied straight to `src` — Pure Class-B!):** Neither transistor wakes up until `src` passes `±0.65 V`! Every time the wave crosses `0 V`, the speaker goes dead flat for a split second — creating **nasty, raspy, grating "crossover buzz"** that gets WORSE as you turn the volume DOWN! *1-Step Fix:* Always include the 2 bias diodes (or a `V_BE` multiplier)!
3. **Skip the Heatsinks or `0.33 Ω` Ballast Resistors on Real Hardware:** As `Q_N` warms up, its turn-on voltage drops slightly, drawing *even more* idle current, making it *even hotter* — a runaway snowball that destroys the transistors in seconds! *1-Step Fix:* Keep `0.22–0.47 Ω` ballast resistors and bolt the bias diodes onto the same heatsink as `Q_N`/`Q_P` so they cool down together!

---

## Chapter 11: Putting It All Together — A Complete 4-Stage Audio System in SPICE!

Now let's combine **everything you learned in Chapters 1–10** into **one real, working 4-stage audio amplifier** driving a **physically realistic `8 Ω` resonant speaker model** (not just a fake `8 Ω` resistor — complete with `6.8 Ω` DC voice-coil wire, `0.5 mH` voice-coil inductance, and a real **`65 Hz` mechanical cone resonance**!):

1. **Source:** `50 mV` peak guitar/line signal with `10 kΩ` output impedance.
2. **Stage 1 (Unity Buffer):** `10 MΩ` input impedance protects our source from loading.
3. **Stage 2 (Active `+20 dB` Preamp + Bandwidth Shaping):** Non-inverting `10×` amp with a `16 Hz` bass coupling cap and `20 kHz` RF filter.
4. **Stage 3 (Driver Gain Stage):** Another clean `10×` (`+20 dB`) stage raising `50 mV` → `5.0 V` peak (`+40 dB` total system gain!).
5. **Stage 4 (Class-AB Power Output Stage):** Pushes up to `~0.6 A` peak into our **Real Resonant `8 Ω` Speaker Model**!

### Lab 8 — Complete End-to-End 4-Stage Audio Chain (`.AC` + `.TRAN` + `.FOUR`)

```spice
* Lab 8: Complete 4-Stage Audio Chain (Source -> Buffer -> Preamp -> Driver -> Class-AB -> 8-Ohm Speaker)
.SUBCKT OPAMP_AUDIO INP INM OUT
RIN INP INM 10MEG
E1 INT 0 INP INM 100k
ROUT INT OUT 50
.ENDS

.MODEL QPWR_N NPN(IS=1e-13 BF=100 VAF=80 RB=1 RC=0.2 RE=0.1)
.MODEL QPWR_P PNP(IS=1e-13 BF=100 VAF=80 RB=1 RC=0.2 RE=0.1)
.MODEL D1N4148 D(IS=2.52n N=1.752 RS=0.568)

V_POS vpos 0 DC 15
V_NEG vneg 0 DC -15

* 50 mV guitar/line source with 10 kOhm source impedance
V_SIG sig_raw 0 DC 0 AC 50m SIN(0 50m 1k)
R_SRC sig_raw in_jack 10k

* STAGE 1: High-Z Unity Buffer (prevents loading!)
XBUF in_jack s1_buf s1_buf OPAMP_AUDIO

* STAGE 2: Active +20 dB (10x) Preamp with 16 Hz HPF & 22 kHz LPF
C_HP s1_buf s2_in 1u
R_HP s2_in 0 10k
XPRE s2_in s2_fb s2_out OPAMP_AUDIO
R_F2 s2_out s2_fb 9k
R_G2 s2_fb 0 1k
R_LP s2_out s3_in 1k
C_LP s3_in 0 7.2n

* STAGE 3: +20 dB (10x) Driver Stage (Total voltage gain = 100x = +40 dB -> 5 Vpk!)
XDRV s3_in s3_fb s3_drv OPAMP_AUDIO
R_F3 s3_drv s3_fb 9k
R_G3 s3_fb 0 1k

* STAGE 4: Class-AB Push-Pull Power Amp Stage
R_BP vpos b_top 1k
D_B1 b_top s3_drv D1N4148
D_B2 s3_drv b_bot D1N4148
R_BN b_bot vneg 1k
Q_N vpos b_top e_n QPWR_N
Q_P vneg b_bot e_p QPWR_P
R_EN e_n spk 0.33
R_EP e_p spk 0.33

* REALISTIC 8-OHM SPEAKER MODEL (Re=6.8 Ohm, Le=0.5 mH, Mechanical Resonance ~65 Hz)
R_VOICE spk n_le 6.8
L_VOICE n_le n_res 0.5m
R_MECH  n_res 0 28
L_MECH  n_res 0 15m
C_MECH  n_res 0 400u

.AC DEC 25 20 20k
.TRAN 10u 6m 0 10u
.FOUR 1k V(spk)

.MEAS AC   s1_1k   FIND VM(s1_buf) AT=1k
.MEAS AC   s2_1k   FIND VM(s2_out) AT=1k
.MEAS AC   spk_1k  FIND VM(spk)    AT=1k
.MEAS AC   spk_50  FIND VM(spk)    AT=50
.MEAS TRAN spk_pk  MAX  V(spk)     FROM=3m TO=6m
.SAVE V(s1_buf) V(s2_out) V(spk)
.END
```

**Trace your `50 mV` signal across all 4 stages in the SPICE output:**
* **After Stage 1 (Buffer):** `s1_1k` = **`0.0500 V`** (`1×` — zero loading loss!).
* **After Stage 2 (Preamp):** `s2_1k` = **`0.500 V`** (`10×` / `+20 dB`).
* **At the `8 Ω` Speaker (`spk_1k` & `spk_pk`):** **`4.67 V`** AC (`4.58 V` peak transient, **`1.31 W` RMS** clean audio into our real resonant speaker with **`THD = 0.09%`**, and `50 Hz` deep bass rock-solid at **`4.62 V`**!).

#### Complete Stage-by-Stage Voltage Journey Scorecard (From `50 mV` Whisper to `1.31 W` Speaker!)

Look at every single handoff along our 4-stage relay race — ZERO mysteries left:

| Stage & Wire Name | Exact Voltage at `1 kHz` | Stage Gain (`×` / `dB`) | Why This Stage Exists! |
| --- | --- | --- | --- |
| **Raw Source (`sig_raw`)** | `0.0500 V` (`50 mV`) | — | Delicate guitar/line signal behind `10 kΩ` impedance |
| **Stage 1 Buffer (`s1_buf`)** | **`0.0500 V`** | `1.00×` (`0.0 dB`) | Protects `10 kΩ` source from loading (no tone/volume lost!) |
| **Stage 2 Preamp (`s2_out`)** | **`0.500 V`** | `10.0×` (`+20 dB`) | `1 + 9k/1k = 10×` clean gain + `15.9 Hz` HPF (`1u+10k`) + `22.1 kHz` LPF (`1k+7.2n`) |
| **Stage 3 Driver (`s3_drv`)** | **`5.00 V`** | `10.0×` (`+20 dB`) | Second `1 + 9k/1k = 10×` stage (`10 × 10 = 100×` = `+40 dB` total!) |
| **Stage 4 Power Amp (`spk`)** | **`4.58 Vpk` (`4.67 V` AC)** | `~0.92×` (`−0.7 dB`) | Trades `8%` voltage for **`100×` CURRENT muscle** (`~0.6 A`) to drive real `8 Ω` speaker! |

#### Wait — What Are Those 5 Parts Inside the "Realistic `8 Ω` Speaker Model"?
A real speaker is NOT a boring resistor — it is a **copper electromagnet glued to a springy paper cone!** SPICE models all three physical behaviors with 5 simple parts:
1. **`R_VOICE = 6.8 Ω`:** The real DC electrical resistance of the thin copper wire wound around the voice coil (measure any "8 Ω" speaker with a DC multimeter and you'll read `~6.5–7 Ω`, never `8.0 Ω`!).
2. **`L_VOICE = 0.5 mH`:** The voice coil's magnetic inductance — its reactance rises with treble (`3.1 Ω` at `1 kHz`, `31 Ω` at `10 kHz`).
3. **`R_MECH (28 Ω) || L_MECH (15 mH) || C_MECH (400 µF)`:** The paper cone + rubber surround bouncing like a mass on a trampoline! Where `L_MECH` and `C_MECH` resonate together:
   ```text
   Cone Resonance f_0 = 1 / (2 x pi x sqrt(0.015 H x 0.000400 F))
                      = 1 / (6.2832 x sqrt(0.000006))
                      = 1 / (6.2832 x 0.002449) = 64.97 Hz (~65 Hz!)
   ```
   Right at `65 Hz`, the speaker cone loves to bounce, causing speaker impedance to spike up near `~35 Ω` — and because our Class-AB amp has low output impedance, `50 Hz` bass stays rock-solid (`4.62 V` vs. `4.67 V` at `1 kHz` — less than `0.1 dB` difference!).

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 8) (click to expand)</strong></summary>

| SPICE Line(s) | Plain-English Translation |
| --- | --- |
| `V_POS vpos 0 DC 15` & `V_NEG vneg 0 DC -15` | Clean dual `±15 V` audio power supply (plenty of headroom above `±5 V` output!). |
| `V_SIG sig_raw 0 DC 0 AC 50m SIN(0 50m 1k)` & `R_SRC ... 10k` | Realistic `50 mV` peak source with `10 kΩ` internal source resistance (`AC 50m` matches `50m` transient amplitude!). |
| `XBUF in_jack s1_buf s1_buf OPAMP_AUDIO` | **Stage 1:** Unity buffer (`OUT` tied to `INM`) giving `10 MΩ+` input impedance so `R_SRC` drops zero voltage. |
| `C_HP 1u` & `R_HP 10k` | `15.9 Hz` High-Pass coupling network blocking any DC offset while passing deep sub-bass. |
| `XPRE`, `R_F2 9k`, `R_G2 1k` | **Stage 2:** Non-inverting `1 + 9k/1k = 10×` (`+20 dB`) preamp (`50 mV → 500 mV`). |
| `R_LP 1k` & `C_LP 7.2n` | Ultrasonic RF filter: `f_c = 1 / (2π × 1k × 7.2n) = 22.1 kHz` — keeps radio interference out while leaving `20 Hz – 20 kHz` music crisp! |
| `XDRV`, `R_F3 9k`, `R_G3 1k` | **Stage 3:** Second identical `10×` (`+20 dB`) driver stage (`0.5 V → 5.0 V`). Splitting `100×` gain into two `10×` stages keeps bandwidth wide and distortion microscopic! |
| `R_BP`, `D_B1`, `D_B2`, `R_BN`, `Q_N`, `Q_P`, `R_EN`, `R_EP` | **Stage 4:** Exact same Class-AB Push-Pull power stage from Lab 7, now driving `spk`. |
| `R_VOICE`, `L_VOICE`, `R_MECH`, `L_MECH`, `C_MECH` | Our physically realistic `8 Ω` speaker with `6.8 Ω` DC coil, `0.5 mH` voice inductance, and `65 Hz` cone bounce! |
| `.AC`, `.TRAN`, `.FOUR`, `.MEAS ...` | Runs frequency flatness, live oscilloscope wave, and harmonic purity checks across the entire 4-stage amp in one click! |

Congratulations — you just designed, simulated, and verified a **complete multi-stage audio amplifier** in SPICE!

</details>

---

## Chapter 12: The Top 10 Beginner SPICE & Audio Bugs (And Exact Fixes)

Every audio engineer hits these exact 10 gotchas during their first month. Bookmark this table and save yourself hours of head-scratching!

| # | Symptom / Error | What Actually Happened | Exact 1-Line Fix |
| --- | --- | --- | --- |
| **1** | Signal vanishes (`0.0001 V`)! | You wrote `1M` instead of `1MEG` (`1M` = `0.001 Ω` short!) | Always write **`1MEG`** for `1,000,000 Ω`. |
| **2** | `Singular matrix` / fails to solve | Missing Ground `0`, OR two capacitors in series with a floating middle node | Connect node `0`, and add a `10MEG` DC leak resistor from any floating node to `0`. |
| **3** | Bass sounds tiny & thin | Coupling cap `C` is too small for the next stage's `R` | Check $f_c = \frac{1}{2\pi R C} \le 16\text{ Hz}$ (e.g., `1 µF` into `10 kΩ`). |
| **4** | `.FOUR` reports fake `2%` THD on a clean amp! | Missing **Maximum Timestep (`TMAX`)** in `.TRAN`, so SPICE drew a choppy coarse sine wave | Always pass a 4th argument: `.TRAN 10u 10m 0 10u` (`≤ 1/100` of a `1 kHz` period!). |
| **5** | Wave only shows the positive half! | Single-supply circuit (`+9 V`) forgot the `+4.5 V` mid-rail DC bias | Add two equal bias resistors (`R_TOP/R_BOT`) + input/output coupling caps. |
| **6** | `.MODEL` syntax error | SPICE `.MODEL` names must start with a **letter**, not a digit (`2N3904` fails!) | Name it **`QN3904`** or **`M2N3904`**. |
| **7** | Treble dies above `10 kHz` in an op-amp | Asked one `10 MHz` chip for `+60 dB` (`1000×`) gain → `GBW / 1000 = 10 kHz`! | Split `+60 dB` into **two cascaded `+30 dB` stages**. |
| **8** | Preamp dies when connected to a speaker | Preamp `Z_out` (`1 kΩ`) can't drive an `8 Ω` speaker | Add a **Class-AB emitter-follower buffer** (Chapter 10). |
| **9** | Loud `60 Hz` or `120 Hz` hum on real hardware | Daisy-chained power/preamp ground trace or unbalanced ground loop | Use **Star Grounding** inside the box and **Balanced XLR** outside! |
| **10** | `.AC` gives `0 V` everywhere! | Forgot **`AC 1`** on your `VIN` source (you only wrote `SIN(0 1 1k)`, which is for `.TRAN`!) | Put both on one line: `VIN in 0 DC 0 AC 1 SIN(0 1 1k)`. |

### The 5-Step Calm Beginner Debugging Checklist (When a Circuit Is Silent or Weird!)
Whenever a circuit in SPICE (or on your breadboard!) gives you `0 V`, crazy distortion, or an error message, don't panic and randomly delete wires — walk calmly down these **5 steps in exact order**:

1. **Step 1 — Check `.OP` DC Bias BEFORE Looking at Any Audio Waves!**
   If your transistor Collector sits at `0.15 V` (slammed on the floor) or `11.95 V` (pinned to the ceiling), NO audio signal on Earth can pass through it! Verify every active stage is parked comfortably near half-supply (`V_CC / 2`) first.
2. **Step 2 — Hunt for the Two Classic SPICE Typos (`0` and `1MEG`):**
   Does your netlist have a Ground node **`0`**? Did you accidentally type **`1M`** (milliohm short!) instead of **`1MEG`** (`1,000,000 Ω`)? Did you name a `.MODEL` starting with a number like `2N3904` instead of `QN3904`?
3. **Step 3 — Check Your Signal Generator Line (`VIN`):**
   For `.AC` frequency sweeps, make sure **`AC 1`** is present. For `.TRAN` oscilloscope runs, make sure **`SIN(0 amplitude freq)`** is present (and that your amplitude is realistic — feeding `5 V` into a `20×` preamp will obviously clip against a `12 V` rail!).
4. **Step 4 — Follow the Music One Wire at a Time (Divide & Conquer!):**
   In a multi-stage circuit (like Lab 8), probe the middle wire first (`s2_out`). Is the signal healthy there? Then Stages 1 & 2 are spotless — the bug is in Stage 3 or 4! Is `s2_out` already dead? Check Stage 1 (`s1_buf`)! In 30 seconds you'll pinpoint the exact broken wire.
5. **Step 5 — Check Your Simulation Settings (`.TRAN` `TMAX` & Settling Time):**
   If `.FOUR` reports suspicious `1–3%` THD on a clean op-amp, check that you included the 4th number in `.TRAN` (`10u` max timestep) and that your `.MEAS` starts AFTER startup transients finish (`FROM=5m TO=10m`)!

---

## Chapter 13: Running & Automating Audio SPICE in C# (`SpiceSharpParser`)

You can run any netlist in this handbook inside a .NET C# app in 15 lines of code — perfect for building automated circuit checks, design explorers, or audio plugins:

```csharp
using System;
using System.Linq;
using SpiceSharpParser;

var result = SpiceCompiler.CompileText(netlistText);
if (!result.Success)
{
    Console.WriteLine(string.Join(Environment.NewLine, result.Diagnostics));
    return;
}

foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

foreach (var group in result.Model.Measurements)
    foreach (var m in group.Value)
        Console.WriteLine($"{m.SimulationName} | {m.Name} = {m.Value:G5}");

foreach (var f in result.Model.FourierAnalyses)
    Console.WriteLine($".FOUR {f.SignalName}: THD = {f.TotalHarmonicDistortionPercent:F2}%");
```

### Plain-English Line-by-Line Walkthrough of That C# Snippet
Even if you are brand-new to C#, every line is dead simple:
1. **`SpiceCompiler.CompileText(netlistText)`:** Hands your plain-text SPICE netlist to `SpiceSharpParser`, which checks every line for typos (like forgetting a node) and turns it into live C# circuit objects.
2. **`if (!result.Success)`:** If you made a syntax typo, it prints friendly error messages instead of crashing!
3. **`foreach (var sim in result.Model.Simulations) sim.Execute(...)`:** Automatically runs every `.OP`, `.AC`, `.TRAN`, and `.STEP` test listed inside your netlist.
4. **`result.Model.Measurements`:** Loops through every `.MEAS` line you wrote and prints exact numbers (like `gain_1k = 11.98` or `spk_pk = 4.58`).
5. **`result.Model.FourierAnalyses`:** Reads every `.FOUR` command and prints exact Total Harmonic Distortion (`THD = 0.09%`)!

---

## Chapter 14: Plain-English Junior Audio + SPICE Glossary

* **AC (Alternating Current):** Voltage that swings smoothly positive and negative around a center point — **this is your audio signal**.
* **DC (Direct Current):** Steady, unchanging voltage (like a `+9 V` battery) used to power and bias active stages.
* **Bias Point (`.OP`):** The steady idle DC voltages and currents sitting inside your circuit when no music is playing.
* **Headroom:** How many decibels louder your music can get before hitting the power-supply rails and clipping.
* **Clipping:** Flattening the peaks of a wave when an amplifier runs out of supply voltage (or hits clipping diodes).
* **Coupling Capacitor:** A series capacitor that passes AC audio from one stage to the next while blocking DC bias voltages.
* **Bypass Capacitor:** A capacitor connected to ground that shorts AC signal (or power-supply ripple) cleanly to ground while leaving DC alone.
* **Cutoff Frequency (`f_c`):** The frequency where a filter drops to `−3.01 dB` (`70.7%` voltage, `50%` power), given by $f_c = 1/(2\pi R C)$.
* **Decibel (`dB`):** Logarithmic ratio that turns amplifier multiplication into easy addition (`+6 dB` = `2×` voltage / `4×` power; `+20 dB` = `10×` voltage / `100×` power).
* **`dBu` / `dBV` / `dBFS`:** Standard reference scales (`0 dBu = 0.775 Vrms`, `0 dBV = 1.000 Vrms`, `0 dBFS` = digital clipping ceiling).
* **Impedance (`Z`):** Total opposition to AC current (combining resistance `R`, capacitance `C`, and inductance `L`), measured in Ohms (`Ω`).
* **Impedance Bridging (`10×` Rule):** Keeping $Z_{\text{in}} \ge 10\times Z_{\text{out}}$ so voltage transfers cleanly without tone loss.
* **Unity Buffer:** A `1×` gain stage with huge `Z_in` and tiny `Z_out` that protects delicate sources from heavy loads or long cables.
* **Gain Staging:** Setting each stage's gain so your signal rides cleanly above the noise floor without clipping any middle stage.
* **Noise Floor & SNR:** The quiet background hiss of a circuit, and how many `dB` louder your signal sits above that hiss (**Signal-to-Noise Ratio**).
* **Negative Feedback:** Feeding a fraction of the output back to the inverting input to lock exact gain, flatten frequency response, and slash distortion.
* **Virtual Ground:** The `−` input of an inverting op-amp, held silently at `0.000 V` by negative feedback (the secret behind audio mixers!).
* **GBW (Gain-Bandwidth Product):** An op-amp's fixed speed budget ($f_{-3\text{ dB}} = \text{GBW} / \text{Gain}$).
* **Slew Rate (`V/µs`):** Maximum speed an op-amp's output voltage can swing before fast treble sine waves turn into harsh triangles.
* **THD (Total Harmonic Distortion):** Percentage of unwanted (or musical!) overtones (`H2, H3, H5...`) added to a pure sine wave.
* **Class-A vs. Class-AB:** Class-A keeps transistors conducting `100%` of the time (warm, zero crossover notch, runs hot); Class-AB uses a push-pull pair lightly biased by 2 diodes (cool, high power, clean!).
* **Crossover Distortion:** Ugly buzz around `0 V` in an unbiased Class-B push-pull stage, fixed by adding 2 bias diodes.
* **Damping Factor (`Z_speaker / Z_amp`):** How tightly an amplifier's low output impedance controls a speaker cone's bass resonance.
* **CMRR (Common-Mode Rejection Ratio):** How strongly a balanced XLR receiver cancels identical `60 Hz` hum on both wires.
* **Star Grounding:** Running separate ground return wires from power amps and preamps to one single physical ground point to eliminate `120 Hz` hum.

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions — Zero Judgment!)

Still feeling a tiny fog around one or two concepts? You are in the exact same boat as every audio builder on day one! Let's sit at the kitchen table and clear up the 6 biggest head-scratchers once and for all:

1. **Q: If a capacitor has an insulator gap inside it (no wire connecting the two plates!), how on Earth does AC audio get through it?!**
   Think of a **flexible rubber drumhead stretched across a water pipe**: no individual water molecule ever crosses the rubber — *yet* when you push water forward on the left side, the rubber bulges right and pushes water forward on the right side! In a capacitor, piling positive electric charge onto the left metal plate pushes electrons away from the right metal plate via electric force across the tiny gap. For steady DC, the rubber stretches once and stops. For wiggling AC music, it pushes and pulls back and forth thousands of times a second — passing the song straight through while keeping DC voltages completely separated!

2. **Q: Why do audio engineers obsess over decibels (`dB`) instead of just saying "`10×` louder"?**
   Because human ears hear **ratios**, NOT straight additions! Going from `1 W` to `2 W` sounds like the exact same loudness jump as going from `10 W` to `20 W` or `100 W` to `200 W`! Plus, chaining multiple amplifier stages is way easier with decibels: instead of multiplying `10 × 10 × 0.5 × 3.16` in your head, you just **ADD** decibels (`+20 dB + 20 dB − 6 dB + 10 dB = +44 dB`)! Memorize just three friendly anchor numbers and you can do 95% of audio math mentally:
   * **`+6 dB` = `2×` voltage** (`−6 dB` = half voltage)
   * **`+20 dB` = `10×` voltage** (`−20 dB` = one-tenth voltage)
   * **`−3 dB` = `70.7%` voltage** (half power — the cutoff edge of every RC filter!)

3. **Q: Why can't I just turn up ONE op-amp or transistor to `1,000×` (`+60 dB`) gain instead of building two `10×` or `30×` stages?**
   Two big reasons! First, **speed budget (GBW)**: an op-amp with a `10 MHz` Gain-Bandwidth Product asked for `1,000×` gain runs out of breath at `10,000,000 / 1,000 = 10 kHz` — chopping off all cymbal sparkle! Ask two stages for `31.6×` each (`31.6 × 31.6 = 1,000×`) and each stage stays flat past `316 kHz`! Second, **stability & noise**: squeezing `1,000×` gain onto one tiny patch of circuit board lets the giant output whisper back into the tiny input wire and squeal like microphone feedback!

4. **Q: Why does Lab 5's single-transistor preamp flip the audio wave upside-down (`180°` inverted), and can human ears hear that?**
   When the guitar wave swings **UP**, the transistor opens wider, pulling **MORE** current through `R_C`, which drops **MORE** voltage across `R_C` — pulling the Collector voltage **DOWN** (`V_C = 12 V − drop`)! For a normal song coming out of a speaker, flipping the whole wave upside down is **completely inaudible** (air pressure simply starts by pulling slightly before pushing, a split-millisecond later). The ONLY time polarity matters is in stereo (make sure Left and Right speakers match!) or when mixing dry + wet signals in parallel (opposite waves would cancel out!).

5. **Q: Why did my `.AC` simulation print `0.000 V` on every wire when my `.TRAN` simulation worked perfectly?!**
   You hit **Beginner Bug #10**! In SPICE, `SIN(0 1 1k)` ONLY turns on during `.TRAN` (time oscilloscope). During `.AC` (frequency sweeper), SPICE ignores `SIN(...)` and looks ONLY for **`AC 1`**! Always write both on the same source line (`VIN in 0 DC 0 AC 1 SIN(0 1 1k)`) so both `.AC` and `.TRAN` work seamlessly!

6. **Q: If a Unity Buffer has a gain of `1×` (it does NOT make the signal taller!), why is it one of the most useful circuits in all of audio?!**
   Voltage gain is only half the story — **current & impedance** are the other half! Think of a tiny whispered message written on a tissue (`50 kΩ` guitar pickup): if you try to shove that delicate tissue through a windy hallway (`10 kΩ` pedal or `20 ft` guitar cable), it tears to shreds (`−15.6 dB` lost!). A Unity Buffer reads the tissue gently without touching it (`10 MΩ+` input) and carves the exact same `1×` message onto a sturdy steel plate (`< 50 Ω` output) that breezes down 50 feet of cable without losing a single drop of treble!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Test your shiny new audio intuition! Predict the answer to each of these 6 quick kitchen-table puzzles **before** peeking right below it:

1. **Puzzle 1 — Volume Knob Math:** You feed a **`2.0 V` peak** sine wave into a divider with `R_TOP = 7.5 kΩ` and `R_BOT = 2.5 kΩ`. What is the exact output peak voltage?
   * **Peek & Verify:** Total resistance = `7.5k + 2.5k = 10 kΩ`. Fraction = `2.5k / 10k = 0.25` (`25%`). Output = `2.0 V × 0.25` = **`0.500 V` peak** (`−12 dB`)!

2. **Puzzle 2 — Spot the Deadly SPICE Typo:** You type `R_IN in 0 1M` for a guitar input resistor and your output suddenly drops to `0.00001 V`! What did SPICE think `1M` meant, and how do you fix it?
   * **Peek & Verify:** SPICE is case-insensitive, so `1M` = `1m` = **`0.001 Ω` (one milliohm dead short to ground!)**. Fix it in 2 seconds by writing **`1MEG`**!

3. **Puzzle 3 — Coupling Cap Rescue:** Your preamp input resistance is `10 kΩ`, and right now your `100 nF` coupling cap has a cutoff of `159 Hz` (thin, hollow bass!). What ONE capacitor value drops the cutoff cleanly by `10×` down to `15.9 Hz`?
   * **Peek & Verify:** Since `f_c = 1 / (2π R C)`, making `C` **`10×` bigger** cuts `f_c` by **`10×`** → swap `100 nF` (`0.1 µF`) to **`1 µF`**!

4. **Puzzle 4 — The `10×` Bridging Rule:** Your audio synthesizer has `Z_out = 500 Ω`. What is the *minimum* input impedance `Z_in` your mixer should have to obey the `10×` Bridging Rule?
   * **Peek & Verify:** `10 × 500 Ω` = **`5,000 Ω` (`5 kΩ`)** or higher (typical studio mixers have `10–47 kΩ`, delivering `95%–99%` clean transfer!).

5. **Puzzle 5 — Single-Supply Elevator Check:** You build a guitar pedal powered by a single **`+18 V`** adapter instead of `+9 V`. Where should your `R_TOP / R_BOT` DC elevator park the resting signal for maximum clean headroom?
   * **Peek & Verify:** Right halfway between `0 V` and `+18 V` → **`+9.0 V`**! (Use two equal resistors, like `10 kΩ` + `10 kΩ`, and `C_IN` / `C_OUT` coupling caps to lift onto `+9 V` and step back down to `0 V`!)

6. **Puzzle 6 — Real Speaker Power Check:** Your Class-AB power amp swings **`±8.0 V` peak** cleanly across an **`8 Ω`** speaker. Roughly how many **Watts RMS** is it delivering? *(Hint: `V_rms = 0.707 × Vpk`, and `P = V_rms² / R`!)*
   * **Peek & Verify:** Step 1: `V_rms = 0.7071 × 8.0 V = 5.657 Vrms`. Step 2: `P = (5.657 × 5.657) / 8 = 32.0 / 8` = **exact `4.00 Watts RMS`**! *(Pro shortcut for sine waves: `P_rms = Vpk² / (2 × R) = 64 / 16 = 4.00 W`!)*

---

## Chapter 15: Where to Go Next — Your Complete Audio Lab Roadmap

Now that you have the entire big picture, dive deeper into whichever corner of audio excites you most! Many guides below include **interactive offline HTML labs**, **custom vector diagrams**, or **verified SPICE netlists** (a few rows link to a focused figure or a related lab instead):

| Topic You Want to Master Next | Junior Guide | Interactive Offline Lab |
| --- | --- | --- |
| **Op-Amps, Baxandall EQ & GBW** | [Op-Amps & Active Filters Guide](opamp-audio-junior-guide.md) | [Op-Amp Lab](../../interactive/opamp-audio-lab.html) |
| **Guitar Pedals & Diode Clipping** | [Guitar Pedals & Clipping Guide](guitar-pedals-clipping-junior-guide.md) | [Pedal Clipping Lab](../../interactive/guitar-pedals-clipping-lab.html) |
| **Hum, Cables, Grounding & Balanced XLR** | [Grounding & Balanced XLR Guide](audio-grounding-balanced-hum-junior-guide.md) | [Grounding & XLR Lab](../../interactive/audio-grounding-hum-lab.html) |
| **Decibels (`dB/dBu/dBFS`) & Gain Staging** | [Decibels & Gain Staging Guide](decibels-gain-staging-junior-guide.md) | [Decibels & SNR Lab](../../interactive/decibels-gain-staging-lab.html) |
| **Audio Specs: Watts, THD, SNR, Frequency Response & Damping** | [Audio Specs Decoder Guide](audio-specs-decoder-junior-guide.md) | [Four-panel specs plot](../../figures/audio-specs-decoder-plot.svg) |
| **Amplifier Classes: Class A, AB, B, D, Single-Ended, Push-Pull, OTL & BTL** | [Audio Amplifier Classes & Topologies](audio-amplifier-classes-junior-guide.md) | [Push-pull Lab](../../interactive/tube-push-pull-lab.html) |
| **Signal Chain, Levels & Impedance (Mic → Speaker)** | [Analog Audio Signal Chain, Levels & Impedance](analog-audio-signal-chain-levels-junior-guide.md) | [Signal-chain plot](../../figures/audio-signal-chain-levels-plot.svg) |
| **Filters, EQ, Tone Controls, Q & Crossovers** | [Analog Audio Filters, EQ & Tone Controls](audio-filters-eq-tone-controls-junior-guide.md) | [Op-Amp & Baxandall Lab](../../interactive/opamp-audio-lab.html) |
| **Noise, Hiss, Hum & Distortion Troubleshooting** | [Audio Noise, Hiss, Hum & Distortion](audio-noise-distortion-troubleshooter-junior-guide.md) | [Grounding & Hum Lab](../../interactive/audio-grounding-hum-lab.html) |
| **Discrete Transistor Preamps (`β`-Proof Bias)** | [Transistor Preamps Guide](transistor-preamp-junior-guide.md) | [Transistor Preamp Lab](../../interactive/transistor-preamp-lab.html) |
| **Transistor Power Amps, OTL, BTL & PSUs** | [Transistor Power Amps & Speakers](transistor-amp-speaker-power-junior-guide.md) | [Power Amp & PSU Lab](../../interactive/transistor-amp-speaker-power-lab.html) |
| **Transistor Audio vs. Vacuum-Tube Audio** | [Transistor vs. Tube Audio Guide](transistor-vs-tube-audio-junior-guide.md) | [Transistor vs. Tube Lab](../../interactive/transistor-vs-tube-audio-lab.html) |
| **Speaker Impedance `Z(f)`, Phase & Crossovers** | [Speaker Impedance & Plots Guide](speaker-impedance-plots-junior-guide.md) | [Speaker Impedance Lab](../../interactive/speaker-impedance-plots-lab.html) |
| **Speaker & Headphone Response (Harman & `1/8th` Rule)** | [Speaker & Headphone Response Guide](speaker-headphone-response-junior-guide.md) | [Response & Target Lab](../../interactive/speaker-headphone-response-lab.html) |
| **Vacuum Tubes & Actually *Hearing* SPICE (`.WAVE`)** | [19 Junior Tube Labs](../tubes/tube-circuits-junior-labs.md) · [Hear Your Tubes (`.WAVE`)](../tubes/tube-audio-wave-lab.md) | [12-Tube Explorer](../../interactive/vacuum-tubes-explorer.html) |
