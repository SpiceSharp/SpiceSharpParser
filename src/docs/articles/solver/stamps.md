# Component Stamp Atlas

[Solver guide](../spicesharp-architecture.md) · [All chapters](../spicesharp-architecture.md#chapters) · Chapter 13 of 16

A *stamp* is the set of entries a component adds to the circuit
equations. Start with the [notation](#stamp-notation), then pick a device.

**Try [Lab 1](labs/solver-lab-01-mna-stamps-junior-guide.md)**
Compare R1 and R2 in the resistor ladder. Explain why one contributes a single matrix
entry while the other touches four.

| Device family | Stamp examples |
| --- | --- |
| Basic components | [Resistor](#r-resistor), [current source](#i-independent-current-source), [voltage source](#v-independent-voltage-source), [capacitor](#c-capacitor) |
| Magnetic components | [Inductor](inductors.md#l-inductor), [mutual inductance](inductors.md#k-mutual-inductance) |
| Other devices | [Controlled sources, semiconductors, switches and subcircuits](device-stamps.md) |

For ideal linear components, the stamp is exact. For model-dependent
devices, the atlas describes local slopes (the Jacobian) and contributions
from stored charge or other dynamic states. Different model variants can
have different equations.

1. Find the component type.
2. Check whether the component adds solver unknowns.
3. Look at the matrix/RHS shape it contributes.
4. Read the beginner takeaway.
5. Notice whether the stamp is exact, time/frequency-dependent, or model-dependent.

When a stamp says `Y[p,n] += -g`, read it as:

```text
in the equation for node p,
the voltage at node n contributes with coefficient -g
```

Atlas entries use three recurring labels:

| Label | Meaning |
|-------|---------|
| Unknowns | Solver variables added beyond the normal endpoint node voltages. |
| Stamp shape | The matrix/RHS pattern or model-dependent contribution. |
| Beginner takeaway | The one-sentence mental model to keep. |

## Stamp Notation

A stamp is a component's small contribution to the big global matrix. If the matrix is
a spreadsheet, stamping means "add these numbers to these cells."

For example, a resistor says:

```text
add +g to cell (p,p)
add -g to cell (p,n)
add -g to cell (n,p)
add +g to cell (n,n)
```

Many components may add to the same cell. The final cell value is the sum of all their
contributions.

The tables below use these symbols:

| Symbol | Meaning |
|--------|---------|
| `p`, `n` | Positive and negative output terminals. |
| `cp`, `cn` | Positive and negative control terminals. |
| `b` | Extra branch-current equation/unknown for an ideal voltage-defined branch. |
| `bc` | Branch current of a controlling voltage source. |
| `Y[r,c] += a` | Add `a` to the matrix row `r`, column `c`. |
| `rhs[r] += a` | Add `a` to the right-hand-side vector row `r`. |
| $v(p,n)$ | $V(p) - V(n)$. |
| $s$ | Laplace variable. In AC, $s = j\omega = j\,2\pi f$. |

The sign convention used here is the common SPICE convention: a current source from
`p` to `n` removes current from `p` and injects current into `n`:

```text
rhs[p] -= I
rhs[n] += I
```

Exact sign details can differ in internal code depending on whether a behavior writes
an equivalent residual or source form, but these stamps describe the resulting MNA
equations.

## R: Resistor

A resistor between `p` and `n` with resistance `R` has conductance:

$$
g = \frac{1}{R}
$$

Unknowns: none beyond the endpoint node voltages.

Stamp shape:

| Location | Add |
|----------|-----|
| `Y[p,p]` | $+g$ |
| `Y[p,n]` | $-g$ |
| `Y[n,p]` | $-g$ |
| `Y[n,n]` | $+g$ |

This expresses:

$$
I(p \to n) = g\left(V(p) - V(n)\right)
$$

If either node is ground, its index is 0 and the corresponding ground entries are
ignored by the real equation system.

Beginner takeaway: a resistor connects two nodes and lets current flow based on the
voltage difference. The four matrix entries are just the two-node KCL bookkeeping.

## I: Independent Current Source

A DC current source from `p` to `n` contributes only to the RHS:

Unknowns: none.

Stamp shape:

| Location | Add |
|----------|-----|
| `rhs[p]` | $-I$ |
| `rhs[n]` | $+I$ |

In AC, the AC magnitude and phase are used for the complex RHS. In transient analysis,
waveforms such as `PULSE`, `SIN`, `PWL`, `SFFM`, and `AM` compute a time-dependent
current and stamp that current into the RHS at each time point.

Beginner takeaway: a current source pushes a known current into the circuit. Because the
current is already known, it goes on the known side (`rhs`) rather than creating a new
unknown.

## V: Independent Voltage Source

An ideal voltage source cannot be represented as a simple conductance. MNA adds an
extra branch-current unknown `b = I(Vsrc)`.

Unknowns: one branch current, `b = I(Vsrc)`.

$$
V(p),\quad V(n),\quad I(\text{Vsrc})
$$

Stamp shape:

| Location | Add |
|----------|-----|
| `Y[p,b]` | $+1$ |
| `Y[n,b]` | $-1$ |
| `Y[b,p]` | $+1$ |
| `Y[b,n]` | $-1$ |
| `rhs[b]` | $+V_{\text{src}}$ |

The node rows inject the branch current into KCL. The branch row enforces:

$$
V(p) - V(n) = V_{\text{src}}
$$

In transient analysis, waveform voltage sources update `Vsrc` at each time point. In AC,
the source uses its complex AC value.

Beginner takeaway: a voltage source forces a voltage difference. The simulator must add
one extra unknown because the source current is whatever it needs to be to enforce that
voltage.

## C: Capacitor

A capacitor has current:

$$
i = C\frac{d v(p,n)}{dt}
$$

Unknowns: none beyond endpoint node voltages for the built-in linear capacitor.

Plain-language model:

```text
terminal voltage -> stored charge -> capacitor current
v                -> q = C*v       -> i = dq/dt
```

SpiceSharp cannot directly put `dq/dt` into the linear system. During
transient analysis it uses the active integration method to convert that
derivative into algebraic terms for the current candidate timestep. The result
looks like this to the solver:

$$
i_n \approx g_{\text{eq}}v_n + i_{\text{history}}
$$

So a capacitor in `.TRAN` is easiest to imagine as:

```text
temporary resistor-like stamp + remembered-history current source
```

The remembered quantity is charge. The voltage is the unknown solved by the
node equations, the charge is $q = Cv$, and the integration method computes
the current from the charge history.

The key rearrangement is easiest to see with backward Euler. Suppose the solver
is trying candidate timestep `n`, and the previous accepted timestep is `n-1`.
The previous capacitor voltage is already known:

```text
known history: v[n-1]
unknown now:   v[n]
```

Backward Euler says:

$$
i_n \approx \frac{q_n - q_{n-1}}{h}
$$

For a linear capacitor:

$$
q_n = C v_n
$$

So:

$$
i_n \approx \frac{C v_n - C v_{n-1}}{h}
$$

Split that into the part that contains the unknown and the part that is already
known:

$$
i_n \approx \frac{C}{h}v_n - \frac{C}{h}v_{n-1}
$$

That split is the matrix/RHS split:

| Term | Why it goes there |
|------|-------------------|
| $(C/h)v_n$ | Contains the unknown voltage, so it becomes a matrix coefficient. |
| $-(C/h)v_{n-1}$ | Uses accepted history, so it becomes a RHS/history source term. |

This is why the capacitor can be stamped like a conductance for the current
timestep even though it is physically storing charge.

In SpiceSharp 3.2.3 the built-in capacitor behavior stack is:

| Behavior | Interfaces | Main job |
|----------|------------|----------|
| `Capacitors.Temperature` | `ITemperatureBehavior` | Computes the effective capacitance from parameters, temperature, and multipliers. |
| `Capacitors.Frequency` | `IFrequencyBehavior` | Stamps the complex AC admittance $sC$. |
| `Capacitors.Time` | `ITimeBehavior`, `IBiasingBehavior` | Owns charge history and stamps the transient companion model. |

There is no separate public `Capacitors.Biasing` type in this SpiceSharp version.
The transient behavior, `Capacitors.Time`, also implements `IBiasingBehavior`.
That is why the same behavior can load the DC/open-circuit part of the capacitor
and, during transient analysis, add the integration companion terms.

The important runtime pieces are:

| Concept | Meaning |
|---------|---------|
| One-port variables | The positive and negative node voltages used to compute $v = V(p)-V(n)$. |
| `ElementSet` | Cached sparse-matrix/RHS locations for fast repeated loading. |
| `IBiasingSimulationState` | Real-valued solver state used by `.OP`, `.DC`, and `.TRAN` Newton solves. |
| `ITimeSimulationState` | Tells the behavior whether transient is using DC initialization or `UIC`. |
| `IDerivative _qcap` | Integration state that stores capacitor charge and computes $dq/dt$. |

Temperature/effective value:

```text
instance/model parameters
  -> temperature behavior
  -> effective capacitance C
```

For an ordinary linear capacitor, the stored quantity is:

$$
q = C v
$$

The time-domain current is:

$$
i = \frac{dq}{dt}
$$

Stamp shape in bias / operating point:

```text
ideal capacitor -> open circuit for DC current
```

In a DC operating point, nothing is changing with time, so an ideal capacitor
does not pass steady-state current. That is the meaning of "capacitor is open
in DC". The capacitor can still receive an initial voltage for later transient
history; it just does not add an ordinary DC conductance between its terminals.

In `.OP`, the ideal capacitor contributes no DC conductance between its terminals.
However, transient setup still needs a starting stored charge. Without `UIC`, that
starting charge comes from the operating-point voltage. With `UIC`, an `IC=`
parameter can seed the initial terminal voltage and therefore the initial charge.

Stamp shape in AC:

$$
y = sC
$$

The AC stamp is resistor-like with `g` replaced by complex admittance `y`:

| Location | Add |
|----------|-----|
| `Y[p,p]` | $+sC$ |
| `Y[p,n]` | $-sC$ |
| `Y[n,p]` | $-sC$ |
| `Y[n,n]` | $+sC$ |

The frequency behavior also exposes complex voltage, current, and power exports.
Conceptually:

$$
I = s C V
$$

So `.AC` does not use timestep history. It uses the frequency point through
$s = j\omega$.

Stamp shape in transient:

The integration method turns the capacitor into a companion conductance plus a history
current source:

$$
i(t) \approx g_{\text{eq}}v(t) + i_{\text{history}}
$$

Stamp:

| Location | Add |
|----------|-----|
| `Y[p,p]` | $+g_{\text{eq}}$ |
| `Y[p,n]` | $-g_{\text{eq}}$ |
| `Y[n,p]` | $-g_{\text{eq}}$ |
| `Y[n,n]` | $+g_{\text{eq}}$ |
| `rhs[p]` | history-current contribution |
| `rhs[n]` | opposite history-current contribution |

The time behavior does this conceptually at each candidate timestep:

```text
read current terminal voltage v
compute charge q = C * v
store q in IDerivative
ask integration method to derive dq/dt
ask IDerivative for Jacobian/RHS contributions
stamp conductance-like matrix entries and history current
```

`geq` and `ihistory` depend on the integration method and previous accepted capacitor
voltage. For backward Euler, conceptually:

$$
\begin{aligned}
g_{\text{eq}} &= \frac{C}{\Delta t} \\
i_{\text{history}} &= -g_{\text{eq}}v_{\text{previous}}
\end{aligned}
$$

Trapezoidal and Gear use different coefficients and more history.

Beginner takeaway: a capacitor remembers voltage history. In `.OP`, it mostly behaves
like an open circuit. In `.AC`, it becomes frequency-dependent. In `.TRAN`, the
integration method turns it into a temporary resistor-like stamp plus a history source.

---

[← Models, Parameters and Exports](models.md) · [All chapters](../spicesharp-architecture.md#chapters) · [→ Inductor and Coupling Stamps](inductors.md)
