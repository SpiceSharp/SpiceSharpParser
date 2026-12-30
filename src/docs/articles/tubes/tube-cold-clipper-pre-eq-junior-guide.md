# Lab 18 Guide: Cold-Clippers (`SLO 39 kΩ`), Cascaded High-Gain & Pre-EQ vs. Post-EQ (`Dumble` Snubbers)

[Open Interactive Lab 18](../../interactive/tube-cold-clipper-pre-eq-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 17: Ultra-Linear & SRPP](tube-ultralinear-srpp-junior-guide.md) · [Lab 19: Output & Power Transformers →](tube-output-power-transformer-junior-guide.md)

**Why do two guitar amplifiers built from the exact same `ECC83` (`12AX7`) dual-triode tubes sound like completely different instruments?**
- A **Soldano SLO-100 / 5150** screams with razor-tight, singing high-gain metal sustain without turning into muddy mush.
- A **Dumble Overdrive Special** glides with creamy, violin-like vocal midrange sustain and almost zero harsh high-frequency fizz.

Neither amp uses exotic secret tubes! Both unlock those iconic tones using **three deceptively simple circuit tricks** you can hear live in `TubeAudioStudio` (and simulate right here in SPICE):
1. The **`39 kΩ` unbypassed "Cold-Clipper" cathode resistor** (Stage 3 of `HighGainSloMetal`).
2. **Pre-Distortion EQ (`Dumble` / `Mesa`) vs. Post-Distortion EQ (`SLO` / `Marshall`)**.
3. **Snubber capacitors (`CSNUB`)** — and why a tiny **`22 pF` Plate-to-Grid Miller cap** cuts `5×` lower than a giant **`330 pF` Plate-to-Cathode cap**!

> **Sweep `RK3` and audition the voicing live!** Open the offline
> [Lab 18 Interactive Playground](../../interactive/tube-cold-clipper-pre-eq-lab.html)
> to slide `RK3` from `1.5 kΩ → 39 kΩ`, flip EQ before/after clipping, compare
> Plate-to-Grid vs. Plate-to-Cathode snubbers, and play the built-in WebAudio guitar synth!

---

## If You're Still Confused, Start With These Six Sentences

1. **High-gain guitar amps stack several tube stages.** Each stage adds gain;
   the sound comes from *where* each stage is biased and *what frequencies*
   reach it.
2. **A cold clipper uses a large unbypassed cathode resistor (`39 kΩ`).** That
   resistor biases the tube near cutoff, so the stage conducts mostly on
   positive input peaks — producing asymmetric, compressed crunch with less
   overall gain than a hot stage.
3. **A hot stage (`1.5 kΩ` bypassed) sits nearer the center of its curves.**
   It amplifies more evenly and clips more symmetrically; stacking hot stages
   gives smooth sustain and more gain.
4. **Pre-EQ shapes what the clipper sees.** A capacitor before the clipper
   (like the `2.2 nF` pre-EQ) lets high frequencies through while cutting some
   bass; that keeps the distortion tighter and lets treble bite into the
   clipper.
5. **Post-EQ and snubbers smooth what the clipper produced.** A plate-to-grid
   Miller snubber adds local negative feedback at high frequencies (rolling off
   harsh fizz); a plate-to-cathode snubber behaves differently, and where it
   sits changes the frequency response.
6. **The order of EQ and clipping matters.** Pre-EQ changes *which frequencies
   distort*; post-EQ only shapes the spectrum that already exists. That is why
   moving a tone control before versus after a gain stage changes feel, not
   just tone.

### What This Lab Is NOT

- **Not "cold" in temperature.** The tube is electrically biased cold (near
  cutoff), not physically refrigerated; it still glows normally.
- **Not just "more gain."** A cold clipper usually has *less* stage gain than a
  hot bypassed stage but much stronger asymmetric waveform shaping.
- **Not the same as a tone knob.** Pre-EQ is a fixed filter that changes how
  the clipper behaves; the tone stack comes later and only filters output.
- **Not "bigger cathode resistor always sounds better."** Too cold a bias can
  starve the stage, raise noise, and lose sustain; `39 kΩ` is a specific
  high-gain recipe, not a universal rule.
- **Not "pre-EQ and post-EQ are interchangeable."** Once clipping creates
  intermodulation and harmonics, later filtering cannot undo them.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

How can **two famous guitar amps** — a roaring **Soldano SLO-100** heavy-metal
beast and a singing, creamy **Dumble Overdrive Special** — both use the exact
same `$20` `ECC83` (`12AX7`) glass tubes, yet sound and feel worlds apart?

Let's explain all three boutique amp "secrets" using nothing more complicated
than a **playground swing, a soup blender, and a seesaw**!

### Secret 1: The `39 kΩ` Cold-Clipper = Starting a Playground Swing Near the Top Bar!
- Normally, a standard guitar preamp stage (`RK = 1.5 kΩ`) sits politely in the
  **middle** (`Vp ≈ 185 V` out of `300 V`) — like a playground swing hanging
  straight down with equal room to swing forward and backward.
- Mike Soldano did something rebels love: he swapped that `1.5 kΩ` resistor for
  a **gigantic `39 kΩ` resistor (`26×` bigger!)**. That chokes the tube's idle
  current to a tiny whisper (`0.08 mA`), parking the resting plate voltage way
  up at **`292 V`** — just **`8 V`** shy of the `300 V` solid brick ceiling!
- Now slam a distorted guitar chord into that stage: the top half of every wave
  **bonks flat against the `300 V` ceiling almost immediately**, while the
  bottom half plunges freely downward! That wild lopsided shape creates juicy,
  chewy **2nd-harmonic (`H2`) growl** — AND because the giant `39 kΩ` resistor
  acts like a stiff spring underneath the tube, the bass stays razor-tight with
  zero flubby mud!

### Secret 2: Pre-EQ vs. Post-EQ = Seasoning Soup *Before* vs. *After* Blending!
- In a **Marshall / SLO-100 (Post-EQ)**, your guitar signal hits all the
  distorting tubes **first**, and the Bass / Mid / Treble knobs sit at the end
  — like sprinkling salt and pepper onto a finished bowl of soup. Turning Bass
  down only changes the final flavor, not how the soup blended.
- In a **Dumble / Mesa Mark (Pre-EQ)**, the Bass / Mid / Treble knobs sit
  **BEFORE** the overdrive tube — like deciding how much garlic or celery to
  drop into the blender! Cutting Bass *before* distortion stops low guitar
  strings from hogging the tube's headroom (making heavy riffs razor-tight),
  while boosting Mid pushes singing vocal notes deeper into silky violin
  sustain!

### Secret 3: The Miller Snubber Cap = Pushing Backwards on a Seesaw!
- High-gain amps create lots of scratchy "bee-hive" treble fizz above `5 kHz`.
  To smooth it out, you add a tiny treble-draining capacitor (`CSNUB`).
- If you connect a **`330 pF`** cap from **Plate to Cathode**, it just sits
  still like a regular small sponge — trimming fizz gently way up at `12.7 kHz`.
- Now move that second wire to the **Grid** (`Plate → Grid`) and use a tiny
  **`22 pF`** cap (`15×` smaller!). Because an `ECC83` **inverts and amplifies**
  by `−58×`, whenever the Grid nudges `+1 V` up, the Plate dives **`−58 V`
  down** — stretching the tiny capacitor across a **`59 V`** tug-of-war instead
  of `1 V`! That tiny `$0.10` **`22 pF`** cap suddenly acts like a gigantic
  **`1,300 pF` (`1.3 nF`)** cap, smoothly melting harsh fizz starting way down
  at **`2.5 kHz`**!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **Cold-Clipper (`39 kΩ`)** | A tube stage biased intentionally very "cold" (almost turned OFF at idle, `Vgk ≈ −3.1 V`) using a huge `39 kΩ` cathode resistor. | Starting a swing right next to the top bar so it bonks one side instantly. |
| **Unbypassed `RK3`** | A cathode resistor with **NO capacitor** wired in parallel across it — keeping strong local negative feedback that prevents flubby mush. | Leaving stiff shock absorbers connected so the car never bottoms out. |
| **Cutoff Shelf (`300 V`)** | The flat ceiling where the tube turns `100%` OFF (`0 mA`), pinning Plate voltage dead flat at the `300 V` `B+` rail. | Hitting a solid brick ceiling at the top of a jump. |
| **Asymmetric Clipping & `H2`** | Flattening one side of a wave harder than the other — which naturally creates warm, musical **2nd harmonics (`H2`, one octave up)**! | Squashing only the top half of a marshmallow while leaving the bottom round. |
| **Pre-EQ vs. Post-EQ** | Putting the Tone Stack **before** overdrive (`Pre-EQ`: changes *feel* and saturation!) vs. **after** overdrive (`Post-EQ`: sculpts final roar). | Picking ingredients before blending vs. salting the finished bowl. |
| **Snubber Cap (`CSNUB`)** | A tiny picofarad capacitor soldered across a high-gain tube stage to gently roll off harsh "bee-hive" upper treble fizz. | Soft felt pads on piano hammers that tame metallic ping. |
| **`pF` / `nF` / `µF`** | Capacitor sizes: `1,000 pF = 1 nF`, and `1,000 nF = 1 µF`. (`22 pF` is tiny; `22 µF` is `1,000,000×` larger!). | A raindrop (`pF`), a teacup (`nF`), and a bathtub (`µF`). |
| **Miller Effect `(1 + \|Av\|)`** | Connecting a capacitor from an inverting tube's Plate (`−58×` out) to its Grid (`+1×` in) makes it act **`59×` larger** (`1 + 58 = 59`)! | Two kids pulling opposite ends of a bungee cord (`59×` stretch!). |
| **`r_p \|\| R_P`** | Plate resistance `r_p` (`~62 kΩ`) **in parallel** (`\|\|`) with Plate resistor `R_P` (`100 kΩ`) → `(62 × 100) ÷ (62 + 100) ≈ 38 kΩ`. | Two hallways side-by-side making it easier for traffic to flow (`38 kΩ` < either hall alone!). |
| **`−6 dB/oct`** | Gentle 1-pole roll-off slope: every time frequency doubles (one musical octave higher), treble loudness drops by half (`−6 dB`). | A smooth ski slope instead of a harsh cliff. |
| **Blocking Distortion** | Ugly farting/choking sound when huge positive peaks force Grid current to charge up the coupling cap, temporarily shutting the tube dead! | Water flooding a drain faster than it can empty, stalling the flow. |

</details>

---

## Visual Summary: How to Read the Cold-Clipper & Snubber Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Cold-clipper and snubber schematic](../../figures/tube-lab-cold-clipper-pre-eq-diagram.svg) | `2.2 nF` pre-EQ capacitor, `39 kΩ` unbypassed SLO cold-clipper cathode, and a Dumble plate-to-grid Miller snubber | Trace the input through the pre-EQ cap into the cold-clipper grid; then trace the plate-to-grid snubber feedback path around the tube. Notice which components are before and after the nonlinear stage. |
| [Waveform and snubber plot](../../figures/tube-lab-cold-clipper-pre-eq-plot.svg) | Left: `39 kΩ` cold-clipper waveform vs. a `1.5 kΩ` hot stage. Right: plate-to-cathode vs. plate-to-grid Miller snubber frequency response | Left: read time across the bottom and voltage vertically — the cold clipper is visibly lopsided; the hot stage is larger and more symmetric. Right: read log frequency horizontally and dB vertically — the plate-to-grid Miller snubber pulls down treble more strongly. |

**How to read the waveform panel:** a cold-clipper stage only turns on for part
of the positive peak, so one side of the wave is stretched and the other side
is compressed. That asymmetry creates strong `H2` (warm crunch) and lower
sustain than a hot stage. The hot stage keeps both sides conducting longer, so
it clips more symmetrically and gives a bigger, smoother wave. **How to read
the frequency panel:** a snubber is a local feedback capacitor; as frequency
rises, its impedance falls and it feeds more inverted signal back, reducing
high-frequency gain. Plate-to-grid applies feedback around the tube's inverting
gain and tames fizz strongly; plate-to-cathode is milder and behaves like a
different filter.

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

![Lab 18 plot contrasting the asymmetric SLO 39 kOhm cold-clipper plate waveform against a 1.5 kOhm hot stage on the left, and comparing Plate-to-Cathode versus Plate-to-Grid Miller snubber frequency response on the right.](../../figures/tube-lab-cold-clipper-pre-eq-plot.svg)

![Lab 18 schematic showing a 2.2 nF pre-EQ cap, 39 kOhm unbypassed SLO cold-clipper cathode, and Dumble plate-to-grid Miller snubber capacitor.](../../figures/tube-lab-cold-clipper-pre-eq-diagram.svg)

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

> **Everyday Intuition & Worked Example — Why Two Amps Using the *Exact Same* `ECC83` Tubes Feel Totally Different Under Your Fingers:**
> * **The `39 kΩ` Cold-Clipper (`SLO-100` / `5150`) = Leaning Against a Brick Banister:** Normally a tube stands centered (`Vp = 185 V`). Parking it at `Vp = 292 V` (just `8 V` from the `300 V` ceiling!) means every negative wave immediately flattens against the `300 V` banister while the positive wave dives deep — giving **tight, singing metal sustain with rich `H2` harmonic chewiness** and zero muddy bass fart!
> * **Pre-EQ (`Dumble` / `Mesa`) vs. Post-EQ (`Marshall`):** Think of Pre-EQ like **washing and seasoning vegetables *before* blending soup** (cutting `80 Hz` bass before the clipping tube prevents muddy intermodulation!), whereas Post-EQ is **salting the finished bowl**!
> * **Miller Snubber Surprise:** Soldering one tiny `$0.10` **`22 pF`** cap from **Plate to Grid** has the *exact same* fizz-smoothing effect as soldering a giant **`1,300 pF` (`1.3 nF`)** cap from Grid to Ground — because the tube's `−58×` gain stretches `22 pF` by `59×`!

---

## Slow-Motion Freeze-Frame: Follow ONE Guitar Note Pin-by-Pin!

Let's freeze time and trace **one big distorted chord wave (`±6.0 V` peak
arriving from Stage 2)** hitting Stage 3 (`SLO 39 kΩ` cold-clipper, `B+ =
300 V`, `RP3 = 100 kΩ`), and then watch the `22 pF` Miller snubber tame fizz!

### Part A — Pin-by-Pin Inside the `39 kΩ` Cold-Clipper (`SLO` Stage 3)

```text
Frame 1 — SILENCE / IDLE (Grid g3 = 0.0 V):
  • Huge RK3 = 39,000 Ω throttles idle current down to a tiny whisper: Ip = 0.08 mA (0.00008 A).
  • Cathode voltage:  V(k3) = 0.00008 A × 39,000 Ω = +3.12 V  (~+3.1 V).
  • Grid-to-Cathode:  Vgk   = 0.0 V - 3.1 V = -3.1 V  (teetering right on the cutoff cliff!).
  • Drop across RP3:  0.00008 A × 100,000 Ω = 8.0 V.
  • Plate voltage:    V(p3) = 300.0 V - 8.0 V = 292.0 V!  (Only 8.0 V below the 300 V brick ceiling!)

Frame 2 — NEGATIVE WAVE VALLEY (Stage 2 pulls Grid g3 down to -6.0 V):
  • Grid plunges to -6.0 V -> tube slams 100% SHUT! Plate current drops from 0.08 mA to 0.00 mA!
  • Drop across RP3:  0.00000 A × 100,000 Ω = 0.0 V!
  • Plate voltage:    V(p3) = 300.0 V - 0.0 V = 300.0 V!
  • Upward swing = 300.0 - 292.0 = +8.0 V MAX — then it flattens dead horizontal against 300 V!

Frame 3 — POSITIVE WAVE PEAK (Stage 2 pushes Grid g3 up to +6.0 V):
  • Grid rises to +6.0 V -> wakes the sleepy tube right up! Plate current nearly TRIPLES to ~0.22 mA!
  • Watch RK3's automatic anti-mud shock absorber:
      V(k3) = 0.00022 A × 39,000 Ω = +8.58 V!
      Vgk   = +6.0 V - 8.58 V = -2.58 V!  (Still safely negative -> ZERO blocking-distortion mud!)
  • Drop across RP3:  0.00022 A × 100,000 Ω = 22.0 V!
  • Plate voltage:    V(p3) = 300.0 V - 22.0 V = 278.0 V!
  • Downward swing = 278.0 - 292.0 = -14.0 V (nearly 2x deeper than the +8.0 V ceiling — and when
    Stage 2 hits even harder at ±30 V on a screaming power chord, the top STILL stops dead at +8 V
    while the bottom punches down -76 V to ~216 V!)
```

Look at that lopsided wave: **`+8 V` flat brick shelf on top, deep singing
punch on the bottom** — with ZERO grid-blocking fart because the unbypassed
`39 kΩ` resistor lifts `V(k3)` right underneath `V(g3)`!

### Part B — Baby-Step Arithmetic of the `22 pF` Plate-to-Grid Miller Snubber

Why does a tiny `22 pF` cap soldered from Plate (`p2`) to Grid (`g2`) beat a
`15×` bigger `330 pF` cap soldered from Plate (`p2`) to Cathode (`k2`)?

```text
Case 1 — 330 pF from Plate to Cathode (NO Miller multiplication):
  • Plate sees RP2 (100 kΩ) in parallel with tube r_p (~62 kΩ):
      R_out = (100 × 62) ÷ (100 + 62) = 6,200 ÷ 162 = 38.3 kΩ (~38 kΩ).
  • Treble cutoff frequency:
      f_c = 1 ÷ (2 × 3.1416 × 38,000 × 0.000000000330) = 12,692 Hz (~12.7 kHz).
  • Result: Barely touches guitar treble (guitar speakers already stop around 5 kHz!).

Case 2 — Tiny 22 pF from Plate to Grid (59x Miller multiplication!):
  • Stage 2 inverting gain is |Av| ≈ 58.
  • Miller multiplier = 1 + 58 = 59x!
  • Effective capacitance seen at the Grid:
      C_Miller = 22 pF × 59 = 1,298 pF (~1.30 nF)!
  • Driven through RDRV = 45 kΩ, treble cutoff plunges down to:
      f_c ≈ 2.5 kHz!  (5x LOWER cutoff using a part 15x SMALLER!)
```

---

## What If I Change a Part? (3 Concrete Everyday Scenarios & What You Actually Hear)

### Scenario 1 — The Healthy Sweet Spot: `RK3 = 39 kΩ` (SLO Metal) OR `Pre-EQ + 180 pF P–G Snubber` (Dumble Lead)
- **What's happening:** In SLO mode, Stage 3 creates tight asymmetric
  `H2`-rich crunch while `CK1/CK2 = 1 µF` trims excess sub-bass before Stage 3.
  In Dumble mode, Pre-EQ focuses mids while the `P–G` Miller snubber melts
  `> 5 kHz` fizz — yet opens dynamically when you dig into the strings!
- **What you actually hear:** Tight, percussive palm-muted metal chugs that
  never turn muddy (SLO), or lush, creamy, vocal violin-like sustain where
  every note sings cleanly (Dumble)!

### Scenario 2 — Beginner Mistake #1: Adding a Big `22 µF` Bypass Cap Across the `39 kΩ` Cold-Clipper Resistor!
- **What goes wrong:** You remember from Lab 1 that putting `22 µF` across a
  cathode resistor boosts gain, so you solder `22 µF` across `RK3 = 39 kΩ`
  expecting "even MORE metal gain!"
- **What you actually hear:** **Horrible, splatty, farting blocking-distortion
  mush!** Remember Frame 3 above: without a bypass cap, `V(k3)` rose smoothly
  to `+8.58 V` underneath `+6.0 V` input so `Vgk` stayed negative (`−2.58 V`).
  Once you glue `V(k3)` down to `+3.1 V` with a `22 µF` cap, `+6.0 V` input
  slams `Vgk` to **`+2.9 V` positive**, drawing massive grid current that
  charges up the coupling cap and chokes your chord into ugly static sputter!
- **The 1-step fix:** Leave **`RK3 = 39 kΩ` 100% UNBYPASSED** (zero cathode
  capacitor on Stage 3!), just like Mike Soldano's original SLO-100!

### Scenario 3 — Beginner Mistake #2: Putting Too Much Bass Before Clipping (`Pre-EQ Bass = 10`, Huge `22 µF` `CK1/CK2`) OR Soldering `1,000 pF` Plate-to-Grid!
- **What goes wrong (Two classic voicing traps):**
  - *Trap A (Sub-bass overload before clipping):* You crank the **Pre-EQ Bass**
    knob to `10` (or replace `CK1/CK2 = 1 µF` with giant `22 µF` caps) before a
    3-stage high-gain preamp.
    - **What you actually hear:** Low `82 Hz` guitar-string energy swallows the
      entire clipping tube, making every chord sound like a **blurry, farting,
      underwater wool blanket** ("flubby bass intermodulation")!
    - **The 1-step fix:** Trim low bass *before* distortion (`Pre-EQ Bass`
      around `2–4`, or `CK1/CK2 = 1 µF`), and boost bass *after* distortion
      (`Post-EQ` / speaker cabinet resonance) if you want thunderous low end!
  - *Trap B (Oversized Miller snubber):* You solder a `1,000 pF` (`1 nF`) cap
    from Plate to Grid thinking *"I'll kill all the fizz!"*
    - **What you actually hear:** Multiply `1 nF × 59 = 59 nF` at the grid!
      Cutoff crashes to **`~60 Hz`** — your guitar sounds like it is **buried
      inside a closet under three mattresses**!
    - **The 1-step fix:** Keep Plate-to-Grid snubbers tiny — **`22 pF` to
      `180 pF`** (or use `250–500 pF` Plate-to-Cathode for gentle sheen)!

---

## 4. Guided Exercises in Interactive Lab 18

Open [tube-cold-clipper-pre-eq-lab.html](../../interactive/tube-cold-clipper-pre-eq-lab.html) and try:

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

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Netlist A: SLO `39 kΩ` Cold-Clipper) (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `SLO Stage 3 Cold-Clipper...` | **Title line.** Names our bias-shift experiment. |
| **2** | `.INCLUDE "standard-analog.lib"` | **Opens the tube library** so SPICE loads the `ECC83` (`12AX7`) model. |
| **3** | `.PARAM rk3=39k` | **Declares a variable resistor value `rk3`** starting at `39 kΩ`. |
| **4** | `VB b 0 300` | **`+300 V` DC power supply (`B+`)** feeding wire `b`. |
| **5** | `RP3 b p3 100k` | **Plate load resistor (`100 kΩ`)** from `+300 V` down to Plate `p3`. |
| **6** | `RG3 g3 0 470k` | **Grid reference resistor (`470 kΩ`)** holding Grid `g3` politely at `0.0 V` DC. |
| **7** | `RK3 k3 0 {rk3}` | **Unbypassed cathode resistor!** Notice there is **NO capacitor** across `k3` to `0`! Its ohms plug in from `{rk3}`. |
| **8** | `X3 p3 g3 k3 ECC83` | **Stage 3 `ECC83` triode** (Plate=`p3`, Grid=`g3`, Cathode=`k3`). |
| **9** | `.STEP PARAM rk3 LIST 1.5k 39k` | **Runs two back-to-back tests:** first standard hot `1.5 kΩ`, then Soldano cold `39 kΩ`! |
| **10** | `.OP` | **DC Operating Point check** — freezes the amp at silence (`0 V` music) to inspect resting voltages. |
| **11–12** | `.MEAS OP v_plate_dc` & `v_cath_dc` | **Prints exact idle Plate (`p3`) and Cathode (`k3`) voltages** for both runs! |
| **13** | `.END` | **End of netlist.** |

Notice how `v_plate_dc` climbs from **`~185 V` (`1.5 kΩ`)** straight up to **`~292 V` (`39 kΩ`)**, while `v_cath_dc` climbs from **`~1.15 V`** to **`~3.08 V`** — parking `Vgk = −3.08 V` right on the edge of cutoff!

</details>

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

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Netlist B: Dumble Miller Snubber) (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1–3** | Title, `.INCLUDE`, `.PARAM csnub=22p` | **Setup:** Loads `ECC83` and defines tunable snubber capacitor `csnub`. |
| **4** | `VB b 0 290` | **`+290 V` DC `B+` rail** typical of a Dumble Overdrive preamp stage. |
| **5** | `VIN in 0 DC 0 AC 1` | **`1 V` AC frequency sweep generator** (stays `0 V` DC so bias isn't disturbed). |
| **6** | `RDRV in g2 45k` | **Driving resistance (`45 kΩ`)** representing the previous tube stage + overdrive pot resistance! **Crucial:** `CSNUB` needs series resistance `RDRV` in front of the grid to form its low-pass treble filter! |
| **7** | `RG2 g2 0 470k` | **Grid leak resistor (`470 kΩ`)** referencing `g2` to `0 V` DC. |
| **8** | `RP2 b p2 100k` | **Plate load resistor (`100 kΩ`)** giving Stage 2 its big `~58×` inverting voltage gain. |
| **9** | `CSNUB p2 g2 {csnub}` | **THE MILLER SNUBBER!** Wired directly from **Plate (`p2`) back to Grid (`g2`)**, so the tube stretches its capacitance `59×`! |
| **10–11** | `RK2 k2 0 1.5k` & `CK2 k2 0 5u` | **Classic Dumble cathode (`1.5 kΩ` bypassed by `5 µF`)** keeping warm mid/high gain full and rich. |
| **12** | `X2 p2 g2 k2 ECC83` | **Stage 2 `ECC83` triode** (Plate=`p2`, Grid=`g2`, Cathode=`k2`). |
| **13** | `.STEP PARAM csnub LIST 0.1p 22p 180p` | **Sweeps three values:** virtually zero (`0.1 pF` baseline), subtle `22 pF`, and creamy Dumble `180 pF`! |
| **14** | `.AC DEC 10 100 20k` | **Sweeps frequencies from `100 Hz` to `20 kHz`** (`10` log points per decade). |
| **15–16** | `.MEAS AC gain_1k` & `gain_10k` | **Compares midrange gain (`1 kHz`) against fizzy treble gain (`10 kHz`)** to prove how hard `CSNUB` tames fizz! |
| **17** | `.END` | **End of netlist.** |

At `10 kHz`, adding just **`22 pF`** across `p2 → g2` slashes Stage 2 treble gain by more than **`10 dB`**, and **`180 pF`** attenuates `10 kHz` fizz by over **`25 dB`**!

</details>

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

## 6. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. Why is `CK1` / `CK2` only `1 µF` in the SLO metal preamp instead of `22 µF`?**
  A `1 µF` cathode bypass cap across `1.5 kΩ` creates a gentle bass shelf starting around `~106 Hz` (remember [Lab 1](tube-self-bias-junior-guide.md)!). Trimming sub-bass *before* Stage 3 keeps low palm-muted E/B strings tight and articulate instead of turning into farting intermodulation mud!
- **2. Does a `180 pF` Plate-to-Grid snubber stay dark even when you play loudly?**
  Surprisingly, no! Miller multiplication equals `(1 + |Av|) · C_snub`. During quiet notes (`|Av| ≈ 58`), the snubber rolls off deeply; during hard clipped peaks, tube gain drops (`|Av| → 0`), letting pick-attack harmonics peek right back through dynamically!
- **3. Wait — if `RK3 = 39 kΩ` drops Stage 3's voltage gain down to only `~2.4×`, why on earth is it in a "high-gain metal amp"?!**
  **What an awesome question!** Stages 1 and 2 ALREADY boosted your tiny
  guitar pickup (`0.1 V`) by `~60× × 60×` into a roaring `±20 V` monster wave!
  By Stage 3, you do **NOT** need another `60×` of raw gain (that would just
  turn into noisy mush) — you need **tone shaping and harmonic richness**!
  Stage 3's job is to take that giant wave, slice its top flat against the
  `300 V` ceiling for rich `H2` bite, and keep the low end rock-solid!
- **4. Why did the Dumble netlist need `RDRV = 45 kΩ` in front of the grid for the Miller snubber to work?**
  Think of a low-pass RC filter (`f_c = 1 ÷ (2π · R · C)`): if `R = 0 Ω` (an
  ideal stiff voltage source wired straight to the grid), the source simply
  forces the grid to obey at every frequency, so `C` can't roll off treble! In
  a real amp, the previous tube's plate resistance + the overdrive volume pot
  naturally provide `20 kΩ – 100 kΩ` of source resistance (`RDRV = 45 kΩ`),
  which pairs with `C_Miller` to sculpt that smooth treble roll-off!
- **5. If I turn my guitar's Volume knob down slightly on a Pre-EQ Dumble amp, why does it clean up so smoothly?**
  Because Pre-EQ sits *before* the clipping tube, rolling down your guitar
  volume sends a gentler mid-focused wave into Stage 2 — transitioning smoothly
  from singing lead sustain right back to glassy clean chords while the
  Miller snubber keeps highs silky!
- **6. Can I use a `39 kΩ` cold-clipper on Stage 1 (the very first tube my guitar plugs into)?**
  You *could*, though it wouldn't clip! Your passive guitar pickup only puts
  out `~0.1–0.3 V`, which is way too tiny to hit the `300 V` shelf (`+8 V`
  away!) or make Stage 1 clip. That is why the SLO puts two hot `1.5 kΩ` /
  `1.8 kΩ` stages FIRST to build up a huge wave, and places the `39 kΩ`
  cold-clipper on **Stage 3**!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Cover the answers, predict out loud, then peek!

1. **Puzzle 1:** On an `ECC83` (`B+ = 300 V`, `RP = 100 kΩ`), you swap `RK3`
   from `1.5 kΩ` up to `39 kΩ`. Does the resting idle Plate voltage `V(p3)` go
   **UP** (toward `300 V`) or **DOWN** (toward `0 V`)?
   - *Peek:* **UP** — all the way from `~185 V` up to **`~292 V`**! Huge `RK3`
     chokes idle current down to `0.08 mA`, so almost zero voltage drops across
     `RP3` (`0.08 mA × 100 kΩ = 8 V`), leaving `300 − 8 = 292 V`!
2. **Puzzle 2:** You solder a **`50 pF`** capacitor from **Plate to Grid** of
   an inverting `ECC83` stage whose voltage gain is `|Av| = 59`. What
   capacitance does the input wire actually "feel" thanks to Miller's Theorem?
   - *Peek:* `50 pF × (1 + 59) = 50 pF × 60` = **`3,000 pF` (`3.0 nF`)**!
3. **Puzzle 3:** On a **Pre-EQ** amp (like a Dumble or Mesa Mark), your low
   palm-muted metal riffs sound muddy and flubby. Which knob trick tightens
   the distortion *inside* the tube immediately?
   - *Peek:* Turn the **Pre-EQ Bass knob DOWN!** Because it sits *before* the
     clipping tube, cutting bass removes low-end flub before it can saturate
     and muddy the overdrive stage!
4. **Puzzle 4:** Why does a **`180 pF`** Plate-to-Grid snubber sound brighter
   when you pick a loud note hard than when you play softly?
   - *Peek:* When a loud peak clips the tube, the tube's instantaneous gain
     `|Av|` collapses toward `0`, so Miller multiplication `(1 + |Av|)` drops
     from `59×` all the way down to `1×` — dynamically opening up crisp pick
     attack right when you dig in!
