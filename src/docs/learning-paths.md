# Learning paths

Choose a route by what you want to do. Each lesson links to an article,
a task and a result you can check. Follow the links at the end of each
article to continue. You can also [look up a single statement](index.md#articles).

| Start here | What you will be able to do |
| --- | --- |
| [Beginner](#beginner) | Read a circuit, run it in C# and explain its output. |
| [Intermediate](#intermediate) | Vary component values, reuse a circuit and check tolerances. |
| [Very Easy Audio Basics](#very-easy-audio-basics) | Read one idea and run one tiny SPICE check for six essential analog audio topics. |
| [Easy Tube Amp & Preamp Circuits](#easy-tube-amp-and-preamp-circuits) | Learn six classic tube preamp and power-amp topologies with schematics, SPICE plots, and runnable netlists. |
| [JFET and MOSFET Audio Circuits](#jfet-and-mosfet-audio-circuits) | Build high-impedance JFET buffers, warm Fetzer-style overdrive, and Class A/AB power MOSFET stages. |
| [Audio path](#audio-path) | Go from sound and SPICE basics to tubes, speakers, filters, and troubleshooting. |
| [Advanced](#advanced) | Model a filter from its response and trace a result through the solver. |

Use the [console setup](articles/intro.md#installation) for the C# examples.
You can also work through the diagrams and check your predictions against
the plots before installing anything.

## Beginner

**Goal** — Predict a voltage, then find out how it changes over time
and frequency. You only need the core package.

| Lesson | Try it | Check your result |
| --- | --- | --- |
| 1. [Read a netlist](articles/netlist-basics.md) | Trace the path from `IN` through both resistors to ground. | The 6 V supply drives 2 mA. The output is 4 V. |
| 2. [Run your first simulation](articles/intro.md) | Run the filter program and find the 1 kHz row. | The output is about 0.157 V. |
| 3. [Find an operating point](articles/op.md) | Double the divider supply from 6 V to 12 V. | The output doubles to 8 V. |
| 4. [Sweep a source](articles/dc.md) | Look at the current through `V1` at +10 V. | It is −1 A because current leaves the positive terminal. |
| 5. [Watch a capacitor charge](articles/tran.md) | Find the voltage after one time constant, 10 ms. | The output has reached 6.32 V of its final 10 V. |
| 6. [Read a frequency sweep](articles/ac.md) | Locate the cutoff on the gain and phase plots. | At about 159 Hz the gain is −3.01 dB and phase is −45°. |
| 7. [Measure a rise time](articles/meas.md) | Time the rise from 1 V to 9 V. | The two crossings are about 21.97 ms apart. |

### Beginner challenge

In the [rise-time example](articles/meas.md), halve `R1` from 10 kΩ to
5 kΩ and leave the thresholds alone. Predict the result before you run it.

**Check.** The time constant halves, so the rise time falls to about
10.99 ms. The final voltage stays at 10 V. If you got a different answer,
check the [time units and maximum step](articles/tran.md#syntax).

Continue to [Intermediate](#intermediate) or try the
[loaded voltage divider recipe](../../circuits/cookbook/pure-spice/loaded-voltage-divider/README.md).

## Intermediate

**Goal** — Explore how component choices and different loads change a
circuit. Start here if you can already run an operating point and an AC
sweep. Keep the [output guide](articles/intro.md#collecting-results)
open if you are collecting samples in C#.

| Lesson | Try it | Check your result |
| --- | --- | --- |
| 1. [Name a parameter](articles/param.md) | Derive the capacitor value for a 1 kHz cutoff and 1 kΩ resistor. | The capacitor is about 159 nF. |
| 2. [Compare several loads](articles/step.md) | Sweep the lower resistor through 1 kΩ, 2 kΩ and 5 kΩ. | The three operating points are 3 V, 4 V and 5 V. |
| 3. [Reuse a subcircuit](articles/subckt.md) | Compare two instances that share a supply. | Only the second instance overrides the lower resistor. Its output is 4 V instead of 3 V. |
| 4. [Read a diode curve](articles/diode.md) | Compare the forward current with the saved source current. | At +1 V the diode conducts about 282 mA. The source current has the opposite sign. |
| 5. [Follow a CMOS inverter](articles/mosfet.md) | Identify which transistor discharges the output when the input is high. | The NMOS device `M2` pulls the output toward ground. |
| 6. [Test a tolerance](articles/mc.md) | Allow the top resistor to vary by ±5%. | All 100 results should fall between about 2.93 V and 3.08 V. |

### Intermediate challenge

In the [divider sweep](articles/step.md), try both 3 V and 6 V supplies
with all three loads. How many results should you get?

**Check.** Six combinations give two groups of three voltages. At 3 V,
expect 1.5 V, 2 V and 2.5 V. At 6 V, expect 3 V, 4 V and 5 V. If the
program reads one result, check the loop over `model.Simulations` and
[select the exports for each run](articles/intro.md#parameter-sweeps-step).

Continue to [Advanced](#advanced), or try [design exploration](articles/design-exploration.md)
to choose resistors under a current limit. If you are here for audio, use the
[Audio path](#audio-path) below.

## Very Easy Audio Basics

These six short articles are the gentlest entry into analog audio. Read one
at a time: each explains a single idea, shows a figure, and finishes with tiny
SPICE netlists and measured results.

| Article | What you will be able to explain |
| --- | --- |
| [Volume knobs & potentiometers](articles/audio-basics-volume-potentiometers.md) | Linear vs audio taper, wiper source resistance, cable capacitance, and input loading. |
| [Phase, polarity & summing](articles/audio-basics-phase-polarity-summing.md) | Why inverted signals cancel and why a delay creates comb filtering. |
| [Negative feedback](articles/audio-basics-negative-feedback.md) | Closed-loop gain, gain desensitization, distortion reduction, and bandwidth extension. |
| [Clean power: rectifier, ripple & PSRR](articles/audio-basics-power-supply-ripple.md) | How a reservoir capacitor smooths 100/120 Hz ripple and why PSRR matters. |
| [Microphones & pickups](articles/audio-basics-microphones-pickups.md) | Dynamic mic loading, piezo high-pass loss, and 48 V phantom power. |
| [Audio transformers](articles/audio-basics-audio-transformers.md) | Turns ratio, reflected impedance, bass inductance, and ground isolation. |

## Easy Tube Amp and Preamp Circuits

Six approachable, illustrated guides to classic vacuum-tube preamp and power-amp
building blocks. Each guide includes a color-coded schematic diagram, a
SPICE-verified plot, and runnable netlists using `standard-analog.lib`.

| Article | What you will be able to explain |
| --- | --- |
| [Tube cathode follower](articles/tube-topology-cathode-follower.md) | Why a unity-gain buffer drops output impedance to `~108 Ω` and drives `600 Ω` loads cleanly. |
| [Direct-coupled preamp & active CCS load](articles/tube-topology-direct-coupled-preamp.md) | Eliminating interstage coupling caps with a DC-coupled follower and unlocking `μ ≈ 100×` with a CCS. |
| [Cascode & grounded-grid stages](articles/tube-topology-cascode-ground-grid.md) | Defeating Miller capacitance for `80×` high-bandwidth gain and flat `1 MHz` grounded-grid response. |
| [Choke loading & parafeed output](articles/tube-topology-choke-parafeed.md) | Preserving full `B+` headroom with a plate choke and driving `600 Ω` through a DC-free parafeed transformer. |
| [Paraphase phase splitter](articles/tube-topology-paraphase.md) | Generating `65×` `180°`-opposite push-pull drive with two triodes and one `14.9 kΩ` balance resistor. |
| [Parallel single-ended 300B power amp](articles/tube-topology-parallel-single-ended.md) | Doubling Class A single-ended power (`2.96 W → 5.91 W`) by paralleling two `300B`s into half the primary impedance. |

## JFET and MOSFET Audio Circuits

One illustrated guide that bridges vacuum-tube audio and solid-state design:
square-law JFET stages, `1 MΩ+` pickup and piezo inputs, the Fetzer Valve,
JFET source followers compared with tube cathode followers, and Class A/AB
power MOSFET stages with thermal and switching checks.

| Article | What you will be able to explain |
| --- | --- |
| [JFET & MOSFET Audio Circuits](articles/jfet-mosfet-audio-circuits-junior-guide.md) ([lab](interactive/jfet-mosfet-audio-lab.html)) | Why `J201`/`2N5457` square-law stages favor even `H2`, how a `1 MΩ` gate avoids pickup loading, why a `2N5457` follower has higher `Z_out` than an `ECC88`, and how MOSFET Class AB stages deliver `8.84 W` with zero gate current. |

## Audio path

For the gentlest on-ramp, read the [Very Easy Audio Basics](#very-easy-audio-basics)
series above. Then start from absolute zero with the [Complete Junior Audio Circuits with SPICE Handbook](articles/audio-circuits-spice-junior-handbook.md)
([interactive lab](interactive/audio-circuits-spice-handbook-lab.html)), and pick the track you need:

| Track | Start here | Then continue with |
| --- | --- | --- |
| **Foundations** | [Signal chain, levels & impedance](articles/analog-audio-signal-chain-levels-junior-guide.md), [Decibels & gain staging](articles/decibels-gain-staging-junior-guide.md) ([lab](interactive/decibels-gain-staging-lab.html)) | [Audio specs decoder](articles/audio-specs-decoder-junior-guide.md) |
| **Tone & filters** | [Filters, EQ & tone controls](articles/audio-filters-eq-tone-controls-junior-guide.md) | [Op-amps, active filters & Baxandall EQ](articles/opamp-audio-junior-guide.md) ([lab](interactive/opamp-audio-lab.html)), [Guitar pedals & diode clipping](articles/guitar-pedals-clipping-junior-guide.md) ([lab](interactive/guitar-pedals-clipping-lab.html)) |
| **Amplifiers & speakers** | [Audio amplifier classes & topologies](articles/audio-amplifier-classes-junior-guide.md) | [Transistor preamps](articles/transistor-preamp-junior-guide.md) ([lab](interactive/transistor-preamp-lab.html)), [Transistor power amps & speakers](articles/transistor-amp-speaker-power-junior-guide.md) ([lab](interactive/transistor-amp-speaker-power-lab.html)), [Transistor vs. tube audio](articles/transistor-vs-tube-audio-junior-guide.md) ([lab](interactive/transistor-vs-tube-audio-lab.html)), [JFET & MOSFET audio circuits](articles/jfet-mosfet-audio-circuits-junior-guide.md) ([lab](interactive/jfet-mosfet-audio-lab.html)), [Heat, heatsinks & thermal runaway](articles/audio-thermal-heat-management-junior-guide.md) ([lab](interactive/audio-thermal-heat-lab.html)), [Speaker impedance & crossovers](articles/speaker-impedance-plots-junior-guide.md) ([lab](interactive/speaker-impedance-plots-lab.html)), [Speaker & headphone response](articles/speaker-headphone-response-junior-guide.md) ([lab](interactive/speaker-headphone-response-lab.html)) |
| **Tubes** | [Power tubes](articles/power-tubes-junior-guide.md) ([workbench](interactive/power-tubes-junior-lab.html)), [Koren tube model](articles/koren-tube-model-guide.md) | [Triodes](articles/triode-junior-guide.md), [Pentodes](articles/pentode-junior-guide.md), [19 hands-on tube labs](articles/tube-circuits-junior-labs.md), [Hear your tubes](articles/tube-audio-wave-lab.md) |
| **Troubleshooting** | [Audio cables, ground loops & balanced XLR](articles/audio-grounding-balanced-hum-junior-guide.md) ([lab](interactive/audio-grounding-hum-lab.html)) | [Audio noise, hiss, hum & distortion](articles/audio-noise-distortion-troubleshooter-junior-guide.md) |

## Advanced

**Goal** — Connect a model's equations to the simulated waveform. Start
here if you are comfortable with voltage and current direction, time
constants and frequency sweeps.

| Lesson | Try it | Check your result |
| --- | --- | --- |
| 1. [Write a behavioral source](articles/behavioral-source.md) | Predict the outputs at a 2 V input. | `HALF` is 1 V and `COPY` is 2 V. |
| 2. [Interpret a transfer function](articles/laplace-basics.md) | Apply a 1 V signal at the sensor filter's 10 kHz cutoff. | Its low-frequency gain is 2, so the output magnitude at cutoff is about 1.414 V. |
| 3. [Model a filter with LAPLACE](articles/laplace.md) | Compare the transfer source with the original RC filter at 1 kHz. | Both give about 0.157 V with a 1 V input. |
| 4. [Follow a charging step](articles/transient-integration-methods.md) | Compare this 1 kΩ circuit with the [10 kΩ circuit](articles/tran.md). When does each reach 63% of its final voltage? | With the same 1 µF capacitor, the 5 V circuit reaches 3.16 V after 1 ms. The 10 V circuit reaches 6.32 V after 10 ms. |
| 5. [Follow the solver](articles/spicesharp-architecture.md) | Balance the currents at `OUT` with a 6 V supply. Repeat for the 10 V supply in the [matrix example](articles/solver/mna.md#matrix-assembly-trace). | The same current flows through both resistors. It increases from 2 mA to about 3.33 mA. |

### Advanced challenge

Give the 1 ms low-pass filter a 2 ms time constant. Predict the cutoff
and the output magnitude at 1 kHz, then compare the two curves in the
[resistor sweep](articles/intro.md#parameter-sweeps-step).

**Check.** The cutoff drops from about 159 Hz to 80 Hz, and the 1 kHz
output falls from 0.157 V to 0.079 V. The DC gain stays at one.

To go further, [trace a rejected timestep](articles/solver/timesteps.md),
[model a nonlinear capacitor](articles/nonlinear-passives.md) with the
optional package or examine the [active anti-alias filter](../../circuits/cookbook/pure-spice/active-anti-alias-filter/README.md).
