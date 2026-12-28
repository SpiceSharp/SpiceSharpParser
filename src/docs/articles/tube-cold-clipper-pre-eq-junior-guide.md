# Lab 18 Guide: Cold-Clippers (`SLO 39 kΩ`), Cascaded High-Gain & Pre-EQ vs. Post-EQ (`Dumble` Snubbers)

[Open Interactive Lab 18](../interactive/tube-cold-clipper-pre-eq-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 17: Ultra-Linear & SRPP](tube-ultralinear-srpp-junior-guide.md) · [Lab 19: Output & Power Transformers →](tube-output-power-transformer-junior-guide.md)

**Why do two guitar amplifiers built from the exact same `ECC83` (`12AX7`) dual-triode tubes sound like completely different instruments?**
- A **Soldano SLO-100 / 5150** screams with razor-tight, singing high-gain metal sustain without turning into muddy mush.
- A **Dumble Overdrive Special** glides with creamy, violin-like vocal midrange sustain and almost zero harsh high-frequency fizz.

Neither amp uses exotic secret tubes! Both unlock those iconic tones using **three deceptively simple circuit tricks** you can hear live in `TubeAudioStudio` (and simulate right here in SPICE):
1. The **`39 kΩ` unbypassed "Cold-Clipper" cathode resistor** (Stage 3 of `HighGainSloMetal`).
2. **Pre-Distortion EQ (`Dumble` / `Mesa`) vs. Post-Distortion EQ (`SLO` / `Marshall`)**.
3. **Snubber capacitors (`CSNUB`)** — and why a tiny **`22 pF` Plate-to-Grid Miller cap** cuts `5×` lower than a giant **`330 pF` Plate-to-Cathode cap**!

> **Sweep `RK3` and audition the voicing live!** Open the offline
> [Lab 18 Interactive Playground](../interactive/tube-cold-clipper-pre-eq-lab.html)
> to slide `RK3` from `1.5 kΩ → 39 kΩ`, flip EQ before/after clipping, compare
> Plate-to-Grid vs. Plate-to-Cathode snubbers, and play the built-in WebAudio guitar synth!

---

## 1. The `39 kΩ` "Cold-Clipper" Trick (`SLO-100` Stage 3)

In [Lab 1](tube-self-bias-junior-guide.md), you learned that a standard `ECC83` stage uses **`RK = 1.5 kΩ`** (`B+ = 300 V`, `RP = 100 kΩ`), which centers the plate right in the middle of its swing (`Vp ≈ 185 V`, `Vgk ≈ −1.45 V`, `Ip ≈ 1.15 mA`).

Now imagine replacing `RK3 = 1.5 kΩ` with a huge **unbypassed `RK3 = 39 kΩ`** resistor — `26×` larger!
- Even a tiny `0.08 mA` trickle of plate current lifts Cathode `K3` all the way to **`+3.1 V`**, pushing `Vgk` down to **`−3.1 V`** (right next to the `ECC83` cutoff cliff!).
- Because almost zero idle current flows through `RP3 = 100 kΩ`, the resting plate voltage **`V(p3)` climbs all the way up to `~292 V`** — just `8 V` below the `300 V` power rail!

What happens when Stage 2 slams a big **`±6 Vpk`** distorted wave into Stage 3?
- **Negative input half-wave:** Immediately slams Stage 3 into hard cutoff — the plate clips dead flat against the **`300 V` rail**!
- **Positive input half-wave:** Turns Stage 3 sharply back ON, punching the plate voltage dramatically downward into crunch while the `68 kΩ` grid stopper smoothly rounds the bottom!

That extreme **asymmetry** injects rich **even-order 2nd harmonics (`H2`)** alongside tight odd crunch, while the huge unbypassed `39 kΩ` cathode resistor prevents Stage 3 from overflowing into mushy blocking mud!

| Stage 3 Cathode `RK3` | Idle `Vgk` | Idle Plate `Vp` | Idle Current `Ip` | Clipping Character |
| --- | :---: | :---: | :---: | --- |
| **`1.5 kΩ`** *(Standard Hot)* | `−1.45 V` | `~185 V` | `~1.15 mA` | Centered, hotter symmetrical crunch |
| **`10 kΩ`** *(Warm Crunch)* | `−2.25 V` | `~277 V` | `~0.23 mA` | Mild asymmetry, warm tweed/rock compression |
| **`39 kΩ`** *(SLO Cold-Clipper)* | **`−3.10 V`** | **`~292 V`** | **`~0.08 mA`** | **Hard `300 V` cutoff shelf + tight `H2`-rich metal sustain!** |

![Lab 18 plot contrasting the asymmetric SLO 39 kOhm cold-clipper plate waveform against a 1.5 kOhm hot stage on the left, and comparing Plate-to-Cathode versus Plate-to-Grid Miller snubber frequency response on the right.](../figures/tube-lab-cold-clipper-pre-eq-plot.svg)

![Lab 18 schematic showing a 2.2 nF pre-EQ cap, 39 kOhm unbypassed SLO cold-clipper cathode, and Dumble plate-to-grid Miller snubber capacitor.](../figures/tube-lab-cold-clipper-pre-eq-diagram.svg)

---

## 2. Pre-EQ vs. Post-EQ: Why Knob Order Changes *Feel*, Not Just Tone!

A linear equalizer before a linear amplifier sounds identical to an equalizer after it. **The moment a vacuum tube clips, that rule breaks completely!**

- **Post-EQ (`SLO-100`, `Marshall`, `12BH7A` Cathode Follower → FMV Tone Stack):**
  - All frequencies clip *first*, generating a dense wall of harmonics; then the Bass / Mid / Treble knobs sculpt the finished roar.
  - Turning down **Mid** scoops the final output cleanly without changing how much gain the tubes receive — ideal for tight, percussive rock & metal riffs.
- **Pre-EQ (`Dumble Overdrive Special`, `Mesa Mark`):**
  - The Tone Stack sits *before* the Overdrive stage (`X1 → Pre-EQ → Gain → X2`).
  - Boosting **Mid** pushes vocal `600–1200 Hz` notes harder into saturation *before* low strings can muddy the tube, while cutting **Bass** keeps low palm-mutes crisp instead of flubby ("the bass knob becomes a tightness control"!).

---

## 3. Dumble Snubber Caps: Plate-to-Cathode vs. Plate-to-Grid Miller Multiplication

Cascading two or three clipping stages creates tons of upper harmonics above **`5 kHz`** ("bee-hive fizz"). Boutique builders tame that fizz with a tiny **snubber capacitor `CSNUB`** across the overdrive triode — and *where* you solder its second leg makes a **`59×` difference**:

1. **Plate-to-Cathode (`P–K`, e.g., `330 pF`):** Sees only the plate's AC output resistance (`r_p || R_P ≈ 38 kΩ`). No Miller multiplication, so `f_c = 1 / (2π · 38 kΩ · 330 pF) ≈ 12.7 kHz` — subtle top-end polish.
2. **Plate-to-Grid (`P–G`, e.g., `22 pF` or `TubeAudioStudio`'s `180 pF` `CSNUB`):** Because the plate swings **`−58×` inverted** relative to the grid, **Miller's Theorem** multiplies the capacitor by `(1 + |Av|) ≈ 59×`!
   - A tiny **`22 pF`** Plate-to-Grid cap acts like **`1.30 nF`** at the grid (`f_c ≈ 2.5 kHz` with `45 kΩ` drive) — **`15×` smaller physically, yet `5×` lower in cutoff frequency than `330 pF` Plate-to-Cathode!**
   - A larger **`180 pF`** Plate-to-Grid cap (as in `DumbleOverdriveSpecial`) acts like **`~10.7 nF`**, creating a silky `-6 dB/oct` vocal slope that melts upper fuzz into smooth violin sustain!

---

## 4. Guided Exercises in Interactive Lab 18

Open [tube-cold-clipper-pre-eq-lab.html](../interactive/tube-cold-clipper-pre-eq-lab.html) and try:

1. **Watch the `300 V` cutoff shelf appear:** Click **Story 1 (`1.5 kΩ`)**, then slowly drag **Stage 3 Cathode `RK3`** up to `39 kΩ`. Watch the resting dashed bias line climb from `~185 V` to `292 V` as the top half flattens against the `300 V` rail and `H2 / H3` jumps!
2. **Flip Pre-EQ vs. Post-EQ:** Click **Story 3 (`Dumble Pre-EQ`)** and sweep **Tone Mid / Bass Voicing** from `−10 dB` to `+10 dB`. Notice in Pre-EQ mode it changes *how deeply* the tube clips; in Post-EQ mode the tube's waveform stays frozen while only the output harmonic tilt moves!
3. **See Miller's `59×` multiplier in action:** Click **Story 4 (`330 pF` Plate-to-Cathode)** — cutoff sits up at `12.7 kHz`. Now switch wiring to **Plate-to-Grid** and pull `CSNUB` down to **`22 pF`**: cutoff plunges all the way down to **`2.5 kHz`**!

---

## 5. Run Both Circuits in SPICE & C#

### A. Compare `RK3 = 1.5 kΩ` Hot Stage vs. `RK3 = 39 kΩ` SLO Cold-Clipper (`.STEP`)

```spice
SLO Stage 3 Cold-Clipper Bias Shift (1.5 kOhm vs 39 kOhm)
.INCLUDE "standard-analog.lib"
.PARAM rk3=39k
VB b 0 300
RP3 b p3 100k
RG3 g3 0 470k
RK3 k3 0 {rk3}
X3 p3 g3 k3 ECC83
.STEP PARAM rk3 LIST 1.5k 39k
.OP
.MEAS OP v_plate_dc FIND V(p3) AT=0
.MEAS OP v_cath_dc  FIND V(k3) AT=0
.END
```

Notice how `v_plate_dc` climbs from **`~185 V` (`1.5 kΩ`)** straight up to **`~292 V` (`39 kΩ`)**, while `v_cath_dc` climbs from **`~1.15 V`** to **`~3.08 V`** — parking `Vgk = −3.08 V` right on the edge of cutoff!

### B. Measure `22 pF` Plate-to-Grid Miller Snubber vs. `0.1 pF` Unsnubbed (`.AC`)

```spice
Dumble Stage 2 Plate-to-Grid Miller Snubber Attenuation at 10 kHz
.INCLUDE "standard-analog.lib"
.PARAM csnub=22p
VB b 0 290
VIN in 0 DC 0 AC 1
RDRV in g2 45k
RG2 g2 0 470k
RP2 b p2 100k
CSNUB p2 g2 {csnub}
RK2 k2 0 1.5k
CK2 k2 0 5u
X2 p2 g2 k2 ECC83
.STEP PARAM csnub LIST 0.1p 22p 180p
.AC DEC 10 100 20k
.MEAS AC gain_1k  FIND VM(p2) AT=1k
.MEAS AC gain_10k FIND VM(p2) AT=10k
.END
```

At `10 kHz`, adding just **`22 pF`** across `p2 → g2` slashes Stage 2 treble gain by more than **`10 dB`**, and **`180 pF`** attenuates `10 kHz` fizz by over **`25 dB`**!

### C# Quickstart: Verify SLO `39 kΩ` Cold-Clipper Bias Shift in C#

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
foreach (double rk in new[] { 1_500.0, 39_000.0 })
{
    var ckt = new Circuit(
        new VoltageSource("VB", "b", "0", 300.0),
        new Resistor("RP3", "b", "p3", 100_000.0),
        new Resistor("RG3", "g3", "0", 470_000.0),
        new Resistor("RK3", "k3", "0", rk));
    analog.AddEcc83(ckt, "X3", "p3", "g3", "k3");

    var op = new OP("op");
    var vp = new RealVoltageExport(op, "p3");
    var vk = new RealVoltageExport(op, "k3");
    foreach (int _ in op.Run(ckt)) { }
    Console.WriteLine($"RK3={rk / 1000:F1}k -> V(p3)={vp.Value:F1} V, Vgk={-vk.Value:F2} V");
}
```

---

## 6. Beginner FAQ

- **Why is `CK1` / `CK2` only `1 µF` in the SLO metal preamp instead of `22 µF`?**
  A `1 µF` cathode bypass cap across `1.5 kΩ` creates a gentle bass shelf starting around `~106 Hz` (remember [Lab 1](tube-self-bias-junior-guide.md)!). Trimming sub-bass *before* Stage 3 keeps low palm-muted E/B strings tight and articulate instead of turning into farting intermodulation mud!
- **Does a `180 pF` Plate-to-Grid snubber stay dark even when you play loudly?**
  Surprisingly, no! Miller multiplication equals `(1 + |Av|) · C_snub`. During quiet notes (`|Av| ≈ 58`), the snubber rolls off deeply; during hard clipped peaks, tube gain drops (`|Av| → 0`), letting pick-attack harmonics peek right back through dynamically!
