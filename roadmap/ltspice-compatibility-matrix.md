---
title: LTspice Compatibility Matrix
status: Tested netlist features and known limitations
scope: SpiceSharpParser, SpiceSharp and optional SpiceSharpParser.CustomComponents
last_reviewed: 2026-12-15
---

# LTspice Compatibility Matrix

Use this reference when importing an LTspice **text netlist**. Schematic
and symbol files (`.asc` and `.asy`) are outside its scope. The tables
describe the code and tests in this checkout. A row covers the listed
forms and analyses only.

## Before importing a netlist

1. Set `SpiceCompileOptions.Dialect = SpiceDialect.LTspice` before calling
   `SpiceCompiler.CompileFile` or `CompileText`. The default is
   `SpiceDialect.Spice3`. With the separate parser and reader APIs, set
   `CompatibilityOptions.LTspice` on both.
2. The core rows use `SpiceSharp-Parser` with its SpiceSharp dependencies.
   For [custom devices](#custom-devices), install
   `SpiceSharpParser.CustomComponents` and enable `UseCustomComponents()`.
   The [A-device example](../src/docs/articles/a-devices.md#enable-a-device-parsing)
   shows the compiler setup.
3. Check `result.Success` before using `result.Model`. Inspect
   `result.Compatibility` and the [diagnostic codes](../src/docs/diagnostics.md)
   for unsupported or ignored constructs. Verify the operating point and
   the measurements that matter to your circuit.

## How to read the evidence

| Evidence | What it establishes |
|---|---|
| Parse only | The syntax was recognized. Translation and simulation are unverified. |
| Read | Tests check the translated entities, options, or parameters. |
| Smoke | A representative circuit executes. |
| Analytic | Tests compare selected results with expected values. |
| External | Optional tests compare selected results against LTspice, sometimes using an equivalent circuit. |
| Ignored | The reader recognizes the construct and warns that it has no effect. |
| Rejected | The reader reports an unsupported construct or invalid form. Some features require additional engine support. |

A **parser shim** translates a spelling or generates ordinary circuit
elements. Some shims have no diagnostic. An **audit gap** in the
[compatibility plan](ltspice-netlist-compatibility-plan.md) has no support
claim. `Compatibility.IsFullyCompatible` summarizes reported issues.
It can be true with ignored metadata and cannot establish numerical parity.

## Analyses and output

| Netlist form | Behavior in LTspice mode | Evidence and limits |
|---|---|---|
| [`.tran <step> <stop>`](../src/docs/articles/tran.md) with [`.save`](../src/docs/articles/save.md) and [`.meas`](../src/docs/articles/meas.md) | Creates a transient simulation with exports and measurements. | Analytic transient example. In the three-number form the last value is the maximum step. Use four numbers for both start time and maximum step. |
| `.tran <Tstop>` or `.tran <Tstop> UIC` | Sets the initial and maximum steps to `Tstop / 50`. `UIC` skips the initial operating point. | Smoke. The default dialect rejects the one-number form. This rule does not reproduce LTspice's adaptive step sequence. |
| `.tran` modifiers `startup`, `steady`, `nodiscard`, `step` | Rejected. | The diagnostic names the unsupported modifier. |
| [`.four`](../src/docs/articles/four.md) | Analyzes transient data. Read `model.FourierAnalyses` after execution, one result per signal and stepped transient simulation. | Analytic. Check the fundamental frequency, signal availability and recording length. A transient analysis is required. |
| [`.noise`](../src/docs/articles/noise.md) with [`.print noise`](../src/docs/articles/print.md) | With no signal list, the table contains frequency and output and input-referred noise densities. An explicit signal requests that export instead. | Analytic RC filter and sweep tests in the core parser. For a voltage reference, density is in V²/Hz. This table format is specific to SpiceSharpParser. |
| `.backanno` | Ignored with a warning. The default dialect rejects it. | Smoke. Annotation metadata has no runtime effect. |
| `.tf`, `.net`, `.loadbias`, `.savebias`, `.machine`, `.endmachine`, `.ferret` | Rejected after parsing as controls. | Transfer-function analysis, network post-processing, solver-state files and state machines are unsupported. The parser does not download files for `.ferret`. |

A table or measurement can be present even when the linter reports
[SSP5009](../src/docs/diagnostics.md#ssp5009). Use `.SAVE` when you also need
sample-by-sample values in `model.Exports`.

## Files and options

| Netlist form | Behavior | Evidence and limits |
|---|---|---|
| [`.include` or `.inc`](../src/docs/articles/include.md) | Inserts a file in place. Nested relative paths start in the including file's directory. | Local file tests cover quoted Windows paths, slash-separated paths and nested files. |
| [`.lib <file>`](../src/docs/articles/lib.md) | Reads the whole file. | Smoke with an unsectioned library. |
| `.lib <file> <section>` | Selects a named section. Nested libraries and includes resolve relative to the parent library. | Local tests include quoted paths and nested selection. A missing section or terminator raises [SSP2000](../src/docs/diagnostics.md#ssp2000). |
| Circular `.include`, `.inc`, or file-backed `.lib` | Rejected. The dependency that closes the cycle has status `Circular`. | Reusing a file in separate branches or loading another section of the same file is allowed. |
| [`.options`](../src/docs/articles/options.md) viewer and formatting settings | Ignored with a warning in LTspice mode. | Tested names are `plotwinsize`, `plotreltol`, `plotvntol`, `plotabstol`, `numdgt`, `measdgt`, `meascplxfmt`, `baudrate` and `fastaccess`. The default reader rejects assignments such as `plotwinsize=0`. |
| Solver settings `cshunt`, `gshunt`, `srcsteps`, `gminsteps`, `trtol`, `chgtol`, `pivrel`, `pivtol`, `ptrantau` | Rejected. | Removing a setting can change circuit behavior or convergence. Review the intended effect first. |

## Expressions and controlled sources

| Netlist form | Translation | Evidence and limits |
|---|---|---|
| [`B... V={expr}`](../src/docs/articles/behavioral-source.md), controlled-source `VALUE={expr}`, `TABLE`, `POLY` | Uses behavioral sources and expressions. | Analytic operating-point tests for each form. |
| [Source-level `LAPLACE`](../src/docs/articles/laplace.md) | `E` and `G` take a voltage probe. `F` and `H` take a source-current probe. | Analytic OP and AC coverage. Transient evidence includes undelayed first-order `E` and `G` low-pass sources. |
| `LAPLACE(input, transfer)` | Generates helpers for scalar inputs when needed. Supports `M=`, `TD=` and `DELAY=` inside the call. | Use a finite, proper rational transfer with nonsingular DC gain. See [limits on delayed and transient behavior](../src/docs/articles/laplace.md#current-limitations). |
| [`.param`](../src/docs/articles/param.md), [`.func`](../src/docs/articles/func.md) | Defines expressions and functions. | Analytic operating-point tests cover representative expressions. LTspice scope rules may differ. |
| `arccos`, `arcsin`, `arctan`, `fabs`, `sgn`, `round`, `pwr`, `pwrs`, `hypot`, `table`, `tbl` | Uses built-in functions and shims, including one-argument `round`. | Analytic. `pwr(-2,3)` gives 8 and `pwrs(-2,3)` gives −8. |
| `uplim` and `dnlim` | Smooth upper and lower limits. The third argument sets the transition zone. | Analytic and optional external operating-point tests. |
| `**`, `^`, `!`, `~`, `xor(a,b)`, single or doubled AND and OR operators | In LTspice mode both `**` and `^` mean exponentiation. `!` and `~` mean NOT. Use two-argument `xor` for XOR. | Analytic and optional external tests for LTspice aliases. Wrong `xor` arity produces a parser error. |
| Behavioral `rand(x)`, `random(x)`, `white(x)` | Deterministic values independent of timestep. `rand` holds each integer interval, `random` uses a delayed cubic transition and `white` uses full-interval cubic smoothing centered on zero. | Analytic and optional external tests check the transition shapes. The numerical sequence differs from LTspice. Zero-argument [`random()`](../src/docs/articles/mc.md) retains its separate behavior. |

**Portability tip.** Use `**` for powers across dialects. With
`SpiceDialect.PSpice`, `^` means XOR. Boolean precedence from highest to
lowest is `~`, `&`, `^`, `|`. The default Spice3 dialect rejects `~` and
uses `^` for exponentiation.

## Waveforms and source options

See the [voltage-source](../src/docs/articles/voltage-source.md) and
[current-source](../src/docs/articles/current-source.md) articles for syntax.

| Netlist form | Behavior | Evidence and limits |
|---|---|---|
| `EXP(v1 v2 td1 tau1 td2 tau2)` | Generates a two-stage exponential waveform. | Analytic and optional external transient tests. Check argument count and time constants. |
| `PULSE(... Ncycles)`, `SINE(... Ncycles)` | The eighth pulse argument or seventh sine argument limits the number of cycles. The pulse returns to its initial value and the sine to its offset. | Analytic and optional external transient tests. Check period or frequency and cycle count. |
| `PWL file=<path>` | Reads local two-column text with an optional header. | Transient tests cover spaces, tabs, commas, semicolons and leading blank or comment lines beginning with `;`, `#`, `*` or `//`. Empty, missing and malformed files produce diagnostics. |
| `PWL REPEAT FOR <n>` or `REPEAT FOREVER` | Expands finite repeats or repeats the waveform at runtime. End with `ENDREPEAT`. Relative `+time` values accumulate within a block. | Analytic tests and optional external evidence for finite repeats. `FOR=<n>` and `REPEAT=<n>` also work. Use increasing local times and consistent boundary values. Nested repeats, trigger restarts, `SCOPEDATA` and trailing specifications are unsupported. |
| PWL `TIME_SCALE_FACTOR`, `VALUE_SCALE_FACTOR` | Put assignments before inline points, a file or a repeat. Last assignment wins. Time scaling includes the repeat period. | Analytic, generated-C# and optional external tests. Use finite factors and a positive time factor. Zero or negative value factors are valid. |
| Independent source `tbl=(expr,x1,y1,...)` | Translates to behavioral `table(...)`. | Analytic operating-point test. |
| `wavefile=<path> [chan=<n>] [amplitude=<value>]` | LTspice mode defaults to channel 0. The default dialect requires an explicit channel. | Read and generated-C# tests. Missing files and invalid channels produce diagnostics. |
| `Rser`, `Cpar`, `load`, `R=<value>` | Generates a series resistor, shunt capacitor or shunt resistance. `R=` means series resistance for voltage sources and load resistance for current sources. | Analytic operating-point tests, current-source RC transient test and selected external comparisons. |

## Device models and parasitics

The reader adds ordinary helper components for the parasitics below. A
read test confirms the resulting circuit structure. Numerical comparisons
cover only the cases named in the final column.

| Device or model | Behavior in LTspice mode | Evidence and limits |
|---|---|---|
| R/C model `tc=a[,b]` | Maps to `tc1` and `tc2`. | Read. More than two coefficients are rejected. |
| Metadata and ratings | Recognized `mfg`, `manufacturer`, `pn`, `part`, `desc`, `description`, `V`, `Irms` and `Ipk` entries are ignored with warnings. | Diagnostic tests. These fields do not enforce device ratings. |
| [Resistor](../src/docs/articles/resistor.md) | `Rser` in series, `Rpar` and `Cpar` in parallel. | Analytic OP and transient tests. LTspice rejects these options directly on a resistor, so the optional external test uses an explicit equivalent network. |
| [Capacitor](../src/docs/articles/capacitor.md) | `Rser` and `Lser` in series, `Rpar` and `Cpar` in parallel. | OP and transient evidence for resistance and `Cpar`, read evidence for `Lser`. Optional external comparison for `Rpar`. |
| [Inductor](../src/docs/articles/inductor.md) | `Rser` and `Lser` in series, `Rpar`, `RLshunt` and `Cpar` in parallel. | OP and transient evidence for resistance, read evidence for `Lser` and `Cpar`. |
| [SW](../src/docs/articles/voltage-switch.md) and [CSW](../src/docs/articles/current-switch.md) threshold aliases | `von`/`voff` map to `vt`/`vh` and `ion`/`ioff` to `it`/`ih` using midpoint and half-span. | Read. Supply a complete pair and avoid mixing native and alias forms. This mapping is specific to SW and CSW. |
| Switch `Vser`, `Lser`, `Ilimit` | Adds a series voltage source or inductor. Current limiting with `Ilimit` is rejected. | OP evidence for `Vser`, read evidence for `Lser`. |
| [MOSFET](../src/docs/articles/mosfet.md) | Use four terminals and model levels 1, 2 or 3. | Higher levels, three-terminal power-MOS syntax and `VDMOS` models are rejected. |
| Lossy or distributed lines | `O`/`LTRA` and `U`/`URC` require additional engine support. | Rejected. The [lossless T line](../src/docs/articles/transmission-line.md) represents different physics. |

## Custom devices

These forms require the
[custom-components package](../src/SpiceSharpParser.CustomComponents/README.md)
and its reader mappings. The core reader alone reports an unsupported
construct.

| Form | Supported behavior | Evidence and limits |
|---|---|---|
| [Capacitor `Q=` and inductor `Flux=`](../src/docs/articles/nonlinear-passives.md) | `x` represents terminal voltage for charge and branch current for flux. Supports `IC`, `M` and `N`. | TRAN and incremental AC tests with optional external comparisons. `N` is a series-cell extension. External comparisons for `N` use equivalent native circuits. |
| [Ideal diode](../src/docs/articles/ideal-diode.md) | `Ron`, `Roff`, `Vfwd`, `Vrev`, `Rrev`, `Ilimit`, `RevIlimit`, `Epsilon`, `RevEpsilon` select memoryless conduction. Supports instance overrides, `M`/`N`, `OFF` and L/W model selection. | OP, DC, AC and TRAN tests with selected external comparisons. The model omits junction charge, capacitance, semiconductor noise and temperature physics. |
| [Native A-devices](../src/docs/articles/a-devices.md) | Experimental support for `SRFLOP`, `DFLOP`, `PHASEDET`, `COUNTER`, `SAMPLEHOLD`, `OTA`, `VARISTOR` and `MODULATOR` (alias `MODULATE`). | Parser tests, [runnable circuits](../circuits/a-devices/README.md) and optional external measurement comparisons. Sweep-dependent parameters and `SAMPLEHOLD Td` are rejected. |

For A-devices, supply all eight terminal positions. Terminal 8 is the
common node. Tie unused terminals to that node. With a non-ground common,
a literal `0` remains an active connection to ground.

## Where to verify a feature

- The integration fixtures cover [baseline netlists](../src/SpiceSharpParser.IntegrationTests/LTspiceCompatibility/LTspiceCompatibilityP0Tests.cs),
  [files and directives](../src/SpiceSharpParser.IntegrationTests/LTspiceCompatibility/LTspiceCompatibilityP1Tests.cs),
  [expressions and waveforms](../src/SpiceSharpParser.IntegrationTests/LTspiceCompatibility/LTspiceCompatibilityP2Tests.cs)
  and [models and parasitics](../src/SpiceSharpParser.IntegrationTests/LTspiceCompatibility/LTspiceCompatibilityP3Tests.cs).
- Focused tests cover [dependency cycles](../src/SpiceSharpParser.Tests/Compilation/DependencyCycleTests.cs),
  [Laplace](../src/SpiceSharpParser.IntegrationTests/AnalogBehavioralModeling/LaplaceTests.cs),
  [Fourier analysis](../src/SpiceSharpParser.IntegrationTests/DotStatements/FourTests.cs)
  and [noise tables](../src/SpiceSharpParser.IntegrationTests/DotStatements/NoiseTests.cs).
- Set `LTSPICE_EXE` to the path of a local LTspice executable to enable
  the optional external comparisons for [core features](../src/SpiceSharpParser.Tests/LTspiceCompatibility/LTspiceCompatibilityGoldenTests.cs),
  [A-devices](../src/SpiceSharpParser.Tests/CustomComponents/LTspiceADeviceCompatibilityGoldenTests.cs),
  [ideal diodes](../src/SpiceSharpParser.Tests/CustomComponents/IdealDiodeLtspiceGoldenTests.cs)
  and [nonlinear passives](../src/SpiceSharpParser.Tests/CustomComponents/NonlinearPassiveLtspiceGoldenTests.cs).
  These tests skip when the variable is unset.
