# Generating the article figures

The [documentation](../../src/docs/index.md#illustrated-examples) includes the finished
SVG files. Run these steps from the repository root in PowerShell when a
circuit, label or layout changes. Use the .NET 8 SDK and Python 3.11 or
later. The [schematic renderer setup](../cookbook-schematic/README.md#setup)
is only needed for the circuit diagrams.

## Run the examples and draw the plots

```powershell
dotnet run --project tools/docs-figures -p:GeneratePackageOnBuild=false -- .
if ($LASTEXITCODE -ne 0) { throw 'Simulation failed' }
python tools/docs-figures/plots.py
```

[Program.cs](Program.cs) finds complete netlists by their title lines in
the Markdown articles. It writes the input files and simulation samples to
`artifacts/docs-figures/`. If a title changes, update the matching
`Netlist` call. The simulation also uses these instructions from the lessons.

- The [introductory sweep](../../src/docs/articles/intro.md#parameter-sweeps-step)
  applies `.STEP` to the [AC filter](../../src/docs/articles/ac.md).
- The [rise-time](../../src/docs/articles/meas.md),
  [propagation delay](../../src/docs/articles/meas-timing.md),
  [Fourier](../../src/docs/articles/four.md) and
  [set/reset](../../src/docs/articles/a-devices.md) examples use extra
  `.SAVE` probes in memory to plot waveforms alongside the reported results.
- The [voltage switch](../../src/docs/articles/voltage-switch.md) uses a
  second, descending sweep to show hysteresis. The [Monte Carlo](../../src/docs/articles/mc.md)
  histogram uses the article's fixed seed and groups the 100 operating
  points into 20 mV intervals.
- The [transient examples](../../src/docs/articles/transient-examples.md)
  share a Markdown file. The third argument to `Netlist` gives each
  example its own `.cir` file.

[plots.py](plots.py) uses the Python standard library to read the samples
and write `*-plot.svg` and `*-diagram.svg` in [the figures directory](../../src/docs/figures).
The AC plot converts gain to decibels for a 1 V input and phase to degrees.
Its cutoff markers use `1/(2πRC)`, which falls between samples. The diode
curve plots `−I(V1)` in milliamperes. The timing plots compare the sampled
crossings with the simulator's rise-time and propagation measurements.

[transients.py](transients.py) draws the time-domain comparisons. It
interpolates between adjacent samples at the edges of a zoomed interval.
The nonlinear examples use the linear RC and RL runs as references.
[characteristics.py](characteristics.py) reads the noise columns directly
from `.PRINT NOISE` and the harmonic magnitudes and THD from `.FOUR`.
[TubeCapture.cs](TubeCapture.cs), [tubes.py](tubes.py), [koren_guide.py](koren_guide.py),
[triode_guide.py](triode_guide.py), [pentode_guide.py](pentode_guide.py),
[tube_labs_guide.py](tube_labs_guide.py) and [html_explorer.py](html_explorer.py)
sweep all twelve built-in vacuum tubes (`AnalogSubcircuitLibrary.LoadBuiltIn()`)
and run the two checked-in amplifier netlists in `circuits/vacuum-tubes/` to
generate the SVG figure suites in
[Analog Special-Function Subcircuit Library](../../src/docs/articles/analog-subcircuits.md),
[Vacuum Tube Characteristics and Curves](../../src/docs/articles/tubes/vacuum-tube-characteristics.md),
[Beginner's Visual Guide to the Koren Vacuum-Tube Model](../../src/docs/articles/tubes/koren-tube-model-guide.md),
[How Triodes Work](../../src/docs/articles/tubes/triode-junior-guide.md),
[How Pentodes Work](../../src/docs/articles/tubes/pentode-junior-guide.md)
and [Nineteen Hands-On Junior Tube Labs](../../src/docs/articles/tubes/tube-circuits-junior-labs.md),
as well as the self-contained animated HTML explorer at
[`src/docs/interactive/vacuum-tubes-explorer.html`](../../src/docs/interactive/vacuum-tubes-explorer.html).
[power_tubes_guide.py](power_tubes_guide.py) evaluates the same Koren
equations to draw the comparison and load-line figures for the
[Power Tubes Junior Guide & Lab](../../src/docs/articles/tubes/power-tubes-junior-guide.md).
[transistor_vs_tube_guide.py](transistor_vs_tube_guide.py) draws the
architecture diagram, speaker-impedance/damping response, and four-panel
transfer/waveform/harmonic figure for the
[Transistor vs. Tube Audio Junior Guide](../../src/docs/articles/audio/transistor-vs-tube-audio-junior-guide.md).
[audio_specs_guide.py](audio_specs_guide.py) draws the four-panel frequency
response, THD/clipping, SNR/headroom, and damping figure for the
[Audio Specs Decoder Junior Guide](../../src/docs/articles/audio/audio-specs-decoder-junior-guide.md).
[analog_audio_guides.py](analog_audio_guides.py) draws the signal-chain
level/impedance, filter/EQ/crossover, and noise/distortion figures for the
[Signal Chain Guide](../../src/docs/articles/audio/analog-audio-signal-chain-levels-junior-guide.md),
[Filters & Tone Controls Guide](../../src/docs/articles/audio/audio-filters-eq-tone-controls-junior-guide.md),
and [Noise & Distortion Troubleshooter](../../src/docs/articles/audio/audio-noise-distortion-troubleshooter-junior-guide.md).
All use [plotting.py](plotting.py) for axes, labels and SVG output.
[easy_audio_basics_diagrams.py](easy_audio_basics_diagrams.py) and
[easy_audio_basics_guides.py](easy_audio_basics_guides.py) draw the six
companion schematic diagrams and six closed-form plots for the Very Easy Audio
Basics articles (volume pots, phase and summing, negative feedback,
power-supply ripple and PSRR, microphones and pickups, and audio transformers);
these figures use the article equations directly, so they do not need captured
simulation samples. [audio_article_diagrams.py](audio_article_diagrams.py)
draws the vector architecture, Class AB thermal, gain-staging, virtual-ground
mixer, CMRR receiver, and hybrid amplifier diagrams used across the junior
audio and transistor guides.
[tube_topology_diagrams.py](tube_topology_diagrams.py) and
[tube_topology_guides.py](tube_topology_guides.py) draw the six schematic
diagrams and six SPICE-verified companion plots for the Easy Tube Amp and
Preamp Circuits series (cathode follower, direct-coupled preamp and active CCS
loading, cascode and grounded-grid stages, choke loading and parafeed output,
paraphase phase splitter, and parallel single-ended 300B power amp).
[jfet_mosfet_audio_diagrams.py](jfet_mosfet_audio_diagrams.py) and
[jfet_mosfet_audio_guides.py](jfet_mosfet_audio_guides.py) draw the four-card
schematic and four-panel SPICE-verified figure for the
[JFET & MOSFET Audio Circuits guide](../../src/docs/articles/audio/jfet-mosfet-audio-circuits-junior-guide.md)
(J201 Fetzer-valve stage, high-impedance pickup/piezo buffer, JFET vs. tube
source/cathode follower, and Class AB power MOSFET stage with thermal and
harmonic comparisons).
[solver_labs_guide.py](solver_labs_guide.py) and
[solver_lab_diagrams.py](solver_lab_diagrams.py) draw the 17 companion plots
and 17 schematic/architecture/graph diagrams for all
[17 Under-the-Hood Solver Junior Labs](../../src/docs/articles/solver/labs/README.md).
The shared `_Panel` helper in [koren_guide.py](koren_guide.py) converts
`log10(Frequency in Hz)` axes to readable Hz ticks (`20`, `100`, `1k`, `20k`),
and `Figure` reduces the title font size for very long titles so they do not
clip at the right edge of the 800 px canvas.

## Reproduce the solver figures

The same two commands above build the [illustrated solver examples](../../src/docs/articles/spicesharp-architecture.md#illustrated-solver-examples).
The source of the numbers depends on the figure.

| Figure | Source |
| --- | --- |
| Matrix assembly, elimination and fill-in | [matrices.py](matrices.py) works through the small matrices in the chapters. |
| Newton tangents and residuals | [newton.py](newton.py) evaluates the example equations with unrounded guesses. |
| Capacitor current and integration error | [integration.py](integration.py) computes fixed steps from the stated starting values and compares them with the analytical response. |
| DC loads, AC response and transient steps | [solver.py](solver.py) reads the corresponding article runs and also draws the solver flowcharts. |

[SolverTrace.cs](SolverTrace.cs) counts matrix loads between DC exports.
For the RC pulse train and rectifier it groups loads by attempted time
point using `Statistics.TimePoints`. Each example exports from time zero.
This lets the tool match each accepted advance to its export and check
the totals against the solver's accepted and rejected counts. The
initial point counts as accepted but takes no timestep.

The RC plot adds a `V(in)` probe to display the pulse. The retry plot
shows the first two rejected attempts and their retries. When upgrading
SpiceSharp, check the attempt counts, crossing times and annotations
against the new run. These values can vary with solver settings.

## Check and preview the schematics

Run the .NET step first to extract the netlists. Each [layout](layouts)
specifies the positions, labels and connections for one circuit.

```powershell
$renderer = '.\tools\cookbook-schematic\.venv\Scripts\cookbook-schematic'
$layouts = Get-ChildItem tools/docs-figures/layouts -Filter '*.toml'
foreach ($layout in $layouts) {
    & $renderer check $layout.FullName
    if ($LASTEXITCODE -ne 0) { throw "Check failed for $layout" }
    & $renderer render $layout.FullName --output "artifacts/docs-figures/$($layout.BaseName)-preview.svg"
    if ($LASTEXITCODE -ne 0) { throw "Preview failed for $layout" }
}
```

Open the previews and check component values, wire junctions and label
spacing. The introduction and AC article share a filter. The solver guide
and netlist basics share a divider. The transient and measurement examples
share a charging circuit. The noise example also uses the AC filter.
For the [BJT layout](layouts/bjt.toml), check that the NPN emitter arrow
points away from the base if you change the renderer version.

Once the previews look right, write the article diagrams.

```powershell
foreach ($layout in $layouts) {
    & $renderer render $layout.FullName
    if ($LASTEXITCODE -ne 0) { throw "Render failed for $layout" }
}
git diff -- src/docs/figures
```

Review axis limits, annotations, alternative text and article answers when
changing a circuit. These descriptions and scales are written for the
specific examples. Edit the layout or plotting code and regenerate the SVGs.
