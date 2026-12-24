# Solver Lab 15 Guide: Running Adaptive LTE `.TRAN` Live on a Locked `48 kHz` Audio Clock

[Open Interactive Lab 15](../interactive/solver-lab-15-live-adaptive-tran.html) · [All 17 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [← Lab 14: BDF2 & L-Stability](solver-lab-14-bdf2-l-stability-junior-guide.md) · [Lab 16: `.NOISE` & Adjoint `Yᵀ` →](solver-lab-16-noise-adjoint-matrix-junior-guide.md)

**Up through [Lab 16](tube-schur-mna-junior-guide.md), live real-time SPICE audio relied on fixed-timestep solvers (`Δt = 20.83 µs`) and Schur-complement DK-MNA reduction.**

That raises an awesome systems-engineering question: **can you run unmodified, full sparse-MNA, adaptive-timestep `SpiceSharp` (`Trapezoidal` or `Gear` with Local Truncation Error step rejections and rollbacks!) LIVE on a locked `48 kHz` WASAPI audio clock — with ZERO DK-MNA and ZERO audio dropouts?**

**Yes!** In `TubeAudioStudio` (`RealtimeSpiceTranSession.cs`), pure unmodified `SpiceSharp` `Adapt-Trap` and `Adapt-Gear` stream live at **`11%–35%` CPU** with **`0/0` WASAPI xruns** at a `2.67 ms` period! Here are the **4 engineering breakthroughs** that make two incompatible clocks work together seamlessly.

> **Watch live rollbacks and break the lookahead window!** Open the offline
> [Solver Lab 15 Interactive Playground](../interactive/solver-lab-15-live-adaptive-tran.html)
> to trigger a mid-note `CK` bypass switch flip, watch red `✕` LTE rollbacks shrink `Δt`,
> disable **1-Sample Lookahead** to witness future-clamping distortion, and compare `¼×` Catmull-Rom vs. `1×` Native!

---

## 1. The Clock-Domain Conflict: Uniform WASAPI vs. Elastic Adaptive LTE

A sound card (WASAPI) demands **one exact sample every `20.833 µs` (`48,000` times per second)** on a hard real-time deadline (`2.67 ms` per `128`-sample buffer).

An adaptive SPICE transient solver (`Trapezoidal` / `Gear`), meanwhile, **marches to its own elastic clock**:
- On smooth audio waves, it wants to cruise at large steps (`20.83 µs`).
- The instant a tube clips hard or you flip a `CK` bypass switch (`10 MΩ → 0.05 Ω`), LTE shoots up — so `SpiceSharp` **rejects the step, rolls `method.Time` backward**, and tries tiny `3 µs → 6 µs → 12 µs` substeps!
- And its accepted timestamps (`45.2 µs`, `56.5 µs`, `68.0 µs`, `83.8 µs`) **almost never land squarely on `48 kHz` ticks**!

![Solver Lab 15 diagram showing the 1-sample lookahead ring buffer bridging a locked 48 kHz audio clock with uneven adaptive LTE substeps and rollbacks on the left, and measured pure SpiceSharp live CPU load on the right.](../figures/solver-lab-15-live-adaptive-tran-plot.svg)

---

## 2. The 4 Tricks That Make Live Adaptive `.TRAN` Work (`RealtimeSpiceTranSession.cs`)

### Trick 1: Zero-Breakpoint 64-Sample Ring Buffer (`LiveAdaptiveWaveform`)
Remember [Lab 12](tube-realtime-tran-junior-guide.md): registering a SPICE breakpoint at every audio sample forces order drops (`order → 1`) and triples step count! Instead, `LiveAdaptiveWaveform` stores incoming audio in a power-of-two **`64`-sample ring buffer** (`ring[index & 63]`) with an empty `Accept() { }` (zero breakpoints!). On every candidate step — *and every LTE rollback* — `Probe()` evaluates `method.Time` via exact continuous linear interpolation between adjacent samples:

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

## 3. Guided Exercises in Interactive Lab 15

Open [solver-lab-15-live-adaptive-tran.html](../interactive/solver-lab-15-live-adaptive-tran.html) and try:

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

## 5. Beginner FAQ

- **How do live knob turns (`Gain`, `Tone`, `CK`) work inside pure `SpiceSharp` without recompiling?**
  At startup, `BindSpiceSharpHandles()` caches each `Resistor`'s `Parameters` and `ITemperatureBehavior`. Turning a knob simply updates `Resistance` and calls `TempBehavior.Temperature()` right on the audio thread — taking **`< 1 µs`** with zero heap allocations and zero dropped samples!
- **Why does `StopTime = 1e9` work for an endless live stream?**
  `1e9` seconds is **`31.7 years`** of continuous playing, and `tran.Run(circuit, Simulation.Exports)` is a lazy C# `IEnumerable<int>` generator — it only computes the next microsecond when your audio callback calls `enumerator.MoveNext()`!
