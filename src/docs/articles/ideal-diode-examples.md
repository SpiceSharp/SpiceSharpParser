# Ideal diode examples, scaling and sweeps

**Part 2 of 4** · [Overview](ideal-diode.md#guide-chapters) · [Previous — Setup and first clamp](ideal-diode.md) · [Next — Diode equations](ideal-diode-equations.md)

Run each netlist with the [custom mappings enabled](ideal-diode.md#enable-parser-mappings).
Read `@D1[i]` as the current from anode to cathode. A negative value
means current flows in reverse. For decks with several exports, select
one by name as in the [5 V clamp](ideal-diode.md#complete-example).

## Worked Examples

### Forward Conduction

```spice
Forward ideal diode
V1 in 0 3
D1 in 0 did
.model did D(Ron=2 Roff=1e9 Vfwd=1)
.op
.save @D1[i] @D1[v]
.end
```

The expected current is approximately:

$$
i \approx \frac{3 - 1}{2} = 1\,\text{A}
$$

### Off Leakage

```spice
Off leakage
V1 in 0 0.5
D1 in 0 did
.model did D(Ron=2 Roff=1e9 Vfwd=1)
.op
.save @D1[i]
.end
```

The diode is below its forward region. The expected current is approximately:

$$
i \approx \frac{0.5}{10^9} = 0.5\,\text{nA}
$$

### Reverse Clamp

```spice
Reverse clamp
V1 in 0 -6
D1 in 0 clamp
.model clamp D(Ron=2 Roff=1e9 Vfwd=1 Vrev=2 Rrev=4)
.op
.save @D1[i]
.end
```

The expected reverse current is approximately:

$$
i \approx \frac{-6 + 2}{4} = -1\,\text{A}
$$

### Series And Parallel Multipliers

```spice
Series and parallel ideal diode
V1 in 0 3
D1 in 0 did M=2 N=2
.model did D(Ron=2 Roff=1e9 Vfwd=1)
.op
.save @D1[i]
.end
```

The local diode voltage is:

$$
v_{\text{local}} = \frac{3}{2} = 1.5\,\text{V}
$$

The local current through one diode cell is:

$$
i_{\text{local}} = \frac{1.5 - 1}{2} = 0.25\,\text{A}
$$

With `M=2`, total current is:

$$
I_{\text{total}} = 2 \cdot 0.25 = 0.5\,\text{A}
$$

### Current-Limited Clamp

```spice
Current-limited clamp
V1 in 0 5
D1 in 0 did
.model did D(Ron=1 Roff=1e9 Vfwd=0 Ilimit=2)
.op
.save @D1[i] @D1[gd]
.end
```

The voltage source fixes the diode voltage at 5 V. With `Ron=1` and
`Vfwd=0`, the unlimited current would be 5 A. The 2 A limit gives

$$
I = 2 \tanh(5/2) \approx 1.973\,\text{A}.
$$

The exported slope `@D1[gd]` is about 0.0266 S. Compare it with the
unlimited conductance of 1 S to see how the current flattens near the
limit. For a circuit with a series resistor, see the
[complete example](ideal-diode.md#complete-example).

## Parameter Scaling

The model is evaluated as one ideal diode cell. LTspice's idealized diode uses
`M` and `N` for electrical scaling:

| Parameter | Effect |
|-----------|--------|
| `M` | Represents parallel diode cells. Current and conductance scale by `M`. |
| `N` | Represents series diode cells. Total voltage is divided by `N` before evaluating one cell. |
| `area` | Accepted by the shared diode syntax but not used electrically by the idealized model. |
| `Rs` | Accepted by shared model/instance handling but not used electrically by the idealized model. |

`area`, `M`, and `N` are still validated as positive diode instance values.

For a forward-biased diode without smoothing or current limiting:

$$
\begin{aligned}
v_{\text{local}} &= \frac{V(\text{anode}, \text{cathode})}{N} \\
i_{\text{local}} &= \frac{v_{\text{local}} - V_{\text{fwd}}}{R_{\text{on}}} \\
I_{\text{total}} &= M \cdot i_{\text{local}}
\end{aligned}
$$

So the approximate total forward threshold is:

$$
V_{\text{total}} \approx N \cdot V_{\text{fwd}}
$$

and the approximate effective forward resistance is:

$$
R_{\text{effective}} \approx \frac{R_{\text{on}} \cdot N}{M}
$$

For LTspice parity, `area` and `Rs` do not change that effective resistance for
the idealized `Ron`/`Roff`/`Vfwd` model. Use `M` for parallel scaling, `N` for
series scaling, or add an explicit resistor if a series resistance is required.

This matches the intended interpretation: more parallel cells carry more current, and more series cells need more voltage.

## Model Parameter Sweeps

Ideal diode model parameters can be stepped with normal LTspice-style bracket syntax:

```spice
Ideal diode Ron sweep
V1 in 0 5
D1 in 0 did
.model did D(Ron=2 Roff=1e9 Vfwd=1)
.op
.step D did(Ron) LIST 2 4
.save @D1[i]
.end
```

The first operating point uses `Ron=2`, so the current is approximately:

$$
\frac{5 - 1}{2} = 2\,\text{A}
$$

The second operating point uses `Ron=4`, so the current is approximately:

$$
\frac{5 - 1}{4} = 1\,\text{A}
$$

Stepped model values are applied as simulation-local ideal-diode parameter overlays. After a stepped simulation finishes, the shared model parameter set is restored to its original value.

For binned models, the sweep target can use either the requested base model name or the concrete selected model name:

```spice
Binned ideal diode Ron sweep
V1 in 0 5
D1 in 0 did L=0.5 W=5
.model did.fast D(Ron=2 Roff=1e9 Vfwd=1 Lmin=0.1 Lmax=1 Wmin=1 Wmax=10)
.model did.slow D(Ron=8 Roff=1e9 Vfwd=1 Lmin=1 Lmax=10 Wmin=10 Wmax=100)
.op
.step D did.fast(Ron) LIST 2 4
.save @D1[i]
.end
```

Here `D1` selects `did.fast`, and the sweep steps that selected model's `Ron`.

**Part 2 of 4** · [Overview](ideal-diode.md#guide-chapters) · [Previous — Setup and first clamp](ideal-diode.md) · [Next — Diode equations](ideal-diode-equations.md)
