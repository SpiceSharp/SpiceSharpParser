# Guitar Soft-Clipping Diode Overdrive Stage (720 Hz Mid-Hump)

This circuit models the signature clipping core of a classic Tube-Screamer-style
guitar overdrive pedal. Anti-parallel `1N4148` silicon diodes (`D1`, `D2`) sit
inside the op-amp feedback loop alongside `RF = 47 kΩ` and treble-smoothing cap
`CF = 1 nF`, while `RG = 4.7 kΩ` and `CG = 47 nF` carve the famous `720 Hz`
mid-hump that keeps low guitar strings tight and focused under heavy overdrive.

| Property | Value |
| --- | --- |
| Requires | `SpiceSharp-Parser` |
| Dialect | Portable-style SPICE |
| Analyses | OP, AC, TRAN, FOUR |
| Difficulty | Medium |
| Verified with | SpiceSharpParser repository tests |

## Design Targets

| Target | Value |
| --- | ---: |
| Input impedance | `1 MΩ` (pickup-friendly) |
| Small-signal bass (`80 Hz`) | Tight low gain (`1.4 to 1.8 V/V`) |
| Small-signal mid-hump (`720 Hz – 1 kHz`) | `7.2 to 9.2 V/V` (`+17 to +19 dB`) |
| Small-signal treble (`10 kHz`) | Smooth roll-off (`3.3 to 4.1 V/V`) |
| Large-signal clipping (`0.25 Vpk`, `1 kHz`) | Soft rounded peaks near `±0.67 V` |
| Overdrive THD at `1 kHz` | `15% to 22%` warm odd-harmonic crunch |

## Schematic

![Guitar soft-clipping diode overdrive stage schematic](schematic.svg)

All 14 netlist components and node names match
[`guitar-diode-overdrive-clipper.cir`](guitar-diode-overdrive-clipper.cir).
`D1` and `D2` clamp only the feedback drop across `RF`, while `RG` and `CG`
reduce gain below `720 Hz` toward unity.

## Runnable Netlist

The complete netlist is in
[`guitar-diode-overdrive-clipper.cir`](guitar-diode-overdrive-clipper.cir). Its
clipping and EQ feedback network is:

```spice
RF out fb 47k
CF out fb 1n
D1 fb out D1N4148
D2 out fb D1N4148
RG fb gcap 4.7k
CG gcap 0 47n
```

## How It Works

For tiny signals below the silicon diode threshold (`~0.5 V`), `D1` and `D2`
stay off and the circuit acts as a frequency-shaped non-inverting amplifier:

- Below `720 Hz`, `CG = 47 nF` increases the impedance to ground so gain drops
  toward `1×` (`0 dB`), preventing muddy bass distortion.
- Between `720 Hz` and `2 kHz`, gain peaks near `8.7×` (`+18.8 dB`), pushing
  guitar midrange squarely into overdrive.
- Above `3.4 kHz`, `CF = 1 nF` across `RF = 47 kΩ` gently rolls off harsh fizz.

When a `0.25 V` peak note drives the stage, the linear output would reach
`~2.2 V`, turning `D1` and `D2` on inside the feedback loop. Because the
non-inverting topology always adds `1×` of the clean input signal on top of the
clamped feedback drop, the waveform rounds softly around `±0.672 V` (`18.4%`
THD) instead of flat-topping like a hard shunt clipper.

## Design Calculations

The high-pass gain corner (bass tightening / mid-hump onset) is:

$$
f_{\text{hp}} = \frac{1}{2\pi \cdot R_G \cdot C_G} = \frac{1}{2\pi \cdot 4.7\text{ k}\Omega \cdot 47\text{ nF}} = 720.5\text{ Hz}
$$

The low-pass treble smoothing corner across the feedback resistor is:

$$
f_{\text{lp}} = \frac{1}{2\pi \cdot R_F \cdot C_F} = \frac{1}{2\pi \cdot 47\text{ k}\Omega \cdot 1\text{ nF}} = 3.39\text{ kHz}
$$

Midband small-signal voltage gain (before `CF` roll-off) approaches:

$$
A_{v,\text{max}} = 1 + \frac{R_F}{R_G} = 1 + \frac{47\text{ k}\Omega}{4.7\text{ k}\Omega} = 11.0\text{ V/V}\ (+20.8\text{ dB})
$$

At `1 kHz`, the interaction of `720 Hz` and `3.39 kHz` corners yields `8.68 V/V`.

## Simulation Setup

`.OP` confirms zero DC offset on `out` and `fb`. `.AC` sweeps `20 Hz` to
`50 kHz` (`40` points/decade) with diodes off to measure the `720 Hz` mid-hump
curve. `.TRAN` runs `10 ms` of a `0.25 V` peak `1 kHz` guitar note with a `2 µs`
maximum timestep, measuring settled peak-to-peak and positive/negative clipping
peaks from `6 ms` to `10 ms`. `.FOUR 1k V(out)` quantifies the overdrive
harmonic spectrum.

![Verified Guitar Soft-Clipping Overdrive response summary](response.svg)

## Verified Measurements

| Measurement | Expected range | Verified result |
| --- | ---: | ---: |
| Output DC bias (`out_dc`) | −5 to +5 mV | 0.000 mV |
| Feedback node DC (`fb_dc`) | −5 to +5 mV | 0.000 mV |
| Small-signal gain at 80 Hz (`gain_80hz`) | 1.4 to 1.8 V/V | 1.579 V/V |
| Small-signal gain at 200 Hz (`gain_200hz`) | 2.8 to 3.5 V/V | 3.124 V/V |
| Small-signal gain at 720 Hz (`gain_720hz`) | 7.2 to 8.3 V/V | 7.727 V/V |
| Small-signal gain at 1 kHz (`gain_1khz`) | 8.1 to 9.2 V/V | 8.682 V/V |
| Small-signal gain at 10 kHz (`gain_10khz`) | 3.3 to 4.1 V/V | 3.665 V/V |
| Clipped output peak-to-peak (`out_pp`) | 1.25 to 1.45 V | 1.343 V |
| Positive clipping peak (`out_pos_peak`) | 0.62 to 0.72 V | 0.672 V |
| Negative clipping peak (`out_neg_peak`) | −0.72 to −0.62 V | −0.672 V |

The `.FOUR` analysis verifies **18.42% THD** at `1 kHz` with symmetric odd-order
overdrive harmonics.

## Experiments

- **Asymmetric BOSS SD-1 mod:** Add a second `1N4148` diode in series with `D1`
  so positive peaks clip higher (`~+1.15 V`) than negative peaks (`~−0.67 V`),
  unlocking strong even-order `H2` warmth.
- **Swap diode chemistries:** Replace `D1N4148` with lower-threshold Schottky or
  Germanium models (`~0.3 V`) for thicker compression, or red LEDs (`~1.8 V`)
  for louder, open-headroom crunch.
- **Sweep the Drive control:** Raise `RF` from `47 kΩ` to `500 kΩ` to increase
  mid-hump gain past `100×` and drive the diodes into heavier sustain.

## Model Boundary

The op-amp uses a bipolar-referenced `10 MHz` GBW linear macromodel centered at
`0 V`. A real `+9 V` battery pedal biases the input at `+4.5 V` (`V_ref`), uses
input/output DC-blocking capacitors and JFET/BJT bypass buffers, and follows
the clipping stage with a passive tone control and level potentiometer.

## Running and Testing

Run the automated cookbook verification test from the repository root:

```powershell
dotnet test src\SpiceSharpParser.Tests\SpiceSharpParser.Tests.csproj --filter "FullyQualifiedName~CircuitCookbookTests"
```
