# Junior Guide & Lab: Transistor Audio vs. Tube Audio (Real Physics, Pros, Cons & Hybrids)

[Audio circuits](README.md) · [Open Interactive Head-to-Head Lab](../../interactive/transistor-vs-tube-audio-lab.html) · [Power Tubes: Triodes, Pentodes & OPT](../tubes/power-tubes-junior-guide.md) · [Output & Power Transformers Lab](../tubes/tube-output-power-transformer-junior-guide.md) · [Transistor Preamps](transistor-preamp-junior-guide.md) · [Transistor Power Amps & Speakers](transistor-amp-speaker-power-junior-guide.md) · [Speaker Plots & Impedance `Z(f)` →](speaker-impedance-plots-junior-guide.md) · [All 19 Tube Circuit Labs](../tubes/tube-circuits-junior-labs.md)

**Ask ten musicians or audiophiles "Which sounds better — vacuum tubes or
transistors?" and you'll get eleven heated opinions and plenty of myths.**

In SPICE, there is zero guesswork and zero snake oil. Both vacuum tubes and
transistors obey exact, measurable circuit equations. Once you understand **how
they move electrons, how they clip, and how they grip a loudspeaker cone**, the
entire "Tube vs. Transistor" debate turns into clear, practical engineering
trade-offs — and shows you exactly when to choose **Tube**, **Transistor
(BJT / JFET / Class D)**, or a **Hybrid** of both!

> **Compare them live!** Open the offline
> [Transistor vs. Tube Head-to-Head Workbench](../../interactive/transistor-vs-tube-audio-lab.html)
> to drive a **Tube**, a **High-NFB Transistor**, a **Warm JFET**, and a
> **Hybrid Amp** with the exact same signal — watch their transfer curves,
> clipped waveforms, `H2–H9` harmonic spectra, and real resonant `8 Ω` speaker
> frequency response side-by-side!

---

## If You're Still Confused, Start With These Six Sentences

Forget brand names, price tags, and forum arguments for one minute. If the
whole subject feels like static, read only these six sentences first:

1. **A tube and a transistor do the same basic job:** a small input signal at a
   control terminal controls a much larger current flowing through the device.
   Both are *valves*, not magic.
2. **A vacuum tube controls electrons flying through empty space.** A glowing
   heater boils electrons off the cathode; a wire-mesh **grid** controls how
   many electrons reach the high-voltage plate. It needs **`250–450 V`** but
   only **milliamps**, and the glass bottle is fragile and hot.
3. **A transistor controls electrons moving through solid silicon.** In a
   **BJT**, a small base current controls a larger collector current. In a
   **JFET** or **MOSFET**, a gate voltage controls a channel current. It runs
   on **`5–60 V`** and can carry **amps**, so it can drive a speaker directly.
4. **The tube's high voltage / low current is why it needs an output
   transformer (`OPT`).** An `8 Ω` speaker wants roughly `1–10 A` at `10–30 V`;
   a power tube naturally makes `300–400 V` at `50–150 mA`. The `OPT` is an
   electrical gearbox that trades high voltage for high current.
5. **Below clipping, into a flat resistor, tubes and transistors sound
   remarkably similar.** Both are just amplifying voltage. The famous sonic
   differences come from **two measurable things**: (a) how the circuit clips
   when pushed too hard, and (b) how the amplifier's **output impedance** forms
   a voltage divider with a real speaker whose impedance changes with frequency.
6. **"Transistor sound" and "tube sound" are circuit-design choices, not
   chemical properties of silicon or glass.** A high-feedback transistor power
   amp clips sharply and grips a speaker tightly; a single-ended JFET stage can
   clip softly and add warm even harmonics; a tube amp with heavy feedback can
   become clean and tight; and a hybrid amp can combine a tube preamp with a
   transistor output stage.

### Same Three-Terminal Job, Four Different Machines

All four devices below have an input control terminal and a controlled current
path. Only the physics and the numbers change:

| Question | Vacuum Tube (triode) | BJT (`NPN` / `PNP`) | JFET / MOSFET |
| --- | --- | --- | --- |
| **Control terminal** | **Grid** (`G`): voltage controls the electron cloud; almost no grid current at audio frequencies | **Base** (`B`): a small current (`µA–mA`) controls a bigger collector current | **Gate** (`G`): voltage controls a silicon channel; very high input impedance |
| **Controlled path** | **Plate** (`P`) ← **Cathode** (`K`), electrons in vacuum | **Collector** (`C`) ← **Emitter** (`E`), electrons/holes in silicon | **Drain** (`D`) ← **Source** (`S`), electrons/holes in silicon |
| **How the input controls it** | Grid voltage changes the electric field around the cathode | Base current injects carriers into the base region | Gate voltage changes the channel's conductivity |
| **Typical supply** | **`250–450 V` DC** (`B+`) | **`5–48 V` DC** (power amps may use ±15–80 V) | **`5–60 V` DC** (small JFETs often `9–24 V`) |
| **Typical current** | `1–150 mA` | `mA` to `15 A` | `mA` to tens of amps (power MOSFET) |
| **Native output impedance** | High: `700 Ω – 40 kΩ` for a single stage | Low with an emitter follower: `< 0.1 Ω` | Low with a source follower: `< 0.1 Ω` |
| **A real local example** | `ECC83` common-cathode: `250 V`, `~1 mA` idle, voltage gain `~55–60×`, `Z_out ≈ 38 kΩ` | `2N3904` split-`R_E` preamp: `12 V`, `I_C ≈ 1.38 mA`, gain `17.9×` (`~25 dB`), `Z_out ≈ 4.7 kΩ`, THD `< 0.15%` | `J2N5457` stage: `12 V`, `~1.6 mA` idle, square-law soft curve; an `NPN/PNP` emitter follower at `±15 V` gives gain `≈ 1×` and `Z_out < 0.1 Ω` |
| **Connecting to an `8 Ω` speaker** | Needs an `OPT` to transform high voltage / low current into low voltage / high current | Emitter-follower output stage drives `4–8 Ω` directly | Source-follower / power stage drives `4–8 Ω` directly |
| **Typical curve shape** | Gentle power law, naturally asymmetric → soft knee | Exponential; inside a high-NFB amplifier it stays linear until the rail and then clips flat | JFET square law → soft, triode-like; power MOSFET is linear when wrapped in feedback |

### What "Transistor vs. Tube" Is NOT

- **Not "digital vs. analog."** Both tubes and transistors are analog devices.
  Even a Class D amplifier is an analog switching amplifier, not a digital
  computer.
- **Not "tubes always distort and transistors always sound sterile."** Below
  clipping, both can be clean (`< 0.1%` THD). Good tube stages can be clean;
  badly designed or overdriven transistor stages can be harsh.
- **Not "more watts always means louder."** A clean RMS watt is always
  `1 V × 1 A`. Guitarists often perceive a `30 W` tube amp as loud as a much
  bigger solid-state amp because its soft clipping stays musical when pushed,
  whereas a high-feedback solid-state amp must usually stay below its rail
  ceiling.
- **Not "silicon cannot make even harmonics."** A `JFET` or an asymmetric
  single-transistor stage can produce plenty of warm `H2`. The harsh odd-harmonic
  "brick-wall" sound happens when a *symmetric high-feedback circuit* slams into
  both supply rails equally.
- **Not "tubes are always better for bass."** The opposite is usually true for
  subwoofers and studio monitors: a low-impedance transistor amp grips a
  speaker cone tightly and stays flat down to DC. A tube amp's higher output
  impedance deliberately lets the speaker's bass resonance rise a little.

### Ask These Three Questions Every Time

Whenever you read a claim about "tube sound" or "transistor sound," ask:

1. **Is the amplifier clean or clipping?** If it is clean and the load is a
   flat dummy resistor, the two technologies are very hard to tell apart.
2. **Is the load a flat resistor or a real loudspeaker?** A real speaker's
   impedance is `~30 Ω` at its `65 Hz` bass resonance and `~6.5 Ω` in the
   midrange — so the amplifier's `Z_out` becomes an accidental tone control.
3. **What is the circuit design around the device?** Negative feedback, output
   impedance, supply rails, and biasing determine whether a transistor amp is
   "surgical clean," "soft and warm," or "harsh when clipped." The device alone
   does not choose the sound.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Forget internet flame wars, `$500` golden power cords, and mysterious phrases
like "velvety micro-dynamics." Pull up a chair at the kitchen table — in three
minutes you are going to understand the **real, physical difference** between a
vacuum tube and a transistor better than 95% of audio forums!

First, what are these two parts *physically made of*?

1. **A Vacuum Tube = A Tiny Glowing Light Bulb With a Screen Door Inside:**
   Inside a sealed glass bottle with all the air sucked out (empty vacuum!), a
   glowing orange heater boils a cloud of electrons off a hot metal strip (the
   **Cathode**) — just like steam rising off a boiling kettle! At the top sits
   a metal **Plate** pulled to a scary high voltage (`+250 V` to `+450 V`) that
   attracts those electrons across the empty space. Right in the middle hangs a
   wire mesh **Grid** (a screen door). Wiggle a tiny musical voltage onto that
   screen door, and you smoothly control the whole cloud of electrons flying
   past! Because it's a squishy cloud flying through empty space, pushing a tube
   too hard feels like **squeezing a soft rubber nerf ball** — gradual,
   stretchy, and forgiving!
2. **A Transistor = A Microscopic Solid Silicon Sandwich:**
   No glowing heater, no fragile glass, no empty vacuum, no `400 V` shock
   danger! A transistor (`BJT`, `JFET`, or `MOSFET`) is a speck of solid silicon
   crystal engineered so a tiny whisper of voltage or current at its control
   leg opens a massive low-voltage highway (`5 V` to `60 V`, carrying `1` to
   `15` amps!). Because modern solid-state amps pack enormous gain and wrap a
   strict electronic "cruise control" (negative feedback) around it, they stay
   **microscopically accurate** (`0.005%` error!) right up to the power-supply
   ceiling — and then stop DEAD FLAT against a **brick wall**!

Now here is the single "AHA!" sentence that ends 50 years of arguing:

> **People only argue about Tubes vs. Transistors because they mix up TWO
> completely different jobs: a *Transparent Window* vs. a *Musical Paintbrush*!**
> - When you mix a song in a studio or play deep subwoofer bass in your living
>   room, you want a **crystal-clear window** — zero extra color, razor-tight
>   bass, cool efficiency, and dead truth. **Transistors & Class D win easily!**
> - When you plug an electric guitar into a blues/rock amplifier — or listen to
>   jazz on a classic speaker that loves a warm bass hug — you WANT a **musical
>   paintbrush** that softly rounds peaks, adds subtle octave overtones, and lets
>   the speaker breathe! **Vacuum Tubes (or JFETs / Hybrids / SPICE DSP!) shine!**

Picture all three real-world amplifier families side by side:

```text
  1) FULL VACUUM TUBE AMP ("Warm Paintbrush — Heavy Iron!")
     [ Guitar / Line ] -> [ ECC83 Tube Preamp ] -> [ EL34 Tubes ] -> [ Heavy OPT Iron ] -> [ 8 Ω Speaker ]
       (Needs heavy 3-winding iron Power Transformer + glowing 6.3 V heaters + lethal 350 V B+!)

  2) FULL TRANSISTOR AMP ("Crystal Window — Zero Heavy Iron!")
     [ Guitar / Line ] -> [ BJT/Op-Amp/JFET Pre ] -> [ NPN+PNP or Class D ] -------------> [ 8 Ω Speaker ]
       (Runs cool on touch-safe 12-48 V SMPS brick or batteries! Iron grip DF > 150!)

  3) HYBRID AMP ("Best of Both Worlds!")
     [ Guitar / Line ] -> [ ECC83 Tube Preamp ] -> [ JFET Buffer ] -> [ NPN+PNP OTL ] ---> [ 8 Ω Speaker ]
       (Real glowing tube warmth up front + light, transformerless transistor muscle at the speaker!)
```

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every letter, shorthand, and audio buzzword in this guide is decoded right here
in plain kitchen-table English:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`B+`** | The high-voltage positive DC rail inside a vacuum-tube amp (usually `+250 V` to `+450 V` — **lethal!**). | A high-pressure industrial steam boiler compared to a transistor's garden hose. |
| **`OPT` & `PT`** | **O**utput **T**ransformer (matches high-voltage tubes to an `8 Ω` speaker) and **P**ower **T**ransformer (steps wall power up/down). | Two heavy cast-iron gearboxes bolted inside every classic tube amp. |
| **`OTL`** | **O**utput **T**ransformer**L**ess — driving a speaker directly with transistors (zero heavy `OPT`!). | A direct-drive electric bike with no heavy gears. |
| **`BJT`** | Bipolar Junction Transistor (`NPN` / `PNP`) — the workhorse silicon transistor in HiFi Class AB amps. | A precision hydraulic power-steering valve. |
| **`JFET`** | Junction Field-Effect Transistor (`J201`, `2N5457`) — a voltage-controlled silicon cousin to a vacuum triode! | A smooth, springy silicon valve that bends signals almost like a glowing glass tube. |
| **`MOSFET`** | Metal-Oxide-Semiconductor Field-Effect Transistor — super-fast voltage-controlled power transistor. | A feather-touch industrial power switch. |
| **`Class AB` / `Class D`** | **Class AB** = smooth continuous analog push-pull; **Class D** = ultra-fast `300–500 kHz` ON/OFF switching (`PWM`) smoothed by a tiny filter (`90%` cool efficiency!). | Smooth dimmer slider (`AB`) vs. blinking a flashlight `400,000` times/sec (`D`). |
| **`NFB`** | **N**egative **F**eedback — feeding a small copy of the output back to the input upside-down to automatically erase distortion and lower `Z_out`! | Cruise control on a car: if a hill slows you down, it automatically adds gas to hold dead-steady speed! |
| **`dB` (Decibel)** | A handy ear-friendly loudness ratio scale! **`+1.5 to +2 dB`** = clearly audible warm boost; **`+3 dB`** = `2×` power; **`+6 dB`** = `2×` voltage; **`+20 dB`** = `10×` voltage (`50 dB` = `316×`!). | Ear-scale steps: instead of saying "1.28× taller wave," engineers say "+2.15 dB!" |
| **`THD`** | **T**otal **H**armonic **D**istortion — percentage of extra overtones created by clipping or nonlinearity (`0.01%` = invisible; `6%` = warm guitar crunch; `22%` = heavy overdrive!). | How much extra "flavor" or "grit" was added on top of a pure sine note. |
| **`H1` (Fundamental)** | The original pure musical note you played (say, concert **A = `440 Hz`** or test tone **`1,000 Hz`**). | The main singer singing the actual melody note. |
| **`H2` (2nd Harmonic)** | Exactly **`2×` the frequency** (`880 Hz` for A4) — **one exact musical octave higher!** Created whenever top and bottom halves of a wave bend *asymmetrically* (tubes & JFETs!). | A choir partner singing the exact same melody smoothly one octave higher — lush, fat, and musical! |
| **`H3` (3rd Harmonic)** | **`3×` the frequency** (`1,320 Hz` — an octave + a musical fifth!). Created when top and bottom clip *symmetrically*. Gives crunchy rock punch in small amounts. | A power chord harmony — punchy and edgy! |
| **`H5, H7, H9`** | High-order odd harmonics (`5×, 7×, 9×` the note!) — out-of-tune with normal musical chords! Created by razor-sharp **flat corners** on brick-wall clipping. | Angry "bees in a tin can" buzz! |
| **`Z_out` & `Z_spk`** | Amplifier output impedance (`Z_out`) and real loudspeaker impedance (`Z_spk`, which changes wildly with frequency — NOT a flat `8 Ω`!). | How stiffly the amp holds voltage (`Z_out`) vs. how hard the speaker pushes back (`Z_spk`). |
| **`DF` (Damping Factor)** | **`DF = 8 Ω / Z_out`**. `DF = 160` (`Z_out = 0.05 Ω`) = iron-fisted transistor grip; `DF = 3.2` (`Z_out = 2.5 Ω`) = springy tube grip! | Short solid steel leash (`DF = 160`) vs. stretchy bungee leash (`DF = 3.2`). |
| **`f_0` (`65 Hz`)** | The speaker cone's natural mechanical "boing!" bass bounce frequency (where its electrical impedance spikes up to `30 Ω`!). | Pushing a child on a playground swing at its exact natural rhythm. |
| **`R_m / L_m / C_m`** | Three SPICE circuit parts wired in parallel to imitate a speaker cone's physical mass, rubber surround springiness, and friction! | A virtual "mass-on-a-spring" made out of electrical symbols so SPICE hears a real speaker! |
| **`L_vc`** | Voice-coil inductance (`0.6 mH`) — natural coil magnetism inside the speaker that makes impedance climb at high treble frequencies. | Inertia resisting super-fast back-and-forth shaking. |
| **`Sag`** | Gentle power-supply voltage dip when a tube amp's rectifier works hard on a big guitar strum — feels like natural compression! | House lights dimming for half a second when the big air conditioner kicks on. |
| **`ABX` Blind Test** | A fair listening test where you hear Amp A, Amp B, and Mystery Amp X (randomly A or B) without peeking, to separate real physics from placebo! | Tasting Coke vs. Pepsi blindfolded so the label color can't fool your brain. |
| **`Darlington Pair`** | Two transistors chained together so their current gains **multiply** (`200 × 100 = 20,000×`!), letting a delicate preamp drive an `8 Ω` speaker with near-zero loading! | Two levers linked together: a pinky tap moves a boulder! |
| **`V_TO` (JFET Pinch-Off)** | The negative Gate voltage (`−1.8 V` on `J2N5457`) that pinches the JFET's silicon channel completely shut (just like a tube grid's cutoff voltage!). | Stepping firmly on a garden hose until water stops completely. |

</details>

---

## Visual Summary: How to Read the Four Graphs

Before the equations, look at the big picture. The figure below is the whole
guide in four panels:

![Four-panel transistor-vs-tube graph: panel 1 shows transfer curves for a soft asymmetric tube, a soft square-law JFET, and a flat-topped high-feedback solid-state amplifier; panel 2 shows the same overdriven sine wave with rounded tube peaks, a JFET curve, and a flat-topped solid-state waveform; panel 3 shows exact SPICE harmonics H2, H3, H5, and H7 for the tube, JFET, and high-feedback solid-state clamp; panel 4 shows how the 65 Hz speaker bass lift grows with amplifier output impedance Z_out.](../../figures/transistor-vs-tube-transfer-waveforms-plot.svg)

**Color key used everywhere in this guide and in the lab:**

- **Orange = tube / tube-like soft curve** (including the JFET and hybrid
  *challenger* curves in the interactive lab).
- **Indigo dashed = JFET** (silicon square-law soft knee).
- **Teal dashed = high-NFB solid-state brick-wall amp** (clean below clipping,
  then flat-topped at the supply rails).
- **Grey dashed = the original input sine wave** (for comparison in Panel 2).

Read the four panels like this:

| Panel | What the axes mean | What you should notice | What it means in plain English |
| --- | --- | --- | --- |
| **1. Transfer curve** | Input signal on the bottom (`x`), output on the side (`y`) | A straight line is clean; a rounded top is soft clipping; a flat top is hard clipping; a lopsided curve is asymmetric | **Curve shape creates the harmonic recipe.** A lopsided/rounded curve makes warm even `H2`; an equally flat top and bottom makes odd `H3/H5/H7`. |
| **2. Overdriven wave** | One `1 kHz` sine cycle (`0°–360°`), pushed to `145%` of the clean ceiling | The orange tube wave is rounded and slightly lopsided; the teal solid-state wave is chopped flat on both top and bottom; the grey input is the original sine | **Same input, different clipping shape.** This is what a scope would show if you pushed each amplifier into overdrive. |
| **3. Exact SPICE harmonics** | Bars are `H2, H3, H5, H7` as **% of the original `1 kHz` fundamental** (`H1`), measured by `.FOUR` in Lab A | Tube: `H2 = 5.23%`, `H5 = 0.34%`. JFET: `H2 = 9.42%`, `H5 = 1.69%`. Brick-wall solid-state: `H2 ≈ 0%`, `H3 = 22.04%`, `H5 = 4.09%` | **You can measure "warm" vs "harsh" with numbers.** Warmth is not a feeling in the wire; it is a harmonic spectrum. The exact numbers are from SPICE, not guessed. |
| **4. Damping vs `Z_out`** | Amplifier output impedance `Z_out` in ohms (`x`) vs. how much the speaker's `65 Hz` bass rises relative to `400 Hz` (`y`) | At `Z_out = 0.05 Ω` (transistor), bass lift is `+0.05 dB` (flat). At `Z_out = 2.5 Ω` (tube), bass lift is `+2.15 dB`. The curve climbs as `Z_out` increases | **Even at clean volume, `Z_out` forms a voltage divider with the real speaker's changing impedance.** With a flat dummy resistor there is no tilt; with a real speaker the tube's higher `Z_out` becomes a gentle bass/treble "voicing" control. |

> **Important:** the interactive workbench uses simplified live curve shapes
> so the sliders respond instantly. The exact harmonic bars in Panel 3 and the
> SPICE `.FOUR` numbers in Section 6 come from the full SPICE circuits (Koren
> `ECC83` tube, `J2N5457` JFET, and diode rail clamp). Both tell the same
> physical story; don't worry if the workbench's live `H2` percentage differs
> slightly from the SPICE value at the same drive.

> **What this figure does NOT say:** it does not say every transistor is the
> teal curve. The teal curve is a *high-negative-feedback amplifier hitting its
> supply rails*. A simple JFET stage or a single-transistor stage without heavy
> feedback can be soft and asymmetric, like the indigo/orange curves. The
> circuit around the device matters as much as the device itself.

---

## 1. Everyday Intuition: Rubber Bumpers, Concrete Walls & Holding a Dog on a Leash

Cut through 50 years of internet arguments with just **two crystal-clear physical images**:

1. **Overdrive Clipping = Rubber Bumper (Tube / JFET) vs. Concrete Wall (High-NFB Transistor):**
   * Push a **vacuum tube** (or a **JFET**) past its comfort zone and it leans into a **thick rubber bumper** — slowing down gradually, rounding off wave tips smoothly, and adding mostly **warm 2nd harmonic (`H2`, one musical octave up — like an acoustic chorus!)**.
   * Push a **high-feedback solid-state power amp** past its supply rails and it stays razor-clean at `0.005%` THD all the way to `98%`... then slams straight into a **concrete wall**! Those razor-sharp flat corners spray harsh **5th, 7th, and 9th odd harmonics** — the notorious "bees-in-a-can" solid-state buzz.
2. **Damping Factor = Bungee Leash (Tube `DF = 3`) vs. Solid Steel Bar (Transistor `DF = 160`):**
   * A loudspeaker cone is a heavy mass on a bouncy spring (`65 Hz` resonance). A **transistor amp** (`Z_out = 0.05 Ω`) grips the cone with a **solid steel bar** — when the kick drum stops, the cone freezes instantly (**tight, surgical, deep bass**).
   * A **tube amp** (`Z_out = 2.5 Ω`) holds the cone on a **springy bungee leash** — letting the cone's `65 Hz` bass peak and treble rise lift naturally by **`+1.5 to +2.5 dB`** even at whisper-quiet clean volume (**lush, warm, "blooming" 3D sound!**).

> **Worked Example 1 — Why the *Exact Same* Bookshelf Speaker Sounds Warmer on a Tube Amp (Even Clean!):**
> Use the real speaker model from our SPICE Lab B: `R_e = 6.4 Ω`,
> `L_vc = 0.6 mH`, and a mechanical bass resonance at `65 Hz`. It measures
> **`≈ 6.47 Ω`** at `400 Hz` midrange and climbs to **`≈ 30.4 Ω`** at its
> `65 Hz` bass resonance:
> * **On a Transistor Amp (`Z_out = 0.05 Ω`):** Midrange gets
>   `6.47 / 6.52 = 99.2%`; `65 Hz` bass gets `30.4 / 30.45 = 99.8%` →
>   difference = **`+0.05 dB`** (completely flat!).
> * **On a Tube Amp (`Z_out = 2.5 Ω`):** Midrange gets
>   `6.47 / 8.97 = 72.1%`; `65 Hz` bass gets `30.4 / 32.9 = 92.4%` →
>   difference = **`+2.15 dB` of FREE warm bass lift!** No mystery — pure
>   Ohm's law!

### Zero-Skipped-Steps Arithmetic Check for Worked Example 1!

If you ever wondered *"Wait, how did `6.47`, `30.4`, and `2.5` turn into
`72.1%` and `+2.15 dB`?"*, look how tiny and simple those four steps are! The
amp's internal impedance (`Z_out`) and your speaker (`Z_spk`) are literally just
**two resistors sharing the same voltage** (a plain voltage divider!):

```text
  [ Amp Internal Voltage: 1.000 V ] ---> [ Z_out ] ---> (Speaker Voltage V_spk) ---> [ Z_spk ] ---> 0 V

  Voltage reaching speaker = 1.000 V × Z_spk / (Z_out + Z_spk)

  --- ON THE TUBE AMP (Z_out = 2.5 Ω) ---
  At 400 Hz midrange (speaker ≈ 6.47 Ω):
    Total ohms = 2.5 + 6.47 = 8.97 Ω
    Speaker share = 6.47 / 8.97 = 0.721 V  (72.1% of the amp's voltage!)

  At 65 Hz bass bounce (speaker climbs to ≈ 30.4 Ω!):
    Total ohms = 2.5 + 30.4 = 32.9 Ω
    Speaker share = 30.4 / 32.9 = 0.924 V (92.4% of the amp's voltage!)

  How much taller is the 65 Hz bass wave than the 400 Hz midrange wave?
    Ratio = 0.924 / 0.721 = 1.281x taller wave!
    In decibels: 20 × log10(1.281) = 20 × 0.1076 = +2.15 dB!  (Noticeable warm bass hug!)
```

Now repeat with the **Transistor Amp (`Z_out = 0.05 Ω`)**: `6.47 / 6.52 = 0.992`
vs. `30.4 / 30.45 = 0.998` → ratio is `1.006×` → **`+0.05 dB`** (totally
inaudible, ruler-flat!). No magic fairy dust — literally grade-school division!
These are the exact same values SPICE Lab B prints (`+0.05 dB` vs. `+2.15 dB`).

> **Worked Example 2 — Which Should *You* Choose? (Three Real-World Scenarios):**
> * **Living-room subwoofer or studio mixing monitors:** **Transistor / Class-D wins hands down** — you want `0 Hz` DC reach, `DF > 150` tight bass control, `0.01%` truth, and cool efficiency.
> * **Blues / classic rock electric guitar amp (`15–50 W`):** **Vacuum Tube (or Hybrid / JFET + SPICE DSP)** shines because dynamic pick-sensitive soft overdrive and rectifier sag are *part of the musical instrument*!
> * **Your first hands-on DIY hardware build:** **Transistor / Op-Amp / JFET (`9–24 V`)** is touch-safe, cheap, and teaches all the same gain & biasing principles without lethal `350 V` DC rails!

### The Core Physics: High-Voltage Valve vs. Low-Voltage Silicon

At the circuit level, almost every practical difference between tube audio and
transistor audio flows directly from **four physical contrasts**:

| Physics & Architecture | Vacuum-Tube Audio (`ECC83`, `EL34`, `300B`) | Transistor / Solid-State Audio (`BJT`, `JFET`, `MOSFET`) |
| --- | --- | --- |
| **Operating voltage & current** | **High voltage (`200–450 V`)**, low current (`1–150 mA`) | **Low voltage (`5–60 V`)**, **high current (`1 mA – 15 A`!)** |
| **Complementary polarity?** | **No!** Electrons only flow cathode → plate (`N`-only) | **Yes!** Matched **`NPN + PNP`** & **`NMOS + PMOS`** pairs |
| **Native output impedance** | High (`700 Ω – 40 kΩ`) → **needs Output Transformer (`OPT`)** | Ultra-low (`< 0.1 Ω` Emitter Follower) → **NO `OPT` needed!** |
| **Transfer curve** | Gentle power law (`I_p ∝ V^1.3–1.5`) → **soft knee** | BJT: steep exponential (`e^(V/V_T)`) · JFET: **warm square-law** |
| **Heaters & warm-up** | Glowing `6.3 V` filaments (`20–45 s` warm-up, constant heat) | **Instant-on**, zero filament power |
| **Power supply** | Heavy `50/60 Hz` 3-winding iron `PT` (`HV + 6.3 V + 5 V`) | Compact linear `PT`, **isolated `SMPS` brick**, or **batteries**! |

![Three-row architecture diagram comparing a classic high-voltage iron-transformer vacuum-tube amplifier, a transformerless solid-state amplifier, and a hybrid tube-preamp plus solid-state power amplifier.](../../figures/transistor-vs-tube-architecture-diagram.svg)

**How to read the architecture diagram:**

- **Row 1 (all-tube):** A small `ECC83` preamp boosts voltage, power tubes
  (`EL34`, `300B`) swing high voltage at modest current, and the **`OPT`**
  transforms that swing down to speaker voltage while transforming current up.
  A separate heavy power transformer (`PT`) supplies `B+`, `6.3 V` heaters, and
  rectifier power.
- **Row 2 (solid-state):** A low-voltage preamp feeds a direct-coupled
  `NPN/PNP` or Class D output stage. Because the output stage can supply amps at
  low voltage with `< 0.05 Ω` output impedance, it drives `4–8 Ω` directly — no
  `OPT`, no glowing heaters, and a compact `SMPS` or battery can power it.
- **Row 3 (hybrid):** A real tube preamp (making the soft harmonics) feeds a
  solid-state output stage (supplying the speaker current). The tube side stays
  high-impedance and low-current; the transistor side handles the heavy speaker
  load.

> **Worked Example 3 — Same `10 W`, Two Completely Different Electrical Gearboxes:**
> Suppose both amplifiers deliver **`10 W` RMS into an `8 Ω` speaker**. What
> voltage and current does the speaker actually need?
>
> ```text
> V_rms = √(P × R) = √(10 × 8) = √80 = 8.94 V rms
> V_pk  = 8.94 × 1.414        = 12.65 V peak
> I_rms = V_rms / R = 8.94 / 8 = 1.12 A rms
> I_pk  = 12.65 / 8             = 1.58 A peak
> Check: P = V_rms × I_rms = 8.94 V × 1.12 A = 10.0 W
> ```
>
> - **Transistor path (direct drive):** the output stage must deliver
>   `12.65 V` peaks and `1.58 A` peaks directly into `8 Ω`. That is why a
>   `10 W` solid-state amp might run from `±18–24 V` rails and use power
>   transistors rated for several amps — it needs voltage headroom and current,
>   but no transformer.
> - **Tube path (EL34 + `2.5 kΩ` output transformer):** suppose the EL34 wants
>   to see a `2.5 kΩ` primary load. The required turns ratio is:
>
>   ```text
>   N = N_primary / N_secondary = √(Z_primary / Z_speaker)
>     = √(2500 / 8) = √312.5 ≈ 17.7 : 1
>   ```
>
>   So at the primary, the same `10 W` appears as:
>
>   ```text
>   V_primary_rms = 8.94 V × 17.7 = 158 V rms   (224 V peak!)
>   I_primary_rms = 1.12 A / 17.7 = 63.2 mA rms (89.4 mA peak!)
>   Check: V × I = 158 V × 0.0632 A = 10.0 W
>   ```
>
> **Takeaway:** the speaker still gets `12.65 V` peak and `1.58 A` peak; the
> `OPT` does not create power. It is a gearbox: `224 V × 89 mA` on the tube
> side becomes `12.65 V × 1.58 A` on the speaker side. A power tube is happy
> with high voltage and small current; a speaker wants low voltage and large
> current. The transformer matches the two.

---

## 2. Inside Transistor Audio: Four Different Silicon Personalities!

Saying "transistor audio" is a bit like saying "wheeled vehicles" — it lumps a
Formula 1 race car, a cozy vintage convertible, a dump truck, and a silent
electric Tesla into one bucket! Beginners often judge ALL transistors by one
cheap, harshly clipping practice amp, when solid-state silicon actually comes in
**four completely distinct musical personalities**:

1. **BJT Class AB (`2N3904`, `TIP31/32`, `2SC5200/2SA1943`) — *The Precision Bullet Train*:**
   The classic HiFi receiver, studio monitor, and PA workhorse. Huge open-loop
   gain wrapped in global negative feedback (`30–60 dB`) achieves astonishing
   clean specs (**`0.005% – 0.05%` THD**, `5 Hz – 100 kHz` flat, Damping Factor
   `> 150`). Glass-clean and faithful — just keep it below its supply-rail
   ceiling! See the [Transistor Preamp Guide](transistor-preamp-junior-guide.md)
   and [Transistor Power Amp Guide](transistor-amp-speaker-power-junior-guide.md).
2. **JFET Analog (`J201`, `2N5457`, `LSK170`) — *The Vintage Convertible (Tube's Solid-State Twin!)*:**
   **The closest solid-state cousin to a vacuum triode!** High `1 MΩ` gate
   input impedance (ideal for electric guitar and piezo pickups — never dulls
   your treble!) and a smooth square-law curve (`I_D ∝ (1 − V_GS/V_P)²`) that
   produces warm, musical **2nd-harmonic (`H2`)** overdrive — widely used in
   boutique guitar pedals ("amp-in-a-box" pedals!) and studio preamps.
3. **MOSFET Linear (`IRFP240`, `2SK1058`) — *The Heavy-Duty Tow Truck*:**
   Voltage-controlled like tubes, fast, rugged, and immune to BJT thermal
   runaway (lateral audio MOSFETs naturally ease off their current as they get
   hot!). Loved in big pro PA amplifiers and boutique Class A HiFi blocks.
4. **Class D Switching (`TPA3116`, `Hypex`, `Purifi`) — *The Modern Electric Car*:**
   Turns MOSFETs rapidly ON/OFF (`300–500 kHz` PWM) through a tiny LC filter to
   hit **`88–94%` efficiency** — delivering `50–500 W` from a tiny cool box
   powered by a lightweight isolated `SMPS` brick or battery! Modern top-tier
   Class D amps measure cleaner than almost any linear amplifier ever built.

---

## 3. Why Do Tubes and Transistors Sound Different? (Two Measurable Reasons!)

When BOTH a tube amp and a transistor amp play **below clipping into a pure
`8 Ω` dummy resistor** with flat frequency response, blind ABX listening tests
show they are **shockingly hard to tell apart!**

So where does the famous real-world difference actually come from? **Two
100% measurable physical mechanisms:**

### Reason 1: Soft-Knee Overdrive & Dynamic Sag vs. Brick-Wall Clipping

- **Vacuum Tube Pushed Hard:** Because tubes have a gentle `V^1.35` curve and
  modest negative feedback (`0–12 dB`), pushing a tube past clean headroom
  rounds the peaks smoothly (**soft knee**). As shown in **Panel 3 of the Visual
  Summary above** (and the exact SPICE bars in Lab A below), distortion energy
  concentrates in **warm even `H2`** (one musical octave up!) and **low-order
  `H3`**, while harsh high-order harmonics (`H5, H7, H9`) drop off rapidly! Add
  **rectifier power-supply sag** ([Lab 8](../tubes/tube-power-supply-sag-junior-guide.md))
  and **blocking-cap recovery bloom** ([Lab 14](../tubes/tube-blocking-distortion-junior-guide.md)),
  and a guitar amp literally breathes under your fingers.
- **High-NFB Solid-State Power Amp Pushed Hard:** `50 dB` of global negative
  feedback keeps distortion near **`0.005%`** all the way up to `98%` of the
  `±V` supply rail — and then hits the rail like a **concrete brick wall**!
  Sharp flat corners spray energy across **harsh high-order odd harmonics
  (`H5, H7, H9, H11`)** that ears immediately hear as buzzy solid-state grit.
- **How good solid-state guitar amps solve this:** Never clip the final power
  rails! Instead, place **soft diode clippers** (like a Tube Screamer), **JFET
  stages**, or **real-time SPICE/DSP tube models** ahead of a clean, high-headroom
  transistor power stage!

> **Important nuance — "harsh clipping" is circuit design, not "silicon."**
> The teal brick-wall curve in Lab A is a deliberate model of a high-feedback
> power amplifier whose output cannot exceed its `±8.5 V` supply rails. A
> single JFET stage (indigo) or a simple BJT gain stage without heavy global
> feedback has a curved/asymmetric transfer characteristic and can produce
> plenty of warm `H2`. Conversely, a tube amplifier with heavy negative
> feedback can stay very clean until it clips and then clip fairly sharply.
> When someone says "transistors sound harsh," translate it to: *"this
> particular high-feedback transistor amplifier is being driven into its supply
> rails."*

### Reason 2: Damping Factor (`DF`) & Real Loudspeaker Voicing (Even at Clean Volume!)

A real `8 Ω` loudspeaker is **not** a flat `8 Ω` resistor: its impedance surges
up to **`25–40 Ω`** at its mechanical bass resonance (`f_0 ≈ 60–75 Hz`), and
rises again in the treble due to voice-coil inductance (`L_vc ≈ 0.5–1.0 mH`).

Because the amplifier's output impedance `Z_out` forms a voltage divider with
the speaker (`V_spk = V_amp × Z_spk / (Z_out + Z_spk)`):

- **Transistor Amp (`Z_out ≈ 0.05 Ω` → `DF = 160`):** Ignores speaker impedance
  swings completely → **razor-flat response (`+0.05 dB` at `65 Hz` vs. `400 Hz`)**
  and iron-fisted electromagnetic braking of the bass cone (**tight, deep,
  surgical bass!**).
- **Tube Amp (`Z_out ≈ 2.5 Ω` → `DF = 3.2`):** Automatically delivers **`+1.5`
  to `+2.5 dB` more voltage** right at the speaker's `65 Hz` bass resonance AND
  in the upper treble where `L_vc` rises! Even at whisper-quiet clean volume,
  that gentle "smiley-curve" impedance voicing gives speakers an unmistakably
  **warm, lively, three-dimensional tube presence**!

![Two-panel damping plot: left panel shows a real 8-ohm speaker's impedance rising to about 30 ohms at 65 Hz and falling to about 6.5 ohms at 400 Hz before climbing again in the treble; right panel shows normalized speaker response, with a tube amplifier at Z_out=2.5 ohms producing a +2.15 dB lift at 65 Hz while a transistor amplifier at 0.05 ohms stays essentially flat at +0.05 dB.](../../figures/transistor-vs-tube-physics-plot.svg)

**How to read the damping graph above:**

- **Left panel — the speaker is not `8 Ω` at every frequency.** The orange
  curve is the magnitude of `Z_spk(f)`. It peaks near **`30 Ω` at `65 Hz`**
  (the cone's mechanical bass resonance), drops to **`≈ 6.5 Ω` at `400 Hz`**,
  and climbs again above a few kHz because the voice coil is an inductor
  (`L_vc = 0.6 mH`). The dashed horizontal line is the imaginary "flat `8 Ω`"
  speaker many beginners assume.
- **Right panel — only `Z_out` changed.** Both curves use the exact same
  speaker and are normalized to `0 dB` at `400 Hz`. The teal dashed curve
  (`Z_out = 0.05 Ω`, `DF = 160`) stays near `0 dB` (a tiny `+0.05 dB` bump at
  `65 Hz`). The orange curve (`Z_out = 2.5 Ω`, `DF = 3.2`) rises to `+2.15 dB`
  at `65 Hz` and also lifts slightly in the high treble where `L_vc` raises
  `Z_spk`.
- **Why a flat dummy resistor hides this:** if `Z_spk` were truly `8 Ω` at every
  frequency, the voltage divider `Z_spk / (Z_out + Z_spk)` would be the same at
  every frequency. The tube amp would be quieter overall (more voltage lost
  inside `Z_out`), but it would **not** tilt the tone. The tone tilt only
  appears when a *frequency-dependent* real speaker meets a non-zero `Z_out`.

### Worked Example 4 — Turn Harmonic Percentages Into Real Frequencies

The `.FOUR` numbers in Lab A can look abstract. Pick a **`1 kHz` test tone**:
the fundamental `H1` is `1,000 Hz`, and harmonic `Hn` is simply `n × 1,000 Hz`.
Here are the exact SPICE Lab A values side by side:

| Harmonic | Frequency for a `1 kHz` tone | Musical distance from `H1` | Tube `ECC83` | JFET `J2N5457` | High-NFB solid-state |
| --- | --- | --- | ---: | ---: | ---: |
| **`H1`** (fundamental) | `1.00 kHz` | The note itself | `100%` | `100%` | `100%` |
| **`H2`** | `2.00 kHz` | **1 octave** | `5.23%` | `9.42%` | `0.00%` |
| **`H3`** | `3.00 kHz` | 1 octave + fifth | `3.35%` | `3.19%` | `22.04%` |
| **`H4`** | `4.00 kHz` | 2 octaves | `0.41%` | `2.40%` | `0.00%` |
| **`H5`** | `5.00 kHz` | 2 octaves + major third | `0.34%` | `1.69%` | `4.09%` |
| **`H7`** | `7.00 kHz` | 2 octaves + minor seventh | `0.23%` | `0.51%` | `1.71%` |
| **`H9`** | `9.00 kHz` | 3 octaves + major second | `0.17%` | `0.16%` | `2.12%` |
| **`THD`** (total) | — | Combined distortion energy | **`6.25%`** | **`10.43%`** | **`22.58%`** |

- `H2` is an exact **octave** above the note, which is why a small amount
  sounds thick, consonant, and "warm."
- `H3` adds a fifth above the octave — punchy in small amounts, hollow or
  boxy when huge.
- `H5, H7, H9` are progressively higher, clashing intervals — the "fizz" or
  "bees in a tin can" when they dominate.
- **`THD` is one combined number:** mathematically it is roughly
  `√(H2² + H3² + H4² + ...) / H1 × 100%`. It tells you *how much* distortion
  there is, but **not which harmonics**. Two amps can both measure `5%` THD
  and sound completely different: `5%` mostly `H2` sounds warm, while `5%`
  mostly `H7/H9` sounds harsh. That is why the tube's `6.25%` THD and the
  brick-wall solid-state's `22.58%` THD are not interchangeable numbers.

---

### Slow-Motion Freeze-Frame #1: Follow ONE Loud Note Through Tube vs. JFET vs. Brick-Wall Solid-State!

Let's hit **PAUSE** on time and compare all three circuits from SPICE Lab A
side-by-side so you can *literally see* with your own eyes why a tube and JFET
sound warm while a rail-clamped transistor amp sounds buzzy!

#### Freeze-Frame (a): Complete Silence / Idle (`0 V` Input)
- **1. Koren `ECC83` Tube Stage (`+250 V` `B+`):**
  - About **`1.0 mA`** of steady idle current flows from `+250 V` down through
    the `100 kΩ` plate resistor `RP_T`, dropping `1.0 mA × 100 kΩ = 100 V`!
  - So the plate `pt` rests calmly around **`+150 V`** (`250 − 100 = 150 V`),
    and the cathode `kt` sits at `1.0 mA × 1.5 kΩ = +1.5 V` (making the Grid
    `−1.5 V` below the Cathode — its cozy self-bias sweet spot!).
  - The output coupling cap `CC_T (100 nF)` blocks the `+150 V` DC completely,
    so `out_tube = 0.00 V`!
- **2. Warm `J2N5457` JFET Stage (`+12 V` `Vcc_j`):**
  - Exact low-voltage mini-twin of the tube! About **`1.6 mA`** flows through
    the `3.3 kΩ` drain resistor `RD_J`, dropping `1.6 mA × 3.3 kΩ ≈ 5.3 V`, so
    the drain `dj` rests right near **`+6.7 V`** (halfway inside `12 V`!) and
    source `sj` sits at `1.6 mA × 470 Ω ≈ +0.75 V` (`V_GS = −0.75 V`, halfway
    above pinch-off `V_TO = −1.8 V`!). `CC_J` blocks DC so `out_jfet = 0.00 V`!
- **3. Brick-Wall Solid-State Rail Clamp (`±8.5 V` Clamps):**
  - `VIN_S = 0.00 V` → both clamp diodes `D_TOP` and `D_BOT` are OFF →
    `out_ss = 0.00 V`!

#### Freeze-Frame (b): Positive Input Peak (`+1.4 V` Tube · `+0.55 V` JFET · `+18 V` Clamp)
- **1. `ECC83` Tube:** Lifting the Grid by `+1.4 V` brings Grid-to-Cathode
  near `0 V`, letting MORE electrons rush from Cathode to Plate! Extra current
  through `RP_T (100 kΩ)` pulls the plate **DOWNWARD** (inverting!). Because
  plate current rises more steeply on the open side than it drops on the
  closed side, the downward peak stretches **softly and gently** — zero sharp
  corner!
- **2. `J2N5457` JFET:** Lifting the Gate by `+0.55 V` brings `V_GS` from
  `−0.75 V` up to `−0.20 V` — opening the silicon channel wide and pulling
  drain `dj` **DOWNWARD** along a smooth parabolic curve (`(1 − V_GS/V_P)²`)!
- **3. Brick-Wall Solid-State:** Input rockets to `+18 V` through `1 kΩ`. The
  instant `out_ss` tries to cross `+8.5 V + 0.65 V = +9.15 V`, diode `D_TOP`
  slams wide open and **chops the entire top of the sine wave DEAD FLAT** like
  a guillotine!

#### Freeze-Frame (c): Negative Input Valley (`−1.4 V` Tube · `−0.55 V` JFET · `−18 V` Clamp)
- **1. `ECC83` Tube:** Dropping the Grid by `−1.4 V` pushes `V_gk` down to
  `−2.9 V` — gently squeezing the electron cloud toward cutoff! Plate voltage
  rises smoothly toward `+250 V`, **rounding off softer** than the bottom half.
  *Here is the magic secret:* because the top curve and bottom curve are
  **slightly different shapes (asymmetric!)**, Fourier math puts most of the
  distortion energy into **warm 2nd harmonic (`H2 = 5.23%`, one musical octave
  up!)** while keeping harsh **`H5` tiny (`0.34%`)**!
- **2. `J2N5457` JFET:** Dropping the Gate by `−0.55 V` pushes `V_GS` down to
  `−1.30 V` (approaching `−1.8 V` pinch-off!) — gently rounding the upward peak
  just like the tube! Result: **`H2 = 9.42%`**, **`5.6×` larger than `H5`!**
- **3. Brick-Wall Solid-State:** Input dives to `−18 V`, and `D_BOT` chops the
  bottom DEAD FLAT at `−9.15 V` — an **EXACT mirror image** of the flat top!
  Because top and bottom are identically flat (**100% symmetric**), even
  harmonics cancel to **`H2 = 0.00%`** and EVERY ounce of clipping energy
  explodes into jagged odd harmonics (**`H3 = 22.04%`**, **`H5 = 4.09%`**)!

---

## 4. Honest Pros & Cons Scorecard (No Myths!)

| Category | Vacuum-Tube Amps | Transistor / Solid-State Amps | Winner / When to Pick |
| --- | --- | --- | --- |
| **Clean accuracy & low THD** | `0.1% – 1.5%` THD | **`0.002% – 0.05%` THD** | **Transistor** (studio monitors, analytical HiFi) |
| **Guitar overdrive & feel** | **Organic soft knee, sag & bloom** | Harsh if power rails clip (great with JFET/diode/DSP preamps!) | **Tube** (or **Hybrid / SPICE DSP**!) |
| **Bass grip & subwoofers** | Looser (`DF = 2–10`), bass limited by `OPT` iron | **Iron grip (`DF = 100–500+`), flat to DC (`0 Hz`)** | **Transistor / Class D** |
| **Efficiency, size & weight** | Heavy (`10–30 kg` iron!), hot (`15–45%` eff.) | **Light (`0.5–5 kg`), cool (`60–92%` eff.), battery/USB-C ready** | **Transistor / Class D** |
| **Cost per watt** | High (`$15–$50/W` for good iron & tubes) | **Tiny (`$0.50–$5/W`)** | **Transistor** |
| **Lifespan & maintenance** | Power tubes wear every `2,000–5,000 hrs`, need re-biasing | **Runs 20+ years maintenance-free** | **Transistor** |
| **DIY safety** | **Lethal `300–450 V` DC `B+`** (strict HV safety required!) | **Touch-safe `12–48 V` DC** (when using isolated `SMPS`/battery!) | **Transistor** (best first physical DIY build!) |
| **Speaker-mismatch hazard** | **NEVER run unplugged (`∞ Ω` open → OPT flyback arc!)** | **NEVER short output (`< 2 Ω` → over-current burnout!)** | **Opposite rules — know both!** |
| **Warmth & visual charm** | **Glowing glass, rich low-DF speaker synergy, iconic vibe** | Invisible utilitarian black box | **Tube** (subjective joy matters!) |

### The "Best of Both Worlds" Secret: Hybrid Amplifiers!

Notice why **Hybrid Amps** (like classic `Valvestate` / `Music Man` guitar rigs
and audiophile tube-preamp + Class-D power stacks) are so popular:
- Put an **`ECC83` / `ECC88` vacuum-tube preamp** up front where high voltage
  takes only `1–2 mA` (tiny power supply, no heavy `OPT`!), giving you genuine
  soft-knee tube harmonics.
- Feed that tube signal into a **complementary `NPN/PNP` Class AB or Class D
  transistor power amp** that drives `4–8 Ω` speakers directly with **zero
  Output Transformer**, massive clean power, tight bass, and cool efficiency!

### Slow-Motion Freeze-Frame #2: Follow ONE Guitar Note Pin-by-Pin Through the Hybrid Amp!

Ever wonder how a `+250 V` vacuum tube safely shakes hands with a `±15 V`
transistor speaker stage without blowing anything up? Let's freeze time on our
exact SPICE Circuit C below (`0.12 Vpk` guitar input → `8 Ω` speaker!):

![Signal-flow diagram of a hybrid amplifier pairing a +250 V ECC83 tube preamp, 1 uF coupling capacitor, 470 kOhm JFET buffer, and +/-15 V Class AB NPN/PNP output stage driving an 8 ohm speaker with zero output transformer.](../../figures/transistor-vs-tube-hybrid-amp-diagram.svg)

- **Freeze (a) — Silence (`0.00 V` input):**
  1. `ECC83` plate `p1` sits happily at **`~+150 V DC`** (carrying `~1 mA`).
  2. Coupling cap **`CC (1 µF)`** acts as an impenetrable DC wall! Right side
     `buf_in` sits calmly at **`0.00 V DC`** (held there by `RJ_G = 470 kΩ` to
     ground). Your `±15 V` transistors NEVER feel the `+250 V` `B+`!
  3. The `J2N5457` JFET source-follower (`JBUF`) copies `buf_in` while acting
     like a feather-light `470 kΩ` load so the tube never loses volume!
  4. **Why FOUR diodes (`D1–D4`) instead of two?** Because we use a **Darlington
     pair** (`QDN` driver + `QNP` power on top = `2` silicon `V_be` tolls =
     `1.3 V`, plus `QDP` + `QPN` on bottom = `2` more tolls = `1.3 V` → **`4`
     tolls total!**). The 4 diodes gently pre-open all four transistors for
     silky Class AB operation while multiplying current gain to **`200 × 100 =
     20,000×`**!
- **Freeze (b) — Positive Guitar Peak (`+0.12 V` input):**
  1. `ECC83` multiplies `+0.12 V` by `~−55×`, swinging plate `p1` downward by
     **`~−6.6 V`** (with subtle warm tube rounding!).
  2. `CC` passes that `−6.6 V` AC swing cleanly to `buf_in`.
  3. `JBUF` follows downward, pulling the 4-diode string downward.
  4. Bottom Darlington team (`QDP + QPN`) turns ON hard, pulling **`~0.56 A`**
     through the `8 Ω` speaker (`~−4.5 V` peak across `8 Ω`) — while the
     delicate `ECC83` tube barely noticed the `8 Ω` speaker was even there!
- **Freeze (c) — Negative Guitar Valley (`−0.12 V` input):**
  1. `ECC83` swings plate `p1` upward by **`~+6.6 V`**!
  2. Top Darlington team (`QDN + QNP`) pushes **`~+0.56 A`** outward into the
     `8 Ω` speaker (`~+4.5 V` peak → **`9.00 Vpp`**, **`3.19 Vrms`**,
     **`1.27 W`** clean with ZERO heavy Output Transformer!).

---

## What If I Change a Part? (6 Concrete Everyday Scenarios & What You Actually Hear)

Here are six real-world bench scenarios showing **exactly** why tube and
transistor rules differ — and how one part change completely transforms what
comes out of your speaker:

### Scenario 1: Unplugging a Tube Amp's Speaker vs. Shorting a Transistor Amp's Speaker (Opposite Survival Rules!)
- **Healthy Sweet Spot:** An `8 Ω` speaker is plugged snugly into the `8 Ω`
  jack on both amps.
- **Classic Mistake #A (Tube Amp with NO Speaker Plugged In — Open Circuit `∞ Ω`):**
  You turn on your `50 W` tube guitar head without plugging in the speaker
  cable and strum a big chord! Because the heavy iron `OPT` primary is a giant
  inductor, suddenly cutting off load current triggers an enormous magnetic
  collapse (**`V = L · dI/dt`**) — spiking plate voltage from `400 V` up to
  **`2,000+ V`**! You hear a faint internal crackle and smell ozone as a blue
  spark arcs across the tube socket or burns through the `OPT` winding!
- **Classic Mistake #B (Transistor Amp with Shorted Speaker Wires — `0 Ω`):**
  Two frayed copper strands touch behind your transistor stereo! A transistor
  output acts like a stiff battery (`Z_out = 0.05 Ω`). By Ohm's law, `15 V /
  0.1 Ω = 150 A` tries to surge through the output transistors! Instantly you
  hear a **CLICK** (protection relay trips) — or a **POP** as the output
  silicon shorts out! (Meanwhile, unplugging a transistor amp's speaker is
  **100% harmless** — zero current flows!)
- **1-Step Fix:** Memorize the **Opposite Survival Rule**: **Tube amps HATE
  open circuits (never run unplugged!)** · **Transistor amps HATE short
  circuits (never touch speaker wires together!)**.

### Scenario 2: Deleting the `JFET` Buffer (`JBUF`) in the Hybrid Amp
- **Healthy Sweet Spot (`JBUF` + `470 kΩ` input in place):** `ECC83` plate
  (`100 kΩ`) drives a light `470 kΩ` load → loud, clear `9.00 Vpp` (`1.27 W`)
  into the `8 Ω` speaker!
- **Classic Mistake:** You save one transistor by wiring `CC` straight from the
  tube plate `p1` into the `4.7 kΩ` / `4.7 kΩ` (`2.35 kΩ` parallel!) transistor
  bias string.
- **What You Actually Hear:** Volume **plummets to a sad, thin whisper** AND
  the tube clips prematurely! Look at the voltage divider: `2.35 kΩ / (100 kΩ +
  2.35 kΩ) = 0.023` — **`97.7%` of your tube's signal just vanished** into its
  own plate resistor!
- **1-Step Fix:** ALWAYS place a **high-impedance buffer** (like `JBUF` or an
  op-amp/cathode follower) between a high-impedance tube plate (`~50–100 kΩ`)
  and a low-impedance transistor power stage!

### Scenario 3: Cranking Negative Feedback (`NFB`) Too High on a Guitar Amp
- **Healthy Sweet Spot (`0–12 dB` gentle NFB):** Picking lightly stays sparkly
  clean; digging in with your pick eases smoothly into chewy, warm `H2` crunch!
- **Classic Mistake:** Wrapping `50 dB` of heavy HiFi negative feedback around
  a guitar power stage hoping for "cleaner tone."
- **What You Actually Hear:** The amp turns **stiff, sterile, and unforgiving**
  up to 99% volume — then suddenly snaps into harsh, ugly brick-wall clipping
  with zero warning! And the speaker's warm `65 Hz` resonance disappears as
  `DF` jumps from `3` to `150`!
- **1-Step Fix:** Use **heavy NFB (`30–60 dB`)** for **HiFi & studio
  monitors** where accuracy is king, and **light/zero NFB (`0–12 dB`)** for
  **guitar amps** where organic touch-sensitivity is king!

### Scenario 4: Swapping Soft `J2N5457` JFET Overdrive for Hard `±8.5 V` Rail Clipping
- **Healthy Sweet Spot (`ECC83` or `J2N5457`):** Warm `H2` dominates (`5.2%` to
  `9.4%`) while harsh `H5` stays `6×–15×` smaller — sounds like classic creamy
  blues/rock overdrive!
- **Classic Mistake:** Driving a clean high-NFB solid-state power amp straight
  into its power-supply rails (`out_ss` in Circuit A).
- **What You Actually Hear:** Harsh, fizzy, fatiguing **"chainsaw / bees in a
  tin can"** treble (`H2 = 0.00%`, `H3 = 22%`, `H5 = 4.1%`) with zero warmth!
- **1-Step Fix:** Keep your solid-state power stage strictly in its clean zone
  and create your overdrive **ahead** of it using a `JFET` stage, asymmetric
  soft diode clipper, tube preamp, or real-time SPICE model!

### Scenario 5: Giving a Solid-State Amp Authentic "Tube Speaker Feel" With ONE `$0.50` Resistor!
- **Healthy Sweet Spot (Studio Monitor):** `Z_out = 0.05 Ω` (`DF = 160`) →
  laser-flat `+0.05 dB` response and rock-tight bass.
- **Experiment for Guitarists / Vintage-Warmth Lovers:** Suppose you love your
  lightweight `1 kg` Class D amp, *except* your `8 Ω` guitar cabinet or
  bookshelf speaker sounds a bit clinical and dry compared to your heavy tube
  amp.
- **What You Actually Hear If You Add a `2.2 Ω / 10 W` Resistor (or Mixed
  Current-Feedback!) in Series With the Speaker:** Instantly, `DF` shifts from
  `160` to `~3.6` — and your speaker's natural `65 Hz` bass bloom (`+2.0 dB`!)
  and airy treble shimmer come right back to life! *(In professional amps,
  engineers use **current-sensing feedback** instead of a power-wasting
  resistor to dial in exact tube `Z_out` with zero heat loss!)*

### Scenario 6: Plugging a 4 Ω Speaker Into an 8 Ω Tap (Transistor vs. Tube)
- **Healthy Sweet Spot:** The transistor amp is rated for the speaker's actual
  impedance (`4 Ω` or `8 Ω`) and has adequate ventilation; the tube amp's
  speaker cable is plugged into the matching `4 Ω` or `8 Ω` tap.
- **Classic Mistake #A (Transistor Amp Rated Only for `8 Ω` Driving `4 Ω`):**
  A `4 Ω` speaker draws twice as much current as an `8 Ω` speaker at the same
  output voltage. For the same power, a `4 Ω` load needs `√2` times more
  current. If the amplifier is driven hard, output transistors and the power
  supply run much hotter; protection may trip, or the amp may overheat. Check
  the minimum-load rating and keep airflow generous.
- **Classic Mistake #B (Tube Amp's `8 Ω` Tap With a `4 Ω` Speaker):** The
  transformer reflects impedance by the square of its turns ratio:
  `Z_primary = N² × Z_speaker`. Suppose an `8 Ω` tap is designed for a
  `3.5 kΩ` primary, so `N = √(3500 / 8) ≈ 20.9 : 1`. With a `4 Ω` speaker on
  that same `8 Ω` tap, the tube sees only `20.9² × 4 ≈ 1.75 kΩ` — half the
  intended load. The load line becomes steeper (higher current, lower voltage
  swing), which can raise distortion and stress the tube; don't crank it.
- **1-Step Fix:** Use the transformer's **`4 Ω` tap** with a `4 Ω` speaker.
  That tap should have `N = √(3500 / 4) ≈ 29.6 : 1` — a higher primary-to-secondary
  turns ratio (fewer secondary turns for the same primary) — so the tube still
  sees its happy `3.5 kΩ` load. On a transistor amp, check the `4 Ω` power
  rating and never short the speaker terminals.

---

## 5. Guided Exercises in the Head-to-Head Workbench

Open [transistor-vs-tube-audio-lab.html](../../interactive/transistor-vs-tube-audio-lab.html)
and test all five guided A/B stories. Each story button loads the settings in
the table below, updates the note and exercise, and turns the **checkpoint
green** when your setup matches the task. To jump straight to a story, add
`?story=clean_flat`, `?story=overdrive`, `?story=damping`, `?story=jfet_warm`,
or `?story=hybrid` to the lab URL.

| Story | What it sets up | What to watch | What the checkpoint proves |
| --- | --- | --- | --- |
| **1. Clean HiFi on Flat Resistor (`clean_flat`)** | Flat `8 Ω` resistor, `30%` drive | Tube THD is tiny (`~1.3%`, mostly `H2`), high-NFB solid-state is `~0.0%`; both waveforms look almost identical | Below clipping into a flat load, the technologies are nearly indistinguishable |
| **2. Pushed Overdrive (`overdrive`)** | Flat `8 Ω`, `145%` drive, `45 dB` NFB | Orange tube wave rounds and adds `H2`/`H3`; teal solid-state wave hits rails flat and spikes odd `H3/H5/H7/H9` | "Harsh" is the flat-top *clipping shape*, not silicon itself |
| **3. Clean Real Speaker Damping (`damping`)** | Real resonant speaker (`65 Hz` + `0.6 mH`), `30%` drive, `Z_out = 2.5 Ω` | Tube lifts bass by **`+2.15 dB`**; `Z_out = 0.05 Ω` solid-state stays flat (`+0.05 dB`) | Even clean, `Z_out` + real speaker impedance = tone voicing |
| **4. Warm JFET Solid-State (`jfet_warm`)** | `Warm JFET`, flat `8 Ω`, `135%` drive | Indigo JFET wave is soft and asymmetric, producing warm `H2` with much less high-order odd fizz than the brick-wall amp | Silicon can sound "tube-like" when its circuit/curve is soft |
| **5. Hybrid Amp (`hybrid`)** | Tube preamp + OTL transistor output, real speaker, `Z_out = 0.05 Ω` | Spectrum still shows warm `H2`, while the speaker response is nearly flat (tight bass) | A hybrid combines tube harmonics with low-`Z_out` speaker grip |

Try the extra controls after each story:

1. In **Story 3**, drag `Z_out` from `0.05 Ω` to `4.0 Ω` and watch the right-hand
   speaker response curve tilt upward at `65 Hz` and in the treble. That is the
   damping effect growing smoothly, not an on/off switch.
2. In **Story 2**, lower `Solid-State Global NFB Depth` from `45 dB` to `10 dB`
   and watch the teal clipping corner soften and the harmonic spectrum change.
   The solid-state curve is created by the circuit, not by the transistor's
   name.
3. In **Story 4**, compare the JFET's `H2` and "fizz" (`H5+H7+H9`) bars against
   Story 2's high-NFB transistor. The JFET is still silicon, but its square-law
   curve is much gentler.

---

## 6. Run All Three Head-to-Head A/B Comparisons in SPICE & C#

Netlists **A** and **C** pair the built-in Koren `ECC83` tube model
(`standard-analog.lib`, via `SpiceSharpParser.CustomComponents`) side-by-side
with standard SPICE BJTs and JFETs; Netlist **B** runs in pure core
`SpiceSharp-Parser`!

### A. Head-to-Head Clipping Harmonics: Koren `ECC83` Tube vs. `J2N5457` JFET vs. Brick-Wall BJT (`.TRAN` + `.FOUR`)

Overdrives all three devices in the exact same transient simulation and runs
`.FOUR` to compare their even (`H2`) vs. harsh odd (`H5 + H7`) harmonic
signatures:

```spice
Head-to-Head Overdrive: Koren ECC83 Tube vs Warm JFET vs Brick-Wall Solid-State
.INCLUDE "standard-analog.lib"

* --- 1. Koren ECC83 Tube Stage (soft asymmetric knee -> strong warm H2, low H5/H7!) ---
VB bplus 0 250
VIN_T gt_in 0 SIN(0 1.4 1k)
RG_T gt_in gt 100k
RP_T bplus pt 100k
RK_T kt 0 1.5k
CK_T kt 0 22u
X1 pt gt kt ECC83
CC_T pt out_tube 100n
RL_T out_tube 0 1MEG

* --- 2. J2N5457 JFET Stage (square-law solid-state cousin to a triode -> warm H2!) ---
VCC_J vcc_j 0 12
VIN_J gj 0 SIN(0 0.55 1k)
RD_J vcc_j dj 3.3k
RS_J sj 0 470
CS_J sj 0 100u
J1 dj gj sj J2N5457
CC_J dj out_jfet 10u
RL_J out_jfet 0 100k

* --- 3. High-NFB Brick-Wall Solid-State Rail Clamp (flat top & bottom -> harsh odd H3/H5/H7!) ---
VIN_S s_in 0 SIN(0 18 1k)
RS_CLIP s_in out_ss 1k
VP_CLAMP vp_c 0 8.5
VN_CLAMP 0 vn_c 8.5
D_TOP out_ss vp_c DCLAMP
D_BOT vn_c out_ss DCLAMP
RL_S out_ss 0 100k

.MODEL J2N5457 NJF(VTO=-1.8 BETA=1.3m LAMBDA=2m)
.MODEL DCLAMP  D(IS=1e-12 N=1.0 RS=0.2)

.TRAN 10u 20m 0 10u
.FOUR 1k V(out_tube) V(out_jfet) V(out_ss)
.MEAS TRAN pp_tube PP V(out_tube) FROM=15m TO=20m
.MEAS TRAN pp_jfet PP V(out_jfet) FROM=15m TO=20m
.MEAS TRAN pp_ss   PP V(out_ss)   FROM=15m TO=20m
.END
```

Compare the exact `.FOUR` harmonics:
- **Koren `ECC83` Tube (`out_tube`):** `H2 = 5.23%`, `H5 = 0.34%` (**`15×` more
  warm even `H2` than harsh `H5`!**), `THD = 6.25%`.
- **Warm `J2N5457` JFET (`out_jfet`):** `H2 = 9.42%`, `H5 = 1.69%` (**`5.6×`
  more `H2` than `H5`**), `THD = 10.43%`.
- **Brick-Wall Rail Clamp (`out_ss`):** `H2 = 0.00%`, `H3 = 22.04%`,
  `H5 = 4.09%`, `THD = 22.58%` (zero even warmth, sharp odd grit!).

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Circuit A) (click to expand)</strong></summary>

Remember the simple SPICE grammar: first letter = part type (`V` = source, `R` =
resistor, `C` = capacitor, `D` = diode, `J` = JFET, `X` = subcircuit like a
vacuum tube!), followed by wire names ("nodes"), followed by value/model!

- `.INCLUDE "standard-analog.lib"` → Loads the built-in SpiceSharp library containing Norman Koren's realistic `ECC83` (12AX7) vacuum-tube math model!
- **Section 1 — Vacuum Tube (`ECC83`):**
  - `VB bplus 0 250` → High-voltage `+250 V` `B+` tube supply rail!
  - `VIN_T gt_in 0 SIN(0 1.4 1k)` → Loud `1.4 Vpk` `1,000 Hz` sine wave driving the tube into warm overdrive!
  - `RG_T gt_in gt 100k` → Grid-stopper resistor (`100 kΩ`) limiting grid current softly when the input swings positive.
  - `RP_T bplus pt 100k` → Classic `100 kΩ` plate load resistor turning electron current wiggles into big voltage swings at `pt`.
  - `RK_T kt 0 1.5k` & `CK_T kt 0 22u` → Cathode self-bias resistor (`1.5 kΩ` parks cathode at `~+1.5 V`) + `22 µF` bypass cap (gives full AC audio gain!).
  - `X1 pt gt kt ECC83` → **Our glowing vacuum triode!** Pin order is ALWAYS **`Plate Grid Cathode`** (`pt`, `gt`, `kt`).
  - `CC_T pt out_tube 100n` & `RL_T out_tube 0 1MEG` → `100 nF` coupling cap blocks the `+150 V` DC plate voltage completely, passing ONLY AC music into the `1 MΩ` load (`out_tube`).
- **Section 2 — Warm `J2N5457` JFET:**
  - `VCC_J vcc_j 0 12` → Touch-safe `+12 V` battery supply (`20×` lower voltage than the tube!).
  - `VIN_J gj 0 SIN(0 0.55 1k)` → `0.55 Vpk` `1 kHz` tone pushing the JFET into its warm parabolic curve.
  - `RD_J vcc_j dj 3.3k`, `RS_J sj 0 470`, `CS_J sj 0 100u` → Exact mini low-voltage twin of `RP_T`, `RK_T`, and `CK_T`!
  - `J1 dj gj sj J2N5457` → **Our N-channel JFET!** Pin order is ALWAYS **`Drain Gate Source`** (exact twin of `Plate Grid Cathode`!).
  - `CC_J dj out_jfet 10u` & `RL_J out_jfet 0 100k` → Blocks `+6.7 V` DC and feeds clean AC to `out_jfet`.
- **Section 3 — Brick-Wall Solid-State Rail Clamp:**
  - `VIN_S s_in 0 SIN(0 18 1k)` & `RS_CLIP s_in out_ss 1k` → Simulates a high-feedback solid-state amp trying to swing `±18 V`!
  - `VP_CLAMP vp_c 0 8.5` & `VN_CLAMP 0 vn_c 8.5` → Supply-rail ceilings (`+8.5 V` and `−8.5 V`).
  - `D_TOP out_ss vp_c DCLAMP` & `D_BOT vn_c out_ss DCLAMP` → Razor-sharp clamping diodes slamming `out_ss` dead flat at `±9.15 V`!
- `.MODEL J2N5457 NJF(VTO=-1.8 BETA=1.3m LAMBDA=2m)` → Defines our N-channel JFET: pinches off at `−1.8 V`, smooth square-law gain `BETA=1.3 mA/V²`.
- `.TRAN 10u 20m 0 10u` → Runs `20 ms` (`20` full musical cycles!) at `10 µs` resolution so all coupling caps settle completely.
- `.FOUR 1k V(out_tube) V(out_jfet) V(out_ss)` → Breaks all three output waves down into exact musical harmonics (`H1, H2, H3, H4, H5...`) and `% THD`!
- `.MEAS TRAN pp_tube / pp_jfet / pp_ss PP ... FROM=15m TO=20m` → Measures exact peak-to-peak (`PP`) voltage swing over the last `5 ms`.

</details>

### B. Clean Speaker Voicing: `DF = 160` Transistor (`0.05 Ω`) vs. `DF = 3.2` Tube (`2.5 Ω`) on a Real Resonant Speaker (`.AC`)

Drives two identical real-world `8 Ω` loudspeaker models (`R_e = 6.4 Ω`,
`L_vc = 0.6 mH`, mechanical bass resonance `R_m = 24 Ω || L_m = 18 mH ||
C_m = 333 µF` at `65 Hz`) from a `0.05 Ω` transistor output vs. a `2.5 Ω` tube
output:

```spice
Clean Speaker Damping Test: Transistor (0.05 Ohm) vs Tube (2.5 Ohm) on Real 8 Ohm Speaker
VIN src 0 DC 0 AC 1

* --- 1. Transistor Amp Output (Z_out = 0.05 Ohm -> Damping Factor DF = 160!) ---
RZ_SS src spk_ss 0.05
RE_SS spk_ss n1_ss 6.4
LVC_SS n1_ss n2_ss 0.6m
RM_SS n2_ss 0 24
LM_SS n2_ss 0 18m
CM_SS n2_ss 0 333u

* --- 2. Tube Amp Output (Z_out = 2.5 Ohm -> Damping Factor DF = 3.2!) ---
RZ_TB src spk_tb 2.5
RE_TB spk_tb n1_tb 6.4
LVC_TB n1_tb n2_tb 0.6m
RM_TB n2_tb 0 24
LM_TB n2_tb 0 18m
CM_TB n2_tb 0 333u

.AC DEC 40 20 20k
.MEAS AC ss_400hz FIND VM(spk_ss) AT=400
.MEAS AC ss_65hz  FIND VM(spk_ss) AT=65
.MEAS AC tb_400hz FIND VM(spk_tb) AT=400
.MEAS AC tb_65hz  FIND VM(spk_tb) AT=65
.END
```

Compute the `65 Hz` bass resonance boost (`20·log10(V_65 / V_400)`):
- **Transistor (`DF = 160`):** `0.998 / 0.992` → **`+0.05 dB`** (razor-flat!).
- **Tube (`DF = 3.2`):** `0.924 / 0.721` → **`+2.15 dB`** of warm acoustic bass
  lift purely from output impedance!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Circuit B) (click to expand)</strong></summary>

This clean little netlist proves the Damping Factor mystery in just `18` lines!

- `VIN src 0 DC 0 AC 1` → A perfectly flat `1.000 V` AC test source feeding BOTH amps simultaneously from node `src`.
- `RZ_SS src spk_ss 0.05` → **Amp 1 (Transistor `Z_out = 0.05 Ω`):** `DF = 8 / 0.05 = 160` — a rock-stiff steel bar!
- `RE_SS spk_ss n1_ss 6.4` → Real copper DC resistance of the `8 Ω` speaker's voice coil (`6.4 Ω` — exactly what a multimeter measures!).
- `LVC_SS n1_ss n2_ss 0.6m` → `0.6 mH` voice-coil inductance (causes speaker impedance to rise above `3 kHz`!).
- `RM_SS n2_ss 0 24`, `LM_SS n2_ss 0 18m`, `CM_SS n2_ss 0 333u` → **The Mechanical Cone-Bounce Model!** Wired in parallel from `n2_ss` to ground, `18 mH` and `333 µF` form a resonant tank peaking right at the speaker's `65 Hz` bounce frequency! Let's check the baby-step math:
  ```text
  f_0 = 1 / (2π · √(L_m · C_m))
      = 1 / (6.2832 × √(0.018 × 0.000333))
      = 1 / (6.2832 × √(0.000005994))
      = 1 / (6.2832 × 0.002448)  =  1 / 0.01538  ≈  65.0 Hz!
  ```
  Right at `65.0 Hz`, `L_m` and `C_m` cancel each other out, revealing `R_m = 24 Ω` in series with `R_e = 6.4 Ω` → total speaker impedance shoots up to **`30.4 Ω`**! At `400 Hz`, `C_m` shorts `R_m` out, dropping impedance back near **`6.6 Ω`**!
- `RZ_TB src spk_tb 2.5` + `RE_TB..CM_TB` → **Amp 2 (Tube `Z_out = 2.5 Ω`, `DF = 3.2`):** The EXACT same speaker model wired behind a tube amp's higher `2.5 Ω` output impedance!
- `.AC DEC 40 20 20k` → Sweeps every musical frequency from `20 Hz` deep sub-bass to `20,000 Hz` airy treble (`40` points per decade).
- `.MEAS AC ss_400hz / ss_65hz / tb_400hz / tb_65hz` → Records the exact speaker voltage at midrange (`400 Hz`) vs. bass bounce (`65 Hz`) so you can verify `+0.05 dB` vs. `+2.15 dB` with zero guesswork!

</details>

### C. Hybrid Amplifier: `ECC83` Tube Preamp → Transformerless `NPN/PNP` OTL Power Stage Into `8 Ω`!

Combines a genuine high-voltage `ECC83` tube voltage gain stage with a
low-voltage `±15 V` complementary `NPN/PNP` Class AB transistor emitter follower
driving an `8 Ω` speaker **directly with ZERO Output Transformer**:

```spice
Hybrid Amplifier: ECC83 Tube Preamp + Transformerless NPN/PNP Class AB Speaker Stage
.INCLUDE "standard-analog.lib"

* --- Stage 1: Genuine ECC83 Vacuum-Tube Preamp (+250 V B+, ~55x warm gain!) ---
VB bplus 0 250
VIN in 0 SIN(0 0.12 1k)
RG in g1 1MEG
RP bplus p1 100k
RK k1 0 1.5k
CK k1 0 22u
X1 p1 g1 k1 ECC83
CC p1 buf_in 1u

* --- Stage 2: JFET + Complementary Darlington Class AB OTL Power Stage (+/-15 V, NO OPT!) ---
VP vcc 0 15
VN 0 vee 15
* High-Z JFET buffer bridges 100 kOhm tube plate cleanly into the transistor bias string!
RJ_G buf_in 0 470k
JBUF vcc buf_in j_out J2N5457
RJ_S j_out vee 4.7k

* 4-diode bias spreads 2x Vbe for Darlington driver + power pair (tiny base current -> zero loading!)
RBIAS1 vcc b_top 4.7k
D1 b_top d_m1 DBIAS
D2 d_m1 j_out DBIAS
D3 j_out d_m2 DBIAS
D4 d_m2 b_bot DBIAS
RBIAS2 b_bot vee 4.7k

* Complementary pre-driver + power pair (beta_total = 20,000 -> drives 8 Ohm directly!)
QDN vcc b_top dn QN_DRV
QDP vee b_bot dp QP_DRV
RDN dn spk 220
RDP dp spk 220
QNP vcc dn en QN_PWR
QPN vee dp ep QP_PWR
REN en spk 0.33
REP ep spk 0.33
RSPK spk 0 8

.MODEL J2N5457 NJF(VTO=-1.8 BETA=1.3m LAMBDA=2m)
.MODEL QN_DRV  NPN(IS=1e-13 BF=200 VAF=80)
.MODEL QP_DRV  PNP(IS=1e-13 BF=200 VAF=80)
.MODEL QN_PWR  NPN(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
.MODEL QP_PWR  PNP(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
.MODEL DBIAS   D(IS=1e-12 N=1.0 RS=0.5)

.TRAN 10u 10m 0 10u
.MEAS TRAN spk_vrms RMS V(spk) FROM=5m TO=10m
.MEAS TRAN spk_pp   PP  V(spk) FROM=5m TO=10m
.END
```

A tiny `0.12 Vpk` input is boosted by the `ECC83` tube, buffered by the JFET
and complementary Darlington transistor pair (`β_total = 20,000`), and
delivered straight into an **`8 Ω` speaker** at **`3.19 Vrms` (`9.00 Vpp`,
`1.27 W`)** with **zero Output Transformer**!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Circuit C) (click to expand)</strong></summary>

- `.INCLUDE "standard-analog.lib"` → Loads our `ECC83` vacuum-tube model.
- **Stage 1 (`VB..CC`) — Genuine High-Voltage Tube Preamp:**
  - `VB bplus 0 250` & `VIN in 0 SIN(0 0.12 1k)` → `+250 V` tube rail and a realistic electric-guitar pickup level (`0.12 Vpk` at `1 kHz`).
  - `RG in g1 1MEG` → High `1 MΩ` grid resistor so delicate guitar pickups keep all their sparkle!
  - `RP bplus p1 100k`, `RK k1 0 1.5k`, `CK k1 0 22u`, `X1 p1 g1 k1 ECC83` → Classic `~55×` warm tube gain stage (`0.12 V × 55 ≈ 6.6 Vpk`!).
  - `CC p1 buf_in 1u` → **High-voltage DC firewall!** Blocks `+150 V` DC completely while letting the `±6.6 V` AC music sail safely into the `±15 V` silicon side!
- **Stage 2a (`VP..RJ_S`) — Feather-Light `JFET` Buffer:**
  - `VP vcc 0 15` & `VN 0 vee 15` → Split `±15 V` solid-state rails (meaning speaker idles at `0.00 V DC` — NO output cap and NO `OPT`!).
  - `RJ_G buf_in 0 470k` → Sets a feather-light `470 kΩ` load on the tube so the tube keeps `> 80%` of its full gain!
  - `JBUF vcc buf_in j_out J2N5457` & `RJ_S j_out vee 4.7k` → JFET wired as a **Source Follower** (voltage gain `~1×`, huge input impedance, sturdy output drive!).
- **Stage 2b (`RBIAS1..RBIAS2`) — 4-Diode Darlington Bias String:**
  - `RBIAS1 vcc b_top 4.7k`, `D1`, `D2`, `D3`, `D4`, `RBIAS2 b_bot vee 4.7k` → Four silicon diodes in a row create a `~2.6 V` spread (`+1.3 V` above `j_out`, `−1.3 V` below `j_out`) — exactly matching the **two `V_be` tolls** stacked on the top Darlington pair plus **two `V_be` tolls** on the bottom Darlington pair!
- **Stage 2c (`QDN..RSPK`) — Complementary Darlington `NPN/PNP` Power Stage:**
  - `QDN vcc b_top dn QN_DRV` & `QDP vee b_bot dp QP_DRV` → Small-signal pre-driver transistors (`BF = 200`) taking tiny microamps from the bias string and boosting current `200×` to drive the big power bases `dn` and `dp`!
  - `RDN dn spk 220` & `RDP dp spk 220` → Turn-off bleed resistors (`220 Ω`) helping the big power transistors shut off crisply and cleanly on fast musical transients!
  - `QNP vcc dn en QN_PWR` & `QPN vee dp ep QP_PWR` → Big output power transistors (`BF = 100`) multiplying current ANOTHER `100×` (`200 × 100 = 20,000×` total current boost!).
  - `REN en spk 0.33` & `REP ep spk 0.33` → Emitter ballast resistors preventing thermal runaway!
  - `RSPK spk 0 8` → Our `8 Ω` loudspeaker wired directly to ground (`0`) — zero Output Transformer, zero output capacitor!
- `.TRAN 10u 10m 0 10u` & `.MEAS TRAN spk_vrms / spk_pp ... FROM=5m TO=10m` → Simulates `10 ms` and confirms our tiny `0.12 V` guitar note arrives at the `8 Ω` speaker as a loud, clean **`3.19 Vrms` (`9.00 Vpp`)** wave!

</details>

### C# Quickstart: Measure Transistor vs. Tube Speaker Voicing in About 20 Lines

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

const string netlist = """
    Damping Factor Speaker Voicing Check
    VIN src 0 DC 0 AC 1
    RZ_SS src spk_ss 0.05
    RE_SS spk_ss n1_ss 6.4
    LVC_SS n1_ss n2_ss 0.6m
    RM_SS n2_ss 0 24
    LM_SS n2_ss 0 18m
    CM_SS n2_ss 0 333u
    RZ_TB src spk_tb 2.5
    RE_TB spk_tb n1_tb 6.4
    LVC_TB n1_tb n2_tb 0.6m
    RM_TB n2_tb 0 24
    LM_TB n2_tb 0 18m
    CM_TB n2_tb 0 333u
    .AC DEC 40 20 20k
    .MEAS AC ss_400 FIND VM(spk_ss) AT=400
    .MEAS AC ss_65  FIND VM(spk_ss) AT=65
    .MEAS AC tb_400 FIND VM(spk_tb) AT=400
    .MEAS AC tb_65  FIND VM(spk_tb) AT=65
    .END
    """;

var result = SpiceCompiler.CompileText(netlist);
foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

double ssBoost = 20.0 * Math.Log10(result.Model.Measurements["ss_65"].Single().Value / result.Model.Measurements["ss_400"].Single().Value);
double tbBoost = 20.0 * Math.Log10(result.Model.Measurements["tb_65"].Single().Value / result.Model.Measurements["tb_400"].Single().Value);
Console.WriteLine($"65 Hz Bass Voicing: Transistor (DF=160) = {ssBoost:+0.00} dB | Tube (DF=3.2) = {tbBoost:+0.00} dB");
```

**What those ~20 lines of C# do (plain English):**
1. Embeds our exact Circuit B speaker-damping netlist directly in C# (`const string netlist`).
2. `SpiceCompiler.CompileText(netlist)` builds both speaker circuits and prepares the `.AC` sweep (`20 Hz – 20 kHz`) plus all four `.MEAS` probes.
3. `sim.Execute(result.Model.Circuit)` runs each simulation; the `using SpiceSharpParser.Common;` line is what brings in that `Execute` extension method.
4. Executes the frequency sweep in milliseconds and pulls out the exact magnitudes at `65 Hz` (`ss_65`, `tb_65`) and `400 Hz` (`ss_400`, `tb_400`).
5. Applies `20.0 * Math.Log10(V_65 / V_400)` to convert voltage ratios into ear-scale decibels — printing **`+0.05 dB`** for the transistor amp vs. **`+2.15 dB`** for the tube amp right in your terminal!

---

## 7. Wait, I'm Still Confused! (Honest Beginner Q&A)

No question is "too basic" — these are the exact questions every beginner
wishes someone had answered plainly on Day 1:

- **Are "50 tube watts" really louder than "50 transistor watts"?**
  **No — a clean RMS watt is always `1 V × 1 A`!** The reason a `30 W` tube
  guitar amp *feels* as loud as a `100 W` solid-state amp is **usable clipped
  headroom**: a tube amp pushed into `50%` soft overdrive still sounds huge,
  fat, and musical, whereas a `50 W` transistor amp must stay strictly below
  clipping to avoid harsh brick-wall fizz (and guitarists rarely turn a clean
  transistor power stage past `50%`!).
- **Do vacuum tubes really sound "warmer" even at low volume?**
  Often yes — primarily because of **two real measurable effects**: (1) lower
  Damping Factor (`DF = 2–8`) lifting the speaker's `60–80 Hz` bass resonance
  by `+1.5` to `+2.5 dB`, and (2) mild `0.2% – 1%` **2nd-harmonic (`H2`)**
  enrichment in Single-Ended (`300B`, `EL84`) or low-feedback stages.
- **Which should a beginner build first in real hardware?**
  **Start with low-voltage transistor / op-amp / JFET audio (`9 V – 24 V`
  battery or isolated SMPS brick)!** You can poke any node with a multimeter
  with zero lethal shock risk. Once you master grounding, decoupling, biasing,
  and safety procedures (one-hand rule, bleeder resistors, discharge probes),
  step up to `350 V` vacuum-tube builds!
- **Can I get true tube tone without carrying a 25 kg iron amplifier?**
  Yes — either with a **Hybrid amp** (real `ECC83` tube preamp + Class D power
  stage), a **cascaded JFET analog preamp** (`J201` pedals), or **real-time
  oversampled SPICE simulation** like `TubeAudioStudio` ([Hear Your Tubes Lab](../tubes/tube-audio-wave-lab.md))!
- **Wait — if a tube amp has MORE distortion (`0.5%`–`6%`) than a transistor amp (`0.005%`), why on earth do people pay `$3,000` for it?!**
  Think of **photography**! A crisp modern mirrorless camera (`0.005%`
  transistor amp) captures every pore and dust speck with microscopic accuracy
  — awesome for scientific imaging and studio mastering! Classic `35 mm`
  vintage film (`tube amp`) adds subtle warm golden tint and soft highlight
  roll-off that makes portraits feel alive and emotional! Accuracy and musical
  enjoyment are two different dials — and now you know the exact physics behind
  both!
- **Wait — what IS a "harmonic" (`H2`, `H3`, `H5`) in real musical notes?**
  Suppose you pluck the **A string (`440 Hz`)** on a guitar. A pure sine wave
  only vibrates at `440 Hz` (`H1`). Whenever an amplifier gently bends that
  wave, math says the bent shape equals your original `440 Hz` PLUS quieter
  higher multiples:
  - **`H2 = 2 × 440 = 880 Hz`:** One exact musical **octave** higher — blends
    like velvet (makes notes sound richer and thicker!).
  - **`H3 = 3 × 440 = 1,320 Hz`:** One octave + a **musical fifth** (`E`) —
    punchy rock attitude in small doses, hollow/boxy if huge!
  - **`H5 = 2,200 Hz`, `H7 = 3,080 Hz`, `H9 = 3,960 Hz`:** Clashing
    non-chord intervals that sound piercing, metallic, and buzzy!
- **My speaker is sold as `8 Ω`, but the graph shows `30 Ω` at `65 Hz`. Which number is right?**
  **Both are right — they answer different questions.** `8 Ω` is the
  loudspeaker's *nominal* rating (a convenient average for matching amplifiers).
  The actual impedance `Z_spk(f)` changes with frequency: our SPICE model is
  `6.4 Ω` at DC, peaks around `30.4 Ω` at its `65 Hz` mechanical resonance,
  falls to about `6.47 Ω` at `400 Hz`, and climbs again in the treble because
  the voice coil is an inductor (`L_vc = 0.6 mH`). Your amplifier sees the whole
  curve, not the label on the box.
- **If the real speaker is not `8 Ω`, why does Damping Factor use `8 Ω`?**
  `DF = 8 Ω / Z_out` is a *nominal convention* for comparing amplifiers on a
  common scale (just like saying a car has `200 hp` at a standard test
  condition). It is useful because it lets you compare `0.05 Ω` (`DF = 160`)
  with `2.5 Ω` (`DF = 3.2`) instantly. The actual frequency-by-frequency
  voicing still depends on the real speaker curve, which is why Lab B uses the
  full `R_e / L_vc / R_m / L_m / C_m` model.
- **Why can a transistor drive a speaker directly, but a tube needs an output transformer?**
  A speaker wants low voltage (`~10–30 V`) and amps of current; a power tube
  naturally produces high voltage (`~200–400 V`) and only tens of milliamps.
  An emitter-follower transistor output stage has low output impedance (`< 0.1 Ω`)
  and can supply amps directly. A tube's high output impedance needs an `OPT`
  turns-ratio gearbox (`N = √(Z_primary / Z_speaker)`) to trade high voltage
  for high current. Neither device is "better" at this — they simply operate at
  different voltage/current neighborhoods.
- **Does a transistor amp always clip harshly?**
  **No.** The harsh "brick-wall" curve is what happens when a *symmetric
  high-negative-feedback amplifier* is driven into both supply rails at once.
  A `JFET` stage has a soft square-law curve; a simple `BJT` stage without
  heavy global feedback can also bend asymmetrically and make warm `H2`. Good
  solid-state guitar amps often create their overdrive in a soft JFET/diode
  stage *before* a clean high-headroom power amp. Ask "what does the transfer
  curve do when pushed?" rather than "is it silicon?"
- **Does a bigger THD number always mean a warmer or worse sound?**
  **No.** THD adds all harmonics together without caring about their order.
  The tube's `6.25%` THD is dominated by low-order `H2` (`5.23%`) and `H3`
  (`3.35%`), while the brick-wall solid-state's `22.58%` THD is dominated by
  `H3` (`22.04%`) plus high-order odd `H5/H7/H9`. Even a smaller THD made
  mostly of `H7/H9` can sound harsher than a larger THD made mostly of `H2`.
  Always look at the *spectrum* (the bars), not just the total.
- **How do I know whether I am hearing clipping or damping?**
  Use the three-question test from the top of the guide: (1) **Turn the volume
  down clean** — if the difference disappears when you lower the drive, you
  were hearing clipping, not clean tone; (2) **Compare on a flat `8 Ω` dummy
  resistor** — damping voicing disappears there, while clipping shape remains;
  (3) **Compare on the real speaker at low volume** — if the tube still sounds
  bassier/airier, that is the `Z_out` + `Z_spk(f)` voltage divider (plus any
  frequency-response choices in the amp). The interactive lab lets you isolate
  each effect with the Flat/Real load and Drive controls.
- **Why does the Hybrid amp (Circuit C) need FOUR bias diodes (`D1–D4`) instead of TWO?**
  Because it uses a **Darlington pair**! On the top half, the signal passes
  through `QDN`'s Base-Emitter (`~0.65 V`) AND `QNP`'s Base-Emitter (`~0.65 V`)
  — `1.30 V` total! Same on the bottom half (`QDP + QPN` = another `1.30 V`).
  Four diodes in series (`4 × 0.65 V = 2.60 V`) perfectly cancel all four
  silicon tolls so crossover stays silky smooth!
- **If a Class D amp switches on and off `400,000` times per second, doesn't it sound choppy or "digital"?**
  **No — Class D is actually 100% analog, NOT digital ("D" just came after
  Classes A, B, and C)!** Human ears top out at `20,000 Hz`. Switching at
  `400,000 Hz` (`20×` higher than bats can barely hear!) and passing through a
  simple coil-and-capacitor smoothing filter erases the switching pulses
  completely, leaving a pure, unbroken analog audio sine wave at your speaker!
- **Why does the `J2N5457` JFET have a NEGATIVE `VTO = −1.8 V`?**
  Unlike a normal `NPN` BJT (which starts OFF at `0 V` and needs `+0.65 V` to
  turn ON), a `JFET` — just like a vacuum triode! — is **naturally wide OPEN
  at `0 V`**, and you apply a **negative voltage** to its Gate (`0 V` down to
  `−1.8 V`) to gradually pinch the channel closed! That's why putting a simple
  resistor (`RS_J = 470 Ω`) under its Source automatically lifts the Source
  above `0 V` (`+0.75 V`), making the Gate sit at `−0.75 V` relative to the
  Source — identical to vacuum-tube cathode self-bias!
- **How can a speaker be modeled by a resistor, inductor, AND capacitor (`RM / LM / CM`) when there is NO capacitor inside my loudspeaker?!**
  One of the coolest tricks in physics! A speaker cone has **mechanical mass**
  (stores kinetic energy → behaves electrically just like a **capacitor `C_m`**!)
  and a **springy rubber surround** (stores elastic energy → behaves
  electrically just like an **inductor `L_m`**!), plus **air/foam friction**
  (wastes energy as heat → behaves like a **resistor `R_m`**!). Because the
  moving coil converts motion back into electrical back-EMF voltage, the amp
  literally *feels* that mass-and-spring bounce as an electrical `R-L-C` peak
  at `65 Hz`!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Lock in your mastery with seven quick puzzles — guess *before* opening each
answer!

1. **Puzzle 1 (Clean Blind Test):** You plug BOTH a `50 W` tube amp and a
   `50 W` Class AB transistor amp into a perfectly flat **`8 Ω` dummy test
   resistor** (NOT a real bouncy speaker!) and play music gently at `1 W`
   (far below clipping). Will they sound radically different or shockingly
   similar?
   <details>
   <summary>Peek at the Answer!</summary>
   <strong>Shockingly similar!</strong> The two giant real-world differences —
   <strong>soft clipping harmonics</strong> and <strong>speaker-impedance voicing
   (Damping Factor)</strong> — both vanish when you play quietly below clipping
   into a flat dummy resistor!
   </details>

2. **Puzzle 2 (Spot the Harmonic Signature):** You run `.FOUR` on a mystery
   overdriven amp and see **`H2 = 0.00%`, `H3 = 21.5%`, `H5 = 4.2%`**. Is that
   most likely a single-ended `ECC83` tube, a `J2N5457` JFET, or a high-NFB
   brick-wall solid-state rail clamp?
   <details>
   <summary>Peek at the Answer!</summary>
   <strong>High-NFB brick-wall solid-state rail clamp!</strong> Zero <code>H2</code>
   (<code>0.00%</code>) is the dead giveaway of <strong>100% symmetric flat top-and-bottom
   chopping</strong>, which pushes all clipping energy into odd harmonics (<code>H3, H5, H7</code>)!
   </details>

3. **Puzzle 3 (Real Speaker Warmth):** Our real speaker model is `≈ 6.47 Ω`
   in the `400 Hz` midrange and jumps to `≈ 30.4 Ω` at its `65 Hz` bass bounce.
   Which amp gives a bigger automatic bass bump: a transistor amp with
   **`DF = 160` (`Z_out = 0.05 Ω`)** or a tube amp with **`DF = 3.2`
   (`Z_out = 2.5 Ω`)**?
   <details>
   <summary>Peek at the Answer!</summary>
   <strong>The tube amp (<code>DF = 3.2</code>, <code>Z_out = 2.5 Ω</code>)!</strong>
   Its <code>2.5 Ω</code> output impedance creates a noticeable voltage divider
   against the <code>6.47 Ω</code> midrange (<code>6.47/8.97 = 72.1%</code>) that relaxes
   dramatically when the speaker climbs to <code>30.4 Ω</code> at <code>65 Hz</code>
   (<code>30.4/32.9 = 92.4%</code> → <code>+2.15 dB</code> free bass lift!).
   The transistor amp stays within <code>+0.05 dB</code> — essentially flat.
   </details>

4. **Puzzle 4 (Opposite Safety Hazards):** Which mistake risks arcing a
   transformer with `2,000 V` flyback spikes, and which mistake risks burning
   out output transistors with `100 A` surge current:
   **(A) Unplugging the speaker cable (`∞ Ω`)** vs. **(B) Touching the speaker
   wires together (`0 Ω` short)**?
   <details>
   <summary>Peek at the Answer!</summary>
   <strong>(A) Unplugging the speaker harms a TUBE amp</strong> (open circuit causes
   huge inductive voltage spike across the <code>OPT</code>!) — harmless to a transistor amp.<br>
   <strong>(B) Shorting the speaker wires harms a TRANSISTOR amp</strong> (stiff low-Z output
   pushes massive runaway current into <code>0 Ω</code>!) — usually far gentler on a tube amp!
   </details>

5. **Puzzle 5 (The Hybrid Secret):** In our Hybrid amp (Circuit C), why did we
   put a **`J2N5457` JFET buffer** between the `ECC83` tube plate (`100 kΩ`)
   and the transistor output stage?
   <details>
   <summary>Peek at the Answer!</summary>
   <strong>Impedance matching!</strong> Without the high-impedance JFET buffer
   (<code>470 kΩ</code> input), the low-impedance transistor bias network would load
   down the tube's <code>100 kΩ</code> plate resistor like a dead anchor — throwing away
   over <code>95%</code> of the tube's signal!
   </details>

6. **Puzzle 6 (Harmonics Are Frequencies):** A `1 kHz` sine wave is overdriven
   and produces `H3 = 22%` and `H5 = 4%`. At what frequencies do those two
   distortion components appear, and why is `H5` more irritating than `H2`
   (`2 kHz`) even when both have the same percentage?
   <details>
   <summary>Peek at the Answer!</summary>
   <code>H3 = 3 kHz</code> and <code>H5 = 5 kHz</code>. <code>H2 = 2 kHz</code>
   is exactly one octave above the note, so it blends consonantly. <code>H3</code>
   is an octave + fifth (punchy in small amounts), while <code>H5</code> and
   <code>H7/H9</code> are higher, clashing intervals that the ear hears as
   metallic, piercing "fizz." Harmonic order matters as much as percentage.
   </details>

7. **Puzzle 7 (The 10 W Transformer Gearbox):** A `10 W` amplifier drives an
   `8 Ω` speaker at `8.94 V rms` (`12.65 V` peak) and `1.12 A rms` (`1.58 A`
   peak). If the tube side uses an output transformer with turns ratio
   `N = 17.7 : 1`, what voltage and current does the primary see?
   <details>
   <summary>Peek at the Answer!</summary>
   <code>V_primary = 8.94 V × 17.7 ≈ 158 V rms (224 V peak)</code> and
   <code>I_primary = 1.12 A / 17.7 ≈ 63 mA rms (89 mA peak)</code>. The power is
   still about <code>158 × 0.063 ≈ 10 W</code>. The transformer did not create
   energy; it traded high voltage / low current for low voltage / high current.
   </details>

---

## Where to Go Next

- **Power tubes and the iron around them:** [Power Tubes — Triodes, Pentodes &
  Output Transformers](../tubes/power-tubes-junior-guide.md) and its
  [interactive workbench](../../interactive/power-tubes-junior-lab.html); then
  [Output & Power Transformers for Tube Amps](../tubes/tube-output-power-transformer-junior-guide.md)
  ([Lab 19](../../interactive/tube-output-power-transformer-lab.html)) for real
  `OPT`/`PT` parasitics, taps, and `VA` sizing.
- **Tube basics in plain language:** [How Triodes Work](../tubes/triode-junior-guide.md)
  and [How Pentodes Work](../tubes/pentode-junior-guide.md).
- **Transistor side:** [Transistor Preamps](transistor-preamp-junior-guide.md)
  and [Transistor Amps, Speakers & Transformerless Power](transistor-amp-speaker-power-junior-guide.md).
- **Speaker impedance and response plots:** [Speaker Impedance `Z(f)` &
  Crossovers](speaker-impedance-plots-junior-guide.md) and [Speaker & Headphone
  Response Plots](speaker-headphone-response-junior-guide.md).
- **Feedback and damping deep dive:** [Tube Negative Feedback & Damping
  Factor](../tubes/tube-nfb-damping-junior-guide.md).
- **How the tube model works under the hood:** [Beginner's Visual Guide to the
  Koren Vacuum-Tube Model](../tubes/koren-tube-model-guide.md).
- **See all nineteen tube circuit labs:** [Nineteen Hands-On Junior Tube
  Labs](../tubes/tube-circuits-junior-labs.md).
