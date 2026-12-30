# Lab 5 Guide: How Coupling Capacitors (`Cc`) & Audio Bandwidth Work

[Open Interactive Lab 5](../../interactive/tube-coupling-bandwidth-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 4 Guide](tube-guitar-overdrive-junior-guide.md) · [Lab 6 Guide →](tube-nfb-damping-junior-guide.md)

**Stage 1's plate sits way up at `+172 V DC`, while Stage 2's grid needs to sit
peacefully at `0 V DC` (or `−1.5 V` relative to its cathode).**
Wire Stage 1's plate straight into Stage 2's grid and `+172 V` slams Stage 2
wide open into total grid-diode meltdown!

The hero that lets two tube stages talk cleanly is a humble two-part bridge: a
**Coupling Capacitor (`Cc`)** plus a **Grid-Leak Resistor (`Rg`)**. Together
with Stage 2's **Miller capacitance (`Cin`)**, they define your amplifier's
entire `20 Hz – 20 kHz` audio window!

> **Play while you read!** Open the offline
> [Lab 5 Interactive Animation](../../interactive/tube-coupling-bandwidth-lab.html)
> to watch `Cc` strip off `+172 V DC`, slide the test frequency across the
> `20 Hz – 20 kHz` hearing band, and swap Stage 2 to a Cathode Follower!

---

## If You're Still Confused, Start With These Six Sentences

1. **A coupling capacitor (`Cc`) is a DC wall and an AC doorway.** The plate
   side may sit at `+170 V` DC, while the next grid must sit near `0 V` DC;
   `Cc` blocks the DC difference completely.
2. **The same `Cc` forms a high-pass filter with the next stage's grid
   resistor (`Rg`).** Its cutoff is `f_c = 1 / (2π Rg Cc)`; frequencies below
   that corner are attenuated, so too small a coupling cap loses bass.
3. **The treble end has a separate low-pass filter.** The previous stage's
   output resistance, any grid-stopper resistor, and the next tube's Miller
   input capacitance form a low-pass corner; too much resistance or
   capacitance dulls high frequencies.
4. **The audio band is a window, roughly `20 Hz–20 kHz` (or wider for HiFi).**
   The coupling network must keep the whole window flat: big enough `Cc` for
   bass, small enough series resistance/Miller capacitance for treble.
5. **`Cc` must be rated for the full DC voltage difference.** A `100 nF`
   capacitor at `172 V` DC is normal in a tube amp; a low-voltage capacitor can
   break down even though the audio voltage across it is small.
6. **Component values are tradeoffs.** Bigger `Cc` extends bass but can be
   physically large and leaky; smaller `Rg` reduces Miller/treble loss but
   loads the previous stage more heavily.

### What This Lab Is NOT

- **Not a "DC blocker only."** Every coupling capacitor also sets a bass
  high-pass corner; changing `Cc` changes the sound even though DC blocking
  still works.
- **Not a treble-cut control.** The bass roll-off comes from `Cc` and `Rg`;
  the treble roll-off comes from `R_stop`/source resistance with input/Miller
  capacitance.
- **Not "bigger is always better."** Very large coupling caps can increase
  leakage, size, and recovery time after overload; the right value is chosen
  for the desired low-frequency corner and stage impedance.
- **Not a power-supply filter.** Coupling caps pass audio between stages;
  decoupling caps filter the `B+` rail.
- **Not negligible in a multistage amp.** Several AC-coupled stages can stack
  bass roll-offs and phase shifts, making the total low-frequency response
  worse than any single stage suggests.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine two musical neighbors living in **different floors of an apartment building**:
* **Stage 1's Plate** lives way up on the **172nd floor (`+172.3 V DC`)** — bouncing slightly up and down by `±10` feet as music plays (from floor `162` to floor `182`).
* **Stage 2's Grid** lives peacefully on the **ground floor (`0 V DC`)** — and remember from Lab 1 and Lab 4: if anything EVER pushes Stage 2's Grid way above ground floor, Stage 2 melts down into total overload!

So here is the #1 puzzle of EVERY multi-stage amplifier ever invented:
> *"How do I pass Stage 1's `±10`-foot musical bounce straight into Stage 2's ground-floor Grid — **WITHOUT dropping the entire 172-foot building height onto Stage 2's head?!**"*

You can't tie a bare copper wire between them — that slams `+172.3 V` straight onto Stage 2's Grid!

Instead, you drop a **stiff `172.3`-foot wooden pole** (a **Coupling Capacitor, `Cc`**) vertically between the two floors!
* **During total silence:** The top of the pole sits at floor `+172.3`, the bottom of the pole sits peacefully at floor `0.0` (held gently at floor `0` by a soft bungee cord — our **Grid-Leak Resistor, `Rg`**!). Because the pole itself holds the entire `172.3`-foot height difference, Stage 2 feels **`0.0 V` of crushing DC pressure!**
* **When music moves Stage 1 UP `10` feet (to `+182.3`):** The stiff `172.3`-foot pole pushes Stage 2 UP `10` feet (to `+10.0`)!
* **When music moves Stage 1 DOWN `10` feet (to `+162.3`):** The stiff pole pulls Stage 2 DOWN `10` feet (to `−10.0`)!

**Mission accomplished! The `+172.3 V DC` stayed trapped inside the pole, while 100% of the `±10 V` AC music hopped right across!**

Wait — why does a coupling circuit ALSO create **two walls** at the edges of human hearing (`20 Hz` deep bass and `20 kHz` crisp treble)?
1. **The Bass Wall (`Cc` + `Rg`):** Think of pushing slow ocean swells vs. quick ripples through a **rubber drumhead**. Quick ripples zip straight through a small drumhead effortlessly; super-slow `30 Hz` bass swells need a **big, stretchy drumhead (`47 nF`)** or else the drumhead stretches too tightly and blocks your deep bass!
2. **The Treble Wall (`R_stopper` + Miller `Cin`):** Imagine trying to shake a heavy revolving door (`Cin`) back and forth `20,000` times per second (`20 kHz`) using a **skinny rubber band (`R_stopper = 120 kΩ`)** instead of a solid stick (`10 kΩ`)! Even though an `ECC83`'s physical wires inside the glass only have `1.6 pF` of capacitance, the tube's **`60×` inverted gain** multiplies that tiny capacitance into a whopping **`99.6 pF` virtual anchor** (**the Miller Effect!**). Try pushing `99.6 pF` through a huge `120 kΩ` resistor, and your cymbals get muffled right at `10.3 kHz`!

That is the entire secret of audio bandwidth. Let's decode every single symbol before we watch a note cross the bridge in slow motion!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every letter, Greek symbol, and unit in Lab 5 explained simply:

| Symbol or Term | Plain-English Translation | Everyday Analogy |
| --- | --- | --- |
| **`Cc` (Coupling Cap)** | Capacitor bridging Stage 1's Plate to Stage 2's Grid. Blocks steady `+172 V DC` while passing AC music cleanly! | A flexible rubber drumhead stretched across a water pipe (or a stiff `172 V` spacing pole). |
| **`Rg` (Grid-Leak Resistor)** | Large resistor (`220 kΩ – 1 MΩ`) tying Stage 2's Grid to Ground (`0 V`) so it never floats away. | A gentle anchor rope keeping Stage 2 centered at sea level (`0 V`). |
| **Bandwidth (`20 Hz – 20 kHz`)** | The full range of musical pitches human ears can hear — from lowest pipe-organ bass (`20 Hz`) to highest cymbal air (`20 kHz`). | The open "window" your music travels through cleanly. |
| **`−3 dB` Corner (`f_low`, `f_high`)** | The exact pitch where volume drops by `3 dB` (voltage shrinks to `70.7%`, power drops by half) — marking the edge of your window! | The left and right wooden frames of your audio window. |
| **High-Pass Filter (Bass Wall)** | Passes HIGH pitches cleanly and cuts super-LOW pitches (and `0 Hz` DC!). Formed by `Cc` and `Rg`. | A mesh screen that stops steady DC boulders while letting musical ripples pass. |
| **Low-Pass Filter (Treble Wall)** | Passes LOW/MID pitches cleanly and cuts super-HIGH pitches. Formed by `R_drive` pushing into Stage 2's `Cin`. | Trying to wag a heavy tail faster than your muscles can move it. |
| **`R_out1`** | Stage 1's internal output impedance (`~38 kΩ` for an `ECC83` with `RP = 100 kΩ`). Acts like a built-in resistor behind Stage 1! | How narrow the water pipe feeding the bridge is. |
| **`R_stopper` (`RSTOP`)** | Small resistor (`10 kΩ` HiFi, up to `120 kΩ+` guitar) right before Stage 2's Grid to block radio hiss and soften overdrive. | A tiny strainer right in front of Stage 2's Grid. |
| **`R_drive`** | Total resistance pushing high-frequency audio into Stage 2's input capacitance: `(R_out1 ∥ Rg) + R_stopper`. | Total stiffness of the stick you're using to shake the revolving door. |
| **Miller Capacitance (`Cin`)** | Because an inverting tube (`−60×`) swings its Plate `60×` in the *opposite* direction of its Grid, a tiny `1.6 pF` internal gap feels **`61×` heavier (`99.6 pF`)**! | Pushing a revolving door while someone on the other side pushes `60×` harder against you! |
| **Cathode Follower** | A buffer tube (`12BH7A`) whose output follows the input in the SAME direction (`+0.95×` gain) — erasing the Miller Effect (`Cin = 3.1 pF`!). | Pushing a door that glides freely WITH your hand instead of fighting back! |
| **`nF` / `pF`** | Nanofarad (`10⁻⁹ F`, billionths) and Picofarad (`10⁻¹² F`, trillionths). `1 nF = 1,000 pF`; `1 µF = 1,000 nF`. | Tiny measuring spoons for capacitors (`47 nF` = coupling; `99.6 pF` = Miller). |
| **Reactance (`Xc`)** | A capacitor's "frequency-dependent resistance": `Xc = 1 ÷ (2π × f × C)`. Huge at bass (`0 Hz = ∞ Ω`), tiny at treble! | A toll gate that charges $1,000 for slow bass waves and 1¢ for fast treble waves. |
| **Leaky Cap** | An old, damaged capacitor that stops blocking DC perfectly and lets microamps of `+200 V` drip onto the next tube's Grid! | A cracked rubber drumhead dripping high-pressure water into the wrong room! |

</details>

---

## Visual Summary: How to Read the Coupling & Bandwidth Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Coupling schematic](../../figures/tube-lab-coupling-bandwidth-diagram.svg) | `Cc` between a `+172 V` plate and `Rg` to ground, plus `R_stop` and Miller `Cin` at the grid | Trace the DC path: the plate is at high voltage, `Cc` blocks DC, and `Rg` holds the next grid at `0 V`. Trace the AC path: `Cc` and `Rg` form the high-pass corner; `R_stop` and `Cin` form the low-pass corner. |
| [DC and Bode plot](../../figures/tube-lab-coupling-bandwidth-plot.svg) | Left: `+172 V` DC stripped off by `Cc`. Right: `2 Hz–200 kHz` Bode response comparing HiFi, a tiny `2 nF` cap, and Miller treble roll-off | Left: the output settles to `0 V` DC while the AC wiggle passes. Right: flat middle = passband; roll-off at the left edge = bass loss; roll-off at the right edge = treble loss. |

**How to read the Bode plot:** the x-axis is log frequency; the y-axis is
level in dB relative to the midband. The flat shelf in the middle is the audio
window your stage passes faithfully. The low-frequency corner is set by
`1 / (2π Rg Cc)` — replacing `100 nF` with `2 nF` moves that corner up by
`50×`. The high-frequency corner is set by the series resistance and Miller
capacitance — the `ECC83` gain stage shows the treble corner falling earlier
than a cathode follower with lower Miller capacitance.

---

## 1. The Rubber-Drumhead Analogy (Block DC, Pass AC!)

Think of a **Coupling Capacitor (`Cc`)** as a flexible **rubber drumhead
stretched tightly across a water pipe**:
- **Steady pressure (`+172 V DC`):** Pushes the drumhead slightly to one side —
  and then **stops dead**! Not a single drop of steady DC water ever crosses to
  the other side.
- **Fast vibrations (`AC music`):** Make the drumhead vibrate back and forth,
  transmitting the exact same musical wiggle cleanly into Stage 2!

Right after `Cc`, you **must** place a **Grid-Leak Resistor (`Rg`, typically
`220 kΩ–1 MΩ`)** from Stage 2's grid to ground (`0 V`):
- `Rg` gently pins Stage 2's average DC voltage right at **`0 V`** (without
  `Rg`, the grid floats in midair and SPICE reports a singular matrix!).
- Keep `Rg` large (`>= 220 kΩ`) so it doesn't steal Stage 1's audio signal.

![Lab 5 schematic showing coupling capacitor Cc blocking +172 V DC into Rg for the bass corner and R_stop plus Miller Cin forming the treble corner.](../../figures/tube-lab-coupling-bandwidth-diagram.svg)

---

## 2. The Two Walls of the `20 Hz – 20 kHz` Audio Window

Human hearing runs roughly from **`20 Hz`** (deep subwoofer rumble) up to
**`20 kHz`** (crisp cymbal shimmer). Every RC-coupled tube stage automatically
forms **one low-frequency wall** and **one high-frequency wall**:

![Lab 5 coupling plot showing +172 V DC stripped off by Cc on the left, and the full 2 Hz to 200 kHz audio bandwidth Bode plot comparing HiFi, tiny 2 nF bass loss, and ECC83 Miller treble roll-off on the right.](../../figures/tube-lab-coupling-bandwidth-plot.svg)

### Wall 1 — Bass Cutoff (High-Pass Filter set by `Cc` and `Rg`)

```text
f_low  =  1 ÷ (2π × (R_out1 + Rg) × Cc)
```

| `Cc` + `Rg` choice | `f_low` (−3 dB) | How it sounds |
| --- | ---: | --- |
| `Cc = 2 nF`, `Rg = 220 kΩ` | **`308 Hz`** | Thin AM-radio sound — all deep bass vanished! |
| `Cc = 22 nF`, `Rg = 470 kΩ` | **`14.2 Hz`** | Tight, punchy guitar amp low end. |
| `Cc = 47 nF`, `Rg = 470 kΩ` | **`6.7 Hz`** | Ruler-flat HiFi bass (`−0.5 dB` at `20 Hz`!). |

### Wall 2 — Treble Cutoff (Low-Pass Filter set by `R_drive` and Miller `Cin`)

```text
f_high  =  1 ÷ (2π × R_drive × Cin_stage2)
```

Here `R_drive = (R_out1 ∥ Rg) + R_stopper` (Stage 1's `~38 kΩ` output
impedance plus any grid stopper resistor in front of Stage 2):

| Stage 2 tube + stopper (`R_stopper`) | Stage 2 `Cin` | `f_high` (−3 dB) | Takeaway |
| --- | ---: | ---: | --- |
| `ECC83` Gain Stage + `10 kΩ` stopper | `99.6 pF` | **`35.4 kHz`** | Great HiFi highs! |
| `ECC83` Gain Stage + `120 kΩ` stopper | `99.6 pF` | **`10.3 kHz`** | **Dull, muffled treble** (`−6.8 dB` at `20 kHz`!) |
| `12BH7A` Cathode Follower + `120 kΩ` | `3.1 pF` | **`331 kHz`** | Follower kills Miller → effortless treble! |

> **Worked Real-World Example — Why Vintage Amp Techs ALWAYS Check for "Leaky" Coupling Caps First!**
> Suppose a 1965 paper-in-oil coupling cap `Cc` degrades over 60 years and develops a tiny internal DC leak (like a `10 MΩ` resistor in parallel). Even `10 µA` leaking from `+200 V` across a `470 kΩ` grid-leak resistor `Rg` raises the next power tube's grid by **`+4.7 V`**, wiping out its negative bias and making the power tube **red-plate and self-destruct**! Always use fresh `400–630 V` polypropylene film caps (`Cc`) between high-voltage tube stages!

---

## Slow-Motion Freeze-Frame: Follow ONE Musical Note Across `Cc` Pin-by-Pin!

Let's freeze time on our exact HiFi bridge (`Stage 1 Plate p1` resting at **`+172.3 V DC`**, **`Cc = 47 nF`**, **`Rg = 470 kΩ`**, `Stage 2 Grid g2` resting at **`0.0 V DC`**) as a clean `1 kHz` musical note swings Stage 1's Plate by **`±10.0 V`**!

*(Quick check: at `1 kHz`, how much resistance/reactance does `Cc = 47 nF` put up? `Xc = 1 ÷ (6.283 × 1,000 × 0.000000047) = 3.39 kΩ` — tiny compared to `Rg = 470 kΩ`! So `99.3%` of the note sails effortlessly across!)*

### Frame 1: Total Silence (Idle / Resting DC State)
No music is playing yet. `Cc` charges up once when you flip the power switch — and then holds steady:

```text
  Left Side of Cc (Plate p1):    Resting high-voltage DC   -->  V(p1)  = +172.3 V DC
  Right Side of Cc (Grid g2):    Anchored by Rg (470 kΩ)   -->  V(g2)  =    0.0 V DC
  Steady DC Current through Cc:  Capacitors BLOCK DC!      -->  I_dc   =    0.000 mA
  Voltage Stored INSIDE Cc:      Left minus Right =
                                 +172.3 V − 0.0 V          -->  V(Cc)  = +172.3 V  (locked in!)
```

Think of `Cc` now as a **charged `172.3 V` spacer** sitting permanently between Stage 1 and Stage 2!

### Frame 2: Positive Wave Peak (`V(p1)` jumps UP by `+10.0 V` to `+182.3 V`)
Your `1 kHz` note pushes Stage 1's Plate UP from `+172.3 V` to **`+182.3 V`**:

```text
  Left Side of Cc (Plate p1):    +172.3 V + 10.0 V         -->  V(p1)  = +182.3 V
  Voltage Stored INSIDE Cc:      Too fast (0.25 ms!) to discharge through 470 kΩ!
                                 Still locked at           -->  V(Cc)  = +172.3 V
  Right Side of Cc (Grid g2):    Left Side MINUS Stored Charge:
                                 +182.3 V − 172.3 V        -->  V(g2)  =  +10.0 V! (actually +9.93 V)
```

**BOOM!** Stage 1 moved from `+172.3 V → +182.3 V`, and Stage 2 magically moved from `0.0 V → +10.0 V`! The `+172.3 V` DC disappeared as if it never existed!

### Frame 3: Negative Wave Valley (`V(p1)` drops DOWN by `−10.0 V` to `+162.3 V`)
Half a cycle later (`0.5 ms` later!), Stage 1's Plate drops DOWN to **`+162.3 V`**:

```text
  Left Side of Cc (Plate p1):    +172.3 V − 10.0 V         -->  V(p1)  = +162.3 V
  Voltage Stored INSIDE Cc:      Still locked firmly at    -->  V(Cc)  = +172.3 V
  Right Side of Cc (Grid g2):    Left Side MINUS Stored Charge:
                                 +162.3 V − 172.3 V        -->  V(g2)  =  −10.0 V! (actually −9.93 V)
```

### Bonus Freeze-Frame: Why a Tiny `Cc = 2 nF` Murders Deep `50 Hz` Bass!
Now swap `Cc` from `47 nF` down to a tiny **`2 nF`**, `Rg = 220 kΩ`, and play a deep **`50 Hz` bass guitar note (`±10.0 V`)**:

```text
  Reactance of 2 nF at 50 Hz:    Xc = 1 ÷ (6.283 × 50 × 0.000000002) = 1,591,500 Ω (1.59 MΩ!!)
  Compare Xc vs. Rg:             1.59 MΩ giant roadblock in front of 220 kΩ!
  Fraction reaching Stage 2:     220 kΩ ÷ (1,590 kΩ + 220 kΩ)  ≈  0.12  (ONLY 12%!)
  Stage 2 Grid Voltage:          12% of ±10.0 V            -->  V(g2)  =  ±1.2 V! (88% LOST!)
```

Look how crystal-clear that arithmetic is: at `50 Hz`, a tiny `2 nF` cap puts up a **`1.59 MΩ` brick wall**, swallowing `88%` of your bass note before Stage 2 ever hears it! Swap back to `47 nF` (`Xc` drops `23.5×` to just `68 kΩ` at `50 Hz`, tiny next to `470 kΩ`!), and **`99%`** of your deep bass thunders right through!

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

1. **Scenario 1 — The Healthy HiFi Sweet Spot (`Cc = 47 nF`, `Rg = 470 kΩ`, `R_stopper = 10 kΩ`):**
   * **The two walls:** Bass corner `f_low = 6.7 Hz` (way below `20 Hz`!); Treble corner `f_high = 35.4 kHz` (way above `20 kHz`!).
   * **What you actually hear:** Effortless, wide-open, lifelike music from subterranean pipe-organ rumble all the way to airy brushed cymbals — less than `0.5 dB` loss at the edges of human hearing!
2. **Scenario 2 — Beginner Mistake: Grabbing a Tiny `2 nF` (`0.002 µF`) Cap From the Bin by Accident:**
   * **What goes wrong:** `f_low` rockets up to **`308 Hz`** — right in the middle of middle-C on a piano!
   * **What you actually hear:** Thin, tinny, tiny-clock-radio sound! Kick drums sound like tapping a cardboard box, and bass guitar practically disappears!
   * **1-Step Fix:** Swap `Cc` up to **`22 nF`** (punchy guitar) or **`47 nF – 100 nF`** (full-range HiFi)!
3. **Scenario 3 — Beginner Mistake: Putting a Huge `120 kΩ` Stopper Directly Ahead of an `ECC83` Gain Stage:**
   * **What goes wrong:** That `120 kΩ` resistor adds to Stage 1's `35 kΩ` drive resistance (`155 kΩ` total) pushing against Stage 2's **`99.6 pF` Miller capacitance**, dragging the treble wall down to **`10.3 kHz`** (`−6.8 dB` lost at `20 kHz`!).
   * **What you actually hear:** Someone threw a thick wool blanket over your speakers — acoustic guitars lose their sparkle, vocals sound dull and nasal!
   * **1-Step Fix:** Either keep `R_stopper` small (`1 kΩ – 10 kΩ`) for HiFi, OR put a **Cathode Follower (`12BH7A`, `Cin = 3.1 pF`)** in front of heavy loads so `f_high` jumps above `330 kHz`!
4. **Scenario 4 — Dangerous Vintage Mistake: Using a `50 V` Ceramic Cap for `Cc` Instead of a `400 V` Film Cap:**
   * **What goes wrong:** Remember Frame 1! A permanent `+172.3 V DC` (and `+250 V` during cold warm-up!) sits across `Cc` every second the amp is powered on! A `50 V` cap arcs straight through internally and turns into a dead short!
   * **What you actually hear:** A loud **POP**, sudden terrible roaring distortion, and a glowing red-hot Stage 2 tube as `+250 V` hits its Grid!
   * **1-Step Fix:** Always choose polypropylene/polyester film capacitors rated for **`400 V` or `630 V` DC** for every interstage coupling cap in a vacuum-tube amp!

---

## 3. Guided Exercises in Interactive Lab 5

Open [tube-coupling-bandwidth-lab.html](../../interactive/tube-coupling-bandwidth-lab.html)
and try:

1. **HiFi Flat Bandwidth:** Click **Story 1** (`Cc = 47 nF, Rg = 470 kΩ`).
   Notice both the orange bass dot (`6.7 Hz`) and teal treble dot (`35.4 kHz`)
   sit comfortably *outside* the shaded `20 Hz – 20 kHz` hearing window!
2. **Kill the Bass:** Click **Story 2** (`Cc = 2 nF`, test tone at `50 Hz`).
   Watch the Stage-2 teal wave collapse right inside the animated bridge while
   the orange bass dot jumps into the middle of the hearing band!
3. **Kill the Treble with Miller Capacitance:** Click **Story 3** (`R_stopper =
   120 kΩ` into `ECC83`). Notice the teal treble dot plunges down to `10.3 kHz`
   — half the top octave is gone!
4. **Fix Treble Instantly with a Cathode Follower:** Click **Story 4** (same
   `120 kΩ` stopper, Stage 2 swapped to `12BH7A` Cathode Follower). Watch the
   entire treble roll-off vanish off the right side of the graph (`> 300 kHz`)!

---

## 4. Run It Yourself in C# or SPICE

### C# Quickstart (`Program.cs`): Verify `+172 V DC` Before `Cc` → `0.0 V DC` After `Cc`!

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
var c = new Circuit(
    new VoltageSource("VB", "b", "0", 250.0),
    new Resistor("RP1", "b", "p1", 100_000.0),
    new VoltageSource("VG1", "g1", "0", -1.5),
    new Capacitor("CC", "p1", "g2", 47e-9),      // Strips +172 V DC!
    new Resistor("RG2", "g2", "0", 470_000.0));  // References Stage 2 to 0 V!
analog.AddEcc83(c, "X1", "p1", "g1", "0");

var op = new OP("op");
var vp1 = new RealVoltageExport(op, "p1");
var vg2 = new RealVoltageExport(op, "g2");
foreach (int _ in op.Run(c))
    Console.WriteLine($"Before Cc: V(p1) = +{vp1.Value:F1} V DC  |  After Cc: V(g2) = {vg2.Value:F3} V DC");
```

**Expected output:**
```text
Before Cc: V(p1) = +172.3 V DC  |  After Cc: V(g2) = 0.000 V DC
```

#### Quick Plain-English C# Decoder
* `new VoltageSource("VG1", "g1", "0", -1.5)` — Holds Stage 1's Grid steady at `−1.5 V` DC bias so Stage 1's Plate rests cleanly at `+172.3 V`.
* `new Capacitor("CC", "p1", "g2", 47e-9)` — Inserts our `47 nF` (`47 × 10⁻⁹ F`) rubber-drumhead coupling capacitor between Stage 1's Plate `"p1"` and Stage 2's Grid `"g2"`.
* `new Resistor("RG2", "g2", "0", 470_000.0)` — Gently ties Stage 2's Grid `"g2"` down to `0 V` floor level with `470 kΩ`.
* `new OP("op")` — Checks steady DC silence: confirms `+172.3 V DC` stays trapped on `"p1"` while `"g2"` rests peacefully at **`0.000 V DC`**!

### Quick SPICE `.AC` Sweep: Measure Both `-3 dB` Corners Automatically!

```spice
ECC83 interstage bandwidth check
.INCLUDE "standard-analog.lib"
VB b 0 250
RP1 b p1 100k
VG1 g1 0 DC -1.5 AC 1
X1 p1 g1 0 ECC83
CC p1 g2a 47n
RG g2a 0 470k
RSTOP g2a g2 10k
RP2 b p2 100k
X2 p2 g2 0 ECC83
.AC DEC 25 2 200k
.SAVE VM(g2)
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

Every single line of that two-stage bandwidth netlist translated into plain English:

```text
Line 1:  ECC83 interstage bandwidth check
         -> Title line at the top of the SPICE file.

Line 2:  .INCLUDE "standard-analog.lib"
         -> Loads our real ECC83 model — INCLUDING its real physical Cgp & Cgk internal capacitances
            so SPICE automatically calculates the real Miller Effect for us!

Line 3:  VB b 0 250
         -> Shared +250 V B+ power supply feeding BOTH Stage 1 and Stage 2.

Line 4:  RP1 b p1 100k
         -> Stage 1's 100 kΩ plate load resistor between +250 V ("b") and Plate 1 ("p1").

Line 5:  VG1 g1 0 DC -1.5 AC 1
         -> Stage 1's input: −1.5 V resting bias PLUS a 1 V AC sweep signal across all frequencies.

Line 6:  X1 p1 g1 0 ECC83
         -> Stage 1 ECC83 tube (Plate="p1", Grid="g1", Cathode="0") — creates ~38 kΩ R_out1!

Line 7:  CC p1 g2a 47n
         -> Our 47 nF coupling capacitor blocking +172.3 V DC between Plate 1 ("p1") and node "g2a".

Line 8:  RG g2a 0 470k
         -> Stage 2's 470 kΩ grid-leak resistor anchoring "g2a" to Ground ("0") -> sets f_low = 6.7 Hz!

Line 9:  RSTOP g2a g2 10k
         -> 10 kΩ grid stopper between "g2a" and Stage 2's actual Grid pin "g2" -> sets f_high = 35.4 kHz!

Line 10: RP2 b p2 100k
         -> Stage 2's 100 kΩ plate resistor (giving Stage 2 full −60× inverting gain so Miller Cin = 99.6 pF!).

Line 11: X2 p2 g2 0 ECC83
         -> Stage 2 ECC83 tube! Without X2 connected AND amplifying, Miller capacitance wouldn't exist!

Line 12: .AC DEC 25 2 200k
         -> Sweeps test pitch smoothly from 2 Hz (sub-sub-bass) all the way up to 200,000 Hz (ultrasonic!),
            sampling 25 frequencies per 10× pitch decade so both −3 dB walls draw razor-sharp!

Line 13: .SAVE VM(g2)
         -> Records the surviving AC voltage right on Stage 2's Grid pin "g2" at every single frequency!

Line 14: .END
         -> End of circuit — run the bandwidth sweep!
```

</details>

---

## 5. Quick Junior FAQ

- **Why not use a gigantic coupling capacitor like `100 µF` everywhere?**
  Huge capacitors take a long time to charge up when you switch the amp on
  (loud speaker "thump"), are physically huge at `400 V` DC ratings, and can
  cause slow sub-sonic "motorboating" oscillation below `5 Hz`. `22–100 nF`
  film capacitors are the sweet spot!
- **Wait — why did [ecc83-12bh7a.cir](../../../../circuits/vacuum-tubes/ecc83-12bh7a.cir) skip `Cc` between Stage 1 and Stage 2?**
  Because Stage 2 in that circuit is a **direct-coupled Cathode Follower**! A
  Cathode Follower's cathode happily floats right up to `+164 V` to match Stage
  1's `+162 V` plate — eliminating one capacitor completely!
- **What voltage rating does `Cc` need in real hardware?**
  At least the full `B+` supply voltage (e.g., `400 V` or `630 V` film cap),
  since the full `~172 V` DC (and `250 V` at warm-up before tubes conduct!)
  sits permanently across `Cc`.

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — why did we ADD `R_out1 + Rg` for the bass formula, yet use PARALLEL `R_out1 ∥ Rg` for the treble formula?!"**
   What a sharp catch!! Follow the two different current loops:
   * At **low bass**, AC music has to push *in a single chain* out of Stage 1 (`R_out1`), THROUGH `Cc`, and down through `Rg` to ground — so `R_out1` and `Rg` sit **in series (`R_out1 + Rg = 38k + 470k = 508 kΩ`)**!
   * At **high treble**, `Cc` (`47 nF`) is practically a dead short wire (`Xc < 300 Ω`!), so Stage 2's tiny `Cin` looking backward sees `R_out1` (`38 kΩ`) and `Rg` (`470 kΩ`) standing **side-by-side (`38k ∥ 470k = 35.2 kΩ`)**, plus `R_stopper` right in front of it!
2. **"How on earth does a tiny `1.6 pF` glass tube suddenly turn into `99.6 pF` of Miller capacitance?!"**
   Picture holding one end of a rubber band (the `1.6 pF` capacitor between Grid and Plate). If the other end (Plate) stayed bolted still, pulling your end `+1 V` stretches the band by `1 V`. **Now imagine an inverting tube:** every time you pull Grid UP by `+1 V`, Plate yanks the *other* end of that same rubber band **DOWN by `−60 V`**! The total stretch across the tiny `1.6 pF` capacitor is **`1 − (−60) = 61 V`** — requiring **`61×` more charge (`1.6 × 61 = 97.6 pF`)** from your input signal! Add `~2 pF` from Grid-to-Cathode and you get `~99.6 pF`!
3. **"Why does a `12BH7A` Cathode Follower magically kill the Miller Effect (`3.1 pF` instead of `99.6 pF`)?"**
   Because a Cathode Follower does NOT invert! Its Plate is tied straight to DC `B+` (stationary — `0 V` AC swing!), and its Cathode moves **IN THE SAME DIRECTION** (`+0.95 V` UP when Grid goes `+1.0 V` UP!). So the rubber band barely stretches at all (`1.0 − 0.95 = 0.05 V`!) — making the input look nearly weightless (`3.1 pF`)!
4. **"What does `−3 dB` actually SOUND like to human ears? Is half the music gone?"**
   Great question! Even though `−3 dB` is half the *electrical power* (`70.7%` of the voltage), human ears hear loudness logarithmically — so `−3 dB` sounds like just a **subtle, gentle softening** (turning your stereo volume knob down by ONE tiny click!). Placing `f_low` at `~7 Hz` and `f_high` at `~35 kHz` puts even that gentle `-3 dB` softening well OUTSIDE the `20 Hz – 20 kHz` hearing window!
5. **"Wait — if Stage 2's Grid sits at `0.0 V DC` after `Cc`, won't Stage 2 be biased wrong?!"**
   Look closely at Lab 5's SPICE netlist vs. a real amp! In Lab 5's simplified netlist, we grounded `X2`'s cathode just to isolate `Cin` easily for `.AC`. In a real amplifier, Stage 2 gets its OWN **self-bias step-stool resistor `RK2`** (remember Lab 1!!), lifting Stage 2's Cathode to `+1.32 V` so `V(g2) = 0.0 V` automatically gives `Vgk2 = −1.32 V`! Lab 1 + Lab 5 fit together like Lego bricks!
6. **"Why do guitar amp builders sometimes INTENTIONALLY pick smaller `Cc` like `2.2 nF` or `4.7 nF` between high-gain overdrive stages?"**
   Because deep `80 Hz` bass waves are huge! If you pass massive deep bass through 3 or 4 distorted `ECC83` stages in a row, the bass slams the tubes into muddy, farting "blocking distortion." Using a smaller `Cc` (`2.2 nF – 22 nF`) between early rock preamp stages trims muddy sub-bass BEFORE distortion — then puts big fat `47 nF` caps later in the power amp!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Predict the answer before peeking!

1. **Puzzle 1:** Your HiFi amp has `f_low = 6.7 Hz` using `Cc = 47 nF` and `Rg = 470 kΩ`. You double `Cc` to `94 nF` (`~100 nF`). Does the bass cutoff `f_low` go UP to `13.4 Hz` or DOWN to `3.35 Hz`?
   * **Answer:** **DOWN to `3.35 Hz`!** Bigger `Cc` sits in the *bottom* (denominator) of `f_low = 1 ÷ (2π × R × C)` — so doubling `Cc` cuts `f_low` in half, letting even deeper sub-bass pass!
2. **Puzzle 2:** You measure a working `ECC83` stage with a DC multimeter: Plate 1 reads `+172.3 V DC`, and after coupling cap `Cc`, Grid 2 reads **`+18.5 V DC`** (and Stage 2's tube is glowing hot!). What is broken?
   * **Answer:** **`Cc` is LEAKY (failed internally)!** A healthy coupling cap must pass `0.000 V` of DC so Grid 2 reads `0.0 V DC`. Replace `Cc` immediately with a fresh `400–630 V` film capacitor before Stage 2 cooks itself!
3. **Puzzle 3:** Your new guitar amp sounds super dull and dark (no cymbal/pick sparkle at all!). Looking inside, you spot a giant **`220 kΩ`** grid stopper right in front of an `ECC83` gain stage (`Cin ≈ 100 pF`). Estimate `f_high` (`1 ÷ (6.28 × 255 kΩ × 100 pF)`) and name the 1-step fix!
   * **Answer:** `f_high ≈ 6.2 kHz` — you chopped off the ENTIRE top octave of treble! **Fix:** Swap that `220 kΩ` stopper down to `10 kΩ – 33 kΩ` (or drive it from a low-impedance Cathode Follower), and all your sparkle jumps right back!
