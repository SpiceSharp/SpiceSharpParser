# Tube lab 15 · Why nonlinear audio needs an adequate sample rate

[Open lab 15](../../interactive/tube-aliasing-oversampling-lab.html) · [All labs](tube-circuits-junior-labs.md) · [← Lab 14: Blocking Distortion](tube-blocking-distortion-junior-guide.md) · [Lab 16: Schur MNA Trick →](tube-schur-mna-junior-guide.md)

## First experiment

A 3.5 kHz input produces harmonics when the ECC83 clips. Predict where its ninth harmonic would appear if you sampled the waveform directly at 48 kHz.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
High-note 3.5 kHz ECC83 overdrive simulated at 4x (192 kHz) FixedTrap
.INCLUDE "standard-analog.lib"
.OPTIONS METHOD=FIXEDTRAP
VB b 0 250
VIN in 0 SIN(0 2.5 3500)
RSTOP in g 68k
RP b p 100k
RK k 0 1.5k
CK k 0 22u
X1 p g k ECC83
.TRAN 5.208u 4m
.FOUR 3500 V(p)
.MEAS TRAN p_pp PP V(p) FROM=2m TO=4m
.END
```

**Expected result** — The ninth harmonic is 31.5 kHz. At 48 kHz it folds to 16.5 kHz. The supplied step is approximately 1/192000 s. This short high-rate run gives about 171.5 V peak to peak at the plate and 16.4% THD.

See [Analog Devices on aliasing](https://www.analog.com/en/resources/glossary/aliasing.html) for the sampling principle.

## Key ideas

A 48 kHz stream cannot distinguish a sampled 31.5 kHz sine from a 16.5 kHz sine with adjusted phase. Simulate the nonlinearity at the higher rate, low-pass the result, then decimate. Increasing the rate moves the folding boundary. It cannot remove a tone already folded into the passband.

## Reading the circuit and plots

Trace the true harmonic frequencies across the 24 kHz boundary. In the signal-flow diagram, locate the low-pass filter just before the sample rate drops. The netlist simulates the nonlinear stage only.

![Why nonlinear audio needs an adequate sample rate — plot](../../figures/tube-lab-aliasing-oversampling-plot.svg)

![Lab 15 signal-flow diagram comparing 48 kHz aliasing foldback against 4x oversampled 192 kHz tube clipping with anti-alias filtering.](../../figures/tube-lab-aliasing-oversampling-diagram.svg)

## Try the interactive lab

[Open lab 15](../../interactive/tube-aliasing-oversampling-lab.html). Follow a high note through the 1×, 2× and 4× settings in presets 1–3. Track the location of one folded harmonic, then switch to the low note in preset 4. Explain why more low-note harmonics can fit below 24 kHz.

## Check your understanding

Is THD an aliasing measurement?

<details>
<summary>Answer (click to expand)</summary>

No. `.FOUR` reports harmonics of the specified fundamental. Assess aliasing with a spectrum that also resolves non-harmonic frequencies and compare against a higher-rate reference.

</details>
