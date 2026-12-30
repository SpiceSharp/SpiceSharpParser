# Junior Guide & Lab: Transistor Preamps (Biasing, Split `R_E`, `Z_in`, Buffers & Quiet Rails)

[Audio circuits](README.md) · [Open Interactive Preamp Lab](../../interactive/transistor-preamp-lab.html) · [BJT Audio Preamp Cookbook](../../../../circuits/cookbook/pure-spice/bjt-audio-preamplifier/README.md) · [Next: Transistor Power Amps & Speakers →](transistor-amp-speaker-power-junior-guide.md) · [BJT Reference](../bjt.md)

**A microphone, electric guitar pickup, or vinyl cartridge produces a tiny
whisper — often just `1 mV` to `100 mV` — and collapses the instant you ask it
for heavy current. A speaker power amp wants `1 V` to `5 V` of clean audio.**

The bridge in between is the **Transistor Preamp**. Unlike a speaker power amp
([Transistor Amps & Speakers Guide](transistor-amp-speaker-power-junior-guide.md))
that pushes **amps** of current through an `8 Ω` voice coil on big heatsinks, a
preamp runs cool on **`0.5–3 mA`** and solves four completely different puzzles:
1. **Lock DC bias near `V_CC / 2`** even when two transistors with the exact
   same part number (`2N3904`) have `β = 100` vs. `β = 400`!
2. **Build clean, predictable voltage gain (`10×–50×`)** without turning a
   `15 mV` guitar note into `10%+` fuzzy distortion (**the Split-`R_E` trick!**).
3. **Preserve high input impedance (`Z_in`)** so passive guitar pickups or
   sensors don't lose volume and treble (**BJT vs. Emitter-Follower vs. `1 MΩ`
   JFET!**).
4. **Stay whisper-quiet** — rejecting `120 Hz` power-rail hum and keeping
   thermal/shot noise low!

> **Explore every knob live!** Open the offline
> [Transistor Preamp Interactive Workbench](../../interactive/transistor-preamp-lab.html)
> to drag transistor `β` from `80` to `450` and watch naive 1-resistor bias
> slam straight into saturation, sweep `R_E1` from fuzzy full-bypass to
> crystal-clean Split-`R_E`, test `10 kΩ` pickup loading, and kill `120 Hz`
> rail hum with one RC filter!

---

## If You're Still Confused, Start With These Six Sentences

1. **A preamp's job is to raise a tiny source to line level without adding
   noise or loading the source.** Guitar pickups need a high input impedance
   (`~1 MΩ`); microphones and line sources have different impedance/noise
   requirements.
2. **A BJT amplifies because a small base current controls a much larger
   collector current.** Its `β` varies widely between parts and with
   temperature, so a naive one-resistor bias drifts badly.
3. **A voltage divider plus emitter resistor stabilizes the DC operating
   point.** The divider fixes the base voltage and `R_E` sets the emitter
   current; `β` spread then has much less effect on `I_C`.
4. **Splitting `R_E` trades gain for linearity.** An unbypassed `R_E1` provides
   local feedback that lowers distortion and sets AC gain; a bypassed `R_E2`
   keeps the DC bias stable without giving up more AC gain than necessary.
5. **Impedance matters at both ends.** A common-emitter stage has relatively
   high output impedance and loses signal into heavy loads; an emitter follower
   buffers it down to tens of ohms, and a JFET front end gives `1 MΩ` input
   impedance for guitars.
6. **Quiet power matters as much as gain.** Decouple each rail with RC/LC
   filtering, keep hum returns out of the signal ground, and choose the first
   stage for low noise; post-gain filtering cannot remove noise created at the
   input.

### What This Guide Is NOT

- **Not "pick one transistor and its β is fixed."** `hFE`/`β` can vary by a
  factor of several; the bias network must tolerate that spread.
- **Not "one common-emitter stage is a complete preamp."** You often need input
  buffering, multiple gain stages, an output buffer, tone controls, and clean
  power rails.
- **Not "more gain is always better."** Excess gain amplifies noise and makes
  wiring hum and layout parasitics worse; split-`R_E` deliberately gives up
  gain for lower distortion.
- **Not "low noise is automatic with a good transistor."** Resistor thermal
  noise, bias current noise, power-supply ripple, grounding, and shielding
  often dominate.
- **Not "transistors sound sterile."** A well-biased JFET or split-`R_E` BJT
  stage can be warm/soft when overdriven; the circuit, not the silicon label,
  sets the character.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Pull up a chair. Forget every scary Greek letter and circuit diagram for two minutes. Let's understand an entire transistor preamp using things already sitting in your house.

Imagine you are standing in a quiet kitchen trying to hear a friend whisper from the other room — that whisper is your **microphone or electric guitar pickup**. Its electrical wiggle is tiny: sometimes only **`15 thousandths of a volt` (`0.015 V`)**. Meanwhile, your stereo speaker amplifier across the house is slightly hard of hearing; it wants a clear **`1 V` to `2 V`** voice before it wakes up.

So you need a **helper** in the middle that listens to the tiny whisper and repeats it **`18×` louder** without changing the tone of your friend's voice, without muffling your friend's mouth, and without letting the noisy refrigerator hum drown out the room. That helper is a **Transistor Preamp**.

To do this job well, our helper has to solve **five simple everyday problems**:

1. **The Power Faucet (What a Transistor Actually Is):**
   A resistor or capacitor can never make a signal bigger — they can only shrink it or filter it. A **transistor** is a **tiny electrically controlled water valve** connected to a `+12 V` water tank (your power supply). Your tiny guitar whisper gently nudges the valve handle (the **Base** pin) up and down by a millimeter, and a much bigger stream from the `+12 V` tank (flowing into the **Collector** pin and out the **Emitter** pin) moves up and down in exact sync! You didn't magically create energy out of thin air — you used the quiet whisper to steer a bigger flow from the battery.
2. **The Middle-of-the-Swing Rule (Why We "Bias" at Half the Battery):**
   Picture pushing a kid on a playground swing inside a small porch with a **floor (`0 V`)** and a **ceiling (`+12 V`)**. A musical note swings **both UP and DOWN**. If you start the swing resting right on the floor (`0 V`), it can swing up, but on the downswing it slams straight into the floor! If you hang the swing right near the ceiling (`+11.5 V`), it bangs its head on the ceiling immediately! Where do you park the swing when nobody is playing? **Right in the middle — around `+6 V`!** That resting park-position is called the **DC Bias Point** (or **Q-point**, short for *Quiescent* = quiet/resting).
3. **The Wobbly-Faucet Problem (Why One Resistor Fails):**
   Transistors from the exact same factory bag have wildly different valve sensitivities (a number called **beta, `β`** — anywhere from `100` to `400`). If you only use one resistor to twist the faucet handle open by a fixed amount, a stiff faucet (`β = 100`) barely trickles (parking near the ceiling at `8.1 V`), while a loose faucet (`β = 400`) floods wide open and slams the output onto the floor (`0.2 V`, totally silent!). Put a **two-resistor voltage divider** on the handle AND a **springy resistor underneath the drain (`R_E`)**, and the faucet automatically self-regulates — parking every single transistor right near `~5.6 V` whether `β` is `100` or `400`!
4. **The Shock-Absorber Trick (Split `R_E`):**
   A bare transistor's internal valve isn't perfectly straight — it curves like a ski jump. Push it a little harder and the stream shoots out *way* faster; pull back and it slows down sluggishly. That uneven stretching turns a smooth guitar note into buzzy fuzz. Putting a small, straight, honest **`220 Ω` resistor (`R_E1`)** in series with the valve acts like **smooth shock absorbers on a bumpy road** — it tames the ski-jump curve so the wave comes out `130×` cleaner while still giving a juicy `18×` volume boost!
5. **The Feather-Light Door, The Strong Runner & The Quiet Tank:**
   * An electric guitar pickup is *very polite and shy* — if you ask it to push through a heavy revolving door (low input impedance), it runs out of breath and loses half its volume and sparkle. A **JFET** (`1 MΩ` input) is a **feather-light sensor door** that opens with practically zero force!
   * A Common-Emitter preamp can shout loudly in voltage, *as long as nobody grabs its arm* (a heavy `1 kΩ` load). Adding a second transistor wired as an **Emitter Follower** is like hiring a **strong runner** to carry the exact same voltage down long cables into heavy loads without breaking a sweat.
   * Finally, cheap power adapters carry a tiny **`120 Hz` ripple** (like water sloshing in a bucket). A single **`220 Ω` resistor + `220 µF` capacitor** acts like a **quiet settling tank** that calms the sloshing by `36×` before the water ever reaches our sensitive preamp!

Hold onto those five kitchen-table pictures. Every single formula, graph, and SPICE line in the rest of this guide is just putting exact numbers on what you already understand!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Keep this cheat sheet beside you. Every single symbol or abbreviation you will see in this guide is translated here into one friendly sentence + an everyday analogy:

| Symbol / Term | Say It Out Loud | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- | --- |
| **`V_CC`** | "Vee-see-see" | Positive DC power supply voltage (here **`+12 V`**) | The water pressure sitting in the rooftop tank |
| **`GND` or `0`** | "Ground" / "Node zero" | The `0.000 V` reference wire every voltage is measured from | Sea level — every altitude is measured above `0` |
| **`B`, `C`, `E`** | Base, Collector, Emitter | The 3 metal legs of a BJT transistor (`2N3904`) | **Base** = valve handle · **Collector** = water in · **Emitter** = water drain |
| **`G`, `D`, `S`** | Gate, Drain, Source | The 3 metal legs of a JFET transistor (`J201` / `2N5457`) | **Gate** = feather-light touch handle · **Drain** = in · **Source** = out |
| **`β` (or `BF`)** | "Beta" (in SPICE: `BF`) | Transistor current multiplier: `I_C = β × I_B` (ranges `100–400`!) | How much wider the main pipe opens for a tiny nudge of the handle |
| **`I_B`, `I_C`, `I_E`** | Base, Collector, Emitter current | How much electrical current flows through each leg (`µA` or `mA`) | Gallons per minute flowing into the handle (`I_B`), top (`I_C`), and bottom (`I_E`) |
| **`V_BE`** | "Vee-bee-ee" | Voltage difference between Base and Emitter (`≈ 0.67 V` when ON) | The `0.67 V` spring stiffness you must overcome to crack the valve open |
| **`Q-point`** | "Cue-point" (Quiescent point) | Resting DC voltages & currents when NO music is playing | Where the playground swing hangs completely still before anyone pushes it |
| **Saturation / Cutoff** | "Slammed bottom / top" | Transistor stuck fully ON (`V_C ≈ 0.2 V`) or fully OFF (`V_C ≈ 12 V`) | Playground swing jammed on the floor or pinned flat against the ceiling |
| **`\|\|`** | "In parallel with" | Two resistors side-by-side sharing the same two wires: `R_a \|\| R_b = (R_a × R_b) / (R_a + R_b)` | Opening **two checkout lanes** at a grocery store — traffic flows faster (lower total resistance!) |
| **`R_E1`, `R_E2`, `C_E`** | Split emitter resistors + bypass cap | `R_E1` stays active for audio (tames distortion); `C_E` skips `R_E2` for audio so gain stays high | A two-stage shock absorber: firm for slow DC drift, nimble for fast audio bumps |
| **`V_T`** | Thermal voltage (`25.8 mV`) | A fixed constant of physics at room temperature (`27 °C`) inside every silicon junction | Background thermal jiggle of atoms inside silicon — always `~25.8 mV` at room temp |
| **`r_e`** | "Little r-e" (dynamic emitter resistance) | Transistor's tiny built-in internal resistance: `r_e = 25.8 mV / I_E` (`≈ 18.6 Ω` here) | A stretchy rubber section inside the valve that changes stiffness as flow changes |
| **`A_v` & `dB`** | Voltage gain & decibels | How many times taller the output wave is (`A_v = V_out / V_in`); in decibels `20 × log10(A_v)` (`18× ≈ 25 dB`) | Magnification number on a camera zoom lens (`18×` zoom) |
| **`THD`** | Total Harmonic Distortion | Percentage of extra unwanted overtones added to a pure note (`< 0.2%` = clean; `> 10%` = fuzzy!) | How much "grit" or "fuzz" gets smeared onto a pure crystal whistle |
| **`Z_in` & `Z_out`** | Input & Output Impedance | How hard it is to push audio *into* a stage (`Z_in`), and how firmly a stage pushes *out* (`Z_out`) | `Z_in` = how light the door is to open · `Z_out` = how strong the person pushing is |
| **`AC` vs. `DC`** | Alternating vs. Direct Current | **AC** = back-and-forth music wiggle; **DC** = steady battery voltage holding the circuit awake | **DC** = height of the ocean tide; **AC** = ripples dancing up and down on top of the tide |
| **`Vpk` vs. `Vpp`** | Peak vs. Peak-to-Peak volts | `Vpk` = center-to-top height (`15 mV`); `Vpp` = bottom-to-top full height (`2 × 15 = 30 mV`) | Ocean wave height from calm water to crest (`Vpk`) vs. trough to crest (`Vpp`) |
| **`f_c`** | Cutoff frequency (`-3 dB` point) | The frequency where a filter drops volume to `70.7%`: `f_c = 1 / (2π × R × C)` | The edge of the filter's shelf where bass or hum begins rolling smoothly away |
| **`PSRR`** | Power-Supply Rejection Ratio | How well a circuit blocks power-adapter hum from leaking into the audio output | How thick the soundproof wall is between your recording booth and a noisy fridge |

</details>

---

## Visual Summary: How to Read the Preamp Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Preamp topology diagram](../../figures/transistor-preamp-topology-diagram.svg) | Beta-sensitive one-resistor bias common-emitter stage vs. voltage-divider bias with split `R_E1/R_E2` and bypass `C_E` | Compare the base bias networks and emitter resistors. The left stage's operating point moves with `β`; the right stage fixes base voltage with the divider and uses `R_E1` for AC feedback. |
| [Bias stability and split-RE plot](../../figures/transistor-preamp-plot.svg) | Left: DC operating point across `β = 80–440` for naive vs. divider bias. Right: split-`R_E` gain and distortion bars | Left: read current/voltage vertically vs. `β` horizontally; a flat line means stable bias. Right: compare gain vs. distortion for different emitter splits — more unbypassed `R_E` lowers distortion and gain. |
| [Complete preamp chain](../../figures/transistor-preamp-chain-diagram.svg) | `10 kΩ` guitar pickup → `1 MΩ` JFET front end → split-`R_E` gain stage → emitter-follower buffer → `220 Ω + 220 µF` rail hum filter | Follow the impedance progression: high input impedance first, gain in the middle, low output impedance last; notice where the RC rail filter sits. |
| [Impedance and hum plot](../../figures/transistor-preamp-impedance-hum-plot.svg) | Left: output gain vs. next-stage load impedance for bare common-emitter vs. emitter-follower buffer. Right: `120 Hz` rail hum rejection with the RC decoupler | Left: the bare stage drops gain as load resistance falls; the buffered stage stays flat to much lower impedance. Right: read how many dB of `120 Hz` ripple the RC filter removes. |

**How to read the stability plot:** the horizontal axis is transistor `β`; the
vertical axis is quiescent collector current/voltage. The naive one-resistor
bias climbs steeply with `β`, while the voltage-divider + emitter-resistor
stage stays nearly flat. **How to read the impedance plot:** the horizontal
axis is the next stage's load resistance in ohms; the vertical axis is relative
gain. A bare common-emitter stage forms a voltage divider with the load and
sags, while an emitter follower's low output impedance keeps gain nearly
constant until the load becomes very small.

---

## 1. Everyday Intuition: The Microscope, The Forklift & The Wobbly Faucet

Before looking at a single equation, picture three real-world things:

* **Preamp vs. Power Amp = Microscope vs. Forklift:** A microphone puts out a tiny **`2 mV`** whisper (like trying to read a microscopic label). A speaker wants **`2 A`** of brute muscle (like lifting a pallet onto a truck). You would never use a forklift to read fine print — and you would never use a microscope to lift a crate!
* **Why Naive Bias Fails = Buying 10 Wobbly Faucets:** Every `2N3904` transistor from the same factory bag has a wildly different current multiplier (`β` anywhere from `100` to `400`). Relying on one base resistor is like turning 10 mystery faucets by the exact same 1-millimeter twist and hoping every sink fills halfway — some will barely drip (`8.5 V`), while others will flood straight to the floor (`0.1 V` saturation)! Putting a **voltage divider + emitter resistor (`R_E`)** underneath acts like a **built-in pressure regulator** that forces every single faucet to deliver the exact same steady `1.4 mA` stream.
* **What Does It Sound Like?**
  * *Bias slammed to `0.1 V` or `11.5 V`:* Quiet notes sound okay, then the instant you strum slightly harder, half the wave gets chopped off (**ugly sputtering fuzz or total silence**).
  * *Full `R_E` bypass (`0 Ω` unbypassed):* Giant volume, **thick fuzzy asymmetric distortion (`> 10%` THD)** even on gentle playing (great for a fuzz pedal, terrible for a clean mic preamp!).
  * *Split-`R_E` (`220 Ω` unbypassed):* **Effortless, open, sparkling studio clean (`< 0.15%` THD)** with plenty of punchy `+25 dB` gain!

| Job | Transistor Preamp (`2N3904`, `BC549C`, `J201`) | Transistor Power Amp (`TIP31/32`, `2SC5200`) |
| --- | --- | --- |
| **Primary goal** | **Voltage gain (`10×–100×`, `20–40 dB`)** + low noise | **Current gain (`1–15 A`)** into `4–8 Ω` speakers |
| **Typical input level** | Tiny: `1 mV` (mic) · `50 mV` (guitar) · `200 mV` (line) | Big: `0.5 V – 2.0 V` (line level from preamp!) |
| **Quiescent current** | **`0.2 – 3 mA`** (tiny plastic TO-92, no heatsink!) | `20 – 100 mA` idle, `1 – 10 A` peaks (big heatsinks!) |
| **Desired `Z_in` / `Z_out`** | High `Z_in` (`10 kΩ – 1 MΩ`), medium `Z_out` (`50 Ω – 5 kΩ`) | Medium `Z_in` (`10 – 47 kΩ`), **ultra-low `Z_out` (`< 0.1 Ω`)** |
| **Power supply ripple?** | **Critical!** `+30 dB` gain amplifies rail hum `30×`! | Moderate (`4,700–10,000 µF` main reservoir caps) |

---

## 2. Inside a Common-Emitter (`CE`) Preamp — And the `β`-Spread Bias Trap

Look at the classic single-supply `+12 V` Common-Emitter preamp (also modeled
in full in the [BJT Audio Preamplifier Cookbook](../../../../circuits/cookbook/pure-spice/bjt-audio-preamplifier/README.md)):

### Trap #1: Why Naive Single-Resistor Bias Fails in Real Life

A textbook beginner sometimes wires just **one** big resistor (`R_B = 1.5 MΩ`)
from `+12 V` to the base and ties the emitter straight to ground (`0 V`). At
`β = 170`, `I_B ≈ 7.5 µA`, `I_C = β · I_B ≈ 1.28 mA`, and `V_C ≈ 6.0 V` —
looks fine on paper!

Now buy a bag of ten real `2N3904` transistors. Datasheets specify `β` anywhere
from **`100` to `400`** (and `β` climbs further as the transistor warms up!).
Let's do the tiny baby-step multiplication so you can see the crash happen right
before your eyes:

```text
Step 1: How much current trickles through RB = 1.5 MOhm into the Base?
  Voltage at top of RB    = 12.00 V
  Voltage at Base (V_BE)  =  0.67 V  (one silicon diode step above 0 V Ground)
  Voltage across RB       = 12.00 V - 0.67 V = 11.33 V
  Base current I_B        = 11.33 V / 1,500,000 Ohm = 0.00000755 A = 7.55 uA

Step 2: Multiply I_B by three real transistors from the SAME bag!
  * Lazy transistor (beta = 100):
      I_C  = 100 x 7.55 uA = 0.755 mA
      Drop across RC (4.7 kOhm) = 0.755 mA x 4.7 kOhm = 3.55 V
      V_C  = 12.00 V - 3.55 V = 8.45 V  (in SPICE with real-world Early effect: 8.09 V!)
      -> Parked WAY too close to the 12 V ceiling: loud notes clip early!

  * Lucky middle transistor (beta = 170):
      I_C  = 170 x 7.55 uA = 1.28 mA
      Drop across RC (4.7 kOhm) = 1.28 mA x 4.7 kOhm = 6.02 V
      V_C  = 12.00 V - 6.02 V = 5.98 V  (~6.0 V — fooled you into thinking it worked!)

  * Eager transistor (beta = 400):
      I_C TRIES to reach = 400 x 7.55 uA = 3.02 mA!
      Drop across RC WOULD need = 3.02 mA x 4.7 kOhm = 14.19 V!
      WAIT A SECOND! Our battery only HAS 12.00 V!
      You CANNOT drop 14.19 V out of a 12.00 V battery!
      So the transistor runs completely out of voltage and slams onto the floor:
      V_C = ~0.20 V (HARD SATURATION!) -> DEAD SILENCE!
```

- With `β = 100`: `I_C = 0.75 mA` → `V_C ≈ 8.5 V` (`8.09 V` in full SPICE — early top-rail clipping!).
- With `β = 400`: `I_C` tries to hit `3.0 mA`, slamming **`V_C` straight down
  into hard saturation (`~0.1–0.2 V`)** — your preamp outputs dead silence!

### The Fix: Voltage-Divider Bias (`R1`, `R2`) + Emitter Degeneration (`R_E`)

Instead of relying on tiny, unpredictable base current `I_B`, use a **stiff
voltage divider** (`R1 = 82 kΩ`, `R2 = 18 kΩ`) to pin the base near
**`V_B ≈ 2.1 V`**, and put an emitter resistor **`R_E ≈ 1.04 kΩ`** underneath
the emitter.

Let's walk through the exact baby-step math of WHY this fixes the problem forever:

```text
Step 1: What voltage does the 82 kOhm / 18 kOhm divider hand to the Base?
  Total divider resistance = 82 kOhm + 18 kOhm = 100 kOhm  (nice round number!)
  Divider fraction         = 18 kOhm / 100 kOhm = 0.18 (18% of V_CC)
  Open-circuit base V_TH   = 12.00 V x 0.18 = 2.16 V
  (A tiny 5-12 uA trickle into the Base nudges V_B down by ~0.07 V -> V_B ~ 2.09 V)

Step 2: Where does the Emitter sit?
  An active NPN transistor's Emitter ALWAYS sits one diode drop (~0.67 V) below Base:
  V_E  =  V_B - 0.67 V  =  2.09 V - 0.67 V  =  1.42 V

Step 3: How much current MUST flow through R_E = 1.04 kOhm? (Pure Ohm's Law!)
  I_E  =  V_E / R_E  =  1.42 V / 1,040 Ohm  =  0.001365 A  =  1.37 mA!
  (Wait — did you see beta anywhere in Step 3? NO! Beta vanished!)

Step 4: Where does the Collector (our output) park?
  Almost 100% of emitter current comes from the collector (I_C ~ 0.996 x I_E = 1.36 mA):
  Drop across R_C (4.7 kOhm) = 1.36 mA x 4.7 kOhm = 6.39 V
  V_C  =  12.00 V - 6.39 V  =  5.61 V!  (Right near the center of our 12 V rail!)
```

#### Why Doesn't `β = 400` Break It? ("The Built-In Cruise Control Loop!")
Suppose you swap in a hot `β = 400` transistor and `I_E` *tries* to jump upward by even `0.1 mA`. Watch what `R_E` automatically does in less than a nanosecond:
1. More current through `R_E` pushes **`V_E` UP** (`1.42 V → 1.52 V`).
2. Meanwhile, `R1` and `R2` hold **`V_B` steady** near `2.1 V`.
3. That squeezes the gap `V_BE = V_B − V_E` **smaller** (`0.67 V → 0.58 V`)!
4. A smaller `V_BE` immediately **pinches the transistor valve back down**, forcing `I_E` right back to `~1.38 mA`!

That self-correcting loop is called **DC Negative Feedback** (or **emitter degeneration**). Think of it like car cruise control going downhill: the instant the car tries to speed up, cruise control taps the brake and holds your exact speed!

1. Because the emitter automatically sits one diode drop below the base
   (`V_E = V_B − 0.67 V ≈ 1.44 V`), emitter current is locked purely by Ohm's
   law:
   ```text
   I_E  =  (V_B − 0.67 V) / R_E  ≈  1.44 V / 1.04 kΩ  ≈  1.38 mA
   ```
2. Notice **`β` vanished from the equation!** Swap a `β = 100` part for a
   `β = 400` part and `V_C = V_CC − I_C · R_C` barely budges from `~6.1 V` to
   `~5.5 V` — right in the center of the `12 V` supply for maximum clean
   headroom! (See the schematic diagram and curve below.)

![Side-by-side schematic comparing a beta-sensitive 1-resistor bias common-emitter stage against a stiff voltage-divider stage with split emitter resistor RE1/RE2 and bypass capacitor CE.](../../figures/transistor-preamp-topology-diagram.svg)

---

## 3. The Split-`R_E` Secret: Trading Excess Gain for `20×` Lower Distortion!

Once `R_E = 1.04 kΩ` locks the DC operating point, what happens to **AC audio
gain**?

- **Case 1 — Unbypassed `R_E` (`No C_E`):** The emitter wiggles up and down
  with the base signal, locking gain cleanly to **`|A_v| ≈ (R_C || R_L) /
  (R_E + r_e) ≈ 4.0×`** (`12 dB`). Ultra-clean (`THD < 0.05%`), high `Z_in`,
  but often too little gain for a mic or guitar!
- **Case 2 — Fully Bypassed `R_E` (`C_E = 100 µF` straight across all of `R_E`):**
  At audio frequencies `C_E` shorts the emitter straight to AC ground! Now only
  the transistor's tiny internal dynamic emitter resistance **`r_e = V_T / I_E
  ≈ 25.8 mV / 1.38 mA ≈ 18.6 Ω`** limits gain:
  ```text
  |A_v (full bypass)|  ≈  (R_C || R_L) / r_e  ≈  4.27 kΩ / 18.6 Ω  ≈  230×  (47 dB!)
  ```
  **The Catch:** Because `r_e = 25.8 mV / i_E(t)` shrinks on positive peaks and
  grows on negative valleys, a fully bypassed BJT has a steep **exponential**
  transfer curve! Feed it a modest `15 mVpk` input and output distortion explodes
  past **`10%+` THD** (and input impedance drops down to `β · r_e ≈ 3–5 kΩ`)!
- **Case 3 — Split `R_E` (`R_E1 = 220 Ω` unbypassed + `R_E2 = 820 Ω` bypassed by `C_E = 100 µF`):**
  The **gold standard** of discrete transistor preamps!
  - At **DC**, total resistance is still `220 + 820 = 1,040 Ω` (rock-steady
    `V_C ≈ 5.5 V`!).
  - At **audio**, `C_E` bypasses `820 Ω` while leaving `220 Ω` of linear
    resistor in series with `18.6 Ω` of nonlinear `r_e`:
    ```text
    |A_v (Split RE)|  ≈  (R_C || R_L) / (R_E1 + r_e)  ≈  4.27 kΩ / 239 Ω  ≈  17.9×  (25 dB!)
    ```
  - Because `220 Ω` is `12×` larger than `r_e`, the exponential wiggle of `r_e`
    is swamped out — **slashing THD from `> 10%` down to `< 0.15%`** while
    raising `Z_in` and locking gain independently of temperature and `β`!

> **Worked Example 1 — Think of `R_E1` as "Shock Absorbers on a Bumpy Road":**
> Suppose a `15 mV` guitar note hits the base. With `R_E1 = 0 Ω`, the transistor's internal `r_e` shrinks from `18.6 Ω` down to `10 Ω` on the positive peak (giving `430×` gain!) and stretches up to `35 Ω` on the negative valley (giving only `120×` gain!) — stretching one side of the wave nearly **4× taller** than the other! Now drop a linear **`220 Ω`** resistor in series (`R_E1`). On the positive peak total resistance is `220 + 10 = 230 Ω`; on the negative valley it is `220 + 35 = 255 Ω`. Almost identical — your wave stays smooth and hi-fi!

### Wait — What Does That `||` Symbol (`R_C || R_L = 4.27 kΩ`) Mean in Baby Steps?
Whenever you see **`R_C || R_L`**, read it out loud as **"`R_C` in parallel with `R_L`."** Why are `R_C` (`4.7 kΩ`) and the next stage's load `R_L` (`47 kΩ`) in parallel for AC audio? Because at audio frequencies, the `+12 V` power rail acts like an **AC motionless wall** (just like Ground!), and `C_out` (`10 µF`) acts like a straight wire! So AC current coming out of the Collector sees **two paths** at the exact same time: `R_C` going up to the rail, AND `R_L` going down to Ground.

Think of two checkout lanes open at a grocery store: opening a second lane (`47 kΩ`) next to the main lane (`4.7 kΩ`) always lowers total wait time (total resistance):

```text
Parallel Formula:  R_total = (R_C x R_L) / (R_C + R_L)
Plug in numbers:   R_total = (4.7 kOhm x 47 kOhm) / (4.7 kOhm + 47 kOhm)
Top (multiply):    4.7 x 47 = 220.9
Bottom (add):      4.7 + 47 = 51.7
Divide:            220.9 / 51.7 = 4.273 kOhm  (~4.27 kOhm!)
```

Always sanity-check parallel resistors with one golden rule: **the answer MUST be slightly smaller than the smaller resistor** (`4.27 kΩ` is just slightly smaller than `4.7 kΩ` — passed!).

---

## Slow-Motion Freeze-Frame: Follow ONE `15 mV` Guitar Note Pin-by-Pin!

Let's grab a virtual remote control, hit **PAUSE**, and freeze time on our **Split-`R_E` Preamp** (`V_CC = +12.0 V`, `R1 = 82 kΩ`, `R2 = 18 kΩ`, `R_C = 4.7 kΩ`, `R_E1 = 220 Ω`, `R_E2 = 820 Ω`, `C_E = 100 µF`, `R_L = 47 kΩ`, `β = 250`) at **three exact snapshots** during one `1 kHz`, `15 mVpk` guitar note!

### Snapshot (a): Silence / Idle (`v_in = 0.000 V` — Before You Pluck the String)

Everything is calm and steady. All three capacitors (`C_in`, `C_E`, `C_out`) are **open doors to DC**, quietly charged up like little memory pads:

```text
1. Input jack (in):        0.000 V  (silent!)
2. Base (b2):              +2.090 V  (held by R1=82k & R2=18k; C_in stores 2.090 V across its plates!)
3. Emitter (e2):           +2.090 V - 0.670 V = +1.420 V  (one silicon diode step below Base)
4. Total DC emitter R:     220 Ohm (R_E1) + 820 Ohm (R_E2) = 1,040 Ohm
5. Idle Emitter Current:   I_E = 1.420 V / 1,040 Ohm = 1.365 mA  (~1.37 mA)
6. Bypass node (e2_byp):   1.365 mA x 820 Ohm = +1.120 V
   (Check across R_E1:     1.365 mA x 220 Ohm = 0.300 V -> 1.120 + 0.300 = 1.420 V! Exact!)
   -> C_E (100 uF) charges up to +1.120 V and acts like a HUGE 1.120 V battery during audio!
7. Collector Current:      I_C ~ 1.365 mA  (only 5.5 uA goes to the Base; 99.6% comes from Collector!)
8. Drop across R_C (4.7k): 1.365 mA x 4,700 Ohm = 6.416 V
9. Collector (c2):         12.000 V - 6.416 V = +5.584 V  (~5.58 V — parked right in the middle!)
10. Output (out_split):    0.000 V! (C_out holds +5.584 V on its left plate so the right plate stays at 0 V!)
```

### Snapshot (b): Positive Wave Peak (`v_in = +15.0 mV = +0.015 V` — String Swings UP!)

Now the guitar note hits its `+15.0 mV` crest! Remember two capacitor magic tricks: **`C_in` passes the `+15 mV` wiggle straight through**, and **`C_E (100 µF)` is so huge that `e2_byp` stays FROZEN at `+1.120 V`!** Watch every pin react in slow motion:

```text
1. Input jack (in):        +0.015 V  (+15.0 mV peak!)
2. Base (b2):              2.090 V + 0.015 V = +2.105 V  (nudged UP by +15 mV!)
3. Total AC emitter path:  R_E1 (220 Ohm) + internal r_e (18.7 Ohm) = 238.7 Ohm
   (Remember: C_E bypasses the 820 Ohm R_E2 completely for fast 1 kHz audio!)
4. Extra AC Emitter Current:
   Delta_I = +0.015 V / 238.7 Ohm = +0.0000628 A = +0.0628 mA (+62.8 uA MORE current!)
   New total current:      1.365 mA + 0.063 mA = 1.428 mA
5. Emitter (e2):           1.120 V (frozen e2_byp) + (1.428 mA x 220 Ohm)
                         = 1.120 V + 0.314 V = +1.434 V  (rose by +13.8 mV!)
   (Notice V_BE only grew from 0.670 V to 0.671 V — barely 1.2 mV, keeping the wave ultra-clean!)
6. Collector (c2) — WATCH THE UPSIDE-DOWN FLIP!
   That extra +0.0628 mA has to be pulled through the AC collector load (R_C || R_L = 4,273 Ohm):
   Voltage change at c2:   -(0.0628 mA x 4,273 Ohm) = -0.268 V (-268 mV!)
   New Collector voltage:  5.584 V - 0.268 V = +5.316 V  (it dropped DOWN!)
7. Output (out_split):     C_out subtracts the resting +5.584 V DC:
   5.316 V - 5.584 V     = -0.268 V (-268 mV!) -> 17.9x BIGGER (and upside-down)!
```

### Snapshot (c): Negative Wave Valley (`v_in = −15.0 mV = −0.015 V` — String Swings DOWN!)

Half a millisecond later (`0.5 ms` into a `1 kHz` wave), the guitar string swings to its `−15.0 mV` bottom:

```text
1. Input jack (in):        -0.015 V  (-15.0 mV valley!)
2. Base (b2):              2.090 V - 0.015 V = +2.075 V  (nudged DOWN by -15 mV!)
3. Change in Current:      Delta_I = -0.015 V / 238.7 Ohm = -0.0628 mA (valve pinches slightly CLOSED!)
   New total current:      1.365 mA - 0.063 mA = 1.302 mA
4. Emitter (e2):           1.120 V (still frozen!) + (1.302 mA x 220 Ohm)
                         = 1.120 V + 0.286 V = +1.406 V  (dipped by -13.8 mV!)
5. Collector (c2) — LESS CURRENT MEANS LESS DROP, SO V_C RISES!
   Voltage change at c2:   +(0.0628 mA x 4,273 Ohm) = +0.268 V (+268 mV!)
   New Collector voltage:  5.584 V + 0.268 V = +5.852 V  (it rose UP!)
6. Output (out_split):     5.852 V - 5.584 V = +0.268 V (+268 mV!)
7. Total Peak-to-Peak Output Swing:
   +268 mV minus (-268 mV) = 536 mVpp (~0.53 Vpp — matching our SPICE simulation right on the nose!)
```

### Freeze-Frame Pin Scorecard (All 6 Wires at a Glance)

| Wire / Pin Name | (a) Silence (`0 mV`) | (b) Peak (`+15 mV`) | (c) Valley (`−15 mV`) | What Happened Here? |
| --- | --- | --- | --- | --- |
| **`in`** (Guitar Jack) | `0.000 V` | `+0.015 V` | `−0.015 V` | Tiny pure AC whisper centered on `0 V` |
| **`b2`** (Transistor Base) | `+2.090 V` | `+2.105 V` | `+2.075 V` | Riding on `+2.09 V` DC bias + `±15 mV` wiggle |
| **`e2`** (Transistor Emitter) | `+1.420 V` | `+1.434 V` | `+1.406 V` | Follows Base closely (`±13.8 mV`) across `R_E1` |
| **`e2_byp`** (Top of `C_E`) | `+1.120 V` | **`+1.120 V`** | **`+1.120 V`** | **Rock-frozen!** `100 µF` holds DC steady & shorts AC |
| **`c2`** (Transistor Collector) | `+5.584 V` | `+5.316 V` | `+5.852 V` | **Amplified `18×` & flipped upside down!** |
| **`out_split`** (Output Jack) | `0.000 V` | `−0.268 V` | `+0.268 V` | DC stripped off by `C_out` → clean `0.53 Vpp` audio! |

> **Pause and appreciate that!** Look at the `e2_byp` row staying frozen at `+1.120 V`, look at `c2` swinging `±268 mV` right in the cozy middle of `0 V` and `+12 V` (still `> 5 V` of headroom left in BOTH directions!), and look at `C_out` handing a spotless `0 V`-centered audio wave to the next box. You just tracked every single electron through a real transistor amplifier!

![Transistor preamp DC bias stability across transistor beta 80 to 440 comparing naive 1-resistor bias against divider plus RE on the left, and the Split-RE gain versus distortion bars on the right.](../../figures/transistor-preamp-plot.svg)

---

## 4. Input Impedance (`Z_in`), Output Buffering & When to Use a JFET Front-End

### Why Guitar Pickups & Piezos Hate Low-`Z_in` BJT Stages

Every real audio source has an internal series impedance `R_s`:
- **Dynamic Microphone:** `150 – 600 Ω` (happy driving a `2 – 5 kΩ` BJT preamp!).
- **Line Output (DAC / Phone / Synth):** `100 – 1,000 Ω` (happy driving `10 – 47 kΩ`).
- **Passive Electric Guitar Pickup:** `~10 kΩ` resistance + `2–5 H` inductance
  (**demands `Z_in ≥ 500 kΩ – 1 MΩ`**, or treble resonance dies and volume drops!).
- **Acoustic Piezo Pickup:** Capacitive (`~1 nF`), **demands `Z_in = 1–10 MΩ`**
  or all bass disappears!

A standard BJT voltage-divider CE preamp has:
```text
Z_in  ≈  R1 || R2 || (β × (R_E1 + r_e))
```
Let's actually plug in the numbers step by step so there is zero mystery about where `~11–14 kΩ` comes from:

```text
Step 1: Parallel combo of bias resistors R1 (82 kOhm) and R2 (18 kOhm):
  R1 || R2 = (82k x 18k) / (82k + 18k) = 1,476 / 100 = 14.76 kOhm

Step 2: Looking into the transistor's Base pin itself:
  Because only 1/beta of emitter current enters the Base, the emitter looks beta times bigger!
  Z_base = beta x (R_E1 + r_e) = 250 x (220 + 18.6) = 250 x 238.6 Ohm = 59.65 kOhm

Step 3: Combine R1 || R2 (14.76 kOhm) in parallel with Z_base (59.65 kOhm):
  Z_in = (14.76k x 59.65k) / (14.76k + 59.65k) = 880.4 / 74.41 = 11.83 kOhm!
```

With `R1 = 82 kΩ`, `R2 = 18 kΩ`, `R_E1 = 220 Ω`, `R1 || R2` alone caps `Z_in`
around **`~11.8 kΩ`** (or `~14 kΩ` with unbypassed `1 kΩ` `R_E`) — great for line/mic, **way too low** for a `10 kΩ`
guitar pickup (losing nearly half the signal before amplification even starts!).

### Two Clean Hardware Solutions

1. **JFET Front-End (`J201` / `2N5457` / `BF245`) for `1 MΩ` Instruments:**
   An N-channel JFET's gate is a reverse-biased PN junction that draws **picoamps**
   (trillionths of an amp!) of DC gate current — so you can use a single **`R_G = 1 MΩ`** resistor from
   gate to ground with zero bias error! That gives an effortless **`1.0 MΩ`
   input impedance** (and as a bonus, a JFET's gentle square-law `I_D ∝ (1 −
   V_GS/V_P)²` curve clips warmly like a vacuum triode!).
2. **Emitter-Follower (`Common-Collector`) Output Buffer (`Stage 2`):**
   A Common-Emitter gain stage has a high output impedance **`Z_out ≈ R_C`
   (`4.7 kΩ`)**. If you plug it directly into a heavy `1 kΩ` load (a low-`Z`
   mixer input, tone stack, or power amp), the `4.7 kΩ` + `1 kΩ` voltage divider
   **destroys `82%` of your gain** (`1 / 5.7 = 0.175×`)!
   Putting a single **Emitter-Follower transistor (`Q2`)** right after `Q1`
   gives `A_v ≈ 0.99×` while dividing output impedance by `β` — dropping
   **`Z_out` from `4.7 kΩ` down to `~50 Ω`** so the preamp drives `1 kΩ` loads
   and long cables at full volume!

   *How does one tiny `Q2` transistor pull off that magic trick?* Look at it from both sides:
   * **From `Q1`'s point of view (looking INTO `Q2`'s Base):** `Q2` only needs `1 / 250`th of the heavy `1 kΩ` load current from its Base! So `Q1` thinks it is gently driving a huge **`250 × (1 kΩ || 1 kΩ) = 125 kΩ`** load instead of a brutal `1 kΩ` brick! `Q1`'s full `~18.6×` voltage gain stays 100% alive!
   * **From the `1 kΩ` load's point of view (looking BACK into `Q2`'s Emitter):** `Q2` divides `Q1`'s `4.7 kΩ` output impedance by `β`: `4,700 Ω / 250 = 18.8 Ω`, plus `Q2`'s tiny `r_e` (`~5 Ω`) ≈ **`~25–50 Ω`**! Now `1,000 Ω / (1,000 Ω + 50 Ω) = 95%` of the voltage sails straight into the heavy load!

> **Worked Example 2 — Why Your Stratocaster Sounds Dark & Quiet Plugged Into a Standard BJT Input:**
> Your Strat pickup outputs `100 mV` behind `10 kΩ` (+ `3 H` coil). Plug it into a `12 kΩ` BJT preamp input: by the voltage divider rule, only `12k / (10k + 12k) = 54.5%` (`54.5 mV`, **`−5.3 dB` lost**) reaches the base — AND the `12 kΩ` load damps the pickup's `3.5 kHz` chime peak flat! Swap the input stage to a **`1 MΩ` JFET (`J201`)**: now `1000k / (10k + 1000k) = 99.0%` (`99 mV`) sails straight through with all your glassy single-coil sparkle intact!

> **Worked Example 3 — The `120 Hz` Power-Rail Hum Waterfall (Why One `$0.15` RC Filter Saves Your Build):**
> Imagine your cheap wall adapter has `50 mV` of `120 Hz` ripple riding on its `+12 V` rail. Wire that noisy rail straight to a `20×` preamp and `~30–50 mV` leaks straight onto the output — an unmistakable, annoying **`120 Hz` background buzz** through your headphones! Insert just one **`220 Ω` resistor + `220 µF` capacitor** (`f_c = 3.3 Hz`, `36×` below `120 Hz`) feeding only the `1.4 mA` preamp: you drop only `0.31 V` of DC rail, while crushing `120 Hz` hum down to **`< 1.4 mV` (dead silent!)**.

![Complete quiet 2-stage preamp architecture showing a 10 kOhm guitar pickup into a 1 MOhm JFET front-end, Split-RE gain stage, Emitter-Follower buffer, and overhead 220 Ohm plus 220 uF RC rail hum filter.](../../figures/transistor-preamp-chain-diagram.svg)

---

## 5. Keeping Preamps Quiet: `120 Hz` Rail Hum & BJT Noise Basics

Because a preamp amplifies tiny millivolt signals by `20–50 dB`, **anything
sneaking in on the power supply or base node gets blasted straight to the
speaker!**

1. **Isolate the Preamp Power Rail with an RC Decoupler (`220 Ω` + `220 µF`):**
   Never wire a high-gain preamp directly to the noisy `V_CC` rail feeding a
   power amp! Because the preamp draws only `1–3 mA`, dropping `0.3–0.6 V`
   across a simple **`220 Ω` resistor + `220 µF` capacitor** creates a **`3.3 Hz`
   low-pass filter** (`f_c = 1 / (2π · 220 · 220µ)`) that crushes `100/120 Hz`
   power-supply hum by **`> 30 dB` (`> 30×`!)** before it ever touches `R_C` or
   the base divider!

![Transistor preamp output gain versus next-stage load impedance comparing bare common-emitter against an emitter-follower buffer on the left, and 120 Hz power-rail hum rejection with a 220-ohm plus 220-uF RC decoupler on the right.](../../figures/transistor-preamp-impedance-hum-plot.svg)
2. **Low-Noise BJT Collector Current (`I_C`) Sweet Spot:**
   - **Too little current (`< 50 µA`):** High internal `r_e` causes higher
     equivalent **voltage noise** (`e_n ∝ 1 / √I_C`).
   - **Too much current (`> 3 mA`):** Higher base current causes higher **shot
     current noise** (`i_n ∝ √I_B`), which turns into big noise voltage across
     high source impedances (`i_n × R_s`)!
   - **Rule of thumb:** Bias low-`Z` mic preamps (`200–600 Ω`) around
     **`I_C ≈ 0.5–1.5 mA`**, and high-`Z` sources (`> 10 kΩ`) around
     **`I_C ≈ 0.1–0.3 mA`** — or use a low-noise **JFET** (`J201` / `LSK170`)!
3. **Bypass-Cap & Coupling-Cap Bandwidth Check:**
   Remember all three low-frequency corners add up:
   - Input: `f_in = 1 / (2π · (R_s + Z_in) · C_in)`
   - Emitter bypass: `f_ce ≈ 1 / (2π · (R_E1 + r_e || R_E2) · C_E)` (needs a
     bigger cap like `47–220 µF` because it faces low emitter impedance!)
   - Output: `f_out = 1 / (2π · (Z_out + R_load) · C_out)`

---

## What If I Change a Part? (5 Concrete Everyday Scenarios & What You Actually Hear!)

Nothing builds real electronics intuition faster than imagining yourself holding a soldering iron, swapping ONE part on our Split-`R_E` preamp, plugging in headphones, and listening to what happens.

### Scenario 1: The Healthy Sweet Spot (Baseline Design)
* **Parts:** `R1 = 82 kΩ`, `R2 = 18 kΩ`, `R_C = 4.7 kΩ`, `R_E1 = 220 Ω`, `R_E2 = 820 Ω`, `C_E = 100 µF`, `220 Ω + 220 µF` rail filter.
* **What You Hear:** Dead silence between notes. When you strum your guitar or speak into the mic, the sound jumps out **`~18×` (`+25 dB`) louder**, crystal-clear (`< 0.1% THD`), with deep full bass all the way down to `20 Hz` and sparkling treble. Every transistor from a bag of 100 behaves almost identically.

### Scenario 2: Beginner Mistake — Removing `R_E1` (Full Bypass: `C_E` Across ALL `1.04 kΩ`)
* **What Happened:** You thought *"Hey, why waste gain on `R_E1`? I'll put `C_E` right across the whole emitter resistor for `200×` gain!"*
* **What You Actually Hear:** **Ear-splitting volume + thick, raspy, splattery asymmetric fuzz (`~11.7%` THD!)** even on gentle fingerpicking. Also, the volume jumps unpredictably if the transistor warms up under your fingertip, and treble drops because `Z_in` collapsed down to `~3–4 kΩ`!
* **Exact 1-Step Fix:** Split the emitter resistor into **`R_E1 = 220 Ω` (unbypassed)** on top + **`R_E2 = 820 Ω` (bypassed by `C_E = 100 µF`)** underneath. Gain locks cleanly to `18×`, and distortion plummets `> 130×`!

### Scenario 3: Beginner Mistake — Using a Tiny `C_E = 1 µF` Instead of `100 µF`
* **What Happened:** You didn't have a `100 µF` electrolytic cap on your desk, so you grabbed a `1 µF` cap thinking *"Close enough, `1 µF` worked fine for `C_in`!"*
* **Why It Fails (Baby-Step Math):** `C_E` pushes against `R_E1 + r_e ≈ 239 Ω` (in parallel with `R_E2 = 820 Ω` → `~185 Ω`). Let's compute the bass cutoff:
  ```text
  With C_E = 1 uF:    f_ce = 1 / (2 x 3.1416 x 185 x 0.000001) = 860 Hz!!
  With C_E = 100 uF:  f_ce = 1 / (2 x 3.1416 x 185 x 0.000100) = 8.6 Hz!  (Full sub-bass!)
  ```
* **What You Actually Hear:** **Thin, nasal, tinny AM-radio / megaphone sound!** Every note above `1 kHz` gets the full `18×` boost, while all guitar warmth and bass guitar notes below `800 Hz` drop down to only `4×` gain (`−13 dB` thinner!).
* **Exact 1-Step Fix:** Swap `C_E` to **`100 µF` (or `220 µF`)**. Instant deep, warm low end!

### Scenario 4: Beginner Mistake — Putting Polarized Electrolytic Caps (`C_in`, `C_E`, `C_out`) Backwards!
* **What Happened:** Large capacitors (`10 µF`, `100 µF`, `220 µF`) are usually cylindrical **electrolytic capacitors** with a white stripe marking the **negative (`−`) leg**. If you install `C_out` with its `−` leg touching the `+5.6 V` Collector and its `+` leg touching the `0 V` output jack, the oxide insulator inside starts leaking DC current!
* **What You Actually Hear:** **Loud crackling/frying bacon static, drifting volume, muffled distortion, and a loud "POP!" when you plug in a cable** (or eventually a ruined, bulging capacitor!).
* **Exact 1-Step Fix:** Always point the **`+` leg toward the HIGHER DC voltage**! Check our Freeze-Frame table:
  * **`C_in`:** `+` leg to **Base (`+2.09 V`)**, `−` leg to **Input Jack (`0 V`)**.
  * **`C_E`:** `+` leg to **`e2_byp` (`+1.12 V`)**, `−` leg to **Ground (`0 V`)**.
  * **`C_out`:** `+` leg to **Collector (`+5.58 V`)**, `−` leg to **Output Jack (`0 V`)**.
  * **`C_DEC` (rail filter):** `+` leg to **`+11.7 V` rail**, `−` leg to **Ground (`0 V`)**.

### Scenario 5: Beginner Mistake — Skipping the `220 Ω + 220 µF` Rail Filter on a Cheap Wall Adapter
* **What Happened:** You wired `+12 V` from a wall adapter straight to `R1` and `R_C` to save 15 cents and 30 seconds.
* **What You Actually Hear:** A steady, maddening **`120 Hz` low-pitched hum ("mmmmmmm")** sitting right behind every quiet musical pause — because `~90%` of the adapter's `120 Hz` ripple leaks straight across `R_C` onto the output jack!
* **Exact 1-Step Fix:** Insert ONE **`220 Ω` resistor** in series with `+12 V` and ONE **`220 µF` capacitor** to ground right at the preamp's local supply node. You lose only `0.3 V` of DC headroom, while `120 Hz` hum drops by **`31 dB` (`36×` quieter — dead silent!)**.

---

## 6. Guided Exercises in the Interactive Preamp Lab

Open [transistor-preamp-lab.html](../../interactive/transistor-preamp-lab.html)
and explore all five guided stories:

1. **The `β`-Spread Bias Trap (`Story 1`):** Switch to **Naive 1-Resistor
   Bias** and slide `β` from `120` to `380`. Watch the Q-point race straight
   down the DC load line into hard saturation (`V_C ≈ 0.2 V`)! Now click
   **Voltage-Divider + Split-`R_E`** and sweep `β` across the exact same range —
   the Q-point barely moves!
2. **Full Bypass vs. Split-`R_E` Sweet Spot (`Story 2`):** Set `R_E1 = 0 Ω`
   (full bypass) with `15 mVpk` input and watch the wave distort asymmetrically
   (`> 10%` THD!). Slide `R_E1` up to `220 Ω` and watch THD collapse below
   `0.2%` while gain locks cleanly at `~18×`!
3. **Guitar Pickup Loading (`Story 3`):** Flip to Tab 2 (**Impedance, Buffers &
   Noise**) with `R_source = 10 kΩ` (guitar pickup). Compare a standard BJT CE
   input (`Z_in ≈ 12 kΩ`, losing nearly half the pickup voltage!) against a
   **`1 MΩ` JFET Front-End** (`99%` signal transfer!).
4. **Heavy Load Collapse (`Story 4`):** Drop next-stage load `R_load` to
   `1 kΩ`. Watch an unbuffered CE stage (`Z_out = 4.7 kΩ`) lose `> 80%` of its
   gain — then enable the **Emitter-Follower Output Buffer (`Z_out ≈ 50 Ω`)**
   and watch full gain snap right back!
5. **Killing `120 Hz` Power-Rail Hum (`Story 5`):** Inject `200 mVpp` of
   `120 Hz` rail hum and toggle the **`220 Ω + 220 µF` RC rail decoupler** ON —
   watching output hum plunge by `> 30 dB`!

---

## 7. Run All Four Preamp Circuits in SPICE & C#

Every netlist below runs in **pure standard SPICE** (core `SpiceSharp-Parser`)
and is automatically verified in the repository test suite.

### A. Naive 1-Resistor Bias Trap vs. Voltage-Divider + `R_E` Across `β = 100..400` (`.STEP` + `.OP`)

Runs two `+12 V` preamps side-by-side while sweeping transistor current gain
`BF` from `100` to `400`:

```spice
Beta-Spread Bias Test: Naive 1-Resistor vs Voltage-Divider + RE
.PARAM beta=170
VCC vcc 0 12

* --- Stage 1: Naive single base resistor (tuned for ~6 V at beta=170) ---
RB_BAD vcc b_bad 1.5MEG
RC_BAD vcc c_bad 4.7k
Q_BAD c_bad b_bad 0 QN_SWEEP

* --- Stage 2: Stiff voltage divider (82k / 18k) + 1.04k emitter resistor ---
R1 vcc b_good 82k
R2 b_good 0 18k
RC_GOOD vcc c_good 4.7k
RE_GOOD e_good 0 1.04k
Q_GOOD c_good b_good e_good QN_SWEEP

.MODEL QN_SWEEP NPN(IS=6.734f BF={beta} VAF=74)
.STEP PARAM beta LIST 100 200 400
.OP
.SAVE V(c_bad) V(c_good)
.MEAS OP vc_naive AVG V(c_bad)
.MEAS OP vc_div   AVG V(c_good)
.END
```

Check the `.STEP` table: as `BF` rises from `100` to `400`, the naive stage's
collector voltage `vc_naive` plummets from **`8.09 V`** straight into hard
saturation at **`0.20 V`** (dead amp!), whereas the voltage-divider stage
`vc_div` holds rock-steady between **`6.11 V` and `5.51 V`**!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Netlist A) (click to expand)</strong></summary>

Never feel intimidated by SPICE syntax — every line is just telling the computer which two wires a part connects to:

| SPICE Line(s) | Plain-English Translation |
| --- | --- |
| `Beta-Spread Bias Test...` | **Title line.** SPICE always treats line 1 as the circuit's name (never put a real component on line 1!). |
| `.PARAM beta=170` | Creates a reusable knob/variable named `beta` starting at `170`, so `.STEP` can twist it later. |
| `VCC vcc 0 12` | Connects a `+12 V` DC battery between wire `vcc` (`+`) and Ground `0` (`−`). |
| `RB_BAD vcc b_bad 1.5MEG` | The naive single bias resistor (`1.5 MΩ` — notice **`MEG`**, NOT `M`!) from `+12 V` to the bad stage's Base (`b_bad`). |
| `RC_BAD vcc c_bad 4.7k` | `4.7 kΩ` Collector load resistor from `+12 V` down to Collector wire `c_bad`. |
| `Q_BAD c_bad b_bad 0 QN_SWEEP` | An NPN transistor (`Q`) whose pins are ALWAYS listed in order **`Collector Base Emitter`** → here Collector=`c_bad`, Base=`b_bad`, Emitter=`0` (Ground), using model `QN_SWEEP`. |
| `R1 vcc b_good 82k` & `R2 b_good 0 18k` | The stiff two-resistor voltage divider holding wire `b_good` steady near `+2.1 V`. |
| `RC_GOOD vcc c_good 4.7k` & `RE_GOOD e_good 0 1.04k` | Collector load (`4.7 kΩ`) on top and our cruise-control Emitter resistor (`1.04 kΩ`) underneath to Ground `0`. |
| `Q_GOOD c_good b_good e_good QN_SWEEP` | Identical transistor using the exact same `QN_SWEEP` model, except its Emitter sits on `e_good` instead of `0`. |
| `.MODEL QN_SWEEP NPN(IS=6.734f BF={beta} VAF=74)` | Defines the transistor's silicon recipe: `IS=6.734f` = tiny diode saturation current (`6.734 × 10⁻¹⁵ A`), `BF={beta}` = current gain plugged in from our `.PARAM`, `VAF=74` = real-world Early voltage (`74 V`, accounting for slight slope in collector current). |
| `.STEP PARAM beta LIST 100 200 400` | Tells SPICE: *"Run the whole simulation THREE separate times — first with `beta=100`, then `200`, then `400`!"* |
| `.OP` | **Operating Point** — a virtual DC multimeter measuring every resting wire voltage when no audio is playing. |
| `.SAVE V(c_bad) V(c_good)` | Tells SPICE we care most about saving the Collector voltages of the bad vs. good preamp. |
| `.MEAS OP vc_naive AVG V(c_bad)` & `vc_div` | Automatically prints neat numbers named `vc_naive` and `vc_div` for each `beta` run so we can compare side by side. |
| `.END` | Signals *"End of circuit file — start simulating!"* |

</details>

### B. Full Bypass (`0 Ω`) vs. Split-`R_E` (`220 Ω`) vs. Unbypassed (`1.04 kΩ`) — Gain & `.FOUR` THD

Drives three identically biased `+12 V` CE preamps with the same `15 mVpk`
(`1 kHz`) audio sine wave into `47 kΩ` loads and measures both output amplitude
and exact harmonic distortion (`.FOUR`):

```spice
Preamp Emitter Degeneration: Full Bypass vs Split-RE vs Unbypassed
VCC vcc 0 12
VIN in 0 SIN(0 15m 1k)

* --- 1. Full Bypass (RE1 = 0, entire 1.04k bypassed by 100 uF -> huge gain, high THD!) ---
CIN1 in b1 10u
R1A vcc b1 82k
R1B b1 0 18k
RC1 vcc c1 4.7k
Q1 c1 b1 e1 QN3904
RE1_FULL e1 0 1.04k
CE1 e1 0 100u
COUT1 c1 out_full 10u
RL1 out_full 0 47k

* --- 2. Split RE (220 Ohm unbypassed + 820 Ohm bypassed -> ~17x clean gain!) ---
CIN2 in b2 10u
R2A vcc b2 82k
R2B b2 0 18k
RC2 vcc c2 4.7k
Q2 c2 b2 e2 QN3904
RE2_AC e2 e2_byp 220
RE2_DC e2_byp 0 820
CE2 e2_byp 0 100u
COUT2 c2 out_split 10u
RL2 out_split 0 47k

* --- 3. Fully Unbypassed (1.04k AC+DC -> ~4x ultra-clean gain!) ---
CIN3 in b3 10u
R3A vcc b3 82k
R3B b3 0 18k
RC3 vcc c3 4.7k
Q3 c3 b3 e3 QN3904
RE3 e3 0 1.04k
COUT3 c3 out_unbyp 10u
RL3 out_unbyp 0 47k

.MODEL QN3904 NPN(IS=6.734f BF=250 VAF=74 RB=10 RE=0.5 CJE=3.6p CJC=4.4p TF=0.3n)
.TRAN 10u 25m 0 10u
.FOUR 1k V(out_full) V(out_split) V(out_unbyp)
.MEAS TRAN pp_full  PP V(out_full)  FROM=20m TO=25m
.MEAS TRAN pp_split PP V(out_split) FROM=20m TO=25m
.MEAS TRAN pp_unbyp PP V(out_unbyp) FROM=20m TO=25m
.END
```

Look at the simulated numbers at `15 mVpk` (`30 mVpp`) input:
- **Full Bypass (`out_full`):** Swings **`~5.90 Vpp`** (`~197×`), **but THD
  explodes to `~11.7%`** due to exponential `r_e` curvature!
- **Split-`R_E` (`out_split`):** Clean **`~0.53 Vpp`** (`~17.6×`) with THD
  slashed **`> 130×` down to `~0.09%`**!
- **Unbypassed (`out_unbyp`):** Modest **`~0.12 Vpp`** (`~4.0×`) with razor-clean
  THD down to **`~0.004%`**!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Netlist B) (click to expand)</strong></summary>

| SPICE Line(s) | Plain-English Translation |
| --- | --- |
| `VCC vcc 0 12` | Shared `+12 V` DC power supply feeding all three test preamps at once. |
| `VIN in 0 SIN(0 15m 1k)` | Shared audio signal generator on wire `in`: a pure sine wave with **`0 V` DC offset**, **`15 mV` peak** (`30 mV` peak-to-peak), oscillating at **`1 kHz`** (`1,000` cycles per second). |
| `CIN1 in b1 10u` | Input coupling cap (`10 µF`) letting the `1 kHz` guitar note enter Base `b1` while blocking `b1`'s `+2.09 V` DC from flowing back into `VIN`. |
| `R1A vcc b1 82k`, `R1B b1 0 18k`, `RC1 vcc c1 4.7k`, `Q1 c1 b1 e1 QN3904` | Stage 1 (Full Bypass): identical bias divider, `4.7 kΩ` collector load, and `2N3904` transistor. |
| `RE1_FULL e1 0 1.04k` & `CE1 e1 0 100u` | Stage 1 puts `100 µF` directly across the **entire** `1.04 kΩ` emitter resistor — shorting `e1` straight to AC ground for max gain (`~197×`), but zero shock absorption! |
| `COUT1 c1 out_full 10u` & `RL1 out_full 0 47k` | Output coupling cap stripping off `+5.6 V` DC so clean AC reaches the `47 kΩ` next-stage load resistor. |
| `RE2_AC e2 e2_byp 220`, `RE2_DC e2_byp 0 820`, `CE2 e2_byp 0 100u` | **Stage 2 (The Split-`R_E` Hero!):** Notice how the `1.04 kΩ` resistor is split into `220 Ω` on top (between `e2` and `e2_byp`) and `820 Ω` on bottom (between `e2_byp` and Ground `0`). Because `CE2` only connects from `e2_byp` to Ground, **`220 Ω` stays active for audio**, slashing THD by `> 130×`! |
| `RE3 e3 0 1.04k` *(no `CE3`!)* | **Stage 3 (Fully Unbypassed):** No bypass capacitor at all — all `1,040 Ω` stays active for audio (`~4×` ultra-clean gain). |
| `.MODEL QN3904 NPN(... BF=250 ... RB=10 RE=0.5 CJE=3.6p CJC=4.4p TF=0.3n)` | Realistic `2N3904` model! `BF=250` = typical mid-range beta; `RB=10` & `RE=0.5` = tiny internal wire resistances inside the silicon chip; `CJE`/`CJC`/`TF` = tiny picofarad junction capacitances & transit time (`0.3 ns`) that determine ultra-high-frequency behavior. |
| `.TRAN 10u 25m 0 10u` | **Virtual Oscilloscope!** Simulates `25 ms` (25 full cycles of `1 kHz`), printing points every `10 µs`, starting save at `0`, with a strict **`10 µs` max timestep** (4th number) so sine waves stay mathematically razor-smooth for accurate `.FOUR` THD! |
| `.FOUR 1k V(out_full) V(out_split) V(out_unbyp)` | **Virtual Distortion Analyzer!** Inspects the last `1 kHz` cycle of all three outputs and breaks each wave into fundamental (`1 kHz`) + harmonics (`2 kHz`, `3 kHz`, `4 kHz`...) to compute exact **THD %**. |
| `.MEAS TRAN pp_full PP V(out_full) FROM=20m TO=25m` *(etc.)* | Measures exact **Peak-to-Peak (`PP`)** height of each output during the final `5 ms` (once startup transients have completely settled). |

</details>

### C. High-`Z` Pickup Loading (`10 kΩ` Source) & Emitter-Follower Output Buffer Into `1 kΩ` Load (`.AC`)

Demonstrates BOTH sides of preamp impedance matching in one `.AC` sweep:
1. **Input side (`10 kΩ` guitar pickup):** A `1 MΩ` JFET source follower keeps
   **`99.0%`** of the pickup signal (`g_in`), whereas a low-`Z` BJT divider
   drops it to **`58.4%`** (`b_in`)!
2. **Output side (`1 kΩ` heavy load):** A bare `4.7 kΩ` CE stage (`out_raw`)
   collapses to **`3.43×`** under a `1 kΩ` load, whereas adding a 2nd-stage
   Emitter-Follower buffer (`out_buf`) restores **`18.59×`** (**`5.4×` /
   `+14.7 dB` higher output!**)!

```spice
Preamp Impedance Matching: 1 MOhm JFET Input & Emitter-Follower Output Buffer
VCC vcc 0 12

* --- Part 1: 10 kOhm guitar pickup driving BJT divider (14.8k) vs 1 MOhm JFET gate ---
VPICKUP p_raw 0 DC 0 AC 1
RPICK1 p_raw p_bjt 10k
CIN_BJT p_bjt b_in 10u
R1_IN vcc b_in 82k
R2_IN b_in 0 18k
Q_IN vcc b_in e_in QN3904
RE_IN e_in 0 1k

RPICK2 p_raw p_jfet 10k
CIN_J p_jfet g_in 10u
RG_J g_in 0 1MEG
J_IN vcc g_in s_in J2N5457
RS_J s_in 0 2.2k

* --- Part 2: Split-RE CE Preamp into heavy 1 kOhm load (Unbuffered vs Buffered!) ---
VIN2 a_in 0 DC 0 AC 1
CIN_A a_in b_a 10u
RA1 vcc b_a 82k
RA2 b_a 0 18k
RCA vcc c_a 4.7k
QA c_a b_a e_a QN3904
REA1 e_a e_ab 220
REA2 e_ab 0 820
CEA e_ab 0 100u
COUT_RAW c_a out_raw 100u
RL_RAW out_raw 0 1k

CIN_B a_in b_b 10u
RB1 vcc b_b 82k
RB2 b_b 0 18k
RCB vcc c_b 4.7k
QB c_b b_b e_b QN3904
REB1 e_b e_bb 220
REB2 e_bb 0 820
CEB e_bb 0 100u
* Stage 2: Direct-coupled Emitter Follower buffer drops Z_out from 4.7 kOhm to ~50 Ohm!
QBUF vcc c_b e_buf QN3904
RBUF e_buf 0 1k
COUT_BUF e_buf out_buf 100u
RL_BUF out_buf 0 1k

.MODEL QN3904 NPN(IS=6.734f BF=250 VAF=74)
.MODEL J2N5457 NJF(VTO=-1.8 BETA=1.3m LAMBDA=2m)
.AC DEC 20 20 50k
.MEAS AC pickup_bjt  FIND VM(b_in)    AT=1k
.MEAS AC pickup_jfet FIND VM(g_in)    AT=1k
.MEAS AC gain_raw_1k FIND VM(out_raw) AT=1k
.MEAS AC gain_buf_1k FIND VM(out_buf) AT=1k
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Netlist C) (click to expand)</strong></summary>

| SPICE Line(s) | Plain-English Translation |
| --- | --- |
| `VPICKUP p_raw 0 DC 0 AC 1` | A test guitar pickup source with **`1.000 V` AC** test signal (using `AC 1` makes reading percentages effortless: `0.990 V` = `99.0%`!). |
| `RPICK1 p_raw p_bjt 10k` & `RPICK2 p_raw p_jfet 10k` | Two identical `10 kΩ` resistors simulating the internal winding resistance of a passive electric guitar pickup — feeding our two competing input stages side-by-side! |
| `CIN_BJT`, `R1_IN`, `R2_IN`, `Q_IN`, `RE_IN` | **Competitor 1 (BJT Input):** Standard `82k / 18k` divider (`14.8 kΩ`) feeding a `2N3904` wired as an emitter follower. Because `14.8 kΩ` fights `10 kΩ`, wire `b_in` only receives `14.8 / (10 + 14.8) ≈ 58.4%` of the pickup signal! |
| `CIN_J p_jfet g_in 10u`, `RG_J g_in 0 1MEG` | **Competitor 2 (`1 MΩ` JFET Input):** Coupling cap into the JFET Gate (`g_in`), which only needs ONE giant `1 MΩ` (`1MEG`) leak resistor to Ground because a JFET Gate draws zero DC current! |
| `J_IN vcc g_in s_in J2N5457` & `RS_J s_in 0 2.2k` | An N-channel JFET (`J`) whose pins are ALWAYS listed **`Drain Gate Source`** → Drain=`vcc` (`+12 V`), Gate=`g_in`, Source=`s_in` with a `2.2 kΩ` source resistor to Ground. Wire `g_in` keeps **`99.0%`** (`1000k / 1010k`) of the guitar pickup! |
| `VIN2 a_in 0 DC 0 AC 1` | A fresh `1 V` AC input testing Part 2 (output buffering into a heavy `1 kΩ` load). |
| `CIN_A ... QA ... COUT_RAW c_a out_raw 100u`, `RL_RAW out_raw 0 1k` | **Unbuffered Stage:** Standard Split-`R_E` preamp trying to drive a heavy `1 kΩ` load (`RL_RAW`) directly through `COUT_RAW` (`100 µF` so bass stays flat into `1 kΩ`). Because `4.7 kΩ \|\| 1 kΩ = 825 Ω`, gain collapses to `825 / 239 ≈ 3.43×`! |
| `CIN_B ... QB ...` | Identical Split-`R_E` preamp stage (`QB`) feeding the exact same signal to its Collector `c_b`. |
| `QBUF vcc c_b e_buf QN3904` & `RBUF e_buf 0 1k` | **The Emitter-Follower Output Buffer (`QBUF`)!** Notice there is NO capacitor needed between `c_b` (`+5.6 V` DC) and `QBUF`'s Base — it is **direct-coupled**! `QBUF`'s Collector goes straight to `+12 V`, its Emitter (`e_buf`) sits at `5.6 − 0.67 ≈ +4.9 V` above `RBUF = 1 kΩ`, and its output impedance drops from `4.7 kΩ` down to `~50 Ω`! |
| `COUT_BUF e_buf out_buf 100u` & `RL_BUF out_buf 0 1k` | Strips `+4.9 V` DC off the buffer's Emitter and drives the heavy `1 kΩ` load at full **`18.59×`** gain (`5.4×` louder than unbuffered!). |
| `.MODEL J2N5457 NJF(VTO=-1.8 BETA=1.3m LAMBDA=2m)` | Realistic `2N5457` N-channel JFET (`NJF`): `VTO=-1.8` = Gate pinch-off voltage (`−1.8 V` shuts the channel completely off), `BETA=1.3m` = transconductance scale factor (`I_DSS = BETA × VTO² = 1.3 m × 3.24 ≈ 4.2 mA`), `LAMBDA=2m` = slight channel-length output slope. |
| `.AC DEC 20 20 50k` | **Virtual Frequency Sweeper!** Sweeps from `20 Hz` to `50 kHz` using `20` data points per decade (`×10` step). |
| `.MEAS AC ... FIND VM(...) AT=1k` | Reads the exact AC Voltage Magnitude (`VM`) at `1,000 Hz` for all four test wires! |

</details>

### D. Power-Rail Hum Rejection (PSRR): Direct Dirty `+12 V` Rail vs. `220 Ω + 220 µF` RC Decoupler

Injects `200 mVpk` (`400 mVpp`) of `120 Hz` power-supply ripple onto `vcc_dirty`
with the audio input grounded, comparing output hum directly from the dirty
rail (`hum_direct`) against the same preamp fed through a simple `220 Ω +
220 µF` RC rail filter (`hum_filt`):

```spice
Preamp Power-Rail Hum Rejection: Direct Dirty Rail vs 220 Ohm + 220 uF RC Filter
* Dirty +12 V power rail carrying 200 mVpk (400 mVpp) of 120 Hz rectifier ripple!
VCC_DIRTY vcc_d 0 DC 12 AC 0.2

* --- Preamp 1: Powered straight from dirty rail (no RC decoupler!) ---
R1D vcc_d bd 82k
R2D bd 0 18k
CIN_D 0 bd 10u
RCD vcc_d cd 4.7k
QD cd bd ed QN3904
RED1 ed edb 220
RED2 edb 0 820
CED edb 0 100u
COUTD cd hum_direct 10u
RLD hum_direct 0 47k

* --- Preamp 2: Powered via 220 Ohm + 220 uF RC decoupler (f_c = 3.3 Hz!) ---
RDEC vcc_d vcc_f 220
CDEC vcc_f 0 220u
R1F vcc_f bf 82k
R2F bf 0 18k
CIN_F 0 bf 10u
RCF vcc_f cf 4.7k
QF cf bf ef QN3904
REF1 ef efb 220
REF2 efb 0 820
CEF efb 0 100u
COUTF cf hum_filt 10u
RLF hum_filt 0 47k

.MODEL QN3904 NPN(IS=6.734f BF=250 VAF=74)
.AC DEC 20 20 2k
.MEAS AC hum_unfiltered FIND VM(hum_direct) AT=120
.MEAS AC hum_filtered   FIND VM(hum_filt)   AT=120
.END
```

Notice the result at `120 Hz`: powering directly from the dirty rail leaks
**`~180 mV`** of `120 Hz` hum straight into the preamp output (nearly 1:1
feedthrough!), while a single **`220 Ω + 220 µF`** RC filter knocks it down to
**`~5.0 mV`** — **`31.2 dB` (`36×`) quieter**!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Netlist D) (click to expand)</strong></summary>

| SPICE Line(s) | Plain-English Translation |
| --- | --- |
| `VCC_DIRTY vcc_d 0 DC 12 AC 0.2` | Clever SPICE trick! Our power supply has BOTH **`DC 12`** (`+12 V` steady battery) AND **`AC 0.2`** (`200 mV` peak of nasty AC power-rail hum riding right on top of the `+12 V` rail!). |
| `CIN_D 0 bd 10u` & `CIN_F 0 bf 10u` | Connects both preamps' audio inputs directly to **Ground (`0`)**! Why? Because we want *zero music playing* so 100% of whatever shows up at the output is pure power-supply hum! |
| `R1D ... QD ... COUTD cd hum_direct 10u`, `RLD hum_direct 0 47k` | **Preamp 1 (Unfiltered):** Powered straight from the dirty rail `vcc_d`. Nearly all `200 mV` of `120 Hz` ripple passes right through `RCD` (`4.7 kΩ`) and `COUTD` onto wire `hum_direct` (`~180 mV` of buzz!). |
| `RDEC vcc_d vcc_f 220` & `CDEC vcc_f 0 220u` | **The `$0.15` Quiet Settling Tank!** `RDEC` (`220 Ω`) resists sudden `120 Hz` jiggles from `vcc_d`, while `CDEC` (`220 µF`) shunts them straight down to Ground `0` (`X_C` at `120 Hz` = `1 / (2π × 120 × 220µ) = 6.03 Ω`!). Divider math: `6.03 / (220 + 6.03) = 0.0267` → crushes hum by **`37×`** (`~31 dB`)! |
| `R1F ... QF ... COUTF cf hum_filt 10u`, `RLF hum_filt 0 47k` | **Preamp 2 (Filtered):** Identical preamp, except every power wire connects to the clean filtered rail `vcc_f` instead of `vcc_d` → output hum plunges from `~180 mV` down to **`~5.0 mV`**! |
| `.AC DEC 20 20 2k` | Sweeps AC hum frequencies from `20 Hz` to `2 kHz` (covering `50 Hz`, `60 Hz`, `100 Hz`, and `120 Hz` wall-adapter ripple). |
| `.MEAS AC hum_unfiltered FIND VM(hum_direct) AT=120` *(and `hum_filt`)* | Measures exact `120 Hz` output hum voltage in volts for both preamps so you can prove the `36×` improvement mathematically! |

</details>

### C# Quickstart: Prove Voltage-Divider `β`-Stability in 20 Lines

```csharp
using System;
using SpiceSharpParser;

const string netlist = """
    Beta Stability Check
    .PARAM beta=170
    VCC vcc 0 12
    RB_BAD vcc b_bad 1.5MEG
    RC_BAD vcc c_bad 4.7k
    Q_BAD c_bad b_bad 0 QN
    R1 vcc b_good 82k
    R2 b_good 0 18k
    RC_GOOD vcc c_good 4.7k
    RE_GOOD e_good 0 1.04k
    Q_GOOD c_good b_good e_good QN
    .MODEL QN NPN(IS=6.734f BF={beta} VAF=74)
    .STEP PARAM beta LIST 100 200 400
    .OP
    .SAVE V(c_bad) V(c_good)
    .MEAS OP vc_naive AVG V(c_bad)
    .MEAS OP vc_div   AVG V(c_good)
    .END
    """;

var result = SpiceCompiler.CompileText(netlist);
foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

var naive = result.Model.Measurements["vc_naive"];
var div = result.Model.Measurements["vc_div"];
for (int i = 0; i < naive.Count; i++)
    Console.WriteLine($"Run {i + 1}: Naive Vc = {naive[i].Value:F2} V | Divider+RE Vc = {div[i].Value:F2} V");
```

*What those 4 lines of C# below the netlist actually do:*
1. `SpiceCompiler.CompileText(netlist)` reads the plain-text circuit and builds a runnable simulation model (including all three `.STEP` runs for `beta = 100, 200, 400`).
2. `foreach (var sim in result.Model.Simulations) sim.Execute(...)` runs every DC operating-point check automatically in milliseconds.
3. `result.Model.Measurements["vc_naive"]` and `["vc_div"]` grab the exact collector voltages recorded by `.MEAS`, and the `for` loop prints all three side-by-side (`8.09 V → 0.20 V` crash vs. rock-steady `6.11 V → 5.51 V`!).

---

## 8. Wait, I'm Still Confused! (Honest Beginner Questions — Zero Judgment!)

Still squinting at one or two pieces? That is **completely normal** — every engineer who ever lived got stuck on these exact same questions! Let's clear them up right now at the kitchen table:

- **Q1: Wait — how can steady `+5.6 V` DC and wiggling `±0.27 V` AC audio live on the EXACT SAME copper wire at the exact same time?!**
  Great question! Think of a surfer riding ocean waves at **high tide**:
  * The ocean depth underneath the surfer is **`5.6 feet`** (that's the **DC bias voltage** — steady, unchanging!).
  * A small wave lifts the surfer up to `5.87 feet`, then drops them down to `5.33 feet`, over and over (that's the **AC audio signal** riding right on top of the tide!).
  * There aren't "two different kinds of electricity" colliding in the wire — there is just **one single voltage** moving gently between `+5.33 V` and `+5.87 V`! When that voltage reaches `C_out`, the capacitor simply subtracts the `5.6 V` tide so the next box sees clean `−0.27 V` to `+0.27 V` ripples around `0 V`.

- **Q2: If my preamp runs on a `+12 V` supply, why can't it output a full `12 V` peak-to-peak clean wave?**
  Look at our Freeze-Frame voltages! Three things borrow a slice of the `12 V` ceiling-to-floor space:
  1. The emitter resistor `R_E` sits at **`+1.42 V`** above ground (needed for rock-solid DC stability).
  2. The transistor needs at least `~0.3 V` between Collector and Emitter (`V_CE(sat)`) before it slams into saturation — so the Collector can never dip below `~1.7 V`!
  3. Because `C_E` freezes `e_byp` at `+1.12 V`, our Collector resting at `+5.58 V` can swing down by roughly `~3.8 V` before hitting saturation (and up toward `+12 V`), giving about **`7–8 Vpp`** of clean unclipped maximum headroom — which is still **more than enough** to drive any power amp on Earth (`1–2 Vpk`)!

- **Q3: Where on Earth does the magic number `r_e = 25.8 mV / I_E` come from?**
  Inside every silicon transistor or diode, electrons are constantly jiggling with room-temperature heat energy. Physicists measure that thermal jiggle as the **thermal voltage `V_T = kT / q`**, which at room temperature (`27 °C` / `80 °F`) always equals **`25.85 mV`** (often rounded to `25 mV` or `26 mV`). Because diode current grows exponentially every `25.8 mV` of base-emitter voltage, the steepness of that curve right at your idle current `I_E` looks just like a tiny internal resistor of size `25.8 mV / I_E`. Double your idle current (`1.38 mA → 2.76 mA`), and `r_e` cuts cleanly in half (`18.6 Ω → 9.3 Ω`)!

- **Q4: What does a JFET's negative `VTO = −1.8 V` actually mean in plain English?**
  Think of a garden hose carrying water:
  * A **BJT (`2N3904`)** is like a **normally CLOSED tap** — you have to push its Base **positive** (`+0.67 V`) to turn water ON.
  * An **N-channel JFET (`2N5457` / `J201`)** is like a **normally OPEN rubber garden hose!** With `0 V` on the Gate, water already flows wide open (`I_DSS ≈ 4.2 mA`). To *squeeze* the hose narrower, you make the Gate **negative relative to the Source** (`V_GS < 0`). Once `V_GS` reaches `−1.8 V` (`VTO`, the **pinch-off voltage**), the hose is pinched completely shut (`0 mA`)!
  * Clever self-bias trick: by tying the Gate to `0 V` through `1 MΩ` (`RG_J`) and putting a `2.2 kΩ` resistor under the Source (`RS_J`), current flowing through `RS_J` lifts the Source up to `~+1.1 V` — which automatically makes the Gate **`1.1 V` LOWER than the Source (`V_GS = −1.1 V`)** without needing a negative battery!

- **Q5: Why is the output of a Common-Emitter preamp upside down (`180°` inverted)?**
  When the input voltage rises, more collector current `I_C` flows through
  `R_C`, increasing the voltage drop `I_C · R_C` — which pulls the collector
  node `V_C = V_CC − I_C · R_C` *down*! For audio listening, inverting a whole
  mono signal is inaudible (as long as both stereo left and right channels have
  the same polarity, or a 2nd CE stage flips it back!).

- **Q6: Why does my breadboard preamp oscillate or pick up AM radio?**
  A `2N3904` still has gain past **`100 MHz`**! Long breadboard wires act like
  antennas and parasitic inductors. Always place a **`1 kΩ – 4.7 kΩ` base
  stopper resistor** + **`100–470 pF` RF cap to ground** right at the input,
  keep ground returns short, and put a **`100 nF` ceramic cap** right across
  the preamp's local `V_CC` and `GND` pins!

- **Why does the Split-`R_E` bypass cap `C_E` need to be `100 µF`, while `C_in` is only `1–10 µF`?**
  Because `C_in` works against a high input resistance (`~10–15 kΩ`), so `1 µF`
  already passes down to `~11 Hz`. `C_E`, on the other hand, works against the
  tiny AC emitter resistance (`~220 Ω` or even `18 Ω` when fully bypassed!) —
  requiring **`47–220 µF`** to keep deep `20 Hz` bass flat!
- **Should I build a discrete transistor preamp or just use an op-amp (`NE5532` / `TL072`)?**
  For clean, ultra-low-distortion line/studio preamps, a dual op-amp (`NE5532`
  for mics/line, `TL072`/`OPA2134` for `1 MΩ` guitars) is actually **20+
  matched transistors in one tiny chip** with built-in global feedback! Learning
  discrete 1- and 2-transistor preamps teaches you *what is inside* every
  op-amp, lets you tailor harmonic color (JFET/BJT guitar pedals & vintage mic
  preamps), and makes ultra-low-noise discrete front-ends possible!
- **How do I connect my transistor preamp to a speaker power amp?**
  Put a **logarithmic (`Audio Taper`, `10 kΩ – 50 kΩ` `A`-taper) volume pot**
  after the preamp's output coupling cap `C_out`, ideally buffered by an
  Emitter Follower (`Z_out < 100 Ω`), and feed the wiper straight into the
  [Transistor Power Amp Stage](transistor-amp-speaker-power-junior-guide.md)!

---

## 9. 30-Second Sanity Check (Predict Before Peeking!)

Grab a scrap of paper (or just think in your head!) and predict what happens in these 6 quick kitchen-table puzzles **before** reading the answer right below each one!

1. **Puzzle 1 — Swap `R_E1` from `220 Ω` to `470 Ω` (and `R_E2` from `820 Ω` to `570 Ω` so the total is still `1,040 Ω`):**
   *Does the DC bias `V_C` move? Does the AC audio gain go UP or DOWN? Does distortion go UP or DOWN?*
   * **Check Your Prediction:**
     * **DC bias `V_C`:** Does **NOT** move at all! Because `470 + 570` is STILL `1,040 Ω`, idle current stays `1.37 mA` and `V_C` stays `~5.58 V`.
     * **AC gain:** Goes **DOWN** by roughly half! `4,273 / (470 + 18.6) = 8.7×` (down from `17.9×`).
     * **Distortion (THD):** Drops **EVEN LOWER** (even cleaner!), because `470 Ω` swamps out `18.6 Ω` even harder!

2. **Puzzle 2 — You have a brand-new naive 1-resistor preamp (`R_B = 1.5 MΩ`, `R_E = 0 Ω`), and your multimeter reads `V_C = 0.18 V` while silent. What's wrong?**
   * **Check Your Prediction:** Your transistor's `β` is too high (e.g., `β = 350–400`), slamming it straight into **hard saturation**! It's stuck fully ON against the floor and cannot wiggle downward at all. Fix it permanently by switching to **voltage-divider bias (`R1/R2`) + emitter resistor (`R_E`)**!

3. **Puzzle 3 — Your Split-`R_E` preamp sounds awesome on vocals and cymbals, but your bass guitar practically disappears! Which ONE capacitor is almost certainly too small?**
   * **Check Your Prediction:** Check **`C_E`** first! Remember `C_E` faces a tiny `~185 Ω` emitter impedance — accidentally putting a `1 µF` or `0.1 µF` cap there cuts off bass below `860 Hz`! Swapping `C_E` to **`100 µF`** brings thunderous `20 Hz` bass right back. (Also check `C_in` and `C_out`, though `1–10 µF` is already plenty for `10–47 kΩ` nodes!)

4. **Puzzle 4 — You plug a `10 kΩ` passive Stratocaster pickup into a `10 kΩ` BJT preamp input. Roughly what fraction of the pickup's voltage actually reaches the Base?**
   * **Check Your Prediction:** **Exactly HALF (`50%`, `−6 dB` lost!)** — because `10 kΩ / (10 kΩ + 10 kΩ) = 0.50`! Put a **`1 MΩ` JFET input stage** in front and `1000k / 1010k = 99%` sails straight through!

5. **Puzzle 5 — Your unbuffered Split-`R_E` preamp (`R_C = 4.7 kΩ`) has great `18×` gain on your bench into a `47 kΩ` oscilloscope, then suddenly loses `80%` of its volume when plugged into a `1 kΩ` mixer input. What 2-part stage fixes it without changing `Q1` at all?**
   * **Check Your Prediction:** Add a direct-coupled **Emitter-Follower Output Buffer (`QBUF` + `RBUF = 1 kΩ`)** right after `Q1`'s collector! It drops `Z_out` from `4.7 kΩ` down to `~50 Ω` and restores your full `18×` volume immediately!

6. **Puzzle 6 — You install the `220 Ω + 220 µF` RC power-rail decoupler feeding your `1.4 mA` preamp from a `+12.0 V` wall adapter. How many DC volts do you lose across the `220 Ω` resistor?**
   * **Check Your Prediction:** Just Ohm's law! `V = I × R = 0.0014 A × 220 Ω = 0.308 V` (barely **three-tenths of a volt** — your local rail sits at `+11.69 V`), while `120 Hz` hum gets crushed **`36×` (`−31 dB`) quieter**! The best 15-cent bargain in all of audio electronics!
