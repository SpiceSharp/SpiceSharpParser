# Choke loading and parafeed coupling

[Amplifier stages](README.md#amplifier-stages) · [Previous: Cascode & Grounded-Grid ←](tube-topology-cascode-ground-grid.md) · [Next: Paraphase Phase Splitter →](tube-topology-paraphase.md)

## First experiment

Compare the DC plate voltage and the 20 Hz and 1 kHz gains for the resistor, choke and damped choke.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

### ECC88 Plate Resistor vs Plate Choke vs Damped Choke

```spice
* ECC88 Plate Resistor vs Plate Choke vs Damped Choke
.INCLUDE "standard-analog.lib"
VB b 0 150
VIN in 0 DC 0 AC 1
RP1 b p1 10k
X1 p1 in k1 ECC88
RK1 k1 0 220
CK1 k1 0 470u
COUT1 p1 out1 10u
RL1 out1 0 100k
RDC2 b n2 100
LCH2 n2 p2 100
X2 p2 in k2 ECC88
RK2 k2 0 470
CK2 k2 0 470u
COUT2 p2 out2 10u
RL2 out2 0 100k
RDC3 b n3 100
LCH3 n3 p3 100
RDAMP b p3 100k
X3 p3 in k3 ECC88
RK3 k3 0 470
CK3 k3 0 470u
COUT3 p3 out3 10u
RL3 out3 0 100k
.OP
.AC DEC 20 20 20k
.MEAS OP vp_res MAX V(p1)
.MEAS OP vp_choke MAX V(p2)
.MEAS AC r_20 FIND VM(out1) AT=20
.MEAS AC r_100 FIND VM(out1) AT=100
.MEAS AC r_1k FIND VM(out1) AT=1k
.MEAS AC r_20k FIND VM(out1) AT=20k
.MEAS AC c_20 FIND VM(out2) AT=20
.MEAS AC c_100 FIND VM(out2) AT=100
.MEAS AC c_1k FIND VM(out2) AT=1k
.MEAS AC c_20k FIND VM(out2) AT=20k
.MEAS AC d_20 FIND VM(out3) AT=20
.MEAS AC d_100 FIND VM(out3) AT=100
.MEAS AC d_1k FIND VM(out3) AT=1k
.MEAS AC d_20k FIND VM(out3) AT=20k
.END
```

## Key ideas

A resistor drops DC voltage as well as AC voltage. A choke can have low winding resistance while presenting an inductive reactance of `2πfL`. At 20 Hz a 100 H choke presents about 12.6 kΩ of reactance. At 1 kHz it presents about 628 kΩ.

![Two-panel schematic comparing a choke-loaded ECC88 gain stage against a parafeed output stage driving a 2.5:1 output transformer into 600 Ohm with zero DC flux.](../../figures/tube-topology-choke-parafeed-diagram.svg)

| Stage (`B+ = 150 V`) | Idle `V_p` | `20 Hz` | `100 Hz` | `1 kHz` | `20 kHz` |
| --- | ---: | ---: | ---: | ---: | ---: |
| `10 kΩ` plate resistor | `77.7 V` | `21.96×` | `22.05×` | `22.05×` | `22.05×` |
| `100 H` choke + `100 kΩ` damping | **`149.2 V`** | `24.42×` | `24.92×` | `24.94×` | `24.94×` |
| `100 H` undamped plate choke | **`149.2 V`** | `25.40×` | `25.95×` | `25.97×` | `25.97×` |

### ECC88 Parafeed 2.5:1 Output Transformer into 600 Ohm

```spice
* ECC88 Parafeed 2.5:1 Output Transformer into 600 Ohm
.INCLUDE "standard-analog.lib"
VB b 0 150
VIN in 0 DC 0 AC 1
RDC b nch 100
LCH nch p 100
X1 p in k ECC88
RK k 0 470
CK k 0 470u
CBLK p pri 10u
LPRI pri 0 12.5
LSEC sec 0 2
KOUT LPRI LSEC 0.9998
RLOAD sec 0 600
.OP
.AC DEC 20 20 20k
.MEAS OP vsec_dc MAX V(sec)
.MEAS OP vp_dc MAX V(p)
.MEAS AC v_20 FIND VM(sec) AT=20
.MEAS AC v_100 FIND VM(sec) AT=100
.MEAS AC v_1k FIND VM(sec) AT=1k
.MEAS AC v_20k FIND VM(sec) AT=20k
.END
```

| Frequency | `VM(sec)` into `600 Ω` | Relative to `1 kHz` |
| ---: | ---: | ---: |
| `20 Hz` | **3.11 V** | −4.2 dB (set by `LPRI` & `CBLK`) |
| `100 Hz` | **4.88 V** | −0.28 dB |
| `1 kHz` | **5.04 V** | 0.00 dB |
| `20 kHz` | **5.03 V** | −0.02 dB |

## Reading the schematic and plots

Trace the DC path through the choke. Then trace the AC path through the blocking capacitor to the transformer. A turns ratio of 2.5 to 1 reflects an ideal 600 Ω load as about 3.75 kΩ. A gain measurement alone cannot establish clean large-signal output.

![Two-panel SPICE plot comparing plate resistor vs 100 H choke vs damped choke gain on the left, and 2.5:1 parafeed transformer output into 600 Ohm on the right.](../../figures/tube-topology-choke-parafeed-plot.svg)

## Try It Yourself

Reduce `LCH2` in the first circuit from 100 H to 10 H. Compare the changes at 20 Hz and 1 kHz. Keep the damping resistance unchanged.

## Check your understanding

What keeps the standing plate current out of the primary?

<details>
<summary>Answer (click to expand)</summary>

The blocking capacitor opens the primary path at DC. The choke provides the alternative DC path. The finite primary inductance and blocking capacitor both affect the low-frequency response.

</details>

## Remember This

Check the DC path and the lowest frequency of interest separately.

## Where to Go Next

- [Paraphase Phase Splitter](tube-topology-paraphase.md)
- [Parallel Single-Ended 300B Power Amp](tube-topology-parallel-single-ended.md)
- [Audio Transformers for Beginners](../audio/audio-basics-audio-transformers.md)
