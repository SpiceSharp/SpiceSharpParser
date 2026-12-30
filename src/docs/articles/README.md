# SPICE and C# reference

[Documentation](../index.md) · [Learning paths](../learning-paths.md) · [Diagnostic codes](../diagnostics.md) · [Project guide](../../../PROJECT_GUIDE.md)

Jump to [analyses and output](#analyses-and-output), [parameters and circuit structure](#parameters-control-and-circuit-structure),
[devices](#devices), [optional components](#optional-components) or the [C# API](#api-reference).

For longer walkthroughs, see [audio circuits](audio/README.md),
[vacuum tubes](tubes/README.md), [solver chapters](spicesharp-architecture.md#chapters)
and [interactive solver labs](solver/labs/README.md).

## Running the examples

Keep the title and `.END` when copying a complete [netlist](netlist-basics.md)
into a `.cir` file. A syntax line such as `R<name> <node1> <node2> <value>`
becomes `R1 IN OUT 1k`. Replace the placeholders inside angle brackets.
Square brackets mark optional fields. Omit the brackets themselves.

A circuit tells the simulator **what is connected**. An analysis tells it
**what to calculate**. An output statement tells it **what to report**.

| Question | Analysis | Output |
| --- | --- | --- |
| What voltage does the divider produce? | [`.OP`](op.md) | [`.SAVE V(OUT)`](save.md) makes the voltage available to C#. |
| Which frequencies pass through a filter? | [`.AC`](ac.md) | [`.PRINT AC VM(OUT)`](print.md) collects magnitudes in a table. |
| How long does a capacitor take to charge? | [`.TRAN`](tran.md) | [`.MEAS TRAN`](meas.md) reports the time to reach a threshold. |

For a first run, start with the [complete divider](netlist-basics.md). To see a result in C#, choose the output that matches your question.

| I need… | Use | When to read it |
| --- | --- | --- |
| A value at each simulation point | [`.SAVE`](save.md) | During the export event or the current iteration of `Run`, while the point is available |
| A table of sampled values | [`.PRINT`](print.md) | After execution, from `model.Prints` |
| A peak, delay or average | [`.MEAS`](meas.md) | After execution, checking the individual measurement’s `Success` |
| The harmonics of a repeating signal | [`.FOUR`](four.md) | After the transient run, from `model.FourierAnalyses` |

Device articles end with a closer look at the solver. If you see a matrix or a reference to modified nodal analysis (MNA), the [worked divider](solver/mna.md) explains how one circuit becomes a set of equations.

## Analyses and output

| Task | Statements and examples |
| --- | --- |
| Find a bias point or sweep a DC source | [`.OP`](op.md), [`.DC`](dc.md) |
| Study frequency response or noise | [`.AC`](ac.md), [`.NOISE`](noise.md) |
| Simulate a waveform and set initial conditions | [`.TRAN`](tran.md), [`.IC`](ic.md), [`.NODESET`](nodeset.md) |
| Collect signals, tables or plots | [`.SAVE`](save.md), [`.PRINT`](print.md), [`.PLOT`](plot.md) |
| Write a mono or stereo WAV file | [`.WAVE`](wave.md) |
| Measure a waveform | [`.MEAS`](meas.md), [timing and crossings](meas-timing.md), [statistics, derivatives and expressions](meas-statistics.md) |
| Find harmonics and distortion | [`.FOUR`](four.md), [Fourier theory and algorithm](four-theory.md), [analyzing samples in C#](four-waveform-analyzer.md) |

For a closer look at [transient integration](transient-integration-methods.md),
compare [worked circuits](transient-examples.md), then follow the
[matrix](transient-matrix.md), [history terms](transient-history.md) and
[component equations](transient-components.md).

## Parameters, control, and circuit structure

| Task | Statements |
| --- | --- |
| Define parameters and functions | [`.PARAM`](param.md), [`.FUNC`](func.md), [`.SPARAM`](sparam.md) |
| Calculate a result at every sample | [`.LET`](let.md) |
| Vary a parameter, a component or the temperature | [`.STEP`](step.md), [`.ST`](st.md), [`.TEMP`](temp.md) |
| Run statistical analyses | [`.MC`](mc.md), [`.DISTRIBUTION`](distribution.md) |
| Choose solver settings or conditional blocks | [`.OPTIONS`](options.md), [`.IF`](if.md) |
| Define and reuse circuits | [`.SUBCKT`](subckt.md), [`X` instances](subcircuit-instance.md) |
| Connect nodes and share supplies | [`.CONNECT`](connect.md), [`.GLOBAL`](global.md) |
| Define and extend device models | [`.MODEL`](model.md), [`.APPENDMODEL`](appendmodel.md) |
| Load files and library sections | [`.INCLUDE`](include.md), [`.LIB`](lib.md) |

## Devices

| Family | Reference |
| --- | --- |
| Passive components | [R resistors](resistor.md), [C capacitors](capacitor.md), [L inductors](inductor.md), [K mutual inductance](mutual-inductance.md) |
| Independent sources | [V voltage](voltage-source.md), [I current](current-source.md) |
| Controlled voltage sources | [E voltage-controlled](vcvs.md), [H current-controlled](ccvs.md), [BVDelay delayed voltage](voltage-delay.md) |
| Controlled current sources | [G voltage-controlled](vccs.md), [F current-controlled](cccs.md) |
| Behavioral modeling | [B sources](behavioral-source.md), [Laplace basics](laplace-basics.md), [LAPLACE syntax](laplace.md) and [worked models](laplace-examples.md) |
| Semiconductors | [D diodes](diode.md), [Q bipolar transistors](bjt.md), [J JFETs](jfet.md), [M MOSFETs](mosfet.md) |
| Switches and lines | [S voltage switches](voltage-switch.md), [W current switches](current-switch.md), [T transmission lines](transmission-line.md) |

## Optional components

Follow the [CustomComponents setup guide](../../SpiceSharpParser.CustomComponents/README.md)
to enable these models.

| Model | Further reading |
| --- | --- |
| [LTspice A-devices](a-devices.md) | [Runnable examples and pin assignments](../../../circuits/a-devices/README.md) |
| [Digital components and 555 timer](digital-subcircuits.md) | [Logic and truth tables](digital-logic.md), [C# and 555 examples](digital-examples.md) |
| [Analog special functions and pin order](analog-subcircuits.md) | [Run the modulator](analog-subcircuits.md#run-the-modulator) |
| [Tube presets and bias checks](analog-tube-models.md) | [Current equations](analog-tube-equations.md), [characteristic curves and amplifier labs](tubes/README.md) |
| [Ideal diodes](ideal-diode.md) | [Examples and sweeps](ideal-diode-examples.md), [equations](ideal-diode-equations.md), [implementation](ideal-diode-implementation.md) |
| [Nonlinear passives](nonlinear-passives.md) | [Charge and flux conservation lab](solver/labs/solver-lab-10-charge-flux-conservation-junior-guide.md) |

## API reference

| C# task | Guide |
| --- | --- |
| Run a first simulation | [Installation and AC sweep](intro.md), [collecting results](intro.md#collecting-results) |
| Compile a file and interpret diagnostics | [Structured compilation](../../../PROJECT_GUIDE.md#structured-compilation), [diagnostic codes](../diagnostics.md) |
| Generate a netlist and vary component values | [CircuitBuilder and standard values](circuit-builder.md) |
| Inspect a circuit and check the operating point | [CircuitInspector and SmokeTester](circuit-inspection.md) |
| Compare designs and estimate sensitivity | [DesignSpaceExplorer and SensitivityAnalyzer](design-exploration.md) |
| Analyze captured waveforms | [WaveformAnalyzer](four-waveform-analyzer.md#waveformanalyzer-in-c) |
| Use a SPICE library in a C# circuit | [Programmatic subcircuit libraries](subcircuit-library.md) |
| Generate C# from SPICE text | [SpiceSharpCSharpWriter](csharp-writer.md) |

For the public types, see [SpiceCompiler](../../SpiceSharpParser/SpiceCompiler.cs),
[SpiceCompileOptions](../../SpiceSharpParser/SpiceCompileOptions.cs) and
[SpiceCompilationResult](../../SpiceSharpParser/SpiceCompilationResult.cs).
