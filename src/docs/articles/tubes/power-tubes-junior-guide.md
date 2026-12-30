# Power tubes · From idle current to speaker power

[Vacuum tubes](README.md) · [Open the Interactive Power-Tube Workbench](../../interactive/power-tubes-junior-lab.html) · [Heat, Heatsinks & Red-Plating Guide](../audio/audio-thermal-heat-management-junior-guide.md) · [How Triodes Work](triode-junior-guide.md) · [How Pentodes Work](pentode-junior-guide.md) · [Compare: Transistor vs. Tube Audio](../audio/transistor-vs-tube-audio-junior-guide.md) · [All 19 Tube Circuit Labs](tube-circuits-junior-labs.md) · [Output & Power Transformer Lab](tube-output-power-transformer-junior-guide.md)

A tube can dissipate watts while the speaker is silent. Start by measuring where the power goes at idle. Then add a signal, a transformer and an 8 Ω load.

> **Simulation only.** A disconnected amplifier can retain dangerous charge. See [OSHA on stored electrical energy](https://www.osha.gov/laws-regs/regulations/standardnumber/1910/1910.333). These examples leave out heater supplies and protection circuits.

## First experiment

The ECC83 and the 300B are both triodes. The ECC83 usually amplifies a small signal. The 300B can supply much more current to a load. Compare their operating points using the plate, grid and cathode terminals in that order. Both cathodes connect to ground here.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
Power triode vs small-signal triode operating point
.INCLUDE "standard-analog.lib"
VP1 p1 0 250
VG1 g1 0 -1.5
X1 p1 g1 0 ECC83
VP2 p2 0 300
VG2 g2 0 -61
X2 p2 g2 0 300B
.OP
.MEAS OP ecc83_ma PARAM {-I(VP1) * 1000}
.MEAS OP ecc83_watts PARAM {-I(VP1) * V(p1)}
.MEAS OP p300b_ma PARAM {-I(VP2) * 1000}
.MEAS OP p300b_watts PARAM {-I(VP2) * V(p2)}
.END
```

| Model | Plate voltage | Grid voltage | Plate current | Idle plate dissipation |
| --- | ---: | ---: | ---: | ---: |
| ECC83 | 250 V | −1.5 V | 2.125 mA | 0.531 W |
| 300B | 300 V | −61 V | 59.25 mA | 17.77 W |

**Read the sign first.** SPICE counts current entering a supply’s positive terminal as positive. The supply delivers current here, so `-I(VP2)` gives the positive tube current. Multiply by 300 V to get idle dissipation. Neither circuit has a speaker.

[Western Electric’s 300B data](https://www.westernelectric.com/300b) give 60 mA at 300 V and −61 V. The model gives a value within about 1.3% at this point. A match here says little about accuracy at other voltages. These are different bias conditions for different devices.

## Key ideas

- The heated cathode emits electrons. A more negative grid relative to the cathode reduces the current through the tube.
- In a **single-ended** stage one tube or a parallel group handles both halves of a waveform. A **push-pull** stage uses opposing signals and combines the two sides at the load.
- A transformer changes the effective load impedance. It can trade a large primary voltage swing for higher secondary current. The DC power supply provides the energy.
- Plate dissipation uses the plate-to-cathode voltage. Under signal, average the instantaneous product of voltage and current. For a resistive load, output power is `Vrms² / R`.

![Three side-by-side tube cards comparing an ECC83 small-signal triode, a 300B power triode, and an EL34 power pentode, followed by the signal chain from guitar pickup through an output transformer to an 8-ohm speaker.](../../figures/power-tubes-story-diagram.svg)

## Reading the load line

Read plate voltage horizontally and plate current vertically. Each characteristic curve corresponds to a grid voltage. The point with no input signal is the **bias point**. A resistive AC load of `R` gives a line through that point with slope `−1 / R`. With 3.5 kΩ, a 35 V rise in plate voltage corresponds to a 10 mA drop in current.

![Power-stage plate curves and load lines comparing a 300B triode and an EL34 pentode with reflected transformer load lines.](../../figures/power-tubes-loadline-plot.svg)

In the interactive workbench, hold the bias fixed and change the load. Watch the slope change. Follow the line in both directions until one end approaches cutoff or the other approaches the low-voltage bend. The shorter excursion limits the approximately symmetric swing. Real transformer impedance varies with frequency.

## Separate plate and screen power in an EL34

The pentode model takes four nodes in the order `P G2 G1 K`. The screen grid G2 draws its own current. G1 is the control grid. The model exposes no independent suppressor grid G3. A physical tube can have a separate suppressor connection, so model order cannot serve as a socket diagram.

```spice
EL34 power pentode operating point and screen heat
.INCLUDE "standard-analog.lib"
VP p 0 250
VS s 0 250
VG g 0 -15
X1 p s g 0 EL34
.OP
.MEAS OP plate_ma PARAM {-I(VP) * 1000}
.MEAS OP screen_ma PARAM {-I(VS) * 1000}
.MEAS OP screen_share_pct PARAM {(-I(VS)) / (-I(VP) - I(VS)) * 100}
.MEAS OP plate_watts PARAM {-I(VP) * V(p)}
.MEAS OP screen_watts PARAM {-I(VS) * V(s)}
.END
```

At −15 V grid bias, expect **83.16 mA at the plate** and **12.39 mA at the screen**. The screen takes 12.96% of the sum of those two currents. They correspond to 20.79 W and 3.10 W respectively. The [Mullard EL34 data sheet](https://frank.pocnet.net/sheets/129/e/EL34.pdf) gives a 25 W anode dissipation limit. Compare each electrode against its own limits. This model continues to calculate current even outside a device’s ratings.

### What changes when the screen follows the plate?

```spice
EL34 pentode vs triode-strapped when plate sags to 100 V
.INCLUDE "standard-analog.lib"
VP1 p1 0 100
VS1 s1 0 250
VG1 g1 0 -13.5
X1 p1 s1 g1 0 EL34
VP2 p2 0 100
VG2 g2 0 -13.5
X2 p2 p2 g2 0 EL34
.OP
.MEAS OP pentode_plate_ma PARAM {-I(VP1) * 1000}
.MEAS OP pentode_screen_ma PARAM {-I(VS1) * 1000}
.MEAS OP triodestrap_total_ma PARAM {-I(VP2) * 1000}
.END
```

Both plates are at 100 V. With the screen held at 250 V, the plate draws about 76.99 mA and the screen about 14.79 mA. The second tube has its screen and plate connected together at 100 V. Its single supply now measures their **combined** current, only about 0.059 mA. Lowering the screen voltage has changed the operating point substantially.

## Measure the output of a 300B stage

This example uses a choke to supply DC to the plate. A coupling capacitor passes the changing signal to the transformer primary while blocking the DC component. This connection is called **parafeed**.

```spice
Single-ended 300B power triode output stage (3.5 kOhm : 8 Ohm OPT)
.INCLUDE "standard-analog.lib"
VB bplus 0 380
VIN g 0 DC 0 SIN(0 45 1k)
RG g 0 220k
RK k 0 1k
CK k 0 220u
XOUT p g k 300B
RCHOKE bplus ch_in 300
LCHOKE ch_in p 30
CC p pri_ac 33u
LP pri_ac 0 28
LS speaker 0 64m
KOUT LP LS 0.9998
RLOAD speaker 0 8
.OP
.MEAS OP plate_bias FIND V(p,k) AT=0
.MEAS OP cathode_bias FIND V(k) AT=0
.MEAS OP plate_ma PARAM {I(RCHOKE) * 1000}
.MEAS OP plate_watts PARAM {V(p,k) * I(RCHOKE)}
.TRAN 5u 8m 0 5u
.MEAS TRAN spk_pp PP V(speaker) FROM=6m TO=8m
.MEAS TRAN spk_rms RMS V(speaker) FROM=6m TO=8m
.MEAS TRAN spk_watts PARAM {spk_rms * spk_rms / 8}
.FOUR 1k V(speaker)
.END
```

1. Read `cathode_bias` and `plate_bias`. Expect about 60.91 V and 300.82 V. The latter is already relative to the cathode. At 60.91 mA this gives about **18.32 W of idle plate dissipation**.
2. Check the reflected load. The inductance ratio `28 H / 64 mH = 437.5` corresponds to an ideal midband primary load of `437.5 × 8 Ω = 3.5 kΩ`.
3. Read `spk_rms` over 6–8 ms. About 4.87 V RMS across 8 Ω gives **2.97 W at the load**. This includes the harmonics.
4. The Fourier analysis reports about 4.04% total harmonic distortion for this short run. Repeat with a longer settling interval before using the result for a steady-state comparison. Idle dissipation and driven power come from separate analyses, so their ratio would not give efficiency.

## Reproduce the 300B bias in C#

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
var circuit = new Circuit(
    new VoltageSource("VP", "p", "0", 300.0),
    new VoltageSource("VG", "g", "0", -61.0));
analog.Add300B(circuit, "X1", "p", "g", "0");

var op = new OP("op");
var vp = new RealVoltageExport(op, "p");
var ip = new RealPropertyExport(op, "VP", "i");
foreach (int _ in op.Run(circuit))
{
    double current = -ip.Value;           // source current is negative
    double watts = vp.Value * current;
    Console.WriteLine($"300B Ip = {current * 1000:F1} mA, Pd = {watts:F1} W");
}
// Expected: 300B Ip = 59.2 mA, Pd = 17.8 W
```

The equivalent minimal netlist sets the same voltages. Add `.SAVE I(VP)` before `.END` to record the supply current.

```spice
300B operating point in C#-free SPICE
.INCLUDE "standard-analog.lib"
VP p 0 300
VG g 0 -61
X1 p g 0 300B
.OP
.END
```

## Check your understanding

Why does the plate still dissipate power when the load voltage is zero?

<details>
<summary>Answer (click to expand)</summary>

DC current continues through the tube at idle. The coupling capacitor blocks this DC component from the transformer. Only the changing part of the signal reaches the load.

</details>

## Related resources

- [300B SET HiFi](../../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md)
- [EL34 push-pull HiFi](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md)
- [SRPP / Ultra-Linear Lab](tube-ultralinear-srpp-junior-guide.md)
- [Koren Vacuum-Tube Model Beginner Guide](koren-tube-model-guide.md)
- [Transistor Amps, Speakers & Transformerless Power](../audio/transistor-amp-speaker-power-junior-guide.md)
