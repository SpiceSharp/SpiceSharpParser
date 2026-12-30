# Junior Guide & Lab: Reading Speaker & Headphone Response Plots (Targets, Rooms, `1/8th` Rule & Ringing)

[Audio circuits](README.md) · [Open Interactive Response Lab](../../interactive/speaker-headphone-response-lab.html) · [← Previous: Speaker Impedance `Z(f)` & Crossovers](speaker-impedance-plots-junior-guide.md) · [Transistor vs. Tube Audio](transistor-vs-tube-audio-junior-guide.md) · [Tube SRPP Headphone OTL (Lab 17)](../tubes/tube-ultralinear-srpp-junior-guide.md)

**Look up a neutral studio monitor speaker and its frequency response plot is
a straight horizontal line (`0 dB`). Then look up a neutral studio headphone
and its graph has a massive `+10 dB` mountain sticking straight up at `3 kHz`!**

Why isn't a "flat" headphone flat? Why does a `$3,000` speaker still show
wild `±10 dB` bass hills in a living room? Why can a `30 Ω` laptop jack wreck
a `16 Ω` multi-BA IEM while leaving a planar headphone untouched? And what do
**Spinorama**, **Baffle Step**, **`dB/mW` vs. `dB/V`**, and **Waterfall / Step
Response** plots actually tell you?

> **Explore both speakers & headphones live!** Open the offline
> [Speaker & Headphone Response Workbench](../../interactive/speaker-headphone-response-lab.html)
> to compare **Harman target curves**, sweep headphone amp **`Z_out`** across
> **Planar, `300 Ω` Dynamic, and `16 Ω` Multi-BA IEMs**, convert **`dB/mW` ↔
> `dB/Vrms`**, move **living-room standing waves**, and watch **high-`Q` cone
> breakup ringing** appear in real time!

---

## If You're Still Confused, Start With These Six Sentences

1. **A speaker is measured in a room/anechoic chamber, while a headphone is
   measured at your eardrum.** A flat on-axis speaker sounds natural; a
   headphone that measures flat at the eardrum sounds bright because your ear's
   pinna naturally boosts around `3 kHz`.
2. **Headphone target curves add that ear gain back.** Harman-style targets
   include a `+10` to `+14 dB` region around `3 kHz` plus bass shelf preferences;
   a "flat" headphone plot is not the same as a "neutral" speaker plot.
3. **Sensitivity and impedance determine how hard a headphone is to drive.**
   `dB/mW` measures power efficiency; `dB/V` measures voltage sensitivity; low-
   impedance multi-driver IEMs can draw lots of current, while high-impedance
   dynamics need voltage swing.
4. **Amplifier output impedance forms a divider with headphone impedance.** The
   `1/8th rule` says `Z_out ≤ Z_headphone / 8` so the frequency response does not
   skew as the headphone's impedance changes with frequency.
5. **Speakers are directional and room-dependent.** On-axis response, `60°`
   off-axis response, baffle step, and room modes all change what you hear; a
   spinorama-style set of curves describes directivity and room interaction.
6. **Time-domain ringing matters too.** High-`Q` cone/driver breakup can ring
   after a step or impulse; a frequency-response peak and a CSD/step tail are
   two views of the same resonance.

### What This Guide Is NOT

- **Not "flat headphone response = flat speaker response."** The ear canal and
  pinna are part of the headphone measurement; targets include ear gain.
- **Not "lower impedance always means easier to drive."** Low impedance can
  demand more current; sensitivity (`dB/mW` vs. `dB/V`) and amp current
  capability matter.
- **Not "amp power is all that matters."** Output impedance, noise floor, gain
  range, and channel matching can matter more, especially with sensitive IEMs.
- **Not "a target curve is universal truth."** Preference varies with age,
  listening level, fit, and individual ear shape; targets are useful baselines,
  not laws.
- **Not "room EQ fixes everything."** Equalization can tame peaks, but deep
  cancellation nulls and early reflections cannot be repaired with simple
  magnitude EQ.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine sitting at your kitchen table with three everyday audio gadgets lined up in front of you: a **bookshelf speaker**, a pair of **over-ear studio headphones**, and a pair of **tiny in-ear earbuds (IEMs)**. All three play the exact same song — yet their measurement charts look like they came from three different planets! Here is the whole mystery explained in four plain stories:

1. **Why a "Flat" Headphone Graph Has a Huge Mountain at `3 kHz` (Your Built-In Ear Megaphone!):**
   Look at your friend's ear across the table. Notice it is NOT a flat hole drilled into the side of their skull! All those curved folds of cartilage (your **pinna**) plus your ear canal act like a natural acoustic **megaphone** tuned to **`~3,000 Hz`** — the exact pitch of human consonants (`"t"`, `"k"`, `"s"`) so our ancestors could hear footsteps and voices clearly!
   * When a **loudspeaker** plays across your room, the sound travels *into* your built-in ear megaphone and gets a free `+10 dB` boost at `3 kHz`. So the speaker itself just needs to play **flat (`0 dB`)**!
   * When **headphones** clamp over your outer ear — or **earbuds** plug straight past it — they turn off part or all of your built-in megaphone! So for a singer to sound normal and lifelike, a neutral headphone **must** have a `+10 to +14 dB` hill built right into its `3 kHz` response. A truly horizontal headphone graph would sound dull and muffled, like listening through a sofa cushion!
2. **Why Some Headphone Jacks Ruin Certain Earbuds (The Tug-of-War Rope!):**
   Every headphone jack has a tiny hidden internal resistance (`Z_out`) sitting in series before the plug — `0.5 Ω` on a modern phone dongle, or `30 Ω` on an old laptop or vintage stereo receiver. Now picture a tug-of-war over the musical voltage: the jack's hidden resistor pulls one side, and your headphone pulls the other.
   * On a **Planar** headphone, the impedance is a flat `32 Ω` at every pitch — so the tug-of-war is identical for bass and treble. Volume gets quieter, but the **tone doesn't budge a single drop!**
   * On a **Multi-BA IEM** (tiny earbuds with separate miniature bass and treble drivers), impedance might swing wildly from `12 Ω` at vocals up to `34 Ω` at cymbals. Against a `30 Ω` laptop jack, the earbuds lose the tug-of-war at vocals (only getting `30%` of the voltage!) while winning at cymbals (getting `55%`!) — accidentally turning your expensive earbuds into a screechy treble monster! Keeping the amp's `Z_out` tiny (`≤ 1/8th` of the headphone) guarantees the headphone wins almost the whole rope at EVERY pitch!
3. **Why Your Bedroom Ruins Even a `$5,000` Speaker Below `250 Hz` (Bathtub Sloshing!):**
   Deep bass waves are **enormous** — a `40 Hz` bass note is **`8.6 meters` (`28 feet`) long**! When that giant wave bounces between your front and back walls, it sloshes just like bathwater in a tub. At certain exact pitches (**room modes**), the bouncing waves pile up on top of each other (`+12 dB` booming mud!), while just a few steps away they crash head-on and erase each other (`−12 dB` empty hole!).
4. **Why Some Speakers Sound "Metallic" Even When Their Frequency Graph Looks Fine (Cutting Board vs. Dinner Bell!):**
   Tap a thick wooden cutting board with a spoon: *"Thock!"* — the sound stops dead the instant the spoon lifts (**well-damped, low `Q`**). Now tap a thin metal frying pan or brass bell: *"TIIIIINNNNGGG!"* — it keeps ringing loudly long after you stop hitting it (**poorly damped, high `Q`**). A normal frequency-response plot only shows *how loud* a speaker plays a steady tone; **Step Response** and **Waterfall (`CSD`)** plots reveal whether the speaker cone stops dead like wood or rings on like a frying pan!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every single technical term and symbol in this guide decoded into plain everyday English:

| Symbol or Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`SPL` (`dB`)** | **Sound Pressure Level** — how loud air pushes against your eardrum, measured in decibels (`dB`). | Brightness of a lamp, but for loudness (`+10 dB` sounds roughly twice as loud!). |
| **Target Curve (`Harman` / `DF`)** | The "ideal reference line" for headphones that includes the missing `+10 to +14 dB` ear-megaphone peak at `3 kHz`. | A tracing stencil: lay a headphone graph on top of the target curve to see if it's bright, dark, or neutral! |
| **Pinna Gain** | The natural `+10 to +14 dB` acoustic boost around `2.7–3.5 kHz` created by your outer ear folds and ear canal. | Cupping your hands behind your ears to hear someone talking across the yard. |
| **Dynamic / Planar / Multi-BA** | The 3 headphone driver styles: **Dynamic** (mini paper/plastic cone + coil), **Planar** (thin flat foil sheet with printed wires — flat resistor!), **Multi-BA** (several tiny hearing-aid-style metal reeds with a mini crossover). | Dynamic = standard car speaker; Planar = flat drumhead; Multi-BA = a tiny 3-piece orchestra packed inside an earbud! |
| **`Z_out` & `Z_hp`** | `Z_out` = hidden internal Ohms inside the headphone amp jack. `Z_hp` = Ohms of your headphone/earbud. | Two sides of a voltage-divider tug-of-war! |
| **`1/8th` Rule** | Keep `Z_out ≤ Z_hp ÷ 8` so the amp's hidden resistor cannot warp the headphone's tone by more than `~0.5 dB`. | Making sure the garden faucet pipe is 8× wider than your spray nozzle so pressure stays steady. |
| **`dB/mW` vs. `dB/Vrms`** | Two ways to rate headphone loudness! **`dB/mW`** = loudness per 1 milliwatt (`0.001 W`) of *power*; **`dB/Vrms`** = loudness per `1.0 Volt` of *voltage* push. | `dB/mW` = miles per gallon; `dB/Vrms` = speed per inch you press the gas pedal! |
| **`Vrms` & `mA`** | **`Vrms`** = effective steady-equivalent AC voltage (`Peak ÷ 1.414`). **`mA`** = milliamps (`0.001 A`), tiny electrical current flow. | `Vrms` = steady water pressure; `mA` = tiny trickle of gallons per minute. |
| **`Spinorama` (`CEA-2034`)** | A full 360° set of speaker measurements (`0°` straight ahead PLUS `30°–70°` sideways/up/down) showing how the speaker behaves in a real reflective room. | Checking a movie screen both straight-on AND from the side seats before buying it. |
| **Directivity Index** | How smoothly a speaker narrows its sound beam from wide bass to focused treble. Smooth directivity = clean room sound that loves EQ! | A smooth soft flashlight beam vs. a broken lens with weird bright rings around the edges. |
| **Baffle Step (`f_bs`, `2π` vs `4π`)** | Below `f_bs ≈ 115 ÷ Width`, long bass waves wrap behind the speaker box (`4π` full sphere) instead of bouncing forward off the front face (`2π` half sphere), dropping forward bass `−6 dB`. | Yelling with your back against a brick wall (`2π`, louder forward) vs. standing in an open field (`4π`, sound leaks behind you). |
| **`R_bsc \|\| L_bsc`** | **Baffle-Step Compensation** — a resistor and coil wired side-by-side (`\|\|`) in series with the woofer to gently lower mids/treble `~5–6 dB` so bass and treble match again! | Wearing lightly tinted sunglasses on the upper half of your view so bright sun and shady ground balance out. |
| **Standing Wave / Room Mode** | Exact bass pitches (`f_n = n × 343 ÷ (2 × L)`) where waves bounce cleanly between parallel walls, creating giant `+12 dB` boom spots and `−12 dB` dead spots. | Sloshing bathwater at the exact tub rhythm so waves pile up at the walls! |
| **Schroeder Frequency** | The crossover pitch (`~200–300 Hz` in most homes) below which **your room** dominates the sound far more than the speaker itself! | The border line where the room's acoustics grab the steering wheel away from the speaker. |
| **`PEQ` (Parametric EQ)** | Surgical digital tone control letting you pick the exact frequency, width, and cut/boost (`dB`) — great for slicing off narrow room bass booms! | Precision tweezers for sound (unlike clumsy Bass/Treble knobs that grab half the song at once). |
| **Step Response & `CSD` Waterfall** | Time-domain tests showing what happens right *after* a sharp musical hit: **Step Response** shows overshoot and decay; **Waterfall (`CSD`)** shows which frequencies keep ringing over milliseconds. | Slow-motion video of a drumhead after the stick lifts — does it freeze or keep trembling? |
| **`Q` (Quality Factor)** | How sharp and "ringy" a resonance is! **`Q = 0.7`** = tight, crisp, zero ring (wooden table). **`Q = 6.0`** = huge `+15 dB` spike + long metallic ring (frying pan!). | Shock absorbers on a car: good shocks (`Q = 0.7`) settle in one bounce; dead shocks (`Q = 6`) bounce six times! |
| **`THD` & `Fletcher-Munson`** | **`THD`** = Total Harmonic Distortion (extra unwanted overtones added by a speaker). **Fletcher-Munson** = our ears are super sensitive at `1–4 kHz` and much less sensitive at deep `35 Hz` bass! | A tiny stain on a white shirt (`2 kHz`) screams at you, while a big smudge on dark jeans (`35 Hz`) barely shows. |
| **`PULSE(...)`** | A SPICE voltage source that snaps instantly from `0 V` to `1 V` like flipping a light switch — used to test Step Response! | Tapping a speaker with a battery wire for 5 milliseconds to watch how cleanly it jumps and settles. |

</details>

---

## Visual Summary: How to Read the Headphone & Speaker Response Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Ear target diagram](../../figures/speaker-headphone-ear-target-diagram.svg) | Why speakers measure flat on-axis while over-ear headphones/IEMs need `+10–14 dB` pinna gain around `3 kHz` | Compare the speaker path through the room/ear with the headphone path directly into the ear canal; the target compensates for the ear's natural resonance. |
| [Headphone target and impedance plot](../../figures/headphone-target-and-zout-plot.svg) | Left: Harman target vs. raw flat response and open-back roll-off. Right: frequency-response skew from `30 Ω` amp output impedance across planar, `300 Ω` dynamic, and `16 Ω` multi-BA headphones | Left: read dB vertically and log frequency horizontally — a flat line is not the target; compare how it misses the `3 kHz` ear-gain region and bass shelf. Right: the higher the amp `Z_out` relative to headphone impedance, the larger the frequency-response tilt. |
| [Room and ringing plot](../../figures/speaker-room-spinorama-csd-plot.svg) | Left: anechoic on-axis, `60°` off-axis, and living-room bass modes. Right: well-damped vs. high-`Q` cone-breakup ringing step response | Left: read directivity by comparing on-axis vs. off-axis curves; room modes appear as narrow bass peaks/dips. Right: read time horizontally — a high-`Q` resonance keeps ringing after the step. |

**How to read the headphone impedance-skew plot:** the amp and headphone form a
voltage divider at every frequency. If `Z_out` is `30 Ω` and the headphone is
`16 Ω`, a large fraction of the drive voltage is lost and the response follows
the headphone's impedance curve; with a `300 Ω` headphone the same amp has much
less effect. **How to read the room plot:** the on-axis curve is only one
slice; off-axis curves tell you how much reflected sound changes the timbre,
and the bass modes show why two rooms can sound very different with the same
speaker.

---

## 1. Everyday Intuition: Cupping Your Ears, Singing in the Shower & Hitting a Frying Pan!

Four famous audio plots confuse almost every newcomer — until you link each one to an everyday sound you already know by heart:

1. **Why Neutral Headphones Peak `+10 dB` at `3 kHz` = Cupping Your Hands Behind Your Ears:**
   Your outer ear (**pinna**) and ear canal are a natural acoustic megaphone tuned to **`~3 kHz`** (human voice clarity!). Room speakers shoot sound *through* that megaphone, so the speaker itself measures flat (`0 dB`). Headphones strap *over* (or inside!) your ears and bypass that megaphone — so a neutral headphone **must** bake a **`+10 to +14 dB` peak at `3 kHz`** into its graph, or singers sound muffled like they're under a thick blanket!
2. **Room Standing Waves (`±12 dB`) = Singing in a Tiled Bathroom:**
   Hum slowly up a scale in a tiled shower — one note suddenly **booms** (`+12 dB` standing-wave peak!) while the very next note feels weirdly **empty** (`−12 dB` cancellation null!). Every rectangular bedroom does the exact same thing below `~250 Hz`!
3. **Baffle Step (`−6 dB` Bass Loss) = Speaking in an Open Field vs. Standing Against a Brick Wall:**
   Stand with your back against a wall and your voice projects forward (`2π` space — louder!). Walk into the middle of a field and deep bass wraps all the way behind the speaker (`4π` space), dropping forward bass by **`−6 dB`**!
4. **High-`Q` Cone Breakup Ringing = Tapping a Wooden Table vs. a Metal Frying Pan:**
   A well-damped speaker stops dead the millisecond the drumstick lifts (like a wooden table). A poorly damped metal-cone breakup mode keeps singing a **`4 kHz` metallic "ting!"** long after the note ended (sticking straight out on a Waterfall / Step Response plot!).

### Why Flat Speakers Are Horizontal — While Neutral Headphones Peak `+10 dB` at `3 kHz`!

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

![Architecture diagram explaining why speakers measure flat on-axis while over-ear headphones and IEMs require a +10 to +14 dB 3 kHz pinna gain peak to match the eardrum's natural response.](../../figures/speaker-headphone-ear-target-diagram.svg)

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
  ([Lab 17](../tubes/tube-ultralinear-srpp-junior-guide.md))!
- **`32 Ω` Dynamic:** Wants `Z_out ≤ 4 Ω`.
- **`12–16 Ω` Multi-BA IEM:** Demands **`Z_out ≤ 1 Ω`** (modern solid-state
  dongles & desktop amps sit at `0.1 – 0.5 Ω`!).

> **Worked Example 1 — Why `$300` Multi-BA Earbuds Sound Thin & Weird on an Old Laptop or Airplane Jack (`30 Ω`), Yet Awesome on a `$9` USB-C Dongle (`0.5 Ω`):**
> A multi-driver IEM's impedance might dip to `12 Ω` at `400 Hz` and climb to `48 Ω` at `5 kHz`. Plug it into a `30 Ω` jack: `400 Hz` only receives `12 / (30 + 12) = 28.6%` of the amp's voltage, while `5 kHz` receives `48 / (30 + 48) = 61.5%` — **automatically cranking treble up by `+5.5 dB`!** Plug the exact same earbuds into a `0.5 Ω` dongle (`0.5 ≤ 12/8`) and the skew shrinks to **`+0.2 dB` (totally pure!)**. Meanwhile, a `32 Ω` **Planar** headphone is a flat resistor at every frequency, so even a `30 Ω` jack causes **`0.00 dB`** of tonal shift!

> **Worked Example 2 — "Can My Phone Drive `300 Ω` Sennheiser HD600s?" (Mental Check):**
> Look up HD600 sensitivity: `~97 dB/mW` at `300 Ω`. Convert to volts: `97 + 10·log10(1000 / 300) = 97 + 5.2 = 102.2 dB per 1.0 Vrms`!
> * A **`1.0 Vrms` phone dongle** reaches **`102 dB` peaks** (`~85 dB` average listening — totally usable for pop/rock, slightly tight on quiet orchestral music!).
> * A **`4.0 Vrms` desktop amp** adds `+12 dB` more voltage swing → **`114 dB` effortless peaks**, while drawing only **`13 mA`** of current!

![Two-panel headphone plot showing the Harman over-ear target curve versus raw flat response and open-back roll-off on the left, and frequency-response skew from a 30-ohm amp output impedance across planar, 300-ohm dynamic, and 16-ohm multi-BA IEM loads on the right.](../../figures/headphone-target-and-zout-plot.svg)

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

> **Worked Example 3 — Free Acoustic Tuning in Your Own Bedroom (Zero Dollars!):**
> * **Problem: Thin bass on bookshelf speakers.** Move them **`6 inches` closer to the front wall** — the wall bounces wrapping bass forward, restoring **`+3 to +6 dB`** of free Baffle-Step warmth!
> * **Problem: One bass note booms (`80 Hz` in a `4.3 m` room).** Move your listening chair `1.5 feet` forward out of the rear-wall pressure zone, or apply a single narrow **`−6 dB` PEQ cut at `80 Hz`** — instant night-and-day clarity!

### 4. Time-Domain Plots: Step Response & Waterfall (`CSD`)
A frequency-response graph hides **how long a resonance keeps ringing** after
the drumstick stops!
- **Step Response:** Applies a sudden DC step. A well-damped driver (`Q ≈ 0.7`)
  rises crisply and settles cleanly; a high-`Q` metal-cone breakup mode
  (`Q = 6` at `4 kHz`) overshoots by **`> 70%`** and rings with an audible
  metallic tail (showing up as a long ridge sticking out toward you on a 3D
  **Waterfall / Cumulative Spectral Decay** plot!).

![Two-panel speaker response plot showing anechoic on-axis, 60-degree off-axis, and living-room standing-wave bass modes on the left, and well-damped versus high-Q cone breakup ringing step response on the right.](../../figures/speaker-room-spinorama-csd-plot.svg)

---

## Slow-Motion Freeze-Frame: Follow ONE Musical Signal Pin-by-Pin!

Let's slow time down and trace **ONE real `1.00 V` peak audio signal** pin-by-pin with zero skipped math steps — first into our **`16 Ω` Multi-BA IEM** (comparing a `30 Ω` laptop jack vs. a `0.5 Ω` USB-C dongle), and then through our **Baffle-Step Compensation network**!

```text
AMP SOURCE (1.00 V) ──[ Z_out (30 Ω or 0.5 Ω) ]──( IEM Plug )──[ IEM Impedance Z_hp(f) ]── GND
```

### Trace A: Multi-BA IEM on a `30 Ω` Laptop Jack vs. a `0.5 Ω` USB-C Dongle

First, check how our SPICE Multi-BA IEM's impedance changes between a warm **`400 Hz` vocal note** and a sparkling **`5,000 Hz` cymbal note** (from the two parallel driver branches: bass driver `12 Ω + 1.4 mH` alongside treble driver `48 Ω + 2.2 µF`):
* **At `400 Hz` (Vocals):** The tiny `2.2 µF` treble cap has `181 Ω` reactance (almost an open switch), while the bass coil (`1.4 mH`) only adds `3.5 Ω` to `12 Ω`. Combined impedance at `400 Hz`: **`|Z_hp| ≈ 12.50 Ω`**!
* **At `5,000 Hz` (Cymbals):** Now the bass coil climbs to `44 Ω` while the treble cap drops to `14.5 Ω` in series with `48 Ω`. Combined impedance at `5,000 Hz` jumps up to **`|Z_hp| ≈ 34.18 Ω`**!

Now freeze time at **three snapshots** on the **`30 Ω` laptop jack**:

1. **Freeze-Frame (a) — Silence / Idle (`t = 0 ms`, `V_src = 0.00 V`):**
   * Source sits at `0.00 V` DC (no music playing). Current = `0.00 mA`. Voltage at the IEM plug = `0.00 V`. The tiny armature reeds rest dead-center inside your ears.
2. **Freeze-Frame (b) — Positive Wave Peak (`V_src = +1.000 V`):**
   * **For the `400 Hz` Vocal Peak (`Z_hp ≈ 12.50 Ω`):**
     * Total Ohms in the chain (`Z_out + Z_hp` vector sum): `~42.29 Ω`.
     * Current flowing out of the laptop jack: `1.000 V ÷ 42.29 Ω = +0.0236 A` (`+23.6 mA`).
     * Voltage wasted across the laptop's hidden `30 Ω` resistor: `0.0236 A × 30 Ω = +0.708 V`!
     * Voltage actually reaching your ear: **`0.0236 A × 12.50 Ω = +0.296 V`**! *(Over 70% of the vocal vanished inside the laptop!)*
   * **For the `5,000 Hz` Cymbal Peak (`Z_hp ≈ 34.18 Ω`):**
     * Total Ohms in the chain (`30 Ω + (29.06 + j18.00) Ω`): `|Z_total| = 61.74 Ω`.
     * Current flowing out of the jack: `1.000 V ÷ 61.74 Ω = +0.0162 A` (`+16.2 mA`).
     * Voltage actually reaching your ear: **`0.0162 A × 34.18 Ω = +0.554 V`**!
   * **Compare Cymbals vs. Vocals:** `0.554 V ÷ 0.296 V = 1.872×` louder treble! Convert to decibels: `20 × log10(1.872) =` **`+5.45 dB` accidental treble boost!!**
3. **Freeze-Frame (c) — Negative Wave Valley (`V_src = −1.000 V`):**
   * Everything flips cleanly in reverse! Current flows back *into* the jack (`−23.6 mA` at `400 Hz`, `−16.2 mA` at `5 kHz`), and the voltage across your earbuds swings to **`−0.296 V`** (vocals) vs. **`−0.554 V`** (cymbals), pulling the reeds inward by the exact same lopsided `+5.45 dB` ratio!

**Now swap ONLY the amp from `30 Ω` to a `$9` `0.5 Ω` USB-C Dongle (`V_src = +1.000 V`):**
```text
At 400 Hz (Z_hp = 12.50 Ω):  Total ≈ 12.99 Ω  ->  Ear gets 12.50 ÷ 12.99 = +0.962 V!
At 5 kHz  (Z_hp = 34.18 Ω):  Total ≈ 34.61 Ω  ->  Ear gets 34.18 ÷ 34.61 = +0.988 V!
Ratio = 0.988 ÷ 0.962 = 1.027×  ->  20 × log10(1.027) = +0.23 dB! (DEAD PURE!)
```

### Trace B: Baffle-Step Compensation (`6.8 Ω || 2.2 mH` Into `8 Ω` Woofer) at `1.00 V` Peak
```text
AMP (+1.00 V) ──[ R_BSC = 6.8 Ω || L_BSC = 2.2 mH ]──( woof )──[ RWOOF = 8.0 Ω ]── GND
```
* **At `100 Hz` (Deep Bass):** The inductor's impedance is tiny: `X_L = 2 × 3.1416 × 100 × 0.0022 = 1.38 Ω`. Because `1.38 Ω` is way easier to flow through than `6.8 Ω`, almost all bass current takes the inductor shortcut! Voltage reaching `woof` = **`+0.955 V`** (almost ZERO loss — deep bass stays big and full!).
* **At `4,000 Hz` (Upper Midrange):** Now the inductor's impedance skyrockets: `X_L = 2 × 3.1416 × 4,000 × 0.0022 = 55.3 Ω`! Current detours through the `6.8 Ω` resistor instead. Simple voltage divider: `8.0 Ω ÷ (6.8 Ω + 8.0 Ω) = 8.0 ÷ 14.8 =` **`+0.541 V`** (exact SPICE value with parallel `55.3 Ω`: **`+0.543 V`**, which is **`−4.90 dB`** below `100 Hz`!). That gentle `~5 dB` shelf counteracts the wooden box's `−6 dB` bass wrap-around so vocals and bass arrive balanced at your couch!

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

### Scenario 1 — The Healthy Sweet Spot (`0.5 Ω` Dongle + Harman-Tuned IEMs / Well-Damped Speaker Away From Room Corners)
* **Setup:** `16 Ω` Multi-BA IEM on a `0.5 Ω` USB-C dongle (`Z_out ≤ 12/8 = 1.5 Ω`), OR a smooth-directivity speaker with Baffle-Step Compensation, `Q = 0.7` damped drivers, and one narrow `−6 dB` PEQ cut on your room's worst bass boom.
* **What happens electrically & acoustically:** Tonal skew stays under `0.25 dB`, transient drum hits rise crisply and stop dead with only `4%` overshoot, and vocals sit right on the ear's natural pinna target.
* **What you actually hear:** Natural human voices, snappy kick drums that punch and vanish cleanly, zero fatigue, and realistic soundstage width.

### Scenario 2 — Beginner Mistake #1: Plugging Expensive `16 Ω` Multi-BA Earbuds Into an Old `30 Ω` Laptop or Airplane Seat Jack
* **What goes wrong:** `30 Ω` violates the `1/8th` rule by **20×**! As we just calculated step-by-step, `400 Hz` drops to `0.296 V` while `5 kHz` stays up at `0.554 V` — accidentally cranking treble up by **`+5.45 dB`**!
* **What you actually hear:** **Thin, tinny, ice-pick-sharp cymbals**, harsh hissing `"Sss"` sounds on vocals, and weak, hollow bass — making you swear your `$300` earbuds are broken!
* **The 1-Step Fix:** Plug the exact same earbuds into a `$9` USB-C dongle (`Z_out ≈ 0.5 Ω`) or modern solid-state headphone amp (`Z_out < 1 Ω`). All `+5.45 dB` of shrill warp disappears instantly!

### Scenario 3 — Beginner Mistake #2: Boosting a Deep `−12 dB` Living-Room Bass Null With Parametric EQ!
* **What goes wrong:** You run a room-measurement mic and spot a scary `−12 dB` canyon at `80 Hz`. Instinctively, you grab your PEQ app and push `80 Hz` **UP by `+12 dB`**! Remember: every `+3 dB` doubles amplifier power — so `+12 dB` demands `2 × 2 × 2 × 2 =` **`16×` more amplifier watts**! Even worse, a room null happens because the back-wall reflection arrives `180°` out of phase and cancels the direct wave — making the speaker `16×` louder makes the reflection `16×` louder too, so they STILL cancel out!
* **What you actually hear:** Almost **zero improvement** in `80 Hz` bass — PLUS your woofer makes scary **"FLAP-CLACK!"** bottoming noises and your amp clips into nasty fuzz on heavy basslines!
* **The 1-Step Fix:** Set that `+12 dB` boost back to **`0 dB`**, move your chair or speakers `1.5–2 feet` forward/backward out of the wall null, and ONLY use PEQ to **cut** narrow `+8 to +12 dB` bass peaks!

### Scenario 4 — Beginner Mistake #3: Skipping Baffle-Step Compensation OR Ignoring a `Q = 6` Metal-Cone Breakup Spike
* **Mistake 4A (Narrow Speaker in Middle of Room Without Baffle-Step Compensation):** Pulling a narrow `25 cm` bookshelf speaker `4 feet` out from the wall with zero `R_bsc || L_bsc` lets everything below `~460 Hz` wrap behind the box (`−6 dB` bass drop!).
  * **What you actually hear:** **Thin, lightweight, "small table radio" tone** with almost no chest warmth on male vocals or acoustic guitars.
  * **The 1-Step Fix:** Either slide the speakers `6–10 inches` closer to the front wall (free boundary reinforcement!) OR wire a `6.8 Ω || 2.2 mH` Baffle-Step shelf into the woofer crossover!
* **Mistake 4B (Letting a `Q = 6` Metal Cone Play Straight Through Its `4 kHz` Breakup Resonance):** Instead of stopping dead like a `Q = 0.7` cone (`1.04 V` peak), the cone shoots to `1.77 V` (`+77%` overshoot!) and rings for more than a full millisecond!
  * **What you actually hear:** **Glassy, metallic, "frying-pan ting"** on piano chords, electric guitars, and hi-hats that causes instant ear fatigue.
  * **The 1-Step Fix:** Cross the woofer over at least an octave *below* the breakup (`≤ 2 kHz` with a steep 2nd/3rd-order low-pass) or add a tiny tuned RLC notch trap right at `4 kHz`!

---

## 4. Guided Exercises in the Interactive Response Workbench

Open [speaker-headphone-response-lab.html](../../interactive/speaker-headphone-response-lab.html)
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

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Netlist A) (click to expand)</strong></summary>

Every part line follows `PartName  Pin1  Pin2  Value`:

* **`VIN src 0 DC 0 AC 1`**: A `1.0 V` pure AC audio generator pretending to be the music inside your headphone amplifier (wired between wire `src` and ground `0`).
* **`RZ_PL src hp_planar 30`** & **`RPL hp_planar 0 32`**: Test #1 — a high-impedance `30 Ω` laptop jack (`RZ_PL`) driving a `32 Ω` **Planar** headphone (`RPL`), which is a pure flat resistor at every frequency! Because both numbers are constant resistors, every pitch gets `32 ÷ (30 + 32) = 0.516 V` → **`0.00 dB` tonal change!**
* **`RZ_DY src hp_dyn 30`** + **`RDY_E 300`** + **`RDY_M 220` / `LDY_M 0.65` / `CDY_M 3.9u`**: Test #2 — the same `30 Ω` jack driving an HD600-style **`300 Ω` Dynamic** headphone! `RDY_E` is its `300 Ω` copper voice coil, while the parallel `220 Ω + 0.65 H + 3.9 µF` tank models its `~100 Hz` bass resonance bump (`1 ÷ (2π√(0.65 × 3.9e-6)) = 100 Hz`!). Because `30 Ω ≤ 300 ÷ 8`, the tilt stays tiny (`+0.20 dB`).
* **`RZ_IEM_LO src iem_clean 0.5`**: Test #3 — a clean modern **`0.5 Ω` USB-C dongle** feeding our Multi-BA IEM at wire `iem_clean`.
* **`RBA1_L iem_clean b1l 12`** & **`LBA1_L b1l 0 1.4m`**: The IEM's **bass balanced-armature driver** (`12 Ω` resistance + `1.4 mH` coil inductance) that carries low/mid notes cleanly while climbing in Ohms at high notes.
* **`RBA2_L iem_clean b2l 48`** & **`CBA2_L b2l 0 2.2u`**: The IEM's **treble balanced-armature driver** (`48 Ω` + `2.2 µF` bass-blocking crossover capacitor) wired in parallel with the bass driver!
* **`RZ_IEM_HI src iem_warped 30`** + `RBA1_H / LBA1_H / RBA2_H / CBA2_H`: Test #4 — the **EXACT same IEM**, now plugged into a **`30 Ω` high-impedance jack** (`iem_warped`) so we can see the `+5.45 dB` tonal wreckage directly!
* **`.AC DEC 40 20 20k`**: Sweeps AC frequency from `20 Hz` to `20 kHz` (`40` points per decade).
* **`.MEAS AC ... FIND VM(...) AT=...`**: Measures the exact voltage reaching all 4 headphones at `400 Hz`, `5 kHz` (and `100 Hz` for the `300 Ω` dynamic).
* **`.END`**: Tells SPICE to execute the simulation!

</details>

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

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Netlist B) (click to expand)</strong></summary>

* **`VAMP amp_in 0 DC 0 AC 1`**: A steady `1.0 V` AC amplifier output connected to wire `amp_in`.
* **`R_BSC amp_in woof 6.8`**: A `6.8 Ω` resistor placed between the amplifier (`amp_in`) and the woofer (`woof`). On its own, it would turn down ALL frequencies equally.
* **`L_BSC amp_in woof 2.2m`**: A `2.2 mH` inductor wired **side-by-side (in parallel)** across the exact same two wires (`amp_in` and `woof`)! For slow bass (`100 Hz`), this inductor acts like a near-short wire (`1.38 Ω`), letting bass breeze right past `R_BSC` untouched (`0.955 V`). For midrange & treble (`4 kHz`), the inductor turns into a `55 Ω` wall, forcing current through `R_BSC` so mids drop gently down to `0.543 V`!
* **`RWOOF woof 0 8`**: Our `8 Ω` speaker woofer wired from `woof` to ground (`0`).
* **`.AC DEC 40 20 20k`**: Sweeps from `20 Hz` to `20 kHz`.
* **`.MEAS AC bsc_100hz / bsc_500hz / bsc_4k`**: Checks the voltage at the woofer in deep bass (`100 Hz`), right in the middle of the baffle-step transition (`500 Hz`), and up in the flat upper shelf (`4 kHz`).
* **`.END`**: End of netlist.

</details>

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

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Netlist C) (click to expand)</strong></summary>

* **`VSTEP in 0 PULSE(0 1 0.05m 1u 1u 5m 10m)`**: A **step-function voltage generator**! Here is what all 7 numbers inside `PULSE(...)` mean in plain English:
  * `0` = starts resting at `0 V` (silence).
  * `1` = jumps straight up to `+1.0 V` (the sharp drum hit!).
  * `0.05m` = waits `0.05 milliseconds` before flipping on so you can see the flat `0 V` baseline first.
  * `1u` = rises from `0 V` to `1 V` in `1 microsecond` (`0.000001 s` — razor-sharp snap!).
  * `1u` = fall time (`1 µs`).
  * `5m` = stays held at `+1.0 V` for `5 milliseconds` (longer than our `2 ms` window).
  * `10m` = repeats every `10 ms`.
* **`L_DAMP in n_d 1m`**, **`R_DAMP n_d out_damped 35.5`**, **`C_DAMP out_damped 0 1.58u`**: A 2nd-order RLC circuit mimicking a **well-damped `4 kHz` speaker cone**! Check its natural frequency: `1 ÷ (2π√(0.001 × 1.58e-6)) = 4,004 Hz`! And check its damping factor `Q = (1/R) × √(L/C) = (1/35.5) × √(1000 / 1.58) = (1/35.5) × 25.16 =` **`0.71`** (textbook crisp Butterworth step!).
* **`L_RING in n_r 1m`**, **`R_RING n_r out_ring 4.19`**, **`C_RING out_ring 0 1.58u`**: The **EXACT same `4 kHz` cone**, except we shrank the friction/damping resistor from `35.5 Ω` down to **`4.19 Ω`**! Now `Q = 25.16 ÷ 4.19 =` **`6.0`** — almost zero friction to stop the metal cone from vibrating like a bell!
* **`.TRAN 2u 2m 0 2u`**: Tells SPICE: *"Run a **Transient** (time-domain slow-motion movie!) from `0` to `2 milliseconds` (`2m`), taking crisp snapshots every `2 microseconds` (`2u`)!"*
* **`.MEAS TRAN peak_damped / peak_ring MAX V(...) FROM=0.05m TO=1m`**: Finds the highest peak overshoot each cone hits after the step switches on (`1.04 V` clean vs. `1.77 V` harsh metallic ring!).
* **`.END`**: End of netlist.

</details>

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

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — if the Harman headphone target has a gigantic `+10.5 dB` hill at `3 kHz`, why doesn't a Harman-tuned headphone sound piercingly loud and shrieky?!"**
   Because a measurement microphone inside an artificial ear coupler is sitting **at the eardrum** — AFTER the outer ear! If you put that exact same tiny microphone inside your own ear canal while listening to a completely flat `$5,000` studio speaker across the room, the microphone inside your ear ALSO measures a **`+10 to +14 dB` hill at `3 kHz`**! Your brain has lived with that `+10 dB` ear-canal resonance since the day you were born and calls it *"completely flat, natural sound."* Headphones simply have to draw that hill themselves because they cover up your outer ear!

2. **"Wait — earlier we said the `1/8th` rule requires `Z_out ≤ Z_hp ÷ 8`. For a `32 Ω` Planar headphone, `32 ÷ 8 = 4 Ω`. So why did plugging it into a `30 Ω` jack cause `0.00 dB` tonal skew?!"**
   Awesome question — you spotted the secret loophole! A voltage divider (`Z_hp ÷ (Z_out + Z_hp)`) ONLY changes the **tone (EQ)** if `Z_hp` **changes with frequency**! A `32 Ω` Planar magnetic driver has flat printed foil traces with almost zero resonance and zero voice-coil inductance — so it looks like a pure `32.0 Ω` resistor at `20 Hz`, `1 kHz`, AND `20 kHz`! Plugging it into a `30 Ω` jack drops ALL frequencies equally by `32 ÷ (30 + 32) = 0.516` (`−5.7 dB` quieter overall), so the **frequency balance stays `0.00 dB` flat!** (You just have to turn the volume knob up a bit more — and make sure the amp doesn't clip!)

3. **"Wait — what is the difference between `dB/mW` and `dB/Vrms`, and which one actually matters when plugging into my phone?"**
   * **`dB/Vrms`** tells you **how loud a headphone plays for a fixed Volume Knob Voltage** (like a `1.0 Vrms` phone dongle!). For checking *"Will my phone get loud enough?"*, **`dB/Vrms`** is the easiest number to read directly!
   * **`dB/mW`** tells you how efficiently the driver converts **electrical power** into sound — which depends on impedance! That's why a `32 Ω` headphone rated `100 dB/mW` (`115 dB/V`) plays almost **`+10 dB` louder** on the exact same phone dongle than a `300 Ω` headphone ALSO rated `100 dB/mW` (`105 dB/V`)!

4. **"Wait — what on earth do `2π` space and `4π` space mean? I haven't touched geometry class in years!"**
   Relax — you don't need a single formula from geometry! Imagine an invisible balloon expanding around a speaker:
   * **`4π` space** just means a **full 360° sphere** — deep bass waves are so wide they bend completely around the back of a small speaker box, spreading their energy in *every* direction (front AND back!).
   * **`2π` space** just means a **half-sphere (180°)** — high treble waves are tiny (`10 cm` or smaller!), so the wooden front face of the speaker acts like a brick wall bouncing 100% of the treble **forward** toward your sofa! Pushing all energy into half the space doubles the forward pressure = **`+6 dB`**!

5. **"Wait — why does a `300 Ω` headphone draw LESS current (`mA`) than a `32 Ω` headphone? Doesn't a 'hard-to-drive' `300 Ω` headphone need a giant powerhouse amp?"**
   That is one of the biggest audio myths ever! Look at Ohm's law: `Current = Voltage ÷ Ohms`.
   * A **`300 Ω` headphone** at `3.0 Vrms` draws only `3.0 ÷ 300 = 0.010 A` (**`10 mA`** — practically a trickle!), delivering `30 mW` (blasting `112 dB` on an HD600!). It needs **high Voltage swing (`Vrms`)**, NOT big current!
   * A **low-impedance `16 Ω` Planar headphone** at low sensitivity (`90 dB/mW`) needs way MORE **current (`mA`)** to hit the same volume! So "hard to drive" always has TWO flavors: *voltage-hungry* (high Ohms like `300–600 Ω`) vs. *current-hungry* (low Ohms + low sensitivity planars!).

6. **"Wait — how can I figure out my own bedroom's worst booming bass note right now without buying a measurement microphone?"**
   Just grab a tape measure! Measure the longest wall-to-wall distance `L` in meters (for example, `14 feet ≈ 4.3 meters`). Divide the speed of sound (`343 m/s`) by **`2 × L`**:
   * `2 × 4.3 = 8.6`.
   * `343 ÷ 8.6 =` **`40 Hz`** (first room boom!), **`80 Hz`** (second boom, `2 × 40`), and **`120 Hz`** (third boom, `3 × 40`)!
   Play a slow sine-wave sweep app on your speakers and listen as it passes `40 Hz`, `80 Hz`, and `120 Hz` — you will literally hear your bedroom walls sing right on cue!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Try predicting each answer in your head before peeking!

**Puzzle 1 (`1/8th` Rule Quick Check):** Your friend buys a **`24 Ω` Multi-BA IEM** (whose minimum impedance dips to `16 Ω`). What is the **highest safe `Z_out`** her headphone amplifier should have to obey the `1/8th` rule?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

Divide the **lowest** headphone impedance by `8`:
* `16 Ω ÷ 8 =` **`2.0 Ω`** maximum!
A modern `0.5 Ω` USB-C dongle or desktop amp (`0.5 ≤ 2.0`) will keep her IEMs 100% pure and accurate; an old `15 Ω` receiver jack will warp their tone!

</details>

**Puzzle 2 (`dB/mW` → `dB/Vrms` Conversion!):** A **`100 Ω`** headphone is rated **`100 dB/mW`**. How loud does it play with **`1.0 Vrms`** applied (`dB/Vrms`)? *(Hint: `1000 ÷ 100 = 10`, and `log10(10) = 1`!)*

<details>
<summary>Peek at the gentle step-by-step answer</summary>

Use the exact formula `dB/Vrms = dB/mW + 10 · log10(1000 / Z_hp)`:
1. `1000 ÷ 100 = 10`.
2. `log10(10) = 1.0`.
3. `10 × 1.0 = +10.0 dB`!
4. Add to `100 dB/mW`: `100 + 10 =` **`110.0 dB/Vrms`**!
*(Why? Because `1.0 V` across `100 Ω` delivers `P = V² / R = 1 / 100 = 0.010 W = 10 mW` — which is `10×` more power than `1 mW`, and `10×` power is ALWAYS `+10 dB`!)*

</details>

**Puzzle 3 (Find Your Room's Boom Frequency!):** Your cozy study is **`3.43 meters`** (`~11.3 feet`) long between the front and back walls. What is the **lowest (1st) standing-wave bass frequency** where those walls will boom? *(Speed of sound `c = 343 m/s`.)*

<details>
<summary>Peek at the gentle step-by-step answer</summary>

Use `f_1 = 343 ÷ (2 × L)`:
1. `2 × 3.43 = 6.86 meters`.
2. `343 ÷ 6.86 =` **`50 Hz`**!
*(And its next two multiples will ring at **`100 Hz`** and **`150 Hz`**!)*

</details>

**Puzzle 4 (Spot the Bad Cone in 1 Second!):** You compare two speakers' Step Response graphs: Speaker A jumps smoothly to `1.03 V` and goes dead flat within `0.15 ms`; Speaker B shoots up to `1.80 V` and wiggles up and down 8 times over `2 ms`. Which speaker sounds cleaner — and what does the other one sound like?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

**Speaker A** is far cleaner (`Q ≈ 0.7`, well-damped wooden-table stop)! **Speaker B** has a nasty high-`Q` cone breakup resonance (`Q > 6`, metal frying-pan ringing) and will sound **metallic, glassy, and fatiguing** on sharp vocals, pianos, and cymbals!

</details>
