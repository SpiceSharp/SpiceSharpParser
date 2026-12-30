# .WAVE Statement

Use `.WAVE` to write one or two transient signals to a WAV file
as 16-bit pulse-code modulation (PCM) samples.
For a source driven by an existing WAV file, see the [voltage source
guide](voltage-source.md#wave-file-input).

```spice
.WAVE "file.wav" bitsPerSample sampleRate signal1 [signal2]
```

Use **16 bits** and a positive integer sample rate in hertz. One signal
produces mono. For stereo, the first signal is the left channel and the
second is the right channel.

Use **one `.WAVE` statement per circuit**. Two statements try to register
the same sampler. Put both stereo signals on the same line.

## Record the input and output of a filter

Choose a fresh filename before running the example. **The writer overwrites
an existing file** in the process working directory.

```spice
Stereo filter comparison
V1 IN 0 SINE(0 0.5 1000)
R1 IN OUT 1k
C1 OUT 0 159n
.TRAN 5u 100m 0 5u
.SAVE V(IN) V(OUT)
.MEAS TRAN peak MAX V(OUT) FROM=10m TO=100m
.WAVE "filter-pair.wav" 16 48000 V(IN) V(OUT)
.END
```

Save the netlist as `filter.cir` and use the [project guide program](../../../PROJECT_GUIDE.md#quick-example)
with `dotnet run -- filter.cir`. Expect `peak` near 0.354 V.
After the [transient simulation](tran.md) finishes, the file contains
about 0.1 seconds of audio at 48 kHz. The left channel has a peak amplitude
of 0.5. After startup, the right channel peaks near 0.35 because the 1 kHz
tone is close to the filter's cutoff. For a mono file of the filtered
signal, replace the directive with `.WAVE "filtered.wav" 16 48000 V(OUT)`.

The two time settings serve different purposes. `.TRAN` limits the solver
step to 5 µs so it can resolve the circuit response. The `48000` in
`.WAVE` sets the audio rate to 48,000 samples per second per channel,
or roughly 4,800 stereo frames over the 100 ms run.

To check the recording, use the [two input sources](voltage-source.md#wave-file-input)
in a second circuit and replace `input.wav` with `filter-pair.wav`. The
left source scales its channel by 0.5, so its peak is about 0.25 V.
The right source reproduces the filtered peak of about 0.354 V.

## File and sampling behavior

- The directive attaches to the first transient simulation. Compiling a
  netlist alone produces no file. The writer collects samples in memory
  and writes them after execution.
- Relative paths use the process working directory. Choose a writable
  directory.
- The writer interpolates the transient values at uniform sample times
  starting at zero. Use a zero start time and a maximum simulation step
  small enough to resolve the signal.
- Keep signal values between −1 and +1. The writer uses 1 as full scale
  without automatic normalization. Use a [behavioral source](behavioral-source.md)
  to scale larger voltages.
- The current [writer](../../SpiceSharpParser/ModelReaders/Netlist/Spice/Readers/Waveforms/Wave/WaveFileWriter.cs)
  writes two bytes for each 8-bit sample and has no sample encoder for
  other depths besides 8 and 16. Use 16-bit PCM for a consistent header
  and payload.

For a hands-on stereo audio demo and guitar re-amping walkthrough using
vacuum-tube preamps, see [Hear Your Tubes! Stereo `.WAVE` Audio Lab](tubes/tube-audio-wave-lab.md).
