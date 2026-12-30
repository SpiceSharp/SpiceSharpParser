# Record and compare tube audio with `.WAVE`

[Vacuum tubes](README.md) · [All labs](tube-circuits-junior-labs.md) · [.NET 10 WPF Audio Studio GUI](../../../../samples/tube-audio-studio/README.md) · [Lab 12: Real-Time `.TRAN`](tube-realtime-tran-junior-guide.md) · [Lab 14: Blocking Bloom](tube-blocking-distortion-junior-guide.md) · [Lab 15: Oversampling](tube-aliasing-oversampling-junior-guide.md) · [`.WAVE` Reference](../wave.md)

Create a stereo WAV file with a reference signal on the left and a simulated ECC83 preamp on the right. First use the repository’s built-in test signal. Then repeat with your own recording.

## First experiment

1. Follow the [circuit runner setup](../../../../circuits/README.md) to create the `artifacts/CookbookDemo` project and its program. The command below assumes that setup.
2. Open the [demo circuit](../../../../circuits/vacuum-tubes/tube-sound-wave-demo.cir) and check the output name. The writer overwrites an existing file in the process working directory. Choose a fresh name before running.
3. From the repository root, run the following command in PowerShell.

```powershell
dotnet run --project artifacts/CookbookDemo -- "$PWD/circuits/vacuum-tubes/tube-sound-wave-demo.cir" --custom
```

Expect about half a second of 16-bit stereo audio at 44,100 frames per second in `tube-dry-vs-crunch.wav`. Listen to the channels separately at matched playback levels. Compare the transients and sustained portion. In a waveform editor, check for flat peaks from the output limiter.

For an interactive Windows example, see the [Tube Audio Studio project](../../../../samples/tube-audio-studio/README.md).

## Key ideas

- A PCM sample represents signal amplitude at one instant. It does not specify the physical position of a speaker cone.
- `wavefile=` feeds a channel into a source. `.TRAN` simulates the circuit over time. `.WAVE` writes selected signals to a file.
- The 22 µs fixed simulation interval is about 45,455 steps per second. The output sample rate of 44,100 Hz is a separate setting. A fixed interval does not guarantee real-time playback or prevent aliasing.
- The two output expressions scale each signal and then clip it at ±0.95. This can add distortion. They do not measure and normalize the peak of the entire recording.

## Reading the signal path and plots

![Dual architecture diagram comparing offline SPICE .WAVE stereo re-amping against the live 4x oversampled WASAPI low-latency guitar rig in TubeAudioStudio.](../../figures/tube-audio-wave-pipeline-diagram.svg)

Follow the source to the reference branch and through the two triode stages. Look for the divider between stages and the output RC filter. The latter is a simple treble roll-off. It omits the detailed response of a loudspeaker and cabinet.

![Stereo .WAVE tube audio demo showing zoomed A5 power chord Dry clean versus ECC83 overdrive plus 4.5 kHz cabinet filter on the left, and four verified cookbook tube voices from 0.02% THD RIAA phono to 36% THD guitar crunch on the right.](../../figures/tube-wave-audio-comparison-plot.svg)

The plots compare configurations. For a controlled listening test, use one input clip throughout and change only one setting. If the processed recording is louder, match playback levels before drawing conclusions about tone.

## Process a recording

Use a short PCM WAV file called `my-dry-guitar.wav` with at least two seconds of audio. The example uses its first channel. Put the WAV file, the [model library](../../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib) and your netlist in the same working directory. See the [WAV input reference](../voltage-source.md#wave-file-input) for supported formats.

```spice
Re-amp your own dry guitar WAV through an ECC83 overdrive preamp + speaker cab
.INCLUDE "standard-analog.lib"
.OPTIONS METHOD=FIXEDTRAP

VBPLUS bplus 0 280

* Scale the input by 0.15 V per unit of normalized amplitude
VIN source 0 wavefile="my-dry-guitar.wav" chan=0 amplitude=0.15
RS source in1 10k
RG1 in1 0 1Meg

* Stage 1: ECC83 input with tight 2.2 uF bass shelf
RP1 bplus p1 100k
RK1 k1 0 1.5k
CK1 k1 0 2.2u
X1 p1 in1 k1 ECC83

* Preamp Gain divider (increase RGAIN2 for more drive) + 68k grid stopper
CC1 p1 gain_in 22n
RGAIN1 gain_in g2a 390k
RGAIN2 g2a 0 110k
RSTOP2 g2a g2 68k

* Stage 2: ECC83 asymmetric overdrive + simplified RC output filter
RP2 bplus p2 100k
RK2 k2 0 1.5k
CK2 k2 0 22u
X2 p2 g2 k2 ECC83
CCOUT p2 cab_in 47n
RCAB cab_in cab_out 10k
CCAB cab_out 0 3.3n
RLOAD cab_out 0 470k

* Apply separate gains and hard-limit the signals at +/-0.95
BDRY dry_wav 0 V=max(-0.95, min(0.95, V(source) * 5.0))
BTUBE tube_wav 0 V=max(-0.95, min(0.95, V(cab_out) / 85.0))
RDRY dry_wav 0 100k
RTUBE tube_wav 0 100k

.TRAN 22u 2 0 22u
.WAVE "my-tube-reamp-stereo.wav" 16 44100 V(dry_wav) V(tube_wav)
.END
```

Save the block as `reamp.cir` and run the same command with the path to this file in place of the demo circuit. Open `my-tube-reamp-stereo.wav`. If the reference has a peak input sample of 0.8, the source reaches 0.12 V and the reference branch reaches 0.60 before limiting.

### If the result sounds wrong

| Symptom | First check |
| --- | --- |
| Silence | Inspect the chosen input channel, file path and transient duration. |
| Flat peaks on the processed channel | Check `V(cab_out)` before the limiter. Increase the divisor 85 and render again. |
| Too much clipping inside the stage | Reduce the source amplitude or the lower leg of the interstage divider. |
| Extra high-frequency tones | Reduce the simulation step and compare spectra. See [lab 15](tube-aliasing-oversampling-junior-guide.md) for filtering and resampling. |

## Check your understanding

Does changing only the output sample rate make the nonlinear circuit solve more often?

<details>
<summary>Answer (click to expand)</summary>

The transient solver uses its own time-step settings. To test simulation resolution, reduce the transient step while keeping the circuit and output format fixed.

</details>

## Related resources

- [Lab 13](tube-newton-koren-junior-guide.md)
- [Dual-`ECC83` RIAA Phono](../../../../circuits/cookbook/custom-components/tube-riaa-phono-preamp/README.md)
- [Balanced `EL34` Push-Pull HiFi](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md)
- [Single-Ended `300B` Triode HiFi](../../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md)
- [`ECC83` Guitar Overdrive + FMV](../../../../circuits/cookbook/custom-components/tube-guitar-overdrive-preamp/README.md)
