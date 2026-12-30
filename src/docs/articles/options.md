# .OPTIONS Statement

Use `.OPTIONS` to change how the simulator solves a circuit. Start with
the defaults, then change one setting at a time and compare the results.

| What you want to check | Where to start |
|---|---|
| A short pulse is missing from the output | Reduce the maximum step in [`.TRAN`](tran.md#syntax). |
| The operating point fails to converge | Check DC paths to ground and [initial guesses](nodeset.md) before increasing `ITL1`. |
| The result may depend on the integration method | Compare `METHOD=TRAP` with `METHOD=GEAR` using the same circuit and time settings. |
| A run should use a different ambient temperature | Set `TEMP` in degrees Celsius. Use `TNOM` for the model's reference temperature. |

## Typical Usage

```spice
RC charging with tighter tolerances
V1 IN 0 1
R1 IN OUT 1k
C1 OUT 0 1u
.IC V(OUT)=0
.OPTIONS METHOD=TRAP RELTOL=1e-6 ABSTOL=1e-15
.TRAN 1u 1m 1u
.SAVE V(OUT)
.END
```

After 1 ms, `V(OUT)` should be about 0.632 V. The explicit `METHOD=TRAP`
also passes the specified tolerances to the adaptive integrator.

Try removing the `.OPTIONS` line and comparing the final voltage. For this
simple circuit both runs should give about 0.632 V. Tighter tolerances can
increase the amount of work the solver does even if the displayed digits
stay the same.

## Syntax

```
.OPTIONS <option>=<value> [<option2>=<value2> ...] [KEEPOPINFO]
.OPTIONS KEEPOPINFO
```

## Examples

```spice
.OPTIONS RELTOL=1e-4 ABSTOL=1e-14
.OPTIONS TEMP=85 METHOD=GEAR
.OPTIONS ITL1=500 ITL2=100
.OPTIONS SEED=12345
```

## Supported Options

### Tolerances

The reader applies these biasing settings to `.OP`, `.DC`, `.AC` and `.TRAN`.
The `.NOISE` reader uses the engine defaults.

| Option | Description | Default |
|--------|-------------|---------|
| `ABSTOL=<value>` | Absolute current tolerance | 1e-12 |
| `RELTOL=<value>` | Relative tolerance | 1e-3 |
| `GMIN=<value>` | Minimum conductance | 1e-12 |

The default `RELTOL=1e-3` means a relative tolerance of 0.1% in the
solver's convergence checks. It does not guarantee that each reported
voltage is within 0.1% of the exact result. `ABSTOL` gives a current
tolerance in amperes for values close to zero.

### Iteration Limits

| Option | Description |
|--------|-------------|
| `ITL1=<int>` | DC operating point max iterations |
| `ITL2=<int>` | DC sweep max iterations |

The parser accepts `ITL4` and `ITL5`, but neither changes the transient
iteration limit in the built-in simulation factories.

### Temperature

| Option | Description |
|--------|-------------|
| `TEMP=<celsius>` | Simulation temperature |
| `TNOM=<celsius>` | Nominal/reference temperature for models |

### Integration Method

| Option | Description |
|--------|-------------|
| `METHOD=TRAP` or `METHOD=TRAPEZOIDAL` | Adaptive trapezoidal integration (default) |
| `METHOD=GEAR` | Adaptive Gear integration |
| `METHOD=EULER` | Fixed-step backward Euler using the first `.TRAN` argument |

See [Transient Integration Methods](transient-integration-methods.md) for how
these settings change the device equations at each step.

### Random / Monte Carlo

| Option | Description |
|--------|-------------|
| `SEED=<int>` | Random number seed |
| `DISTRIBUTION=<name>` | Default probability distribution in the reader |
| `CDFPOINTS=<int>` | Interpolation points for the cumulative distribution function (CDF) (minimum 4) |
| `NORMALLIMIT=<value>` | Normal distribution limit |

For [Monte Carlo](mc.md) model tolerances, choose the distribution explicitly
with `DEV/triangle 10%` or `LOT/triangle 10%` after defining
[`.DISTRIBUTION triangle`](distribution.md). The random generator cloned for
each simulation does not inherit `.OPTIONS DISTRIBUTION=triangle`, so a bare
`DEV 10%` can still use the uniform distribution.

### Solver and output

| Option | Description |
|--------|-------------|
| `LOCALSOLVER=on` or `LOCALSOLVER=off` | Enable or disable the local solver for subcircuits. Use lowercase `on` to enable it. |
| `KEEPOPINFO` | Preserve operating-point information in AC analysis. This flag takes no value. |

In LTspice mode, viewer settings such as `plotwinsize` and `numdgt` produce
warnings and are ignored. Unsupported solver options such as `cshunt` and
`gshunt` produce errors.

<a id="mna-view"></a>

## How the settings affect the solver

These settings affect how the solver builds and checks the equations
of modified nodal analysis (MNA).

| Option family | MNA effect |
|---------------|------------|
| Tolerances | Decide when Newton voltage/current changes and residuals are small enough. |
| Iteration limits | Bound how many times the matrix may be reloaded and solved. |
| `METHOD=...` | Changes transient companion-model coefficients and history terms. |
| `GMIN` | Adds or limits tiny conductance paths used to help numerical conditioning. |

For example, switching to `METHOD=GEAR` changes the contributions of
capacitors and inductors to both the matrix and the right-hand side of
the transient equations.

For the underlying matrix algorithm, see
[How SpiceSharp Solves Circuits](solver/mna.md#modified-matrix-algorithm-step-by-step).
For a detailed explanation of Newton iteration, Jacobians, residuals, and
convergence, see
[Newton Iteration In Detail](solver/newton.md#newton-iteration-in-detail).
