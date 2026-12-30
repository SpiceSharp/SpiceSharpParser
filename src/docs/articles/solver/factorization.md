# Factorization and Pivoting

[Solver guide](../spicesharp-architecture.md) · [All chapters](../spicesharp-architecture.md#chapters) · Chapter 4 of 16

Once the components have [loaded the matrix](sparse-matrix.md#one-solve-pass),
the solver must find all the voltages and currents. Start with
[factorization](#factorization), then see how [pivoting](#pivoting-example)
helps and why a [singular matrix](#singular-matrix-causes) can still stop a run.

**Try [Lab 4](labs/solver-lab-04-sparse-lu-pivoting-junior-guide.md)**
Compare two elimination orders for a star network. Count the new entries before
comparing the solutions.

## Solver State

`ISolverSimulationState<T>` is the simulation state that owns the solver and solution
vector.

The generic `T` is the number type:

| Analysis | Typical `T` |
|----------|-------------|
| `.OP`, `.DC`, `.TRAN` | `double` |
| `.AC`, `.NOISE` | complex number |

The solver state is where behaviors get access to:

- the sparse solver,
- the current solution vector,
- variable mappings,
- matrix/RHS entries.

Plain English:

```text
solver state = the shared numerical workspace for this simulation
```

## Factorization

Once the matrix is loaded, SpiceSharp must solve:

$$
Yx = \mathrm{rhs}
$$

The direct way to think about this is:

```text
given the table Y and known values rhs,
find the unknown values x
```

Internally, sparse solvers commonly factor the matrix into easier pieces. You may see
this written as:

$$
Y = LU
$$

You do not need to implement LU factorization to read SpiceSharp code, but it helps to
know what problem it solves.

Suppose the solver receives:

$$
\begin{bmatrix}
2 & 1 \\
4 & 3
\end{bmatrix}
\begin{bmatrix}
x_1 \\
x_2
\end{bmatrix} =
\begin{bmatrix}
5 \\
11
\end{bmatrix}
$$

The equations are:

$$
\begin{aligned}
2x_1 + x_2 &= 5 \\
4x_1 + 3x_2 &= 11
\end{aligned}
$$

To remove $x_1$ from the second equation, divide its coefficient by
the first pivot. The multiplier is $4/2=2$. Subtract twice the first
row from the second, including the entry to the right of the line.

![Subtracting twice row 1 from row 2 changes the coefficients from 4 and 3 to 0 and 1. The right-hand side changes from 11 to 1.](../../figures/matrix-elimination-diagram.svg)

The second row now gives $x_2$ directly. Substitute it into the first
row to find $x_1$.

$$
\begin{aligned}
x_2 &= 1 \\
2x_1 + 1 &= 5 \\
x_1 &= 2
\end{aligned}
$$

Factorization is the solver's organized version of this idea. It prepares the matrix so
the solution can be found by simpler forward/backward steps.

The useful mental model is:

```text
factorization prepares the matrix
substitution uses that prepared matrix to get the answer
```

Factorization is usually the expensive part. Solving after factorization is cheaper.

You can think of factorization like preparing an index before running a query:

```text
without preparation:
  solving is hard every time

after factorization:
  the matrix is reorganized into a form that is easier to solve
```

For one loaded matrix, the solver typically does:

```text
factor:
  analyze/reorder/factor Y

solve:
  use the factored form to compute x
```

The `L` and `U` names come from splitting the prepared matrix into two triangular
systems:

$$
\begin{aligned}
L &= \text{lower triangular, values mostly on/below the diagonal} \\
U &= \text{upper triangular, values mostly on/above the diagonal}
\end{aligned}
$$

Triangular systems are easier to solve because one variable can be found at a time.

Example upper-triangular system:

$$
\begin{bmatrix}
2 & 1 \\
0 & 1
\end{bmatrix}
\begin{bmatrix}
x_1 \\
x_2
\end{bmatrix} =
\begin{bmatrix}
5 \\
1
\end{bmatrix}
$$

The second row gives `x2 = 1`. Then the first row gives `x1 = 2`.

In circuit simulation, this is repeated many times because device values change. The
matrix structure may be mostly the same, but the numeric values inside the cells change.

Example:

```text
Newton iteration 1:
  diode gd = 0.001
  factor and solve

Newton iteration 2:
  diode gd = 0.004
  same cell locations, different values
  factor and solve again
```

The expensive part is not finding the diode's cells again. Those were cached. The
expensive part is solving the changed numeric system.

## Pivoting, Ordering, And Fill-In

Sparse solvers have to choose a good processing order. Three words appear often:
`pivoting`, `ordering`, and `fill-in`.

Pivoting means choosing stable values to divide by during factorization. A bad pivot is
like dividing by a number that is too close to zero: the result becomes unreliable.

### Pivoting Example

```text
bad first pivot:

[ 0.000000001  1 ]
[ 1            2 ]
```

If elimination starts at the top-left value, it must divide by `0.000000001`. That is
dangerous because tiny rounding errors can become huge.

A safer internal order is:

```text
swap row 1 and row 2:

[ 1            2 ]
[ 0.000000001  1 ]
```

Now the first pivot is `1`, which is much safer. The mathematical answer is the same;
the solver just changed the internal route to get there.

For circuit simulation, weak pivots often happen when the circuit is nearly singular or
badly scaled. Examples:

- extremely large and extremely small component values mixed together,
- almost-floating nodes,
- ideal source loops,
- very weak conductance paths.

### Ordering Example

Ordering means rearranging internal rows and columns to make factorization safer or
faster. This does not change the circuit answer; it changes how the solver gets there.

Here `x1` appears in all four equations. Each of the other unknowns
appears in only two. Compare the two possible **first steps** below.
Each leaves a smaller system of three equations.

![The original four-by-four matrix has six zeros. Eliminating x1 turns all six into −0.25. Eliminating x2 first creates no new entries.](../../figures/matrix-fill-diagram.svg)

- **Eliminate `x1` first.** Add a quarter of row 1 to each remaining
  row. The entry in row 2, column 3 changes from zero to
  $0 + (-1)/4 = -0.25$. The same thing happens at five other positions.
- **Eliminate `x2` first.** Only row 1 needs updating. Adding half of
  row 2 changes its first coefficient from 4 to 3.5. All remaining
  zeros stay zero.

Both orders give the same solution. The second keeps the remaining
matrix sparse. The example uses hand-picked pivots to show the effect
of ordering.

### Fill-In Example

Fill-in means factorization creates extra non-zero cells that were not present in the
original matrix.

Start with this sparse pattern, where `X` means a stored non-zero and `.` means zero:

```text
before factorization:

    x1 x2 x3
r1  X  X  .
r2  X  X  X
r3  .  X  X
```

During factorization, eliminating `x2` can create a new relationship between `x1` and
`x3`:

```text
after fill-in:

    x1 x2 x3
r1  X  X  F
r2  X  X  X
r3  F  X  X
```

`F` means fill-in: a cell that was zero in the original matrix but becomes needed by the
factorization process.

Fill-in is not wrong. It is temporary mathematical bookkeeping. But it costs memory and
time, so sparse solvers try to choose an ordering that keeps fill-in low.

Developer analogy:

```text
ordering = choose a good execution plan
pivoting = avoid unstable divide-by-nearly-zero steps
fill-in  = temporary/intermediate data created by the execution plan
```

Some fill-in is normal. Too much fill-in makes the solve slower and uses more memory.

### Why Circuit Matrices Care So Much

Circuit matrices can be very sparse:

```text
10,000 unknowns
dense matrix cells: 100,000,000
actual useful cells: maybe tens or hundreds of thousands
```

If factorization creates too much fill-in, the solver loses some of the sparse advantage.
Good ordering protects performance. Good pivoting protects numerical stability.

In one sentence:

```text
ordering tries to keep the work small;
pivoting tries to keep the math stable;
fill-in is the extra work created along the way.
```

## Why Reuse Matters

In many simulations, the circuit topology stays the same while numbers change.

Examples:

- a diode changes `gd` and `ieq` each Newton iteration,
- a capacitor changes `geq` and history current each timestep,
- an AC analysis changes frequency-dependent values at each frequency,
- a DC sweep changes source values at each sweep point.

The matrix cells are mostly the same cells. Only their numeric values change.

That is why SpiceSharp separates:

```text
structure:
  which cells exist?

values:
  what numbers are in those cells right now?
```

This is one of the main reasons sparse matrix solving can be fast enough for circuit
simulation.

## Singular Matrix Causes

A singular matrix means the equations do not determine one unique solution.

Read it as:

```text
the simulator was asked a question that does not have one unique answer
```

Common causes:

- a floating node with no DC path to ground,
- two ideal voltage sources fighting with different voltages in parallel,
- an inductor loop or voltage source loop with no resistance path,
- a capacitor-only island in operating point,
- a zero-valued resistor, inductor, or source parameter that removes an expected path,
- a model that creates an impossible operating point.

Example floating node:

```spice
C1 floating 0 1u
.OP
```

In operating point, an ideal capacitor is open. The node `floating` has no DC rule that
sets its voltage, so the solver cannot find one unique answer.

One common fix is to add a large resistor to ground:

```spice
Rleak floating 0 1G
```

That gives the node a weak DC path and gives the matrix a real equation for the node.

---

[← Sparse Matrix And Solver Internals](sparse-matrix.md) · [All chapters](../spicesharp-architecture.md#chapters) · [→ Behavior Architecture](behaviors.md)
