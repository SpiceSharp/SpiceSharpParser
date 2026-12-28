# Hear Your Tubes! Stereo `.WAVE` Audio Lab, `.MP3`/`.WAV` Re-Amping & Live WASAPI `.TRAN`

[All 18 Junior Labs](tube-circuits-junior-labs.md) · [.NET 10 WPF Audio Studio GUI](../../../samples/tube-audio-studio/README.md) · [Lab 12: Real-Time `.TRAN`](tube-realtime-tran-junior-guide.md) · [Lab 14: Blocking Bloom](tube-blocking-distortion-junior-guide.md) · [Lab 15: Oversampling](tube-aliasing-oversampling-junior-guide.md) · [`.WAVE` Reference](wave.md)

**Plots and `.FOUR` tables tell your brain what `H2` warmth and `H3` crunch
look like — but nothing beats putting on headphones and *hearing* (or playing
live guitar straight through!) a vacuum-tube circuit in real time!**

`SpiceSharpParser` combines:
1. **Breakpoint-free `O(1)` `wavefile=` audio input** + **16-bit PCM `.WAVE`
   stereo export** (`6.5×` faster with `.OPTIONS METHOD=FIXEDTRAP` and native C#
   `KorenTriode` / `KorenPentode` components!), and
2. A zero-NuGet **.NET 10 WPF Tube Audio Studio**
   ([`samples/tube-audio-studio`](../../../samples/tube-audio-studio/README.md))
   with **20 real vacuum-tube amplifier circuits** (all 12 tubes in
   `standard-analog.lib`), **31 curated presets + persistent `[User]` presets**,
   `.wav`/`.mp3`/`.m4a`/`.flac`/`.wma` song playback up to 5 minutes, live
   audio-reactive circuit schematics, and a **low-latency Windows WASAPI Live
   Real-Time Engine** with **9 hot-swappable SPICE engines** (including
   **🚀 DK-MNA** `FixedTrap`/`Gear2`/`FixedEuler` up to `4× Ultra 192 kHz` and
   **🔬 Pure unmodified `SpiceSharp`** fixed & adaptive LTE `.TRAN`!).

![Stereo .WAVE tube audio demo showing zoomed A5 power chord Dry clean versus ECC83 overdrive plus 4.5 kHz cabinet filter on the left, and four verified cookbook tube voices from 0.02% THD RIAA phono to 36% THD guitar crunch on the right.](../figures/tube-wave-audio-comparison-plot.svg)

---

![Dual architecture diagram comparing offline SPICE .WAVE stereo re-amping against the live 4x oversampled WASAPI low-latency guitar rig in TubeAudioStudio.](../figures/tube-audio-wave-pipeline-diagram.svg)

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
[`circuits/vacuum-tubes/tube-sound-wave-demo.cir`](../../../circuits/vacuum-tubes/tube-sound-wave-demo.cir)
(see [Circuits README](../../../circuits/README.md) to scaffold `artifacts/CookbookDemo`):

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
[`wavefile=`](voltage-source.md#wave-file-input) and add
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

---

## 3. Hear Verified Tube Cookbook Voices

Drop a single normalizer + `.WAVE` line into any checked-in cookbook `.cir` file:

| Cookbook Recipe | What You Hear on Headphones | Quick `.WAVE` Line (add before `.END`) |
| --- | --- | --- |
| [Dual-`ECC83` RIAA Phono](../../../circuits/cookbook/custom-components/tube-riaa-phono-preamp/README.md) | `0.02%` THD — `+19 dB` warm bass restoration & crisp `−19 dB` hiss cut | `.WAVE "riaa-out.wav" 16 44100 V(out)` |
| [Balanced `EL34` Push-Pull HiFi](../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md) | `0.06%` THD (`H2 = 0.004%`!) — tight, effortless studio clarity | `BWAV w 0 V=max(-0.95,min(0.95,V(speaker)/12))` + `.WAVE "el34-pp.wav" 16 44100 V(w)` |
| [Single-Ended `300B` Triode HiFi](../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md) | `2.5%` `H2` warmth — lush, thick, golden harmonic sheen | `BWAV w 0 V=max(-0.95,min(0.95,V(speaker)/7))` + `.WAVE "300b-set.wav" 16 44100 V(w)` |
| [`ECC83` Guitar Overdrive + FMV](../../../circuits/cookbook/custom-components/tube-guitar-overdrive-preamp/README.md) | `36%` asymmetric blues-rock sustain with classic mid-scoop bite | `BWAV w 0 V=max(-0.95,min(0.95,V(out)/25))` + `.WAVE "guitar-od.wav" 16 44100 V(w)` |

---

## 4. Four Pro Tips for Real-Time & `.WAVE` SPICE Audio

1. **Normalize Inside `[-0.95, +0.95]`:** `±1.0 V` equals `0 dBFS` digital full
   scale ([`.WAVE` Statement](wave.md)); keeping headroom avoids hard PCM clipping.
2. **Always Pair Guitar Overdrive with a `4–5 kHz` Speaker Filter:** A simple
   `10 kΩ + 3.3 nF` low-pass (`f_c = 4.8 kHz`) tames raw preamp fizz into creamy
   cabinet tone.
3. **Use `.OPTIONS METHOD=FIXEDTRAP` for Uniform Audio Sampling:** Eliminates
   adaptive step-size jitter while preserving exact 2nd-order treble Q
   ([Lab 12](tube-realtime-tran-junior-guide.md)).
4. **Step High-Gain Overdrive at `2×` (`10.4 µs`) or `4×` (`5.2 µs`):** Prevents
   ultrasonic tube harmonics (`H7–H15`) from folding back as audible aliasing
   fizz on high guitar bends ([Lab 15](tube-aliasing-oversampling-junior-guide.md)).
