# Direct-Coupled Tube Preamp & Active CCS Loading (Easy Tube Circuits)

[All Easy Tube Circuits](../index.md#easy-tube-amp-and-preamp-circuits) · [Previous: Cathode Follower ←](tube-topology-cathode-follower.md) · [Next: Cascode & Grounded-Grid →](tube-topology-cascode-ground-grid.md)

> **One idea:** A **direct-coupled cathode follower** wires Stage 1's plate straight to Stage 2's grid with **no coupling capacitor** — protecting `ECC83`'s high gain against heavy loads. Replace Stage 1's plate resistor with a **constant-current source (CCS)** and the same tube unlocks nearly its full amplification factor `μ ≈ 100×`!

![Schematic of a direct-coupled ECC83 common-cathode gain stage feeding an ECC83 cathode follower, plus an active constant-current source plate load upgrade.](../figures/tube-topology-direct-coupled-preamp-diagram.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **An `ECC83` gain stage has high gain (`~60×`), but very high output impedance (`~38 kΩ`).** Plug it into a `10 kΩ` or `2 kΩ` load (like a tone stack or solid-state power amp) and its gain collapses to `12.8×` or `3.05×`!
2. **You can bolt a cathode follower straight onto Stage 1's plate — with zero coupling capacitor.** Stage 1's plate sits at `+196.5 V`, which simply becomes Stage 2's grid voltage; Stage 2's cathode automatically rises to `+196.6 V` right behind it!
3. **One wire replaces three parts.** You eliminate the interstage coupling capacitor, the second grid-leak resistor, and a separate bias divider — and remove a bass-robbing high-pass pole!
4. **The cathode follower shields Stage 1 from the outside world.** Even into a heavy `2 kΩ` load, gain stays at **`48.4×`** instead of collapsing to `3.05×` — a **`16×` (+24 dB) rescue!**
5. **A plate resistor wastes half your tube's gain.** Because `RP` (`100 kΩ`) is comparable to `ECC83`'s internal plate resistance (`~62 kΩ`), the resistor divides the gain down to `~61×` instead of `μ ≈ 105`.
6. **Swap `RP` for a constant-current source (active load) to recover full `μ`.** A CCS passes steady DC (`0.85 mA`) while looking like near-infinite resistance to AC audio — jumping gain from `61×` right up to **`100.5×`**!

---

<details>
<summary><strong>Plain-English word decoder (click to expand)</strong></summary>

| Word | Plain-English meaning | Why it matters here |
| --- | --- | --- |
| **Direct coupling (DC coupling)** | Wiring Stage 1's plate straight to Stage 2's grid with plain wire instead of a capacitor. | Eliminates interstage cap phase shift and automatically biases the cathode follower. |
| **DC-coupled cathode follower (DCCF)** | Famous guitar & HiFi building block (Marshall JCM800, Fender Bassman, HiFi line stages). | Drives low-impedance tone stacks and long cables without loading Stage 1. |
| **Active load (CCS)** | A constant-current source replacing the passive plate resistor `RP`. | Holds DC current steady while presenting huge AC impedance so gain approaches `μ`. |
| **Amplification factor (`μ`)** | The theoretical maximum voltage gain a triode can ever reach (`~105` for `ECC83`). | A passive resistor only reaches `μ × RP / (RP + r_p)`; a CCS lets you get close to `μ`. |
| **Compliance voltage** | The minimum voltage a real transistor or pentode CCS needs across itself to stay regulated. | Limits how close the plate can swing to `B+` in real hardware. |
| **Elevated heaters** | Lifting the filament supply to `+60…+100 V` DC above ground. | Keeps `V_hk` inside datasheet limits when `V2`'s cathode rides near `+196 V`! |

</details>

---

## Visual Summary: How to Read the Schematic and Plot

- **Schematic (`tube-topology-direct-coupled-preamp-diagram.svg`):** Follow the thick teal **DIRECT WIRE** from `V1`'s plate (`+196.5 V`) straight into `V2`'s grid. `V2`'s cathode rides at `+196.6 V` (`V_gk2 ≈ −0.1 V` to `−1 V`), and `Cout` strips off that DC before the load. The right inset shows swapping `RP` for `I_CCS = 0.85 mA`, which turns the horizontal AC load line almost completely flat!
- **SPICE Plot (`tube-topology-direct-coupled-preamp-plot.svg`):** Three grouped bars at `1 MΩ`, `10 kΩ`, and `2 kΩ`. Watch orange (unbuffered) crash down to `3.1×`, teal (direct-coupled CF) hold strong at `48.4×`, and indigo (active CCS + CF) soar to **`100.5×`** unloaded and **`79.4×`** even into `2 kΩ`!

![Grouped bar chart comparing unbuffered ECC83 common-cathode gain, direct-coupled CC + cathode follower gain, and active CCS load + cathode follower gain into 1 MOhm, 10 kOhm and 2 kOhm loads.](../figures/tube-topology-direct-coupled-preamp-plot.svg)

---

## 1. Why Unbuffered High-Gain Stages Collapse Under Load

An `ECC83` common-cathode stage with `RP = 100 kΩ` has an internal plate resistance `r_p ≈ 62 kΩ`, so its output impedance is:

```text
Z_out = RP || r_p ≈ 100 kΩ || 62 kΩ ≈ 38 kΩ
```

Now connect a `2 kΩ` load to a `38 kΩ` output:

```text
Loaded fraction = 2 kΩ / (38 kΩ + 2 kΩ) = 0.05  (95% of your signal vanishes!)
```

That is why Marshall and Fender put a **direct-coupled cathode follower** right in front of the tone stack — and why HiFi tube preamps use a cathode follower before long interconnect cables!

### Why an Active CCS Load Unlocks Full `μ`

A common-cathode stage's voltage gain is:

```text
A_v = μ × R_load_AC / (R_load_AC + r_p)
```

- With `RP = 100 kΩ` and `r_p ≈ 62 kΩ`: `A_v ≈ 105 × 100 / 162 ≈ 64×` (plus slight cathode loading → `61.2×`).
- With a constant-current source (`R_load_AC → ∞`): `A_v → μ ≈ 100.5×`!

Even better: because the CCS keeps total plate current constant, the tube's load line becomes **horizontal**, which **dramatically lowers distortion** in addition to raising gain!

---

## 2. SPICE Check 1: Unbuffered ECC83 Common-Cathode Stage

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

## 3. SPICE Check 2: Direct-Coupled ECC83 CC + Cathode Follower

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

Notice `X2 b p1 k2 ECC83`: `V2`'s grid pin connects **straight to node `p1`** — no capacitor, no grid resistor! SPICE reports `V(p1) = 196.46 V` and `V(k2) = 196.57 V` automatically.

## 4. SPICE Check 3: Active CCS Load + Direct-Coupled Cathode Follower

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

Here `V(p1) = 156.05 V` and `V(k2) = 156.79 V`, keeping `V2`'s grid safely negative (`V_gk2 = −0.74 V`) so zero grid current loads the CCS!

### Measured SPICE Comparison Across All Three Circuits

| Load `R_load` | Unbuffered CC (`V(p)=196.5 V`) | CC + Direct-Coupled CF | Active CCS Load + CF |
| ---: | ---: | ---: | ---: |
| `1 MΩ` | 59.9× | **61.2×** | **100.5×** |
| `10 kΩ` | 12.8× | **58.1×** | **95.4×** |
| `2 kΩ` | 3.05× | **48.4×** | **79.4×** |

**Read the `2 kΩ` row:** adding the direct-coupled follower boosts gain **`15.9×`** into `2 kΩ`, and adding the active CCS load lifts it to **`79.4×`** (`26×` more than the unbuffered stage)!

---

## 5. Try It Yourself

1. In Check 2, replace `X2` (`ECC83`) with `ECC88` (and lower `RK2` to `22k`). How close does the `2 kΩ` gain get to the `1 MΩ` gain?
2. In Check 3, change `RCCS` from `100Meg` to `500k` (simulating a realistic transistor CCS with `500 kΩ` output impedance). How much does `gain_1k` at `1 MΩ` drop?
3. In Check 3, increase `ICCS` to `1.15m` and check `V(p1)` vs `V(k2)`. Notice what happens if `V(p1)` rises above `V(k2)` and drives `V2`'s grid slightly positive!

## 6. Remember This

- **Direct coupling** eliminates the interstage coupling capacitor and automatically biases the cathode follower from `V1`'s plate.
- A **cathode follower** protects `ECC83`'s high gain (`~60×`) from collapsing into low-impedance loads.
- An **active CCS load** flattens the AC load line, unlocking nearly the tube's full `μ` (`100.5×`) with lower distortion.
- In real builds, keep `V2` out of positive grid current and elevate the heaters so `V_hk` stays within datasheet limits.

## Where to Go Next

- [Cascode & Grounded-Grid Stages](tube-topology-cascode-ground-grid.md) — get high gain *and* ultra-wide high-frequency bandwidth by defeating Miller capacitance.
- [Coupling Capacitors & Audio Bandwidth (Lab 5)](tube-coupling-bandwidth-junior-guide.md) — compare AC coupling vs direct coupling.
- [Guitar Overdrive & Tone Stack (Lab 4)](tube-guitar-overdrive-junior-guide.md) — see why classic guitar tone stacks love being driven by a direct-coupled cathode follower!
