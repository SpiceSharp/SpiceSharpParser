# Solver Lab 15 Guide: Running Adaptive LTE `.TRAN` Live on a Locked `48 kHz` Audio Clock

[Open Interactive Lab 15](../../../interactive/solver-lab-15-live-adaptive-tran.html) · [All 17 Solver Labs](README.md) · [Deep-Dive Chapters: Timesteps](../timesteps.md) · [TubeAudioStudio](../../../../../samples/tube-audio-studio/README.md) · [← Lab 14: BDF2 & L-Stability](solver-lab-14-bdf2-l-stability-junior-guide.md) · [Lab 16: `.NOISE` & Adjoint `Yᵀ` →](solver-lab-16-noise-adjoint-matrix-junior-guide.md)

**Up through [Tube Lab 16](../../tubes/tube-schur-mna-junior-guide.md), live real-time SPICE audio relied on fixed-timestep solvers (`Δt = 20.83 µs`) and Schur-complement DK-MNA reduction.**

That raises an awesome systems-engineering question: **can you run unmodified, full sparse-MNA, adaptive-timestep `SpiceSharp` (`Trapezoidal` or `Gear` with Local Truncation Error step rejections and rollbacks!) LIVE on a locked `48 kHz` WASAPI audio clock — with ZERO DK-MNA and ZERO audio dropouts?**

**Yes!** In `TubeAudioStudio` (`RealtimeSpiceTranSession.cs`), pure unmodified `SpiceSharp` `Adapt-Trap` and `Adapt-Gear` stream live at **`11%–35%` CPU** with **`0/0` WASAPI xruns** at a `2.67 ms` period! Here are the **4 engineering breakthroughs** that make two incompatible clocks work together seamlessly.

> **Watch live rollbacks and break the lookahead window!** Open the offline
> [Solver Lab 15 Interactive Playground](../../../interactive/solver-lab-15-live-adaptive-tran.html)
> to trigger a mid-note `CK` bypass switch flip, watch red `✕` LTE rollbacks shrink `Δt`,
> disable **1-Sample Lookahead** to witness future-clamping distortion, and compare
> `¼×` Catmull-Rom vs. `1×` Native!

---

## If You're Still Confused, Start With These Six Sentences

1. **Audio sound cards (WASAPI) and adaptive SPICE `.TRAN` live in two incompatible time worlds.** WASAPI demands one exact sample every `20.833 µs` (`48 kHz`), while adaptive SPICE stretches `Δt`, rolls time *backward* on LTE rejections, and lands on uneven timestamps (`45.2 µs`, `56.5 µs`)!
2. **Trick 1 (Zero-Breakpoint 64-Sample Ring Buffer) feeds incoming guitar samples continuously with `Accept() { }` empty.** That avoids `48,000` breakpoint order-1 restarts per second AND lets LTE rollbacks safely re-read past samples via `ring[idx & 63]`!
3. **Trick 2 (`1`-Sample Lookahead = `20.83 µs`) pairs `targetTime = (n − 1)·Δt` with `MaxStep = Δt`.** That tiny imperceptible delay mathematically guarantees every candidate step AND rollback stays strictly inside `[oldest, latest]` — never probing a future audio sample that hasn't arrived yet!
4. **Trick 3 (Bounded `MaxSubSteps = 24` + Linear Output Resampling) keeps hard real-time deadlines safe.** Even during a violent mid-note switch flip, the audio thread never hangs, and output `V(ac_out)` is linearly interpolated onto the exact `48 kHz` grid!
5. **Trick 4 (Multi-Rate Scaling + `< 1 µs` Live Knob Updates) runs even 5-tube amps glitch-free.** Heavy 5-tube rigs run at `½×` (`24 kHz`, 4-tap cubic) or `¼×` (`12 kHz`, 4-point `C¹` Catmull-Rom), while live knobs mutate `Resistor.Parameters.Resistance` and call `Temperature()` right on the audio thread!
6. **Because `tran.Run(ckt, Simulation.Exports)` is a lazy C# `IEnumerable<int>` with `StopTime = 1e9` (`31.7` years!),** you simply call `enumerator.MoveNext()` on demand for endless zero-dropout live jamming!

### What This Lab Is NOT

- **Not adding noticeable latency.** `1` sample of lookahead at `48 kHz` is **`0.0208 milliseconds`** — `150×` smaller than a `3 ms` sound-card buffer and equivalent to standing `7 millimeters` further from your speaker!
- **Not forcing breakpoints on every audio sample.** Registering breakpoints at `48 kHz` kills adaptive integration order and triples CPU load; continuous interpolation inside `LiveAdaptiveWaveform` keeps `1.00` step/sample during smooth notes!
- **Not recompiling the `.cir` netlist when you turn a Gain or Tone knob.** Recompiling takes milliseconds and resets capacitor charges (loud pop!); mutating cached `Parameters` + `Temperature()` takes `< 1 µs` and is completely click-free!
- **Not sacrificing real SPICE LTE accuracy.** When you flip a live `CK` bypass switch, `SpiceSharp` genuinely triggers red LTE rollbacks, shrinks `Δt` to `3–6 µs` automatically, and glides right back to `20.8 µs` once the switch transient settles!
- **Not limited to `TubeAudioStudio`.** The 35-line `RingWave` + `IEnumerator.MoveNext()` pattern works in any .NET DSP plugin, synthesizer, or real-time hardware-in-the-loop simulator!

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine pairing **two completely different musicians** in a live rock band:
- **Drummer WASAPI (Locked `48 kHz` Metronome):** Hits a snare drum **every `20.83 microseconds` on the dot** — miss even ONE beat and the crowd hears an ugly crackle (audio xrun)!
- **Lead Guitarist Adaptive-SPICE (Elastic Virtuoso):** Plays smooth slow chords in giant relaxed strides, **then suddenly stops, rewinds 2 beats (`LTE Rollback!`), and shreds 8 super-fast tiny notes** whenever you stomp a distortion switch!

How do you keep a rigid metronome drummer and a time-rewinding elastic guitarist locked in **perfect live sync** with ZERO glitches? With **4 clever studio tricks**:

1. **The 64-Beat Sliding Sheet-Music Window (`RingWave`):**
   Keep the last `64` guitar samples sitting on a circular music stand (`ring[idx & 63]`). Whenever SPICE hits **Rewind (`LTE Rollback`)**, the past music is STILL sitting right there on the stand — no breakpoints needed!
2. **Stand ONE Beat Behind the Drummer (`1-Sample Lookahead` = `0.021 ms`!):**
   Suppose Beat `#10` just arrived from your guitar interface. If you ask SPICE to step all the way to Beat `#10`, SPICE might try stepping from Beat `9.8` by `+1.0` beat → landing on **Beat `10.8` — WHICH HASN'T HAPPENED YET!** Clamping `10.8` flat creates nasty staircase fuzz!
   Instead, ask SPICE to step only to **Beat `#9`** (`targetTime = (n − 1)·Δt`) while capping `MaxStep = 1.0 beat`! Since SPICE starts behind Beat `9` and can step at most `1.0` beat, it can NEVER peek past Beat `10` (which already arrived)! Cost: `20.8 microseconds` — shorter than the time sound takes to cross your fingernail!
3. **Never Shred Forever (`MaxSubSteps = 24`) + Smooth Landing:**
   Put a safety cap of `24` substeps per beat so a crazy switch spike never makes WASAPI miss its `2.67 ms` deadline, then connect SPICE's uneven landing dots cleanly right onto Beat `#9` with linear interpolation!
4. **Live Knob Turns Without Stopping the Band:**
   Keep direct pointers to each pot's C# `Parameters` and `ITemperatureBehavior` — twisting the Gain knob updates `Resistance` and calls `Temperature()` in **`< 1 µs`** without restarting the song!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every real-time audio & streaming SPICE term in Lab 15 decoded in plain English:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **WASAPI Clock (`48 kHz`)** | Windows low-latency audio engine requesting a fixed buffer (e.g., `128` samples every `2.67 ms`). | A strict studio metronome that never waits for anyone! |
| **Audio Xrun (Dropout)** | Buffer underrun when DSP takes longer than `2.67 ms` — heard as an ugly click, pop, or stutter! | Dropping a baton during a live relay race. |
| **64-Sample Ring Buffer (`idx & 63`)** | Power-of-two circular `double[64]` array using fast bitwise `& 63` wrap-around and zero heap allocations! | A 64-slot revolving lazy Susan holding the newest `1.33 ms` of input audio. |
| **Zero-Breakpoint `Accept() { }`** | Leaving `IWaveform.Accept()` empty so `SpiceSharp` doesn't restart to Order 1 on every single audio sample! | Letting a runner glide smoothly instead of coming to a dead stop every footstep. |
| **1-Sample Lookahead (`20.83 µs`)** | Pushing sample `n` first, then advancing the solver only to `targetTime = (n − 1)·Δt` with `MaxStep = Δt`! | Reading one word ahead on a teleprompter so you never stumble! |
| **Future-Clamping Glitch** | Staircase distortion caused when an adaptive probe asks for `t > latest` and gets clamped flat! | Guessing tomorrow's weather by freezing today's thermometer flat. |
| **`MaxSubSteps = 24`** | Hard ceiling on adaptive `MoveNext()` loops per audio sample, guaranteeing bounded worst-case CPU time! | A pit-stop timer preventing one wrench job from stalling the whole race. |
| **Linear Output Resampling** | Interpolating `V(out)` at exact `targetTime` between SPICE's uneven bracketing exports `(prevT, currT)`. | Reading exact altitude at mile `9.0` between GPS pins at `8.7` and `9.4`! |
| **4-Point `C¹` Catmull-Rom Spline** | Smooth cubic upsampler expanding `¼×` (`12 kHz`) SPICE samples cleanly back to `48 kHz` audio! | Drawing a smooth French curve through 4 control points. |
| **Lazy `IEnumerable<int>` (`MoveNext`)** | `tran.Run(ckt, Simulation.Exports)` pauses between steps and only computes the next microsecond on demand! | A video game frame generator that renders one frame per monitor refresh. |
| **`StopTime = 1e9` (`31.7` Years!)** | Setting `.TRAN`'s stop time to one billion seconds so a live audio session never runs out of time! | Buying a 31-year unlimited subway pass for live jamming. |
| **Live Knob `Temperature()` Hook** | Updating `Resistor.Parameters.Resistance` + calling `ITemperatureBehavior.Temperature()` in `< 1 µs` on the audio thread! | Turning a real physical guitar pot while the amp stays powered ON! |

</details>

---

## Visual Summary: How to Read Both Lab 15 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 15 Adaptive Audio Timeline & Live CPU Plot](../../../figures/solver-lab-15-live-adaptive-tran-plot.svg) | **Left:** Dual timeline showing evenly spaced `48 kHz` audio output ticks paired against uneven adaptive LTE substeps, red `✕` rollbacks during a `CK` switch flip, and exact linear resampling onto `targetTime`. **Right:** Measured live CPU load of pure unmodified `SpiceSharp` engines (`11.1%` 1-tube `Adapt-Trap` up to `43.2%` 5-tube `B-Source` at `¼×` — all well under `100%` real-time!). | Left: see how calm stretches take `1` SPICE step per sample (`9×` faster than real time!), while the sudden `CK` switch triggers automatic tiny LTE substeps without missing a single `48 kHz` output beat! |
| [Lab 15 Ring Buffer, 1-Sample Lookahead & Multi-Rate Diagram](../../../figures/solver-lab-15-live-adaptive-tran-diagram.svg) | **Left:** Visual layout of slots `n−4 .. n+2` in the 64-sample ring buffer proving mathematically why `currTime < (n−1)·Δt` plus `MaxStep = Δt` NEVER reaches the red `Future!` slots (`n+1, n+2`). **Right:** Three stacked runtime boxes (**Bounded `MaxSubSteps = 24`**, **Multi-Rate `1× / ½× / ¼×` Resamplers**, and **`< 1 µs` Live Knob `Temperature()` Hook**). | Left: follow the orange `latest = n·Δt` pointer one slot ahead of the teal `targetTime = (n−1)·Δt` arrow — that single slot is the entire mathematical safety shield! |

---

## 1. The Clock-Domain Conflict: Uniform WASAPI vs. Elastic Adaptive LTE

A sound card (WASAPI) demands **one exact sample every `20.833 µs` (`48,000` times per second)** on a hard real-time deadline (`2.67 ms` per `128`-sample buffer).

An adaptive SPICE transient solver (`Trapezoidal` / `Gear`), meanwhile, **marches to its own elastic clock**:
- On smooth audio waves, it wants to cruise at large steps (`20.83 µs`).
- The instant a tube clips hard or you flip a `CK` bypass switch (`10 MΩ → 0.05 Ω`), LTE shoots up — so `SpiceSharp` **rejects the step, rolls `method.Time` backward**, and tries tiny `3 µs → 6 µs → 12 µs` substeps!
- And its accepted timestamps (`45.2 µs`, `56.5 µs`, `68.0 µs`, `83.8 µs`) **almost never land squarely on `48 kHz` ticks**!

![Solver Lab 15 diagram showing the 1-sample lookahead ring buffer bridging a locked 48 kHz audio clock with uneven adaptive LTE substeps and rollbacks on the left, and measured pure SpiceSharp live CPU load on the right.](../../../figures/solver-lab-15-live-adaptive-tran-plot.svg)

![Solver Lab 15 diagram illustrating the 64-sample ring buffer with 1-sample lookahead safety proof on the left and bounded substeps, multi-rate resamplers, and live knob hooks on the right.](../../../figures/solver-lab-15-live-adaptive-tran-diagram.svg)

---

## 2. The 4 Tricks That Make Live Adaptive `.TRAN` Work (`RealtimeSpiceTranSession.cs`)

### Trick 1: Zero-Breakpoint 64-Sample Ring Buffer (`LiveAdaptiveWaveform`)
Remember [Tube Lab 12](../../tubes/tube-realtime-tran-junior-guide.md): registering a SPICE breakpoint at every audio sample forces order drops (`order → 1`) and triples step count! Instead, `LiveAdaptiveWaveform` stores incoming audio in a power-of-two **`64`-sample ring buffer** (`ring[index & 63]`) with an empty `Accept() { }` (zero breakpoints!). On every candidate step — *and every LTE rollback* — `Probe()` evaluates `method.Time` via exact continuous linear interpolation between adjacent samples:

```text
pos  = method.Time * sampleRate
idx  = (long)pos,   frac = pos - idx
V_in = ring[idx & 63] + (ring[(idx + 1) & 63] - ring[idx & 63]) * frac
```

### Trick 2: **1-Sample Lookahead (`20.83 µs`)** Paired with `MaxStep = solverDt`
Here is the subtle bug that breaks naive streaming bridges: if you push sample `n` and immediately ask an adaptive solver to reach `t = n · Δt`, a candidate step starting at `(n − 0.2) · Δt` with `step = Δt` probes **`(n + 0.8) · Δt`** — **0.8 samples into the future, which hasn't arrived from the audio buffer yet!** Clamping that probe flat injects nasty staircase clicks!

The cure costs just **1 sample (`0.021 ms` — completely imperceptible!)**:
1. Push newest sample at `writeIndex` (time `n · Δt`).
2. Set `targetTime = (writeIndex - 1) * solverDt` (1 sample behind the ring's newest write!).
3. Configure `MaxStep = solverDt` and `InitialStep = solverDt`.

Because `currExportTime < targetTime` before stepping and `MaxStep = Δt`, **every candidate `method.Time` probed during forward steps AND rollbacks is mathematically guaranteed to stay strictly inside `[oldest, latest]`!**

### Trick 3: Bounded `MaxSubSteps = 24` & Linear Output Resampling
During a violent live `RSW_CK` switch flip, `TryStepAdaptiveCore` advances `enumerator.MoveNext()` in a tight `while (currExportTime < targetTime && subSteps < 24)` loop — guaranteeing the WASAPI callback **never hangs** even on extreme discontinuities — and then linearly interpolates `V(ac_out)` at exact `targetTime` between `(prevExportTime, prevExportOut)` and `(currExportTime, currExportOut)`!

### Trick 4: Multi-Rate Scaling (`¼×` Catmull-Rom, `½×` Cubic, `1×`, `2×`, `4×`)

| Pure `SpiceSharp` Engine (No DK-MNA) | Auto Rate | Measured Live CPU | Speed vs. Real-Time | Output Resampler |
| :--- | :---: | :---: | :---: | :--- |
| **`Adapt-Trap` (`ECC83` 1-Tube)** | `1×` (`48 kHz`) | **`11.1%`** | **`9.0×` RT** | Exact `targetTime` linear interp |
| **`Adapt-Gear` (`ECC83` 1-Tube)** | `1×` (`48 kHz`) | **`11.3%`** | **`8.8×` RT** | L-stable LTE + exact linear interp |
| **`Adapt-Trap` (`3-Tube Crunch`)** | `1×` (`48 kHz`) | **`31.8%`** | **`3.1×` RT** | Exact `targetTime` linear interp |
| **`Adapt-Gear` (`5-Tube Blackface`)** | `½×` (`24 kHz`) | **`35.4%`** | **`2.8×` RT** | 4-tap cubic midpoint `(9(h1+h2)−(h0+h3))/16` |
| **`B-Source Trap` (`5-Tube` Pure Netlist)** | `¼×` (`12 kHz`) | **`43.2%`** | **`2.3×` RT** | 4-point `C¹` **Catmull-Rom** spline (`4×` up!) |

---

## Slow-Motion Freeze-Frame: Follow Sample `n = 50` Through One Live Adaptive Tick!

Watch exact timestamps fly inside `RealtimeSpiceTranSession` at `48 kHz` (`Δt = 20.833 µs`):

```text
1) Guitar sample #50 arrives from WASAPI (`t = 50 × 20.833 µs = 1041.67 µs`):
     wave.Push(50, +0.420 V)  -->  ring[50 & 63] = +0.420 V,  latest = 50 (1041.67 µs)!

2) Set 1-Sample Lookahead Target:
     targetTime = (50 - 1) × 20.833 µs = 1020.83 µs!
     Current solver position from last tick:  currT = 1012.50 µs  (currT < targetTime!)

3) Advance Adaptive Solver (MaxStep = 20.833 µs):
     • Attempt 1 tries t_cand = 1012.50 + 20.833 = 1033.33 µs!
       Check safety: 1033.33 µs < latest (1041.67 µs)!!  --> 100% INSIDE RING BUFFER!
     • Suppose CK switch just flipped! LTE > TRTOL -> SpiceSharp REJECTS 1033.33 µs!
     • Retry 1 tries t = 1018.00 µs (ACCEPTED! prevT=1012.50 -> currT=1018.00 µs, still < 1020.83 µs!)
     • Retry 2 tries t = 1026.00 µs (ACCEPTED! prevT=1018.00, currT=1026.00 >= targetTime -> STOP!)

4) Exact Linear Output Resampling onto 48 kHz Grid (`targetTime = 1020.83 µs`):
     alpha   = (1020.83 - 1018.00) / (1026.00 - 1018.00) = 2.83 / 8.00 = 0.354
     ySample = prevY + (currY - prevY) × 0.354  -->  HANDED TO SOUND CARD ON TIME!
```
Look at Step 3: **even with a live rollback + two uneven substeps (`1018 µs`, `1026 µs`)**, not ONE probe ever escaped `[oldest, latest]`, and WASAPI received its exact `1020.83 µs` sample cleanly!

---

## What If I Break It? (4 Concrete Everyday Scenarios & What Actually Happens)

### Scenario 1 — The Healthy Sweet Spot: 64-Sample Ring + 1-Sample Lookahead + `MaxStep = Δt`
- **What's happening:** Every forward step and rollback probes continuous linear audio inside `[oldest, latest]`, cruising at `1` step/sample on calm notes and bursting safely (`≤ 24` substeps) on switches.
- **What you hear:** Crystal-clear, `0/0` xrun real-time SPICE audio at `11%–35%` CPU!

### Scenario 2 — Beginner Mistake #1: Setting `targetTime = n * dt` (0-Sample Lookahead!)
- **What goes wrong:** You think *"Why delay by 1 sample? Let's target `n * dt` directly!"*
- **What you actually see & hear:** Whenever `currT = (n − 0.3)·Δt` tries a full `MaxStep = Δt`, it probes **`(n + 0.7)·Δt`** — past `latest`! `Eval()` has no choice but to clamp flat to `ring[n]`, injecting ugly high-frequency staircase fizz and clicks!
- **The 1-step fix:** Always use **`targetTime = (n - 1) * dt`** with **`MaxStep = dt`** (`20.83 µs` latency = completely inaudible!)!

### Scenario 3 — Beginner Mistake #2: Forgetting `MaxStep = dt` (Leaving `MaxStep` Huge!)
- **What goes wrong:** You keep 1-sample lookahead, yet leave `MaxStep` unset (`1 ms`!) so adaptive SPICE stretches `Δt` to `40 µs` (`2` samples)!
- **What you actually see & hear:** Starting at `(n − 1.1)·Δt` and stepping `+2.0·Δt` lands at **`(n + 0.9)·Δt` > `latest`** — breaking the lookahead guarantee!
- **The 1-step fix:** Always lock **`MaxStep = solverDt`** so `currT + MaxStep < (n − 1)·Δt + Δt = n·Δt = latest` ALWAYS holds!

### Scenario 4 — Beginner Mistake #3: Removing the `MaxSubSteps = 24` Safety Cap!
- **What goes wrong:** You write `while (currT < targetTime && it.MoveNext())` with no iteration cap!
- **What you actually see & hear:** If a user drags a broken extreme knob into a `1 ns` stiff ringing corner, one single audio sample spins `10,000` substeps inside the WASAPI callback — blowing past the `2.67 ms` deadline and freezing audio!
- **The 1-step fix:** Always bound the inner loop with `subs++ < 24` so the audio thread ALWAYS returns on time!

---

## 3. Guided Exercises in Interactive Lab 15

Open [solver-lab-15-live-adaptive-tran.html](../../../interactive/solver-lab-15-live-adaptive-tran.html) and try:

1. **Cruise on a calm note:** Click **Story 1**. With zero switch jumps, the adaptive solver takes just `1.00` step per audio sample — matching `FixedTrapezoidal` speed while keeping automatic LTE protection on standby!
2. **Flip `RSW_CK` mid-note:** Click **Story 2** and watch the red `✕` LTE rollbacks appear right at `t = 68 µs`, shrinking `Δt` to trace the fast switch spike accurately and interpolating cleanly onto the teal `48 kHz` output rings!
3. **Break It! Disable 1-Sample Lookahead:** Click **Story 3**. Watch the ring buffer probe overflow past `NEW` into the red danger zone, injecting hundreds of millivolts of flat-clamping distortion!

---

## 4. Run It Yourself in SPICE & C#

### A. Adaptive `METHOD=TRAP` Handling a Live Mid-Note Cathode-Bypass Switch Flip

```spice
Solver Lab 15 - Adaptive LTE Tracing a Mid-Note Cathode Switch Flip
VIN  in  0  SIN(0 1.2 1000)
R1   in  out 2.2k
C1   out sw  100n
* Switch slams closed at t = 1 ms (10 Meg -> 0.5 Ohm), forcing automatic LTE substeps!
VCTL ctl 0  PULSE(0 5 1m 5u 5u 2m 5m)
S1   sw  0  ctl 0 SWMOD
.MODEL SWMOD SW(Vt=2.5 Vh=0.1 Ron=0.5 Roff=10Meg)
.OPTIONS METHOD=TRAP
.TRAN 20.833u 2.5m 0 20.833u
.MEAS TRAN v_before FIND V(out) AT=0.8m
.MEAS TRAN v_after  MAX  V(out) FROM=1.2m TO=2.5m
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Solver Lab 15 - Adaptive...` | **Title line.** Models a live mid-note cathode-bypass switch stomp! |
| **2–4** | `VIN`, `R1 2.2k`, `C1 100n` | `1 kHz` guitar sine wave feeding a resistor + switchable `100 nF` treble/bypass cap. |
| **5–7** | `VCTL`, `S1`, `.MODEL SWMOD` | Voltage-controlled switch slamming from `10 MΩ` (OFF) down to `0.5 Ω` (ON) right at `t = 1.0 ms`! |
| **8–9** | `.OPTIONS METHOD=TRAP` & `.TRAN` | Adaptive Trapezoidal with `MaxStep = 20.833 µs` (`48 kHz` cap!) — automatically bursts tiny LTE substeps right at `1.0 ms`! |
| **10–11** | `.MEAS TRAN v_before, v_after` | Compares clean signal before the stomp (`0.8 ms`) vs. filtered peak after (`1.2–2.5 ms`)! |
| **12** | `.END` | **End of netlist.** |

</details>

### B. C# Quickstart: Stream Live Samples Through Unmodified Adaptive `SpiceSharp` (`1-Sample Lookahead`)

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Entities;
using SpiceSharp.ParameterSets;
using SpiceSharp.Simulations;
using SpiceSharp.Simulations.IntegrationMethods;

// Minimal zero-breakpoint 64-sample ring waveform for live adaptive .TRAN
sealed class RingWave : ParameterSet<IWaveformDescription>, IWaveformDescription
{
    private readonly double[] ring = new double[64];
    private readonly double fs;
    private long latest, oldest;
    public RingWave(double sampleRate) => fs = sampleRate;
    public void Push(long idx, double v) { ring[idx & 63] = v; latest = idx; oldest = Math.Max(oldest, idx - 62); }
    public double Eval(double t)
    {
        double pos = t * fs;
        if (pos <= oldest) return ring[oldest & 63];
        if (pos >= latest) return ring[latest & 63];
        long i = (long)pos;
        double f = pos - i;
        return ring[i & 63] + ((ring[(i + 1) & 63] - ring[i & 63]) * f);
    }
    public IWaveform Create(IBindingContext ctx)
    {
        ctx.TryGetState<IIntegrationMethod>(out var m);
        return new Inst(this, m);
    }
    public override IWaveformDescription Clone() => this;
    private sealed class Inst(RingWave o, IIntegrationMethod? m) : IWaveform
    {
        public double Value { get; private set; }
        public void Probe() => Value = m != null ? o.Eval(m.Time) : 0.0;
        public void Accept() { } // Zero breakpoints!
    }
}

const double fs = 48_000.0, dt = 1.0 / fs;
var wave = new RingWave(fs);
var ckt = new Circuit(
    new VoltageSource("VIN", "in", "0", wave),
    new Resistor("R1", "in", "out", 1_000.0),
    new Capacitor("C1", "out", "0", 100e-9));

var tran = new Transient("live", new Trapezoidal { InitialStep = dt, MaxStep = dt, StopTime = 1e9 });
var vOut = new RealVoltageExport(tran, "out");
using var it = tran.Run(ckt, Simulation.Exports).GetEnumerator();
it.MoveNext(); // DC .OP at t = 0

double prevT = 0, prevY = 0, currT = 0, currY = 0;
for (long n = 1; n <= 96; n++)
{
    wave.Push(n, Math.Sin(2.0 * Math.PI * 1000.0 * n * dt));
    double targetTime = (n - 1) * dt; // 1-sample lookahead!
    int subs = 0;
    while (currT < targetTime && subs++ < 24 && it.MoveNext())
    {
        prevT = currT; prevY = currY;
        currT = tran.Time; currY = vOut.Value;
    }
    double ySample = currT > prevT ? prevY + (currY - prevY) * ((targetTime - prevT) / (currT - prevT)) : currY;
    if (n == 96) Console.WriteLine($"Sample 96 (t={targetTime * 1e3:F3} ms): V(out)={ySample:F4} V, Rejected={tran.Statistics.Rejected}");
}
```

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. How do live knob turns (`Gain`, `Tone`, `CK`) work inside pure `SpiceSharp` without recompiling?**
  At startup, `BindSpiceSharpHandles()` caches each `Resistor`'s `Parameters` and `ITemperatureBehavior`. Turning a knob simply updates `Resistance` and calls `TempBehavior.Temperature()` right on the audio thread — taking **`< 1 µs`** with zero heap allocations and zero dropped samples!
- **2. Why does `StopTime = 1e9` work for an endless live stream?**
  `1e9` seconds is **`31.7 years`** of continuous playing, and `tran.Run(circuit, Simulation.Exports)` is a lazy C# `IEnumerable<int>` generator — it only computes the next microsecond when your audio callback calls `enumerator.MoveNext()`!
- **3. Why use a `64`-sample ring buffer (`idx & 63`) instead of just keeping 2 samples (`prev`, `curr`)?**
  Because `SpiceSharp`'s `Gear` / `Trapezoidal` history and LTE rollback logic can occasionally probe several samples back during a wild switch transient! `64` samples (`1.33 ms` of history) costs only `512 bytes` (fits inside a single CPU L1 cache line!) and wraps with a single 1-cycle bitwise `& 63`!
- **4. Now that we can simulate live audio in `.TRAN`, how does SPICE compute the exact `20 Hz – 20 kHz` thermal and shot *noise* floor across 100 resistors in ONE single matrix solve?**
  Enter Track 7! Open [Lab 16: `.NOISE` Analysis & the Adjoint Transpose Trick (`Yᵀ · z = e_out`) →](solver-lab-16-noise-adjoint-matrix-junior-guide.md)!

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** Why does `LiveAdaptiveWaveform` leave `Accept() { }` completely empty?
   - *Peek:* Registering every `48 kHz` audio sample as a SPICE breakpoint would drop the integrator to Order 1 `48,000` times per second and triple CPU load!
2. **Puzzle 2:** If you push audio sample `n` and target `targetTime = (n − 1)·Δt`, what `TimeParameters` setting MUST also equal `Δt` to mathematically forbid probing into the future (`> n·Δt`)?
   - *Peek:* **`MaxStep = Δt`**! Since `currT < (n − 1)·Δt`, adding at most `MaxStep = Δt` guarantees `currT + step < n·Δt = latest`!
3. **Puzzle 3:** How much extra audio latency does 1-sample lookahead add at `48 kHz`?
   - *Peek:* **`20.83 microseconds` (`0.0208 ms`)** — completely imperceptible!
4. **Puzzle 4:** Why does `TubeAudioStudio` call `TempBehavior.Temperature()` after updating `Resistor.Parameters.Resistance` live on the audio thread?
   - *Peek:* Because `Resistor`'s `BiasingBehavior` stamps the **precomputed conductance** cached by `Temperature()`, NOT raw `Parameters.Resistance` — calling `Temperature()` refreshes that cached `1/R` in `< 1 µs`!
