# Solver lab 12 · How a behavioral source supplies a derivative

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-12-behavioral-autodiff.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [← Lab 11](solver-lab-11-entity-behavior-lifecycle-junior-guide.md) · [Lab 13 →](solver-lab-13-parser-compiler-pipeline-junior-guide.md)

A current source draws current from a node connected to ground through 100 Ω. What sign must the
output voltage have to supply that current through the resistor?

## Run the experiment

```spice
Solver Lab 12 - Multi-Variable Behavioral Current Source With Symbolic Auto-Diff
Va a   0   1.2
Vb b   0   1.0
RL out 0   100
B1 out 0   I={V(a)*V(a)*sin(V(b)) + 0.05*V(out)}
.OP
.MEAS OP v_out FIND V(out) AT=0
.END
```

**V(out) ≈ −20.1953 V**. The ideal behavioral source can generate voltages outside ordinary supply ranges. Its control voltages specify a current law, without imposing output rails.

![Lab 12 diagram of the derivative comparison.](../../../figures/solver-lab-12-behavioral-autodiff-diagram.svg)

## Key ideas

Read the expression as a function of `a = V(a)`, `b = V(b)` and `v = V(out)`. The term `sin(b)` uses
the numerical value of b in radians. With currents defined as leaving the output node,

```text
v/100 + a² sin(b) + 0.05 v = 0
v = −1.2² sin(1) / (0.01 + 0.05)
```

The 0.05 term acts like a 50 mS conductance. The load adds 10 mS. In the general case, Newton's
method also needs the partial derivatives with respect to the controlling voltages.

| Variable | Partial derivative of source current |
| --- | --- |
| a | `2a sin(b)` |
| b | `a² cos(b)` |
| v | `0.05` |

For example, the following shorter fragment has the same control term and omits the output
conductance. In the default dialect, prefer explicit multiplication as in the complete example to
avoid ambiguity about `^`.

```spice
B1 out 0 I={V(a)^2 * sin(V(b))}
```

The behavioral expression can be represented as a tree of operators and variables. Applying
differentiation rules to that tree gives expressions for the slopes. Their numerical evaluation
still has floating-point rounding error.

A finite difference instead evaluates the original function at nearby points. Large separations
introduce approximation error. Very small separations subtract almost equal numbers, losing
significant digits.

## Reading the derivative comparison

Use the expression tree to follow a product rule. Compare the finite-difference error at several
spacings. The minimum depends on the function, evaluation point and arithmetic.

![Lab 12 plot of the derivative comparison.](../../../figures/solver-lab-12-behavioral-autodiff-plot.svg)

## Try one change

Change the 100 Ω load to 20 Ω. The total output conductance becomes 0.10 S and the result should
approach −12.12 V. For a piecewise expression, also check whether the slope exists at the switching
point.

## Run the C# example

The program isolates the derivative with respect to a at 1.2. It compares a forward difference with
the explicit formula above. The full circuit also has a feedback term in v.

In this run the relative error reaches about 8 × 10⁻¹⁰ at a spacing of 10⁻⁸, then grows again.

```csharp
using System;

double x = 1.2;
double exactSlope = 2.0 * x * Math.Sin(1.0); // Exact symbolic derivative of x^2 * sin(1)
foreach (int exp in new[] { -2, -5, -8, -11, -14, -15 })
{
    double h = Math.Pow(10.0, exp);
    double fd = ((x + h) * (x + h) * Math.Sin(1.0) - x * x * Math.Sin(1.0)) / h;
    double relErr = Math.Abs(fd - exactSlope) / Math.Abs(exactSlope);
    Console.WriteLine($"h = 1e{exp,3} -> Rel Error = {relErr:E2}");
}
```

[Behavioral sources](../../behavioral-source.md) · [Lab 5](solver-lab-05-nonlinear-companion-junior-guide.md) · [Lab 17](solver-lab-17-custom-audio-component-junior-guide.md) · [Koren tube equations](../../tubes/tube-newton-koren-junior-guide.md) · [Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md) · [Lab 3](solver-lab-03-controlled-sources-junior-guide.md)
