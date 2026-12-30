# Cascode and grounded-grid stages

[Amplifier stages](README.md#amplifier-stages) · [Previous: Direct-Coupled Preamp ←](tube-topology-direct-coupled-preamp.md) · [Next: Choke Loading & Parafeed →](tube-topology-choke-parafeed.md)

## First experiment

Compare three ECC88 stages. Record each gain at 1 kHz, then divide its 100 kHz reading by that reference. Which configuration retains the largest fraction of its midband gain?

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

### ECC88 Common-Cathode driven from 100 kOhm source

```spice
* ECC88 Common-Cathode driven from 100 kOhm source
.INCLUDE "standard-analog.lib"
VB b 0 180
VIN in 0 DC 0 AC 1
RSRC in g 100k
RP b p 10k
X1 p g k ECC88
RK k 0 220
CK k 0 470u
.AC DEC 20 1k 10Meg
.MEAS AC g_1k FIND VM(p) AT=1k
.MEAS AC g_10k FIND VM(p) AT=10k
.MEAS AC g_100k FIND VM(p) AT=100k
.MEAS AC g_1m FIND VM(p) AT=1Meg
.MEAS AC g_10m FIND VM(p) AT=10Meg
.END
```

## Key ideas

A conventional inverting stage can present a substantial input capacitance. A change at the grid causes an opposite change at the plate, so the voltage across the grid-to-plate capacitance changes more than the input voltage alone. An approximate contribution is `Cgp × (1 − Av)`, where `Av` is signed voltage gain.

![Three-column schematic comparing ECC88 common-cathode, stacked two-triode cascode, and grounded-grid stages.](../../figures/tube-topology-cascode-ground-grid-diagram.svg)

### ECC88 Cascode driven from 100 kOhm source

```spice
* ECC88 Cascode driven from 100 kOhm source
.INCLUDE "standard-analog.lib"
VB b 0 240
VIN in 0 DC 0 AC 1
RSRC in g1 100k
RP b p2 10k
X2 p2 g2 p1 ECC88
RTOP b g2 150k
RBOT g2 0 100k
CG2 g2 0 1u
X1 p1 g1 k1 ECC88
RK1 k1 0 220
CK1 k1 0 470u
.OP
.AC DEC 20 1k 10Meg
.MEAS OP vp1_dc MAX V(p1)
.MEAS OP vp2_dc MAX V(p2)
.MEAS AC g_1k FIND VM(p2) AT=1k
.MEAS AC g_10k FIND VM(p2) AT=10k
.MEAS AC g_100k FIND VM(p2) AT=100k
.MEAS AC g_1m FIND VM(p2) AT=1Meg
.MEAS AC g_10m FIND VM(p2) AT=10Meg
.END
```

### ECC88 Grounded-Grid driven from 50 Ohm source

```spice
* ECC88 Grounded-Grid driven from 50 Ohm source
.INCLUDE "standard-analog.lib"
VB b 0 180
VIN in 0 DC 0 AC 1
RSRC in kin 50
CIN kin k 10u
RK k 0 220
RP b p 10k
X1 p 0 k ECC88
.OP
.AC DEC 20 1k 10Meg
.MEAS OP vp_dc MAX V(p)
.MEAS OP vk_dc MAX V(k)
.MEAS AC g_1k FIND VM(p) AT=1k
.MEAS AC g_10k FIND VM(p) AT=10k
.MEAS AC g_100k FIND VM(p) AT=100k
.MEAS AC g_1m FIND VM(p) AT=1Meg
.MEAS AC g_10m FIND VM(p) AT=10Meg
.END
```

| Frequency | Common-Cathode (`100 kΩ` src) | Cascode (`100 kΩ` src) | Grounded-Grid (`50 Ω` src) |
| ---: | ---: | ---: | ---: |
| `1 kHz` | 22.7× | **80.1×** | 17.4× |
| `10 kHz` | 22.1× | **80.0×** | 17.4× |
| `100 kHz` | **9.06×** (−8.0 dB) | **69.8×** (−1.2 dB) | **17.4×** (0.0 dB) |
| `1 MHz` | 0.99× | **13.9×** | **17.4×** (0.0 dB) |
| `10 MHz` | 0.10× | 1.17× | **15.3×** (−1.1 dB) |

In the cascode, expect about 96.7 V at `p1` and 149.6 V at `p2`. A DC solution alone cannot determine conduction angle or clipping at a particular input amplitude.

## Reading the schematic and plots

In the cascode, the upper triode holds the lower plate at a smaller AC swing. In the grounded-grid example the input drives the cathode. Pay attention to the source impedance. The first two circuits use 100 kΩ and the third uses 50 Ω.

![Frequency-response plot from 1 kHz to 10 MHz comparing ECC88 common-cathode, cascode, and grounded-grid stages.](../../figures/tube-topology-cascode-ground-grid-plot.svg)

## Try It Yourself

Reduce `RSRC` in the first circuit to 1 kΩ. Compare the gain at 100 kHz before and after the change.

## Check your understanding

Can the gain table alone rank the tubes by bandwidth?

<details>
<summary>Answer (click to expand)</summary>

No. The three examples use the same device but different circuits and source resistances. Compare normalized responses and report the test conditions.

</details>

## Remember This

The resistance driving the input capacitance matters as much as the capacitance itself.

## Where to Go Next

- [Choke-Loaded Stages & Parafeed Output Transformers](tube-topology-choke-parafeed.md)
- [Volume Pots & Bright Caps (Lab 9)](tube-volume-bright-cap-junior-guide.md)
- [How Pentodes Work](pentode-junior-guide.md)
