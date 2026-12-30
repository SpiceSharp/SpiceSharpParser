# Learning paths

[Documentation](index.md) · [SPICE and C# reference](articles/README.md) · [Circuit cookbook](../../circuits/README.md)

Choose a path by what you want to do. Each lesson gives you a task and
a result to check. Use the [console setup](articles/intro.md#installation)
to run the C# examples, or try the predictions using the diagrams and plots.

| Path | Goal |
| --- | --- |
| [Beginner · 7 lessons](#beginner) | Read a circuit, run it in C# and explain its output. |
| [Intermediate · 6 lessons](#intermediate) | Vary values, reuse a circuit and check tolerances. |
| [Advanced · 5 lessons](#advanced) | Model a filter and trace a result through the solver. |
| [Audio path](#audio-path) | Follow a signal through a volume control, amplifier and speaker. |
| [Solver labs](articles/solver/labs/README.md) | Change a circuit and watch the equations and timesteps change. |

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
to choose resistors under a current limit. If you are here for audio, try the
[audio path](#audio-path).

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

## Audio path

Start with the [audio handbook](articles/audio/audio-circuits-spice-junior-handbook.md)
or choose one of the <a id="very-easy-audio-basics"></a>[six audio basics experiments](articles/audio/README.md#audio-basics).
For the interactive exercises, open the linked HTML files in a browser from your local checkout.

| Lesson | Try it | Check your result |
| --- | --- | --- |
| 1. [Adjust a volume control](articles/audio/audio-basics-volume-potentiometers.md) | Apply 1 V and set both controls halfway. | The linear pot gives 0.500 V and the example audio taper gives 0.125 V. |
| 2. [Sum two signals](articles/audio/audio-basics-phase-polarity-summing.md) | Delay one copy by 1 ms. Compare 500 Hz and 1 kHz. | The copies cancel at 500 Hz and reinforce at 1 kHz. |
| 3. [Set the gain](articles/audio/decibels-gain-staging-junior-guide.md) | Enter −40 dBV, then −20 dBV in the [gain lab converter](interactive/decibels-gain-staging-lab.html). | Adding 20 dB raises the voltage tenfold from 10 mV to 100 mV. |
| 4. [Drive a load](articles/tubes/tube-topology-cathode-follower.md) | Change the load from 1 MΩ to 600 Ω. Compare the follower with the common-cathode stage. | The follower gain falls from 0.96 to 0.82. The common-cathode gain falls from 22.7 to 4.43. |

### Choose a project

- <a id="jfet-and-mosfet-audio-circuits"></a>**Guitar preamp** — Follow the [JFET and MOSFET guide](articles/audio/jfet-mosfet-audio-circuits-junior-guide.md), try the [FET lab](interactive/jfet-mosfet-audio-lab.html) and run the [Fetzer Valve recipe](../../circuits/cookbook/pure-spice/jfet-fetzer-valve-preamp/README.md).
- **Speaker amplifier** — Compare [amplifiers and speakers](articles/audio/README.md#amplifiers-and-speakers), then change the heat sink in the [thermal lab](interactive/audio-thermal-heat-lab.html).
- <a id="easy-tube-amp-and-preamp-circuits"></a>**Tube amplifier** — Compare [six amplifier stages](articles/tubes/README.md#amplifier-stages), then select a [tube lab](articles/tubes/tube-circuits-junior-labs.md#lab-directory).
- **Unwanted noise** — Trace [signal levels](articles/audio/analog-audio-signal-chain-levels-junior-guide.md), check the [filter response](articles/audio/audio-filters-eq-tone-controls-junior-guide.md) and [identify hiss, hum or distortion](articles/audio/audio-noise-distortion-troubleshooter-junior-guide.md).

Browse all [audio guides](articles/audio/README.md) or [vacuum-tube guides](articles/tubes/README.md).
