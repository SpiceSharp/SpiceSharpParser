# Sparse Matrix And Solver Internals

[Solver guide](../spicesharp-architecture.md) · [All chapters](../spicesharp-architecture.md#chapters) · Chapter 3 of 16

The [divider equations](equations.md#linear-circuit-example) fit on a page.
A circuit with thousands of nodes needs a different storage strategy.
Follow [one solve pass](#one-solve-pass) or work through a
[two-equation example](#tiny-numeric-solve-example).

**Try [Lab 4](labs/solver-lab-04-sparse-lu-pivoting-junior-guide.md)**
Eliminate the center of the star first. Identify the pairs of leaves that now need new
matrix entries.

A sparse matrix saves space by taking advantage of the circuit's connections.

```text
most circuit matrix cells are zero,
so SpiceSharp stores only the cells that matter.
```

## Dense Versus Sparse

A dense 5 × 5 matrix reserves space for 25 values. In this example the
components need only eight entries. The sparse matrix allocates those
entries and links them by row and column.

![Eight squares mark allocated entries in a 5 by 5 matrix. Row 2 visits columns 1, 2 and 5. Column 2 visits rows 1, 2 and 4. Both paths use the same entry at (2, 2).](../../figures/matrix-sparse-diagram.svg)

Follow row 2 from left to right. After column 2, the next entry is in
column 5. The solver can skip the two empty positions. A stored entry
can still have a numeric value of zero, for example just after a reset.

Circuit matrices are naturally sparse because most components touch only a few nodes.
A resistor between `a` and `b` touches four cells. It does not care about every other
node in the circuit.

Example: if a circuit has 10,000 unknowns, a dense matrix has:

```text
10,000 * 10,000 = 100,000,000 cells
```

But each resistor still touches only four cells. Storing all 100 million cells would be
wasteful.

## The Mental Model

Think of the solver matrix as a large dictionary keyed by `(row, column)`:

```text
matrix[(row, column)] = value
```

In a real sparse solver it is more specialized than a normal dictionary, but the mental
model is useful:

```text
if a component needs a cell:
  create or find that cell
  keep a fast reference to it
  add values to it during every load
```

Rows are equations. Columns are unknowns. A matrix cell answers:

```text
how much does this unknown contribute to this equation?
```

## Variable Mapping

The netlist uses names:

```spice
R1 in out 1k
V1 in 0 10
```

The solver needs indexes:

```text
"in"     -> solver index 1
"out"    -> solver index 2
"I(V1)"  -> solver index 3
```

After setup, component behaviors work with indexes and cached references, not with
strings. That is important because `Load()` can be called many times:

```text
OP solve:        maybe many Newton iterations
DC sweep:        many sweep points
Transient solve: many timesteps, each with Newton iterations
AC solve:        many frequency points
```

String lookup in every load would be unnecessary overhead.

## SparseMatrix

`SparseMatrix<T>` supports both paths in the [diagram](#dense-versus-sparse).
Walk a row to find the unknowns in one equation. Walk a column to find
the equations that use one unknown. Updating `(2, 2)` through either
path changes the same stored value.

Index `0` is special. Grounded terms go to a throw-away index-0 area, because ground is
defined as `0 V` and does not need a real solver equation.

## MatrixLocation

`MatrixLocation` is just a coordinate:

```text
MatrixLocation(row, column)
```

Read it as:

```text
MatrixLocation(which equation, which unknown)
```

For a resistor between `p` and `n`, the behavior needs four matrix locations:

```text
(p,p)
(p,n)
(n,p)
(n,n)
```

If `n` is ground, then locations involving `n` use index `0` and are ignored by the real
solve.

## ElementSet

`ElementSet<T>` is a helper for cached matrix and RHS entries.

Without caching, a behavior would repeatedly do this:

```text
find Y[p,p]
find Y[p,n]
find Y[n,p]
find Y[n,n]
add values
```

With caching, setup does the lookup once:

```text
setup:
  remember references to Y[p,p], Y[p,n], Y[n,p], Y[n,n]
```

Then loading is cheap:

```text
load:
  add +g, -g, -g, +g to the cached cells
```

Software analogy:

```text
ElementSet<T> = precomputed references to the cells a component will edit
```

This is the same performance idea as caching a resolved method, compiled expression, or
array index instead of rediscovering it inside a hot loop.

## One Solve Pass

A simplified solve pass looks like this:

```text
1. Clear previous numeric values from Y and rhs.
2. Ask every active behavior to Load().
3. Each behavior adds values to cached matrix/RHS cells.
4. Factor the matrix.
5. Solve for x.
6. Copy x back into simulation variables.
7. Let nonlinear devices check convergence.
```

Example with one resistor and one current source:

```spice
I1 out 0 2m
R1 out 0 1k
```

Unknown:

$$
x =
\begin{bmatrix}
V(\text{out})
\end{bmatrix}
$$

After loading:

$$
Y =
\begin{bmatrix}
g
\end{bmatrix},
\qquad
\mathrm{rhs} =
\begin{bmatrix}
-2\,\text{mA}
\end{bmatrix}
$$

The solver computes:

$$
V(\text{out}) = \frac{\mathrm{rhs}}{g}
$$

The real solver is more general, but this tiny example shows the same pattern:

```text
load known component contributions,
then solve for unknown circuit values.
```

## What The Solver Knows

The solver does not know what a resistor, diode, capacitor, or MOSFET is. By the time
the solver runs, all electronics meaning has been translated into numbers.

The solver receives:

$$
\begin{aligned}
Y &= \text{matrix of coefficients} \\
\mathrm{rhs} &= \text{known values}
\end{aligned}
$$

The solver returns:

$$
x = \text{solved unknown values}
$$

That is it.

For example, the solver does not see:

```text
R1 in out 1k
D1 out 0 DMOD
```

It sees something more like:

```text
Y[1,1] += ...
Y[1,2] += ...
rhs[1] += ...
```

This separation is important. Component behaviors understand circuit physics. The
solver understands equation systems.

```text
components/behaviors:
  "What numbers should be added to the matrix?"

solver:
  "Given this matrix, what is x?"
```

## Tiny Numeric Solve Example

Here is a plain math example, not a full circuit. Suppose loading produced:

$$
Y =
\begin{bmatrix}
3 & 1 \\
1 & 2
\end{bmatrix},
\qquad
\mathrm{rhs} =
\begin{bmatrix}
7 \\
5
\end{bmatrix}
$$

The solver is trying to find:

$$
x =
\begin{bmatrix}
x_1 \\
x_2
\end{bmatrix}
$$

So the equations are:

$$
\begin{aligned}
3x_1 + x_2 &= 7 \\
x_1 + 2x_2 &= 5
\end{aligned}
$$

One possible way to solve by hand:

$$
\begin{aligned}
x_1 + 2x_2 &= 5 \\
x_1 &= 5 - 2x_2 \\
3(5 - 2x_2) + x_2 &= 7 \\
15 - 6x_2 + x_2 &= 7 \\
15 - 5x_2 &= 7 \\
x_2 &= 1.6 \\
x_1 &= 1.8
\end{aligned}
$$

So:

$$
x =
\begin{bmatrix}
1.8 \\
1.6
\end{bmatrix}
$$

For a circuit, `x1` and `x2` might be voltages or branch currents. The solver does not
care. It just solves the equations.

## Why A Special Sparse Solver Is Needed

The tiny example above is easy by hand. Real circuits are not tiny:

```text
small example: 2 unknowns
real circuit:  thousands or millions of unknowns
```

A general dense solver would waste time on zero cells. A sparse solver tries to do work
only around cells that exist.

That is why the flow is:

```text
behaviors create sparse matrix entries
solver factors only the sparse structure
solver computes the solution vector
simulation reads solution values back
```

The solver is a performance-critical data structure plus algorithm. It is not just a
formula.

---

[← Reading the Circuit Equations](equations.md) · [All chapters](../spicesharp-architecture.md#chapters) · [→ Factorization and Pivoting](factorization.md)
