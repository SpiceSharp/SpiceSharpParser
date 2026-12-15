# From a timestep to a circuit matrix

**Part 3 of 5** · [Overview](transient-integration-methods.md#guide-chapters) · [Previous — Circuit examples](transient-examples.md) · [Next — Integration history](transient-history.md)

How does the solver find the capacitor voltage at one instant? Follow a
[single RC step](#example-rc-step-matrix-for-one-candidate-timestep) from the component equations to a voltage of 3.5 V.
The [modified nodal analysis](solver/mna.md#modified-nodal-analysis) (MNA) matrix holds the coefficients of the unknowns.
The right-hand side (RHS) holds known values, including previous charge.

## Why Integration Methods Exist

Resistors are algebraic:

$$
i = Gv
$$

Capacitors and inductors are differential:

$$
i = C\frac{dv}{dt}
$$

$$
v = L\frac{di}{dt}
$$

The matrix solver wants equations that look like:

```text
coefficient * current unknown + known RHS value
```

It does not solve symbolic time derivatives directly. An integration method
replaces a derivative with an algebraic approximation based on:

- the current unknown value,
- the current timestep size,
- previous accepted values,
- previous accepted derivatives or stored history.

For a capacitor, the engine builds a temporary relation like:

$$
i_n \approx g_{\text{eq}}v_n + i_{\text{history}}
$$

For an inductor, it builds a branch relation like:

$$
v_n \approx r_{\text{eq}}i_n + v_{\text{history}}
$$

Those temporary relations are **companion models**. They are valid for one
solve attempt and are rebuilt when the timestep, accepted history, or Newton
guess changes.

## How .TRAN Uses The Modified Matrix Algorithm

The MNA matrix algorithm does not disappear during transient simulation.
`.TRAN` uses the same matrix idea repeatedly:

```text
choose candidate time
turn dynamic devices into companion models
clear matrix and RHS
stamp all devices
solve matrix
check Newton convergence and truncation error
accept or reject the candidate time
```

The difference is that capacitors, inductors, and other dynamic devices load
timestep-dependent stamps. Their matrix coefficients and RHS history terms can
change every candidate timestep.

### Example: RC Step Matrix For One Candidate Timestep

Use this circuit fragment. To isolate one calculation, assume the
capacitor already has 2 V across it at the start of the step.

```spice
V1 in 0 5
R1 in out 1k
C1 out 0 1u
.OPTIONS METHOD=EULER
.TRAN 1m 10m
```

Suppose the simulation is building one backward-Euler candidate timestep:

```text
h = 1 ms
previous accepted V(out) = 2 V
current source voltage V(in) = 5 V
```

The resistor conductance is:

$$
g_R = \frac{1}{1000} = 0.001
$$

The capacitor companion coefficient is:

$$
g_C = \frac{C}{h} = \frac{1u}{1m} = 0.001
$$

Using the convention that capacitor current leaves node `out` toward ground:

$$
i_C \approx g_C V(\text{out}) + i_{\text{hist}}
$$

where:

$$
i_{\text{hist}} = -g_C V_{\text{prev}} = -0.001 \cdot 2 = -0.002
$$

The unknown vector for this candidate solve is:

$$
x =
\begin{bmatrix}
V(\text{in}) \\
V(\text{out}) \\
I(\text{V1})
\end{bmatrix}
$$

The rows mean:

```text
row V(in):   KCL at input node
row V(out):  KCL at output node
row I(V1):   voltage source constraint
```

The stamped system is:

$$
\begin{bmatrix}
g_R & -g_R & 1 \\
-g_R & g_R + g_C & 0 \\
1 & 0 & 0
\end{bmatrix}
\begin{bmatrix}
V(\text{in}) \\
V(\text{out}) \\
I(\text{V1})
\end{bmatrix} =
\begin{bmatrix}
0 \\
-i_{\text{hist}} \\
5
\end{bmatrix}
$$

Insert the numbers:

$$
\begin{bmatrix}
0.001 & -0.001 & 1 \\
-0.001 & 0.002 & 0 \\
1 & 0 & 0
\end{bmatrix}
\begin{bmatrix}
V(\text{in}) \\
V(\text{out}) \\
I(\text{V1})
\end{bmatrix} =
\begin{bmatrix}
0 \\
0.002 \\
5
\end{bmatrix}
$$

The third row forces:

$$
V(\text{in}) = 5
$$

The output row then says:

$$
-0.001 \cdot 5 + 0.002 V(\text{out}) = 0.002
$$

So:

$$
V(\text{out}) = 3.5\,\text{V}
$$

Check the result by balancing the two currents at `out`. For each trial
voltage $v$ in volts, the resistor supplies $5-v$ mA. The backward Euler
model of the capacitor draws $v-2$ mA. The two lines meet at the only
voltage that satisfies both equations.

![For a 1 ms backward Euler step, resistor current falls from 3 to 0 mA as the trial voltage rises from 2 to 5 V. Capacitor current rises from 0 to 3 mA. They meet at 3.5 V and 1.5 mA.](../figures/integration-balance-plot.svg)

The horizontal axis is **trial voltage**. The plot uses the equations
for this single step. To see how close 3.5 V is to
the exact charging curve, [compare integration methods](transient-history.md#trapezoidal-intuition).

Each device supplies part of the system you just solved.

| Device | Matrix contribution | RHS contribution |
|--------|---------------------|------------------|
| `R1` | `g_R` conductance terms between `in` and `out`. | None. |
| `C1` | `g_C` conductance-like term at `out`. | History current from previous accepted charge. |
| `V1` | Branch-current column and voltage-constraint row. | Source voltage `5`. |

If the solver accepts this step, `V(out) = 3.5 V` becomes the starting
voltage for the next one. A retry still starts from 2 V.

The signs in this example follow the stated branch-current convention. Other
device implementations may use an opposite branch orientation, but the split is
the same: current unknowns contribute to the matrix, accepted history
contributes to the RHS.

## Companion Model Families

A companion model is a temporary linear equivalent that a device loads into the
matrix for the current solve. It is temporary because it is valid only for:

- the current candidate timestep,
- the current Newton guess,
- the current analysis type.

The word companion is used most often for capacitors and inductors in transient
analysis, but the same idea appears in several forms.

| Family | Used by | What changes each solve |
|--------|---------|-------------------------|
| Static algebraic stamp | Resistors, linear controlled sources | Usually nothing except parameter changes. |
| Source equivalent | Independent sources, waveform sources | The RHS value may change with time. |
| Newton companion | Diodes, transistors, nonlinear expressions | Local slope and equivalent source change each Newton iteration. |
| Integration companion | Capacitors, inductors, charge/flux states | Coefficients and history sources change with timestep and accepted history. |
| Combined nonlinear dynamic companion | Semiconductor charges, `Q=`, `Flux=` | Local derivatives and integration history both matter. |

The useful reading habit is to ask four questions:

| Question | Capacitor answer | Inductor answer |
|----------|------------------|-----------------|
| What is the current unknown? | Terminal voltage `v`. | Branch current `I(L)`. |
| What is remembered? | Charge `q`. | Flux `Phi`. |
| What becomes a matrix coefficient? | `dq/dv` times the integration coefficient. | `dPhi/di` times the integration coefficient. |
| What becomes RHS/history? | Previous accepted charge/voltage information. | Previous accepted flux/current information. |

### Capacitor Companion Model

For a linear capacitor:

$$
q = C v
$$

and:

$$
i = \frac{dq}{dt}
$$

The integration method turns that into:

$$
i_n \approx g_{\text{eq}} v_n + i_{\text{hist}}
$$

For backward Euler:

$$
g_{\text{eq}} = \frac{C}{h}
$$

and the history term contains the previous accepted capacitor voltage:

$$
i_{\text{hist}} = -\frac{C}{h}v_{n-1}
$$

So the capacitor companion looks like a conductance in parallel with a current
source. The capacitor has not become a permanent resistor. Its storage behavior
is represented by the history source and by the fact that `g_eq` depends on the
timestep.

For a capacitor between nodes `p` and `n`, the conductance part contributes to
the Jacobian like this:

| Matrix entry | Contribution |
|--------------|--------------|
| `Y[p,p]` | `+geq` |
| `Y[p,n]` | `-geq` |
| `Y[n,p]` | `-geq` |
| `Y[n,n]` | `+geq` |

The history current contributes to the RHS with opposite signs on the two
terminal nodes. The exact signs depend on the branch-current convention.

### Inductor Companion Model

For a linear inductor:

$$
\Phi = L i
$$

and:

$$
v = \frac{d\Phi}{dt}
$$

The integration method turns that into:

$$
v_n \approx r_{\text{eq}} i_n + v_{\text{hist}}
$$

For backward Euler:

$$
r_{\text{eq}} = \frac{L}{h}
$$

and:

$$
v_{\text{hist}} = -\frac{L}{h}i_{n-1}
$$

MNA usually introduces a branch-current variable for an inductor. The node
equations connect terminal voltage to branch current, while the branch equation
receives the resistance-like coefficient and history term.

### Nonlinear And Source Companions

Transient integration is not the only place companion thinking appears.

| Device or behavior | Companion idea |
|--------------------|----------------|
| Diode | Newton replaces the nonlinear curve with local `dI/dV` conductance plus an equivalent current source. |
| Switch | The effective conductance changes with control state; abrupt changes can force smaller timesteps. |
| Waveform source | The source value is known at the candidate time and loads into the RHS or source constraint. |
| `Q=` capacitor | Local `dQ/dV` and integration history both contribute. |
| `Flux=` inductor | Local `dPhi/dI` and integration history both contribute. |

The common shape is always:

```text
current unknown sensitivity -> matrix/Jacobian
known value or accepted history -> RHS
```

**Part 3 of 5** · [Overview](transient-integration-methods.md#guide-chapters) · [Previous — Circuit examples](transient-examples.md) · [Next — Integration history](transient-history.md)
