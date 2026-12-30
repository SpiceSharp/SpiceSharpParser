# .MEAS / .MEASURE Statement

Use `.MEAS` or `.MEASURE` to turn a waveform into a single number for each
simulation run. You can measure a rise time, an average voltage or a
root mean square (RMS) current. The reader collects the signals
automatically, so [`.SAVE`](save.md) is optional.

Start with the rise-time example below or jump to the
[measurement reference](#quick-reference--all-measurement-types),
[C# results](#accessing-results-in-c) or
[combined example](#complete-example--multiple-measurements-in-one-netlist).

## Example 1 — Rise time of an RC circuit

An RC circuit charges from 0 V toward 10 V. Measure
the time it takes to go from 1 V to 9 V, or 10% to 90% of the final voltage.

![A 10 kΩ resistor connects the 10 V source to OUT. The 1 µF capacitor starts at 0 V.](../figures/tran-schematic.svg)

```spice
* RC circuit rise time
V1 IN 0 10.0
R1 IN OUT 10k
C1 OUT 0 1u
.IC V(OUT)=0.0
.TRAN 10u 50m 10u

* Measure: time from V(OUT)=1V (first rise) to V(OUT)=9V (first rise)
.MEAS TRAN rise_time TRIG V(OUT) VAL=1.0 RISE=1 TARG V(OUT) VAL=9.0 RISE=1
.END
```

![Trigger at 1 V and target at 9 V on the charging curve. The interval between the two crossings is 21.97 ms.](../figures/meas-plot.svg)

The orange line spans the time between crossings. The clock starts
when the capacitor reaches 1 V, about 1.05 ms after the run begins.
It stops at 9 V, about 23.03 ms into the run.

Read the measurement line in four parts.

| Part | Meaning |
|---|---|
| `TRAN` | Use the [transient](tran.md) waveform. |
| `rise_time` | Store the answer under this name. |
| `TRIG V(OUT) VAL=1.0 RISE=1` | Start timing when the output first rises through 1 V. |
| `TARG V(OUT) VAL=9.0 RISE=1` | Stop timing when the output first rises through 9 V. |

Expect about **0.02197 seconds (21.97 ms)**. The time constant is
$\tau = RC = 10\,\mathrm{ms}$, so the 10% to 90% rise time is
$\tau\ln(9) \approx 21.97\,\mathrm{ms}$.

Try reducing the stop time in `.TRAN` to `20m`. The output reaches only
about 8.65 V. The simulation can finish successfully while `rise_time`
returns `Success = false` and `Value = NaN` because the 9 V crossing is
missing.

## General Syntax

```
.MEAS <analysis_type> <name> <measurement_spec>
.MEASURE <analysis_type> <name> <measurement_spec>
```

| Field | Meaning | Values |
|-------|---------|--------|
| `analysis_type` | Which simulation type to measure | `TRAN`, `AC`, `DC`, `OP`, `NOISE` |
| `name` | A label you choose — this is the key used to look up the result in C# | Any identifier (e.g. `rise_time`, `vmax`) |
| `measurement_spec` | What to measure and how (described in detail below) | One of the 12 measurement types |

## Accessing Results in C#

Save the first rise-time example as `rise.cir` and run the console program
with `dotnet run -- rise.cir`. After each simulation, `model.Measurements`
contains a list of results for each measurement name.

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var compilation = SpiceCompiler.CompileFile(args[0]);
var model = compilation.Model
    ?? throw new InvalidOperationException(string.Join(Environment.NewLine, compilation.Diagnostics));

// Run all simulations — measurements are computed automatically
foreach (var sim in model.Simulations)
{
    sim.Execute(model.Circuit);
}

// Look up a measurement by its name
if (model.Measurements.TryGetValue("rise_time", out var results))
{
    foreach (var result in results)
    {
        Console.WriteLine($"Rise time = {result.Value} ({result.SimulationName})");
        Console.WriteLine($"Success = {result.Success}");
    }
}
```

Check `Success` before using `Value`. Use `SimulationName` to identify
the run when several results share a measurement name.

| Property | Type | Description |
|----------|------|-------------|
| `Name` | `string` | The measurement name from your `.MEAS` statement |
| `Value` | `double` | The numeric result (`double.NaN` if the measurement failed) |
| `Success` | `bool` | `true` if the measurement found a valid result |
| `MeasurementType` | `string` | One of: `TRIG_TARG`, `WHEN`, `FIND_WHEN`, `FIND_AT`, `MIN`, `MAX`, `AVG`, `RMS`, `PP`, `INTEG`, `DERIV`, `PARAM` |
| `SimulationName` | `string` | Identifies which simulation produced this result |

---

## Quick Reference — All Measurement Types

| Type | What It Returns | Read More |
|------|----------------|-----------|
| <a id="trigtarg--timing-measurements"></a><a id="example-2--propagation-delay-between-input-and-output"></a><a id="example-3--fall-time-with-fall-qualifier"></a><a id="example-4--using-cross-to-match-any-edge-direction"></a><a id="example-5--using-td-to-delay-the-search-start"></a>`TRIG … TARG` | Time (or sweep) difference between two threshold crossings | [TRIG/TARG](meas-timing.md#trigtarg--timing-measurements) |
| <a id="when--threshold-crossing-time"></a><a id="example-1--when-does-vout-reach-5-v"></a><a id="example-2--second-rising-crossing-of-a-square-wave"></a><a id="example-3--first-falling-crossing"></a><a id="example-4--using-td-to-skip-early-crossings"></a><a id="example-5--finding-the-last-crossing"></a><a id="example-6--what-happens-when-the-signal-never-crosses-the-threshold"></a>`WHEN` | Time (or sweep value) at which a signal crosses a threshold | [WHEN](meas-timing.md#when--threshold-crossing-time) |
| <a id="findwhen--value-at-a-threshold-crossing"></a><a id="example-1--output-voltage-when-input-crosses-25-v"></a><a id="example-2--find-current-through-a-resistor-when-voltage-reaches-a-threshold"></a><a id="example-3--using-rise2-to-pick-a-specific-crossing"></a>`FIND … WHEN` | Value of signal A at the moment signal B crosses a threshold | [FIND/WHEN](meas-timing.md#findwhen--value-at-a-threshold-crossing) |
| <a id="findat--value-at-a-specific-point"></a><a id="example-1--voltage-at-a-specific-time"></a><a id="example-2--constant-voltage-check"></a>`FIND … AT` | Value of a signal at a specified time, frequency or sweep value | [FIND/AT](meas-timing.md#findat--value-at-a-specific-point) |
| <a id="max--maximum-value"></a>`MAX` | Maximum value of a signal | [MAX](meas-statistics.md#max--maximum-value) |
| <a id="min--minimum-value"></a>`MIN` | Minimum value of a signal | [MIN](meas-statistics.md#min--minimum-value) |
| <a id="avg--average-value"></a><a id="example-1--dc-voltage-across-a-resistor-divider"></a><a id="example-2--average-over-a-window"></a>`AVG` | Average weighted by spacing along the x-axis | [AVG](meas-statistics.md#avg--average-value) |
| <a id="rms--root-mean-square"></a><a id="example--rms-of-a-sine-wave"></a>`RMS` | Root mean square | [RMS](meas-statistics.md#rms--root-mean-square) |
| <a id="pp--peak-to-peak"></a>`PP` | Peak-to-peak (max − min) | [PP](meas-statistics.md#pp--peak-to-peak) |
| <a id="integ--integration"></a><a id="example-1--integral-of-a-constant-voltage"></a><a id="example-2--integral-over-a-sub-window"></a>`INTEG` | Trapezoidal integral | [INTEG](meas-statistics.md#integ--integration) |
| <a id="deriv--derivative-at-a-point"></a><a id="example-1--slope-of-a-linear-ramp"></a><a id="example-2--derivative-at-a-threshold-crossing-deriv-with-when"></a>`DERIV` | Derivative at a single point | [DERIV](meas-statistics.md#deriv--derivative-at-a-point) |
| <a id="param--computed-expression"></a><a id="example-1--ratio-of-max-to-min"></a><a id="example-2--more-complex-expressions"></a>`PARAM` | Evaluate an arithmetic expression using other measurement results | [PARAM](meas-statistics.md#param--computed-expression) |

## Common Qualifiers

Crossing searches default to `CROSS=1`. In the syntax below, replace
`<edge>` with one qualifier such as `RISE=1`, `FALL=2` or `CROSS=LAST`.
The reader counts crossings in simulation order and interpolates their positions
between samples. Limit the [maximum transient step](tran.md#syntax) if a pulse
or oscillation might fit entirely between two samples.

| Qualifier | Meaning | Example |
|-----------|---------|---------|
| `VAL=<v>` | Threshold voltage/current value | `VAL=5.0` |
| `RISE=<n>` | Match the *n*th **rising** crossing | `RISE=1` (first rising edge) |
| `RISE=LAST` | Match the **last** rising crossing | `RISE=LAST` |
| `FALL=<n>` | Match the *n*th **falling** crossing | `FALL=2` (second falling edge) |
| `FALL=LAST` | Match the **last** falling crossing | `FALL=LAST` |
| `CROSS=<n>` | Match the *n*th crossing in **either** direction | `CROSS=3` |
| `CROSS=LAST` | Match the **last** crossing in either direction | `CROSS=LAST` |
| `TD=<x>` | Ignore crossings below this x-axis value for `TRIG`, `TARG` or `WHEN` | `TD=5u` |
| `FROM=<x>` | Start of the measurement window | `FROM=2u` |
| `TO=<x>` | End of the measurement window | `TO=8u` |
| `AT=<x>` | Evaluate at a specific point (used in DERIV and FIND) | `AT=5u` |

---

## Measurement Types In Detail

- [Timing and sampled values](meas-timing.md) covers delays, edge counts and readings at a specific time or threshold.
- [Statistics and calculations](meas-statistics.md) covers extrema, averages, integrals, slopes and formulas that use earlier results.

## FROM/TO Windowing

Use `FROM` and `TO` to restrict the x-axis range for `MAX`, `MIN`, `AVG`,
`RMS`, `PP`, `INTEG`, `DERIV`, `WHEN` and `FIND/WHEN`.

```
.MEAS TRAN vmax_win MAX V(OUT) FROM=5u TO=15u
.MEAS TRAN vavg_win AVG V(OUT) FROM=2u TO=8u
.MEAS TRAN t_in_window WHEN V(OUT)=2.5 RISE=1 FROM=0 TO=30e-6
```

- Both bounds are inclusive. `FROM` is the lower bound and `TO` the upper
  bound even for a descending DC sweep. Omit either for an open-ended range.
- Windowed statistics interpolate boundaries between samples and use only the
  overlap with the recorded range. An empty window fails the measurement.
- `INTEG` follows sweep order, so a descending sweep reverses the sign of the
  integral. `AVG` and `RMS` divide by the signed span.

---

## AC Measurements

The [AC solver](ac.md) computes complex voltages. A plain `V(node)` export
returns the real component. Choose the export for the quantity you want.

| Export | Description | Example Use |
|--------|-------------|-------------|
| `VM(node)` | Voltage magnitude | Detecting the −3 dB point |
| `VDB(node)` | Voltage in decibels ($20\log_{10}$) | Gain in dB |
| `VP(node)` | Voltage phase (radians) | Phase shift |
| `VR(node)` | Real part of complex voltage | |
| `VI(node)` | Imaginary part of complex voltage | |

### Example — Measuring bandwidth from a frequency sweep

```spice
RC bandwidth
V1 in 0 AC 1
R1 in out 1k
C1 out 0 1u
.AC DEC 100 1 10k
.MEAS AC bw_point WHEN VM(out)=0.707
.MEAS AC max_gain MAX VM(out)
.MEAS AC bw_db WHEN VDB(out)=-3
.END
```

With a 1 V input, `max_gain` is close to 1. Both threshold crossings are
near 159 Hz. The exact half-power level is about −3.0103 dB.

Both the prefix syntax and nested function syntax are supported:

| Prefix Syntax | Nested Syntax | Description |
|---------------|---------------|-------------|
| `VM(out)` | `mag(V(out))` | Voltage magnitude |
| `VDB(out)` | `db(V(out))` | Voltage in decibels |
| `VP(out)` | `phase(V(out))` or `ph(V(out))` | Voltage phase |
| `VR(out)` | `real(V(out))` or `re(V(out))` | Voltage real part |
| `VI(out)` | `imag(V(out))` or `im(V(out))` | Voltage imaginary part |
| `IM(R1)` | `mag(I(R1))` | Current magnitude |
| `IDB(R1)` | `db(I(R1))` | Current in decibels |
| `IP(R1)` | `phase(I(R1))` | Current phase in radians |

These AC exports are also available in `.PRINT AC`, `.PLOT AC` and `.SAVE AC`.

---

## Interaction with .STEP

Each [`.STEP`](step.md) point runs as a separate simulation. Numeric qualifiers
such as `AT` and `VAL` can reference the current parameter value.

```spice
RC charge at three input voltages
V1 in 0 {V_val}
R1 in out 10k
C1 out 0 1u
.IC V(out)=0
.TRAN 10u 50m 10u
.STEP PARAM V_val LIST 2 5 10
.MEAS TRAN vmax MAX V(out)
.MEAS TRAN t_half WHEN V(out) VAL={V_val/2} RISE=1
.END
```

Each result list has three entries. The peaks scale with the input voltage,
while all three half-charge times should be close to 6.93 ms. Use
`SimulationName` to identify each sweep point.

---

## Complete Example — Multiple Measurements in One Netlist

This example combines timing, voltage and calculated measurements in a
single circuit.

```spice
* RC circuit with pulse input — comprehensive measurements
V1 IN 0 PULSE(0 10 0 1n 1n 25e-3 50e-3)
R1 IN OUT 10k
C1 OUT 0 1u
.IC V(OUT)=0.0
.TRAN 10u 50m 10u

* Timing: how long from 1V to 9V?
.MEAS TRAN rise_time TRIG V(OUT) VAL=1.0 RISE=1 TARG V(OUT) VAL=9.0 RISE=1

* When does V(OUT) first reach 5V?
.MEAS TRAN t_half WHEN V(OUT)=5.0

* Statistics
.MEAS TRAN vmax MAX V(OUT)
.MEAS TRAN vmin MIN V(OUT)
.MEAS TRAN vavg AVG V(OUT)
.MEAS TRAN vpp PP V(OUT)

* Derived
.MEAS TRAN midpoint PARAM='(vmax+vmin)/2'
.END
```

The input falls after 25 ms, so the capacitor reaches about 9.18 V before
discharging. Its minimum is 0 V and its midpoint is approximately 4.59 V.

---

## Known Limitations

- PARAM measurements must be declared **after** the measurements they reference (results are computed in declaration order, not via dependency resolution)
- When a threshold crossing is not found in the data, the measurement returns `Success = false` and `Value = NaN` rather than raising an error
- Missing signals and nonfinite measurement results also produce `Success = false` and `Value = NaN`. Check `ValidationResult` for details about invalid exports.

<a id="mna-view"></a>

## When measurements read the simulated waveform

`.MEAS` reads each exported solution of the [modified nodal analysis](solver/mna.md)
(MNA) equations. It computes
the result when the simulation finishes. The independent variable is time in
seconds for `.TRAN`, frequency in hertz for `.AC` and `.NOISE`, and the innermost
sweep value for `.DC`. An `.OP` run supplies a single point.

| Measurement | MNA relationship |
|-------------|------------------|
| `MAX V(OUT)` | Reads stored node-voltage results. |
| `FIND I(V1) AT=...` | Reads a stored branch-current result. |
| `DERIV V(OUT)` | Estimates the slope from saved output samples. |
| `PARAM='vmax/vmin'` | Computes from previous measurement results. |

A measurement can fail even when the circuit solution converges. For example,
the signal may never reach the requested threshold.

---

**[Beginner path · 7 of 7](../learning-paths.md#beginner)** · [← Frequency response](ac.md) · [Beginner challenge →](../learning-paths.md#beginner-challenge)
