# Cascode & Grounded-Grid Tube Stages: Beating Miller Capacitance (Easy Tube Circuits)

[All Easy Tube Circuits](../index.md#easy-tube-amp-and-preamp-circuits) · [Previous: Direct-Coupled Preamp ←](tube-topology-direct-coupled-preamp.md) · [Next: Choke Loading & Parafeed →](tube-topology-choke-parafeed.md)

> **One idea:** In a normal triode stage, **Miller capacitance** multiplies the tiny grid-to-plate capacitance (`1.4 pF`) by `(1 + gain)`, creating a hidden low-pass filter that dulls high frequencies. A **cascode** stacks a second triode on top to hold the lower plate still, while a **grounded-grid** stage puts the grid at AC ground so Miller multiplication disappears!

![Three-column schematic comparing ECC88 common-cathode, stacked two-triode cascode, and grounded-grid stages.](../figures/tube-topology-cascode-ground-grid-diagram.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **Every triode has a tiny stray capacitor `C_gp` between grid and plate.** In an `ECC88`, `C_gp` is only `1.4 pF` — tiny on paper, until the stage amplifies!
2. **Because the plate swings in the *opposite* direction of the grid, `C_gp` looks much bigger than it is.** If the grid moves `+1 V` and the plate plunges `−22.7 V`, the voltage across `C_gp` changes by `23.7 V` — making `1.4 pF` act like **`33 pF`** (the **Miller effect**)!
3. **Combined with a high-impedance source (`100 kΩ`), Miller capacitance kills high frequencies.** Our normal `ECC88` stage drops from `22.7×` at `1 kHz` down to `9.1×` at `100 kHz` and `0.99×` at `1 MHz`.
4. **A cascode stacks a second triode `V2` (with an AC-grounded grid) right on top of `V1`.** `V2`'s cathode holds `V1`'s plate nearly motionless (`V1` voltage gain ≈ `−1×`), slashing Miller multiplication by more than `10×` while `V2` passes the current up to `RP` for a huge **`80.1×` gain**!
5. **A grounded-grid stage drives the cathode directly with the grid tied to `0 V`.** The grounded grid acts as an electrostatic shield between input and output, staying **dead-flat at `17.4×` past `1 MHz`**!
6. **Pick the right topology for your source impedance.** Cascode keeps a **high input impedance** (great for phono cartridges, guitars, and volume pots); grounded-grid has a **low input impedance** (`≈ 1/g_m ≈ 110 Ω`), making it ideal for `50 Ω` RF or low-impedance moving-coil sources.

---

<details>
<summary><strong>Plain-English word decoder (click to expand)</strong></summary>

| Word | Plain-English meaning | Why it matters here |
| --- | --- | --- |
| **Miller effect** | Apparent multiplication of grid-to-plate capacitance by `(1 + \|A_v\|)`. | Turns `1.4 pF` into `33–160 pF`, rolling off treble when driven from high-impedance sources. |
| **Cascode** | Two triodes stacked in series: lower common-cathode `V1` feeding upper grounded-grid `V2`. | Delivers pentode-like gain (`80×`) and wide bandwidth with triode low noise! |
| **Grounded-grid (common-grid)** | Triode with grid tied to AC ground, input applied to cathode, output taken from plate. | Eliminates Miller feedback completely; non-inverting (`0°`), low input impedance (`≈ 1/g_m`). |
| **Grid-to-plate capacitance (`C_gp`)** | Physical capacitance between the grid wire mesh and the surrounding plate metal (`1.4 pF` in `ECC88`). | The culprit behind Miller roll-off in inverting amplifiers. |
| **Bypass capacitor (`C_g2`)** | Capacitor tying the upper cascode grid to ground for AC while keeping its `+96 V` DC bias steady. | Anchors `V2`'s grid so `V2` behaves as a grounded-grid shield. |
| **Partition noise** | Extra noise generated inside a pentode when electrons randomly split between plate and screen grid. | A cascode avoids screen current, giving pentode gain with quieter triode noise! |

</details>

---

## Visual Summary: How to Read the Schematic and Plot

- **Schematic (`tube-topology-cascode-ground-grid-diagram.svg`):** Three stages side-by-side, all using `ECC88` and `RP = 10 kΩ`. Column 1 (orange) shows the Miller trap (`C_in ≈ 37 pF`). Column 2 (indigo) stacks `V2` above `V1`, with `C_g2` anchoring `V2`'s grid at AC ground (`+96 V DC`). Column 3 (teal) grounds the grid completely and injects the `50 Ω` signal into the cathode.
- **SPICE Plot (`tube-topology-cascode-ground-grid-plot.svg`):** Sweeps `1 kHz` to `10 MHz` on a log scale. Orange (common-cathode) rolls off before `100 kHz`; indigo (cascode) starts `3.5×` higher (`80.1×`) and still holds `69.8×` at `100 kHz`; dashed teal (grounded-grid) draws a ruler-flat `17.4×` line all the way to `1 MHz`!

![Frequency-response plot from 1 kHz to 10 MHz comparing ECC88 common-cathode, cascode, and grounded-grid stages.](../figures/tube-topology-cascode-ground-grid-plot.svg)

---

## 1. The Miller Effect in One Line

When an inverting amplifier has gain `-A_v` (`22.7×` here), its effective input capacitance is:

```text
C_in = C_gk + C_gp × (1 + |A_v|)
     = 3.3 pF + 1.4 pF × (1 + 22.7)
     = 3.3 pF + 33.2 pF = 36.5 pF
```

Driven from a `100 kΩ` source (like a halfway-turned volume pot or pickup), that `36.5 pF` forms a low-pass pole at:

```text
f_-3dB = 1 / (2π × 100 kΩ × 36.5 pF) ≈ 43.6 kHz
```

Now look at the **cascode**: `V1`'s plate looks into `V2`'s cathode (`Z ≈ 1 / g_m2 ≈ 100 Ω`), so `V1`'s own voltage gain is only `−g_m1 / g_m2 ≈ −1×`!

```text
C_in(cascode) = C_gk + C_gp × (1 + 1) = 3.3 pF + 2.8 pF = 6.1 pF   (6× smaller!)
```

Even better, `V1`'s AC current still flows straight up through `V2` into `RP = 10 kΩ`, while `V2` multiplies the stage's output resistance — pushing midband gain all the way up to **`80.1×`** (almost `4×` higher than the single triode)!

---

## 2. SPICE Check 1: ECC88 Common-Cathode (`100 kΩ` Source)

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

## 3. SPICE Check 2: ECC88 Stacked Cascode (`100 kΩ` Source)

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

SPICE reports `V(p1) = 96.7 V` and `V(p2) = 149.6 V` — both triodes sit comfortably in clean Class A inside one dual-triode `ECC88` envelope!

## 4. SPICE Check 3: ECC88 Grounded-Grid (`50 Ω` Source)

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

### Measured SPICE Comparison (`1 kHz` to `10 MHz`)

| Frequency | Common-Cathode (`100 kΩ` src) | Cascode (`100 kΩ` src) | Grounded-Grid (`50 Ω` src) |
| ---: | ---: | ---: | ---: |
| `1 kHz` | 22.7× | **80.1×** | 17.4× |
| `10 kHz` | 22.1× | **80.0×** | 17.4× |
| `100 kHz` | **9.06×** (−8.0 dB!) | **69.8×** (−1.2 dB) | **17.4×** (0.0 dB) |
| `1 MHz` | 0.99× | **13.9×** | **17.4×** (0.0 dB) |
| `10 MHz` | 0.10× | 1.17× | **15.3×** (−1.1 dB) |

**Look at `100 kHz` and `1 MHz`:** with the exact same `100 kΩ` source, the cascode has **`7.7×` more gain at `100 kHz`** and **`14×` more gain at `1 MHz`** than the common-cathode stage — and grounded-grid stays ruler-flat all the way through `1 MHz`!

---

## 5. Try It Yourself

1. In Check 1, lower `RSRC` from `100k` to `1k`. Watch the common-cathode stage's `100 kHz` gain jump right back up — proving that Miller loss is an `RSRC × C_in` product!
2. In Check 2, remove `CG2` (leaving `g2` unbypassed). Watch the cascode's high-frequency advantage degrade because `V2`'s grid can now wiggle with the signal.
3. In Check 3, raise `RSRC` from `50` to `10k`. Watch the grounded-grid gain plummet — proving why grounded-grid stages need a low-impedance source!

## 6. Remember This

- **Miller capacitance** (`C_gp × (1 + |A_v|)`) is why high-gain triodes lose treble when driven from high-impedance sources.
- A **cascode** holds the lower plate still (`V1` gain `≈ −1×`), cutting input capacitance by `6×` while boosting gain to **`80×`** with triode low noise.
- A **grounded-grid** stage puts the grounded grid right between input and output for multi-MHz flatness, at the price of low input impedance (`≈ 110 Ω`).
- Need a low-noise high-gain phono or preamp input without pentode partition noise? A dual-triode `ECC88` cascode is a classic choice.

## Where to Go Next

- [Choke-Loaded Stages & Parafeed Output Transformers](tube-topology-choke-parafeed.md) — get more gain and double your plate headroom using an anode choke.
- [Volume Pots & Bright Caps (Lab 9)](tube-volume-bright-cap-junior-guide.md) — see how Miller capacitance interacts with a halfway-turned volume knob.
- [How Pentodes Work](pentode-junior-guide.md) — compare a pentode's screen grid shield against a two-triode cascode.
