# Lab 12 Guide: How Real-Time SPICE `.TRAN` Works (`METHOD=FIXEDTRAP` & Breakpoint-Free `Wave`)

[Open Interactive Lab 12](../interactive/tube-realtime-tran-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 11: RIAA Phono](tube-riaa-phono-junior-guide.md) · [Lab 13: Newton & Native Koren →](tube-newton-koren-junior-guide.md)

**If you play live electric guitar through a `48 kHz` audio interface, your
computer has only `20.8 microseconds` (`1 ÷ 48,000 s`) to solve the entire
tube amplifier circuit before the next audio sample arrives!**

Beginners often wonder: *"Wait — capacitors and inductors follow differential
equations (`i = C · dV/dt`). How can SPICE do calculus 48,000 times a second in
real time — and why did loading a `.wav` file originally slow SPICE down?"*

This guide explains the two core tricks behind real-time SPICE audio in
`SpiceSharpParser`:
1. **Trapezoidal Companion Models** (`.OPTIONS METHOD=FIXEDTRAP`), which turn
   every capacitor and inductor into a **plain resistor + a 1-sample memory
   current source**!
2. **Breakpoint-Free `O(1)` `Wave` Interpolation**, which stops `wavefile=`
   sources from slamming the solver's brakes 48,000 times per second.

> **Play while you read!** Open the offline
> [Lab 12 Interactive Playground](../interactive/tube-realtime-tran-lab.html)
> to watch a capacitor transform into its companion resistor, toggle
> `FIXEDTRAP` vs. `EULER`, and **hear** the chime difference with WebAudio!

---

## 1. The Flipbook Analogy: Turning Calculus Into Ohm's Law

Imagine watching a movie at `48,000` frames per second (`dt = 20.83 µs` per
frame). Over one tiny `20.83 µs` slice of time, the current charging a
capacitor `C` (`i = C · dV/dt`) is just the average of its current at the
previous sample `n − 1` and the new sample `n`:

```text
(i[n] + i[n-1]) / 2   =   C * (v[n] - v[n-1]) / dt
```

Rearrange that one line to solve for the new current `i[n]`:

```text
i[n]   =   G_eq * v[n]   -   I_hist
where:
  G_eq    =  2 * C / dt                 (a plain constant conductance = 1 / R_eq!)
  I_hist  =  G_eq * v[n-1]  +  i[n-1]   (known "memory current" from last sample!)
```

**Look closely at what just happened:**
- **Zero calculus at runtime!** Inside step `n`, `G_eq` is just an ordinary
  resistor (`R_eq = dt / 2C`) and `I_hist` is just a known DC current source!
- If `dt` never changes (`.OPTIONS METHOD=FIXEDTRAP`), **every capacitor's
  `G_eq` resistor stays 100% constant for the entire song!**
- Compare that with 1st-order **Backward Euler** (`.OPTIONS METHOD=EULER`),
  which uses `G_eq = C / dt` and forgets `i[n-1]`. Forgetting `i[n-1]` leaks
  high-frequency energy on every tick — acting like a phantom muffler across
  your treble and transformer resonances!

![Lab 12 plot comparing exact analog 5 kHz audio resonance against FixedTrapezoidal and artificially damped FixedEuler at 48 kHz on the left, and showing the 6.5x speedup of breakpoint-free Wave plus FixedTrap on the right.](../figures/tube-lab-realtime-tran-plot.svg)

![Lab 12 architecture diagram showing fixed-step 48 kHz trapezoidal companion modeling (Geq = 2C/h) for zero-jitter real-time tube audio.](../figures/tube-lab-realtime-tran-diagram.svg)

---

## 2. Why `PWL` Breakpoints Choked Audio (And How `Wave` Fixed It)

Originally, `wavefile="guitar.wav"` loaded audio into a **Piecewise-Linear
(`PWL`)** table of `48,000` sharp corners per second.

In digital-logic SPICE simulations, sharp `PWL` corners are rare (`10` clock
edges), so SPICE registers a **breakpoint** at every corner:
1. Force the timestep to land *exactly* on the corner.
2. Drop integration accuracy down to **1st-order Backward Euler** right after
   the corner (in case the slope jumped!).
3. Shrink `dt` to a tiny fraction of a sample and ramp back up over 3–4
   extra sub-steps.

Doing that **48,000 times every second** meant SPICE was solving `~168,000`
order-1 steps per second of audio instead of `48,000` clean 2nd-order
Trapezoidal steps!

In `SpiceSharpParser`, `Wave` now implements `IWaveform` directly with **`O(1)`
array indexing (`index = (int)(time * sampleRate)`)** and **zero breakpoints**:
- Adaptive `.TRAN` and `.OPTIONS METHOD=FIXEDTRAP` glide smoothly across the
  audio samples at `1:1` speed — **`6.5×` faster** on WAV re-amping!

---

## 3. Quick Cheat-Sheet: Choosing Your `.TRAN` Method for Audio

| `.OPTIONS METHOD=...` | Companion `G_eq` | Treble / Resonance Accuracy | Best Use Case |
| --- | --- | --- | --- |
| **`METHOD=FIXEDTRAP`** | `2C / dt` *(constant!)* | **Exact 2nd-order** (zero artificial damping) | **Real-time 48–192 kHz audio** & uniform `.WAVE` rendering |
| **`METHOD=TRAP`** *(default)* | `2C / dt(t)` *(varies)* | **Exact 2nd-order** with automatic step shrinking | General analog circuits & mixed sharp pulses |
| **`METHOD=GEAR`** | 2nd-order BDF | L-stable Nyquist damping (tames stiff switch/choke ringing without Euler's treble loss — see [Solver Lab 14](solver-lab-14-bdf2-l-stability-junior-guide.md)) | Stiff switching supplies, chokes & live `DK-MNA Gear / BDF2` |
| **`METHOD=EULER`** | `C / dt` *(1st-order)* | **Heavy treble roll-off / Q loss** | Fast rough sanity checks only (avoid for HiFi audio!) |

---

## 4. Guided Exercises in Interactive Lab 12

Open [tube-realtime-tran-lab.html](../interactive/tube-realtime-tran-lab.html)
and try these four experiments:

1. **See the resistor inside every capacitor:** Drag `Capacitor C` from `10 nF`
   to `47 nF` at `48 kHz`. Watch `R_eq = dt / (2C)` drop from `1.04 kΩ` to
   `222 Ω`!
2. **Hear `FIXEDTRAP` vs. `EULER`:** Click **Story 3**, then click **🔊 Hear
   FixedTrap Chime** followed by **🔊 Hear Euler (Damped!)**. You will
   immediately hear how 1st-order Euler deadens the bell ring!
3. **Spot the `PWL` traffic jam:** Uncheck **Breakpoint-Free `O(1)` Wave** and
   look at the bottom timeline — three orange sub-step ticks appear inside
   every single audio sample!
4. **Test `96 kHz` (`2×`) Hi-Res:** Click **Story 4** (`96 kHz`). Notice the
   teal discrete dots sit dead-center on the true analog differential equation.

---

## 5. Run It Yourself in C# or SPICE

### SPICE Netlist: `FIXEDTRAP` vs. `EULER` on a `5 kHz` Presence Resonator

```spice
Compare exact FixedTrapezoidal ringing on a 5 kHz presence filter
.OPTIONS METHOD=FIXEDTRAP
VIN in 0 PULSE(0 1 0 1u 1u 5m 10m)
R1 in n1 25
L1 n1 out 50m
C1 out 0 20.26n
.TRAN 20.83u 1m
.MEAS TRAN peak_ring MAX V(out) FROM=50u TO=500u
.END
```

With `METHOD=FIXEDTRAP`, `peak_ring` reaches **`~1.77 V`** (matching the true
underdamped analog overshoot), whereas `METHOD=EULER` artificially crushes the
peak down near `~1.31 V`!

### C# Quickstart: Zero-Breakpoint In-Memory `Wave` + `FixedTrapezoidal`

You can feed any `double[]` audio buffer straight into a `VoltageSource` using
`Wave` and step `FixedTrapezoidal` at `48 kHz`:

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharp.Simulations.IntegrationMethods;
using SpiceSharpParser.CustomComponents.Analog;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Waveforms.Wave;

const int sampleRate = 48000;
var drySamples = new double[480]; // 10 ms @ 48 kHz
for (int i = 0; i < drySamples.Length; i++)
    drySamples[i] = 0.25 * Math.Sin(2.0 * Math.PI * 1000.0 * i / sampleRate);

var analog = AnalogSubcircuitLibrary.LoadBuiltIn(); // Uses native C# KorenTriode!
var circuit = new Circuit(
    new VoltageSource("VB", "b", "0", 250.0),
    new VoltageSource("VIN", "in", "0", new Wave(drySamples, sampleRate)),
    new Resistor("RP", "b", "p", 100_000.0),
    new Resistor("RK", "k", "0", 1_500.0),
    new Capacitor("CK", "k", "0", 22e-6));
analog.AddEcc83(circuit, "X1", "p", "in", "k");

var tran = new Transient("tran", new FixedTrapezoidal { Step = 1.0 / sampleRate, StopTime = 0.010 });
var vPlate = new RealVoltageExport(tran, "p");
int steps = 0;
foreach (int _ in tran.Run(circuit, Simulation.Exports))
    steps++;

Console.WriteLine($"Solved {steps} uniform 48 kHz steps; final V(p) = {vPlate.Value:F2} V");
```

---

## 6. Beginner FAQ

- **Why not just use explicit Forward Euler so we don't even need a matrix solve?**
  Tube circuits are **stiff**: tiny `1.6 pF` Miller capacitors (`τ ≈ nanoseconds`)
  live right next to `22 µF` cathode capacitors (`τ ≈ milliseconds`). Explicit
  Forward Euler blows up to infinity unless `dt < 1 nanosecond` (`1,000,000 kHz`!),
  whereas **A-stable `FixedTrapezoidal`** stays rock-solid at `48 kHz`!
- **Does `Wave` still work for `.OP` DC bias before `.TRAN` starts?**
  Yes! At `t = 0` (including standalone `.OP`), `Wave` automatically outputs
  `Samples[0]`, matching SPICE `PWL` `t = 0` bias behavior.
