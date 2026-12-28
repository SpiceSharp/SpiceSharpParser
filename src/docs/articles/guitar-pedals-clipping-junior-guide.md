# Guitar Pedals & Diode Clipping: Soft Overdrive vs. Hard Distortion (Junior Guide & Lab)

In hi-fi audio, distortion is the enemy. In electric guitar, **controlled distortion is the whole point!** Almost every classic overdrive and distortion pedal on earth — the **Ibanez Tube Screamer**, **Boss SD-1**, **ProCo RAT**, **MXR Distortion+**, and **Klon Centaur** — uses the exact same two tiny components to create grit: **an op-amp and a pair of diodes**.

So why does a Tube Screamer sound smooth, vocal, and bluesy while a RAT sounds gritty, edgy, and aggressive? It comes down to just **three simple circuit tricks**: *where* you place the diodes, *what kind* of diodes you pick, and *how* you shape the bass before clipping.

> **Interactive workbench:** Open [guitar-pedals-clipping-lab.html](../interactive/guitar-pedals-clipping-lab.html) (works 100% offline) to swap **Soft vs. Hard** clipping, switch between **Germanium, Silicon, Red LED, and Asymmetric `2-vs-1` diodes**, inspect the live **Harmonic Spectrum (`H2, H3, H5, H7`)**, and sweep the famous **720 Hz Tube Screamer Mid-Hump**!

![Soft vs Hard Diode Clipping Diagram](../figures/guitar-pedals-clipping-diagram.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **A clipping pedal changes the shape of the guitar waveform.** Diodes
   conduct strongly once their forward voltage is exceeded, so they limit the
   signal peaks and create distortion harmonics.
2. **Soft clipping rounds the wave gradually; hard clipping flattens it.** A
   diode in an op-amp feedback loop makes a rounded knee (overdrive); diodes
   from the signal node to ground after high gain make a flat-topped wave
   (distortion/fuzz).
3. **Diode material sets the clipping threshold.** Germanium turns on around
   `0.3 V`, silicon around `0.6–0.7 V`, and LEDs around `1.6–2.2 V`; lower
   thresholds clip earlier and often sound more compressed.
4. **Symmetry decides the harmonic flavor.** One diode or unmatched diode pairs
   clip one half more than the other, producing even `H2`; matched back-to-back
   diodes clip both halves equally and emphasize odd `H3/H5`.
5. **A Tube Screamer's famous `720 Hz` mid-hump comes from its filters, not
   magic diodes.** Its input/output buffers and RC networks cut bass before
   clipping and shape the midrange, keeping distortion tight instead of muddy.
6. **EQ before versus after clipping changes the result.** Bass cut before the
   diodes prevents low strings from overwhelming the clipper; post-clipping tone
   and level controls only filter the harmonics already created.

### What This Lab Is NOT

- **Not a digital vs. analog issue.** Diode clipping is analog; "digital
  distortion" is a different problem (sampling/aliasing or bit-depth).
- **Not "all diodes sound the same except for volume."** Threshold, forward
  resistance, capacitance, and symmetry change both the knee and harmonic
  spectrum.
- **Not "more gain always means better distortion."** Too much gain before the
  clipper compresses dynamics and turns the pedal into a buzzy fuzz; the input
  filter and gain range matter.
- **Not a complete tube amp.** A pedal can shape distortion and EQ, but it
  cannot reproduce the interaction of a tube power stage, output transformer,
  speaker impedance, and cabinet.
- **Not "symmetric clipping is always better."** Symmetric clipping gives odd
  harmonics; asymmetric clipping gives even harmonics and different touch
  response. Both are useful tools.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Forget schematics for two minutes and sit down with an electric guitar and a garden hose! Every overdrive and distortion pedal on earth is built from **just three kitchen-table ideas**:

1. **What Is Clipping (And Why Does It Sound Like Rock & Roll)?**
   When you pluck a clean guitar string gently, electricity flows back and forth like smooth rolling ocean swells (a **sine wave**). Now imagine turning the amplifier up so loud that the tops and bottoms of those smooth hills slam into a low ceiling and get **squished or sliced flat**! The instant you deform a smooth hill into a flattened plateau, mathematics creates brand-new higher musical pitches (**harmonics** — `2×`, `3×`, `5×`, `7×` your original note!) riding on top of your guitar note. Your ears hear that rich cloud of extra harmonics as **creamy sustain, growl, crunch, and singing rock distortion!**
2. **What Is a Diode? (A One-Way Spring-Loaded Trapdoor!)**
   Picture a tiny **one-way trapdoor** held shut by a calibrated spring.
   * Push lightly against it (below `0.6 V` for a Silicon diode): the spring holds tight — the trapdoor stays **100% shut**, and your clean guitar tone passes untouched!
   * Push harder (past `0.6 V`): the trapdoor suddenly **flings open** and dumps all the extra voltage sideways so the wave can't climb any higher!
   * Because a guitar wave pushes **both** up (positive) and down (negative), pedal builders wire **two trapdoors side-by-side facing opposite directions** (**antiparallel**): Door #1 catches positive wave peaks, and Door #2 catches negative wave valleys!
   * And what's the difference between **Germanium**, **Silicon**, and **Red LED** diodes? Literally **three different spring stiffnesses**:
     * **Germanium (`~0.3 V`)** = baby spring (opens super early → quiet, squishy, spongy vintage fuzz!).
     * **Silicon (`~0.65 V`)** = medium spring (classic rock crunch!).
     * **Red LED (`~1.7 V`)** = heavy-duty spring (lets huge waves pass before opening → loud, open, punchy amp-like roar!).
3. **Why Soft vs. Hard Clipping — and the `720 Hz` Mid-Hump — Matter So Much:**
   * **Soft Clipping (Tube Screamer)** puts the trapdoors across the op-amp's feedback resistor (`R_f`). As the doors open, gain smoothly shrinks down toward **`1×`** (never zero!), so your clean pick attack still rides softly on top of the rounded wave — like bouncing a tennis ball into a **plush couch cushion**!
   * **Hard Clipping (ProCo RAT)** amplifies your guitar huge first (`48×`), then rams it head-first into trapdoors bolted straight to `0 V` ground — slicing the wave dead flat like a **paper cutter**! Sharp flat corners = snarling aggressive grit!
   * **Why Cut Bass Before Clipping (`720 Hz` Mid-Hump)?** A low bass string sends a gigantic slow wave that violently slams the trapdoors open and shut, dragging your delicate treble chords along for the ride (muddy "flubby" soup!). Gently trimming bass *before* the diodes keeps chords razor-tight, and trimming ultra-high fizz *after* the diodes turns harsh bee-buzz into singing blues lead tone!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every single pedal term, Greek symbol, and SPICE diode keyword decoded into plain English:

| Symbol or Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **Diode (`1N4148`, `1N34A`, LED)** | A tiny two-wire one-way electrical valve that stays closed below its turn-on voltage and opens wide above it. | A spring-loaded pressure-relief valve on a pressure cooker! |
| **Antiparallel** | Wiring two diodes side-by-side pointing in **opposite directions** (one forward, one backward) so BOTH positive and negative peaks get clipped. | Two one-way swinging saloon doors: one opens inward, one opens outward! |
| **Turn-On Knee (`V_f`)** | The forward voltage (`~0.3 V` Ge, `~0.65 V` Si, `~1.7 V` Red LED) where the diode starts conducting strongly and clipping your wave. | How much pressure it takes to pop the trapdoor open! |
| **Soft Clipping** | Placing diodes in the op-amp's **feedback loop** (`R_f`) so gain smoothly glides down to `1×`, rounding wave corners while keeping clean pick attack. | Braking a car smoothly onto a soft pillow barrier. |
| **Hard Clipping** | Placing diodes from the signal wire straight to **`0 V` ground** (after a `4.7 kΩ` resistor), slicing wave peaks dead flat! | Slamming into a concrete ceiling at `±0.61 V`. |
| **Harmonics (`H1, H2, H3, H5, H7`)** | Exact multiples of the note you played! Playing `1 kHz` (`H1`) creates `2 kHz` (`H2`, one octave up), `3 kHz` (`H3`), `5 kHz` (`H5`), `7 kHz` (`H7`). | Overtones of a violin or bell — low harmonics (`H2, H3`) sound warm/musical; high ones (`H7, H9`) sound gritty/buzzy! |
| **Even vs. Odd Harmonics** | **Odd (`H3, H5, H7`):** created by symmetric clipping (classic crunchy rock bite). **Even (`H2, H4`):** unlocked by **asymmetric** clipping (warm, singing, tube-like octave sweetness!). | Odd harmonics = crisp raspy guitar crunch; Even harmonics = lush chorus of voices singing an octave higher! |
| **`THD` (`%`)** | **Total Harmonic Distortion** — percentage of the output energy made of *new* clipped harmonics instead of the original pure sine wave (`0%` = pure clean; `25–40%` = juicy overdrive!). | How much crunchy caramel glaze covers the original apple! |
| **Asymmetric (`2-vs-1`)** | Stacking **2 diodes** for positive waves (`+1.15 V`) against **1 diode** for negative waves (`−0.58 V`) — breaks symmetry to unlock warm **`H2`**! | Cutting the top of a hill higher than the bottom so the wave turns lopsided! |
| **Intermodulation ("Flubby Bass")** | Muddy, garbled grit caused when giant slow bass waves hijack the diodes and shake high notes up and down. | Trying to write neat calligraphy while riding in the back of a bumpy tractor! |
| **`f_HP` & `f_LP` (`720 Hz` / `723 Hz`)** | **`f_HP`** (`1 / (2π R_g C_g)`) trims muddy bass *before* clipping; **`f_LP`** (`1 / (2π R_lp C_lp)`) rolls off harsh fizzy upper harmonics *after* clipping. | A musical doorframe: keeps muddy mud out the front door, and trims prickly splinters at the back door! |
| **`IS`, `N`, `RS` (`.MODEL`)** | The 3 SPICE parameters describing a real diode: **`IS`** sets turn-on voltage, **`N`** sets how sharp vs. spongy the knee bends, **`RS`** is tiny internal resistance! | Spring stiffness (`IS`), hinge smoothness (`N`), and pipe width (`RS`) of our trapdoor! |
| **`SIN(0 0.2 1k)`** | SPICE sine-wave generator: centered at **`0 V`** DC, peaking at **`±0.2 V`**, wiggling **`1,000` times per second (`1 kHz`)**! | A steady guitar string plucked at `1 kHz` with `200 mV` output. |
| **`.TRAN` & `.FOUR`** | **`.TRAN`** runs a slow-motion time movie of the clipped wave; **`.FOUR 1k`** slices that wave into its exact harmonic recipe (`H1, H2, H3, H5...` & `THD%`)! | `.TRAN` = oscilloscope screen; `.FOUR` = nutritional label listing exact grams of `H2, H3, H5`! |

</details>

---

## Visual Summary: How to Read the Pedal Clipping Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Soft vs. hard clipping diagram](../figures/guitar-pedals-clipping-diagram.svg) | Op-amp feedback diode clipper versus shunt diode clipper, with waveforms | Feedback-loop clipping rounds the tips (soft knee); shunt clipping after high gain chops the tops flat (hard knee). Compare where the diodes sit relative to the signal path. |
| [Diode curves and harmonics plot](../figures/guitar-pedals-diodes-plot.svg) | Left: diode `I–V` curves for germanium, silicon, and LED. Right: asymmetric harmonic spectrum | Left: read forward voltage horizontally and current vertically — each material has a different turn-on knee. Right: bar height shows even vs. odd harmonic percentages; asymmetric clippers feed `H2`, matched pairs favor `H3/H5`. |

**How to read the diode `I–V` curves:** the diode is nearly an open circuit
below its threshold, then conducts steeply above it. A lower knee clips smaller
signals and often sounds more compressed; a higher knee leaves more headroom.
**How to read the harmonic bars:** `H2` (octave) and `H3` (octave + fifth) are
the first clues to whether the clipper is asymmetric or symmetric. The input
capacitor and tone network then filter those harmonics, so the final sound is a
combination of the diode curve and the surrounding RC filters.

---

## 1. Soft Clipping (Overdrive) vs. Hard Clipping (Distortion)

A diode acts like a **voltage-sensitive relief valve**. Below its forward threshold (`~0.6 V` for silicon), it looks like an open switch and does nothing. Above its threshold, it suddenly turns on and shorts out extra voltage.

### Soft Clipping — Diodes in the Op-Amp Feedback Loop (Tube Screamer / Boss SD-1)
Place two opposite-facing (**antiparallel**) diodes directly across the op-amp's feedback resistor $R_f$:
* On quiet guitar notes, the diodes stay off, so the op-amp amplifies with full gain ($1 + R_f/R_g$).
* As you pick harder and the voltage across $R_f$ approaches `0.6 V`, the diodes **gradually begin conducting**, smoothly lowering the effective value of $R_f$.
* Crucially, in a **non-inverting** stage, the gain can never drop below **`1×`** (`Gain = 1 + Z_f / R_g`), so a touch of your **clean pick attack always blends through** and the waveform tips bend into smooth rounded shoulders!

### Hard Clipping — Diodes Shunting the Output to Ground (ProCo RAT / MXR Distortion+)
First amplify the guitar cleanly (`20×–100×`), then pass it through a series current-limiting resistor into two antiparallel diodes tied straight to **ground**:
* Until the waveform reaches `±0.65 V`, the signal passes untouched.
* The instant it crosses `±0.65 V`, the diodes clamp the output to a **brick wall**, slicing the top and bottom of the sine wave flat.
* Those sharp flat corners create much stronger **high-order odd harmonics (`H5, H7, H9`)**, giving hard clippers their unmistakable bite, buzz, and sustain.

> **Everyday Intuition — Soft Cushion vs. Paper Guillotine (And What Each Sounds Like!):**
> * **Soft Feedback Clipping (Tube Screamer)** is like bouncing a ball against a **plush foam mattress** — soft taps bounce cleanly, hard throws squish gently, and you still feel your initial pick attack (**creamy, vocal, bluesy overdrive**).
> * **Hard Shunt Clipping (ProCo RAT)** is like trimming hedges flat with a **razor hedge-clipper** — everything above `±0.65 V` is sliced dead-flat (**tight, gritty, aggressive rock & punk distortion**).
>
> **Worked Example — Why Turning Your Guitar's Volume Knob Down Cleans Up a Tube Screamer:**
> Strum hard (`200 mV` pickup) into a `25×` Tube Screamer → internal swing wants `5.0 V`, slamming the `0.6 V` diodes into thick overdrive (`THD ≈ 27%`). Roll your guitar's volume knob down to `3` (`20 mV`) → `20 mV × 25 = 0.50 V`, sitting *below* the `0.6 V` diode threshold → **instant sparkling clean tone without touching your pedalboard!**

---

## 2. Diode Flavors: Germanium vs. Silicon vs. Red LEDs

Not all diodes turn on at the same voltage! Swapping two `$0.05` diodes completely changes a pedal's volume, feel, and headroom:

| Diode Type | Turn-On Knee ($V_f$) | Feel & Compression | Famous Pedals |
| --- | --- | --- | --- |
| **Germanium (`1N34A`)** | `~0.25–0.35 V` | Very soft, spongy, heavily compressed, quieter output | Klon Centaur, MXR Distortion+ |
| **Silicon (`1N4148` / `1N914`)** | `~0.60–0.70 V` | Crisp, classic crunch, balanced compression | Tube Screamer, Boss DS-1, RAT |
| **Red LED (`5 mm`)** | `~1.60–1.80 V` | Loud, open, dynamic, Marshall-like headroom | Marshall Guv'nor, Turbo RAT |
| **Asymmetric (`2 Si` vs. `1 Si`)** | `+1.3 V` / `−0.65 V` | Adds strong **even harmonic (`H2`)** — warm, tube-like texture! | Boss SD-1, Tube Screamer mods |

![Diode I-V Curves and Asymmetric Harmonic Spectrum](../figures/guitar-pedals-diodes-plot.svg)

### The Secret of Asymmetric Clipping (`2-vs-1` Diodes)
Look at the bar chart on the right side of the figure above:
* **Symmetric clipping (`1 vs. 1` identical diodes)** clips the positive and negative halves identically. By Fourier mathematics, a perfectly symmetric wave contains **ONLY odd harmonics (`H3, H5, H7`)** — zero `H2`!
* **Asymmetric clipping (`2 diodes` in one direction, `1 diode` in the other — the exact trick inside the Boss SD-1!)** clips the negative peak at `−0.65 V` while letting the positive peak swing up to `+1.30 V`. That broken symmetry immediately unleashes a rich **2nd harmonic (`H2`, one octave up)** — the same harmonic that makes single-ended tube amps sound warm and vocal!

---

## 3. Why the Tube Screamer Has Its Legendary "720 Hz Mid-Hump"

If you feed raw, boomy guitar bass (`80 Hz` low-E string) straight into a hard diode clipper, the giant low-frequency wave pushes the higher chords up and down, turning everything into **muddy intermodulation ("flubby bass")**.

The Tube Screamer solves this with two brilliant passive filters wrapped around the clipping stage:
1. **Pre-Clipping High-Pass (`4.7 kΩ + 47 nF` in the feedback ground leg):** Cuts the op-amp's gain below **$f_{\text{HP}} = \frac{1}{2\pi \cdot 4.7\text{ k}\Omega \cdot 47\text{ nF}} \approx 720\text{ Hz}$**. Bass stays clean and tight while midrange frequencies (`700 Hz–2 kHz`) get slammed into the diodes!
2. **Post-Clipping Low-Pass (`1 kΩ + 220 nF`):** Rolls off harsh, fizzy high-order harmonics above **$f_{\text{LP}} = \frac{1}{2\pi \cdot 1\text{ k}\Omega \cdot 220\text{ nF}} \approx 723\text{ Hz}$**.

Stack a `720 Hz` high-pass **before** clipping with a `723 Hz` low-pass **after** clipping, and what is left in the middle? A smooth, singing **`+10 dB` midrange hump right around `720 Hz–900 Hz`** that makes a lead guitar slice straight through a loud rock band mix!

---

## Slow-Motion Freeze-Frame: Follow ONE Guitar Note Pin-by-Pin!

Let's freeze time and follow **ONE real `1 kHz` guitar note (`0.200 V` peak)** through **BOTH** Lab 1 stages (`Soft Tube Screamer` vs. `Hard ProCo RAT` — identical `48×` linear gain, identical `1N4148` Silicon diodes!) using tiny baby-step arithmetic!

```text
SOFT CLIPPER (Tube Screamer):
  in (+0.200 V) ──▶ (+) Op-Amp ──▶ soft_out (+0.71 V!)
                         ▲             │
  GND ──[ RG = 1 kΩ ]──( s_fb = +0.200 V )──[ RF=47k || DS1 & DS2 (+0.51 V drop!) ]──┘

HARD CLIPPER (ProCo RAT):
  in (+0.200 V) ──▶ [ Clean 48× Op-Amp ] ──( clean_amp = +9.60 V! )──[ R_SER = 4.7 kΩ ]──( hard_out = +0.61 V! )
                                                                                                   │
                                                                                      [ DH1 & DH2 to 0 V GND ]
```

### Freeze-Frame (a): Silence / Idle (`t = 0.00 ms`, `V_in = 0.000 V`)
* Your fingers are off the strings (`V_in = 0.000 V`).
* Every node sits peacefully at `0.000 V`: `s_fb = 0.000 V`, `soft_out = 0.000 V`, `clean_amp = 0.000 V`, `hard_out = 0.000 V`.
* All four diodes (`DS1`, `DS2`, `DH1`, `DH2`) have `0.000 V` across them — trapdoors slammed shut, `0.000 mA` flowing!

### Freeze-Frame (b): Positive Wave Peak (`V_in = +0.200 V` Hard Pick Attack!)
First check what **both** op-amps *try* to do with `R_f = 47 kΩ` and `R_g = 1 kΩ`:
* Linear Non-Inverting Gain = `1 + (47 kΩ ÷ 1 kΩ) = 1 + 47 =` **`48×`**!
* Target unclipped output = `+0.200 V × 48 =` **`+9.60 V`**!

Now watch why **Hard Clipping** and **Soft Clipping** handle that exact same `+0.200 V` note totally differently:

1. **Inside the HARD Clipper (`RAT`):**
   * The clean op-amp has NO diodes in its loop, so `clean_amp` shoots all the way up to **`+9.60 V`**!
   * That `+9.60 V` pushes through the current-limiting resistor `R_SER = 4.7 kΩ` straight into diode `DH1` tied to **`0 V` ground** (`DH2` points the wrong way and stays OFF).
   * Diode `DH1` flings open and pins `hard_out` dead-flat at **`+0.61 V`**!
   * Check the current dumped into ground through `R_SER` and `DH1`:
     `I_diode = (+9.60 V − 0.61 V) ÷ 4,700 Ω = 8.99 V ÷ 4,700 Ω =` **`1.91 mA`**!
   * Notice: whether `clean_amp` is `+3 V`, `+6 V`, or `+9.6 V`, `hard_out` barely moves above `+0.61 V` — slicing the top of the sine wave **razor flat** (`THD = 36.1%`)!

2. **Inside the SOFT Clipper (`Tube Screamer`):**
   * By Op-Amp Golden Rule #2, the `−` pin (`s_fb`) ALWAYS matches the `+` pin (`in`), so `s_fb` sits right at **`+0.200 V`** (your pure clean guitar wave!).
   * Current flowing down from `s_fb` through `RG_S = 1 kΩ` to ground:
     `I_Rg = 0.200 V ÷ 1,000 Ω =` **`0.200 mA`**!
   * By Golden Rule #1, that `0.200 mA` MUST flow from `soft_out` across the parallel combination of `RF_S (47 kΩ)` and diode `DS1`.
   * Without `DS1`, `0.200 mA × 47 kΩ = 9.40 V` would push `soft_out` to `+9.60 V`. Instead, `DS1` opens gently at `~0.19 mA` (10× gentler current than the RAT's `1.91 mA`!), holding the voltage **across `DS1`** to **`+0.51 V`**!
   * Now add `s_fb` (`+0.200 V` clean guitar wave!) + `DS1` voltage (`+0.51 V`):
     `V(soft_out) = +0.200 V + 0.51 V =` **`+0.71 V`**!!
   * **Look at the magic!** Because `s_fb` (`+0.200 V`) is *added* to the diode's `+0.51 V` curve, your **rounded clean guitar wave literally rides on top of the clipped plateau** — rounding the shoulders smoothly (`THD = 26.7%`) instead of chopping them dead flat (`36.1%`)!

### Freeze-Frame (c): Negative Wave Valley (`V_in = −0.200 V`) — Plus Asymmetric `2-vs-1` Proof!
* In both **symmetric** clippers (`DS2` and `DH2` taking over), the negative valley is an exact mirror image: `soft_out = −0.71 V` and `hard_out = −0.61 V`. Perfect mirror symmetry = **ZERO `H2`** (`0.000 V`!), pure odd harmonics (`H3, H5, H7`)!
* Now compare **Lab 2's Asymmetric `2-vs-1` Boss SD-1 Clipper** (`±5.00 V` source through `4.7 kΩ`):
```text
Positive Peak (+5.00 V):  Must open TWO Silicon diodes in series (DA_P1 + DA_P2)!
  Diode 1 drops ~0.575 V  +  Diode 2 drops ~0.575 V  =  +1.15 V peak!
  Current = (5.00 V − 1.15 V) ÷ 4,700 Ω = 0.82 mA.

Negative Valley (−5.00 V):  Only opens ONE Silicon diode (DA_N1)!
  Single diode drops ~0.58 V  =  −0.58 V valley!
  Current = (5.00 V − 0.58 V) ÷ 4,700 Ω = 0.94 mA.

Result: Top peak (+1.15 V) is DOUBLE the bottom peak (−0.58 V)!
  Broken symmetry immediately unlocks warm 2nd harmonic: H2 = 0.071 V!
```

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

### Scenario 1 — The Healthy Sweet Spot (Stock Tube Screamer With `1N4148` Soft Clipping + `720 Hz` Mid-Hump)
* **Parts:** `1N4148` antiparallel diodes across `R_DRIVE = 51 kΩ`, pre-EQ `R_G = 4.7 kΩ` + `C_G = 47 nF` (`720 Hz`), post-LPF `1 kΩ + 220 nF` (`723 Hz`).
* **What happens electrically:** Tight bass (`+4.18 dB` at `80 Hz`) stays un-muddy, midrange (`+15.46 dB` at `720 Hz`) drives smoothly into soft-rounded diode shoulders, and fizzy `10 kHz` grit rolls gently down (`−1.47 dB`).
* **What you actually hear:** Singing, vocal, creamy blues-rock overdrive where every single note in a chord rings out clearly — and rolling your guitar volume knob down cleans it up effortlessly!

### Scenario 2 — Beginner Mistake #1: Installing Only ONE Diode (Forgetting the Opposite-Facing Twin!)
* **What goes wrong:** You solder `DH1` from `hard_out` to ground and forget `DH2` (or solder both pointing the exact same way!). Now positive peaks clamp at `+0.61 V`, while negative peaks swing wildly all the way down to `−9.6 V` (or slam into the battery rails)!
* **What you actually hear:** **Harsh, spitty, ragged, wildly loud fuzz** with a big voltage imbalance that makes a loud `"POP!"` when you stomp the bypass footswitch!
* **The 1-Step Fix:** Always wire at least one diode pointing **each way** (anode-to-cathode antiparallel) — or use `2-vs-1` if you want controlled asymmetric warmth!

### Scenario 3 — Beginner Mistake #2: Making `C_G` Way Too Huge (`1 µF`) OR Removing the Post-Clipping `C_LP` (`220 nF`) Cap!
* **Mistake 3A (Giant `C_G = 1 µF` Pre-Clipping Cap):** Lowers the pre-clipping cutoff from `720 Hz` down to `1 ÷ (2π × 4.7 kΩ × 1 µF) =` **`34 Hz`**! Now massive booming `82 Hz` low-E bass notes get amplified by the full `48×` straight into the diodes, shaking every treble note up and down!
  * **What you actually hear:** **Flubby, farting, swampy mud** where fast rock rhythm chords lose all definition and turn into booming mush!
  * **The 1-Step Fix:** Stick to `47 nF` (`720 Hz` stock clarity) or `100–220 nF` max (`150–340 Hz`) if you play heavier drop-tuned rhythm!
* **Mistake 3B (Deleting `C_LP = 220 nF` After the Diodes):** Leaves jagged `5–15 kHz` clipping harmonics (`H7, H9, H11`) blasting straight into your amp!
  * **What you actually hear:** **Thin, scratchy "angry wasps trapped in a soda can" fizz!**
  * **The 1-Step Fix:** Keep `R_LP = 1 kΩ` + `C_LP = 220 nF` (or a passive Tone pot) right after the clipping stage to smooth the upper fuzz into creamy sustain!

### Scenario 4 — Beginner Mistake #3: Swapping `1N4148` Silicon Diodes (`0.58 V`) for Germanium (`0.25 V`) vs. Red LEDs (`1.94 V`)
* **Swap to Germanium (`1N34A`):** Output peak drops from `0.58 V` down to **`0.25 V` (`−7.3 dB` quieter!)** and starts compressing even light fingerpicking.
  * **What you actually hear:** **Soft, velvety, squishy, super-compressed vintage fuzz** — notice you MUST turn the pedal's Volume knob way up to match your bypassed guitar!
* **Swap to Red LEDs (`5 mm`):** Output peak leaps from `0.58 V` up to **`1.94 V` (`+10.5 dB` LOUDER!)** and stays clean on soft picking until you dig in hard!
  * **What you actually hear:** **Huge, roaring, open, dynamic Marshall-stack punch** — AND you can literally watch the red LEDs flicker brighter every time you slam a power chord!

---

## 4. Interactive Lab Guided Exercises

Open [guitar-pedals-clipping-lab.html](../interactive/guitar-pedals-clipping-lab.html) and run these four quick experiments:

1. **Soft vs. Hard Corner Test:** Set Drive to `65%` with Silicon diodes and toggle between **Soft (Feedback)** and **Hard (Shunt-to-Ground)**. Watch the waveform corners flatten and watch `H5 + H7` jump up in the harmonic bar chart.
2. **Unlock Even Harmonics (`H2`):** Switch the diode selector from **Symmetric Silicon (`1 vs 1`)** to **Asymmetric Boss SD-1 (`2 vs 1`)**. Watch the `H2` bar jump from **`0.0%`** to a huge warm peak!
3. **Compare Diode Headroom:** Click through **Germanium (`0.3 V`)**, **Silicon (`0.65 V`)**, and **Red LED (`1.7 V`)** at the same Drive knob setting. Notice how Red LEDs stay cleaner and output more than double the peak voltage!
4. **Inspect the 720 Hz Mid-Hump:** Open the **Mid-Hump Pre-EQ** tab and vary the `C_g` bass capacitor (`47 nF` Tube Screamer stock vs. `220 nF` bass-mod). Watch how raising `C_g` moves the bass cutoff down toward `150 Hz` for thicker doom/metal rhythm tones.

---

## 5. Runnable SPICE Labs (Verified in SpiceSharpParser)

### Lab 1 — Soft Feedback Clipping vs. Hard Shunt Clipping (`.TRAN` + `.FOUR`)

```spice
* Soft Feedback Clipping (Tube Screamer) vs Hard Shunt Clipping (RAT)
.SUBCKT OPAMP_IDEAL INP INM OUT
RIN INP INM 10MEG
E1 INT 0 INP INM 100k
ROUT INT OUT 50
.ENDS

.MODEL D1N4148 D(IS=2.52n N=1.752 RS=0.568)

VIN in 0 SIN(0 0.2 1k)

* 1. Soft Feedback Clipper (diodes across Rf = 47k, Rg = 1k -> linear gain 48x)
XSOFT in s_fb soft_out OPAMP_IDEAL
RF_S soft_out s_fb 47k
RG_S s_fb 0 1k
DS1 soft_out s_fb D1N4148
DS2 s_fb soft_out D1N4148
RL_S soft_out 0 100k

* 2. Hard Shunt-to-Ground Clipper (clean 48x stage -> 4.7k -> diodes to GND)
XCLN in c_fb clean_amp OPAMP_IDEAL
RF_C clean_amp c_fb 47k
RG_C c_fb 0 1k
R_SER clean_amp hard_out 4.7k
DH1 hard_out 0 D1N4148
DH2 0 hard_out D1N4148
RL_H hard_out 0 100k

.TRAN 10u 10m 0 10u
.MEAS TRAN soft_pk MAX V(soft_out) FROM=5m TO=10m
.MEAS TRAN hard_pk MAX V(hard_out) FROM=5m TO=10m
.FOUR 1k V(soft_out) V(hard_out)
.SAVE V(in) V(soft_out) V(hard_out)
.END
```

**What to observe:**
* Both stages amplify the `0.2 V` sine wave with the exact same `48×` linear gain and identical `1N4148` diodes.
* **`V(soft_out)`** clips smoothly around **`±0.71 V`** (`THD = 26.7%`) with noticeably gentler `H5/H7` upper harmonics because the `1×` dry signal adds roundness to the peaks.
* **`V(hard_out)`** slams flat at **`±0.61 V`** (`THD = 36.1%`) with much stronger `H3, H5, H7` harmonics.

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 1) (click to expand)</strong></summary>

* **`.SUBCKT OPAMP_IDEAL INP INM OUT` ... `.ENDS`**: A clean ideal op-amp building block (`10 MΩ` input, `100,000×` open-loop gain, `50 Ω` output) so ALL distortion comes purely from our diodes!
* **`.MODEL D1N4148 D(IS=2.52n N=1.752 RS=0.568)`**: Defines a real **`1N4148` Silicon switching diode**! **`IS=2.52n`** (tiny leakage constant) sets its classic `~0.6 V` turn-on cliff, **`N=1.752`** sets how softly the bend curves, and **`RS=0.568`** is its tiny `0.57 Ω` internal lead resistance.
* **`VIN in 0 SIN(0 0.2 1k)`**: Our guitar note! A pure sine wave centered at `0 V`, swinging **`±0.200 V`** peak at **`1,000 Hz`** (`1k`).
* **Soft Clipper (`XSOFT`, `RF_S 47k`, `RG_S 1k`, `DS1`, `DS2`, `RL_S 100k`):**
  * Non-inverting op-amp wired for `1 + 47k/1k = 48×` gain.
  * Look closely at **`DS1 soft_out s_fb D1N4148`** and **`DS2 s_fb soft_out D1N4148`**: notice the node order flipped (`soft_out → s_fb` vs. `s_fb → soft_out`)! That is SPICE for **antiparallel** (opposite-facing diodes right across `RF_S`!).
* **Hard Clipper (`XCLN`, `RF_C 47k`, `RG_C 1k`, `R_SER 4.7k`, `DH1`, `DH2`, `RL_H 100k`):**
  * Exact same `48×` op-amp — NO diodes in its feedback loop (`clean_amp` swings clean to `±9.6 V`!).
  * **`R_SER clean_amp hard_out 4.7k`**: Limits diode current so the op-amp isn't short-circuited when the diodes clamp!
  * **`DH1 hard_out 0 D1N4148`** & **`DH2 0 hard_out D1N4148`**: Two opposite-facing diodes bolted straight to ground (`0`), slicing `hard_out` flat at `±0.61 V`!
* **`.TRAN 10u 10m 0 10u`**: Runs a **10 millisecond (`10m`) slow-motion movie** (10 full cycles of our `1 kHz` note!), taking crisp snapshots every `10 µs` (`10u`).
* **`.MEAS TRAN soft_pk / hard_pk MAX ... FROM=5m TO=10m`**: Measures the exact steady peak voltage during the second half (`5 ms–10 ms`) after any startup wiggle has settled.
* **`.FOUR 1k V(soft_out) V(hard_out)`**: Runs a **Fourier harmonic analyzer** on the final `1 kHz` wave cycle, printing exact `H1, H2, H3, H5, H7` levels and exact **`THD%`** (`26.7%` soft vs. `36.1%` hard)!
* **`.SAVE ...`** & **`.END`**: Saves the waveforms and runs the simulation.

</details>

---

### Lab 2 — Diode Flavors (Germanium, Silicon, Red LED) & Asymmetric `2-vs-1` `H2` Proof

```spice
* Diode Flavors & Asymmetric 2-vs-1 Even-Harmonic (H2) Generation
.MODEL DGE D(IS=1u N=1.3 RS=15)
.MODEL D1N4148 D(IS=2.52n N=1.752 RS=0.568)
.MODEL DLED D(IS=1e-18 N=2.2 RS=4)

VIN src 0 SIN(0 5 1k)

* 1. Germanium (low ~0.3 V clip)
R_GE src ge_out 4.7k
DGE1 ge_out 0 DGE
DGE2 0 ge_out DGE

* 2. Symmetric Silicon (classic ~0.65 V clip, near-zero H2)
R_SI src si_out 4.7k
DSI1 si_out 0 D1N4148
DSI2 0 si_out D1N4148

* 3. Red LED (high ~1.7 V headroom)
R_LED src led_out 4.7k
DLED1 led_out 0 DLED
DLED2 0 led_out DLED

* 4. Asymmetric Silicon (2 diodes positive vs 1 diode negative -> strong H2!)
R_ASYM src asym_out 4.7k
DA_P1 asym_out asym_mid D1N4148
DA_P2 asym_mid 0 D1N4148
DA_N1 0 asym_out D1N4148

.TRAN 10u 10m 0 10u
.MEAS TRAN ge_pk   MAX V(ge_out)   FROM=5m TO=10m
.MEAS TRAN si_pk   MAX V(si_out)   FROM=5m TO=10m
.MEAS TRAN led_pk  MAX V(led_out)  FROM=5m TO=10m
.MEAS TRAN asym_p  MAX V(asym_out) FROM=5m TO=10m
.MEAS TRAN asym_n  MIN V(asym_out) FROM=5m TO=10m
.FOUR 1k V(ge_out) V(si_out) V(led_out) V(asym_out)
.SAVE V(ge_out) V(si_out) V(led_out) V(asym_out)
.END
```

**What to observe:**
* Output peak voltages rise in clean textbook steps: **Germanium (`0.25 V`) < Silicon (`0.58 V`) < Red LED (`1.94 V`)**.
* Symmetric Silicon produces **`0.000 V` `H2`** (pure odd harmonics), while **Asymmetric `2-vs-1` Silicon** (`+1.15 V` / `−0.58 V`) generates a strong **`H2 = 0.071 V`** — proving mathematically why the Boss SD-1 sounds warmer and less fizzy than a symmetric clipper!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 2) (click to expand)</strong></summary>

* **Three `.MODEL` Recipes:**
  * **`DGE D(IS=1u N=1.3 RS=15)`**: Vintage **Germanium** (`1N34A`) — `400×` higher `IS` (`1 µA` vs `2.5 nA`!) makes it open super early around **`0.25 V`**, and higher `RS = 15 Ω` softens the knee!
  * **`D1N4148 D(IS=2.52n N=1.752 RS=0.568)`**: Classic crisp **Silicon** (`~0.58 V`).
  * **`DLED D(IS=1e-18 N=2.2 RS=4)`**: **Red LED** — tiny `IS = 10⁻¹⁸` forces voltage all the way up to **`~1.94 V`** before the trapdoor cracks open!
* **`VIN src 0 SIN(0 5 1k)`**: A big `±5.0 V` pre-amplified `1 kHz` guitar wave driving all 4 clippers side-by-side through identical `4.7 kΩ` resistors (`R_GE`, `R_SI`, `R_LED`, `R_ASYM`).
* **Circuits 1, 2, 3 (`DGE1/2`, `DSI1/2`, `DLED1/2`):** Classic symmetric antiparallel pairs — identical positive and negative thresholds → `0.000 V` `H2`!
* **Circuit 4 (`DA_P1`, `DA_P2`, `DA_N1` — Asymmetric Boss SD-1 Trick!):**
  * **`DA_P1 asym_out asym_mid D1N4148`** chained to **`DA_P2 asym_mid 0 D1N4148`**: **TWO diodes in series** pointing from `asym_out` down to ground (`0`), doubling the positive ceiling to **`+1.15 V`**!
  * **`DA_N1 0 asym_out D1N4148`**: Only **ONE diode** pointing upward from ground to `asym_out`, clamping the negative valley tight at **`−0.58 V`**!
* **`.TRAN`**, **`.MEAS TRAN ... MAX / MIN`**, **`.FOUR 1k ...`**, **`.END`**: Captures both the positive peak (`asym_p = +1.15 V`) and negative valley (`asym_n = −0.58 V`), then proves mathematically that `H2` leaps from `0.000 V` to `0.071 V`!

</details>

---

### Lab 3 — Tube Screamer "720 Hz Mid-Hump" Frequency Response (`.AC`)

```spice
* Tube Screamer Small-Signal Pre-EQ + Post-LPF: The 720 Hz Mid-Hump
.SUBCKT OPAMP_IDEAL INP INM OUT
RIN INP INM 10MEG
E1 INT 0 INP INM 100k
ROUT INT OUT 50
.ENDS

VIN in 0 DC 0 AC 1

* Non-inverting clipping stage (small-signal AC):
* High-pass pole at f = 1 / (2*pi*4.7k*47n) = 720.5 Hz
XTS in fb stage_out OPAMP_IDEAL
R_DRIVE stage_out fb 51k
C_FB stage_out fb 51p
R_G fb cg_node 4.7k
C_G cg_node 0 47n

* Post-clipping RC treble roll-off at f = 1 / (2*pi*1k*220n) = 723.4 Hz
R_LP stage_out out 1k
C_LP out 0 220n
RL out 0 100k

.AC DEC 25 20 20k
.MEAS AC ts_80hz  FIND VM(out) AT=80
.MEAS AC ts_720hz FIND VM(out) AT=720
.MEAS AC ts_10k   FIND VM(out) AT=10k
.SAVE VM(stage_out) VM(out)
.END
```

**What to observe:**
* At **`80 Hz` (low-E bass):** `VM(out)` is restrained at **`+4.18 dB`** so bass doesn't turn muddy.
* At **`720 Hz` (vocal midrange):** `VM(out)` climbs to **`+15.46 dB`** — a signature **`+11.3 dB` mid-hump** above the low-E bass!
* By **`10 kHz` (harsh fizz):** The post-LPF rolls output back down to **`−1.47 dB`** (`16.9 dB` below the `720 Hz` peak), keeping the clipping smooth through a bright guitar speaker.

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 3) (click to expand)</strong></summary>

* **`.SUBCKT OPAMP_IDEAL ... .ENDS`** & **`VIN in 0 DC 0 AC 1`**: A steady `1.0 V` small-signal AC sweep testing the Tube Screamer's built-in EQ curve (small enough that diodes stay off so `.AC` maps the exact tonal voicing!).
* **`XTS in fb stage_out OPAMP_IDEAL`**: The famous Tube Screamer non-inverting clipping op-amp!
* **`R_DRIVE stage_out fb 51k`**: The Drive feedback resistor (`51 kΩ` fixed resistor + Drive pot in a real pedal).
* **`C_FB stage_out fb 51p`**: A tiny **`51 pF`** (`0.000000000051 F`) stability & ultra-treble smoothing capacitor across `R_DRIVE` — keeps ultra-high ultrasonic fizz (`> 60 kHz`) quiet!
* **`R_G fb cg_node 4.7k`** & **`C_G cg_node 0 47n`**: The secret of the **`720 Hz` Mid-Hump**! Look how `C_G` sits in series with `R_G` to ground:
  * At low bass (`80 Hz`), `C_G` has huge impedance (`X_C = 1 ÷ (2π × 80 × 47n) = 42.3 kΩ`!), so total `Z_g ≈ 42.6 kΩ`, and gain shrinks way down to `1 + (51k ÷ 42.6k) ≈ 2.2×` (only **`+6.8 dB`** before the post-filter, **`+4.18 dB`** after it!).
  * At midrange (`720 Hz` and up), `C_G` drops below `4.7 kΩ`, so gain climbs toward `1 + (51k ÷ 4.7k) = 11.8×` (`+21 dB` internal, **`+15.46 dB`** at the output)!
* **`R_LP stage_out out 1k`** & **`C_LP out 0 220n`**: The **Post-Clipping Low-Pass Filter** (`1 ÷ (2π × 1k × 220n) = 723.4 Hz`)! Shaves off spiky upper-treble clipping buzz (`10 kHz` drops down to `−1.47 dB`)!
* **`RL out 0 100k`**, **`.AC DEC 25 20 20k`**, **`.MEAS AC ... AT=80 / 720 / 10k`**, **`.END`**: Sweeps the full audio band and proves the iconic `+11.3 dB` midrange hump mathematically!

</details>

---

## 6. Running This in C# (`SpiceSharpParser`)

```csharp
using System;
using System.Linq;
using SpiceSharpParser;

var result = SpiceCompiler.CompileText(netlistText);
foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

var asymFour = result.Model.FourierAnalyses
    .First(f => f.SignalName.Contains("asym_out", StringComparison.OrdinalIgnoreCase));
var h2 = asymFour.Harmonics.First(h => h.HarmonicNumber == 2).Magnitude;
Console.WriteLine($"Asymmetric THD = {asymFour.TotalHarmonicDistortionPercent:F1}%, H2 = {h2:F3} V");
```

---

## 7. Junior FAQ

* **Do "vintage NOS `JRC4558D`" op-amps magically create the Tube Screamer sound?**
  Not by themselves! Inside a Tube Screamer, the clipping is dominated by the **external `1N4148` diodes** and the **`720 Hz` RC network**, not the op-amp's internal distortion. Replacing a `4558` with a `TL072` or `NE5532` sounds nearly indistinguishable at normal drive settings!
* **Why do LEDs light up inside a pedal when I strum hard?**
  Because LEDs *are* light-emitting diodes! When your guitar signal crosses `~1.7 V`, current flows through the LED to clip the waveform — and emits tiny flashes of red light proportional to your pick attack.
* **Can I mix diodes — for example, one Silicon and one Red LED?**
  Yes! That creates extreme asymmetric clipping (`+1.7 V` vs. `−0.65 V`) with lots of warm `H2` even-order harmonics and dynamic pick responsiveness.

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — why did stacking a `720 Hz` High-Pass BEFORE clipping and a `723 Hz` Low-Pass AFTER clipping leave a giant `+15.5 dB` peak at `720 Hz` instead of erasing the whole signal?!"**
   Look at the two gain levels!
   * The **first filter (`R_G + C_G`)** is inside an **amplifying op-amp** whose gain climbs from `~1×` (`0 dB` at deep bass) all the way up to **`~12×` (`+21.5 dB`)** above `720 Hz`!
   * The **second filter (`R_LP + C_LP`)** is a **passive cut** sitting at `0 dB` below `723 Hz` and sloping *down* above `723 Hz`!
   * So right at **`720 Hz`**, the first stage has already boosted `+18.5 dB` while the second stage has only cut `−3.0 dB` → `+18.5 − 3.0 =` **`+15.5 dB` singing midrange peak!** Below `720 Hz` the op-amp stops boosting; above `723 Hz` the passive filter rolls off the fizz!

2. **"Wait — why does a symmetric clipped wave literally have `0.000 V` of `H2` (2nd harmonic)? Is that just a coincidence?"**
   No coincidence — it's one of the coolest symmetry tricks in all of music math! Think about a `1 kHz` wave (`H1`) and its `2 kHz` octave (`H2`):
   * Half a cycle after `H1` goes **UP**, `H1` goes **DOWN** (flipped upside down!).
   * Wait — in that exact same half-cycle, `H2` (which wiggles *twice* as fast!) finishes a **FULL cycle** and is going **UP AGAIN**!
   * So adding `H2` makes the positive half of the wave taller while squishing the negative half shorter — **it is mathematically IMPOSSIBLE to add `H2` to a wave whose top and bottom halves are identical mirror twins!** The instant you break mirror symmetry (`2-vs-1` diodes!), `H2` pops right out!

3. **"Wait — if an overdrive pedal clips at `±0.6 V`, how do guitarists use a Tube Screamer as a 'Clean Boost' to push a tube amp harder?!"**
   Turn the **Drive knob all the way DOWN** (`R_DRIVE` shrinks from `500 kΩ` down to `51 kΩ` or less, lowering gain to `~11×`) and turn the **Level (Volume) knob all the way UP**! Even better, because the pedal's op-amp runs off a `+9 V` battery (clean swing up to `~±3.2 V`), soft guitar chords (`30–50 mV`) stay right near the `0.6 V` diode knee — lightly kissing the diodes for warm polish while sending a tight, mid-boosted signal straight into your tube amp's preamp!

4. **"Wait — why did Lab 1's `.MEAS` line say `FROM=5m TO=10m` instead of measuring from `0`?"**
   When SPICE first switches on a sine wave at `t = 0`, any capacitors or subtle startup transients can wobble slightly during the first 1 or 2 cycles (`0–2 ms`). Waiting until `5 ms` (cycles 6 through 10) guarantees the circuit has reached 100% calm **steady state** before measuring the exact peak!

5. **"Wait — why does a raw overdrive pedal plugged straight into headphones or studio monitors sound like a terrible chain-saw, yet sounds magical through a guitar amplifier?!"**
   Because a **12-inch guitar speaker cabinet** is a giant natural low-pass filter that drops steeply above **`~5 kHz`** (just like we saw in [Speaker Impedance & Crossovers](speaker-impedance-plots-junior-guide.md))! A diode clipper creates jagged harmonics all the way up to `15 kHz` (`H9, H11, H15`). Your studio monitor faithfully plays every single one of those spiky `10 kHz` buzz tones straight into your ears, whereas a guitar speaker melts everything past `5 kHz` into creamy classic rock! (That's why headphone/direct guitar rigs ALWAYS need a **Cabinet Simulator / IR** after distortion pedals!)

6. **"Wait — in a real `+9 V` battery guitar pedal, why don't the diodes connect directly to `0 V` battery negative like Lab 1's Hard Clipper?"**
   Sharp eye! In Lab 1, our ideal op-amp swung symmetrically around **`0 V`** (`±15 V` style), so the diodes referenced `0 V` ground. In a real single-supply **`+9 V`** pedal, the audio rides on top of **`Vref = +4.5 V`**, so the hard-clipping diodes connect to `Vref` (or sit *after* a DC-blocking coupling capacitor that brings the signal back to `0 V` first)! Otherwise, `+4.5 V` DC would slam the diodes permanently ON and silence the pedal!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Predict each answer in your head before peeking!

**Puzzle 1 (Soft vs. Hard Peak Check):** You strum a guitar chord producing `+0.25 V` peak into a `48×` Silicon clipper (`V_diode ≈ 0.55 V`). Why is the **Soft Feedback** clipper's output peak (`~0.80 V`) slightly **higher** and **rounder** than the **Hard Shunt** clipper's peak (`~0.61 V`)?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

In the **Hard Shunt** clipper, the diodes clamp the output wire straight to ground — so `V_out` is trapped flat at the diode voltage (`~0.61 V`). In the **Soft Feedback** clipper, the op-amp's `−` pin still carries your clean `+0.25 V` input wave (`Gain` never drops below `1×`), so `V_out = V_clean (+0.25 V) + V_diode (+0.55 V) =` **`+0.80 V`**! That clean wave riding on top rounds the corners smoothly!

</details>

**Puzzle 2 (Spot the Harmonic Recipe!):** You look at a pedal's harmonic analyzer and see: `H1 = 1.00 V`, **`H2 = 0.08 V`**, `H3 = 0.22 V`, `H4 = 0.02 V`, `H5 = 0.07 V`. Did this pedal use **Symmetric (`1-vs-1`)** diodes or **Asymmetric (`2-vs-1`)** diodes?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

**Asymmetric (`2-vs-1` or mixed diodes)!** A perfectly symmetric clipper (`1-vs-1` identical diodes) cancels out ALL even harmonics (`H2 = 0.000 V`, `H4 = 0.000 V`). Seeing strong **`H2 = 0.08 V`** immediately proves the top and bottom halves are being clipped unevenly!

</details>

**Puzzle 3 (Tune Your Own Tube Screamer Bass Mod!):** A stock Tube Screamer uses `R_G = 4.7 kΩ` and `C_G = 47 nF` (`f_HP = 720 Hz`). If you double `C_G` to **`94 nF`** (standard `100 nF` mod!), does the bass cutoff move **UP** to `1440 Hz` (thinner) or **DOWN** to `~360 Hz` (fatter bass)?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

It moves **DOWN to `360 Hz` (fatter, thicker bass!)**! Look at `f_HP = 1 ÷ (2π × R_G × C_G)`: because `C_G` is on the **bottom** (denominator) of the fraction, **doubling `C_G` cuts the frequency in HALF** (`720 ÷ 2 = 360 Hz`), letting an entire extra octave of thick lower-midrange guitar chunk get clipped!

</details>

**Puzzle 4 (Pick Your Diode Swap!):** You love your overdrive pedal's tone, but you wish it were **much louder, cleaner on soft picking, and had more dynamic punch** before clipping. Should you swap its Silicon `1N4148` diodes for **Germanium (`1N34A`)** or **Red LEDs (`5 mm`)**?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

**Red LEDs (`5 mm`)!** Germanium (`~0.25–0.30 V`) clips *sooner* and makes the pedal quieter and squishier. Red LEDs (`~1.7–1.9 V`) raise the clipping threshold by nearly **`3×` (`+10 dB`)**, giving you way more clean headroom, volume, and explosive pick dynamics!

</details>

---

## Next Steps
* Want to understand the op-amp feedback math powering these pedals? Read **[Op-Amps, Active Filters & Baxandall Tone Controls](opamp-audio-junior-guide.md)**.
* Wondering why a long `30 ft` guitar cable makes your pickups sound dull before they even reach your pedal? See **[Audio Cables, Ground Loops, Balanced XLR & Hum Hunting](audio-grounding-balanced-hum-junior-guide.md)**.
* Compare diode clipping with real vacuum-tube grid overdrive in **[Tube Guitar Overdrive Lab](tube-guitar-overdrive-junior-guide.md)** and **[Transistor vs. Tube Audio](transistor-vs-tube-audio-junior-guide.md)**.
