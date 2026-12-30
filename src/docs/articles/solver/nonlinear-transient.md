# Nonlinear Devices With Integration History

[Solver guide](../spicesharp-architecture.md) · [All chapters](../spicesharp-architecture.md#chapters) · Chapter 10 of 16

Take a capacitor whose charge depends on voltage through a curve.
The [worked example](#worked-example-nonlinear-q-capacitor-in-tran)
shows how [Newton iteration](newton.md) and [transient integration](transient.md)
use the slope of that curve and the previous charge together.

**Try [Lab 10](labs/solver-lab-10-charge-flux-conservation-junior-guide.md)**
Integrate the source current over one cycle and compare the resulting charge change with
the measured voltage drift.

The [ideal diode](../ideal-diode.md) is nonlinear and memoryless. Newton
needs a local slope `dI/dV` for its current law. A semiconductor diode
model can also have junction charge and need integration history.

Some devices are dynamic but linear. A normal capacitor has `q = C*v`, so it
needs integration history, but its local slope `dq/dv = C` is constant.

The interesting case is a device that is both nonlinear and dynamic. Examples
include semiconductor junction charges, a nonlinear `Q=` capacitor, or a
nonlinear `Flux=` inductor. These devices need two mechanisms at the same time:

| Mechanism | What it uses | What it answers |
|-----------|--------------|-----------------|
| Newton linearization | Current voltage/current guess and local derivatives. | How should this nonlinear equation be approximated for this iteration? |
| Integration method | Current candidate value, timestep, and accepted history. | How should this stored quantity change over time? |

For a nonlinear charge-defined capacitor:

$$
Q = Q(V)
$$

and:

$$
i = \frac{dQ}{dt}
$$

At each Newton iteration for a candidate timestep, the behavior reads the latest
voltage guess and computes:

```text
present stored quantity: Q(V_guess)
local Newton slope:      dQ/dV at V_guess
time derivative:         dQ/dt from integration history
```

In code, the custom nonlinear capacitor pattern is:

```csharp
double voltage = Voltage;
double charge = EvaluateCharge(voltage);
double capacitance = EvaluateChargeDerivative(voltage);

_chargeState.Value = charge;
_chargeState.Derive();
JacobianInfo info = _chargeState.GetContributions(capacitance, voltage);
```

Each line has a different job:

| Line | Meaning |
|------|---------|
| `EvaluateCharge(voltage)` | Evaluate the stored quantity at the current Newton guess. |
| `EvaluateChargeDerivative(voltage)` | Compute the local slope `dQ/dV` for the Newton Jacobian. |
| `_chargeState.Derive()` | Ask the active integration method to compute `dQ/dt` from candidate value plus history. |
| `GetContributions(capacitance, voltage)` | Combine the local slope and integration history into matrix/RHS contributions. |

The integration method owns the time-history part. The nonlinear behavior owns
the local derivative part. `GetContributions(...)` is where those two meet.

Conceptually, the integration method creates a shape like:

$$
\frac{dQ}{dt} \approx a_0 Q_n + \text{history}
$$

Newton then linearizes the nonlinear stored quantity around the current guess:

$$
Q(V) \approx Q(V_k) + \frac{dQ}{dV}\bigg|_k (V - V_k)
$$

So the matrix coefficient is based on:

```text
integration coefficient * local derivative
```

For a nonlinear capacitor, that means:

```text
Jacobian contribution ~ a0 * dQ/dV
RHS contribution      ~ accepted history plus linearization correction
```

## Worked Example: Nonlinear `Q=` Capacitor In `.TRAN`

Take this LTspice-style charge-defined capacitor:

```spice
C1 out 0 Q=1u*x + 100n*x*x
```

For a capacitor, `x` is the terminal voltage. In this example:

```text
x = V(out, 0)
```

The component defines stored charge, not capacitance:

$$
Q(V) = 1u \cdot V + 100n \cdot V^2
$$

The incremental capacitance is the local slope of the charge curve:

$$
C_{\text{inc}} = \frac{dQ}{dV}
$$

The transient current is the time derivative of charge:

$$
i = \frac{dQ}{dt}
$$

With backward Euler, the current at candidate timestep `n` has the shape:

```text
i_n ~= (Q(V_n) - Q_prev) / h
```

`Q_prev` is known because it comes from the last accepted timestep. `V_n` is not
known yet, so Newton linearizes the charge expression around the current voltage
guess `V_k`:

```text
Q(V_n) ~= Q(V_k) + Cinc_k * (V_n - V_k)
```

Substitute that into the backward-Euler current equation:

$$
i_n \approx
\frac{C_{\text{inc},k}}{h}V_n +
\frac{Q(V_k) - C_{\text{inc},k}V_k - Q_{\text{prev}}}{h}
$$

Read it in companion-model form:

```text
iC ~= J * Vcap + Ieq
Vcap = V(p) - V(n)
```

where, for backward Euler:

```text
J   = Cinc_k / h
Ieq = (Q(V_k) - Cinc_k*V_k - Q_prev) / h
```

`J` is the local slope stamped into the MNA matrix. `Ieq` is the known
history-plus-tangent-correction current. It is part of the branch-current
approximation first; then it moves to the solver RHS when the KCL equations are
written in matrix form.

For a capacitor from `p` to `n`, the matrix part is the same four-entry pattern
as a conductance:

```text
Y[p,p] += J
Y[p,n] -= J
Y[n,p] -= J
Y[n,n] += J
```

The RHS part is equal and opposite:

```text
rhs[p] -= Ieq
rhs[n] += Ieq
```

Those signs come from KCL. The branch current is positive from `p` to `n`, so it
leaves the positive node and enters the negative node:

```text
C+ row: +J*V(p) - J*V(n) = -Ieq
C- row: -J*V(p) + J*V(n) = +Ieq
```

The exact sign depends on the device's branch-current convention. The split is
stable:

```text
current unknown sensitivity -> matrix/Jacobian
accepted history/tangent correction -> RHS
```

Use one candidate Newton iteration to see the numbers:

```text
Q(V)   = 1u*V + 100n*V^2
h      = 1ms
V_prev = 2V
V_k    = 3V
```

Compute the accepted history charge:

```text
Q_prev = 1u*2 + 100n*2^2 = 2.4uC
```

Compute the current-guess charge and slope:

```text
Q(V_k) = 1u*3 + 100n*3^2 = 3.9uC
Cinc_k = 1u + 200n*3 = 1.6uF
```

The matrix coefficient is:

```text
J = Cinc_k / h = 1.6uF / 1ms = 1.6mS
```

The correction term is:

```text
Ieq =
  (Q(V_k) - Cinc_k*V_k - Q_prev) / h
  = (3.9uC - 1.6uF*3V - 2.4uC) / 1ms
  = -3.3mA
```

So, for this Newton iteration only, the capacitor branch current is approximated
as:

```text
iC ~= 1.6mS * Vcap - 3.3mA
```

Check the line at the **3 V guess**. It gives $1.6 \times 3 - 3.3 = 1.5$ mA.
The charge calculation gives the same current because the capacitor
gained 1.5 µC in 1 ms. The line also has the same slope as the curve at
that voltage.

![For one backward Euler step the nonlinear current curve and its Newton tangent meet at 3 V and 1.5 mA. The tangent intercept is −3.3 mA. The lower panel shows their difference growing on either side of 3 V.](../../figures/integration-tangent-plot.svg)

The plot evaluates both formulas at a range of trial voltages while
holding the previous charge at 2.4 µC. At 4 V the model gives 3.2 mA
and the tangent gives 3.1 mA. That 0.1 mA gap explains why a change
in the voltage guess calls for a new tangent.

If the matrix solve changes `V(out)`, the next Newton iteration evaluates
`EvaluateCharge(...)` and `EvaluateChargeDerivative(...)` at the new voltage
guess, calls `_chargeState.Derive()` again, and asks `GetContributions(...)` for
new matrix/RHS numbers. If the candidate timestep is later rejected, those
candidate charge values are discarded instead of becoming accepted history.

## Compare With A Diode

A basic diode is nonlinear but algebraic:

```text
i = I(V)
```

Newton handles that by computing the local slope `dI/dV` and an equivalent
current source at the current diode-voltage guess. There is no accepted charge
history in the basic diode current equation.

A nonlinear `Q=` capacitor is nonlinear and dynamic:

```text
Q = Q(V)
i = dQ/dt
```

So it needs both:

| Device idea | Newton part | Integration-history part |
|-------------|-------------|--------------------------|
| Basic diode current | `dI/dV` and equivalent current. | None for the basic algebraic current. |
| Nonlinear `Q=` capacitor | `dQ/dV` and linearization correction. | Previous accepted charge and timestep coefficient. |
| Semiconductor junction charge | Local charge/capacitance derivatives. | Accepted charge history and timestep control. |

This is why a diode is often the clearest first nonlinear device, while a
charge-defined capacitor is the better example for seeing Newton and transient
integration cooperate.

For a nonlinear flux-defined inductor, the mirror image is:

```csharp
double current = Current;
double flux = EvaluateFlux(current);
double inductance = EvaluateFluxDerivative(current);

_fluxState.Value = flux;
_fluxState.Derive();
JacobianInfo info = _fluxState.GetContributions(inductance, current);
```

Here the stored quantity is flux:

$$
\Phi = \Phi(I)
$$

and the local slope is:

$$
\frac{d\Phi}{dI}
$$

The integration method turns `dPhi/dt` into an inductor voltage contribution, and
the local slope tells Newton how that voltage contribution changes when the
branch-current guess changes.

During a candidate timestep, accepted history is still the last trusted history.
Newton iterations may update the candidate charge or flux values many times, but
those values do not become history until the timestep is accepted:

```text
accepted history:
  fixed while solving candidate time

current Newton guess:
  changes each iteration

local derivative:
  recomputed from the current guess

history commit:
  happens only after the timestep is accepted
```

This is the main relationship:

```text
nonlinear device:
  supplies present stored value and local slope

integration method:
  supplies timestep coefficient and accepted-history terms

Newton matrix:
  receives their combined Jacobian and RHS contribution
```

This explains the phrase "many nonlinear solves over accepted/rejected timesteps":

```text
many timesteps
  each timestep may need many Newton iterations
  each timestep may be accepted or rejected
```

---

[← Transient Integration Details](transient.md) · [All chapters](../spicesharp-architecture.md#chapters) · [→ Choosing and Accepting Timesteps](timesteps.md)
