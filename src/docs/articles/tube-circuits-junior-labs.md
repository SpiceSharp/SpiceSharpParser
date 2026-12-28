# Nineteen Hands-On Junior Vacuum-Tube & Real-Time SPICE Labs

[Start Here: Power Tubes Junior Guide & Lab](power-tubes-junior-guide.md) · [Koren Beginner Guide](koren-tube-model-guide.md) · [How Triodes Work](triode-junior-guide.md) · [How Pentodes Work](pentode-junior-guide.md) · [Hear Your Tubes (`.WAVE` & Live WASAPI)](tube-audio-wave-lab.md) · [17 Under-the-Hood Solver Labs](spicesharp-under-the-hood-junior-labs.md)

Once you know how a single triode or pentode works, **Labs 1–11** explain the
classic analog building blocks inside every real HiFi amp, guitar amp, and vinyl
phono preamp — and **Labs 12–19** pull back the curtain on **how real-time
48–192 kHz SPICE `.TRAN` audio, Newton-Raphson native tube stamps, blocking
distortion bloom, oversampling, Schur matrix reduction, Ultra-Linear / SRPP
stages, SLO cold-clippers / Dumble Miller snubbers, and real-world Output &
Power Transformer iron work under the hood!**

> **Brand new to power tubes?** Start with the
> [Power Tubes Junior Guide & Lab](power-tubes-junior-guide.md)
> ([workbench](../interactive/power-tubes-junior-lab.html)) — it explains
> triodes, power triodes, pentodes, OPTs, ultra-linear/triode-strapped modes
> and push-pull in plain language before these 19 labs.

![Master block map showing how all 19 junior tube labs fit together across the analog audio path, iron power supply, and real-time SPICE audio engine.](../figures/tube-amp-master-map-diagram.svg)

> **60-Second Beginner Roadmap — Which 4 Labs Should *You* Start With?**
> Nineteen labs look like a lot, so pick the track that matches what excites you most:
> * **Guitarists chasing tone & crunch:** Start with **Lab 1** (Self-Bias) → **Lab 4** (Overdrive & Tone Stack) → **Lab 8** (Blues Power-Supply Sag) → **Lab 18** (`SLO` Cold-Clippers & Pre-EQ)!
> * **HiFi & speaker lovers:** Start with **Lab 2** (Push-Pull `H2` Cancellation) → **Lab 3** (Output Transformers) → **Lab 6** (Negative Feedback & Damping) → **Lab 11** (Vinyl RIAA) & **Lab 17** (`43%` Ultra-Linear & `SRPP` Headphones)!
> * **Audio programmers & DSP curious:** Jump to **Lab 12** (`FIXEDTRAP`) → **Lab 14** (Blocking Bloom) → **Lab 15** (`4×` Oversampling) → **Lab 16** (Schur `2×2` Real-Time Speedup)!

---

## If You're Still Confused, Start With These Six Sentences

1. **The 19 labs are not 19 random circuits — they are the pieces of one real
   tube amplifier.** Each lab isolates one block (bias, coupling, transformer,
   overdrive, feedback, supply, phase splitter, etc.) so you can see exactly
   what it does.
2. **Start with the signal path.** Pickup → first gain stage → volume/bright
   → more gain/tone → phase splitter → push-pull power tubes → output
   transformer → speaker. The early labs build the voltage; the later labs build
   the current and speaker drive.
3. **Every lab follows the same pattern:** a plain-English story, a decoder,
   curves/plots, a freeze-frame with real numbers, "what if I change a part"
   scenarios, a runnable SPICE netlist, a C# quickstart, and a sanity check.
4. **You do not need to do them in exact order.** Start with Labs 1–3 for bias,
   push-pull, and transformer basics; jump to any lab that answers your current
   question, then return to the foundations.
5. **The later labs explain how SPICE simulates audio:** blocking distortion
   needs memory, oversampling prevents aliasing, Newton/Koren solves nonlinear
   tubes, Schur complements shrink matrices, and fixed-step integration makes
   live audio possible.
6. **Use the lab as a map, not a checklist.** If a real amp symptom confuses
   you, find the lab about that block, run its workbench, and connect the plot
   back to the full signal chain.

### What This Lab Hub Is NOT

- **Not a collection of unrelated effects.** The labs share the same tube
  models, load-line thinking, and real-audio goal; each one adds one missing
  piece.
- **Not a hardware construction course.** Everything here is simulated in
  SpiceSharpParser; real `300–450 V` tube hardware needs trained supervision and
  strict safety procedures.
- **Not "advanced labs are optional fluff."** Blocking, aliasing, and real-time
  stepping are exactly the things that make a simulated tube amp sound real
  instead of like a static curve.
- **Not a requirement to finish all 19 before building anything.** Pick the
  block you need; the hub tells you which lab covers it.
- **Not a promise of one perfect amp.** Every design is a tradeoff between
  gain, power, distortion, weight, heat, and cost.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Seeing **"19 Labs"** all at once can feel like walking into a giant workshop
filled with strange machines. Take a deep breath — you are NOT learning 19
unrelated subjects! You are simply walking through **four everyday rooms inside
ONE single tube amplifier** (plus the computer engine that simulates it!):

### Room 1 — The Whisper-to-Shout Preamp Room (Labs 1, 4, 5, 9, 11, 18)
Your electric guitar pickup (`~100 mV`) or vinyl turntable needle (`~5 mV`) is
a tiny whisper. Before it can move a speaker, it walks through the Preamp Room:
- **Lab 1 (Self-Bias):** Gives every tube its negative bias for free using a
  simple resistor "step-stool" under the cathode — no separate battery needed!
- **Lab 5 (Coupling Cap):** Lets the AC music wiggle jump cleanly from Stage 1
  to Stage 2 while a rubber drumhead blocks the dangerous `+172 V` DC wall.
- **Lab 9 (Volume Pot & Bright Cap):** Explains why turning a guitar volume
  knob halfway down accidentally muffles treble — and how one tiny capacitor
  brings the sparkle right back.
- **Lab 4, 11 & 18 (Tone Sculpting & Overdrive):** Shape the voice — whether
  that is vintage vinyl EQ (**Lab 11**), classic Fender/Marshall scooped crunch
  (**Lab 4**), or tight modern metal cold-clippers & silky snubbers (**Lab 18**).

### Room 2 — The Heavy-Lifting Power & Speaker Room (Labs 2, 3, 6, 7, 17, 19)
Now the signal is loud in volts, so we need muscle to push a real `8 Ω`
loudspeaker cone back and forth:
- **Lab 7 (Phase Splitter):** Makes an exact upside-down twin of your music so
  two big power tubes can work as a tug-of-war team.
- **Lab 2 & 17 (Push-Pull, Ultra-Linear & SRPP):** Pairs those two big tubes to
  deliver `25–100 W` while magically erasing `H2` hum/distortion — or stacks
  two triodes to drive `300 Ω` studio headphones with no transformer at all!
- **Lab 3 & 19 (Output Transformer):** Acts like a **bicycle gearbox**, trading
  high voltage (`250 V`) and tiny current (`100 mA`) for low voltage (`15 V`)
  and huge current (`2 A`) so your `8 Ω` speaker actually booms!
- **Lab 6 (Negative Feedback):** Adds "cruise control" from the speaker back to
  the input so floppy bass cones stop wobbling and distortion drops `4×`!

### Room 3 — The Powerhouse & Safety Inspector (Labs 8, 10, 19)
- **Lab 8 & 19 (Power Supply & Transformer VA):** Turns `120 V / 230 V` wall AC
  into smooth DC `B+`, scrubs away `120 Hz` hum, and explains why vintage tube
  rectifiers "breathe" (**sag**) on loud blues chords!
- **Lab 10 (Safe Operating Area):** Your smoke detector! Makes sure you never
  accidentally melt a glowing tube in real life (SPICE won't smell smoke!).

### Room 4 — Behind the Computer Curtain (Labs 12, 13, 14, 15, 16)
How does `SpiceSharpParser` simulate EVERY resistor, capacitor, and glowing
glass tube above **48,000 to 192,000 times per second** while you strum a live
guitar?!
- **Lab 12 (`FIXEDTRAP`):** Turns calculus capacitors into plain fixed resistors
  plus a 1-step flipbook memory so audio flows smoothly with zero stutters.
- **Lab 13 (Newton-Raphson & Native C#):** Uses a laser-pointer tangent guess to
  solve nonlinear tubes in just 2–3 tries (`3.1×` faster in native C#!).
- **Lab 14 (Blocking Bloom):** Shows why true time-stepping `.TRAN` captures
  real breathing guitar sag/bloom that frozen digital lookup tables miss.
- **Lab 15 (`4×` Oversampling):** Pushes the digital Nyquist mirror out to
  `96 kHz` so high harmonics can't bounce back as ugly metallic fizz.
- **Lab 16 (Schur-Complement Trick):** Compresses a giant 30-node amplifier
  matrix down to a pocket-sized `2×2`–`12×12` puzzle so live knob turns take
  only `6 µs`!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (Every Term Across All 19 Labs!) (click to expand)</strong></summary>

Keep this master translator open whenever a short code pops up below:

| Term / Symbol | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`RK`, `CK`** | Cathode bias resistor (`1.5 kΩ`) and bypass capacitor (`22 µF`) underneath pin `K`. | A step-stool (`RK`) plus an express elevator (`CK`) for AC music. |
| **`Class A / AB1 / B`** | How long each power tube stays ON during a musical wave: `A` = 100%, `AB1` = >50% smooth handoff, `B` = shuts off at zero (crossover notch!). | Two relay runners: running together (`A`), smooth baton handoff (`AB1`), or dropping the baton (`B`). |
| **`N` & `Z = N² × 8 Ω`** | Transformer turns ratio (`N`) and reflected speaker load (`N² × R_speaker`). | Choosing the right gear on a 21-speed bicycle so your legs don't spin wildly. |
| **`OPT` & `PT` (`VA`)** | **O**utput **T**ransformer (drives speaker) vs. **P**ower **T**ransformer (takes wall AC; rated in Volt-Amps `VA`). | The car's transmission (`OPT`) vs. the gas tank & fuel pump (`PT`). |
| **`FMV` Tone Stack** | Classic **F**ender-**M**arshall-**V**ox 3-knob passive Bass/Mid/Treble RC network (creates the famous `~500 Hz` mid-scoop!). | Three water valves sharing the same pipe — twisting one nudges the others. |
| **`Cc`, `Rg`** | Inter-stage **C**oupling **c**apacitor (blocks `+172 V` DC, passes AC music) and next-stage **g**rid-leak resistor (`470 kΩ–1 MΩ`). | A sealed rubber drumhead: vibrates with sound while holding back high water pressure. |
| **`NFB`, `DF`, `Presence`** | **N**egative **F**eedback (feeds a fraction of output back inverted to cut THD & raise **D**amping **F**actor); **Presence** removes NFB on treble! | Cruise control keeping speed rock-steady — except letting treble sprint freely (`Presence`). |
| **`LTP` / Cathodyne** | Two ways to split 1 audio wave into 2 opposite waves (`+` and `−`) for push-pull tubes. | A playground seesaw: one end goes UP while the other goes DOWN equally. |
| **`CRC` Filter & `Sag`** | Capacitor–Resistor–Capacitor hum scrubber; **Sag** = `B+` dipping slightly during loud guitar chords through a vintage tube rectifier. | A water tower smoothing pump pulses — a narrow pipe lets pressure dip softly on big splashes. |
| **`R_th` & Bright Cap** | **Thévenin** source resistance of a volume knob (peaks at `50%` rotation!); **Bright Cap** lets treble hop over the upper half of the pot. | A shortcut bike lane letting high notes skip a halfway-turned volume traffic jam. |
| **`SOA`, `P_max`** | **S**afe **O**perating **A**rea — keeping plate heat (`Vp × Ip`) below the tube's melting limit (`P_max`, e.g., `25 W` on `EL34`). | Keeping your car's RPM below the redline so the engine never overheats! |
| **`RIAA` (`3180/318/75 µs`)** | Standardized vinyl playback EQ curve (`50 / 500 / 2122 Hz` corners) restoring bass cut during record pressing and cutting surface hiss. | Putting on the exact matching decoder glasses to un-warp a vinyl groove! |
| **`FIXEDTRAP`, `dt`, `PWL`** | Fixed-step Trapezoidal integration at constant audio time step `dt` (`20.83 µs` @ `48 kHz`), avoiding choppy **P**iece-**W**ise **L**inear breakpoint stalls. | A smooth 48,000-fps cinema projector instead of a stop-and-start slideshow. |
| **Newton-Raphson (`gm`, `gp`)** | Fast slope-based guessing loop SPICE uses to solve curved tube equations in 2–3 jumps. | Aiming a laser pointer down a hill to jump right onto the valley floor. |
| **Blocking Distortion / `LUT`** | Dynamic bias shift when grid current charges `Cc` on hard guitar picks (real `.TRAN` blooms back over `10–50 ms`; frozen **L**ook-**U**p **T**ables can't!). | A sponge soaking up a splash and slowly dripping back to normal over 25 ms. |
| **Nyquist & Oversampling** | Half the sample rate (`24 kHz` @ `48 kHz`): any distorted overtone above Nyquist bounces back as ugly out-of-tune metallic fizz unless you run `2×`/`4×` faster! | A racquetball hitting a back wall and ricocheting right back into your face! |
| **`MNA` & Schur-Complement** | **M**odified **N**odal **A**nalysis (the big Ohm's-law table SPICE solves) shrunk down to ONLY the nonlinear tube pins (`2×2` to `12×12`)! | Summarizing a 30-page map onto one sticky note showing just the 2 doors you care about. |
| **`43% UL`, `SRPP`, `OTL`** | `43%` Ultra-Linear transformer tap; **S**hunt-**R**egulated **P**ush-**P**ull stacked triodes driving headphones **O**utput-**T**ransformer-**L**ess (`OTL`). | Teamwork without heavy iron! |
| **Cold-Clipper / Snubber** | Huge `39 kΩ` cathode resistor biasing a metal stage near cutoff (`SLO`); tiny plate-to-grid capacitor (`22–180 pF`) melting harsh fizz (`Dumble`). | Trimming off messy bass mud before distortion and gently polishing high fizz afterward. |

---

| Lab | Big Beginner Question | Full Junior Guide | Interactive Offline Lab |
| --- | --- | --- | --- |
| **Lab 1: Self-Bias & `CK`** | *"Where did the negative grid battery go in real amps?"* | [Read Lab 1 Guide](tube-self-bias-junior-guide.md) | [Open Lab 1 →](../interactive/tube-self-bias-lab.html) |
| **Lab 2: Push-Pull & Class AB** | *"Why do big amps pair two tubes — and how does `H2` vanish?"* | [Read Lab 2 Guide](tube-push-pull-junior-guide.md) | [Open Lab 2 →](../interactive/tube-push-pull-lab.html) |
| **Lab 3: Output Transformer** | *"Why can't I plug an 8 Ω speaker straight to a tube plate?"* | [Read Lab 3 Guide](tube-transformer-junior-guide.md) | [Open Lab 3 →](../interactive/tube-transformer-lab.html) |
| **Lab 4: Overdrive & Tone Stack** | *"How do guitar tubes clip and why do tone knobs scoop mids?"* | [Read Lab 4 Guide](tube-guitar-overdrive-junior-guide.md) | [Open Lab 4 →](../interactive/tube-guitar-overdrive-lab.html) |
| **Lab 5: Coupling & Bandwidth** | *"How do two stages connect without `+172 V` frying Stage 2?"* | [Read Lab 5 Guide](tube-coupling-bandwidth-junior-guide.md) | [Open Lab 5 →](../interactive/tube-coupling-bandwidth-lab.html) |
| **Lab 6: Negative Feedback & Presence** | *"How does one resistor cut THD 4×, tighten bass, and make Presence?"* | [Read Lab 6 Guide](tube-nfb-damping-junior-guide.md) | [Open Lab 6 →](../interactive/tube-nfb-damping-lab.html) |
| **Lab 7: Phase Splitters (LTP / Cathodyne)** | *"How do push-pull amps split 1 signal into 2 mirror-image waves?"* | [Read Lab 7 Guide](tube-phase-splitter-junior-guide.md) | [Open Lab 7 →](../interactive/tube-phase-splitter-lab.html) |
| **Lab 8: Power Supply & Rectifier Sag** | *"Why isn't real B+ a battery — what causes 120 Hz hum and blues sag?"* | [Read Lab 8 Guide](tube-power-supply-sag-junior-guide.md) | [Open Lab 8 →](../interactive/tube-power-supply-sag-lab.html) |
| **Lab 9: Volume Pots & Bright Caps** | *"Why does halfway volume kill treble — and how does a Bright Cap fix it?"* | [Read Lab 9 Guide](tube-volume-bright-cap-junior-guide.md) | [Open Lab 9 →](../interactive/tube-volume-bright-cap-lab.html) |
| **Lab 10: Safe Operating Area (SOA)** | *"SPICE has no smoke detector — how do I keep from red-plating tubes?"* | [Read Lab 10 Guide](tube-soa-dissipation-junior-guide.md) | [Open Lab 10 →](../interactive/tube-soa-dissipation-lab.html) |
| **Lab 11: Vinyl Phono & RIAA EQ** | *"Why does vinyl sound tinny without a phono preamp (3180 / 318 / 75 µs)?"* | [Read Lab 11 Guide](tube-riaa-phono-junior-guide.md) | [Open Lab 11 →](../interactive/tube-riaa-phono-lab.html) |
| **Lab 12: Real-Time `.TRAN` & `FIXEDTRAP`** | *"How does SPICE solve capacitors 48,000×/sec without calculus or PWL stalls?"* | [Read Lab 12 Guide](tube-realtime-tran-junior-guide.md) | [Open Lab 12 →](../interactive/tube-realtime-tran-lab.html) |
| **Lab 13: Newton-Raphson & Native Koren** | *"How does SPICE solve a nonlinear tube in 3 guesses — and why is native C# 3× faster?"* | [Read Lab 13 Guide](tube-newton-koren-junior-guide.md) | [Open Lab 13 →](../interactive/tube-newton-koren-lab.html) |
| **Lab 14: Blocking Distortion & Bloom** | *"Why does full `.TRAN` bloom on hard guitar strums while static LUTs stay frozen?"* | [Read Lab 14 Guide](tube-blocking-distortion-junior-guide.md) | [Open Lab 14 →](../interactive/tube-blocking-distortion-lab.html) |
| **Lab 15: Oversampling (`2×`/`4×`) & Fizz** | *"If ears stop at 20 kHz, why does `192 kHz` `.TRAN` cure metallic fizz on bends?"* | [Read Lab 15 Guide](tube-aliasing-oversampling-junior-guide.md) | [Open Lab 15 →](../interactive/tube-aliasing-oversampling-lab.html) |
| **Lab 16: Schur-Complement MNA Reduction** | *"How do you shrink a 30-node amp into a `2×2` puzzle with `6 µs` live knob turns?"* | [Read Lab 16 Guide](tube-schur-mna-junior-guide.md) | [Open Lab 16 →](../interactive/tube-schur-mna-lab.html) |
| **Lab 17: `43%` Ultra-Linear & `SRPP` OTL** | *"How does a `43%` tap give pentode W + triode damping, and how does `SRPP` drive headphones?"* | [Read Lab 17 Guide](tube-ultralinear-srpp-junior-guide.md) | [Open Lab 17 →](../interactive/tube-ultralinear-srpp-lab.html) |
| **Lab 18: Cold-Clippers & Pre-EQ (`SLO`/`Dumble`)** | *"Why does a `39 kΩ` cathode tighten metal gain, and how does a `22–180 pF` Miller snubber melt fizz?"* | [Read Lab 18 Guide](tube-cold-clipper-pre-eq-junior-guide.md) | [Open Lab 18 →](../interactive/tube-cold-clipper-pre-eq-lab.html) |
| **Lab 19: Output & Power Transformers** | *"Why do real OPTs limit bass/treble and need air gaps — and why does a `30 W` amp need a `~195 VA` PT?"* | [Read Lab 19 Guide](tube-output-power-transformer-junior-guide.md) | [Open Lab 19 →](../interactive/tube-output-power-transformer-lab.html) |

</details>

---

## Visual Summary: How to Read the 19-Lab Map

| Figure / map | What it shows | How to use it |
| --- | --- | --- |
| [Tube-amp master map](../figures/tube-amp-master-map-diagram.svg) | The complete signal chain and power flow of a real tube amp, with the 19 lab topics placed where they belong | Start at the left (pickup/input), follow the audio chain to the speaker, then follow the power-supply rails. Use the labels to jump to the matching lab guide. |
| **Labs 1–5: signal foundations** | Self-bias, push-pull, output transformer, guitar overdrive/tone, coupling bandwidth | Start here for "how does a tube stage work?" and "why does the speaker need a transformer?" |
| **Labs 6–10: support and safety** | Global NFB/damping, phase splitters, power-supply sag, volume/bright cap, safe operating area | Read these once the basic gain stage makes sense; they explain how a full amp stays stable, quiet, and un-melted. |
| **Labs 11–12: audio and real-time** | Vinyl RIAA phono EQ and real-time fixed-step `.TRAN` | Lab 11 shows a complete frequency-shaped audio circuit; Lab 12 explains how a live simulation keeps up with `48 kHz` audio. |
| **Labs 13–16: solver internals** | Newton/Koren tube solving, blocking distortion memory, oversampling/aliasing, Schur-complement matrix reduction | Read these when you want to know *why* the simulator is fast and why naive models sound wrong. |
| **Labs 17–19: power and voicing** | Ultra-Linear/SRPP, cold-clipper/pre-EQ, real output/power transformers | The final whole-amp design labs: tone recipes, transformer parasitics, power-transformer sizing, and safe high-voltage weight/cost tradeoffs. |

**How to read a lab's plot figure:** each lab's `-plot.svg` puts the measured
output on the vertical axis and time or frequency on the horizontal axis. Compare
the colored curve with the dashed reference curve; the gap is the effect the lab
is teaching. The companion `-diagram.svg` shows where the components sit in the
circuit so you can connect the waveform back to a physical part.

---

## Lab 1: Self-Bias & Cathode Bypass Capacitor (`RK` & `CK`)

> **Deep dive & live lab:** Read the full
> [Lab 1 Junior Guide](tube-self-bias-junior-guide.md) (step-stool analogy,
> 10-second `RK`/`CK` rules, C# quickstart & FAQ) or open
> [tube-self-bias-lab.html](../interactive/tube-self-bias-lab.html).

Real tube amplifiers almost never include a separate negative grid battery.
Instead, they tie **Grid `G` to `0 V`** through a large resistor (`1 MΩ`) and
put a small resistor **`RK` (`1.5 kΩ`)** under **Cathode `K`**. As tube current
flows through `RK`, Ohm's law automatically lifts `K` to **`+1.32 V`**, making
`Vgk = 0 − 1.32 = −1.32 V` for free!

Adding a **Cathode Bypass Capacitor `CK`** across `RK` creates an AC shortcut:
- **`CK` connected (`22 µF`):** Full voltage gain (`~61×`) all the way down to
  20 Hz.
- **`CK` small (`1 µF`):** Creates a bass shelf (guitar amps use `0.68–2.2 µF`
  on purpose to tighten muddy lows!).
- **`CK` removed (unbypassed):** Cathode `K` wiggles up and down in phase with
  the input signal — creating **local negative feedback** that halves gain
  (`~32×`) while slashing `H2` distortion dramatically!

![Lab 1 self-bias plot comparing CK = 22 uF, CK = 1 uF bass shelf, and unbypassed RK frequency response on the left, and the gain versus H2 distortion tradeoff on the right.](../figures/tube-lab-self-bias-plot.svg)

```spice
Self-Biased ECC83 (no negative battery!)
.INCLUDE "standard-analog.lib"
VB b 0 250
RP b p 100k
RG g 0 1MEG
VIN g 0 DC 0 AC 1
RK k 0 1.5k
CK k 0 22u
X1 p g k ECC83
.OP
.AC DEC 20 10 20k
.SAVE V(k) V(p)
.PRINT AC VM(p)
.END
```

**Line-by-Line Plain-English SPICE Decoder (Lab 1 Self-Bias Netlist):**
- `Self-Biased ECC83 (no negative battery!)` — Human title line.
- `.INCLUDE "standard-analog.lib"` — Loads the built-in `ECC83` tube model.
- `VB b 0 250` — Main `B+` power supply: **`+250 V`** between wire `b` and ground `0`.
- `RP b p 100k` — **`100 kΩ`** plate load resistor from `+250 V` (`b`) down to plate `p`.
- `RG g 0 1MEG` — **`1 MΩ`** (`1,000,000 Ω`) grid-leak resistor referencing Grid `g` gently down to `0 V` ground without loading down a guitar pickup!
- `VIN g 0 DC 0 AC 1` — Input music generator on Grid `g`: sits at **`0 V` DC** during quiet idle (NO negative battery!), and wiggles with **`1 V` AC** test amplitude during the `.AC` frequency sweep!
- `RK k 0 1.5k` — The magic **`1.5 kΩ`** (`1,500 Ω`) self-bias "step-stool" resistor underneath Cathode `k`!
- `CK k 0 22u` — **`22 µF`** cathode bypass capacitor wired right next to `RK`. It blocks steady DC (so `K` still sits up at `+1.32 V`!) while acting like a dead-short wire to AC music so full gain survives!
- `X1 p g k ECC83` — Drops in the `ECC83` (`P = p`, `G = g`, `K = k` — notice `K` is NO LONGER tied to `0`!).
- `.OP` — Finds the quiet DC resting voltages (`V(k) = +1.32 V`, `V(p) ≈ 162 V`).
- `.AC DEC 20 10 20k` — Sweeps AC test tones from **`10 Hz`** (deep rumble) up to **`20,000 Hz` (`20k`)** (sparkling treble), measuring **`20`** points per `10×` frequency jump (**DEC**ade)!
- `.SAVE V(k) V(p)` & `.PRINT AC VM(p)` — Saves cathode and plate voltages, and prints the **V**oltage **M**agnitude (`VM(p)` = gain since `AC = 1 V`!) across all frequencies!
- `.END` — End of netlist.

### Slow-Motion Freeze-Frame: Follow ONE Musical Note Pin-by-Pin Through Lab 1!

Let's pause time on that exact self-biased `ECC83` (`B+ = 250 V`, `RP = 100 kΩ`, `RK = 1.5 kΩ`, `G` resting at `0.00 V`!):

```text
Freeze-Frame A — SILENCE / IDLE (No Music Yet, Vin = 0.00 V):
  1. Grid pin G sits at 0.00 V (pulled gently to ground by RG = 1 MΩ).
  2. Plate current Ip = 0.88 mA flows out of Cathode K down through RK (1.5 kΩ).
  3. Step-stool lift across RK:
       Vk = 0.88 mA × 1.5 kΩ = 0.00088 A × 1,500 Ω = +1.32 V!
  4. Now measure the tube's own grid-to-cathode voltage:
       Vgk = Vg - Vk = 0.00 V - 1.32 V = -1.32 V!
       MAGIC! Zero negative battery needed — lifting K up by +1.32 V looks
       IDENTICAL to pushing G down by -1.32 V!
  5. Drop across plate resistor RP (100 kΩ): 0.88 mA × 100 kΩ = 88.0 V.
  6. Resting Plate voltage: Vp = 250.0 V - 88.0 V = 162.0 V!

Freeze-Frame B — POSITIVE NOTE PEAK (+0.50 V arrives at Grid G):
  * WITH CK = 22 µF CONNECTED:
      - CK acts like a huge water reservoir holding K pinned steady at +1.32 V!
      - So Vgk jumps the FULL +0.50 V: from -1.32 V up to -0.82 V!
      - Tube opens wide (+0.305 mA extra) -> Rp drops ~30.5 V more ->
        Vp plunges DOWN by ~-30.5 V! (Full ~61x inverting voltage gain!)
  * WITH CK REMOVED (UNBYPASSED):
      - When current rises, K is NO LONGER pinned — extra current through RK
        lifts K UP from +1.32 V toward +1.56 V (+0.24 V rise)!
      - So the tube only feels Vgk = (+0.50) - (+0.24) = +0.26 V (half the wiggle!)
      - Result: Vp only drops ~-16 V (~32x gain) — HALF the volume, but
        AUTOMATIC local negative feedback slashes H2 distortion nearly in HALF!

Freeze-Frame C — NEGATIVE NOTE VALLEY (-0.50 V arrives at Grid G):
  * WITH CK = 22 µF: K stays glued at +1.32 V, Vgk dips full -0.50 V to -1.82 V,
    current falls, Rp drops less, and Vp swings UP by ~+29 V!
  * WITH CK = 1 µF (Guitar Bass Shelf): High notes see CK as a short (full 61x
    screaming bite!), while muddy low notes below ~106 Hz (1 / (2π × 1.5k × 1µF))
    don't get bypassed — automatically tightening flabby bass!
```

---

## Lab 2: Push-Pull & Class A / AB / B (`Twin EL34`)

> **Deep dive & live lab:** Read the full
> [Lab 2 Junior Guide](tube-push-pull-junior-guide.md) (2-line `H2`
> cancellation proof, Class A/AB/B table, C# quickstart & FAQ) or open
> [tube-push-pull-lab.html](../interactive/tube-push-pull-lab.html).

To get `25–100 W` cleanly, power amplifiers pair **two matched tubes** fed with
opposite-phase copies of the music (`+Vin` on Tube A, `−Vin` on Tube B) into a
center-tapped output transformer that outputs their difference **`IA − IB`**:

- **Class A (`−14 V`):** Both tubes stay ON 100% of the time (ultra-clean,
  runs hot).
- **Class AB1 (`−22 V`):** The HiFi & rock sweet spot — both tubes idle gently,
  hand off smoothly near zero, and deliver high efficiency and big power.
- **Cold Class B (`−38 V`):** Both tubes shut completely OFF near zero, carving
  a jagged **crossover notch** right into the center of the wave!
- **Even-harmonic cancellation magic:** Because both tubes distort identically
  in opposite directions, subtracting `IA − IB` cancels **`H2` and `H4` down to
  `0.00%`** — unless the two tubes are mismatched! (See the full
  [Push-Pull EL34 HiFi Cookbook](../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md).)

![Lab 2 push-pull plot contrasting smooth Class AB1 against a cold Class B crossover notch on the left, and showing single-tube versus matched push-pull H2/H4 cancellation to 0.00% on the right.](../figures/tube-lab-push-pull-plot.svg)

> **Kitchen-Table Breakdown (Lab 2 — Why `H2` Vanishes Like Magic!):**
> Picture two friends cutting a big log with a **two-man crosscut saw** — while
> Friend A pulls (`+Music`), Friend B pushes (`−Music`). Both tubes bend their
> output slightly lopsided in the *same* positive direction (`+H2`), and the
> center-tapped transformer subtracts **`Tube A − Tube B`**:
> ```text
>   Tube A outputs:   (+Music) + (+H2)
>   Tube B outputs:   (-Music) + (+H2)
>   Subtract (A - B): (+Music - (-Music)) + (+H2 - +H2)  =  2 × Music  +  0.00% H2!
> ```
> **What you hear:** Biased right in **Class AB1 (`−22 V`)**, smooth, effortless
> `35–50 W` clarity! Bias too cold (**Class B `−38 V`**), and both tubes take a
> brief nap right at `0 V`, carving a **harsh, scratchy, buzzy crossover notch**
> that sounds worst when you play *quietly*! Simple fix: warm the bias back up
> into Class AB1!

---

## Lab 3: Output Transformer & Speaker Matching (`Z = N² × 8 Ω`)

> **Deep dive & live lab:** Read the full
> [Lab 3 Junior Guide](tube-transformer-junior-guide.md) (bicycle-gearbox
> analogy, `N²` impedance rules, SPICE `K1` transformer recipe & C# quickstart)
> or open [tube-transformer-lab.html](../interactive/tube-transformer-lab.html).

Vacuum tubes are **high-voltage, low-current** devices (`~250 V`, `~50–100 mA`),
while loudspeakers are **low-voltage, high-current** loads (`8 Ω`). Plug an
`8 Ω` speaker straight to an `EL84` plate (`N = 1`) and the load line stands
almost dead vertical — producing barely **`0.01 W`**!

An **output transformer** with turns ratio **`N`** (primary turns ÷ secondary
turns) steps voltage down by `N` and current up by `N`, which multiplies the
impedance seen by the tube by **`N²`**:

```text
Z_primary  =  N² × R_speaker
Example (EL84):  25.5² × 8 Ω  =  5,202 Ω  (5.2 kΩ!)
```

On an `EL34`, sweeping `Z_primary` also reveals a famous real-world curiosity:
near **`1.45 kΩ`**, knee compression balances cutoff curvature so **2nd-harmonic
`H2` plunges through a sharp null near `0%`!**

![Lab 3 transformer plot showing EL84 load lines for direct 8 ohm, 2 kOhm, and 5.2 kOhm on the left, and EL34 output power and H2 null at 1.45 kOhm versus reflected load on the right.](../figures/tube-lab-transformer-plot.svg)

> **Kitchen-Table Breakdown (Lab 3 — The Bicycle Gearbox Behind `N²`):**
> Imagine pedaling a bicycle up a steep hill in the hardest top gear: your legs
> strain hard and barely move (`0.01 W` — that's plugging an `8 Ω` speaker
> straight to a tube!). A transformer with **`N = 25.5`** turns of thin wire on
> the tube side for every `1` turn of thick wire on the speaker side cuts
> voltage by `25.5×` AND boosts current by `25.5×`! Since `Resistance = V ÷ I`:
> ```text
>   Voltage goes DOWN 25.5×  and  Current goes UP 25.5×
>   So Impedance changes by:  25.5 × 25.5 = 25.5² = 650.25×!
>   Check: 650.25 × 8 Ω speaker = 5,202 Ω  (5.2 kΩ — perfect for EL84!)
> ```
> **What you hear:** Use the right tap (`8 Ω` speaker on the `8 Ω` tap), and you
> get full loud room-filling punch! Plug a `4 Ω` cabinet into a `16 Ω` tap by
> mistake, and the tube sees a tiny mismatched load — **weaker volume, early
> strain, and extra heat**!

---

## Lab 4: Guitar Overdrive & Classic Passive Tone Stack

> **Deep dive & live lab:** Read the full
> [Lab 4 Junior Guide](tube-guitar-overdrive-junior-guide.md) (cutoff vs.
> grid-diode clipping, FMV passive tone-stack secrets, C# clamping test & FAQ)
> or open [tube-guitar-overdrive-lab.html](../interactive/tube-guitar-overdrive-lab.html).

Real guitar tube distortion comes from **two completely different clipping
mechanisms** inside `ECC83`:

1. **Bottom half (Cutoff rounding):** As `Vg` swings negative toward cutoff,
   Koren's Softplus curve gently compresses the wave, creating **warm even
   `H2`**.
2. **Top half (Positive-grid diode clipping):** When `Vg` swings above `0 V`,
   `BGRID` (`IG1 * Vgk^1.5`) turns on through the grid stopper resistor
   (`100–220 kΩ`), clamping the positive peak flat and unleashing **crunchy odd
   `H3` & `H5`**!

Between stages sits a **passive RC Tone Stack** (just 3 capacitors and 3 pots).
Because passive parts only subtract signal and share nodes, all three knobs
interact — producing the iconic **`~500 Hz` mid-scoop valley** that defines
Fender and Marshall guitar amps!

![Lab 4 guitar lab plot showing ECC83 clean, blues crunch, and flat grid-diode lead clipping waveforms on the left, and exact Marshall/Fender passive FMV tone-stack curves with the 500 Hz mid-scoop on the right.](../figures/tube-lab-overdrive-tone-plot.svg)

> **Kitchen-Table Breakdown (Lab 4 — Why Rock Distortion Has TWO Flavors!):**
> Picture bouncing a rubber ball between a **plush pillow floor** (smooth
> negative-grid Softplus cutoff → warm, fat **`H2`** blues overdrive) and a
> **hard wooden ceiling** (positive-grid `BGRID` diode clamping through the
> `100–220 kΩ` grid stopper → edgy, crunchy **`H3`/`H5`** rock sustain!).
> Meanwhile, the 3-knob **FMV Tone Stack** has NO batteries or tubes inside — it
> can ONLY cut frequencies! Even with Bass, Mid, and Treble all parked at `5`,
> those three interactive RC branches carve a deep **`−10 dB` valley around
> `500 Hz`** — scooping out boxy "cardboard" midrange so guitars sit sparkling
> in a band mix!
> **What you hear:** Turn all three tone knobs to `0` on a classic Fender amp,
> and the amp goes **completely silent** (that's not a bug — passive pots
> shorted the path to ground!). Turn Mid up to `10` to push guitar solos right
> through heavy drums!

---

## Lab 5: Coupling Capacitor & the `20 Hz – 20 kHz` Audio Window

> **Deep dive & live lab:** Read the full
> [Lab 5 Junior Guide](tube-coupling-bandwidth-junior-guide.md) (rubber-drumhead
> analogy, bass & Miller treble cutoff formulas, C# quickstart & FAQ) or open
> [tube-coupling-bandwidth-lab.html](../interactive/tube-coupling-bandwidth-lab.html).

Stage 1's plate sits way up at **`+172 V DC`**, while Stage 2's grid needs to
sit near **`0 V DC`**. Putting a **Coupling Capacitor `Cc`** in between blocks
the `+172 V` wall completely while passing the AC audio wiggle straight across
to Stage 2's grid-leak resistor `Rg`!

Together, two simple RC corners define your amplifier's usable audio bandwidth:
- **Bass limit (High-pass):** `f_low = 1 / (2π · (R_out1 + Rg) · Cc)` — too
  small a `Cc` (`2 nF`) strips out all deep bass!
- **Treble limit (Low-pass):** `f_high = 1 / (2π · R_drive · Cin_stage2)` —
  combining a large grid stopper (`120 kΩ`) with an `ECC83`'s `99 pF` Miller
  capacitance dulls treble around `10 kHz`, whereas driving a `12BH7A` Cathode
  Follower (`3 pF`) opens bandwidth well past **`150 kHz`**!

![Lab 5 coupling plot showing +172 V DC stripped off by Cc on the left, and the full 2 Hz to 200 kHz audio bandwidth Bode plot comparing HiFi, tiny 2 nF bass loss, and ECC83 Miller treble roll-off on the right.](../figures/tube-lab-coupling-bandwidth-plot.svg)

> **Kitchen-Table Breakdown (Lab 5 — The Rubber Drumhead Blocking `+172 V`):**
> Imagine two rooms separated by a sealed **rubber drumhead (`Cc`)**: Room 1 is
> pressurized to `+172 V` DC, while Room 2 must stay at `0 V` DC. Steady water
> pressure (`+172 V` DC) CANNOT leak through the rubber — **but** sound waves
> vibrating back and forth shake the drumhead and pass straight into Room 2!
> Watch the baby-step math on why `Cc` size matters (`R_out1 + Rg ≈ 508 kΩ`):
> ```text
>   Tiny Cc =  2 nF:  f_low = 1 / (2π × 508,000 × 2e-9)  = 157 Hz!  (Kills all bass!)
>   Good Cc = 22 nF:  f_low = 1 / (2π × 508,000 × 22e-9) =  14 Hz!  (Full 20 Hz HiFi!)
> ```
> **What you hear:** Too-small `Cc` (`2 nF`) makes your amp sound **thin, tinny,
> like a cheap pocket radio**; too-big grid stopper into an `ECC83`'s `99 pF`
> Miller cap (`f_high ≈ 10 kHz`) makes it sound **dark and muffled**! Simple
> fix: `22–47 nF` coupling caps + a `12BH7A` cathode follower (`3 pF`) for
> sparkling `20 Hz – 150 kHz` clarity!

---

## Lab 6: Global Negative Feedback (NFB), Damping Factor & Presence

> **Deep dive & live lab:** Read the full
> [Lab 6 Junior Guide](tube-nfb-damping-junior-guide.md) (cruise-control
> analogy, Damping Factor, Presence cap, positive-feedback oscillation warning)
> or open [tube-nfb-damping-lab.html](../interactive/tube-nfb-damping-lab.html).

Feeding a small fraction of the speaker output backward through one resistor
(`R_nfb`) trades spare open-loop gain (`40 dB → 28 dB`) to divide distortion
AND output impedance by `4×` — tightening floppy bass cone ringing (`DF: 0.8 →
3.2`)! Shunting the NFB ground leg with a small **Presence capacitor (`C_pres`)**
removes feedback ONLY in the highs to add sparkling guitar presence, while
accidentally reversing the transformer leads turns NFB into howling oscillation!

![Lab 6 plot comparing open-loop, 12 dB flat HiFi negative feedback, and guitar Presence boost on the left, alongside damped versus ringing bass speaker cone motion on the right.](../figures/tube-lab-nfb-damping-plot.svg)

> **Kitchen-Table Breakdown (Lab 6 — Car Cruise Control for Your Speaker Cone!):**
> Without feedback, a heavy woofer cone keeps flopping back and forth like a
> bobblehead after a kick drum hits (**boomy, flabby bass**, `DF = 0.8`). Adding
> `12 dB` of **Negative Feedback** trades `4×` spare voltage gain (`40 dB = 100×`
> down to `28 dB = 25×`) for three instant gifts:
> ```text
>   Gain drops 4× (100× -> 25×)  ==>  Distortion drops 4×!
>                                ==>  Output resistance drops 4×!
>                                ==>  Damping Factor jumps 4× (0.8 -> 3.2)!
> ```
> **What you hear:** Flip NFB ON and muddy bass snaps **tight and punchy**; turn
> up the **Presence** knob (shunting treble feedback through `C_pres`) and
> cymbals/guitars leap forward with glossy shimmer! **Classic wiring disaster:**
> Swap the two speaker-transformer wires backward, and negative feedback flips
> into **positive feedback** — instant ear-splitting **motorcycle squeal**! Fix:
> reverse those two leads!

---

## Lab 7: Phase Splitters — Cathodyne vs. Long-Tailed Pair (LTP)

> **Deep dive & live lab:** Read the full
> [Lab 7 Junior Guide](tube-phase-splitter-junior-guide.md) (seesaw analogy,
> Cathodyne `0.0%` auto-balance vs. LTP `~29×` gain, `Rp2` trim trick, C# quickstart)
> or open [tube-phase-splitter-lab.html](../interactive/tube-phase-splitter-lab.html).

Push-pull output tubes need two mirror-image inputs (`+` and `−`) whose sum
stays flat at `0 V`. A **Cathodyne** uses just one triode with equal `56 kΩ`
plate and cathode resistors for automatic `0.0%` balance (`0.97×` gain), while
a **Long-Tailed Pair (LTP)** pairs two triodes over a shared tail resistor
`R_tail` for massive `~29×` drive swing — balanced down to `0.0%` by trimming
`Rp2` slightly larger (`~109 kΩ` vs. `100 kΩ`) or using a huge tail resistor!

![Lab 7 plot showing balanced ±29 V Long-Tailed Pair outputs summing to 0 V on the left, and LTP balance error versus tail resistor for equal versus trimmed plate resistors on the right.](../figures/tube-lab-phase-splitter-plot.svg)

> **Kitchen-Table Breakdown (Lab 7 — The Two-Output Playground Seesaw):**
> Think of the **Cathodyne** as a single pipe with two identical `56 kΩ` meters
> — one above the plate, one below the cathode. Because the **exact same
> current** flows through both meters, when the top voltage drops `−10.0 V`, the
> bottom voltage MUST rise `+10.0 V` (`−10 + 10 = 0.0 V`, **`0.0%` error** — no
> gain, though!). Need huge `+29 V` and `−29 V` muscle to roar into `EL34`s?
> The **Long-Tailed Pair (LTP)** links two triodes over a shared `R_tail`
> seesaw! Because Tube 2 has slightly less swing when `Rp1 = Rp2 = 100 kΩ`,
> bumping **`Rp2` up to `109 kΩ`** makes both outputs match down to **`0.0%`**!
> **What you hear:** An unbalanced phase splitter lets **`H2` hum & lopsided
> grit** sneak back into your push-pull output stage — trimming `Rp2` snaps
> the stereo image back to crystal-clean symmetry!

---

## Lab 8: Power Supply, Rectifier "Sag" & `100/120 Hz` Hum Filtering

> **Deep dive & live lab:** Read the full
> [Lab 8 Junior Guide](tube-power-supply-sag-junior-guide.md) (water-tower
> analogy, `120 Hz` ripple formula, Silicon vs. `5AR4` vs. `5U4GB` sag table,
> SPICE transient netlist) or open
> [tube-power-supply-sag-lab.html](../interactive/tube-power-supply-sag-lab.html).

Real `B+` rails come from rectifying wall AC into big reservoir capacitors
(`C1`) followed by `CRC` decoupling (`R_filt + C2`) that scrubs `3.1 Vpp` of
`120 Hz` sawtooth hum down to `< 0.08 Vpp` for sensitive `ECC83` preamps.
Swapping stiff **Silicon diodes** (`−3 V` chord dip) for a vintage **`5U4GB`
vacuum-tube rectifier** (`−31 V` chord sag!) creates the chewy, breathing
natural compression loved by blues guitarists!

![Lab 8 plot showing 3.1 Vpp 120 Hz B+1 sawtooth ripple scrubbed to 0.08 Vpp at preamp B+2 on the left, and B+ voltage sag during a loud guitar chord across Silicon, 5AR4, and 5U4GB rectifiers on the right.](../figures/tube-lab-power-supply-plot.svg)

> **Kitchen-Table Breakdown (Lab 8 — The Water Tower & Blues "Sag"!):**
> Wall power flips `60` times per second (`120` half-wave bumps per second after
> full-wave rectification!). Reservoir cap `C1` catches those `120 Hz` splashes
> like a water tank, still leaving a tiny `3.1 Vpp` surface ripple — then `R_filt`
> + `C2` scrub that ripple down **`39×`** (`3.1 Vpp ÷ 0.08 Vpp = 38.8×`) so
> sensitive `ECC83` preamps stay whisper-quiet!
> **What you hear:**
> - **Silicon diodes (`−3 V` dip):** Rock-solid, razor-tight metal & HiFi punch!
> - **`5U4GB` tube rectifier (`−31 V` sag!):** When you slam a big blues chord,
>   the power supply gently dips and recovers — creating **chewy, singing,
>   natural compression**!
> - **Dried-out / tiny `C1`/`C2` filter cap:** Instant loud **`120 Hz` "bzzzz"
>   background hum** even with volume turned to zero! Fix: fresh `47–100 µF`
>   filter caps!

---

## Lab 9: Signal Levels, Volume Pots & Treble Bleed ("Bright Cap")

> **Deep dive & live lab:** Read the full
> [Lab 9 Junior Guide](tube-volume-bright-cap-junior-guide.md) (audio signal
> ladder from `5 mV` phono to `1 V` line, why `R_th` peaks at `50%`, bright-cap
> balance formula & SPICE `.AC` test) or open
> [tube-volume-bright-cap-lab.html](../interactive/tube-volume-bright-cap-lab.html).

At `50%` rotation, a `1 MΩ` volume knob creates a peak `250 kΩ` Thevenin
source resistance driving the next `ECC83`'s `100 pF` Miller capacitance —
rolling off treble right at `6.4 kHz` (`−5.4 dB` at `10 kHz`)! Adding a `100 pF`
**Treble Bleed** cap across the pot's upper leg restores dead-flat response,
while a larger `680–1000 pF` cap creates the sparkling **Fender Bright Switch**!

![Lab 9 plot showing pot Thevenin resistance peaking at 250 kOhm for a 1 MOhm guitar pot versus 25 kOhm for a 100 kOhm HiFi pot on the left, and normalized treble response with 0 pF, 100 pF bleed, and 680 pF bright cap on the right.](../figures/tube-lab-volume-bright-plot.svg)

> **Kitchen-Table Breakdown (Lab 9 — Why Halfway Volume Kills Your Sparkle!):**
> Why does turning a `1 MΩ` volume knob to `5` (`50%`) sound duller than `10`?!
> At `50%`, the wiper sees `500 kΩ` going UP to the source **in parallel** with
> `500 kΩ` going DOWN to ground:
> ```text
>   R_th at 50% = 500 kΩ || 500 kΩ = 250 kΩ!  (Peak resistance!)
>   Paired with ECC83's 100 pF Miller cap:
>   f_c = 1 / (2π × 250,000 × 100e-12) = 6,366 Hz (~6.4 kHz!)
> ```
> At `10 kHz`, your shimmering treble already plunged **`−5.4 dB`**! Soldering
> one tiny **`100 pF`** Treble-Bleed cap across the top half of the knob lets
> high notes skip that `250 kΩ` traffic jam (`dead-flat!`), while **`680 pF`**
> turns it into a **sparkling Fender Bright Switch**! (And HiFi amps avoid the
> problem completely by using a `100 kΩ` pot: `R_th = 25 kΩ` → `f_c = 63.7 kHz`!)

---

## Lab 10: Safe Operating Area (SOA) & Plate Dissipation

> **Deep dive & live lab:** Read the full
> [Lab 10 Junior Guide](tube-soa-dissipation-junior-guide.md) (frying-pan
> analogy, `70%` Class AB rule, 6-tube datasheet limits, screen & heater
> warnings, C# & SPICE `.MEAS` smoke-detector checks) or open
> [tube-soa-dissipation-lab.html](../interactive/tube-soa-dissipation-lab.html).

SPICE won't stop you from pushing `59 W` into a `25 W` `EL34` — in hardware,
that melts the tube in seconds (**"red-plating"**)! Learn the `Vp × Ip = P_max`
hyperbola, bias Class AB power tubes at **`<= 70%` of `P_max`** (`~17.5 W`
for `EL34`), and drop a 1-line `.MEAS OP plate_watts` smoke detector into every
netlist you simulate!

![Lab 10 plot showing EL34 plate curves with the shaded red danger zone above 25 W and 70% safe dashed curve on the left, and maximum plate dissipation ratings across six tubes from 300B to ECC83 on the right.](../figures/tube-lab-soa-dissipation-plot.svg)

> **Kitchen-Table Breakdown (Lab 10 — The Frying-Pan Redline Rule!):**
> Inside a vacuum, there is NO air to cool the metal plate — heat can ONLY glow
> away as infrared light! Every single volt × amp turns straight into heat:
> ```text
>   Plate Heat (Watts) = Vp × Ip
>   EL34 Maximum Redline = 25.0 W   -->   70% Class AB Safe Target = 25 × 0.70 = 17.5 W!
>   Example at Vp = 400 V:  Safe idle current = 17.5 W ÷ 400 V = 43.8 mA per tube!
> ```
> **What happens if you ignore SOA:** SPICE happily simulates `400 V × 148 mA =
> 59.2 W` without complaining — build that in real life and your `EL34` plate
> glows bright **cherry red** in 15 seconds, melts its glass seal, and blows
> your amp's fuse! Always check `Vp × Ip <= 0.70 × P_max`!

---

## Lab 11: Vinyl Phono Preamp & RIAA Equalization (`3180 / 318 / 75 µs`)

> **Deep dive & live lab:** Read the full
> [Lab 11 Junior Guide](tube-riaa-phono-junior-guide.md) (tiny-groove analogy,
> `50 / 500 / 2122 Hz` corners, dual-`ECC83` passive RIAA topology, `MM` vs.
> `MC` FAQ & SPICE `.AC` netlist) or open
> [tube-riaa-phono-lab.html](../interactive/tube-riaa-phono-lab.html).

Vinyl records cut bass by `−20 dB` (so needles stay in the groove!) and boost
treble by `+20 dB` (to bury surface hiss). Two `ECC83` gain stages plus a
precision 4-part RC network tuned to **`3180 / 318 / 75 µs`** apply the exact
mirror image — lifting a `5 mV` turntable cartridge to a flat, audiophile
`0.5 V` HiFi line signal!

![Lab 11 plot showing vinyl recording cut, ECC83 RIAA playback mirror curve, and dead-flat 0 dB combined output on the left, plus RIAA accuracy errors when bass or treble capacitors drift on the right.](../figures/tube-lab-riaa-phono-plot.svg)

> **Kitchen-Table Breakdown (Lab 11 — Decoding the Three Secret Vinyl Numbers!):**
> If record makers carved full-strength bass into a plastic LP, the wiggly
> groove would be so wide only 3 minutes of music would fit on a whole album! So
> they shrink bass (`−20 dB`) and boost treble (`+20 dB`) when pressing the
> disc. Where do `3180 / 318 / 75 µs` come from? Plug each microsecond number
> into `f = 1 / (2π × τ)`:
> ```text
>   3180 µs  -->  1 / (2π × 0.003180) =    50.0 Hz  (deep bass boost corner!)
>    318 µs  -->  1 / (2π × 0.000318) =   500.5 Hz  (midrange leveling shelf!)
>     75 µs  -->  1 / (2π × 0.000075) = 2,122.0 Hz  (treble hiss-cut corner!)
> ```
> **What you hear:** Plug a turntable into a regular AUX input (no RIAA), and
> your favorite record sounds **whisper-quiet, razor-thin, and screechy-tinny**!
> Run it through a dual-`ECC83` RIAA preamp (`5 mV × 100 = 0.5 V` at `1 kHz`),
> and lush, warm, full-range vinyl magic snaps straight into focus!

---

## Lab 12: Real-Time SPICE `.TRAN` (`METHOD=FIXEDTRAP` & Breakpoint-Free `Wave`)

> **Deep dive & live WebAudio lab:** Read the full
> [Lab 12 Junior Guide](tube-realtime-tran-junior-guide.md) (flipbook companion
> resistor formula `G = 2C/dt`, why `PWL` breakpoints choked audio, and C# `Wave`
> quickstart) or open
> [tube-realtime-tran-lab.html](../interactive/tube-realtime-tran-lab.html).

At a fixed audio step `dt = 20.83 µs` (`48 kHz`), `.OPTIONS METHOD=FIXEDTRAP`
replaces every capacitor with a constant resistor `R_eq = dt / (2C)` plus one
memory current source `I_hist` — preserving exact treble resonance Q while
breakpoint-free `O(1)` `Wave` speeds up WAV re-amping **`6.5×`**!

![Lab 12 plot comparing exact analog 5 kHz audio resonance against FixedTrapezoidal and artificially damped FixedEuler at 48 kHz on the left, and showing the 6.5x speedup of breakpoint-free Wave plus FixedTrap on the right.](../figures/tube-lab-realtime-tran-plot.svg)

> **Kitchen-Table Breakdown (Lab 12 — The 48,000-fps Cinema Flipbook!):**
> A capacitor stores charge over continuous time (`I = C × dV/dt`), which sounds
> like scary calculus. Watch how `FIXEDTRAP` turns calculus into 4th-grade
> arithmetic at a fixed audio frame rate (`48,000` frames/sec → `dt = 1 / 48,000
> = 20.83 µs`):
> ```text
>   Every capacitor C becomes ONE fixed resistor:  R_eq = dt / (2 × C)
>   Example for a 22 nF coupling cap at 48 kHz:
>     R_eq = 20.83 µs ÷ (2 × 22 nF) = 473.5 Ω  +  one tiny memory arrow (I_hist)!
> ```
> **Why you can HEAR the difference:** Sloppy `FixedEuler` artificially dulls
> sparkling `5 kHz` speaker resonances like wet cotton in your ears, while
> `FIXEDTRAP` keeps the exact crisp ringing Q — AND removes slow `PWL`
> breakpoint queues for a **`6.5×` speed boost**!

---

## Lab 13: Newton-Raphson & Native `KorenTriode` / `KorenPentode` Stamps

> **Deep dive & live matrix X-ray:** Read the full
> [Lab 13 Junior Guide](tube-newton-koren-junior-guide.md) (laser-pointer tangent
> analogy, quadratic convergence table, and `r.UseCustomComponents()` C#
> quickstart) or open
> [tube-newton-koren-lab.html](../interactive/tube-newton-koren-lab.html).

Analytic partial derivatives (`gm`, `gp`, `gpg2`, `g2m`) shoot a straight
tangent onto the load line so SPICE converges to `< 1 µV` in **2–3 guesses**
(1–2 guesses when warm-started from the previous audio sample!). Compiling tubes
into native C# `KorenTriode` / `KorenPentode` components eliminates 8–11
sub-entities and internal `X`/`E1` nodes, running pure `SpiceSharp` `.TRAN`
**`3.1×` faster**!

![Lab 13 plot showing three Newton-Raphson tangent shots converging onto the ECC83 100 kOhm load-line operating point on the left, and comparing 11 behavioral subcircuit entities against 1 native C# KorenPentode component on the right.](../figures/tube-lab-newton-koren-plot.svg)

> **Kitchen-Table Breakdown (Lab 13 — Finding a Curved Dot in 3 Laser Shots!):**
> Resistors are straight lines (easy to solve in 1 step!), but a Koren vacuum
> tube bends smoothly. How does SPICE find the exact voltage where the curved
> tube crosses the straight resistor load line? **Newton-Raphson** aims a
> straight **tangent line** (using the tube's exact slope `gm` and `gp`) from
> its first guess, jumps to where that straight line hits the load line, and
> repeats! Because accuracy **squares** every jump (`0.1 V → 0.01 V → 0.0001 V →
> < 1 µV`), it nails the answer in **2–3 guesses** — and **only 1–2 guesses**
> during live audio because the voltage barely moved from `20.83 µs` ago!
> Replacing an 11-piece text subcircuit with **1 native C# `KorenPentode`**
> cuts all overhead and runs pure `SpiceSharp` **`3.1×` faster**!

---

## Lab 14: Static Waveshaper + FIR vs. Live Full `.TRAN` (Blocking Distortion & Bloom)

> **Deep dive & WebAudio bloom test:** Read the full
> [Lab 14 Junior Guide](tube-blocking-distortion-junior-guide.md) (`CC` diode
> charging physics, Tweed vs. modern rock time constants & `.TRAN` netlist) or
> open [tube-blocking-distortion-lab.html](../interactive/tube-blocking-distortion-lab.html).

When a hard guitar strum pushes Stage 2's grid positive, `IG1` grid current
charges coupling capacitor `CC` negative — sliding DC bias colder during the
attack and blooming back open over `τ = RG × CC` (`10–50 ms`), something no
frozen memoryless lookup-table waveshaper can reproduce!

![Lab 14 plot showing coupling capacitor CC charging negatively during a 4.5 Vpk guitar pick burst and blooming back over 25 ms on the left, and showing the resulting horizontal bias shift of the ECC83 transfer curve on the right.](../figures/tube-lab-blocking-distortion-plot.svg)

> **Kitchen-Table Breakdown (Lab 14 — Why Real Tube Amps "Breathe" Under Your Pick!):**
> Cheap guitar plugins use a frozen lookup table ("if input = `X`, always output
> `Y`"). Real tubes have **memory**! When you strike a loud power chord, positive
> grid peaks turn `G` into a one-way valve (`IG1`), pumping extra negative
> charge onto coupling capacitor `CC`! Now the tube's resting bias temporarily
> slides colder (`−1.5 V → −3.5 V`), squeezing the initial pick attack — then
> slowly **blooms back open** as `CC` drains through `RG`:
> ```text
>   Recovery time τ = RG × CC   (e.g., 470 kΩ × 47 nF = 22.1 milliseconds!)
> ```
> **What you hear:** That unmistakable **spongy, singing, elastic "bloom"** on
> vintage Tweed and Plexi amps when a hard chord swells into sustain!

---

## Lab 15: Oversampling (`1×` / `2×` / `4×`) & Nyquist Harmonic Aliasing

> **Deep dive & blind bend ear test:** Read the full
> [Lab 15 Junior Guide](tube-aliasing-oversampling-junior-guide.md) (racquetball
> Nyquist mirror math, why post-cabinet filters cannot undo aliasing & `192 kHz`
> `.FOUR` netlist) or open
> [tube-aliasing-oversampling-lab.html](../interactive/tube-aliasing-oversampling-lab.html).

Overdriven tube harmonics above `24 kHz` (`48 kHz ÷ 2`) bounce backward into the
audible band as out-of-tune metallic "digital fizz" that moves *down* when you
bend a string *up*! Running SPICE `.TRAN` at `2×` (`96 kHz`) or `4×` (`192 kHz`)
pushes Nyquist out to `48–96 kHz`, suppressing audible fizz by **`> 45 dB`**!

![Lab 15 plot showing true teal tube harmonics versus folded orange alias spikes for a clipped 3.5 kHz note at 48 kHz on the left, and showing over 45 dB of audible fizz suppression with 2x and 4x oversampling on the right.](../figures/tube-lab-aliasing-oversampling-plot.svg)

> **Kitchen-Table Breakdown (Lab 15 — The Racquetball Wall Inside Digital Audio!):**
> Digital audio at `48 kHz` can ONLY represent frequencies up to half its sample
> rate (**Nyquist = `48 ÷ 2 = 24 kHz`**). Even though your ears can't hear
> `31.5 kHz`, heavy tube clipping creates harmonics that high — and watch what
> happens when the 9th harmonic of a `3.5 kHz` guitar note hits that `24 kHz`
> wall:
> ```text
>   True 9th harmonic = 9 × 3.5 kHz = 31.5 kHz  (7.5 kHz PAST the 24 kHz wall!)
>   Bounces straight back inside:  48.0 - 31.5 = 16.5 kHz!  (Out-of-tune digital fizz!)
>   Bend the string UP to 3.7 kHz: 9 × 3.7 = 33.3 kHz -> alias drops DOWN to 14.7 kHz!
> ```
> **What you hear:** At `1× (48 kHz)`, high lead guitar bends get a weird
> **metallic, robotic, downwards-whistling ring** that NO cabinet filter can
> erase afterward! Flip on **`2× (96 kHz)` or `4× (192 kHz)`** oversampling
> (pushing the wall to `96 kHz`), and the fizz drops **`> 45 dB`** into pure,
> silky analog sustain!

---

## Lab 16: The Schur-Complement Trick — Shrinking a 30-Node Amp into a `2×2` Puzzle

> **Deep dive & live MNA knob projection:** Read the full
> [Lab 16 Junior Guide](tube-schur-mna-junior-guide.md) (Thévenin black-box
> projection `Z_pp = Pᵀ A⁻¹ P`, `stackalloc` Newton loop & `6 µs` live pot
> updates) or open
> [tube-schur-mna-lab.html](../interactive/tube-schur-mna-lab.html).

Because all resistors, pots, and `2C/dt` capacitors are linear, pre-projecting
`A⁻¹` onto just the `M` nonlinear tube ports (`M = 2..12`) shrinks a `34×34`
amplifier solve to a stack-allocated port system — matching `SpiceSharp` to
**`89–126 dB`** at **`1.7%–12.4%` CPU** @ `48 kHz`!

![Lab 16 plot comparing full MNA matrix size N against reduced nonlinear tube port count M across five amplifiers on the left, and showing 1.7% to 12.4% live 48 kHz CPU load on the right.](../figures/tube-lab-schur-mna-plot.svg)

> **Kitchen-Table Breakdown (Lab 16 — Summarizing 30 Rooms Onto One Sticky Note!):**
> Inside a 34-node tube amp, **90% of the parts are boring straight-line
> resistors and `2C/dt` capacitors** whose math NEVER changes unless you turn a
> knob! Only the `2` to `12` tube pins bend nonlinearly. Instead of re-solving a
> giant `34×34` equation grid `48,000 × 3 = 144,000` times per second, the
> **Schur Complement** does the boring linear algebra **ONCE** and collapses the
> entire resistor/capacitor web into a tiny `M × M` resistance table (`Z_pp`)
> connecting just the tube pins!
> **What you feel:** **Exact `SpiceSharp` physics (`89–126 dB` match!)** at a
> feather-light **`1.7%–12.4%` CPU**, with smooth `6 µs` live knob tweaks and
> zero audio dropouts!

---

## Lab 17: `43%` Ultra-Linear Screen Taps (`KT88`) & `SRPP` Totem-Pole (`ECC88`)

> **Deep dive & continuous tap morpher:** Read the full
> [Lab 17 Junior Guide](tube-ultralinear-srpp-junior-guide.md) (`0% → 43% → 100%`
> Blumlein/Hafler screen tap table, transformerless `ECC88 SRPP` headphone OTL
> & elevated-heater tip) or open
> [tube-ultralinear-srpp-lab.html](../interactive/tube-ultralinear-srpp-lab.html).

Tapping an output transformer at **`43%`** for Screen Grid `G2` keeps `~88%` of
pentode wattage while slashing distortion and output impedance like a triode —
while stacking two `ECC88` triodes in **`SRPP`** drives `300–600 Ω` studio
headphones directly without an output transformer!

![Lab 17 plot sweeping KT88 screen transformer tap from 0% pentode through the 43% Ultra-Linear sweet spot to 100% triode on the left, and comparing ECC88 SRPP totem-pole gain against a single common-cathode stage into 300 Ohm headphones on the right.](../figures/tube-lab-ultralinear-srpp-plot.svg)

> **Kitchen-Table Breakdown (Lab 17 — Two Classic Audiophile Teamwork Tricks!):**
> 1. **`43%` Ultra-Linear (`KT88`):** Wiring Screen Grid `G2` to `0%` (`B+`)
>    gives loud Pentode watts with higher distortion; wiring `G2` to `100%` (`P`)
>    gives sweet Triode clarity at half wattage. David Hafler proved that **`43%`
>    of the transformer winding** hits the exact mathematical sweet spot: **`~88%`
>    of full pentode power** with triode-like low distortion and tight woofer
>    grip!
> 2. **`SRPP` Totem-Pole (`ECC88`):** How do you drive `300 Ω` audiophile
>    headphones *without* a heavy iron transformer (`OTL`)? Stack two `ECC88`
>    triodes vertically like two acrobats! While the bottom tube pulls down, the
>    top tube pushes up — delivering huge gain and crisp low-impedance drive
>    straight into headphones!

---

## Lab 18: Cold-Clippers (`SLO 39 kΩ`) & Pre-EQ vs. Post-EQ (`Dumble` Snubbers)

> **Deep dive & WebAudio voicing workbench:** Read the full
> [Lab 18 Junior Guide](tube-cold-clipper-pre-eq-junior-guide.md) (`39 kΩ`
> asymmetric cutoff shelf, Pre-EQ vs. Post-EQ feel, and `59×` Miller snubber
> comparison) or open
> [tube-cold-clipper-pre-eq-lab.html](../interactive/tube-cold-clipper-pre-eq-lab.html).

Parking an unbypassed **`39 kΩ`** cathode resistor under `ECC83` Stage 3 pushes
its idle bias right next to the `300 V` cutoff rail (`Vgk ≈ −3.1 V`) for tight,
even-harmonic-rich metal sustain — while moving the tone stack *before*
clipping and adding a Plate-to-Grid **Miller snubber (`22–180 pF`)** turns raw
fizz into silky vocal fusion lead!

![Lab 18 plot contrasting the asymmetric SLO 39 kOhm cold-clipper plate waveform against a 1.5 kOhm hot stage on the left, and comparing Plate-to-Cathode versus Plate-to-Grid Miller snubber frequency response on the right.](../figures/tube-lab-cold-clipper-pre-eq-plot.svg)

> **Kitchen-Table Breakdown (Lab 18 — Why `39 kΩ` Tightens Metal & `180 pF` Melts Fizz!):**
> Normal stages use `RK = 1.5 kΩ` (`Vgk ≈ −1.3 V`, centered cleanly). Mike
> Soldano shocked builders by sticking a massive **`39 kΩ`** unbypassed resistor
> under Stage 3! That shoves idle bias way cold (`Vgk ≈ −3.1 V`, hugging the
> `+300 V` cutoff rail!) so one half of every wave slices off asymmetrically —
> injecting rich even-harmonic **tight, snarling, non-muddy high-gain crunch**!
> Meanwhile, putting a tiny **`22–180 pF` snubber cap** from Plate straight back
> to Grid gets **multiplied `~59×` by the Miller effect** (acting like a huge
> `1–10 nF` smooth high-cut!) — melting harsh sandpaper fizz into **liquid,
> singing vocal lead tone**!

---

## Lab 19: Output & Power Transformers (`OPT` Real Iron & `PT` `VA` Sizing)

> **Deep dive & dual interactive workbench:** Read the full
> [Lab 19 Junior Guide](tube-output-power-transformer-junior-guide.md) (Steinmetz
> `L_pri`/`L_leak`/`C_w` model, SE air-gap vs. PP DC cancellation, `4/8/16 Ω`
> taps, multi-winding `PT` SPICE netlist, `1.6×` cap-input `VA` rule & `50/60 Hz`
> flux!) or open
> [tube-output-power-transformer-lab.html](../interactive/tube-output-power-transformer-lab.html).

Real **Output Transformers (`OPT`)** add finite primary inductance (`L_pri` bass
cutoff), leakage inductance + winding capacitance (`L_leak` + `C_w` treble limit
cured by interleaving!), and SE air gaps to stop DC saturation — while real
**Power Transformers (`PT`)** must supply `HV B+` (derated `~1.6–1.8×` for narrow
capacitor-input current spikes!), `6.3 V` heaters, and isolated `5 V` rectifier
filaments without saturating on `50 Hz` mains!

![Lab 19 plot showing real output transformer Bode bandwidth across HiFi interleaved, guitar 10 H, and un-interleaved k=0.990 designs on the left, and power transformer capacitor-input RMS current spikes versus choke-input current on the right.](../figures/tube-lab-output-power-transformer-plot.svg)

> **Kitchen-Table Breakdown (Lab 19 — Real Iron Isn't Magic, It's Copper & Magnetism!):**
> - **Why cheap Output Transformers sound boxy:** Too little primary inductance
>   (`L_pri`) starves deep bass (`20–50 Hz`), while loose winding coupling
>   (`k = 0.990` instead of interleaved `0.999+`) leaves big leakage inductance
>   (`L_leak`) that chokes sparkling highs! And single-ended amps carry steady DC
>   current in one direction, so they need a thin paper **air gap** in the iron
>   core so the magnet never gets "full" (saturated)!
> - **Why a `30 W` amp needs a giant `~195 VA` Power Transformer:** Your amp
>   only sends `30 W` to the speaker, **but** tubes waste efficiency heat,
>   glowing `6.3 V` + `5 V` heaters burn `~30–40 W` continuously, AND capacitor-
>   input rectifiers gulp power in tall skinny spikes that heat copper **`1.6–1.8×`**
>   harder than smooth DC! Skimp on `PT` `VA` rating and your transformer runs
>   blistering hot and hums!

---

## What If I Change a Part? (5 Classic Whole-Amp Beginner Mistakes & 1-Step Fixes)

Before you jump into any individual lab, scan these 5 real-world "Why does my
amp sound weird?!" situations — each links directly to the lab that fixes it:

1. **Mistake 1 — "My amp is super quiet and lacks punch, even though the tubes are fine!"**
   - **Likely culprit:** Missing Cathode Bypass Cap `CK` (**Lab 1** — cuts stage gain in half from `61×` to `32×`!), OR mismatched Output Transformer speaker tap (**Lab 3**).
   - **1-step fix:** Add `CK = 22 µF` across `RK` for full gain, and match your `8 Ω` speaker to the `8 Ω` OPT tap!
2. **Mistake 2 — "All the deep bass vanished — my guitar/HiFi sounds like a tiny tin can!"**
   - **Likely culprit:** Coupling Capacitor `Cc` is way too small (`2 nF`, cutting everything below `157 Hz` — **Lab 5**), OR you plugged a vinyl turntable into a line input without RIAA EQ (**Lab 11**)!
   - **1-step fix:** Bump `Cc` up to `22–47 nF` (or turn on the `3180/318/75 µs` RIAA stage for vinyl!).
3. **Mistake 3 — "My tone sounds bright at `10`, but gets muddy and dark the moment I turn Volume down to `5`!"**
   - **Likely culprit:** A `1 MΩ` volume pot hits peak `250 kΩ` source resistance at `50%`, combining with `ECC83`'s `100 pF` Miller cap to chop highs at `6.4 kHz` (**Lab 9**)!
   - **1-step fix:** Solder a `100 pF` Treble-Bleed cap (or `680 pF` Bright Cap) across the pot's upper leg!
4. **Mistake 4 — "Loud high-gain bends have a weird robotic/metallic whistle moving DOWN when I bend UP!"**
   - **Likely culprit:** Running heavy clipping `.TRAN` at `1× (48 kHz)` lets ultrasonic harmonics bounce backward off the `24 kHz` Nyquist wall (**Lab 15**)!
   - **1-step fix:** Switch your simulation to `2× (96 kHz)` or `4× (192 kHz)` oversampling (`dt = 5.2 µs`)!
5. **Mistake 5 — "My simulation looks awesome in SPICE, then I built it and the `EL34` glowed cherry-red!"**
   - **Likely culprit:** Forgot the **Lab 10 SOA check** — SPICE has no smoke detector!
   - **1-step fix:** Check `Vp × Ip <= 0.70 × P_max` (`<= 17.5 W` for Class AB `EL34`) before powering up real glass!

---

## Wait, I'm Still Confused! (6 Honest Beginner Whole-Amp Questions)

- **Do I have to memorize all 19 labs in exact order before building or simulating an amp?**
  Not at all! Start with the **4-Lab Roadmap** at the top that matches your
  interest (Guitar, HiFi, or DSP Programming). Every lab stands on its own with
  an interactive browser playground you can poke and play with!
- **Wait — why do guitar amps love `CK = 1 µF`, `5U4GB` sag, `39 kΩ` cold-clippers, and NO feedback, while HiFi amps want the EXACT opposite?**
  Because a **HiFi amp** tries to be an invisible window showing the original
  recording cleanly (`0.06% THD`, tight `DF = 3.2`, stiff Silicon supply, `43%`
  Ultra-Linear), whereas a **guitar amp** IS a musical instrument whose job is
  to color, compress, scoop (`500 Hz`), and sing with rich overdrive!
- **Why do Labs 12–16 exist if `SpiceSharp` already simulates tube circuits?**
  Standard adaptive SPICE is fantastic for offline engineering plots, **but**
  playing a live electric guitar through SPICE requires solving every single
  sample in `< 20.8 µs` (`48 kHz`) with zero stuttering! Labs 12–16 explain the
  exact engineering breakthroughs (`FIXEDTRAP`, native C# Koren stamps, `4×`
  oversampling, and Schur reduction) that make real-time playable SPICE audio
  possible on an ordinary laptop!
- **Why does every tube schematic keep showing `100 kΩ` on plates and `1.5 kΩ` on cathodes for `ECC83`?**
  Because `ECC83` loves idling near `~0.8–1.0 mA` at `~160–175 V`! `1.5 kΩ × 0.88 mA = 1.32 V`
  bias and `100 kΩ × 0.88 mA = 88 V` drop land right in the dead center of
  `ECC83`'s clean operating zone — it's the "classic chocolate-chip cookie
  recipe" of tube design!
- **Can I really HEAR all 19 labs, not just look at graphs?**
  YES! Jump straight to [Hear Your Tubes! Stereo `.WAVE` Audio Lab](tube-audio-wave-lab.md)
  or launch the `.NET 10 WPF Tube Audio Studio` to hear all 20 amps live on your
  headphones!
- **What is the difference between a `100 kΩ` resistor and a `100 kΩ` pot?**
  A pot (**potentiometer**) is just a `100 kΩ` resistor with a sliding middle
  finger (**wiper**) connected to a plastic knob! Turning the knob slides that
  finger from the bottom (`0%` volume) up to the top (`100%` volume).

---

## 30-Second Sanity Check (Predict Before Peeking!)

Guess each one before peeking — you'll be amazed how much you just learned!

1. **Puzzle 1 (Lab 1 Self-Bias):** An `ECC83` pulls `1.00 mA` through a `1.5 kΩ` cathode resistor `RK`, while its grid sits at `0.0 V`. What is `Vgk`?
   <details><summary>Click to peek at the answer</summary>
   `Vk = 1.00 mA × 1.5 kΩ = +1.50 V`. Then `Vgk = Vg − Vk = 0.00 V − 1.50 V =` **`−1.50 V`** — automatic negative bias with zero battery!
   </details>

2. **Puzzle 2 (Lab 3 Gearbox Math):** You have an `8 Ω` speaker and a transformer with turns ratio **`N = 20`**. What reflected impedance `Z_primary` does the power tube see?
   <details><summary>Click to peek at the answer</summary>
   Use `Z = N² × 8 Ω`: `20 × 20 = 400`, then `400 × 8 Ω =` **`3,200 Ω` (`3.2 kΩ`)**!
   </details>

3. **Puzzle 3 (Lab 9 Treble Thief):** At what volume-knob setting (`0%`, `50%`, or `100%`) does a `1 MΩ` volume pot steal the MOST treble when driving an `ECC83`?
   <details><summary>Click to peek at the answer</summary>
   Right at **`50%`**, where the upper `500 kΩ` and lower `500 kΩ` sit in parallel to hit peak **`250 kΩ`** Thévenin resistance (`f_c = 6.4 kHz`)!
   </details>

4. **Puzzle 4 (Lab 10 Smoke Detector):** An `EL84` has a `12 W` maximum plate rating (`P_max = 12 W`) and runs at `Vp = 250 V`, `Ip = 48 mA` (`0.048 A`). How many watts is its plate dissipating right now?
   <details><summary>Click to peek at the answer</summary>
   `250 V × 0.048 A =` **`12.0 W`** — right at `100%` Class A single-ended limit (hot, classic Vox AC15 style — don't push it any higher!).
   </details>

5. **Puzzle 5 (Lab 15 Nyquist Wall):** You simulate heavy overdrive at `48 kHz` (`Nyquist = 24 kHz`), and a clipped guitar note creates a strong harmonic at **`29 kHz`**. Where does that `29 kHz` harmonic fold back inside your speakers?
   <details><summary>Click to peek at the answer</summary>
   Subtract from `48 kHz`: `48 kHz − 29 kHz =` **`19 kHz`** (or `5 kHz` past `24 kHz` bounces `5 kHz` back inside: `24 − 5 = 19 kHz`!) — audible aliasing fizz cured instantly by `2×`/`4×` oversampling!
   </details>

---

## Where to Go Next

- **Listen to real vacuum-tube `.WAVE` audio (and re-amp your own `.wav`/`.mp3` guitar tracks or play live via WASAPI!):**
  [.NET 10 WPF Tube Audio Studio GUI](../../../samples/tube-audio-studio/README.md) ·
  [Hear Your Tubes! Stereo `.WAVE` Audio Lab](tube-audio-wave-lab.md) ·
  [Runnable Stereo `.WAVE` Demo Netlist](../../../circuits/vacuum-tubes/tube-sound-wave-demo.cir)
- **Complete runnable tube cookbook circuits with schematics, verified plots & xUnit tests:**
  [Dual-ECC83 Passive RIAA Phono Preamp](../../../circuits/cookbook/custom-components/tube-riaa-phono-preamp/README.md) ·
  [ECC83 Guitar Overdrive + FMV Tone Stack](../../../circuits/cookbook/custom-components/tube-guitar-overdrive-preamp/README.md) ·
  [300B Single-Ended Triode HiFi Cookbook](../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md) ·
  [EL34 Push-Pull HiFi Cookbook](../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md) ·
  [Single-Ended EL84 Netlist](../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir)
- **All 12 tube curves & `.FOUR` tables:**
  [Vacuum Tube Characteristics and Curves](vacuum-tube-characteristics.md) ·
  [Full 12-Tube Animated Explorer](../interactive/vacuum-tubes-explorer.html)
