# Interactive solver labs

[Documentation](../../../index.md) · [Solver overview](../../spicesharp-architecture.md) · [All 16 chapters](../../spicesharp-architecture.md#chapters) · [Tube labs](../../tubes/tube-circuits-junior-labs.md#lab-directory)

Follow a voltage divider from the netlist to the matrix, then change the
circuit and see why a solve succeeds or fails. Each guide includes a worked
example and figures. Open its HTML file locally to explore the controls offline.

Start with [lab 1](solver-lab-01-mna-stamps-junior-guide.md), [run a netlist](#run-a-netlist),
browse the [illustrated tracks](#visual-tour-of-the-7-learning-tracks) or run the
[verification netlist](#verification-netlist).

## Lab directory

| Guide | Try it | Offline lab | Reference |
| --- | --- | --- | --- |
| [1. Matrix stamps](solver-lab-01-mna-stamps-junior-guide.md) | Disconnect ground and find the floating nodes. | [Lab 1](../../../interactive/solver-lab-01-mna-stamps.html) | [MNA](../mna.md) · [Stamps](../stamps.md) |
| [2. Voltage sources and inductors](solver-lab-02-voltage-branch-mna-junior-guide.md) | Connect unequal ideal voltage sources in parallel. | [Lab 2](../../../interactive/solver-lab-02-voltage-branch-mna.html) | [Equations](../equations.md) · [Inductors](../inductors.md) |
| [3. Controlled sources](solver-lab-03-controlled-sources-junior-guide.md) | Swap the inputs of a feedback amplifier. | [Lab 3](../../../interactive/solver-lab-03-controlled-sources.html) | [Device Stamps](../device-stamps.md) |
| [4. Sparse LU factorization](solver-lab-04-sparse-lu-pivoting-junior-guide.md) | Compare pivot orders and count new matrix entries. | [Lab 4](../../../interactive/solver-lab-04-sparse-lu-pivoting.html) | [Sparse Matrix](../sparse-matrix.md) · [Pivoting](../factorization.md) |
| [5. Nonlinear devices](solver-lab-05-nonlinear-companion-junior-guide.md) | Remove the intercept from the tangent model. | [Lab 5](../../../interactive/solver-lab-05-nonlinear-companion.html) | [Linearization](../linearization.md) · [Ideal Diode](../../ideal-diode.md) |
| [6. Diode convergence](solver-lab-06-pnjlim-convergence-junior-guide.md) | Disable `pnjlim` and follow the Newton iterations. | [Lab 6](../../../interactive/solver-lab-06-pnjlim-convergence.html) | [Convergence System](../newton.md) |
| [7. Convergence aids](solver-lab-07-homotopy-rescues-junior-guide.md) | Use `.NODESET` to steer a latch to a different solution. | [Lab 7](../../../interactive/solver-lab-07-homotopy-rescues.html) | [Analyses](../analyses.md) · [`.NODESET`](../../nodeset.md) |
| [8. AC analysis](solver-lab-08-ac-complex-matrix-junior-guide.md) | Change the input amplitude in a linearized circuit. | [Lab 8](../../../interactive/solver-lab-08-ac-complex-matrix.html) | [`.AC` Sweep](../../ac.md) · [AC Math](../analyses.md#ac-small-signal-linearization) |
| [9. Adaptive timesteps](solver-lab-09-adaptive-lte-timesteps-junior-guide.md) | Disable breakpoints and look for a missed pulse. | [Lab 9](../../../interactive/solver-lab-09-adaptive-lte-timesteps.html) | [Timesteps](../timesteps.md) · [Transient](../transient.md) |
| [10. Charge and flux](solver-lab-10-charge-flux-conservation-junior-guide.md) | Compare two ways of integrating a nonlinear capacitor. | [Lab 10](../../../interactive/solver-lab-10-charge-flux-conservation.html) | [Nonlinear Passives](../../nonlinear-passives.md) · [History](../nonlinear-transient.md) |
| [11. C# behavior lifecycle](solver-lab-11-entity-behavior-lifecycle-junior-guide.md) | Trace a component through bias, transient and AC solves. | [Lab 11](../../../interactive/solver-lab-11-entity-behavior-lifecycle.html) | [Behaviors](../behaviors.md) · [Models](../models.md) |
| [12. Behavioral sources](solver-lab-12-behavioral-autodiff-junior-guide.md) | Compare symbolic and numerical derivatives. | [Lab 12](../../../interactive/solver-lab-12-behavioral-autodiff.html) | [Behavioral Sources](../../behavioral-source.md) |
| [13. Compiler pipeline](solver-lab-13-parser-compiler-pipeline-junior-guide.md) | Trace a missing title and a floating divider. | [Lab 13](../../../interactive/solver-lab-13-parser-compiler-pipeline.html) | [Source Map](../source-map.md) · [Inspector](../../circuit-inspection.md) |
| [14. Integration methods](solver-lab-14-bdf2-l-stability-junior-guide.md) | Compare ringing with trapezoidal, Gear and Euler methods. | [Lab 14](../../../interactive/solver-lab-14-bdf2-l-stability.html) | [Integration Methods](../../transient-integration-methods.md) · [`.OPTIONS`](../../options.md) |
| [15. Live transient audio](solver-lab-15-live-adaptive-tran-junior-guide.md) | Watch adaptive steps meet the 48 kHz audio clock. | [Lab 15](../../../interactive/solver-lab-15-live-adaptive-tran.html) | [Timesteps](../timesteps.md) · [Audio Studio](../../../../../samples/tube-audio-studio/README.md) |
| [16. Noise analysis](solver-lab-16-noise-adjoint-matrix-junior-guide.md) | Trace input noise contributions with an adjoint solve. | [Lab 16](../../../interactive/solver-lab-16-noise-adjoint-matrix.html) | [`.NOISE`](../../noise.md) · [Analyses](../analyses.md#noise) |
| [17. Custom audio component](solver-lab-17-custom-audio-component-junior-guide.md) | Disconnect a behavior and check which analyses change. | [Lab 17](../../../interactive/solver-lab-17-custom-audio-component.html) | [Models](../models.md#custom-component-extension-points) · [Behaviors](../behaviors.md) |

## Run a netlist

An **interactive lab** is a browser demonstration. Its controls may change a simplified
model. To reproduce the numbers in the guide, use the SPICE block headed **Run the experiment**.
Save the whole block as `lab.cir`, including the first line (the title) and `.END`.

Create a .NET 8 console project. Use matching package versions or add project references
to the parser and custom components from this checkout.

```shell
dotnet new console -n SolverLab -f net8.0
cd SolverLab
dotnet add package SpiceSharp-Parser
dotnet add package SpiceSharpParser.CustomComponents
```

Put `lab.cir` in the project directory and replace `Program.cs` with this file runner.
It enables the same dialect and custom components used by the lab tests. A successful
compile builds the model. Running the simulations populates the measurements and print tables.

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;

if (args.Length != 1)
    throw new ArgumentException("Supply the path to one netlist.");

var options = new SpiceCompileOptions
{
    Dialect = SpiceDialect.LTspice,
    ConfigureReader = reader => reader.UseCustomComponents()
};
var result = SpiceCompiler.CompileFile(args[0], options);
if (!result.Success)
    throw new InvalidOperationException(string.Join(Environment.NewLine, result.Diagnostics));

foreach (var simulation in result.Model.Simulations)
    simulation.Execute(result.Model.Circuit);

foreach (var group in result.Model.Measurements.Values)
{
    foreach (var measurement in group)
    {
        if (!measurement.Success)
            throw new InvalidOperationException(measurement.Name);
        Console.WriteLine($"{measurement.Name} = {measurement.Value:G6}");
    }
}

foreach (var table in result.Model.Prints)
    foreach (var row in table.Rows)
        Console.WriteLine(string.Join("\\t", row.Columns));
```

Run `dotnet run -- lab.cir`. Start with the [verification circuit](#verification-netlist)
to check your setup. For a guide's separate C# exercise, replace `Program.cs` with its
entire C# block and run `dotnet run`. Some exercises use smaller circuits to isolate one calculation.

## Visual tour of the 7 learning tracks

### 1. Build the equations and solve them

Follow [Lab 1](solver-lab-01-mna-stamps-junior-guide.md) through
[Lab 4](solver-lab-04-sparse-lu-pivoting-junior-guide.md). Start with current balance,
add a branch current for a voltage source, then change which node you eliminate first.
The voltages agree even if the storage cost changes.

![Eliminating the hub first adds entries between the leaves.](../../../figures/solver-lab-04-sparse-lu-pivoting-plot.svg)

### 2. Find an operating point

Use [Lab 5](solver-lab-05-nonlinear-companion-junior-guide.md) to draw one diode tangent.
[Lab 6](solver-lab-06-pnjlim-convergence-junior-guide.md) limits a large voltage update.
In [Lab 7](solver-lab-07-homotopy-rescues-junior-guide.md), a latch can settle in two
different stable states.

![Limited and unrestricted junction voltage estimates during iteration.](../../../figures/solver-lab-06-pnjlim-convergence-plot.svg)

### 3. Choose an analysis

[Lab 8](solver-lab-08-ac-complex-matrix-junior-guide.md) predicts gain around a bias
point. [Lab 9](solver-lab-09-adaptive-lte-timesteps-junior-guide.md) follows a pulse
in time. In [Lab 10](solver-lab-10-charge-flux-conservation-junior-guide.md), check
how much voltage remains after several cycles of current.

![Two numerical treatments of a nonlinear capacitor over repeated cycles.](../../../figures/solver-lab-10-charge-flux-conservation-plot.svg)

### 4. Describe a device

Compare [the handwritten C# behavior](solver-lab-11-entity-behavior-lifecycle-junior-guide.md)
with [a behavioral source](solver-lab-12-behavioral-autodiff-junior-guide.md).
Identify who supplies the derivative in each case.

### 5. Inspect a compiled circuit

[Lab 13](solver-lab-13-parser-compiler-pipeline-junior-guide.md) traces a parameter
through a subcircuit call. Look for the qualified resistor names before debugging voltages.

![Steps from source text to a circuit with expanded subcircuits.](../../../figures/solver-lab-13-parser-compiler-pipeline-plot.svg)

### 6. Compare solver steps with sample times

[Lab 14](solver-lab-14-bdf2-l-stability-junior-guide.md) shows why a large step can
cause alternating signs in a simple decay. [Lab 15](solver-lab-15-live-adaptive-tran-junior-guide.md)
samples irregular solution points at regular audio intervals.

![Different integration methods applied to a fast decay.](../../../figures/solver-lab-14-bdf2-l-stability-plot.svg)

![A regular sampling clock aligned with adaptive solver steps.](../../../figures/solver-lab-15-live-adaptive-tran-plot.svg)

### 7. Check noise and implement a custom component

In [Lab 16](solver-lab-16-noise-adjoint-matrix-junior-guide.md), distinguish noise at the
output from equivalent noise at the input. [Lab 17](solver-lab-17-custom-audio-component-junior-guide.md)
builds a clipper and shows which behaviors contribute to DC, AC, transient and noise analyses.

![Forward gain and the adjoint calculation used to refer noise to the output.](../../../figures/solver-lab-16-noise-adjoint-matrix-plot.svg)

![Clipper behavior classes and example waveforms at two temperatures.](../../../figures/solver-lab-17-custom-audio-component-plot.svg)

## Verification netlist

The input pulse charges a capacitor in `X1`. A diode and parallel resistor connect
the filtered node to `clp`. The behavioral source `B1` transforms that voltage into `V(out)`.

```spice
All-in-One Under-the-Hood Verification Circuit
V1 in  0   PULSE(0 5 0.2m 20u 20u 1.2m 3m)
X1 in  mid RC_PAD Rval={Rmain}
D1 mid clp D1N4148
R2 mid clp 10k
B1 out 0   V={0.5 * V(clp) * (1 + 0.1 * V(clp))}
RL out 0   2k

.SUBCKT RC_PAD a b Rval=1k
R1 a b {Rval}
C1 b 0 0.22u
.ENDS RC_PAD

.MODEL D1N4148 D(IS=2.52n RS=0.568 N=1.752)
.PARAM Rmain=1.5k
.TRAN 40u 2m
.MEAS TRAN v_clamp_pk MAX V(clp)
.MEAS TRAN v_out_pk   MAX V(out)
.END
```

Expect **v_clamp_pk ≈ 4.873 V** and **v_out_pk ≈ 3.624 V**. Check the second value
by substituting the first into `0.5 × V(clp) × (1 + 0.1 × V(clp))`. This function
increases throughout the input range, so both peaks occur together.
