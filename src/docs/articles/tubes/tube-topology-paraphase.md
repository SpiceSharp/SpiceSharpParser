# Balancing a paraphase splitter

[Amplifier stages](README.md#amplifier-stages) · [Previous: Choke Loading & Parafeed ←](tube-topology-choke-parafeed.md) · [Next: Parallel Single-Ended 300B →](tube-topology-parallel-single-ended.md)

## First experiment

Find the divider value that gives the closest output magnitudes at 1 kHz. Check phase separately.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

### ECC83 Paraphase Phase Splitter balance trim

```spice
* ECC83 Paraphase Phase Splitter balance trim
.INCLUDE "standard-analog.lib"
.PARAM rdiv=15k
VB b 0 300
VIN in 0 DC 0 AC 1
RP1 b a 150k
X1 a in k1 ECC83
RK1 k1 0 2.2k
CK1 k1 0 100u
CDIV a div 1u
RTOP div g2 1Meg
RBOT g2 0 {rdiv}
RP2 b b_out 150k
X2 b_out g2 k2 ECC83
RK2 k2 0 2.2k
CK2 k2 0 100u
.STEP PARAM rdiv LIST 14k 14.9k 16k
.AC LIN 1 1k 1k
.MEAS AC va FIND VM(a) AT=1k
.MEAS AC vb FIND VM(b_out) AT=1k
.MEAS AC pa FIND VP(a) AT=1k
.MEAS AC pb FIND VP(b_out) AT=1k
.END
```

## Key ideas

The first inverting stage supplies one output. A divider feeds part of that signal to a second inverting stage. For equal amplitudes, the divider fraction times the magnitude of the second stage gain must be close to one.

![Schematic of a two-triode ECC83 paraphase phase splitter with voltage divider R_top and trim resistor R_bot feeding the second triode.](../../figures/tube-topology-paraphase-diagram.svg)

| `R_bot` (`rdiv`) | `Out A` (`va`) | `Out B` (`vb`) | Amplitude error | Phase A / Phase B |
| ---: | ---: | ---: | ---: | ---: |
| `14.0 kΩ` | `64.96×` | `61.03×` | −6.0% (too small) | `−180.0°` / `−0.5°` |
| **`14.9 kΩ`** | **`64.96×`** | **`64.90×`** | **−0.09% (balanced)** | **`−180.0°` / `−0.6°`** |
| `16.0 kΩ` | `64.96×` | `69.62×` | +7.2% (too big) | `−180.0°` / `−0.6°` |

### ECC83 Paraphase Phase Splitter 1 kHz transient check

```spice
* ECC83 Paraphase Phase Splitter 1 kHz transient check
.INCLUDE "standard-analog.lib"
VB b 0 300
VIN in 0 SIN(0 0.2 1k)
RP1 b a 150k
X1 a in k1 ECC83
RK1 k1 0 2.2k
CK1 k1 0 100u
CDIV a div 1u
RTOP div g2 1Meg
RBOT g2 0 14.9k
RP2 b b_out 150k
X2 b_out g2 k2 ECC83
RK2 k2 0 2.2k
CK2 k2 0 100u
CA a out_a 1u
RA out_a 0 1Meg
CB b_out out_b 1u
RB out_b 0 1Meg
BSUM sum 0 V={V(out_a)+V(out_b)}
.TRAN 25u 10m 6m 25u
.MEAS TRAN a_rms RMS V(out_a) FROM=6m TO=10m
.MEAS TRAN b_rms RMS V(out_b) FROM=6m TO=10m
.MEAS TRAN sum_rms RMS V(sum) FROM=6m TO=10m
.END
```

In the transient example the outputs measure about 8.77 V RMS and 8.35 V RMS. Their sum has about 0.45 V RMS left, roughly 5% of the first output. The small-signal amplitude match alone cannot predict this residual.

## Reading the schematic and plots

Find the divider feeding the second grid. A small change in its lower resistor shifts the second output amplitude. The 14.9 kΩ result applies to this load and frequency. The transient test also measures the residual when the two outputs are added.

![Two-panel SPICE plot showing paraphase Output A and Output B amplitudes across 14 kOhm, 14.9 kOhm and 16 kOhm divider resistors on the left, and the 180-degree opposite waveforms at 14.9 kOhm on the right.](../../figures/tube-topology-paraphase-plot.svg)

## Try It Yourself

Reduce `CDIV` in the first circuit from 1 µF to 1 nF and compare both phase and magnitude at 20 Hz. Adjust the AC analysis and measurements to include that frequency.

## Check your understanding

Do equal amplitudes guarantee cancellation?

<details>
<summary>Answer (click to expand)</summary>

No. Two sinusoidal signals must also differ in phase by 180°. Different waveform shapes can leave a residual even if the fundamentals cancel.

</details>

## Remember This

Check amplitude, phase and residual signal under the intended load.

## Where to Go Next

- [Parallel Single-Ended 300B Power Amp](tube-topology-parallel-single-ended.md)
- [Phase Splitters: Cathodyne & Long-Tailed Pair (Lab 7)](tube-phase-splitter-junior-guide.md)
- [Push-Pull & Class AB1 (Lab 2)](tube-push-pull-junior-guide.md)
