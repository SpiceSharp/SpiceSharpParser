# Audio circuits with SPICE

[Audio guides](README.md) · [First lesson](handbook/01-volume.md) · [C# setup](#run-the-labs-in-c) · [Interactive workbench](../../interactive/audio-circuits-spice-handbook-lab.html)

A 1 V sine wave enters a volume control. How much voltage reaches the amplifier? In [lesson 1](handbook/01-volume.md), you can predict the answer with two resistors and check it in a simulation. The remaining lessons build up to a speaker driver.

Open the HTML workbench locally to explore the controls without installing .NET. To reproduce the measurements, use the [console program](#run-the-labs-in-c) below. All eight netlists use the core parser package.

## Choose a lesson

| Lesson | Question | Checkpoint |
| --- | --- | --- |
| <a id="chapter-1-what-is-sound-and-how-does-it-become-electricity"></a>[1. Volume](handbook/01-volume.md) | How does a wiper divide a voltage? | 1 V peak in, 0.4 V peak out |
| <a id="chapter-5-shaping-tone--high-pass-low-pass--basstreble-rc-filters"></a>[2. Filters](handbook/02-filters.md) | Which capacitor passes more bass? | 50 Hz output rises from 0.031 V to 0.953 V |
| <a id="chapter-6-impedance-z--why-connecting-two-good-circuits-can-ruin-both"></a>[3. Loading](handbook/03-loading.md) | Why did the signal disappear when I connected the input? | 0.167 V directly, almost 1 V through a buffer |
| <a id="chapter-7-dc-biasing--the-elevator-analogy--single-supply-audio"></a>[4. Bias](handbook/04-bias.md) | How can a signal swing both ways on one supply? | A 4.5 V midpoint on a 9 V supply |
| <a id="chapter-8-building-real-gain--your-first-transistor-preamp--op-amp-stage"></a>[5. Preamp](handbook/05-preamp.md) | Does the AC gain predict the waveform? | 20 mV peak becomes about 0.24 V peak |
| <a id="chapter-9-turning-clean-gain-into-musical-overdrive-and-reading-harmonics"></a>[6. Clipping](handbook/06-clipping.md) | Why does distortion rise faster than the peak? | Compare three feedback resistors |
| <a id="chapter-10-powering-audio-circuits--driving-real-8-ω-speakers"></a>[7. Output current](handbook/07-output.md) | Why does an 8 Ω load need a driver? | About 4.58 V peak across the load |
| <a id="chapter-11-putting-it-all-together--a-complete-4-stage-audio-system-in-spice"></a>[8. Complete system](handbook/08-system.md) | Where does the actual gain depart from the estimate? | Follow the 50 mV input through four stages |

<a id="chapter-13-running--automating-audio-spice-in-c-spicesharpparser"></a>

## Run the labs in C#

Use a .NET 8 console project. Run these commands once.

```shell
dotnet new console -n AudioLabs -f net8.0
cd AudioLabs
dotnet add package SpiceSharp-Parser
```

Replace `Program.cs` with this code. It reads a file path from the command line, checks for compilation errors, executes each analysis and prints any `.PRINT` tables, measurements and Fourier results.

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;

if (args.Length != 1)
{
    Console.Error.WriteLine("Run dotnet run -- 01-volume.cir");
    return 1;
}

var result = SpiceCompiler.CompileFile(args[0]);
foreach (var diagnostic in result.Diagnostics)
    Console.Error.WriteLine($"{diagnostic.Code} {diagnostic.Message}");

if (!result.Success)
    return 1;

var model = result.Model;
foreach (var simulation in model.Simulations)
    simulation.Execute(model.Circuit);

foreach (var table in model.Prints)
{
    Console.WriteLine(string.Join(", ", table.ColumnNames));
    foreach (var row in table.Rows)
        Console.WriteLine(string.Join(", ", row.Columns));
}

var failed = false;
foreach (var group in model.Measurements.Values)
{
    foreach (var m in group)
    {
        failed |= !m.Success;
        string value = m.Success ? m.Value.ToString("G6") : "measurement failed";
        Console.WriteLine($"{m.SimulationName}  {m.Name} = {value}");
    }
}

foreach (var report in model.FourierAnalyses)
{
    failed |= !report.Success;
    if (report.Success)
        Console.WriteLine($"{report.SignalName} THD = {report.TotalHarmonicDistortionPercent:F3}%");
    else
        Console.Error.WriteLine(report.ErrorMessage);
}

return failed ? 1 : 0;
```

Copy the entire SPICE block from [lesson 1](handbook/01-volume.md) into `01-volume.cir` next to `Program.cs`. Keep the first line and `.END`. Run `dotnet run -- 01-volume.cir`.

Look for `in_pk = 0.999845` and `out_pk = 0.399938`, allowing for rounding. Both values are in volts. To try the next lesson, save its file in the same folder and change the filename on the command line.

<a id="chapter-14-plain-english-junior-audio--spice-glossary"></a>

## Key ideas

- **Frequency** counts cycles per second. **Amplitude** describes the size of the signal. Specify peak, peak-to-peak or RMS when you compare readings.
- **Gain** is a ratio. For voltage gain in decibels, use `20 log₁₀(|Vout / Vin|)`. For a power ratio, use `10 log₁₀(Pout / Pin)`.
- **Impedance** describes how voltage and current are related at a frequency. Connecting a second stage can change the first stage's output.
- **Bias** is the resting operating point. **Headroom** is the available margin before the signal clips.
- **Harmonics** are multiples of a tone's fundamental frequency. The [Fourier report](../four.md) gives harmonic distortion for the simulated waveform. It does not measure acoustic quality.

## Reading the diagrams

![From the signal source through gain and tone controls to a driver and speaker.](../../figures/audio-handbook-signal-chain-diagram.svg)

Follow the signal from left to right. At each boundary, ask which stage sets the voltage and which stage draws the current. A buffer can help even when its voltage gain is one.

![Voltage divider, RC filters and the DC midpoint of a single-supply stage.](../../figures/audio-handbook-rc-pot-bias-diagram.svg)

<a id="chapter-2-reading-spice-netlists-like-a-street-map-zero-fear"></a>

<a id="chapter-3-the-five-essential-audio-parts-water--spring-analogies"></a>

Read a schematic by its node names. A resistor connects two nodes, a capacitor stores charge, and an inductor stores magnetic energy. A diode's current changes sharply with voltage. A transistor allows an input signal to control current from a supply. Use the [device reference](../README.md#devices) to check terminal order.

![Operating point, AC response, time waveform and harmonic spectrum for a preamp.](../../figures/audio-handbook-four-analyses-plot.svg)

| Question | Tool | Common mistake |
| --- | --- | --- |
| <a id="chapter-4-your-4-spice-x-ray-scopes-op-ac-tran-four"></a>Where does the circuit sit with no signal? | [`.OP`](../op.md) | Expecting a time waveform from a DC solve |
| Which frequencies pass? | [`.AC`](../ac.md) | Reading the real part `V(out)` when you want the magnitude `VM(out)` |
| Does the signal clip? | [`.TRAN`](../tran.md) | Using a step too large to resolve peaks |
| Which harmonics appear? | [`.FOUR`](../four.md) | Measuring before the startup transient has settled |

<a id="chapter-12-the-top-10-beginner-spice--audio-bugs-and-exact-fixes"></a>

## Troubleshooting

| Symptom | First check |
| --- | --- |
| The first component is missing | Include a title before the component lines. |
| A resistance is off by a factor of a billion | `M` means milli in SPICE. Use `MEG` for mega. |
| No AC response | The source needs an AC amplitude. `SIN(...)` defines its time waveform. |
| Unexpected DC level | Find the DC path from each node to ground. A series capacitor blocks DC. |
| A result is much smaller after connecting the next stage | Compare source and load impedances in [lesson 3](handbook/03-loading.md). |
| One measurement fails | Check the analysis name, time or frequency range, and whether the requested crossing occurred. |
| A sweep prints several numbers for one name | Match the simulation name to its parameter value. |
| The spectrum looks wrong | Check the fundamental, maximum time step and settling time. |
| A file fails to compile | Look up the [diagnostic code](../../diagnostics.md) and check the reported line. |

## Check your understanding

A 1 V peak sine wave goes through a divider with a gain of 0.4 and then a linear stage with a gain of 10. What peak and RMS voltages should you expect?

<details>
<summary>Check the calculation</summary>

The peak is `1 × 0.4 × 10 = 4 V`. For an undistorted sine centered on zero, the RMS voltage is `4 / √2 ≈ 2.83 V`. If the measured peak is smaller, check loading and clipping before revising the gain calculation.

</details>

<a id="chapter-15-where-to-go-next--your-complete-audio-lab-roadmap"></a>

## Continue by topic

- **Controls** — [Volume taper](audio-basics-volume-potentiometers.md), [phase and summing](audio-basics-phase-polarity-summing.md), [negative feedback](audio-basics-negative-feedback.md) and [supply ripple](audio-basics-power-supply-ripple.md).
- **Connections** — [Microphones and pickups](audio-basics-microphones-pickups.md), [transformers](audio-basics-audio-transformers.md), [signal levels](analog-audio-signal-chain-levels-junior-guide.md) and [gain staging](decibels-gain-staging-junior-guide.md).
- **Tone** — [Filters and EQ](audio-filters-eq-tone-controls-junior-guide.md), [op-amps](opamp-audio-junior-guide.md) and [guitar pedals](guitar-pedals-clipping-junior-guide.md).
- **Amplification** — [BJT preamps](transistor-preamp-junior-guide.md), [JFET and MOSFET stages](jfet-mosfet-audio-circuits-junior-guide.md), [power stages](transistor-amp-speaker-power-junior-guide.md) and [tube labs](../tubes/tube-circuits-junior-labs.md).
- **Measurements** — [Audio specifications](audio-specs-decoder-junior-guide.md), [ground loops](audio-grounding-balanced-hum-junior-guide.md) and [noise and distortion](audio-noise-distortion-troubleshooter-junior-guide.md).
