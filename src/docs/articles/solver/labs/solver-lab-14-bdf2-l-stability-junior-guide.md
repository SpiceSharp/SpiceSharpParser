# Solver lab 14 · When a time step produces false ringing

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-14-bdf2-l-stability.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [← Lab 13](solver-lab-13-parser-compiler-pipeline-junior-guide.md) · [Lab 15 →](solver-lab-15-live-adaptive-tran-junior-guide.md)

The step size is 20 µs, while the RC time constant is only 2 µs. A physical single-pole discharge
toward zero stays positive. See how the choice of integration method affects that prediction.

## Run the experiment

```spice
Solver Lab 14A - Stiff Switch Flip with METHOD=FIXEDTRAP (Trap Ringing!)
V1 in 0 PULSE(1 0 20u 1n 1n 1m 2m)
R1 in c 10
C1 c  0 0.2u
.OPTIONS METHOD=FIXEDTRAP
.TRAN 20u 200u
.MEAS TRAN v_ring_step1 FIND V(c) AT=40u
.MEAS TRAN v_ring_step2 FIND V(c) AT=60u
.END
```

**V(c) ≈ 0.1667 V at 40 µs** and **−0.1111 V at 60 µs**. The negative sample is numerical ringing. This circuit has no inductor or negative source capable of producing that natural response.

![Lab 14 diagram of the step response.](../../../figures/solver-lab-14-bdf2-l-stability-diagram.svg)

## Key ideas

For a decaying mode with time constant τ, the exact voltage multiplier for a step h is `exp(−h/τ)`.
Let `s = h/τ = 10`. Compare three ways to move forward after the source has fallen to zero.

| Update | Multiplier | Value at s = 10 |
| --- | --- | ---: |
| Exact exponential | `exp(−s)` | 0.0000454 |
| Backward Euler | `1/(1+s)` | 0.09091 |
| Trapezoidal | `(1−s/2)/(1+s/2)` | −0.66667 |

Multiplying 0.1667 V by −2/3 gives the next value, −0.1111 V. The first interval also includes the
falling edge, so the pure decay multiplier alone cannot predict that first transition.

A stable method can still alternate in sign. As s grows, the trapezoidal multiplier approaches −1.
Backward Euler suppresses fast modes, but can overdamp a resolved oscillation.

### How Gear differs

For constant-step second-order backward differentiation (BDF2), the recurrence is `(3 + 2s) v[n] = 4
v[n−1] − v[n−2]`. Two previous values matter. It cannot be described by a single one-step multiplier
for arbitrary history. The [Qucs integration notes](https://qucs.sourceforge.net/tech/node24.html)
discuss stability of multistep methods.

The Gear run below uses adaptive steps. Its answer reflects both the formula and step selection. The
order may vary. Check the actual waveform for ringing in each circuit.

### Compare adaptive Gear and fixed Euler

Use this second version of the same RC test. At 40 µs the Gear run gives roughly 11 µV.

```spice
Solver Lab 14B - Stiff Switch Flip with L-Stable METHOD=GEAR (Zero Ringing!)
V1 in 0 PULSE(1 0 20u 1n 1n 1m 2m)
R1 in c 10
C1 c  0 0.2u
.OPTIONS METHOD=GEAR
.TRAN 20u 200u
.MEAS TRAN v_clean_step1 FIND V(c) AT=40u
.END
```

The third experiment drives an RLC network with a resonance near 5 kHz. The Euler run gives
**v_peak_euler ≈ 1.31 V**. To compare the peak with another method, change only `METHOD` and keep
the same circuit.

```spice
Solver Lab 14C - 5 kHz Audio RLC Resonance Damped by FixedEuler vs FixedTrap
V1 in 0 PULSE(0 1 0 1u 1u 2m 4m)
R1 in n1 251
L1 n1 c  50m
C1 c  0  20.26n
.OPTIONS METHOD=EULER
.TRAN 20.833u 1m
.MEAS TRAN v_peak_euler MAX V(c)
.END
```

## Reading the step response

Compare the sign of consecutive samples in the RC plot. The RLC comparison has a different purpose.
A real resonance can be attenuated by numerical damping.

![Lab 14 plot of the step response.](../../../figures/solver-lab-14-bdf2-l-stability-plot.svg)

## Try one change

Reduce the fixed step below 4 µs. The homogeneous trapezoidal multiplier is now positive. Refine
further and compare several runs at the same physical time.

## Run the C# example

The comparison selects the nearest accepted point to 60 µs for each solver. Adaptive methods can
land at slightly different times. Use a time-interpolated measurement when you need an exact common
timestamp.

At this sample, fixed Euler gives about 8.26 mV while Gear is close to zero.

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharp.Simulations.IntegrationMethods;

Circuit MakeStiffRc() => new(
    new VoltageSource("V1", "in", "0", new Pulse(1.0, 0.0, 20e-6, 1e-9, 1e-9, 1e-3, 2e-3)),
    new Resistor("R1", "in", "c", 10.0),
    new Capacitor("C1", "c", "0", 0.2e-6));

double SampleAt60us(TimeParameters method)
{
    var tran = new Transient("tran", method);
    var vc = new RealVoltageExport(tran, "c");
    double best = 0, bestDiff = double.MaxValue;
    foreach (int _ in tran.Run(MakeStiffRc(), Simulation.Exports))
    {
        double diff = Math.Abs(tran.Time - 60e-6);
        if (diff < bestDiff) { bestDiff = diff; best = vc.Value; }
    }
    return best;
}

Console.WriteLine($"FixedTrap  @ 60us = {SampleAt60us(new FixedTrapezoidal { Step = 20e-6, StopTime = 120e-6 }):G5} V");
Console.WriteLine($"FixedEuler @ 60us = {SampleAt60us(new FixedEuler       { Step = 20e-6, StopTime = 120e-6 }):G5} V");
Console.WriteLine($"Gear       @ 60us = {SampleAt60us(new Gear             { InitialStep = 20e-6, MaxStep = 20e-6, StopTime = 120e-6 }):G5} V");
```

[Integration methods](../../transient-integration-methods.md) · [Solver options](../../options.md) · [Lab 9](solver-lab-09-adaptive-lte-timesteps-junior-guide.md)
