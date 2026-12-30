# Behavior Architecture

[Solver guide](../spicesharp-architecture.md) · [All chapters](../spicesharp-architecture.md#chapters) · Chapter 5 of 16

Why can the same capacitor take part in several kinds of analysis?
Follow [one capacitor](#one-component-full-lifecycle-capacitor), then see how
the [simulation lifecycle](#simulation-lifecycle) and [binding](#binding-and-variable-allocation)
connect each behavior to the solver.

**Try [Lab 11](labs/solver-lab-11-entity-behavior-lifecycle-junior-guide.md)**
Follow the cubic resistor from construction to its first current calculation. Find the
matrix entries that the behavior reuses.

An **entity** stores the component name, pins and parameters. A
**behavior** supplies the equations needed for one kind of analysis.
Take `C1 out 0 1u`. The same 1 µF capacitor appears in all three paths.

![An ideal capacitor carries no steady DC current, adds a complex admittance in AC and uses the timestep and stored charge in a transient solve.](../../figures/solver-capacitor-diagram.svg)

In `.AC` the frequency changes the capacitor's contribution to the
matrix. In `.TRAN` even two steps of equal length can produce different
currents because the capacitor starts each step with a different charge.

A resistor entity may expose resistance and temperature parameters. Its biasing
behavior loads a real conductance stamp. Its frequency behavior loads an AC stamp. A
capacitor has time behavior because it needs integration history. A diode has
convergence behavior because its nonlinear current must be checked after each Newton
iteration.

Common SpiceSharp behavior interfaces:

| Interface | Purpose |
|-----------|---------|
| `IBehavior` | Base behavior contract. |
| `ITemperatureBehavior` | Computes temperature-dependent parameters before solving. |
| `IBiasingBehavior` | Loads real-valued DC/Newton matrix and RHS entries. |
| `IBiasingUpdateBehavior` | Updates device state after a biasing solve iteration. |
| `IConvergenceBehavior` | Checks whether a nonlinear device has converged. |
| `IFrequencyBehavior` | Loads complex small-signal matrix and RHS entries for AC/noise. |
| `IFrequencyUpdateBehavior` | Updates frequency-domain state after a frequency solve. |
| `ITimeBehavior` | Initializes or prepares time-domain state for transient analysis. |
| `ITruncatingBehavior` | Helps estimate timestep truncation error. |
| `IAcceptBehavior` | Accepts state after a successful timestep or solve point. |
| `INoiseBehavior` | Contributes noise sources and noise density data. |

The same component can implement several of these. For example, a diode typically needs
temperature behavior, biasing behavior, convergence behavior, frequency behavior, and
possibly time behavior for capacitances. A simple resistor may only need temperature,
biasing, and frequency behavior.

Do not worry if the behavior list feels long. Most analyses only ask for the behavior
types they need. A DC operating-point simulation does not care about noise behavior.
An AC simulation does care about frequency behavior.

## Behavior Interface Cheat Sheet

The easiest way to read a behavior class is to ask when the simulation calls it.

| Interface or method | Called when | What to look for in the code |
|---------------------|-------------|------------------------------|
| `ITemperatureBehavior.Temperature()` | Before solving, and when temperature changes. | Effective parameter calculation, such as resistance, capacitance, or model constants. |
| `IBiasingBehavior.Load()` | Every real-valued matrix load: `.OP`, `.DC`, Newton iterations, and `.TRAN` candidate solves. | Real matrix/RHS stamps, local Jacobian terms, equivalent sources. |
| `IConvergenceBehavior.IsConvergent()` | After a Newton solve/update. | Device-specific checks that decide whether the latest guess is close enough. |
| `IBiasingUpdateBehavior.Update()` | After a biasing solve iteration, before the next convergence/load decision. | Internal state updates based on the latest real solution. |
| `IFrequencyBehavior.Load()` | At each AC/noise frequency point. | Complex admittance/current contributions using `s = jomega`. |
| `IFrequencyUpdateBehavior.Update()` | After a frequency-domain solve. | Frequency-domain state or export preparation. |
| `ITimeBehavior.InitializeStates()` | Before transient stepping starts. | Initial charge, flux, delay, or internal state setup from OP or `UIC`. |
| `ITruncatingBehavior.Prepare()` | Before probing the next transient point. | A maximum allowed next timestep, often to hit a scheduled event. |
| `ITruncatingBehavior.Evaluate()` | After a candidate transient point converges. | Whether the solved point allows the attempted timestep or requires a smaller retry. |
| `IAcceptBehavior.Accept()` | After a solve point is accepted. | Committing history, latch state, waveform state, or other trusted values. |
| `INoiseBehavior.Load()` | During noise analysis. | Noise source density contributions. |

Some names can be misleading until you see the lifecycle. `Load()` does not mean
"load from disk." It means "load this behavior's equations into the current
matrix and RHS." `Accept()` does not mean Newton merely converged; in transient
analysis it means the timestep was accepted and history can be trusted.

For `.TRAN`, the most common order is:

```text
initialize time states

for each candidate time:
  Prepare() truncation limits for the next step
  Load() during each Newton iteration
  IsConvergent() / Update() while Newton iterates
  Evaluate() truncation check after Newton converges
  Accept() only if the candidate timestep is accepted
```

That order explains why dynamic behavior code often has two kinds of state:

```text
candidate state:
  recomputed during Newton iterations

accepted state:
  committed only after Accept()
```

## Behavior Containers

During setup, SpiceSharp builds behavior containers for entities. A behavior container
is a named group of behaviors attached to one entity for one simulation context.

Conceptually:

```text
Circuit entity "R1"
  -> behavior container "R1"
       -> biasing behavior
       -> frequency behavior
       -> temperature behavior
```

The simulation asks for behaviors by interface. Operating point analysis cares about
`IBiasingBehavior`, `IConvergenceBehavior`, `IBiasingUpdateBehavior`, and
`ITemperatureBehavior`. AC analysis also asks for `IFrequencyBehavior`. Transient
analysis uses biasing plus time, accept, and truncation behavior.

This design is why SpiceSharp can add new analyses and custom devices without forcing
every component into one giant base class.

## One Component Full Lifecycle: Capacitor

Follow one capacitor through the system:

```spice
RC response to a pulse train
V1 in 0 PULSE(0 5 0 1n 1n 1m 2m)
R1 in out 1k
C1 out 0 1u IC=0
.TRAN 1u 5m
.SAVE V(out)
.END
```

See [where the solver samples this waveform](timesteps.md#rc-charging-example)
to compare the accepted points with the input edges.

The parser first turns the `C1` line into a SpiceSharp capacitor entity:

```text
name: C1
positive node: out
negative node: 0
capacitance: 1u
initial condition: 0 V
```

During simulation setup, SpiceSharp binds that entity to behaviors and runtime
state:

| Setup piece | What happens |
|-------------|--------------|
| Node variables | `out` is mapped to a solver variable; ground `0` is the reference. |
| Behavior container | `C1` receives capacitor behaviors for the active analyses. |
| Matrix locations | The behavior caches the matrix/RHS entries touched by the capacitor stamp. |
| Time state | The transient behavior creates an integration derivative state for charge. |
| Export | `.SAVE V(out)` creates a reader for the solved `out` node voltage. |

Before transient stepping starts, the capacitor history is initialized:

```text
without UIC:
  solve operating point
  use V(out) from OP to initialize q = C * V(out)

with UIC:
  use IC=0, .IC statements, or available initial values
  initialize q directly from that starting voltage
```

At each candidate timestep, `C1` participates in the Newton load just like every
other active behavior. For a linear capacitor, its time behavior conceptually
does this:

```text
read current voltage guess:
  v = V(out) - V(0)

compute present stored charge:
  q = C * v

ask the integration method:
  derive dq/dt from q, timestep, and accepted history

load companion model:
  matrix gets conductance-like term geq
  RHS gets history-current term ihistory
```

Accepted history means the last time-domain state that the simulator decided was
valid and committed. It is different from the candidate state currently being
tried:

```text
accepted history:
  last trusted charge/flux/delay/internal state

candidate state:
  values being tested at the current candidate time
```

For `C1`, accepted history includes the last trusted capacitor charge. If the
candidate timestep is rejected, the candidate charge is thrown away and the next
retry still starts from the previous accepted charge.

The loaded relation has the usual companion shape:

$$
i_n \approx g_{\text{eq}}v_n + i_{\text{history}}
$$

During Newton iterations, the candidate voltage `v_n` may change, so the
capacitor reloads its contribution using the current guess and the same accepted
history. If the candidate timestep is rejected, none of that candidate charge
history is kept.

When the timestep is accepted:

```text
Accept():
  current charge state becomes accepted history
  simulation time advances
  V(out) export reads the accepted solution
```

So one capacitor touches almost every major SpiceSharp idea:

```text
netlist line
  -> entity and parameters
  -> behavior container
  -> node variables and cached matrix locations
  -> integration state
  -> matrix/RHS companion stamp during Load()
  -> accepted charge history after Accept()
  -> V(out) export after the point is accepted
```

## Simulation Lifecycle

When user code calls:

```csharp
simulation.Execute(circuit);
```

SpiceSharp runs a setup and execution pipeline. The exact details differ by analysis,
but the flow is roughly:

```text
1. Create simulation states
2. Build behavior containers for circuit entities
3. Bind behaviors to variables, states, and solver entries
4. Apply temperature and parameter setup
5. Initialize analysis-specific state
6. Run the analysis loop
7. Fire export events
8. Accept or update final state
```

The list above is a teaching map, not a promise that every analysis calls the same
methods in the same order. The important split is stable: setup creates states,
behaviors, variables, and cached matrix locations; execution repeatedly loads numeric
values, solves, checks, accepts, and exports.

### State Creation

Simulation states are shared services for behaviors. They include things like:

- variable dictionaries,
- solver state,
- current solution vector,
- frequency point,
- time point,
- integration method,
- noise accumulation state.

`ISolverSimulationState<T>` is the state that exposes the solver and solution vector
used by MNA. Biasing analysis uses real numbers. Frequency analysis uses complex
numbers.

In application terms, state is the object graph that says "where are we right now in
this simulation?"

### Behavior Creation

The simulation inspects the circuit and asks each entity to create behaviors relevant
to the analysis. Components that do not participate in an analysis simply do not
provide that behavior type.

For example:

```text
OP:
  temperature behaviors
  biasing behaviors
  convergence/update behaviors

AC:
  operating-point/biasing behaviors
  frequency behaviors

TRAN:
  operating-point/biasing behaviors
  time behaviors
  accept/truncation behaviors
```

### Binding

Binding connects behaviors to the simulation. This is where behaviors find node
variables, create branch-current variables, get solver states, and reserve matrix
locations.

You can think of binding as dependency injection for simulation internals. The behavior
gets references to the services and variables it will need later.

After binding, the behavior should not need to search for `"out"` or `"V1"` by text in
the hot path. It already has references to the variables and matrix entries it will
touch.

### Execution

Execution is the repeated numerical part. The simulation clears the numeric values,
loads all relevant behaviors, solves, updates states, checks convergence, and exports
data. The exact loop depends on the analysis:

```text
OP:    one nonlinear operating-point solve
DC:    many operating-point solves over sweep values
AC:    one operating point, then one complex solve per frequency
TRAN:  many nonlinear solves over accepted/rejected timesteps
NOISE: operating point plus frequency-domain noise propagation
```

SpiceSharpParser's `*WithEvents` simulation wrappers and export objects hook into this
lifecycle so `.SAVE`, `.PRINT`, `.PLOT`, `.MEAS`, and `.FOUR` can collect data.

For biasing-style solves in SpiceSharp 3.2.3, the repeated core is: reset numeric
solver state, call behavior `Load()` methods, order/factor or refactor the matrix,
solve with forward/backward substitution, reset ground, update behavior state, then
test convergence.

For a junior reader, the useful simplification is:

```text
setup builds the machine
execution runs the machine
exports read values from the machine
```

For `.TRAN`, the line "many nonlinear solves over accepted/rejected timesteps" means
there are two nested loops:

```text
outer loop:
  move forward in time

inner loop:
  solve the circuit at the current time guess
```

The outer loop chooses a candidate next time, for example from `1.0 us` to `1.1 us`.
The inner loop solves the circuit at `1.1 us`. If the solve converges and the timestep
looks accurate enough, that point is accepted. If not, SpiceSharp tries a smaller step,
for example from `1.0 us` to `1.05 us`.

So `.TRAN` is not simply:

```text
for t = 0 to stop:
  solve once
```

It is closer to:

```text
while time < stop:
  propose next time
  try to solve circuit there
  if the point is reliable:
    keep it
  else:
    retry with a smaller step
```

## Binding And Variable Allocation

Binding is the point where component pins become solver variables.

In a netlist, pins are strings:

```spice
R1 in out 1k
```

In the solver, strings are too slow and too vague. SpiceSharp turns them into indexed
variables:

```text
"in"  -> index 1
"out" -> index 2
```

SpiceSharp has to answer questions like:

```text
What is the solver index for node "out"?
Does this voltage source need a branch-current variable?
Does this model need an internal equation?
Which matrix entries should this behavior cache?
Which simulation states does this behavior need?
```

The `BindingContext` is the object that gives a behavior access to the simulation,
states, and variables during binding.

### Node Variables

A node pin such as `out` maps to a voltage variable:

```text
node "out" -> V(out) -> solver index k
```

All components connected to that same node share the same variable. This is how KCL
forms naturally: every component connected to `out` adds terms to row `out`.

This is similar to many objects holding a reference to the same shared object. The node
is shared; every connected component contributes to it.

### Branch Variables

Some devices need an extra current variable because their current cannot be expressed
directly from node voltages alone.

Common examples:

- independent voltage source,
- voltage-controlled voltage source,
- current-controlled voltage source,
- inductor,
- some dynamic or behavioral voltage-output devices.

The branch variable becomes both a column and a row:

```text
column: where the unknown branch current appears in KCL
row:    the voltage or device equation defining that branch
```

### Cached Matrix Elements

After a behavior knows its variable indices, it asks the solver for matrix and RHS
locations. Those locations are commonly stored in an `ElementSet<T>` or equivalent
references.

This is the performance trick to notice. The behavior does not say "find row p, column
n" every time. It caches the answer.

This is efficient because:

```text
setup cost happens once
load cost happens thousands or millions of times
```

During a transient simulation with many timesteps, a resistor does not rediscover
`Y[p,p]` on every timestep. It holds the element reference and only adds the current
conductance value.

### Local And Internal Variables

Some models introduce internal variables that are not directly visible as netlist nodes.
These may represent internal branches, transformed state equations, or model-specific
unknowns.

From the solver's perspective, they are ordinary variables:

```text
internal variable -> solver index -> row/column in MNA system
```

The difference is that user-facing exports usually target external node voltages,
source currents, or named properties rather than these internal implementation details.

---

[← Factorization and Pivoting](factorization.md) · [All chapters](../spicesharp-architecture.md#chapters) · [→ Convergence System](newton.md)
