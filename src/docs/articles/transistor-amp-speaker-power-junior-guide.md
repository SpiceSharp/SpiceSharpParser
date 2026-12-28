# Junior Guide & Lab: Transistor Amps, Speakers & Powering Them Without Transformers

[Open Interactive Workbench](../interactive/transistor-amp-speaker-power-lab.html) · [← Previous: Transistor Preamps Lab](transistor-preamp-junior-guide.md) · [Next: Transistor vs. Tube Audio →](transistor-vs-tube-audio-junior-guide.md) · [BJT Device Guide](bjt.md) · [Compare: Power Tubes — Triodes, Pentodes & OPT](power-tubes-junior-guide.md) · [Tube Output & Power Transformers (Lab 19)](tube-output-power-transformer-junior-guide.md)

**If you just came from vacuum-tube amplifiers (like [Lab 3](tube-transformer-junior-guide.md)
and [Lab 19](tube-output-power-transformer-junior-guide.md)), you saw two
massive blocks of iron bolted to every chassis: a heavy Output Transformer
(`OPT`) to drive the `8 Ω` speaker and a heavy `50/60 Hz` Power Transformer
(`PT`) plugged into the wall.**

Open a modern transistor guitar amp, HiFi receiver, car stereo, or portable
Bluetooth speaker and **both giant iron blocks are often completely gone!**
How can a pair of tiny silicon transistors drive an `8 Ω` or `4 Ω` loudspeaker
directly — and how do you safely power them from a single `12 V` battery, a
`24 V` laptop brick, USB-C, or a split-rail supply without heavy iron?

> **Experiment live!** Open the offline
> [Transistor Amp & Power Workbench](../interactive/transistor-amp-speaker-power-lab.html)
> to switch between **Single-Supply Cap-Coupled**, **Split-Rail Direct OTL**,
> **Bridge-Tied Load (`BTL` — `4×` power!)**, and **Class B vs. Class AB**
> speaker stages — then flip to the **Power Supply & Thermal Sizer** to see why
> solid-state amps need `10,000 µF` filter caps, how isolated `SMPS` bricks
> replace `60 Hz` iron safely, and why transistors run hottest at **`40.5%`
> volume**, not full blast!

---

## If You're Still Confused, Start With These Six Sentences

1. **A speaker needs both voltage swing and current.** An `8 Ω` speaker at
   `10 W` needs `~9 V RMS` and `~1.1 A RMS` (about `12.6 V`/`1.6 A` peaks); a
   small-signal transistor cannot supply that directly.
2. **A transformerless output stage uses transistors as current buffers.**
   Single-supply capacitor-coupled, split-rail direct-coupled, and bridge-tied
   load (`BTL`) are three ways to connect the speaker without an output
   transformer.
3. **Class AB push-pull uses complementary `NPN/PNP` pairs.** One transistor
   pushes current on positive peaks, the other sinks current on negative peaks;
   bias networks turn both on slightly at the crossover to avoid the Class B
   notch.
4. **Heat is the main design constraint.** Class AB worst-case efficiency is
   about `40.5%` (much of the supply becomes heat), so heatsinking, emitter
   ballast resistors, thermal tracking (`Vbe multiplier`), and safe operating
   area are essential.
5. **Class D is an analog switching amplifier, not digital audio.** MOSFETs
   switch at hundreds of kHz, an LC filter reconstructs the audio, and
   efficiency can reach `90%`; layout, EMI, and output filtering still matter.
6. **A stable amp needs more than gain:** input/output coupling, feedback,
   Zobel network for inductive speakers, power-supply decoupling, speaker
   protection, and safe mains isolation are part of the design.

### What This Guide Is NOT

- **Not "Class D is digital."** The audio stays analog; the output transistors
  switch ON/OFF at high frequency, and an analog filter smooths the result.
- **Not "watts alone tell you loudness."** Speaker sensitivity, impedance,
  clipping behavior, and available current determine actual SPL.
- **Not "no output transformer means no heat."** Removing the transformer saves
  iron and weight, but transistor output stages still dissipate significant heat.
- **Not "4 Ω and 8 Ω speakers are interchangeable."** Lower impedance demands
  more current and can overheat or trip an amp not rated for it.
- **Not "a big capacitor is always the best supply."** Capacitors smooth
  ripple, but inrush current, rectifier stress, grounding, and SMPS isolation
  must be designed too.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Pull up a chair at the kitchen table and forget every intimidating engineering
textbook for five minutes. You do **not** need calculus, Greek letters, or a
degree to understand how a modern stereo, guitar combo, car radio, or Bluetooth
speaker blasts music out of a loudspeaker without heavy blocks of iron inside.

Let's start with the single simplest question: **what IS a loudspeaker?**

Peek behind the fabric grille of any speaker and you will see a lightweight
paper or plastic cone. Glued to the narrow tip of that cone is a small spool of
thin copper wire (the **voice coil**) sitting inside a strong permanent magnet:

- Push electricity **forward** through that spool → the magnetic push shoves the
  paper cone **outward** toward your face, compressing the air in the room.
- Pull electricity **backward** through that spool → the magnetic pull sucks the
  paper cone **inward**, stretching the air in the room.
- Do that **back-and-forth `440` times per second**, and the wobbling air hits
  your eardrum as the musical note **A**!

Here is the catch: **that copper spool is electrically tiny — only `8 Ω` (or
`4 Ω`) of resistance!** Think of a regular headphone or preamp circuit like a
**delicate perfume mister** — it can squirt a fine mist, not fill a swimming
pool. Your `8 Ω` loudspeaker is like a **wide-open fire hose**: to make it
thump loudly, something has to shove **huge gulps of electric current** (`1` to
`5` full amps!) back and forth every millisecond without flinching.

Now picture the **two big headaches** engineers had to solve to make modern
amplifiers small, light, cheap, and loud:

1. **Headache #1 — The Speaker End ("No More Heavy Iron Output Gearbox!"):**
   Old vacuum tubes are tall, skinny sprinters: they easily create `300 V` of
   pressure, but they can only push a tiny trickle of current (`0.05` to `0.1`
   amps). If you hook a tube straight to an `8 Ω` speaker, it's like trying to
   haul a boulder with a rubber band — so tube amps *must* bolt a heavy iron
   **Output Transformer (`OPT`)** onto the chassis to trade high voltage for
   high current.
   **Power transistors are born weightlifters!** They happily push `2`, `5`, or
   `15` amps straight from low voltages like `12 V` or `24 V`. Even better,
   transistors come in matched **mirror-image pairs**: an **`NPN`** helper that
   loves pushing current **out** from the `+` battery rail, and a **`PNP`**
   helper that loves pulling current **back** toward the `−` rail. Together they
   work like two friends standing on opposite sides of a heavy swinging barn
   door — Friend `NPN` shoves the door open on the upward half of every musical
   wave, and Friend `PNP` pulls the door back on the downward half! Zero iron
   gearbox needed!
2. **Headache #2 — The Wall-Plug End ("No More Heavy Iron Power Brick!"):**
   Your wall socket supplies dangerous `120 V` or `230 V` alternating current
   wiggling slowly at `50` or `60` times per second (`50/60 Hz`). Old power
   supplies needed a giant, `4 kg` block of laminated iron (the **Power
   Transformer, `PT`**) just to safely step that wall voltage down to `24 V`
   without electrocuting you.
   Modern **laptop chargers and USB-C bricks (`SMPS`)** pull off a genius speed
   trick: they chop the electricity **`100,000` times per second** (`100 kHz`),
   which lets them use a **thumb-sized ceramic magnet** (ferrite transformer)
   that is `100×` smaller and lighter while STILL keeping a thick `3,000 V`
   safety wall between your fingers and the wall socket!

Put both tricks together and here is the entire life story of a musical note
inside a modern transformerless transistor amplifier:

```text
  [ Wall Socket / Car Battery / Laptop Brick ]
                       │
                       ▼
  [ Safe DC Power Supply ]  --->  Fills big "bathtub" storage caps with steady DC
                       │
      ┌────────────────┴────────────────┐
      ▼                                 ▼
 [ Preamp Stage ]               [ NPN + PNP Tag-Team ]
 (Makes tiny 0.1 V               (Doesn't boost voltage —
  music tall: ±10 V,              boosts MUSCLE/current 100x
  gentle trickle of mA)           so it can shove the 8 Ω cone!)
                                        │
                                        ▼
                       [ Safety Rule: ZERO steady DC! ]
                       (Blocked by C_out, OR cancelled by ±V,
                        OR cancelled by Bridge-Tied Load BTL!)
                                        │
                                        ▼
                        [ 8 Ω Loudspeaker Cone ]  --->  BOOM! Music!
```

Keep that simple map in your head — literally EVERY formula, graph, and SPICE
line in this entire guide is just zooming into one of those five boxes!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Whenever you spot a strange letter or abbreviation in this guide, peek back at
this cheat sheet. Every symbol gets **one plain-English translation** and **one
everyday analogy**:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`Vcc`** (or **`+V`**) | Positive DC power supply voltage (like `+12 V` or `+24 V`). | The water pressure at the top of the storage tank. |
| **`Vee`** (or **`−V`**) | Negative DC power supply voltage (like `−15 V` or `−24 V`). | A vacuum suction tank below ground level that pulls water back down. |
| **`±15 V`** (Split Rail) | Two supplies stacked together: one `+15 V` above ground and one `−15 V` below ground (`30 V` total span!). | A building with a top floor (`+15`), street-level lobby (`0`), and basement (`−15`). |
| **`GND`** (`0 V`) | Ground — the zero-volt reference point all voltages are measured from. | Sea level (`0` feet) on a map. |
| **`NPN` & `PNP`** | Two mirror-image families of bipolar transistors (`BJT`s). `NPN` pushes current from `+V` down into the load; `PNP` pulls current out of the load into `−V`. | Two tag-team movers: one pushes the couch forward, the other pulls it backward. |
| **`BJT`** | Bipolar Junction Transistor — a classic current-controlled transistor with three legs: **Collector (`C`)**, **Base (`B`)**, and **Emitter (`E`)**. | A power-steering valve: a tiny nudge on the Base lets a huge flow pass from Collector to Emitter. |
| **`MOSFET`** | Metal-Oxide-Semiconductor Field-Effect Transistor — a voltage-controlled transistor used heavily in Class D and modern power amps. | A touch-sensitive light dimmer that needs almost zero finger pressure to control huge power. |
| **`OPT`** | Output Transformer — heavy iron coil box needed by vacuum tubes to match high voltage to an `8 Ω` speaker. | A heavy 21-speed bicycle gearbox. |
| **`PT`** | Power Transformer — heavy `50/60 Hz` iron block that steps wall voltage down safely. | A giant cast-iron pressure reducer bolted to the city water main. |
| **`OTL`** | **O**utput **T**ransformer**L**ess — any amp that drives a speaker without an iron `OPT`! | A direct-drive electric bike with no heavy chain or gears. |
| **`BTL`** | **B**ridge-**T**ied **L**oad — two amps wired to opposite sides of ONE speaker, pushing in opposite directions for `4×` power! | Two people pulling opposite ends of a jump rope instead of tying one end to a wall. |
| **`SMPS`** | **S**witch-**M**ode **P**ower **S**upply — modern lightweight power brick (laptop charger / USB-C) that chops electricity at `~100 kHz` to shrink the safety transformer `100×`. | Carrying water fast with a tiny bucket 100,000 times a second instead of lugging one giant heavy tub. |
| **`V_be` / `V_eb`** | The `~0.65 V` "entry toll" between a silicon transistor's Base and Emitter before it starts letting current flow. | The small push needed to unstick a spring-loaded door before it swings open. |
| **`I_q`** | Quiescent (idle) current — the tiny trickle (`20–50 mA`) kept flowing through Class AB transistors during silence so they stay ready. | A car engine idling smoothly at `800 RPM` at a red light so it doesn't stall when the light turns green. |
| **`β` (Beta / `BF`)** | Current multiplication factor of a transistor (typically `50` to `200×`). `1 mA` into the Base controls `100 mA` through Collector–Emitter! | A `100×` hydraulic power-steering boost on a heavy truck. |
| **`A_v`** | Voltage gain = `V_out / V_in`. An Emitter Follower has `A_v ≈ 0.98` (it copies the voltage rather than making it taller). | A megaphone that makes your voice *stronger* at pushing air without changing its pitch. |
| **`R_spk`** | Loudspeaker nominal impedance — usually **`8 Ω`** (home stereo / guitar) or **`4 Ω`** (car audio / subwoofers). | How wide the fire hose nozzle is (`4 Ω` is twice as wide as `8 Ω`, so it gulps twice the water!). |
| **`Z_out` & `DF`** | Output impedance (`Z_out`) and **Damping Factor** (`DF = R_spk / Z_out`). Lower `Z_out` = higher `DF` = tighter grip on the speaker cone! | Holding a bouncy dog on a short steel leash (`DF = 200`) vs. a long stretchy bungee (`DF = 3`). |
| **`C_out` & `f_low`** | Output coupling capacitor (`C_out`) and its `−3 dB` bass cutoff frequency (`f_low`), below which bass volume fades out. | A pet door that blocks steady DC water completely, but if the door is too small, big slow bass waves can't squeeze through! |
| **`V_pk` / `V_pp` / `V_rms`** | Peak height from zero (`V_pk`), total bottom-to-top height (`V_pp = 2 × V_pk`), and steady heating-equivalent average (`V_rms = V_pk / 1.414` for a sine wave). | Ocean wave height above calm sea (`V_pk`), trough-to-crest height (`V_pp`), and average energy (`V_rms`). |
| **`THD`** | **T**otal **H**armonic **D**istortion — percentage of extra unwanted overtones added to a pure musical sine note (`0.03%` = glass-clean; `6%` = audibly buzzy!). | Fuzzy static or rattle added on top of a pure flute note. |
| **`R_e` (Ballast)** | Tiny `0.22–0.47 Ω` resistor placed on each power transistor's emitter leg to automatically tame overheating surges. | A built-in speed governor on a truck engine that eases off the gas if you speed downhill. |
| **`V_be` Multiplier** | A tiny helper transistor + 2 resistors bolted onto the heatsink that creates an adjustable `~1.3 V` spacer between the `NPN` and `PNP` bases and cools bias down if the heatsink heats up. | An automatic thermostat mounted right on the radiator pipe. |
| **`Zobel Network`** | A tiny `10 Ω` resistor + `100 nF` capacitor across the speaker output that absorbs ultrasonic frequencies so the amp never squeals or oscillates. | A shock absorber that ignores normal road bumps (`20 Hz–20 kHz`) and only damps ultra-fast tiny shudders (`> 50 kHz`). |
| **`L_vc`** | Voice-coil inductance (`0.3–1.0 mH`) — natural coil property of a real speaker wire that makes it resist super-high ultrasonic frequencies. | Heavy inertia of a spinning wheel that resists sudden ultra-fast back-and-forth shaking. |
| **`T_j` & `R_θ`** | Silicon core temperature (`T_j`, keep `< 120 °C`!) and thermal resistance (`R_θ`, measured in `°C per Watt` — how easily heat escapes into room air). | How thick a winter blanket is: bigger `R_θ` traps more heat inside! |
| **`Class A / B / AB / D`** | Ways to bias output transistors: **A** = always full ON (hot!), **B** = zero idle (buzzy!), **AB** = tiny idle (sweet spot!), **D** = ultra-fast ON/OFF switches (`90%` cool efficiency!). | Leaving the tap running (`A`), sticking faucet (`B`), silky smooth mixer tap (`AB`), or ultra-fast pulsing valve (`D`). |
| **`PWM`** | **P**ulse-**W**idth **M**odulation — turning a switch fully ON/OFF `300,000+` times/sec and varying how long it stays ON to carve an audio wave (used in Class D). | Blinking a bright flashlight super fast: mostly ON = bright, mostly OFF = dim! |
| **`DC Offset`** | Accidental steady DC voltage sitting on the speaker terminals during silence (must stay near `0.00 V` so the voice coil doesn't cook!). | A bathroom scale that reads `20 lbs` before anyone even steps on it. |

</details>

---

## Visual Summary: How to Read the Transistor Power-Amp Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Transformerless topologies diagram](../figures/transistor-amp-otl-topologies-diagram.svg) | Single-supply cap-coupled, split-rail direct OTL, and bridge-tied load (`BTL`) output stages | Follow the speaker current path in each: cap-coupled blocks DC with a big capacitor; split-rail centers the speaker at `0 V`; BTL drives both speaker terminals in opposite phase for more voltage swing. |
| [Power and efficiency plot](../figures/transistor-amp-speaker-power-plot.svg) | Left: clean `8 Ω` output power for the three topologies (BTL ~`4×`). Right: Class AB worst-case `40.5%` heat dissipation vs. Class D efficiency | Left: compare bar heights for the same supply rails — BTL uses two amplifiers across the load. Right: read the heat/efficiency comparison; Class D sends much less supply energy into heat. |
| [Thermal and Zobel schematic](../figures/transistor-amp-speaker-zobel-diagram.svg) | Heatsink-mounted `Vbe` multiplier, `0.33 Ω` emitter ballast resistors, `10 Ω + 100 nF` Zobel network, and speaker voice-coil model | Trace the bias servo between the output bases (thermal tracking), the ballast resistors at emitters (current sharing), and the Zobel network from output to ground (high-frequency stability into an inductive speaker). |
| [Crossover and ripple plot](../figures/transistor-amp-crossover-ripple-plot.svg) | Left: pure Class B crossover notch vs. 2-diode Class AB. Right: `120 Hz` rail ripple across `1000 µF`, `4700 µF`, `10000 µF`, and regulated SMPS | Left: zoom around the zero crossing — Class B has a dead/flat spot; Class AB overlaps smoothly. Right: ripple amplitude falls with bigger capacitance and is lowest with regulation. |
| [Power-options diagram](../figures/transistor-amp-power-options-diagram.svg) | Linear iron `PT` + `10,000 µF`, isolated `100 kHz` SMPS brick + BTL, battery power, and an unsafe mains-dropper warning | Compare weight, isolation, efficiency, and safety. The warning highlights why un-isolated mains droppers are dangerous. |

**How to read the power and heat plot:** the left panel gives clean output
power into `8 Ω` for each topology; BTL can swing nearly twice the voltage
across the load (`4×` the power for the same rails) because both outputs move
in opposite directions. The right panel shows why heatsinking matters: in the
worst case, a Class AB stage turns roughly `60%` of supply power into heat,
while Class D's switching output is far more efficient. **How to read the
crossover zoom:** look at the waveform where it crosses zero — a notch means
both transistors are off too long; proper bias makes the handoff smooth.

---

## 1. Everyday Intuition: Bicycle Gears, Tag-Team Swings & The Jump-Rope Power Trick

Before reading any equations, keep **four simple real-world mental pictures** in mind — they explain almost everything inside a solid-state power amp:

1. **Why Transistors Skip the Heavy Output Transformer (`OPT`) = Bicycle Gears:**
   A vacuum tube is like a bicycle permanently stuck in **21st gear** (high voltage, tiny current) — it *needs* a heavy iron transformer gearbox to push an `8 Ω` speaker uphill. Power transistors (`NPN` + `PNP`) natively live in **1st gear** (low voltage, huge `1–15 A` current!), so they hook straight onto the `8 Ω` speaker with **zero transformer**!
2. **Class B vs. Class AB = Two Friends Pushing a Playground Swing:**
   In pure **Class B**, the `NPN` pushes forward and the `PNP` pulls backward — but there is a **`1.3 V` dead gap** in the middle where *both* hands are off the swing! Every time a quiet acoustic guitar note crosses zero, it stutters across that dead gap (**harsh, raspy crossover buzz that actually sounds *worse* when you turn the volume down!**). Adding **2 bias diodes (Class AB)** closes the gap so one hand touches the swing right as the other lets go — silky smooth at any volume!
3. **Bridge-Tied Load (`BTL`) = Pulling Opposite Ends of a Jump Rope:**
   With one `12 V` car battery, a single amp can only swing `±4.2 V` (`~1.1 W` into `8 Ω`). Wire **two** amps to opposite ends of the speaker pushing in opposite directions and the speaker feels **twice the swing (`±8.4 V`)** — which means **`2² = 4×` the power (`~4.4 W`)** from the exact same `12 V` battery, with **zero huge output capacitor**!
4. **Power Supply Filter Caps = Teacup vs. Bathtub:**
   A `30 W` tube amp sips a gentle `0.15 A` (`47 µF` teacup is plenty!). A `30 W` transistor amp gulps **`2.0 A`** — it needs a **`10,000 µF` bathtub** so the water level doesn't crash between wall-plug refill pulses `120` times every second!

### Why Transistors Don't Need an Output Transformer (`OPT`)

Vacuum tubes are **high-voltage, low-current** valves (`250–450 V`, `50–100 mA`,
plate resistance `r_p ≈ 1–40 kΩ`). Connecting an `8 Ω` speaker directly to a
tube plate is like putting a bicycle in 21st gear on a vertical cliff — the
tube barely moves any power without an impedance-matching transformer
(`Z = N² × 8 Ω`).

Let's unpack that little formula **`Z = N² × 8 Ω`** with real numbers so it
never feels mysterious! Suppose a tube output transformer has a turns ratio of
**`N = 25`** (25 windings of copper wire on the tube side for every 1 winding on
the speaker side):

```text
Step 1: Square the turns ratio:     N² = 25 × 25 = 625
Step 2: Multiply by the speaker:    Z  = 625 × 8 Ω = 5,000 Ω  (5 kΩ!)
```

That giant `3 kg` iron box tricks the vacuum tube into thinking your tiny `8 Ω`
speaker is actually a comfy `5,000 Ω` load!

**Transistors (`BJT`s and `MOSFET`s) flip the physics upside down:**

| Property | Vacuum-Tube Power Stage (`EL34`, `EL84`) | Transistor Power Stage (`TIP31/32`, `2SC5200/2SA1943`) |
| --- | --- | --- |
| **Operating regime** | High voltage (`250–450 V`), low current (`50–150 mA`) | Low voltage (`12–60 V`), **high current (`1–15 A`!)** |
| **Complementary polarity?** | **No!** Electrons only flow cathode → plate (`N`-type only) | **Yes!** Matched **`NPN` + `PNP`** (or `N-MOS` + `P-MOS`) pairs |
| **Native output impedance** | `700 Ω – 40 kΩ` (needs `OPT` gearbox) | **`0.05 – 0.3 Ω`** as an Emitter Follower (`< 0.02 Ω` with NFB!) |
| **Output Transformer (`OPT`)?** | **Required** (except exotic multi-tube OTLs) | **Not needed!** Direct-coupled or single coupling cap |
| **Damping Factor (`R_spk / R_out`)** | `2 – 20` (warm, looser bass) | **`50 – 500+`** (iron grip on speaker cone!) |

### Why You Still Can't Wire a Speaker Straight to a Single Common-Emitter Transistor

Every beginner tries this once: take the [Common-Emitter amplifier](bjt.md#typical-usage),
swap the `4.7 kΩ` collector resistor for an `8 Ω` speaker, and expect loud
music. **Three things go wrong immediately:**

1. **DC Current Bakes the Speaker Cone:** Steady DC bias current (`0.5–1.5 A`)
   flows continuously through the `8 Ω` voice coil, pushing the paper cone
   permanently forward (asymmetrical clipping!) and heating the coil even when
   no music is playing.
   *Let's check the baby-step math on a `12 V` supply!* To let the collector
   swing up and down, you'd park it halfway at `6.0 V`. That puts `12.0 V − 6.0 V
   = 6.0 V` of steady DC right across your `8 Ω` speaker! By Ohm's law:
   ```text
   Steady DC current in speaker  =  6.0 V / 8 Ω  =  0.75 A  (even in total silence!)
   Constant wasted speaker heat  =  6.0 V × 0.75 A  =  4.5 Watts  (cooking the glue!)
   ```
   Your speaker cone sits shoved hard to one side getting warm before you even
   press Play!
2. **Terrible Efficiency (`< 8%` to `25%`):** A single Class A transistor with
   a resistive pull-up wastes most of the power supply's energy as constant
   heat — both in the speaker (`4.5 W`) AND in the transistor (`6.0 V × 0.75 A =
   4.5 W`, for `9.0 W` burned nonstop just to deliver `~1 W` of music!).
3. **Gain Collapse:** A Common-Emitter stage's voltage gain is roughly
   `A_v ≈ −R_load / r_e` (where `r_e` is the transistor's tiny internal emitter
   resistance, equal to `26 mV / I_c`). Loading its collector with `8 Ω` instead
   of `4,700 Ω` shrinks the numerator by almost **`600×`**, collapsing gain and
   forcing huge quiescent current just to swing a few volts.

**The real solution splits the job into two specialized teams:**
- **Voltage Gain Stage (Preamp / `VAS`):** Small-signal transistors operating
  at `1–10 mA` amplify a tiny `0.1 V` guitar/line signal up to full speaker
  voltage swing (`±5 V` to `±30 V`), where load impedance is high (`kΩ`).
- **Complementary Emitter-Follower Output Stage (Current Buffer):** A matched
  **`NPN` + `PNP`** pair wired in **Common-Collector** configuration gives
  voltage gain `A_v ≈ 0.98×` (no voltage boost!) while multiplying current by
  **`β ≈ 50–150×`** — presenting a rock-solid **`< 0.1 Ω`** source directly to
  your `8 Ω` speaker!

> **Plain-English Check — Why is it called an "Emitter Follower"?**
> Because the output wire connects to the transistor's **Emitter** leg, and the
> Emitter voltage literally *follows* the Base voltage like a loyal puppy!
> Feed `+5.0 V` into the Base of an `NPN` Emitter Follower, and the Emitter
> calmly rises to `+5.0 V − 0.65 V = +4.35 V` — even if the `8 Ω` speaker asks
> for `0.54 A` of heavy current! Meanwhile the preamp driving the Base only had
> to supply `0.54 A / 100 = 5.4 mA` (a gentle `100×` easier whisper!). That's
> why engineers also call it a **current buffer** or **power steering stage**.

---

## 2. Three Transformerless Ways to Connect & Drive a Speaker

Once you have a complementary `NPN/PNP` emitter follower, there is only one
rule left: **never let steady DC voltage sit across the speaker voice coil.**
There are three classic transformerless (`OTL` = *Output TransformerLess*) ways
to achieve `0 V DC` across the speaker:

| Topology | Supply Required | Output Cap `C_out`? | Clean `8 Ω` Power (`V_drop ≈ 1.8 V`/rail) | Best Use Case |
| --- | :---: | :---: | :---: | --- |
| **1. Single-Supply Cap-Coupled** | Single **`+Vcc`** (`12–24 V`) | **Yes** (`1,000–2,200 µF`) | `((Vcc/2) − 1.8)² / 16`<br>*`12 V → ~1.1 W` · `24 V → ~6.5 W`* | Simple bench amps, vintage portable radios, single wall-wart |
| **2. Split-Rail Direct-Coupled** | Dual **`±V`** (`±15` to `±45 V`) | **None!** (`0 V` midpoint) | `(V − 1.8)² / 16`<br>*`±15 V → ~10.9 W` · `±24 V → ~30.8 W`* | Home HiFi receivers, studio monitors, big solid-state guitar amps |
| **3. Bridge-Tied Load (`BTL`)** | Single **`+Vcc`** (`5–24 V`) | **None!** (`Vcc/2 − Vcc/2 = 0 V`) | `(Vcc − 3.6)² / 16` (**`~4×`!**)<br>*`12 V → ~4.4 W` · `24 V → ~26.0 W`* | Car stereos (`12–14.4 V`), Bluetooth speakers (`3.7–5 V`), laptop-brick HiFi amps! |

### Wait — Where Did "Divide by `16`" Come From? (Zero Skipped Math!)

Whenever beginners look at a table like that and see `((Vcc/2) − 1.8)² / 16`,
their eyes glaze over: *"Why on earth `16`?! And why subtract `1.8`?!"* Let's
decode every single piece with baby steps so it clicks forever:

1. **Why subtract `1.8 V`?** Real silicon transistors cannot swing all the way
   to the ceiling (`+Vcc`) or floor (`0 V`). Between the driver transistor, the
   output transistor's `V_be` toll (`~0.7 V`), its saturation voltage, and the
   tiny `0.33 Ω` emitter resistor, you typically lose **`~1.8 V`** of headroom
   near each rail.
2. **How do we turn Peak Voltage (`V_pk`) into Speaker Watts (`P`)?**
   ```text
   Power formula:          P = V_rms² / R_spk
   Sine wave rule:         V_rms = V_pk / √2    (since √2 ≈ 1.414)
   Square both sides:      V_rms² = V_pk² / 2
   Plug into Power:        P = V_pk² / (2 × R_spk)
   For an 8 Ω speaker:     2 × R_spk = 2 × 8 = 16!
   Therefore (for 8 Ω!):   P = V_pk² / 16       (for a 4 Ω speaker, divide by 8!)
   ```
3. **Now test it on a `+12 V` Car Battery — Single-Supply vs. `BTL`!**
   ```text
   --- Single-Supply Cap-Coupled (+12 V, 8 Ω) ---
   Step 1: Idle midpoint is halfway:          12 V / 2      = 6.0 V
   Step 2: Subtract 1.8 V headroom loss:      6.0 V − 1.8 V = 4.2 V peak swing (V_pk)
   Step 3: Square the peak swing:             4.2 × 4.2     = 17.64
   Step 4: Divide by 16 (which is 2 × 8 Ω):   17.64 / 16    = 1.10 Watts!

   --- Bridge-Tied Load / BTL (+12 V, 8 Ω) ---
   Step 1: Amp A swings UP +4.2 V while Amp B swings DOWN −4.2 V!
   Step 2: Total peak swing across speaker:   4.2 + 4.2     = 8.4 V peak (EXACTLY 2x!)
           (Notice: 12 V − 3.6 V = 8.4 V, because BOTH rails lose 1.8 V!)
   Step 3: Square the doubled peak swing:     8.4 × 8.4     = 70.56  (EXACTLY 4x!)
   Step 4: Divide by 16:                      70.56 / 16    = 4.41 Watts! (4.0x power!)
   ```
   That's the ENTIRE mystery of `BTL` in four lines of grade-school arithmetic!

### Topology 1: Single-Supply Capacitor-Coupled OTL (`+Vcc` + Big `C_out`)

You only have ONE power rail (say `+12 V` or `+24 V`). You bias the `NPN/PNP`
midpoint halfway up at **`+Vcc / 2`** so the output can swing equally up toward
`+Vcc` and down toward `0 V`. Then you place a large electrolytic capacitor
**`C_out`** in series with the speaker.

**Kitchen-Table Analogy for `C_out`:** Picture a **flexible rubber drumhead
stretched across the inside of a water pipe**. If you apply steady one-way water
pressure (DC), the rubber stretches out once and **stops all steady flow** —
saving your speaker from burning up! But if you wiggle the water rapidly back
and forth (AC music waves), the flexible rubber bounces back and forth freely,
passing the wiggles right through to the other side!

- **At DC (`0 Hz`):** `C_out` charges to `+Vcc / 2` and blocks `100%` of the DC
  current from reaching the speaker.
- **At audio (`20 Hz – 20 kHz`):** `C_out` acts like a wire, passing AC music
  straight into the `8 Ω` voice coil!
- **Bass Cutoff Formula:** `C_out` and `R_spk` form a high-pass filter (if the
  rubber drumhead is too small and stiff, big slow bass sloshes can't push
  through it!):
  ```text
  f_low (-3 dB)  =  1 / (2π · R_spk · C_out)
  ```
  Let's crunch the **exact baby-step arithmetic** for `100 µF` (`0.000100 F`)
  into `8 Ω`:
  ```text
  Step 1: 2 × π           =  2 × 3.14159   =  6.2832
  Step 2: Multiply by 8 Ω =  6.2832 × 8    =  50.265
  Step 3: Multiply by C   =  50.265 × 0.000100 = 0.0050265
  Step 4: Divide 1 by it  =  1 / 0.0050265 =  198.9 Hz!  (All bass below 199 Hz fades!)
  ```
  - `C_out = 100 µF` into `8 Ω` → **`f_low = 199 Hz`** (tinny, zero bass!).
  - `C_out = 470 µF` into `8 Ω` → **`f_low = 42.3 Hz`** (compact bookshelf).
  - `C_out = 2,200 µF` into `8 Ω` → **`f_low = 9.0 Hz`** (full deep bass — use
    `4,700 µF` for a `4 Ω` speaker!).
- **Trade-offs:** That big `2,200 µF` capacitor creates a loud **"turn-on
  thump"** as it initially charges to `Vcc / 2` through the speaker, and its
  reactance reduces bass damping below `50 Hz`.

> **Worked Example 1 — Sizing `C_out` for a DIY `+12 V` Desktop Boombox (`8 Ω` Speaker):**
> You build a neat little single-supply amp and grab a spare **`100 µF`** capacitor from your parts drawer. Plug in your favorite bass-heavy track... and it sounds like a tinny smartphone speaker! Why? `1 / (2π · 8 Ω · 100 µF) = 199 Hz` — every kick drum (`60 Hz`) and bass guitar string (`41–100 Hz`) is blocked! Swap in a **`2,200 µF`** cap (`f_low = 9.0 Hz`), and suddenly the desk vibrates with full, rich sub-bass!

### Topology 2: Split-Rail Direct-Coupled OTL (`±V`, Zero Output Cap!)

Give the `NPN` collector **`+V`** and the `PNP` collector **`−V`**. Now the
idle midpoint sits naturally at **`0.00 V DC`** — the exact same DC potential
as ground! Connect the speaker straight from the output emitters to `0 V` with
**no output transformer AND no output capacitor**:

- **Frequency response reaches all the way to DC (`0 Hz`)** with zero cap phase
  shift or turn-on charging surge.
- **Safety Warning:** Because there is no coupling capacitor or transformer
  blocking DC, if an output transistor fails short-circuited, the full `+30 V`
  rail connects straight to your speaker and burns the voice coil in seconds!
  Real split-rail HiFi amps always add a **DC-offset speaker-protection relay**
  (and output fuses) that disconnects the speaker within milliseconds if DC
  offset exceeds `±1.5 V`.

---

### Slow-Motion Freeze-Frame #1: Follow ONE Musical Note Pin-by-Pin (`±15 V` Class AB Direct OTL)!

Let's hit **PAUSE** on time and trace a single `1,000 Hz` sine wave (`±6.00 V`
input, matching our SPICE Circuit A below!) through EVERY resistor, diode,
transistor leg, and speaker wire in our **`±15 V` Split-Rail Class AB** stage.

First, here is the simple map of the circuit we are freezing:

```text
               +15.0 V (vcc)
               ┌──────┴───────┐
           [RBIAS1 330 Ω]     │ (Collector)
               │              ▼
      b_top ───┼─────────► [ QNA (NPN) ]   <-- Push Helper!
               │              │ (Emitter = ea_n)
            [ D1 ]        [REA1 0.33 Ω]
               │              │
   in (music) ─┤              ├──────────► out_ab ──► [ 8 Ω Speaker ] ──► 0 V (GND)
               │              │
            [ D2 ]        [REA2 0.33 Ω]
               │              │ (Emitter = ea_p)
      b_bot ───┼─────────► [ QPA (PNP) ]   <-- Pull Helper!
               │              ▲
           [RBIAS2 330 Ω]     │ (Collector)
               └──────┬───────┘
               -15.0 V (vee)
```

#### Freeze-Frame (a): Complete Silence / Idle (`V_in = 0.00 V`)
1. **Bias String (`RBIAS1 → D1 → D2 → RBIAS2`):** Current flows steadily from
   `+15.0 V` down through `RBIAS1 (330 Ω)` → `D1` → `in (0.00 V)` → `D2` →
   `RBIAS2 (330 Ω)` down to `−15.0 V`.
   - How much current flows in `RBIAS1`? `(15.0 V − 0.65 V) / 330 Ω = 14.35 /
     330 ≈ 43.5 mA`.
   - `D1` acts like a `0.65 V` stair-step ABOVE `in`, so **`b_top ≈ +0.65 V`**.
   - `D2` acts like a `0.65 V` stair-step BELOW `in`, so **`b_bot ≈ −0.65 V`**.
2. **Top Transistor (`QNA`, NPN):** Its Base is at `+0.65 V`, which is *just*
   enough to gently crack its silicon door open! A calm idle trickle **`I_q ≈
   30 mA`** (`0.030 A`) flows from `+15 V` → Collector → Emitter `ea_n` →
   `REA1 (0.33 Ω)` → `out_ab`.
   - Voltage across `REA1`: `0.030 A × 0.33 Ω = 0.010 V` (`10 mV`!), so
     `ea_n ≈ +0.010 V`.
3. **Bottom Transistor (`QPA`, PNP):** Its Base is at `−0.65 V` — an exact
   mirror image! The exact same **`30 mA`** flows from `out_ab` → `REA2
   (0.33 Ω)` → Emitter `ea_p (−0.010 V)` → Collector → `−15 V`.
4. **The `8 Ω` Speaker:** `30 mA` arrives from the top, and all `30 mA` leaves
   through the bottom — so **ZERO current (`0.000 A`) goes sideways into the
   speaker!** Node `out_ab = 0.000 V`, the cone sits dead still at center, and
   both transistors sit pre-warmed and ready to pounce with ZERO dead gap!

#### Freeze-Frame (b): Positive Wave Peak (`V_in = +6.00 V`)
1. **Input Lifts Both Bases Together:** The input pushes `in` up to **`+6.00 V`**.
   The two diodes ride along like a rigid `1.3 V` spacer bar:
   - **`b_top`** rises to `6.00 + 0.65 ≈ +6.65 V`.
   - **`b_bot`** rises to `6.00 − 0.65 ≈ +5.35 V`.
2. **Top Transistor (`QNA`, NPN) Takes Full Charge!**
   - `QNA` is an Emitter Follower — its emitter tries to follow `b_top (+6.65 V)`
     minus `V_be` (at heavier current `V_be` stretches slightly to `~0.80 V`).
   - So `ea_n` climbs to `6.65 − 0.80 ≈ +5.85 V`!
   - Current surges from `+15 V` through `QNA`, through `REA1 (0.33 Ω)`, and
     straight INTO the `8 Ω` speaker!
   - Let's check the baby-step Ohm's law across `REA1 + Speaker` (`0.33 + 8.00
     = 8.33 Ω`):
     ```text
     Speaker current:   5.85 V / 8.33 Ω  ≈  0.70 A  (700 mA!)
     Drop across REA1:  0.70 A × 0.33 Ω  ≈  0.23 V
     Voltage at out_ab: 5.85 V − 0.23 V  ≈  +5.62 V!
     Check speaker I:   5.62 V / 8.00 Ω  =  0.70 A! (Matches!)
     ```
   - Notice the tiny base current needed to boss around `700 mA`: `700 mA /
     (BF = 100) = 7.0 mA`! Because `RBIAS1` still has `(15.0 − 6.65) / 330 =
     25.3 mA` available, `QNA` gets plenty of base drive effortlessly.
3. **Bottom Transistor (`QPA`, PNP) Politely Steps Aside!**
   - Check `QPA`'s Emitter-to-Base voltage: Emitter `ea_p` sits at `+5.62 V`
     while its Base `b_bot` sits at `+5.35 V`.
   - Difference: `5.62 − 5.35 = +0.27 V` — WAY below the `0.65 V` silicon turn-on
     threshold! So `QPA` smoothly shuts OFF (`0 mA`) — no tug-of-war!
4. **Result at the Speaker:** `+5.62 V` pushes **`+0.70 A`** outward through the
   voice coil → **the paper cone leaps OUTWARD** toward the listener!

#### Freeze-Frame (c): Negative Wave Valley (`V_in = −6.00 V`)
1. **Input Pulls Both Bases Down:** Now `in` swings down to **`−6.00 V`**:
   - **`b_top`** drops to `−6.00 + 0.65 ≈ −5.35 V`.
   - **`b_bot`** drops to `−6.00 − 0.65 ≈ −6.65 V`.
2. **Top Transistor (`QNA`, NPN) Steps Aside (OFF):** Its Base (`−5.35 V`) is
   only `0.27 V` above `out_ab (−5.62 V)` — below `0.65 V`, so `QNA` turns OFF!
3. **Bottom Transistor (`QPA`, PNP) Takes Full Charge!**
   - `QPA` pulls `ea_p` down to `−6.65 + 0.80 ≈ −5.85 V`.
   - `REA2 (0.33 Ω)` drops `0.23 V`, landing **`out_ab ≈ −5.62 V`**.
   - Now current flows **backward** — out of `0 V` Ground, *in reverse* through
     the `8 Ω` speaker (`0.70 A`), through `REA2`, and down through `QPA` into
     the `−15 V` rail!
4. **Result at the Speaker:** `−5.62 V` pulls **`−0.70 A`** backward → **the
   paper cone snaps INWARD!** Repeating steps (b) and (c) `1,000` times per
   second produces a silky-clean `1 kHz` musical tone (`3.99 Vrms`, `0.03%` THD)
   with **ZERO output transformer and ZERO output capacitor!**

---

### Topology 3: Bridge-Tied Load (`BTL`) — `4×` Power From ONE Rail & NO Cap!

How does a `12 V` car stereo produce `15–20 W` per channel without a bulky
output transformer or a `±25 V` split rail, and how does a `5 V` USB speaker
sound loud without a huge `2,200 µF` capacitor? **Bridge-Tied Load (`BTL`)!**

- Build **two identical single-supply amplifiers** (Amp A and Amp B), both
  idling at `+Vcc / 2`.
- Feed Amp A the normal signal (`+V_in`) and Amp B the inverted mirror image
  (`−V_in`).
- Wire the speaker **floating between Output A and Output B** (neither speaker
  wire touches ground!):
  1. **Zero DC, Zero Cap:** At idle, `V_A = +Vcc / 2` and `V_B = +Vcc / 2`, so
     `V_spk = V_A − V_B = 0.00 V` automatically!
  2. **`2×` Voltage Swing = `4×` Power!** When `V_A` swings up near `+Vcc`
     while `V_B` swings down near `0 V`, the speaker sees **twice the peak
     voltage** (`2 × V_pk`). Since `P = V² / (2 · R_spk)`, doubling voltage
     **quadruples output power (`4×`)**!
  3. **Watch the Effective Load:** Because each amplifier pushes the full
     speaker current while only swinging half the total speaker voltage, each
     half effectively sees **`R_spk / 2`** (`8 Ω` bridged draws current like
     `4 Ω` single-ended; `4 Ω` bridged acts like a brutal **`2 Ω`** load!).

### Slow-Motion Freeze-Frame #2: Follow ONE Note Inside Bridge-Tied Load (`BTL` on `+12 V`)!

Here is why `BTL` feels like magic until you freeze time and watch both wires of
the speaker simultaneously (matching our SPICE Circuit C below with `+12 V` rail
and `±3.5 V` drive!):

```text
  [ Amp A (+drive) ] ---- btl_a ----[ 8 Ω Speaker ]---- btl_b ---- [ Amp B (-drive) ]
      (Idles +6 V)                   (FLOATING!                     (Idles +6 V)
                                    NO ground wire!)
```

- **Freeze (a) — Complete Silence (`0 V` music):**
  - `btl_a = +6.00 V` · `btl_b = +6.00 V`.
  - Voltage across the speaker = `btl_a − btl_b = 6.00 V − 6.00 V = 0.00 V`!
  - Even though BOTH speaker terminals sit `6 V` above ground, a speaker only
    cares about the **difference** between its two wires — just like two birds
    sitting on the same `6 V` wire feel zero shock! **Zero DC, zero cap needed!**
- **Freeze (b) — Positive Musical Peak:**
  - Amp A swings **UP** by `+3.1 V` → `btl_a = 6.0 + 3.1 = +9.1 V`.
  - Amp B swings **DOWN** by `−3.1 V` → `btl_b = 6.0 − 3.1 = +2.9 V`.
  - Voltage across the speaker = `9.1 V − 2.9 V = +6.2 V`!
  - Current flows **Left → Right**: `6.2 V / 8 Ω = 0.775 A`!
  - Notice that on a single-ended `+12 V` amp with the exact same `+3.1 V`
    swing, the speaker only felt `3.1 V − 0 V = +3.1 V` (`0.388 A`)! Bridging
    **doubled** the voltage (`6.2 V`) AND **doubled** the current (`0.775 A`),
    and `2 × 2 = 4×` the power!
- **Freeze (c) — Negative Musical Valley:**
  - Amp A swings **DOWN** → `btl_a = 6.0 − 3.1 = +2.9 V`.
  - Amp B swings **UP** → `btl_b = 6.0 + 3.1 = +9.1 V`.
  - Voltage across the speaker = `2.9 V − 9.1 V = −6.2 V`!
  - Current flips **Right → Left** (`−0.775 A`), snapping the cone backward!

> **Golden `BTL` Safety Rule:** Because `btl_a` and `btl_b` BOTH idle at
> `+6.0 V` above ground, **NEVER connect either speaker wire to chassis ground
> or combine left/right negative speaker wires together!** Shorting `btl_b`
> (`+6.0 V`) to `0 V` ground creates a dead short straight through Amp B!

![Three transformerless OTL transistor speaker output topologies side-by-side: Single-Supply Cap-Coupled, Split-Rail Direct OTL, and Bridge-Tied Load (BTL, 4x power, no output cap).](../figures/transistor-amp-otl-topologies-diagram.svg)

![Transistor amplifier clean 8-ohm output power across Single-Supply Cap-Coupled, BTL (4x power), and Split-Rail OTL topologies on the left, and Class AB worst-case 40.5% heat dissipation versus Class D on the right.](../figures/transistor-amp-speaker-power-plot.svg)

> **Worked Example 2 — Why a Class-AB Amplifier Runs HOTTEST at Medium Volume (`40.5%` Power), NOT Full Blast!**
> Beginners naturally assume full volume (`100%`) makes transistors hottest. Try this quick mental check on a `±24 V` amp into `8 Ω`:
> * **At `0%` volume (silent):** Voltage across the transistor is big (`24 V`), but current is tiny (`0.03 A`) → heat `P = V × I ≈ 0.7 W` (ice cold!).
> * **At `100%` max sine wave:** Current is huge, *but* at the wave peak the transistor is nearly fully turned ON like a closed switch (dropping only `~2 V` while the speaker gets `22 V`!) → efficiency hits **`78.5%`**!
> * **At `~40.5%` max power (medium-loud listening!):** The transistor drops **half** the rail voltage *at the exact same time* it pushes heavy current into the speaker → **worst-case heat dissipation (`P_heat = 2·V² / (π²·R_spk)`)**! Always size your heatsink for that `40.5%` middle zone!

---

## 3. Inside the Complementary Class AB Stage: Crossover Distortion, Thermal Runaway & Zobel Networks

### Class B's `±0.65 V` Dead Zone (Crossover Distortion)

A silicon `NPN` base-emitter junction does not start conducting until
`V_be ≈ +0.65 V`; a `PNP` stays completely OFF until `V_eb ≈ +0.65 V`. If you
tie the `NPN` and `PNP` bases directly together (**pure Class B**), the input
must cross a **`~1.3 V` wide dead zone** around zero where **BOTH**
transistors are completely OFF!

Every time the music crosses zero, the output flattens into a jagged horizontal
step (**crossover distortion**) — sounding harsh and buzzy, and getting *worse*
as you turn the volume *down*!

**Why does it get *worse* when you turn the volume *down*?** Do the quick math!
- When a loud rock chorus swings **`±10 V`**, that `1.3 V` dead gap is only
  `1.3 / 20 = 6.5%` of the wave — annoying, but mostly drowned out.
- When a quiet piano note decays to **`±0.8 V`**, that exact same `1.3 V` dead
  gap eats **`1.3 / 1.6 = 81%`** of the entire musical wave! And below `±0.65 V`
  the music vanishes into choppy sputters!

### The Fix: Class AB Biasing (2 Diodes or a `V_be` Multiplier)

Place **two forward-biased silicon diodes** (`D1`, `D2`, dropping `~1.3 V`)
between the `NPN` base and `PNP` base — or better yet, an adjustable
**`V_be` multiplier** (one transistor + two resistors acting as a tunable
`1.2–2.0 V` voltage spreader). Now both output transistors sit gently pre-opened
at a small idle current (**`I_q ≈ 20–50 mA`**):

- One transistor smoothly hands the baton to the other right through `0 V` —
  slashing crossover THD by **`10×–50×`** (in our SPICE lab below, from
  **`6.46%`** straight down to **`0.03%`** — a **`200×`** cleanup!).

### Thermal Runaway & Emitter Ballast Resistors (`0.22–0.47 Ω`)

A silicon transistor's turn-on voltage `V_be` **drops by `−2 mV` for every
`+1 °C` it heats up!** Think of it like a **broken shower thermostat that opens
the hot water valve *wider* whenever the pipe gets hotter**:

```text
  Power transistor gets +50 °C hotter during a loud chorus
        │
        ▼
  Its turn-on toll V_be drops by:  50 °C × 2 mV/°C = 100 mV (0.10 V easier to turn ON!)
        │
        ▼
  If bias diodes stayed cool on the PCB, they STILL push the old 1.30 V spread!
        │
        ▼
  Extra 0.10 V on silicon Base-Emitter multiplies idle current by ~10x–40x!
        │
        ▼
  More current -> EVEN MORE HEAT -> V_be drops MORE -> runaway loop -> POP! (Magic smoke!)
```

Two simple hardware rules completely prevent thermal runaway:
1. **Thermally couple the bias diodes / `V_be` multiplier transistor directly
   onto the power heatsink** so the bias spread drops by `−2 mV/°C` in lockstep
   with the output transistors! Now when the power transistors ask for `100 mV`
   less bias, the hot sensor bolted right next to them automatically reduces
   the bias spread by `100 mV` too!
2. **Add Emitter Ballast Resistors (`R_e = 0.22–0.47 Ω`, `2–5 W`)** in series
   with each output emitter. Let's check the baby-step self-braking math on
   `0.33 Ω`:
   - At normal idle (`I_q = 0.030 A`), `0.030 A × 0.33 Ω = 0.010 V` (`10 mV` —
     tiny!).
   - If the transistor heats up and tries to surge `10×` higher to `0.300 A`,
     the voltage across `0.33 Ω` jumps to `0.300 A × 0.33 Ω = 0.099 V`
     (`~100 mV`!). That extra `90 mV` lifts the Emitter closer to the Base —
     automatically pinching `V_be` back down and choking off the surge (**local
     thermal negative feedback**)!

### Real Speakers Aren't Pure `8 Ω` Resistors: Voice-Coil Inductance & Zobel Networks

A real `8 Ω` speaker voice coil is a coil of copper wire wrapped around a
magnet: it has DC resistance **`R_e ≈ 6.4 Ω`**, a mechanical bass resonance
peak around **`40–90 Hz`**, and series voice-coil inductance **`L_vc ≈
0.3–1.0 mH`**. Above `20 kHz`, `X_L = 2π f L_vc` makes the speaker look like an
open circuit (`> 50 Ω`), which can destabilize global negative feedback!

That's why nearly every transistor power amp puts a tiny **Zobel (Boucherot)
network (`10 Ω` in series with `100 nF`)** directly across the amplifier output
to ground — keeping the load neatly resistive above `50 kHz` so the amp never
breaks into ultrasonic oscillation!

**Let's check the Zobel math at TWO frequencies so you see why music ignores it
while ultrasonic squeals get squashed!** The capacitor's opposition to AC
(`X_C`, reactance) is `1 / (2π · f · C)`:
```text
At normal audio (f = 1,000 Hz, C = 100 nF = 0.0000001 F):
  X_C  =  1 / (6.2832 × 1,000 × 0.0000001)  =  1,592 Ω!
  1,592 Ω in parallel with an 8 Ω speaker? Music barely notices it exists!

At dangerous ultrasonic oscillation (f = 100,000 Hz):
  X_C  =  1 / (6.2832 × 100,000 × 0.0000001)  =  15.9 Ω!
  Now the 100 nF cap opens up like a highway into the 10 Ω resistor — giving
  the amp a calm ~18 Ω resistive cushion even when the speaker coil climbs to 400 Ω!
```

![Schematic showing a heatsink-mounted Vbe multiplier preventing thermal runaway, 0.33-ohm emitter ballast resistors, a 10-ohm plus 100-nF Zobel stability network, and a real speaker voice-coil model.](../figures/transistor-amp-speaker-zobel-diagram.svg)

---

## 4. How to Power Transistor Amps — With AND Without a Heavy Iron Transformer

Now comes the second half of the puzzle: **where do the DC rails (`+12 V`,
`+24 V`, or `±25 V`) come from?**

> **CRITICAL SAFETY RULE — NEVER USE AN UN-ISOLATED MAINS "TRANSFORMERLESS" SUPPLY FOR AUDIO!**
>
> Beginners sometimes search "transformerless power supply" and find **capacitive
> droppers** or **direct-rectified `120/230 V` wall mains** used inside sealed
> LED light bulbs. **NEVER build one for an audio amplifier!** Without galvanic
> isolation, your amplifier's `0 V` ground sits **live at lethal `120/230 V`
> mains voltage** — touching a guitar string, `3.5 mm` AUX plug, metal volume
> knob, or speaker terminal can be **fatal** (and will explode any phone or
> laptop plugged into it)!
>
> When engineers power modern audio amps **"without a heavy transformer"**,
> they ALWAYS use either an **isolated high-frequency `SMPS`** (which shrinks
> the transformer `100×` while keeping `3,000 V` safety isolation!) or
> **low-voltage batteries / USB-C PD**!

### Four Safe Ways to Power a Transistor Amp

| Power Architecture | Heavy `50/60 Hz` Iron? | Output Rails | Filter Caps Needed | Pros & Trade-Offs |
| --- | :---: | :---: | :---: | --- |
| **1. Linear Iron `PT` + Bridge + Caps** | Yes (`2–6 kg`) | Easy **`±V`** (center tap!) | **Huge (`4,700–22,000 µF`)** | Dead-quiet RF noise, huge peak surge current, simple & repairable; heavy & bulky |
| **2. Isolated `SMPS` Brick / USB-C PD** | **No!** (Tiny `100 kHz` ferrite) | Usually single **`+12..48 V`** (or dual `±V` open-frame) | Small (`470–2,200 µF` local decoupling) | **10× lighter & cheaper**, regulated rails, universal `100–240 V` input; pair with **BTL** or **Cap-Coupled**; keep switching noise away from sensitive mic preamps |
| **3. Batteries (`Li-ion`, `12 V` Car/SLA)** | **No!** | Single `3.7 / 12 / 24 V` (or `2×` packs for `±V`) | Local `470–1,000 µF` | **Zero `50/60 Hz` hum**, portable; pair with **`BTL`** (or Class D) to maximize watts per volt |
| **4. Isolated DC-DC Boost / Inverter** | **No!** (`100+ kHz` toroid) | Converts `12 V` → **`±35 V`**! | Medium (`1,000–4,700 µF`) | How car amps get `100–500 W` from a single `12 V` battery! |

### Why Linear Solid-State Amps Need `10,000 µF` Caps (While Tube Amps Use `47 µF`!)

Remember the reservoir-capacitor ripple formula from [Lab 8](tube-power-supply-sag-junior-guide.md):

```text
C_filter  ≈  I_load / (2 · f_mains · V_ripple_pp)
```

Let's unpack **where that formula comes from** with zero magic! A full-wave
bridge rectifier on `60 Hz` wall power tops up your capacitor **twice per wall
cycle** → `2 × 60 = 120` quick splash refills every second!
- Time between refills: `Δt = 1 second / 120 = 0.00833 seconds` (`8.33 ms`).
- During those `8.33 ms`, the amplifier is drinking steady current `I_load` out
  of the capacitor tank, so the tank's voltage drops by:
  `V_ripple ≈ (I_load × 0.00833) / C_filter`!

Now plug in a `30 W` tube amp (`360 V @ 0.15 A`) side-by-side with a `30 W`
transistor amp (`±24 V @ 2.0 A`) step by step:

```text
1) 30 W Tube Amp (0.15 A out of a 47 µF = 0.000047 F cap):
   V_ripple ≈ (0.15 A × 0.00833 s) / 0.000047 F  =  0.00125 / 0.000047  ≈  26.6 Vpp
   As a fraction of 360 V:  26.6 / 360 = 7.4% (tiny ripple — easily smoothed!)

2) 30 W Transistor Amp with a TOO-SMALL 1,000 µF (0.001 F) cap at 2.0 A:
   V_ripple ≈ (2.0 A × 0.00833 s) / 0.001 F  =  0.01667 / 0.001  ≈  16.7 Vpp!
   (In real SPICE with diode recharge time + copper resistance, ~8.6 Vpp —
    STILL almost 40% of a 22 V rail! Loud 120 Hz buzz + crushed headroom!)

3) 30 W Transistor Amp with a PROPER 10,000 µF (0.010 F) cap at 2.0 A:
   V_ripple ≈ (2.0 A × 0.00833 s) / 0.010 F  =  0.01667 / 0.010  ≈  1.67 Vpp!
   (In SPICE Circuit D below: ~1.07 Vpp — only ~5% ripple! Punchy & silent!)
```

> **Why is the exact SPICE ripple (`~8.6 Vpp` / `~1.07 Vpp`) smaller than the
> quick textbook formula (`16.7 Vpp` / `1.67 Vpp`)?** Because the quick formula
> pretends the capacitor drains for the ENTIRE `8.33 ms` without help. In real
> physics (and in SPICE!), the transformer diodes stay turned ON recharging the
> cap for `2–3 ms` of every `8.33 ms` cycle, so the cap only coasts solo for
> `~5–6 ms`! The quick formula is a built-in conservative safety margin!

- **Tube amp (`0.15 A`, `120 Hz`):** `47 µF` gives `~26 Vpp` (only `7%` of
  `360 V`, then filtered by RC/choke!).
- **Transistor amp (`2.0 A`, `120 Hz`):** `1,000 µF` would suffer a brutal
  **`~12–16 Vpp` sawtooth ripple** (`50%+` of the `+24 V` rail!) — causing loud
  `120 Hz` buzz and collapsing headroom! Stepping up to **`10,000 µF` per rail**
  cuts ripple to **`~1.5 Vpp`** (`~6%`) so the amp stays punchy and silent!

![Zoomed speaker waveform comparing pure Class B crossover distortion against 2-diode Class AB on the left, and solid-state 120 Hz power-rail ripple across 1000 uF, 4700 uF, 10000 uF, and regulated SMPS on the right.](../figures/transistor-amp-crossover-ripple-plot.svg)

### How `SMPS` Bricks Eliminate Heavy Iron Safely (Faraday's Law Trick!)

In [Lab 19](tube-output-power-transformer-junior-guide.md) we met Faraday's
transformer core equation: **`A_core ∝ V / (f · N · B_max)`**. A wall-powered
linear transformer is stuck at **`f = 50/60 Hz`**, so it needs kilograms of
laminated iron steel.

An **isolated Switch-Mode Power Supply (`SMPS`)** — like a `24 V / 4 A` laptop
brick or `20 V` USB-C PD charger — rectifies mains to DC first, chops it with a
MOSFET at **`f = 100,000 Hz`** (`~1,700×` faster!), and passes it through a
**thumb-sized ferrite safety transformer** with `3 kV` reinforced insulation!
Plug a **`24 V / 3 A` isolated SMPS brick** into a **`BTL` amplifier** and you
get **`~26 W RMS` into `8 Ω`** with:
- **Zero Output Transformer (`OPT`)**,
- **Zero bulky `2,200 µF` output capacitor**, and
- **Zero heavy `50/60 Hz` iron power transformer!**

![Three safe ways to power a transistor amplifier comparing a linear 50/60 Hz iron PT with 10,000 uF caps, an isolated 100 kHz SMPS brick with BTL, and battery power, plus a safety warning against un-isolated mains droppers.](../figures/transistor-amp-power-options-diagram.svg)

### How to Get `±V` Split Rails From a Single Battery or SMPS Brick

1. **Best choice for speakers (`> 2 W`):** **Don't make split rails at all!**
   Use **Bridge-Tied Load (`BTL`)** (`4×` power, no output cap!) or
   **Single-Supply Cap-Coupled** (`C_out`).
2. **Two identical batteries/bricks in series:** Wire two isolated `12 V`
   batteries (or two *fully isolated* floating `12 V` SMPS bricks) in series
   and call their middle junction **`0 V` Ground** → instant rock-solid
   **`±12 V`**!
3. **Buffered Virtual Ground (Headphones & Preamps ONLY — `< 100 mA`):** A
   `10 kΩ / 10 kΩ` resistor divider buffered by an op-amp/rail-splitter IC
   (`TLE2426`) or complementary BJT buffer creates a synthetic `Vcc/2` ground
   for `32–300 Ω` headphones. **Never** use a bare resistor divider as a
   speaker ground — pulling `1 A` of speaker current through `10 kΩ` instantly
   collapses the virtual ground!

### Efficiency & The `40.5%` Worst-Case Heat Surprise

Never size a Class AB heatsink from full-power clipping! Look at the right
panel of the figure above.

**Kitchen-Table Analogy — A Partly Open Garden Faucet:** A Class AB transistor
acts like a variable water valve between the `+24 V` pipe and the `8 Ω` speaker:
- **Valve Closed (Silent, `0%` volume):** Big pressure (`24 V`) sits behind the
  valve, but **almost zero water flows** → `24 V × 0.03 A = 0.7 W` heat (cold!).
- **Valve Wide Open (Full Blast Peak, `100%` volume):** Huge water flows (`2.7 A`),
  but the valve is wide open so almost ALL pressure goes to the speaker (`22 V`)
  and **barely any pressure drops across the valve (`2 V`)** → surprisingly cool!
- **Valve Half-Cracked (`~40.5%` Power — Medium-Loud Living-Room Volume!):**
  The valve holds back **half the pressure (`~12 V`)** *at the exact same time*
  **heavy current (`~1.5 A`)** squeezes through it → maximum friction & heat!

Let's plug `±24 V` into `8 Ω` with baby-step arithmetic!
```text
Step 1: Square the rail voltage:      V_rail²  = 24 × 24 = 576
Step 2: Multiply by 2:                2 × 576  = 1,152
Step 3: Compute π² × R_spk:           9.8696 × 8 = 78.96
Step 4: Divide!  P_diss_max (pair) =  1,152 / 78.96 = 14.59 W total!
Step 5: Split evenly across NPN + PNP: 14.59 / 2 = 7.30 W PER transistor!
```

- **Idle (`0 W` out):** Both transistors carry only `~35 mA` → cool (`~1.7 W`).
- **Peak Heat (`~40.5%` of max ideal sine power, `V_pk = (2/π) · V_rail`):**
  The transistor is dropping big voltage *while* carrying heavy current! Total
  heat across the pair hits its mathematical maximum:
  ```text
  P_diss_max (both transistors)  =  2 · V_rail² / (π² · R_spk)  ≈  0.405 × P_max_ideal
  ```
  On `±24 V` into `8 Ω`, peak heat is **`~14.6 W` total** (`~7.3 W` per
  transistor) right around **`~14.6 W` output** (`50%` efficiency)!
- **Full clean volume (`~30 W` out):** Efficiency climbs toward **`π/4 = 78.5%`**
  so heat actually *drops* to `~11.8 W`!
- **Heatsink rule:** Keep silicon junction temperature `T_j` safely below
  `120 °C` (absolute max is typically `150 °C`):
  ```text
  T_j  =  T_ambient + P_per_transistor × (R_θJC + R_θCS + R_θSA)
  ```
  **Baby-Step Heatsink Check (`7.3 W` per transistor in a `25 °C` room):**
  - *Thermal resistance chain* = Junction-to-Case (`R_θJC = 1.5 °C/W`, inside
    the transistor) + Case-to-Sink (`R_θCS = 0.5 °C/W`, mica pad + paste) +
    Sink-to-Air (`R_θSA = 3.0 °C/W`, medium aluminum finned heatsink).
  - Total blanket thickness = `1.5 + 0.5 + 3.0 = 5.0 °C/W`.
  - Temperature rise = `7.3 W × 5.0 °C/W = +36.5 °C`.
  - Final core temperature: **`T_j = 25 °C + 36.5 °C = 61.5 °C`** — super safe!
  - *What if you forget the heatsink completely?* A bare `TO-220` transistor in
    still air has `R_θJA ≈ 62 °C/W` → `25 + (7.3 × 62) = 477 °C`! It melts
    inside `10` seconds!
- **Why Class D runs tiny & cool:** Instead of acting like variable resistors
  (Class AB), **Class D** switches MOSFETs fully ON (`R_ds(on) < 0.05 Ω`) or
  fully OFF at `300–500 kHz` (PWM) and smooths the pulses with a tiny `10–22 µH`
  LC filter — hitting **`88–93%` efficiency** (`< 3.8 W` heat at `30 W` out!)
  so it runs off small `24 V` bricks or battery packs with almost no heatsink!

---

## What If I Change a Part? (5 Concrete Everyday Scenarios & What You Actually Hear)

Real learning clicks the moment you ask *"Okay, what happens if I accidentally
grab the wrong part from my bench drawer?"* Here are five classic real-world
experiments — **healthy sweet spot → beginner mistake & exact sound → 1-step
fix**:

### Scenario 1: Grabbing a Tiny `C_out` (`100 µF` Instead of `2,200 µF`) on a Single-Supply Amp
- **Healthy Sweet Spot (`C_out = 2,200 µF` into `8 Ω`):** Bass extends cleanly
  down to `9 Hz`. Kick drums hit you in the chest and bass guitar sounds warm
  and full.
- **Classic Mistake (`C_out = 100 µF`):** You wire up a small `100 µF` cap
  because it looked neat and compact on your breadboard.
- **What You Actually Hear:** Instantly **thin, hollow, tinny "AM clock-radio"
  sound!** Every bass note below `199 Hz` drops away steeply (`40 Hz` is
  crushed by `−13 dB` — less than a quarter of normal voltage!).
- **1-Step Fix:** Swap `C_out` up to **`2,200 µF`** for an `8 Ω` speaker (or
  **`4,700 µF`** for a `4 Ω` speaker) — and double-check that the **`+` leg**
  points toward the amplifier's `+Vcc / 2` output and the **`−` stripe** points
  toward the speaker!

### Scenario 2: Leaving Out the 2 Bias Diodes (Accidental Pure Class B)
- **Healthy Sweet Spot (`D1 + D2` in place, `I_q ≈ 30 mA`):** `0.03%` THD —
  whisper-quiet acoustic guitar tails fade smoothly into black silence.
- **Classic Mistake:** You simplify the breadboard by wiring `QNA` Base and
  `QPA` Base straight together to save two diodes.
- **What You Actually Hear:** At loud volume it sounds weirdly edgy; then you
  turn the knob **down** for late-night listening and it gets **HORRIBLY worse
  — raspy, gritty, buzzy "ripped paper" distortion** riding on every soft note
  (`6.46%` THD!), and quiet tails chop out completely!
- **1-Step Fix:** Put **`D1` and `D2`** (e.g., `1N4148` or `1N4001`) right back
  in series between the two bases with bias resistors (`RBIAS1`, `RBIAS2`)
  feeding `~10–40 mA` through them!

### Scenario 3: Undersizing Linear Power-Supply Caps (`1,000 µF` Instead of `10,000 µF`)
- **Healthy Sweet Spot (`10,000 µF` per rail on `±24 V / 2 A`):** Ripple is a
  gentle `~1.07 Vpp` (`~5%`). Bass hits feel punchy, deep, and dead silent
  between songs.
- **Classic Mistake:** You reuse `1,000 µF` caps from a small `1 W` project on
  a `30 W` linear power amp.
- **What You Actually Hear:** A loud, gritty **`120 Hz` (or `100 Hz` in Europe)
  buzz/hum** whenever music plays loudly, plus the bass sounds **flabby and
  crushed** because the `8.6 Vpp` sawtooth ripple slashes your clean peak
  headroom every single `8.3 ms`!
- **1-Step Fix:** Upgrade to **`10,000 µF`** (or two `4,700 µF` caps in
  parallel per rail) rated at least `1.3×` the no-load DC rail voltage (e.g.,
  `35 V` or `50 V` caps for `±24 V`) — OR switch to a regulated isolated `SMPS`
  brick!

### Scenario 4: Mounting the Bias Diodes Far Away From the Hot Heatsink
- **Healthy Sweet Spot:** Bias diodes (or `V_be` multiplier transistor) are
  glued/bolted right onto the same aluminum heatsink as `QNA` and `QPA`, paired
  with `0.33 Ω` emitter ballast resistors. Idle current stays rock-steady all
  evening!
- **Classic Mistake:** You leave `D1` and `D2` standing up in cool air on the
  circuit board while `QNA` and `QPA` sit on the heatsink.
- **What You Actually Hear:** For the first two minutes the amp sounds awesome!
  Then as the heatsink warms up, idle current climbs higher and higher... the
  heatsink gets too hot to touch even when you pause the music... and suddenly
  **SNAP!** The power-supply fuse blows (or the transistors short out with a
  loud **THUMP!**).
- **1-Step Fix:** Physically thermally bond the bias diodes or `V_be`
  multiplier transistor to the power heatsink with thermal paste/epoxy AND keep
  those `0.33 Ω` emitter resistors in place!

### Scenario 5: Grounding One Speaker Wire on a `BTL` Amp (or Wiring a `4 Ω` Speaker to an `8 Ω`-Rated `BTL` Stage)
- **Healthy Sweet Spot:** Speaker floats cleanly between `btl_a` and `btl_b`,
  neither wire touches ground, and each half sees `8 Ω / 2 = 4 Ω`.
- **Classic Mistake:** You connect the speaker's black wire to chassis ground
  (like a normal single-ended stereo!) instead of `btl_b`.
- **What You Actually Hear:** Either an instant loud **POP** followed by
  complete silence (protection tripped!), or Amp B immediately overheats and
  burns up because its `+6.0 V` idle output is dead-shorted straight to `0 V`!
  (Similarly, hooking a `4 Ω` speaker to an `8 Ω`-only `BTL` amp forces each
  half to fight a brutal `2 Ω` load, triggering rapid thermal shutdown!)
- **1-Step Fix:** Keep `BTL` speaker wires **100% isolated from ground and from
  the other stereo channel**, and check the amp's datasheet for its minimum
  bridged speaker rating (`8 Ω` vs. `4 Ω`).

---

## 5. Guided Exercises in the Interactive Workbench

Open [transistor-amp-speaker-power-lab.html](../interactive/transistor-amp-speaker-power-lab.html)
and click through all five guided stories:

1. **Class B Crossover Notch vs. Class AB (`Story 1`):** Start on `±15 V`
   Direct OTL in **Pure Class B** and watch the ugly flat dead-zone step carve
   every zero crossing (`THD > 6%`). Click **Class AB (2-Diode Bias)** and
   watch the wave snap glass-smooth!
2. **Single-Supply `12 V` Cap-Coupled Bass Limit (`Story 2`):** Switch to
   **Single-Supply (`+12 V`) + `C_out`**. Drag `C_out` from `2,200 µF` down to
   `100 µF` and watch deep `50 Hz` bass vanish as `f_low` climbs to `199 Hz`!
3. **`BTL` Magic — `4×` Power on ONE `24 V` Brick (`Story 3`):** Switch to
   **Bridge-Tied Load (`BTL`)** on `+24 V`. Watch Amp A and Amp B push-pull in
   opposite phase so the speaker gets **`~26 W RMS`** with **`0.00 V DC`** and
   **no output capacitor**!
4. **Why Solid-State Amps Need `10,000 µF` Caps (`Story 4`):** Open Tab 2
   (**Power & Thermal Sizer**) on **Linear Iron `PT`** (`±24 V` at `2 A`). Drop
   `C_filter` from `10,000 µF` to `1,000 µF` and watch brutal `120 Hz` sawtooth
   ripple crush the DC rail!
5. **The `40.5%` Class AB Heat Trap vs. `SMPS` + Class D (`Story 5`):** Sweep
   output loudness across `0–30 W` on `±24 V` Class AB — watch junction
   temperature peak at **halfway volume (`~14.6 W` out)**, then switch to
   **Isolated `SMPS` + Class D** and watch heat plummet `4×`!

---

## 6. Run All Four Circuits in SPICE & C#

Every netlist below uses **pure standard SPICE** (core `SpiceSharp-Parser`, no
extra packages needed) and is automatically verified in the repository test
suite.

### A. Pure Class B vs. 2-Diode Class AB Direct-Coupled OTL (`±15 V` into `8 Ω`, No OPT, No Cap!)

Compares two side-by-side complementary emitter followers driving `8 Ω`
speakers directly on `±15 V` rails: `out_b` ties both bases together (pure
Class B crossover notch), while `out_ab` adds two bias diodes (`D1`, `D2`) and
emitter ballast resistors (`0.33 Ω`):

```spice
Class B vs Class AB Complementary OTL Speaker Stage (+/-15 V, 8 Ohm)
* Symmetric split power rails (+15 V and -15 V -> 0 V midpoint, no OPT, no Cout!)
VP vcc 0 15
VN 0 vee 15
VIN in 0 SIN(0 6 1k)

* --- Stage 1: Pure Class B (bases tied together -> +/-0.65 V dead-zone notch!) ---
QNB vcc in eb_n QN_PWR
QPB vee in eb_p QP_PWR
REB1 eb_n out_b 0.33
REB2 eb_p out_b 0.33
RSPK_B out_b 0 8

* --- Stage 2: Diode-Biased Class AB (2 silicon diodes + 0.33 Ohm ballast) ---
RBIAS1 vcc b_top 330
D1 b_top in DBIAS
D2 in b_bot DBIAS
RBIAS2 b_bot vee 330
QNA vcc b_top ea_n QN_PWR
QPA vee b_bot ea_p QP_PWR
REA1 ea_n out_ab 0.33
REA2 ea_p out_ab 0.33
RSPK_AB out_ab 0 8

.MODEL QN_PWR NPN(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05 CJE=80p CJC=40p TF=10n)
.MODEL QP_PWR PNP(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05 CJE=80p CJC=40p TF=10n)
.MODEL DBIAS  D(IS=1e-12 N=1.0 RS=0.5)

.TRAN 10u 5m 0 10u
.FOUR 1k V(out_b) V(out_ab)
.MEAS TRAN vrms_b  RMS V(out_b)  FROM=2m TO=5m
.MEAS TRAN vrms_ab RMS V(out_ab) FROM=2m TO=5m
.MEAS TRAN dc_ab   AVG V(out_ab) FROM=2m TO=5m
.END
```

Expect `dc_ab ≈ 0.00 V` (zero DC across the speaker with no capacitor or
transformer!), `vrms_ab ≈ 3.99 Vrms` (`~2.0 W` into `8 Ω`), and look at `.FOUR`:
pure Class B produces **`~6.46%` THD** (sharp odd crossover harmonics), while
adding just two cheap diodes slashes Class AB distortion down to **`~0.03%`
THD** — more than a **`200×` reduction**!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Circuit A) (click to expand)</strong></summary>

Never read a SPICE netlist before? Every line simply names a part (`V` = power
or signal source, `R` = resistor, `D` = diode, `Q` = transistor), lists the
wire names ("nodes") its legs plug into, and gives its size! Note: node **`0`**
is ALWAYS **`0 V` Ground**, and BJT pins ALWAYS go in **`Collector Base Emitter`**
order!

- `VP vcc 0 15` → A steady `+15 V` battery with `+` at wire `vcc` and `−` at ground (`0`).
- `VN 0 vee 15` → A second `15 V` battery wired *upside down* (`+` at ground `0`, `−` at `vee`) so wire `vee` sits at **`−15 V`**! Together `VP` and `VN` create our `±15 V` split-rail supply.
- `VIN in 0 SIN(0 6 1k)` → Our musical test tone on wire `in`: a sine wave centered at `0 V`, swinging `±6 V` peak, `1,000` times per second (`1 kHz`).
- `QNB vcc in eb_n QN_PWR` & `QPB vee in eb_p QP_PWR` → **Stage 1 (Pure Class B):** Notice BOTH transistors plug their middle leg (Base) straight into `in` with ZERO diodes between them! `QNB` pulls power from `vcc (+15 V)` to emitter `eb_n`; `QPB` pulls power from `vee (−15 V)` to emitter `eb_p`.
- `REB1 eb_n out_b 0.33` & `REB2 eb_p out_b 0.33` → Tiny `0.33 Ω` emitter ballast safety resistors joining both emitters at speaker node `out_b`.
- `RSPK_B out_b 0 8` → Our `8 Ω` test speaker for Stage 1, wired straight from `out_b` to ground (`0`).
- `RBIAS1 vcc b_top 330` & `RBIAS2 b_bot vee 330` → **Stage 2 (Class AB):** Top and bottom bias resistors feeding steady trickle current through the two bias diodes!
- `D1 b_top in DBIAS` & `D2 in b_bot DBIAS` → The two magic `~0.65 V` silicon bias diodes! `D1` lifts `b_top` by `+0.65 V` above `in`; `D2` lowers `b_bot` by `−0.65 V` below `in` — completely erasing the `1.3 V` dead zone!
- `QNA vcc b_top ea_n QN_PWR` & `QPA vee b_bot ea_p QP_PWR` → Our pre-warmed Class AB `NPN` + `PNP` tag-team driving emitters `ea_n` and `ea_p`.
- `REA1 ea_n out_ab 0.33`, `REA2 ea_p out_ab 0.33`, `RSPK_AB out_ab 0 8` → Ballast resistors meeting at `out_ab` and driving our second `8 Ω` speaker directly!
- `.MODEL QN_PWR NPN(...)` & `.MODEL QP_PWR PNP(...)` → Recipe cards defining matched power transistors: `BF=100` means `100×` current gain; `VAF=80` sets realistic Early voltage; `RB=0.5`, `RE=0.05` add real internal silicon resistances; `CJE/CJC/TF` model high-speed switching capacitances.
- `.MODEL DBIAS D(IS=1e-12 N=1.0 RS=0.5)` → Recipe card for our matching silicon bias diodes (`IS=1e-12` matches the transistor junctions so idle current settles cleanly around `~30 mA`!).
- `.TRAN 10u 5m 0 10u` → "Press PLAY and record the voltage waves for `5 ms` (`5` full cycles of `1 kHz`), taking snapshots every `10 µs`!"
- `.FOUR 1k V(out_b) V(out_ab)` → "Measure how pure the `1 kHz` wave is at both speakers and print the exact `% THD`!"
- `.MEAS TRAN vrms_b / vrms_ab / dc_ab ... FROM=2m TO=5m` → Automatically measures RMS loudness and steady DC offset over the last `3 ms` (skipping the first `2 ms` start-up!).
- `.END` → Tells SPICE "That's the whole circuit — run it!"

</details>

### B. Single-Supply (`+12 V`) Cap-Coupled OTL — Sweeping `C_out` Bass Cutoff (`.STEP` + `.AC`)

Biases a complementary Class AB emitter follower at `+6.0 V` (`Vcc / 2`) on a
single `+12 V` rail, then sweeps `C_out` through `100 µF`, `470 µF`, and
`2,200 µF` into an `8 Ω` speaker:

```spice
Single-Supply (+12 V) Cap-Coupled OTL Bass Cutoff Sweep
.PARAM cout=470u
VCC vcc 0 12
VIN in 0 DC 0 AC 1

* Symmetric bias network sets idle midpoint at exactly +6.0 V (Vcc / 2)
RBIAS1 vcc b_top 470
D1 b_top mid_b DBIAS
D2 mid_b b_bot DBIAS
RBIAS2 b_bot 0 470
CIN in mid_b 100u

* Complementary emitter-follower buffer
Q1 vcc b_top e1 QN_PWR
Q2 0   b_bot e2 QP_PWR
RE1 e1 amp_out 0.33
RE2 e2 amp_out 0.33

* Output coupling capacitor blocks +6.0 V DC while passing audio to 8 Ohm speaker
COUT amp_out spk {cout}
RSPK spk 0 8

.MODEL QN_PWR NPN(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
.MODEL QP_PWR PNP(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
.MODEL DBIAS  D(IS=1e-12 N=1.0 RS=0.5)

.STEP PARAM cout LIST 100u 470u 2200u
.AC DEC 25 5 20k
.MEAS AC spk_1k   FIND VM(spk) AT=1k
.MEAS AC spk_40hz FIND VM(spk) AT=40
.END
```

Compare `spk_40hz` against the `1 kHz` midband gain (`~0.86 V/V`) across the
three `.STEP` runs: with `100 µF` (`f_low ≈ 199 Hz`), `40 Hz` bass is crushed
down to **`~0.19 V/V` (`−13 dB`!)**; with `470 µF` (`f_low ≈ 42 Hz`) it sits
right near the **`−3 dB` corner (`~0.61 V/V`)**; and with `2,200 µF`
(`f_low ≈ 9 Hz`), `40 Hz` stays full-strength at **`~0.82 V/V` (`−0.4 dB`)**!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Circuit B) (click to expand)</strong></summary>

- `.PARAM cout=470u` → Creates a swappable variable named `cout` (default `470 µF`) so SPICE can automatically plug in different capacitors during `.STEP`!
- `VCC vcc 0 12` → ONE single `+12 V` power rail (like a car battery or wall-wart — NO negative rail!).
- `VIN in 0 DC 0 AC 1` → An AC frequency-sweep test generator (`1 V` amplitude) used for `.AC` frequency-response plotting.
- `RBIAS1 vcc b_top 470`, `D1 b_top mid_b DBIAS`, `D2 mid_b b_bot DBIAS`, `RBIAS2 b_bot 0 470` → Because `RBIAS1` (`470 Ω` to `+12 V`) and `RBIAS2` (`470 Ω` to `0 V`) are twins, they form a symmetric midpoint divider that parks `mid_b` right at **`+6.0 V`** (`12 V / 2`) while `D1` and `D2` bias `Q1` and `Q2` into smooth Class AB!
- `CIN in mid_b 100u` → Input coupling cap (`100 µF`): lets AC music enter `mid_b` while blocking the `+6.0 V` DC bias from leaking backward into `VIN`!
- `Q1 vcc b_top e1 QN_PWR` & `Q2 0 b_bot e2 QP_PWR` → Notice `Q2`'s collector plugs into `0` (ground) instead of a negative rail — it pulls downward toward `0 V`!
- `RE1 e1 amp_out 0.33` & `RE2 e2 amp_out 0.33` → Emitter ballast resistors meeting at `amp_out` (which idles at **`+6.0 V DC`**!).
- `COUT amp_out spk {cout}` → **The Star of the Show!** The big output capacitor sitting between `amp_out` (`+6.0 V DC`) and the speaker (`spk` = `0.0 V DC`). Curly braces `{cout}` tell SPICE to substitute `100u`, `470u`, and `2200u`!
- `RSPK spk 0 8` → Our `8 Ω` loudspeaker.
- `.STEP PARAM cout LIST 100u 470u 2200u` → Tells SPICE: *"Run the whole simulation THREE times automatically — first with `100 µF`, then `470 µF`, then `2,200 µF`!"*
- `.AC DEC 25 5 20k` → Sweeps frequency smoothly from deep sub-bass (`5 Hz`) up to treble (`20,000 Hz`), testing `25` points per 10× frequency jump (decade).
- `.MEAS AC spk_1k FIND VM(spk) AT=1k` & `spk_40hz ... AT=40` → Measures the exact AC voltage magnitude (`VM`) reaching the speaker at midrange (`1,000 Hz`) vs. deep bass (`40 Hz`)!

</details>

### C. Single-Supply `+12 V` Cap-Coupled vs. Bridge-Tied Load (`BTL` — `4×` Power, Zero Cap!)

Compares two outputs powered from the **exact same single `+12 V` battery** at
`3.5 Vpk` drive: a single-ended cap-coupled `8 Ω` speaker (`spk_se`) vs. a
`BTL` `8 Ω` speaker wired directly between opposing outputs `btl_a` and `btl_b`:

```spice
Single-Supply (+12 V) Cap-Coupled vs Bridge-Tied Load (BTL, 4x Power!)
VCC vcc 0 12

* Opposite-phase audio drives centered at +6.0 V (Vcc / 2)
VDRIVE_P in_p 0 SIN(6 3.5 1k)
VDRIVE_N in_n 0 SIN(6 -3.5 1k)

* --- Single-Ended Cap-Coupled Stage (needs 2200 uF Cout!) ---
RS1 vcc bs_t 150
DS1 bs_t in_p DBIAS
DS2 in_p bs_b DBIAS
RS2 bs_b 0 150
QS1 vcc bs_t es1 QN_PWR
QS2 0   bs_b es2 QP_PWR
RES1 es1 se_out 0.33
RES2 es2 se_out 0.33
COUT se_out spk_se 2200u IC=6
RSPK_SE spk_se 0 8

* --- Bridge-Tied Load (BTL) Half A (+drive) & Half B (-drive), NO Cout! ---
RA1 vcc ba_t 150
DA1 ba_t in_p DBIAS
DA2 in_p ba_b DBIAS
RA2 ba_b 0 150
QA1 vcc ba_t ea1 QN_PWR
QA2 0   ba_b ea2 QP_PWR
REA1 ea1 btl_a 0.33
REA2 ea2 btl_a 0.33

RB1 vcc bb_t 150
DB1 bb_t in_n DBIAS
DB2 in_n bb_b DBIAS
RB2 bb_b 0 150
QB1 vcc bb_t eb1 QN_PWR
QB2 0   bb_b eb2 QP_PWR
REB1 eb1 btl_b 0.33
REB2 eb2 btl_b 0.33

* Speaker floats directly between btl_a and btl_b (0 V DC, zero output cap!)
RSPK_BTL btl_a btl_b 8

.MODEL QN_PWR NPN(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
.MODEL QP_PWR PNP(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
.MODEL DBIAS  D(IS=1e-12 N=1.0 RS=0.5)

.TRAN 10u 5m 0 10u UIC
.MEAS TRAN se_vrms  RMS V(spk_se)        FROM=2m TO=5m
.MEAS TRAN btl_vrms RMS V(btl_a, btl_b)  FROM=2m TO=5m
.MEAS TRAN btl_dc   AVG V(btl_a, btl_b)  FROM=2m TO=5m
.END
```

Check the numbers: `btl_dc ≈ 0.00 V` (zero DC across the bridged speaker with
no output cap!), `se_vrms ≈ 2.30 Vrms` (`~0.66 W`), and `btl_vrms ≈ 4.36 Vrms`
(`~2.37 W`) — delivering **`~3.6×` the output power** (`4×` ideal minus the
extra drop across each half's `0.33 Ω` emitter ballast under `2×` current!)
from the exact same `+12 V` rail!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Circuit C) (click to expand)</strong></summary>

- `VCC vcc 0 12` → ONE shared `+12 V` single-supply rail feeding BOTH the single-ended amp and the bridged `BTL` amp so the race is 100% fair!
- `VDRIVE_P in_p 0 SIN(6 3.5 1k)` → Positive-phase music sitting on a `+6 V` DC pedestal, swinging `±3.5 V` (`+2.5 V` to `+9.5 V`).
- `VDRIVE_N in_n 0 SIN(6 -3.5 1k)` → Notice the **minus sign (`-3.5`)**! Exact upside-down mirror image: whenever `in_p` climbs to `+9.5 V`, `in_n` drops to `+2.5 V`!
- `RS1..QS2..RES2` → **Single-Ended Reference Amp:** Identical `150 Ω` bias resistors, `2` bias diodes (`DS1`, `DS2`), `QN_PWR/QP_PWR` pair, and `0.33 Ω` ballasts driving `se_out`.
- `COUT se_out spk_se 2200u IC=6` → Giant `2,200 µF` output cap required to block the `+6 V` DC! **`IC=6`** ("Initial Condition = `6 V`") tells SPICE *"Start the cap already charged to `6 V` so we don't have to wait through the turn-on THUMP!"*
- `RSPK_SE spk_se 0 8` → Single-ended speaker wired to ground (`0`).
- `RA1..QA2..REA2` → **BTL Half A:** Driven by normal phase `in_p`, creating output wire `btl_a`.
- `RB1..QB2..REB2` → **BTL Half B:** Driven by upside-down phase `in_n`, creating output wire `btl_b`.
- `RSPK_BTL btl_a btl_b 8` → **Look closely!** Instead of `0` (ground), the bridged `8 Ω` speaker wires directly between `btl_a` and `btl_b` with **NO output capacitor at all**!
- `.TRAN 10u 5m 0 10u UIC` → **`UIC`** ("Use Initial Conditions") honors our `IC=6` pre-charge on `COUT` at `t = 0`.
- `.MEAS TRAN btl_vrms RMS V(btl_a, btl_b)` & `btl_dc AVG V(btl_a, btl_b)` → Writing `V(btl_a, btl_b)` tells SPICE to place the red multimeter probe on `btl_a` and the black probe on `btl_b` (`V(btl_a) − V(btl_b)`), measuring the exact differential voltage the floating speaker feels!

</details>

### D. Linear Split-Rail Power Supply Ripple (`18–0–18 Vrms` → `±24 V` at `2 A` Load, `.STEP` `C_filter`)

Simulates a classic center-tapped `18–0–18 Vrms` (`60 Hz`) bridge rectifier
powering a `±24 V` transistor amplifier drawing `~2 A` per rail (`12 Ω` load
each) and sweeps the filter capacitors across `1,000 µF`, `4,700 µF`, and
`10,000 µF`:

```spice
Split-Rail Transistor Amp PSU (+/-24 V @ 2 A): Why You Need 10,000 uF Filter Caps!
.PARAM cfilt=4700u
* 18-0-18 Vrms (25.46 Vpk per half) center-tapped transformer secondary + 0.25 Ohm copper DCR
VSEC1 ac_a 0 SIN(0 25.46 60)
VSEC2 0 ac_b SIN(0 25.46 60)
RSEC1 ac_a br_a 0.25
RSEC2 ac_b br_b 0.25

* Full-wave bridge produces simultaneous +V (vp) and -V (vn) rails around center-tap 0 V!
D1 br_a vp DRECT
D2 br_b vp DRECT
D3 vn br_a DRECT
D4 vn br_b DRECT

* Reservoir filter capacitors + ~2 A steady load on each rail
CP vp 0 {cfilt} IC=22
CN 0 vn {cfilt} IC=22
RLP vp 0 12
RLN vn 0 12

.MODEL DRECT D(IS=1e-8 RS=0.05 N=1.5)
.STEP PARAM cfilt LIST 1000u 4700u 10000u
.TRAN 0.2m 100m 50m 0.2m UIC
.MEAS TRAN vp_avg    AVG V(vp)    FROM=50m TO=100m
.MEAS TRAN vn_avg    AVG V(vn)    FROM=50m TO=100m
.MEAS TRAN vp_ripple PP  V(vp)    FROM=50m TO=100m
.MEAS TRAN sec_peak  MAX I(RSEC1) FROM=50m TO=100m
.END
```

Watch `vp_ripple` collapse as you add capacitance: at `1,000 µF`, the `~2 A`
load carves a huge **`~8.6 Vpp` sawtooth ripple** (`120 Hz` buzz!); at
`4,700 µF` it drops to **`~2.25 Vpp`**; and at **`10,000 µF`** it settles down
to a tight **`~1.07 Vpp`** while `vp_avg ≈ +21.9 V` and `vn_avg ≈ −21.9 V`!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Circuit D) (click to expand)</strong></summary>

- `.PARAM cfilt=4700u` → Swappable filter capacitor variable we'll sweep across `1,000 µF`, `4,700 µF`, and `10,000 µF`.
- `VSEC1 ac_a 0 SIN(0 25.46 60)` & `VSEC2 0 ac_b SIN(0 25.46 60)` → Models an `18–0–18 Vrms` center-tapped `60 Hz` transformer secondary! Why **`25.46`**? Because `18 Vrms × √2 (1.4142) = 25.46 Vpk`! Notice node `0` sits right in the middle (the center tap!).
- `RSEC1 ac_a br_a 0.25` & `RSEC2 ac_b br_b 0.25` → Models the real `0.25 Ω` copper-wire resistance inside the iron transformer winding (crucial — without it, ideal current spikes would look unrealistically gigantic!).
- `D1 br_a vp DRECT` & `D2 br_b vp DRECT` → Top two diodes of the full-wave bridge: whichever side (`br_a` or `br_b`) swings positive pushes refill current INTO the `+` rail (`vp`)!
- `D3 vn br_a DRECT` & `D4 vn br_b DRECT` → Bottom two diodes of the bridge: whichever side swings negative pulls refill current OUT OF the `−` rail (`vn`)! One 4-diode bridge + center tap builds BOTH `+22 V` and `−22 V` at once!
- `CP vp 0 {cfilt} IC=22` & `CN 0 vn {cfilt} IC=22` → Our giant bathtub storage capacitors on the `+` and `−` rails, pre-charged to `22 V` (`IC=22`) so we measure steady running ripple immediately.
- `RLP vp 0 12` & `RLN vn 0 12` → `12 Ω` load resistors simulating a loud `30 W` amp drawing `~22 V / 12 Ω ≈ 1.83 A` steadily from each rail!
- `.MODEL DRECT D(IS=1e-8 RS=0.05 N=1.5)` → Rugged high-current silicon rectifier diode model (like `1N5402` or a `6 A` bridge pack).
- `.STEP PARAM cfilt LIST 1000u 4700u 10000u` → Runs the PSU simulation three times so you can watch ripple shrink dramatically as your capacitor "bathtub" grows!
- `.TRAN 0.2m 100m 50m 0.2m UIC` → Runs for `100 ms` (`6` full `60 Hz` wall cycles) and records the clean settled second half (`50 ms` to `100 ms`).
- `.MEAS TRAN vp_avg / vn_avg / vp_ripple / sec_peak` → Prints the average `+V` and `−V` DC rail voltages, the exact peak-to-peak (`PP`) ripple buzz on `+V`, and the sharp peak surge current (`MAX I(RSEC1)`) gulped from the transformer!

</details>

### C# Quickstart: Verify Class B vs. Class AB Crossover THD in 20 Lines

```csharp
using System;
using System.Linq;
using SpiceSharpParser;

const string netlist = """
    Class B vs Class AB Crossover Check
    VP vcc 0 15
    VN 0 vee 15
    VIN in 0 SIN(0 6 1k)
    QNB vcc in eb_n QN_PWR
    QPB vee in eb_p QP_PWR
    REB1 eb_n out_b 0.33
    REB2 eb_p out_b 0.33
    RSPK_B out_b 0 8
    RBIAS1 vcc b_top 330
    D1 b_top in DBIAS
    D2 in b_bot DBIAS
    RBIAS2 b_bot vee 330
    QNA vcc b_top ea_n QN_PWR
    QPA vee b_bot ea_p QP_PWR
    REA1 ea_n out_ab 0.33
    REA2 ea_p out_ab 0.33
    RSPK_AB out_ab 0 8
    .MODEL QN_PWR NPN(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
    .MODEL QP_PWR PNP(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
    .MODEL DBIAS  D(IS=1e-12 N=1.0 RS=0.5)
    .TRAN 10u 5m 0 10u
    .FOUR 1k V(out_b) V(out_ab)
    .END
    """;

var result = SpiceCompiler.CompileText(netlist);
foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

foreach (var report in result.Model.FourierAnalyses)
    Console.WriteLine($"{report.SignalName}: THD = {report.TotalHarmonicDistortionPercent:F2}%");
```

**What those 20 lines of C# do (plain English):**
1. `const string netlist = """...""";` stores our exact Circuit A netlist right inside a C# raw string literal.
2. `SpiceCompiler.CompileText(netlist)` parses the SPICE text and builds a live `SpiceSharp` circuit plus simulation plan (`result.Model`).
3. `foreach (var sim in result.Model.Simulations) sim.Execute(...)` runs the `5 ms` transient simulation and automatic `.FOUR` distortion analyzer.
4. `foreach (var report in result.Model.FourierAnalyses)` prints both `% THD` scores straight to your console — proving in milliseconds that adding `D1` and `D2` drops distortion from `~6.46%` down to `~0.03%`!

---

## 7. Wait, I'm Still Confused! (Honest Beginner Q&A)

Every single question below comes straight from real beginners trying to build or
simulate their very first transistor speaker amp:

- **Why does plugging a `4 Ω` speaker into an `8 Ω`-only transistor amp overheat or shut it down?**
  With no output transformer to re-gear impedance, halving `R_spk` from `8 Ω`
  to `4 Ω` **doubles peak output current (`I = V / R`)** and **doubles power
  supply draw and transistor heat (`P_diss_max ∝ 1 / R_spk`)**! Tube amps
  mostly just mismatch gently on a `4 Ω` tap, whereas transistor amps act like
  stiff voltage sources and will happily push `2×` the current until thermal
  shutdown, blown fuses, or shorted output transistors intervene.
- **Can I power a transistor speaker amp from a `19 V` laptop charger or `20 V` USB-C PD bank?**
  **Yes — it's one of the best beginner setups!** Both are **safety-isolated
  `SMPS` bricks** with zero heavy `50/60 Hz` iron. Pair a `19–24 V / 3–4 A`
  laptop brick with a **`BTL`** Class AB or Class D amp (`TPA3116`, `TDA7297`,
  or discrete BJT bridge) and you get **`15–25 W` clean into `8 Ω`** with zero
  output transformer and zero output coupling cap! Just add `470–1,000 µF` of
  local low-ESR decoupling capacitance right at the amplifier's power pins.
- **Can I create `±12 V` from a single `24 V` brick using two `1 kΩ` resistors as a virtual ground?**
  **No — not for a speaker amp!** A `1 kΩ` voltage divider has a `500 Ω`
  Thévenin impedance. The instant your `8 Ω` speaker asks for `1 A` of bass
  current, the "virtual ground" swings wildly right along with the rail and
  crushes the output! Resistor-divider virtual grounds only work when buffered
  for tiny milliamps (preamps / `32–300 Ω` headphones). For speakers on a
  single `+24 V` brick, use **Cap-Coupled** (`C_out`) or **`BTL`** instead.
- **Why does a single-supply cap-coupled amp make a loud "THUMP!" when switched on?**
  At `t = 0`, the big `2,200 µF` output capacitor `C_out` is empty (`0 V`),
  while the amplifier midpoint jumps immediately to `+Vcc / 2` (`+6 V` or
  `+12 V`). All the charging current (`C · dV/dt`) rushes straight through the
  speaker cone for a fraction of a second! Real amps cure this with a
  **soft-start bias ramp** or a **2-second speaker-connect delay relay**.
- **Why do solid-state transistor amps sound harsher when clipped than vacuum-tube amps?**
  High-gain transistor amps wrap **huge global negative feedback** (`30–60 dB`)
  around the output stage, keeping distortion near `0.01%` right up to `99%` of
  the supply rail — and then slamming **brick-wall flat** into the `±V` rail
  with sharp corners full of high-order odd harmonics (`H5`, `H7`, `H9`, `H11`)!
  Guitarists who want warm transistor overdrive intentionally add **soft diode
  clippers** or **JFET/MOSFET stages** ahead of the clean power amp rather than
  clipping the final `NPN/PNP` power rails.
- **Wait — does "`±15 V`" mean `15 V` total, or `30 V` total?!**
  **`30 V` total from bottom rail to top rail!** Imagine a building where the
  lobby is `0 V` (Ground), the roof is `+15 V` (`15` feet up), and the basement
  is `−15 V` (`15` feet down). The distance from basement to roof is `15 + 15 =
  30 V`! That's why a `±15 V` split-rail amp has the EXACT same total voltage
  span as a single `+30 V` cap-coupled amp — except the `±15 V` amp gets to
  skip the giant `2,200 µF` output capacitor!
- **My speaker says "`8 Ω`" on the back, so why does my multimeter read `6.4 Ω`?**
  Completely normal! Your multimeter measures **pure DC resistance (`R_e`)** of
  the copper wire (`~6.2–6.8 Ω` for an `8 Ω` speaker). Once music plays, the
  coil's magnetism and cone motion add extra AC opposition (**impedance `Z(f)`**)
  whose average working value across audio frequencies is **`8 Ω`**!
- **Why put `0.33 Ω` resistors on the emitters — doesn't that waste speaker power?**
  Only a tiny bit (`0.33 / 8.33 ≈ 4%` of voltage), and in exchange it buys you
  **priceless thermal runaway protection**! Without emitter ballast resistors,
  two transistors bolted to the same heatsink can never match perfectly — the
  slightly warmer one hogs all the current until it melts. That `0.33 Ω`
  resistor acts like a `10¢` insurance policy that saves `$20` of power silicon!
- **Can I pair ANY random `NPN` transistor with ANY random `PNP` transistor?**
  You should ALWAYS buy a **complementary matched pair** designed as twins
  (like `TIP31C + TIP32C`, `BD139 + BD140`, or `2SC5200 + 2SA1943`). If the
  `NPN` has `BF = 200` and the `PNP` has `BF = 40`, the upward half of every
  musical wave will push harder than the downward half, adding nasty asymmetric
  distortion and uneven heating!
- **Wait — what happens if I accidentally wire the electrolytic `C_out` backwards?!**
  Electrolytic capacitors are **polarized** (one-way DC chemistry!). On a
  single-supply amp, `amp_out` sits at `+6 V` (or `+12 V`) while the speaker
  side sits at `0 V`, so the capacitor's **`+` terminal MUST point to
  `amp_out`** and its **`−` stripe MUST point to the speaker**! Wire it
  backwards and it leaks heavy DC current right into the speaker, gets hot,
  bulges, and can pop its aluminum vent!
- **If Class D doesn't use an iron Output Transformer, why does a Class D board still have tiny little coils next to the speaker terminals?**
  Great eye! Those tiny thumb-sized coils (`10–22 µH`) are **NOT** impedance-matching
  transformers — they are a **high-frequency LC low-pass filter**! Remember,
  Class D chops audio into `400,000 Hz` square pulses (`PWM`). That tiny coil +
  small `0.47 µF` capacitor smooths away the `400 kHz` ultrasonic switching
  pulses so ONLY pure, silky `20 Hz – 20 kHz` analog music reaches your speaker
  wires — and because `400 kHz` is `6,600×` faster than `60 Hz`, those coils
  weigh grams instead of kilograms!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Test your brand-new superpowers on five quick puzzles! Guess out loud *before*
clicking open each answer:

1. **Puzzle 1 (`C_out` Bass Check):** You build a single-supply `+12 V` amp for
   a **`4 Ω`** car speaker (half of `8 Ω`!). To keep the exact same deep `9 Hz`
   bass cutoff that `2,200 µF` gave into `8 Ω`, do you need **`1,100 µF`** or
   **`4,400 µF`**?
   <details>
   <summary>Peek at the Answer!</summary>
   <strong><code>4,400 µF</code> (in real life, grab a standard <code>4,700 µF</code> cap)!</strong>
   Look at <code>f_low = 1 / (2π · R_spk · C_out)</code>: when <code>R_spk</code> is cut in half
   (from <code>8 Ω</code> to <code>4 Ω</code>), you must <strong>double</strong> <code>C_out</code> so the product
   <code>R_spk × C_out</code> stays unchanged!
   </details>

2. **Puzzle 2 (The `BTL` Multiplier):** A single-supply `+24 V` cap-coupled amp
   delivers `6.5 W` clean into an `8 Ω` speaker. If you rewire two of those
   exact same amplifier halves as a **Bridge-Tied Load (`BTL`)** on the exact
   same `+24 V` laptop brick, roughly how many watts do you get — `13 W` or
   `26 W`?
   <details>
   <summary>Peek at the Answer!</summary>
   <strong>Roughly <code>26 W</code> (<code>4×</code> power, NOT just <code>2×</code>)!</strong>
   Why? Because opposite-phase driving <strong>doubles the voltage swing</strong> across
   the speaker, which also <strong>doubles the current</strong> — and <code>Power = Voltage ×
   Current = 2 × 2 = 4×</code> (<code>6.5 W × 4 = 26 W</code>), with ZERO output cap needed!
   </details>

3. **Puzzle 3 (Mystery Buzz at Low Volume):** Your brand-new `±15 V` discrete
   transistor amp sounds fairly clear when cranked loud, but when you turn the
   volume knob way down, quiet voices sound gritty, raspy, and cut out during
   soft syllables. What single thing is almost certainly missing or broken?
   <details>
   <summary>Peek at the Answer!</summary>
   <strong>Class AB bias!</strong> Your output stage is stuck in <strong>Pure Class B</strong>
   (missing bias diodes <code>D1/D2</code>, an open bias resistor, or <code>V_be</code> multiplier
   turned down to <code>0 mA</code>), leaving a <code>1.3 V</code> dead zone around zero that eats
   quiet signals alive!
   </details>

4. **Puzzle 4 (The Heat Trap):** You test your `±24 V` Class AB amp into an
   `8 Ω` dummy resistor to check if your aluminum heatsink is big enough.
   Should you run your 30-minute thermal stress test at **full `30 W` blast**
   or at **medium `~14.6 W` (`40.5%` ideal max)**?
   <details>
   <summary>Peek at the Answer!</summary>
   <strong>Medium <code>~14.6 W</code> (<code>~40.5%</code> of ideal max power)!</strong>
   At full blast, efficiency climbs toward <code>78.5%</code> so transistors actually run
   <em>cooler</em> (<code>~11.8 W</code> total heat) than at medium <code>~14.6 W</code> output
   (<code>~14.6 W</code> total heat — the exact peak of the Class AB heat curve!).
   </details>

5. **Puzzle 5 (The Lethal Shortcut):** A friend offers you a clever $3
   "transformerless capacitor-dropper" circuit from an LED bulb to power your
   desktop guitar amp straight from the `120 V` wall outlet with no transformer.
   Should you build it?
   <details>
   <summary>Peek at the Answer!</summary>
   <strong>ABSOLUTELY NEVER!</strong> An un-isolated mains dropper leaves your
   audio ground, guitar strings, and headphone jack wired straight to lethal
   <code>120/230 V</code> wall electricity! Always use a safety-isolated <strong>SMPS brick</strong>
   (laptop charger / USB-C PD), a <strong>battery</strong>, or an isolated <strong>iron Power Transformer</strong>.
   </details>
