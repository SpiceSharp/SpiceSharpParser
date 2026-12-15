# Transient Integration Methods

**Part 1 of 5** · [All chapters](#guide-chapters) · [Next — Circuit examples](transient-examples.md)

When a switch closes, a capacitor takes time to charge. A
[transient analysis](tran.md) calculates the voltage at a series of
times. The **timestep** is the gap between two such times. The
**integration method** tells SpiceSharp how to use earlier values to
calculate the next one.

## Start with a charging capacitor

In the [RC charging example](#worked-example-1-rc-charging-step), a
5 V pulse charges a 1 µF capacitor through a 1 kΩ resistor. Multiplying
the resistance by the capacitance gives a **time constant** of 1 ms.
After one time constant, an initially empty capacitor reaches about 63%
of its final voltage.

| Time after the input rises | Expected capacitor voltage | What is happening |
| --- | ---: | --- |
| 0 ms | 0 V | The capacitor starts discharged. |
| 1 ms | 3.16 V | The voltage is rising, but more slowly than at the start. |
| Just before 5 ms | 4.97 V | Little charging current remains. |

The voltage changes fastest near the rising edge, so the solver may
take many short steps there. Later it can cover the same amount of time
with fewer steps. This is why a plot can have unevenly spaced samples.

- **Choosing settings?** Start with [method and timestep selection](#method-and-timestep-selection)
  and compare the [RLC ringing example](transient-examples.md#worked-example-3-rlc-ringing-and-method-choice).
- **Missing a narrow pulse?** Read about [rejected steps](#candidate-steps-and-truncation-error)
  and [pulse edges](transient-examples.md#worked-example-4-pulse-edge-through-an-rc).
- **Implementing a device?** See [companion models](transient-matrix.md#companion-model-families),
  [integration history](transient-history.md#derivatives-and-integration-history) and the
  [capacitor and inductor implementation](transient-components.md#built-in-capacitor-and-inductor-integration).

## Worked Example 1: RC Charging Step

Save both voltages. `V(in)` shows when the pulse starts and `V(out)`
shows how quickly the capacitor charges.

![A 5 V pulse drives a 1 kΩ resistor R1 from in to out. A 1 µF capacitor C1 connects out to ground.](../figures/rc-step-schematic.svg)

```spice
RC charging step
V1 in 0 PULSE(0 5 0 1n 1n 5m 10m)
R1 in out 1k
C1 out 0 1u
.OPTIONS METHOD=TRAP
.TRAN 10u 5m 10u
.SAVE V(in) V(out)
.END
```

Look for the point where `V(out)` reaches **3.16 V**. This happens
one time constant after the rising edge.

$$
\tau = RC = 1\,\text{k}\Omega \times 1\,\mu\text{F} = 1\,\text{ms}
$$

![The capacitor voltage rises toward 5 V, reaching 3.16 V at 1 ms and 4.97 V at 5 ms.](../figures/rc-step-plot.svg)

As `V(out)` approaches 5 V, the voltage across `R1` shrinks. Less
current flows into `C1`, so the curve flattens. Compare the roles of the
resistor and capacitor here and in the [other examples](transient-examples.md#worked-examples).

| Component | What it represents | What it contributes in `.TRAN` | Integration/history term |
|-----------|--------------------|--------------------------------|--------------------------|
| `V1` | Input step source. | Time-dependent voltage at node `in`. | No stored history; pulse edges guide timestep choice. |
| `R1` | Charge path and damping. | Algebraic conductance between `in` and `out`. | None directly; sets `RC`. |
| `C1` | Stored electric energy at `out`. | Companion conductance plus history current. | Charge history and `dQ/dt`. |
| `out` node | Capacitor voltage being solved. | Unknown voltage in the matrix. | Accepted values become capacitor history. |

SpiceSharp uses the stored charge to calculate the next point on the curve.

```text
C1 stores charge
integration method approximates dQ/dt
matrix sees temporary conductance + history current
accepted V(out) becomes the next history point
```

## Method And Timestep Selection

Start with a maximum step small enough to capture the fastest event you
care about. For a 10 µs pulse, try a 1 µs limit, then repeat with 0.5 µs.
Compare the quantity you care about, such as peak voltage or rise time.
If it changes appreciably, repeat with a smaller limit. A fast edge may
need much finer steps than the pulse width suggests.

The [`.TRAN` arguments](tran.md#syntax) set the times. For example,
`.TRAN 1u 1m 0 0.5u` requests a run ending at 1 ms, with output starting
at zero and an adaptive step limit of 0.5 µs. The integration method
controls how SpiceSharp estimates the effect of stored charge and flux
during each step.

### Method Selection

SpiceSharpParser selects the integration method with `.OPTIONS METHOD=...`.

| Netlist option | SpiceSharp method | Main character |
|----------------|-------------------|----------------|
| `METHOD=TRAP` | `Trapezoidal` | Accurate for many smooth circuits, but can show numerical ringing in stiff circuits. |
| `METHOD=TRAPEZOIDAL` | `Trapezoidal` | Same as `METHOD=TRAP`. |
| `METHOD=GEAR` | `Gear` | More numerical damping, often useful for stiff or switching circuits. |
| `METHOD=EULER` | `FixedEuler` | Fixed-step backward Euler; simple and damped, but usually less accurate. |

Example:

```spice
RC charging with Gear integration
V1 in 0 PULSE(0 5 0 1n 1n 5m 10m)
R1 in out 1k
C1 out 0 1u
.OPTIONS METHOD=GEAR
.TRAN 10u 5m 10u
.SAVE V(out)
.END
```

If no method is specified, transient construction uses SpiceSharp's normal
transient defaults or the explicit time-parameter object created by the parser.
In practice, `TRAP` is the usual first method to try, and `GEAR` is a common
second try when stiff switching behavior or trapezoidal ringing appears.

### Timestep Terms

SpiceSharpParser supports these ordinary `.TRAN` numeric forms:

```spice
.TRAN <tstep> <tstop> [UIC]
.TRAN <tstep> <tstop> <tmaxstep> [UIC]
.TRAN <tstep> <tstop> <tstart> <tmaxstep> [UIC]
```

| Term | Meaning |
|------|---------|
| `tstep` | Initial step setting for adaptive methods, fixed step for `METHOD=EULER`. |
| `tstop` | End time. |
| `tmaxstep` | Upper bound on the adaptive timestep when supplied. |
| `tstart` | Time before which output is not saved; available only in the 4-number form. |
| `UIC` | Use initial conditions instead of solving the DC operating point first. |

The three-number form is `tstep`, `tstop`, `tmaxstep`. It is not `tstart`.
Use the four-number form when you need both `tstart` and `tmaxstep`.

Trapezoidal and Gear integration export accepted points in the output
window. Their spacing can vary, so [record each sample's time](tran.md#c-api).
Use `tmaxstep` to resolve fast edges. With fixed Euler, choose `tstep`
itself small enough to resolve them.

For a sharp pulse edge, prefer a small `tmaxstep` near the edge scale:

```spice
Pulse edge with tight max step
V1 in 0 PULSE(0 5 100n 1n 1n 100n 500n)
R1 in out 100
C1 out 0 10p
.TRAN 1n 1u 0 0.5n
.SAVE V(in) V(out)
.END
```

Here `tstart=0` and `tmaxstep=0.5n`, so the internal solver is kept from
leaping across a 1 ns edge.

## The Basic .TRAN Loop

SpiceSharp tries a time, solves the circuit there and decides whether
to keep the result. A time under consideration is a **candidate**.
The previous accepted solution stays available in case the solver
needs to retry.

At each candidate time, the integration method turns stored charge or
flux into terms for the circuit equations. The resulting temporary
equivalent is a **companion model**. The solver puts its coefficients
in the [modified nodal analysis (MNA) matrix](solver/mna.md#modified-nodal-analysis)
and known values on the right-hand side (RHS). For nonlinear devices,
Newton iterations improve the estimated voltages and currents until the
equations balance within tolerance.

```text
initialize:
  solve the DC operating point, or use initial conditions with UIC
  initialize capacitor, inductor, waveform, and internal dynamic histories

while time < stop time:
  choose a candidate timestep
  prepare dynamic states and waveform values for that candidate time

  repeat Newton iterations:
    clear matrix and RHS
    load device equations, local derivatives, and history terms
    solve the linearized matrix
    update nonlinear guesses
    check convergence

  if the point converged and integration error is acceptable:
    accept the point
    commit dynamic histories
    export saved values
  else:
    reject the point
    reduce the timestep
    retry from the last accepted time
```

Only an accepted step updates the stored capacitor charge, inductor flux
and other histories. A rejected candidate never becomes an output sample.

## Candidate Steps And Truncation Error

Two checks answer different questions.

| Check | Question | If it fails |
| --- | --- | --- |
| Newton convergence | At this instant, do the currents and voltages satisfy the device and circuit equations closely enough? | The solver may need another iteration or a shorter step. |
| Local truncation error | Does the approximation over this time interval look accurate enough? | An adaptive method retries with a shorter interval. |

For example, suppose the last accepted time is 1.0 ms and the solver
tries 1.1 ms. The voltages at 1.1 ms can satisfy the circuit equations
even though the capacitor is charging too quickly for a 0.1 ms step to
describe its path accurately. A retry might target 1.05 ms instead.

```text
1.00 ms                1.05 ms                1.10 ms
   ●─────────────────────────────────────────────×  rejected attempt
   ●──────────────────────►                         shorter retry
```

The solver starts both attempts from the same accepted state. Shorter
steps are common around pulse edges, switch transitions, a diode turning
on and rapid changes in current or voltage. If the measured peak or
timing matters, [reduce the maximum step](#method-and-timestep-selection)
and compare the result.

## Practical Method Guide

| Situation | First try | If it looks wrong or fails |
|-----------|-----------|----------------------------|
| Smooth RC/RL settling | `METHOD=TRAP` | Reduce `tmaxstep`; compare with `GEAR`. |
| Resonant LC/RLC behavior | `METHOD=TRAP` | Add realistic resistance; reduce `tmaxstep`; compare with `GEAR`. |
| Rectifiers and large capacitors | `METHOD=GEAR` | Reduce `tmaxstep` around charging pulses. |
| Ideal switches or abrupt behavioral expressions | `METHOD=GEAR` | Smooth the expression or add realistic parasitics. |
| Need predictable fixed stepping | `METHOD=EULER` | Use a small enough `.TRAN` step and check accuracy carefully. |
| Timestep too small | `METHOD=GEAR` | Also inspect discontinuities, impossible ideal loops, and extreme values. |

Good transient simulation is usually a balance:

- choose a method that matches the circuit behavior,
- keep `tmaxstep` small enough to resolve the fastest important event,
- avoid unrealistic ideal discontinuities when possible,
- compare methods when the numerical method might affect the conclusion.

## Common Misunderstandings

| Misunderstanding | Better mental model |
|------------------|---------------------|
| `.TRAN 1u 1m` means every internal step is exactly 1 us. | The default adaptive method uses `1u` as an initial step setting and can change the spacing. |
| `.TRAN 1u 1m 100n` sets `tstart=100n`. | In this parser, the three-number form sets `tmaxstep=100n`; use four numbers for `tstart`. |
| A capacitor is just a resistor during transient. | It is a companion conductance plus history current for one solve attempt. |
| Gear is always more correct. | Gear is more damped; that can help stiff circuits but can also damp real oscillation. |
| Trapezoidal ringing is always physical. | Some point-to-point ringing can be numerical, especially in stiff idealized circuits. |
| `Q=` means capacitance. | `Q=` means stored charge; capacitance is the derivative `dQ/dV`. |
| `Flux=` means inductance. | `Flux=` means stored flux linkage; inductance is the derivative `dPhi/dI`. |
| Rejected timesteps are failures. | Rejected timesteps are normal accuracy control. |

## Related Articles

- [.TRAN](tran.md) - transient statement syntax.
- [.OPTIONS](options.md) - selecting `METHOD=TRAP`, `METHOD=GEAR`, or `METHOD=EULER`.
- [LTspice-Style Nonlinear Passives](nonlinear-passives.md) - `Q=` and `Flux=` custom components.
- [How SpiceSharp Solves Circuits](spicesharp-architecture.md) - MNA, solver loops, and architecture details.

## Guide chapters

1. **[RC charging and timestep selection](#start-with-a-charging-capacitor)**\
   [RC charging](#worked-example-1-rc-charging-step) · [Settings](#method-and-timestep-selection) · [Rejected steps](#candidate-steps-and-truncation-error) · [Method guide](#practical-method-guide)
2. **[Transient circuit examples](transient-examples.md)**\
   <a id="worked-examples"></a>[Reading the tables](transient-examples.md#worked-examples) ·
   <a id="worked-example-2-rl-current-ramp"></a>[RL ramp](transient-examples.md#worked-example-2-rl-current-ramp) ·
   <a id="worked-example-3-rlc-ringing-and-method-choice"></a>[RLC ringing](transient-examples.md#worked-example-3-rlc-ringing-and-method-choice) ·
   <a id="worked-example-4-pulse-edge-through-an-rc"></a>[Pulse edges](transient-examples.md#worked-example-4-pulse-edge-through-an-rc) ·
   <a id="worked-example-5-rectifier-with-smoothing-capacitor"></a>[Rectifier](transient-examples.md#worked-example-5-rectifier-with-smoothing-capacitor) ·
   <a id="worked-example-6-nonlinear-capacitor-q"></a>[Nonlinear capacitor](transient-examples.md#worked-example-6-nonlinear-capacitor-q) ·
   <a id="worked-example-7-nonlinear-inductor-flux"></a>[Nonlinear inductor](transient-examples.md#worked-example-7-nonlinear-inductor-flux) ·
   <a id="worked-example-8-uic-initial-conditions"></a>[Initial conditions](transient-examples.md#worked-example-8-uic-initial-conditions)
3. **[From a timestep to a circuit matrix](transient-matrix.md)**\
   <a id="why-integration-methods-exist"></a>[Why integrate?](transient-matrix.md#why-integration-methods-exist) ·
   <a id="how-tran-uses-the-modified-matrix-algorithm"></a>[Matrix algorithm](transient-matrix.md#how-tran-uses-the-modified-matrix-algorithm) ·
   <a id="example-rc-step-matrix-for-one-candidate-timestep"></a>[RC calculation](transient-matrix.md#example-rc-step-matrix-for-one-candidate-timestep) ·
   <a id="companion-model-families"></a>[Companion models](transient-matrix.md#companion-model-families) ·
   <a id="capacitor-companion-model"></a>[Capacitor](transient-matrix.md#capacitor-companion-model) ·
   <a id="inductor-companion-model"></a>[Inductor](transient-matrix.md#inductor-companion-model) ·
   <a id="nonlinear-and-source-companions"></a>[Nonlinear devices and sources](transient-matrix.md#nonlinear-and-source-companions)
4. **[How integration methods use past values](transient-history.md)**\
   <a id="derivatives-and-integration-history"></a>[Derivatives](transient-history.md#derivatives-and-integration-history) ·
   <a id="local-linearization-derivatives"></a>[Local slopes](transient-history.md#local-linearization-derivatives) ·
   <a id="time-derivatives-and-integration-states"></a>[Time derivatives](transient-history.md#time-derivatives-and-integration-states) ·
   <a id="common-formula-shape"></a>[Common formula](transient-history.md#common-formula-shape) ·
   <a id="backward-euler-intuition"></a>[Backward Euler](transient-history.md#backward-euler-intuition) ·
   <a id="trapezoidal-intuition"></a>[Trapezoidal](transient-history.md#trapezoidal-intuition) ·
   <a id="gear-intuition"></a>[Gear](transient-history.md#gear-intuition)
5. **[Implementing capacitor and inductor integration](transient-components.md)**\
   <a id="built-in-capacitor-and-inductor-integration"></a>[Built-in devices](transient-components.md#built-in-capacitor-and-inductor-integration) ·
   <a id="first-mental-model"></a>[Basic model](transient-components.md#first-mental-model) ·
   <a id="detailed-walkthrough-derivative-to-matrix-terms"></a>[Matrix terms](transient-components.md#detailed-walkthrough-derivative-to-matrix-terms) ·
   <a id="tiny-numerical-examples"></a>[Numerical examples](transient-components.md#tiny-numerical-examples) ·
   <a id="built-in-capacitor-behavior-stack"></a>[Capacitor code](transient-components.md#built-in-capacitor-behavior-stack) ·
   <a id="built-in-inductor-behavior-stack"></a>[Inductor code](transient-components.md#built-in-inductor-behavior-stack) ·
   <a id="capacitor-and-inductor-compared"></a>[Comparison](transient-components.md#capacitor-and-inductor-compared) ·
   <a id="custom-charge-and-flux-components"></a>[Custom devices](transient-components.md#custom-charge-and-flux-components)

**Part 1 of 5** · [All chapters](#guide-chapters) · [Next — Circuit examples](transient-examples.md)

---

**[Advanced path · 4 of 5](../learning-paths.md#advanced)** · [← LAPLACE filters](laplace.md) · [Follow the solver →](spicesharp-architecture.md)
