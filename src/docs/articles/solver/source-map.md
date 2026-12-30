# Source Code Reading Map

[Solver guide](../spicesharp-architecture.md) · [All chapters](../spicesharp-architecture.md#chapters) · Chapter 16 of 16

Use the [divider walkthrough](#one-concrete-source-reading-trail) to trace
one operating point from the parser to the solver. If a run fails, start
with the [symptom table](#reading-solver-failures), then review the
[solver settings](#parser-configurable-solver-settings).

**Try [Lab 13](labs/solver-lab-13-parser-compiler-pipeline-junior-guide.md)**
Compile two instances of a divider and inspect the expanded names before checking the
voltages.

When reading SpiceSharp source code, it helps to separate **what is being
simulated** from **who is doing the simulation**.

| Thing to find | What it usually means |
|---------------|-----------------------|
| Entity/component class | User-facing circuit object and parameters. |
| Behavior class | Analysis-specific numerical work for that entity. |
| Simulation class | The outer algorithm that decides which behaviors to call and when. |
| Simulation state | Shared runtime data: solver, variables, current solution, time, and history. |
| Integration method | Time-step controller and derivative/history calculator for `.TRAN`. |
| Export | Reader that observes solved values without owning the solve. |

The lifecycle of one solve point usually looks like this:

```text
bind:
  create behaviors
  allocate variables
  cache matrix/RHS locations

prepare:
  set analysis mode, time, frequency, swept value, or temperature

load:
  clear numeric matrix/RHS
  ask active behaviors to stamp equations

solve:
  factor and solve the matrix
  write the solution into simulation variables

check:
  update nonlinear guesses
  test convergence or timestep accuracy

accept/export:
  commit accepted state
  let exports read the current solution
```

Different analyses wrap that lifecycle differently:

| Analysis | Extra loop around the load/solve/check lifecycle |
|----------|--------------------------------------------------|
| `.OP` | Newton loop until the bias point converges. |
| `.DC` | Sweep loop; each point runs a biasing solve. |
| `.AC` | Frequency loop after an operating point and small-signal linearization. |
| `.TRAN` | Time loop; each candidate time may run Newton, then accept or reject history. |

If you are reading engine files, this rough map is useful:

| Source area | What to look for |
|-------------|------------------|
| `BiasingSimulation` | Real-valued load/solve/Newton iteration used by `.OP`, `.DC`, and `.TRAN`. |
| `Transient` | Time loop around biasing iteration: prepare/probe candidate time, solve, reject/evaluate, accept/export. |
| `IIntegrationMethod` | Current time, timestep, accepted history, derivative/integral states, and reject/accept control. |
| `IAcceptBehavior` | Device or waveform state that is probed for a candidate point and committed after a successful point. |
| `ITruncatingBehavior` | Device or helper logic that limits timestep size. |
| Waveform classes / `IWaveform` | Source values as a function of simulation time. |

In SpiceSharp 3.2.3, the key source facts are:

- `BiasingSimulation.Load()` resets the solver's numeric matrix/RHS state, then calls
  `IBiasingBehavior.Load()` on the active biasing behaviors.
- `BiasingSimulation.Iterate()` loads, reorders/factors or refactors, solves, updates
  biasing behaviors, and checks convergence.
- `Transient.Execute()` handles operating-point or `UIC` startup, prepares and probes
  candidate timesteps, rejects failed candidates, evaluates timestep accuracy, and
  accepts and exports successful points.
- Current and voltage source `Accept` behaviors forward `Probe()` and `Accept()` to
  their waveforms, so waveform state follows the same candidate/accepted-point split.

## One Concrete Source Reading Trail

When the source tree feels too wide, follow one tiny `.OP` example instead of trying to
understand every analysis at once:

```spice
Operating point of a voltage divider
V1 in 0 10
R1 in out 1k
R2 out 0 2k
.OP
.SAVE V(out) I(V1)
.END
```

Expect about 6.67 V at the output and −3.33 mA through V1. Compare the
[matrix assembly trace](mna.md#matrix-assembly-trace) with the source files
below. The engine paths are relative to the SpiceSharp library project.

| Step | Source area | What to look for |
|------|-------------|------------------|
| 1 | `SpiceNetlistParser.ParseNetlist()` and `SpiceSharpReader.ReadResult()` in SpiceSharpParser | Text becomes a parsed model, then a SpiceSharp `Circuit`, `OP` simulation, and exports. |
| 2 | SpiceSharp source: `Simulations/Simulation.cs` | `Run(circuit)` manages setup and execution. The parser's [`Execute` extension](../../../SpiceSharpParser/ModelWriters/CSharp/Events/SimulationExtensions.cs) enumerates the run and dispatches events. |
| 3 | SpiceSharp source: `Simulations/Base/Biasing/BiasingSimulation.cs` | `CreateStates()`, `CreateBehaviors()`, `Op()`, `Iterate()`, and `Load()` show the real-valued Newton/biasing loop. |
| 4 | SpiceSharp source: `Components/RLC/Resistors/Biasing.cs` | `IBiasingBehavior.Load()` adds the resistor conductance stamp into cached matrix locations. |
| 5 | SpiceSharp source: `Components/Voltagesources/VSRC/Biasing.cs` | The voltage source creates a branch-current unknown and loads the voltage constraint. |
| 6 | `BiasingSimulation.Iterate()` again | After behaviors load stamps, the solver orders/factors, solves, updates, and checks convergence. |
| 7 | Export/event code in SpiceSharpParser | After the simulation point is available, parser-created exports read values such as `V(out)` or `I(V1)`. |

The point of this trail is not to memorize file names. It is to see the same lifecycle
from three angles:

```text
netlist line -> SpiceSharp entity -> behavior.Load() stamp -> global solve -> export
```

After that path makes sense for a resistor and voltage source, read `Transient.cs` with
the same question in mind: "where does this analysis prepare, probe, solve, reject,
accept, and export a candidate time point?"

The most important reading habit is to ask:

```text
Is this code defining the circuit,
loading equations for the current solve,
checking whether the solve is acceptable,
or committing/exporting state after acceptance?
```

## Parser-Configurable Solver Settings

SpiceSharpParser maps these `.OPTIONS` values into SpiceSharp simulation settings:

| Option | Effect |
|--------|--------|
| `abstol` | Absolute tolerance for biasing convergence. |
| `reltol` | Relative tolerance for biasing convergence and selected integration methods. |
| `gmin` | Minimum conductance used by biasing algorithms. |
| `itl1` | DC operating-point maximum iterations. |
| `itl2` | DC sweep maximum iterations. |
| `method=trap` or `method=trapezoidal` | Use trapezoidal integration. |
| `method=gear` | Use Gear integration. |
| `method=euler` | Use fixed Euler integration. |

See [`.OPTIONS`](../options.md) for the limits of these settings, including
`itl4` and `itl5`. LTspice options such as `pivrel`, `pivtol`, `gminsteps`, and `srcsteps` are recognized
as behavior-changing solver options in compatibility mode, but this parser does not map
them yet.

## Common Misunderstandings

| Misunderstanding | Correction |
|------------------|------------|
| `.TRAN tstep` sets a uniform output interval. | Adaptive integration exports accepted points in the output window. Only fixed Euler uses `tstep` as a fixed step. |
| `.AC` simulates a sine wave over time. | `.AC` is small-signal frequency-domain analysis around a DC operating point. |
| Rejected transient points are still exported. | Rejected candidates are not committed to device history and are not exported. |
| Newton convergence means a `.TRAN` timestep was accepted. | Newton only means the nonlinear equations balanced at the candidate time. The timestep can still be rejected by integration-error checks. |
| Timestep error means the MNA solution is invalid. | It usually means the local truncation error is too high: the solved point may balance, but the time jump is too coarse to trust. |
| `.SAVE`, `.PRINT`, or `.PLOT` changes what the solver computes. | These statements normally choose what values are observed or reported; they do not change the circuit equations. |
| `UIC` makes transient startup easier. | `UIC` skips the operating-point solve, which is useful for intentional initial conditions but can make startup harder. |
| `Q=` means capacitance. | `Q=` means stored charge. The capacitance used in the Jacobian is the local slope `dQ/dV`. |
| Components solve themselves. | Components only stamp local equations into the shared matrix/RHS; the sparse solver solves the global system. |
| The MNA matrix is always a conductance matrix. | In linear DC it often looks like one, but in Newton, AC, and transient analyses it can be a Jacobian, complex matrix, or companion-model matrix. |

## Reading Solver Failures

| Symptom | Typical meaning |
|---------|-----------------|
| Singular matrix | The equations do not define a unique solution. Check floating nodes and ideal source loops. |
| Invalid or weak pivot | The matrix is nearly singular or badly scaled. Check extreme component values. |
| DC non-convergence | Newton iteration did not settle. Check nonlinear models, initial conditions, and discontinuous behavioral expressions. |
| Timestep too small | Transient solver repeatedly reduced the step and still could not converge or meet truncation error. |
| Huge or NaN result | Look for zero-valued elements, unsupported model parameters, or unstable behavioral expressions. |

Start with a simple operating-point check, then narrow down the cause.

1. Run [`.OP`](../op.md) before [`.TRAN`](../tran.md).
2. Add DC paths for floating nodes, often large resistors to ground.
3. Avoid ideal voltage-source loops and current-source cutsets.
4. Start with simpler models, then add nonlinear or dynamic devices.
5. Use [`.NODESET`](../nodeset.md) for a DC starting guess or [`.IC`](../ic.md)
   for transient startup. Check [`gmin` and tolerances](../options.md) before changing them.

---

[← Controlled Sources and Device Stamps](device-stamps.md) · [All chapters](../spicesharp-architecture.md#chapters)
