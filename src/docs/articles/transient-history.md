# How integration methods use past values

**Part 4 of 5** · [Overview](transient-integration-methods.md#guide-chapters) · [Previous — Circuit matrix](transient-matrix.md) · [Next — Component implementation](transient-components.md)

The [circuit matrix](transient-matrix.md#how-tran-uses-the-modified-matrix-algorithm) changes when you switch from trapezoidal integration to Gear.
To see why, track which earlier values each method uses to estimate a
derivative. First, distinguish a change in charge with voltage from a
change in charge with time.

## Derivatives And Integration History

There are two different derivative ideas in transient simulation.

### Local Linearization Derivatives

Nonlinear devices are solved by Newton iteration. At each Newton guess, a
device is replaced by a local linear approximation. That approximation needs
slopes.

| Derivative | Used for |
|------------|----------|
| `dI/dV` | Nonlinear conductance in the Jacobian matrix. |
| `dQ/dV` | Incremental capacitance from charge as a function of voltage. |
| `dPhi/dI` | Incremental inductance from flux linkage as a function of current. |
| Partial derivatives such as `dI/dVgs` | Controlled-source and transistor transconductance terms. |

These derivatives say, "If this unknown changes a little, how much does this
device equation change?"

For a nonlinear capacitor:

$$
Q = Q(V)
$$

The local incremental capacitance is:

$$
C_{\text{inc}} = \frac{dQ}{dV}
$$

For a nonlinear inductor:

$$
\Phi = \Phi(I)
$$

The local incremental inductance is:

$$
L_{\text{inc}} = \frac{d\Phi}{dI}
$$

### Time Derivatives And Integration States

The transient engine also needs derivatives with respect to time:

| Time derivative | Physical meaning |
|-----------------|------------------|
| `dQ/dt` | Capacitor current. |
| `dPhi/dt` | Inductor voltage. |
| `dv/dt` | Voltage rate of change used by capacitive behavior. |
| `di/dt` | Current rate of change used by inductive behavior. |

These derivatives are not just local slopes. They depend on previous accepted
timesteps. The integration method owns that history.

SpiceSharp exposes the bridge through integration states. For charge-defined
and flux-defined custom components, the pattern is:

```csharp
var method = context.GetState<IIntegrationMethod>();
var state = method.CreateDerivative(track: true);

state.Value = currentStoredQuantity;
state.Derive();
JacobianInfo info = state.GetContributions(localDerivative, currentUnknown);
```

Conceptually:

- `Value` is the stored quantity, such as `Q` or `Phi`.
- `Derive()` computes the time derivative, such as `dQ/dt` or `dPhi/dt`.
- `GetContributions(...)` returns the Jacobian coefficient and RHS history term
  for the active integration method.

That is where the math becomes matrix data.

### Common Formula Shape

The selectable `.TRAN` methods all do the same kind of algebraic split. First,
name the stored quantity:

| Symbol | For a capacitor | For an inductor |
|--------|-----------------|-----------------|
| `y` | Charge `q` | Flux linkage `Phi` |
| `dy/dt` | Capacitor current `i` | Inductor voltage `v` |
| Current unknown | Terminal voltage `v_n` | Branch current `i_n` |

The integration method estimates the time derivative as:

$$
\frac{dy}{dt}\bigg|_n \approx a_0 y_n + \text{history}
$$

The $a_0 y_n$ part contains the current unknown, so it becomes a matrix
coefficient. The `history` part is already known from accepted timesteps, so it
becomes a right-hand-side source term.

For a linear capacitor, $y = q = Cv$:

$$
i_n \approx a_0 C v_n + i_{\text{history}}
$$

so:

$$
g_{\text{eq}} = a_0 C
$$

For a linear inductor, $y = \Phi = Li$:

$$
v_n \approx a_0 L i_n + v_{\text{history}}
$$

so:

$$
r_{\text{eq}} = a_0 L
$$

The method-specific formulas change $a_0$ and what goes into the history term.

### Backward Euler Intuition

Backward Euler estimates the current derivative from the current value and one
previous accepted value:

$$
\frac{dy}{dt}\bigg|_n \approx \frac{y_n - y_{n-1}}{h}
$$

where `h` is the current timestep. In the common formula shape:

$$
a_0 = \frac{1}{h}
$$

and:

$$
\text{history} = -\frac{1}{h}y_{n-1}
$$

This method uses only the current unknown and one previous accepted point. That
makes it simple and robust, but it also adds numerical damping.

In this parser, `METHOD=EULER` maps to SpiceSharp `FixedEuler`, a fixed-step
backward Euler method.

### Trapezoidal Intuition

Trapezoidal integration averages the slope at the previous point and the
current point. For many smooth circuits, this gives better accuracy than
backward Euler.

In the common stored-quantity form:

$$
\frac{dy}{dt}\bigg|_n \approx
\frac{2}{h}(y_n - y_{n-1}) -
\left(\frac{dy}{dt}\right)_{n-1}
$$

So:

$$
a_0 = \frac{2}{h}
$$

and:

$$
\text{history} =
-\frac{2}{h}y_{n-1} -
\left(\frac{dy}{dt}\right)_{n-1}
$$

**Compare one step.** Return to the [RC matrix example](transient-matrix.md#example-rc-step-matrix-for-one-candidate-timestep).
The capacitor starts at 2 V, the source holds at 5 V and the time
constant $RC$ is 1 ms. The initial slope is $(5 - 2)/1 = 3$ V/ms.

Take a fixed 1 ms step. Backward Euler uses the slope at the end of
the step. Trapezoidal uses the average of that slope and the initial
3 V/ms. With voltage in volts and time in milliseconds, the two
calculations give different answers.

| Method | First step | Voltage at 1 ms |
| --- | --- | ---: |
| Backward Euler | $v_1 = 2 + (5 - v_1)$ | 3.50 V |
| Trapezoidal | $v_1 = 2 + (3 + 5 - v_1)/2$ | 4.00 V |
| Exact RC solution | $v(t) = 5 - 3e^{-t/RC}$ | 3.896 V |

![Fixed 1 ms steps from 2 V toward 5 V. At 1 ms backward Euler is 396 mV below the exact curve and trapezoidal is 104 mV above it. Both errors shrink over the next three steps.](../figures/integration-charging-plot.svg)

The dots are **fixed-step calculations**. The lines between them help
you follow each sequence. The lower panel subtracts the exact voltage at
each step, so a positive value means the estimate was high. An adaptive
`.TRAN` run can choose different steps and start at a lower order.

### Gear Intuition

Gear methods are backward differentiation formula methods. They estimate the
current derivative from the current point and accepted stored values. In
SpiceSharp 3.2.3, the Gear method used by this parser can use up to order 2.
At startup, after a rejected step, or when there is not enough history yet, the
active order may be lower.

Gear order 1 is the same derivative formula as backward Euler:

$$
\frac{dy}{dt}\bigg|_n \approx \frac{y_n - y_{n-1}}{h}
$$

Gear order 2 fits the derivative through the current point and two previous
accepted points. With variable timesteps:

$$
\frac{dy}{dt}\bigg|_n \approx
a_0y_n + a_1y_{n-1} + a_2y_{n-2}
$$

The exact coefficients depend on the current and previous timestep sizes. With
equal timesteps, this reduces to:

$$
\frac{dy}{dt}\bigg|_n \approx
\frac{3y_n - 4y_{n-1} + y_{n-2}}{2h}
$$

Gear uses the stored values directly, without carrying forward a separate
slope. Its extra numerical damping can reduce the alternating high and
low samples sometimes seen with trapezoidal integration.

**Why would a discharging capacitor change sign?** Start the same 1 µF
capacitor at 5 V and discharge it through 1 kΩ to ground. The exact
voltage $5e^{-t/RC}$ stays positive. For this hand calculation, deliberately
make each step four time constants long, so $r = h/(RC) = 4$.

| Method | Update for this discharge | First values after 5 V |
| --- | --- | --- |
| Trapezoidal | $v_n = (2-r)v_{n-1}/(2+r)$ | −1.67 V, then +0.56 V |
| Gear | Start with $v_1 = v_0/(1+r)$, then use $v_n = (4v_{n-1} - v_{n-2})/(3+2r)$ | 1.00 V, then −0.09 V |

![With fixed 4 ms steps the trapezoidal voltage changes sign at every sample. Gear starts with a backward Euler step to 1 V and then dips slightly below zero. The exact voltage decays toward zero from above.](../figures/integration-discharge-plot.svg)

The trapezoidal multiplier is **−1/3**, so each sample has the opposite
sign from the previous one. Gear starts with backward Euler to get
enough history for order two. Its smaller undershoot still shows that
the step is too large. For this circuit, try $h = 1$ ms in the formulas
and check the signs again. These examples hold the step size fixed to
isolate the formulas from the simulator's timestep controls.

**Part 4 of 5** · [Overview](transient-integration-methods.md#guide-chapters) · [Previous — Circuit matrix](transient-matrix.md) · [Next — Component implementation](transient-components.md)
