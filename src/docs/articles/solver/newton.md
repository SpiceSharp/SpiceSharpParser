# Convergence System

[Solver guide](../spicesharp-architecture.md) · [All chapters](../spicesharp-architecture.md#chapters) · Chapter 6 of 16

What happens when a device's current depends on voltage through a curve?
Work through [one small calculation](#a-tiny-newton-example), then compare
[the stopping checks](#when-newton-actually-stops) and
[common causes of failure](#why-newton-can-fail).

**Try [Lab 6](labs/solver-lab-06-pnjlim-convergence-junior-guide.md)**
Compare a raw diode voltage update with a limited update. Check that the final load
current still agrees with Ohm’s law.

One matrix solve gives the mathematical solution to a linear circuit.
With a nonlinear device, the first solve gives an improved guess.
**Convergence** means the guesses and device responses agree closely
enough to pass the solver's checks.

SpiceSharp uses this Newton loop.

```text
guess x0

repeat:
  linearize nonlinear devices around current guess
  load Jacobian matrix and RHS
  solve for a new x
  update device states
  test convergence
until converged or iteration limit is reached
```

The important point is that the matrix is not the original nonlinear equation. It is a
linear approximation that is valid near the current guess. Every nonlinear device must
cooperate by loading a good local Jacobian and by reporting whether it is converged.

Plain English:

```text
nonlinear device says:
  "near the current guess, behave like this simpler linear device"

solver says:
  "with those simpler devices, here is the next guess"
```

## Newton Iteration In Detail

Newton iteration is the bridge between nonlinear circuit equations and the linear
matrix solver. The sparse solver can solve this kind of problem:

$$
Yx = \text{rhs}
$$

But a nonlinear circuit is not naturally in that shape. A diode, BJT, MOSFET,
JFET, nonlinear behavioral source, or nonlinear passive may say:

$$
\text{current} = \text{nonlinear function of voltage/current}
$$

So the real problem is closer to:

$$
F(x) = 0
$$

where:

| Symbol | Meaning in a circuit |
|--------|----------------------|
| `x` | Unknown vector: node voltages plus branch currents. |
| `F(x)` | Equation error, also called residual. |
| `F(x) = 0` | KCL, voltage constraints, and model equations are all satisfied. |

The residual is "how wrong the circuit equations are at the current guess." If
KCL at a node says currents should sum to zero, but the current guess leaves
`1 mA` unbalanced, that `1 mA` is part of the residual.

Classic Newton writes one iteration like this:

$$
J(x_k)\Delta x = -F(x_k)
$$

$$
x_{k+1} = x_k + \Delta x
$$

where:

| Term | Meaning |
|------|---------|
| `x_k` | Current guess. |
| `F(x_k)` | Residual at the current guess. |
| `J(x_k)` | Jacobian matrix, the local derivative of `F` with respect to `x`. |
| `Delta x` | Correction that should improve the guess. |
| `x_{k+1}` | Next guess. |

Plain English:

```text
look at how wrong the current guess is
look at local slopes near that guess
solve for a correction
move the guess
repeat
```

SPICE-style MNA usually hides the explicit `Delta x` from you. Instead of
showing:

$$
J\Delta x = -\text{residual}
$$

devices stamp an equivalent linearized system:

$$
Yx_{\text{new}} = \text{rhs}
$$

Both views describe the same Newton idea. The delta view says "find the change."
The stamped MNA view says "find the next circuit state directly."

The device behavior is responsible for turning its nonlinear law into a local
linear stamp. At each Newton iteration, a nonlinear behavior typically does
this:

```text
read present guess from the simulation state
evaluate device current, charge, flux, or control expression
evaluate local derivatives
stamp derivatives into the matrix
stamp correction terms into the RHS
let the solver compute a new x
update cached device state
check whether the change is small enough
```

The most important derivative is "how much does this device current change if a
solver unknown changes?" For a one-port diode, that derivative is `dI/dV`. For a
MOSFET, there are many partial derivatives, such as drain current with respect
to gate voltage, drain voltage, source voltage, and bulk voltage.

### A Tiny Newton Example

Try Newton's method by hand on one equation. The plots below follow
this calculation independently of SpiceSharp's circuit solver.

$$
f(v) = v^2 - 2 = 0
$$

Starting from a positive guess, we want the positive root.

$$
v = \sqrt{2} \approx 1.4142
$$

Newton uses the derivative:

$$
f'(v) = 2v
$$

Start with:

$$
v_0 = 1
$$

At the first guess:

$$
\begin{aligned}
f(v_0) &= 1^2 - 2 = -1 \\
f'(v_0) &= 2
\end{aligned}
$$

The correction is:

$$
\Delta v = -\frac{f(v_0)}{f'(v_0)}
          = -\frac{-1}{2}
          = 0.5
$$

Add the correction to the starting guess.

$$
v_1 = 1 + 0.5 = 1.5
$$

![The tangent through (1, −1) reaches zero at 1.5. The curve reaches zero near 1.414 and has value 0.25 at 1.5.](../../figures/newton-step-plot.svg)

Follow the tangent to the horizontal axis, then move up to the curve
at the same value of $v$. The gap of 0.25 is the **residual** at the
new guess. Use it to compute the second correction.

$$
\begin{aligned}
f(1.5) &= 1.5^2 - 2 = 0.25 \\
f'(1.5) &= 3 \\
\Delta v &= -0.25 / 3 \approx -0.08333 \\
v_2 &= 17/12 \approx 1.41667
\end{aligned}
$$

Keep the full value of $v_2$ for the third update. Round only the
displayed numbers.

$$
\begin{aligned}
f(v_2) &= 1/144 \approx 0.00694 \\
f'(v_2) &= 17/6 \approx 2.83333 \\
\Delta v &\approx -0.00245 \\
v_3 &= 577/408 \approx 1.41422
\end{aligned}
$$

Is that close enough? Suppose we want $|f(v)|$ below $10^{-6}$.
The third update leaves about $6.01 \times 10^{-6}$. One more update
reduces it to about $4.51 \times 10^{-12}$.

![The absolute residual drops from 1 to 0.25, 0.00694, then about six millionths. The fourth update brings it below the example target of one millionth.](../../figures/newton-residual-plot.svg)

The vertical axis shows the base-10 logarithm. Each grid interval down
means a thousandfold decrease. The labels beside the dots give the
absolute residual itself. The target here is illustrative. A circuit
solver [checks voltages, currents and device behavior](#what-counts-as-converged)
across many equations.

### Newton In MNA Terms

For a circuit, the unknown vector might be:

$$
x =
\begin{bmatrix}
V(\text{in}) \\
V(\text{out}) \\
I(\text{V1})
\end{bmatrix}
$$

A nonlinear residual might include:

```text
KCL error at node in
KCL error at node out
voltage-source constraint error for V1
```

At Newton iteration `k`, SpiceSharp asks each behavior to load the local matrix
for the present guess `x_k`.

Linear devices load the same values every time:

| Device | Why the stamp is fixed during Newton |
|--------|--------------------------------------|
| Resistor | `i = g*v` already is linear. |
| Independent DC current source | RHS value is known. |
| Independent DC voltage source | Constraint value is known. |

Nonlinear devices load values that depend on the current guess:

| Device | What changes during Newton |
|--------|----------------------------|
| Diode | `gd`, equivalent current, junction terms. |
| BJT | Junction slopes, controlled-current slopes, RHS corrections. |
| MOSFET | `gm`, `gds`, body effect, junction slopes, charge terms. |
| Behavioral source | Expression value and derivatives. |
| Nonlinear `Q=` or `Flux=` device | Local derivative such as `dQ/dV` or `dPhi/dI`. |

This is why a Newton iteration reloads the matrix. The topology may be the same,
but the numeric coefficients are different because the nonlinear devices are
being re-approximated around a new guess.

### Why The RHS Correction Exists

The RHS correction is the part that often feels mysterious. It exists because a
slope alone is not enough.

Suppose a nonlinear current is:

$$
i = f(v)
$$

At guess `v_k`, the tangent line is:

$$
i \approx f(v_k) + f'(v_k)(v - v_k)
$$

Rearrange:

$$
i \approx f'(v_k)v + \left(f(v_k) - f'(v_k)v_k\right)
$$

The first term is matrix-friendly:

```text
f'(v_k) * v
```

The second term is the correction:

```text
f(v_k) - f'(v_k) * v_k
```

Without that correction, the straight line would have the right slope but would
not pass through the actual nonlinear curve at the current guess. Newton needs
the tangent line, not just a line with the same slope.

For a diode:

$$
i_d \approx g_d v_d + i_{\text{eq}}
$$

where:

$$
i_{\text{eq}} = i_d(v_{d,k}) - g_d v_{d,k}
$$

Depending on the current direction convention, that equivalent current appears
with opposite signs in the two terminal RHS entries.

### One Newton Iteration As A Conversation

The loop can be read as a conversation between device behaviors and the solver:

```text
simulation state:
  current guess is x_k

resistor:
  my slope is constant, I stamp the same conductance again

diode:
  at this voltage guess, my current is id and my slope is gd
  I stamp gd into Y and ieq into rhs

MOSFET:
  at this terminal-voltage guess, my gm/gds/body slopes are these values
  I stamp the local Jacobian and correction currents

solver:
  I solve the linear system and produce x_{k+1}

devices:
  I update my cached voltage/current values
  I compare old and new values against tolerances
```

If every nonlinear behavior says the change is small enough, Newton converged.
If any behavior says "not yet", the simulator reloads and solves again.

### What Counts As Converged

SpiceSharp uses tolerances to decide whether another update would change
the result enough to matter. Exact equality between successive
floating-point values is unnecessary.

A practical convergence test asks questions like:

```text
did node voltages stop moving by a meaningful amount?
did branch currents stop moving by a meaningful amount?
are nonlinear device currents consistent with the latest voltages?
are residual errors small enough for the configured tolerances?
```

The important tolerance idea is:

```text
allowed error = absolute part + relative part
```

The absolute part protects values near zero. The relative part scales with large
signals. SpiceSharpParser maps common options such as `ABSTOL`, `RELTOL`, and
iteration limits into SpiceSharp simulation parameters.

### When Newton Actually Stops

Newton stops when the latest linear solve no longer meaningfully changes the
nonlinear circuit. In plain terms, the simulator has asked:

```text
if I rebuild every nonlinear device around this new answer,
will the answer change enough to matter?
```

If the answer is "no" for every nonlinear behavior, Newton is converged. If any
nonlinear behavior says "not yet", SpiceSharp reloads the matrix with updated
local slopes and equivalent RHS terms, solves again, and checks again.

For a diode, the real equation is nonlinear:

```text
i = I(v)
```

At Newton guess `v_k`, the diode loads:

```text
gd  = dI/dV at v_k
ieq = I(v_k) - gd*v_k
i ~= gd*v + ieq
```

After the matrix solve, the diode sees a new voltage. The next convergence check
conceptually asks:

```text
did the diode voltage stop moving enough?
does the diode current implied by the real curve match closely enough?
is the remaining mismatch small compared with absolute and relative tolerances?
```

If not, the new voltage becomes the next guess. The diode recomputes `gd` and
`ieq`, and the simulator tries another Newton iteration.

For a nonlinear `Q=` capacitor in `.TRAN`, the same idea applies, but the local
equation also includes integration history:

```text
Q = Q(V)
i = dQ/dt
```

During one candidate timestep, accepted history is fixed. Newton only changes
the candidate voltage/current guess. Each iteration therefore recomputes:

```text
Q(V_guess)
dQ/dV at V_guess
matrix Jacobian contribution
RHS history/linearization correction
```

Newton stops when changing the candidate voltage no longer meaningfully changes
those local contributions and the global MNA equations balance within tolerance.
The accepted history still is not updated yet.

This is the important `.TRAN` split:

```text
Newton convergence:
  did the nonlinear algebraic equations balance at this candidate time?

timestep acceptance:
  was the jump from the previous accepted time accurate enough?
```

So this sequence is possible and normal:

```text
Newton converged
local truncation error is too high
reject timestep
keep old accepted charge/flux history
retry with a smaller timestep
```

That error is not a Newton error. It means the solved candidate point may be
internally consistent, but the integration method does not trust the time jump
from the previous accepted point to this one.

One useful mental shortcut:

```text
Newton stops when another local linearization would not meaningfully change the answer.
```

### Newton In `.OP`, `.DC`, And `.TRAN`

Newton appears in several analysis loops.

For `.OP`:

```text
choose initial guess
run Newton until the DC operating point converges
export final steady-state values
```

For `.DC`:

```text
for each sweep point:
  set source or parameter value
  often reuse previous sweep solution as the next initial guess
  run Newton
  export sweep value
```

For `.TRAN`:

```text
for each candidate timestep:
  build companion models from accepted history
  run Newton at this candidate time
  if Newton fails, reject or reduce the step
  if Newton converges, test timestep accuracy
  if timestep is accepted, commit history
```

This is why "Newton converged" is not the same thing as "the transient step was
accepted." Newton only proves that the algebraic equations were solved at that
candidate time. The timestep can still be rejected later if integration error is
too high.

### Why Newton Can Fail

Newton works best when the local tangent points toward the real solution. It can
struggle when that local tangent is a poor guide.

Common causes:

| Cause | Why it hurts Newton |
|-------|---------------------|
| Floating node | Matrix has no solid equation for that voltage. |
| Ideal voltage-source loop | Conflicting constraints can make the matrix singular. |
| Ideal current-source cutset | KCL can become impossible or ill-conditioned. |
| Very steep diode or switch transition | Tiny voltage changes create huge slope changes. |
| Discontinuous behavioral expression | No useful derivative exists at the jump. |
| Bad initial guess | First tangent points far away from the real solution. |
| Extreme component ratios | Matrix becomes badly conditioned. |

The usual fixes match those causes:

```text
add a leakage path for floating nodes
avoid impossible ideal source networks
smooth behavioral expressions
use realistic Ron/Roff values
provide .NODESET or initial conditions
relax tolerances only when the requested accuracy allows it
increase iteration limits only after the model is physically reasonable
```

Iteration limits such as `ITL1` and `ITL2` prevent an endless loop. If
the limit is hit, the key question is not only "can I allow more iterations?"
It is also "why are the local linear approximations not settling?"

---

[← Behavior Architecture](behaviors.md) · [All chapters](../spicesharp-architecture.md#chapters) · [→ Linearizing Nonlinear Devices](linearization.md)
