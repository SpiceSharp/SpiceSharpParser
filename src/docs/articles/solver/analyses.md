# Analysis Algorithms

[Solver guide](../spicesharp-architecture.md) · [All chapters](../spicesharp-architecture.md#chapters) · Chapter 8 of 16

Choose an analysis by the result you need. To follow the implementation,
start with the [biasing loop](#core-biasing-algorithm), which finds a
steady operating point. For a frequency sweep, continue to the
[small-signal matrix](#frequency-domain-matrix).

**Try [Lab 8](labs/solver-lab-08-ac-complex-matrix-junior-guide.md)**
Reduce the AC magnitude by a factor of 1,000. Which result stays fixed, the DC bias or
the AC output amplitude?

The links in the first column open runnable netlists for each analysis.

| Analysis | Question it answers |
|----------|---------------------|
| [`.OP`](../op.md) | What are the steady voltages and currents? |
| [`.DC`](../dc.md) | What happens when I sweep a source or parameter? |
| [`.AC`](../ac.md) | How does the circuit respond to tiny sine-wave signals at different frequencies? |
| [`.TRAN`](../tran.md) | What happens over time? |
| [`.NOISE`](../noise.md) | How much noise appears at the output? |

## Operating Point

`.OP` solves the DC steady state. Capacitors are open circuits and inductors are short
circuits in the DC limit, as implemented by their behaviors. Nonlinear devices iterate
until their voltages and currents converge.

```text
setup biasing state
run Newton loop
export final operating-point variables
```

## DC Sweep

`.DC` repeats the operating-point solve while changing one or more source or parameter
values.

```text
for each sweep point:
  set swept value
  use previous solution as initial guess when possible
  run Newton loop
  export sweep data
```

Using the previous point as a guess is important. Adjacent sweep points are usually
close, so convergence is easier than starting from zero each time.

### How much work goes into a sweep point?

The [diode sweep](../diode.md#typical-usage) changes the voltage by
10 mV at a time. The upper panel shows the current at each output.
The lower panel counts how often the solver loaded the matrix before
reporting that output.

![The 201-point sweep takes five matrix loads for the first point and two or three for each later point. The current rises most sharply near 1 V.](../../figures/solver-dc-plot.svg)

At −1 V the first result takes five loads. At the next voltage it takes
two. Near 0 V, even where current looks flat on this scale, the solver
uses three. A steep curve alone tells you little about the work needed
to solve a point.

The [measurement code](../../../../tools/docs-figures/SolverTrace.cs)
counts `BeforeLoad` events between exports. The first count includes
startup work. These are counts of matrix loads, so they can include
repeated work within a single operating-point solve.

## AC Small-Signal

`.AC` first finds an operating point. Then nonlinear devices are linearized around that
point. The engine solves a complex-valued frequency-domain matrix at each frequency:

```text
solve operating point
linearize devices at that bias point

for each frequency:
  s = j * 2 * pi * frequency
  clear complex Y and rhs
  for each frequency behavior:
    behavior.Load()
  solve complex Y * x = rhs
  export complex voltages/currents
```

Independent AC source values populate the RHS. Capacitors stamp $sC$; inductors stamp
$sL$ in their branch equations or equivalent form.

Each solution gives a magnitude and a phase for one frequency. See
[the complex-plane plot](#reading-a-complex-result) for how those two
numbers fit together.

## Transient

`.TRAN` solves a sequence of time points. Dynamic elements are converted into companion
models by the active integration method. SpiceSharpParser can select trapezoidal, Gear,
or fixed Euler through `.OPTIONS method=...`.

The goal of `.TRAN` is to answer:

```text
what are the node voltages and branch currents as time moves forward?
```

A transient simulation is harder than `.OP` because some components remember the past.
A capacitor remembers previous voltage. An inductor remembers previous current. A
transmission line remembers delayed waves. A pulse source changes value at specific
times.

```text
startup:
  either solve the operating point or use UIC/initial conditions
  initialize dynamic history from that starting state
  export the operating point when requested

while time < stopTime:
  accept and export the last successful point
  prepare the next candidate timestep

  repeat until a candidate is accepted:
    probe the candidate time

    for Newton iteration at this candidate time:
      reset Y and rhs
      load biasing/time contributions
      factor and solve
      update nonlinear state
      check convergence

    if Newton failed:
      reject candidate and retry smaller
    else if integration error is too large:
      reject candidate and retry smaller
    else:
      keep candidate as the next successful point
```

Conceptually, acceptance happens after a candidate has converged and passed timestep
accuracy checks. In the current source, `Transient.Execute()` commits the last
successful point at the start of the next outer-loop pass with `Accept()`, then exports
it if it is inside the requested output window.

Time-domain capacitors, inductors, transmission lines, Laplace sources, and waveform
sources all depend on current time and accepted integration history. For the math behind
the companion terms, see [Transient Integration Details](transient.md#transient-integration-details).

The [timestep diagram](timesteps.md#accepted-and-rejected-timesteps)
shows both checks. Follow [a real retry](timesteps.md#a-retry-in-a-rectifier)
to see which times reach the output.

## Noise

`.NOISE` uses the operating point and small-signal frequency-domain behavior. Noise
behaviors contribute source densities, and the engine propagates them through the
linearized circuit.

## Core Biasing Algorithm

Operating point, DC, transient, AC, and noise all depend on a biasing solution in some
way. A simplified Newton iteration is:

```text
setup:
  create solver and simulation states
  create device behaviors
  bind variables and cache matrix/RHS locations
  apply temperature and parameter updates

for iteration = 1..maxIterations:
  Load():
    reset numeric solver state
    call each IBiasingBehavior.Load()

  order/factor or refactor Y
  store the old solution
  solve Y * x = rhs
  reset ground to 0
  call each IBiasingUpdateBehavior.Update()

  if solution and device checks are converged:
    stop

report non-convergence
```

For a linear circuit one matrix solve gives the mathematical answer.
The implementation can still load the matrix again to check convergence.
In a nonlinear circuit the [Newton loop](newton.md) also updates the
local approximation of each nonlinear device after a solve.

SpiceSharp also has convergence aids such as junction initialization, fixed mode,
gmin stepping, diagonal gmin stepping, source stepping, nodesets, and initial
conditions. Those aids change how the Newton loop is started or nudged; they do not
change the basic load/factor/solve/update/check shape.

If you only remember one thing from this section, remember this:

```text
biasing = find the steady-state starting point
```

Many other analyses need that starting point before they can do their own work.

## AC Small-Signal Linearization

AC analysis is not a large-signal sinusoidal transient simulation. It is a small-signal
linear analysis around a DC operating point.

"Small-signal" means the circuit is assumed to move only a tiny amount around the DC
operating point. That lets nonlinear devices be replaced by linear approximations.

The flow is:

```text
1. Solve DC operating point.
2. Freeze nonlinear devices at that bias point.
3. Convert nonlinear devices to small-signal linear equivalents.
4. For each frequency, solve a complex MNA system.
```

A diode in AC is not loaded as an exponential current equation. It is loaded as its
small-signal conductance and capacitance at the operating point. A transistor becomes a
network of conductances, transconductances, capacitances, and controlled sources.

### Frequency-Domain Matrix

In AC, the matrix values are complex:

$$
s = j\omega = j\,2\pi f
$$

Typical dynamic stamps become:

| Device | Frequency-domain relation |
|--------|---------------------------|
| Capacitor | $Y = sC$ |
| Inductor | $Z = sL$, usually branch-equation form |
| Transmission line | frequency-dependent two-port relation |
| Laplace source | $H(s)$ evaluated at current $s$ |

### Reading a complex result

Follow the [1 kΩ, 1 µF low-pass filter](../ac.md#typical-usage).
With a 1 V input the complex output is $1/(1+j2\pi fRC)$. Each teal
dot below is one solve. Start on the right at 1 Hz and follow the
curve toward the origin as frequency rises.

![The complex output follows the lower half of a circle from about 1 V to nearly zero. At cutoff its real part is 0.5 V and its imaginary part is −0.5 V.](../../figures/solver-ac-plot.svg)

At the calculated cutoff near 159 Hz, the output is `0.5 − j0.5` V.
The orange line from the origin shows how to read that point.

- Its **length** gives `VM(OUT)`, about 0.707 V.
- Its **angle** from the positive real axis gives `VP(OUT)`,
  about −0.785 radians or −45°.

The orange marker falls between sweep samples. The [gain and phase
plot](../ac.md#typical-usage) shows the same results on two frequency
axes. In the complex plane, the horizontal axis is the real part of
the voltage.

### AC Sources

Only AC source values drive the small-signal RHS. A source with DC value but no AC
value biases the circuit but does not inject a small-signal AC excitation.

This is why a source line often looks like:

```spice
V1 IN 0 DC 5 AC 1
```

The `DC 5` part affects the operating point. The `AC 1` part drives the frequency
solve.

---

[← Linearizing Nonlinear Devices](linearization.md) · [All chapters](../spicesharp-architecture.md#chapters) · [→ Transient Integration Details](transient.md)
