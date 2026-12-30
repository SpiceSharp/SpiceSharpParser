# Inductor and Coupling Stamps

[Solver guide](../spicesharp-architecture.md) · [All chapters](../spicesharp-architecture.md#chapters) · Chapter 14 of 16

An [inductor](../inductor.md) adds a current unknown to the circuit.
Start with [one winding](#l-inductor), then see how [mutual inductance](#k-mutual-inductance)
links the equations for two windings. The [stamp notation](stamps.md#stamp-notation)
explains the matrix indices and signs.

**Try [Lab 2](labs/solver-lab-02-voltage-branch-mna-junior-guide.md)**
Compare the two voltages on either side of L1 at DC. Use the series resistors to recover
the current through that winding.

## L: Inductor

An inductor has:

$$
v = L\frac{di}{dt}
$$

MNA usually gives the inductor a branch-current unknown `b = I(L)`.

Unknowns: one branch current, `b = I(L)`.

Plain-language model:

```text
branch current -> stored flux -> inductor voltage
i              -> Phi = L*i   -> v = dPhi/dt
```

This is the dual of the capacitor. A capacitor naturally follows terminal
voltage. An inductor naturally follows branch current. That is why SpiceSharp
adds an extra current unknown for an inductor instead of stamping it as only a
node conductance.

During transient analysis, SpiceSharp cannot directly put `dPhi/dt` into the
matrix. The integration method converts it into an algebraic branch equation:

$$
v_n \approx r_{\text{eq}}i_n + v_{\text{history}}
$$

So an inductor in `.TRAN` is easiest to imagine as:

```text
branch-current unknown + branch equation + remembered-history voltage term
```

The remembered quantity is flux. The branch current is solved by MNA, the flux
is $\Phi = Li$, and the integration method computes voltage from the flux
history.

The same backward-Euler rearrangement explains the inductor stamp. Suppose the
solver is trying candidate timestep `n`, and the previous accepted branch
current is already known:

```text
known history: i[n-1]
unknown now:   i[n] = I(L)
```

Backward Euler says:

$$
v_n \approx \frac{\Phi_n - \Phi_{n-1}}{h}
$$

For a linear inductor:

$$
\Phi_n = L i_n
$$

So:

$$
v_n \approx \frac{L i_n - L i_{n-1}}{h}
$$

Split unknown current from known history:

$$
v_n \approx \frac{L}{h}i_n - \frac{L}{h}i_{n-1}
$$

The branch equation is therefore conceptually:

$$
V(p) - V(n) \approx \frac{L}{h}I(L) - \frac{L}{h}i_{n-1}
$$

Matrix/RHS meaning:

| Term | Why it goes there |
|------|-------------------|
| $V(p)-V(n)$ | Current node voltages, so they are matrix terms in the branch row. |
| $(L/h)I(L)$ | Current branch-current unknown, so it is a matrix coefficient. |
| $-(L/h)i_{n-1}$ | Accepted current history, so it becomes a RHS/history term. |

The exact sign in the RHS depends on the branch-current orientation and how the
equation is moved to the left-hand side, but the split is always the important
idea: current unknown in the matrix, old current history in the RHS.

In SpiceSharp 3.2.3 the built-in inductor behavior stack is:

| Behavior | Interfaces | Main job |
|----------|------------|----------|
| `Inductors.Temperature` | `ITemperatureBehavior` | Computes the effective inductance from parameters and multipliers. |
| `Inductors.Biasing` | `IBiasingBehavior`, `IBranchedBehavior<double>` | Creates and loads the real branch-current equation. |
| `Inductors.Frequency` | `IFrequencyBehavior`, `IBranchedBehavior<Complex>` | Loads the complex AC branch equation. |
| `Inductors.Time` | `ITimeBehavior`, `IBiasingBehavior` | Owns flux history and stamps the transient branch companion. |

The important runtime pieces are:

| Concept | Meaning |
|---------|---------|
| One-port variables | The positive and negative node voltages used to compute $v = V(p)-V(n)$. |
| Branch variable | Extra unknown `b = I(L)` for current through the inductor. |
| `ElementSet` | Cached matrix/RHS locations for node rows and the branch row. |
| `IBranchedBehavior<T>` | Exposes the branch variable to exports and coupled devices. |
| `IDerivative _flux` | Integration state that stores flux linkage and computes $d\Phi/dt$. |
| `UpdateFlux` | Hook used by mutual inductance to modify flux before time stamping. |

For an ordinary linear inductor, the stored quantity is:

$$
\Phi = L i
$$

The time-domain voltage is:

$$
v = \frac{d\Phi}{dt}
$$

Stamp shape in bias / operating point:

```text
ideal short in steady state, represented through branch equations
```

In a DC operating point, an ideal inductor has zero steady-state voltage. That
is the meaning of "inductor is short in DC". The current through that short is
not known in advance, so MNA creates the branch-current unknown `I(L)`.

The biasing behavior creates the branch-current unknown and stamps the ideal
voltage constraint:

$$
V(p) - V(n) = 0
$$

The node rows inject branch current into KCL:

| Location | Add |
|----------|-----|
| `Y[p,b]` | $+1$ |
| `Y[n,b]` | $-1$ |
| `Y[b,p]` | $+1$ |
| `Y[b,n]` | $-1$ |

That is why an inductor does not look like a plain resistor in MNA. Its natural
state variable is current, so the solver adds a current unknown and a branch
equation.

Stamp shape in AC:

$$
V(p) - V(n) = sL I(L)
$$

Stamp:

| Location | Add |
|----------|-----|
| `Y[p,b]` | $+1$ |
| `Y[n,b]` | $-1$ |
| `Y[b,p]` | $+1$ |
| `Y[b,n]` | $-1$ |
| `Y[b,b]` | $-sL$ |

The branch row expresses:

$$
V(p) - V(n) - sLI(L) = 0
$$

The frequency behavior also exposes complex voltage, current, power, and branch
exports. Like the capacitor's AC behavior, it does not use timestep history; the
dynamic effect comes from $s = j\omega$.

Stamp shape in transient:

The integration method builds an inductor companion relation:

$$
v(t) \approx r_{\text{eq}}i(t) + v_{\text{history}}
$$

The branch equation stamps a branch-current column into node KCL, node-voltage terms
into the branch row, an equivalent resistance-like coefficient on `Y[b,b]`, and a
history term into `rhs[b]`. Exact coefficients depend on the integration method.

The time behavior does this conceptually at each candidate timestep:

```text
read current branch current i
compute flux Phi = L * i
raise UpdateFlux so coupling can adjust flux
store Phi in IDerivative
ask integration method to derive dPhi/dt
ask IDerivative for branch Jacobian/RHS contributions
stamp branch equation coefficient and history term
```

`UpdateFlux` is important for mutual inductance. A coupled inductor's flux is not
only its own $\Phi = Li$; it can also include coupling terms from other inductor branch
currents. The hook lets the mutual-inductance behavior modify the flux state
before the inductor commits the time-domain contribution.

Beginner takeaway: an inductor remembers current history. Because its natural unknown is
current, MNA often gives it a branch-current variable.

Capacitor and inductor side by side:

| Topic | Capacitor | Inductor |
|-------|-----------|----------|
| Stored quantity | Charge `q` | Flux linkage `Phi` |
| Natural unknown | Terminal voltage `v` | Branch current `i` |
| Time law | $i = dq/dt$ | $v = d\Phi/dt$ |
| DC bias | Open circuit | Short branch constraint |
| AC form | $I = sCV$ | $V = sLI$ |
| Transient stamp | Node conductance plus RHS current | Branch coefficient plus RHS voltage/current term |
| Integration state | `IDerivative _qcap` | `IDerivative _flux` |
| History accepted after | Accepted timestep | Accepted timestep |

For a numeric walkthrough of the matrix/RHS split, see
[Transient Integration Methods](../transient-components.md#tiny-numerical-examples).

## K: Mutual Inductance

Mutual inductance couples two inductor branch currents:

$$
M = k\sqrt{L_1L_2}
$$

Unknowns: none by itself; it uses the branch-current unknowns created by the coupled
inductors.

For inductor branch currents `b1` and `b2`, the frequency-domain branch equations include
off-diagonal coupling:

$$
\begin{aligned}
V_1 &= sL_1I_1 + sMI_2 \\
V_2 &= sMI_1 + sL_2I_2
\end{aligned}
$$

Stamp shape in AC:

| Location | Add |
|----------|-----|
| `Y[b1,b2]` | $-sM$ |
| `Y[b2,b1]` | $-sM$ |

The self terms `Y[b1,b1]` and `Y[b2,b2]` come from the individual inductors. In
transient analysis, the same coupling is handled through integration-history terms and
equivalent coefficients.

Beginner takeaway: mutual inductance says two inductors influence each other. That is why
the matrix gets off-diagonal entries connecting one inductor's branch current to the
other's equation.

---

[← Component Stamp Atlas](stamps.md) · [All chapters](../spicesharp-architecture.md#chapters) · [→ Controlled Sources and Device Stamps](device-stamps.md)
