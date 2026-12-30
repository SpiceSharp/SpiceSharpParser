# .TRAN Statement

Use `.TRAN` to follow voltages and currents over time. For example, a
[DC operating point](op.md) tells you the final voltage on a capacitor.
A transient analysis tells you **how long it takes to charge**.

## Using Initial Conditions

With `UIC` (use initial conditions), SpiceSharp skips the operating-point solve and uses initial node
voltages from [`.IC`](ic.md) and device states such as the capacitor's `IC=`
voltage. Without `UIC`, `.IC` still constrains the initial operating point.

![A 10 V source charges a 1 µF capacitor through a 10 kΩ resistor. OUT is measured across the capacitor.](../figures/tran-schematic.svg)

```spice
Capacitor charge
C1 OUT 0 1e-6 IC=0.0
R1 IN OUT 10e3
V1 IN 0 10
.TRAN 10u 50m 10u UIC
.SAVE V(OUT)
.END
```

Read `.TRAN 10u 50m 10u UIC` from left to right. The first `10u` sets
the initial step to 10 µs, `50m` stops the run at 50 ms, and the second
`10u` limits the step to 10 µs. With `UIC`, the capacitor starts at the
0 V specified by `IC=0.0`.

The time constant is $RC = 10$ ms. Look for about **6.32 V at 10 ms**
and **9.93 V at 50 ms**. If the curve starts at 10 V, check the startup
settings. With no initial conditions, the DC solve begins with the
capacitor already charged.

![The simulated capacitor voltage rises from zero to 6.32 V at 10 ms and 9.93 V at 50 ms.](../figures/tran-plot.svg)

To find how long the curve takes to rise from 1 V to 9 V, use
[trigger and target crossings](meas.md#example-1--rise-time-of-an-rc-circuit).

## Syntax

**Count the numbers before `UIC`.** With three numbers, the last one
limits the step. To start recording later, supply four numbers.

```spice
.TRAN <tstep> <tstop> [UIC]
.TRAN <tstep> <tstop> <tmaxstep> [UIC]
.TRAN <tstep> <tstop> <tstart> <tmaxstep> [UIC]
```

| Parameter | Description |
|-----------|-------------|
| `tstep` | Initial step setting for adaptive methods, or fixed step for `METHOD=EULER` |
| `tstop` | End time of the simulation |
| `tmaxstep` | Upper bound on the adaptive step, given by the last number in the three- and four-number forms |
| `tstart` | Earliest time to export results, available only in the four-number form |
| `UIC` | Skip the initial operating-point solve |

All times are in seconds. With the default trapezoidal method or Gear, the
solver adapts its step size. A small `tstep` alone does not guarantee evenly
spaced samples or resolve short pulses. Use `tmaxstep` to limit the gaps
between samples. Setting `tstart` suppresses earlier exports while the solver
still advances from time zero.

LTspice mode also accepts `.TRAN <tstop>`, with `tstep` and `tmaxstep` set to
`tstop / 50`. The modifiers `startup`, `steady`, `nodiscard` and `step` are
unsupported.

## Examples

```spice
* Simulate from 0 to 1 ms with an initial step setting of 1 ns
.TRAN 1e-9 1e-3

* Simulate 10ms with max internal step 100ns
.TRAN 1e-7 10e-3 100e-9

* Simulate 10ms, output from 5ms, max step 100ns
.TRAN 1e-7 10e-3 5e-3 100e-9

* Use initial conditions
.TRAN 1e-8 1e-5 UIC
```

## Waveform Sources

Use a time-varying source to apply a pulse, a sine wave or an exponential
transition.

```spice
V1 IN 0 PULSE(0 5 0 10n 10n 500u 1m)
V2 SIG 0 SIN(0 1 1k)
V3 EDGE 0 EXP(0 5 1u 100n 10u 200n)
```

See the [voltage-source waveform documentation](voltage-source.md#waveform-types)
for `PULSE`, `SIN` / `SINE`, `EXP`, `PWL`, `SFFM`, `AM`, wave-file input,
and LTspice compatibility notes.

## C# API

Save the charging example as `charge.cir` and run the console program with
`dotnet run -- charge.cir`. Read the time at each event to preserve the actual
sample spacing.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var compilation = SpiceCompiler.CompileFile(args[0]);
var model = compilation.Model
    ?? throw new InvalidOperationException(string.Join(Environment.NewLine, compilation.Diagnostics));
var sim = model.Simulations.OfType<TransientWithEvents>().Single();
var vout = model.Exports.Single(e => e.Name == "V(OUT)");
sim.EventExportData += (s, args) =>
{
    Console.WriteLine($"{sim.Time} s, {vout.Extract()} V");
};
sim.Execute(model.Circuit);
```

<a id="mna-view"></a>

## How the solver advances one timestep

`.TRAN` uses **[modified nodal analysis](solver/mna.md) (MNA)** at each proposed timestep.
A *companion model* represents a capacitor or inductor for that one step
using its previous state. It contributes terms to both the circuit matrix
and the right-hand side (RHS) of the equations.

```text
choose candidate timestep
build capacitor/inductor companion models
load MNA matrix and RHS
solve Newton iterations
accept or reject the candidate point
commit history only if accepted
```

If a step fails, the solver can retry with a smaller step using the last
accepted state. This is one reason the time between samples can vary.

For a numeric MNA example of one transient RC timestep, see
[Transient Integration Methods](transient-matrix.md#example-rc-step-matrix-for-one-candidate-timestep).

## Related Articles

- [Delay a pulse and measure propagation time](voltage-delay.md)
- [Record transient signals as audio](wave.md)
- [Transient Integration Methods](transient-integration-methods.md)
- [.OPTIONS](options.md)
- [.IC](ic.md)

---

**[Beginner path · 5 of 7](../learning-paths.md#beginner)** · [← DC sweep](dc.md) · [Frequency response →](ac.md)
