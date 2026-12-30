# SpiceSharpParser documentation

SpiceSharpParser turns a SPICE netlist into a circuit you can simulate in C#.
Start with a [voltage divider that outputs 4 V](articles/netlist-basics.md), follow a
[learning path](learning-paths.md), or open the [SPICE and C# reference](articles/README.md).

<a id="quick-links"></a>

## Getting started

| I want to… | Start here |
| --- | --- |
| Read a netlist | [Follow the connections in a divider](articles/netlist-basics.md) and [decode units such as `m` and `MEG`](articles/netlist-basics.md#read-the-values). |
| Run a simulation in C# | [Install the package and run an AC sweep](articles/intro.md), then [collect results](articles/intro.md#collecting-results). |
| Load an existing `.cir` file | [Compile a file and read measurements](../../PROJECT_GUIDE.md#quick-example). |
| Investigate an error | Look up a [diagnostic code](diagnostics.md) or check [dialect settings](../../PROJECT_GUIDE.md#dialect-compatibility) and [LTspice support](../../roadmap/ltspice-compatibility-matrix.md). |
| Try a complete circuit | Browse the [circuit cookbook](../../circuits/README.md) or [run examples with numerical checks](../SpiceSharpParser.AIExamples/README.md). |

## Articles

The [article index](articles/README.md) groups statements, devices and APIs by task.
<a id="running-the-examples"></a>See [Running the examples](articles/README.md#running-the-examples)
for the notation and a guide to choosing an analysis.

| Reference | What you can look up |
| --- | --- |
| <a id="analyses-and-output"></a>[Analyses and output](articles/README.md#analyses-and-output) | Operating points, sweeps, waveforms, measurements and Fourier analysis |
| <a id="parameters-control-and-circuit-structure"></a>[Parameters and circuit structure](articles/README.md#parameters-control-and-circuit-structure) | Expressions, tolerances, models, subcircuits and libraries |
| <a id="devices"></a>[Devices](articles/README.md#devices) | Component letters, pin order, values and source syntax |
| <a id="optional-components"></a>[Optional components](articles/README.md#optional-components) | A-devices, digital logic, timers, ideal diodes and analog models |
| <a id="api-reference"></a>[C# API reference](articles/README.md#api-reference) | Generate, inspect and compare circuits or work with captured samples |

## Chapter guides

| Topic | Read | Experiment |
| --- | --- | --- |
| <a id="audio-guides"></a>[Audio circuits](articles/audio/README.md) | <a id="very-easy-audio-basics"></a>[Audio basics](articles/audio/README.md#audio-basics) and the [audio handbook](articles/audio/audio-circuits-spice-junior-handbook.md) | [Adjust the signal chain](interactive/audio-circuits-spice-handbook-lab.html) |
| [Vacuum tubes](articles/tubes/README.md) | [Tube models](articles/tubes/README.md#tube-models) and <a id="easy-tube-amp-and-preamp-circuits"></a>[amplifier stages](articles/tubes/README.md#amplifier-stages) | [19 tube circuit labs](articles/tubes/tube-circuits-junior-labs.md#lab-directory) |
| <a id="jfet-and-mosfet-audio-circuits"></a>[JFET and MOSFET circuits](articles/audio/jfet-mosfet-audio-circuits-junior-guide.md) | [Fetzer Valve preamp](../../circuits/cookbook/pure-spice/jfet-fetzer-valve-preamp/README.md) | [FET workbench](interactive/jfet-mosfet-audio-lab.html) |
| [How SpiceSharp solves circuits](articles/spicesharp-architecture.md) | [16 solver chapters](articles/spicesharp-architecture.md#chapters) and [transient integration](articles/transient-integration-methods.md) | [17 solver labs](articles/solver/labs/README.md) |

To use an interactive lab, open its HTML file in a browser from a local
checkout. On GitHub, follow the guide link to read the worked example.

## Illustrated examples

Follow the node names from a schematic to its netlist. Predict the result
and compare it with the plot.

| Question | Examples |
| --- | --- |
| How quickly does a circuit respond? | [Capacitor discharge](articles/capacitor.md#discharging-a-capacitor), [inductor current](articles/inductor.md#rl-step-response) and [RC propagation delay](articles/meas-timing.md#example-2--propagation-delay-between-input-and-output) |
| What happens after a pulse? | [RLC ringing](articles/transient-examples.md#worked-example-3-rlc-ringing-and-method-choice) and [a matched transmission line](articles/transmission-line.md#typical-usage) |
| Why does the output change? | [Switch hysteresis](articles/voltage-switch.md#example), [temperature changes](articles/temp.md#example) and [resistor tolerance](articles/mc.md#example) |
| Which frequencies pass through? | [Amplifier response](articles/bjt.md#typical-usage), [filter noise](articles/noise.md#example) and [Fourier spectra](articles/four.md#circuit-examples) |
| When does a diode conduct? | [Diode current](articles/diode.md#typical-usage) and [rectifier charging pulses](articles/transient-examples.md#worked-example-5-rectifier-with-smoothing-capacitor) |
| How does the solver reach a result? | [Matrix assembly](articles/solver/mna.md#matrix-assembly-trace), [Newton iteration](articles/solver/newton.md#a-tiny-newton-example) and [adaptive timesteps](articles/solver/timesteps.md#how-long-is-each-step) |

See [Generating the figures](../../tools/docs-figures/README.md) to reproduce the plots.
