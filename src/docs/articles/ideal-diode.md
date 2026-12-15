# LTspice-Style Ideal Diode

**Part 1 of 4** · [All chapters](#guide-chapters) · [Next — Examples and sweeps](ideal-diode-examples.md)

How much current flows through a diode with 3 V across it? For a simple
model with a 1 V forward drop and 2 Ω on resistance, the remaining 2 V
drives **1 A**. The first example checks that calculation.

## When To Use It

Use this model for a clamp, rectifier or supply switch when you know
three values.

| Parameter | Meaning | Example |
| --- | --- | --- |
| `Vfwd` | Approximate voltage where the diode starts conducting strongly | 1 V |
| `Ron` | Resistance once the diode conducts | 2 Ω |
| `Roff` | Resistance while it blocks current | 1 GΩ |

Here **ideal** means that simple rules describe the conducting and
blocking states. A finite `Ron` still produces a voltage drop and a
finite `Roff` still lets a small current through. For junction capacitance,
stored charge, temperature dependence or noise, use a
[semiconductor diode](diode.md).

## Installation

Install the optional package in the project that reads the netlist.

```bash
dotnet add package SpiceSharpParser.CustomComponents
```

## Enable Parser Mappings

Enable the custom mappings when compiling the netlist. This console
example runs an operating-point analysis and prints the current through
the diode.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;

var netlist = """
    Ideal diode example
    V1 in 0 3
    D1 in 0 did
    .model did D(Ron=2 Roff=1e9 Vfwd=1)
    .op
    .save @D1[i]
    .end
    """;

var result = SpiceCompiler.CompileText(netlist, new SpiceCompileOptions
{
    Dialect = SpiceDialect.LTspice,
    ConfigureReader = settings => settings.UseCustomComponents(),
});
var model = result.Model
    ?? throw new InvalidOperationException(string.Join(Environment.NewLine, result.Diagnostics));
var op = model.Simulations.Single();
var current = model.Exports.Single();
op.EventExportData += (_, _) => Console.WriteLine($"{current.Extract():G6} A");
op.Execute(model.Circuit);
```

The output should be `1 A`. Try changing `Ron=2` to `Ron=4`.
The same 2 V across twice the resistance gives **0.5 A**.

To use the separate parser and reader APIs, call
`reader.Settings.UseCustomComponents()` before `reader.ReadResult(...)`.
The extension recognizes ideal-diode parameters and leaves ordinary
semiconductor models with the built-in reader.

### Where to go next

- Try a [5 V clamp](#complete-example) with a series resistor. Expect
  about 0.743 V at the output.
- Check [current direction](#current-and-voltage-sign), [scaling](ideal-diode-examples.md#parameter-scaling)
  and [troubleshooting](#troubleshooting) if the result surprises you.
- See how two supplies share a load in the [redundant power input recipe](../../../circuits/cookbook/custom-components/ideal-diode-power-or/README.md).
- For the equations and supported analyses, see the [current law](ideal-diode-equations.md#current-law)
  and [compatibility snapshot](#compatibility-snapshot).

## Netlist Syntax

The instance syntax is the normal diode syntax:

```spice
D<name> <anode> <cathode> <model_name> [<area>] [ON|OFF] [M=<m>] [N=<n>] [L=<length>] [W=<width>] [<parameter>=<value> ...]
```

The custom component is selected when the referenced `.MODEL D(...)` contains at least one ideal diode model parameter:

```spice
.model did D(Ron=2 Roff=1e9 Vfwd=1)
D1 in 0 did
```

A classic model remains a classic diode:

```spice
.model regular D(Is=1e-12 N=1)
D1 in 0 regular
```

`Rs` alone does not select the ideal diode, because `Rs` is also a classic diode model parameter. At least one of `Ron`, `Roff`, `Vfwd`, `Vrev`, `Rrev`, `Ilimit`, `RevIlimit`, `Epsilon`, or `RevEpsilon` must be present on the model.

If multiple suffixed models share a base name, instance `L=` and `W=` values are used with model `Lmin`, `Lmax`, `Wmin`, and `Wmax` selection parameters.

```spice
D1 in 0 did L=0.5 W=5
.model did.fast D(Ron=2 Roff=1e9 Vfwd=1 Lmin=0.1 Lmax=1 Wmin=1 Wmax=10)
.model did.slow D(Ron=4 Roff=1e9 Vfwd=1 Lmin=1 Lmax=10 Wmin=10 Wmax=100)
```

In this example, `D1` selects `did.fast`.

## Parameters

### Model Parameters

| Parameter | Description | Default |
|-----------|-------------|---------|
| `Ron` | Forward on resistance | 1 ohm |
| `Roff` | Off resistance | If omitted, the off-state **conductance** uses the larger of `Gmin` and the model's minimum conductance. |
| `Vfwd` | Forward threshold voltage | 0 V |
| `Vrev` | Reverse breakdown voltage magnitude | not enabled |
| `Rrev` | Reverse breakdown resistance | `Ron` if omitted |
| `Ilimit` | Forward current limit | not enabled |
| `RevIlimit` | Reverse current limit | not enabled |
| `Epsilon` | Forward transition smoothing width | 0 V |
| `RevEpsilon` | Reverse transition smoothing width | 0 V |

### Instance Parameters

| Parameter | Description | Default |
|-----------|-------------|---------|
| `area` | Accepted by diode syntax, ignored by the idealized model | 1 |
| `M` | Positive parallel multiplier | 1 |
| `N` | Positive series multiplier | 1 |
| `L` | Length used only for binned model selection | not set |
| `W` | Width used only for binned model selection | not set |
| `ON` / `OFF` | Initial state hint | on |
| `Ron`, `Roff`, `Vfwd`, `Vrev`, `Rrev`, `Ilimit`, `RevIlimit`, `Epsilon`, `RevEpsilon` | SpiceSharpParser instance override for the same model parameter | model value |
| `Rs` | Accepted by shared diode parameter handling, ignored by the idealized model | 0 ohm |

For the ideal diode, `N` is a series multiplier. This differs from the classic diode model, where model parameter `N` is the emission coefficient.

`L` and `W` are not electrical parameters of the ideal diode. They are evaluated during simulation setup to select a matching suffixed model.

For strict LTspice netlist parity, put the ideal-diode electrical parameters on
the `.model` line. Instance-level ideal-parameter overrides are accepted by this
custom component as a SpiceSharpParser extension and are useful when a generated
netlist needs per-instance tuning.

## Current And Voltage Sign

The anode is the first diode node and the cathode is the second diode node:

```spice
D1 anode cathode did
```

Positive diode voltage is:

$$
V(\text{anode}, \text{cathode})
$$

Positive diode current flows from anode to cathode. Property exports follow that sign convention:

```spice
.save @D1[v] @D1[vj] @D1[i] @D1[gd] @D1[p]
```

| Export | Meaning |
|--------|---------|
| `@D1[v]` or `@D1[vd]` | Terminal diode voltage |
| `@D1[vj]` or `@D1[vdiode]` | Internal ideal-diode voltage; equal to terminal voltage for the LTspice-parity idealized model |
| `@D1[i]`, `@D1[id]`, or `@D1[c]` | Diode current |
| `@D1[gd]` | Terminal small-signal conductance at the operating point |
| `@D1[p]` or `@D1[pd]` | Terminal diode branch power |

When the diode is reverse biased, `@D1[i]` is usually negative.

## Complete Example

To run this clamp, substitute the netlist below into the
[mapping example](#enable-parser-mappings). The clamp saves two signals.
Replace `var current = model.Exports.Single();` with
`var current = model.Exports.Single(e => e.Name == "@D1[i]");` to read
the current in amperes. For voltage, select `"V(out)"` and print volts.

```spice
Ideal diode clamp
V1 in 0 5
R1 in out 10
D1 out 0 did
.model did D(Ron=0.1 Roff=1e9 Vfwd=0.7 Ilimit=10)
.op
.save V(out) @D1[i]
.end
```

The [current law](ideal-diode-equations.md#current-law) gives the following conductances and currents.

$$
\begin{aligned}
g_{\text{on}} &= \frac{1}{0.1} = 10\,\text{S} \\
g_{\text{off}} &= \frac{1}{10^9} = 1\,\text{nS} \\
i_{\text{on}}(v) &= 10 \cdot (v - 0.7) \\
i_{\text{off}}(v) &= 10^{-9} \cdot v
\end{aligned}
$$

Because `Roff` is so large, the forward boundary is approximately:

$$
v_{\text{fwd,boundary}} \approx 0.7\,\text{V}
$$

With the 10 ohm source resistor, the operating point is approximately:

$$
\begin{aligned}
I &\approx \frac{5 - V(\text{out})}{10} \\
I &\approx \frac{V(\text{out}) - 0.7}{0.1} \\
I &\approx 0.426\,\text{A} \\
V(\text{out}) &\approx 0.743\,\text{V}
\end{aligned}
$$

The `Ilimit=10` parameter is still part of the model. It matters when the
surrounding circuit tries to push the pre-limit forward current toward 10 A:

$$
i_{\text{limited}} = 10 \cdot \tanh\left(\frac{i_0}{10}\right)
$$

## Compatibility Snapshot

| Area | Status |
|------|--------|
| Model detection | Selected when a `.MODEL D(...)` contains `Ron`, `Roff`, `Vfwd`, `Vrev`, `Rrev`, `Ilimit`, `RevIlimit`, `Epsilon`, or `RevEpsilon`. |
| `.OP` / `.DC` | Uses an LTspice-style piecewise linear current law with forward, off, reverse-breakdown, smoothing, and current-limiting regions. |
| `.AC` | Uses the operating-point derivative, including derivatives from `Ilimit`, `RevIlimit`, `Epsilon`, `RevEpsilon`, finite `Roff`, and reverse breakdown. |
| `.TRAN` | Memoryless device behavior; transient operating points use the same current law at each time point. |
| Scaling | Supports LTspice-style `M` parallel scaling and `N` series scaling. |
| Shared diode syntax | Accepts `area`, `OFF`, `L`, `W`, and `Rs`. `area` and `Rs` are ignored electrically for LTspice ideal-diode parity. |
| External parity tests | Optional comparisons with LTspice cover `.DC`, `.AC`, and `.TRAN` behavior. |

## Unsupported Or Ignored Parameters

When an ideal diode model is selected, the custom parser keeps the ideal-diode parameters and ignores classic diode model parameters such as:

```text
Is, Tnom, N, Tt, Cjo, Cj0, Vj, M, Eg, Xti, Fc, BV, IBV, Kf, Af
```

The instance parameters `temp` and `ic` are ignored for the ideal diode. Unsupported ideal diode instance parameters produce validation errors.

Metadata-style LTspice parameters such as `mfg`, `pn`, `description`, and ratings such as `irms` or `ipk` are ignored.

## Limitations

- The component is memoryless: it does not model junction capacitance or charge storage.
- It does not provide noise behavior.
- It does not model temperature-dependent semiconductor behavior.
- Classic diode parameters such as `Is`, `Cjo`, `Tt`, and `BV` are ignored when an ideal diode model is selected.
- `UseCustomComponents()` is required. Without it, the core parser treats LTspice ideal diode parameters as unsupported in LTspice compatibility mode.

## Troubleshooting

| Symptom | Likely cause | Fix |
|---------|--------------|-----|
| `Ron` or `Vfwd` is reported as unsupported | Custom mappings are not enabled | Call `reader.Settings.UseCustomComponents()` before `Read()`. |
| A classic diode unexpectedly behaves like an ideal diode | The model contains at least one ideal diode parameter | Remove `Ron`, `Roff`, `Vfwd`, `Vrev`, `Rrev`, `Ilimit`, `RevIlimit`, `Epsilon`, or `RevEpsilon` from the model. |
| `N` does not behave like emission coefficient | In the ideal diode, `N` is the series multiplier | Use a classic diode model for emission-coefficient behavior. |
| A binned model sweep does not affect the selected diode | The sweep target does not match the requested or selected model name | Use the base model name, such as `did(Ron)`, or the selected suffixed name, such as `did.fast(Ron)`. |
| AC result has no diode capacitance effect | The ideal diode has no capacitance model | Add explicit capacitors or use a classic diode model. |
| DC or transient convergence is rough near switching | The transition is too sharp | Add `Epsilon` or `RevEpsilon`, or reduce extreme `Ron`/`Roff` ratios. |

## Guide chapters

1. **[Setup and first clamp](#when-to-use-it)**\
   [Setup](#enable-parser-mappings) · [Parameters](#parameters) · [5 V clamp](#complete-example) · [Troubleshooting](#troubleshooting)
2. **[Ideal diode examples, scaling and sweeps](ideal-diode-examples.md)**\
   <a id="worked-examples"></a>[Test circuits](ideal-diode-examples.md#worked-examples) ·
   <a id="forward-conduction"></a>[Forward current](ideal-diode-examples.md#forward-conduction) ·
   <a id="off-leakage"></a>[Leakage](ideal-diode-examples.md#off-leakage) ·
   <a id="reverse-clamp"></a>[Reverse clamp](ideal-diode-examples.md#reverse-clamp) ·
   <a id="series-and-parallel-multipliers"></a>[Series and parallel cells](ideal-diode-examples.md#series-and-parallel-multipliers) ·
   <a id="current-limited-clamp"></a>[Current limit](ideal-diode-examples.md#current-limited-clamp) ·
   <a id="parameter-scaling"></a>[Scaling](ideal-diode-examples.md#parameter-scaling) ·
   <a id="model-parameter-sweeps"></a>[Parameter sweeps](ideal-diode-examples.md#model-parameter-sweeps)
3. **[Ideal diode current and conductance](ideal-diode-equations.md)**\
   <a id="mna-view"></a>[Matrix view](ideal-diode-equations.md#mna-view) ·
   <a id="current-law"></a>[Current law](ideal-diode-equations.md#current-law) ·
   <a id="local-evaluation-algorithm"></a>[Evaluation algorithm](ideal-diode-equations.md#local-evaluation-algorithm) ·
   <a id="reverse-breakdown"></a>[Reverse breakdown](ideal-diode-equations.md#reverse-breakdown) ·
   <a id="current-limiting"></a>[Current limiting](ideal-diode-equations.md#current-limiting) ·
   <a id="transition-smoothing"></a>[Smoothing](ideal-diode-equations.md#transition-smoothing)
4. **[How SpiceSharp builds and solves an ideal diode](ideal-diode-implementation.md)**\
   <a id="direct-code-usage"></a>[Direct C# use](ideal-diode-implementation.md#direct-code-usage) ·
   <a id="how-the-parser-selects-the-component"></a>[Parser selection](ideal-diode-implementation.md#how-the-parser-selects-the-component) ·
   <a id="how-the-spicesharp-component-works"></a>[SpiceSharp component](ideal-diode-implementation.md#how-the-spicesharp-component-works) ·
   <a id="biasing-stamp"></a>[Matrix entries](ideal-diode-implementation.md#biasing-stamp) ·
   <a id="series-resistance"></a>[Series resistance](ideal-diode-implementation.md#series-resistance) ·
   <a id="convergence-check"></a>[Convergence](ideal-diode-implementation.md#convergence-check) ·
   <a id="ac-behavior"></a>[AC](ideal-diode-implementation.md#ac-behavior) ·
   <a id="transient-behavior"></a>[Transient](ideal-diode-implementation.md#transient-behavior) ·
   <a id="ltspice-golden-comparison"></a>[LTspice tests](ideal-diode-implementation.md#ltspice-golden-comparison)

**Part 1 of 4** · [All chapters](#guide-chapters) · [Next — Examples and sweeps](ideal-diode-examples.md)
