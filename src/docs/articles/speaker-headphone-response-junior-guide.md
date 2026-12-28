# Junior Guide & Lab: Reading Speaker & Headphone Response Plots (Targets, Rooms, `1/8th` Rule & Ringing)

[Open Interactive Response Lab](../interactive/speaker-headphone-response-lab.html) · [← Previous: Speaker Impedance `Z(f)` & Crossovers](speaker-impedance-plots-junior-guide.md) · [Transistor vs. Tube Audio](transistor-vs-tube-audio-junior-guide.md) · [Tube SRPP Headphone OTL (Lab 17)](tube-ultralinear-srpp-junior-guide.md)

**Look up a neutral studio monitor speaker and its frequency response plot is
a straight horizontal line (`0 dB`). Then look up a neutral studio headphone
and its graph has a massive `+10 dB` mountain sticking straight up at `3 kHz`!**

Why isn't a "flat" headphone flat? Why does a `$3,000` speaker still show
wild `±10 dB` bass hills in a living room? Why can a `30 Ω` laptop jack wreck
a `16 Ω` multi-BA IEM while leaving a planar headphone untouched? And what do
**Spinorama**, **Baffle Step**, **`dB/mW` vs. `dB/V`**, and **Waterfall / Step
Response** plots actually tell you?

> **Explore both speakers & headphones live!** Open the offline
> [Speaker & Headphone Response Workbench](../interactive/speaker-headphone-response-lab.html)
> to compare **Harman target curves**, sweep headphone amp **`Z_out`** across
> **Planar, `300 Ω` Dynamic, and `16 Ω` Multi-BA IEMs**, convert **`dB/mW` ↔
> `dB/Vrms`**, move **living-room standing waves**, and watch **high-`Q` cone
> breakup ringing** appear in real time!

---

## 1. Why Flat Speakers Are Horizontal — While Neutral Headphones Peak `+10 dB` at `3 kHz`!

Human hearing evolved listening to sound in open air, **not** with tiny
drivers strapped onto our skulls:

1. **Loudspeakers (Free Air):** Sound travels across the room, reflects off
   the folds of your outer ear (**pinna**), and resonates inside your ear canal
   — which naturally boosts **`2.7–3.5 kHz` by `+10` to `+14 dB`** before
   sound hits your eardrum! Because your ear adds that peak automatically, a
   neutral **loudspeaker** measures **flat (`0 dB`)** on-axis in an anechoic
   chamber (and slopes gently downward `~−0.7 dB/oct` in a reflective room).
2. **Over-Ear Headphones & IEMs (Ear-Coupled):** Headphones cover or bypass
   the outer pinna (and IEMs sit deep inside the ear canal!), removing that
   natural `+10–14 dB` acoustic boost. If a headphone measured "flat" inside a
   measurement coupler (`GRAS 45CA` / `B&K 5128`), vocals would sound dark,
   hollow, and underwater!
3. **Target Curves (`Harman 2018 / 2019` & `Diffuse-Field + Tilt`):** A neutral
   headphone or IEM MUST bake that missing **Pinna Gain (`+10 dB` over-ear,
   `+12–14 dB` IEM around `3 kHz`)** right into its frequency response! When
   reading a headphone graph, always compare the trace to its **Target Curve**,
   never to a flat horizontal ruler!

![Architecture diagram explaining why speakers measure flat on-axis while over-ear headphones and IEMs require a +10 to +14 dB 3 kHz pinna gain peak to match the eardrum's natural response.](../figures/speaker-headphone-ear-target-diagram.svg)

---

## 2. Reading Headphone Plots: Targets, Driver Types, `1/8th` Rule & `dB/mW` vs. `dB/V`

### Three Headphone Driver Technologies & Their `Z(f)` Personalities

| Driver Type | Typical `Z` | `Z(f)` Curve Shape | What a High-`Z_out` Amp (`30 Ω`) Does |
| --- | :---: | --- | --- |
| **Dynamic (`HD600`, `DT770`, `KSC75`)** | `32 – 300 Ω` | Single bass resonance bump (`80–120 Hz`, e.g. `300 → 520 Ω`) | Mild bass warmth (`+0.4` to `+2.5 dB` depending on `Z_hp`!) |
| **Planar Magnetic (`Sundara`, `LCD-2`)** | `16 – 60 Ω` | **Razor-flat pure resistor (`20 Hz – 20 kHz`)!** | **ZERO tonal change (`0.00 dB`!)** — just lowers max volume |
| **Multi-BA IEM (`Campfire`, `Shure`)** | `8 – 30 Ω` | **Wild swings (`10 Ω ↔ 50 Ω`)** from tiny passive crossovers! | **Severe tonal skew (`±4 to ±8 dB`!)** — ruins intended voicing! |

### The Golden `1/8th` Impedance Rule for Headphone Amps

To keep tonal deviation under **`~0.5 dB`** even on resonant dynamic
headphones and tricky multi-BA IEMs, keep the headphone amplifier's output
impedance **`Z_out` at or below one-eighth of the headphone's lowest
impedance**:

```text
Z_out (amp)  ≤  Z_headphone (min) ÷ 8
```

- **`300 Ω` Dynamic (`HD600`):** Happy even on a `30 Ω` tube OTL / `SRPP` jack
  ([Lab 17](tube-ultralinear-srpp-junior-guide.md))!
- **`32 Ω` Dynamic:** Wants `Z_out ≤ 4 Ω`.
- **`12–16 Ω` Multi-BA IEM:** Demands **`Z_out ≤ 1 Ω`** (modern solid-state
  dongles & desktop amps sit at `0.1 – 0.5 Ω`!).

![Two-panel headphone plot showing the Harman over-ear target curve versus raw flat response and open-back roll-off on the left, and frequency-response skew from a 30-ohm amp output impedance across planar, 300-ohm dynamic, and 16-ohm multi-BA IEM loads on the right.](../figures/headphone-target-and-zout-plot.svg)

### Headphone Sensitivity: `dB/mW` vs. `dB/Vrms` (Don't Confuse Them!)

Two headphones can BOTH be rated **`100 dB/mW`** yet behave completely
differently on a phone or amp because one is **`32 Ω`** and the other is
**`300 Ω`**:

```text
dB / Vrms   =   dB / mW  +  10 · log10(1000 / Z_hp)
```

- **`32 Ω` @ `100 dB/mW`:** `+14.95 dB` → **`115.0 dB/Vrms`**! Needs only
  `0.32 Vrms` to hit `105 dB` (**easy on voltage, asks for current**!).
- **`300 Ω` @ `100 dB/mW`:** `+5.23 dB` → **`105.2 dB/Vrms`**! Needs
  `0.98 Vrms` (`3×` higher voltage swing!) for the exact same `105 dB`, while
  drawing a tiny `3.3 mA` (**needs voltage swing, not big current**!).

---

## 3. Reading Speaker Plots Beyond On-Axis: Spinorama, Baffle Step, Room Modes & Ringing!

### 1. On-Axis + Off-Axis (`Spinorama / CEA-2034`)
You never hear ONLY the direct sound shooting straight from a speaker (`0°`
on-axis) — half of what reaches your ears bounced off the side walls, ceiling,
and floor (`30° – 70°` off-axis)!
- **Great speaker:** Both `0°` on-axis and `60°` off-axis slope smoothly with
  no sudden crossover discontinuity (**smooth Directivity Index** → takes EQ
  cleanly and sounds natural anywhere in the room!).
- **Flawed speaker:** Flat at `0°` on-axis, but a huge flare or dip at `45°`
  around the `2.5 kHz` crossover → harsh, fatiguing room reflections that EQ
  cannot cure!

### 2. Baffle Step Loss (`−6 dB` Shelf Below `f_bs ≈ 115 / W_baffle`)
High frequencies bounce forward off the front wooden face (**baffle**) of a
speaker (`2π` half-space). Deep bass wavelengths are wider than the cabinet
(`W ≈ 0.25 m` → `f_bs ≈ 460 Hz`), so they wrap around the box into full `4π`
space — **losing `6 dB` of forward bass level!** Speaker designers fix this
with a simple **Baffle-Step Compensation (`R_bsc || L_bsc`)** shelf in the
crossover (or by placing bookshelf speakers close to the front wall).

### 3. Living-Room Standing Waves (`Schroeder Frequency ≈ 200–300 Hz`)
Between two parallel walls `L` meters apart, sound bounces back and forth and
builds standing waves at **`f_n = n · c / (2 · L)`** (where `c = 343 m/s`, so
a `4.3 m` room rings loudly at `40 Hz`, `80 Hz`, `120 Hz`!). Below `~250 Hz`,
the room itself carves **`±10 to ±15 dB` peaks and nulls** into EVERY speaker:
- **EQ Golden Rule:** Always **cut narrow room bass peaks** with Parametric EQ
  (PEQ) for instant clean tightness — **NEVER boost a deep `−12 dB` acoustic
  cancellation null!** A null is phase cancellation from a wall reflection;
  boosting it `+12 dB` asks your amp for **`16×` power** just to cancel itself
  out harder! Move the speaker or listening chair instead.

### 4. Time-Domain Plots: Step Response & Waterfall (`CSD`)
A frequency-response graph hides **how long a resonance keeps ringing** after
the drumstick stops!
- **Step Response:** Applies a sudden DC step. A well-damped driver (`Q ≈ 0.7`)
  rises crisply and settles cleanly; a high-`Q` metal-cone breakup mode
  (`Q = 6` at `4 kHz`) overshoots by **`> 70%`** and rings with an audible
  metallic tail (showing up as a long ridge sticking out toward you on a 3D
  **Waterfall / Cumulative Spectral Decay** plot!).

![Two-panel speaker response plot showing anechoic on-axis, 60-degree off-axis, and living-room standing-wave bass modes on the left, and well-damped versus high-Q cone breakup ringing step response on the right.](../figures/speaker-room-spinorama-csd-plot.svg)

---

## 4. Guided Exercises in the Interactive Response Workbench

Open [speaker-headphone-response-lab.html](../interactive/speaker-headphone-response-lab.html)
and click through all five guided stories:

1. **Why Neutral Headphones Peak at `3 kHz` (`Story 1`):** Compare the
   **Harman Over-Ear Target (`+10.5 dB` @ `3 kHz`)** against a raw flat curve
   and classic open-back sub-bass roll-off!
2. **The `1/8th` Rule Live (`Story 2`):** Select the **`16 Ω` Multi-BA IEM**
   and slide Amp `Z_out` from `0.2 Ω` up to `30 Ω` — watch the treble shelf
   explode by **`+5 dB`**! Then switch to **`32 Ω` Planar** and watch the
   response stay **dead-flat `0.00 dB`** at any `Z_out`!
3. **`32 Ω` vs. `300 Ω` Sensitivity (`Story 3`):** Compare required voltage
   (`Vrms`) and current (`mA`) for `105 dB` SPL at identical `100 dB/mW`!
4. **Living-Room Modes & Baffle Step (`Story 4`):** Switch to Tab 2 and drag
   **Room Length (`3–7 m`)** to watch bass peaks & nulls shift across
   `30–180 Hz`, then toggle **Baffle-Step Compensation**!
5. **Damped vs. Ringing Cone Breakup (`Story 5`):** Sweep **Breakup `Q`** from
   `0.7` up to `8.0` and watch BOTH the `+18 dB` SPL spike AND the long
   ringing tail on the Step Response plot!

---

## 5. Run All Three Acoustic-Electrical Circuits in SPICE & C#

Every netlist below uses **pure standard SPICE** (core `SpiceSharp-Parser`)
and is verified automatically in the repository test suite.

### A. Headphone `1/8th` Rule Test: `Z_out = 0.5 Ω` vs. `30 Ω` on Planar, `300 Ω` Dynamic & `16 Ω` Multi-BA IEM (`.AC`)

Drives three headphone models from BOTH a modern `0.5 Ω` solid-state amp and a
high-impedance `30 Ω` jack, measuring the exact tonal tilt between `400 Hz`
and `5 kHz` (`100 Hz` for the `300 Ω` dynamic):

```spice
Headphone Output Impedance (1/8th Rule): Planar vs 300-Ohm Dynamic vs 16-Ohm Multi-BA IEM
VIN src 0 DC 0 AC 1

* --- 1. 32-Ohm Planar Magnetic driven by 30 Ohm jack (flat resistor -> 0.00 dB skew!) ---
RZ_PL src hp_planar 30
RPL   hp_planar 0 32

* --- 2. 300-Ohm Dynamic (HD600-style, 100 Hz resonance peak) driven by 30 Ohm jack ---
RZ_DY src hp_dyn 30
RDY_E hp_dyn n_dy 300
RDY_M n_dy 0 220
LDY_M n_dy 0 0.65
CDY_M n_dy 0 3.9u

* --- 3. 16-Ohm Multi-BA IEM driven by 0.5 Ohm solid-state amp (clean!) ---
RZ_IEM_LO src iem_clean 0.5
RBA1_L iem_clean b1l 12
LBA1_L b1l 0 1.4m
RBA2_L iem_clean b2l 48
CBA2_L b2l 0 2.2u

* --- 4. Same 16-Ohm Multi-BA IEM driven by 30 Ohm jack (warped by > +4.5 dB!) ---
RZ_IEM_HI src iem_warped 30
RBA1_H iem_warped b1h 12
LBA1_H b1h 0 1.4m
RBA2_H iem_warped b2h 48
CBA2_H b2h 0 2.2u

.AC DEC 40 20 20k
.MEAS AC planar_400  FIND VM(hp_planar)  AT=400
.MEAS AC planar_5k   FIND VM(hp_planar)  AT=5k
.MEAS AC dyn_400     FIND VM(hp_dyn)     AT=400
.MEAS AC dyn_100     FIND VM(hp_dyn)     AT=100
.MEAS AC iem_lo_400  FIND VM(iem_clean)  AT=400
.MEAS AC iem_lo_5k   FIND VM(iem_clean)  AT=5k
.MEAS AC iem_hi_400  FIND VM(iem_warped) AT=400
.MEAS AC iem_hi_5k   FIND VM(iem_warped) AT=5k
.END
```

Compare the exact simulated tonal skew (`20·log10(V_5k / V_400)`):
- **`32 Ω` Planar on `30 Ω` jack:** **`+0.00 dB`** (completely immune!).
- **`300 Ω` Dynamic on `30 Ω` jack (`DF = 10`):** only **`+0.20 dB`** at `100 Hz` (satisfies the `1/8th` rule!).
- **`16 Ω` Multi-BA IEM on `0.5 Ω` solid-state amp:** **`+0.23 dB`** (transparent!).
- **`16 Ω` Multi-BA IEM on `30 Ω` jack:** **`+5.45 dB`** (severe tonal skew — violating the `1/8th` rule!).

### B. Speaker Passive Baffle-Step Compensation (`R_bsc || L_bsc` Restoring the `−6 dB` Shelf — `.AC`)

Places a passive **`6.8 Ω || 2.2 mH`** baffle-step shelf network in series
with an `8 Ω` woofer — passing deep bass (`< 200 Hz`) at full strength while
attenuating midrange/treble (`> 1 kHz`) by **`~−5.3 dB`** to match the speaker
box's `−6 dB` wrap-around step!

```spice
Passive Speaker Baffle-Step Compensation Network (6.8 Ohm || 2.2 mH into 8 Ohm Woofer)
VAMP amp_in 0 DC 0 AC 1
* At low bass, L_BSC shorts around R_BSC (0 dB loss); above f_bs (~500 Hz), R_BSC drops mids ~5.3 dB!
R_BSC amp_in woof 6.8
L_BSC amp_in woof 2.2m
RWOOF woof 0 8

.AC DEC 40 20 20k
.MEAS AC bsc_100hz FIND VM(woof) AT=100
.MEAS AC bsc_500hz FIND VM(woof) AT=500
.MEAS AC bsc_4k    FIND VM(woof) AT=4k
.END
```

Notice the exact shelf: `100 Hz` passes at **`0.955 V`**, while `4 kHz`
settles smoothly at **`0.543 V`** (**`−4.90 dB`** shelf) — restoring full,
rich warmth to compact bookshelf speakers standing away from the wall!

### C. Time-Domain Step Response: Well-Damped Driver (`Q = 0.7`) vs. High-`Q` Metal-Cone Breakup Ringing (`Q = 6`, `.TRAN`)

Applies a `1 V` step into two `4 kHz` acoustic-analog 2nd-order RLC driver
models — `out_damped` (`Q ≈ 0.71`) vs. `out_ring` (`Q ≈ 6.0` breakup
resonance) — measuring peak overshoot:

```spice
Speaker Step Response: Well-Damped Driver (Q=0.7) vs Metal-Cone Breakup Ringing (Q=6 @ 4 kHz)
VSTEP in 0 PULSE(0 1 0.05m 1u 1u 5m 10m)

* --- 1. Well-Damped Driver (f0 = 4 kHz, Q = 0.71 -> clean crisp step!) ---
L_DAMP in n_d 1m
R_DAMP n_d out_damped 35.5
C_DAMP out_damped 0 1.58u

* --- 2. High-Q Breakup Resonance (f0 = 4 kHz, Q = 6.0 -> huge +77% overshoot & ringing tail!) ---
L_RING in n_r 1m
R_RING n_r out_ring 4.19
C_RING out_ring 0 1.58u

.TRAN 2u 2m 0 2u
.MEAS TRAN peak_damped MAX V(out_damped) FROM=0.05m TO=1m
.MEAS TRAN peak_ring   MAX V(out_ring)   FROM=0.05m TO=1m
.END
```

Check the peak step response: the damped driver peaks gently at **`1.04 V`**
(`+4%` clean Butterworth step) and stops dead, while the `Q = 6` breakup cone
shoots up to **`1.77 V` (`+77%` overshoot!)** and rings visibly for over a full
millisecond!

### C# Quickstart: Measure Headphone `1/8th` Rule Tonal Skew in 20 Lines

```csharp
using System;
using System.Linq;
using SpiceSharpParser;

const string netlist = """
    IEM Output Impedance Skew Check
    VIN src 0 DC 0 AC 1
    RZ_LO src iem_lo 0.5
    R1L iem_lo b1l 12
    L1L b1l 0 1.4m
    R2L iem_lo b2l 48
    C2L b2l 0 2.2u
    RZ_HI src iem_hi 30
    R1H iem_hi b1h 12
    L1H b1h 0 1.4m
    R2H iem_hi b2h 48
    C2H b2h 0 2.2u
    .AC DEC 40 20 20k
    .MEAS AC lo_400 FIND VM(iem_lo) AT=400
    .MEAS AC lo_5k  FIND VM(iem_lo) AT=5k
    .MEAS AC hi_400 FIND VM(iem_hi) AT=400
    .MEAS AC hi_5k  FIND VM(iem_hi) AT=5k
    .END
    """;

var result = SpiceCompiler.CompileText(netlist);
foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

double skewLo = 20.0 * Math.Log10(result.Model.Measurements["lo_5k"].Single().Value / result.Model.Measurements["lo_400"].Single().Value);
double skewHi = 20.0 * Math.Log10(result.Model.Measurements["hi_5k"].Single().Value / result.Model.Measurements["hi_400"].Single().Value);
Console.WriteLine($"Multi-BA IEM 400 Hz -> 5 kHz Skew: 0.5 Ω amp = {skewLo:+0.00} dB | 30 Ω amp = {skewHi:+0.00} dB");
```

---

## 6. Quick Junior FAQ

- **Why do my headphones sound totally different when I wear glasses?**
  Even a tiny `1 mm` gap under the earpad breaks the acoustic air seal of a
  closed-back (or planar) headphone — acting like an accidental high-pass vent
  that drops sub-bass (`20–80 Hz`) by **`5 to 12 dB`**!
- **Why do speaker review sites show `1/12` or `1/6`-octave smoothing on frequency-response plots?**
  Raw unsmoothed in-room mic sweeps look like jagged grass above `1 kHz` due
  to tiny comb-filtering reflections. **Psychoacoustic (`1/6`-octave)
  smoothing** mimics how human ears average fine ripples — whereas heavy
  `1/1`-octave marketing smoothing hides real resonances and crossover flaws!
- **Why is `5%` THD at `35 Hz` barely noticeable, while `1%` THD at `2 kHz` sounds awful?**
  Human hearing is **far less sensitive to low-frequency harmonics** (thanks to
  equal-loudness Fletcher-Munson curves and auditory masking), AND woofers must
  move `4×` farther every time frequency halves (`excursion ∝ 1/f²`). By
  contrast, `1–4 kHz` sits right at the peak of ear sensitivity where even
  `0.5%` odd distortion stands out immediately!
- **Can I use Parametric EQ (PEQ) to fix ANY speaker or headphone plot?**
  - **Headphones:** **Yes** (almost entirely minimum-phase!) — PEQ works magic
    matching headphones to your preferred target curve, *except* narrow high-Q
    ear-cup cancellation dips above `7 kHz`.
  - **Speakers:** Cut **room bass peaks** below `250 Hz` cleanly, and fix broad
    tonal tilts ONLY if the speaker has **smooth off-axis directivity**; never
    boost deep room nulls!
