# Modified Nodal Analysis

[Solver guide](../spicesharp-architecture.md) · [All chapters](../spicesharp-architecture.md#chapters) · Chapter 1 of 16

Start with the [6 V divider](../spicesharp-architecture.md). Modified nodal
analysis (MNA) lets us write the resistor and voltage source equations
together. Follow the [assembly trace](#matrix-assembly-trace) to see each
matrix entry appear, then explore [why the matrix needs an extra row](#why-mna-is-modified).

**Try [Lab 1](labs/solver-lab-01-mna-stamps-junior-guide.md)**
Assemble a three-node ladder with only a current source and resistors. Which unknown in
the divider disappears?

At each node, the total current entering must equal the total current
leaving. This is **Kirchhoff's current law**. Writing one such equation
per non-ground node gives ordinary nodal analysis.

Why **modified**? An ideal voltage source tells us the voltage across
its terminals. The current through it depends on the rest of the circuit.
SpiceSharp adds that current as an unknown and adds an equation for the
specified voltage. For the divider, that extra equation is `V(IN) = 6`.

The solver writes the equations in the form

$$
Yx = \mathrm{rhs}
$$

| Symbol | What it holds | Divider example |
| --- | --- | --- |
| $Y$ | Coefficients of the equations | The two resistors contribute $1/1000 + 1/2000$ to the coefficient of `V(OUT)` in its own row. |
| $x$ | Values to find | `V(IN)`, `V(OUT)` and the current through `V1`. |
| $\mathrm{rhs}$ | Known values on the right | The source equation has 6 V on its right. No independent current enters `OUT`, so its row has zero on its right. |

The [hand calculation](../spicesharp-architecture.md) substituted 6 V for `V(IN)` immediately.
The matrix keeps `V(IN)` as a variable and solves the source equation
alongside the others.

This guide uses `Y` for the matrix being loaded during the current solve attempt and
`rhs` for the known side of that same linear system. In pure linear DC circuits, `Y`
can be read as an admittance matrix. In real SpiceSharp simulations, it is more general:

- in nonlinear DC analysis, `Y` is the Newton Jacobian,
- in AC analysis, `Y` is complex and frequency-dependent,
- in transient analysis, `Y` includes companion-model terms from the integration method,
- for ideal voltage-defined devices, `Y` also contains constraint equations.

So the safest general name is "the MNA matrix." When nonlinear devices are being
linearized, the same matrix is also the Newton Jacobian for the current guess.

## Modified Matrix Algorithm Step By Step

If someone says "the modified matrix algorithm" in a SPICE context, they usually mean
the MNA matrix assembly algorithm:

```text
circuit graph + device equations
  -> unknown vector x
  -> matrix Y
  -> RHS vector
  -> solve Y*x = rhs
```

The algorithm has two phases.

Setup phase:

```text
1. Collect all non-ground node voltages.
2. Add branch-current unknowns for voltage-defined devices.
3. Assign each unknown a solver index.
4. Let each behavior cache the matrix/RHS locations it will touch.
```

Load/solve phase:

```text
1. Clear numeric matrix and RHS values.
2. Ask each active behavior to load its stamp.
3. Sum all stamps into the shared matrix and RHS.
4. Factor and solve the sparse linear system.
5. Store the solution back into node and branch variables.
6. Check convergence, timestep accuracy, or export conditions.
```

For `.OP`, this may be one linear solve or many Newton iterations. For `.AC`, the
matrix is complex and frequency-dependent. For `.TRAN`, this load/solve phase repeats
for every candidate timestep, and dynamic devices load companion-model stamps.

The important implementation idea is:

```text
components do not solve the circuit themselves
components only add their local equations to the shared system
```

### Matrix Assembly Trace

Keep the divider's 1 kΩ and 2 kΩ resistors and raise the supply to 10 V.
The output should still be two thirds of the supply, about 6.67 V. Follow
how each component changes the matrix to check that prediction.

```spice
V1 in 0 10
R1 in out 1k
R2 out 0 2k
.OP
```

The unknown vector is:

$$
x =
\begin{bmatrix}
V(\text{in}) \\
V(\text{out}) \\
I(\text{V1})
\end{bmatrix}
$$

Each resistor contributes its conductance, the reciprocal of resistance.

$$
g_1 = 0.001\,\mathrm{S},\quad g_2 = 0.0005\,\mathrm{S}
$$

![Three stages of the divider matrix. R1 fills four cells, R2 raises the output diagonal from 1 to 1.5 mS, and V1 adds two unit coefficients and 10 V on the right.](../../figures/matrix-assembly-diagram.svg)

Read the panels from left to right. Each panel keeps the earlier
contributions and highlights the entries changed by the next device.
The vertical line separates `Y` from `rhs`. The diagram uses millisiemens
and milliamperes so that `1 mS × 1 V = 1 mA`.

To reproduce the three steps, start with zeros.

$$
Y =
\begin{bmatrix}
0 & 0 & 0 \\
0 & 0 & 0 \\
0 & 0 & 0
\end{bmatrix},
\quad
\mathrm{rhs} =
\begin{bmatrix}
0 \\
0 \\
0
\end{bmatrix}
$$

`R1 in out 1k` stamps a two-node conductance:

```text
Y[in,in]   += g1
Y[in,out]  -= g1
Y[out,in]  -= g1
Y[out,out] += g1
```

Now:

$$
Y =
\begin{bmatrix}
g_1 & -g_1 & 0 \\
-g_1 & g_1 & 0 \\
0 & 0 & 0
\end{bmatrix}
$$

`R2 out 0 2k` adds conductance from `out` to ground:

```text
Y[out,out] += g2
```

Now:

$$
Y =
\begin{bmatrix}
g_1 & -g_1 & 0 \\
-g_1 & g_1 + g_2 & 0 \\
0 & 0 & 0
\end{bmatrix}
$$

`V1 in 0 10` adds a branch-current unknown and a voltage constraint:

```text
Y[in,I(V1)] += 1
Y[I(V1),in] += 1
rhs[I(V1)]  += 10
```

Final system:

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

The solver finds:

```text
V(in)  = 10 V
V(out) = 6.666... V
I(V1)  = -3.333... mA
```

That is the modified matrix algorithm in miniature: every device contributes a
small pattern, the patterns are summed, then the solver finds the unknown vector.

## Why MNA Is Modified

Plain nodal analysis uses one equation per non-ground node. Each equation is Kirchhoff's
current law (KCL). You do not need to memorize the physics to understand the software
shape. KCL means:

```text
for every node, the current going in must match the current going out
```

That works well for resistors and current sources, because their currents can be written
directly in terms of node voltages.

For example, a resistor between `a` and `b` has:

$$
i(a \to b) = g\left(V(a) - V(b)\right)
$$

That current can be expanded into coefficients on `V(a)` and `V(b)`, so it fits directly
into KCL rows.

Example 1: resistor to ground:

```spice
R1 out 0 1k
```

There is one unknown node voltage: `V(out)`. The resistor value is known, so the
conductance is known:

$$
g = \frac{1}{1000}
$$

The node rule is:

$$
\begin{aligned}
\text{current through R1} &= 0 \\
gV(\text{out}) &= 0
\end{aligned}
$$

That is already a plain nodal equation. No extra unknown is needed. The matrix can have
one row and one column:

$$
\begin{bmatrix} g \end{bmatrix}
\begin{bmatrix} V(\text{out}) \end{bmatrix} =
\begin{bmatrix} 0 \end{bmatrix}
$$

Example 2: current source plus resistor:

```spice
I1 out 0 2m
R1 out 0 1k
```

The current source value is known: `2mA`. The resistor current is still
`g * V(out)`. The node equation can be written directly:

$$
gV(\text{out}) = -2\,\text{mA}
$$

Here `I1` draws 2 mA from `out` toward ground, so the resistor voltage is
−2 V. The current source contributes a known number. It does not create a
new unknown.

Matrix form:

$$
\begin{bmatrix} g \end{bmatrix}
\begin{bmatrix} V(\text{out}) \end{bmatrix} =
\begin{bmatrix} -2\,\text{mA} \end{bmatrix}
$$

The exact sign depends on the direction assigned to `I1`. The structural lesson is what
matters here: the current source changes the RHS, not the unknown vector.

Ideal current sources are easy for nodal analysis: they inject a known current, so they
go straight into the RHS vector. They do not add a new unknown.

Ideal voltage sources are different. They are the reason MNA is "modified". A voltage
source tells the solver:

$$
V(p) - V(n) = \text{value}
$$

but it does not tell the solver its current in advance. That is like having a method
that returns one property but hides another property you still need. MNA fixes this by
adding a new unknown for the current through the voltage-defined branch. The source then
contributes:

- KCL terms in the endpoint node rows,
- one extra row that enforces the voltage constraint,
- one extra column for the source branch current.

Example 3: voltage source plus resistor:

```spice
V1 in 0 10
R1 in 0 1k
```

The voltage source tells us:

$$
V(\text{in}) = 10
$$

The resistor current is:

$$
I(\text{R1}) = gV(\text{in})
$$

But what is the current through `V1`? It depends on the rest of the circuit. The source
will provide whatever current is necessary to keep `V(in)` at `10 V`. Plain nodal
analysis has nowhere to put that unknown source current.

MNA adds one extra unknown:

$$
x =
\begin{bmatrix}
V(\text{in}) \\
I(\text{V1})
\end{bmatrix}
$$

Now the equations can say two things:

$$
\begin{aligned}
\text{row } V(\text{in}):\quad gV(\text{in}) + I(\text{V1}) &= 0 \\
\text{row } I(\text{V1}):\quad V(\text{in}) &= 10
\end{aligned}
$$

Matrix form:

$$
\begin{bmatrix}
g & 1 \\
1 & 0
\end{bmatrix}
\begin{bmatrix}
V(\text{in}) \\
I(\text{V1})
\end{bmatrix} =
\begin{bmatrix}
0 \\
10
\end{bmatrix}
$$

This is the "modified" part in one picture: the voltage source added a branch-current
unknown and a voltage-constraint row.

Example 4: voltage source between two non-ground nodes:

```spice
V1 p n 5
```

The source says:

$$
V(p) - V(n) = 5
$$

Again, its current is unknown. MNA adds `I(V1)`:

$$
x =
\begin{bmatrix}
V(p) \\
V(n) \\
I(\text{V1})
\end{bmatrix}
$$

The source contributes this shape:

$$
\begin{aligned}
\text{row } V(p):\quad &+I(\text{V1}) \\
\text{row } V(n):\quad &-I(\text{V1}) \\
\text{row } I(\text{V1}):\quad &V(p) - V(n) = 5
\end{aligned}
$$

Matrix contribution:

$$
\begin{bmatrix}
0 & 0 & 1 \\
0 & 0 & -1 \\
1 & -1 & 0
\end{bmatrix}
\begin{bmatrix}
V(p) \\
V(n) \\
I(\text{V1})
\end{bmatrix} =
\begin{bmatrix}
0 \\
0 \\
5
\end{bmatrix}
$$

Other components connected to `p` and `n` add their own terms into the first two rows.
The voltage source itself provides the branch-current column and constraint row.

This same pattern appears for independent voltage sources, voltage-controlled voltage
sources, current-controlled voltage sources, inductors in many formulations, and some
dynamic or behavioral devices.

---

[All chapters](../spicesharp-architecture.md#chapters) · [→ Reading the Circuit Equations](equations.md)
