# Models, Parameters and Exports

[Solver guide](../spicesharp-architecture.md) · [All chapters](../spicesharp-architecture.md#chapters) · Chapter 12 of 16

Where does a parameter go after the parser reads it?
Start with a diode model, follow [parameter assignment](#parameter-system)
and [events](#exports-and-events), or go straight to
[implementing a custom component](#custom-component-extension-points).

**Try [Lab 17](labs/solver-lab-17-custom-audio-component-junior-guide.md)**
Change the capacitance of a custom clipper. Predict which part of the DC, AC and
transient calculations will change.

## Model System

SPICE distinguishes component instances from models. In a netlist:

```spice
D1 OUT 0 DMOD
.MODEL DMOD D(IS=1e-14 N=1)
```

`D1` is the device instance. `DMOD` is the model. The instance says where the diode is
connected; the model says which parameter set and equations are used.

Software analogy:

```text
instance = object placed in the circuit
model    = shared configuration/type data
```

SpiceSharp follows the same idea:

```text
component instance
  -> points to model name
  -> owns instance parameters

model entity
  -> owns model parameters
  -> provides model behavior/parameter data
```

### Temperature-Dependent Parameters

Many models are temperature dependent. Before the main solve, temperature behavior can
derive effective parameters from nominal values, circuit temperature, and instance
temperature.

You do not need to know the physics to understand the timing: temperature-adjusted
values must be computed before the matrix is loaded, because the stamp uses those
adjusted values.

Examples:

- diode saturation current changes with temperature,
- resistor model temperature coefficients alter resistance,
- BJT and MOSFET model quantities are adjusted for temperature,
- capacitance and charge equations may depend on thermal voltage.

This is why `.TEMP`, `.OPTIONS temp=...`, and `.OPTIONS tnom=...` are handled before
the numerical solve. Matrix stamps should use the effective temperature-adjusted
parameters, not just the raw netlist values.

### Model-Dependent Stamps

A model is not usually a stamp by itself. It supplies equations and parameters used by
the instance behavior. The instance behavior then loads the matrix.

For simple models, this is almost direct:

```text
resistor model -> adjusted resistance -> conductance stamp
```

For semiconductor models, it is richer:

```text
model parameters + terminal voltages + temperature
  -> currents, charges, derivatives
  -> Jacobian matrix terms + RHS residual terms
```

That is why the component atlas describes semiconductor stamps conceptually. The exact
terms depend on model equations and operating region.

## Parameter System

SpiceSharp stores parameters in parameter sets. A parameter set is a structured object
with named properties such as resistance, capacitance, model coefficients, simulation
tolerances, and integration settings.

For a developer, this is the bridge between text and strongly typed objects:

```text
netlist text -> parsed value -> SpiceSharp parameter set
```

Important concepts:

| Concept | Role |
|---------|------|
| `ParameterSet` | Default reflection-backed parameter container. |
| `IParameterized<T>` | Object that exposes a strongly typed parameter set. |
| `IImportParameterSet<T>` | Supports setting parameters by name. |
| `IExportPropertySet<T>` | Supports reading/exporting properties by name. |
| `ParameterSetCollection` | Groups multiple parameter sets. |

SpiceSharpParser uses this system when it translates netlist values into SpiceSharp
objects. For example:

```text
R1 in out 1k
  -> Resistor entity
  -> resistance parameter set to 1000

.OPTIONS reltol=1e-4
  -> simulation biasing parameter set updated
```

### Parser Expressions Versus Engine Parameters

SpiceSharpParser must evaluate SPICE expressions before it can set many SpiceSharp
parameters. Some values are simple constants:

```spice
R1 in out 1k
```

Others depend on `.PARAM`, `.FUNC`, stochastic functions, `.STEP`, temperature, or
simulation context:

```spice
.PARAM rload=1k
R1 out 0 {rload}
```

The parser builds evaluation contexts and simulation preparation actions so parameters
that depend on sweeps or simulation-specific values can be updated at the correct time.

The important bit: not every parameter is known once at parse time. Some values must be
re-evaluated for each sweep, Monte Carlo run, temperature, or simulation.

### Import And Export Names

Parameter names are not always the same as SPICE syntax tokens. The parser maps SPICE
syntax onto SpiceSharp parameter names. For example, a resistor's netlist value becomes
the entity's resistance parameter. `.OPTIONS abstol` becomes a biasing tolerance.

Exports use the reverse idea: user-facing names such as `V(out)` or `I(V1)` are mapped
to simulation variables or entity properties that can be read during export events.

## Exports And Events

An **export** reads a value from the simulation. The `EventExportData`
event tells you when that value is ready to read.

Save the [10 V divider](source-map.md#one-concrete-source-reading-trail)
as `divider.cir`. In the [console project](../intro.md#installation),
replace `Program.cs` with the following code and run `dotnet run -- divider.cir`.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var compilation = SpiceCompiler.CompileFile(args[0]);
var spiceModel = compilation.Model
    ?? throw new InvalidOperationException(string.Join(Environment.NewLine, compilation.Diagnostics));
var sim = spiceModel.Simulations.Single();
var export = spiceModel.Exports.Single(e => e.Name == "V(out)");
sim.EventExportData += (sender, args) =>
{
    Console.WriteLine(export.Extract());
};
sim.Execute(spiceModel.Circuit);
```

The program prints one number, about **6.67** volts. The divider saves
both `V(out)` and `I(V1)`, so the program selects the voltage by name.
Try changing the name to `I(V1)`. Expect about −0.00333 A because current
leaves the source's positive terminal.

### Why Events Matter

Different analyses export at different times:

| Analysis | Export timing |
|----------|---------------|
| `.OP` | Once after the operating point is solved. |
| `.DC` | Once per sweep point. |
| `.AC` | Once per frequency point. |
| `.TRAN` | Once per accepted output/time point. |
| `.NOISE` | Once per frequency/noise point. |

The event model lets user code collect data without forcing the simulator to allocate
one large result table for every possible use case.

### Export Kinds

SpiceSharpParser creates export objects for statements such as `.SAVE`, `.PRINT`,
`.PLOT`, `.MEAS`, and `.FOUR`.

Common export types:

- node voltage, such as `V(out)`,
- differential voltage, such as `V(out,in)`,
- source or branch current, such as `I(V1)`,
- real/imaginary/magnitude/phase AC values,
- device or model properties,
- noise quantities,
- expression-based exports.

Measurements and plots are layered on top of simulation events. They observe exported
values as the simulation runs and compute derived data after enough points are
available.

## Custom Component Extension Points

SpiceSharp is designed as a library, not only as a fixed executable simulator. Custom
components and models can participate in the same behavior and MNA system as built-in
devices.

This is useful even if you never write a custom component. It explains why the built-in
components are structured the way they are.

A custom component usually needs:

1. An entity class with name, pins, and parameter sets.
2. One or more behavior classes.
3. Binding code that maps pins to variables and allocates matrix locations.
4. Load code that stamps the matrix/RHS.
5. Optional update, convergence, temperature, time, frequency, noise, accept, or
   truncation behavior.

### Minimal Biasing Device Shape

Conceptually, a custom linear two-terminal conductance needs:

```text
entity:
  name
  positive node
  negative node
  conductance parameter

binding:
  get p and n voltage variables
  cache Y[p,p], Y[p,n], Y[n,p], Y[n,n]

load:
  add +g, -g, -g, +g
```

A nonlinear custom device adds:

```text
update:
  read solved voltages/currents

convergence:
  compare previous and current values

load:
  compute local Jacobian and RHS residual
```

A dynamic custom device adds:

```text
time behavior:
  register integration states
  compute companion-model coefficients

accept behavior:
  commit accepted history

truncating behavior:
  limit timestep when local error is too high
```

### What To Keep Stable

For custom devices, the most important performance rule is the same as for built-in
devices:

```text
allocate structure during setup
change numbers during load
```

Do not perform expensive node-name lookups, matrix location discovery, or expression
parsing inside every `Load()` call if the result can be cached during binding or setup.

---

[← Choosing and Accepting Timesteps](timesteps.md) · [All chapters](../spicesharp-architecture.md#chapters) · [→ Component Stamp Atlas](stamps.md)
