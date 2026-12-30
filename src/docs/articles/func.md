# .FUNC Statement

Use `.FUNC` to give a formula a name. Supply the inputs each time you
call it. For example, `parallel(1k,2k)` can stand for the resistance of
a 1 kΩ and a 2 kΩ resistor connected in parallel.

## Example

```spice
Equivalent resistance of two parallel resistors
.FUNC parallel(a,b) = {a*b/(a+b)}
V1 IN 0 1
R1 IN 0 {parallel(1k,2k)}
.OP
.SAVE I(R1)
.END
```

The call assigns `a=1000` and `b=2000` for this calculation. The formula
returns about 666.7 Ω, so the 1 V source drives **1.5 mA** through `R1`.
Try `parallel(2k,2k)` for 1 kΩ and a current of 1 mA.

You can define more than one function on a line and nest calls.
For example, the following definitions make `offset(square(4))` equal to 21.

```spice
.FUNC square(x)={x*x} offset(x)={x+5}
```

## Syntax

```text
.FUNC <name>(<arg1>[, <arg2>, ...]) = {<expression>}
.FUNC <name>(<arg1>[, <arg2>, ...]) {<expression>}
```

Enclose the argument list in parentheses and the function body in braces.
The equals sign is optional. For a function with no arguments, use empty
parentheses in both the definition and the call.

## Built-in Functions

These functions accept real arguments in parameter expressions. Angles are in radians.

| Function | Description |
|----------|-------------|
| `abs(x)` | Absolute value |
| `sqrt(x)` | Square root |
| `exp(x)` | Exponential |
| `log(x)` | Natural logarithm |
| `log10(x)` | Base-10 logarithm |
| `sin(x)`, `cos(x)`, `tan(x)` | Trigonometric |
| `asin(x)`, `acos(x)`, `atan(x)` | Inverse trigonometric |
| `atan2(y, x)` | Two-argument arctangent |
| `sinh(x)`, `cosh(x)`, `tanh(x)` | Hyperbolic |
| `min(x, y)` | Minimum |
| `max(x, y)` | Maximum |
| `pow(x, y)` | Power |
| `pwr(x, y)` | `pow(abs(x), y)`, so `pwr(-2,3)` gives 8 |
| `pwrs(x, y)` | `sgn(x) * pow(abs(x), y)`, so `pwrs(-2,3)` gives −8 |
| `floor(x)` | Floor |
| `ceil(x)` | Ceiling |
| `if(cond, t, f)` | Returns `t` when `cond > 0.5`, otherwise `f`. The [.IF directive](if.md) uses a different threshold. |
| `limit(x, lo, hi)` | Clamp to range |
| `uplim(x, upper, zone)` | Smooth upper limit |
| `dnlim(x, lower, zone)` | Smooth lower limit |

<a id="mna-view"></a>

## Where a function enters the circuit equations

In [modified nodal analysis](solver/mna.md) (MNA), the effect of a function depends on
where you use the result. The definition itself adds no equations.

| Use | MNA effect |
|-----|------------|
| Resistor value | Sets the conductance to the reciprocal of the result. |
| Source value | Sets the voltage or current imposed by the source. |
| Behavioral expression | Can change the output and how strongly it responds to the controlling signal. |
| `.MEAS` or `.LET` expression | Post-processes solved values, no matrix change. |
