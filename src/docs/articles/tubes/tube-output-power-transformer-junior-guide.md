# Tube lab 19 · Output and supply transformers

[Open lab 19](../../interactive/tube-output-power-transformer-lab.html) · [Start Here: Power tubes & Lab](power-tubes-junior-guide.md) · [Compare: Transistor vs. Tube Audio Guide](../audio/transistor-vs-tube-audio-junior-guide.md) · [All labs](tube-circuits-junior-labs.md) · [← Lab 18: Cold-Clippers & Pre-EQ](tube-cold-clipper-pre-eq-junior-guide.md) · [Hear All 20 Amps in Studio →](tube-audio-wave-lab.md)

## First experiment

Change the leakage inductance while keeping the turns ratio fixed. Check 1 kHz first and then compare the 20 kHz output.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```spice
Real Output Transformer Bandwidth: Primary Inductance, Leakage & Winding Cap
.PARAM lpri=20 lleak=15m cw=220p
* Driven by Ultra-Linear / triode output stage (rp=2.5k) into 5.2 kOhm : 8 Ohm (N=25.5 -> Lsec=Lpri/650)
VIN in 0 DC 0 AC 1
RS in p_dcr 2.5k
RPRI p_dcr p_leak 120
LLEAK p_leak pri {lleak}
CW pri 0 {cw}
LPRI pri 0 {lpri}
LSEC sec 0 {lpri/650}
K1 LPRI LSEC 0.9999
RSEC sec spk 0.25
RSPK spk 0 8
.STEP PARAM lleak LIST 300m 60m 15m
.AC DEC 25 10 200k
.MEAS AC spk_1k   FIND VM(spk) AT=1k
.MEAS AC spk_20hz FIND VM(spk) AT=20
.MEAS AC spk_20k  FIND VM(spk) AT=20k
.END
```

**Expected result** — As leakage falls from 300 to 60 to 15 mH, `spk_20k` rises from about 5.36 to 18.93 to 25.03 mV. The 1 kHz outputs stay near 25 mV. Compare each high-frequency reading with its own 1 kHz result.

## Measuring a loaded power transformer

```spice
Tube Amp Power Transformer: 120 Vrms Mains -> 280-0-280 V B+ & 6.3 V Heaters
* 120 Vrms (169.7 Vpk) 60 Hz wall mains + primary copper DCR (2.5 Ohm)
VMAINS mains 0 SIN(0 169.7 60)
RPRI mains p_in 2.5
LPRI p_in 0 10

* Center-tapped HV secondary: 280-0-280 Vrms (N = 280/120 = 2.333 -> L = 10 * N^2 = 54.44 H each)
LHV1 hv_a 0 54.44
LHV2 0 hv_b 54.44
RHV1 hv_a d1_in 55
RHV2 hv_b d2_in 55

* 6.3 Vrms heater winding (N = 6.3/120 = 0.0525 -> L = 27.56 mH) driving 3.6 A of tube filaments
LHTR htr_raw 0 27.56m
RHTR_DCR htr_raw htr_out 0.08
RHEATERS htr_out 0 1.75

* Shared laminated iron core coupling (all 6 winding pairs, k = 0.996)
K1 LPRI LHV1 0.996
K2 LPRI LHV2 0.996
K3 LPRI LHTR 0.996
K4 LHV1 LHV2 0.996
K5 LHV1 LHTR 0.996
K6 LHV2 LHTR 0.996

* Full-wave rectifier + 47 uF reservoir cap + ~150 mA B+ load
D1 d1_in bplus DRECT
D2 d2_in bplus DRECT
C1 bplus 0 47u IC=340
RLOAD bplus 0 2.3k

.MODEL DRECT D(IS=1e-9 RS=1 N=1.5)
.TRAN 0.2m 100m 50m 0.2m UIC
.MEAS TRAN bplus_avg    AVG V(bplus)   FROM=50m TO=100m
.MEAS TRAN bplus_ripple PP  V(bplus)   FROM=50m TO=100m
.MEAS TRAN heater_rms   RMS V(htr_out) FROM=50m TO=100m
.MEAS TRAN hv_half_rms  RMS I(RHV1)    FROM=50m TO=100m
.MEAS TRAN hv_half_peak MAX I(RHV1)    FROM=50m TO=100m
.END
```

## Key ideas

In the second netlist, a different transformer supplies a rectifier and a heater load. In the 50–100 ms window the model gives about 307 V average, 12.0 V peak-to-peak ripple and 5.82 V RMS at the heater load. `hv_half_rms` and `hv_half_peak` measure winding currents, about 138 and 377 mA, respectively. Rated or ideal turns-ratio voltage and loaded terminal voltage differ.

## Reading the circuit and plots

Trace the load from the speaker to the output transformer primary. On the other schematic trace the rectifier and heater windings separately. Use the bandwidth plot for the audio path and the voltage and current waveforms for the supply.

![Lab 19 side-by-side schematics of a real Steinmetz OPT with Rpri, Lleak, Cw, Lpri, and 4/8/16-ohm taps alongside a 3-winding tube power transformer.](../../figures/tube-lab-output-power-transformer-diagram.svg)

![Output and supply transformers — plot](../../figures/tube-lab-output-power-transformer-plot.svg)

![Physical transformer construction guide showing interleaved P-S-P-S-P windings, single-ended paper air gaps versus push-pull interleaved E-I laminations, and 90-degree orthogonal PT to OPT chassis mounting.](../../figures/tube-lab-output-power-transformer-anatomy-diagram.svg)

## Try the interactive lab

[Open lab 19](../../interactive/tube-output-power-transformer-lab.html). Compare the audio response in presets 1 and 2. Preset 3 illustrates core saturation, a mechanism the linear inductors in the netlist cannot reproduce. Use preset 4 to switch to the supply winding measurements.

## C# example

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;

foreach (var (label, lLeak) in new[] { ("Un-interleaved (300 mH)", 0.300), ("HiFi Interleaved (15 mH)", 0.015) })
{
    var ckt = new Circuit(
        new VoltageSource("VIN", "in", "0", 0.0).SetParameter("acmag", 1.0),
        new Resistor("RS", "in", "p_dcr", 2_500.0),
        new Resistor("RPRI", "p_dcr", "p_leak", 120.0),
        new Inductor("LLEAK", "p_leak", "pri", lLeak),
        new Capacitor("CW", "pri", "0", 250e-12),
        new Inductor("LPRI", "pri", "0", 20.0),
        new Inductor("LSEC", "sec", "0", 20.0 / 650.0),
        new MutualInductance("K1", "LPRI", "LSEC", 0.9999),
        new Resistor("RSEC", "sec", "spk", 0.25),
        new Resistor("RSPK", "spk", "0", 8.0));

    var ac = new AC("ac", new DecadeSweep(10.0, 200_000.0, 20));
    var vSpk = new ComplexVoltageExport(ac, "spk");
    double mag1k = 0, mag20k = 0;
    foreach (int _ in ac.Run(ckt, AC.ExportSmallSignal))
    {
        if (Math.Abs(ac.Frequency - 1000.0) < 60.0) mag1k = vSpk.Value.Magnitude;
        if (Math.Abs(ac.Frequency - 20_000.0) < 1200.0) mag20k = vSpk.Value.Magnitude;
    }

    double dropDb = 20.0 * Math.Log10(mag20k / mag1k);
    Console.WriteLine($"{label} -> 20 kHz vs 1 kHz: {dropDb:F2} dB");
}
```

## Check your understanding

Does this predict saturation or safe winding temperatures?

<details>
<summary>Answer (click to expand)</summary>

No. These are coupled linear inductors with lumped resistances. The model omits core nonlinearity, hysteresis, insulation and heat flow. The short simulation window also includes startup effects.

</details>

## Related resources

- [Lab 3](tube-transformer-junior-guide.md)
- [Lab 8](tube-power-supply-sag-junior-guide.md)
- [Lab 6](tube-nfb-damping-junior-guide.md)
- [EL34 Push-Pull HiFi Cookbook](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md)
- [300B SET HiFi Cookbook](../../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md)
- [Transistor Amps, Speakers & Transformerless Power Junior Guide & Lab](../audio/transistor-amp-speaker-power-junior-guide.md)
- [interactive workbench](../../interactive/transistor-amp-speaker-power-lab.html)
