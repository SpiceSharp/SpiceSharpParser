# Solver Lab 17 Guide: Build a Complete 5-Behavior Custom `SpiceSharp` Audio Component

[Open Interactive Lab 17](../interactive/solver-lab-17-custom-audio-component.html) · [All 17 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [← Lab 16: `.NOISE` & Adjoint `Yᵀ`](solver-lab-16-noise-adjoint-matrix-junior-guide.md)

In [Lab 11](solver-lab-11-entity-behavior-lifecycle-junior-guide.md) you met `SpiceSharp`'s `Entity` → `Behavior` pattern with a minimal DC-only `CubicResistor`. That raises the ultimate internals question: **what does it take to write a *production-grade* custom C# audio component that works cleanly across EVERY SPICE analysis — `.TEMP`, `.OP`, `.DC`, `.AC`, `.TRAN`, AND `.NOISE`?**

Meet **`AudioSoftClipper`**: a realistic 2-pin Tube-Screamer / overdrive-pedal anti-parallel diode clipper ($I(V) = 2 I_s \sinh(V / N V_T) + G_{\text{leak}} V$) with a built-in junction/snubber capacitor `C_j`, thermal voltage drift $V_T(T) = k_B T / q$, and shot noise $2 q I$ — implemented in one clean C# `Component<T>` by stacking **5 `SpiceSharp` behavior interfaces**!

> **Break any behavior live and listen to the clipper!** Open the offline
> [Solver Lab 17 Interactive Playground](../interactive/solver-lab-17-custom-audio-component.html)
> to click any of the 5 behavior layers ON/OFF (watch `.AC` collapse to flat `0 dB`, `.TEMP 85` freeze, `.NOISE` report fake `0.0 nV/√Hz`, or Newton stop early!), and click **🔊 Audition AudioSoftClipper** to hear the drive & `C_j` snubber live!

---

## 1. The 5-Behavior Inheritance Stack (`CreateBehaviors` Dispatch)

Look at how `SpiceSharp`'s built-in `Resistor`, `Diode`, and our repo's [`KorenTriode`](../../../src/SpiceSharpParser.CustomComponents/KorenTriode.cs) organize behaviors into a clean inheritance ladder — each layer adds one simulation capability on top of the previous layer:

| Layer | `SpiceSharp` Interface | Methods Implemented | What Happens If You Omit It |
| :---: | :--- | :--- | :--- |
| **1** | **`ITemperatureBehavior`** | `Temperature()` | `.TEMP 85` is ignored (`V_T` and `I_s(T)` stay frozen at `27 °C`!), and live knob updates can't recompute cached math. |
| **2** | **`IBiasingBehavior` + `IConvergenceBehavior`** | `Load()`, `IsConvergent()` | Without `Load()` the device is an open circuit; without `IsConvergent()` Newton can stop early on steep knees with huge KCL error! |
| **3** | **`IFrequencyBehavior`** | `InitializeParameters()`, `Load()` | `.AC` sweeps skip your component completely — dynamic conductance `G_eq` and `jω·C_j` roll-off vanish! |
| **4** | **`ITimeBehavior`** | `InitializeStates()`, `Load()` | `.TRAN` runs DC biasing only — `C_j` charge integration (`IDerivative`) vanishes, turning warm rounded clipping sharp and harsh! |
| **5** | **`INoiseBehavior`** (`INoiseSource`) | `Load()`, `Compute()`, `Initialize()` | `.NOISE` ([Lab 16](solver-lab-16-noise-adjoint-matrix-junior-guide.md)) ignores your device, reporting a fake `0.0 nV/√Hz` silent shot-noise floor! |

Notice the dispatch order inside `CreateBehaviors(ISimulation simulation)`: **`Noise` inherits `Frequency`, which inherits `Biasing`, which inherits `Temperature`** — so `CreateBehaviors` checks the **most specific** interface first (`INoiseBehavior` → `IFrequencyBehavior` → `ITimeBehavior` → `IBiasingBehavior`), registering **one** behavior instance that satisfies every base interface automatically!

![Solver Lab 17 diagram showing the 5-behavior SpiceSharp C# inheritance stack on the left and AudioSoftClipper soft-clipping waveforms at 27 C versus 85 C on the right.](../figures/solver-lab-17-custom-audio-component-plot.svg)

---

## 2. Inside Each of the 5 Layers (Key Internals Tricks)

### Layer 1 — `ITemperatureBehavior`: Precomputing Physics Once
`Temperature()` runs **once** before DC biasing (and again if `.TEMP` sweeps or if `TubeAudioStudio` mutates a pot live on the audio thread!). Reading `ITemperatureSimulationState.Temperature` (in Kelvin) lets us compute:

```text
V_T    = (Constants.Boltzmann * T) / Constants.Charge   // 25.86 mV @ 27 °C → 30.86 mV @ 85 °C
Is(T)  = Is_nom * 2^((T - 300.15) / 10.0)               // silicon saturation current doubles ~every 10 °C
V_sc   = N * V_T                                        // shifts clipping knee down by ~2.4 mV/°C!
```

### Layer 2 — `IBiasingBehavior` + `IConvergenceBehavior`: Zero-GC Stamps & Newton Safety
In the constructor, cache the matrix pointers ONCE via `new ElementSet<double>(state.Solver, locs, rhs)` (zero heap allocations inside `Load()`!). To keep Newton-Raphson overflow-proof even under `100 V` input spikes, use a **$C^1$-smooth linear continuation** above `|v / V_sc| > 20`, stamp the Norton companion `G_eq` and `I_eq = I − G_eq · v`, and implement `IConvergenceBehavior.IsConvergent()`:

```text
i_predicted = i_prev + g_prev * (v_now - v_prev)
converged   = |i_predicted - i_now| <= reltol * max(|i_predicted|, |i_now|) + abstol
```

### Layer 3 — `IFrequencyBehavior`: Handing Off `.OP` Slope to `Complex` MNA
`InitializeParameters()` runs right after `.OP` finishes, freezing the DC tangent conductance `G_eq`. Then at every frequency `f`, `Load()` stamps `Complex y = G_eq + (complex.Laplace * C_j)` into `ElementSet<Complex>`!

### Layer 4 — `ITimeBehavior`: Charge-Conserving `IDerivative` Works With ALL Methods!
Never hardcode `2*C/dt` inside a custom component! Instead, ask `IIntegrationMethod` for `_q = method.CreateDerivative(true)`. Inside `InitializeStates()` set `_q.Value = C_j * v`, and inside `Load()` (when `!_time.UseDc`):

```csharp
_q.Value = Cj * v;
_q.Derive();
var info = _q.GetContributions(Cj, v); // Works automatically with Trap, Gear, FixedTrap, AND FixedEuler!
```

### Layer 5 — `INoiseBehavior`: Plugging Straight Into Lab 16's Adjoint `Yᵀ`
Because `Noise` inherits `Frequency`, you already have the complex node variables `cPos` and `cNeg`! Construct `new NoiseShot("shot", cPos, cNeg)` and `new NoiseThermal("leak", cPos, cNeg)`. Inside `Compute()`, `SpiceSharp` has ALREADY solved `Yᵀ · z = e_out` and stored `z_pos` / `z_neg` inside `cPos.Value` / `cNeg.Value` — so calling `_shot.Compute(iShotAbs)` automatically computes $2 q I \cdot |z_{\text{pos}} - z_{\text{neg}}|^2$ and integrates it across the frequency sweep!

---

## 3. Guided Exercises in Interactive Lab 17

Open [solver-lab-17-custom-audio-component.html](../interactive/solver-lab-17-custom-audio-component.html) and try:

1. **Healthy 5-Behavior AudioSoftClipper:** Start on **Story 1**. Click **🔊 Audition AudioSoftClipper**, sweep **Input Drive** from `0.3 V → 2.5 Vpk`, and sweep **Snubber Cap `C_j`** from `0 nF → 60 nF` to hear warm analog clipping and treble smoothing!
2. **Break It! Omit `IFrequencyBehavior` & `ITimeBehavior`:** Click **Story 2**. Watch the `.AC` Bode panel flatten into a fake `0 dB` straight line and watch the `35 nF` snubber vanish from `.TRAN`!
3. **Break It! Heat to `85 °C` Without `ITemperatureBehavior`:** Click **Story 3**. Notice the peak stays frozen at `±0.53 V`. Click **Layer 1 (`ITemperatureBehavior`)** to wire it back in — the silicon knee immediately drops to **`±0.39 V`**!
4. **Break It! Omit `INoiseBehavior` & `IConvergenceBehavior`:** Click **Story 4**. Watch shot noise drop to a fake `0.0 nV/√Hz` and watch the KCL residual meter turn red when Newton stops after 2 iterations!

---

## 4. Run It Yourself in SPICE & C#

### A. Reference Anti-Parallel Silicon Diode Clipper Netlist (Compare Against Our Custom C# Class!)

```spice
Solver Lab 17 - Reference Anti-Parallel Diode Audio Soft Clipper
VIN  in  0   SIN(0 1.8 1k)
RSER in  out 4.7k
D1   out 0   DCLIP
D2   0   out DCLIP
CJ   out 0   10n
.MODEL DCLIP D(IS=10n N=2.0)
.TRAN 5u 2m
.MEAS TRAN v_clip_pk MAX V(out) FROM=1m TO=2m
.END
```

### B. Complete 5-Behavior Custom `SpiceSharp` C# Component (`AudioSoftClipper`)

```csharp
using System;
using System.Numerics;
using SpiceSharp;
using SpiceSharp.Algebra;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.Components.NoiseSources;
using SpiceSharp.Entities;
using SpiceSharp.ParameterSets;
using SpiceSharp.Simulations;

public sealed class AudioSoftClipperParams : ParameterSet<AudioSoftClipperParams>
{
    public double Is { get; set; } = 1e-8;     // Saturation current @ 27 C (10 nA)
    public double N { get; set; } = 2.0;       // Softness / emission factor
    public double Cj { get; set; } = 10e-9;    // Built-in snubber / junction cap
    public double Gleak { get; set; } = 1e-9;  // Parallel leakage conductance
}

public sealed class AudioSoftClipper : Component<AudioSoftClipperParams>
{
    public AudioSoftClipper(string name, string pos, string neg) : base(name, 2) => Connect(pos, neg);

    public override void CreateBehaviors(ISimulation sim)
    {
        var b = new BehaviorContainer(Name);
        var ctx = new ComponentBindingContext(this, sim, b);
        if (sim.UsesBehaviors<INoiseBehavior>()) b.Add(new NoiseBeh(ctx));
        else if (sim is IFrequencySimulation || sim.UsesBehaviors<IFrequencyBehavior>()) b.Add(new FreqBeh(ctx));
        else if (sim.UsesBehaviors<ITimeBehavior>()) b.Add(new TimeBeh(ctx));
        else if (sim.UsesBehaviors<IBiasingBehavior>()) b.Add(new BiasBeh(ctx));
        else if (sim.UsesBehaviors<ITemperatureBehavior>()) b.Add(new TempBeh(ctx));
        sim.EntityBehaviors.Add(b);
    }

    // 1. ITemperatureBehavior: update Vt = k*T/q and Is(T) on .TEMP
    private class TempBeh : Behavior, ITemperatureBehavior
    {
        protected readonly AudioSoftClipperParams P;
        protected readonly ITemperatureSimulationState TempState;
        protected double Vt, VScale, IsTemp;

        public TempBeh(IComponentBindingContext ctx) : base(ctx)
        {
            P = ctx.GetParameterSet<AudioSoftClipperParams>();
            TempState = ctx.GetState<ITemperatureSimulationState>();
        }

        public virtual void Temperature()
        {
            double tK = TempState.Temperature;
            Vt = (Constants.Boltzmann * tK) / Constants.Charge;
            VScale = P.N * Vt;
            IsTemp = P.Is * Math.Pow(2.0, (tK - Constants.ReferenceTemperature) / 10.0);
        }

        protected void Eval(double v, out double i, out double g, out double iShotAbs)
        {
            const double lim = 20.0;
            double x = v / VScale;
            if (Math.Abs(x) <= lim)
            {
                i = (2.0 * IsTemp * Math.Sinh(x)) + (P.Gleak * v);
                g = ((2.0 * IsTemp / VScale) * Math.Cosh(x)) + P.Gleak;
                iShotAbs = 2.0 * IsTemp * Math.Cosh(Math.Abs(x));
            }
            else
            {
                double s = Math.Sign(x);
                double gEdge = (2.0 * IsTemp / VScale) * Math.Cosh(lim);
                i = (2.0 * IsTemp * Math.Sinh(s * lim)) + (gEdge * (v - (s * lim * VScale))) + (P.Gleak * v);
                g = gEdge + P.Gleak;
                iShotAbs = 2.0 * IsTemp * Math.Cosh(lim);
            }
        }
    }

    // 2. IBiasingBehavior + IConvergenceBehavior: zero-GC ElementSet<double> + KCL tolerance check
    private class BiasBeh : TempBeh, IBiasingBehavior, IConvergenceBehavior
    {
        protected readonly IVariable<double> VPos, VNeg;
        protected readonly ElementSet<double> Elements;
        protected readonly IBiasingSimulationState BiasState;
        protected double LastV, LastI, LastG, LastShotAbs;

        public BiasBeh(IComponentBindingContext ctx) : base(ctx)
        {
            BiasState = ctx.GetState<IBiasingSimulationState>();
            VPos = BiasState.GetSharedVariable(ctx.Nodes[0]);
            VNeg = BiasState.GetSharedVariable(ctx.Nodes[1]);
            int p = BiasState.Map[VPos], n = BiasState.Map[VNeg];
            Elements = new ElementSet<double>(BiasState.Solver,
                new[] { new MatrixLocation(p, p), new MatrixLocation(p, n), new MatrixLocation(n, p), new MatrixLocation(n, n) },
                new[] { p, n });
        }

        void IBiasingBehavior.Load() => LoadBias();

        protected virtual void LoadBias()
        {
            double v = VPos.Value - VNeg.Value;
            Eval(v, out double i, out double g, out double iShot);
            double ieq = i - (g * v);
            LastV = v; LastI = i; LastG = g; LastShotAbs = iShot;
            Elements.Add(g, -g, -g, g, -ieq, ieq);
        }

        bool IConvergenceBehavior.IsConvergent()
        {
            double vNow = VPos.Value - VNeg.Value;
            Eval(vNow, out double iNow, out _, out _);
            double iPred = LastI + (LastG * (vNow - LastV));
            double tol = (1e-3 * Math.Max(Math.Abs(iPred), Math.Abs(iNow))) + 1e-12;
            return Math.Abs(iPred - iNow) <= tol;
        }
    }

    // 3. IFrequencyBehavior: freeze .OP slope G_eq + stamp j*omega*Cj into ElementSet<Complex>
    private class FreqBeh : BiasBeh, IFrequencyBehavior
    {
        protected readonly IComplexSimulationState CState;
        protected readonly IVariable<Complex> CPos, CNeg;
        private readonly ElementSet<Complex> cElems;

        public FreqBeh(IComponentBindingContext ctx) : base(ctx)
        {
            CState = ctx.GetState<IComplexSimulationState>();
            CPos = CState.GetSharedVariable(ctx.Nodes[0]);
            CNeg = CState.GetSharedVariable(ctx.Nodes[1]);
            int p = CState.Map[CPos], n = CState.Map[CNeg];
            cElems = new ElementSet<Complex>(CState.Solver,
                new[] { new MatrixLocation(p, p), new MatrixLocation(p, n), new MatrixLocation(n, p), new MatrixLocation(n, n) });
        }

        void IFrequencyBehavior.InitializeParameters() => Eval(VPos.Value - VNeg.Value, out LastI, out LastG, out LastShotAbs);

        void IFrequencyBehavior.Load()
        {
            Complex y = LastG + (CState.Laplace * P.Cj);
            cElems.Add(y, -y, -y, y);
        }
    }

    // 4. ITimeBehavior: charge-conserving IDerivative (works with Trap, Gear, FixedTrap, FixedEuler!)
    private sealed class TimeBeh : BiasBeh, ITimeBehavior
    {
        private readonly ITimeSimulationState tState;
        private readonly IDerivative qCap;

        public TimeBeh(IComponentBindingContext ctx) : base(ctx)
        {
            tState = ctx.GetState<ITimeSimulationState>();
            qCap = ctx.GetState<IIntegrationMethod>().CreateDerivative(true);
        }

        void ITimeBehavior.InitializeStates() => qCap.Value = P.Cj * (VPos.Value - VNeg.Value);

        protected override void LoadBias()
        {
            base.LoadBias();
            if (tState.UseDc || P.Cj <= 0.0) return;
            double v = VPos.Value - VNeg.Value;
            qCap.Value = P.Cj * v;
            qCap.Derive();
            var c = qCap.GetContributions(P.Cj, v);
            Elements.Add(c.Jacobian, -c.Jacobian, -c.Jacobian, c.Jacobian, -c.Rhs, c.Rhs);
        }
    }

    // 5. INoiseBehavior: plugs directly into Lab 16's Adjoint Y^T solver!
    private sealed class NoiseBeh : FreqBeh, INoiseBehavior
    {
        private readonly NoiseShot shot;
        private readonly NoiseThermal leak;

        public NoiseBeh(IComponentBindingContext ctx) : base(ctx)
        {
            shot = new NoiseShot("shot", CPos, CNeg);
            leak = new NoiseThermal("leak", CPos, CNeg);
        }

        public double OutputNoiseDensity => shot.OutputNoiseDensity + leak.OutputNoiseDensity;
        public double TotalOutputNoise => shot.TotalOutputNoise + leak.TotalOutputNoise;
        public double TotalInputNoise => shot.TotalInputNoise + leak.TotalInputNoise;
        void INoiseSource.Initialize() { shot.Initialize(); leak.Initialize(); }
        void INoiseBehavior.Load() { }
        void INoiseBehavior.Compute()
        {
            shot.Compute(LastShotAbs);
            leak.Compute(P.Gleak, TempState.Temperature);
        }
    }
}
```

---

## 5. Beginner FAQ

- **Why does `AudioSoftClipper` inherit `Noise → Frequency → Biasing → Temperature` instead of putting 5 separate objects in `BehaviorContainer`?**
  In `SpiceSharp`, a `BehaviorContainer` stores **one behavior per interface**. When `NoiseBeh` inherits `FreqBeh` (which inherits `BiasBeh`, which inherits `TempBeh`), `b.Add(new NoiseBeh(ctx))` registers the **same object** for all four interfaces — sharing `Vt`, `IsTemp`, `LastG`, and `LastShotAbs` directly in CPU registers with zero extra dictionary lookups!
- **Why did `KorenTriode` omit `INoiseBehavior` and how could you add tube shot/thermal noise to it?**
  Look at [`TriodeFrequency.cs`](../../../src/SpiceSharpParser.CustomComponents/KorenTubes/TriodeFrequency.cs): adding `TriodeNoise : TriodeFrequency, INoiseBehavior` takes just ~25 lines — attach a `NoiseThermal("plate", cPlate, cCathode)` using the triode's equivalent noise resistance $R_{\text{eq}} \approx 2.5 / g_m$ and register it first in `KorenTriode.CreateBehaviors`!
