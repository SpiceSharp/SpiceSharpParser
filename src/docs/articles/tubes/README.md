# Vacuum tubes and amplifiers

[Documentation](../../index.md) · [Audio circuits](../audio/README.md) · [SPICE reference](../README.md) · [Tube lab directory](tube-circuits-junior-labs.md#lab-directory)

Start with [power tubes](power-tubes-junior-guide.md) and the
[interactive workbench](../../interactive/power-tubes-junior-lab.html).
To run the examples that use `standard-analog.lib`, follow the
[CustomComponents setup](../../../SpiceSharpParser.CustomComponents/README.md)
and check the [analog library pin order](../analog-subcircuits.md#vacuum-triodes).

## Running the examples

> **Simulation only.** An amplifier can retain dangerous charge after power is disconnected. These examples omit protections and some exceed published device limits. See [OSHA on stored electrical energy](https://www.osha.gov/laws-regs/regulations/standardnumber/1910/1910.333).

1. To explore without installing anything, open a linked HTML lab in a browser. Its controls may cover more cases than the short netlist.
2. To reproduce a SPICE result, copy one complete block into a `.cir` file, keeping the title on the first line. Put [standard-analog.lib](../../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib) beside it if the file uses `.INCLUDE`. Compile with `SpiceCompiler.CompileFile` and run the simulations as in the [project guide](../../../../PROJECT_GUIDE.md#quick-example).
3. For a C# console example, reference `SpiceSharpParser.CustomComponents`. The `LoadBuiltIn()` examples obtain the models from the package. For `CompileText` examples with `.INCLUDE`, put the library in the working directory.

| Look for | What to read |
| --- | --- |
| `.OP` | DC bias before any signal is applied |
| `.DC` | A new operating point at each source value |
| `.AC` | Linear response near the bias point. With a 1 V AC test input, the output magnitude equals the magnitude of the voltage gain numerically. |
| `.TRAN` | Voltages and currents over time, including clipping |
| `.SAVE` and `.PRINT` | Saved signals and tabular output |
| `.MEAS` and `.FOUR` | Named values and harmonic analysis at a specified fundamental |

A voltage source delivering current usually has a **negative** branch current. For a source feeding just the plate, read `-I(VP)` as positive plate current. Use `V(p,k)` for plate voltage relative to the cathode. Node `0` is ground. The subcircuit terminals are in **model order**, independent of physical socket numbering.

## Tube models

| Question | Guide | Explore offline |
| --- | --- | --- |
| What does the grid control? | [How triodes work](triode-junior-guide.md) | [Triode animation](../../interactive/triode-junior-animation.html) |
| What does a screen grid change? | [How pentodes work](pentode-junior-guide.md) | [Pentode animation](../../interactive/pentode-junior-animation.html) |
| How do model parameters shape current? | [Koren tube model](koren-tube-model-guide.md) | [Koren playground](../../interactive/koren-junior-playground.html) |
| How do different tubes compare? | [Characteristic curves](vacuum-tube-characteristics.md) | [12-tube explorer](../../interactive/vacuum-tubes-explorer.html) |

## Amplifier stages

Each guide pairs a schematic with a runnable netlist and plots. Follow the
six stages in order or choose the circuit that answers your question.

| Circuit | What to compare |
| --- | --- |
| 1. [Cathode follower](tube-topology-cathode-follower.md) | Voltage gain and output impedance as the load decreases |
| 2. [Direct-coupled preamp](tube-topology-direct-coupled-preamp.md) | A plate resistor and an active current source as loads |
| 3. [Cascode and grounded grid](tube-topology-cascode-ground-grid.md) | High-frequency response and the Miller effect |
| 4. [Choke loading and parafeed](tube-topology-choke-parafeed.md) | DC plate headroom and the AC path through the output transformer |
| 5. [Paraphase phase splitter](tube-topology-paraphase.md) | Gain and phase balance at the two outputs |
| 6. [Parallel single-ended 300B](tube-topology-parallel-single-ended.md) | Output power and distortion with one or two triodes |

## Tube labs and complete circuits

The [19-lab directory](tube-circuits-junior-labs.md#lab-directory) pairs each
guide with its offline HTML experiment. Open the HTML file from a local checkout.

| Project | Start with | Complete example |
| --- | --- | --- |
| Guitar overdrive | [Clipping and tone controls](tube-guitar-overdrive-junior-guide.md) | [ECC83 guitar preamp](../../../../circuits/cookbook/custom-components/tube-guitar-overdrive-preamp/README.md) |
| Vinyl playback | [RIAA equalization](tube-riaa-phono-junior-guide.md) | [Phono preamp](../../../../circuits/cookbook/custom-components/tube-riaa-phono-preamp/README.md) |
| Speaker amplifier | [Push-pull operation](tube-push-pull-junior-guide.md) | [EL34 push-pull amplifier](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md) or [300B single-ended amplifier](../../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md) |
| Real-time playback | [Record and hear tube audio](tube-audio-wave-lab.md) | [Tube Audio Studio](../../../../samples/tube-audio-studio/README.md) |

See [`.WAVE`](../wave.md) for WAV export syntax and the [solver labs](../solver/labs/README.md) for the numerical methods behind the waveforms.
