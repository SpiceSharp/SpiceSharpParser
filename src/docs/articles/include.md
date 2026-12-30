# .INCLUDE Statement

Use `.INCLUDE` or its shorthand `.INC` to insert the contents of another
file at the current position. For a named section of a library, use
[.LIB](lib.md).

## Syntax

```text
.INCLUDE "<filepath>"
.INCLUDE <filepath>
.INC "<filepath>"
```

Use quotes around paths containing spaces. Included files can start
directly with a model, parameter, or other statement. They need no title
line or final `.END`.

## Example

Create two files in the same folder. First, save just the model below
in `standard_models.lib`. Its first line is already a [model](model.md)
declaration, so leave out the title.

```spice
.model 1N914 D(Is=2.52e-9 Rs=0.568 N=1.752)
```

Next, save the following as `diode.cir`. Pass **`diode.cir`** to
`SpiceCompiler.CompileFile`. The `.INCLUDE` line brings in the model
that `D1` refers to by name.

```spice
Diode current versus voltage
.INCLUDE "standard_models.lib"
D1 OUT 0 1N914
V1 OUT 0 0
.DC V1 -1 1 10e-3
.SAVE I(V1)
.END
```

The [.DC sweep](dc.md) runs from −1 V to +1 V in 10 mV steps, producing
**201 points**. At +1 V, expect `I(V1)` near **−0.282 A**. The source
delivers current to the diode, so the two branch currents have opposite
signs.

## Path resolution

- `SpiceCompiler.CompileFile` resolves relative paths from the main
  netlist's directory unless you set `SpiceCompileOptions.WorkingDirectory`.
- `SpiceCompiler.CompileText` defaults to the process working directory.
  For the lower-level parser, set `parser.Settings.WorkingDirectory`.
- Nested includes resolve relative to the file containing each directive.
  The parser reports missing files and circular dependencies. Includes
  are processed before [.IF](if.md) branch selection.

If the file cannot be found, compare `RequestedPath` with `ResolvedPath`
in `result.Dependencies`. See [SSP2000](../diagnostics.md#ssp2000)
for details.

<a id="mna-view"></a>

## How an included model affects the circuit

For [modified nodal analysis](solver/mna.md) (MNA), including the model has the same
effect as placing its definition directly in `diode.cir`. The solver uses
those parameters for diode current and conductance at each sweep point.
