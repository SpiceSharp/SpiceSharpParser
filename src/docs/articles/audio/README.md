# Audio circuits

[Documentation](../../index.md) · [Audio learning path](../../learning-paths.md#audio-path) · [SPICE reference](../README.md) · [Vacuum tubes](../tubes/README.md)

Start with the [audio handbook](audio-circuits-spice-junior-handbook.md).
In the [companion lab](../../interactive/audio-circuits-spice-handbook-lab.html),
adjust the volume, change the filter and watch the signal at each stage.
Open the HTML files from a local checkout to use the labs offline.

Jump to [audio basics](#audio-basics), [levels and gain](#levels-and-gain),
[tone and filters](#tone-and-filters), [amplifiers and speakers](#amplifiers-and-speakers)
or [troubleshooting](#troubleshooting).

## Audio basics

Each short guide includes a schematic, a plot and a small SPICE experiment.

| Guide | Question to test |
| --- | --- |
| 1. [Volume knobs and potentiometers](audio-basics-volume-potentiometers.md) | Why can a long cable make a volume control lose treble? |
| 2. [Phase, polarity and summing](audio-basics-phase-polarity-summing.md) | What cancels when you add a delayed copy of a signal? |
| 3. [Negative feedback](audio-basics-negative-feedback.md) | How does feedback change gain, distortion and bandwidth? |
| 4. [Supply ripple and rejection](audio-basics-power-supply-ripple.md) | How much ripple reaches the output when you change the reservoir capacitor? |
| 5. [Microphones and pickups](audio-basics-microphones-pickups.md) | How does input impedance affect a passive pickup? |
| 6. [Audio transformers](audio-basics-audio-transformers.md) | What load does the amplifier see across a transformer? |

## Levels and gain

- [Trace the signal from microphone to speaker](analog-audio-signal-chain-levels-junior-guide.md) and check the voltage and impedance at each connection.
- [Convert decibels and set gain](decibels-gain-staging-junior-guide.md), then [test headroom in the gain lab](../../interactive/decibels-gain-staging-lab.html).
- [Read an audio specification](audio-specs-decoder-junior-guide.md) to compare RMS power, noise and distortion.

## Tone and filters

| Design goal | Guide | Try it |
| --- | --- | --- |
| Choose a cutoff or shape a frequency band | [Filters, EQ and tone controls](audio-filters-eq-tone-controls-junior-guide.md) | [Sweep an RC filter](../ac.md) |
| Build an active tone control | [Op-amps and Baxandall EQ](opamp-audio-junior-guide.md) | [Op-amp lab](../../interactive/opamp-audio-lab.html) |
| Compare clipping circuits | [Guitar pedals and diode clipping](guitar-pedals-clipping-junior-guide.md) | [Pedal lab](../../interactive/guitar-pedals-clipping-lab.html) |

## Amplifiers and speakers

Choose an [amplifier class](audio-amplifier-classes-junior-guide.md), then follow the signal from the input stage to the load.

| Task | Guide | Interactive lab |
| --- | --- | --- |
| Set the input bias | [Transistor preamps](transistor-preamp-junior-guide.md) | [Preamp](../../interactive/transistor-preamp-lab.html) |
| Compare high-impedance inputs and power stages | [JFET and MOSFET audio circuits](jfet-mosfet-audio-circuits-junior-guide.md) | [FET workbench](../../interactive/jfet-mosfet-audio-lab.html) |
| Compare amplifier technologies | [Transistor and tube audio](transistor-vs-tube-audio-junior-guide.md) | [Stage comparison](../../interactive/transistor-vs-tube-audio-lab.html) |
| Drive a speaker | [Transistor power amps](transistor-amp-speaker-power-junior-guide.md) | [Speaker power](../../interactive/transistor-amp-speaker-power-lab.html) |
| Estimate heat dissipation | [Heat sinks and thermal runaway](audio-thermal-heat-management-junior-guide.md) | [Thermal lab](../../interactive/audio-thermal-heat-lab.html) |
| Read an impedance curve | [Speaker impedance and crossovers](speaker-impedance-plots-junior-guide.md) | [Crossover lab](../../interactive/speaker-impedance-plots-lab.html) |
| Compare listening devices | [Speaker and headphone response](speaker-headphone-response-junior-guide.md) | [Response lab](../../interactive/speaker-headphone-response-lab.html) |

For a complete design, try the [Fetzer Valve preamp](../../../../circuits/cookbook/pure-spice/jfet-fetzer-valve-preamp/README.md)
or the [Class AB power amplifier](../../../../circuits/cookbook/pure-spice/bjt-class-ab-audio-amplifier/README.md).

## Troubleshooting

- **Hum after connecting two devices** — Trace [cables, ground loops and balanced inputs](audio-grounding-balanced-hum-junior-guide.md) and [compare connections](../../interactive/audio-grounding-hum-lab.html).
- **Hiss or distortion** — Use the [noise and distortion guide](audio-noise-distortion-troubleshooter-junior-guide.md) to decide when to run [`.NOISE`](../noise.md) or [`.FOUR`](../four.md).
