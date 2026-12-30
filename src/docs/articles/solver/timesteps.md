# Choosing and Accepting Timesteps

[Solver guide](../spicesharp-architecture.md) · [All chapters](../spicesharp-architecture.md#chapters) · Chapter 11 of 16

In a [transient analysis](../tran.md), each proposed time is a *candidate*.
Follow [a charging capacitor](#rc-charging-example) to see why the solver
can [reject a point](#accepted-and-rejected-timesteps) and which points
[reach the output](#export-timing-and-saved-values).

**Try [Lab 9](labs/solver-lab-09-adaptive-lte-timesteps-junior-guide.md)**
Trace the rising edge of a short pulse and compare its duration with the capacitor’s
time constant.

## What Gets Rebuilt At A Candidate Time

At a candidate time, some information is fixed for the whole solve attempt, while
other information can change on every Newton iteration.

Fixed for the candidate attempt:

| Value | Why it is fixed during the attempt |
|-------|------------------------------------|
| Candidate time `t_n` | The solver is trying to solve the circuit at that one time. |
| Timestep `h = t_n - t_{n-1}` | Integration coefficients are built for that attempted time jump. |
| Accepted history | Last trusted charge, flux, delay, or internal state from the previous accepted point. |
| Waveform time argument | Sources such as `PULSE`, `SIN`, and `PWL` are evaluated at the candidate time. |

Reloaded during Newton iterations:

| Value | Why it can change |
|-------|-------------------|
| Nonlinear currents and conductances | They depend on the current voltage/current guess. |
| Equivalent Newton sources | They are recomputed from the latest local linearization. |
| Nonlinear charge or flux slopes | `dQ/dV` or `dPhi/dI` can change with the current guess. |
| RHS residual corrections | The mismatch changes as Newton moves the solution. |

The matrix structure is usually stable: device pins, branch variables, and cached
sparse-matrix locations were allocated during setup. The numbers loaded into
those locations can change many times:

```text
same topology
same cached matrix locations
new source values, companion coefficients, nonlinear slopes, and RHS values
```

This is why transient analysis can reuse a lot of setup work while still
reloading the matrix at every Newton iteration.

## RC Charging Example

Run the [RC pulse train](behaviors.md#one-component-full-lifecycle-capacitor).
The 1 kΩ resistor and 1 µF capacitor give a time constant of 1 ms.
The input changes between 0 V and 5 V about once per millisecond.
Add `V(in)` to the `.SAVE` line to see both voltages.

![The input alternates between 0 and 5 V. Dots on the charging and discharging curve show the accepted output samples.](../../figures/solver-samples-plot.svg)

The capacitor reaches about 3.16 V by the first falling edge. The dots
look evenly spaced along much of the curve. Near an edge, many samples
fall so close together that they look like one dot.

### How long is each step?

Subtract each accepted time from the next. In this plot the horizontal
axis counts **steps**, so two consecutive points have the same spacing
on the page even if their times differ by only picoseconds.

![Durations of the 175 accepted steps. Steps grow to 100 µs between input transitions and shrink to 100 ps at the start of the first falling edge.](../../figures/solver-adaptive-plot.svg)

Start at step 40, the orange dot. The input takes just 1 ns to fall,
and this step covers 100 ps of that change. Later the solver takes
100 µs steps, a million times longer. Moving up one line on the vertical
scale multiplies the duration by ten.

This run accepted all 175 advances after the initial point. A small step
can be planned in advance at a [breakpoint](#breakpoints-and-discontinuities).
The [rectifier example](#a-retry-in-a-rectifier) shows what happens
when the solver actually rejects a step.

## Integration Method State

SpiceSharp exposes integration methods through `IIntegrationMethod`. Common methods are:

| Method | Character |
|--------|-----------|
| `Trapezoidal` | Accurate for many circuits, but can show numerical ringing in stiff circuits. |
| `Gear` | More damping, often better for stiff circuits. |
| `FixedEuler` | Simple fixed-step method, useful for predictable stepping but less accurate. |
| `FixedTrapezoidal` | Fixed-step trapezoidal variant. |

SpiceSharpParser maps:

```text
.OPTIONS method=trap
.OPTIONS method=trapezoidal
.OPTIONS method=gear
.OPTIONS method=euler
```

to the corresponding SpiceSharp time-parameter factory.

## Companion Models

The integration method rewrites derivatives into algebraic companion models. For a
capacitor:

$$
i = C\frac{dv}{dt}
$$

becomes, for one timestep:

$$
i \approx g_{\text{eq}}v + i_{\text{history}}
$$

For an inductor:

$$
v = L\frac{di}{dt}
$$

becomes:

$$
v \approx r_{\text{eq}}i + v_{\text{history}}
$$

The exact coefficients depend on the method and timestep. The important concept is that
the dynamic device becomes a matrix stamp plus RHS history source for the current solve.

This is the main trick of transient simulation:

```text
hard time-dependent component
  -> temporary simpler component for this timestep
```

Companion models are broader than only `C` and `L`. Nonlinear devices also load
temporary Newton companions, such as a diode's local conductance plus equivalent
current source. Dynamic nonlinear devices can combine both ideas: local
linearization derivatives for the current Newton guess and integration-history
terms from previous accepted timesteps.

For the fuller companion-model catalog, see
[Transient Integration Methods](../transient-matrix.md#companion-model-families).

## Accepted And Rejected Timesteps

A **candidate** is a time the solver is trying to reach. It starts
with the last accepted state, proposes a step of length `h`, then asks
two questions. Do the equations balance at the proposed time? Was the
step small enough to follow the changing circuit accurately?

![A proposed step passes through the Newton solve and an error check. Failure at either check leads back to a smaller step. Passing both commits the new state.](../../figures/solver-step-diagram.svg)

If both checks pass, the new state becomes the starting point for the
next step. Otherwise, the solver can retry from the same accepted state
with a smaller `h`.

`IAcceptBehavior` has two roles in this lifecycle. `Probe()` lets a device or waveform
prepare for the candidate time before the solve, and `Accept()` lets it commit state
after the point is successful. Current and voltage source waveforms use this pattern.
`ITruncatingBehavior` lets devices participate in timestep control by reporting how
aggressively the timestep should be limited.

| Check | What the solver tests |
| --- | --- |
| [Newton convergence](newton.md) | The node voltages and branch currents agree with the device equations at the candidate time, within tolerance. |
| [Truncation error](#what-truncation-means-in-tran) | The integration method can follow changes in stored charge, flux and other state variables accurately over the step. |

A point can pass the Newton check and still fail the integration check.

### A retry in a rectifier

In the [half-wave rectifier](../transient-examples.md#worked-example-5-rectifier-with-smoothing-capacitor),
the diode conducts in short bursts while the capacitor charges.
The solver rejected six of 1,037 attempts during this run. Here are
four attempts near the start. Read the rows from top to bottom.

![Attempt 8 starts at 64 µs and fails at 101.50 µs. Attempt 9 restarts at 64 µs and reaches 81.36 µs. The next pair restarts at 81.36 µs and reaches 92.65 µs.](../../figures/solver-retry-plot.svg)

The dark dots mark the starting times. After the first cross, the
capacitor still has its accepted state from **64 µs**. Only after the
retry succeeds at **81.36 µs** can the next step start there.

The [figure generator](../../../../tools/docs-figures/SolverTrace.cs)
records candidate times during matrix loads and matches them to
accepted exports. It checks the totals against `Statistics.Accepted`
and `Statistics.Rejected`. These observations identify retries but
cannot tell which check failed. The exact sequence depends on the
integration settings and solver version.

## What Truncation Means In .TRAN

In transient analysis, "truncation" usually means **timestep truncation**. The
simulator is not clipping a voltage or current value. It is limiting how far time
is allowed to jump.

The reason is local truncation error. An integration method represents the real
continuous-time curve using only a finite amount of history. For example, a
capacitor's real charge may bend between two time points, but the integration
method only sees accepted history values and derivatives. The part of the curve
that the method cannot represent is the truncation error.

Plain-language picture:

```text
real waveform:
  smooth curve through time

integration method:
  finite-step approximation from stored history

truncation check:
  is this time jump small enough for that approximation?
```

### What "Timestep Error Is Too High" Means

"Timestep error is too high" means the estimated **local truncation error** is
larger than the configured tolerances. The candidate solution may satisfy KCL,
KVL, and the nonlinear device equations at the candidate time, but the
integration method does not trust the path taken from the last accepted time to
that candidate time.

For a capacitor, the tracked quantity is charge:

```text
q = Q(V)
i = dq/dt
```

The integration method has only finite history:

```text
previous accepted charge values
previous accepted derivatives
current candidate charge
current timestep h
```

From that information it estimates whether the charge curve between the old
time and the candidate time was represented accurately enough. If the candidate
step jumped over too much curvature, the local error estimate is too high.

### When Is A Timestep Too Coarse?

There is no single universal timestep value that is "too coarse." A timestep is
too coarse when the integration method estimates that its approximation error is
larger than the allowed error band for the tracked state.

Conceptually:

```text
estimated local error > allowed error
```

The allowed error has the same basic tolerance shape used elsewhere in the
solver:

```text
allowed error = absolute tolerance + relative tolerance * signal scale
```

For transient integration, the tracked signal might be capacitor charge,
inductor flux, or another internal dynamic state. The exact estimate is owned by
the active integration method, but the meaning is simple:

```text
the method tried to represent the curve over this time interval
the curve changed shape too much for this interval size
the point must be retried with a smaller h
```

For a capacitor, "changed shape too much" often means the charge or voltage
curve has strong curvature between accepted points. A large RC charging step is
a good mental model:

```text
small h compared with the RC time constant:
  exponential curve is sampled often
  local error is usually acceptable

large h compared with the RC time constant:
  solver jumps across a big curved part of the exponential
  local error may be too high
```

For switching circuits, the relevant time scale might not be an RC constant. It
could be a `PULSE` rise time, a `PWL` corner, a diode turn-on interval, a switch
threshold crossing, an LC ringing period, or a fast change in nonlinear charge
or flux. If `h` is too large relative to the fastest important change, the
candidate point is too coarse even if Newton can solve the equations at that
point.

Read this as two different questions:

| Question | If yes | If no |
|----------|--------|-------|
| Did Newton converge? | The circuit equations balance at the candidate time. | Reload/re-solve, or reject after the iteration limit. |
| Is local truncation error acceptable? | The timestep is trusted and histories can be committed. | Reject the point, reduce `h`, retry from the previous accepted time. |

So "too high" does not mean:

```text
the candidate voltage is impossible
the matrix solve was singular
the nonlinear equations failed to balance
```

It means:

```text
this single time jump is too coarse for the integration method to trust
```

Common causes are sharp waveform edges, diode turn-on, switch transitions, LC
ringing, and fast charge or flux changes. The usual response is not to adjust
the solved voltage directly. The simulator keeps the last accepted history,
shrinks the timestep, rebuilds the companion models for the smaller `h`, and
solves the candidate point again.

SpiceSharp uses truncation in two places around the transient loop.

Before trying the next point, truncating behaviors can limit the next proposed
timestep:

```text
for each truncating behavior:
  allowedStep = behavior.Prepare()
  integration method caps the next timestep to that value
```

This is useful for things like sampler points, waveform breakpoints, or device
state that knows the solver should not step past a particular time.

After Newton converges at a candidate point, the integration method and
truncating behaviors evaluate whether the solved point was accurate enough:

```text
Newton converged at candidate time
ask truncating behaviors for their allowed timestep
ask integration method whether the local error is acceptable

if acceptable:
  accept point and commit history
else:
  reduce timestep and retry from the last accepted time
```

The integration method can estimate local error from its tracked states. For a
capacitor, that state is charge; for an inductor, it is flux. The method compares
the solved value and history against the error tolerances and computes a maximum
timestep it would trust.

The result is an allowed timestep, not a corrected voltage:

```text
local error small enough:
  keep the point
  maybe allow the next timestep to grow

local error too large:
  reject the point
  shrink the timestep
  solve again
```

This is why a `.TRAN` run can show many rejected points near a sharp source edge
or switching event even when Newton itself converges. Newton answered "the
circuit equations balance at this candidate time." Truncation answered "the jump
from the previous accepted time to this one was too large to trust."

## Export Timing And Saved Values

Exports read the solved simulation state after a transient point is accepted.
Rejected candidate points are not exported because their histories are not
committed and the simulator has decided not to trust them.

`.SAVE`, `.PRINT`, `.PLOT`, and `.MEAS` choose which values are observed or
post-processed. They do not normally change the equations the solver must solve.
The solver still computes the full circuit state needed by the devices; the
export configuration only controls what is reported back to the caller or used by
measurement logic.

When `tstart` is present, early solved points still matter. A capacitor charged
before `tstart` still carries that charge into later output times. `tstart`
suppresses early reporting; it does not skip the physics before that time.

## Breakpoints And Discontinuities

Waveform sources and piecewise expressions can introduce discontinuities. The transient
solver should take points at important breakpoints so it does not step over sharp source
changes.

Examples:

- PULSE edge start/end times,
- PWL point times,
- delayed-source transition times,
- switching thresholds,
- transmission-line delayed events.

When a circuit has sharp discontinuities, the matrix can change abruptly. That often
causes smaller timesteps and more Newton iterations near the event.

Breakpoints do not make a discontinuity smooth. They only tell the timestepper
where important time points are. If a source has a very fast but finite edge, a
reasonable `tmaxstep` may still be needed so the accepted history has enough
points along that edge.

---

[← Nonlinear Devices With Integration History](nonlinear-transient.md) · [All chapters](../spicesharp-architecture.md#chapters) · [→ Models, Parameters and Exports](models.md)
