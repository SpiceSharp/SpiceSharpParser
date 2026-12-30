# Cathode followers under load

[Amplifier stages](README.md#amplifier-stages) · [All labs](tube-circuits-junior-labs.md) · [Next: Direct-Coupled Preamp & Active Loading →](tube-topology-direct-coupled-preamp.md)

## First experiment

Which stage retains more of its open-circuit gain as load resistance falls? Record `gain_1k` with the lightest load as a reference.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

### Self-Biased ECC88 Cathode Follower into four loads

```spice
* Self-Biased ECC88 Cathode Follower into four loads
.INCLUDE "standard-analog.lib"
.PARAM rload=1Meg
VB b 0 220
VIN in 0 DC 0 AC 1
CIN in g 1u
RG g bias 470k
X1 b g k ECC88
RK1 k bias 220
RK2 bias 0 10k
COUT k out 47u
RLOAD out 0 {rload}
.STEP PARAM rload LIST 1Meg 10k 2k 600
.OP
.AC LIN 1 1k 1k
.MEAS OP vk_dc MAX V(k)
.MEAS OP vg_dc MAX V(g)
.MEAS AC gain_1k FIND VM(out) AT=1k
.END
```

## Key ideas

The output follows the input at the cathode. A falling cathode voltage increases the grid-to-cathode drive and hence the tube current. This feedback reduces output impedance. The approximation `1 / gm` assumes other conductances at the cathode are small.

![Side-by-side schematic comparing a self-biased ECC88 cathode follower buffer with an ECC88 common-cathode gain stage.](../../figures/tube-topology-cathode-follower-diagram.svg)

### ECC88 Common-Cathode into four loads

```spice
* ECC88 Common-Cathode into four loads
.INCLUDE "standard-analog.lib"
.PARAM rload=1Meg
VB b 0 220
VIN in 0 DC 0 AC 1
CIN in g 1u
RG g 0 470k
RP b p 10k
X1 p g k ECC88
RK k 0 220
CK k 0 470u
COUT p out 47u
RLOAD out 0 {rload}
.STEP PARAM rload LIST 1Meg 10k 2k 600
.OP
.AC LIN 1 1k 1k
.MEAS OP vp_dc MAX V(p)
.MEAS OP vk_dc MAX V(k)
.MEAS AC gain_1k FIND VM(out) AT=1k
.END
```

| Load `R_load` | Cathode Follower `gain_1k` | CF drop vs 1 MΩ | Common-Cathode `gain_1k` | CC drop vs 1 MΩ |
| ---: | ---: | ---: | ---: | ---: |
| `1 MΩ` | **0.958×** | 0.0 dB | **22.70×** | 0.0 dB |
| `10 kΩ` | **0.948×** | −0.1 dB | **18.24×** | −1.9 dB |
| `2 kΩ` | **0.911×** | −0.4 dB | **10.16×** | −7.0 dB |
| `600 Ω` | **0.816×** | **−1.4 dB** | **4.43×** | **−14.2 dB** |

## Reading the schematic and plots

Locate the output coupling capacitor. The load affects AC gain while the DC path stays the same. In the follower, expect about 108.98 V at the cathode and 106.63 V at the grid. Their difference gives `V(g,k) ≈ −2.35 V`. The model omits the heater, so the high cathode potential needs separate heater-to-cathode rating checks in any hardware assessment.

![Two-panel SPICE plot comparing self-biased ECC88 cathode follower gain against common-cathode gain across 1 MOhm, 10 kOhm, 2 kOhm and 600 Ohm loads.](../../figures/tube-topology-cathode-follower-plot.svg)

## Try It Yourself

Use the 1 MΩ gain as an approximate unloaded gain. Estimate the output resistance from the 600 Ω row using `600 × (gain_light / gain_600 − 1)`. This assumes the coupling reactance is small.

## Check your understanding

Why use a stage with voltage gain below one?

<details>
<summary>Answer (click to expand)</summary>

A follower can supply more current to a low resistance for the same signal at its input. Evaluate the voltage delivered to the load by the complete chain.

</details>

## Remember This

Compare the percentage of voltage retained under load as well as the absolute gain.

## Where to Go Next

- [Direct-Coupled Tube Preamp & Active Loading](tube-topology-direct-coupled-preamp.md)
- [Self-Bias & Cathode Bypass Capacitors (Lab 1)](tube-self-bias-junior-guide.md)
- [Analog Audio Signal Chain & Impedance Bridging](../audio/analog-audio-signal-chain-levels-junior-guide.md)
