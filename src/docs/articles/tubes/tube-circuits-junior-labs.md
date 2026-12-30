# Vacuum-tube and real-time SPICE labs

[Tube models and stages](README.md) · [Lab directory](#lab-directory) · [Record tube audio](tube-audio-wave-lab.md) · [Solver labs](../solver/labs/README.md)

New to tubes? Start with [power tubes](power-tubes-junior-guide.md) and
the [interactive workbench](../../interactive/power-tubes-junior-lab.html).
For the model equations, see the [Koren guide](koren-tube-model-guide.md)
and the guides to [triodes](triode-junior-guide.md) and [pentodes](pentode-junior-guide.md).

## Lab directory

Choose a guide for the circuit, netlist and worked example. To try the
controls, open the matching HTML file in a browser from your local checkout.

- **Guitar tone** — Start with labs 1, 4, 8 and 18.
- **Hi-fi amplifiers** — Compare labs 2, 3, 6, 11 and 17.
- **Real-time audio** — Follow labs 12, 14, 15 and 16.

| Guide | What to investigate | Offline lab |
| --- | --- | --- |
| [1. Self-Bias & `CK`](tube-self-bias-junior-guide.md) | How does a cathode resistor set the bias voltage? | [Lab 1](../../interactive/tube-self-bias-lab.html) |
| [2. Push-Pull & Class AB](tube-push-pull-junior-guide.md) | Why does a balanced pair cancel the second harmonic? | [Lab 2](../../interactive/tube-push-pull-lab.html) |
| [3. Output Transformer](tube-transformer-junior-guide.md) | How does a transformer match a tube to an 8 Ω speaker? | [Lab 3](../../interactive/tube-transformer-lab.html) |
| [4. Overdrive & Tone Stack](tube-guitar-overdrive-junior-guide.md) | How does a tone stack shape a clipped waveform? | [Lab 4](../../interactive/tube-guitar-overdrive-lab.html) |
| [5. Coupling & Bandwidth](tube-coupling-bandwidth-junior-guide.md) | How can stages pass audio while keeping their DC voltages separate? | [Lab 5](../../interactive/tube-coupling-bandwidth-lab.html) |
| [6. Negative Feedback & Presence](tube-nfb-damping-junior-guide.md) | How does feedback change distortion and speaker damping? | [Lab 6](../../interactive/tube-nfb-damping-lab.html) |
| [7. Phase Splitters (LTP / Cathodyne)](tube-phase-splitter-junior-guide.md) | How do you produce two signals with opposite polarities? | [Lab 7](../../interactive/tube-phase-splitter-lab.html) |
| [8. Power Supply & Rectifier Sag](tube-power-supply-sag-junior-guide.md) | What causes hum and voltage sag under load? | [Lab 8](../../interactive/tube-power-supply-sag-lab.html) |
| [9. Volume Pots & Bright Caps](tube-volume-bright-cap-junior-guide.md) | Why does a volume control lose treble at some settings? | [Lab 9](../../interactive/tube-volume-bright-cap-lab.html) |
| [10. Safe Operating Area (SOA)](tube-soa-dissipation-junior-guide.md) | How do bias and signal level affect plate dissipation? | [Lab 10](../../interactive/tube-soa-dissipation-lab.html) |
| [11. Vinyl Phono & RIAA EQ](tube-riaa-phono-junior-guide.md) | How does RIAA equalization restore the frequency balance of a record? | [Lab 11](../../interactive/tube-riaa-phono-lab.html) |
| [12. Real-Time `.TRAN` & `FIXEDTRAP`](tube-realtime-tran-junior-guide.md) | How do fixed timesteps relate to the audio sample rate? | [Lab 12](../../interactive/tube-realtime-tran-lab.html) |
| [13. Newton-Raphson & Native Koren](tube-newton-koren-junior-guide.md) | How does Newton iteration solve a nonlinear tube model? | [Lab 13](../../interactive/tube-newton-koren-lab.html) |
| [14. Blocking Distortion & Bloom](tube-blocking-distortion-junior-guide.md) | Why does the waveform take time to recover after clipping? | [Lab 14](../../interactive/tube-blocking-distortion-lab.html) |
| [15. Oversampling (`2×`/`4×`) & Fizz](tube-aliasing-oversampling-junior-guide.md) | What changes when the simulation runs at two or four times the sample rate? | [Lab 15](../../interactive/tube-aliasing-oversampling-lab.html) |
| [16. Schur-Complement MNA Reduction](tube-schur-mna-junior-guide.md) | How can a circuit with many nodes reduce to a smaller nonlinear system? | [Lab 16](../../interactive/tube-schur-mna-lab.html) |
| [17. `43%` Ultra-Linear & `SRPP` OTL](tube-ultralinear-srpp-junior-guide.md) | How do screen taps and SRPP stages affect the load? | [Lab 17](../../interactive/tube-ultralinear-srpp-lab.html) |
| [18. Cold-Clippers & Pre-EQ (`SLO`/`Dumble`)](tube-cold-clipper-pre-eq-junior-guide.md) | How does filtering before clipping change the harmonics? | [Lab 18](../../interactive/tube-cold-clipper-pre-eq-lab.html) |
| [19. Output & Power Transformers](tube-output-power-transformer-junior-guide.md) | How do core size, air gaps and winding losses affect a transformer? | [Lab 19](../../interactive/tube-output-power-transformer-lab.html) |

![The 19 tube labs mapped to the amplifier signal path, power supply and real-time audio engine.](../../figures/tube-amp-master-map-diagram.svg)

## First experiment

Start with lab 1. The grid sits at ground at DC. Will the cathode voltage also be zero?

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
Self-Biased ECC83
.INCLUDE "standard-analog.lib"
VB b 0 250
RP b p 100k
RG g 0 1MEG
VIN g 0 DC 0 AC 1
RK k 0 1.5k
CK k 0 22u
X1 p g k ECC83
.OP
.AC DEC 20 10 20k
.SAVE V(k) V(p)
.PRINT AC VM(p)
.END
```

Look at `.OP` first. The cathode is about 1.318 V and the plate about 162.12 V. The two resistor currents agree to rounding.

- Cathode current is `1.318 V / 1.5 kΩ ≈ 0.879 mA`.
- Plate current is `(250 V − 162.12 V) / 100 kΩ ≈ 0.879 mA`.

## Key ideas

The grid is **negative relative to the cathode** by about 1.318 V. This is self-bias. In the AC calculation the capacitor lets some of the changing current bypass the cathode resistor. With a 1 V AC test input the plate magnitude is about 49.79 V at 10 Hz and 61.22 V at 1 kHz. These small-signal gains do not predict the swing of a large transient.

## Reading the plots

Use the directory for the runnable examples. Expand a topic below for a preview. The figures and interactive labs may compare additional configurations, devices or loads.

<details>
<summary>Lab 1 · Self-bias and the cathode bypass capacitor (click to expand)</summary>

Trace the path from the cathode to ground through the resistor and capacitor. In the gain plot, compare the curves at the same frequency. Use the midband plateau of each curve as the reference for locating its low-frequency corner.

![Self-bias and the cathode bypass capacitor](../../figures/tube-lab-self-bias-plot.svg)

[Open the guide](tube-self-bias-junior-guide.md)

</details>

<details>
<summary>Lab 2 · Bias and cancellation in a push-pull stage (click to expand)</summary>

Compare the two plate currents over one cycle in the interactive lab. Follow their difference near the zero crossing. Reducing idle current can open a gap in which both devices conduct very little. Compare the spectrum before and after the change.

![Bias and cancellation in a push-pull stage](../../figures/tube-lab-push-pull-plot.svg)

[Open the guide](tube-push-pull-junior-guide.md)

</details>

<details>
<summary>Lab 3 · Matching a tube to a speaker (click to expand)</summary>

Read the load line where it passes through the idle point. A smaller reflected resistance makes the line steeper on a plot of current against voltage. The EL34 comparison uses a different device from the EL84 in this netlist.

![Matching a tube to a speaker](../../figures/tube-lab-transformer-plot.svg)

[Open the guide](tube-transformer-junior-guide.md)

</details>

<details>
<summary>Lab 4 · Grid current and asymmetric clipping (click to expand)</summary>

Follow the signal from the input to the grid and then the plate. In the interactive lab, increase the drive while leaving the tone controls fixed. Compare the two peaks before changing any filter settings.

![Grid current and asymmetric clipping](../../figures/tube-lab-overdrive-tone-plot.svg)

[Open the guide](tube-guitar-overdrive-junior-guide.md)

</details>

<details>
<summary>Lab 5 · Coupling stages and measuring bandwidth (click to expand)</summary>

Locate the coupling capacitor between the first plate and the next grid. Compare the left and right ends of the frequency plot. Reduce only the coupling capacitance and note which end moves most.

![Coupling stages and measuring bandwidth](../../figures/tube-lab-coupling-bandwidth-plot.svg)

[Open the guide](tube-coupling-bandwidth-junior-guide.md)

</details>

<details>
<summary>Lab 6 · Feedback, damping and a presence control (click to expand)</summary>

Compare the plots with and without the presence control. Feedback also changes output impedance. For a resistive load, damping factor is the load resistance divided by the amplifier’s small-signal output resistance. The speaker motion is illustrative. The netlist has a resistor in place of a moving speaker.

![Feedback, damping and a presence control](../../figures/tube-lab-nfb-damping-plot.svg)

[Open the guide](tube-nfb-damping-junior-guide.md)

</details>

<details>
<summary>Lab 7 · Two opposite outputs from one triode (click to expand)</summary>

Find the two outputs taken from the same triode. Check that the cathode rises while the plate falls. Compare this with the two plate outputs of a long-tailed pair. The C# example measures the single-triode circuit.

![Two opposite outputs from one triode](../../figures/tube-lab-phase-splitter-plot.svg)

[Open the guide](tube-phase-splitter-junior-guide.md)

</details>

<details>
<summary>Lab 8 · Separating supply sag from ripple (click to expand)</summary>

Follow the two peaks of rectifier current per input cycle. Compare the reservoir voltage with the filtered voltage at the same instant, then compare their average levels before and during the load pulse.

![Separating supply sag from ripple](../../figures/tube-lab-power-supply-plot.svg)

[Open the guide](tube-power-supply-sag-junior-guide.md)

</details>

<details>
<summary>Lab 9 · Volume controls and treble loss (click to expand)</summary>

Find the peak in the source resistance seen from the wiper. Compare the three frequency traces at this setting. The bright capacitor provides a path around the upper resistor that becomes more effective with frequency.

![Volume controls and treble loss](../../figures/tube-lab-volume-bright-plot.svg)

[Open the guide](tube-volume-bright-cap-junior-guide.md)

</details>

<details>
<summary>Lab 10 · Plate and screen dissipation at idle (click to expand)</summary>

On the voltage-current graph, locate the curve given by `I = 25 W / V`. For example, at 350 V it crosses 71.4 mA. The curve shows only a constant plate power. It is not a complete safe operating area.

![Plate and screen dissipation at idle](../../figures/tube-lab-soa-dissipation-plot.svg)

[Open the guide](tube-soa-dissipation-junior-guide.md)

</details>

<details>
<summary>Lab 11 · Reading a phono equalization curve (click to expand)</summary>

Compare the response with the target at 1 kHz first. Then inspect the bass and treble departures. A constant difference in dB across the band represents an overall gain error, while a varying difference changes the tonal balance.

![Reading a phono equalization curve](../../figures/tube-lab-riaa-phono-plot.svg)

[Open the guide](tube-riaa-phono-junior-guide.md)

</details>

<details>
<summary>Lab 12 · Fixed timesteps and transient ringing (click to expand)</summary>

Read the height and timing of successive peaks. A falling envelope can come from real resistance or from the integration scheme. Compare traces at equal times before judging which one decays more quickly.

![Fixed timesteps and transient ringing](../../figures/tube-lab-realtime-tran-plot.svg)

[Open the guide](tube-realtime-tran-junior-guide.md)

</details>

<details>
<summary>Lab 13 · Finding the operating point by Newton iteration (click to expand)</summary>

Find the intersection between the resistor load line and the tube characteristic. Then follow each tangent to its next estimate. The component count in the second panel concerns the implementation. It does not measure runtime or establish a fixed iteration count.

![Finding the operating point by Newton iteration](../../figures/tube-lab-newton-koren-plot.svg)

[Open the guide](tube-newton-koren-junior-guide.md)

</details>

<details>
<summary>Lab 14 · Grid current and blocking distortion (click to expand)</summary>

In the burst illustration, mark the grid level before the signal, immediately after the loud section and late in recovery. A temporary change in the average grid voltage shifts the portion of the transfer curve sampled by the next note.

![Grid current and blocking distortion](../../figures/tube-lab-blocking-distortion-plot.svg)

[Open the guide](tube-blocking-distortion-junior-guide.md)

</details>

<details>
<summary>Lab 15 · Why nonlinear audio needs an adequate sample rate (click to expand)</summary>

Trace the true harmonic frequencies across the 24 kHz boundary. In the signal-flow diagram, locate the low-pass filter just before the sample rate drops. The netlist simulates the nonlinear stage only.

![Why nonlinear audio needs an adequate sample rate](../../figures/tube-lab-aliasing-oversampling-plot.svg)

[Open the guide](tube-aliasing-oversampling-junior-guide.md)

</details>

<details>
<summary>Lab 16 · Reducing a linear network around nonlinear tubes (click to expand)</summary>

Follow one path from an input to a tube port through the linear network. Eliminating its internal variables must preserve the relationship between the voltage and current at that port. Compare a reconstructed output against the full solution.

![Reducing a linear network around nonlinear tubes](../../figures/tube-lab-schur-mna-plot.svg)

[Open the guide](tube-schur-mna-junior-guide.md)

</details>

<details>
<summary>Lab 17 · Screen taps and a stacked triode driver (click to expand)</summary>

Read the tap percentage as the fraction of plate signal appearing at the screen. In the driver comparison, check the load printed on the graph before comparing with the second netlist. A 300 Ω load and a 600 Ω load impose different demands.

![Screen taps and a stacked triode driver](../../figures/tube-lab-ultralinear-srpp-plot.svg)

[Open the guide](tube-ultralinear-srpp-junior-guide.md)

</details>

<details>
<summary>Lab 18 · Biasing a cold clipper and filtering the input (click to expand)</summary>

Locate the unbypassed cathode resistor on the diagram. Compare the positive and negative headroom on the waveform. The separate frequency plot compares capacitor connections. A plate-to-grid capacitor and a plate-to-cathode capacitor of equal value have different effects.

![Biasing a cold clipper and filtering the input](../../figures/tube-lab-cold-clipper-pre-eq-plot.svg)

[Open the guide](tube-cold-clipper-pre-eq-junior-guide.md)

</details>

<details>
<summary>Lab 19 · Output and supply transformers (click to expand)</summary>

Trace the load from the speaker to the output transformer primary. On the other schematic trace the rectifier and heater windings separately. Use the bandwidth plot for the audio path and the voltage and current waveforms for the supply.

![Output and supply transformers](../../figures/tube-lab-output-power-transformer-plot.svg)

[Open the guide](tube-output-power-transformer-junior-guide.md)

</details>

## Check your understanding

If you replace `CK` with a smaller ideal capacitor, which results should change?

<details>
<summary>Answer (click to expand)</summary>

The AC response changes most at low frequencies. The DC operating point stays the same because an ideal capacitor carries no steady DC current.

</details>

## Related resources

- [Push-Pull EL34 HiFi Cookbook](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md)
- [.NET 10 WPF Tube Audio Studio GUI](../../../../samples/tube-audio-studio/README.md)
- [Runnable Stereo `.WAVE` Demo Netlist](../../../../circuits/vacuum-tubes/tube-sound-wave-demo.cir)
- [Dual-ECC83 Passive RIAA Phono Preamp](../../../../circuits/cookbook/custom-components/tube-riaa-phono-preamp/README.md)
- [ECC83 Guitar Overdrive + FMV Tone Stack](../../../../circuits/cookbook/custom-components/tube-guitar-overdrive-preamp/README.md)
- [300B Single-Ended Triode HiFi Cookbook](../../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md)
- [Single-Ended EL84 Netlist](../../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir)
- [Vacuum Tube Characteristics and Curves](vacuum-tube-characteristics.md)
- [Full 12-Tube Animated Explorer](../../interactive/vacuum-tubes-explorer.html)
