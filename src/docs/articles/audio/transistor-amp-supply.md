# Supply ripple and output-stage heating

[Power amplifiers](transistor-amp-speaker-power-junior-guide.md) · Part 4 of 4 · [Previous — Bridge drive](transistor-amp-bridge.md) · [Workbench](../../interactive/transistor-amp-speaker-power-lab.html)

What does a larger reservoir capacitor change besides ripple?
This simulation starts at a modeled transformer secondary. The loads
are two 12 Ω resistors, so their current changes with rail voltage.
Use this exercise for simulation only. It omits mains circuitry and protection.

## Compare three reservoir sizes

Run the [file example](../../../../PROJECT_GUIDE.md#quick-example). Predict what
will happen to both the voltage swing `vp_ripple` and the positive peak
current `sec_peak` through `RSEC1`.

```spice
Split-Rail Transistor Amp PSU with 12 Ohm loads: capacitor sweep
.PARAM cfilt=4700u
* 18-0-18 Vrms (25.46 Vpk per half) center-tapped transformer secondary + 0.25 Ohm copper DCR
VSEC1 ac_a 0 SIN(0 25.46 60)
VSEC2 0 ac_b SIN(0 25.46 60)
RSEC1 ac_a br_a 0.25
RSEC2 ac_b br_b 0.25

* Full-wave bridge produces simultaneous +V (vp) and -V (vn) rails around center-tap 0 V
D1 br_a vp DRECT
D2 br_b vp DRECT
D3 vn br_a DRECT
D4 vn br_b DRECT

* Reservoir filter capacitors + ~2 A steady load on each rail
CP vp 0 {cfilt} IC=22
CN 0 vn {cfilt} IC=22
RLP vp 0 12
RLN vn 0 12

.MODEL DRECT D(IS=1e-8 RS=0.05 N=1.5)
.STEP PARAM cfilt LIST 1000u 4700u 10000u
.TRAN 0.2m 100m 50m 0.2m UIC
.MEAS TRAN vp_avg    AVG V(vp)    FROM=50m TO=100m
.MEAS TRAN vn_avg    AVG V(vn)    FROM=50m TO=100m
.MEAS TRAN vp_ripple PP  V(vp)    FROM=50m TO=100m
.MEAS TRAN sec_peak  MAX I(RSEC1) FROM=50m TO=100m
.END
```

| Capacitance per rail | Mean positive rail | Positive rail ripple, peak to peak | Peak through `RSEC1` |
| ---: | ---: | ---: | ---: |
| 1,000 µF | 19.81 V | 8.60 V | 6.93 A |
| 4,700 µF | 21.75 V | 2.25 V | 8.95 A |
| 10,000 µF | 21.88 V | 1.07 V | 9.09 A |

The mean negative rail mirrors the positive rail. The larger capacitors
hold more charge between rectifier peaks. They also draw larger charging
pulses in this model. The reported maxima cover 50–100 ms with initial
capacitor voltages set to 22 V. They exclude power-on inrush.

## Reading the ripple plot

![Output handover and the decline in rail ripple as capacitance rises.](../../figures/transistor-amp-crossover-ripple-plot.svg)

At 60 Hz a full-wave rectifier recharges each rail 120 times a second.
For an approximate constant discharge current, `ΔV ≈ I / (120 C)`.
At 21.88 V across 12 Ω, the current is about 1.82 A. Assuming discharge
for the entire 8.33 ms gives 1.52 V with 10,000 µF. SPICE gives 1.07 V.
The diodes conduct for part of that interval, and the resistor current
falls during discharge. The appropriate size depends on the load, source resistance and
permitted ripple.

![Comparison of supply configurations for an output stage.](../../figures/transistor-amp-power-options-diagram.svg)

A single supply, split rails and a bridge provide different paths for
load current. A resistor divider at half the supply creates a reference
for a small signal. Its voltage can move substantially if used as the
return for a speaker. For a connected example, see the [BJT amplifier](../bjt.md#typical-usage).

## When is output-stage dissipation highest?

This calculation is separate from the rectifier simulation. Use an ideal
Class B push-pull stage with fixed rails ±V, a sine wave of peak amplitude
`A` and a resistive load `R`. Ignoring idle current gives a useful first
estimate for a lightly biased Class AB stage.

- Each supply delivers half-wave current averaging `A / (πR)` over a cycle.
- Both supplies together deliver `2VA / (πR)`.
- The load receives `A² / (2R)`. The difference heats the transistor pair.

The difference reaches its maximum at `A = 2V / π`, about 63.7% of the
rail voltage. Squaring that fraction gives **40.5% of the ideal maximum
sine-wave output power**. A volume knob has no fixed correspondence to
that fraction.

For ±24 V and 8 Ω, the ideal maximum output is 36 W. At the heat peak the
load receives 14.6 W and the pair dissipates roughly 14.6 W. The source
therefore supplies about 29.2 W. Real stages have bias current, voltage
losses and thermal limits. See [TI's LM3886 thermal considerations](https://www.ti.com/lit/ds/symlink/lm3886.pdf)
and the [thermal guide](audio-thermal-heat-management-junior-guide.md).

## Check your understanding

Why can the [workbench](../../interactive/transistor-amp-speaker-power-lab.html)
show maximum heating at a different percentage?

<details>
<summary>Compare the denominators</summary>

The slider uses an estimate of *clean* output after voltage losses. With
±24 V and an estimated 1.8 V drop, that maximum is 30.8 W into 8 Ω.
The same 14.6 W output is roughly 47% of 30.8 W. The workbench also
approximates bias loss. These percentages do not describe loudness.

</details>

Compare with [power-tube operation](../tubes/power-tubes-junior-guide.md),
[transformer models](../tubes/tube-output-power-transformer-junior-guide.md)
and [supply sag](../tubes/tube-power-supply-sag-junior-guide.md).
