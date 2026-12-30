# Hear Your Tubes! Stereo `.WAVE` Audio Lab, `.MP3`/`.WAV` Re-Amping & Live WASAPI `.TRAN`

[Vacuum tubes](README.md) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [.NET 10 WPF Audio Studio GUI](../../../../samples/tube-audio-studio/README.md) · [Lab 12: Real-Time `.TRAN`](tube-realtime-tran-junior-guide.md) · [Lab 14: Blocking Bloom](tube-blocking-distortion-junior-guide.md) · [Lab 15: Oversampling](tube-aliasing-oversampling-junior-guide.md) · [`.WAVE` Reference](../wave.md)

**Plots and `.FOUR` tables tell your brain what `H2` warmth and `H3` crunch
look like — but nothing beats putting on headphones and *hearing* (or playing
live guitar straight through!) a vacuum-tube circuit in real time!**

`SpiceSharpParser` combines:
1. **Breakpoint-free `O(1)` `wavefile=` audio input** + **16-bit PCM `.WAVE`
   stereo export** (`6.5×` faster with `.OPTIONS METHOD=FIXEDTRAP` and native C#
   `KorenTriode` / `KorenPentode` components!), and
2. A zero-NuGet **.NET 10 WPF Tube Audio Studio**
   ([`samples/tube-audio-studio`](../../../../samples/tube-audio-studio/README.md))
   with **20 real vacuum-tube amplifier circuits** (all 12 tubes in
   `standard-analog.lib`), **31 curated presets + persistent `[User]` presets**,
   `.wav`/`.mp3`/`.m4a`/`.flac`/`.wma` song playback up to 5 minutes, live
   audio-reactive circuit schematics, and a **low-latency Windows WASAPI Live
   Real-Time Engine** with **9 hot-swappable SPICE engines** (including
   **🚀 DK-MNA** `FixedTrap`/`Gear2`/`FixedEuler` up to `4× Ultra 192 kHz` and
   **🔬 Pure unmodified `SpiceSharp`** fixed & adaptive LTE `.TRAN`!).

![Stereo .WAVE tube audio demo showing zoomed A5 power chord Dry clean versus ECC83 overdrive plus 4.5 kHz cabinet filter on the left, and four verified cookbook tube voices from 0.02% THD RIAA phono to 36% THD guitar crunch on the right.](../../figures/tube-wave-audio-comparison-plot.svg)

---

![Dual architecture diagram comparing offline SPICE .WAVE stereo re-amping against the live 4x oversampled WASAPI low-latency guitar rig in TubeAudioStudio.](../../figures/tube-audio-wave-pipeline-diagram.svg)

> **Everyday Intuition — What Is "Re-Amping" & Why Does Raw Overdrive Need a Speaker Filter?**
> * **Re-Amping = Recording your clean guitar ONCE, then "auditioning" 20 different tube amps later!** Instead of strumming the same riff 20 times, you feed a dry `.wav` recording directly into `wavefile=` and let SPICE play it through a Tweed Champ, a Plexi `EL34`, or a `300B` HiFi amp!
> * **Why the `4.5 kHz` Speaker Filter Matters (Try Hearing Both!):** A real `12"` guitar speaker naturally rolls off harsh harmonics above `4.5 kHz`. Without that filter (`RCAB + CCAB`), a heavily clipped tube stage sounds like an **angry swarm of bees**; turn the cab filter on and that exact same waveform melts into **creamy, album-ready rock crunch**!
> * **Quick Engine Picker (Worked Example):** Playing live guitar on a modest laptop? Use **`⚡ Fast Koren`** (`~1.5%` CPU) or **`🚀 DK-MNA 2×`** (`~5%` CPU, full dynamic capacitor bloom!). Want to compare against the pure textbook SPICE solver on a 5-second riff? Switch to **`🔬 Pure SpiceSharp FixedTrap`** and hear them match!

---

## If You're Still Confused, Start With These Six Sentences

1. **`.WAVE` turns SPICE transient samples into a real audio file.** Instead of
   only printing numbers, SpiceSharpParser writes the simulated voltage waveform
   into a `.wav` (or stereo `.WAVE`) you can play in any audio player.
2. **Offline re-amping is the easiest workflow.** You give the lab a dry `.wav`
   recording, run it through a tube-amp netlist sample-by-sample, and write a
   new processed `.wav`; the original file is untouched.
3. **Live WASAPI playback streams samples through the solver in real time.**
   Audio goes into a buffer, the fixed-step solver processes a block, and the
   result is sent to the sound card; buffer size controls latency.
4. **The pipeline is: input samples → tube circuit → solver → output samples.**
   Pickups, coupling caps, tube stages, tone stacks, output transformers, and
   cabinet filters all sit inside that signal path as SPICE components or
   filters.
5. **Sample rate and method matter.** Use a fixed step matched to the audio
   rate (`48 kHz` → `20.8 µs`), oversample nonlinear tube stages when needed,
   and avoid breakpoints that cause timing jitter.
6. **Listening complements measurements.** `.FOUR` tells you `H2/H3/THD` and
   `.MEAS` tells you levels, but playing the `.wav` reveals audible fizz,
   blocking bloom, cabinet tone, and whether a distortion recipe actually
   sounds musical.

### What This Lab Is NOT

- **Not a substitute for `.MEAS`/`.FOUR`.** Listening tells you what it sounds
  like; measurements tell you why and let you compare designs objectively.
- **Not "just turn any `.TRAN` run into audio."** Sample rate, fixed step,
  anti-alias filtering, and level clipping all matter; a sloppy export can
  click, alias, or distort for the wrong reason.
- **Not sample-rate independent.** A `48 kHz` real-time rig must finish each
  sample's circuit solve in `20.8 µs`; oversampling multiplies that work.
- **Not limited to clean HiFi demos.** The included voices range from
  ultra-clean RIAA phono (`~0.02%` THD) to deliberately overdriven guitar
  crunch (`~36%` THD), so you can hear both ends of the design space.
- **Not a promise that "tube" always sounds good.** The circuit, bias, speaker
  filter, and cab model determine the result; a bad model can sound harsh or
  broken.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Wait a second — how on Earth does an electronics math simulator like SPICE
actually make **real music come out of your headphones**?! Here is the entire
secret in three plain everyday steps:

### 1. What IS a `.wav` Audio File? (Just a List of Speaker Positions!)
When a speaker plays your favorite guitar riff, its paper cone simply moves
**forward (`+`) and backward (`−`)** thousands of times per second. A standard
`44.1 kHz` `.wav` file is literally nothing more than a **giant spreadsheet of
`44,100` numbers per second** between **`−1.0`** (cone pushed all the way back)
and **`+1.0`** (cone pushed all the way forward)!
- **`wavefile=` (Audio IN):** Tells SPICE to read that spreadsheet one row at a
  time and wiggle a virtual voltage source (`VIN`) in exact lockstep with your
  recorded guitar!
- **`.WAVE` (Audio OUT):** Tells SPICE to watch ANY wire in your tube circuit
  (like `V(tube_wav)`) and write down `44,100` voltage snapshots per second
  into a brand-new stereo `.wav` file you can double-click and listen to!

### 2. Why Do We Divide the Tube's Output by `85` Before Saving to `.WAVE`?
A real vacuum-tube plate swings wildly between **`−80 V` and `+80 V`**, whereas
digital `.wav` files have a strict brick ceiling at **`−1.0 V` and `+1.0 V`**
(called **`0 dBFS`**, full digital volume).
- If you poured `±80 V` straight into `.WAVE`, every number above `+1.0` would
  get chopped dead flat into brutal digital static!
- Dividing by `85` (`±75 V ÷ 85 = ±0.88 V`) shrinks that giant tube waveform
  gently so it fits snugly inside **`[−0.95, +0.95]`** — keeping 100% of the
  silky analog tube curve with zero ugly digital clipping!

### 3. Why Put Dry on the Left Ear and Tube Amp on the Right Ear?
Putting **`V(dry_wav)`** in the Left headphone ear and **`V(tube_wav)`** in the
Right headphone ear gives your brain an instant side-by-side comparison on the
exact same millisecond of music! You immediately hear how two glowing `ECC83`
tubes transform a thin, plucky clean electric guitar string into thick,
singing, sustained rock crunch!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (Every Audio &amp; SPICE Term Explained!) (click to expand)</strong></summary>

| Term / Symbol | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`.wav` / `16-bit PCM`** | Uncompressed audio file storing each wave snapshot as an exact whole number (`−32,768` to `+32,767`, mapped to `−1.0 V` to `+1.0 V`). | A crystal-clear raw photograph with zero blurry JPEG compression. |
| **`44,100 Hz` / `48,000 Hz`** | Sample rate — how many audio snapshots per second (`44.1 kHz` = music CD standard; `48 kHz` = studio/WASAPI standard). | Frames per second in a high-speed movie camera. |
| **`0 dBFS`** | **D**eci**B**els relative to **F**ull **S**cale — the `±1.0 V` digital ceiling inside a `.wav` file. Never cross `±1.0 V` (`±0.95 V` leaves safe breathing room!). | The maximum height of a doorway — duck slightly (`0.95`) so you never hit your head! |
| **`wavefile=` & `chan=0`** | SPICE input syntax reading a real `.wav` file (`chan=0` = Left channel; `amplitude=0.15` scales full-scale `±1.0` down to realistic `±150 mV` guitar-pickup volts!). | Plugging your recorded clean guitar cord straight into the amp's input jack. |
| **`O(1)` Breakpoint-Free** | Fast direct array lookup at every sample instead of building a giant slow piecewise-linear event list (`6.5×` speedup!). | Turning straight to page 42 instead of flipping pages 1 by 1 from the beginning. |
| **`METHOD=FIXEDTRAP`** | Locks SPICE to steady uniform audio timesteps (`dt = 22 µs` or `20.8 µs`) using accurate Trapezoidal integration. | Playing music with a rock-steady studio metronome. |
| **WASAPI** | Windows' built-in low-latency audio highway allowing you to strum a real guitar and hear the SPICE tube amp in milliseconds! | An express carpool lane straight to your sound card. |
| **`DI` (Direct Input)** | Clean, un-amped raw signal straight off your guitar's magnetic pickups (`~100–200 mV`). | Raw unseasoned ingredients before cooking. |
| **Re-Amping** | Playing a recorded `DI` guitar track back through different virtual (or real!) tube amps and speaker cabs. | Trying 20 different picture frames on the exact same photo. |
| **`DK-MNA` vs. `Fast Koren` vs. `Pure SpiceSharp`** | Three live engine speeds: **`Fast Koren`** (`~1.5%` CPU) uses fast waveshaper + speaker FIR; **`DK-MNA`** (`~2–10%` CPU) solves the full dynamic tube+capacitor circuit in real time; **`Pure SpiceSharp`** runs the textbook full SPICE solver! | Scooter (`Fast`), turbo sports car (`DK-MNA`), and lab reference truck (`Pure SpiceSharp`). |
| **`Variac (50%–115%)`** | Virtual wall-voltage dial scaling `B+` down for spongy vintage "brown sound" or up for crisp headroom. | Dimming or boosting the power flowing into the whole amp. |
| **Cab Filter (`RCAB + CCAB`)** | Simple `10 kΩ + 3.3 nF` low-pass filter (`f_c = 4.8 kHz`) mimicking how a heavy `12"` paper guitar speaker rolls off harsh ultrasonic fizz. | Putting a warm paper loudspeaker cone in front of raw tube fuzz. |
| **YIN Tuner / Noise Gate** | Stage tools built into the WPF studio: **YIN** detects your guitar string's exact pitch (`E-A-D-G-B-E`); **Noise Gate** mutes pickup hum when you stop playing. | A clip-on headstock tuner + automatic silence button between songs. |

</details>

---

## Visual Summary: How to Read the `.WAVE` Pipeline and Voice Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Offline and live audio pipeline](../../figures/tube-audio-wave-pipeline-diagram.svg) | Dual architecture: offline stereo `.WAVE` re-amping vs. live `4×` oversampled WASAPI low-latency guitar rig | Left: input WAV → tube netlist → processed WAV. Right: live input buffer → oversampled tube solver → WASAPI output buffer; notice the latency path and where oversampling/filtering sits. |
| [Processed audio and voice comparison](../../figures/tube-wave-audio-comparison-plot.svg) | Left: zoomed dry clean vs. `ECC83` overdrive plus `4.5 kHz` cabinet filter. Right: four cookbook tube voices with THD ranging from `0.02%` phono to `36%` guitar crunch | Left: read time horizontally and amplitude vertically — the dry wave is smooth; the overdriven wave is thicker/rounded and the cabinet filter removes harsh top end. Right: bar height/THD numbers compare clean and heavily overdriven voices. |

**How to read the pipeline diagram:** offline processing can take as long as it
needs, so it can use smaller steps or high oversampling; live processing must
keep every buffer under the audio deadline. **How to read the comparison
plot:** the left waveforms show *what changed in time* (clipping, filtering),
while the right bars show *how much harmonic distortion* each recipe produces.
A clean phono voice and a `36%` THD guitar voice are both valid — they are
different tools, not a quality ranking.

---

## 1. Launch the .NET 10 Tube Audio Studio (20 Amps + 9 Live WASAPI SPICE Engines)!

> ```powershell
> dotnet run -c Release --project samples/tube-audio-studio
> ```
>
> - **20 Authentic Tube Amplifiers (all 12 tubes in `standard-analog.lib`):**
>   `ECC83` Guitar Crunch + FMV · `5F1` Tweed Champ (`6V6GT`) · British Class A
>   `EL84` Top-Boost · Blackface `6L6GC` Push-Pull · `SLO` 4-Stage High-Gain
>   Metal (`39 kΩ` cold-clipper) · `5F6-A` Tweed Bassman · `JTM45` / Plexi 50W
>   `EL34` · Boutique Pre-EQ Fusion Lead (`180 pF` Miller snubber) · `42 V`
>   Starved-Plate Tube Fuzz · `SVT` All-Tube `KT88` Bass Rig · `ECC83` Clean
>   Preamp · `ECC82` Baxandall Console · Pultec-Style Passive LC EQ + `6SN7GT` ·
>   1950s `6SN7GT`/`12BH7A` Parafeed Broadcast Mic Preamp · `ECC88` SRPP
>   Headphone OTL · `300B` SET HiFi · Triode-Strapped `EL84` Micro-SET · `EL34`
>   Balanced Push-Pull · `KT88` `43%` Ultra-Linear · Dual-`ECC83` Passive RIAA
>   Phono.
> - **31 Presets, Real-SPICE Voicing & Analysis Plots:** Save/delete persistent
>   `[User]` presets, toggle instant **Snapshot A ↔ B** comparisons, sweep the
>   **⚡ Variac (`50%–115%` B+)**, **✨ Presence**, **6 real-SPICE Speaker
>   Cabinets**, **Bright Cap / `CK`** switches, and true-stereo **Room / Spring
>   Reverb** — while inspecting live `.OP`/SOA heat, `.AC` Bode hover cursor,
>   `.DC` Koren Transfer Curve, `.FOUR` harmonics, and glowing schematics.
> - **Offline Song Player (10 Built-In Tracks + `.mp3`/`.wav`/`.m4a`/`.flac`/`.wma`,
>   up to 5 minutes):** Renders a full 5-minute `44.1 kHz` stereo track in seconds
>   (`Fast Song Mode`) or continuous `2×` oversampled `DK-MNA` full `.TRAN`
>   (zero chunk-boundary pops), with instant Dry / Tube / Stereo A/B switching.
> - **🎛 Live (WASAPI) Tab (9 Hot-Swappable SPICE Engines + Stage Tools):**
>   Plug in a guitar/mic, loopback Windows audio, or loop a studio track and
>   hot-swap live across **`⚡ Fast Koren + Min-Phase FIR`** (`~1.5%` CPU),
>   **`🚀 DK-MNA`** (`FixedTrap`, `Gear/BDF2`, `FixedEuler` — `~2–10%` CPU @
>   `48 kHz`, `~37%` even at **`4× Ultra 192 kHz`** with `~6 µs` live MNA knob &
>   Variac updates!), and **5 pure unmodified `SpiceSharp` `.TRAN` engines**
>   (`FixedTrap`, `FixedEuler`, `Adaptive Trap`, `Adaptive Gear`, and
>   `Behavioral B-Src`), complete with an **Input Noise Gate**, **Chromatic YIN
>   Tuner**, and **Live Stereo WAV Recording** (`L = Dry DI`, `R = Tube Amp`).

Want a zero-GUI CLI stereo WAV demo instead? Run the checked-in netlist at
[`circuits/vacuum-tubes/tube-sound-wave-demo.cir`](../../../../circuits/vacuum-tubes/tube-sound-wave-demo.cir)
(see [Circuits README](../../../../circuits/README.md) to scaffold `artifacts/CookbookDemo`):

```powershell
dotnet run --project artifacts/CookbookDemo -- "$PWD/circuits/vacuum-tubes/tube-sound-wave-demo.cir" --custom
```

It synthesizes an **A5 electric guitar power chord** (`220 + 330 + 440 Hz`),
runs it through two `ECC83` stages + a `12BH7A` cathode follower + a `4.5 kHz`
cabinet filter, and writes `tube-dry-vs-crunch.wav` (**Left = Dry**, **Right =
Tube Crunch, `+4.7 dB` thicker sustain**).

---

## 2. Re-Amp Your *Own* `.wav` File (`6.5×` Faster with `METHOD=FIXEDTRAP`)!

Have a dry `16-bit 44.1/48 kHz` guitar riff (`my-dry-guitar.wav`)? Feed it into
[`wavefile=`](../voltage-source.md#wave-file-input) and add
**`.OPTIONS METHOD=FIXEDTRAP`** (see [Lab 12](tube-realtime-tran-junior-guide.md))
for exact uniform-step Trapezoidal integration with zero `PWL` breakpoint stalls:

```spice
Re-amp your own dry guitar WAV through an ECC83 overdrive preamp + speaker cab
.INCLUDE "standard-analog.lib"
.OPTIONS METHOD=FIXEDTRAP

VBPLUS bplus 0 280

* Breakpoint-free O(1) wavefile= source scaled to guitar pickup level (~150 mVpk)
VIN source 0 wavefile="my-dry-guitar.wav" chan=0 amplitude=0.15
RS source in1 10k
RG1 in1 0 1Meg

* Stage 1: ECC83 input with tight 2.2 uF bass shelf
RP1 bplus p1 100k
RK1 k1 0 1.5k
CK1 k1 0 2.2u
X1 p1 in1 k1 ECC83

* Preamp Gain divider (increase RGAIN2 for more crunch!) + 68k grid stopper
CC1 p1 gain_in 22n
RGAIN1 gain_in g2a 390k
RGAIN2 g2a 0 110k
RSTOP2 g2a g2 68k

* Stage 2: ECC83 asymmetric overdrive + 4.5 kHz guitar speaker cab filter
RP2 bplus p2 100k
RK2 k2 0 1.5k
CK2 k2 0 22u
X2 p2 g2 k2 ECC83
CCOUT p2 cab_in 47n
RCAB cab_in cab_out 10k
CCAB cab_out 0 3.3n
RLOAD cab_out 0 470k

* Normalize both stereo channels safely inside [-0.95, +0.95] full-scale PCM
BDRY dry_wav 0 V=max(-0.95, min(0.95, V(source) * 5.0))
BTUBE tube_wav 0 V=max(-0.95, min(0.95, V(cab_out) / 85.0))
RDRY dry_wav 0 100k
RTUBE tube_wav 0 100k

.TRAN 22u 2 0 22u
.WAVE "my-tube-reamp-stereo.wav" 16 44100 V(dry_wav) V(tube_wav)
.END
```

> **Pro speed tip in C#:** Compile with
> `new SpiceCompileOptions { ConfigureReader = r => r.UseCustomComponents() }`
> so `ECC83`, `EL34`, `KT88`, etc. run as native C# `KorenTriode` /
> `KorenPentode` components ([Lab 13](tube-newton-koren-junior-guide.md)) —
> cutting `.TRAN` runtime by another **`~3×`**!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Complete Re-Amp Netlist!) (click to expand)</strong></summary>

Every single line of that 38-line stereo re-amp circuit looks friendly once you
read it in plain English:

- **Header & Power:**
  - `Re-amp your own dry guitar WAV...` — Title line (human note).
  - `.INCLUDE "standard-analog.lib"` — Loads `ECC83` and the built-in tubes.
  - `.OPTIONS METHOD=FIXEDTRAP` — Tells SPICE: *"Use constant audio-rate steps with accurate Trapezoidal capacitor math — zero breakpoint hiccups!"*
  - `VBPLUS bplus 0 280` — Main high-voltage DC supply: **`+280 V`** on wire `bplus`.
- **Guitar Input Jack:**
  - `VIN source 0 wavefile="my-dry-guitar.wav" chan=0 amplitude=0.15` — Plays channel `0` (Left) of your `.wav` file, scaling `±1.0` full scale down to realistic guitar-pickup volts (**`±0.15 V` = `±150 mV`**)!
  - `RS source in1 10k` & `RG1 in1 0 1Meg` — `10 kΩ` input grid-stopper + `1 MΩ` grid-leak resistor referencing Stage 1's grid (`in1`) safely to `0 V` ground.
- **Stage 1 (Clean High-Gain Boost + Tight Bass):**
  - `RP1 bplus p1 100k` — `100 kΩ` plate load resistor turning current into big voltage swing.
  - `RK1 k1 0 1.5k` & `CK1 k1 0 2.2u` — `1.5 kΩ` self-bias resistor lifting `k1` to `+1.46 V` (making `Vgk1 = −1.46 V` automatically!), bypassed by **`2.2 µF`** so bass stays tight and punchy instead of muddy!
  - `X1 p1 in1 k1 ECC83` — First `ECC83` tube (`P = p1`, `G = in1`, `K = k1`).
- **Gain Knob & DC Blocker Between Stages:**
  - `CC1 p1 gain_in 22n` — `22 nF` coupling capacitor blocking Stage 1's `+183 V` DC wall while passing the AC guitar wiggle!
  - `RGAIN1 gain_in g2a 390k` & `RGAIN2 g2a 0 110k` — Acts like a `500 kΩ` Gain knob parked at `110 ÷ (390 + 110) = 22%` (`0.22×`). Raise `RGAIN2` (and lower `RGAIN1`) for heavier metal crunch!
  - `RSTOP2 g2a g2 68k` — `68 kΩ` grid-stopper resistor that teams up with Stage 2's positive-grid diode (`BGRID`) to create smooth rock overdrive AND blocks harsh ultrasonic radio fizz!
- **Stage 2 (Asymmetric Tube Overdrive + Speaker Cab Filter):**
  - `RP2`, `RK2`, `CK2` (`22 µF` full-range bypass!), `X2` — Second `ECC83` tube pushed hard into smooth asymmetric distortion!
  - `CCOUT p2 cab_in 47n` — Strips off Stage 2's `+183 V` DC wall before the speaker filter.
  - `RCAB cab_in cab_out 10k` & `CCAB cab_out 0 3.3n` — Our **`4.8 kHz` guitar speaker cab filter** (`1 / (2π × 10 kΩ × 3.3 nF) = 4,823 Hz`) smoothing jagged fizz into creamy rock crunch!
  - `RLOAD cab_out 0 470k` — Gentle load resistor representing the next studio mixer input.
- **Stereo PCM Normalizers & `.WAVE` Export:**
  - `BDRY dry_wav 0 V=max(-0.95, min(0.95, V(source) * 5.0))` — Multiplies tiny `±0.15 V` dry guitar up `5×` to `±0.75 V` (and safety-clamps inside `[-0.95, +0.95]`) for the **Left** ear!
  - `BTUBE tube_wav 0 V=max(-0.95, min(0.95, V(cab_out) / 85.0))` — Divides huge `±75 V` tube crunch down by `85×` to `±0.88 V` (inside `[-0.95, +0.95]`) for the **Right** ear!
  - `RDRY` & `RTUBE` (`100k`) — Simple load resistors on the two virtual audio probes so SPICE's math stays clean.
  - `.TRAN 22u 2 0 22u` — Simulates **`2` full seconds** in steady **`22 µs`** steps (right near `1 / 44,100 = 22.68 µs`!).
  - `.WAVE "my-tube-reamp-stereo.wav" 16 44100 V(dry_wav) V(tube_wav)` — Writes a real 16-bit, `44.1 kHz` **stereo** `.wav` file with Left = `V(dry_wav)` and Right = `V(tube_wav)`!
  - `.END` — End of netlist.

</details>

### Slow-Motion Freeze-Frame: Follow ONE Guitar Pick Strum Pin-by-Pin!

Let's hit **PAUSE** on ONE loud electric guitar chord (`±0.15 V` peak at
`source`) and watch the exact voltage at every node from guitar jack to
headphones!

```text
Freeze-Frame A — SILENCE / IDLE (Between Songs, VIN = 0.00 V):
  1. Input pin in1 = 0.00 V (held quietly to ground by RG1 = 1 MΩ).
  2. Stage 1 ECC83 draws ~0.97 mA through RK1 (1.5 kΩ) -> k1 = +1.46 V (Vgk1 = -1.46 V!).
  3. Drop across RP1 (100 kΩ) = 0.97 mA × 100 kΩ = 97.0 V -> Plate p1 = 280 - 97 = 183.0 V!
  4. Coupling cap CC1 blocks ALL 183.0 V DC -> gain_in = 0.00 V, g2 = 0.00 V!
  5. Stage 2 ECC83 also idles at ~0.97 mA -> k2 = +1.46 V, p2 = 183.0 V!
  6. Output cap CCOUT blocks ALL 183.0 V DC -> cab_out = 0.00 V!
  7. Both headphone channels sit dead silent: dry_wav = 0.00 V, tube_wav = 0.00 V!

Freeze-Frame B — POSITIVE PICK PEAK (+0.15 V arrives at source!):
  1. Left Headphone (Dry):  +0.15 V × 5.0 = +0.75 V  (clean bright pluck!).
  2. Stage 1 Input (in1):   +0.149 V (~+0.15 V).  Stage 1 boosts ~-60× (inverting!):
     - Plate p1 drops by ~-9.0 V:  183.0 V - 9.0 V = 174.0 V!
  3. After CC1 (gain_in):   DC stripped -> -9.0 V AC!
  4. Gain Divider (110k / 500k = 0.22):
     - g2a = -9.0 V × 0.22 = -1.98 V (~-2.0 V)!
  5. Stage 2 Grid (g2):     Cathode k2 is pinned at +1.46 V by CK2 (22 µF), so:
     - Vgk2 = -1.98 V - 1.46 V = -3.44 V!  -->  Slams into smooth SOFTPLUS CUTOFF!
     - Stage 2 pinches nearly shut -> Plate p2 swings gently UP toward +260 V (+77 V AC)!
  6. Cab Filter & Normalizer: +77 V smoothed by 4.8 kHz RCAB/CCAB, divided by 85
     --> Right Headphone (Tube) = +75 V ÷ 85 = +0.88 V (fat, rounded warm top!).

Freeze-Frame C — NEGATIVE PICK VALLEY (-0.15 V arrives at source!):
  1. Left Headphone (Dry):  -0.15 V × 5.0 = -0.75 V.
  2. Stage 1 Plate (p1):    Inverts UP by ~+9.0 V to 192.0 V -> gain_in = +9.0 V AC!
  3. Gain Divider (0.22):   g2a = +9.0 V × 0.22 = +1.98 V (~+2.0 V)!
  4. Stage 2 Grid (g2):     Compare g2a (+1.98 V) to Cathode k2 (+1.46 V):
     - +1.98 V - 1.46 V = +0.52 V POSITIVE!
     - BGRID DIODE TURNS ON! Grid draws current through RSTOP2 (68 kΩ), clamping
       the peak flat and slamming Plate p2 hard DOWN to ~105 V (-78 V AC)!
  5. Cab Filter & Normalizer: Harsh jagged edges above 4.8 kHz melt away in CCAB
     --> Right Headphone (Tube) ≈ -0.88 V (singing, asymmetric blues-rock sustain!).
```

---

### What If I Change a Part? (4 Concrete Everyday Re-Amping Scenarios & What You Actually Hear)

1. **Scenario 1 — Healthy Sweet Spot (Exact Netlist Above: `RGAIN2 = 110 kΩ`, `CCAB = 3.3 nF`, `/ 85.0`):**
   - **What you hear:** Left ear plays crisp clean guitar; Right ear erupts into **warm, thick, singing classic rock crunch** (`+4.7 dB` fuller sustain!) with zero harsh digital hiss!
2. **Scenario 2 — Beginner Mistake #1: Deleting the Speaker Cab Filter (`RCAB` + `CCAB`)!**
   - **What happens:** Heavy Stage 2 clipping generates strong jagged harmonics all the way up to `15–20 kHz` — which a real `12"` guitar speaker can't even reproduce, **but** your headphones CAN!
   - **What you hear:** An ultra-bright, piercing, **angry-swarm-of-bees chainsaw buzz** that hurts your ears!
   - **Simple 1-step fix:** Always keep `RCAB = 10 kΩ` + `CCAB = 3.3 nF` (`f_c = 4.8 kHz`) right after any overdriven guitar preamp!
3. **Scenario 3 — Beginner Mistake #2: Forgetting to Divide by `85` Before `.WAVE`!**
   - **What happens:** Writing `.WAVE "out.wav" 16 44100 V(cab_out)` feeds `±75 V` directly into a `±1.0 V` digital ceiling (`0 dBFS`). Everything above `+1.0 V` or below `−1.0 V` gets sliced dead flat into a solid square wave!
   - **What you hear:** **Horrible, deafening, broken-radio digital static** — completely wiping out all the delicate `ECC83` tube warmth!
   - **Simple 1-step fix:** Always wrap your output in `B... V=max(-0.95, min(0.95, V(node) / scale))` so peaks land cleanly near `±0.7–0.9 V`!
4. **Scenario 4 — Twisting the Virtual Gain Knob (`RGAIN2`) & Bass Cap (`CK1`)!**
   - **Lower `RGAIN2` to `22 kΩ` (keep total `500 kΩ`, so `RGAIN1 = 478 kΩ`):** Divider drops from `22%` to `4.4%` (`±0.4 V` into Stage 2) → **sparkling, chimey Fender clean** with gentle `H2` glow!
   - **Raise `RGAIN2` to `330 kΩ` (`RGAIN1 = 170 kΩ`) + `CK1 = 22 µF`:** Divider jumps to `66%` (`±6.0 V` slamming Stage 2!) + full deep bass hits overdrive → **thick, fuzzy, singing stoner-rock wall of sustain!**

---

## 3. Hear Verified Tube Cookbook Voices

Drop a single normalizer + `.WAVE` line into any checked-in cookbook `.cir` file:

| Cookbook Recipe | What You Hear on Headphones | Quick `.WAVE` Line (add before `.END`) |
| --- | --- | --- |
| [Dual-`ECC83` RIAA Phono](../../../../circuits/cookbook/custom-components/tube-riaa-phono-preamp/README.md) | `0.02%` THD — `+19 dB` warm bass restoration & crisp `−19 dB` hiss cut | `.WAVE "riaa-out.wav" 16 44100 V(out)` |
| [Balanced `EL34` Push-Pull HiFi](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md) | `0.06%` THD (`H2 = 0.004%`!) — tight, effortless studio clarity | `BWAV w 0 V=max(-0.95,min(0.95,V(speaker)/12))` + `.WAVE "el34-pp.wav" 16 44100 V(w)` |
| [Single-Ended `300B` Triode HiFi](../../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md) | `2.5%` `H2` warmth — lush, thick, golden harmonic sheen | `BWAV w 0 V=max(-0.95,min(0.95,V(speaker)/7))` + `.WAVE "300b-set.wav" 16 44100 V(w)` |
| [`ECC83` Guitar Overdrive + FMV](../../../../circuits/cookbook/custom-components/tube-guitar-overdrive-preamp/README.md) | `36%` asymmetric blues-rock sustain with classic mid-scoop bite | `BWAV w 0 V=max(-0.95,min(0.95,V(out)/25))` + `.WAVE "guitar-od.wav" 16 44100 V(w)` |

---

## 4. Four Pro Tips for Real-Time & `.WAVE` SPICE Audio

1. **Normalize Inside `[-0.95, +0.95]`:** `±1.0 V` equals `0 dBFS` digital full
   scale ([`.WAVE` Statement](../wave.md)); keeping headroom avoids hard PCM clipping.
2. **Always Pair Guitar Overdrive with a `4–5 kHz` Speaker Filter:** A simple
   `10 kΩ + 3.3 nF` low-pass (`f_c = 4.8 kHz`) tames raw preamp fizz into creamy
   cabinet tone.
3. **Use `.OPTIONS METHOD=FIXEDTRAP` for Uniform Audio Sampling:** Eliminates
   adaptive step-size jitter while preserving exact 2nd-order treble Q
   ([Lab 12](tube-realtime-tran-junior-guide.md)).
4. **Step High-Gain Overdrive at `2×` (`10.4 µs`) or `4×` (`5.2 µs`):** Prevents
   ultrasonic tube harmonics (`H7–H15`) from folding back as audible aliasing
   fizz on high guitar bends ([Lab 15](tube-aliasing-oversampling-junior-guide.md)).

---

## 5. Wait, I'm Still Confused! (6 Honest Beginner Audio & SPICE Questions)

- **Wait — can I feed a `.mp3` directly into SPICE's `wavefile=` command?**
  In plain SPICE netlists, `wavefile=` reads standard uncompressed **`.wav`**
  files (`16-bit` or `24-bit` PCM) so it can stream at `O(1)` speed with zero
  decoder overhead! If you want to play `.mp3`, `.m4a`, `.flac`, or `.wma`
  songs straight through all 20 tube amps without converting anything, just
  launch the **`.NET 10 WPF Tube Audio Studio`** (`dotnet run -c Release
  --project samples/tube-audio-studio`) — it decodes them automatically via
  Windows Media Foundation!
- **Why did the netlist use `.TRAN 22u 2 0 22u` (`22 µs`) for a `44,100 Hz` `.wav` file?**
  Divide `1 second` by `44,100` samples: `1 ÷ 44,100 = 0.00002268 s = 22.68 µs`!
  Picking `22u` steps just slightly finer than one CD audio sample so every
  `.WAVE` output sample is smoothly interpolated with zero jagged corners!
- **Why did `BDRY` multiply by `5.0`, while `BTUBE` divided by `85.0`?**
  Because the raw guitar signal (`V(source)`) is tiny (`±0.15 V`, so `× 5.0`
  lifts it to a comfortable `±0.75 V` headphone level!), whereas the amplified
  2-stage tube signal (`V(cab_out)`) is huge (`±75 V`, so `÷ 85.0` brings it
  down to `±0.88 V`!). Now both ears play at nearly equal loudness so you can
  fairly hear the **tone** difference instead of just "louder = better"!
- **If I play live guitar in the WPF Studio, which of the 9 engines should I pick first?**
  Start on **`🚀 DK-MNA (FixedTrap, 2×)`**! It runs at barely `~5%` CPU on a
  regular laptop, gives you genuine full-circuit dynamic capacitor bloom
  (blocking distortion + sag!), has `6 µs` glitch-free live knob turns, and
  eliminates digital fizz on high bends!
- **Wait — why does `tube-dry-vs-crunch.wav` say "`+4.7 dB` thicker sustain" if both peaks are normalized near `±0.88 V`?**
  Great ear question! Both waveforms have the **same maximum peak height**,
  **but** tube compression gently rounds off the sharp pick spike and lifts up
  the quiet decaying tail of the guitar chord — raising the *average* (RMS)
  body of the chord by `+4.7 dB` so it feels louder, fatter, and longer-lasting!
- **Can I accidentally damage my headphones or speakers with a SPICE `.wav` file?**
  Standard `.wav` files are capped strictly at `±1.0 V` (`0 dBFS`), so SPICE
  can never output `"280 V"` to your sound card! Still, always start with your
  headphone volume turned low the first time you test a brand-new high-gain
  circuit — just like walking up to a real guitar amp!

---

## 6. 30-Second Sanity Check (Predict Before Peeking!)

Guess each answer in your head before peeking!

1. **Puzzle 1 (Avoiding Digital Static):** Your tube amp output swings `±40 V` at `V(out)`. You want to export it cleanly with `.WAVE` so peaks land near `±0.80 V`. What number should you divide `V(out)` by inside your `BTUBE` normalizer?
   <details><summary>Click to peek at the answer</summary>
   Divide by **`50`**! Check: `40 V ÷ 50 =` **`0.80 V`** (safely inside `[-0.95, +0.95]`, zero digital clipping!).
   </details>

2. **Puzzle 2 (Fixing "Angry Bees" Overdrive):** You just rendered a scorching `ECC83` metal riff to `.wav`, put on headphones, and it sounds thin, fizzy, and painfully buzzy like angry wasps. What 2-part filter (`f_c ≈ 4.8 kHz`) did you probably forget before `.WAVE`?
   <details><summary>Click to peek at the answer</summary>
   The **guitar speaker cabinet low-pass filter** (`RCAB = 10 kΩ` + `CCAB = 3.3 nF`, rolling off harsh fizz above `4.8 kHz`)!
   </details>

3. **Puzzle 3 (Dialing More Crunch):** Look at the Gain divider in Section 2 (`RGAIN1 = 390 kΩ` on top, `RGAIN2 = 110 kΩ` to ground). If you want Stage 2 to distort **HEAVIER**, should you make `RGAIN2` **larger** (like `250 kΩ`) or **smaller** (like `25 kΩ`)?
   <details><summary>Click to peek at the answer</summary>
   **Larger** (like `250 kΩ`, with `RGAIN1 = 250 kΩ` so `250 ÷ 500 = 50%` instead of `22%`)! That passes more than double the voltage from Stage 1 into Stage 2 for thick, singing sustain!
   </details>

4. **Puzzle 4 (Stopping Bend Fizz):** Your high lead guitar solo sounds silky at low notes, but on high `3.5 kHz` string bends you hear weird metallic whistles at `44.1 kHz` (`22 µs`). What single change to `.TRAN` fixes it?
   <details><summary>Click to peek at the answer</summary>
   Oversample `4×` — change the `.TRAN` timestep from `22u` down to **`5.2u`** (`~192 kHz`), pushing Nyquist out to `96 kHz` so ultrasonic harmonics never fold back into your ears!
   </details>
