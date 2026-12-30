# Solver lab 15 · Sampling an adaptive simulation on an audio clock

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-15-live-adaptive-tran.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [← Lab 14](solver-lab-14-bdf2-l-stability-junior-guide.md) · [Lab 16 →](solver-lab-16-noise-adjoint-matrix-junior-guide.md)

An audio stream needs one output every 20.83 µs at 48 kHz. A transient solver sometimes needs
shorter intervals. Observe a capacitor switching into a signal path, then follow how two accepted
solver points can supply one audio sample.

## Run the experiment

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

**V(out) ≈ −1.140 V at 0.8 ms**. The maximum in the later 1.2–2.5 ms window is **about 0.798 V**. These measurements have different meanings. One is an instantaneous value, the other a maximum over a window.

![Lab 15 diagram of the sample times.](../../../figures/solver-lab-15-live-adaptive-tran-diagram.svg)

## Key ideas

Before the switch closes, the far end of C1 sees a very large resistance. When VCTL rises past the
switching threshold, C1 gains a low-resistance path to ground. The circuit now behaves approximately
like a low-pass filter with `RC = 220 µs`. Its response depends on the charge already stored, so the
first peak can differ from a settled sine-wave estimate.

### Bridging two clocks

The netlist runs an ordinary offline transient. Its final `20.833u` limits the adaptive step. A
separate audio loop must still produce uniform output samples.

1. **Retain recent inputs.** The source can be evaluated more than once at a trial time, or again at an earlier time after a rejected step. Read the stored samples by time without consuming them.
2. **Wait for one future input.** When sample n arrives, request the output at `(n−1) Δt`. If each solver step is bounded by Δt, crossing the target by one step still leaves the requested input in the available range.
3. **Bracket the output time.** Advance until accepted endpoints satisfy `t0 ≤ target ≤ t1`. Then interpolate with `y0 + (y1 − y0)(target − t0)/(t1 − t0)`.
4. **Bound the work.** This example reports failure when it cannot bracket a sample within the export budget. A real host needs its own underrun policy. Bounding accepted outputs does not bound Newton iterations, retries or wall time.

Interpolating to an audio clock is separate from filtering before downsampling. If the nonlinear
device generates high harmonics, account for aliasing independently.

## Reading the sample times

Track the uniform sample markers against irregular solver endpoints. The performance plot describes
a particular workload and machine. A target sample rate alone does not establish a real-time
guarantee.

![Lab 15 plot of the sample times.](../../../figures/solver-lab-15-live-adaptive-tran-plot.svg)

## Try one change

Compare the adaptive times before and after the switch closes. In the C# example, lower the export
budget until a bracket cannot be formed. Reporting the missing bracket avoids printing an
extrapolated result as a valid sample.

## Run the C# example

The program uses a separate linear RC filter to isolate the timing logic. It pushes 96 sine samples
and emits the output one input interval behind. A single thread owns the buffer. This is a timing
demonstration, without audio device I/O.

The last output sample corresponds to 95/48,000 seconds and is approximately −0.539 V.

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Entities;
using SpiceSharp.ParameterSets;
using SpiceSharp.Simulations;
using SpiceSharp.Simulations.IntegrationMethods;

const double fs = 48_000.0, dt = 1.0 / fs;
var wave = new RingWave(fs);
var ckt = new Circuit(
    new VoltageSource("VIN", "in", "0", wave),
    new Resistor("R1", "in", "out", 1_000.0),
    new Capacitor("C1", "out", "0", 100e-9));

var tran = new Transient("live", new Trapezoidal { InitialStep = dt, MaxStep = dt, StopTime = 97 * dt });
var vOut = new RealVoltageExport(tran, "out");
using var it = tran.Run(ckt, Simulation.Exports).GetEnumerator();
if (!it.MoveNext()) throw new InvalidOperationException("No initial sample.");

double prevT = tran.Time, prevY = vOut.Value, currT = prevT, currY = prevY;
for (long n = 1; n <= 96; n++)
{
    wave.Push(n, Math.Sin(2.0 * Math.PI * 1000.0 * n * dt));
    double targetTime = (n - 1) * dt; // 1-sample lookahead.
    int subs = 0;
    while (currT < targetTime && subs++ < 24 && it.MoveNext())
    {
        prevT = currT; prevY = currY;
        currT = tran.Time; currY = vOut.Value;
    }
    if (currT < targetTime || prevT > targetTime)
        throw new InvalidOperationException("No bracket for the current sample.");
    double ySample = currT > prevT ? prevY + (currY - prevY) * ((targetTime - prevT) / (currT - prevT)) : currY;
    if (n == 96) Console.WriteLine($"Sample 96 (t={targetTime * 1e3:F3} ms): V(out)={ySample:F4} V, Rejected={tran.Statistics.Rejected}");
}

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
    private sealed class Inst(RingWave o, IIntegrationMethod m) : IWaveform
    {
        public double Value { get; private set; }
        public void Probe() => Value = m != null ? o.Eval(m.Time) : 0.0;
        public void Accept() { } // Zero breakpoints.
    }
}
```

[Time steps](../timesteps.md) · [Tube Audio Studio](../../../../../samples/tube-audio-studio/README.md) · [Schur complement](../../tubes/tube-schur-mna-junior-guide.md) · [Live tube simulation](../../tubes/tube-realtime-tran-junior-guide.md)
