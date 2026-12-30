# Reading vacuum-tube curves

[Vacuum tubes](README.md)

A curve can show a device at fixed terminal voltages or a complete circuit whose voltages change together. Check the axes and the circuit before interpreting a slope.

## First experiment

Measure the output voltage of a loaded ECC83. With a 250 V supply and a 100 kΩ resistor, which end of the grid sweep sends the plate closest to the supply?

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
ECC83 plate voltage versus grid voltage
.INCLUDE "standard-analog.lib"
VB bplus 0 250
RP bplus plate 100k
VG grid 0 -1.5
X1 plate grid 0 ECC83
.DC VG -4 1 0.05
.SAVE V(plate)
.END
```

| Grid voltage | Plate voltage | Current through the plate resistor |
| ---: | ---: | ---: |
| −4.0 V | 249.37 V | 6.3 µA |
| −1.5 V | 172.32 V | 0.777 mA |
| +1.0 V | 44.57 V | 2.05 mA |

Calculate each current as `(250 − V(plate)) / 100000`. At the negative end very little current flows, so the voltage drop across the resistor is small. At positive grid voltage a real driving circuit would also have to supply grid current.

## Key ideas

- A **plate characteristic** plots plate current against plate voltage for a fixed grid voltage. Its local slope is the reciprocal of plate resistance.
- A **device transfer curve** plots plate current against grid voltage at fixed plate voltage. Its local slope is transconductance, often in mA/V.
- A **stage transfer curve** plots output voltage against input voltage with the load attached. Its local slope is voltage gain. The example above gives this third kind.

## Reading the characteristic curves

![Four ECC83 characteristic panels: common-cathode plate voltage versus grid voltage for 47k, 100k and 220k loads, constant-current Vg versus Va contours, a 100 kΩ DC load line with the 1.2 W dissipation limit, and small-signal gm, rp and μ versus plate current.](../../figures/ecc83-characteristics-plot.svg)

Find where the load line meets the characteristic for the chosen bias. The 100 kΩ line in the first experiment has intercepts of 250 V at zero current and 2.5 mA at zero plate voltage. The intercepts follow from the resistor and supply alone.

![Transfer curves plotting plate current versus control-grid voltage across swept plate voltages for ECC83, ECC82, ECC81, ECC88 and 300B, and across swept screen voltages for EL34.](../../figures/tube-transfer-curves-plot.svg)

For a small voltage gain estimate, take the difference between two nearby output values and divide by their input difference. To estimate the slope at −1.5 V, use the results at −1.55 V and −1.45 V and divide the signed difference by 0.10 V. Taking the two ends of the full sweep averages over very different operating regions.

![Four-panel triode comparison showing common-cathode plate versus grid voltage, constant-current Vg versus Va contours, transconductance gm versus plate current with datasheet dots, and positive grid current above 0 V.](../../figures/triode-comparison-plot.svg)

The [JJ ECC83S data](https://www.jj-electronic.com/images/stories/product/preamplifying_tubes/pdf/ecc83s.pdf) give 1.6 mA/V and 62.5 kΩ at the stated nominal point. Their product is the amplification factor, 100. A loaded stage typically has a smaller gain magnitude. When comparing devices in the explorer, check whether plate and screen voltages, bias and scales are the same.

![Four-panel power-tube comparison showing EL34 and EL84 plate and screen currents versus Vg1, EL34 plate current across screen voltage Vg2, triode-strapped curves for all five power tubes at −10 V, and transconductance gm versus plate current.](../../figures/pentode-screen-and-parameters-plot.svg)

## Compare the static curve with a driven signal

The following transient drives the grid through 100 kΩ. The source swings from −2 V to −1 V around −1.5 V. The nonlinear transfer curve introduces harmonics even if the output never reaches the supply.

```spice
ECC83 Class A harmonic check
.INCLUDE "standard-analog.lib"
VB b 0 250
RP b p 100k
RG src g 100k
VG src 0 DC -1.5 SIN(-1.5 0.5 1k)
X1 p g 0 ECC83
.TRAN 2u 3m 0 2u
.FOUR 1k V(p)
.END
```

![Four-panel .FOUR 1 kHz harmonic analysis: H2 versus H3 bars across all twelve tubes, ECC83 H2/H3/H4/THD versus input drive showing positive-grid onset, EL34 pentode versus triode-strapped distortion across plate load RL with the H2 null at 1.45 kΩ, and single-ended versus balanced push-pull EL34 harmonic cancellation.](../../figures/tube-harmonics-plot.svg)

Expect about **2.38% total harmonic distortion** for this short run. Halve the sine amplitude to 0.25 V while keeping its offset unchanged. Compare the harmonic levels relative to the fundamental, then reduce the maximum time step to check numerical sensitivity.

## Check your understanding

Why is the plate current at −1.5 V here lower than in the fixed-plate triode example?

<details>
<summary>Answer (click to expand)</summary>

The supply is at 250 V but the plate itself is near 172 V because of the resistor drop. The fixed-plate example holds the plate at 250 V.

</details>

## Regenerate the figures

Run the following from the repository root with the documentation plotting dependencies installed. These commands regenerate shared documentation assets.

```powershell
dotnet run --project tools/docs-figures -p:GeneratePackageOnBuild=false -- .
python tools/docs-figures/plots.py
```

## Related resources

- [`standard-analog.lib`](../../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib)
- [`TubeCapture.cs`](../../../../tools/docs-figures/TubeCapture.cs)
- [Beginner's Visual Guide to the Koren Vacuum-Tube Model](koren-tube-model-guide.md)
- [Koren Junior Interactive Playground](../../interactive/koren-junior-playground.html)
- [vacuum-tubes-explorer.html](../../interactive/vacuum-tubes-explorer.html)
- [Analog Special-Function Subcircuit Library](../analog-subcircuits.md#vacuum-triodes)
- [How Triodes Work](triode-junior-guide.md)
- [Animated Triode Junior Lab](../../interactive/triode-junior-animation.html)
- [How Pentodes Work](pentode-junior-guide.md)
- [Animated Pentode Junior Lab](../../interactive/pentode-junior-animation.html)
- [Pentode model and accuracy](../analog-subcircuits.md#pentode-model-and-accuracy)
- [`.FOUR`](../four.md)
- [ecc83-el84-single-ended.cir](../../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir)
- [Generating the article figures](../../../../tools/docs-figures/README.md)
