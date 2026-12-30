# JFET preamps and MOSFET output stages

[Audio circuits](README.md) · [Interactive FET workbench](../../interactive/jfet-mosfet-audio-lab.html) · [Transistor preamps](transistor-preamp-junior-guide.md)

A passive pickup needs a light load. A speaker needs current. Use the JFET examples to see how the input and its bias affect the signal. Then compare the power and distortion of MOSFET output stages.

## First experiment

Start with the J201 and ECC83 circuit in [section 2](#2-where-the-second-harmonic-comes-from). Follow the [tube library setup](../tubes/README.md#running-the-examples) for blocks that include `standard-analog.lib`. The [handbook runner](audio-circuits-spice-junior-handbook.md#run-the-labs-in-c) prints the measurements and total harmonic distortion.

Compare `pp_jfet` and `pp_tube`. The J201 has only 0.10 V peak of drive and gives about **3.13 V peak to peak**. The ECC83 receives 1.00 V peak and delivers about **111 V peak to peak**. To compare gains, use peak-to-peak voltage for **both** input and output.

## Key ideas

The gate bias sets the operating point. The slope at that point determines the small-signal gain. Larger signals explore more of the curve and can introduce harmonics. The examples below use simplified models and deliberately different operating points.

<details>
<summary>Three quantities to check before a simulation</summary>

- `V_GS` is the gate voltage relative to the source. A source resistor changes this voltage as current rises.
- `g_m` is the change in drain current per volt of gate-source voltage at the bias point.
- `I_DSS` is the drain current of a JFET at zero gate-source voltage in saturation. Real devices of one type can vary substantially.

</details>

## Reading the diagrams

![Four-card diagram of a 9 V J201 Fetzer-valve stage, a 1 MOhm JFET guitar/piezo input buffer, a 2N5457 source follower beside an ECC88 cathode follower, and a complementary Class AB power MOSFET stage driving an 8 Ohm speaker.](../../figures/jfet-mosfet-audio-diagram.svg)

Follow the DC path from the supply through each transistor. Capacitors open that path at DC. Then trace the AC signal and identify the load at each output.

![Four-panel SPICE plot: H2/H3 overdrive harmonics for J201, ECC83, and MOSFET Class A/AB stages; piezo and pickup loading into 1 MOhm; JFET source follower vs. ECC88 cathode follower gain from 600 Ohm to 1 MOhm; and MOSFET vs. BJT current across temperature.](../../figures/jfet-mosfet-audio-plot.svg)

Read the harmonic bars at the indicated drive. For the temperature plot, compare each curve with its own starting current. The temperature sweep changes the device models externally.

## 1. Compare control terminals

In each of these four devices, a change in control voltage produces a change in output current. The local slope is the **transconductance**. The difference is how the control terminal behaves and how current scales with voltage.

| Property | Vacuum triode (`ECC83`) | N-channel JFET (`J201`, `2N5457`) | Power MOSFET (`NMOS` / `PMOS`) | NPN / PNP BJT |
| --- | --- | --- | --- | --- |
| Control terminal | Grid | Gate (reverse-biased junction) | Gate (insulated oxide) | Base (forward-biased junction) |
| DC control current | Nearly zero | Nearly zero (pA–nA leakage) | **Essentially zero** | `µA–mA` (sets bias) |
| Typical audio supply | `200–400 V` | `9–24 V` | `±15–60 V` | `±5–60 V` |
| Simplified transfer law in the amplifying region | `3/2` power law | **Square law** | **Square law** (above threshold) | Exponential (`e^(V_BE/V_T)`) |
| Normally | Depletion (on at `0 V` grid) | **Depletion** (on at `V_GS = 0`) | **Enhancement** (off below `V_TO`) | Current increases continuously with forward bias |
| Input impedance | High (`MΩ` with grid leak) | **High** (`R_G`, typically `1 MΩ+`) | **Very high** (gate resistors) | Moderate (set by bias divider) |
| Example use | Voltage gain, power | High-impedance input, clipping, Fetzer preamp | Class A/AB power, Class D switching | Voltage gain, current buffers |

Roughly speaking, a triode and a JFET are both "depletion-like" voltage valves with a curved, one-sided transfer characteristic — but the JFET does it at `9–24 V` and milliamps, with no heater and no output transformer. That is why `J201` and `2N5457` show up in guitar pedals, piezo buffers, and solid-state "tube" preamps.

For full device syntax, see [J — JFET](../jfet.md) and [M — MOSFET](../mosfet.md).

## 2. Where the second harmonic comes from

For this simplified n-channel JFET model in saturation, ignoring channel-length modulation and gate current, the equations are

```text
I_D = BETA × (V_GS − V_TO)² = I_DSS × (1 − V_GS / V_P)²
I_DSS = BETA × V_TO²
g_m   = 2 × √(BETA × I_D) = 2 × I_DSS / |V_P| × (1 − V_GS / V_P)
```

With `I_DSS = BETA × V_TO²`: our `J201` model (`VTO = −1.2 V`, `BETA = 0.6 mA/V²`) has `I_DSS = 0.864 mA`; our `2N5457` model (`VTO = −1.8 V`, `BETA = 1.3 mA/V²`) has `I_DSS = 4.21 mA`.

A squared sine contains a DC term and a component at twice the input frequency. This explains why a curved transfer characteristic can add a second harmonic (`H2`). Symmetric clipping of a centered sine instead tends to emphasize odd harmonics. The spectrum alone cannot tell you what a listener will prefer.

### SPICE Check 1: J201 JFET vs. ECC83 Triode at About `4%` THD

Both stages are driven to similar total harmonic distortion. The JFET produces the same `H2` as the tube — with **61× less `H3`**.

```spice
JFET and Triode Overdrive Harmonics
.INCLUDE "standard-analog.lib"

* --- 1. Fetzer-style J201 JFET stage (9 V, 1 MOhm gate, ~16x gain) ---
VCC vcc 0 9
VIN_J in_j 0 SIN(0 0.10 1k)
CIN_J in_j gj 100n
RG_J gj 0 1MEG
RD_J vcc dj 22k
RS_J sj 0 2.5k
CS_J sj 0 1u
J1 dj gj sj J201
COUT_J dj out_jfet 100n
RL_J out_jfet 0 1MEG

* --- 2. ECC83 triode stage (250 V, 100k grid) ---
VB bplus 0 250
VIN_T in_t 0 SIN(0 1.0 1k)
RG_T in_t gt 100k
RP_T bplus pt 100k
RK_T kt 0 1.5k
CK_T kt 0 22u
X1 pt gt kt ECC83
CC_T pt out_tube 100n
RL_T out_tube 0 1MEG

.MODEL J201 NJF(VTO=-1.2 BETA=0.6m LAMBDA=2m)
.TRAN 10u 20m 0 10u
.FOUR 1k V(out_jfet) V(out_tube)
.MEAS TRAN pp_jfet PP V(out_jfet) FROM=15m TO=20m
.MEAS TRAN pp_tube PP V(out_tube) FROM=15m TO=20m
.END
```

| Stage | Drive | Output swing | `H2` | `H3` | `THD` |
| --- | ---: | ---: | ---: | ---: | ---: |
| `J201` JFET common-source | `0.10 Vpk` | `3.13 Vpp` | **`3.82%`** | **`0.02%`** | **`3.82%`** |
| `ECC83` triode common-cathode | `1.00 Vpk` | `111.1 Vpp` | **`3.82%`** | **`1.41%`** | **`4.07%`** |

At these **different input levels**, the stages have nearly equal second-harmonic percentages. Their voltage swings and third harmonics differ. Compare results at matched output levels if you want to separate the effect of drive from the choice of device.

Increasing the J201 drive to 0.30 V peak gives about 14.67% THD in this model. The third harmonic reaches 11.74%, above the second at 7.75%. Inspect both waveform peaks before assuming that one harmonic will dominate at every drive level.

## 3. `1 MΩ+` Input Impedance: Guitar & Piezo Pickups

A magnetic guitar pickup is a high-impedance source: roughly `5–10 kΩ` of winding resistance plus `2–4 H` of inductance. A piezo pickup behaves like a small capacitor (`5–20 nF`) in series with a voltage source. Both are easily damaged by a low input impedance:

- **Resistive pickup loading:** `V_in / V_source = R_in / (R_s + R_in)`. With `R_s = 10 kΩ`, a `1 MΩ` JFET gate keeps `1 M / (10 k + 1 M) = 0.990` (`−0.09 dB`). A `15 kΩ` BJT bias divider keeps only `15 k / (10 k + 15 k) = 0.600` (`−4.4 dB`) — a big level and tone loss.
- **Piezo high-pass loading:** `f_c = 1 / (2π R_in C_s)`, response `|V_out / V_s| = 1 / √(1 + (f_c / f)²)`. With `C_s = 10 nF`, `R_in = 1 MΩ` gives `f_c = 15.9 Hz` (flat across the audio band), while `10 kΩ` gives `f_c = 1.59 kHz` (thin, bass-shy).

### SPICE Check 2: Guitar Pickup Into JFET Gate vs. BJT Divider

```spice
High-Z Guitar Pickup: JFET Gate vs BJT Divider
VSRC_J p_raw_j 0 DC 0 AC 1
RPICK_J p_raw_j p_j 10k
CIN_J p_j gj 10u
RG_J gj 0 1MEG
VSRC_B p_raw_b 0 DC 0 AC 1
RPICK_B p_raw_b p_b 10k
CIN_B p_b b_in 10u
VCC vcc 0 12
R1_B vcc b_in 82k
R2_B b_in 0 18k
.AC DEC 40 20 20k
.MEAS AC pickup_jfet FIND VM(gj) AT=1k
.MEAS AC pickup_bjt FIND VM(b_in) AT=1k
.END
```

| Input network | Effective `R_in` | Signal kept at `1 kHz` | Loss |
| --- | ---: | ---: | ---: |
| JFET gate + `1 MΩ` leak | `1 MΩ` (plus essentially infinite gate) | **`0.9901`** | `−0.09 dB` |
| BJT divider `82 kΩ / 18 kΩ` | `14.8 kΩ` | **`0.5961`** | `−4.49 dB` |

### SPICE Check 3: Piezo Pickup Into Three Input Resistances

```spice
Piezo Pickup Loading vs Input Resistance
.PARAM rin=1Meg
VPIEZO pz_raw 0 DC 0 AC 1
CPZ pz_raw pz 10n
RIN pz 0 {rin}
.STEP PARAM rin LIST 10k 100k 1Meg
.AC DEC 40 20 20k
.MEAS AC piezo_82 FIND VM(pz) AT=82
.MEAS AC piezo_1k FIND VM(pz) AT=1k
.END
```

| Input resistance | `f_c` with `10 nF` | Response at `82 Hz` | Response at `1 kHz` |
| ---: | ---: | ---: | ---: |
| `10 kΩ` | `1.59 kHz` | `0.051` | `0.532` |
| `100 kΩ` | `159 Hz` | `0.458` | `0.988` |
| `1 MΩ` | `15.9 Hz` | **`0.982`** | **`0.9999`** |

**Design rule:** Give JFET audio inputs a `1 MΩ` or larger gate resistor (or a high-value bias divider whose parallel combination stays above `1 MΩ`). With a `1 MΩ` gate resistor, noise stays low and the pickup sees almost no loading.

## 4. The Fetzer Valve: A `9 V` JFET Preamp That Mimics a Triode Stage

The **Fetzer Valve** (popularized by Runoff Groove) adapts a `J201` common-source stage to behave like a `12AX7` gain stage: high input impedance, soft square-law clipping, and a bias point adjusted by trimpots to compensate for JFET spread. A typical topology is:

- `9 V` supply, `1 MΩ` gate leak to ground, `100 nF` input and output coupling.
- Drain resistor `R_D` (here `22 kΩ`) sets gain and drain voltage.
- Source resistor `R_S` (`2.5 kΩ`) sets DC self-bias; a bypass capacitor `C_S` (`1 µF`) restores AC gain.
- In hardware, `R_D` and/or `R_S` often include trimpots so each `J201` lands near `V_D ≈ 4.0–4.5 V`.

### SPICE Check 4: Bias, gain and the second harmonic

```spice
Fetzer Valve J201 Preamp
VCC vcc 0 9
VIN in 0 DC 0 AC 1 SIN(0 0.10 1k)
CIN in g 100n
RG g 0 1MEG
RD vcc d 22k
RS s 0 2.5k
CS s 0 1u
J1 d g s J201
COUT d out 100n
RLOAD out 0 1MEG
.MODEL J201 NJF(VTO=-1.2 BETA=0.6m LAMBDA=2m)
.OP
.MEAS OP vd MAX V(d)
.MEAS OP vs MAX V(s)
.MEAS OP isup MIN I(VCC)
.AC LIN 1 1k 1k
.MEAS AC gain_1k FIND VM(out) AT=1k
.TRAN 10u 20m 0 10u
.FOUR 1k V(out)
.MEAS TRAN pp_out PP V(out) FROM=15m TO=20m
.END
```

| Quantity | SPICE result | Why it happens |
| --- | ---: | --- |
| Drain voltage `V_D` | **`3.895 V`** | `V_CC − I_D × R_D = 9 − 0.232 mA × 22 kΩ` |
| Source voltage `V_S` | **`0.580 V`** | Sets `V_GS = −0.580 V`; confirmed by `V_S / R_S = 0.232 mA` |
| Supply current `I_D` | **`0.232 mA`** | Self-bias intersection of `R_S` and the `J201` square law |
| Small-signal gain at `1 kHz` | **`15.73×`** (`+23.9 dB`) | `g_m × R_D ≈ 0.746 mS × 22 kΩ ≈ 16.4` |
| Output swing at `0.10 Vpk` | **`3.134 Vpp`** | Slight compression from the square law |
| `H2` / `H3` / `THD` | **`3.82%` / `0.02%` / `3.82%`** | Square-law curvature plus gate-bias asymmetry |

The second harmonic dominates at this drive level. Raising the drive changes both the output swing and the relative harmonic amplitudes.

### Slow-Motion Freeze-Frame: One `1 kHz` Guitar Note Inside the `9 V` Fetzer Valve

Freeze the `0.10 Vpk` `1 kHz` sine wave at three moments. Because `C_S = 1 µF` holds the source nearly pinned at `+0.580 V` during a `1 kHz` cycle, every millivolt at the gate shifts `V_GS` directly — and `I_D = 0.6 mA/V² × (V_GS + 1.2 V)²` bends the two half-cycles differently:

| Moment of `1 kHz` note | Gate `V_G` | Effective `V_GS` | `V_GS − V_TO` | Drain current `I_D` | Drain `V_D = 9 − I_D·22 kΩ` | AC Output `V_out` |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| **Idle (silence)** | `0.000 V` | `−0.580 V` | `0.620 V` | `0.232 mA` | `3.895 V` | `0.000 V` |
| **Positive input peak (`+0.10 V`)** | `+0.100 V` | `−0.480 V` | `0.720 V` | `0.311 mA` (`+0.079 mA`) | `~2.25 V` | **`−1.644 V`** *(steeper drop)* |
| **Negative input valley (`−0.10 V`)** | `−0.100 V` | `−0.680 V` | `0.520 V` | `0.162 mA` (`−0.070 mA`) | `~5.38 V` | **`+1.490 V`** *(gentler rise)* |

Look at those last two numbers: `+0.10 V` in pushes `I_D` up by **`+0.079 mA`**, while `−0.10 V` in only pulls `I_D` down by **`−0.070 mA`**. That **`154 mV` peak asymmetry** (`−1.644 V` vs. `+1.490 V`) IS the `3.82%` second harmonic (`H2`) — no mystery, pure `(a + b)² = a² + 2ab + b²` parabola arithmetic!

### SPICE Check 4b: Why Real JFET Builds Need Trimpots (`V_TO` Part-to-Part Spread)

One big hardware gotcha separates JFETs from BJTs: **pinch-off voltage `V_TO` and `I_DSS` vary by `2:1` to `3:1` from one part to the next in the very same bag**. Watch what happens when we keep `R_D = 22 kΩ` fixed and step `V_TO` across three realistic `J201` samples (`−0.8 V`, `−1.2 V`, `−1.8 V`):

```spice
JFET VTO Spread and Drain Bias Drift
.PARAM vto=-1.2
VCC vcc 0 9
VIN in 0 DC 0 AC 1
CIN in g 100n
RG g 0 1MEG
RD vcc d 22k
RS s 0 2.5k
CS s 0 1u
J1 d g s J201_VAR
COUT d out 100n
RLOAD out 0 1MEG
.MODEL J201_VAR NJF(VTO={vto} BETA=0.6m LAMBDA=2m)
.STEP PARAM vto LIST -0.8 -1.2 -1.8
.OP
.AC LIN 1 1k 1k
.MEAS OP vd_bias MAX V(d)
.MEAS OP vs_bias MAX V(s)
.MEAS AC gain_1k FIND VM(out) AT=1k
.END
```

| Sample `V_TO` | Drain bias `V_D` (fixed `22 kΩ`) | Source `V_S` | `1 kHz` gain | Effect in this model |
| ---: | ---: | ---: | ---: | --- |
| `−0.8 V` *(low-`I_DSS` part)* | **`6.08 V`** | `0.332 V` | `12.0×` | Biased high toward `+9 V`; lower gain, early positive-peak clipping |
| `−1.2 V` *(nominal target)* | **`3.89 V`** | `0.580 V` | **`15.7×`** | Near mid-supply (`43%` of `9 V`) |
| `−1.8 V` *(high-`I_DSS` part)* | **`1.28 V`** | `0.877 V` | **`0.73×`** | Linear region with little headroom. `V_DS ≈ 0.41 V`, gain collapses below unity |

A fixed `R_D` works if the expected range of parts stays within the required headroom. Otherwise, a trimmer lets you adjust the drain bias. Half the supply is a useful starting point. Check both waveform peaks under load. Try it interactively in Tab 1 of the [JFET & MOSFET Audio Workbench](../../interactive/jfet-mosfet-audio-lab.html) or run the full standalone [Fetzer Valve Cookbook Recipe](../../../../circuits/cookbook/pure-spice/jfet-fetzer-valve-preamp/README.md).

## 5. JFET Source Follower vs. Tube Cathode Follower

A source follower takes the output from the **source** with the drain tied to the supply. It looks and behaves like a tube cathode follower:

- **Gain just below `1×`**, non-inverting (`0°`).
- **Very high input impedance** (set by the gate bias network; no grid/gate current).
- **Low output impedance** set by `1 / g_m` in parallel with the source resistor (or active load).
- **Output load sensitivity:** gain `≈ g_m R_L' / (1 + g_m R_L')`, where `R_L'` is the parallel combination of source bias resistance and external load. A lower `g_m` (lower bias current) means a higher `Z_out` and an earlier drop into heavy loads.

### SPICE Check 5: Same Buffer Role, Two Technologies

```spice
JFET Source Follower vs ECC88 Cathode Follower
.INCLUDE "standard-analog.lib"
.PARAM rload=1Meg
VIN in 0 DC 0 AC 1

* --- JFET source follower: +24 V, ~2.6 mA, 1 MOhm gate bias ---
VCCJ vccj 0 24
CINJ in gj 10u
RGJ1 vccj gj 2Meg
RGJ2 gj 0 2Meg
J1 vccj gj sj J2N5457
RSJ sj 0 4.7k
COUTJ sj outj 10u
RLOADJ outj 0 {rload}

* --- ECC88 cathode follower: +220 V, ~10.7 mA, bootstrapped grid ---
VBT b 0 220
CINT in gt 1u
RGT gt bias 470k
X1 b gt kt ECC88
RK1 kt bias 220
RK2 bias 0 10k
COUTT kt outt 47u
RLOADT outt 0 {rload}

.MODEL J2N5457 NJF(VTO=-1.8 BETA=1.3m LAMBDA=2m)
.STEP PARAM rload LIST 1Meg 10k 2k 600
.OP
.AC LIN 1 1k 1k
.MEAS OP vj_dc MAX V(sj)
.MEAS OP vt_dc MAX V(kt)
.MEAS OP iq_j MIN I(VCCJ)
.MEAS OP iq_t MIN I(VBT)
.MEAS AC gain_j FIND VM(outj) AT=1k
.MEAS AC gain_t FIND VM(outt) AT=1k
.END
```

| Load `R_load` | `2N5457` source follower | `ECC88` cathode follower |
| ---: | ---: | ---: |
| `1 MΩ` | **`0.9448×`** | **`0.9580×`** |
| `10 kΩ` | `0.9218×` | `0.9482×` |
| `2 kΩ` | `0.8391×` | `0.9106×` |
| `600 Ω` | **`0.6651×`** | **`0.8162×`** |
| Drop from `1 MΩ` to `600 Ω` | `−3.05 dB` | `−1.39 dB` |
| Estimated `Z_out` | **`≈ 252 Ω`** | **`≈ 104 Ω`** |
| DC bias current | `2.64 mA` at `+24 V` | `10.66 mA` at `+220 V` |

*Output impedance from the table:* `Z_out = R_load × (A_unloaded / A_loaded − 1) = 600 Ω × (0.9448 / 0.6651 − 1) ≈ 252 Ω` for the JFET, and `≈ 104 Ω` for the `ECC88`.

**What the comparison teaches:**

- Both are excellent unity-gain buffers with high input impedance and `0°` phase.
- The JFET buffer is safe, low-voltage, and cheap — perfect for a guitar pedal input or an interstage buffer driving `10 kΩ` and up.
- The tube buffer is stiffer into `600 Ω` because it runs `4×` the current and `9×` the voltage. To match it with JFETs, run more current, parallel devices, bootstrap the source resistor, or follow the JFET with a MOSFET/BJT/op-amp buffer.

For a deeper tube-only walkthrough, see [Tube Cathode Follower](../tubes/tube-topology-cathode-follower.md).

## 6. How output bias changes MOSFET distortion and efficiency

An enhancement-mode power MOSFET turns on when `V_GS` exceeds its threshold `V_TO`. In saturation:

```text
I_D = ½ × KP × (V_GS − V_TO)²
g_m = KP × (V_GS − V_TO) = √(2 × KP × I_D)
```

The insulated gate draws very little DC current. A real gate leaks, and the driver supplies current to charge and discharge its capacitance. For a switching transition, `I_avg ≈ Q_g / Δt` gives the average current needed during the transition. The bias network also draws current.

### Class A vs. Class AB vs. Class B

| Class | Idle bias | Conduction angle | Efficiency (practical) | Distortion signature | Audio role |
| --- | --- | --- | --- | --- | --- |
| **A** | Large (`I_D > I_peak`) | `360°` (always on) | Low (`~10–30%`) | Lowest crossover; single-ended favors `H2` | Small power, simple, hot |
| **AB** | Small but nonzero | Slightly more than `180°` per device | Good (`~45–65%`) | Push-pull cancels even `H2`; low `H3` | Loudspeaker power amps |
| **B** | Zero | `180°` per device | Highest (theoretical) | Crossover notch; strong `H3`, `H5`, `H7` | Rarely used directly in audio |

### SPICE Check 6: Complementary Class AB vs. Class B Into `8 Ω`

This educational Level-1 MOSFET model uses `VTO = ±2.5 V` and `KP = 0.5 A/V²`. Each device has a `0.22 Ω` source ballast resistor. The Class AB gates are biased `3.05 V` above and below the drive node; the Class B gates are tied directly to the drive node.

```spice
MOSFET Class AB vs Class B Output Stage
VCC_AB vcc_ab 0 20
VEE_AB 0 vee_ab 20
VCC_B vcc_b 0 20
VEE_B 0 vee_b 20
VIN drive 0 DC 0 AC 1 SIN(0 14 1k)

* --- Class AB: gate voltages offset by +3.05 V and -3.05 V from the drive node ---
VGN_AB drive gn_ab DC -3.05
VGP_AB drive gp_ab DC 3.05
M_NA vcc_ab gn_ab sn_a sn_a MN
M_PA vee_ab gp_ab sp_a sp_a MP
RSN_A sn_a out_ab 0.22
RSP_A sp_a out_ab 0.22
RL_AB out_ab 0 8

* --- Class B: both gates tied to drive (zero idle bias) ---
VGN_B drive gn_b DC 0
VGP_B drive gp_b DC 0
M_NB vcc_b gn_b sn_b sn_b MN
M_PB vee_b gp_b sp_b sp_b MP
RSN_B sn_b out_b 0.22
RSP_B sp_b out_b 0.22
RL_B out_b 0 8

.MODEL MN NMOS(LEVEL=1 VTO=2.5 KP=0.5 LAMBDA=0.02)
.MODEL MP PMOS(LEVEL=1 VTO=-2.5 KP=0.5 LAMBDA=0.02)

.OP
.MEAS OP ig_ab_n MAX I(VGN_AB)
.MEAS OP ig_ab_p MAX I(VGP_AB)
.MEAS OP iq_ab MIN I(VCC_AB)
.MEAS OP vout_ab_dc MAX V(out_ab)

.AC LIN 1 1k 1k
.MEAS AC gain_ab FIND VM(out_ab) AT=1k
.MEAS AC gain_b FIND VM(out_b) AT=1k

.TRAN 5u 5m 0 5u
.MEAS TRAN vrms_ab RMS V(out_ab) FROM=3m TO=5m
.MEAS TRAN vrms_b RMS V(out_b) FROM=3m TO=5m
.MEAS TRAN pp_ab PP V(out_ab) FROM=3m TO=5m
.MEAS TRAN pp_b PP V(out_b) FROM=3m TO=5m
.MEAS TRAN isup_ab AVG I(VCC_AB) FROM=3m TO=5m
.MEAS TRAN isup_b AVG I(VCC_B) FROM=3m TO=5m
.FOUR 1k V(out_ab) V(out_b)
.END
```

| Quantity | Class AB stage | Class B stage |
| --- | ---: | ---: |
| Idle current (each device) | **`97.7 mA`** | `≈ 0 mA` |
| Gate current (`I(VGN)`, `I(VGP)`) | **`0 A`** | `0 A` |
| DC output offset | `≈ 0 V` | `≈ 0 V` |
| Small-signal AC gain at `1 kHz` | `0.843×` | `0` (both devices off at `0 V` small signal) |
| Output swing at `14 Vpk` drive | `23.89 Vpp` | `18.57 Vpp` |
| Output RMS into `8 Ω` | **`8.409 V`** | `6.121 V` |
| Output power (`V_rms² / R_L`) | **`8.84 W`** | `4.68 W` |
| Supply average current (per rail) | `0.4776 A` | `0.3211 A` |
| Total DC power (`2 × 20 V × I_avg`) | `19.10 W` | `12.84 W` |
| Efficiency (`P_out / P_DC`) | **`46.3%`** | `36.5%` |
| `THD` at `1 kHz` | **`0.544%`** | **`13.80%`** |
| `H2` / `H3` / `H5` | `0.00%` / `0.54%` / `0.08%` | `0.00%` / `12.02%` / `5.74%` |

Both stages receive the same 14 V peak input. The biased pair follows the signal through zero more closely. The unbiased pair loses more of each small excursion, reducing load power and increasing distortion. The comparison uses the same drive, so the two output powers differ.

- The zero gate currents here come from the idealized gate model. They cannot establish the peak current needed to drive a particular part.
- **Push-pull cancels even harmonics.** Both stages are symmetric, so `H2 ≈ 0`; any distortion appears as odd `H3` (`0.54%` for AB vs. `12.0%` for B).
- **Class B has a crossover dead zone.** With no idle bias, both devices are off near `0 V`, so the output refuses to follow small signals and the `14 Vpk` waveform gets a flat notch on every zero crossing (`13.8%` THD).
- **The efficiency formula uses both rails:** `P_DC = V_CC × I_CC,avg + |V_EE| × I_EE,avg = 2 × 20 V × 0.4776 A ≈ 19.1 W`. The `8.84 W` output is `46%` of that — sensible for a `±20 V` stage swinging to `±12 Vpk`, well below the `±20 V` rail limit.

### What a gate resistor changes

A gate resistor can damp ringing from lead inductance and gate capacitance. A first estimate with 220 Ω and 1.2 nF gives `1 / (2πRC) ≈ 603 kHz`. This single-pole calculation omits the driver’s output resistance, voltage-dependent capacitance and layout. Choose the value from the actual response. [TI’s gate resistor selection guide](https://www.ti.com/lit/ab/slla385a/slla385a.pdf) explains the damping tradeoff.

### SPICE Check 7: Class A Single-Ended MOSFET Source Follower

A single-ended Class A stage avoids crossover distortion entirely by keeping one device conducting all the time. Here a `1.2 A` current sink biases the MOSFET, and a `1000 µF` capacitor removes the DC offset before the `8 Ω` load.

```spice
Class A Single-Ended MOSFET Source Follower
VCC vcc 0 20
VG gate 0 DC 4.69 AC 1 SIN(0 6 1k)
M1 vcc gate out out MN
ISINK out 0 1.2
COUT out load 1000u
RLOAD load 0 8
.MODEL MN NMOS(LEVEL=1 VTO=2.5 KP=0.5 LAMBDA=0.02)
.OP
.MEAS OP iq_a MIN I(VCC)
.MEAS OP vout_a_dc MAX V(out)
.AC LIN 1 1k 1k
.MEAS AC gain_a FIND VM(load) AT=1k
.TRAN 5u 5m 0 5u
.MEAS TRAN vrms_a RMS V(load) FROM=3m TO=5m
.MEAS TRAN pp_a PP V(load) FROM=3m TO=5m
.MEAS TRAN isup_a AVG I(VCC) FROM=3m TO=5m
.FOUR 1k V(load)
.END
```

| Quantity | Class A single-ended result |
| --- | ---: |
| Idle current | **`1.20 A`** |
| DC output before coupling capacitor | `0.334 V` |
| Small-signal gain at `1 kHz` | `0.901×` |
| Output RMS into `8 Ω` | `3.825 V` |
| Output power | **`1.83 W`** |
| Supply average current | `1.194 A` |
| Total DC power (`20 V × 1.194 A`) | `23.88 W` |
| Efficiency | **`7.7%`** |
| `THD` / `H2` / `H3` | **`0.485%` / `0.477%` / `0.081%`** |

**The trade is dramatic:** Class A gives a clean, `H2`-dominant waveform with no crossover notch, but the `1.2 A` idle current burns `23.9 W` to deliver `1.83 W` to the speaker (`7.7%` efficiency). Class AB delivered `8.84 W` (`46%` efficiency) with only `0.54%` THD and a `98 mA` idle. That is why loudspeaker amplifiers use Class AB (or Class D), while Class A is reserved for low-power, low-distortion stages.

## 7. Compare current at four temperatures

At fixed base voltage a BJT can draw more collector current as temperature rises. In the example the emitter resistor provides local feedback. As current rises the emitter voltage also rises, reducing the actual base-emitter voltage.

A MOSFET's temperature behavior is a competition between two effects:

- **Threshold `V_TO` falls with temperature** → tends to increase drain current (positive tempco).
- **Carrier mobility falls with temperature (`KP` drops)** → tends to reduce drain current (negative tempco).

The two effects can cancel at a zero-temperature-coefficient (ZTC) operating point. Its location depends on the device and operating conditions. The next sweep compares two biases on the **same Level 1 model**. It contains no manufacturer model of a lateral or vertical power MOSFET.

### SPICE Check 8: Fixed-Bias Current Across `−40 °C` to `125 °C`

```spice
Thermal Stability: MOSFET vs BJT
* --- 1. High-current MOSFET: VGS = 4.0 V (negative tempco) ---
VCCM1 vccm1 0 20
VG1 gate1 0 4.0
M1 vccm1 gate1 0 0 MN
* --- 2. Near-threshold MOSFET: VGS = 2.8 V (positive tempco) ---
VCCM2 vccm2 0 20
VG2 gate2 0 2.8
M2 vccm2 gate2 0 0 MN
* --- 3. Fixed base voltage BJT with 0.22 Ohm emitter ballast ---
VCCQ vccq 0 20
VB base 0 0.65
Q1 vccq base e QN
RE e 0 0.22
.MODEL MN NMOS(LEVEL=1 VTO=2.5 KP=0.5 LAMBDA=0.02)
.MODEL QN NPN(IS=1e-12 BF=100 VAF=100)
.TEMP -40 25 85 125
.OP
.MEAS OP id_high MIN I(VCCM1)
.MEAS OP id_low MIN I(VCCM2)
.MEAS OP ic_bjt MIN I(VCCQ)
.END
```

| Device / bias | `−40 °C` | `25 °C` | `85 °C` | `125 °C` | Change |
| --- | ---: | ---: | ---: | ---: | ---: |
| MOSFET, `V_GS = 4.0 V` (high current) | `1.053 A` | `0.793 A` | `0.652 A` | `0.585 A` | **`−44%` (falling current)** |
| MOSFET, `V_GS = 2.8 V` (near threshold) | `28.2 mA` | `31.4 mA` | `34.4 mA` | `36.4 mA` | **`+29%` (positive tempco)** |
| BJT, fixed `V_B = 0.65 V` + `0.22 Ω` ballast | `0.276 mA` | `53.6 mA` | `312.9 mA` | `543.2 mA` | **`×1967` (rising current)** |

The table reports magnitudes because supply currents are negative in the source convention. At 4 V the MOSFET current falls by 44%. At 2.8 V it rises by 29%. The BJT starts close to cutoff, so its large ratio comes partly from the very small initial current.

`.TEMP` sets each temperature externally. The simulation has no feedback from device power to junction temperature. To assess self-heating, use an electrothermal model and the part’s linear-mode safe operating area. [Infineon’s application note](https://www.infineon.com/assets/row/public/documents/24/42/infineon-applicationnote-linear-mode-operation-safe-operation-diagram-mosfets-applicationnotes-en.pdf#page=9) covers local hot spots and temperature sensitivity.

## 8. Switching Speed: Gate Charge vs. Base Storage

A power MOSFET's gate is a capacitor. Switching it is fast: the driver only supplies current `I = C × dV/dt` to charge and discharge the gate. A saturated BJT, by contrast, stores charge in its base region; turning it off requires removing that stored charge (storage time), which can be microseconds for a power device.

### SPICE Check 9: MOSFET vs. BJT Low-Side Switch

Both switches drive a `10 Ω` load from `10 V` with a `5 V` pulse. The MOSFET has a `100 Ω` gate resistor and `1 nF` gate capacitance; the BJT has a `220 Ω` base resistor, `1 nF` base capacitance, and a `100 ns` forward transit time to represent charge storage.

```spice
Switching Speed: MOSFET vs BJT Low-Side Switch
VDD vdd 0 10
VIN in 0 PULSE(0 5 1u 10n 10n 40u 100u)
* --- MOSFET switch: 100 Ohm gate resistor + 1 nF gate capacitance ---
RG in g 100
CGS g 0 1n
M1 out_m g 0 0 MN
RL_M vdd out_m 10
* --- BJT switch: 220 Ohm base resistor + 1 nF base capacitance ---
RB in b 220
CBE b 0 1n
Q1 out_q b 0 QN
RL_Q vdd out_q 10
.MODEL MN NMOS(LEVEL=1 VTO=2.5 KP=2 LAMBDA=0.01)
.MODEL QN NPN(IS=1e-12 BF=100 TF=100n CJE=50p CJC=10p)
.TRAN 1n 100u 0 1n
.MEAS TRAN delay_m TRIG V(in) VAL=2.5 RISE=1 TARG V(out_m) VAL=5 FALL=1
.MEAS TRAN delay_q TRIG V(in) VAL=2.5 RISE=1 TARG V(out_q) VAL=5 FALL=1
.MEAS TRAN off_m TRIG V(in) VAL=2.5 FALL=1 TARG V(out_m) VAL=5 RISE=1
.MEAS TRAN off_q TRIG V(in) VAL=2.5 FALL=1 TARG V(out_q) VAL=5 RISE=1
.END
```

| Transition | MOSFET switch | BJT switch | Speed ratio |
| --- | ---: | ---: | ---: |
| Turn-on delay + output fall | **`101.7 ns`** | `2.97 µs` | **`29×` faster** |
| Turn-off delay + output rise | **`45.0 ns`** | `4.77 µs` | **`106×` faster** |

**Practical interpretation:**

- The MOSFET's speed is limited by the gate resistor and total gate charge (`Q_g`); use a low-impedance gate driver and a small gate resistor for fast switching, but keep enough gate resistance (`10–100 Ω`) to damp gate ringing and EMI.
- The BJT's saturated turn-off is dominated by base charge storage (`T_F`) and junction capacitance. Power BJTs need negative base drive or Baker clamps for fast turn-off, and continuous base current during on-time.
- For **Class D / switching audio** and SMPS work, vertical MOSFETs are the default for their low `R_DS(on)` and fast switching. For **linear Class A/AB audio**, lateral MOSFETs trade some `R_DS(on)` and speed for lower transconductance and better negative tempco linearity.
- The gate's zero DC current does **not** mean zero AC drive requirement: at `100 kHz–1 MHz`, charging and discharging `Q_g` still takes real peak current from the driver. Datasheets specify `Q_g`, `C_iss`, `C_rss`, and `R_g` for this reason.

## 9. Practical Design Rules & Datasheet Decoder

| Design goal | Recommended choice | Key rules |
| --- | --- | --- |
| Guitar / piezo input buffer | N-JFET source follower (`2N5457`, `J201`, `LSK170`) | Use `R_G ≥ 1 MΩ`; keep gate-source voltage negative; bypass or bootstrap the source resistor for gain near `1×`. |
| Warm JFET overdrive | `J201` common-source / Fetzer Valve | Bias drain near mid-supply; `1 MΩ` gate; `100 nF–1 µF` coupling; expect `H2` warmth at moderate drive and `H3` if slammed. |
| JFET source follower driving `600 Ω` | Higher idle current or parallel JFETs; follow with BJT/MOSFET/op-amp buffer | `Z_out ≈ 1 / g_m`; at `2.6 mA` it is `~250 Ω`, giving `~0.67×` into `600 Ω`. |
| Low-power Class A speaker stage | MOSFET source follower with current-source/choke load | Expect low efficiency (`~8–20%`), strong `H2` from single-ended asymmetry, and high idle heat. |
| Class AB speaker stage | Complementary MOSFETs rated for linear operation | Check distortion, idle current and dissipation over temperature. Verify the safe operating area for the load. |
| Class D output | Switching MOSFET pair | Check gate charge, driver current, dead time, conduction loss and switching loss. |
| Thermal design | BJTs: emitter ballast + `V_BE` sensor; MOSFETs: verify ZTC region | Measure/check current at cold and hot extremes; a fixed-`V_BE` BJT and a near-threshold vertical MOSFET can both run away. |

### Reading a JFET or MOSFET Datasheet

| Datasheet symbol | What it tells you | Audio rule of thumb |
| --- | --- | --- |
| `V_GS(off)` / `V_GS(th)` | Gate voltage where the channel turns off / starts to conduct | JFET: negative pinch-off; MOSFET: positive threshold. Bias well above threshold for negative tempco (MOSFET) or comfortably above cutoff (JFET). |
| `I_DSS` (JFET) | Drain current at `V_GS = 0` | Sets self-bias resistor roughly `R_S ≈ abs(V_GS) / I_D`; expect large unit-to-unit spread (`3:1` common), so trimpots are normal. |
| `g_fs` / `g_m` | Forward transconductance | Higher `g_m` → more gain and lower follower `Z_out`; JFETs `1–10 mS`, power MOSFETs `1–20 S`. |
| `C_iss`, `C_rss`, `Q_g` | Input/reverse-transfer capacitance and total gate charge | Sets high-frequency loading and switching drive current; `Q_g` matters for Class D and fast switching. |
| `R_DS(on)` | Drain-source on-resistance at a specified `V_GS` | Lower is better for switching/Class D; less critical for linear Class A/AB (use transconductance and SOA instead). |
| `P_D`, `SOA`, derating curve | Safe thermal limits | Always check at the worst-case ambient and signal crest factor; MOSFETs can still fail thermally despite negative tempco if the heatsink is undersized. |

## Try It Yourself

1. **Change the JFET model in the Fetzer Valve.** Replace `J201` with `2N5457` (`VTO = −1.8 V`, `BETA = 1.3 mA/V²`) and find a new `R_S`/`R_D` pair that lands `V_D` near `4.0 V`. What happens to the gain and `H2`?
2. **Load the JFET source follower harder.** Change `RLOADJ` and `RLOADT` in SPICE Check 5 from `600 Ω` to `300 Ω`. Predict which buffer drops below `0.5×` first using `Z_out = 252 Ω` vs. `104 Ω`, then verify.
3. **Sweep the Class AB bias.** In SPICE Check 6, change `VGN_AB`/`VGP_AB` from `±3.05 V` to `±2.8 V` and `±3.3 V`. Watch idle current, `H3`, and efficiency move; find the bias that minimizes `THD` without excessive idle heat.
4. **Add pickup inductance.** In SPICE Check 2, insert `L_PICK p_raw_j p_cur 2.5` (and `p_raw_b` likewise) in series with each `10 kΩ` pickup resistance. Does the `1 MΩ` JFET input preserve more high-frequency resonance than the `15 kΩ` BJT divider?
5. **Find the zero-tempco point.** In SPICE Check 8, step `VG2` through `2.8 V`, `2.9 V`, `3.0 V`, and `4.0 V`; which gate voltage gives nearly equal current at `−40 °C` and `125 °C`?
6. **Make a `600 Ω`-capable JFET buffer.** Parallel two `2N5457` source followers (they share the gate input) and halve `R_S` to keep bias. How much does `Z_out` drop, and how much does the `600 Ω` gain recover?

## Remember This

- Compare harmonics at a stated bias, frequency and level. The same J201 stage changes from predominantly second to predominantly third harmonic as the drive rises.
- Check both input resistance and capacitance. A high DC resistance can still load a pickup at high frequencies.
- A MOSFET driver must supply charge during transitions. Check the actual gate-charge curve and linear safe operating area for the intended service.
- A temperature sweep shows current sensitivity. The direction of that change depends on bias.

## Where to Go Next

- [Interactive JFET & MOSFET Audio Workbench](../../interactive/jfet-mosfet-audio-lab.html) — offline 4-tab simulator for Fetzer Valve `V_TO` spread & `H2`, piezo/pickup loading, Class A/AB/B power MOSFETs, and thermal ZTC curves.
- [JFET Fetzer Valve 9 V Preamp Cookbook Recipe](../../../../circuits/cookbook/pure-spice/jfet-fetzer-valve-preamp/README.md) — standalone pure-SPICE `.cir`, SchemDraw schematic, verified measurements, and response plot.
- [Heat in Tube & Transistor Audio Circuits](audio-thermal-heat-management-junior-guide.md) ([interactive thermal lab](../../interactive/audio-thermal-heat-lab.html)) — heatsink sizing (`T_J = T_A + P·R_θJA`), Class AB loss versus drive, plate ratings and temperature sensitivity.
- [Transistor vs. Tube Audio](transistor-vs-tube-audio-junior-guide.md) — compare triode, JFET, and BJT clipping, harmonics, and speaker damping in one guide.
- [Transistor Preamps](transistor-preamp-junior-guide.md) — BJT and JFET input stages, impedance matching, and emitter/source followers.
- [Transistor Power Amps & Speakers](transistor-amp-speaker-power-junior-guide.md) — Class AB output stages, thermal stability, and `8 Ω` speaker drive.
- [Tube Cathode Follower](../tubes/tube-topology-cathode-follower.md) — the full tube-side derivation of the unity-gain buffer and `Z_out ≈ 1 / g_m`.
- [Microphones & Pickups](audio-basics-microphones-pickups.md) — source impedance, piezo capacitance, and phantom power.
- [J — JFET](../jfet.md) and [M — MOSFET](../mosfet.md) — device syntax, model parameters, and MNA stamps.
- [Audio Noise & Distortion Troubleshooter](audio-noise-distortion-troubleshooter-junior-guide.md) — trace hiss, hum, and harmonic distortion in your own netlists.
