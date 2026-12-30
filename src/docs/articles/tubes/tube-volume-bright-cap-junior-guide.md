# Tube lab 9 · Volume controls and treble loss

[Open lab 9](../../interactive/tube-volume-bright-cap-lab.html) · [All labs](tube-circuits-junior-labs.md) · [← Lab 8 Guide](tube-power-supply-sag-junior-guide.md) · [Lab 10 Guide →](tube-soa-dissipation-junior-guide.md)

## First experiment

Start with two equal 500 kΩ resistors. Predict the midpoint voltage, then check whether the ratio stays constant as frequency rises.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
Volume pot at 50% (1 MOhm) driving ECC83 Miller input (100 pF)
VIN in 0 AC 1

* Pot split at 50%: RTOP = 500k, RBOT = 500k
RTOP in wiper 500k
RBOT wiper 0  500k

* Compare CBRIGHT values of 0.01p, 100p and 680p
CBRIGHT in wiper 100p

* Next ECC83 tube's Miller input capacitance (~100 pF)
CMILLER wiper 0 100p

.AC DEC 25 20 40k
.PRINT AC VDB(wiper)
.END
```

**Expected result** — With both capacitances at 100 pF the output is about −6.02 dB across the sweep, or half the input. Change only `CBRIGHT` to `0.01p` to approximate its removal.

## Key ideas

The top and bottom impedances have equal RC time constants, so their ratio stays constant. With the upper capacitor removed, the lower one sees `500 kΩ ∥ 500 kΩ = 250 kΩ`. Its approximate corner is `1 / (2π × 250 kΩ × 100 pF) ≈ 6.37 kHz`. The 100 pF represents a fixed input capacitance for this exercise.

## Reading the circuit and plots

Find the peak in the source resistance seen from the wiper. Compare the three frequency traces at this setting. The bright capacitor provides a path around the upper resistor that becomes more effective with frequency.

![Lab 9 schematic showing a 1 MOhm volume pot feeding Stage 2 Miller capacitance with a Bright Cap leaping over R_top to restore treble.](../../figures/tube-lab-volume-bright-diagram.svg)

![Volume controls and treble loss — plot](../../figures/tube-lab-volume-bright-plot.svg)

## Try the interactive lab

[Open lab 9](../../interactive/tube-volume-bright-cap-lab.html). Compare the fully open and halfway settings in presets 1 and 2. In preset 3 check the capacitance printed beside the control. Its 120 pF setting differs from the 100 pF matched divider in the netlist.

## Check your understanding

Does half electrical resistance mean the knob is at half its rotation?

<details>
<summary>Answer (click to expand)</summary>

Only for a linear track. The relationship differs for an audio taper, and the next stage can load the wiper.

</details>

## Related resources

- [Lab 5](tube-coupling-bandwidth-junior-guide.md)
- [Lab 11](tube-riaa-phono-junior-guide.md)
- [Lab 4](tube-guitar-overdrive-junior-guide.md)
