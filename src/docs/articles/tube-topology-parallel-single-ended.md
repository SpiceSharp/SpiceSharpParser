# Parallel Single-Ended (PSE) 300B Power Amp: Twice the Current, Twice the Power (Easy Tube Circuits)

[All Easy Tube Circuits](../index.md#easy-tube-amp-and-preamp-circuits) · [Previous: Paraphase Phase Splitter ←](tube-topology-paraphase.md) · [Back to Cathode Follower →](tube-topology-cathode-follower.md)

> **One idea:** Love the pure Class A sound of a single-ended `300B` triode, but need more than `3 W`? Wire **two identical `300B` triodes in parallel** and **cut the output-transformer primary impedance in half** (`3.5 kΩ → 1.75 kΩ`). You get **exact `2×` current**, **exact `2×` speaker watts (`5.91 W`)**, and the **exact same `3.63%` single-ended harmonic signature** — with no phase splitter needed!

![Schematic of a Parallel Single-Ended (PSE) 300B parafeed power amplifier with two 300B triodes sharing grid drive and anode choke into a 1.75 kOhm output transformer driving an 8 Ohm speaker.](../figures/tube-topology-parallel-single-ended-diagram.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **A single `300B` in Class A at `+300 V` delivers about `3 W` into an `8 Ω` speaker.** That is plenty for ultra-sensitive horns, but a bit quiet for ordinary living-room loudspeakers.
2. **Parallel Single-Ended (PSE) puts two `300B` tubes side-by-side sharing the same grid signal and plate bus.** Both tubes pull current together in the exact same phase — unlike push-pull, there is no phase splitter and no crossover switching!
3. **Two tubes in parallel double the current (`63.9 mA → 127.8 mA`) at the exact same voltage.** Every volt on the grid now moves twice as many milliamps of plate current!
4. **To keep each tube on its exact favorite `3.5 kΩ` load line, you must halve the shared primary impedance to `1.75 kΩ`.** With half the impedance and twice the current, plate voltage swings the exact same volts — while delivering **double the watts (`2.96 W → 5.91 W`)** to the `8 Ω` speaker!
5. **Distortion stays completely unchanged (`3.63%` THD).** Because each `300B` still sees the exact same `+300 V` idle voltage, `63.9 mA` current, `19.1 W` plate heat, and `3.5 kΩ` effective load, the warm single-ended `H2` voice is preserved untouched!
6. **The power supply and iron must double their current capacity.** Your `B+` supply, anode choke, and filament windings must all handle `2×` the current and `2×` the heat!

---

<details>
<summary><strong>Plain-English word decoder (click to expand)</strong></summary>

| Word | Plain-English meaning | Why it matters here |
| --- | --- | --- |
| **Single-ended (SE)** | One output tube (or parallel tubes acting as one) carrying the entire audio wave in pure Class A. | Simple signal path, zero crossover notch, rich even-harmonic (`H2`) character. |
| **Parallel Single-Ended (PSE)** | Two or more identical output tubes wired in parallel (grids tied, plates tied, cathodes tied). | Multiplies output power (`2×`, `3×`) while preserving pure Class A single-ended sound. |
| **Halved primary load (`Z_p / 2`)** | Changing the output transformer primary impedance from `3.5 kΩ` down to `1.75 kΩ`. | Two tubes pulling together into `1.75 kΩ` means each individual tube still sees `3.5 kΩ`! |
| **Turns ratio (`n`)** | Primary turns ÷ secondary turns (`√(Z_p / 8 Ω)`). | Drops from `20.92:1` (for `3.5 kΩ`) to `14.79:1` (for `1.75 kΩ`) — a factor of `√2`! |
| **Parafeed output stage** | Anode choke `LCH` carries DC plate current; `CBLK` couples pure AC into the output transformer `LPRI/LSEC`. | Keeps `128 mA` of DC out of the output transformer core (and keeps SPICE `.TRAN` free of `t = 0+` flux transients!). |
| **Plate dissipation (`P_d = V_p × I_p`)** | Steady heat wasted on each tube's metal plate (`299.4 V × 63.9 mA = 19.1 W` per `300B`). | Safely under the `300B`'s `40 W` max rating (`48%` of `P_max`)! |

</details>

---

## Visual Summary: How to Read the Schematic and Plot

- **Schematic (`tube-topology-parallel-single-ended-diagram.svg`):** Left orange `300B #1` and right teal `300B #2` share the same grid drive (`−60 V` DC bias + `45 V` peak `1 kHz` sine) and join their plates together (`127.8 mA DC` total) under a `25 H` parafeed anode choke. `C_blk` (`100 µF`) feeds pure AC into the `1.75 kΩ : 8 Ω` output transformer!
- **SPICE Plot (`tube-topology-parallel-single-ended-plot.svg`):** Three side-by-side bar panels prove the PSE scaling law from live `.OP`, `.TRAN`, and `.FOUR` simulations: Idle current doubles (`63.9 → 127.8 mA`), Speaker power doubles (`2.96 → 5.91 W`), and THD stays dead-identical (`3.63% → 3.63%`)!

![Three-panel SPICE bar chart comparing 1x 300B vs 2x parallel 300B: idle current doubles from 63.9 to 127.8 mA, speaker power doubles from 2.96 to 5.91 W, and THD stays identical at 3.63%.](../figures/tube-topology-parallel-single-ended-plot.svg)

---

## 1. The Simple Math Behind `2×` Tubes = `2×` Power

Suppose one `300B` swings `ΔI` amps into a primary load `Z_p = 3.5 kΩ`, producing plate voltage swing `ΔV = ΔI × Z_p` and AC power:

```text
P_1 = (ΔV × ΔI) / 2
```

Now wire a second identical `300B` in parallel and halve the transformer primary impedance to `Z_p/2 = 1.75 kΩ`:

```text
Total current swing:   ΔI_total = 2 × ΔI
Plate voltage swing:   ΔV_total = (2 × ΔI) × (Z_p / 2) = ΔI × Z_p = ΔV   (UNCHANGED!)
Total output power:    P_2 = (ΔV × 2 × ΔI) / 2 = 2 × P_1                 (EXACTLY 2×!)
Speaker RMS voltage:   V_spk_2 = √2 × V_spk_1 = 1.414 × 4.862 V = 6.876 V!
```

And check the transformer turns ratio for an `8 Ω` speaker:

```text
1× 300B (3.5 kΩ : 8 Ω):    n_1 = √(3500 / 8) = 20.92   →  L_pri / L_sec = 437.5
2× 300B (1.75 kΩ : 8 Ω):   n_2 = √(1750 / 8) = 14.79   →  L_pri / L_sec = 218.75
```

---

## 2. SPICE Check 1: Single-Ended `1× 300B` Parafeed Into `8 Ω`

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

## 3. SPICE Check 2: Parallel Single-Ended `2× 300B` Parafeed Into `8 Ω`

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

### Measured SPICE Comparison (`1×` vs. `2×` Parallel `300B`)

| Metric (`B+ = 300 V`, `V_g = −60 V`, `45 Vpk` @ `1 kHz`) | `1× 300B` (`3.5 kΩ`) | `2× Parallel 300B` (`1.75 kΩ`) | Scaling Ratio |
| --- | ---: | ---: | ---: |
| Total DC B+ current (`-I(VB)`) | `63.9 mA` | **`127.8 mA`** | **2.00×** |
| Plate voltage (`V(p)`) | `299.4 V` | **`299.4 V`** | 1.00× |
| Plate dissipation per tube | `19.1 W` (`48%` SOA) | **`19.1 W`** (`48%` SOA) | 1.00× |
| Speaker RMS voltage (`vspk_rms`) | `4.862 V` | **`6.876 V`** | **1.414× (`√2`)** |
| Output power (`V_rms² / 8 Ω`) | `2.96 W` | **`5.91 W`** | **2.00×** |
| Distortion (`.FOUR 1k` THD) | `3.63%` | **`3.63%`** | **1.00× (unchanged!)** |

**What if you keep the old `3.5 kΩ` transformer with `2× 300B`?** Try it in SPICE! You do *not* get `2×` power — each tube sees `7.0 kΩ` instead of `3.5 kΩ`, reducing distortion slightly while delivering much less than `5.9 W`! Halving the primary impedance is the key to unlocking full `2×` power.

---

## 4. Practical Hardware Notes for Real Parallel Tubes

- **Grid stopper resistors (`1 kΩ – 2.2 kΩ`):** In real hardware, put a separate small resistor directly on *each* `300B`'s grid pin (rather than tying two grids bare together) to prevent VHF parasitic oscillation between the twin tubes.
- **Tube matching / individual cathode bias:** Give each `300B` its own cathode resistor (or match the pair) so one hotter tube doesn't hog current from its partner.
- **Double the heat & iron:** Two `300B`s dissipate `38.2 W` on their plates plus `12.5 W` on their `5 V / 1.2 A` filaments — plan generous ventilation and a `2×` current-rated anode choke and power transformer!

---

## 5. Try It Yourself

1. In Check 2, change `LPRI` back to `43.75 H` (keeping the single-tube `3.5 kΩ` transformer with two tubes). Compare `vspk_rms`, output power, and `.FOUR` THD!
2. Add a third `300B` (`X3 p in 0 300B`), scale `LPRI` to `43.75 / 3 = 14.583 H` (`1.17 kΩ`), and verify that speaker power triples to **`~8.86 W`** while THD stays `3.63%`!
3. Lower `VIN` amplitude from `45` V to `20` V peak in Check 2 to see how single-ended triode THD drops gracefully at gentle listening volume.

## 6. Remember This

- **Parallel Single-Ended (PSE)** wires two identical tubes in parallel and halves the output-transformer primary load (`Z_p / 2`).
- Result: **exact `2×` current (`127.8 mA`)**, **exact `2×` speaker power (`5.91 W`)**, and **identical `3.63%` Class A single-ended THD**.
- No phase splitter is required, and parafeed keeps all `128 mA` of DC current out of the output transformer core.
- Always add individual grid stoppers, balance idle currents, and size the choke and power supply for `2×` current.

## Where to Go Next

- [Power Tubes Junior Guide & Lab](power-tubes-junior-guide.md) — compare `300B`, `EL34`, `6L6GC`, `KT88`, `EL84`, and `6V6GT` side-by-side.
- [Push-Pull & Class AB1 (Lab 2)](tube-push-pull-junior-guide.md) — contrast Parallel Single-Ended against Push-Pull (where `H2` cancels to `0%` and efficiency jumps!).
- [Safe Operating Area & Plate Dissipation (Lab 10)](tube-soa-dissipation-junior-guide.md) — check `V_p × I_p` so your power tubes never red-plate.
