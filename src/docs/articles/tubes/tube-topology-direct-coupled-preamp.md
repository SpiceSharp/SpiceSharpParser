# Direct coupling and active plate loads

[Amplifier stages](README.md#amplifier-stages) · [Previous: Cathode Follower ←](tube-topology-cathode-follower.md) · [Next: Cascode & Grounded-Grid →](tube-topology-cascode-ground-grid.md)

## First experiment

Measure how much voltage gain a single ECC83 stage loses as its load resistance decreases. Then add a buffer and compare the same loads.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

### Unbuffered ECC83 Common-Cathode into three loads

```spice
* Unbuffered ECC83 Common-Cathode into three loads
.INCLUDE "standard-analog.lib"
.PARAM rload=1Meg
VB b 0 300
VIN in 0 DC 0 AC 1
RP b p 100k
X1 p in k ECC83
RK k 0 1.5k
CK k 0 100u
COUT p out 10u
RLOAD out 0 {rload}
.STEP PARAM rload LIST 1Meg 10k 2k
.OP
.AC LIN 1 1k 1k
.MEAS OP vp_dc MAX V(p)
.MEAS AC gain_1k FIND VM(out) AT=1k
.END
```

## Key ideas

The first plate directly sets the second grid’s DC potential. The second cathode then settles at a voltage determined by its current and resistor. Changes in the first stage can move both operating points.

![Schematic of a direct-coupled ECC83 common-cathode gain stage feeding an ECC83 cathode follower, plus an active constant-current source plate load upgrade.](../../figures/tube-topology-direct-coupled-preamp-diagram.svg)

### Direct-Coupled ECC83 CC + Cathode Follower into three loads

```spice
* Direct-Coupled ECC83 CC + Cathode Follower into three loads
.INCLUDE "standard-analog.lib"
.PARAM rload=1Meg
VB b 0 300
VIN in 0 DC 0 AC 1
RP b p1 100k
X1 p1 in k1 ECC83
RK1 k1 0 1.5k
CK1 k1 0 100u
X2 b p1 k2 ECC83
RK2 k2 0 100k
COUT k2 out 10u
RLOAD out 0 {rload}
.STEP PARAM rload LIST 1Meg 10k 2k
.OP
.AC LIN 1 1k 1k
.MEAS OP vp1_dc MAX V(p1)
.MEAS OP vk2_dc MAX V(k2)
.MEAS AC gain_1k FIND VM(out) AT=1k
.END
```

### Active-Loaded ECC83 (CCS) + Direct-Coupled Cathode Follower

```spice
* Active-Loaded ECC83 (CCS) + Direct-Coupled Cathode Follower
.INCLUDE "standard-analog.lib"
.PARAM rload=1Meg
VB b 0 300
VIN in 0 DC 0 AC 1
ICCS b p1 0.85m
RCCS b p1 100Meg
X1 p1 in k1 ECC83
RK1 k1 0 1.5k
CK1 k1 0 100u
X2 b p1 k2 ECC83
RK2 k2 0 100k
COUT k2 out 10u
RLOAD out 0 {rload}
.STEP PARAM rload LIST 1Meg 10k 2k
.OP
.AC LIN 1 1k 1k
.MEAS OP vp1_dc MAX V(p1)
.MEAS OP vk2_dc MAX V(k2)
.MEAS AC gain_1k FIND VM(out) AT=1k
.END
```

| Load `R_load` | Unbuffered CC (`V(p)=196.5 V`) | CC + Direct-Coupled CF | Active CCS Load + CF |
| ---: | ---: | ---: | ---: |
| `1 MΩ` | 59.9× | **61.2×** | **100.5×** |
| `10 kΩ` | 12.8× | **58.1×** | **95.4×** |
| `2 kΩ` | 3.05× | **48.4×** | **79.4×** |

## Reading the schematic and plots

Follow node `p1` from the first plate to the second grid. In the resistor-loaded version the model gives about 196.46 V at `p1` and 196.57 V at `k2`. With the constant-current load these become about 156.05 V and 156.79 V. The heater and its insulation limits are absent from this model.

![Grouped bar chart comparing unbuffered ECC83 common-cathode gain, direct-coupled CC + cathode follower gain, and active CCS load + cathode follower gain into 1 MOhm, 10 kOhm and 2 kOhm loads.](../../figures/tube-topology-direct-coupled-preamp-plot.svg)

## Try It Yourself

Reduce `RCCS` in the third circuit from 100 MΩ to 500 kΩ. Compare DC bias and gain with the original 1 MΩ load. The lower output resistance makes this current source less ideal.

## Check your understanding

Why check both DC points after changing the first plate load?

<details>
<summary>Answer (click to expand)</summary>

The direct connection passes the entire change in bias to the next grid. A stage can have the desired AC gain while leaving little room for a signal swing.

</details>

## Remember This

The first plate sets both the input signal and DC grid voltage of the next stage.

## Where to Go Next

- [Cascode & Grounded-Grid Stages](tube-topology-cascode-ground-grid.md)
- [Coupling Capacitors & Audio Bandwidth (Lab 5)](tube-coupling-bandwidth-junior-guide.md)
- [Guitar Overdrive & Tone Stack (Lab 4)](tube-guitar-overdrive-junior-guide.md)
