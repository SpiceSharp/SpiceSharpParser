# Reading the Circuit Equations

[Solver guide](../spicesharp-architecture.md) · [All chapters](../spicesharp-architecture.md#chapters) · Chapter 2 of 16

How do you read a row of $Yx = \mathrm{rhs}$? Each row gives one equation
and each column belongs to one unknown. Start with the
[linear divider](#linear-circuit-example), then compare a
[diode](#nonlinear-circuit-example) and a [capacitor](#dynamic-circuit-example).
For the derivation of modified nodal analysis (MNA), see
[assembling the matrix](mna.md).

**Try [Lab 2](labs/solver-lab-02-voltage-branch-mna-junior-guide.md)**
Use the supply row to fix the voltage, then use the current balance to explain the
negative sign of I(V1).

## Unknowns In The Solution Vector

The solution vector `x` is an ordered list of values the simulator is trying to find.

The most common values in that array are node voltages. Some components add extra
current values. For a simple circuit with node voltages `V(in)`, `V(out)`, and one
ideal voltage source branch current `I(V1)`, the unknown vector may look like:

$$
x =
\begin{bmatrix}
V(\text{in}) \\
V(\text{out}) \\
I(\text{V1})
\end{bmatrix}
$$

SpiceSharp assigns these variables to solver indices during setup. Components refer to
variables through references created by the binding context and simulation state. Once
the references are bound, behavior code can load the matrix by index instead of looking
up node names on every iteration.

Common variable kinds are:

| Variable kind | Example | Why it exists |
|---------------|---------|---------------|
| Node voltage | `V(out)` | Main MNA unknown for a non-ground node. |
| Voltage-source current | `I(V1)` | Required because ideal voltage sources impose voltage, not current. |
| Inductor current | `I(L1)` | Often used so the inductor can express $v = L\,di/dt$. |
| Controlled-source current | `I(E1)`, `I(H1)` | Required for voltage-output controlled sources. |
| Internal model variable | device-specific | Used by some dynamic, nonlinear, or expanded models. |

The row and column with the same index refer to different roles:

```text
column k = coefficient multiplying unknown x[k]
row k    = equation that must be satisfied for variable k
```

For a node-voltage variable, the row is usually a KCL equation. For a branch-current
variable, the row is usually a voltage constraint or device constitutive equation.

## Ground And Index 0

Ground, usually node `0`, is the reference node. Its voltage is not solved because it is
defined to be `0 V`.

SpiceSharp sparse matrix APIs reserve index 0 as a special throw-away location for
ignored ground terms. Real solver equations use positive indices. This lets device code
stamp a uniform pattern without special-casing every grounded terminal.

For a resistor from `out` to ground, the full two-node stamp still looks like:

```text
Y[out,out] += g
Y[out,0]   -= g
Y[0,out]   -= g
Y[0,0]     += g
```

Only the `Y[out,out]` term participates in the real solve. The ground terms are routed
to the special index-0 location.

This convention is small but important. It lets component behaviors stamp the same
shape whether a pin is grounded or not. That keeps device code simple and avoids many
conditional branches inside hot solver paths.

## Rows Are Equations

Think of each matrix row as one rule the simulator must satisfy.

For node rows, the rule is usually:

```text
sum of currents leaving node = sum of independent current injections
```

For a resistor from `out` to ground:

$$
gV(\text{out}) = 0
$$

For a resistor from `in` to `out`:

$$
\begin{aligned}
g\left(V(\text{in}) - V(\text{out})\right) &\to \text{row in} \\
g\left(V(\text{out}) - V(\text{in})\right) &\to \text{row out}
\end{aligned}
$$

For a voltage source branch row:

$$
V(p) - V(n) = \text{source voltage}
$$

After stamping, all of those local equations are added together into one matrix. If two
components touch the same matrix location, their coefficients are summed. This is why
the operation is called stamping: each behavior contributes its local stencil to the
global matrix.

## Columns Are Unknowns

Each matrix column represents one unknown value from `x`. A non-zero entry means:

```text
this equation depends on this unknown
```

If column `out` has a coefficient in row `in`, that means the equation for node `in`
depends on `V(out)`. Resistors, capacitors, controlled sources, and nonlinear device
Jacobians all create these cross-couplings.

Branch-current columns are different but follow the same rule. If a voltage source
current unknown `I(V1)` appears in the KCL row for node `p`, then `Y[p,b] += 1` says:

```text
the current through V1 participates in node p's KCL equation
```

## RHS Is The Known Side

The RHS vector stores known values. If `Y` is "what multiplies the unknowns", `rhs` is
"what the equations must equal".

Examples:

| Contribution | Typical RHS effect |
|--------------|--------------------|
| Independent current source | Adds current to endpoint node rows. |
| Independent voltage source | Adds voltage value to the branch constraint row. |
| Linearized diode | Adds equivalent current source from Newton linearization. |
| Capacitor transient companion | Adds history current from previous accepted timesteps. |
| Inductor transient companion | Adds history voltage/current term. |
| Behavioral expression | Adds current, voltage, or residual value after evaluation. |

In nonlinear analysis, the RHS is not just "independent sources". It also contains the
constant part of each local linear approximation. That is what lets the linear system
represent a nonlinear circuit at the current Newton guess.

## Setup Versus Load In SpiceSharp

SpiceSharp separates structural setup from numeric loading. This is very similar to
separating allocation from per-frame/per-iteration work in normal software.

Setup/binding answers questions like:

- Which variables exist?
- Which solver indices do those variables use?
- Which matrix locations does this behavior need?
- Which RHS entries does this behavior need?
- Which simulation states are available?

Loading answers questions like:

- What conductance does this resistor have right now?
- What current does this source inject at this time?
- What small-signal derivatives does this diode have at the current guess?
- What equivalent conductance does this capacitor get for this timestep?

In simplified form:

```text
setup:
  create variables
  create behaviors
  bind behaviors to solver indices
  allocate matrix/RHS element references

each solve attempt:
  clear numeric values
  call Load() on each active behavior
  factor and solve
```

This separation is central to SpiceSharp performance. Topology and matrix locations are
mostly stable, while numeric values change constantly. In the current SpiceSharp source,
`BiasingSimulation.Load()` performs the per-attempt numeric reset and then asks each
active `IBiasingBehavior` to load its contribution. A transient simulation can reuse the
same sparse matrix structure across many timesteps, only changing values such as source
waveforms, nonlinear derivatives, and integration coefficients.

The software pattern is:

```text
bind once
load many times
```

## Behavior Loading

For MNA, the most important behavior method is the load step. Biasing behaviors load
real-valued DC/Newton contributions. Frequency behaviors load complex-valued AC
contributions. Time behaviors prepare dynamic state and companion-model values used by
the biasing load during transient analysis.

Conceptually, a behavior does this:

```text
read present parameters, solution guess, and simulation state
compute local coefficients
add coefficients to Y
add known terms to rhs
```

`Load()` does not mean "load the file" or "load a component from the netlist." It means
"add this behavior's numeric contribution to the matrix/RHS for this solve attempt."

For a linear resistor, the local coefficient is simply $g = 1 / R$.

For a nonlinear diode, the local coefficients depend on the previous solution guess:

$$
\begin{aligned}
g_d &= \text{local derivative } di/dv \\
i_{\text{eq}} &= \text{residual current term}
\end{aligned}
$$

For a transient capacitor, the local coefficients depend on timestep and history:

$$
\begin{aligned}
g_{\text{eq}} &= \text{integration coefficient} \\
i_{\text{history}} &= \text{contribution from previous accepted states}
\end{aligned}
$$

## Linear Circuit Example

Use the [10 V divider](mna.md#matrix-assembly-trace) to match each row
to a physical constraint.

```spice
V1 in 0 10
R1 in out 1k
R2 out 0 2k
.OP
```

Unknown vector:

$$
x =
\begin{bmatrix}
V(\text{in}) \\
V(\text{out}) \\
I(\text{V1})
\end{bmatrix}
$$

Let:

$$
\begin{aligned}
g_1 &= \frac{1}{1000} \\
g_2 &= \frac{1}{2000}
\end{aligned}
$$

The resulting MNA system is:

$$
\begin{aligned}
\text{row } V(\text{in}):\quad g_1V(\text{in}) - g_1V(\text{out}) + I(\text{V1}) &= 0 \\
\text{row } V(\text{out}):\quad -g_1V(\text{in}) + (g_1 + g_2)V(\text{out}) &= 0 \\
\text{row } I(\text{V1}):\quad V(\text{in}) &= 10
\end{aligned}
$$

Matrix form:

$$
\begin{bmatrix}
g_1 & -g_1 & 1 \\
-g_1 & g_1 + g_2 & 0 \\
1 & 0 & 0
\end{bmatrix}
\begin{bmatrix}
V(\text{in}) \\
V(\text{out}) \\
I(\text{V1})
\end{bmatrix} =
\begin{bmatrix}
0 \\
0 \\
10
\end{bmatrix}
$$

Start with the last row. The source fixes `V(in)` at 10 V. In the
second row the coefficient of `I(V1)` is zero, so you can solve for
`V(out)` directly.

$$
V(\text{out}) = \frac{g_1}{g_1+g_2} V(\text{in}) = \frac{20}{3}\,\mathrm{V}
$$

The first row then gives `I(V1) = −10/3 mA`. To check the second row,
multiply down each column in the diagram and add the three products.

![In the output row, −1 mS times 10 V gives −10 mA and 1.5 mS times 20/3 V gives 10 mA. The source current has a zero coefficient, so the sum is zero.](../../figures/matrix-equation-diagram.svg)

Why do the products reach 10 mA when each resistor carries only
3.33 mA? The middle coefficient includes **both** conductances. Group
the terms by resistor to recover the currents leaving `out` through
`R1` and `R2` respectively.

$$
g_1\big(V(\text{out})-V(\text{in})\big)+g_2 V(\text{out})
= -\frac{10}{3}\,\mathrm{mA}+\frac{10}{3}\,\mathrm{mA}=0
$$

## Nonlinear Circuit Example

For a diode connected from `out` to ground, the real equation is nonlinear:

$$
i = I_s\left(e^{V(\text{out})/(nV_t)} - 1\right)
$$

SpiceSharp does not solve that exponential equation directly in one matrix solve.
Instead, each Newton iteration replaces the diode with a local linear approximation:

$$
i \approx g_dV(\text{out}) + i_{\text{eq}}
$$

Then the diode loads:

```text
Y[out,out] += gd
rhs[out]   -= ieq
```

After solving, the diode checks whether its current and voltage changed enough to count
as converged. If not, it recomputes `gd` and `ieq` around the new guess and loads the
matrix again. This repeats until all nonlinear convergence checks pass or the iteration
limit is reached.

Here is a more concrete picture. Imagine this circuit:

```spice
V1 in 0 5
R1 in out 1k
D1 out 0 DMOD
.MODEL DMOD D(IS=1e-14)
.OP
```

The resistor is linear. Its stamp is always based on:

$$
g_R = \frac{1}{1000}
$$

The diode is nonlinear. Its current depends exponentially on `V(out)`, so SpiceSharp
cannot stamp one fixed conductance for the whole solve. Instead it uses the current
guess for `V(out)`.

At one Newton iteration, suppose the current guess is:

$$
V_{\text{guess}}(\text{out}) = 0.60\,\text{V}
$$

The diode behavior evaluates its model at that guess:

$$
\begin{aligned}
i_d &= \text{diode current at } 0.60\,\text{V} \\
g_d &= \text{diode slope at } 0.60\,\text{V} \\
i_{\text{eq}} &= i_d - g_d \cdot 0.60
\end{aligned}
$$

Plain English:

```text
id  = where the diode curve is at this guess
gd  = how steep the diode curve is at this guess
ieq = correction term so the straight-line approximation touches the curve
```

For this one iteration, the diode pretends to be:

$$
\text{diode current} \approx g_dV(\text{out}) + i_{\text{eq}}
$$

So it stamps:

```text
Y[out,out] += gd
rhs[out]   -= ieq
```

Then the solver solves the whole circuit and may return:

$$
V_{\text{new}}(\text{out}) = 0.67\,\text{V}
$$

Now the diode checks the change:

$$
\text{change} = \left|0.67 - 0.60\right|
$$

If that change is larger than the allowed tolerance, the diode says "not converged".
SpiceSharp starts another Newton iteration using the new guess:

$$
V_{\text{guess}}(\text{out}) = 0.67\,\text{V}
$$

The diode recomputes:

$$
\begin{aligned}
i_d &= \text{diode current at } 0.67\,\text{V} \\
g_d &= \text{diode slope at } 0.67\,\text{V} \\
i_{\text{eq}} &= i_d - g_d \cdot 0.67
\end{aligned}
$$

Then it reloads the matrix with the new `gd` and `ieq`. The resistor stamp stays the
same, but the diode stamp changes because the diode operating point changed.

A simplified iteration log might look like:

| Iteration | Guess before load | Solved value | Change | Converged? |
|-----------|-------------------|--------------|--------|------------|
| 1 | `0.10 V` | `0.58 V` | large | no |
| 2 | `0.58 V` | `0.66 V` | smaller | no |
| 3 | `0.66 V` | `0.674 V` | smaller | no |
| 4 | `0.674 V` | `0.675 V` | tiny | yes |

The numbers are illustrative, not exact SpiceSharp output. The important idea is that
each iteration replaces the curved diode equation with a straight-line approximation at
the current guess. When the next solved value is close enough to the previous guess,
the approximation and the real nonlinear device agree well enough to stop.

This is also why bad nonlinear circuits can fail to converge. If the guess jumps around,
or if the diode model creates extreme slopes, each new straight-line approximation may
point the solver somewhere unhelpful. Then the iteration limit is reached before the
changes become small enough.

## Dynamic Circuit Example

For a capacitor, the original equation is differential:

$$
i = C\frac{dv}{dt}
$$

MNA needs algebraic equations, so transient analysis uses an integration method to turn
the capacitor into a companion model at each timestep:

$$
i \approx g_{\text{eq}}v + i_{\text{history}}
$$

That looks like a resistor plus a current source for one solve attempt. When the
timestep changes, or when a timestep is rejected and retried, `geq` and `ihistory` are
recomputed. When a timestep is accepted, the capacitor's integration history is
accepted too.

This is why transient analysis is a loop around the MNA solve:

```text
choose timestep
build companion models for that timestep
solve nonlinear MNA system
accept or reject timestep
update history if accepted
```

## Real And Complex MNA

SpiceSharp uses the same MNA idea for real and complex systems.

| Analysis | Matrix value type | Meaning |
|----------|-------------------|---------|
| `.OP` | real | DC operating-point equations. |
| `.DC` | real | Repeated DC operating-point equations over swept values. |
| `.TRAN` | real | Time-domain companion-model equations. |
| `.AC` | complex | Small-signal frequency-domain equations. |
| `.NOISE` | complex plus noise data | Small-signal transfer and noise propagation. |

In AC, capacitors and inductors do not use timestep history. They stamp frequency-domain
admittances and impedances using $s = j\omega = j\,2\pi f$. The topology is familiar, but the
numbers are complex.

## What MNA Does Not Do Alone

MNA is the equation format, not the entire simulator. A full SpiceSharp simulation also
needs:

- model evaluation,
- temperature updates,
- parameter sweeps,
- Newton iteration,
- convergence checks,
- sparse ordering and factorization,
- timestep control,
- truncation-error control,
- export events.

MNA is the common place where all device physics and simulation control eventually meet:
every active behavior must express its local effect as matrix and RHS contributions.

---

[← Modified Nodal Analysis](mna.md) · [All chapters](../spicesharp-architecture.md#chapters) · [→ Sparse Matrix And Solver Internals](sparse-matrix.md)
