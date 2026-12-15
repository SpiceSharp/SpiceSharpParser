# How SpiceSharp builds and solves an ideal diode

**Part 4 of 4** · [Overview](ideal-diode.md#guide-chapters) · [Previous — Diode equations](ideal-diode-equations.md)

Start with the [direct C# example](#direct-code-usage) to build the same 1 A test circuit as
[the netlist example](ideal-diode.md#enable-parser-mappings). The remaining sections trace how the parser selects
the component, how SpiceSharp solves it and how to compare its results
with LTspice.

## Direct Code Usage

You can also create the component directly without parsing a netlist:

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents;

var diode = new IdealDiode("D1", "in", "0");
diode.Parameters.OnResistance = 2.0;
diode.Parameters.OffResistance = 1e9;
diode.Parameters.ForwardVoltage = 1.0;

var circuit = new Circuit(
    new VoltageSource("V1", "in", "0", 3.0),
    diode);

var op = new OP("op");
var current = new RealPropertyExport(op, "D1", "i");

foreach (int _ in op.Run(circuit))
{
    Console.WriteLine(current.Value);
}
```

This prints approximately `1 A`, because:

$$
\frac{3\,\text{V} - 1\,\text{V}}{2\,\Omega} = 1\,\text{A}
$$

## How The Parser Selects The Component

The parser bridge has two pieces:

| Class | Role |
|-------|------|
| `IdealDiodeModelGenerator` | Reads `.MODEL ... D(...)`. If the model has ideal diode parameters, it creates an `IdealDiodeModel`; otherwise it delegates to the built-in diode model generator. |
| `IdealDiodeGenerator` | Reads `D...` instances. If the referenced model is an `IdealDiodeModel`, it creates an `IdealDiode`; otherwise it delegates to the built-in diode generator. |

The flow is:

```text
reader.Settings.UseCustomComponents()
  -> replace D model generator
  -> replace D component generator

.model did D(Ron=...)
  -> IdealDiodeModelGenerator detects Ron
  -> creates IdealDiodeModel
  -> stores model parameters

D1 in 0 did
  -> IdealDiodeGenerator resolves model did
  -> sees IdealDiodeModel
  -> creates IdealDiode
  -> binds live model parameters for each simulation
  -> applies simulation-local model sweep overlays, if any
  -> applies instance overrides
```

Classic diode models are delegated back to the existing parser behavior:

```text
.model regular D(Is=...)
  -> no ideal diode parameter
  -> built-in DiodeModel
  -> built-in Diode
```

The selected model is resolved again before simulation setup. This lets `L` and `W` expressions participate in binned model selection and lets stochastic or stepped simulations use their simulation-specific model data.

## How The SpiceSharp Component Works

`IdealDiode` is a normal two-pin SpiceSharp component:

```text
pin 0 = anode
pin 1 = cathode
```

During simulation setup, it creates behavior objects:

| Behavior | Used by | Purpose |
|----------|---------|---------|
| `Biasing` | `.OP`, `.DC`, and operating-point parts of transient | Evaluates diode current and conductance, then stamps the real-valued matrix. |
| `Frequency` | `.AC` | Uses the operating-point conductance for small-signal AC. |

The component is memoryless. It does not add dynamic state for charge or capacitance.

### Biasing Stamp

At each biasing load, the behavior:

1. Reads the present internal diode voltage.
2. Divides it by `N` to get the voltage across one series cell.
3. Evaluates current `i` and local conductance `gd`.
4. Scales current by `M` and conductance by `M / N`.
5. Stamps the internal diode conductance into the matrix.
6. Stamps the equivalent current into the right-hand side.
7. Stamps the zero-volt branch equation between the external and internal anodes.

The local linear form is:

$$
\begin{aligned}
i &\approx g_d \cdot v + i_{\text{eq}} \\
i_{\text{eq}} &= i - g_d \cdot v
\end{aligned}
$$

The conductance stamp is resistor-like:

| Matrix entry | Added value |
|--------------|-------------|
| `Y[internal_anode, internal_anode]` | `+gd` |
| `Y[cathode, cathode]` | `+gd` |
| `Y[internal_anode, cathode]` | `-gd` |
| `Y[cathode, internal_anode]` | `-gd` |

The right-hand side receives the equivalent current source contribution.

### Series Resistance

The component always creates a private internal anode and a branch:

```text
external anode -- 0 V constraint -- internal anode -- ideal diode -- cathode
```

That fixed topology lets `Rs` be parsed or stepped without rebinding the
component, but for LTspice parity `Rs` is ignored electrically by the idealized
`Ron`/`Roff`/`Vfwd` model. Add an explicit resistor in series with the diode when
series resistance is required.

The standard `v`, `vj`, `gd`, and `p` exports are terminal-equivalent quantities.

### Convergence Check

The biasing behavior implements a convergence check using the diode current predicted from the previous local linearization:

$$
i_{\text{predicted}} = i_{\text{old}} + g_{d,\text{old}} \cdot \Delta v
$$

If the predicted current differs from the actual loaded current by more than the simulation tolerances, the iteration is marked as not converged and SpiceSharp continues iterating.

### AC Behavior

AC analysis uses the operating-point conductance. The conductance is the actual
local derivative from the selected operating region: `Ron`, `Roff`, `Rrev`, the
linear `Epsilon` or `RevEpsilon` ramp, or the derivative after `Ilimit` /
`RevIlimit` compression. The AC stamp uses the internal diode conductance, while
property exports report terminal voltage, terminal current, and terminal complex
power:

$$
y_{\text{ac}} = g_d
$$

There is no frequency-dependent capacitance in this model. That means the AC response of the diode itself is resistive and frequency independent. Any frequency response must come from surrounding capacitors, inductors, sources, or other dynamic components.

### Transient Behavior

The ideal diode has no charge storage, capacitance, or dynamic state of its own.
During transient analysis, SpiceSharp solves the circuit operating point at each
time step using the same memoryless current law used by `.OP` and `.DC`. Source
waveforms, capacitors, inductors, and other dynamic elements in the surrounding
circuit determine the time-dependent behavior.

## LTspice Golden Comparison

The test project includes an optional LTspice-backed golden comparison for the
ideal diode. It is skipped by default so normal test runs do not require LTspice
to be installed.

To enable it, set `LTSPICE_EXE` to the LTspice executable path and run the
focused ideal-diode tests:

```powershell
$env:LTSPICE_EXE = "C:\Program Files\ADI\LTspice\LTspice.exe"
dotnet test .\src\SpiceSharpParser.Tests\SpiceSharpParser.Tests.csproj --filter FullyQualifiedName~IdealDiode
```

The golden test generates temporary LTspice `.cir` files, runs LTspice in batch
ASCII mode, parses the LTspice `.raw` output, and compares the results against
the custom `IdealDiode` implementation.

The external golden suite covers:

| Analysis | Comparison |
|----------|------------|
| `.DC` | Sweeps diode voltage and compares `I(D1)` for each sampled point. |
| `.AC` | Compares complex small-signal voltages, including nonlinear derivative cases around `Ilimit`, `Epsilon`, `RevEpsilon`, reverse breakdown, and finite `Roff` smoothing. |
| `.TRAN` | Runs a sinusoidal bridge rectifier and compares the rectified waveform against equivalent operating-point samples. |

The `.DC` case matrix covers:

| Case | Parameters exercised |
|------|----------------------|
| Forward and off regions | `Ron`, `Roff`, `Vfwd` |
| Reverse breakdown | `Vrev`, `Rrev` |
| Current limiting | `Ilimit`, `RevIlimit` |
| Transition smoothing | `Epsilon`, `RevEpsilon`, including finite-`Roff` ramps |
| Scaling and ignored shared syntax | `area`, `M`, `N`, `Rs`, `off` |

The `.AC` derivative matrix covers:

| Case | What it checks |
|------|----------------|
| Forward biased | Small-signal conductance from `Ron`. |
| Forward current limit | Reduced derivative after `Ilimit` tanh compression. |
| Forward epsilon ramp | Conductance inside the `Epsilon` transition window. |
| Finite `Roff` forward epsilon | Ramp derivative when the off line has visible slope. |
| Reverse epsilon ramp | Conductance inside the `RevEpsilon` transition window. |
| Finite `Roff` reverse epsilon | Reverse ramp derivative when the off line has visible slope. |
| Reverse breakdown | Small-signal conductance from `Rrev`. |

**Part 4 of 4** · [Overview](ideal-diode.md#guide-chapters) · [Previous — Diode equations](ideal-diode-equations.md)
