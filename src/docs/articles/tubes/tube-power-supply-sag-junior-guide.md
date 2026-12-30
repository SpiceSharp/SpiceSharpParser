# Tube lab 8 · Separating supply sag from ripple

[Open lab 8](../../interactive/tube-power-supply-sag-lab.html) · [All labs](tube-circuits-junior-labs.md) · [← Lab 7 Guide](tube-phase-splitter-junior-guide.md) · [Lab 9 Guide →](tube-volume-bright-cap-junior-guide.md)

## First experiment

Compare the two supply nodes before and after the simulated load rises from 100 mA to 260 mA at 100 ms.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
Full-wave rectifier + CRC preamp filter + chord sag transient test
* Center-tapped 280 Vrms (396 Vpk) 60 Hz power transformer secondary
VSEC1 sec1 0 SIN(0 396 60)
VSEC2 0 sec2 SIN(0 396 60)

* Compare 15, 65 and 180 ohms of lumped series resistance
D1 sec1 rect_raw DRECT
D2 sec2 rect_raw DRECT
RRECT rect_raw b1 180

* Main reservoir cap C1 + CRC preamp decoupling filter (R_filt + C2)
C1 b1 0 47u IC=350
RFILT b1 b2 1k
C2 b2 0 47u IC=345

* Power stage load: 100 mA idle, jumps to 260 mA at t = 100 ms (simulated load pulse)
ILOAD b1 0 PULSE(0.10 0.26 100m 2m 2m 150m 1)
RPRE b2 0 68k

.MODEL DRECT D(IS=1e-9 RS=1 N=1.5)
.TRAN 0.5m 350m 0 0.5m UIC
.PRINT TRAN V(b1) V(b2)
.END
```

**Expected result** — Read the `.PRINT` table. Near 87 ms, `b1` is about 323 V. Near 174 ms it is about 275 V. Individual values include ripple, so compare averages over equal numbers of full cycles to measure sag.

## Key ideas

The two diodes recharge the reservoir on alternating half-cycles. A 60 Hz input therefore produces 120 Hz ripple. The change in average voltage during the load pulse is sag. The second capacitor and 1 kΩ resistor smooth the downstream node with an unloaded time constant of 47 ms. A series resistor approximates rectifier losses. It does not reproduce an individual rectifier’s full current-voltage curve.

## Reading the circuit and plots

Follow the two peaks of rectifier current per input cycle. Compare the reservoir voltage with the filtered voltage at the same instant, then compare their average levels before and during the load pulse.

![Lab 8 plot showing 3.1 Vpp 120 Hz B+1 sawtooth ripple scrubbed to 0.08 Vpp at preamp B+2 on the left, and B+ voltage sag during a loud guitar chord across Silicon, 5AR4, and 5U4GB rectifiers on the right.](../../figures/tube-lab-power-supply-plot.svg)

![Lab 8 schematic showing a full-wave tube rectifier with sag resistance, reservoir cap C1, choke, and decoupled B+1, B+2, and B+3 rails.](../../figures/tube-lab-power-supply-diagram.svg)

![Transient B+1 voltage sag plot comparing stiff silicon 1N4007 diodes against 5AR4 and 5U4GB vacuum rectifiers during a power-chord burst on the left, and B+1 to B+3 120 Hz hum rejection bars on the right.](../../figures/tube-lab-power-supply-sag-comparison-plot.svg)

## Try the interactive lab

[Open lab 8](../../interactive/tube-power-supply-sag-lab.html). Compare the average voltage drop during the pulse in presets 1 and 2. In preset 3 look for the increase in ripple with smaller reservoir capacitance. A different average voltage and a larger ripple can occur together.

## Check your understanding

Why can `b2` briefly exceed `b1`?

<details>
<summary>Answer (click to expand)</summary>

When `b1` falls rapidly the second capacitor retains charge. A larger smoother capacitor can also increase charging pulses, which this simplified model cannot qualify for hardware.

</details>

## Related resources

- [Lab 2](tube-push-pull-junior-guide.md)
- [Lab 19: Output & Power Transformers](tube-output-power-transformer-junior-guide.md)
