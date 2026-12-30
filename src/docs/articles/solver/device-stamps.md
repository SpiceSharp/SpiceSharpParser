# Controlled Sources and Device Stamps

[Solver guide](../spicesharp-architecture.md) · [All chapters](../spicesharp-architecture.md#chapters) · Chapter 15 of 16

Use the [stamp notation](stamps.md#stamp-notation) to read the entries each
device adds to the circuit matrix and its right-hand side (RHS).

**Try [Lab 3](labs/solver-lab-03-controlled-sources-junior-guide.md)**
Write the voltage constraint for E1. Predict what happens to the feedback term when you
swap its control nodes.

| Look up | Device |
| --- | --- |
| Controlled sources | [G](#g-voltage-controlled-current-source), [E](#e-voltage-controlled-voltage-source), [F](#f-current-controlled-current-source), [H](#h-current-controlled-voltage-source), [behavioral B](#b-behavioral-source) |
| Semiconductor models | [Diode](#d-diode), [BJT](#q-bipolar-junction-transistor), [JFET](#j-jfet), [MOSFET](#m-mosfet) |
| Other components | [Switches](#s-and-w-controlled-switches), [transmission line](#t-lossless-transmission-line), [Laplace sources](#laplace-sources), [subcircuit](#x-subcircuit-instance) |

## G: Voltage-Controlled Current Source

A VCCS outputs current from `p` to `n` controlled by `v(cp,cn)`:

$$
i = g_m\left(V(cp) - V(cn)\right)
$$

Unknowns: none beyond output and control node voltages.

Stamp shape:

| Location | Add |
|----------|-----|
| `Y[p,cp]` | $+g_m$ |
| `Y[p,cn]` | $-g_m$ |
| `Y[n,cp]` | $-g_m$ |
| `Y[n,cn]` | $+g_m$ |

No extra branch unknown is required because the output is a current source.

Beginner takeaway: a VCCS is a current source whose value is controlled by a voltage
somewhere else in the circuit.

## E: Voltage-Controlled Voltage Source

A VCVS enforces:

$$
V(p) - V(n) = \text{gain}\left(V(cp) - V(cn)\right)
$$

Unknowns: one output branch current, `b = I(E)`.

Stamp shape:

| Location | Add |
|----------|-----|
| `Y[p,b]` | $+1$ |
| `Y[n,b]` | $-1$ |
| `Y[b,p]` | $+1$ |
| `Y[b,n]` | $-1$ |
| `Y[b,cp]` | $-\text{gain}$ |
| `Y[b,cn]` | $+\text{gain}$ |

The branch row expresses:

$$
V(p) - V(n) - \text{gain}\left(V(cp) - V(cn)\right) = 0
$$

Beginner takeaway: a VCVS is a voltage source whose voltage is controlled by another
voltage. Because its output is a voltage source, it needs a branch-current unknown.

## F: Current-Controlled Current Source

A CCCS outputs current from `p` to `n` controlled by another branch current `I(bc)`:

$$
i = \text{gain}\,I(bc)
$$

Unknowns: none for the CCCS itself; it reads an existing controlling branch current
`bc`.

Stamp shape:

| Location | Add |
|----------|-----|
| `Y[p,bc]` | $+\text{gain}$ |
| `Y[n,bc]` | $-\text{gain}$ |

The controlling current is normally the current through a voltage source or another
MNA branch-current variable.

Beginner takeaway: a CCCS is a current source controlled by a measured current somewhere
else.

## H: Current-Controlled Voltage Source

A CCVS enforces:

$$
V(p) - V(n) = r_{\text{trans}}I(bc)
$$

Unknowns: one output branch current, `b = I(H)`, plus an existing controlling branch
current `bc`.

Stamp shape:

| Location | Add |
|----------|-----|
| `Y[p,b]` | $+1$ |
| `Y[n,b]` | $-1$ |
| `Y[b,p]` | $+1$ |
| `Y[b,n]` | $-1$ |
| `Y[b,bc]` | $-r_{\text{trans}}$ |

The branch row expresses:

$$
V(p) - V(n) - r_{\text{trans}}I(bc) = 0
$$

Beginner takeaway: a CCVS is a voltage source controlled by a current somewhere else.
Because its output is voltage-defined, it needs its own branch-current unknown.

## B: Behavioral Source

Behavioral sources can be voltage or current outputs with expressions. The expression
can depend on voltages, currents, parameters, time, frequency, and functions supported
by the parser and the current `SpiceSharpBehavioral` dependency, which is 3.2.0 in this
repository.

Unknowns: a behavioral current output usually adds none; a behavioral voltage output
adds a branch-current unknown like an independent voltage source.

For a behavioral current source:

$$
i = f(x)
$$

At a Newton iteration, the engine can linearize the expression around the current
solution:

$$
i(x) \approx f(x_0) + J(x - x_0)
$$

where `J` contains partial derivatives with respect to referenced variables. The
Jacobian terms are stamped into `Y`; the residual/equivalent source term is stamped
into `rhs`.

For a behavioral voltage source, MNA also needs a branch-current unknown because the
output is voltage-defined. The branch row enforces the expression result as a voltage
constraint.

For expressions that are purely constant at a point, the stamp may reduce to an
ordinary independent source. For expressions with `TIME`, dynamic functions, table
lookups, or `LAPLACE`, the load can change at each timestep or frequency point.

Stamp shape: expression derivatives go into `Y`; the evaluated constant/residual part
goes into `rhs`; voltage-output forms also add a voltage-source branch equation.

Beginner takeaway: behavioral sources are programmable sources. The expression is code
that computes a voltage or current from circuit variables.

## D: Diode

A diode is nonlinear:

$$
i = I_s\left(e^{v_d/(nV_t)} - 1\right)
$$

Unknowns: none beyond the diode terminal node voltages for the basic diode equation.

Newton iteration replaces it with a local conductance and equivalent current source:

$$
\begin{aligned}
g_d &= \left.\frac{di}{dv}\right|_{\text{current guess}} \\
i_{\text{eq}} &= i(v_{\text{guess}}) - g_dv_{\text{guess}} \\
i &\approx g_dv_d + i_{\text{eq}}
\end{aligned}
$$

Matrix stamp for `gd` is resistor-like:

| Location | Add |
|----------|-----|
| `Y[p,p]` | $+g_d$ |
| `Y[p,n]` | $-g_d$ |
| `Y[n,p]` | $-g_d$ |
| `Y[n,n]` | $+g_d$ |

RHS stamp for the equivalent diode current from `p` to `n`:

| Location | Add |
|----------|-----|
| `rhs[p]` | $-i_{\text{eq}}$ |
| `rhs[n]` | $+i_{\text{eq}}$ |

Junction capacitance and charge storage contribute additional dynamic stamps in AC and
transient analyses.

Compared with the [nonlinear `Q=` capacitor](nonlinear-transient.md),
the basic diode current is
only a Newton-linearized algebraic current. Diode model charge terms are the part
that bring in capacitor-like integration history.

Beginner takeaway: a diode is not linear. SpiceSharp repeatedly replaces it with a local
"resistor plus current source" approximation until the answer stops changing too much.
The local resistor value is `gd`; the local current-source correction is `ieq`. On each
Newton iteration, both are recomputed from the latest diode voltage guess.

## Q: Bipolar Junction Transistor

A BJT model is nonlinear and model-dependent. It is not one fixed stamp like a resistor.

Unknowns: terminal node voltages, plus any model-created internal node variables.

At each operating point guess, the model computes local small-signal quantities such as:

- base-emitter conductance,
- base-collector conductance,
- controlled collector current terms,
- output conductance,
- junction capacitances,
- charge-storage terms,
- equivalent RHS residual currents.

Those quantities form a local Jacobian over the transistor pins:

```text
collector, base, emitter, optional substrate/internal nodes
```

The biasing stamp adds conductances and controlled-source terms to `Y`, plus equivalent
currents to `rhs`. AC uses the linearized small-signal model around the operating point.
Transient adds capacitance and charge companion terms through the integration method.

Stamp shape: model derivatives form a multi-terminal local Jacobian; residual currents
and charge-history terms go into `rhs`.

Beginner takeaway: a BJT is a nonlinear multi-terminal device. Do not look for one simple
stamp; the model computes many local derivatives and equivalent sources.

## J: JFET

A JFET is also nonlinear and model-dependent. Its stamp is built from local derivatives
of drain current and gate junction currents.

Unknowns: terminal node voltages, plus any model-created internal variables.

Conceptually, each Newton iteration loads:

- channel conductance terms between drain and source,
- transconductance controlled by gate-source voltage,
- gate junction conductance and equivalent current,
- capacitance terms in AC/transient,
- residual current terms on the RHS.

The exact coefficients depend on the selected JFET model and current operating region.

Stamp shape: local derivatives go into `Y`; equivalent currents and dynamic history
terms go into `rhs`.

Beginner takeaway: a JFET is model-dependent. Its stamp changes with the operating
point.

## M: MOSFET

MOSFETs have the richest model-dependent stamps. Depending on the model and operating
region, their local Jacobian can include many effects.

Unknowns: terminal node voltages, plus model-created internal variables when the model
needs them.

Common local terms include:

- drain-source output conductance,
- gate transconductance,
- body-effect transconductance,
- bulk diode conductances and equivalent currents,
- terminal capacitances,
- charge conservation terms,
- optional internal node terms.

The biasing matrix receives partial derivatives of terminal currents with respect to
terminal voltages. The RHS receives residual currents so the linearized system matches
the nonlinear equations at the current guess. AC uses the small-signal linearization.
Transient uses charge/capacitance companion models.

Stamp shape: the model loads a multi-terminal Jacobian, equivalent residual currents,
and charge/capacitance companion terms.

Beginner takeaway: a MOSFET is the most complex common device here. The matrix entries
come from the model's derivatives, not from one universal four-entry stamp.

## S And W: Controlled Switches

Voltage-controlled switches (`S`) and current-controlled switches (`W`) behave like a
conductance that changes based on a control value.

Unknowns: none for voltage-controlled switches; current-controlled switches read an
existing controlling branch current.

Conceptually:

$$
\begin{aligned}
g &= \frac{1}{R_{\text{on}}} && \text{when on} \\
g &= \frac{1}{R_{\text{off}}} && \text{when off}
\end{aligned}
$$

Stamp shape: after the control value picks or blends an effective conductance, the
switch stamps like a resistor:

| Location | Add |
|----------|-----|
| `Y[p,p]` | $+g$ |
| `Y[p,n]` | $-g$ |
| `Y[n,p]` | $-g$ |
| `Y[n,n]` | $+g$ |

The [voltage switch](../voltage-switch.md) and [current switch](../current-switch.md)
references distinguish the hysteresis models (`SW`, `CSW`) from the
smooth models (`VSWITCH`, `ISWITCH`). Abrupt state changes can make Newton
iteration harder because the matrix changes sharply at a threshold.

## T: Lossless Transmission Line

A transmission line is not just a static resistor-like stamp. It relates present
terminal behavior to delayed wave history:

$$
\text{delay} = \frac{\text{length}}{\text{propagation velocity}}
$$

Unknowns: behavior-specific terminal and internal variables as needed for the line
model.

In transient analysis, the line uses history buffers and characteristic impedance to
inject delayed wave contributions. It behaves like a dynamic two-port whose RHS and
effective terminal relations depend on previous accepted time points.

In frequency-domain analysis, the line can be represented by frequency-dependent
two-port relationships. The exact stamp is behavior-specific and depends on line
parameters, delay, and characteristic impedance.

Stamp shape: delayed-history terms feed the RHS and effective two-port relations; AC
uses frequency-dependent two-port terms.

Beginner takeaway: a transmission line has delay. It cannot be explained as one static
resistor/capacitor/inductor stamp.

## Laplace Sources

Laplace transfer sources implement:

$$
\text{output}(s) = H(s)\,\text{input}(s)
$$

where `H(s)` is a rational transfer function:

$$
H(s) = \frac{\text{numerator}(s)}{\text{denominator}(s)}
$$

Unknowns: depends on the source kind. Voltage-output forms need a branch-current
unknown; dynamic transient realization can add internal state variables.

In AC, this is naturally frequency-domain: evaluate $H(j\omega)$ and stamp the equivalent
controlled-source relationship.

In transient analysis, the transfer function needs state realization or equivalent
dynamic behavior. The source contributes extra internal state equations or companion
terms so the time-domain output follows the transfer function. Delay options add
history-buffer behavior.

The exact matrix shape depends on voltage-controlled versus current-controlled input
and voltage versus current output:

| Kind | MNA shape |
|------|-----------|
| Voltage output | Needs a branch-current unknown, like a voltage source. |
| Current output | Stamps current into output node KCL rows. |
| Voltage input | Reads `V(cp,cn)` as the control variable. |
| Current input | Reads another branch-current variable as the control variable. |

Stamp shape: AC evaluates the transfer function directly; transient analysis uses a
state realization or companion terms plus optional delay history.

Beginner takeaway: a Laplace source is a dynamic filter block inside the circuit. In AC,
it is evaluated as a frequency response. In transient analysis, it needs internal state.

## X: Subcircuit Instance

A subcircuit does not have its own physical matrix stamp. It is a hierarchy and naming
mechanism.

Unknowns: none directly for the `X` instance; expanded internal devices create whatever
node, branch, and internal variables they need.

When subcircuits are expanded, internal devices receive generated names and internal
nodes are mapped into the parent circuit namespace. Then each internal resistor,
source, transistor, capacitor, and other component stamps the global matrix normally.

The important idea is:

```text
X instance stamp = sum of stamps from expanded internal components
```

Stamp shape: the instance contributes the sum of its expanded internal component stamps.

Beginner takeaway: a subcircuit is like a function call or component macro. It does not
solve separately; its inside parts are mapped into the parent circuit.

---

[← Inductor and Coupling Stamps](inductors.md) · [All chapters](../spicesharp-architecture.md#chapters) · [→ Source Code Reading Map](source-map.md)
