# Measuring Waveform Statistics and Calculating Results

[Measurement guide](meas.md) · [Measurement windows](meas.md#fromto-windowing) · [Reading results in C#](meas.md#accessing-results-in-c)

Choose which part of the waveform to measure with `FROM` and `TO`. For
example, skip the startup of an oscillator before measuring its amplitude.

- Find the [maximum](#max--maximum-value), [minimum](#min--minimum-value) or [peak-to-peak range](#pp--peak-to-peak).
- Compare the [average](#avg--average-value) with the [root mean square](#rms--root-mean-square).
- Measure an [integral](#integ--integration) or a [slope](#deriv--derivative-at-a-point).
- [Combine earlier results](#param--computed-expression) in a formula.

## MAX — Maximum Value

**Purpose:** Find the largest value a signal reaches during the simulation (or within a `FROM`/`TO` window).

```spice
* RC charge toward 10V — MAX should approach 10V
V1 IN 0 10.0
R1 IN OUT 10k
C1 OUT 0 1u
.IC V(OUT)=0.0
.TRAN 1e-5 50e-3

.MEAS TRAN vmax MAX V(OUT)
.END
```

Expect about 9.93 V after five time constants.

With a window — only consider data between 5 µs and 15 µs:

```spice
.MEAS TRAN vmax_window MAX V(OUT) FROM=5e-6 TO=15e-6
```

---

## MIN — Minimum Value

**Purpose:** Find the smallest value a signal reaches.

```spice
* RC charge from 0V — MIN is the starting value
V1 IN 0 10.0
R1 IN OUT 10k
C1 OUT 0 1u
.IC V(OUT)=0.0
.TRAN 1e-5 50e-3

.MEAS TRAN vmin MIN V(OUT)
.END
```

**Expected result:** < 0.1 V (the initial voltage near 0 V).

---

## AVG — Average Value

**Purpose:** Compute the time-weighted average of a signal using trapezoidal integration:

$$
\text{AVG} =
\frac{1}{t_{\text{end}} - t_{\text{start}}}
\int_{t_{\text{start}}}^{t_{\text{end}}} V(t)\,dt
$$

### Example 1 — DC voltage across a resistor divider

A voltage divider creates a steady 5 V at node MID. The average should equal 5 V:

```spice
* Resistor divider: V(MID) = 10V * 10k / (10k + 10k) = 5V
V1 IN 0 10.0
R1 IN MID 10k
R2 MID 0 10k
.TRAN 1e-7 10e-6

.MEAS TRAN vavg_dc AVG V(MID)
.END
```

**Expected result:** 5.0 V.

### Example 2 — Average over a window

```spice
* Constant 5V source — average over 2µs to 8µs is still 5V
V1 OUT 0 5.0
R1 OUT 0 1k
.TRAN 1e-8 10e-6

.MEAS TRAN vavg_win AVG V(OUT) FROM=2e-6 TO=8e-6
.END
```

---

## RMS — Root Mean Square

**Purpose:** Compute the RMS value of a signal using trapezoidal integration:

$$
\text{RMS} =
\sqrt{
\frac{1}{t_{\text{end}} - t_{\text{start}}}
\int_{t_{\text{start}}}^{t_{\text{end}}} V(t)^2\,dt
}
$$

### Example — RMS of a sine wave

For a sine wave with amplitude $A$, the RMS value is $A / \sqrt{2}$:

```spice
* 5V amplitude sine at 1MHz — RMS should be ~3.536V
V1 OUT 0 SIN(0 5 1MEG)
R1 OUT 0 1k
.TRAN 1n 10u 5n

* Average over eight complete cycles
.MEAS TRAN vrms RMS V(OUT) FROM=1e-6 TO=9e-6
.END
```

**Expected result:** approximately $3.536\,\text{V}$
($5/\sqrt{2} \approx 3.536$).

---

## PP — Peak-to-Peak

**Purpose:** Compute `MAX − MIN` in a single measurement. Useful for measuring the full swing of a signal.

```spice
* 5V square wave — PP should be 5V
V1 OUT 0 PULSE(0 5 0 1n 1n 5e-6 10e-6)
R1 OUT 0 1k
.TRAN 1e-8 30e-6

.MEAS TRAN vpp PP V(OUT)
.END
```

**Expected result:** 5.0 V (max = 5 V, min = 0 V).

---

## INTEG — Integration

**Purpose:** Compute the trapezoidal integral of a signal over time:

$$
\text{INTEG} =
\int_{t_{\text{start}}}^{t_{\text{end}}} V(t)\,dt
$$

The result has units of signal unit times time unit. For example, integrating a
voltage in volts over seconds gives volt-seconds.

### Example 1 — Integral of a constant voltage

```spice
* 5V for 10µs → integral = 5V × 10µs = 50µV·s
V1 OUT 0 5.0
R1 OUT 0 1k
.TRAN 1e-8 10e-6

.MEAS TRAN vt_integral INTEG V(OUT) FROM=0 TO=10e-6
.END
```

**Expected result:** $50 \times 10^{-6}\,\text{V}\cdot\text{s}$.

### Example 2 — Integral over a sub-window

```spice
* Only integrate from 2µs to 8µs → 5V × 6µs = 30µV·s
.MEAS TRAN vt_win INTEG V(OUT) FROM=2e-6 TO=8e-6
```

---

## DERIV — Derivative at a Point

Estimate the slope from the interval containing the requested point. Near an
interior sample the evaluator can use the two neighboring samples for a central
difference. Outside the data range it uses the nearest interval's slope.

```text
* At a specific point
.MEAS <analysis> <name> DERIV <signal> AT=<x>

* At the point where a condition is met
.MEAS <analysis> <name> DERIV <signal> WHEN <condition_signal>=<value> [<edge>] [TD=<t>]
```

### Example 1 — Slope of a linear ramp

A PWL source ramps from 0 V to 10 V over 10 us. The slope is constant:

$$
\frac{10\,\text{V}}{10\times10^{-6}\,\text{s}} = 10^6\,\text{V/s}
$$

```spice
* Linear ramp: 0V at t=0, 10V at t=10µs → slope = 1MV/s
V1 OUT 0 PWL(0 0 10e-6 10)
R1 OUT 0 1k
.TRAN 1e-8 10e-6

.MEAS TRAN slope DERIV V(OUT) AT=5e-6
.END
```

**Expected result:** $1 \times 10^6\,\text{V/s}$.

### Example 2 — Derivative at a threshold crossing (DERIV with WHEN)

Compute the slope of V(OUT) at the moment it crosses 5 V:

```spice
* RC charge — derivative when V(OUT) reaches 5V
V1 IN 0 10.0
R1 IN OUT 10k
C1 OUT 0 1u
.IC V(OUT)=0.0
.TRAN 10u 50m 10u

.MEAS TRAN slope_at_5v DERIV V(OUT) WHEN V(OUT)=5
.END
```

**Expected result:** approximately $500\,\text{V/s}$. At
$t = \tau\ln 2$, the slope is:

$$
\frac{10}{\tau}\cdot e^{-\ln 2}
= \frac{10}{0.01}\cdot 0.5
= 500
$$

---

## PARAM — Computed Expression

**Purpose:** Evaluate an arbitrary arithmetic expression that references the results of previously defined measurements. This lets you compute derived quantities like ratios, differences, or more complex formulas.

**Syntax:**
```
.MEAS <analysis> <name> PARAM='<expression>'
```

> **Important:** PARAM measurements must appear **after** the measurements they reference, because results are computed in order.

Each execution and each `.STEP` point starts with its own measurement results. If a
measurement fails, a `PARAM` expression that uses it also fails, even when a circuit
parameter has the same name. Independent measurements continue to run.

### Example 1 — Ratio of max to min

```spice
* Square wave between 2V and 8V
V1 OUT 0 PULSE(2 8 0 1n 1n 5e-6 10e-6)
R1 OUT 0 1k
.TRAN 1e-8 30e-6

* First, measure max and min
.MEAS TRAN vmax MAX V(OUT)
.MEAS TRAN vmin MIN V(OUT)

* Then compute derived quantities using their names
.MEAS TRAN ratio PARAM='vmax/vmin'
.MEAS TRAN span PARAM='vmax-vmin'
.END
```

**Expected results:** `ratio` = 8/2 = 4.0, `span` = 8 − 2 = 6.0.

### Example 2 — More complex expressions

```spice
.MEAS TRAN vmax MAX V(OUT)
.MEAS TRAN vmin MIN V(OUT)

* You can use standard math operators
.MEAS TRAN midpoint PARAM='(vmax+vmin)/2'
.MEAS TRAN pct_swing PARAM='100*(vmax-vmin)/vmax'
```

For delays or values at a specific instant, see [timing and sampled values](meas-timing.md).
