# A Beginner's Visual Guide to the Koren Vacuum-Tube Model

[Vacuum tubes](README.md) · [Interactive Junior Playground](../../interactive/koren-junior-playground.html) · [How Triodes Work](triode-junior-guide.md) · [How Pentodes Work](pentode-junior-guide.md) · [19 Junior Circuit Labs](tube-circuits-junior-labs.md) · [12-Tube Explorer](../../interactive/vacuum-tubes-explorer.html)

**Never touched a vacuum tube or SPICE before? You are in the right place.**
You do not need an electrical engineering degree or calculus to understand how
tubes work or how `SpiceSharpParser` models them. If you understand basic code
(`if`, `Math.Max`, functions) and Ohm's law (`V = I × R`), you already know
enough to follow every picture and line of code on this page.

> **Hands-on learner?** Open the offline
> [Koren Junior Interactive Playground](../../interactive/koren-junior-playground.html)
> in your browser while you read — drag any knob (`MU`, `KG1`, `KP`, `Vg`),
> complete the 5 guided missions, and watch the math and amplified audio wave
> react live!

---

## If You're Still Confused, Start With These Six Sentences

1. **A tube's real behavior is a family of curves, not a single number.** At a
   given plate voltage and grid voltage, the tube draws a specific plate
   current; change either voltage and the current follows a bent curve.
2. **The Koren model is a compact formula fitted to those curves.** It uses a
   handful of parameters (`MU`, `KG1`, `KG2`, `EX`, `KP`, `KVB`, `VCT`, `IG1`)
   to reproduce triode and pentode plate/screen currents accurately enough for
   audio design.
3. **The formula's core is a smooth turn-on.** It adds a grid-bias term to a
   plate-voltage term, passes the sum through a **softplus** (a smooth version
   of "if positive, let it through"), multiplies by plate voltage, and raises
   the result to an exponent `EX` to get plate current.
4. **Pentodes add two ideas.** Screen voltage `G2` (not plate voltage) controls
   the electron stream, and an `atan(Vp / KVB)` factor creates the low-voltage
   knee where the plate loses its pull.
5. **`IG1` models positive-grid current as a diode.** When `Vgk` goes above
   `0 V`, grid current turns on, which is why overdriven tubes clip and place a
   load on the preceding stage.
6. **The model is for circuit simulation, not a physics lecture.** It is smooth
   and differentiable so Newton-Raphson converges, and it is accurate over the
   normal audio operating range, but it does not simulate every electron,
   heater warm-up, microphonics, noise, or tube aging.

### What the Koren Model Is NOT

- **Not a first-principles electron-trajectory simulation.** It is an empirical
  curve-fit formula with parameters chosen to match measured tube behavior.
- **Not one universal tube law.** Each tube has its own `MU`, `EX`, `KG1`, `KG2`,
  `KP`, `KVB`, and `VCT`; using `ECC83` parameters for a `300B` gives nonsense.
- **Not a model of everything in a tube.** Heater warm-up, thermal time
  constants, grid emission, microphonics, noise, and aging are outside this
  equation; the surrounding subcircuit adds inter-electrode capacitances and
  grid current where needed.
- **Not a polynomial or simple square law.** The softplus, square root, and
  power-law terms are chosen to fit the curved cutoff, knee, and saturation
  regions smoothly.
- **Not "exact for every brand and sample."** Two `12AX7`s from different
  factories can vary; the model targets typical behavior and good convergence.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Before we look at a single formula, pull up a chair at the kitchen table. Forget
every scary textbook diagram you have ever seen. A vacuum tube is actually one
of the simplest physical gadgets humans ever built — and you already understand
everything it does from three ordinary things around your house: **a glowing
toaster, a garden hose, and a dimmer switch.**

### 1. Why is it a glass bulb with all the air sucked out?
Imagine trying to throw a ping-pong ball across a room filled with dense crowds
of people — it would bounce off somebody after two feet and stop. Air is a
dense crowd of gas molecules, and electrons are unimaginably tiny ping-pong
balls. So engineers seal the metal parts inside a glass bottle and pump all the
air out (**a vacuum**). Now electrons have an empty highway to fly straight
across without bumping into air molecules!

### 2. The three metal parts inside the bottle (Toaster + Magnet + Fence)
- **At the bottom sits the Cathode (`K`) — the glowing toaster.** A tiny heater
  warms this metal strip until it glows dull orange. Heat makes electrons
  "boil off" the metal surface like steam rising off a hot mug of cocoa. They
  hover in a little invisible cloud right above the cathode.
- **At the top sits the Plate (`P`) — the giant vacuum cleaner.** We connect the
  plate to a strong positive power supply (like `+250 V`, called `B+`). Since
  electrons have a negative charge and **opposites attract**, the positive
  plate pulls electrons upward across the empty glass room like a giant suction
  fan. That steady river of flying electrons is the **plate current (`Ip`)**.
- **Right in the middle — super close to the bottom — sits the Control Grid
  (`G`) — the bossy traffic cop / garden-hose pinch.** The grid is just a tiny
  spiral of thin wire with wide open gaps, like a chain-link fence. Because
  electrons are negative, and **like charges push each other away**:
  - If you make the grid wire slightly **negative** (like `−1.5 V`), it pushes
    back against the electron cloud and **pinches the river narrower**.
  - If you make the grid **very negative** (like `−4 V`), it builds an
    invisible wall that pushes *every* electron back down to the toaster — the
    river stops (**cutoff**).
  - If you wiggle the grid wire gently with a tiny signal from a guitar pickup
    or microphone (say `±0.5 V`), the grid opens and pinches the big river in
    perfect sync with your music!

### 3. Why does a tiny grid wiggle beat a giant `250 V` plate?
Imagine two people yelling instructions at you: one person is standing **1 foot
away** whispering in your ear (the **Control Grid `G`**), and another person is
standing **100 feet away across a football field** shouting through a megaphone
(the **Plate `P`**). Even though the megaphone is louder, the whisper right
next to your ear has **100× more leverage**! That exact leverage ratio — `100`
for an `ECC83` preamp tube — is what tube datasheets call **`μ` (`MU`)**.

### 4. So why did Norman Koren invent the "Koren Model" in 1996?
Here is the whole mystery behind the title of this page in one everyday picture:

Suppose you want a computer simulator (SPICE) to predict how much water flows
out of your faucet for any handle position.
- **The 1930s textbook guess** acted like a **sharp brick stair step**: turn the
  handle past zero and water instantly slams from "dead dry `0.000`" onto a
  steep ramp with a sharp jagged corner.
- Two problems happen with a sharp corner:
  1. **Real glass tubes don't have sharp corners!** When you almost shut off a
     real vacuum tube, a few energetic electrons still sneak over the grid
     fence, so the current tapers off smoothly like a playground slide curving
     gently into the grass.
  2. **SPICE hates sharp cliffs!** SPICE finds circuit voltages by checking the
     slope of the curve (like a blindfolded hiker feeling which way is downhill).
     If the slope suddenly snaps from `0` to steep at a razor-sharp corner, the
     computer gets confused and can bounce back and forth forever.

In 1996, Norman Koren took a mathematical piece of **sandpaper** called
**Softplus** and gently rounded off that one sharp corner! Away from cutoff, it
acts just like the classic physics law; near cutoff, it curves smoothly just
like a real glass bulb; and SPICE loves it because the slope is silky smooth
everywhere. **That's the entire Koren vacuum-tube model!**

</details>

---

<details>
<summary><strong>1. Plain-English Symbol &amp; Word Decoder (Every Single Letter Explained!) (click to expand)</strong></summary>

Tube datasheets, schematics, and SPICE files love short two-letter codes. Keep
this kitchen-table translator beside you — **not a single letter or math symbol
is assumed!**

### A. Inside the Glass Bulb (Pins & Electrodes)

| Symbol | Spoken Name | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- | --- |
| **`K`** | **Cathode** | Heated metal strip at the bottom that boils off free electrons (`−` charge). | A hot mug of cocoa steaming electrons into the air. |
| **`P`**, **`Va`**, **`Vp`** | **Plate (Anode)** | Metal cylinder at the top connected to high positive voltage (`+`) that collects electrons (`a` = anode, `p` = plate — same pin!). | A strong suction fan pulling the steam upward. |
| **`G`**, **`G1`**, **`Vg`** | **Control Grid** | Thin wire mesh sitting right above `K` that controls how many electrons get through. | A faucet handle or a pinch on a garden hose. |
| **`G2`**, **`Vg2`** | **Screen Grid** | Second wire mesh *(pentodes only)* held at steady high `+` voltage to pull electrons steadily even when `P` swings wildly. | A motorized conveyor belt keeping flow steady. |
| **`G3`** | **Suppressor Grid** | Third coarse mesh *(pentodes only)* tied to `K` (`0 V`) to bounce splashed electrons back into the plate. | A backboard net catching bounced tennis balls. |
| **`Vpk`** | **Plate-to-Cathode Voltage** | Just `Vp − Vk`: how many volts higher the plate sits compared to the cathode. | The height of the waterfall from top to bottom. |
| **`Vgk`** | **Grid-to-Cathode Voltage** | Just `Vg − Vk`: how negative (or positive) the grid feels from the cathode's viewpoint. | How far the faucet handle is turned from closed. |
| **`Ip`**, **`Ia`** | **Plate Current** | How many electrons per second reach the plate, measured in milliamps (`mA`) or microamps (`µA`). | Gallons per minute flowing through the hose. |
| **`Ig`**, **`Ig2`** | **Grid / Screen Current** | Electrons caught by the wire meshes (`Ig = 0` normally when `G` is negative; `Ig2` is a steady slice in pentodes). | Water droplets that hit the fence wires instead of passing through. |

### B. Circuit, Power & Sound Words

| Symbol | Spoken Name | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- | --- |
| **`B+`** | **B-Plus Supply** | Main high-voltage DC power supply rail (commonly `+250 V` to `+450 V`). Named after old radio "B" batteries! | The elevated water tower feeding the whole house. |
| **`Q`**, **`Vg0`** | **Bias / Q-point** | The tube's calm **Q**uiet resting voltage and current when nobody is playing a note. | A car idling smoothly in the driveway before you touch the gas pedal. |
| **Cutoff** | **Cutoff** | Grid is so negative that the electron faucet shuts almost completely off (`Ip ≈ 0`). | Turning the garden hose nozzle all the way off. |
| **`Rp`**, **`RL`** | **Plate / Load Resistor** | Resistor sitting above the plate that turns changing plate current into changing output voltage (`V = I × R`). | A narrow pipe section whose pressure changes when flow changes. |
| **Load Line** | **DC Load Line** | Straight Ohm's-law line (`Ip = (B+ − Vp) / Rp`) showing every legal `(Vp, Ip)` pair the resistor allows. | A playground seesaw track the tube is bolted onto. |
| **`μ`**, **`MU`** | **Amplification Factor** | How many volts on the plate equal `1 V` on the grid (the tube's maximum possible voltage leverage). | A crowbar's leverage ratio (`100×` on `ECC83`). |
| **`gm`** | **Transconductance** | How many milliamps (`mA`) plate current jumps when you nudge the grid by `1 V`, measured in `mS` (milliSiemens = `mA/V`). | How touchy a car's gas pedal feels under your shoe. |
| **`rp`** | **Plate Resistance** | How strongly the tube resists plate-voltage changes, measured in `kΩ` (thousands of ohms). | How stiff a spring is when you try to push it. |
| **`H2`**, **`H3`**, **`THD`** | **Harmonics & Total Harmonic Distortion** | Extra musical overtones added when a wave bends gently. `H2` = 2× frequency (1 octave up, "warmth"); `H3` = 3× frequency ("crunch/buzz"); `THD` = total combined percentage. | Pressing a piano key and hearing a quiet octave shimmer (`H2`) or gravelly rasp (`H3`). |

### C. Koren Model Knobs & Math Symbols Used Below

| Symbol | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`KG1`** | Plate current **divider** (`2 / KG1`). **Warning:** bigger `KG1` means **LESS** current! | Putting a smaller pipe diameter into the formula. |
| **`KG2`** | Pentode screen current **divider** (`1 / KG2`). Bigger `KG2` means less screen current. | Making the screen grid wires thinner so fewer electrons hit them. |
| **`EX`** | Power-law bend exponent (usually `1.15` to `1.7`, near textbook `1.5`). | How aggressively the current ramps up once the faucet opens. |
| **`KP`** | Cutoff-corner **roundness** knob. Small `KP` = wide, silky curve; huge `KP` = crisp corner. | Coarse vs. fine sandpaper on the cutoff corner. |
| **`KVB`** | Low-voltage knee parameter (`~60 V` pentode knee; triode low-`Vp` curve softener). | The minimum water pressure needed before the top suction fan works cleanly. |
| **`VCT`** | Contact potential (tiny built-in voltage offset, `~0.4 V` on `ECC83`) that slides the whole curve left or right. | A slight zero-offset on a bathroom scale. |
| **`IG1`** | Positive-grid diode strength (how much current flows into `G` if `Vg` goes above `0 V`). | A one-way overflow flap that only opens if you over-push the grid. |
| **`CGK`, `CGP`, `CPK`** | Tiny real-world capacitors (`~0.3–15 pF`) formed simply by metal electrodes sitting near each other inside the glass. | Invisible cobwebs that only slow down ultra-fast treble notes. |
| **`mA`, `µA`, `kΩ`, `TΩ`, `pF`** | Everyday metric shortcuts: `mA` = `0.001 A` (thousandth of an amp), `µA` = `0.000001 A` (millionth), `kΩ` = `1,000 Ω`, `TΩ` = `1,000,000,000,000 Ω` (one trillion ohms!), `pF` = `10⁻¹² F` (trillionth of a farad). | Metric prefixes like millimeters and kilometers — just for electricity. |
| **`ln(y)`, `exp(x)`, `sqrt(y)`, `**(-0.5)`, `atan(z)`** | Math tools you'll see in the C# and SPICE lines: `exp(x)` = `2.718^x` (grows fast for `+x`, shrinks toward `0` for `−x`); `ln(y)` undoes `exp`; `sqrt(y)` = square root; `y**(-0.5)` is SPICE's way of writing `1 / sqrt(y)`; `atan(z)` rises smoothly from `0` and flattens out at `1.57` (`π/2`). | `exp` and `ln` are paired opposites like "multiply by 10" and "divide by 10"; `atan` is a gentle ceiling ramp. |

</details>

---

## 2. What happens inside a vacuum tube? (The Faucet Analogy)

Think of a vacuum tube as a **voltage-controlled electron faucet** sealed inside
a glass bulb with all the air pumped out:

1. **Cathode (`K`)** gets warm and releases a cloud of free electrons.
2. **Plate (`P`)** sits at a high positive voltage (like `+250 V`) and **pulls**
   electrons upward. That stream is the **plate current `Ip`**.
3. **Control grid (`G`)** sits **very close to the cathode**. Making `G`
   negative (like `−2 V`) **pushes** electrons back and pinches the stream.

Because the grid is much closer to the cathode than the plate is, it has huge
leverage: **`1 V` on the grid counts as much as `MU` volts on the plate.**

> **Quick mental check (`ECC83` where `MU ≈ 100`):**
> `+250 V` on the plate has about the same pull as `+2.5 V` on the grid.
> - Put **`−2 V`** on the grid → `+2.5 − 2.0 = +0.5 V` net pull → **tube is ON** (electrons flow).
> - Put **`−4 V`** on the grid → `+2.5 − 4.0 = −1.5 V` net push → **tube is OFF** (cutoff).

![Diagram comparing the electrodes inside a triode and a pentode alongside the 4-step Koren calculation pipeline with ECC83 numbers.](../../figures/koren-tube-analogy-diagram.svg)

---

## 3. How a tube turns a tiny music wiggle into a giant signal

Before looking at equations, see **why** people build circuits with tubes.
Connect just **three parts**:

1. A `250 V` power supply (`B+`),
2. A `100 kΩ` plate resistor (`Rp`) connected between `B+` and the plate `P`,
3. One `ECC83` tube with its cathode at `0 V`.

Now Ohm's law forces the plate voltage to follow one simple rule:

```text
Vp = 250 V − (Ip × 100 kΩ)
```

Draw that straight line on top of the tube's curves — that straight orange line
is all a **DC Load Line** is! Because both the resistor and the tube carry the
exact same current, the circuit's operating dot can **only slide along that
straight orange line**:

![Three-panel amplifier story showing the ECC83 DC load line and Q-point on the left, a tiny ±0.5 V grid input wave on the top right, and a giant 58.8 Vpp inverted plate output wave with gentle H2 asymmetry on the bottom right.](../../figures/koren-amplifier-story-plot.svg)

Watch what happens when a tiny `±0.5 V` music tone wiggles the grid around
`−1.5 V`:

- **Resting (no signal):** `Vg = −1.5 V` → `Ip = 0.78 mA` → resistor drops
  `78 V` → plate sits at **`172.3 V`** (the orange **Q-point**).
- **Input goes UP (`−1.0 V`):** tube opens wider (`1.09 mA`) → resistor drops
  `109 V` → plate plunges **DOWN** to **`141.5 V`** (`−30.8 V`).
- **Input goes DOWN (`−2.0 V`):** tube pinches tighter (`0.50 mA`) → resistor
  drops `50 V` → plate rises **UP** to **`200.3 V`** (`+28.0 V`).

Two beginner "aha!" moments happen right in that picture:

1. **Why is the output upside down (inverted)?** Higher grid voltage lets *more*
   current flow through `Rp`, which creates a *larger* voltage drop across `Rp`,
   pulling `Vp` *down*.
2. **Why do people say tubes sound "warm"?** Look at the two halves: the bottom
   swings `−30.8 V`, while the top swings `+28.0 V` (slightly gentler because the
   tube curves squeeze together near cutoff). That mild lopsidedness adds a
   soft **2nd harmonic (`H2 ≈ 2.4%`, one musical octave up)** instead of harsh
   flat-top clipping!

> **Worked Example 1 — Reading a Load Line Like a Playground Seesaw:**
> Picture `B+ = 250 V` at the top and `0 V` at the bottom. Your `ECC83` sits on a seesaw controlled by `Rp = 100 kΩ`:
> * Swap `Rp` from **`100 kΩ`** to **`220 kΩ`**: the same `0.5 mA` current change now swings **`110 V`** instead of `50 V` — **higher gain and richer compression**, at the cost of higher output impedance (`Z_out`).
> * Swap `Rp` down to **`47 kΩ`**: lower gain, lower output impedance, and **cleaner, punchier HiFi headroom**!

> **Worked Example 2 — What Does Koren's Smoothness Knob (`KP`) Actually *Sound* Like?**
> Think of **`KP`** as how suddenly the tube's faucet shuts off near cutoff:
> * **High `KP` (`600`, like `ECC83`):** Clean and linear across most of the grid range, then transitions fairly crisply near cutoff (**focused rock crunch**).
> * **Low `KP` (`60`, like `300B`):** Curves gently across the entire sweep (**lush, creamy, butter-smooth audiophile warmth**)!

### Slow-Motion Freeze-Frame: Follow ONE Musical Note Pin-by-Pin!

Still wondering how a tiny `±0.5 V` music note magically turns into a huge
`58.8 V` swing? Let's hit the **PAUSE** button on time and trace every single
wire, resistor, and pin of our 3-part `ECC83` circuit at **three frozen
instants**!

First, picture the vertical voltage ladder from ceiling (`B+ = +250.0 V`) down
to the floor (`Ground = 0.0 V`):

```text
   +250.0 V   [Node: bplus]   <-- Power supply ceiling (never moves!)
       |
     [ Rp ]   100 kΩ resistor (100,000 Ω)
       |      Voltage lost here = Ip × 100,000 Ω
       |      Handy shortcut: EVERY 1.00 mA drops EXACTLY 100.0 V!
       |      (Because 0.001 A × 100,000 Ω = 100 V!)
       |
   [Node: plate]  <-- OUTPUT!  Vp = 250.0 V minus whatever Rp dropped
       |
    (  P  )
   ( G - - )  <-- INPUT!  Tiny music wiggle enters here (no current!)
    (  K  )       ECC83 Tube = voltage-controlled electron faucet
       |
     0.0 V    [Node: 0 (Ground)]  <-- Floor reference
```

Keep that one baby-step shortcut in your pocket:
**Because `Rp = 100 kΩ`, every `0.10 mA` of current drops `10.0 V` across `Rp`,
and every `0.01 mA` drops `1.0 V`!** Zero calculus — just multiply milliamps by
`100`!

#### Freeze-Frame A — Silence / Idle (No Music Playing Yet)
The guitar string hasn't been plucked. The grid sits quietly at its bias
voltage `Vg = −1.5 V`:
1. **At Grid pin `G`:** `Vg = −1.5 V`, Cathode `K = 0.0 V`, so `Vgk = −1.5 − 0.0 = −1.5 V`. Because `G` is negative, **zero electrons touch the grid (`Ig = 0.000 mA`)**.
2. **Inside the `ECC83` glass bulb:** With `Vgk = −1.5 V`, the faucet opens partway and lets **`Ip = 0.777 mA`** (rounded to `0.78 mA`) flow from Plate `P` down to Cathode `K`.
3. **Across Plate Resistor `Rp` (`100 kΩ`):** That same `0.777 mA` must come down from `+250.0 V` through `Rp`.
   - Voltage dropped across `Rp` = `0.777 mA × 100 kΩ` = **`77.7 V`**.
4. **At Output Plate pin `P`:** Start at the `+250.0 V` ceiling and subtract the drop across `Rp`:
   - `Vp = 250.0 V − 77.7 V =` **`172.3 V`**!
   - This resting dot (`Vp = 172.3 V`, `Ip = 0.78 mA`) is our **Q-point**!

#### Freeze-Frame B — Positive Peak of the Musical Note (`+0.5 V` arrives at the Grid!)
Now a plucked note pushes the input wave UP by `+0.5 V`:
1. **At Grid pin `G`:** Start at idle `−1.5 V` and add `+0.5 V`:
   - `Vg = −1.5 V + 0.5 V =` **`−1.0 V`**.
   - Notice `−1.0 V` is *less negative* than `−1.5 V` — the traffic cop stepped back!
2. **Inside the `ECC83`:** The faucet opens **wider**! Plate current jumps from `0.777 mA` up to **`1.085 mA`** (rounded `1.09 mA`) — an extra `+0.308 mA` of electron traffic!
3. **Across Plate Resistor `Rp` (`100 kΩ`):** More traffic squeezing through `Rp` burns up way more voltage:
   - Voltage dropped across `Rp` = `1.085 mA × 100 kΩ` = **`108.5 V`**!
4. **At Output Plate pin `P`:** Subtract that bigger drop from the `+250.0 V` ceiling:
   - `Vp = 250.0 V − 108.5 V =` **`141.5 V`**!
   - Compare to idle (`172.3 V`): `141.5 V − 172.3 V =` **`−30.8 V`**!
   - **Aha!** A tiny **`+0.5 V`** nudge UP at the grid made the plate plunge **`−30.8 V`** DOWN!

#### Freeze-Frame C — Negative Valley of the Musical Note (`−0.5 V` arrives at the Grid!)
Half a millisecond later, the musical wave dips DOWN by `−0.5 V`:
1. **At Grid pin `G`:** Start at idle `−1.5 V` and add `−0.5 V`:
   - `Vg = −1.5 V − 0.5 V =` **`−2.0 V`**.
   - Now `G` is *more negative* — the traffic cop steps forward and pinches the hose!
2. **Inside the `ECC83`:** Plate current shrinks from `0.777 mA` down to **`0.497 mA`** (rounded `0.50 mA`) — a drop of `−0.280 mA`.
3. **Across Plate Resistor `Rp` (`100 kΩ`):** Less current through `Rp` means a much smaller voltage drop:
   - Voltage dropped across `Rp` = `0.497 mA × 100 kΩ` = **`49.7 V`**!
4. **At Output Plate pin `P`:** Subtract that smaller drop from `+250.0 V`:
   - `Vp = 250.0 V − 49.7 V =` **`200.3 V`**!
   - Compare to idle (`172.3 V`): `200.3 V − 172.3 V =` **`+28.0 V`**!

#### Put All Three Freeze-Frames Together!
- **Total input wiggle:** from `−2.0 V` to `−1.0 V` = **`1.0 V` peak-to-peak**.
- **Total output wiggle:** from `141.5 V` to `200.3 V` = `200.3 − 141.5 =` **`58.8 V` peak-to-peak**!
- **Voltage Gain:** `58.8 V ÷ 1.0 V =` **`58.8×`** (written **`−58.8×`** because the wave flipped upside down!).
- **Look closely at the warmth secret:** Going UP on the grid swung the plate by **`30.8 V`**, while going DOWN swung the plate by **`28.0 V`** — a gentle **`2.8 V` lopsidedness**! Because `−0.5 V` pushed the tube closer to the squeezed-together cutoff curves, the top half of the output wave rounded off just a little bit softer than the bottom half. That tiny lopsidedness is literally what produces **`H2 ≈ 2.4%`** (the famous warm tube shimmer)!

---

### What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

Understanding equations is nice, but knowing what happens to **the sound coming
out of your speakers** when you change a part is where the lightbulb truly turns
on!

#### Scenario 1: The Healthy Sweet Spot (`ECC83` + `Rp = 100 kΩ` + `Vg = −1.5 V`)
- **What happens electrically:** Idle plate sits comfortably near the middle (`172.3 V`), leaving plenty of room above (`77.7 V` up to `B+`) and below (`172.3 V` down to ground).
- **What you actually hear:** Crisp, loud, sparkling boost (`58.8×` gain) with subtle golden `2.4% H2` warmth — classic Fender / Marshall clean preamp tone!

#### Scenario 2: Beginner Mistake — Swapping `Rp` Way Too Big (`220 kΩ`+) or Way Too Small (`47 kΩ`)
- **Too big (`Rp = 220 kΩ`):** Every `1 mA` now drops `220 V`! The load line lies almost flat, gain jumps higher, **but** the tube runs out of current headroom sooner and its high output resistance (`Z_out`) interacts with cable/Miller capacitance to dull sparkling highs.
  - **What you hear:** Louder, **darker, thicker, more compressed bluesy saturation** — sometimes muddy if overdone!
- **Too small (`Rp = 47 kΩ`):** Every `1 mA` only drops `47 V`. Gain drops noticeably, so the amp sounds quieter, **but** distortion shrinks and highs stay super bright.
  - **What you hear:** **Cleaner, punchier, brighter HiFi clarity** with less crunch.
- **Simple 1-step fix:** Start at **`Rp = 100 kΩ`** for `ECC83` — that's the classic goldilocks resistor found in almost every guitar amp and HiFi preamp on Earth!

#### Scenario 3: The Classic SPICE Mistake — Doubling `KG1` Expecting Double the Current!
- **The mistake:** A beginner wants a stronger tube and edits `KG1` from `1381` up to `2762`, thinking "bigger number = more current."
- **What happens electrically:** Look at Step 4: `ip = (2 / KG1) * e1^EX`. Because `KG1` sits in the **bottom (denominator)** of the fraction, doubling `KG1` actually **cuts plate current in HALF** (`1.195 mA → 0.597 mA`)!
- **What you hear (in a real amp simulation):** A **weak, quiet, starved, thin-sounding stage** that has half the punch you expected!
- **Simple 1-step fix:** To get **MORE** current in a Koren model, make `KG1` **SMALLER** (e.g., divide `KG1` by `2` to double current)!

#### Scenario 4: Swapping the Tube Itself (`ECC83` vs. `ECC82` vs. `300B`) on the Same `±0.5 V` Signal
- **`ECC83` (`MU = 105.6`, `KP = 665`):** Massive `58.8×` boost (`58.8 Vpp` output). Push the input to `±2.0 V` and it launches into **singing rock overdrive**.
- **`ECC82` (`MU ≈ 17.4`):** Only ~`12–14×` boost (`~13 Vpp` output), and it stays **dead clean** even on huge `±4 V` pedals — crisp HiFi line-stage sound, zero guitar crunch!
- **`300B` (`MU ≈ 3.9`, `KP ≈ 60`):** Barely `3×` voltage boost on a tiny `100 kΩ` resistor (and wasted in a preamp!), **but** put it on a `3 kΩ` speaker transformer with `60 mA` of current and its low `KP = 60` gives **creamy, butter-smooth audiophile warmth**!
- **Simple 1-step fix:** Match the tube to the job — **Preamp (`ECC83`)** for tiny signals, **Driver (`ECC82`/`6SN7GT`/`12BH7A`)** for clean big swings, **Power (`EL84`/`EL34`/`300B`)** for speakers!

---

## Visual Summary: How to Read the Koren Model Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Tube analogy diagram](../../figures/koren-tube-analogy-diagram.svg) | Triode and pentode electrodes beside the four-step Koren calculation pipeline with `ECC83` numbers | Left: identify grid, cathode, plate, screen, and suppressor. Right: follow the calculation from input voltages → `x` score → softplus → effective volts → plate current. |
| [Tube family map](../../figures/koren-tube-family-map-diagram.svg) | Roster of all 12 built-in tubes grouped into preamps, drivers, and power tubes, with Class A current bars | Read each group by role; longer current bars mean higher idle current. Use it to choose a tube for voltage gain (`ECC83`) versus speaker current (`300B`, `KT88`). |
| [Amplifier story plot](../../figures/koren-amplifier-story-plot.svg) | Left: `ECC83` load line and Q-point. Top-right: tiny `±0.5 V` grid input. Bottom-right: `58.8 Vpp` inverted plate output with gentle `H2` asymmetry | Left: find the intersection of grid curve and load line. Right: compare input amplitude/time with output amplitude/time — small input, large inverted output, slightly lopsided shape. |
| [Triode knobs plot](../../figures/koren-triode-knobs-plot.svg) | Six panels showing one-at-a-time changes to `MU`, `KG1`, `EX`, `KP`, `KVB`, and `VCT` | Hold all other parameters fixed and watch which part of the `Ip` vs. `Vp` curve moves. This is the visual sensitivity table for the model parameters. |
| [Softplus comparison](../../figures/koren-softplus-plot.svg) | Left: sharp `max(x, 0)` vs. smooth softplus. Right: 1930s textbook curve vs. Koren `ECC83` curve | Smooth curve has no corner; sharp corner would make Newton's derivative jump. Right: compare how the smoother Koren curve fills the cutoff/knee region. |
| [Pentode model plot](../../figures/koren-pentode-plot.svg) | Left: `atan(Vp / KVB)` knee curve. Right: `EL34` pentode vs. triode-strapped curves crossing at `250 V` | Left: steep rise below `KVB`, flat plateau above it. Right: pentode curve is flatter (higher `rp`), triode-strapped curve steeper (lower `rp`) through the same Q-point. |
| [Safety tricks plot](../../figures/koren-safety-tricks-plot.svg) | Left: `min(30, x)` vs. `min(x, 30)` derivative behavior. Right: `EL34` low-screen-voltage cutoff cleanup | Explains why the calculation clamps large `x` smoothly and why screen/cutoff regions need clean formulas so Newton converges. |

**How to read any tube curve in these figures:** horizontal axis = plate
voltage `Vp`; vertical axis = plate current `Ip`; each curve is one fixed grid
voltage. The slope tells you `gp` (and `rp = 1/gp`), the spacing between grid
curves tells you `gm`, and their product gives `μ = gm × rp`. The model
parameters are simply the knobs that bend those curves into the measured tube's
shape.

---

## 4. Meet all 12 built-in tubes (Which one should I pick?)

`SpiceSharpParser` ships with **12 ready-to-use tubes** in
[`standard-analog.lib`](../../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib).
You don't need to memorize model numbers — every tube falls into one of
**three simple jobs**:

![Beginner's visual roster of all 12 built-in SpiceSharpParser tubes grouped into preamps, drivers, and speaker power tubes with Class A plate current bars.](../../figures/koren-tube-family-map-diagram.svg)

- **Need big voltage gain from a tiny signal (mic, guitar, turntable)?** Pick a
  **Preamp** (`ECC83` for maximum gain, `ECC88` for low-noise low-voltage).
- **Need to feed a heavy load cleanly without much distortion?** Pick a
  **Driver** (`ECC82`, `6SN7GT`, or `12BH7A`).
- **Need real current to drive an output transformer & speaker?** Pick a
  **Power Tube** (`EL84` or `6V6GT` for small amps, `EL34` / `6L6GC` / `KT88`
  for big amps, or `300B` for classic audiophile triode sound).

---

## 5. From the 1930s 2-line model to Koren's Softplus

Long before SPICE existed, textbooks modeled a triode in just two lines of code
(the **Child–Langmuir 3/2 law**):

```csharp
// Classic 1930s textbook triode (simple, but has a sharp corner at 0)
double effectiveVolts = vp / mu + vg;
double ip = k * Math.Pow(Math.Max(effectiveVolts, 0.0), 1.5);
```

This gets the basic physics right, **but it fails in two ways**:

1. **Hard kink at zero breaks SPICE.** Right at `0`, `Math.Max(x, 0)` jumps
   abruptly from flat (`0`) to sloped. SPICE uses [Newton's method](../solver/newton.md)
   to walk along slopes — sudden cliffs can make the solver bounce or stall.
2. **Real glass tubes don't shut off like a light switch.** Near cutoff, real
   tube current curves smoothly down into tiny microamps instead of slamming
   into a brick wall at `0`.

In 1996, Norman Koren kept the same structure and replaced the sharp
`max(x, 0)` with a smooth function that machine-learning developers call
**Softplus**:

```text
softplus(x) = ln(1 + exp(x))
```

Try plugging three numbers into `softplus(x)`:

| Input `x` | Sharp `max(x, 0)` | Smooth `ln(1 + exp(x))` | What the tube is doing |
| ---: | ---: | ---: | --- |
| `+5` | `5.000` | `5.007` | Clearly **ON** (almost identical to `x`) |
| `0` | `0.000` | `0.693` | Right at the **cutoff knee** (rounded!) |
| `−5` | `0.000` | `0.0067` | Almost **OFF** (gentle positive tail, never `< 0`) |

![Two-panel comparison: sharp max(x, 0) versus smooth Softplus on the left, and the 1930s textbook curve versus Koren's ECC83 curve on the right.](../../figures/koren-softplus-plot.svg)

### The clever cancellation trick (`KP`)

In Koren's pipeline:
1. Step 1 multiplies by `KP` to get the ON/OFF score `x`.
2. Step 2 passes `x` through `softplus(x)`.
3. Step 3 **divides right back by `KP`** (`E1 = Vp * softplus(x) / KP`).

Why multiply by `KP` and then immediately divide by `KP`? Because when the tube
is clearly **ON**, `softplus(x) ≈ x`, so **the two `KP`s cancel out** and you
get right back to `Vp / MU + Vg + VCT`! Only near `x ≈ 0` (cutoff) does `KP`
matter — making `KP` a clean **"cutoff corner roundness"** knob.

---

## 6. C# vs. SPICE Rosetta Stone (`KOREN_TRIODE`)

Now that you know every piece, here is the exact `KOREN_TRIODE` calculation in
normal C# code — zero mystery!

```csharp
// Exact equivalent of KOREN_TRIODE in standard-analog.lib
double ComputeTriodePlateCurrent(
    double vp, double vg, double vk,
    double mu = 105.6, double ex = 1.356, double kg1 = 1381.0,
    double kp = 665.0, double kvb = 3288.0, double vct = 0.421)
{
    double vpk = vp - vk;   // All voltages are measured relative to cathode K
    double vgk = vg - vk;

    // Step 1 (SPICE line BX): dimensionless ON/OFF score
    double denom = Math.Sqrt(kvb + vpk * vpk);
    double x = kp * (1.0 / mu + (vgk + vct) / denom);

    // Step 2 (inside BPLATE): overflow-safe Softplus ≈ ln(1 + exp(x))
    double sp = Math.Log(1.0 + Math.Exp(Math.Min(30.0, x))) + Math.Max(x - 30.0, 0.0);

    // Step 3 (inside BPLATE): smooth effective control voltage E1 (volts)
    double e1 = Math.Max(vpk, 0.0) * sp / kp;

    // Step 4 (inside BPLATE): Child-Langmuir power law → plate current (amps)
    return (2.0 / kg1) * Math.Pow(e1, ex);
}
```

Now read the actual SPICE lines in
[`standard-analog.lib`](../../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib#L54-L67)
side-by-side with that C# method:

| Line in `standard-analog.lib` | Plain-English meaning |
| --- | --- |
| `BX X K V={KP*(1/MU+(V(G,K)+VCT)*(KVB+V(P,K)*V(P,K))**(-0.5))}` | Computes Step 1 (`x`) and stores it on helper node `X`. `**(-0.5)` is just `1 / sqrt(...)`. |
| `BPLATE P K I={2/KG1*(max(V(P,K),0)/KP*(log(1+exp(min(30,V(X,K))))+max(V(X,K)-30,0)))**EX}` | Runs Steps 2, 3, and 4 to drive plate current from `P` to `K`. `max(V(P,K),0)` blocks reverse current if `Vp < Vk`. |
| `BGRID G K I={IG1*max(V(G,K),0)**1.5}` | If the grid goes **positive** (`Vg > Vk`), it acts like a small diode and steals current. At normal negative bias (`Vg <= Vk`), this is `0`. |
| `RPK P K 1T` and `RGK G K 1T` | Invisible `1 TΩ` (`10¹² Ω`) safety resistors so SPICE never hits a floating node when the tube is off. |
| `CGK`, `CGP`, `CPK` | Tiny real-world capacitors (`~0.3–15 pF`) between the metal plates inside the glass bulb. |

### Trace real `ECC83` numbers by hand (Zero Skipped Math Steps!)

If formulas usually make your eyes glaze over, watch how friendly these five
calculator taps really are! We will plug `ECC83`'s official Philips datasheet
test point (`Vp = 250 V`, `Vg = −2 V`, `Vk = 0 V`) into the exact C# function
above, one tiny baby step at a time:

```text
Given ECC83 constants:
  MU = 105.6,  EX = 1.356,  KG1 = 1381,  KP = 665,  KVB = 3288,  VCT = 0.421
Given voltages (measured from Cathode K = 0 V):
  Vpk = 250 - 0 = 250 V
  Vgk =  -2 - 0 =  -2 V

Step 1a — Softened plate voltage (denom):
  250 × 250 = 62,500
  62,500 + 3,288 = 65,788
  sqrt(65,788) = 256.49 V  (rounds to 256.5 V — just slightly softer than 250 V!)

Step 1b — Compare plate pull (+1/MU) vs. grid push ((Vgk + VCT) / denom):
  Plate pull  = 1 / 105.6                = +0.009470
  Grid + VCT  = -2.0 + 0.421             = -1.579 V
  Grid push   = -1.579 / 256.49          = -0.006156
  Net balance = +0.009470 - 0.006156     = +0.003314   (positive = tube is ON!)

Step 1c — Multiply by KP (665) to get the dimensionless ON/OFF score x:
  x = 665 × (+0.003314) = +2.204   (rounds to +2.20)

Step 2 — Run Softplus = ln(1 + exp(x)) to smooth any cutoff corner:
  exp(+2.204)       = 9.06     (e raised to the 2.204 power)
  1 + 9.06          = 10.06
  sp = ln(10.06)    = 2.308    (rounds to 2.31 — just a hair above 2.20!)

Step 3 — Convert back to effective control volts E1 (divide right back by KP!):
  250 × 2.308       = 577.0
  e1 = 577.0 / 665  = 0.868 V  (that's the smooth "net pull" felt by the cathode!)

Step 4 — Apply the 3/2-like power law (EX = 1.356) and divide by KG1:
  0.868 ^ 1.356     = 0.8253
  2 / 1381          = 0.0014482
  ip = 0.0014482 × 0.8253 = 0.001195 A  =  1.195 mA!
```

Compare **`1.195 mA`** against the 1955 Philips glass-tube datasheet value of
**`1.20 mA`** — off by less than half a percent!

Now watch what happens when we make the grid twice as negative (`Vgk = −4 V`):
```text
  Grid + VCT  = -4.0 + 0.421        = -3.579 V
  Grid push   = -3.579 / 256.49     = -0.013954
  Net balance = +0.009470 - 0.013954 = -0.004484  (negative = tube is OFF!)
  x           = 665 × (-0.004484)   = -2.98
  exp(-2.98)  = 0.0507
  sp          = ln(1 + 0.0507)      = 0.0495      (smooth positive tail, NEVER zero!)
  e1          = 250 × 0.0495 / 665  = 0.0186 V
  ip          = (2 / 1381) × 0.0186^1.356 = 0.0000065 A = 6.5 µA!
```

Notice how `softplus(−2.98) = 0.0495` never slams into a hard `0` wall — it
leaves a gentle `6.5 µA` trickle, matching a real glass `ECC83` AND giving
SPICE a smooth slope so Newton's method never stalls!

---

## 7. Turn one knob at a time (Visual Parameter Guide)

Each mini-plot below starts with the default `ECC83` (teal curve) and turns
**only one knob** — lower (slate dashed) vs. higher (orange):

![Six-panel chart on ECC83 showing the individual effect of varying MU, KG1, EX, KP, KVB, and VCT one at a time.](../../figures/koren-triode-knobs-plot.svg)

| Knob | Plain-English job | Watch out for… |
| --- | --- | --- |
| `MU` | Grid leverage (amplification factor) | Higher `MU` makes the grid stronger, so a smaller negative grid voltage shuts the tube off sooner. |
| `KG1` | Overall current **divider** | **Classic gotcha:** `KG1` is in the denominator (`2 / KG1`), so **doubling `KG1` cuts current in half!** |
| `EX` | Power-law bend (usually `1.15–1.7`) | Higher `EX` curves more steeply upward at higher current. |
| `KP` | Cutoff-knee sharpness | Lower `KP` makes a wide, lazy cutoff tail; higher `KP` snaps sharply into cutoff. |
| `KVB` | Low-voltage curve softener | In triodes, higher `KVB` lifts and softens the low-`Vp` curves. |
| `VCT` | Horizontal shift (contact potential) | Slides the entire curve left (`VCT > 0`) or right (`VCT < 0`). |
| `IG1` | Positive-grid diode current at `+1 V` | Set `IG1=0` to disable grid current completely. |
| `CGK`, `CGP`, `CPK` | Interelectrode capacitances | Only matter for AC / high-frequency speed (especially `CGP` via Miller effect). |

---

## 8. Pentodes (`EL84`, `EL34`, `6L6GC`, `6V6GT`, `KT88`): just two extra ideas!

> **Want the full animated pentode story?** Read
> [How Pentodes Work — A Beginner's Visual & Animated Guide](pentode-junior-guide.md)
> or watch live electrons fly through `G1`, `G2`, and `G3` in the offline
> [Animated Pentode Junior Lab](../../interactive/pentode-junior-animation.html).

A power pentode inserts a second wire mesh — the **screen grid (`G2`)** —
between `G1` and `P`, and holds `G2` at a steady high voltage (like `+250 V`).
That changes the triode code in only **two places**:

```csharp
// Exact equivalent of KOREN_PENTODE in standard-analog.lib
(double ip, double ig2) ComputePentodeCurrents(
    double vp, double vg2, double vg1, double vk,
    double mu = 10.8, double ex = 1.296, double kg1 = 650.0, double kg2 = 1629.0,
    double kp = 114.0, double kvb = 58.9, double vct = 2.1)
{
    double vpk = vp - vk, vg2k = vg2 - vk, vg1k = vg1 - vk;

    // IDEA 1: Screen voltage Vg2k (not Vpk!) accelerates electrons past G1
    double x = kp * (1.0 / mu
        + vg1k / Math.Sqrt(1.0 + vg2k * vg2k)
        + vct * vg2k / (1.0 + kvb * kvb + vg2k * vg2k));
    double sp = Math.Log(1.0 + Math.Exp(Math.Min(30.0, x))) + Math.Max(x - 30.0, 0.0);
    double e1 = Math.Max(vg2k, 0.0) * sp / kp;
    double stream = Math.Pow(Math.Max(e1, 0.0), ex);

    // IDEA 2: Plate collects via atan(Vp / KVB); screen grabs a fixed slice
    double ip  = (2.0 / kg1) * stream * Math.Atan(Math.Max(vpk, 0.0) / kvb);
    double ig2 = (1.0 / kg2) * stream;
    return (ip, ig2);
}
```

1. **The screen (`G2`) replaces the plate (`P`) as the accelerator.** Because
   `G2` sits right in front of `K`, the cathode barely feels the plate — so `E1`
   depends on `Vg2k`, not `Vpk`.
2. **The plate collects electrons through `atan(Vp / KVB)`.** Below `KVB` (the
   **knee**), `atan` rises steeply; once `Vp >> KVB`, `atan` flattens near
   `π/2 ≈ 1.57`, creating the famous **flat pentode plateau**.

![Two-panel pentode plot: atan(Vp / KVB) collector curve on the left, and EL34 pentode mode versus triode-strapped mode intersecting at 250 V on the right.](../../figures/koren-pentode-plot.svg)

Look at the right panel: wiring `G2` to `250 V` produces a flat plateau, while
wiring `G2` straight to `P` (**triode-strapped**) tilts it right back into a
sloping triode curve — and **both cross at `(250 V, 99.3 mA)`**!

### Baby-Step Pentode Check: Why Raising `Vp` From `250 V` to `300 V` Barely Moves `EL34`!

Watch those exact two pentode ideas in action on `EL34` (`Vg2 = 250 V`, `Vg1 = −13.5 V`, `KVB = 58.9 V`):

```text
Step 1 — Screen Grid G2 sets the electron river (Notice Vp is NOT even in this step!):
  1 / MU       =  1 / 10.8                        = +0.0926
  G1 push      = -13.5 / sqrt(1 + 250²)           = -0.0540
  VCT nudge    = (2.1 × 250) / (1 + 58.9² + 250²) = +0.0080
  Net balance  = +0.0926 - 0.0540 + 0.0080        = +0.0466
  x            = 114 × 0.0466                     = +5.31  (clearly ON!)
  sp           = ln(1 + exp(5.31))                =  5.31
  e1           = 250 × 5.31 / 114                 = 11.65 V
  stream       = 11.65 ^ 1.296                    = 24.08
  Screen Ig2   = (1 / 1629) × 24.08               = 0.0148 A = 14.8 mA!

Step 2 — Now Plate P just collects from that fixed river using atan(Vp / 58.9):
  At Vp = 250 V:  atan(250 / 58.9) = atan(4.24) = 1.340 rad
                  Ip = (2 / 650) × 24.08 × 1.340 = 0.0993 A =  99.3 mA!

  At Vp = 300 V:  atan(300 / 58.9) = atan(5.09) = 1.377 rad  (barely moved!)
                  Ip = (2 / 650) × 24.08 × 1.377 = 0.1021 A = 102.1 mA!
                  (And Ig2 is STILL 14.8 mA because Vg2 never changed!)
```

Now you can see the whole magic of a pentode in two lines of grade-school
arithmetic: raising `Vp` by `+50 V` only nudged `atan(...)` from `1.340` to
`1.377` (`+2.8%`), so `Ip` barely moved from `99.3 mA` to `102.1 mA`! That is
why pentode plate curves look like flat tabletops!

---

## 9. Two sneaky SPICE bugs our library prevents

If you compare [`standard-analog.lib`](../../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib)
with old web netlists, you will notice three extra engineering safeguards:

![Two-panel safeguard plot: derivative continuity at x = 30 for min(30, x) versus min(x, 30) on the left, and EL34 low-screen-voltage cutoff cleanup on the right.](../../figures/koren-safety-tricks-plot.svg)

1. **`min(30, V(X,K))` + `max(V(X,K) - 30, 0)` (with `30` first!):**
   Without a cap, heavy grid overdrive drives `x > 709` and `exp(x)` overflows
   to `Infinity` (`NaN`). Above `x = 30`, `ln(1 + exp(x))` already equals `x` to
   13 digits, so switching to a straight line is exact and safe. Putting `30`
   **first** prevents a subtle tie bug right at `x = 30` where `min(x, 30)`
   would drop the derivative to `0` (orange spike above).
2. **Split `VCT * Vg2 / (1 + KVB² + Vg2²)` in `KOREN_PENTODE`:**
   In naive pentode netlists, `VCT / sqrt(1 + Vg2²)` leaks `7.1 mA` on an `EL34`
   at `Vg2 = 10 V` even when it should be cut off! Splitting `VCT` matches
   `VCT / Vg2` at normal screen voltages (`180–400 V`) and fades cleanly to `0`
   near `Vg2 = 0 V`.
3. **`**(-0.5)` instead of `/ sqrt(...)`:**
   Keeps `SpiceSharpBehavioral 3.2.0` symbolic derivatives exact for `.AC` gain
   and Newton convergence even when the cathode sits above ground.

---

## 10. Try it yourself in C# or SPICE (30-Second Quickstarts)

### C# Quickstart (Zero SPICE text needed!)

In a [console project](../intro.md#installation) with `SpiceSharpParser.CustomComponents`
installed, drop this into `Program.cs` to simulate the `ECC83` amplifier from
Section 3:

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

// Build the exact 3-part amplifier: 250 V supply + 100 kΩ resistor + ECC83 tube
foreach (double vg in new[] { -2.0, -1.5, -1.0 })
{
    var circuit = new Circuit(
        new VoltageSource("VB", "bplus", "0", 250.0),
        new Resistor("RP", "bplus", "plate", 100_000.0),
        new VoltageSource("VG", "grid", "0", vg));
    analog.AddEcc83(circuit, "X1", "plate", "grid", "0");

    var op = new OP("op");
    var vp = new RealVoltageExport(op, "plate");
    var ib = new RealPropertyExport(op, "VB", "i");

    foreach (int _ in op.Run(circuit))
        Console.WriteLine($"Vg = {vg,5:F1} V  ->  Vp = {vp.Value,6:F1} V,  Ip = {-ib.Value * 1000:F2} mA");
}
```

**Expected console output:**
```text
Vg =  -2.0 V  ->  Vp =  200.3 V,  Ip = 0.50 mA
Vg =  -1.5 V  ->  Vp =  172.3 V,  Ip = 0.78 mA
Vg =  -1.0 V  ->  Vp =  141.5 V,  Ip = 1.09 mA
```

Notice that moving `Vg` by `1.0 V` (from `−2.0 V` to `−1.0 V`) swung `Vp` by
**`−58.8 V`** — that's `58.8×` inverting voltage gain in 20 lines of C#!

### Three quick SPICE netlist experiments

#### Experiment 1: Verify the `ECC83` hand calculation

```spice
ECC83 hand-calculation check
.INCLUDE "standard-analog.lib"
VP p 0 250
VG g 0 -2
X1 p g 0 ECC83
.OP
.SAVE I(VP)
.END
```

**Expected:** `I(VP) ≈ −1.195 mA` (negative because current leaves the `+` pin
of `VP` into the plate).

**Line-by-Line Plain-English SPICE Decoder (Experiment 1):**
- `ECC83 hand-calculation check` — Line 1 of every SPICE file is always just a **human title** (SPICE ignores it as a label).
- `.INCLUDE "standard-analog.lib"` — Tells SPICE: *"Go open the built-in tube library file so you know what `ECC83` means!"*
- `VP p 0 250` — A **`V`**oltage source named `VP`, with its **`+`** wire on node `p` (plate) and its **`−`** wire on node `0` (ground), set to **`250 V`**.
- `VG g 0 -2` — A **`V`**oltage source named `VG`, between node `g` (grid) and `0` (ground), set to **`−2 V`**.
- `X1 p g 0 ECC83` — **`X`** always means *"drop in a subcircuit component!"* Here we drop in instance `X1` of an `ECC83`, wiring its 3 pins in exact **`P, G, K`** order: Plate → `p`, Grid → `g`, Cathode → `0` (ground).
- `.OP` — Tells SPICE: *"Run a DC **O**perating **P**oint check (find the quiet steady resting voltages and currents)."*
- `.SAVE I(VP)` — Tells SPICE: *"Please record the current flowing through voltage source `VP`."*
- `.END` — Marks the official bottom of the netlist.

#### Experiment 2: Test the `KG1` gotcha with `.STEP PARAM`

```spice
Sweep KG1 on ECC83
.INCLUDE "standard-analog.lib"
.PARAM scale=1
VP p 0 250
VG g 0 -2
X1 p g 0 ECC83 KG1={1381*scale}
.STEP PARAM scale LIST 0.5 1 2
.OP
.SAVE I(VP)
.END
```

**Expected:** `scale=0.5` doubles current (`2.39 mA`), `scale=1` gives
`1.195 mA`, and `scale=2` halves current (`0.597 mA`).

**Line-by-Line Plain-English SPICE Decoder (Experiment 2):**
- `Sweep KG1 on ECC83` — Title line.
- `.INCLUDE "standard-analog.lib"` — Loads the built-in `ECC83` subcircuit definition.
- `.PARAM scale=1` — Creates a named variable (like `double scale = 1;` in C#) that we can plug into formulas inside curly braces `{...}`.
- `VP p 0 250` and `VG g 0 -2` — Same `250 V` plate supply and `−2 V` grid bias as Experiment 1.
- `X1 p g 0 ECC83 KG1={1381*scale}` — Places our `ECC83` tube, **and overrides its default `KG1` parameter** using the math expression `{1381*scale}`. When `scale=0.5`, `KG1` becomes `690.5`; when `scale=2`, `KG1` becomes `2762`.
- `.STEP PARAM scale LIST 0.5 1 2` — Tells SPICE: *"Run the whole simulation **3 separate times**, automatically swapping `scale` through `0.5`, then `1`, then `2`!"*
- `.OP` / `.SAVE I(VP)` / `.END` — Runs the resting DC operating point for each of the 3 steps, saves the plate supply current, and finishes.

#### Experiment 3: Wire `EL34` as a pentode vs. a triode

```spice
EL34 pentode vs triode at 250 V
.INCLUDE "standard-analog.lib"
VP1 p1 0 250
VS1 s1 0 250
VG1 g1 0 -13.5
XPENT p1 s1 g1 0 EL34
VP2 p2 0 250
VG2 g2 0 -13.5
XTRI p2 p2 g2 0 EL34
.OP
.SAVE I(VP1) I(VS1) I(VP2)
.END
```

**Expected:** Both tubes run at `Vp = Vg2 = 250 V`, so `I(VP1) = −99.3 mA`,
`I(VS1) = −14.8 mA`, and `I(VP2)` carries both combined (`−114.1 mA`). Change
`VP1` and `VP2` from `250` to `300`: the pentode plate barely moves
(`−102.1 mA`), while the triode-strapped total jumps to `−180.7 mA`
(`157.8 mA` plate + `22.9 mA` screen)!

**Line-by-Line Plain-English SPICE Decoder (Experiment 3):**
- `EL34 pentode vs triode at 250 V` / `.INCLUDE "standard-analog.lib"` — Title + load tube library.
- `VP1 p1 0 250`, `VS1 s1 0 250`, `VG1 g1 0 -13.5` — Three DC power supplies for **Tube #1 (Pentode)**: Plate `p1 = +250 V`, separate Screen `s1 = +250 V`, Control Grid `g1 = −13.5 V`.
- `XPENT p1 s1 g1 0 EL34` — Places an `EL34` in **`P, G2, G1, K`** pin order: Plate → `p1`, Screen → `s1` (separate steady supply!), Control Grid → `g1`, Cathode → `0` (ground).
- `VP2 p2 0 250`, `VG2 g2 0 -13.5` — Only **two** supplies for **Tube #2 (Triode-Strapped)** — notice there is no separate screen supply!
- `XTRI p2 p2 g2 0 EL34` — Look closely at the first two pins: **`p2 p2`**! That single trick ties both Plate `P` and Screen `G2` to the exact same wire `p2`, turning the `EL34` pentode into a triode!
- `.OP` / `.SAVE I(VP1) I(VS1) I(VP2)` / `.END` — Solves both side-by-side tubes at once and saves Tube #1's plate current (`I(VP1)`), Tube #1's screen current (`I(VS1)`), and Tube #2's combined plate+screen current (`I(VP2)`).

---

## 11. Wait, I'm Still Confused! (Honest Beginner Q&A)

- **Why is `I(VP)` negative in SPICE?**
  SPICE counts current as positive when flowing *into* a voltage source's `+`
  pin. A power supply *delivers* current **out** of its `+` pin into the tube
  plate, so SPICE puts a minus sign in front: `I(VP) = −Ip`. Think of your bank
  account: sending `$10` *out* to a friend shows up as `−$10` on your statement!
- **Wait — why is the grid voltage NEGATIVE (`−1.5 V`), and where do electrons go if `Ig = 0`?**
  Electrons have a negative charge, so a negative grid *repels* them away from
  touching the grid wires! They still squeeze right through the wide empty
  spaces *between* the grid wires on their way to the positive `+250 V` plate —
  so current flows cleanly from `K` to `P`, while **zero** current enters or
  leaves the grid wire (`Ig = 0`)!
- **Why does `BPLATE` say `2 / KG1` instead of `1 / KG1`?**
  Historical SPICE compatibility. Koren's 1996 formula added two power terms
  (`PWR + PWRS`) to zero out negative numbers, giving `2 * E1^EX` when positive.
  Keeping `2` means standard published `KG1` numbers from tube websites drop
  straight in without multiplying or dividing by 2.
- **Why do we put `1 TΩ` (`1,000,000,000,000 Ω`) resistors across the tube pins?**
  When a tube shuts off (`Ip ≈ 0`), SPICE's math solver can panic if a wire
  appears completely disconnected ("floating node / singular matrix"). A `1 TΩ`
  resistor conducts only `0.25 nanoamps` at `250 V` — completely invisible to
  your ears and measurements, yet enough to keep SPICE's math rock-solid!
- **Where are the heater (filament) pins?**
  The model assumes the tube has already finished its 15-second warm-up and is
  glowing steadily at operating temperature, so the `6.3 V` heater wires are
  omitted to keep circuits simple and fast.
- **What happens if `Vg` goes positive (`Vg > 0`)?**
  Plate current keeps rising smoothly (overflow-safe via the `x = 30` splice),
  and `BGRID` turns on so the now-positive grid attracts electrons and draws
  diode current `IG1 * Vgk^1.5` — creating classic guitar-amp overdrive!

---

## 12. 30-Second Sanity Check (Predict Before Peeking!)

Test your new kitchen-table intuition on these 4 quick puzzles — **guess in
your head first**, then click to peek!

1. **Puzzle 1 (Load-Line Seesaw):** In our 3-part `ECC83` amplifier (`B+ = 250 V`, `Rp = 100 kΩ`), suppose the grid wiggles so that plate current rises to **`1.50 mA`**. What is the plate voltage `Vp` right now?
   <details><summary>Click to peek at the answer</summary>
   Every `1.00 mA` drops `100 V` across `100 kΩ`, so `1.50 mA` drops `150 V`. Subtract from the ceiling: `250.0 V − 150.0 V =` **`100.0 V`**! (Notice current went UP, so plate voltage went DOWN!)
   </details>

2. **Puzzle 2 (The `KG1` Trap):** An `ECC83` draws `1.20 mA` with `KG1 = 1381`. You edit your netlist to `KG1 = 2762` (twice as big). Will the new plate current be `2.40 mA` or `0.60 mA`?
   <details><summary>Click to peek at the answer</summary>
   **`0.60 mA`**! Because `KG1` is in the denominator (`2 / KG1`), doubling `KG1` cuts plate current in HALF!
   </details>

3. **Puzzle 3 (Grid Leverage Check):** An `ECC83` has `MU ≈ 100` and sits at `Vp = 200 V`. Roughly how negative must the grid be before the tube shuts almost completely OFF (cutoff)?
   <details><summary>Click to peek at the answer</summary>
   Divide plate voltage by `MU`: `200 V ÷ 100 = 2.0 V` → around **`−2 V` to `−3 V`**! (Koren's smooth Softplus tail keeps a tiny trickle until about `−3.5 V`.)
   </details>

4. **Puzzle 4 (Pentode Trick):** In Experiment 3, changing `VP1` from `250 V` to `300 V` barely moved the pentode's plate current (`99.3 mA → 102.1 mA`). Which wire would you have to raise from `250 V` to `300 V` to make the pentode's current jump dramatically?
   <details><summary>Click to peek at the answer</summary>
   The **Screen Grid `G2` (`VS1`)**! In a pentode, `G2` sits right in front of the cathode and controls electron acceleration, while the plate just collects whatever arrives!
   </details>

- **Where should I go next?**
  Play with the sliders in the
  [Koren Junior Playground](../../interactive/koren-junior-playground.html),
  explore all 12 tubes and animations in the
  [Full Interactive Explorer](../../interactive/vacuum-tubes-explorer.html), or
  browse complete HiFi circuits in
  [Analog Special-Function Subcircuit Library](../analog-subcircuits.md#vacuum-triodes).
