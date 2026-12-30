# Ideal diode current and conductance

**Part 3 of 4** · [Overview](ideal-diode.md#guide-chapters) · [Previous — Examples and sweeps](ideal-diode-examples.md) · [Next — Implementation](ideal-diode-implementation.md)

A diode with `Ron=2` and `Vfwd=1` carries [about 1 A at 3 V](ideal-diode-examples.md#forward-conduction).
The solver also needs the slope of that current curve. In this example,
a small increase of 10 mV raises the current by 5 mA, giving a slope of
0.5 S. See how the slope changes at a threshold or near a current limit.

<a id="mna-view"></a>

## How the solver follows the active part of the curve

The current through the ideal diode depends on its voltage at this
instant. To include it in [modified nodal analysis](solver/mna.md#modified-nodal-analysis)
(MNA), the solver approximates the current curve near its latest voltage
estimate with a straight line.

$$
i \approx g_d v + i_{\text{eq}}
$$

The slope $g_d$ is the local conductance. The offset $i_{\text{eq}}$
makes the line pass through the current estimate. SpiceSharp updates
both during each Newton iteration. The diode itself stores no charge,
so a transient solve needs no history for this model.

For the exact matrix entries, see [Biasing Stamp](ideal-diode-implementation.md#biasing-stamp).

## Current Law

The model first finds the current in one diode cell. It then
[scales that result](ideal-diode-examples.md#parameter-scaling) for series or parallel cells.

### Local Evaluation Algorithm

The implementation for this section lives in [`IdealDiodeEquation`](../../SpiceSharpParser.CustomComponents/IdealDiodes/IdealDiodeEquation.cs). The method
`Evaluate(...)` does not stamp the circuit matrix. It only evaluates the local
current law for one ideal-diode cell and returns two values:

| Output | Meaning |
|--------|---------|
| `current` | Local diode current at the present voltage |
| `conductance` | Local small-signal derivative `di/dv` used by Newton iteration |

The voltage `v` is positive from anode to cathode, and positive current flows in
that same direction. The algorithm uses a line representation for each operating
region:

```text
i(v) = slope * v + intercept
```

This representation matters because the solver needs both the current and its
derivative. The line slope is already the small-signal conductance for that
region.

The local evaluation is:

```text
gon  = 1 / Ron
goff = Roff was given ? 1 / Roff : max(simulation Gmin, 0)
vf   = Vfwd was given ? Vfwd : 0

current     = goff * v
conductance = goff

if Vrev was given:
    vrev = abs(Vrev)
    rrev = Rrev was given ? Rrev : Ron
    grev = 1 / rrev

    reverse line = grev * v + (grev - goff) * vrev
    off line     = goff * v
    boundary     = -vrev

    current, conductance =
        transition(v, boundary, RevEpsilon, reverse line, off line)

forward line = gon * v + (goff - gon) * vf
off line     = goff * v
boundary     = vf

if v is past the forward boundary, or inside the forward smoothing window:
    current, conductance =
        transition(v, boundary, Epsilon, off line, forward line)

if current > 0 and Ilimit was given:
    apply tanh current limiter
else if current < 0 and RevIlimit was given:
    apply tanh current limiter
```

The order is intentional. The off line is the default because most voltages are
between reverse breakdown and forward conduction. Reverse breakdown is evaluated
before forward conduction because it only applies on the negative-voltage side.
The forward transition is evaluated last so positive forward conduction replaces
the off result when the voltage reaches the forward knee.

The transition helper is shared by both knees. It receives the line on the
low-voltage side, the line on the high-voltage side, the nominal LTspice knee,
and the optional smoothing width. For reverse breakdown, the low-voltage side is
the reverse line and the high-voltage side is the off line. For forward
conduction, the low-voltage side is the off line and the high-voltage side is
the forward line.

With finite `Roff`, the conducting lines are anchored to the off-line current at
the nominal threshold. Forward conduction is continuous with the off line at
`Vfwd`, and reverse breakdown is continuous with the off line at `-Vrev`.
LTspice keeps those nominal knees rather than moving the transition to the
mathematical intersection of the two unsmoothed lines.

With no smoothing, the transition helper simply chooses one line. With smoothing,
the epsilon value is treated as a one-sided LTspice-style width. Forward
smoothing starts at the forward boundary and extends into the forward-conduction
region. Reverse smoothing starts in reverse breakdown and ends at the reverse
boundary. The conductance ramps linearly from the left slope to the right slope,
and the current is the integral of that ramp. This keeps both current and
conductance continuous at the start and end of the smoothing window. It also
shifts the fully conducting side by half the epsilon width; for example, deep in
reverse breakdown with `RevEpsilon=e`, the approximate line becomes:

$$
i \approx \frac{v + V_{\text{rev}} + e / 2}{R_{\text{rev}}}
$$

Current limiting happens after the piecewise line and optional smoothing have
selected a raw current. The limiter is based on `tanh`, so it approaches the
limit smoothly and also scales the conductance by the derivative of the limiter.
The sign of the raw current selects the limiter: positive current uses `Ilimit`,
negative current uses `RevIlimit`, and zero current is left unchanged.

The caller, `Biasing`, handles everything outside the local cell. It divides the
internal diode voltage by `N` before calling `Evaluate(...)`, multiplies the
equivalent branch current by `M`, and scales the conductance by `M / N`. The
accepted `area` and `Rs` values are ignored electrically for LTspice parity.

The formulas below describe the same algorithm. Define:

$$
\begin{aligned}
v &= \text{voltage across one series cell} \\
V_f &=
\begin{cases}
V_{\text{fwd}}, & \text{if } V_{\text{fwd}} \text{ is given} \\
0, & \text{otherwise}
\end{cases} \\
g_{\text{on}} &= \frac{1}{R_{\text{on}}} \\
g_{\text{off}} &=
\begin{cases}
\frac{1}{R_{\text{off}}}, & \text{if } R_{\text{off}} \text{ is given} \\
G_{\text{min}}, & \text{otherwise}
\end{cases}
\end{aligned}
$$

The forward, off, and reverse-breakdown lines are:

$$
\begin{aligned}
i_{\text{on}}(v) &= g_{\text{on}} \cdot (v - V_f) + g_{\text{off}} \cdot V_f \\
i_{\text{off}}(v) &= g_{\text{off}} \cdot v \\
i_{\text{rev}}(v) &= g_{\text{rev}} \cdot (v + V_{\text{rev}}) - g_{\text{off}} \cdot V_{\text{rev}}
\end{aligned}
$$

where `i_rev(v)` is used only when `Vrev` is given, and:

$$
g_{\text{rev}} = \frac{1}{R_{\text{rev}}}
$$

If `Rrev` is omitted, `Ron` is used for `Rrev`.

Without smoothing or current limiting, the raw current is the line selected by
the present voltage:

$$
i_{\text{raw}}(v) =
\begin{cases}
i_{\text{rev}}(v), & \text{if } V_{\text{rev}} \text{ is enabled and } v < -V_{\text{rev}} \\
i_{\text{off}}(v), & \text{if } v < V_f \\
i_{\text{on}}(v), & \text{otherwise}
\end{cases}
$$

The small-signal conductance is the derivative of the selected line:

$$
g_{d,\text{raw}} = \frac{d i_{\text{raw}}}{d v}
$$

So the unsmoothed conductance is usually one of:

$$
g_{d,\text{raw}} \in \{g_{\text{rev}}, g_{\text{off}}, g_{\text{on}}\}
$$

The forward transition point is the nominal LTspice threshold:

$$
v_{\text{fwd,boundary}} = V_{\text{fwd}}
$$

The forward line is shifted by the off-line current at `Vfwd`, so finite `Roff`
adds a small term:

$$
i_{\text{on}}(v) = \frac{v - V_{\text{fwd}}}{R_{\text{on}}}
    + \frac{V_{\text{fwd}}}{R_{\text{off}}}
$$

### Reverse Breakdown

Reverse breakdown is enabled by `Vrev`. `Vrev` is a magnitude, so this model starts reverse breakdown near:

$$
v = -V_{\text{rev}}
$$

The reverse breakdown region is approximately:

$$
i \approx \frac{v + V_{\text{rev}}}{R_{\text{rev}}}
$$

The reverse transition point is the nominal LTspice threshold:

$$
v_{\text{rev,boundary}} = -V_{\text{rev}}
$$

The reverse line is shifted by the off-line current at `-Vrev`, so finite
`Roff` adds a small term:

$$
i_{\text{rev}}(v) = \frac{v + V_{\text{rev}}}{R_{\text{rev}}}
    - \frac{V_{\text{rev}}}{R_{\text{off}}}
$$

Example:

```spice
.model clamp D(Ron=2 Roff=1e9 Vfwd=1 Vrev=2 Rrev=4)
```

At `v = -6 V`, the approximate reverse current is:

$$
i \approx \frac{-6 + 2}{4} = -1\,\text{A}
$$

### Current Limiting

`Ilimit` and `RevIlimit` smoothly limit forward and reverse current. The limiter uses a `tanh` shape, so it approaches the limit gradually instead of clipping with a hard corner.

Forward current limit:

```spice
.model did D(Ron=0.1 Roff=1e9 Vfwd=0.7 Ilimit=10)
```

Reverse current limit:

```spice
.model did D(Ron=0.1 Roff=1e9 Vfwd=0.7 Vrev=20 RevIlimit=2)
```

The smooth limiter also reduces the small-signal conductance as the current approaches the limit.

Let `i0` and `gd0` be the current and conductance after the piecewise line and
optional smoothing, but before current limiting. The forward limiter uses this
shape:

$$
\begin{aligned}
i_{\text{limited}} &= I_{\text{limit}} \cdot \tanh\left(\frac{i_0}{I_{\text{limit}}}\right) \\
g_{d,\text{limited}} &= g_{d0} \cdot \left(1 - \tanh^2\left(\frac{i_0}{I_{\text{limit}}}\right)\right)
\end{aligned}
$$

The reverse limiter uses the same equation with `RevIlimit`. Because reverse
current is negative, $\tanh(i_0 / I_{\text{rev-limit}})$ is also negative.

### Transition Smoothing

`Epsilon` and `RevEpsilon` smooth the forward and reverse transitions. A value
of zero gives a sharp piecewise transition. A positive value ramps the slope over
a one-sided LTspice-style voltage window next to the transition.

```spice
.model did D(Ron=0.1 Roff=1e9 Vfwd=0.7 Epsilon=10m)
```

For any smoothed transition, let the left line be:

$$
i_{\text{left}}(v) = a_{\text{left}} \cdot v + b_{\text{left}}
$$

and the right line be:

$$
i_{\text{right}}(v) = a_{\text{right}} \cdot v + b_{\text{right}}
$$

For the forward transition, the left line is `i_off(v)` and the right line is
`i_on(v)`. For the reverse transition, the left line is `i_rev(v)` and the
right line is `i_off(v)`.

With smoothing width `e`, the forward smoothing window is:

$$
\begin{aligned}
v_{\text{start}} &= v_{\text{boundary}} \\
v_{\text{end}} &= v_{\text{boundary}} + e
\end{aligned}
$$

The reverse smoothing window is:

$$
\begin{aligned}
v_{\text{start}} &= v_{\text{boundary}} - e \\
v_{\text{end}} &= v_{\text{boundary}}
\end{aligned}
$$

Inside that window:

$$
\begin{aligned}
d &= v - v_{\text{start}} \\
i(v) &= i_{\text{left}}(v_{\text{start}})
    + a_{\text{left}} \cdot d
    + \frac{(a_{\text{right}} - a_{\text{left}}) \cdot d^2}{2e} \\
g_d(v) &= a_{\text{left}} + \frac{(a_{\text{right}} - a_{\text{left}}) \cdot d}{e}
\end{aligned}
$$

Outside the window, the model uses the normal left or right line.

For the fully conducting side of a smoothed transition, the straight line is
shifted by half the epsilon width so it joins the ramp continuously. With tiny
`Roff`, this means the deep forward region is approximately:

$$
i \approx \frac{v - V_{\text{fwd}} - Epsilon / 2}{R_{\text{on}}}
$$

and the deep reverse region is approximately:

$$
i \approx \frac{v + V_{\text{rev}} + RevEpsilon / 2}{R_{\text{rev}}}
$$

Use smoothing when a hard corner causes convergence problems in DC or transient operating-point iterations.

**Part 3 of 4** · [Overview](ideal-diode.md#guide-chapters) · [Previous — Examples and sweeps](ideal-diode-examples.md) · [Next — Implementation](ideal-diode-implementation.md)
