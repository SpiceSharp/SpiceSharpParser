# Tube lab 6 · Feedback, damping and a presence control

[Open lab 6](../../interactive/tube-nfb-damping-lab.html) · [All labs](tube-circuits-junior-labs.md) · [← Lab 5 Guide](tube-coupling-bandwidth-junior-guide.md) · [Lab 7 Guide →](tube-phase-splitter-junior-guide.md)

## First experiment

Compare closed-loop gain at 100 Hz and 8 kHz. Which frequency receives less feedback?

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
Global negative feedback and presence control
* Open-loop amp model: 40 dB (100x) gain, 10 Ohm pentode Rout into 8 Ohm speaker
VIN in 0 AC 1
EAMP raw 0 in k_drv 100
ROUT raw spk 10
RLOAD spk 0 8

* Global NFB divider + Guitar Presence cap from speaker back to cathode (k_drv)
RNFB  spk    k_drv  10k     ; Lower RNFB = stronger NFB (more damping, less THD)
RTAIL k_drv  0      330     ; Sets feedback factor beta = 330 / (10k + 330)
CPRES k_drv  0      150n    ; Presence capacitor changes the feedback at high frequencies

* Always check ultrasonic behavior with a wide .AC sweep up to 200 kHz:
.AC DEC 30 10 200k
.MEAS AC gain_100hz FIND VDB(spk) AT=100
.MEAS AC gain_8khz FIND VDB(spk) AT=8k
.PRINT AC VDB(spk) VP(spk)
.END
```

**Expected result** — The two measurements are about 25.28 dB and 30.61 dB. The increase of 5.33 dB corresponds to roughly 1.85 times the voltage gain.

## Key ideas

The controlled source amplifies the difference between `in` and `k_drv`. The 10 kΩ and 330 Ω resistors return a fraction of the output. At low frequencies this fraction is about `330 / 10330`. At high frequencies the presence capacitor shunts the lower resistor, reducing feedback. The unloaded gain of 100 also falls when the 10 Ω source drives 8 Ω.

## Reading the circuit and plots

Compare the plots with and without the presence control. Feedback also changes output impedance. For a resistive load, damping factor is the load resistance divided by the amplifier’s small-signal output resistance. The speaker motion is illustrative. The netlist has a resistor in place of a moving speaker.

![Feedback, damping and a presence control — plot](../../figures/tube-lab-nfb-damping-plot.svg)

![Lab 6 schematic showing global negative feedback from the 8-ohm speaker tap through Rnfb back to the driver cathode with a Presence bypass cap.](../../figures/tube-lab-nfb-damping-diagram.svg)

## Try the interactive lab

[Open lab 6](../../interactive/tube-nfb-damping-lab.html). Compare presets 1 and 2 for the overall effect of feedback. Then compare presets 2 and 3 for the effect of the presence control. Treat the displayed distortion and damping values as illustrations of the interactive model.

## Check your understanding

Does this sweep establish that a real feedback amplifier is stable?

<details>
<summary>Answer (click to expand)</summary>

No. The controlled source has no internal poles or delay. A real design needs loop-gain and phase analysis with the intended output transformer and load. This linear example cannot predict distortion.

</details>

## Related resources

- [tube-push-pull-hifi-amplifier.cir](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/tube-push-pull-hifi-amplifier.cir)
- [Lab 1](tube-self-bias-junior-guide.md)
