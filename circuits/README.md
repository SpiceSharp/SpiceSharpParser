# SpiceSharpParser Circuit Cookbook

Each recipe includes a complete SPICE netlist, a schematic, design calculations,
a response plot and measurements checked by regression tests. Start with the
[PWM converter](cookbook/pure-spice/pwm-dac/README.md) to turn a pulse train
into a steady voltage, or use the [RC sensor filter](cookbook/pure-spice/rc-sensor-input-filter/README.md)
to compare a frequency sweep with a transient response.

- [Run a circuit](#run-a-circuit) and compare the results with its guide.
- [Browse device examples](#other-runnable-examples) for a single model or a digital library feature.
- [Verify the cookbook](#verify-the-cookbook) after editing a recipe.
- [Look up SPICE statements and devices](../src/docs/articles/README.md).

## Cookbook Circuits

| Circuit | Track | Analyses | Difficulty | Main lesson |
| --- | --- | --- | --- | --- |
| [PWM digital-to-analog converter](cookbook/pure-spice/pwm-dac/README.md) | Pure SPICE | TRAN | Beginner | Duty-cycle averaging, ripple attenuation, and settling |
| [RC sensor filter and input protector](cookbook/pure-spice/rc-sensor-input-filter/README.md) | Pure SPICE | AC, TRAN | Simple | Noise filtering, bandwidth, rail clamps, and fault current |
| [BJT relay driver with flyback diode](cookbook/pure-spice/bjt-relay-driver/README.md) | Pure SPICE | TRAN | Simple | Inductive-load switching, saturation, flyback clamping, and release decay |
| [Loaded voltage divider and emitter-follower buffer](cookbook/pure-spice/loaded-voltage-divider/README.md) | Pure SPICE | OP, TRAN | Simple | Source loading, Thevenin resistance, transistor buffering, and output impedance |
| [Diode peak detector and AM envelope follower](cookbook/pure-spice/diode-envelope-detector/README.md) | Pure SPICE | TRAN | Simple | Diode-drop error, RC attack/release, carrier ripple, and envelope recovery |
| [Two-transistor astable LED flasher](cookbook/pure-spice/astable-led-flasher/README.md) | Pure SPICE | TRAN | Simple | Cross-coupled feedback, RC timing, transistor switching, and free-running oscillation |
| [Rectifier power supply](cookbook/pure-spice/rectifier-power-supply/README.md) | Pure SPICE | TRAN | Intermediate | Rectification, reservoir ripple, Zener regulation, and a load step |
| [BJT audio preamplifier](cookbook/pure-spice/bjt-audio-preamplifier/README.md) | Pure SPICE | OP, AC, TRAN, FOUR | Medium | Biasing, gain, bandwidth, coupling, loading, and harmonic distortion |
| [JFET Fetzer Valve 9 V guitar preamp](cookbook/pure-spice/jfet-fetzer-valve-preamp/README.md) | Pure SPICE | OP, AC, TRAN, FOUR | Simple | `1 MΩ` JFET input, `1 µF` bass-tightening shelf, and square-law asymmetric `H2` warmth (`3.82%` THD) |
| [Complementary BJT Class AB audio power amplifier](cookbook/pure-spice/bjt-class-ab-audio-amplifier/README.md) | Pure SPICE | OP, AC, TRAN, FOUR | Medium | `±15 V` diode-biased Class AB output stage, `0.33 Ω` emitter ballast, and `8 Ω` loudspeaker drive |
| [Active Baxandall bass/treble tone control](cookbook/pure-spice/opamp-baxandall-tone-control/README.md) | Pure SPICE | OP, AC, TRAN | Medium | Active shelving feedback EQ, `±15 dB` bass/treble range, and `1 kHz` unity hinge |
| [Guitar soft-clipping diode overdrive stage](cookbook/pure-spice/guitar-diode-overdrive-clipper/README.md) | Pure SPICE | OP, AC, TRAN, FOUR | Medium | Feedback-loop `1N4148` soft clipping, `720 Hz` mid-hump voicing, and `18.4%` overdrive THD |
| [Active anti-alias filter and ADC buffer](cookbook/pure-spice/active-anti-alias-filter/README.md) | Pure SPICE | AC, TRAN | Medium | Buffered filter poles, stopband attenuation, settling, and ADC loading |
| [Ideal-diode redundant power input](cookbook/custom-components/ideal-diode-power-or/README.md) | CustomComponents | TRAN | Intermediate | Supply OR-ing, automatic failover, handback, and reverse-current blocking |
| [Simple phase-locked loop](cookbook/custom-components/simple-pll/README.md) | CustomComponents | TRAN | Advanced | Phase detection, loop filtering, and voltage-controlled oscillation |
| [Balanced push-pull EL34 HiFi amplifier](cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md) | CustomComponents | OP, AC, TRAN, FOUR | Advanced | Direct-coupled LTP phase splitter, push-pull H2 cancellation, parafeed transformer, and global NFB |
| [Single-ended 300B triode HiFi amplifier](cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md) | CustomComponents | OP, AC, TRAN, FOUR | Advanced | Zero-feedback Class A SET triode biasing, parafeed damping, and H2-dominant harmonic spectra |
| [Dual-ECC83 passive RIAA vinyl phono preamplifier](cookbook/custom-components/tube-riaa-phono-preamp/README.md) | CustomComponents | OP, AC, TRAN, FOUR | Intermediate | 47 kΩ MM cartridge load, precision 4-part passive RIAA equalization (`±0.19 dB`), and unbypassed local cathode feedback |
| [Classic ECC83 guitar overdrive preamp + FMV tone stack](cookbook/custom-components/tube-guitar-overdrive-preamp/README.md) | CustomComponents | OP, AC, TRAN, FOUR | Intermediate | Asymmetric tube cutoff + grid-diode crunch, direct-coupled 12BH7A cathode follower, and FMV mid-scoop voicing |
| [Transmission-line termination](cookbook/pure-spice/transmission-line-termination/README.md) | Pure SPICE | TRAN | Difficult | Propagation delay, reflections, ringing, and impedance matching |

## Run a circuit

Use the complete `.cir` file linked in a recipe. Some guides show only part
of the netlist to explain a particular stage. Keep the title line and `.END`.

The pure-SPICE recipes need only [`SpiceSharp-Parser`](../src/docs/articles/intro.md).
The other track also uses [`SpiceSharpParser.CustomComponents`](../src/SpiceSharpParser.CustomComponents/README.md)
with LTspice parsing and custom reader mappings enabled. This example
references both projects from the checkout so one program can run either track.

With the .NET 8 SDK or later, run these commands once from the repository root.

```powershell
dotnet new console -o artifacts/CookbookDemo
dotnet add artifacts/CookbookDemo reference src/SpiceSharpParser/SpiceSharpParser.csproj
dotnet add artifacts/CookbookDemo reference src/SpiceSharpParser.CustomComponents/SpiceSharpParser.CustomComponents.csproj
```

Replace `artifacts/CookbookDemo/Program.cs` with the following code.

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;

if (args.Length == 0)
{
    Console.Error.WriteLine("Supply a .cir path and optionally --custom");
    return 1;
}

var options = new SpiceCompileOptions();
if (args.Length > 1 && args[1] == "--custom")
{
    options.Dialect = SpiceDialect.LTspice;
    options.ConfigureReader = settings => settings.UseCustomComponents();
}

var result = SpiceCompiler.CompileFile(args[0], options);
foreach (var diagnostic in result.Diagnostics)
    Console.Error.WriteLine(diagnostic);
if (!result.Success)
    return 1;

var model = result.Model;
foreach (var simulation in model.Simulations)
    simulation.Execute(model.Circuit);

var success = true;
foreach (var group in model.Measurements.Values)
{
    foreach (var measurement in group)
    {
        success &= measurement.Success;
        Console.WriteLine(measurement.Success
            ? $"{measurement.SimulationName}  {measurement.Name} = {measurement.Value:G6}"
            : $"{measurement.SimulationName}  {measurement.Name} failed");
    }
}
foreach (var analysis in model.FourierAnalyses)
{
    success &= analysis.Success;
    Console.WriteLine(analysis.Success
        ? $"{analysis.SignalName} THD = {analysis.TotalHarmonicDistortionPercent:G6}%"
        : analysis.ErrorMessage);
}
return success ? 0 : 1;
```

From the repository root, try one file from each track. The `--` separator
passes the remaining arguments to the example program. Use `--custom` for the
two CustomComponents recipes and the A-device examples.

```powershell
dotnet run --project artifacts/CookbookDemo -- "$PWD/circuits/cookbook/pure-spice/pwm-dac/pwm-dac.cir"
dotnet run --project artifacts/CookbookDemo -- "$PWD/circuits/cookbook/custom-components/simple-pll/simple-pll.cir" --custom
```

For the PWM converter, look for `output_average` near 2.01 V, `output_ripple`
near 0.000385 V and `settling_time` near 0.00557 s. Compare the numbers with
the [verified measurements](cookbook/pure-spice/pwm-dac/README.md#verified-measurements).
The guides often use mV, µA or ms where the program prints V, A or s.

The program reports [`.MEAS`](../src/docs/articles/meas.md) values and
[`.FOUR`](../src/docs/articles/four.md) distortion. To inspect individual
samples, read [`.PLOT`](../src/docs/articles/plot.md) series from
`model.XyPlots` after the run or read [`.SAVE`](../src/docs/articles/save.md)
exports during the simulation. See [diagnostics](../src/docs/diagnostics.md)
if compilation fails.

## Other Runnable Examples

| Example | What to inspect |
| --- | --- |
| [LTspice A-devices](a-devices/README.md) | Clock division, sampling, phase detection and five more eight-terminal device examples |
| [ECC83 and 12BH7A](vacuum-tubes/ecc83-12bh7a.cir) | [Vacuum triode](../src/docs/articles/analog-subcircuits.md#vacuum-triodes) amplifier bias, gain and cathode follower output swing |
| [ECC83 and EL84](vacuum-tubes/ecc83-el84-single-ended.cir) | [Single-ended pentode](../src/docs/articles/analog-subcircuits.md#vacuum-pentodes-and-beam-tetrodes) Class A1 amplifier with parafeed 5.2 kΩ : 8 Ω output transformer |
| [Stereo `.WAVE` Tube Audio Demo](vacuum-tubes/tube-sound-wave-demo.cir) | [Hear Your Tubes with `.WAVE`](../src/docs/articles/tubes/tube-audio-wave-lab.md) — 44.1 kHz stereo WAV comparing a Dry A5 guitar chord (Left) vs. ECC83 overdrive + 4.5 kHz cabinet filter (Right) |
| [Digital routing](digital-milestone-a/documentation.md) | Conditioning, multiplexing and bus release |
| [Clocked digital state](digital-milestone-b/documentation.md) | Latches, flip-flops, a register and a counter |

## Verify the cookbook

Run the following checks from the repository root. After
[installing the Python tools](../tools/cookbook-report/README.md#setup),
check the recipe structure, schematic layouts and SVG files.

```powershell
.\tools\cookbook-schematic\.venv\Scripts\cookbook-report
```

Run the [simulation regression suite](../src/SpiceSharpParser.Tests/CustomComponents/CircuitCookbookTests.cs)
to check that the circuits compile, run and produce the expected plots,
measurement ranges and harmonic distortion. This command works independently
of the Python tools.

```powershell
dotnet test src/SpiceSharpParser.Tests/SpiceSharpParser.Tests.csproj `
  --filter 'FullyQualifiedName~CircuitCookbookTests'
```

When editing a recipe, keep the calculations, experiments and model limitations
in its README consistent with the netlist. If the schematic changes, update
`schematic.toml`, [preview the SVG](../tools/cookbook-schematic/README.md#commands)
and regenerate it before rerunning the checks.
