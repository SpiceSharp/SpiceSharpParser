# Solver lab 4 · Sparse matrices, pivot order and fill-in

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-04-sparse-lu-pivoting.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [← Lab 3](solver-lab-03-controlled-sources-junior-guide.md) · [Lab 5 →](solver-lab-05-nonlinear-companion-junior-guide.md)

Six branches meet at node n1. The source holds that node at 10 V. Use just the pair n2 and n3 to
predict the voltages, then see why a good elimination order can save work.

## Run the experiment

```spice
Solver Lab 04 - 7-Node Star and Ring Sparse Matrix Network
V1 n1 0  10
R12 n1 n2 1k
R13 n1 n3 2k
R14 n1 n4 1k
R15 n1 n5 2k
R16 n1 n6 1k
R17 n1 n7 2k
R23 n2 n3 4k
R45 n4 n5 4k
R67 n6 n7 4k
RL2 n2 0  2k
RL4 n4 0  2k
RL6 n6 0  2k
.OP
.MEAS OP v_n2 FIND V(n2) AT=0
.MEAS OP v_n3 FIND V(n3) AT=0
.END
```

**V(n2) = 7 V** and **V(n3) = 9 V**. Check n3 first. It receives (10 − 9) / 2 kΩ = 0.5 mA and sends (9 − 7) / 4 kΩ = 0.5 mA to n2. The 3 mA through R12 plus this 0.5 mA supplies the 3.5 mA load at n2.

![Lab 4 diagram of the fill pattern.](../../../figures/solver-lab-04-sparse-lu-pivoting-diagram.svg)

## Key ideas

A circuit matrix is **sparse** when most positions are zero. Eliminating a variable uses a nonzero
coefficient called a **pivot**. During LU factorization, an update can turn a zero into a nonzero
term. This is **fill-in**.

For a pivot at `k`, the update to entry `(i,j)` is

```text
A[i,j] ← A[i,j] − A[i,k] × A[k,j] / A[k,k]
```

If two nodes both connect to a hub, removing that hub can couple those two nodes in the reduced
matrix. Eliminating an outer node first often avoids such work.

A Markowitz score estimates the work for a candidate pivot from its remaining row and column counts,
`(r − 1)(c − 1)`. Magnitude checks also matter because dividing by a very small pivot can amplify
rounding errors. When only values change, reusing an existing order may save work, provided the
pivots remain usable.

## Reading the fill pattern

The simple star illustrates up to 6 × 5 = 30 directed off-diagonal positions among six neighbors.
The netlist already has R23, R45 and R67, plus a voltage-source constraint. Do not expect the same
fill count for both networks.

![Lab 4 plot of the fill pattern.](../../../figures/solver-lab-04-sparse-lu-pivoting-plot.svg)

## Try one change

Compare hub-first and outer-first orderings in the lab. Count newly occupied matrix positions
separately from the original entries. For the same nonsingular system, the solution should agree to
rounding accuracy.

## Run the C# example

This smaller, independent system exposes the sparse solver directly. Solving the second row gives
`v2 = 0.5 v1`. Substitute into the first to get 8 V and 4 V.

```csharp
using System;
using SpiceSharp.Algebra;

var solver = new SparseRealSolver();
// 2-node divider: 1.5*v1 - 0.5*v2 = 10,  -0.5*v1 + 1.0*v2 = 0
solver.GetElement(new MatrixLocation(1, 1)).Value = 1.5;
solver.GetElement(new MatrixLocation(1, 2)).Value = -0.5;
solver.GetElement(new MatrixLocation(2, 1)).Value = -0.5;
solver.GetElement(new MatrixLocation(2, 2)).Value = 1.0;
solver.GetElement(1).Value = 10.0;

solver.OrderAndFactor();
var sol = new DenseVector<double>(2);
solver.ForwardSubstitute(sol);
solver.BackwardSubstitute(sol);
Console.WriteLine($"v1 = {sol[1]:F4} V, v2 = {sol[2]:F4} V");
```

[Sparse storage](../sparse-matrix.md) · [LU factorization](../factorization.md) · [Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md) · [Lab 8](solver-lab-08-ac-complex-matrix-junior-guide.md) · [Lab 16](solver-lab-16-noise-adjoint-matrix-junior-guide.md)
