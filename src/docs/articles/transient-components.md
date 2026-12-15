# Implementing capacitor and inductor integration

**Part 5 of 5** · [Overview](transient-integration-methods.md#guide-chapters) · [Previous — Integration history](transient-history.md)

Trace a capacitor's charge or an inductor's flux through one solver step.
The [numerical examples](#tiny-numerical-examples) show the entries a device adds to the circuit matrix
and its right-hand side (RHS). The same approach works for
[nonlinear charge and flux](nonlinear-passives.md).

## Built-In Capacitor And Inductor Integration

The built-in SpiceSharp capacitor and inductor are the simplest useful examples
of transient integration. They show the same pattern that more complex devices
use: compute a stored quantity, ask the active integration method for the time
derivative, then stamp matrix and RHS contributions.

### First Mental Model

SPICE solves algebraic systems. It is comfortable with equations like:

$$
Yx = \text{rhs}
$$

Capacitors and inductors are not purely algebraic. They contain derivatives:

$$
\begin{aligned}
\text{capacitor:}\quad i &= C\frac{dv}{dt} \\
\text{inductor:}\quad v &= L\frac{di}{dt}
\end{aligned}
$$

Numerical integration is the trick that turns those derivative equations into
algebraic equations for one timestep.

The capacitor path is:

```text
voltage now -> charge now -> derivative of charge -> current now
v           -> q = C*v    -> dq/dt                -> i
```

The inductor path is:

```text
current now -> flux now  -> derivative of flux -> voltage now
i           -> Phi = L*i -> dPhi/dt            -> v
```

That is the most important mirror:

```text
capacitor remembers voltage history as charge
inductor remembers current history as flux
```

### Detailed Walkthrough: Derivative To Matrix Terms

Backward Euler is the simplest example because it uses one previous accepted
point. Other methods use different coefficients and more history, but they
still make the same split:

```text
current unknown part -> matrix/Jacobian
accepted history     -> RHS/history source
```

For a capacitor:

$$
\begin{aligned}
q &= Cv \\
i &= \frac{dq}{dt}
\end{aligned}
$$

At timestep `n`, backward Euler estimates:

$$
i_n \approx \frac{q_n - q_{n-1}}{h}
$$

Substitute $q = Cv$ and rearrange:

$$
i_n \approx \frac{C}{h}v_n - \frac{C}{h}v_{n-1}
$$

Read this equation like the engine reads it:

| Piece | Engine meaning |
|-------|----------------|
| `v_n` | Unknown capacitor voltage for the current candidate timestep. |
| `(C/h) * v_n` | Matrix/Jacobian contribution, like a conductance. |
| `v_{n-1}` | Previous accepted voltage, already known. |
| `-(C/h) * v_{n-1}` | RHS/history current contribution. |

For an inductor:

$$
\begin{aligned}
\Phi &= Li \\
v &= \frac{d\Phi}{dt}
\end{aligned}
$$

At timestep `n`, backward Euler estimates:

$$
v_n \approx \frac{\Phi_n - \Phi_{n-1}}{h}
$$

Substitute $\Phi = Li$ and rearrange:

$$
v_n \approx \frac{L}{h}i_n - \frac{L}{h}i_{n-1}
$$

Read this equation like the engine reads it:

| Piece | Engine meaning |
|-------|----------------|
| `i_n = I(L)` | Unknown branch current for the current candidate timestep. |
| `(L/h) * i_n` | Branch-row matrix coefficient, like a resistance. |
| `i_{n-1}` | Previous accepted branch current, already known. |
| `-(L/h) * i_{n-1}` | RHS/history voltage contribution. |

The inductor also needs node-voltage terms because its branch equation relates
terminal voltage to branch current:

$$
V(p) - V(n) \approx \frac{L}{h}I(L) - \frac{L}{h}i_{n-1}
$$

### Tiny Numerical Examples

These examples use backward Euler because it has the smallest amount of
history. They are not special SpiceSharp syntax; they are the arithmetic that
happens behind a normal `C` or `L` element during one candidate timestep.

Capacitor example:

$$
\begin{aligned}
C &= 1\,\mu\text{F} \\
h &= 1\,\text{ms} \\
v_{n-1} &= 2\,\text{V} \\
v_n &= \text{current unknown capacitor voltage}
\end{aligned}
$$

Backward Euler gives:

$$
i_n = \frac{C}{h}v_n - \frac{C}{h}v_{n-1}
$$

Compute the coefficient:

$$
\frac{C}{h} =
\frac{1\times10^{-6}}{1\times10^{-3}}
= 0.001\,\text{S}
$$

So the capacitor current equation for this candidate timestep is:

$$
\begin{aligned}
i_n &= 0.001v_n - 0.001\cdot2 \\
    &= 0.001v_n - 0.002\,\text{A}
\end{aligned}
$$

Read it as a stamp:

| Part | Meaning |
|------|---------|
| `0.001 * v[n]` | Matrix coefficient, equivalent to a 1 mS conductance. |
| `-0.002 A` | History current from the previous accepted 2 V. |

If Newton eventually solves this timestep with:

$$
v_n = 2.5\,\text{V}
$$

then:

$$
\begin{aligned}
i_n &= 0.001\cdot2.5 - 0.002 \\
    &= 0.0005\,\text{A}
\end{aligned}
$$

Inductor example:

$$
\begin{aligned}
L &= 10\,\text{mH} \\
h &= 1\,\text{ms} \\
i_{n-1} &= 0.2\,\text{A} \\
i_n &= I(L)
\end{aligned}
$$

Backward Euler gives:

$$
v_n = \frac{L}{h}i_n - \frac{L}{h}i_{n-1}
$$

Compute the coefficient:

$$
\frac{L}{h} =
\frac{10\times10^{-3}}{1\times10^{-3}}
= 10\,\Omega
$$

So the branch relation for this candidate timestep is:

$$
\begin{aligned}
V(p) - V(n) &= 10I(L) - 10\cdot0.2 \\
            &= 10I(L) - 2\,\text{V}
\end{aligned}
$$

Read it as a stamp:

| Part | Meaning |
|------|---------|
| `V(p) - V(n)` | Current node-voltage unknowns in the branch row. |
| `10 * I(L)` | Matrix coefficient for the inductor branch-current unknown. |
| `-2 V` | History voltage term from the previous accepted 0.2 A. |

If Newton eventually solves this timestep with:

$$
I(L) = 0.25\,\text{A}
$$

then:

$$
\begin{aligned}
V(p) - V(n) &= 10\cdot0.25 - 2 \\
            &= 0.5\,\text{V}
\end{aligned}
$$

### Built-In Capacitor Behavior Stack

For a normal `C` element, SpiceSharp 3.2.3 uses these behavior classes:

| Behavior | Used in | What it does |
|----------|---------|--------------|
| `Capacitors.Temperature` | setup/temperature | Computes the effective capacitance used by other behaviors. |
| `Capacitors.Frequency` | `.AC` | Stamps `Y = sC` into the complex matrix. |
| `Capacitors.Time` | `.TRAN`, bias load | Stores charge in `IDerivative _qcap` and stamps the transient companion model. |

There is no separate public `Capacitors.Biasing` class in this SpiceSharp
version. `Capacitors.Time` implements both `ITimeBehavior` and
`IBiasingBehavior`, so it can behave like an open circuit during DC
initialization and like a companion model during transient timesteps.

Conceptually, `InitializeStates` seeds `_qcap` before the time loop:

```text
if UIC and IC= was given:
  v_initial = device IC
else:
  v_initial = operating-point voltage

_qcap.Value = C * v_initial
```

At each candidate timestep, `Load` behaves like:

```text
v = V(p) - V(n)
q = C * v

_qcap.Value = q
_qcap.Derive()
info = _qcap.GetContributions(C, v)

stamp info.Jacobian into Y[p,p], Y[p,n], Y[n,p], Y[n,n]
stamp info.Rhs into rhs[p] and rhs[n] with opposite signs
```

`info.Jacobian` is the companion conductance-like term. `info.Rhs` is the
history current term. The active integration method decides their exact values.

### Built-In Inductor Behavior Stack

For a normal `L` element, SpiceSharp 3.2.3 uses these behavior classes:

| Behavior | Used in | What it does |
|----------|---------|--------------|
| `Inductors.Temperature` | setup/temperature | Computes the effective inductance. |
| `Inductors.Biasing` | `.OP`, `.DC`, `.TRAN` bias load | Creates the branch-current unknown and ideal branch constraint. |
| `Inductors.Frequency` | `.AC` | Stamps `V = sL I` into the complex branch equation. |
| `Inductors.Time` | `.TRAN` | Stores flux in `IDerivative _flux` and stamps the transient branch companion. |

Unlike a capacitor, an inductor's natural dynamic unknown is current. MNA adds a
branch-current unknown `b = I(L)` and a branch equation. The node rows use `b`
in KCL, and the branch row enforces the voltage/current relation.

Conceptually, `InitializeStates` seeds `_flux` before the time loop:

```text
if UIC and IC= was given:
  i_initial = device IC
else:
  i_initial = operating-point branch current

_flux.Value = L * i_initial
```

At each candidate timestep, `Load` behaves like:

```text
i = I(L)
Phi = L * i

allow UpdateFlux handlers to adjust Phi
_flux.Value = Phi
_flux.Derive()
info = _flux.GetContributions(L, i)

stamp node/branch KCL terms for the branch current
stamp info.Jacobian into the branch row
stamp info.Rhs into the branch RHS
```

`UpdateFlux` exists so mutual inductance can contribute coupling flux before the
time-domain branch equation is loaded.

### Capacitor And Inductor Compared

| Topic | Capacitor | Inductor |
|-------|-----------|----------|
| Stored state | Charge $q = Cv$ | Flux $\Phi = Li$ |
| Time derivative | `dq/dt` is current | `dPhi/dt` is voltage |
| Solver unknown it naturally uses | Node voltage | Branch current |
| DC behavior | Open circuit | Short branch constraint |
| AC behavior | `I = sC V` | `V = sL I` |
| Transient companion | Conductance plus history current | Branch coefficient plus history RHS |
| Integration object | `IDerivative _qcap` | `IDerivative _flux` |

This is why capacitor examples focus on node voltage history, while inductor
examples focus on branch current history.

## Custom Charge And Flux Components

The same integration pattern appears in SpiceSharpParser custom nonlinear
passives.

For `Q=` capacitors, the component evaluates:

```text
voltage V
charge Q(V)
local derivative dQ/dV
time derivative dQ/dt from integration history
```

The local derivative `dQ/dV` becomes incremental capacitance in the Jacobian.
The time derivative `dQ/dt` is capacitor current.

For `Flux=` inductors, the component evaluates:

```text
branch current I
flux Phi(I)
local derivative dPhi/dI
time derivative dPhi/dt from integration history
```

The local derivative `dPhi/dI` becomes incremental inductance in the branch
Jacobian. The time derivative `dPhi/dt` is inductor voltage.

The implementation pattern is the same as the built-in devices:

```csharp
state.Value = storedQuantity;
state.Derive();
JacobianInfo info = state.GetContributions(localDerivative, currentUnknown);
```

**Part 5 of 5** · [Overview](transient-integration-methods.md#guide-chapters) · [Previous — Integration history](transient-history.md)
