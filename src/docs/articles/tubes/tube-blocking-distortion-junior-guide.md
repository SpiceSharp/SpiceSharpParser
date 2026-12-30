# Tube lab 14 · Grid current and blocking distortion

[Open lab 14](../../interactive/tube-blocking-distortion-lab.html) · [All labs](tube-circuits-junior-labs.md) · [← Lab 13: Newton & Native Koren](tube-newton-koren-junior-guide.md) · [Lab 15: Aliasing & Oversampling →](tube-aliasing-oversampling-junior-guide.md)

## First experiment

Measure the most positive and most negative voltages at the second grid. Check the actual `SIN` arguments before predicting the waveform.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
Measure ECC83 coupling-capacitor blocking bias shift during overdrive
.INCLUDE "standard-analog.lib"
.OPTIONS METHOD=FIXEDTRAP
VB b 0 250
* 6 V peak continuous 250 Hz sine representing Stage 1 plate swing into coupling cap CC
VDRIVE s1 0 SIN(160 6.0 250)
RSTOP1 s1 cc_in 47k
CC cc_in g2_pre 22n
RG g2_pre 0 470k
RSTOP2 g2_pre g2 68k
RP2 b p2 100k
RK2 k2 0 1.5k
CK2 k2 0 22u
X2 p2 g2 k2 ECC83
.TRAN 25u 25m
.MEAS TRAN max_grid_clamp MAX V(g2) FROM=4m TO=25m
.MEAS TRAN min_grid_swing MIN V(g2) FROM=4m TO=25m
.END
```

**Expected result** — The source is a continuous 250 Hz sine with a 160 V offset and 6 V peak amplitude. From 4 to 25 ms the grid reaches about +1.46 V and −7.19 V relative to ground. These are asymmetric extrema.

## Key ideas

Positive grid conduction transfers charge to the coupling capacitor. When the grid draws little current, the 22 nF capacitor sees about `47 kΩ + 470 kΩ` for a rough recovery time constant of 11.4 ms. To see the controlling voltage, plot `V(g2,k2)` alongside `V(g2)`.

## Reading the circuit and plots

In the burst illustration, mark the grid level before the signal, immediately after the loud section and late in recovery. A temporary change in the average grid voltage shifts the portion of the transfer curve sampled by the next note.

![Lab 14 plot showing coupling capacitor CC charging negatively during a 4.5 Vpk guitar pick burst and blooming back over 25 ms on the left, and showing the resulting horizontal bias shift of the ECC83 transfer curve on the right.](../../figures/tube-lab-blocking-distortion-plot.svg)

![Lab 14 schematic illustrating how positive-grid diode conduction charges Cc negatively during hard strums and slowly recovers through Rg.](../../figures/tube-lab-blocking-distortion-diagram.svg)

## Try the interactive lab

[Open lab 14](../../interactive/tube-blocking-distortion-lab.html). Compare the gentle and hard attacks in presets 1 and 2. In preset 3 look at recovery with 100 nF. If all resistances were unchanged, the simple RC estimate would increase by a factor of about 4.5 from the netlist’s 22 nF.

## Check your understanding

Do the extrema measure recovery time after a burst?

<details>
<summary>Answer (click to expand)</summary>

No. The sine continues for the entire run. To measure recovery you would need a finite burst and a subsequent quiet interval. The interactive plot illustrates that separate case.

</details>

## Related resources

- [Tube Audio Studio](../../../../samples/tube-audio-studio/README.md)
- [Lab 12](tube-realtime-tran-junior-guide.md)
