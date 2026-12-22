# Custom Components Architecture

The [package README](README.md) shows how to run a clock divider from a
netlist and build a NAND gate directly in C#. This guide traces both
paths to the SpiceSharp circuit. The [tutorial](TUTORIAL.md) works through
the equations used by the native components.

## End-to-end flow

```text
SPICE text
    |
    v
SpiceNetlistParser                Parses text into the netlist model
    |
    v
SpiceSharpReader + mappings       Selects a component generator
    |
    +--> C/L generator ---------+
    +--> D generators ----------+
    +--> A-device generator ----+
    +--> Standard generators ---+
                                |
                                v
C# library calls ------> SpiceSharp Circuit
                                |
                                v
                         Component behaviors
                                |
                                v
                         SpiceSharp solver
```

`Parser/CustomComponentReaderExtensions.cs` defines `UseCustomComponents()`.
Call it on reader settings before `Read`, or through the compiler's
`SpiceCompileOptions.ConfigureReader`. Dialect selection and reader
registration are independent.

| Reader mapping | Selection rule | Fallback |
| --- | --- | --- |
| `C` and `L` components | `Q=` or `Flux=` immediately after the two terminals | `RLCKGenerator` |
| `D` model | At least one ideal parameter recognized by `IdealDiodeParserSupport` | `DiodeModelGenerator` |
| `D` component | A matching `IdealDiodeModel` is registered | `DiodeGenerator` |
| `A` component | The catalog contains the supplied model name or alias | An unsupported name produces a reader diagnostic |

Calling a digital or analog library from C# adds entities to a supplied
`Circuit` without registering these mappings.

## Project areas

### Parser

The classes in `Parser` translate the parser's netlist model into SpiceSharp
entities. They deal with syntax, diagnostics, model selection, and
simulation-dependent expression resolution. They do not contain device
equations.

- `NonlinearPassiveGenerator` accepts the optional assignments `IC`, `M`
  and `N` after the stored quantity. `SimulationExpressionResolver` binds
  expressions to the evaluation context.
- `IdealDiodeModelGenerator` registers the model. `IdealDiodeGenerator`
  finds the model, records instance overrides and schedules model selection
  before simulation setup.
- `LTspiceADeviceGenerator` coordinates parsing and expansion of native
  LTspice A-device syntax.

### Nonlinear capacitors and inductors

Each passive has one stored quantity. A time derivative gives the branch
current or voltage, while the slope with respect to the local variable
gives the small-signal value.

| Device | Stored quantity | Transient relation | Incremental value |
| --- | --- | --- | --- |
| Capacitor | Charge `Q(v)` | `i = dQ/dt` | `C = dQ/dv` |
| Inductor | Flux linkage `Flux(i)` | `v = dFlux/dt` | `L = dFlux/di` |

`Expressions/SingleVariableExpression.cs` evaluates the expression and its
symbolic derivative. `Biasing` applies the series and parallel multipliers.
`Time` uses SpiceSharp's integration method to turn the time derivative
into a companion model. `Frequency` uses the slope at the operating point.

The `Variables` types only describe solver variables and matrix locations. They
do not implement the device equation.

### Ideal diode

`IdealDiodeEquation.Evaluate` uses the effective parameters, simulator
biasing settings and voltage across one cell to compute its current
and conductance. When `Roff` is omitted, the off-state conductance
comes from the simulation's `Gmin`.

The surrounding classes have separate responsibilities:

- `IdealDiodeParserSupport` distinguishes the parameters that select an
  ideal model from additional parameters accepted on that model. For
  example, `Ron` selects an ideal model while `Rs` alone does not.
- `IdealDiodeGenerator` selects a model for the current simulation.
- `IdealDiodeParameterResolver` combines model values, instance overrides, and
  stepped model values.
- `Biasing` and `Frequency` stamp the resolved equation into the solver.

### Subcircuit libraries

Both public library classes load embedded text with
`SpiceSubcircuitLibrary.LoadText`. Each `Add...` method maps named
arguments to the ordered `.SUBCKT` pins and calls `Library.AddInstance`.
To investigate wiring, compare the C# node list with the header in the
corresponding file.

| Resource | Entry point | Contents |
| --- | --- | --- |
| `Digital/Netlists/standard-digital.lib` | `DigitalSubcircuitLibrary.LoadBuiltIn()` | 27 digital and mixed-signal models, including `TIMER555` |
| `Analog/Netlists/standard-analog.lib` | `AnalogSubcircuitLibrary.LoadBuiltIn()` | 4 analog A-device models, 7 vacuum triodes, 5 power pentodes/beam tetrodes, and shared Koren triode/pentode models |
| `Digital/Netlists/ltspice-a-device-zero-delay.lib` | Internal `LoadADeviceZeroDelay()` | Two variants for native `SRFLOP` and `DFLOP` with omitted or zero `Td` |

The digital library is a partial class split into combinational,
sequential and peripheral helpers. The analog methods live in
`Analog/AnalogSubcircuitLibrary.cs`. The two zero-delay variants are
private to A-device translation and are excluded from the public count.

### LTspice A-devices

`LTspiceADeviceGenerator` translates the line in five stages.

1. `LTspiceADeviceInstanceReader` reads the eight terminals, model name, flags,
   and raw parameter expressions.
2. `LTspiceADeviceCatalog` in `Parser/LTspiceADeviceDefinition.cs` selects the
   portable subcircuit, terminal order, output terminals, and parameter map.
3. `LTspiceADeviceValidator` checks model-specific requirements and parameter
   ranges.
4. `LTspiceADeviceConnections` applies terminal-8 common/unused semantics and
   detaches unused outputs.
5. `LTspiceADeviceExpander` maps parameters, creates any private digital
   rails, and instantiates the selected digital or analog subcircuit.

`LTspiceADeviceParameterEvaluator` rejects nonfinite values, unsupported
parameter names and expressions that depend on stepped parameters. The
expansion happens once during reading, so the generated values must
remain valid across every sweep point.

The generator adds child entities directly to `context.ContextEntities`.
Its return value is `null` even after a successful expansion. Check reader
diagnostics to distinguish success from a rejected line. If expansion
throws an `ArgumentException`, `InvalidOperationException` or
`SpiceSubcircuitLibraryException`, the generator removes newly added
entities and records an error.

## Where to test changes

The test files below are in `src/SpiceSharpParser.Tests/CustomComponents`.

| Change | Start with |
| --- | --- |
| Charge or flux equations | `NonlinearPassiveTests.cs` |
| Diode selection, overrides or current law | `IdealDiodeTests.cs` |
| Native A-device syntax or expansion | `LTspiceADeviceParserTests.cs` and `LTspiceADeviceExampleTests.cs` |
| Digital helper arguments or behavior | `DigitalSubcircuitLibraryTests.cs`, `DigitalMilestoneATests.cs` and `DigitalMilestoneBTests.cs` |
| Portable A-device macromodels | `LtspiceADeviceSubcircuitTests.cs` |
| Vacuum triode and pentode models | `VacuumTriodeTests.cs` and `VacuumPentodeTests.cs` |

## SpiceSharp terminology

- **Entity**: Something placed in a circuit, such as a component or model.
- **Behavior**: The analysis-specific implementation of an entity.
- **Biasing behavior**: The DC/Newton-iteration implementation.
- **Time behavior**: The transient-analysis implementation.
- **Frequency behavior**: The AC small-signal implementation.
- **Stamping**: Adding a component's equation to the solver matrix and
  right-hand-side vector.
- **Branch variable**: An extra solver unknown used when a component current
  cannot be represented using node voltages alone.
- **Incremental value**: The local derivative used by Newton iteration or AC
  analysis, such as `dQ/dv`.

## Refactoring rules

- Keep the public component and facade APIs compatible.
- Keep numerical equations out of parser generators.
- Prefer focused unit tests for validation and equations, backed by the
  existing end-to-end and LTspice golden tests.
- Preserve the standard-generator fallback for ordinary `C`, `D`, and `L`
  syntax.
- Keep matrix element order consistent and describe it next to each stamp.
