# Junior Guide & Lab: Reading Speaker Plots, Impedance `Z(f)`, Phase, SPL & Crossovers

[Audio circuits](README.md) · [Open Interactive Speaker Lab](../../interactive/speaker-impedance-plots-lab.html) · [Next: Speaker & Headphone Response Plots →](speaker-headphone-response-junior-guide.md) · [Transistor Power Amps & Speakers](transistor-amp-speaker-power-junior-guide.md) · [Transistor vs. Tube Audio](transistor-vs-tube-audio-junior-guide.md) · [Tube Output Transformers (Lab 19)](../tubes/tube-output-power-transformer-junior-guide.md)

**The back of your loudspeaker says `"8 Ω"`. Then you touch a multimeter to its
terminals and read `6.4 Ω`, look up its datasheet, and see a wild mountain
range climbing to `35 Ω` at `65 Hz` and `60+ Ω` at `20 kHz`!**

What happened to `8 Ω`? Nothing is broken — **a real loudspeaker is an
electro-mechanical motor, not a resistor!** Understanding how to read
**Impedance `|Z(f)|`**, **Phase `∠Z(f)`**, **Acoustic Frequency Response
(`SPL`)**, **Sensitivity (`dB/W/m`)**, **Zobel networks**, and **2-Way
Crossovers** lets you match speakers to tube or transistor amplifiers, build
accurate SPICE speaker models, and spot hard-to-drive speakers in 10 seconds.

> **Sweep a real speaker live!** Open the offline
> [Speaker Impedance, Phase & SPL Workbench](../../interactive/speaker-impedance-plots-lab.html)
> to switch between **Sealed** and **Ported Bass-Reflex (double-hump!)**
> cabinets, toggle an exact **Zobel network (`C_z = L_e / R_e²`)** to flatten
> treble rise, design a **`2.5 kHz` 2-way crossover**, and test how sensitivity
> & phase angle (`EPDR`) stress your amplifier!

---

## If You're Still Confused, Start With These Six Sentences

1. **A loudspeaker is not an `8 Ω` resistor.** Its impedance is complex and
   changes with frequency: voice-coil resistance, voice-coil inductance, and
   the mechanical mass/spring/damping of the cone all contribute.
2. **The impedance plot shows magnitude `|Z(f)|`; the phase plot shows whether
   the speaker looks inductive or capacitive at each frequency.** A woofer has
   a tall peak at its mechanical resonance (`f_s`) and rises again in the
   treble because of voice-coil inductance.
3. **The Thiele-Small equivalent circuit models the speaker electrically.**
   `R_e` is the DC coil resistance, `L_vc` the coil inductance, and `R_m/L_m/C_m`
   model the cone's mechanical suspension, mass, and damping as an electrical
   resonance.
4. **A ported box creates two impedance humps around the tuning frequency; a
   sealed box has one main hump.** A Zobel network flattens the inductive
   treble rise so a crossover sees a more resistive load.
5. **SPL response plots show acoustic output versus frequency.** A driver's
   on-axis curve, off-axis dispersion, crossover slopes (`12 dB/oct` sealed,
   `24 dB/oct` ported), and guitar-cabinet roll-off all shape what reaches your
   ears.
6. **Amplifier output impedance and speaker impedance interact.** Where `|Z|`
   peaks, a high-`Z_out` tube amp delivers more voltage; a low-`Z_out`
   transistor amp stays flat. Nominal `8 Ω` is only a label; the real curve
   matters.

### What This Plot Guide Is NOT

- **Not "8 Ω means 8 Ω at every frequency."** `8 Ω` is a nominal rating; the
  actual minimum, resonance peak, and treble rise can vary widely.
- **Not "phase is too advanced to matter."** Phase tells you whether impedance
  is inductive or capacitive at a frequency, which affects crossover behavior
  and amplifier loading.
- **Not "a flatter impedance always sounds better."** Flatter impedance makes
  crossovers and amplifiers happier, but frequency response, directivity, and
  distortion still determine sound.
- **Not only about woofers.** Tweeters, full-range drivers, ports, cabinets,
  and room boundaries all create their own impedance/acoustic effects.
- **Not a substitute for measuring in your own room.** Plots are usually
  anechoic or semi-anechoic; room modes and boundary gain change the bass you
  actually hear.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Forget graphs and Greek letters for two minutes. Pull up a chair at the kitchen table and picture what is **actually sitting inside a wooden speaker box**.

A loudspeaker is just an **electric air-pump**. Glued to the back of that paper cone is a little spool of copper wire (the **voice coil**) floating inside a strong donut-shaped magnet, held centered by a bouncy rubber rim (the **surround**). When your amplifier pushes electricity forward through the coil, the magnet shoves the cone **outward**, pushing a puff of air toward your ears. When the amplifier pulls electricity backward, the magnet yanks the cone **inward**, pulling air back. Do that 100 times a second and your ears hear a deep bass guitar note. Do it 5,000 times a second and you hear a crisp snare drum snap!

Now here is why that `"8 Ω"` sticker on the back confuses EVERY beginner:

* **Think of `"8 Ω"` like a car's `"30 MPG"` sticker.** Does your car get *literally* `30.0 MPG` every single second? Of course not! Going up a steep hill it drops to `14 MPG`; coasting downhill it jumps to `55 MPG`. `"30 MPG"` is just an honest *rough average* so you know what kind of car you're buying.
* **Your speaker works the exact same way!** Its resistance to electricity changes wildly depending on **how fast the music is wiggling** (the frequency in Hertz, `Hz`):
  1. **When the music is totally frozen (`0 Hz`, DC — like a multimeter battery):** The cone doesn't move at all. The meter only measures the plain copper wire length — usually about **`6.4 Ω`** on an `"8 Ω"` speaker.
  2. **At the cone's favorite bounce speed (`~65 Hz`, deep bass):** Every rubber ring + heavy cone has one natural "boing!" speed, just like a ruler twanged off the edge of a desk. When the amplifier pushes at that exact bounce speed, the cone bounces so eagerly on its own that the moving coil acts like a mini bicycle dynamo and generates **reverse voltage** pushing *back* against the amp! Because the speaker pushes back, the amp barely has to send any current — and from the amp's point of view, "tiny current for normal voltage" looks like a **huge `30 Ω` wall**!
  3. **In the comfortable middle (`200–500 Hz`, warm vocals):** The cone stops coasting on its bounce, and the wiggles are still slow enough that magnetic inertia doesn't fight back yet. Here the speaker settles down near **`6.5–8.0 Ω`** — the calm valley that earns it the `"8 Ω"` nickname!
  4. **At blazing-fast treble (`5,000–20,000 Hz`, cymbals):** Now the amplifier is trying to yank the magnetic coil back and forth twenty thousand times a second. Coils hate sudden changes in current (that magnetic stubbornness is called **inductance**). The faster the note, the harder the coil resists — climbing up to **`50–75 Ω`**!

And what about **Phase** (those weird `+45°` and `−45°` curves)? Imagine pushing a friend on a playground swing:
* If you push **right as the swing starts moving forward** (`0°` phase), 100% of your effort becomes swinging height. Easy!
* If your push is **out of step with the swing's motion** (`+45°` or `−45°` phase), you end up pushing while the swing is still coming *at* you! You burn way more sweat just fighting your own timing. That's why an amplifier gets **much hotter** when a speaker's phase angle swings far away from `0°` — even if the Ohms look "safe"!

Finally, why do we need **Crossovers** and **Zobel networks**?
* **A Crossover** is simply a **two-lane traffic cop** inside a 2-way speaker box. One lane (an inductor coil) sends heavy bass notes to the big tough **woofer** and blocks treble. The other lane (a capacitor) sends delicate cymbals to the tiny featherweight **tweeter** and blocks booming bass that would blow the tweeter's fragile coil to smithereens in one second!
* **A Zobel Network** is a tiny two-part **$1 helper** (`1 resistor + 1 capacitor`) wired across the woofer so that when treble notes arrive, the woofer stops acting like a stubborn `75 Ω` magnetic coil and pretends to be a polite, flat `6.4 Ω` resistor. That keeps the traffic cop (the crossover) accurate so singers sound natural instead of honky!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Keep this cheat sheet right beside you as you read. Every single symbol or audio term in this guide is translated here into plain kitchen-table English:

| Symbol or Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`Ω` (Ohm)** | How hard a circuit resists electrical flow. Higher `Ω` = less current flows for the same push (voltage). | A narrow vs. wide drinking straw: narrow straw = high Ohms, wide straw = low Ohms. |
| **`Hz` and `kHz`** | Wiggles per second! `65 Hz` = 65 back-and-forth pushes per second (deep bass). `1 kHz` = `1,000 Hz`; `20 kHz` = `20,000 Hz` (top edge of human hearing). | Heartbeats per second — slow thump = low `Hz`, hummingbird wings = high `Hz`. |
| **`\|Z(f)\|`** | **Impedance magnitude at frequency `f`**. Simply "total Ohms at a specific musical pitch." The vertical bars `\|...\|` just mean "size only, ignore angle." | Your car's *actual* MPG right now on this exact hill (not the average sticker). |
| **`∠Z(f)` (Phase)** | **Phase angle** in degrees (`−90°` to `+90°`). Tells you whether current arrives *before* (`−°`, capacitive) or *after* (`+°`, inductive) the voltage push. | Pushing a playground swing right on beat (`0°`) vs. pushing early or late (`±45°`). |
| **`R_e`** | **DC copper resistance** of the voice coil wire (what a cheap multimeter measures at `0 Hz`). Always `~75–80%` of the sticker rating (`~6.4 Ω` for an `8 Ω` speaker). | Measuring the width of a hose while the water is completely still. |
| **`L_e` (or `L_vc`)** | **Voice-coil inductance** (measured in millihenries, `mH`). Magnetic "heaviness" of the copper coil that fights fast treble wiggles. | Trying to shake a heavy sledgehammer back and forth 10,000 times a second. |
| **`X_L = 2π f L_e`** | **Inductive reactance** — the extra Ohms caused by `L_e` at frequency `f`. Notice `f` is on top: double the pitch, double the Ohms! | Wind resistance on a bicycle: tiny at walking speed, huge at 50 mph. |
| **`C_es`, `L_es`, `R_es`** | The 3 mechanical parts of the cone translated into electrical twins: **`C_es`** = cone weight (mass), **`L_es`** = rubber rim springiness, **`R_es`** = air/foam friction. | A heavy weight (`C_es`) bouncing on a rubber band (`L_es`) inside honey (`R_es`). |
| **`f_s` / `f_c`** | **Resonant frequency** (`f_s` = bare speaker in open air; `f_c` = speaker mounted inside a sealed box). Where the cone naturally wants to bounce! | The one exact pitch a ruler makes when you twang it off a table edge. |
| **`f_L`, `f_B`, `f_H`** | The three landmarks of a **ported (bass-reflex)** box: `f_L` = lower impedance peak, `f_B` = the saddle valley where the air port tunes, `f_H` = upper peak. | Two hills (`f_L` and `f_H`) with a valley (`f_B`) right between them — like blowing across a soda bottle. |
| **`Back-EMF`** | Reverse voltage generated whenever a coil moves inside a magnet. It pushes *against* the amplifier, making current shrink and impedance jump up! | Pedaling an exercise bike whose magnetic brake pushes back harder the faster you spin. |
| **`Z_min` & `Z_nom`** | `Z_min` = lowest Ohms dip above bass resonance. `Z_nom` = the `"8 Ω"` or `"4 Ω"` marketing label printed on the back (`Z_min` must be at least `80%` of `Z_nom`). | Lowest point of a roller coaster valley (`Z_min`) vs. the ride's poster height (`Z_nom`). |
| **`EPDR`** | **Equivalent Peak Dissipation Resistance** — how hot a speaker with nasty phase angles *actually* makes a transistor amp feel, translated into plain resistor Ohms. | "Feels-like wind-chill temperature": `6 Ω` at `−45°` phase feels like a brutal `3 Ω` load to the amp! |
| **`SPL` & `dB/W/m`** | **Sound Pressure Level** (loudness in decibels) measured `1 meter` away when fed `1 Watt`. Every **`+3 dB`** higher sensitivity = needing **half** the amp watts! | Loudness "miles-per-gallon": a `99 dB` speaker shouts loud on a tiny `5 W` amp. |
| **`±3 dB` & `dB/oct`** | `±3 dB` = the usable "flat enough" frequency range (`−3 dB` = half acoustic power). `dB/oct` = how steeply loudness drops every time pitch halves (one musical octave). | Gentle ski slope (`−12 dB/oct` sealed box) vs. steep cliff drop (`−24 dB/oct` ported box). |
| **`DF` (Damping Factor)** | Speaker Ohms divided by Amplifier output Ohms (`Z_spk ÷ Z_amp`). High `DF` (`> 100`, transistor amp) means the amp acts like a brick wall; low `DF` (`~3`, tube amp) lets speaker impedance bumps shape tone slightly. | Holding a drumstick in a steel vise (`DF = 100`) vs. holding it loosely with two fingers (`DF = 3`). |
| **`R_z` & `C_z` (Zobel)** | A resistor (`R_z = R_e`) and capacitor (`C_z = L_e / R_e²`) wired together across the woofer to cancel `L_e`'s treble Ohms climb. | A bypass lane around a jammed tollbooth so fast treble traffic stays smooth. |
| **`\|\|` (Double Bars)** | Shorthand for **"connected in parallel"** (side-by-side so current splits between two paths). Two equal resistors in parallel have **half** the Ohms: `8 Ω \|\| 8 Ω = 4 Ω`. | Opening a second checkout lane at a grocery store cuts waiting resistance in half! |
| **`mH` & `µF`** | Metric shorthand! **`1 mH`** = `0.001` Henry (one-thousandth). **`1 µF`** = `0.000001` Farad (one-millionth). | Millimeters (`m`) and micrometers (`µ`), just for coils (`H`) and capacitors (`F`). |
| **`VM(node)` / `VP(node)`** | SPICE commands! **`VM`** = **V**oltage **M**agnitude (size of the wave). **`VP`** = **V**oltage **P**hase (angle). With a `1 A` test source, `VM` equals `\|Z\|` directly in Ohms! | Reading a voltmeter's number (`VM`) and timing-angle dial (`VP`) at a chosen circuit wire. |

</details>

---

## Visual Summary: How to Read the Speaker Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Speaker equivalent circuit and crossover](../../figures/speaker-equivalent-circuit-diagram.svg) | Five-part Thiele-Small model (`R_e`, `L_vc`, `R_m`, `L_m`, `C_m`), Zobel network, 2-way crossover, and cabinet wiring | Match each electrical part to the mechanical cone: coil resistance/inductance, cone mass (`C_m`), suspension spring (`L_m`), and damping (`R_m`). Then trace the crossover filters feeding each driver. |
| [Impedance and phase plot](../../figures/speaker-impedance-phase-plot.svg) | Left: `\|Z\|` vs. frequency for sealed, ported, and Zobel-flattened speakers. Right: phase angle vs. frequency | Left: read ohms vertically and log frequency horizontally; the resonance peak(s) and treble rise are the tall features. Right: phase near `0°` is resistive; positive/negative angles show inductive/capacitive behavior. |
| [SPL and crossover plot](../../figures/speaker-spl-crossover-plot.svg) | Left: acoustic SPL for sealed `12 dB/oct`, ported `24 dB/oct`, and a guitar cabinet. Right: a `2.5 kHz` 2-way crossover sum | Read dB SPL vertically and log frequency horizontally; the crossover panel shows the low-pass and high-pass slopes adding around `2.5 kHz`, including any phase cancellation dip. |

**How to read the impedance curve:** the low-frequency peak is the cone's
mechanical resonance; a ported box splits it into two peaks with a dip at port
tuning. The rising right-hand side is voice-coil inductance. **How to read the
SPL plot:** a flat line means even output; a downward slope at the right means
treble roll-off. In the crossover panel, the two driver responses cross and add;
if their phase is wrong at the crossover point, the sum dips instead of staying
flat.

---

## 1. Everyday Intuition: Pushing a Swing, Blowing Across a Soda Bottle & Shaking a Sledgehammer

A speaker impedance graph looks like a terrifying rollercoaster — until you realize its three shapes are just **three childhood physics toys**:

1. **The `65 Hz` Sealed-Box Peak (`30 Ω`) = Pushing a Playground Swing in Rhythm:**
   Push a swing right at its natural swing rate (`65 Hz`) and a tiny fingertip tap keeps it soaring! Inside your speaker, the bouncing coil generates strong reverse voltage (**back-EMF**) that pushes back against the amp — so the amp barely has to supply any current (`V / tiny I = HUGE 30 Ω impedance!`).
2. **The Ported Bass-Reflex Double-Hump (`34 Hz` & `88 Hz`, Valley at `55 Hz`) = Blowing Across a Soda Bottle!**
   Cut a tuned air tunnel (port) into the speaker box and the slug of air inside the tube bounces like a springy plug at **`55 Hz`** — just like blowing across an empty bottle! Right at `55 Hz` (the saddle valley between the two humps), the air in the port moves furiously to pump out deep bass while the heavy woofer cone barely wiggles!
3. **The Treble Impedance Climb (`75 Ω` at `20 kHz`) = Trying to Shake a Heavy Sledgehammer 10,000 Times a Second:**
   The copper voice coil has magnetic inertia (**inductance `L_e`**). Slow `100 Hz` bass shakes it easily (`6.4 Ω`), while fast `20 kHz` treble fights hard (`75 Ω`)! A **$1 Zobel network (`R_z + C_z`)** gives treble a tiny side path so the crossover always sees a calm, flat `6.4 Ω`!

> **Worked Example 1 — The 5-Second `$15` Multimeter Health Check on Any Used Speaker:**
> You find a pair of vintage "`8 Ω`" speakers at a yard sale. Touch your DC multimeter to the terminals:
> * Reads **`5.8 Ω – 6.8 Ω`**: **Healthy `8 Ω` speaker!** (DC resistance `R_e` is always `~75–80%` of nominal impedance.)
> * Reads **`2.8 Ω – 3.5 Ω`**: **Healthy `4 Ω` speaker!**
> * Reads **`0.2 Ω`** (short) or **`OL` / `∞ Ω`** (open): **Blown voice coil** — walk away!

### Anatomy of an "`8 Ω`" Loudspeaker: The 5-Part SPICE Equivalent Circuit

Inside a moving-coil woofer sits a coil of copper wire glued to a paper/poly
cone, suspended by a springy spider and surround inside a strong magnet. In
SPICE, all of that mechanical physics collapses into **just 5 electrical parts**
(the **Thiele-Small** equivalent circuit):

| SPICE Part | Typical `8 Ω` Woofer Value | Physical Meaning | What It Does to `Z(f)` |
| --- | :---: | --- | --- |
| **`R_e`** | **`6.4 Ω`** *(~`3.2 Ω` for `4 Ω`)* | Copper voice-coil DC resistance | Sets the floor at `0 Hz` (what your multimeter reads!) |
| **`L_e`** *(or `L_vc`)* | **`0.4 – 1.2 mH`** | Voice-coil magnetic inductance | Makes `\|Z(f)\|` climb steeply above `1 kHz` (`X_L = 2π f L_e`) |
| **`C_es`** | `~330 µF` | Moving **mass** (`M_ms`) of cone + air | Together with `L_es`, creates the bass resonance peak `f_s`! |
| **`L_es`** | `~18 mH` | Spring **compliance** (`C_ms`) of surround | `f_s = 1 / (2π √(L_es · C_es)) ≈ 65 Hz` |
| **`R_es`** | `~24 Ω` | Mechanical friction / suspension damping | Caps the height of the `f_s` impedance mountain (`Z_peak = R_e + R_es`) |

![Schematic showing the 5-part Thiele-Small electrical equivalent circuit of a real moving-coil woofer, a Zobel impedance-flattening network, a 2-way passive crossover, and series-parallel cabinet wiring.](../../figures/speaker-equivalent-circuit-diagram.svg)

### The 1-Line SPICE Trick to Measure Any `Z(f)` Directly in Ohms!

How do you plot complex impedance **`Z(f) = V / I`** in SPICE without writing
division formulas? **Drive the speaker with a `1 A` AC current source
(`I1 0 spk DC 0 AC 1`)!** By Ohm's law:
```text
V(spk)  =  I × Z(f)  =  (1 A) × Z(f)  =  Z(f)
```
- **`VM(spk)`** reads **`|Z(f)|`** directly in **Ohms (`Ω`)**!
- **`VP(spk)`** reads electrical **Phase `∠Z(f)`** directly in radians/degrees!

---

## 2. How to Read a Real Impedance (`|Z(f)|`) & Phase (`∠Z(f)`) Plot

Scan any speaker datasheet's impedance sweep from left (`20 Hz`) to right
(`20 kHz`) and look for **five classic landmarks**:

1. **DC Resistance (`R_e`):** Always **`~75–80%`** of the nominal rating
   (`6.0–6.8 Ω` for an `8 Ω` speaker, `3.0–3.5 Ω` for a `4 Ω` speaker).
2. **Sealed-Box Resonance Peak (`f_s` / `f_c`, `40–85 Hz`):** At resonance, the
   cone bounces effortlessly, generating huge back-EMF that opposes amplifier
   current — so impedance shoots up to **`25–50 Ω`** while electrical phase
   flips sharply from **`+45°` inductive → `0°` right at the peak → `−45°`
   capacitive**!
3. **Ported (Bass-Reflex) Double-Hump (`f_L`, `f_B`, `f_H`):** Cutting a tuned
   air vent/port into the cabinet adds a second resonant mass (the air plug in
   the tube!). That splits the single `f_s` mountain into **two peaks** (`f_L`
   below and `f_H` above) with a deep **saddle valley right at the port tuning
   frequency `f_B`** (`~45–55 Hz`), where the port air does all the acoustic
   work while the woofer cone sits nearly still!
4. **Minimum Impedance (`Z_min`, `150–400 Hz`):** Right above resonance sits
   the lowest valley (`~6.5–8.0 Ω` on an `8 Ω` speaker) — this is the number
   that defines the speaker's "nominal" rating (IEC rule: `Z_min ≥ 0.8 ×
   Z_nom`).
5. **Voice-Coil Inductance Climb (`> 1 kHz`):** Above `1 kHz`, inductive
   reactance `X_L = 2π f L_e` takes over, driving `|Z|` up to **`20–75 Ω`**
   at `20 kHz` with phase climbing toward **`+70° – +80°`**!

![Log-frequency speaker impedance magnitude comparing sealed box, ported bass-reflex double-hump, and Zobel-flattened woofer on the left, alongside electrical phase angle on the right.](../../figures/speaker-impedance-phase-plot.svg)

### Why Phase Angle Matters: `EPDR` (The Hidden Amp Killer!)

Look at the right panel above right after the bass peak (`~80–120 Hz`):
impedance magnitude `|Z|` is falling back toward `8–10 Ω` **at the exact same
frequency where electrical phase hits `−45°`!**

Because voltage and current are out of phase, a Class AB transistor conducts
heavy speaker current *while* dropping large voltage across itself! Audio
engineers measure this extra thermal stress as **`EPDR` (Equivalent Peak
Dissipation Resistance)**: an "`8 Ω`" speaker with a `5.5 Ω` dip at `−45°`
phase heats up a transistor amp as hard as a **`~3 Ω` pure resistor**!

---

## 3. Reading Acoustic Frequency Response (`SPL`), Roll-Off & Sensitivity

While `Z(f)` tells you how the speaker looks **electrically** to the amplifier,
the **Frequency Response (`SPL` in `dB` vs. `log f`)** tells you what reaches
your **ears**:

1. **Usable Bandwidth (`±3 dB` Window):** A spec like **`52 Hz – 20 kHz
   (±3 dB)`** means acoustic output stays within `±3 dB` across that span
   (`−3 dB` = half acoustic power, the standard cutoff definition).
2. **Sealed (`−12 dB/oct`) vs. Ported (`−24 dB/oct`) Bass Roll-Off:**
   - **Sealed box:** Acts like a 2nd-order high-pass filter — rolls off gently
     at **`−12 dB/octave`** below `f_c`, giving tight, punchy transient bass
     and natural cone protection against sub-bass over-excursion!
   - **Ported (Bass-Reflex) box:** Uses port air resonance to extend bass lower
     (`~1/2` octave deeper!), then plunges steeply at **`−24 dB/octave`**
     below `f_B` (4th-order).
3. **Why a `12"` Guitar Speaker Rolls Off at `~5 kHz` (While HiFi Goes to `20 kHz`):**
   A big `12"` guitar cone gets too heavy to follow `10 kHz` vibrations —
   creating a natural **presence bump around `2–3 kHz`** followed by a steep
   drop past **`5 kHz`**. That natural mechanical low-pass filter is what melts
   harsh `8–15 kHz` guitar overdrive fizz into creamy rock tone! HiFi speakers
   add a tiny, featherweight **`1"` dome tweeter** + a **2-way crossover** to
   stay flat all the way to `20 kHz`.
4. **Sensitivity (`dB @ 1 W / 1 m`) — The Most Underrated Spec in Audio!**
   Because decibels are logarithmic, every **`+3 dB`** of speaker sensitivity
   equals **doubling your amplifier's wattage**:
   - `87 dB/W/m` compact bookshelf on **`80 W`** = `106 dB`
   - `93 dB/W/m` efficient floorstander on **`20 W`** = `106 dB`
   - `99 dB/W/m` horn / guitar cab on **`5 W`** = `106 dB`!
   That is why low-wattage `5–10 W` tube amps (`EL84`, `300B`) sound shockingly
   loud through `96–100 dB` speakers!

> **Worked Example 2 — What Do Different Frequency-Response Shapes Actually *Sound Like*?**
> * **Boosted `80–150 Hz` (`+4 dB`):** Warm, punchy rock bass — too much (`+8 dB`) sounds **"boomy / one-note mud"**.
> * **Dipped `300–600 Hz` (`−4 dB`):** Clean separation — too much sounds **"thin / scooped / hollow"**.
> * **Peaky `2–4 kHz` (`+5 dB`):** Loud vocals & guitar bite — too much sounds **"shouty / harsh / ear-fatiguing"** (the exact range human ears hear most sensitively!).
> * **Steep `12"` guitar-speaker drop above `5 kHz`:** Melts buzzing distortion into **smooth, creamy classic rock** — which is why plugging a raw guitar distortion pedal straight into a flat `20 kHz` HiFi speaker sounds like an angry chainsaw!

> **Worked Example 3 — Why Flipping Tweeter Polarity Fixes a "Hollow Vocals" Crossover:**
> Build a 2nd-order `2.5 kHz` crossover and wire both woofer and tweeter `+` to `+`. Right at `2.5 kHz` (dead center of human vocals!), the woofer lags `−90°` while the tweeter leads `+90°` — total **`180°` out of phase**, carving a massive **`−20 dB` canyon** where singers sound like they're singing inside a cardboard tube! Simply swap the tweeter's `+` and `−` wires, and the `−20 dB` hole snaps into a **flat, lifelike `0.0 dB` vocal blend**!

![Acoustic SPL frequency response comparing sealed 12 dB/oct, ported 24 dB/oct, and 12-inch guitar cabinet roll-off on the left, and a 2.5 kHz 2-way passive crossover sum on the right.](../../figures/speaker-spl-crossover-plot.svg)

---

## 4. Taming `Z(f)` With Zobel Networks & 2-Way Crossovers

### The Zobel Impedance-Flattening Network (`R_z + C_z`)

A passive 2-way low-pass crossover (`L_lp`) calculates its cutoff frequency
assuming the woofer is a flat `8 Ω` resistor. In reality, at `2.5 kHz`, a
woofer's voice-coil inductance `L_e` might already lift its impedance to
`12–18 Ω` — shifting the crossover frequency wildly upward and causing a peaky,
honky splice!

Putting a **Zobel (Boucherot) network** across the woofer terminals cancels
`L_e` mathematically! Choose:

```text
R_z  =  R_e          and          C_z  =  L_e / R_e²
```

For our `R_e = 6.4 Ω`, `L_e = 0.6 mH` woofer: `R_z = 6.4 Ω` and `C_z = 0.6 mH ÷
6.4² = 14.65 µF`. Above `500 Hz`, the woofer + Zobel combination becomes a
**razor-flat `6.4 Ω` pure resistor (`∠Z ≈ 0°`) all the way past `20 kHz`**!

### 2-Way Passive Crossover (`2.5 kHz` Example)

- **Woofer Low-Pass (`L_lp` in series, optional shunt `C_lp`):** Passes bass
  straight through (`X_L ≈ 0 Ω` at DC) while blocking treble (`> 2.5 kHz`).
- **Tweeter High-Pass (`C_hp` in series, optional shunt `L_hp`):** Passes crisp
  treble (`> 2.5 kHz`) while **blocking high-power bass** that would destroy a
  delicate `1"` tweeter coil in seconds!
- **Polarity Trick on 2nd-Order (`12 dB/oct`) Crossovers:** A 2nd-order low-pass
  shifts phase `−90°` at `f_x` while a 2nd-order high-pass shifts `+90°`
  (`180°` total difference → deep null!). Wiring the **tweeter with inverted
  polarity (`+` and `−` swapped)** flips `180°` back to `0°`, producing the
  razor-flat **`0 dB` Linkwitz-Riley sum** in the plot above!

---

## Slow-Motion Freeze-Frame: Follow ONE Musical Note Pin-by-Pin!

Abstract formulas are forgettable. Let's freeze time with an imaginary super-camera and follow **ONE real musical note** (`8.00 V` peak sine wave coming out of a solid-state amplifier) step by tiny baby step into our exact `8 Ω` sealed woofer (`R_e = 6.4 Ω`, `L_e = 0.6 mH`, `R_es = 24 Ω`, `L_es = 18 mH`, `C_es = 330 µF`).

First, let's watch a comfortable **`300 Hz` low-mid note** (right in the speaker's flat valley where `|Z(300 Hz)| = 6.54 Ω` and phase is practically `0°`):

```text
AMP (+) ──[ RE = 6.4 Ω ]──( n1 )──[ LE = 0.6 mH ]──( n2 )──[ RES || LES || CES ]── GND (-)
           (wire heat)            (coil magnet)           (cone bounce / back-EMF)
```

### Freeze-Frame (a): Silence / Idle (`t = 0.00 ms`, No Music Playing)
* **Voltage at `AMP (+)`:** `0.00 V` (a healthy amplifier NEVER puts constant DC voltage onto a speaker — DC would push the cone forward and hold it pinned there until the copper wire melts!).
* **Current flowing through the coil:** `0.00 V ÷ 6.4 Ω = 0.000 A`.
* **Voltage at every internal node (`n1`, `n2`, `GND`):** `0.00 V`, `0.00 V`, `0.00 V`.
* **What the physical speaker cone is doing:** Sitting peacefully dead-center (`0.0 mm` displacement), waiting for the drummer to hit the first beat.

### Freeze-Frame (b): Positive Wave Peak (`V_amp = +8.00 V` at `300 Hz`)
Now the guitar/bass string peaks and the amplifier drives its `+` speaker terminal up to **`+8.00 V`**:
1. **Find total current using Ohm's Law (`I = V ÷ Z`):**
   * `8.00 V ÷ 6.54 Ω = +1.223 A` flowing **out of the amp**, into the speaker `+` post, and back to `GND`.
2. **Find the voltage dropped across the copper voice coil resistance (`R_e = 6.4 Ω`):**
   * `V_Re = I × R_e = 1.223 A × 6.4 Ω = +7.83 V`!
   * So node `n1` sits at: `+8.00 V − 7.83 V = +0.17 V`!
   * *(Wait — why does `7.83 V` go across `R_e`? Because real loudspeakers are only `~1%` efficient as air pumps! Most of the amplifier's electrical watts quietly turn into warm copper coil wire, while the small magnetic push moves the cone effortlessly!)*
3. **Find the remaining voltage across `L_e` and the mechanical suspension (`n1` to `GND`):**
   * That remaining `~0.17 V` pushes against magnetic inductance (`X_L` at `300 Hz` is tiny: `2 × 3.14159 × 300 × 0.0006 = 1.13 Ω`) and moves the cone **OUTWARD** toward your face, compressing room air into a high-pressure sound wave!
4. **Check the peak vs. average power:**
   * Peak watts right at the top of the wave = `8.00 V × 1.223 A = 9.78 W`.
   * Average (RMS) watts over the whole sine wave = `9.78 W ÷ 2 = 4.89 W` (plenty loud in a bedroom — already `~94 dB` on an `87 dB/W/m` speaker!).

### Freeze-Frame (c): Negative Wave Valley (`V_amp = −8.00 V` at `300 Hz`)
Half a wave cycle later (`1.67 ms` later), the amplifier pulls the `+` terminal down to **`−8.00 V`**:
1. **Current flips backward:** `I = −8.00 V ÷ 6.54 Ω = −1.223 A` (now flowing *back* out of the speaker's `+` terminal into the amp!).
2. **Voltage across `R_e` flips sign:** `−1.223 A × 6.4 Ω = −7.83 V`, so node `n1` sits at `−8.00 V − (−7.83 V) = −0.17 V`.
3. **Physical cone motion:** The magnet now yanks the cone **INWARD** into the box, creating a low-pressure air valley behind the high-pressure crest. One full crest + valley = one complete cycle of your `300 Hz` musical note!

### Now Freeze That EXACT Same `+8.00 V` Peak at Two Wild Frequencies!
Watch what happens when you keep the amplifier fixed at **`+8.00 V` peak**, and only change the **pitch** of the musical note:

```text
Pitch = 65 Hz (Bass Resonance Peak, |Z| = 30.08 Ω, Phase ≈ 0°):
  Current I  = 8.00 V ÷ 30.08 Ω = 0.266 A  (nearly 5x LESS current!)
  Across R_e = 0.266 A × 6.4 Ω  = 1.70 V   (copper wire barely warms up!)
  Across R_es (Back-EMF) = 8.00 V − 1.70 V = 6.30 V!
  Check: 0.266 A × 24 Ω ≈ 6.38 V (matches! The bouncing cone pushes back!)

Pitch = 20,000 Hz (Fast Treble WITHOUT Zobel, |Z| = 75.65 Ω, Phase = +85°):
  Inductive Ohms X_L = 2 × 3.1416 × 20,000 × 0.0006 = 75.40 Ω!
  Right-angle total  = √(6.4² + 75.40²) = √(40.96 + 5685.16) = 75.67 Ω!
  Current I          = 8.00 V ÷ 75.65 Ω = 0.106 A (tiny trickle!)

Pitch = 20,000 Hz (Fast Treble WITH Zobel R_z=6.4 Ω, C_z=14.65 µF, |Z| = 6.40 Ω!):
  Capacitor Ohms X_C = 1 ÷ (2 × 3.1416 × 20,000 × 0.00001465) = 0.54 Ω (almost a straight wire!)
  Treble glides right through the Zobel branch (6.4 Ω + 0.54 Ω) instead of fighting L_e!
  Total current I    = 8.00 V ÷ 6.40 Ω = 1.250 A — flat, calm, 0° phase!
```

See how ZERO magic happened? Every single wild mountain and climb on a speaker datasheet obeys plain third-grade multiplication and division (`V = I × Z`)!

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

Let's walk through four real workbench situations so you can connect circuit parts directly to the **exact sound reaching your ears**:

### Scenario 1 — The Healthy Sweet Spot (Exact Zobel + Properly Phased `2.5 kHz` Crossover)
* **Parts:** `8 Ω` woofer (`R_e = 6.4 Ω`, `L_e = 0.6 mH`) with Zobel (`R_z = 6.4 Ω`, `C_z = 14.65 µF`), `2.5 kHz` 2nd-order Linkwitz-Riley crossover (`0.815 mH` + `4.97 µF`), tweeter wired with **inverted polarity (`+` and `−` swapped)**.
* **What happens electrically:** At `2.5 kHz`, both woofer and tweeter see a flat `6.4 Ω` load, both sit right at `−6.0 dB` (`0.50 V`), and their acoustic waves add cleanly in phase (`0.50 + 0.50 = 1.00 V = 0.0 dB`!).
* **What you actually hear:** Effortless, realistic vocals right in the room with you — crisp cymbals, tight bass, and zero listener fatigue even after two hours of music.

### Scenario 2 — Beginner Mistake #1: Skipping the Zobel Network on a 2-Way Woofer Crossover
* **What goes wrong:** You calculate `L_lp = 0.815 mH` assuming your woofer is `6.4 Ω`, but you leave out the `$1` Zobel (`R_z + C_z`). At `2.5 kHz`, the woofer's own coil inductance (`0.6 mH`) adds `X_L = 2π × 2500 × 0.0006 = 9.42 Ω`, raising the woofer's real impedance to `√(6.4² + 9.42²) = 11.4 Ω` — almost **double** what the crossover expected! Because the woofer's Ohms doubled, the low-pass filter doesn't turn off at `2.5 kHz` anymore — it lets the woofer keep shouting all the way past `4 kHz` right on top of the tweeter!
* **What you actually hear:** **Shouty, honky, "megaphone" upper-midrange glare** — guitars and female vocals sound piercing and nasal, making you constantly reach for the volume knob to turn it down.
* **The 1-Step Fix:** Solder a `6.4 Ω` (or standard `6.8 Ω`, 10 W) resistor in series with a `15 µF` non-polarized capacitor straight across the woofer's `+` and `−` terminals. The honky glare vanishes immediately!

### Scenario 3 — Beginner Mistake #2: Wiring Tweeter Polarity `+` to `+` (OR Leaving Out `C_hp`!)
* **Mistake 3A (Wrong Polarity):** You connect red-to-red (`+` to `+`) on the tweeter in a 2nd-order `2.5 kHz` crossover. Right at `2.5 kHz`, the woofer lags `−90°` while the tweeter leads `+90°` — total `180°` out of phase! As the woofer pushes air forward, the tweeter pulls air backward at the exact same instant, erasing each other (`−20 dB` black hole!).
  * **What you actually hear:** **Hollow, ghostly, "singing inside a cardboard box" vocals** — snare drums lose their crisp crack and singers sound distant.
  * **The 1-Step Fix:** Swap the two wires on the tweeter terminals (`+` and `−`). The `−20 dB` hole snaps into a crystal-clear vocal blend!
* **Mistake 3B (No High-Pass Cap `C_hp`, or Using a Polarized Electrolytic Cap):** Connecting a tweeter without its `4.97 µF` bass-blocking capacitor sends full `50 Hz` kick-drum voltage into a hair-thin tweeter voice coil.
  * **What you actually hear:** One loud **`BZZZT-SNAP!`** followed by **complete treble silence** (fried tweeter!). Using a regular polarized electrolytic cap causes fuzzy distortion on negative peaks and can eventually vent or burst.
  * **The 1-Step Fix:** ALWAYS place a **non-polarized polypropylene film cap** (`4.7 µF` or `5.0 µF` rated `≥ 100 V`) in series with the tweeter before turning the amp on!

### Scenario 4 — Beginner Mistake #3: Wiring Two `4 Ω` Speakers in Parallel on an `8 Ω` Home Receiver
* **What goes wrong:** You hook two `4 Ω` party speakers into the same left-channel binding posts (in parallel: `4 Ω || 4 Ω = 2.0 Ω`!). Now for the exact same `8.0 V` peak musical note, the amp must pump `8.0 V ÷ 2.0 Ω = 4.0 A` instead of `1.0 A` — **4× the current** and **16× the heat (`I²R`)** inside the output transistors!
* **What you actually hear:** Bass turns **muddy and compressed**, louder drum hits crackle harshly, and after five minutes the receiver makes a loud **`CLICK!`** and shuts down into thermal protection (complete silence!).
* **The 1-Step Fix:** Wire those two `4 Ω` speakers in **series** instead (`Amp +` → `Spk1 +`, `Spk1 −` → `Spk2 +`, `Spk2 −` → `Amp −`). Now `4 Ω + 4 Ω = 8.0 Ω` — your amp stays cool, clean, and happy all night!

---

## 5. Guided Exercises in the Interactive Speaker Lab

Open [speaker-impedance-plots-lab.html](../../interactive/speaker-impedance-plots-lab.html)
and click through all five guided stories:

1. **Anatomy of an `8 Ω` Woofer (`Story 1`):** Inspect `R_e = 6.4 Ω`, the
   `65 Hz` resonance peak (`30.4 Ω`), the `±48°` phase S-curve, and the treble
   `L_e` climb past `75 Ω`!
2. **Sealed vs. Ported Double-Hump (`Story 2`):** Switch enclosure mode to
   **Ported Bass-Reflex** and watch the single `65 Hz` peak split into twin
   peaks around the `55 Hz` port-tuning saddle valley!
3. **Zobel Treble Flattening (`Story 3`):** Toggle **Zobel Network ON**
   (`6.4 Ω + 14.7 µF`) — watch `|Z(20 kHz)|` drop from `75 Ω` straight down to
   a laser-flat **`6.4 Ω`** and treble phase snap from `+85°` to **`0°`**!
4. **`2.5 kHz` 2-Way Crossover (`Story 4`):** Switch to **2-Way Crossover**
   mode and toggle tweeter polarity — watch an ugly `−20 dB` cancellation notch
   at `2.5 kHz` snap flat to `0.0 dB`!
5. **Sensitivity & Amp-Power Matching (`Story 5`):** Sweep speaker sensitivity
   from `85` to `99 dB/W/m` and see the exact amplifier watts needed to hit
   `105 dB` SPL!

---

## 6. Run All Three Speaker Circuits in SPICE & C#

Every netlist below uses **pure standard SPICE** (core `SpiceSharp-Parser`, no
extra packages needed) and is verified automatically in the repository test
suite.

### A. Sealed `8 Ω` Woofer `|Z(f)|` & Phase Sweep + Exact Zobel Flattening (`.AC` with `1 A` Source)

Drives two identical `8 Ω` woofers (`R_e = 6.4 Ω`, `L_e = 0.6 mH`, `f_s = 65 Hz`)
with `1 A` AC current sources so `VM(node)` reads `|Z(f)|` directly in Ohms:
`spk_raw` has no Zobel, while `spk_zob` adds `R_z = 6.4 Ω + C_z = 14.65 µF`:

```spice
Real 8-Ohm Sealed Woofer Impedance Z(f) & Exact Zobel Flattening (1 A AC Test)
* Driving with 1 A AC means VM(node) = |Z(f)| in Ohms directly!

* --- 1. Bare 8-Ohm Woofer (Re=6.4, Le=0.6mH, Resonance fs=65.3 Hz) ---
I_RAW 0 spk_raw DC 0 AC 1
RE_R  spk_raw n1_r 6.4
LE_R  n1_r    n2_r 0.6m
RES_R n2_r    0    24
LES_R n2_r    0    18m
CES_R n2_r    0    330u

* --- 2. Same Woofer + Exact Zobel Network (Rz = Re = 6.4 Ohm, Cz = Le/Re^2 = 14.65 uF) ---
I_ZOB 0 spk_zob DC 0 AC 1
RZ    spk_zob z_mid 6.4
CZ    z_mid   0     14.65u
RE_Z  spk_zob n1_z  6.4
LE_Z  n1_z    n2_z  0.6m
RES_Z n2_z    0     24
LES_Z n2_z    0     18m
CES_Z n2_z    0     330u

.AC DEC 50 20 20k
.MEAS AC z_peak_65  FIND VM(spk_raw) AT=65
.MEAS AC z_mid_300  FIND VM(spk_raw) AT=300
.MEAS AC z_raw_20k  FIND VM(spk_raw) AT=20k
.MEAS AC z_zob_20k  FIND VM(spk_zob) AT=20k
.END
```

Check the exact simulated Ohms:
- `z_peak_65 = 30.08 Ω` (mechanical resonance mountain at `65 Hz`!)
- `z_mid_300 = 6.54 Ω` (`Z_min` nominal dip!)
- `z_raw_20k = 75.65 Ω` (steep `L_e` inductive treble climb!)
- `z_zob_20k = 6.40 Ω` (**Zobel flattens `20 kHz` straight down to `R_e`!**)

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Netlist A) (click to expand)</strong></summary>

Never read a SPICE file before? No problem! Every line is just `PartName  Pin1  Pin2  Value`:

* **`Real 8-Ohm Sealed Woofer...`**: Line 1 of EVERY SPICE file is always just a human title (SPICE ignores it electrically).
* **`* Driving with 1 A AC...`**: Any line starting with `*` is a friendly comment note for humans.
* **`I_RAW 0 spk_raw DC 0 AC 1`**: A test **Current Source (`I`)** pushing `1.0 A` of pure AC wiggle from ground (`0`) into wire `spk_raw` (with `0 A` DC). Because `V = I × Z = 1 A × Z`, reading the voltage at `spk_raw` tells us the speaker's Ohms directly!
* **`RE_R spk_raw n1_r 6.4`**: A **Resistor (`R`)** of `6.4 Ω` connected between wire `spk_raw` and internal wire `n1_r` — this is the speaker's copper voice-coil wire resistance (`R_e`).
* **`LE_R n1_r n2_r 0.6m`**: An **Inductor (`L`)** of `0.6 mH` (`m` = milli = `0.001`) from `n1_r` to `n2_r` — the coil's magnetic inertia (`L_e`) that makes treble Ohms climb.
* **`RES_R n2_r 0 24`**, **`LES_R n2_r 0 18m`**, **`CES_R n2_r 0 330u`**: Three parts all wired **side-by-side (in parallel)** between wire `n2_r` and ground (`0`)! Together they mimic the bouncing cone: `24 Ω` mechanical friction (`RES_R`), `18 mH` rubber-rim spring (`LES_R`), and `330 µF` (`u` = micro = `0.000001`) cone weight (`CES_R`).
* **`I_ZOB 0 spk_zob DC 0 AC 1`**: A second identical `1 A` test source feeding a twin speaker at wire `spk_zob`, so we can compare "without Zobel" vs. "with Zobel" in ONE run!
* **`RZ spk_zob z_mid 6.4`** and **`CZ z_mid 0 14.65u`**: Our **$1 Zobel network**! A `6.4 Ω` resistor (`RZ`) chained to a `14.65 µF` capacitor (`CZ`) straight from `spk_zob` to ground (`0`), bypassing treble cleanly around the coil.
* **`RE_Z`, `LE_Z`, `RES_Z`, `LES_Z`, `CES_Z`**: The exact same 5-part woofer wired onto `spk_zob` so the comparison is 100% fair.
* **`.AC DEC 50 20 20k`**: Tells SPICE: *"Sweep AC musical pitch logarithmically (`DEC` = per decade / 10× jump in frequency), taking `50` smooth measurement points per decade, from `20 Hz` all the way up to `20,000 Hz` (`20k`)!"*
* **`.MEAS AC z_peak_65 FIND VM(spk_raw) AT=65`** (and the 3 lines below it): Automatic ruler measurements! Tells SPICE to look up the voltage magnitude (`VM`, which equals Ohms!) at `65 Hz`, `300 Hz`, and `20 kHz` on both speakers and print them neatly.
* **`.END`**: Tells SPICE *"That's the whole circuit — run the math now!"*

</details>

### B. Ported Bass-Reflex Cabinet Double-Hump `Z(f)` Sweep (`.AC`)

Models a bass-reflex enclosure with twin resonant impedance peaks (`~34 Hz` and
`~88 Hz`) framing a deep tuning saddle valley right at the port frequency
`f_B ≈ 55 Hz`:

```spice
Ported Bass-Reflex Speaker Double-Hump Impedance Sweep (f_B = 55 Hz Saddle)
I_PORT 0 spk_p DC 0 AC 1
RE_P   spk_p n1 6.4
LE_P   n1    n2 0.6m

* Lower box/port resonance peak (~34 Hz)
RM1 n2 n3 22
LM1 n2 n3 28m
CM1 n2 n3 780u

* Upper driver/box resonance peak (~88 Hz)
RM2 n3 0 26
LM2 n3 0 13m
CM2 n3 0 250u

.AC DEC 50 20 500
.MEAS AC z_peak_low  FIND VM(spk_p) AT=34
.MEAS AC z_saddle_fb FIND VM(spk_p) AT=55
.MEAS AC z_peak_high FIND VM(spk_p) AT=88
.END
```

Notice the iconic bass-reflex signature: `z_peak_low = 28.64 Ω` at `34 Hz`,
plunging into the port-tuning saddle `z_saddle_fb = 9.96 Ω` at `55 Hz`, then
climbing right back up to `z_peak_high = 32.52 Ω` at `88 Hz`!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Netlist B) (click to expand)</strong></summary>

* **`I_PORT 0 spk_p DC 0 AC 1`**: Again, a `1 A` AC current probe into wire `spk_p` so `VM(spk_p)` reads Ohms directly!
* **`RE_P spk_p n1 6.4`** and **`LE_P n1 n2 0.6m`**: The exact same copper voice coil (`6.4 Ω` resistance + `0.6 mH` inductance) inside the woofer.
* **`RM1 n2 n3 22`**, **`LM1 n2 n3 28m`**, **`CM1 n2 n3 780u`**: The **lower resonance mountain** (`~34 Hz`), formed by wiring a `22 Ω` resistor, `28 mH` inductor, and `780 µF` capacitor in parallel between wires `n2` and `n3`. Check its bounce frequency: `1 ÷ (2π × √(0.028 × 0.00078)) = 34.0 Hz`!
* **`RM2 n3 0 26`**, **`LM2 n3 0 13m`**, **`CM2 n3 0 250u`**: The **upper resonance mountain** (`~88 Hz`), wired in series right below the first peak (from `n3` down to ground `0`). Check its bounce frequency: `1 ÷ (2π × √(0.013 × 0.00025)) = 88.3 Hz`! Right between `34 Hz` and `88 Hz` sits the **`55 Hz` saddle valley** where neither peak is resonating, mimicking how the tuned air port absorbs cone motion!
* **`.AC DEC 50 20 500`**: Sweeps strictly across the bass region (`20 Hz` to `500 Hz`) with `50` points per decade so we zoom in tightly on the double-hump.
* **`.MEAS AC ... AT=34 / 55 / 88`**: Automatically measures the left peak (`28.64 Ω`), the port-tuning valley (`9.96 Ω`), and the right peak (`32.52 Ω`).
* **`.END`**: End of netlist.

</details>

### C. 2-Way Passive Crossover (`2.5 kHz`) With Zobel-Compensated Woofer & Tweeter (`.AC`)

Splits a `1 V` amplifier signal at `2.5 kHz` into a Zobel-flattened `6.4 Ω`
woofer (`L_lp = 0.81 mH`, `C_lp = 4.97 µF` — 2nd-order Linkwitz-Riley!) and a
`6.4 Ω` tweeter (`C_hp = 4.97 µF`, `L_hp = 0.81 mH`):

```spice
2-Way Passive Linkwitz-Riley Crossover (2.5 kHz, Zobel-Flattened Woofer + Tweeter)
VAMP amp_in 0 DC 0 AC 1

* --- Woofer 2nd-Order Low-Pass (fc = 2.5 kHz, R = 6.4 Ohm -> L = R/(pi*fc) = 0.815 mH, C = 1/(4*pi*fc*R) = 4.97 uF) ---
L_LP amp_in woof 0.815m
C_LP woof   0    4.97u
* Real woofer voice coil (Re=6.4, Le=0.6mH) flattened by exact Zobel (6.4 Ohm + 14.65 uF)!
RZ_W woof   zw_m 6.4
CZ_W zw_m   0    14.65u
RE_W woof   lw_m 6.4
LE_W lw_m   0    0.6m

* --- Tweeter 2nd-Order High-Pass (fc = 2.5 kHz -> blocks dangerous bass!) ---
C_HP amp_in twt  4.97u
L_HP twt    0    0.815m
RTWT twt    0    6.4

.AC DEC 40 50 20k
.MEAS AC woof_200hz FIND VM(woof) AT=200
.MEAS AC woof_2500  FIND VM(woof) AT=2500
.MEAS AC woof_10k   FIND VM(woof) AT=10k
.MEAS AC twt_200hz  FIND VM(twt)  AT=200
.MEAS AC twt_2500   FIND VM(twt)  AT=2500
.MEAS AC twt_10k    FIND VM(twt)  AT=10k
.END
```

Check the splice: at `200 Hz` the woofer carries `~0.99 V` while the tweeter
blocks bass down to **`~0.006 V` (`−44 dB`!)**; at `2.5 kHz` **both drivers
meet right at `~0.50 V` (`−6.0 dB` Linkwitz-Riley crossover point!)**; and at
`10 kHz` the tweeter carries `~0.94 V` while the woofer rolls off to
`~0.06 V` (`−24 dB`)!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Netlist C) (click to expand)</strong></summary>

* **`VAMP amp_in 0 DC 0 AC 1`**: A **`1.0 V` AC Voltage Source (`V`)** pretending to be your audio amplifier! It holds wire `amp_in` at a steady `1.0 V` across every musical pitch from `50 Hz` to `20 kHz`.
* **`L_LP amp_in woof 0.815m`**: The **series low-pass inductor** (`0.815 mH`) on the woofer lane. Slow bass glides right through it with almost zero resistance, while fast treble gets blocked!
* **`C_LP woof 0 4.97u`**: The **shunt low-pass capacitor** (`4.97 µF`) from wire `woof` to ground (`0`). Any leftover treble that sneaks past `L_LP` gets drained straight to ground here, creating a steeper `−12 dB/octave` 2nd-order cutoff!
* **`RZ_W woof zw_m 6.4`** and **`CZ_W zw_m 0 14.65u`**: Our exact Zobel network wired across the woofer so the `L_LP`/`C_LP` filter always sees a smooth `6.4 Ω` load!
* **`RE_W woof lw_m 6.4`** and **`LE_W lw_m 0 0.6m`**: The real woofer voice coil (`6.4 Ω` + `0.6 mH`) sitting at wire `woof`.
* **`C_HP amp_in twt 4.97u`**: The **series high-pass capacitor** (`4.97 µF`) on the tweeter lane — the bodyguard that **blocks booming bass** from reaching and frying the delicate tweeter!
* **`L_HP twt 0 0.815m`**: The **shunt high-pass inductor** (`0.815 mH`) from `twt` to ground (`0`), draining any remaining low bass away from the tweeter to create the matching `−12 dB/octave` slope.
* **`RTWT twt 0 6.4`**: The tweeter itself (tiny tweeters have almost zero voice-coil inductance, so a clean `6.4 Ω` resistor models a tweeter accurately around `2.5 kHz`!).
* **`.AC DEC 40 50 20k`**: Sweeps from `50 Hz` to `20 kHz` (`40` points per decade).
* **`.MEAS AC woof_...` & `twt_...`**: Reads the voltage actually reaching the woofer (`woof`) and tweeter (`twt`) at low bass (`200 Hz`), right at the handover (`2500 Hz`), and high treble (`10 kHz`).
* **`.END`**: End of netlist.

</details>

### C# Quickstart: Sweep Speaker Impedance & Verify Zobel Flattening in 20 Lines

```csharp
using System;
using System.Linq;
using SpiceSharpParser;

const string netlist = """
    Zobel Flattening Quick Check
    I_RAW 0 spk_raw DC 0 AC 1
    RE_R spk_raw n1r 6.4
    LE_R n1r n2r 0.6m
    RES_R n2r 0 24
    LES_R n2r 0 18m
    CES_R n2r 0 330u
    I_ZOB 0 spk_zob DC 0 AC 1
    RZ spk_zob zm 6.4
    CZ zm 0 14.65u
    RE_Z spk_zob n1z 6.4
    LE_Z n1z n2z 0.6m
    RES_Z n2z 0 24
    LES_Z n2z 0 18m
    CES_Z n2z 0 330u
    .AC DEC 40 20 20k
    .MEAS AC z_raw_20k FIND VM(spk_raw) AT=20k
    .MEAS AC z_zob_20k FIND VM(spk_zob) AT=20k
    .END
    """;

var result = SpiceCompiler.CompileText(netlist);
foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

Console.WriteLine($"20 kHz |Z|: Bare Woofer = {result.Model.Measurements["z_raw_20k"].Single().Value:F2} Ω | With Zobel = {result.Model.Measurements["z_zob_20k"].Single().Value:F2} Ω");
```

---

## 7. Quick Junior FAQ

- **Why does my multimeter read `6.3 Ω` on a brand-new "`8 Ω`" speaker?**
  A multimeter only measures **DC (`0 Hz`) copper wire resistance (`R_e`)**,
  which is normally `75–80%` of the rated nominal AC impedance (`~6.0–6.6 Ω`
  for `8 Ω` speakers, `~3.0–3.5 Ω` for `4 Ω` speakers). A `6.3 Ω` reading means
  your voice coil is 100% healthy!
- **What happens if I wire two `8 Ω` speakers in parallel to one amp channel?**
  `8 Ω || 8 Ω = 4 Ω`. On a **transistor amp**, current draw and heat double
  (make sure the amp is rated for `4 Ω`!). On a **tube amp**, move the speaker
  cable to the **`4 Ω` OPT tap**!
- **Does a speaker's `65 Hz` impedance peak mean the speaker gets louder at `65 Hz`?**
  On a stiff **transistor amp (`DF > 100`)**, **NO!** The high impedance simply
  draws *less* current from the amp while voltage stays constant — mechanical
  resonance actually cancels back-EMF so acoustic SPL stays flat! On a high-`Z`
  **tube amp (`DF ≈ 3`)**, the impedance peak *does* lift voltage slightly
  (`+1.5` to `+2.5 dB`), adding warm bass emphasis.
- **Why do crossover capacitors have to be NON-POLARIZED (bipolar or film)?**
  Audio music swings both **positive and negative (`±20 V`)** across the
  crossover capacitor! A normal polarized electrolytic cap wired in series with
  a tweeter will reverse-bias on every negative half-cycle, distort heavily, and
  eventually overheat or burst. Always use **polypropylene film caps** (or
  **non-polarized bipolar audio electrolytics** for large `> 22 µF` values).

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — why is a cone's *weight* drawn as a CAPACITOR (`C_es`) and its *rubber spring* drawn as an INDUCTOR (`L_es`)? Didn't my physics teacher say weight acts like an inductor?"**
   Great catch — you are NOT crazy! Because a speaker coil moves inside a magnetic field (`Force = B × L × Current`, while `Voltage = B × L × Velocity`), magnetism **flips** mechanical pushes into electrical voltages (a mathematical swap called a *gyrator*). So in the electrical world:
   * A heavy cone takes a lot of current burst to get moving fast — which is *exactly* how a **capacitor (`C_es`)** behaves with voltage!
   * A soft springy rubber rim lets steady force compress it easily — which is *exactly* how an **inductor (`L_es`)** behaves at low frequencies!
   You don't need to memorize the derivation — just remember **`C_es` = cone weight, `L_es` = rubber spring, `R_es` = suspension friction**, and together they make the `65 Hz` peak!

2. **"Wait — why did the SPICE netlist use a `1 A` CURRENT source (`I_RAW`) instead of a normal `1 V` battery/voltage source?"**
   Pure laziness — the smart kind! Impedance is defined as `Z = Voltage ÷ Current`. If you force **`Current = 1.0 A`**, then `Z = Voltage ÷ 1.0 = Voltage`! That means any ordinary SPICE voltage probe `VM(spk_raw)` magically prints **Ohms directly** without you having to type a single division equation!

3. **"Wait — if a Zobel network gives treble a shortcut through `R_z = 6.4 Ω`, doesn't that steal treble away from my woofer or burn up tons of power?"**
   Not at all! Remember: the **woofer** is only supposed to play **bass and mids below `2.5 kHz`** — the crossover blocks loud treble from reaching the woofer anyway! The Zobel only draws significant current at high frequencies (where the crossover has already turned the volume down), and real music contains very little energy above `5 kHz` compared to bass. A humble `10 W` ceramic resistor for `R_z` barely even gets lukewarm!

4. **"Wait — why does putting TWO `8 Ω` speakers in parallel (`8 Ω || 8 Ω`) give `4 Ω` instead of `16 Ω`? Isn't two speakers MORE stuff?"**
   Picture two identical checkout lanes open side-by-side at a supermarket. One lane can serve `1` shopper per minute (`8 Ω` of waiting resistance). Open a **second identical lane in parallel**, and now **twice as many shoppers** (`2×` current!) walk through at the same time — which means the store's total traffic resistance just got cut **in half (`4 Ω`)**! Only wiring them **in series** (making every shopper wait through Lane 1 *and then* Lane 2!) adds them up to `8 + 8 = 16 Ω`.

5. **"Wait — what does `−12 dB/octave` vs. `−24 dB/octave` actually mean in plain English?"**
   An **octave** simply means **cutting the frequency in half** (for example, dropping from `60 Hz` down to `30 Hz` is one octave lower, just like two C notes on a piano). Remember that `−6 dB` cuts voltage in **half** (`1/2`) and `−12 dB` cuts voltage to **one-quarter** (`1/4`). So:
   * A **sealed box (`−12 dB/octave`)** drops to `1/4` voltage one octave below cutoff — a gentle fade that still lets you feel deep `30 Hz` rumble softly!
   * A **ported box (`−24 dB/octave`)** drops to **`1/16` voltage** one octave below its port frequency — deep, loud punch right down to `45 Hz`, then an almost vertical cliff!

6. **"Wait — how can a tiny `5 W` tube amp playing into a `99 dB/W/m` speaker really be JUST AS LOUD as an `80 W` amp on an `87 dB/W/m` speaker?!"**
   Count the `+3 dB` doubles step-by-step! Going from `87 dB` up to `99 dB` is **`+12 dB`** higher speaker efficiency (`99 − 87 = 12`). Since every `+3 dB` equals **doubling amplifier power**, count how many `3`s fit inside `12`: `12 ÷ 3 = 4` doublings!
   * Start with `5 W` → double 1 (`+3 dB`) = `10 W` → double 2 (`+6 dB`) = `20 W` → double 3 (`+9 dB`) = `40 W` → double 4 (`+12 dB`) = **`80 W`**!
   Every single `+3 dB` of speaker sensitivity literally gives you a **free amplifier upgrade to double the watts**!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Grab a scrap of paper (or just think in your head) and predict each answer **before** opening the spoiler!

**Puzzle 1 (Yard-Sale Multimeter Check):** You measure an unmarked vintage speaker with your DC multimeter and read **`3.1 Ω`**. Is this speaker broken, or is it a healthy `4 Ω` or `8 Ω` speaker?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

It is a **100% healthy `4 Ω` speaker!** Remember: DC copper resistance `R_e` is always `~75–80%` of nominal impedance (`4 Ω × 0.78 = 3.12 Ω`). An `8 Ω` speaker would read `~6.0–6.6 Ω`, while a broken coil would read near `0 Ω` (short) or `OL` / infinity (open wire).

</details>

**Puzzle 2 (Calculate Your Own Zobel Network!):** Suppose your friend hands you a different `8 Ω` woofer with **`R_e = 6.0 Ω`** and **`L_e = 0.72 mH`** (`0.00072 H`). What exact resistor `R_z` and capacitor `C_z` flatten its treble climb?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

1. Resistor rule: `R_z = R_e` → **`R_z = 6.0 Ω`**!
2. Capacitor rule: `C_z = L_e ÷ R_e²`!
   * First square `R_e`: `6.0 × 6.0 = 36`.
   * Now divide `L_e` by `36`: `0.00072 ÷ 36 = 0.000020 F`!
   * Convert Farads to microfarads (`µF`, multiply by `1,000,000`): `0.000020 × 1,000,000 =` **`20 µF`**!
   *(Easy standard part values: `6.2 Ω` + `20 µF` non-polarized film cap!)*

</details>

**Puzzle 3 (Spot the Enclosure Type in 2 Seconds!):** You glance at a speaker impedance plot and see **two** bass mountains — one at `32 Hz` (`29 Ω`) and one at `84 Hz` (`33 Ω`) — with a deep valley at `50 Hz` (`9 Ω`). Is this a **Sealed** box or a **Ported Bass-Reflex** box, and what is its port tuned to?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

It is a **Ported Bass-Reflex** speaker, and its port air tunnel is tuned right to **`50 Hz`** (always the bottom of the saddle valley right between the two humps)! A sealed box only ever has **one** bass mountain.

</details>

**Puzzle 4 (Save Your Amplifier!):** You buy **two** `8 Ω` speakers and wire them in **parallel** (`+` to `+`, `−` to `−`) to a single mono amplifier channel. What impedance does the amplifier now see — and if you send `12 V` peak, how many Amps flow?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

1. Two equal `8 Ω` loads in parallel cut Ohms in half: `8 Ω || 8 Ω =` **`4.0 Ω`**!
2. Using Ohm's law (`I = V ÷ R`): `12 V ÷ 4.0 Ω =` **`3.0 A` peak** (compared to `1.5 A` with just one speaker — twice the current!). Make sure your transistor amp is rated down to `4 Ω`, or move your tube amp cable to the `4 Ω` tap!

</details>
