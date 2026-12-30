# Transient Integration Details

[Solver guide](../spicesharp-architecture.md) · [All chapters](../spicesharp-architecture.md#chapters) · Chapter 9 of 16

In a [transient simulation](../tran.md), the solver tries a new time and
then solves for the circuit at that time. Follow [startup](#before-the-first-transient-step),
[time settings](#what-the-tran-parameters-control) and
[the two nested loops](#the-two-loops-in-tran).

**Try [Lab 14](labs/solver-lab-14-bdf2-l-stability-junior-guide.md)**
Check the sign of a capacitor voltage at 40 and 60 µs. Change the integration method and
compare the results.

Transient analysis turns differential equations into algebraic equations for
[modified nodal analysis (MNA)](mna.md) at each time point. The integration method is the rule that performs that conversion.

For a more tutorial-style explanation with RC, RL, RLC, rectifier, `Q=`, and
`Flux=` examples, see [Transient Integration Methods](../transient-integration-methods.md).

If the word "differential" is uncomfortable, read it as "depends on how a value changes
over time." Capacitors and inductors remember history, so SpiceSharp needs a method for
turning that history into numbers for the current timestep.

Dynamic components do not just stamp fixed values. They depend on time history:

| Device | Dynamic quantity |
|--------|------------------|
| Capacitor | voltage history and charge/current relation. |
| Inductor | current history and flux/voltage relation. |
| Semiconductor junction | nonlinear charge and capacitance history. |
| Transmission line | delayed wave history. |
| Laplace source | transfer-function state and optional delay history. |

## Before The First Transient Step

The transient loop needs a starting point before it can move forward. There are
two related but different starting values:

| Starting value | What it seeds |
|----------------|---------------|
| Initial solution vector | The first guesses for node voltages and branch currents. |
| Initial dynamic history | Stored charge, flux, delay, or transfer-function state. |

Without `UIC`, the usual startup path is:

```text
solve DC operating point
use that solution as the time-zero circuit state
initialize capacitor, inductor, and internal dynamic histories from it
```

An [`.IC` node voltage](../ic.md) can constrain this initial operating point.
The constraint is released when time stepping begins.
For example, an ideal capacitor contributes no steady DC current during the
operating-point solve, but its terminal voltage from that solve still becomes the
initial charge history for transient analysis.

With `UIC`, the operating-point solve is skipped:

```text
read .IC statements and device IC= parameters
use those values as the starting state where applicable
initialize dynamic histories from those initial conditions
start the transient loop directly
```

That can intentionally start a circuit away from equilibrium, such as a charged
capacitor discharging through a resistor. It can also make the first few
timesteps harder, because the simulator did not first find a self-consistent DC
solution.

## What The .TRAN Parameters Control

SpiceSharpParser supports these ordinary numeric forms:

```spice
.TRAN <tstep> <tstop> [UIC]
.TRAN <tstep> <tstop> <tmaxstep> [UIC]
.TRAN <tstep> <tstop> <tstart> <tmaxstep> [UIC]
```

These numbers do not all mean "take this exact solver step":

| Term | How it affects the loop |
|------|-------------------------|
| `tstep` | Initial step setting for trapezoidal and Gear integration, or fixed step for Euler. |
| `tstop` | Stop time for the transient analysis. |
| `tmaxstep` | Maximum adaptive timestep. This is the third numeric argument in the three-number form. |
| `tstart` | Time before which output is suppressed; available only in the four-number form. The simulator still solves earlier points because they affect later history. |
| `UIC` | Skip the DC operating-point startup and seed transient state from initial conditions. |

With adaptive methods, the solver can take steps of 200 ns, 50 ns, or less
near a sharp event even when `tstep` is 1 µs. Exports follow accepted points
in the output window. Record the time at each event as shown in the
[transient example](../tran.md#c-api).

## What Integration Methods Are For

Integration methods are the rules SpiceSharp uses to move a circuit forward in time.

In `.OP`, the simulator asks:

```text
what is the steady value?
```

In `.TRAN`, the simulator asks:

```text
what is the value at the next time point?
```

That is harder because some components depend on change over time.

Capacitor current depends on how voltage changes over time:

$$
i = C\frac{dv}{dt}
$$

Inductor voltage depends on how current changes over time:

$$
v = L\frac{di}{dt}
$$

The solver cannot directly put `dv/dt` or `di/dt` into the normal MNA matrix. It needs
ordinary algebra for the current timestep. An integration method converts "change over
time" into a temporary algebraic stamp.

Plain English:

```text
integration method =
  recipe for replacing time-derivative behavior
  with matrix/RHS numbers for this timestep
```

For a capacitor, the method creates:

```text
temporary conductance + history current
```

For an inductor, the method creates:

```text
temporary resistance-like branch term + history term
```

That is why integration methods are central to `.TRAN`: without them, SpiceSharp could
not turn capacitors, inductors, semiconductor charges, and other memory-based devices
into equations the solver can handle at each time point.

Simple analogy:

```text
You know where an object was before.
You know the timestep size.
An integration method estimates where it should be now.
```

Different methods make different tradeoffs:

| Method style | Basic tradeoff |
|--------------|----------------|
| Euler-like | Simple, but can need small steps. |
| Trapezoidal-like | More accurate for many smooth circuits. |
| Gear-like | More damping, often better for stiff circuits. |

## The Two Loops In .TRAN

`.TRAN` has an outer time loop and an inner solve loop.

Outer loop:

```text
pick the next candidate time
```

Inner loop:

```text
solve the circuit at that candidate time
```

Expanded:

```text
time = 0

while time < stopTime:
  candidateTime = chooseNextTime(time)

  prepare dynamic devices for candidateTime

  for iteration = 1..maxNewtonIterations:
    clear matrix and rhs
    load all component stamps for candidateTime
    solve Y * x = rhs
    update nonlinear devices

    if nonlinear devices converged:
      break

  if Newton did not converge:
    reject candidateTime
    reduce timestep
    retry

  if estimated time-integration error is too large:
    reject candidateTime
    reduce timestep
    retry

  accept candidateTime
  commit device history
  export values
  time = candidateTime
```

The inner Newton loop does not advance time. It keeps trying to solve the same
candidate time with better and better guesses:

```text
candidate time stays fixed
solution guess changes each Newton iteration
```

Read the inner loop like this:

| Step | Meaning |
|------|---------|
| `clear matrix and rhs` | Throw away the previous iteration's numeric matrix values. They were built around an older guess. |
| `load all component stamps for candidateTime` | Ask every component to contribute its current linearized equations for this time and this guess. |
| `solve Y * x = rhs` | Solve the temporary linear MNA system. The vector `x` contains node voltages and branch currents. |
| `update nonlinear devices` | Let nonlinear behaviors read the new solution and prepare their next local slopes, equivalent sources, and convergence checks. |
| `if nonlinear devices converged` | Stop iterating when the nonlinear device equations are no longer changing beyond tolerance. |

The repeated clearing and loading are necessary because nonlinear components do
not have one fixed stamp. A diode, for example, loads a conductance and
equivalent current source based on the present diode-voltage guess. After the
linear solve changes that voltage, the diode's local stamp may need to change
too.

For one candidate time, the loop is therefore:

```text
build a linear version of the nonlinear circuit
solve it
use that result as the next guess
repeat until the guess is self-consistent
```

## How Behaviors Read The New Solution

The pseudocode says `update nonlinear devices`, but most behaviors do not receive
the solved vector `x` as a method argument. Instead, during binding/setup they
cache variable objects that point into the solver state. After `solve Y * x =
rhs`, those variable objects expose the new solution values.

For a two-terminal device, reading the current voltage usually looks like:

```csharp
double voltage = Variables.Positive.Value - Variables.Negative.Value;
```

For a branch device, reading the current can look like:

```csharp
double current = Variables.Branch.Value;
```

Those `.Value` properties are the bridge from the solved MNA vector back into the
component behavior. The next time `Load()` runs, the behavior reads the updated
values and recomputes its local model.

During normal Newton iterations, the [ideal diode behavior](../../../SpiceSharpParser.CustomComponents/IdealDiodes/Biasing.cs)
evaluates one cell at its share of the internal voltage.

```csharp
double vd = (Variables.PosPrime.Value - Variables.Negative.Value)
    / Parameters.SeriesMultiplier;

IdealDiodeEquation.Evaluate(
    Parameters,
    BiasingParameters,
    vd,
    out double cd,
    out double gd);
```

Here `cd` is the cell current at the voltage guess `vd` and `gd` is its
local slope, `dI/dV`. For one cell the linearized current is

```text
I(v) ≈ gd * v + (cd - gd * vd)
```

If the linear solve changes the diode voltage, the next Newton iteration reads
the new `Variables...Value`, recomputes `cd` and `gd`, clears the old stamp, and
loads the new local approximation.

A nonlinear dynamic device follows the same "read current guess, compute local
slope" pattern, but it also has stored history. The [nonlinear capacitor example](nonlinear-transient.md)
shows how that history enters the matrix.

So the phrase "prepare the next local slopes" means:

```text
read the latest solved voltage/current values
evaluate the nonlinear equation at those values
compute the local derivative at those values
use that derivative when loading the next Newton matrix
```

---

[← Analysis Algorithms](analyses.md) · [All chapters](../spicesharp-architecture.md#chapters) · [→ Nonlinear Devices With Integration History](nonlinear-transient.md)
