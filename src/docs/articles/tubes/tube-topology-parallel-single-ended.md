# Two 300B tubes in parallel

[Amplifier stages](README.md#amplifier-stages) · [Previous: Paraphase Phase Splitter ←](tube-topology-paraphase.md) · [Back to Cathode Follower →](tube-topology-cathode-follower.md)

## First experiment

Measure the RMS voltage across the 8 Ω resistor with one 300B. Compare the power with two parallel tubes and half the reflected primary load.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

### Single-Ended 300B Parafeed into 8 Ohm Speaker

```spice
* Single-Ended 300B Parafeed into 8 Ohm Speaker
.INCLUDE "standard-analog.lib"
VB b 0 300
VBIAS gbias 0 -60
VIN in gbias SIN(0 45 1k)
RDC b nch 10
LCH nch p 50
X1 p in 0 300B
CBLK p pri 47u
* Reflected load = (20.9165)^2 * 8 = 3500 Ohm -> Lpri/Lsec = 437.5
LPRI pri 0 43.75
LSEC sec 0 0.1
KOUT LPRI LSEC 0.999
RSPK sec 0 8
.OP
.TRAN 25u 12m 8m 25u
.MEAS OP ip_dc MAX I(VB)
.MEAS OP vp_dc MAX V(p)
.MEAS TRAN vspk_rms RMS V(sec) FROM=8m TO=12m
.FOUR 1k V(sec)
.END
```

## Key ideas

Identical parallel tubes ideally supply twice the total current for a given plate voltage. Halving the primary load keeps the voltage swing comparable. The ideal output power can then double. Current sharing and transformer losses determine how close a real circuit comes.

![Schematic of a Parallel Single-Ended (PSE) 300B parafeed power amplifier with two 300B triodes sharing grid drive and anode choke into a 1.75 kOhm output transformer driving an 8 Ohm speaker.](../../figures/tube-topology-parallel-single-ended-diagram.svg)

### Parallel Single-Ended 2x 300B Parafeed into 8 Ohm Speaker

```spice
* Parallel Single-Ended 2x 300B Parafeed into 8 Ohm Speaker
.INCLUDE "standard-analog.lib"
VB b 0 300
VBIAS gbias 0 -60
VIN in gbias SIN(0 45 1k)
RDC b nch 5
LCH nch p 25
X1 p in 0 300B
X2 p in 0 300B
CBLK p pri 100u
* Reflected load = (14.7902)^2 * 8 = 1750 Ohm -> Lpri/Lsec = 218.75
LPRI pri 0 21.875
LSEC sec 0 0.1
KOUT LPRI LSEC 0.999
RSPK sec 0 8
.OP
.TRAN 25u 12m 8m 25u
.MEAS OP ip_dc MAX I(VB)
.MEAS OP vp_dc MAX V(p)
.MEAS TRAN vspk_rms RMS V(sec) FROM=8m TO=12m
.FOUR 1k V(sec)
.END
```

| Metric (`B+ = 300 V`, `V_g = −60 V`, `45 Vpk` @ `1 kHz`) | `1× 300B` (`3.5 kΩ`) | `2× Parallel 300B` (`1.75 kΩ`) | Scaling Ratio |
| --- | ---: | ---: | ---: |
| Total DC B+ current (`-I(VB)`) | `63.9 mA` | **`127.8 mA`** | **2.00×** |
| Plate voltage (`V(p)`) | `299.4 V` | **`299.4 V`** | 1.00× |
| Plate dissipation per tube | `19.1 W` (`48%` SOA) | **`19.1 W`** (`48%` SOA) | 1.00× |
| Speaker RMS voltage (`vspk_rms`) | `4.862 V` | **`6.876 V`** | **1.414× (`√2`)** |
| Output power (`V_rms² / 8 Ω`) | `2.96 W` | **`5.91 W`** | **2.00×** |
| Distortion (`.FOUR 1k` THD) | `3.63%` | **`3.63%`** | **1.00× (unchanged)** |

## Reading the schematic and plots

Both grids receive the same signal. The second circuit changes both the tube count and the transformer ratio. Read the primary load and total supply current together. The simulator assumes identical models. Mismatched devices, winding limits and core saturation require separate checks.

![Three-panel SPICE bar chart comparing 1x 300B vs 2x parallel 300B: idle current doubles from 63.9 to 127.8 mA, speaker power doubles from 2.96 to 5.91 W, and THD stays identical at 3.63%.](../../figures/tube-topology-parallel-single-ended-plot.svg)

## Try It Yourself

Reduce the sine amplitude to 20 V peak in both simulations. Compare `vspk_rms` and the harmonic levels relative to the fundamental.

## Check your understanding

Does twice the speaker power mean twice the voltage?

<details>
<summary>Answer (click to expand)</summary>

With the same 8 Ω load, power equals `Vrms² / 8`. Doubling power requires about 1.414 times the voltage.

</details>

## Remember This

Record the reflected primary load whenever comparing parallel stages.

## Where to Go Next

- [Power tubes & Lab](power-tubes-junior-guide.md)
- [Push-Pull & Class AB1 (Lab 2)](tube-push-pull-junior-guide.md)
- [Safe Operating Area & Plate Dissipation (Lab 10)](tube-soa-dissipation-junior-guide.md)
