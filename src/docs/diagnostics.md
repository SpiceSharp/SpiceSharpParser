# SpiceSharpParser diagnostic reference

[Documentation](index.md) · [SPICE and C# reference](articles/README.md) · [Compilation and diagnostics](../../PROJECT_GUIDE.md#structured-compilation)

`SpiceCompiler.CompileFile` and `CompileText` return a
`SpiceCompilationResult`. Look up a diagnostic by its stable `Code`, or
follow its `HelpLink` to the corresponding heading below. See the
[compilation workflow](articles/intro.md#workflow-overview)
for a working example.

| What went wrong? | Start here |
|---|---|
| Invalid characters or statement syntax | [SSP1000](#ssp1000), [SSP1100](#ssp1100) |
| Missing file, library section, or circular dependency | [SSP2000](#ssp2000)–[SSP2002](#ssp2002) |
| Unsupported component, model, directive, or output | [SSP3001](#ssp3001)–[SSP3008](#ssp3008) |
| Statement parsed but translation failed | [SSP4000](#ssp4000) |
| Connectivity, model, or analysis issue | [SSP5001](#ssp5001)–[SSP5008](#ssp5008) |
| Unexpected message about missing exports | [SSP5009](#ssp5009) |
| Ignored or approximated vendor behavior | [SSP6001](#ssp6001)–[SSP6003](#ssp6003) |

## Triage a compilation

1. **Find the first raw error.** Check `result.AllDiagnostics` in pipeline
   order. With the default `ContinueAfterErrors = true`, the compiler can
   continue with partial input. An unreadable library can lead to missing
   models and then an empty circuit. Fix the file error first and recompile.
2. **Locate the statement.** Inspect `Stage`, `Message`, and `Span.FilePath`.
   Lines and columns start at 1. The end position is exclusive. A zero line
   or column means that part is unknown. For a nested file, follow
   `IncludeStack`. Structural checks often have no source span, so look for
   the node or device in `Construct` and review `SuggestedFix` if present.
3. **Choose the right result.** Use `result.Model` only when `Success` is
   true. `InputModel`, `ExpandedModel`, and `TranslatedModel` can help you
   inspect intermediate results after a failure. A successful compilation
   still requires running each simulation and checking its results.

Structural linting runs after translation by default. Setting
`SpiceCompileOptions.RunLinter = false` skips the built-in `SSP5xxx`
checks, including connectivity errors. Use the
[linter implementation](../SpiceSharpParser/Validation/NetlistLinter.cs)
to check which entities a rule examines.

## Compilation and policy

| `Success` | `PolicySuccess` | Meaning |
|---|---|---|
| `false` | `false` | The compiler did not produce a usable model. `Model` is null. |
| `true` | `false` | Compilation succeeded, but a policy promoted a diagnostic to an error. The model remains available. |
| `true` | `true` | Compilation and policy both passed. Warnings or information may remain. |

`AllDiagnostics` preserves the raw results used for `Success` and
`Compatibility`. `SpiceDiagnosticPolicy` first suppresses selected non-errors,
then applies severity overrides, then promotes remaining warnings if
`WarningsAsErrors` is enabled. Raw errors always remain errors.
`Diagnostics` shows the effective results and `SuppressedDiagnostics`
lists hidden entries. Use `PolicySuccess` as a CI gate.

For example, [SSP5008](#ssp5008) is a warning. A circuit with only that
warning passes compilation but fails a warnings-as-errors policy.
[SSP5009](#ssp5009) is informational and passes that policy unless a
severity override promotes it.

For machine-readable output, `SpiceDiagnosticFormatter.ToJson(result)`
includes all three diagnostic collections. `ToSarif(result)` writes
effective results in SARIF 2.1.0 and includes a suppressed count.

## SSP1000

Lexical error. The source contains text that cannot be tokenized, such as an
invalid character or malformed token. Correct the source at the reported span.

## SSP1100

Syntax error. Check the statement near the reported span, including the
preceding line if it continues onto this one. By default the first line
is the title and the root netlist requires `.END`. For a fragment, check
`SpiceCompileOptions.HasTitle` and `IsEndRequired`.

## SSP2000

Preprocessing error. An include, library section, macro, or other preprocessing
operation failed. For [.INCLUDE](articles/include.md) and
[.LIB](articles/lib.md), compare `RequestedPath`, `ResolvedPath`,
`LibrarySection`, and `Status` in `result.Dependencies`. A `Resolved` status
means the file was read. A missing section can still cause this error.

For a circular `.INCLUDE`, `.INC`, or file-backed `.LIB`, the message shows the
dependency chain. The directive that closes the cycle has dependency status
`Circular` and is skipped. Separate branches can load the same file, and a
library section can load another section of the same file.

## SSP2001

Root source file not found. Verify the path passed to
`SpiceCompiler.CompileFile`. For a missing included file, see
[SSP2000](#ssp2000).

## SSP2002

Root source file could not be read. Verify permissions and whether another
process has locked the file. With `ThrowOnFileAccessError = true`,
`CompileFile` throws root file access exceptions instead of returning
[SSP2001](#ssp2001) or SSP2002.

## SSP3001

Unsupported component. Check the device prefix and `result.EffectiveDialect`.
For native LTspice `A` devices, see
[enabling the custom reader](articles/a-devices.md#enable-a-device-parsing).

## SSP3002

Unsupported parameter. Check its spelling and whether it belongs on the
device or its model. For LTspice `Q=` and `Flux=` expressions, see
[nonlinear passives](articles/nonlinear-passives.md).

## SSP3003

Unsupported model or model level. Check the
[compatibility matrix](../../roadmap/ltspice-compatibility-matrix.md) for a
supported implementation or replace the device with an equivalent subcircuit.
For an undefined model name, see [SSP5003](#ssp5003).

## SSP3004

Unsupported control statement. Check the selected dialect and the
[directive reference](index.md). A top-level
[.APPENDMODEL](articles/appendmodel.md) can produce this error
even after the preprocessor has merged the model parameters.

## SSP3005

Unsupported source waveform. Check the supported forms for
[voltage](articles/voltage-source.md) and
[current](articles/current-source.md) sources.

## SSP3006

Unsupported option. Check [.OPTIONS](articles/options.md)
before removing it. An option that affects the solver may require an
equivalent setting or separate verification.

## SSP3007

Unsupported export. Check the signal syntax and whether the selected
analysis supplies it. See [.SAVE](articles/save.md) and
[.PRINT](articles/print.md).

## SSP3008

Unsupported syntax that does not fit a narrower `SSP3xxx` category. Review the
reported construct and dialect, then replace it or add a custom reader mapping.

## SSP4000

Semantic translation error. The parsed statement could not be converted into
SpiceSharp entities, analyses, or exports. Inspect the source span and message
for the invalid reference or value.

## SSP5001

Floating node. This code is defined for the `FloatingNode` category.
The current built-in linter reports nodes unreachable from ground as
[SSP5002](#ssp5002).

## SSP5002

**Error.** The linter could not trace a DC path from the node to ground
(`0`). Capacitors and ideal current sources provide no such path.
Check pin order, ground references, and the intended bias network.
A high-value resistor can change the bias of a high-impedance node.
Verify that the proposed path makes sense for the circuit.

## SSP5003

**Error.** A translated device references an undefined model. Check
the name, [.LIB section](articles/lib.md), and subcircuit
scope. If translation failed before the linter ran, a missing model can
also appear as [SSP4000](#ssp4000).

## SSP5004

**Error.** The linter compares entity names case-insensitively. Rename one
of the conflicting entities. Changing only the letter case is insufficient.

## SSP5005

Missing AC magnitude. This code is defined, but the current built-in
linter does not run this check. For a zero response in
[.AC](articles/ac.md), verify that a source has a nonzero
AC magnitude, for example `V1 IN 0 AC 1`.

## SSP5006

**Warning.** The linter found a transient analysis and a capacitor with
an absolute capacitance above 100 µF. It does not inspect the maximum
step, so this warning can remain even when you set it explicitly in
[.TRAN](articles/tran.md). Check that the step
resolves the fastest event of interest and compare with a smaller step.

## SSP5007

**Error.** The translated circuit contains no entities. Check for earlier
errors, a missing title line, or a [.SUBCKT](articles/subckt.md)
definition without an [instance](articles/subcircuit-instance.md).

## SSP5008

**Warning.** The reader created no simulations. Add an analysis such as
[.OP](articles/op.md), [.DC](articles/dc.md),
[.AC](articles/ac.md), [.TRAN](articles/tran.md),
or [.NOISE](articles/noise.md). This can be intentional when
you plan to create simulations in C#.

## SSP5009

**Information.** There is at least one simulation and `model.Exports` is
empty. The message mentions `.PRINT`, but the linter checks only the
export collection. A valid [.PRINT](articles/print.md) table,
[.PLOT](articles/plot.md), [.MEAS](articles/meas.md)
result, or [.FOUR](articles/four.md) analysis can still be
available after execution.

If you only need a printed table, read `model.Prints` after execution.
To extract samples in `EventExportData`, add a
[.SAVE](articles/save.md) directive such as `.SAVE V(OUT)`
for a node that exists in your circuit.

## SSP6001

Recognized construct ignored. For example, in LTspice mode the reader
accepts `.backanno` but ignores the annotation metadata. Check
`result.Compatibility.Ignored` before suppressing this warning for
all constructs.

## SSP6002

Numeric compatibility divergence. An algorithm or numeric sequence differs
from the source simulator. Inspect `result.Compatibility.Divergences`.
The [compatibility matrix](../../roadmap/ltspice-compatibility-matrix.md)
also documents differences that may produce no diagnostic.

## SSP6003

Compatibility approximation. The reader translated vendor syntax to a
supported form with potential differences. Review
`result.Compatibility.Approximated` and compare the affected measurements
against your reference circuit.
