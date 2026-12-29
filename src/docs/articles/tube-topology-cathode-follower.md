# Tube Cathode Follower: Why a Stage With No Gain Makes Your Amp Stronger (Easy Tube Circuits)

[All Easy Tube Circuits](../index.md#easy-tube-amp-and-preamp-circuits) · [19 Junior Tube Labs](tube-circuits-junior-labs.md) · [Next: Direct-Coupled Preamp & Active Loading →](tube-topology-direct-coupled-preamp.md)

> **One idea:** A **cathode follower** takes its output from the **cathode** instead of the plate. It gives **zero voltage boost** (gain is just under `1×`), but it turns a fragile, high-impedance tube signal into a sturdy, low-impedance buffer that drives long cables, tone stacks, and `600 Ω` studio loads without collapsing.

![Side-by-side schematic comparing a self-biased ECC88 cathode follower buffer with an ECC88 common-cathode gain stage.](../figures/tube-topology-cathode-follower-diagram.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **A normal tube stage (common-cathode) makes a voltage big, but weak.** Its plate has a high output impedance (`2.5 kΩ` for an `ECC88`, or `~38 kΩ` for an `ECC83`), so a heavy load pulls its output straight down.
2. **A cathode follower trades voltage gain for current muscle.** By connecting the plate straight to `B+` and taking the output from the cathode, the cathode "follows" every wiggle of the grid with gain just below `1×`.
3. **100% negative feedback is built right into the wiring.** If the load tries to drag the cathode down, the grid-to-cathode gap automatically widens, opening the tube harder to hold the output steady.
4. **Its output impedance drops to roughly `1 / g_m`.** For a lively `ECC88` idling near `10.7 mA`, that is only about `108 Ω` — more than `20×` lower than the same tube wired as a gain stage!
5. **The output stays in phase (`0°`) with the input.** Unlike a common-cathode stage (which flips the wave upside-down), when the grid goes up, the cathode follows up.
6. **In real preamps, the two stages work as a team.** Put a common-cathode stage first to build voltage, then hand that signal to a cathode follower to drive tone stacks, volume pots, or long cables cleanly.

---

<details>
<summary><strong>Plain-English word decoder (click to expand)</strong></summary>

| Word | Plain-English meaning | Why it matters here |
| --- | --- | --- |
| **Cathode follower (CF)** | A tube stage with the plate tied to `B+` and the output taken from the cathode. | Acts as an impedance buffer: high input impedance in, low output impedance out. |
| **Common-cathode (CC)** | The standard voltage-gain stage with a plate resistor `RP` and output taken from the plate. | Makes voltage big (`22.7×` here), but struggles to drive low-resistance loads. |
| **Output impedance (`Z_out`)** | How much the stage's output voltage droops when a load draws current. | Lower `Z_out` means cables, tone stacks, and `600 Ω` inputs barely change the level. |
| **Transconductance (`g_m`)** | How strongly grid voltage steers plate current (`ΔI_p / ΔV_gk`). | Sets the cathode follower's output impedance: `Z_out ≈ 1 / g_m`. |
| **Bootstrapped grid return** | Returning `RG` to the junction between `RK1` and `RK2` instead of ground. | Lets the tube idle at a healthy `~10.7 mA` while keeping a very high AC input impedance! |
| **Non-inverting (`0°`)** | Output moves in the same direction as the input. | Grid rises → cathode rises right behind it. |

</details>

---

## Visual Summary: How to Read the Schematic and Plot

- **Schematic (`tube-topology-cathode-follower-diagram.svg`):** Compare left and right. On the left, `B+` connects directly to the plate, and `Cout` taps the **cathode** (`+109.0 V DC`). `RK1` (`220 Ω`) sets the exact `−2.35 V` grid-to-cathode bias while `RK2` (`10 kΩ`) lets the cathode swing freely. On the right, the exact same `ECC88` at the exact same `10.7 mA` bias puts `RP` (`10 kΩ`) above the plate and takes output from the plate.
- **SPICE Plot (`tube-topology-cathode-follower-plot.svg`):** Both panels sweep the load resistance from an easy `1 MΩ` down to a brutal `600 Ω`. Watch the teal curve on the left stay nearly flat (`0.96 → 0.82`), while the orange curve on the right plunges from `22.7` down to `4.43`!

![Two-panel SPICE plot comparing self-biased ECC88 cathode follower gain against common-cathode gain across 1 MOhm, 10 kOhm, 2 kOhm and 600 Ohm loads.](../figures/tube-topology-cathode-follower-plot.svg)

---

## 1. How the Cathode Follower Works (Zero-Math Story)

Imagine carrying a bucket of water up a ramp (**the Grid**) while a strong helper (**the Tube**) holds a platform (**the Cathode**) underneath you. Whenever you step up `1 V`, the helper immediately lifts the platform `0.96 V` to stay right beneath your feet.

Now suppose someone hangs a heavy `600 Ω` weight on the platform to pull it down. The moment the platform sags even a tiny fraction of a volt, the gap between you and the platform widens — your helper notices instantly and pushes harder with extra current from `B+`!

That instant self-correction is **100% local negative feedback**:

```text
Voltage gain (unloaded):   A_v  ≈  μ / (μ + 1)  ≈  43.8 / 44.8  ≈  0.978  (0.958 with RK2)
Output impedance:          Z_out ≈  r_p / (μ + 1)  ≈  1 / g_m  ≈  108 Ω
Loaded gain into R_load:   A_loaded ≈ A_v × R_load / (R_load + Z_out)
```

Check `R_load = 600 Ω` with `Z_out ≈ 108 Ω`:

```text
600 / (600 + 108) = 0.847   →   0.958 × 0.847 = 0.812×
```

Compare that with the common-cathode stage whose output impedance is `RP || r_p ≈ 2.5 kΩ`:

```text
600 / (600 + 2500) = 0.194   →   22.7 × 0.194 = 4.40×  (−14.2 dB collapse!)
```

### Why `RK1` (`220 Ω`) + `RK2` (`10 kΩ`)?

If you just tied `RG` to `0 V` with `RK = 10 kΩ`, the cathode would climb until the tube nearly pinched off (`0.8 mA`), leaving a sluggish `g_m` and `1.4 kΩ` output impedance! Splitting the cathode resistor into `RK1 = 220 Ω` (bias resistor) and `RK2 = 10 kΩ` (tail resistor) and returning `RG` to their middle node (`+106.6 V`) keeps `V_gk = −2.35 V` at a brisk `10.7 mA`, where the `ECC88` delivers its signature `~108 Ω` output impedance.

---

## 2. SPICE Check 1: Self-Biased ECC88 Cathode Follower Into Four Loads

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

SPICE reports `V(k) = +108.98 V` and `V(g) = +106.63 V`, so `V_gk = −2.35 V` and `I_k = 10.66 mA` across all four load steps.

## 3. SPICE Check 2: Same ECC88 Wired as a Common-Cathode Stage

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

Here `V(p) = +113.37 V` and `V(k) = +2.35 V` — the **exact same `V_gk = −2.35 V` and `10.66 mA` idle current** as the cathode follower, making this an apples-to-apples comparison:

| Load `R_load` | Cathode Follower `gain_1k` | CF drop vs 1 MΩ | Common-Cathode `gain_1k` | CC drop vs 1 MΩ |
| ---: | ---: | ---: | ---: | ---: |
| `1 MΩ` | **0.958×** | 0.0 dB | **22.70×** | 0.0 dB |
| `10 kΩ` | **0.948×** | −0.1 dB | **18.24×** | −1.9 dB |
| `2 kΩ` | **0.911×** | −0.4 dB | **10.16×** | −7.0 dB |
| `600 Ω` | **0.816×** | **−1.4 dB** | **4.43×** | **−14.2 dB** |

**Read the bottom row:** into `600 Ω`, the cathode follower loses just `1.4 dB` while the common-cathode stage loses `14.2 dB`!

---

## 4. Practical Hardware Note: Heater-to-Cathode Voltage (`V_hk`)

In our self-biased cathode follower, the cathode sits at **`+109 V` above ground**, while a grounded heater sits at `0 V`. Always check the tube datasheet's **`V_hk(max)`** rating (typically `100–180 V` for `ECC88`/`ECC83`), and in real hardware elevate the heater reference to `+50…+80 V` DC using a simple voltage divider off `B+` to prevent heater-cathode breakdown and hum.

---

## 5. Try It Yourself

1. Swap `ECC88` for `ECC83` in the cathode follower netlist (adjust `RK1` to `1.5k` and `RK2` to `47k`). How much higher is `ECC83`'s output impedance into `600 Ω`?
2. Change `RK2` in Check 1 from `10k` to `100k` and remove `RK1` (tie `RG` straight to ground `0`). Watch how `I_k` drops and `gain_1k` into `600 Ω` falls because `g_m` shrinks.
3. Measure the cathode follower's exact output impedance from the table: `Z_out = 600 × (0.958 / 0.816 − 1) ≈ 104 Ω`.

## 6. Remember This

- A cathode follower gives **no voltage gain** (`< 1×`) and **does not invert** phase.
- Its superpower is **low output impedance** (`Z_out ≈ 1 / g_m`), plus high input impedance and tiny input capacitance.
- High-`g_m` tubes like `ECC88` (`6DJ8`/`6922`) make far stiffer cathode followers (`~108 Ω`) than high-`μ` tubes like `ECC83` (`~700–1,000 Ω`).
- Always check `V_hk(max)` when the cathode rides high above ground.

## Where to Go Next

- [Direct-Coupled Tube Preamp & Active Loading](tube-topology-direct-coupled-preamp.md) — pair a high-gain `ECC83` stage directly with a cathode follower using zero interstage capacitors.
- [Self-Bias & Cathode Bypass Capacitors (Lab 1)](tube-self-bias-junior-guide.md) — review how `RK` and `CK` set DC bias and AC gain.
- [Analog Audio Signal Chain & Impedance Bridging](analog-audio-signal-chain-levels-junior-guide.md) — why `Z_in ≥ 10 × Z_out` protects tone and level.
