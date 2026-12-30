# Tube lab 17 · Screen taps and a stacked triode driver

[Open lab 17](../../interactive/tube-ultralinear-srpp-lab.html) · [All labs](tube-circuits-junior-labs.md) · [← Lab 16: Schur MNA Trick](tube-schur-mna-junior-guide.md) · [Lab 18: Cold-Clippers & Pre-EQ →](tube-cold-clipper-pre-eq-junior-guide.md)

## First experiment

Change the fraction of plate signal applied to the KT88 screen. Predict the direction of the resulting change in small-signal plate conductance.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
Compare KT88 output conductance in 0% Pentode vs 43% Ultra-Linear vs 100% Triode
.INCLUDE "standard-analog.lib"
.PARAM tap=0.43
VB b 0 350
* Drive plate with 1 V AC to measure small-signal output conductance (1 / r_p)
VP p b DC 0 AC 1
ESCR g2 b p b {tap}
VG1 g1 0 -28
X1 p g2 g1 0 KT88
.STEP PARAM tap LIST 0 0.43 1.0
.AC LIN 2 1k 2k
.MEAS AC g_out FIND IR(VP) AT=1k
.END
```

**Expected result** — For tap fractions 0, 0.43 and 1, the signed real source currents are about −41.9 µA, −677 µA and −1.519 mA. With a 1 V test signal, reversing the sign gives the plate conductance in siemens.

## Driving a load with two stacked triodes

```spice
ECC88 (6DJ8) SRPP Totem-Pole OTL Headphone / Studio Line Driver
.INCLUDE "standard-analog.lib"
VB b 0 200
VIN in 0 DC 0 AC 1 SIN(0 0.8 1000)
RG1 in 0 470k
* Lower ECC88 section (amplifies input)
RK_LO k_lo 0 220
CK_LO k_lo 0 47u
XLO p_lo in k_lo ECC88
* Current-sense resistor feeds Upper ECC88 cathode (out) and Lower plate (p_lo)
RSENSE out p_lo 220
* Upper ECC88 section (stacked driver)
XHI b p_lo out ECC88
COUT out load 22u
RLOAD load 0 600
.OP
.AC LIN 2 1k 2k
.MEAS OP v_mid_dc FIND V(out) AT=0
.MEAS AC gain_600ohm FIND VM(load) AT=1k
.END
```

## Key ideas

The controlled source drives the screen separately. Its current is absent from `I(VP)`, even when the fraction equals one. The second circuit instead uses two stacked ECC88 sections. Its midpoint sits near 102.1 V and the 600 Ω output gain is about 8.98 V/V at 1 kHz.

## Reading the circuit and plots

Read the tap percentage as the fraction of plate signal appearing at the screen. In the driver comparison, check the load printed on the graph before comparing with the second netlist. A 300 Ω load and a 600 Ω load impose different demands.

![Screen taps and a stacked triode driver — plot](../../figures/tube-lab-ultralinear-srpp-plot.svg)

![Lab 17 side-by-side schematics of a 43% Ultra-Linear OPT screen-tap output stage and a stacked SRPP totem-pole OTL headphone amplifier.](../../figures/tube-lab-ultralinear-srpp-diagram.svg)

## Try the interactive lab

[Open lab 17](../../interactive/tube-ultralinear-srpp-lab.html). Compare presets 1, 2 and 3 at 0%, 43% and 100% tap. Check which quantities move in opposite directions. Preset 4 switches to the stacked driver. Read the load before comparing gains.

## Check your understanding

Is 43% always the best tap?

<details>
<summary>Answer (click to expand)</summary>

No. It is an example between two limiting cases. Gain, distortion and operating conditions vary with the particular tube, load and winding. The SRPP model also omits heater insulation limits.

</details>

## Related resources

- [Pentode Guide](pentode-junior-guide.md)
- [Headphone Guide](../audio/speaker-headphone-response-junior-guide.md)
