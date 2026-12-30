# .DISTRIBUTION Statement

A tolerance gives the size of a variation. A distribution describes how
likely different variations are. Use `.DISTRIBUTION` to give that pattern
a name, then apply it to a [model parameter](model.md).

## Example

Suppose a diode’s saturation current `Is` is usually close to 2.52 nA
but can vary by ±10%. Draw a triangle with its peak at zero deviation,
then run 100 [Monte Carlo](mc.md) trials.

```spice
Diode saturation current with a triangular distribution
.DISTRIBUTION triangle (-1,0) (0,1) (1,0)
.MODEL DTEST D(Is=2.52e-9 DEV/triangle 10% Rs=0.568 N=1.752)
V1 OUT 0 -1
D1 OUT 0 DTEST
.OP
.MC 100 OP I(V1) MAX
.SAVE I(V1)
.END
```

The `10%` tolerance applies to the preceding `Is` assignment. For this
curve, a sample of `-1` corresponds to a 10% decrease, `0` to the nominal
value, and `1` to a 10% increase. Values near nominal are more likely
than values near either limit.

At −1 V the diode is reverse biased. Look for current through `V1`
close to **2.52 nA** in most runs. The tolerance limits for `Is` are
2.268 nA and 2.772 nA. A random sample need not reach either limit.

## Choose which devices vary together

| Syntax on a model parameter | Effect |
|---|---|
| `DEV/triangle 10%` | Draw a separate deviation for each device |
| `LOT/triangle 10%` | Share a deviation among devices using the same model and parameter within a run |

Name the distribution explicitly after `DEV/` or `LOT/`. Although
[`.OPTIONS DISTRIBUTION=triangle`](options.md) sets the reader's default,
the random generator created for each simulation currently loses that
setting. A bare `DEV 10%` can still give uniform variations.

## Syntax

```text
.DISTRIBUTION <name> (<x1>,<y1>) (<x2>,<y2>) [(<x3>,<y3>) ...]
```

Each pair gives a deviation `x` and the height `y` of the probability
density curve. List the points in increasing order of `x` and keep all
heights nonnegative. The parser connects the points with straight lines
and scales the heights so the area under the curve equals 1. A curve
with zero area is invalid. The built-in distributions `uniform` and
`gauss` are already available.

<a id="mna-view"></a>

## How sampled values change a device model

In [modified nodal analysis](solver/mna.md) (MNA), the solver uses the sampled `Is` in the
diode equation. The reverse current changes with `Is` even though the
source holds the diode voltage at −1 V throughout the experiment.
