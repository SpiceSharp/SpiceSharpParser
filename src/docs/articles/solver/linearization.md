# Linearizing Nonlinear Devices

[Solver guide](../spicesharp-architecture.md) · [All chapters](../spicesharp-architecture.md#chapters) · Chapter 7 of 16

A [Newton iteration](newton.md) needs the current value and slope of each
device equation. Try [a simple function](#example-linearizing-a-simple-function),
then compare [a diode](#example-diode-linearization) and
[a behavioral source](#example-behavioral-source-linearization).
For a solve that stalls, see [continuation methods](#gmin-and-continuation).

**Try [Lab 5](labs/solver-lab-05-nonlinear-companion-junior-guide.md)**
Draw the tangent at a trial diode voltage and find the current where that line crosses
the vertical axis.

## What Linearization Means

Linearization means "replace a curve with a straight line near the current guess."

Imagine a nonlinear function:

$$
y = f(x)
$$

At the current guess `x0`, the device computes two things:

$$
\begin{aligned}
f(x_0) &= \text{value at the current guess} \\
\left.\frac{df}{dx}\right|_{x_0} &= \text{local slope at the current guess}
\end{aligned}
$$

Then it uses a straight-line approximation:

$$
f(x) \approx f(x_0) + \text{slope}\,(x - x_0)
$$

Rearranged:

$$
f(x) \approx \text{slope}\,x + \left(f(x_0) - \text{slope}\,x_0\right)
$$

That shape is perfect for MNA:

$$
\begin{aligned}
\text{slope} &\to \text{matrix} \\
f(x_0) - \text{slope}\,x_0 &\to \text{RHS correction}
\end{aligned}
$$

Plain English:

```text
matrix gets the local slope
RHS gets the correction that makes the straight line touch the curve
```

This is why you see names like `gd` and `ieq` for a diode:

$$
\begin{aligned}
g_d &= \text{local slope, resistor-like conductance} \\
i_{\text{eq}} &= \text{correction current source}
\end{aligned}
$$

## Example: Linearizing A Simple Function

Start with a [behavioral source](#example-behavioral-source-linearization)
whose current in amperes is the square of the output voltage in volts.

$$
i = V(\text{out})^2
$$

Suppose the current guess is:

$$
V_{\text{guess}}(\text{out}) = 2
$$

The function value is:

$$
i(2) = 2^2 = 4
$$

The slope of `V^2` is `2*V`, so at `V = 2`:

$$
\text{slope} = 2 \cdot 2 = 4
$$

The straight-line approximation is:

$$
\begin{aligned}
i &\approx f(x_0) + \text{slope}\,(V - x_0) \\
i &\approx 4 + 4(V - 2) \\
i &\approx 4V - 4
\end{aligned}
$$

For this Newton iteration, the nonlinear device behaves like:

$$
\text{current} \approx 4V(\text{out}) - 4
$$

At 2 V, the slope term alone predicts 8 A. Subtracting 4 A makes the
line touch the curve at the required 4 A. The plot uses this simple
equation to show why the correction belongs in the circuit equations.

![The line 4V passes through 8 A at 2 V. Shifting it down by 4 A gives the tangent 4V − 4, touching the square-law curve at 4 A.](../../figures/newton-correction-plot.svg)

```text
matrix gets 4
RHS gets correction -4, with sign depending on source direction
```

After the solve, maybe the new value is:

$$
V_{\text{new}}(\text{out}) = 1.6
$$

The approximation was built around `2`, but the solver found `1.6`. The next iteration
linearizes around `1.6`:

$$
\begin{aligned}
i(1.6) &= 2.56 \\
\text{slope} &= 2 \cdot 1.6 = 3.2 \\
i &\approx 2.56 + 3.2(V - 1.6) \\
i &\approx 3.2V - 2.56
\end{aligned}
$$

So the device loads different matrix/RHS numbers on the next iteration.

## Example: Diode Linearization

A diode current is nonlinear. Conceptually:

$$
i_d = I_s\left(e^{v_d/(nV_t)} - 1\right)
$$

The exact formula is less important than the shape: current grows very quickly when the
diode voltage increases.

At the current Newton guess:

$$
v_{d,\text{guess}} = V(\text{anode}) - V(\text{cathode})
$$

the diode behavior computes:

$$
\begin{aligned}
i_d &= \text{diode current at } v_{d,\text{guess}} \\
g_d &= \text{diode current slope at } v_{d,\text{guess}}
\end{aligned}
$$

Then it computes the correction:

$$
i_{\text{eq}} = i_d - g_d v_{d,\text{guess}}
$$

For this iteration:

$$
\text{diode current} \approx g_dv_d + i_{\text{eq}}
$$

That looks like:

$$
\begin{aligned}
\text{resistor-like part} &: g_dv_d \\
\text{current-source part} &: i_{\text{eq}}
\end{aligned}
$$

So the diode can stamp a linear MNA system:

```text
Y[p,p] += gd
Y[p,n] -= gd
Y[n,p] -= gd
Y[n,n] += gd

rhs[p] -= ieq
rhs[n] += ieq
```

Then the solver finds a new diode voltage. The diode checks whether the new voltage and
current are close enough to the previous iteration. If not, it recomputes `gd` and
`ieq` around the new voltage and loads again.

### Finding the operating point by hand

Connect a 1 V supply through a 1 kΩ resistor to the diode anode and
ground the cathode. Use $I_s = 10^{-14}$ A, $n = 1$ and $V_t = 26$ mV.
This worked example uses the exponential equation above. SpiceSharp's
device models and convergence aids can give different iteration sequences.

With voltage in volts and current in milliamperes, the resistor supplies
$1 - v_d$. This straight line is the **load line**. Where it meets the
diode curve, both devices carry the same current.

![The tangent at 610 mV meets the resistor load line at 643.89 mV. The actual diode curve meets that line at 632.51 mV.](../../figures/newton-diode-plot.svg)

Start at 610 mV. The diode current is 0.1546 mA. Its slope is
$g_d = (i_d + I_s)/(n V_t) \approx 5.9463$ mS. The correction
$i_{\text{eq}}$ is about −3.4726 mA. Equating the tangent current to
the resistor current gives the next guess.

$$
5.946252 v_d - 3.472611 \approx 1 - v_d
\quad\Rightarrow\quad v_d \approx 0.64389\,\mathrm{V}
$$

At that voltage the diode equation gives 0.5692 mA, while the resistor
supplies only 0.3561 mA. The mismatch tells us to draw another tangent.
Recomputing the slope and correction at each guess gives these values,
rounded for display.

| Guess (mV) | Slope (mS) | Correction (mA) | Next guess (mV) |
|---:|---:|---:|---:|
| 610.000 | 5.9463 | −3.4726 | 643.888 |
| 643.888 | 21.8929 | −13.5274 | 634.580 |
| 634.580 | 15.3043 | −9.3139 | 632.587 |
| 632.587 | 14.1751 | −8.5984 | 632.512 |

The solution is about **632.51 mV at 0.3675 mA**. For a simulation that
sweeps a diode voltage directly, see the [diode characteristic](../dc.md#diode-iv-curve).

## Example: Behavioral Source Linearization

A behavioral current source can also be nonlinear:

```spice
B1 out 0 I={V(out)*V(out)}
```

This expression implements the [square-law example](#example-linearizing-a-simple-function).

$$
i = V(\text{out})^2
$$

If the current guess is `V(out) = 2`, the behavior can linearize it as:

$$
i \approx 4V(\text{out}) - 4
$$

The `4*V(out)` part acts like a conductance in the matrix. The `-4` part acts like an
RHS correction. On the next Newton iteration, if the guess changes to `1.6`, the loaded
linear approximation changes too.

This is why nonlinear behavioral expressions can make convergence harder. If the
expression has sharp jumps, discontinuities, or very steep slopes, the "straight line
near the current guess" may be a poor guide for the next solve.

## What Convergence Means

Convergence usually means that relevant voltages and currents changed by less than the
configured absolute and relative tolerances. A device can compare:

- previous terminal voltage versus new terminal voltage,
- previous branch current versus new branch current,
- model-specific internal values,
- charge or dynamic state changes.

SpiceSharpParser maps `.OPTIONS abstol` and `.OPTIONS reltol` into the biasing
parameters used by SpiceSharp simulations. `abstol` protects small currents and values;
`reltol` scales tolerance with signal magnitude.

So convergence does not mean "exact". It means "close enough according to the requested
tolerances."

## Update Behaviors

After the solver finds a candidate solution, update behaviors copy the solution into
device state. This lets the next iteration use the latest voltage, current, charge, or
small-signal derivative values.

Conceptually:

```text
solve matrix
device.Update()
device.IsConvergent()
```

The update step and convergence test are separate because a model may need to cache the
new solution before deciding whether the change was acceptable.

## Gmin And Continuation

`gmin` is a small conductance used by biasing algorithms to avoid completely open
nonlinear junctions or singular intermediate systems. It can help Newton iteration find
a path toward the final solution.

Think of `gmin` as a tiny helper path that can make early guesses less fragile. It is
not a replacement for a valid circuit.

Continuation methods such as source stepping and gmin stepping are common SPICE
techniques:

```text
source stepping:
  solve an easier circuit with sources scaled down
  gradually scale sources up to final values

gmin stepping:
  solve with extra conductance support
  gradually reduce support toward final gmin
```

SpiceSharp has biasing support for these ideas, but this parser only maps a subset of
LTspice/PSpice solver options. Unsupported behavior-changing options are reported in
compatibility mode instead of silently pretending to match LTspice exactly.

## Iteration Limits

Iteration limits prevent infinite loops:

| Parser option | Meaning |
|---------------|---------|
| `itl1` | Operating-point maximum iterations. |
| `itl2` | DC sweep maximum iterations. |
| `itl4` | Parsed, but the built-in transient factories leave the engine's iteration limit unchanged. |

When a limit is hit, the issue is usually one of:

- poor initial guess,
- discontinuous behavioral expression,
- floating node,
- unrealistic ideal source network,
- very stiff transient dynamics,
- model parameters outside a numerically reasonable range.

---

[← Convergence System](newton.md) · [All chapters](../spicesharp-architecture.md#chapters) · [→ Analysis Algorithms](analyses.md)
