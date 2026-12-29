# Choke-Loaded Tube Stages & Parafeed Output Transformers (Easy Tube Circuits)

[All Easy Tube Circuits](../index.md#easy-tube-amp-and-preamp-circuits) · [Previous: Cascode & Grounded-Grid ←](tube-topology-cascode-ground-grid.md) · [Next: Paraphase Phase Splitter →](tube-topology-paraphase.md)

> **One idea:** A **plate resistor** wastes half your `B+` voltage as DC heat. Swap it for an **anode choke (inductor)** and steady DC glides through with almost zero voltage drop (`V_p ≈ B+`), while AC audio sees a huge impedance — boosting both gain and headroom, and letting a compact **parafeed output transformer** drive `600 Ω` with **zero DC current in its core**!

![Two-panel schematic comparing a choke-loaded ECC88 gain stage against a parafeed output stage driving a 2.5:1 output transformer into 600 Ohm with zero DC flux.](../figures/tube-topology-choke-parafeed-diagram.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **A plate resistor has a painful tradeoff.** Make `RP` large for high AC gain, and it drops so much DC voltage (`I_p × RP`) that the tube is starved of headroom!
2. **An inductor (plate choke) treats DC and AC completely differently.** To steady DC, a `100 H` choke is just `~100 Ω` of copper wire (dropping `< 1 V`!), so the plate rests right near `B+ = +149.2 V` instead of `+77.7 V`.
3. **To AC music, that same choke acts like a massive resistance (`X_L = 2π f L`).** Even at `100 Hz`, `100 H` has `62.8 kΩ` of impedance — so the tube gains `26.0×` instead of `22.1×`, and its plate can even swing **above `B+`**!
4. **Adding a parallel damping resistor (`100 kΩ`) tames real-world choke ringing.** Real inductors have stray winding capacitance that can ring at ultrasonic frequencies; a damping resistor keeps response smooth (`24.9×`) at almost no cost.
5. **Parafeed (parallel-feed) uses the same choke to keep DC out of the output transformer.** The choke carries the steady DC plate current while a blocking capacitor (`C_blk`) sends **pure AC music** into a `2.5:1` output transformer.
6. **Zero DC in the output transformer makes the iron smaller, cheaper, and cleaner.** Without DC magnetic bias saturating the core, the output transformer needs no air gap, delivers `0.00 V DC` at the secondary, and drives a `600 Ω` line cleanly!

---

<details>
<summary><strong>Plain-English word decoder (click to expand)</strong></summary>

| Word | Plain-English meaning | Why it matters here |
| --- | --- | --- |
| **Plate choke (`L_choke`)** | A high-inductance coil (`30–100 H`) wired between `B+` and the tube plate instead of `RP`. | Drops almost zero DC voltage while presenting a huge AC load impedance. |
| **Winding resistance (`R_dc`)** | The plain copper wire resistance of the choke coil (`~100 Ω`). | Sets the tiny DC voltage drop (`I_p × R_dc ≈ 0.8 V`). |
| **Inductive reactance (`X_L`)** | How strongly an inductor resists AC: `X_L = 2π f L`. | Bigger `L` gives higher impedance at `20 Hz` so deep bass doesn't roll off. |
| **Damping resistor (`R_damp`)** | A resistor wired across the choke (`~100 kΩ`). | Absorbs energy at the choke's self-resonant peak to prevent ringing. |
| **Parafeed (parallel-feed)** | Feeding DC plate current through a choke while coupling pure AC through `C_blk` into an output transformer. | Keeps DC flux out of the output transformer core — smaller iron, cleaner bass, and clean SPICE `.TRAN` behavior! |
| **Swinging above `B+`** | When tube current decreases, the choke's magnetic field kicks the plate voltage *higher* than `B+`. | Nearly doubles clean output voltage swing from a modest `+150 V` supply! |

</details>

---

## Visual Summary: How to Read the Schematic and Plot

- **Schematic (`tube-topology-choke-parafeed-diagram.svg`):** Left panel shows the `100 H` plate choke (with optional dashed `100 kΩ` damping resistor) holding the plate at `+149.2 V` right below `B+ = +150 V`. Right panel adds `C_blk = 10 µF` feeding pure AC into a `2.5:1` output transformer driving `600 Ω` — steady DC flows down through `L_choke`, while AC music flows sideways through `C_blk`!
- **SPICE Plot (`tube-topology-choke-parafeed-plot.svg`):** Left panel compares the `10 kΩ` resistor (`22.1×`, orange), damped choke (`24.9×`, dashed indigo), and undamped `100 H` choke (`26.0×`, teal) across `20 Hz – 20 kHz`. Right panel shows the `2.5:1` parafeed output into `600 Ω`: `5.04 V` flat from `100 Hz` to `20 kHz` with `0.00 V DC`!

![Two-panel SPICE plot comparing plate resistor vs 100 H choke vs damped choke gain on the left, and 2.5:1 parafeed transformer output into 600 Ohm on the right.](../figures/tube-topology-choke-parafeed-plot.svg)

---

## 1. Why a Choke Beats a Resistor for Headroom and Gain

With `B+ = 150 V` and `RP = 10 kΩ`, our `ECC88` drops `72.3 V` across the resistor, leaving only `V_p = 77.7 V` at idle. Try to swing a big sine wave and the plate runs out of room quickly.

Swap `RP` for a `100 H` choke (`R_dc = 100 Ω`):

```text
DC drop across choke:    I_p × R_dc  =  8.2 mA × 100 Ω  =  0.82 V!
Resting plate voltage:   V_p  =  150.0 V − 0.82 V  =  149.2 V!
AC impedance at 20 Hz:   X_L  =  2π × 20 Hz × 100 H  =  12.6 kΩ
AC impedance at 1 kHz:   X_L  =  2π × 1000 Hz × 100 H = 628 kΩ!
```

Because an inductor fights changes in current, when a negative grid swing reduces plate current, the choke pushes the plate voltage **above `+150 V`** (up toward `+250 V`!) — giving massive clean headroom from a low, safe `150 V` power supply!

### How Parafeed Drives `600 Ω` Without DC Core Saturation

In a `2.5:1` step-down parafeed transformer driving `R_load = 600 Ω`:

```text
Reflected primary load:   Z_p = n² × 600 Ω = 2.5² × 600 Ω = 3,750 Ω
Inductance ratio:         L_pri / L_sec = 12.5 H / 2 H = 6.25 = 2.5²
```

Because `C_blk` (`10 µF`) blocks DC completely, **zero milliamps of DC** ever enter `L_pri`. The transformer stays magnetically centered at zero flux — and in SpiceSharpParser, DC-free mutual inductance also simulates cleanly in `.TRAN` with no `t = 0+` flux transient!

---

## 2. SPICE Check 1: Plate Resistor vs. `100 H` Choke vs. Damped Choke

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

| Stage (`B+ = 150 V`) | Idle `V_p` | `20 Hz` | `100 Hz` | `1 kHz` | `20 kHz` |
| --- | ---: | ---: | ---: | ---: | ---: |
| `10 kΩ` plate resistor | `77.7 V` | `21.96×` | `22.05×` | `22.05×` | `22.05×` |
| `100 H` choke + `100 kΩ` damping | **`149.2 V`** | `24.42×` | `24.92×` | `24.94×` | `24.94×` |
| `100 H` undamped plate choke | **`149.2 V`** | `25.40×` | `25.95×` | `25.97×` | `25.97×` |

## 3. SPICE Check 2: Parafeed `2.5:1` Output Transformer Into `600 Ω`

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

SPICE confirms `V(sec) DC = 0.000 V`, `V(p) DC = 149.2 V`, and clean `600 Ω` drive across the band:

| Frequency | `VM(sec)` into `600 Ω` | Relative to `1 kHz` |
| ---: | ---: | ---: |
| `20 Hz` | **3.11 V** | −4.2 dB (set by `LPRI` & `CBLK`) |
| `100 Hz` | **4.88 V** | −0.28 dB |
| `1 kHz` | **5.04 V** | 0.00 dB |
| `20 kHz` | **5.03 V** | −0.02 dB |

---

## 4. Try It Yourself

1. In Check 2, double `LPRI` to `25 H` and `LSEC` to `4 H` (same `2.5:1` ratio!) and watch `v_20` climb from `3.11 V` toward `4.4 V`!
2. In Check 2, lower `CBLK` from `10u` to `0.47u`. Notice how `CBLK` and `LPRI` form a series LC resonance in the bass!
3. In Check 1, lower `LCH2` from `100` to `10` H and check `c_20` to see why plate chokes need high inductance for `20 Hz` bass.

## 5. Remember This

- A **plate choke** gives almost zero DC drop (`V_p ≈ B+`) and high AC impedance, boosting both gain and voltage headroom.
- The plate of a choke-loaded stage can swing **above `B+`** — watch capacitor voltage ratings (`≥ 2 × B+`)!
- **Parafeed** splits DC and AC cleanly: the choke carries DC current, `C_blk` blocks DC, and the output transformer handles pure AC with zero core saturation.
- Real chokes are heavy and can pick up hum from nearby power transformers — orient cores at `90°` and add magnetic shielding.

## Where to Go Next

- [Paraphase Phase Splitter](tube-topology-paraphase.md) — split one signal into two 180°-opposite push-pull drives with two triodes and one trim resistor.
- [Parallel Single-Ended 300B Power Amp](tube-topology-parallel-single-ended.md) — see parafeed in action inside a `5.9 W` 300B loudspeaker amplifier!
- [Audio Transformers for Beginners](audio-basics-audio-transformers.md) — review turns ratio, `n²` impedance reflection, and bass inductance.
