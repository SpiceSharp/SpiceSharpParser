# Solver lab 17 · Building a custom audio clipper one behavior at a time

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-17-custom-audio-component.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [← Lab 16](solver-lab-16-noise-adjoint-matrix-junior-guide.md) · [Component extensions](../models.md#custom-component-extension-points)

Two opposing diodes limit the output of a 1.8 V peak sine wave. First measure the reference circuit
with standard components. Then build a single C# component and check which parts of its model each
analysis needs.

## Run the experiment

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

**V(out) peaks near 0.529 V** during the second cycle. At an input peak of 1.8 V and an output near 0.53 V, the resistor current is about `(1.8 − 0.53)/4700 = 270 µA`. Near the output peak the capacitor current approaches zero, so this is also a useful scale for diode current.

![Lab 17 diagram of the clipper response.](../../../figures/solver-lab-17-custom-audio-component-diagram.svg)

## Key ideas

### 1. Specify the current before writing solver code

Let `v` be the voltage from the first pin to the second. Opposing matched exponential junctions give
an odd current law. Add a small leakage conductance and define `a = N kT/q` in volts.

```text
i(v) = 2 Is sinh(v/a) + Gleak v
g(v) = (2 Is/a) cosh(v/a) + Gleak
```

At zero voltage the current is zero. Its slope is positive, so a small input passes through with
little loss. At larger magnitudes the slope increases and more voltage drops across the series
resistor.

### 2. Build the minimum DC behavior

Start from [Lab 11's cubic resistor](solver-lab-11-entity-behavior-lifecycle-junior-guide.md). Keep
the two terminals, node lookup and four matrix entries. Replace its current and slope with `Eval`.
At each voltage guess, add the slope to the matrix and use `i − gv` as the current-source intercept.

For a first DC check apply 1.8 V through 4.7 kΩ. At 27 °C, the custom model should produce about
0.53 V. The optional convergence check compares actual current with the linear prediction at the
updated voltage. The example uses explicit tolerances.

### 3. Separate the branches

The complete program groups six interfaces into five classes. A transient uses the DC and
temperature code without inheriting the frequency calculation.

```text
TempBeh                       temperature-dependent parameters
└── BiasBeh                   DC current, slope and convergence
    ├── FreqBeh               complex small-signal admittance
    │   └── NoiseBeh          noise sources at the bias point
    └── TimeBeh               capacitor charge and integration history
```

`CreateBehaviors` chooses the most specific applicable class. Each instance supplies the interfaces
inherited from its base classes.

| Add this behavior | Calculation | Independent check |
| --- | --- | --- |
| Temperature | Convert kelvin to thermal voltage and adjust Is | Raising the temperature to 85 °C lowers the DC output to about 0.39 V in this model. |
| Bias and convergence | Stamp the tangent of i(v) | At the solution, resistor current and device current agree. |
| Frequency | Add `g + jωCj` around the DC bias | With zero DC input, the gain is near unity at 100 Hz and below 0.06 at 100 kHz. |
| Time | Store `Q = Cj v` and use the integration method's derivative | Compare the second-cycle peak against the two-diode reference. |
| Noise | Sum shot and leakage power densities referred to the output | At finite bias, check for a positive contribution in addition to the series resistor's noise. |

<details>
<summary>Why does a capacitor change the AC response if it draws no DC current?</summary>

At DC, a constant voltage leaves the stored charge unchanged. For a varying voltage, the
capacitor carries a current proportional to the rate of change. At 100 kHz the 10 nF
capacitor has a reactance magnitude of about 159 Ω. With 4.7 kΩ in series, only about
3.4% of the small signal reaches the output. This estimate assumes the diode pair is
biased near zero.

</details>

### 4. Recognize the model limits

The custom example doubles Is per 10 K, holds Cj constant and continues the exponential with a
straight line beyond `|v/a| = 20`. That continuation limits growth at extreme trial voltages. It
differs from the junction update in [Lab 6](solver-lab-06-pnjlim-convergence-junior-guide.md).

The noise expression is an illustrative approximation. It combines independent shot and thermal
terms and omits frequency-dependent junction noise and correlations. Agreement at one transient peak
does not validate the thermal or noise model.

### 5. Check the implementation against another model

Compare the behavior selection in
[KorenTriode.cs](../../../../SpiceSharpParser.CustomComponents/KorenTriode.cs) with [its frequency
implementation](../../../../SpiceSharpParser.CustomComponents/KorenTubes/TriodeFrequency.cs).
Identify which variables are real and which are complex. Only the frequency and noise branch of this
example needs the complex simulation state.

## Reading the clipper response

Read the class tree from the base toward the required analysis. Compare the two temperature curves
at the same input amplitude. The temperature dependence belongs to this example's parameters.

![Lab 17 plot of the clipper response.](../../../figures/solver-lab-17-custom-audio-component-plot.svg)

## Try one change

Change only Cj in the custom component. DC current should stay fixed. A larger capacitance increases
high-frequency attenuation and can change the transient peak. Change the reference circuit's
capacitor as well before comparing the two outputs.

## Run the C# example

Paste the entire block into `Program.cs`. Run the short driver first, then inspect `TempBeh` and
`BiasBeh` before the AC, transient and noise classes. The [test
suite](../../../../SpiceSharpParser.Tests/CustomComponents/SolverJuniorLabsTests.cs) exercises each
analysis separately.

The custom component gives about 0.5293 V for the second peak, close to the reference.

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

var circuit = new Circuit(
    new VoltageSource("VIN", "in", "0", new Sine(0.0, 1.8, 1000.0)),
    new Resistor("RSER", "in", "out", 4700.0),
    new AudioSoftClipper("CLIP", "out", "0"));

var tran = new Transient("tran", 5e-6, 2e-3);
var output = new RealVoltageExport(tran, "out");
double peak = double.NegativeInfinity;
foreach (int _ in tran.Run(circuit, Simulation.Exports))
{
    if (tran.Time >= 1e-3)
        peak = Math.Max(peak, output.Value);
}
Console.WriteLine($"Second-cycle peak = {peak:F4} V");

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

    // 2. IBiasingBehavior + IConvergenceBehavior: cached matrix entries and a local current check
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

    // 4. ITimeBehavior: charge-conserving IDerivative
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

    // 5. INoiseBehavior: add shot and leakage terms after the adjoint solve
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

[Setup and file runner](README.md#run-a-netlist)
