# How SpiceSharp Solves Circuits: Junior Developer Guide

[17 Interactive Under-the-Hood Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [Start Lab 1: MNA Stamps Playground →](../interactive/solver-lab-01-mna-stamps.html) · [All 16 Reference Chapters](#chapters)

How does a line such as `R1 IN OUT 1k` turn into a voltage on the
screen? Follow the [6 V divider](netlist-basics.md) through one
operating-point calculation — or jump straight into our **[17 offline interactive HTML solver playgrounds & junior guides](spicesharp-under-the-hood-junior-labs.md)** to build MNA matrices, play the Markowitz sparse `LU` fill-in game, toggle `pnjlim` ON/OFF, compare `FixedTrap` vs. L-stable `Gear / BDF2`, stream live adaptive `.TRAN` on a `48 kHz` clock, inspect `.NOISE` adjoint `Yᵀ` sweeps, and build a 5-behavior custom audio component!

![The 6 V source fixes IN. The unknown voltage OUT is at the junction of R1 and R2. The bottom rail is ground.](../figures/netlist-basics-schematic.svg)

1. **Read the circuit.** SpiceSharpParser creates two resistors and a
   voltage source. Both resistors refer to the same node, `OUT`.
2. **Choose the unknown.** The source fixes `IN` at 6 V and ground is
   0 V. Call the voltage at `OUT` *v*.
3. **Balance the currents.** All current arriving through `R1` must leave
   through `R2`. By Ohm's law, current is voltage drop divided by resistance.
   This gives `(6 − v) / 1000 = v / 2000`.
4. **Solve and report.** Multiplying by 2,000 gives `12 − 2v = v`,
   so **`V(OUT) = 4 V`**. Substituting 4 V into either side gives 2 mA.
   The [`.OP` program](op.md#c-api) shows how to read a voltage in C#.

Here we could solve for one unknown by hand. SpiceSharp keeps the
equations for all the nodes and voltage sources together in a **matrix**,
a table of numbers. This lets it solve for many voltages and currents at
once. Each component adds a few entries to the table. Those entries are
its **stamp**.

![The solver binds the divider devices, loads and solves their equations, then checks the result. It can repeat the solve before exporting 4 V.](../figures/solver-bias-diagram.svg)

Follow the arrows across the top and back along the middle row.
The solver sets up the circuit once. If a check fails, it can reuse the
same connections and load new numbers into the matrix.

## Illustrated solver examples

| Follow a calculation | What to look for |
| --- | --- |
| [Build a matrix](solver/mna.md#matrix-assembly-trace) | Watch each resistor and the voltage source change specific entries. |
| [Choose a pivot](solver/factorization.md#ordering-example) | Compare two ways to eliminate an unknown. One creates six extra entries. |
| [Improve a Newton guess](solver/newton.md#a-tiny-newton-example) | Follow the tangent to the next guess, then check how quickly the error falls. |
| [Solve a diode circuit](solver/linearization.md#finding-the-operating-point-by-hand) | Find the voltage where the diode and resistor carry the same current. |
| [Count matrix loads](solver/analyses.md#how-much-work-goes-into-a-sweep-point) | Compare a diode's current with the work of solving each sweep point. |
| [Follow an AC sweep](solver/analyses.md#reading-a-complex-result) | Read the real and imaginary parts of the output from one point. |
| [Compare integration methods](transient-history.md#trapezoidal-intuition) | Measure the error in a capacitor's voltage after each step. |
| [Watch a rejected step](solver/timesteps.md#a-retry-in-a-rectifier) | See which time the solver returns to when an attempted step fails. |

## How To Read This Guide

For a first reading, follow the divider from [Main Objects](#main-objects)
to [Modified Nodal Analysis](solver/mna.md#modified-nodal-analysis) and the
[linear circuit example](solver/equations.md#linear-circuit-example).
The worked example changes the supply to 10 V and keeps the resistor ratio.
Choose a question below or browse [all 16 chapters](#chapters).

| Question | Where to look |
| --- | --- |
| What does a term mean? | [Electronics vocabulary](#tiny-electronics-vocabulary) and [stamp notation](solver/stamps.md#stamp-notation) |
| What happens when I call `Execute`? | [Simulation lifecycle](solver/behaviors.md#simulation-lifecycle), [variable allocation](solver/behaviors.md#binding-and-variable-allocation) and [exports](solver/models.md#exports-and-events) |
| Where does a component add its equations? | [Behavior architecture](solver/behaviors.md#behavior-architecture), [model system](solver/models.md#model-system), [parameters](solver/models.md#parameter-system) and [component stamp atlas](solver/stamps.md#component-stamp-atlas) |
| How does SpiceSharp solve the equations? | [Core biasing algorithm](solver/analyses.md#core-biasing-algorithm) and [sparse matrix internals](solver/sparse-matrix.md#sparse-matrix-and-solver-internals) |
| Why does a simulation fail? | [Reading solver failures](solver/source-map.md#reading-solver-failures), [convergence](solver/newton.md#convergence-system) and [solver settings](solver/source-map.md#parser-configurable-solver-settings) |
| What changes between DC, AC and transient runs? | [Analysis algorithms](solver/analyses.md#analysis-algorithms), [AC linearization](solver/analyses.md#ac-small-signal-linearization) and [transient integration](solver/transient.md#transient-integration-details) |
| Why are some times missing from my results? | [Accepted and rejected timesteps](solver/timesteps.md#accepted-and-rejected-timesteps) |
| Where can I follow the implementation? | [Source code map](solver/source-map.md#source-code-reading-map), [reading trail](solver/source-map.md#one-concrete-source-reading-trail) and [custom components](solver/models.md#custom-component-extension-points) |

## Tiny Electronics Vocabulary

| Term | Plain meaning |
|------|---------------|
| Circuit | Components and the connections between them. |
| Node | A connection shared by component terminals. Points joined by an ideal wire have the same voltage. |
| Ground / `0` | The reference node, defined as 0 V. |
| Voltage | The difference in electric potential between two points, measured in volts. `V(OUT)` uses ground as the second point. |
| Current | The rate at which charge flows through a branch, measured in amperes. |
| Resistance | Opposition to current, measured in ohms. At a fixed voltage, increasing resistance reduces current. |
| Conductance | The reciprocal of resistance, $g = 1/R$. A 1 kΩ resistor has a conductance of 0.001 siemens. |
| Source | A device that sets a voltage or current, possibly in response to another signal. |
| Operating point | The steady direct-current (DC) solution. |
| Transient | How voltages and currents change over time. |
| AC | How small alternating signals behave at different frequencies around the operating point. |
| Nonlinear | A device whose slope changes with the operating point, such as a diode. |
| Newton iteration | One attempt to improve an estimate of the solution using the slopes at the current estimate. |
| Jacobian | A matrix of these local slopes, also called partial derivatives. |
| Matrix | A table of coefficients. Each row represents an equation and each column represents an unknown. |
| RHS | The right-hand side of the equations, containing the known values for this solve. |
| Stamp | The entries a component adds to the matrix and right-hand side. |

## Main Objects

The [first simulation](intro.md#quick-example) calls `SpiceCompiler.CompileText`.
It runs the parser and reader and checks their results. The circuit still
needs to be simulated.

```text
SPICE text
  → SpiceNetlistParser.ParseNetlist()  reads the statements
  → SpiceSharpReader.ReadResult()     creates the circuit and analyses
  → simulation.Execute(circuit)       runs the analysis
  → EventExportData                   lets you read each result
```

| Object | Role in the divider |
| --- | --- |
| `Circuit` | Holds the voltage source and resistors, including their node names and values. |
| Simulation | The `.OP` line requests a steady-state calculation. |
| Behavior | Each resistor's DC behavior tells the solver how current depends on the voltages at its two ends. |
| Simulation state | Holds the variables and current solution shared by those behaviors. |
| Solver | Finds the voltages and currents that satisfy all the equations together. |
| Export | Reads a requested value, such as `V(OUT)`, from that solution. |

The resistor keeps the same resistance and connections across analyses.
SpiceSharp selects the behavior for the current analysis. A capacitor
shows why this matters. It carries no current in a steady DC solution,
but its current during a transient depends on how its voltage changes.

Continue with [modified nodal analysis](solver/mna.md) to turn the divider
into a matrix, or [trace the source code](solver/source-map.md#one-concrete-source-reading-trail)
from netlist to result.

## Chapters

Each chapter can be read on its own. If you followed an older section
link, open the chapter in that row and use its headings to find the topic.

| Chapter | What you will learn |
| --- | --- |
| <a id="modified-nodal-analysis"></a><a id="modified-matrix-algorithm-step-by-step"></a><a id="matrix-assembly-trace"></a><a id="why-mna-is-modified"></a>[1. Modified Nodal Analysis](solver/mna.md) | Write the current equations for a divider and see why a voltage source adds a current unknown. |
| <a id="unknowns-in-the-solution-vector"></a><a id="ground-and-index-0"></a><a id="rows-are-equations"></a><a id="columns-are-unknowns"></a><a id="rhs-is-the-known-side"></a><a id="setup-versus-load-in-spicesharp"></a><a id="behavior-loading"></a><a id="linear-circuit-example"></a><a id="nonlinear-circuit-example"></a><a id="dynamic-circuit-example"></a><a id="real-and-complex-mna"></a><a id="what-mna-does-not-do-alone"></a>[2. Reading the Circuit Equations](solver/equations.md) | Trace a matrix row from variable allocation through a solve for a resistor, a diode and a capacitor. |
| <a id="sparse-matrix-and-solver-internals"></a><a id="dense-versus-sparse"></a><a id="the-mental-model"></a><a id="variable-mapping"></a><a id="sparsematrix"></a><a id="matrixlocation"></a><a id="elementset"></a><a id="one-solve-pass"></a><a id="what-the-solver-knows"></a><a id="tiny-numeric-solve-example"></a><a id="why-a-special-sparse-solver-is-needed"></a>[3. Sparse Matrix And Solver Internals](solver/sparse-matrix.md) | Follow the nonzero entries from node names to stored matrix elements. |
| <a id="solver-state"></a><a id="factorization"></a><a id="pivoting-ordering-and-fill-in"></a><a id="pivoting-example"></a><a id="ordering-example"></a><a id="fill-in-example"></a><a id="why-circuit-matrices-care-so-much"></a><a id="why-reuse-matters"></a><a id="singular-matrix-causes"></a>[4. Factorization and Pivoting](solver/factorization.md) | See how the solver chooses pivots, reuses work and detects singular systems. |
| <a id="behavior-architecture"></a><a id="behavior-interface-cheat-sheet"></a><a id="behavior-containers"></a><a id="one-component-full-lifecycle-capacitor"></a><a id="simulation-lifecycle"></a><a id="state-creation"></a><a id="behavior-creation"></a><a id="binding"></a><a id="execution"></a><a id="binding-and-variable-allocation"></a><a id="node-variables"></a><a id="branch-variables"></a><a id="cached-matrix-elements"></a><a id="local-and-internal-variables"></a>[5. Behavior Architecture](solver/behaviors.md) | Follow a capacitor through setup, binding, execution and cleanup. |
| <a id="convergence-system"></a><a id="newton-iteration-in-detail"></a><a id="a-tiny-newton-example"></a><a id="newton-in-mna-terms"></a><a id="why-the-rhs-correction-exists"></a><a id="one-newton-iteration-as-a-conversation"></a><a id="what-counts-as-converged"></a><a id="when-newton-actually-stops"></a><a id="newton-in-op-dc-and-tran"></a><a id="why-newton-can-fail"></a>[6. Convergence System](solver/newton.md) | Walk through Newton iterations and check when the solver can stop. |
| <a id="what-linearization-means"></a><a id="example-linearizing-a-simple-function"></a><a id="example-diode-linearization"></a><a id="example-behavioral-source-linearization"></a><a id="what-convergence-means"></a><a id="update-behaviors"></a><a id="gmin-and-continuation"></a><a id="iteration-limits"></a>[7. Linearizing Nonlinear Devices](solver/linearization.md) | Calculate local slopes for a diode and a behavioral source, then explore convergence aids. |
| <a id="analysis-algorithms"></a><a id="operating-point"></a><a id="dc-sweep"></a><a id="ac-small-signal"></a><a id="transient"></a><a id="noise"></a><a id="core-biasing-algorithm"></a><a id="ac-small-signal-linearization"></a><a id="frequency-domain-matrix"></a><a id="ac-sources"></a>[8. Analysis Algorithms](solver/analyses.md) | Compare operating point, DC sweep, AC, transient and noise simulations. |
| <a id="transient-integration-details"></a><a id="before-the-first-transient-step"></a><a id="what-the-tran-parameters-control"></a><a id="what-integration-methods-are-for"></a><a id="the-two-loops-in-tran"></a><a id="how-behaviors-read-the-new-solution"></a>[9. Transient Integration Details](solver/transient.md) | Follow the two loops that choose the time and solve the circuit at that time. |
| <a id="nonlinear-devices-with-integration-history"></a><a id="worked-example-nonlinear-q-capacitor-in-tran"></a><a id="compare-with-a-diode"></a>[10. Nonlinear Devices With Integration History](solver/nonlinear-transient.md) | Combine a changing capacitance with the charge stored at earlier times. |
| <a id="what-gets-rebuilt-at-a-candidate-time"></a><a id="rc-charging-example"></a><a id="integration-method-state"></a><a id="companion-models"></a><a id="accepted-and-rejected-timesteps"></a><a id="what-truncation-means-in-tran"></a><a id="what-timestep-error-is-too-high-means"></a><a id="when-is-a-timestep-too-coarse"></a><a id="export-timing-and-saved-values"></a><a id="breakpoints-and-discontinuities"></a>[11. Choosing and Accepting Timesteps](solver/timesteps.md) | See why a converged step can be rejected and which values are exported. |
| <a id="model-system"></a><a id="temperature-dependent-parameters"></a><a id="model-dependent-stamps"></a><a id="parameter-system"></a><a id="parser-expressions-versus-engine-parameters"></a><a id="import-and-export-names"></a><a id="exports-and-events"></a><a id="why-events-matter"></a><a id="export-kinds"></a><a id="custom-component-extension-points"></a><a id="minimal-biasing-device-shape"></a><a id="what-to-keep-stable"></a>[12. Models, Parameters and Exports](solver/models.md) | Trace model values, inspect simulation events and find the hooks for a custom component. |
| <a id="component-stamp-atlas"></a><a id="stamp-notation"></a><a id="r-resistor"></a><a id="i-independent-current-source"></a><a id="v-independent-voltage-source"></a><a id="c-capacitor"></a>[13. Component Stamp Atlas](solver/stamps.md) | Read the stamp notation and look up resistors, independent sources and capacitors. |
| <a id="l-inductor"></a><a id="k-mutual-inductance"></a>[14. Inductor and Coupling Stamps](solver/inductors.md) | Follow branch current and stored flux through inductors and mutual coupling. |
| <a id="g-voltage-controlled-current-source"></a><a id="e-voltage-controlled-voltage-source"></a><a id="f-current-controlled-current-source"></a><a id="h-current-controlled-voltage-source"></a><a id="b-behavioral-source"></a><a id="d-diode"></a><a id="q-bipolar-junction-transistor"></a><a id="j-jfet"></a><a id="m-mosfet"></a><a id="s-and-w-controlled-switches"></a><a id="t-lossless-transmission-line"></a><a id="laplace-sources"></a><a id="x-subcircuit-instance"></a>[15. Controlled Sources and Device Stamps](solver/device-stamps.md) | Look up controlled sources, semiconductors, switches, transmission lines and subcircuits. |
| <a id="source-code-reading-map"></a><a id="one-concrete-source-reading-trail"></a><a id="parser-configurable-solver-settings"></a><a id="common-misunderstandings"></a><a id="reading-solver-failures"></a>[16. Source Code Reading Map](solver/source-map.md) | Find the implementation, then use solver settings and symptoms to diagnose failures. |

## References

- [SpiceSharp project](https://github.com/SpiceSharp/SpiceSharp)
- [SpiceSharp documentation](https://spicesharp.github.io/SpiceSharp/)
- [Modified nodal analysis](https://spicesharp.github.io/SpiceSharp/articles/tutorials/writing_behaviors/modified_nodal_analysis.html)
- [Resistor MNA example](https://spicesharp.github.io/SpiceSharp/articles/tutorials/writing_behaviors/example_resistor.html)
- [Diode behavior example](https://spicesharp.github.io/SpiceSharp/articles/tutorials/writing_behaviors/example_diode.html)
- [Frequency-domain analysis](https://spicesharp.github.io/SpiceSharp/articles/structure/frequency.html)

---

**[Advanced path · 5 of 5](../learning-paths.md#advanced)** · [← Transient integration](transient-integration-methods.md) · [Advanced challenge →](../learning-paths.md#advanced-challenge)
