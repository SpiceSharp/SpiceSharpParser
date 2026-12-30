# Solver lab 16 · Measuring noise with an adjoint solve

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-16-noise-adjoint-matrix.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [← Lab 15](solver-lab-15-live-adaptive-tran-junior-guide.md) · [Lab 17 →](solver-lab-17-custom-audio-component-junior-guide.md)

A preamplifier has three resistors and a capacitor across its output. Which resistor contributes the
most noise? Start with the output and input-referred densities, then compute each resistor's share.

## Run the experiment

```spice
Solver Lab 16 - Audio Preamp Thermal Noise & Adjoint Verification
VIN   in  0   DC 0 AC 1
RIN   in  g   10k
RG    g   0   100k
GAMP  0   out g 0 2m
RP    out 0   20k
CFILT out 0   1.5n
.NOISE V(out) VIN DEC 20 20 20k
.PRINT NOISE
.MEAS NOISE vout_100  FIND V(out) AT=100
.MEAS NOISE vout_10k  FIND V(out) AT=10k
.END
```

The **first `.PRINT NOISE` row at 20 Hz** gives about **2.414 × 10⁻¹³ V²/Hz** at the output and
**1.826 × 10⁻¹⁶ V²/Hz** referred to the input. Take square roots to get about **491 nV/√Hz** and
**13.5 nV/√Hz** respectively.

The `.MEAS` lines explicitly request `V(out)`. On this implementation they read roughly 19,993 and
4,395 from the adjoint solution. Those numbers represent a different quantity. For noise density,
use the unqualified `.PRINT NOISE` table or the dedicated C# exports below.

![Lab 16 diagram of the noise spectrum.](../../../figures/solver-lab-16-noise-adjoint-matrix-diagram.svg)

## Key ideas

The input divider passes `100/110` of the signal to the controlled source. The low-frequency voltage
gain is approximately `(100/110) × 0.002 × 20000 = 36.36`. Multiplying 13.5 nV/√Hz by that gain
explains the much larger output density in amplitude units.

### Why solve a transposed matrix?

For a linearized circuit `Y v = b`, choose an output `cᵀv`. Solve `Yᵀ z = c` at that frequency. Then

```text
cᵀv = zᵀYv = zᵀb
```

Each device can use the appropriate entries of z to determine how strongly its noise reaches the
same output. An adjoint solve thus serves many independent noise sources. For each contribution
multiply its power density by the **squared magnitude** of its transfer. Sum power densities for
independent sources.

### From a density to an audible-band result

Integrate the output power spectral density over frequency in hertz. The result is a variance in V².
Its square root is RMS noise voltage. The code uses trapezoids with the actual spacing between
frequencies because a decade sweep is logarithmic.

RIN contributes about 91% of the output variance, RG about 9%, and RP around 0.1%. RP injects noise
at the output while the input resistors' noise passes through the gain stage.

## Reading the noise spectrum

The shunt capacitor gives a pole near `1/(2π × 20 kΩ × 1.5 nF) ≈ 5.3 kHz`. The signal and output
noise roll off together, which explains why input-referred noise stays nearly level.

![Lab 16 plot of the noise spectrum.](../../../figures/solver-lab-16-noise-adjoint-matrix-plot.svg)

## Try one change

Double the filter capacitance. The pole should move to roughly 2.65 kHz. Compare the integrated
noise over the same frequency range. Removing part of the high-frequency noise also attenuates the
desired high-frequency signal.

## Run the C# example

This version uses 25 points per decade and prints the closest sample to 1 kHz. For comparison with
the netlist, remember that its sweep uses 20 points per decade. The signal-to-noise ratio assumes a
1 V RMS output signal.

Expect about 483.5 nV/√Hz at 957 Hz and 41 µV RMS across the full output band.

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.Simulations;

var ckt = new Circuit(
    new VoltageSource("VIN", "in", "0", 0.0).SetParameter("acmag", 1.0),
    new Resistor("RIN", "in", "g", 10_000.0),
    new Resistor("RG", "g", "0", 100_000.0),
    new VoltageControlledCurrentSource("GAMP", "0", "out", "g", "0", 2e-3),
    new Resistor("RP", "out", "0", 20_000.0),
    new Capacitor("CFILT", "out", "0", 1.5e-9));

var noise = new Noise("audio-noise", "VIN", "out", new DecadeSweep(20.0, 20_000.0, 25));
var outDensity = new OutputNoiseDensityExport(noise);
var inDensity = new InputNoiseDensityExport(noise);

double out1k = 0, in1k = 0, nearest = 0;
double prevF = 0, prevOut = 0, prevRin = 0, prevRg = 0, prevRp = 0;
double totalOut = 0, rinVar = 0, rgVar = 0, rpVar = 0;
bool first = true;

foreach (int _ in noise.Run(ckt, Noise.ExportNoise))
{
    double f = noise.Frequency;
    double dOut = outDensity.Value;
    double dRin = noise.EntityBehaviors["RIN"].GetValue<INoiseBehavior>().OutputNoiseDensity;
    double dRg = noise.EntityBehaviors["RG"].GetValue<INoiseBehavior>().OutputNoiseDensity;
    double dRp = noise.EntityBehaviors["RP"].GetValue<INoiseBehavior>().OutputNoiseDensity;

    if (!first)
    {
        double df = f - prevF;
        totalOut += 0.5 * (prevOut + dOut) * df;
        rinVar += 0.5 * (prevRin + dRin) * df;
        rgVar += 0.5 * (prevRg + dRg) * df;
        rpVar += 0.5 * (prevRp + dRp) * df;
    }

    if (Math.Abs(f - 1000.0) < Math.Abs(nearest - 1000.0))
    {
        nearest = f;
        out1k = Math.Sqrt(dOut) * 1e9;
        in1k = Math.Sqrt(inDensity.Value) * 1e9;
    }

    first = false;
    prevF = f; prevOut = dOut; prevRin = dRin; prevRg = dRg; prevRp = dRp;
}

double rmsOutUv = Math.Sqrt(totalOut) * 1e6;
double snrDb = 20.0 * Math.Log10(1.0 / Math.Sqrt(totalOut));

Console.WriteLine($"{nearest:F1} Hz density: Out = {out1k:F1} nV/√Hz, Input-Referred = {in1k:F2} nV/√Hz");
Console.WriteLine($"20 Hz–20 kHz Output RMS Hiss = {rmsOutUv:F2} µV rms (SNR vs 1 Vrms = {snrDb:F1} dB)");
Console.WriteLine($"Shares: RIN={100 * rinVar / totalOut:F1}%, RG={100 * rgVar / totalOut:F1}%, RP={100 * rpVar / totalOut:F2}%");
```

[Noise syntax](../../noise.md) · [Noise algorithm](../analyses.md#noise) · [Lab 8](solver-lab-08-ac-complex-matrix-junior-guide.md)
