# Tube lab 12 · Fixed timesteps and transient ringing

[Open lab 12](../../interactive/tube-realtime-tran-lab.html) · [All labs](tube-circuits-junior-labs.md) · [← Lab 11: RIAA Phono](tube-riaa-phono-junior-guide.md) · [Lab 13: Newton & Native Koren →](tube-newton-koren-junior-guide.md)

## First experiment

The RLC network rings after a 1 V step. Predict whether the first peak exceeds 1 V, then read `peak_ring`.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
Measure fixed-step trapezoidal ringing on a 5 kHz presence filter
.OPTIONS METHOD=FIXEDTRAP
VIN in 0 PULSE(0 1 0 1u 1u 5m 10m)
R1 in n1 25
L1 n1 out 50m
C1 out 0 20.26n
.TRAN 20.83u 1m
.MEAS TRAN peak_ring MAX V(out) FROM=50u TO=500u
.END
```

**Expected result** — At the specified 20.83 µs step the sampled maximum in the measurement window is about 1.82 V. This is a sampled result. Repeat with a smaller step to assess sensitivity.

## Key ideas

The undamped resonant frequency `1 / (2π√(LC))` is about 5 kHz. A 48 kHz clock gives fewer than ten samples per oscillation. The time grid can miss the continuous peak and the integration method can change the damping. Fixed steps simplify scheduling but do not guarantee a real-time deadline.

## Reading the circuit and plots

Read the height and timing of successive peaks. A falling envelope can come from real resistance or from the integration scheme. Compare traces at equal times before judging which one decays more quickly.

![Fixed timesteps and transient ringing — plot](../../figures/tube-lab-realtime-tran-plot.svg)

![Lab 12 architecture diagram showing fixed-step 48 kHz trapezoidal companion modeling (Geq = 2C/h) for zero-jitter real-time tube audio.](../../figures/tube-lab-realtime-tran-diagram.svg)

## Try the interactive lab

[Open lab 12](../../interactive/tube-realtime-tran-lab.html). Preset 1 shows how the capacitor’s previous state enters a time step. Switch to preset 3 to compare numerical damping. In preset 4 distinguish the requested audio interval from the time the computer actually takes to calculate a step.

## C# example

Use the same fixed-step method with a sampled input and an ECC83. Read the export inside the loop, while the simulator has an active solution. Save the last value before the loop finishes.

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

var analog = AnalogSubcircuitLibrary.LoadBuiltIn(); // Built-in ECC83 model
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
double finalPlate = 0;
foreach (int _ in tran.Run(circuit, Transient.ExportTransient))
{
    finalPlate = vPlate.Value;
    steps++;
}

Console.WriteLine($"Transient exports = {steps}, final V(p) = {finalPlate:F2} V");
```

## Check your understanding

How would you separate numerical damping from physical resistance?

<details>
<summary>Answer (click to expand)</summary>

Keep the components fixed and compare two step sizes with one integration method. Then compare methods at the same step. The C# example counts transient exports in a different circuit. Its step is exactly 1/48000 s. A solver export count can include the initial state and endpoint.

</details>

## Related resources

- [Solver Lab 14](../solver/labs/solver-lab-14-bdf2-l-stability-junior-guide.md)
