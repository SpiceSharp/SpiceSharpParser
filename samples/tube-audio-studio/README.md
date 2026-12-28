# SpiceSharpParser Tube Audio Studio (.NET 10 WPF GUI)

A standalone `.NET 10` Windows desktop workstation for auditioning, tuning, and
re-amping audio through **real SpiceSharpParser Koren vacuum-tube models**
(`.OP`, `.AC`, `.TRAN`, `.FOUR`, and `.WAVE`) with zero external NuGet
dependencies.

## Launch

From the repository root on Windows (`.NET 10 SDK` + Windows Desktop Runtime):

```powershell
dotnet run --project samples/tube-audio-studio
```

Run the headless verification smoke test across all 20 amplifier voices,
custom `.mp3`/`.wav` re-amping, the live real-time DSP path, and a muted WASAPI
stream on the default output device without opening a window:

```powershell
dotnet run --project samples/tube-audio-studio -- --smoke-test
```

## Features

- **20 Real Vacuum-Tube Amplifier Circuits** covering **all 12 vacuum tubes** in `standard-analog.lib` (`ECC83`, `12BH7A`, `ECC82`, `ECC81`, `6SN7GT`, `ECC88`, `300B`, `EL84`, `EL34`, `6L6GC`, `6V6GT`, `KT88`):
  1. **`ECC83` Guitar Crunch + FMV Tone Stack** (Dual `ECC83` + direct-coupled `12BH7A` cathode follower + FMV stack)
  2. **`5F1` Tweed Champ Single-Ended Combo** (`ECC83` → single-ended Class A `6V6GT` breakup)
  3. **British Class A `EL84` Top-Boost Chime** (`ECC83` → `12BH7A` follower → `100 kΩ / 50 pF` Top-Boost EQ → Class A `EL84`)
  4. **American Blackface `6L6GC` Clean / Blues Push-Pull** (`ECC83` → Blackface scoop EQ → dual `ECC81` LTP → matched `6L6GC` PP)
  5. **`SLO` 4-Stage Cascaded `ECC83` High-Gain Metal** (4 triode stages including iconic `39 kΩ` asymmetric cold-clipper + `12BH7A` CF + tight FMV)
  6. **`5F6-A` Tweed Bassman** (Dual `ECC83` → `12BH7A` CF → mid-forward `56 kΩ` Tweed stack → matched `6L6GC` push-pull)
  7. **`JTM45` / Plexi 50W Full Power Head** (Dual `ECC83` preamp → British FMV → matched `EL34` push-pull power roar)
  8. **Boutique Pre-EQ Fusion Lead** (`ECC83` → **pre-distortion** tone stack → `180 pF` Miller-snubbed `ECC83` OD → `6L6GC` SE)
  9. **42 V Starved-Plate Dual-`ECC83` Tube Fuzz** (`42 V` starved B+ rail + `100 kΩ` grid blocking + Big-Muff-style tilt/scoop fuzz EQ)
  10. **`SVT` All-Tube Bass Rig** (`ECC83` → deep `100 nF` Baxandall + mid contour → `ECC82` → matched `KT88/6550` push-pull)
  11. **`ECC83` Clean Studio Preamp** (with live Cathode Bypass `CK` switch to hear local negative feedback)
  12. **`ECC82` (`12AU7`) Studio Mastering Console Warmer** (dual low-µ `ECC82` + dead-flat-at-50% passive Baxandall EQ)
  13. **Pultec-Style Passive LC Program EQ + `6SN7GT`** (`80 Hz` shelf + `600 Hz` RLC dip + real `0.22 H` `8 kHz` resonant inductor air peak + `6SN7GT`/`12BH7A` makeup)
  14. **1950s Broadcast Mic Preamp** (octal `6SN7GT` → Baxandall contour → `15 H` parafeed transformer-coupled `12BH7A`)
  15. **`ECC88` (`6DJ8`) SRPP Totem-Pole OTL Headphone Amp** (stacked active-load Class A totem-pole driving `300 Ω` headphones directly)
  16. **`300B` Single-Ended Triode (SET) HiFi** (zero-feedback warm `H2` glow)
  17. **Triode-Strapped `EL84` Micro-SET HiFi** (`ECC81` driving an `EL84` with screen `G2` strapped to plate via `100 Ω`)
  18. **`EL34` Balanced Push-Pull HiFi** (matched pair cancelling `H2` / `H4`)
  19. **`KT88` 43% Ultra-Linear HiFi Power Amp** (octal `6SN7GT` driver + matched `KT88` pair with true 43% screen-tap feedback)
  20. **Dual-`ECC83` Passive RIAA Vinyl Phono** (`3180 / 318 / 75 µs` EQ)
- **31 Curated Presets + Persistent `[User]` Presets + `🎲 Surprise` + Instant `A ↔ B` Rig Compare:** Browse
  31 signature presets across Clean, Crunch, High-Gain Metal, Fuzz & Lo-Fi,
  Bass, Studio Mastering, and Audiophile HiFi; save or delete your own
  persistent `[User]` presets (`%LocalAppData%\SpiceSharpParser\TubeAudioStudio\user-presets.json`);
  step with `◀` / `▶`, roll a random rig with `🎲 Surprise`, lock the input track
  when browsing rigs (`🔒 Lock`), or store any two rigs into **Snapshot A / B**
  and toggle instantaneously (including mid-stream in Live WASAPI!).
- **Real SPICE Tone & Power Controls:**
  - **⚡ Variac (`50% – 115%` B+):** Scales every high-voltage B+ / screen rail in
    SPICE — dial down to `~72%` for spongy *Brown Sound* compression, watch the
    live `.OP` plate voltage and SOA heat drop, and sweep B+ rails continuously
    in real time inside the DK-MNA live engines without recompiling!
  - **✨ Presence / Brilliance (`0% – 100%`):** Passive real-SPICE `2.3 kHz`
    `±6 dB` shelf (dead flat at `50%`, `0 ms` live MNA updates).
  - **🔊 6 Real SPICE Speaker Cabinet Voicings:** `Bypass (Direct Flat)`,
    `1×8" Tweed Combo`, `2×12" British Open-Back (2.9 kHz RLC Chime)`,
    `4×12" Classic Rock`, `4×12" Modern Metal Tight (3.4 kHz Bite + 72 Hz Tight Cut)`,
    and `4×10" Deep Bass Rig (2.2 kHz)`.
  - **✨ Bright Cap Switch & `CK` Cathode Bypass Switch:** `0 ms` live MNA toggle
    switches (`RSW_BRT` / `RSW_CK`).
  - **🌊 True-Stereo Studio Room / Spring Reverb (`0% – 60%`):** Zero-allocation,
    sample-rate-invariant decorrelated stereo room / vintage amp spring reverb
    tail (completely bypassed at `0%`).
- **10 Built-In Musical Audition Tracks + Full 5-Minute `.mp3` / `.wav` Re-Amping:**
  Audition Rock Chords, Blues Groove, **Drop-D Metal Palm-Mute Chug**, **Funk
  Slap Bass (`41 Hz`)**, **Jazz Chord Melody**, Acoustic Arpeggio, **Studio Drum
  Bus (Kick + Snare + Hat)**, **Analog Poly-Synth Pad**, **Dynamic Touch-Attack
  Sweep**, a `440 Hz` reference tone, or browse / **drag-and-drop** any local
  **`.mp3`, `.wav`, `.m4a`, `.flac`, or `.wma`** song (up to 5:00).
- **Two Real SPICE Engines:**
  - **Fast Song Mode (`SPICE .OP/.AC/.DC + FFT`):** Characterizes the live
    circuit in SpiceSharpParser (`.OP` bias/SOA, `.AC` complex response, `.DC`
    Koren transfer curve, `.FOUR` harmonics) and processes a **full 5-minute
    `44.1 kHz` song in seconds**!
  - **Full SPICE `.TRAN` Mode (Continuous `2×` DK-MNA + Multi-Core Fallback):**
    Runs cycle-by-cycle Schur-complement `FixedTrapezoidal` `.TRAN` at `2×`
    half-band oversampling with zero chunk-boundary pops (`10–25×` faster than
    generic sparse `.TRAN`, with automatic fallback to multi-core crossfaded
    `SpiceSharp` `.TRAN`).
- **Full Music Player Deck & Live A/B Switching:** Play/Pause, Stop, continuous
  **Loop** mode, scrubbable song timeline (`0:03` up to `5:00`), click-to-seek
  on the full-song envelope, volume control, live playhead tracking, on-demand
  `25 ms` oscilloscope slicing from anywhere in a 5-minute track, and **instant
  seamless `Dry Clean ↔ Tube Amp ↔ Stereo A/B` switching mid-song**! Export
  Stereo A/B, Tube Mono, or Dry Mono `.wav` files anywhere on disk.
- **Live Audio-Reactive Circuit Visualizer (`🔌 Live Circuit Schematic`):**
  High-DPI vector schematics for all 20 topologies (triode/pentode symbols,
  chokes, FMV / Top-Boost / Blackface / Baxandall EQ networks, SRPP totem-pole
  loop, 43% Ultra-Linear screen taps, and passive RIAA network) that update
  resistor/capacitor values and `CK`/`Cab` switches live as you turn knobs,
  display measured `.OP` bias & SOA badges on the schematic, and animate tube
  bulb glow, rising electron streams, signal pulses, and Input/Output VU meters
  in sync with playback!
- **Live Engineering Telemetry & Plots:** Scrubbable `25 ms` oscilloscope zoom,
  `.AC` frequency response (`20 Hz – 25 kHz`) with **hover readout cursor**,
  exact SPICE `.DC` **Koren Transfer Curve** plot, `.FOUR` harmonic bar chart
  (`H2 – H7`), full attack-to-sustain envelope view, live **SOA Plate Heat**
  smoke-detector badge, and an instant live copy/save view of the exact
  generated `.cir` SPICE netlist.

## Live WASAPI Real-Time Engine (`🎛 Live (WASAPI)` tab)

Play a guitar, microphone, or any Windows audio **through the SpiceSharpParser
tube models in real time**, with zero external NuGet packages (pure Windows Core
Audio COM interop).

- **Inputs:** any capture endpoint (guitar interface, mic, line-in), **loopback**
  of any output device (re-amp Spotify / YouTube / your DAW), or the **Studio
  Track Loop** (the dry track from the last ⚡ render, perfect for knob tweaking
  without an instrument). Loopback into the same output device is blocked to
  prevent feedback.
- **Streaming:** event-driven WASAPI shared mode on a dedicated MMCSS
  "Pro Audio" thread; **⚡ Lowest** uses `IAudioClient3` to request the driver's
  minimum shared-mode engine period (as low as `2.67 ms` on drivers that support
  it, otherwise the driver default), or choose a fixed `3–40 ms` buffer. A
  drift-compensating ring buffer bridges independent capture/render clocks and
  counts under-/overruns.
- **Nine Hot-Swappable Live SPICE Engines (`LIVE SPICE ENGINE`):**
  1. **⚡ Fast Koren LUT + Min-Phase FIR (`.OP/.AC/.DC`):** input trim → `1×/2×/4×/8×`
     polyphase oversampling → SpiceSharpParser Koren `.DC` waveshaper table →
     decimation → SIMD **minimum-phase** FIR built from the circuit's `.AC`
     response → DC blocker → soft limiter (`~1–2%` CPU @ `48 kHz`). Knob changes
     re-solve `.OP/.AC/.DC` on a background thread and crossfade in over `20 ms`.
  2. **🚀 DK-MNA `.TRAN` · `FixedTrap` (Schur):** pre-factorized Schur-complement
     `FixedTrapezoidal` MNA solver (`FastKorenMnaTranSolver`, verified to
     `89–126 dB` equivalence against unmodified `SpiceSharp` `FixedTrapezoidal`),
     preserving full dynamic coupling-cap blocking distortion, Miller
     capacitances, chokes, and cathode-bias sag at `~2–14%` CPU @ `48 kHz`
     (Auto runs at `2×` `96 kHz`; supports `¼×`–`4×` `192 kHz`). Moving any knob
     or `CK`/`Cab` switch re-projects the MNA matrix in **`~6 µs`** without
     recompiling or losing capacitor charge.
  3. **🚀 DK-MNA `.TRAN` · `Gear/BDF2` (Schur L-Stable):** pre-factorized
     Schur-complement 2nd-order Backward Differentiation Formula
     ($G_C = 3C / (2\Delta t)$, $G_L = 2\Delta t / (3L)$) with L-stable Nyquist
     damping that tames choke/edge trapezoidal ringing while keeping 2nd-order
     treble clarity and `~6 µs` live MNA knob updates.
  4. **🚀 DK-MNA `.TRAN` · `FixedEuler` (Schur 1st-Order):** pre-factorized
     Schur-complement 1st-order Backward Euler ($G_C = C / \Delta t$,
     $G_L = \Delta t / L$, verified to `99–130 dB` equivalence against generic
     `SpiceSharp` `FixedEuler`) for instant A/B auditioning of 1st-order HF/Q
     damping across all 20 circuits.
  5. **🔬 SPICE `.TRAN` · `FixedTrap` (No DK-MNA):** runs **unmodified
     `SpiceSharp.Simulations.Transient`** (`FixedTrapezoidal`, full sparse MNA
     LU on every Newton iteration, zero Schur reduction) with native C#
     `KorenTriode` / `KorenPentode` components and `0 ms` direct live resistor /
     VCVS mutation.
  6. **🔬 SPICE `.TRAN` · `FixedEuler` (No DK-MNA):** runs unmodified
     `SpiceSharp.Simulations.Transient` with `FixedEuler` (`METHOD=EULER`) and
     native C# Koren tubes (full sparse MNA, zero DK-MNA).
  7. **🔬 SPICE `.TRAN` · `Adaptive Trap` (LTE, No DK-MNA):** runs unmodified
     `SpiceSharp.Simulations.Transient` with adaptive **`Trapezoidal`**
     (`METHOD=TRAP`, automatic LTE timestep control + rollbacks) using a
     breakpoint-free 1-sample-lookahead continuous waveform, reporting live
     average LTE steps/sample and rejected steps.
  8. **🔬 SPICE `.TRAN` · `Adaptive Gear` (LTE, No DK-MNA):** runs unmodified
     `SpiceSharp.Simulations.Transient` with adaptive **`Gear`** (`METHOD=GEAR`,
     variable-timestep 2nd-order BDF LTE control + rollbacks) and live LTE
     telemetry.
  9. **🧪 SPICE `.TRAN` · `Behavioral B-Src` (No DK-MNA):** runs unmodified
     `SpiceSharp.Simulations.Transient` (`FixedTrapezoidal`) compiled **without**
     `UseCustomComponents()`, executing `standard-analog.lib`'s pure SPICE
     `B`-source behavioral autodiff subcircuits directly (verified to `179–240 dB`
     against native C# Koren tubes!).
- **`.TRAN` Solver Rate Modes:** **⚡ Auto**, **`¼× Eco` (`12 kHz` Catmull-Rom
  upsampled)**, **`½× Safe` (`24 kHz`)**, **`1× Native` (`48 kHz`)**, **`2×
  Hi-Res` (`96 kHz`)**, and **`4× Ultra` (`192 kHz`)**.
- **Live Stage Utilities (`🎛 Live (WASAPI)` tab):**
  - **Pre-Amp Input Noise Gate:** Allocation-free hysteresis gate (`4 dB`
    hysteresis, smooth `1.5 ms` attack / `45–65 ms` release) to tame single-coil
    hum before high-gain tube stages.
  - **Chromatic YIN Pitch Tuner (`LiveTuner`):** Real-time guitar/bass pitch
    detector (`38 Hz – 1320 Hz`, sub-cent parabolic accuracy) running off the
    audio thread on the scope buffer.
  - **Live Stereo WAV Recording (`⏺ Rec`):** Capture a real-time stereo `.wav`
    with **Left = Dry DI** and **Right = Live Tube Amp** for instant re-amping.
- **Telemetry:** sample rate & engine period, estimated input→output latency,
  audio-thread DSP load (avg + peak), xruns, adaptive LTE step ratio & rejection
  counter, live SPICE bias/SOA & direct MNA pot-update counter, IN/OUT dBFS
  meters with peak hold, and a triggered live scope. The `🔌 Circuit` schematic
  VU meters and tube glow follow the live audio.
- **Measured (`--smoke-test`, 48 kHz):**
  - **Fast Koren+FIR (`4×` OS, 1920-tap FIR):** `~65–70×` faster than real time
    per voice (`~1.5%` WASAPI load).
  - **DK-MNA `.TRAN` (`FixedTrap` / `Gear2` / `FixedEuler` @ `48 kHz`):**
    `~2%` CPU on `ECC83 Clean`, `~10%` CPU on 3-tube `Guitar Crunch` (`~37%` CPU
    even at **`4× Ultra 192 kHz`**!), and `~30%` CPU on 5-tube `Blackface 6L6GC`.
  - **Pure SpiceSharp `.TRAN` without DK-MNA (`FixedTrap` / `FixedEuler` /
    `Adaptive Trap` / `Adaptive Gear`):** runs 1–3 tube circuits live at `1×`
    Native `48 kHz` (`~11–38%` CPU) and 5-tube `Blackface 6L6GC` at `½×` `24 kHz`
    (`~26–38%` CPU); pure `Behavioral B-Src` runs `1×` `48 kHz` on 1-tube amps
    (`~23%` CPU), `½×` `24 kHz` on 2–3 tube amps (`~30–37%` CPU), and `¼×`
    `12 kHz` on 5-tube `Blackface` (`~43%` CPU).

> Tip: use headphones with a microphone input, and set **Input Trim** so the IN
> meter peaks around `−6 dBFS` — that peak corresponds to the **Input Drive**
> knob's grid level in the SPICE model.

## Related Documentation

- [Hear Your Tubes! Stereo `.WAVE` Audio Lab](../../src/docs/articles/tube-audio-wave-lab.md)
- [Eighteen Hands-On Junior Vacuum-Tube & Real-Time SPICE Labs](../../src/docs/articles/tube-circuits-junior-labs.md)
- [17 Under-the-Hood `SpiceSharp` Solver Labs](../../src/docs/articles/spicesharp-under-the-hood-junior-labs.md)
- [Dual-ECC83 Passive RIAA Phono Cookbook](../../circuits/cookbook/custom-components/tube-riaa-phono-preamp/README.md)
- [Classic ECC83 Guitar Overdrive Cookbook](../../circuits/cookbook/custom-components/tube-guitar-overdrive-preamp/README.md)
