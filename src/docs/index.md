# SpiceSharpParser Documentation

A SPICE **netlist** is a text description of a circuit and the tests to
run on it. SpiceSharpParser turns that text into a circuit you can simulate
in C#. Choose a [guided learning path](learning-paths.md) or look up a
specific circuit or statement below.

| Learning path | What you will do |
| --- | --- |
| [Beginner · 7 lessons](learning-paths.md#beginner) | Trace a divider, run a filter and measure the time a capacitor takes to charge. |
| [Intermediate · 6 lessons](learning-paths.md#intermediate) | Vary component values, read device curves and test tolerances. |
| [Advanced · 5 lessons](learning-paths.md#advanced) | Model a transfer function, compare charging times and follow the solver's equations. |

## Quick links

| Starting point | First exercise |
| --- | --- |
| New to SPICE | [Trace a voltage divider](articles/netlist-basics.md) and predict why the output is 4 V. |
| New to audio electronics + SPICE | Read the [Complete Zero-to-Hero Junior Audio Circuits with SPICE Handbook](articles/audio-circuits-spice-junior-handbook.md) ([interactive lab](interactive/audio-circuits-spice-handbook-lab.html)). |
| A .NET console project | [Run a filter](articles/intro.md) and see why its output drops as frequency rises. |
| An existing `.cir` file | [Run a file and read its measurements](../../PROJECT_GUIDE.md#quick-example). |
| A circuit you want to build | Browse the [Circuit Cookbook](../../circuits/README.md) for schematics, calculations and measured results. |

Jump to [illustrated examples](#illustrated-examples), [analysis and output](#analyses-and-output),
[parameters and circuit structure](#parameters-control-and-circuit-structure),
[devices](#devices), [optional models](#optional-components) or
[C# APIs](#api-reference). For longer topics, use the [chapter guides](#chapter-guides).

## Getting Started

| Task | Guide |
| --- | --- |
| Look up units such as `k`, `m` and `MEG` | [Scale factors](articles/netlist-basics.md#read-the-values) |
| Create, inspect or generate circuits in C# | [Programming guides](#api-reference) |
| Compile a netlist and interpret errors | [Compilation workflow](articles/intro.md#workflow-overview) and [diagnostic codes](diagnostics.md) |
| Check a vendor netlist | [File compilation](../../PROJECT_GUIDE.md#structured-compilation) and [LTspice compatibility](../../roadmap/ltspice-compatibility-matrix.md) |
| Find runnable examples with assertions | [Circuit test suite](../SpiceSharpParser.AIExamples/README.md) |
| Run a simulation for several parameter values | [Parameter sweeps](articles/step.md) |
| Understand the solver | [How SpiceSharp solves circuits](articles/spicesharp-architecture.md), [17 interactive Under-the-Hood solver labs](articles/spicesharp-under-the-hood-junior-labs.md) and [transient integration methods](articles/transient-integration-methods.md) |
| Model a filter with a transfer function | [Laplace transform basics](articles/laplace-basics.md) and [LAPLACE syntax](articles/laplace.md) |

### Running the examples

Keep the title and `.END` when copying a complete netlist into a `.cir`
file. Shorter blocks often show just one part of a circuit. For instance,
the syntax `R<name> <node1> <node2> <value>` becomes `R1 IN OUT 1k`.
Replace the placeholders inside angle brackets. Square brackets around
a field mean it is optional. Omit the brackets themselves.

A circuit tells the simulator **what is connected**. An analysis tells
it **what to calculate**. An output statement tells it **what to report**.

| Question | Analysis | Output |
| --- | --- | --- |
| What voltage does the divider produce? | [`.OP`](articles/op.md) solves for a steady voltage. | [`.SAVE V(OUT)`](articles/save.md) makes that voltage available to C#. |
| Which frequencies pass through a filter? | [`.AC`](articles/ac.md) tests a range of frequencies. | [`.PRINT AC VM(OUT)`](articles/print.md) collects magnitudes in a table. |
| How long does a capacitor take to charge? | [`.TRAN`](articles/tran.md) follows the voltage over time. | [`.MEAS TRAN`](articles/meas.md) can report the time to reach a threshold. |

The [results guide](articles/intro.md#collecting-results) shows when and
where to read each output.

## Illustrated examples

Follow the node names from a schematic to its netlist. Then check your
prediction against the simulated result.

| What to look for | Examples |
| --- | --- |
| How quickly does a circuit respond? | [Capacitor discharge](articles/capacitor.md#discharging-a-capacitor), [inductor current](articles/inductor.md#rl-step-response) and [RC propagation delay](articles/meas-timing.md#example-2--propagation-delay-between-input-and-output) |
| What happens after a pulse? | [RLC ringing](articles/transient-examples.md#worked-example-3-rlc-ringing-and-method-choice) and [a matched transmission line](articles/transmission-line.md#typical-usage) |
| Why does a circuit produce different outputs? | [Switch hysteresis](articles/voltage-switch.md#example), [temperature changes](articles/temp.md#example) and [resistor tolerance](articles/mc.md#example) |
| Which part of a signal gets through? | [Audio guide map](#audio-guides), [Amplifier response](articles/bjt.md#typical-usage), [filter noise](articles/noise.md#example) and [Fourier spectra](articles/four.md#circuit-examples) |
| When does a diode conduct? | [Diode current](articles/diode.md#typical-usage) and [rectifier charging pulses](articles/transient-examples.md#worked-example-5-rectifier-with-smoothing-capacitor) |
| How do vacuum tubes behave? | [Power Tubes Junior Guide & Lab](articles/power-tubes-junior-guide.md) ([workbench](interactive/power-tubes-junior-lab.html)), [Beginner's Koren guide](articles/koren-tube-model-guide.md), [Triodes](articles/triode-junior-guide.md), [Pentodes](articles/pentode-junior-guide.md), [19 Junior Circuit & Real-Time SPICE Labs](articles/tube-circuits-junior-labs.md), [Hear Your Tubes (`.WAVE` & Live WASAPI)](articles/tube-audio-wave-lab.md), and [12-tube explorer](interactive/vacuum-tubes-explorer.html) |
| How does SPICE find a solution? | [17 Interactive Under-the-Hood Solver Labs](articles/spicesharp-under-the-hood-junior-labs.md), [Illustrated solver examples](articles/spicesharp-architecture.md#illustrated-solver-examples), [Newton iteration](articles/solver/newton.md#a-tiny-newton-example) and [adaptive timesteps](articles/solver/timesteps.md#how-long-is-each-step) |

To reproduce the figures locally, see [Generating the figures](../../tools/docs-figures/README.md).

## Very Easy Audio Basics

New to analog audio? Start with these short, one-idea articles. Each page has a plain-English decoder, one figure, and small SPICE checks you can run in seconds.

| Topic | One-sentence takeaway |
| --- | --- |
| [Volume knobs & potentiometers](articles/audio-basics-volume-potentiometers.md) | Audio taper feels natural, but a high-value pot plus cable capacitance can dull treble. |
| [Phase, polarity & summing](articles/audio-basics-phase-polarity-summing.md) | A polarity flip cancels at every frequency; a delay creates a comb of peaks and notches. |
| [Negative feedback](articles/audio-basics-negative-feedback.md) | Feedback trades excess gain for stable gain, lower distortion, and more bandwidth. |
| [Clean power: ripple & PSRR](articles/audio-basics-power-supply-ripple.md) | Bigger reservoir capacitance, filtering, and high PSRR keep 100/120 Hz ripple out of the audio. |
| [Microphones & pickups](articles/audio-basics-microphones-pickups.md) | Dynamic mics, piezo pickups, and condenser phantom power need different electrical interfaces. |
| [Audio transformers](articles/audio-basics-audio-transformers.md) | Turns ratio sets voltage and current, its square sets impedance, and finite inductance limits bass. |

## Easy Tube Amp and Preamp Circuits

Want plain-English walkthroughs of classic tube preamp and power-amp building blocks? Each article pairs a color-coded schematic diagram with SPICE-verified plots and runnable netlists.

| Circuit | One-sentence takeaway |
| --- | --- |
| [Tube cathode follower](articles/tube-topology-cathode-follower.md) | Trades voltage gain (`0.96×`) for a low `~108 Ω` output impedance that drives `600 Ω` loads without collapsing. |
| [Direct-coupled preamp & active CCS load](articles/tube-topology-direct-coupled-preamp.md) | Wires `V1` plate straight to `V2` cathode follower with zero interstage cap, and uses a CCS to unlock full `μ ≈ 100×`. |
| [Cascode & grounded-grid stages](articles/tube-topology-cascode-ground-grid.md) | Defeats Miller capacitance for wide high-frequency bandwidth (`80×` cascode, ruler-flat `1 MHz` grounded-grid). |
| [Choke loading & parafeed output](articles/tube-topology-choke-parafeed.md) | Drops `< 1 V` DC for huge plate headroom and drives a compact `2.5:1` transformer with zero DC core flux. |
| [Paraphase phase splitter](articles/tube-topology-paraphase.md) | Uses two inverting `ECC83` triodes and one divider resistor (`14.9 kΩ`) for balanced `65×` `180°`-opposite push-pull drive. |
| [Parallel single-ended 300B power amp](articles/tube-topology-parallel-single-ended.md) | Parallels two `300B` triodes into half the primary impedance (`1.75 kΩ`) for exact `2×` power (`5.91 W`) at identical `3.63%` THD. |

## JFET and MOSFET Audio Circuits

Bridge vacuum tubes and solid-state audio: a high-impedance JFET input, Fetzer-valve overdrive, source-follower buffers, and Class A/AB power MOSFET stages, all with SPICE-checked figures and runnable netlists.

| Circuit / topic | One-sentence takeaway |
| --- | --- |
| [JFET & MOSFET Audio Circuits: tube-like stages, Hi-Z buffers & power MOSFETs](articles/jfet-mosfet-audio-circuits-junior-guide.md) ([lab](interactive/jfet-mosfet-audio-lab.html) · [Fetzer cookbook](../../circuits/cookbook/pure-spice/jfet-fetzer-valve-preamp/README.md)) | Square-law JFETs give `1 MΩ+` inputs and `H2` warmth; MOSFETs add zero gate current, fast switching, and thermally stable Class AB power (`8.84 W` into `8 Ω`). |

## Audio guides

Start with the [Complete Zero-to-Hero Audio Circuits with SPICE Handbook](articles/audio-circuits-spice-junior-handbook.md) ([interactive lab](interactive/audio-circuits-spice-handbook-lab.html)). Then pick the track you need:

| Track | Guides |
| --- | --- |
| **Foundations** | [Audio handbook](articles/audio-circuits-spice-junior-handbook.md), [Signal chain, levels & impedance](articles/analog-audio-signal-chain-levels-junior-guide.md), [Decibels (`dB/dBu/dBV/dBFS`) & gain staging](articles/decibels-gain-staging-junior-guide.md) ([lab](interactive/decibels-gain-staging-lab.html)), [Audio specs decoder](articles/audio-specs-decoder-junior-guide.md) |
| **Tone & filters** | [Filters, EQ & tone controls](articles/audio-filters-eq-tone-controls-junior-guide.md), [Op-amps, active filters & Baxandall EQ](articles/opamp-audio-junior-guide.md) ([lab](interactive/opamp-audio-lab.html)), [Guitar pedals & diode clipping](articles/guitar-pedals-clipping-junior-guide.md) ([lab](interactive/guitar-pedals-clipping-lab.html)) |
| **Amplifiers & speakers** | [Audio amplifier classes & topologies](articles/audio-amplifier-classes-junior-guide.md), [Transistor preamps](articles/transistor-preamp-junior-guide.md) ([lab](interactive/transistor-preamp-lab.html)), [Transistor power amps & speakers](articles/transistor-amp-speaker-power-junior-guide.md) ([lab](interactive/transistor-amp-speaker-power-lab.html)), [Transistor vs. tube audio](articles/transistor-vs-tube-audio-junior-guide.md) ([lab](interactive/transistor-vs-tube-audio-lab.html)), [JFET & MOSFET audio circuits](articles/jfet-mosfet-audio-circuits-junior-guide.md) ([lab](interactive/jfet-mosfet-audio-lab.html)), [Heat, heatsinks & thermal runaway](articles/audio-thermal-heat-management-junior-guide.md) ([lab](interactive/audio-thermal-heat-lab.html)), [Speaker impedance `Z(f)` & crossovers](articles/speaker-impedance-plots-junior-guide.md) ([lab](interactive/speaker-impedance-plots-lab.html)), [Speaker & headphone response](articles/speaker-headphone-response-junior-guide.md) ([lab](interactive/speaker-headphone-response-lab.html)) |
| **Tubes** | [Easy Tube Amp & Preamp Circuits](#easy-tube-amp-and-preamp-circuits), [Power tubes](articles/power-tubes-junior-guide.md) ([lab](interactive/power-tubes-junior-lab.html)), [Triodes](articles/triode-junior-guide.md), [Pentodes](articles/pentode-junior-guide.md), [Koren tube model](articles/koren-tube-model-guide.md), [19 tube labs](articles/tube-circuits-junior-labs.md), [Hear your tubes (`.WAVE`)](articles/tube-audio-wave-lab.md), [12-tube explorer](interactive/vacuum-tubes-explorer.html) |
| **Troubleshooting** | [Audio cables, ground loops & balanced XLR](articles/audio-grounding-balanced-hum-junior-guide.md) ([lab](interactive/audio-grounding-hum-lab.html)), [Audio noise, hiss, hum & distortion](articles/audio-noise-distortion-troubleshooter-junior-guide.md) |

The [Very Easy Audio Basics](#very-easy-audio-basics) series, `Audio Specs Decoder`, `Audio Amplifier Classes`, and the signal-chain, filter, and noise guides are the newer additions; specialized solver labs are linked from the [learning paths](learning-paths.md#audio-path) when you want to go deeper.

## Articles

### Analyses and output

| Task | Statements |
| --- | --- |
| Find a bias point or sweep a DC source | [.OP](articles/op.md), [.DC](articles/dc.md) |
| Study frequency response or noise | [.AC](articles/ac.md), [.NOISE](articles/noise.md) |
| Simulate a waveform and set initial conditions | [.TRAN](articles/tran.md), [.IC](articles/ic.md), [.NODESET](articles/nodeset.md) |
| Collect signals, tables, or plots | [.SAVE](articles/save.md), [.PRINT](articles/print.md), [.PLOT](articles/plot.md) |
| Write a mono or stereo WAV file | [.WAVE](articles/wave.md) |
| Measure waveforms and harmonics | [.MEAS](articles/meas.md), [.FOUR](articles/four.md) |

### Parameters, control, and circuit structure

| Task | Statements |
| --- | --- |
| Define parameters and functions | [.PARAM](articles/param.md), [.FUNC](articles/func.md), [.LET](articles/let.md), [.SPARAM](articles/sparam.md) |
| Vary parameters or temperature | [.STEP](articles/step.md), [.ST](articles/st.md), [.TEMP](articles/temp.md) |
| Run statistical analyses | [.MC](articles/mc.md), [.DISTRIBUTION](articles/distribution.md) |
| Choose solver settings or conditional blocks | [.OPTIONS](articles/options.md), [.IF](articles/if.md) |
| Define and reuse circuits | [.SUBCKT](articles/subckt.md), [X instances](articles/subcircuit-instance.md) |
| Connect nodes and share supplies | [.CONNECT](articles/connect.md), [.GLOBAL](articles/global.md) |
| Define and extend device models | [.MODEL](articles/model.md), [.APPENDMODEL](articles/appendmodel.md) |
| Load files and library sections | [.INCLUDE](articles/include.md), [.LIB](articles/lib.md) |

### Devices

| Family | Reference |
| --- | --- |
| Passive components | [R resistors](articles/resistor.md), [C capacitors](articles/capacitor.md), [L inductors](articles/inductor.md), [K mutual inductance](articles/mutual-inductance.md) |
| Independent sources | [V voltage](articles/voltage-source.md), [I current](articles/current-source.md) |
| Controlled voltage sources | [E voltage-controlled](articles/vcvs.md), [H current-controlled](articles/ccvs.md), [BVDelay delayed voltage](articles/voltage-delay.md) |
| Controlled current sources | [G voltage-controlled](articles/vccs.md), [F current-controlled](articles/cccs.md) |
| Behavioral modeling | [B sources](articles/behavioral-source.md), [LAPLACE transfer sources](articles/laplace.md) |
| Semiconductors | [D diodes](articles/diode.md), [Q bipolar transistors](articles/bjt.md) ([Preamps](articles/transistor-preamp-junior-guide.md) · [Power Amps](articles/transistor-amp-speaker-power-junior-guide.md) · [Transistor vs. Tube Audio](articles/transistor-vs-tube-audio-junior-guide.md)), [J JFETs](articles/jfet.md), [M MOSFETs](articles/mosfet.md) ([Audio Circuits](articles/jfet-mosfet-audio-circuits-junior-guide.md)) |
| Switches and lines | [S voltage switches](articles/voltage-switch.md), [W current switches](articles/current-switch.md), [T transmission lines](articles/transmission-line.md) |

### Optional components

Install `SpiceSharpParser.CustomComponents` for these models. See the
[package guide](../SpiceSharpParser.CustomComponents/README.md) for setup.

- [LTspice A-device examples](articles/a-devices.md)
- [Digital logic and 555 timer](articles/digital-subcircuits.md)
- [Analog special functions and vacuum tubes](articles/analog-subcircuits.md) ([Power Tubes Junior Guide & Lab](articles/power-tubes-junior-guide.md) ([lab](interactive/power-tubes-junior-lab.html)) · [Koren guide](articles/koren-tube-model-guide.md) · [triodes](articles/triode-junior-guide.md) · [pentodes](articles/pentode-junior-guide.md) · [19 junior circuit labs](articles/tube-circuits-junior-labs.md) · [characteristics & plots](articles/vacuum-tube-characteristics.md) · [animated HTML explorer](interactive/vacuum-tubes-explorer.html))
- [Ideal diodes](articles/ideal-diode.md)
- [Charge-defined capacitors and flux-defined inductors](articles/nonlinear-passives.md)

## Chapter guides

Use the first link for the walkthrough or jump to the chapter you need.

| Guide | Chapters |
| --- | --- |
| [Measurements](articles/meas.md) | [Timing and crossings](articles/meas-timing.md) · [Statistics, derivatives and expressions](articles/meas-statistics.md) |
| [Fourier analysis](articles/four.md) | [Analyze samples in C#](articles/four-waveform-analyzer.md) · [Theory and algorithm](articles/four-theory.md) |
| [LAPLACE sources](articles/laplace.md) | [Practical models and worked examples](articles/laplace-examples.md) |
| [Transient integration](articles/transient-integration-methods.md) | [Circuits](articles/transient-examples.md) · [Matrix](articles/transient-matrix.md) · [History](articles/transient-history.md) · [Components](articles/transient-components.md) |
| [Digital components](articles/digital-subcircuits.md) | [Logic and truth tables](articles/digital-logic.md) · [C# and 555 examples](articles/digital-examples.md) |
| [Analog subcircuits & tubes](articles/analog-subcircuits.md) | [Power Tubes Junior Guide & Lab](articles/power-tubes-junior-guide.md) ([workbench](interactive/power-tubes-junior-lab.html)) · [Koren guide](articles/koren-tube-model-guide.md) · [Triodes](articles/triode-junior-guide.md) · [Pentodes](articles/pentode-junior-guide.md) · [19 Junior Labs](articles/tube-circuits-junior-labs.md) ([Self-Bias](articles/tube-self-bias-junior-guide.md) · [Push-Pull](articles/tube-push-pull-junior-guide.md) · [Transformer](articles/tube-transformer-junior-guide.md) · [Overdrive](articles/tube-guitar-overdrive-junior-guide.md) · [Coupling](articles/tube-coupling-bandwidth-junior-guide.md) · [NFB](articles/tube-nfb-damping-junior-guide.md) · [Phase Splitters](articles/tube-phase-splitter-junior-guide.md) · [Power Supply](articles/tube-power-supply-sag-junior-guide.md) · [Volume/Bright](articles/tube-volume-bright-cap-junior-guide.md) · [SOA](articles/tube-soa-dissipation-junior-guide.md) · [RIAA Phono](articles/tube-riaa-phono-junior-guide.md) · [Real-Time `.TRAN`](articles/tube-realtime-tran-junior-guide.md) · [Newton/Koren](articles/tube-newton-koren-junior-guide.md) · [Blocking Bloom](articles/tube-blocking-distortion-junior-guide.md) · [Oversampling](articles/tube-aliasing-oversampling-junior-guide.md) · [Schur MNA](articles/tube-schur-mna-junior-guide.md) · [Ultra-Linear/SRPP](articles/tube-ultralinear-srpp-junior-guide.md) · [Cold-Clippers/Pre-EQ](articles/tube-cold-clipper-pre-eq-junior-guide.md) · [Output & Power Transformers](articles/tube-output-power-transformer-junior-guide.md)) · [Hear Your Tubes (`.WAVE`)](articles/tube-audio-wave-lab.md) · [Characteristics](articles/vacuum-tube-characteristics.md) · [12-Tube Explorer](interactive/vacuum-tubes-explorer.html) |
| [Ideal diode](articles/ideal-diode.md) | [Examples and sweeps](articles/ideal-diode-examples.md) · [Equations](articles/ideal-diode-equations.md) · [Implementation](articles/ideal-diode-implementation.md) |
| [How SpiceSharp solves circuits](articles/spicesharp-architecture.md) | [17 Interactive Junior Labs](articles/spicesharp-under-the-hood-junior-labs.md) ([MNA Stamps](articles/solver-lab-01-mna-stamps-junior-guide.md) · [Voltage Branches](articles/solver-lab-02-voltage-branch-mna-junior-guide.md) · [Controlled Sources](articles/solver-lab-03-controlled-sources-junior-guide.md) · [Sparse LU Game](articles/solver-lab-04-sparse-lu-pivoting-junior-guide.md) · [Norton Companion](articles/solver-lab-05-nonlinear-companion-junior-guide.md) · [`pnjlim`](articles/solver-lab-06-pnjlim-convergence-junior-guide.md) · [Homotopy](articles/solver-lab-07-homotopy-rescues-junior-guide.md) · [`.AC` Complex](articles/solver-lab-08-ac-complex-matrix-junior-guide.md) · [Adaptive `.TRAN`](articles/solver-lab-09-adaptive-lte-timesteps-junior-guide.md) · [Charge `Q(V)`](articles/solver-lab-10-charge-flux-conservation-junior-guide.md) · [C# Lifecycle](articles/solver-lab-11-entity-behavior-lifecycle-junior-guide.md) · [Auto-Diff](articles/solver-lab-12-behavioral-autodiff-junior-guide.md) · [Compiler Pipeline](articles/solver-lab-13-parser-compiler-pipeline-junior-guide.md) · [BDF2 L-Stability](articles/solver-lab-14-bdf2-l-stability-junior-guide.md) · [Live Adaptive `.TRAN`](articles/solver-lab-15-live-adaptive-tran-junior-guide.md) · [`.NOISE` Adjoint](articles/solver-lab-16-noise-adjoint-matrix-junior-guide.md) · [Custom Audio Component](articles/solver-lab-17-custom-audio-component-junior-guide.md)) · [All 16 chapters](articles/spicesharp-architecture.md#chapters) |

## API Reference

| C# task | Guide |
| --- | --- |
| Generate a netlist and vary component values | [CircuitBuilder and standard values](articles/circuit-builder.md) |
| Inspect a circuit and check the operating point | [CircuitInspector and SmokeTester](articles/circuit-inspection.md) |
| Compare designs and estimate sensitivity | [DesignSpaceExplorer and SensitivityAnalyzer](articles/design-exploration.md) |
| Analyze captured waveforms | [WaveformAnalyzer](articles/four-waveform-analyzer.md#waveformanalyzer-in-c) |
| Use a SPICE library in a C# circuit | [Programmatic subcircuit libraries](articles/subcircuit-library.md) |
| Generate C# from SPICE text | [SpiceSharpCSharpWriter](articles/csharp-writer.md) |

The [project guide](../../PROJECT_GUIDE.md) covers the public API with C#
examples. The source documents the [compiler](../SpiceSharpParser/SpiceCompiler.cs),
[options](../SpiceSharpParser/SpiceCompileOptions.cs), and
[compilation result](../SpiceSharpParser/SpiceCompilationResult.cs).
