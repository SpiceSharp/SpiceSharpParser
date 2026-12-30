# .LIB Statement

Use `.LIB` to select one named section of a library. This lets several
model variants share a file and the same model name.

## Example

Save these two sections in `device_models.lib`. Both define a [diode
model](model.md) called `DTEST`. They differ only in series resistance
(`Rs`).

```spice
.LIB TYPICAL
.MODEL DTEST D(Is=2.52e-9 Rs=0.568 N=1.752)
.ENDL TYPICAL

.LIB HIGH_RS
.MODEL DTEST D(Is=2.52e-9 Rs=10 N=1.752)
.ENDL HIGH_RS
```

Save the main netlist as `diode.cir` in the same directory and compile
it with `SpiceCompiler.CompileFile`. The file path tells the reader
where to look and `TYPICAL` tells it which definition to use.

```spice
Diode with selectable series resistance
.LIB "device_models.lib" TYPICAL
V1 IN 0 5
R1 IN OUT 100
D1 OUT 0 DTEST
.OP
.SAVE V(OUT) I(V1)
.END
```

Change `TYPICAL` to `HIGH_RS` on the main netlist's `.LIB` line and
run it again. Leave the line for `D1` unchanged.

| Section | Series resistance | `V(OUT)` | `I(V1)` |
|---|---|---|---|
| `TYPICAL` | 0.568 Ω | 0.778 V | −42.2 mA |
| `HIGH_RS` | 10 Ω | 1.136 V | −38.6 mA |

The negative sign means the source supplies current. More resistance
inside the diode leaves less voltage across `R1`, reducing that current.

## Syntax

```text
.LIB "<filepath>" [<section_name>]
```

The parser matches section names without regard to case. It imports the
statements after the matching `.LIB <section_name>` up to the next
`.ENDL`. A missing section or missing terminator produces an error.

With just a file path, `.LIB` reads the whole file. Use that form or
[.INCLUDE](include.md) for a file of plain model definitions. For a
file containing named sections, specify the section to load.

For nested files, see [path resolution](include.md#path-resolution).
A file can load successfully while a section lookup fails. Check the
section spelling and its closing `.ENDL` if you get
[SSP2000](../diagnostics.md#ssp2000).

<a id="mna-view"></a>

## How the selected library section affects the diode

The [modified nodal analysis](solver/mna.md) (MNA) equations for `D1` use the series
resistance from the selected section. The other definition has no effect.
