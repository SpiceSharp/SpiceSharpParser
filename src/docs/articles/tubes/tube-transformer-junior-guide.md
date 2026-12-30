# Lab 3 Guide: How Output Transformers & Speaker Matching Work

[Open Interactive Lab 3](../../interactive/tube-transformer-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 2 Guide](tube-push-pull-junior-guide.md) · [Lab 4 Guide: Overdrive & Tone →](tube-guitar-overdrive-junior-guide.md)

**Have you ever wondered why every vacuum-tube amplifier has a big heavy block
of iron and copper sitting right between the power tubes and the speaker jack?**
Try connecting an `8 Ω` speaker straight to an `EL84` plate in SPICE and you'll
get barely **`0.014 W`** — quieter than a pair of earbuds! Add an output
transformer and the exact same tube jumps **340× louder** to **`4.8 W`**!

This guide explains *why* tubes need an output transformer, the simple **`N²`**
impedance rule, how to model transformers cleanly in `SpiceSharpParser`, and
how to hunt the famous `EL34` `H2` distortion null.

> **Play while you read!** Open the offline
> [Lab 3 Interactive Animation](../../interactive/tube-transformer-lab.html) to
> drag turns ratio `N` from `1:1` to `34:1`, watch the load line pivot live,
> and see the speaker cone vibrate at real output wattage.

---

## If You're Still Confused, Start With These Six Sentences

1. **A speaker is a low-impedance, high-current load.** An `8 Ω` speaker wants
   roughly `1–3 A` when it makes useful power, at only `10–30 V` RMS.
2. **A power tube is the opposite kind of device.** It naturally swings high
   voltage (`200–400 V`) at small current (`50–150 mA`).
3. **An output transformer (`OPT`) is an electrical gearbox.** It has `N`
   primary turns for every secondary turn, so it transforms voltage by `N` and
   current by `1/N`; impedance transforms by `N²`.
4. **The reflected impedance rule is `Z_primary = N² × Z_speaker`.** An `8 Ω`
   speaker with a `N = 25 : 1` transformer looks like `625 × 8 Ω = 5 kΩ` to the
   tube; the tube's load line now has a gentle, usable slope.
5. **The transformer also gives the tube a place to swing above `B+`.** The
   primary inductance stores magnetic energy; when plate current drops, the
   plate voltage can rise above the supply rail, which is why a transformer-
   coupled output can swing larger than `B+`.
6. **The transformer does not create power.** It trades high voltage/low
   current for low voltage/high current, with real-world losses from winding
   resistance, leakage inductance, core magnetizing inductance, and inter-winding
   capacitance.

### What This Lab Is NOT

- **Not "just a voltage step-down."** It is an impedance matcher: getting the
  turns ratio wrong puts the tube on the wrong load line even if the secondary
  voltage looks acceptable.
- **Not `N²` power gain.** The turns ratio squared applies to *impedance*;
  power out is always less than power in because of losses.
- **Not optional for a normal tube speaker amp.** Directly connecting an `8 Ω`
  speaker to a high-`rp` power tube gives a very steep load line, tiny voltage
  swing, and huge current demand.
- **Not the same as a power transformer (`PT`).** The `OPT` handles audio and
  speaker impedance; the `PT` handles mains isolation, high-voltage `B+`, and
  heater windings.
- **Not ideal in real life.** At low frequencies the primary inductance can
  roll off bass; at high frequencies leakage inductance and winding capacitance
  roll off treble and can ring.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Have you ever wondered why solid-state stereo receivers feel light as a shoebox, while even a tiny 5-watt vacuum-tube amp feels like it's packed with solid bricks?

Pick up that heavy iron block bolted next to the power tube — the **Output Transformer** — and let's understand why your tube amp literally **cannot sing without it**.

Imagine a **tiny, super-fast humming-bird motor** (your vacuum tube) trying to move a **heavy wooden rowboat** (your `8 Ω` loudspeaker):
* Your `EL84` vacuum tube is a **high-voltage, tiny-current sprinter**. Inside its glass bottle, it effortlessly swings **hundreds of volts** (`±200 V`!), yet its delicate electron beam can only push a **trickle of current** (about `0.04 A` — less than one tiny flashlight bulb!).
* Your `8 Ω` loudspeaker is the **exact opposite**: it is a **low-voltage, huge-current weightlifter**! Its thick copper voice coil barely needs `6–8 V`, yet it craves **nearly a full `1.0 A` (`1,000 mA`)** of muscle current to shove the heavy paper speaker cone forward and blast sound waves across your living room!

Look what happens if you skip the transformer and bolt the tube straight to the `8 Ω` speaker:
* The tube gives everything it's got — all `0.04 A` of trickle current!
* Pushing `0.04 A` into an `8 Ω` coil creates barely `0.32 V` — almost **zero** movement!
* Meanwhile, the tube's huge `200 V` voltage-swing superpower sits `99.8%` wasted! You get **`0.014 W`** — quieter than headphones lying on a table!

Now bolt an **Output Transformer** between them! Inside that iron brick sit two separate coils of copper wire wrapped around the same stack of iron sheets (**they don't even touch electrically!**):
1. **Primary coil (Tube side):** `25.5` turns of thin copper wire for every `1` turn on the speaker side (`N = 25.5 : 1`).
2. **Secondary coil (Speaker side):** Just `1` turn of thick copper wire for every `25.5` turns on the tube side.

Think of it like a **mechanical lever (or bicycle gearbox)**:
* Trade **`25.5×` less voltage** (`205 V` peak down to `8 V` peak)...
* ...and physics hands you **`25.5×` MORE current** (`0.04 A` up to **`1.0 A`**!) for FREE!
* Power going in equals power coming out (no energy created, no energy wasted!) — except now the tube gets to swing its full `±205 V` happy dance AND the speaker gets its full `±1.0 A` muscle push! Result: your sound jumps **340× louder** (`0.014 W → 4.8 W`) using the EXACT same tube!

Even better: because the two wire coils NEVER touch each other, the transformer ALSO **blocks all `+250 V` lethal DC voltage** from ever reaching the speaker wires you hold with your bare hands!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every single letter, unit, and term in Lab 3 decoded in plain human words:

| Symbol or Term | Plain-English Translation | Everyday Analogy |
| --- | --- | --- |
| **Output Transformer (OT)** | Two insulated copper coils sharing one iron core that convert high-voltage/tiny-current tube power into low-voltage/big-current speaker power. | A bicycle gearbox connecting fast legs to a steep hill. |
| **Primary (`LPRI`)** | The tube-side coil with MANY turns of wire (connected between `+250 V` `B+` and Plate `P`). | The big front chainring / fast side of the gearbox. |
| **Secondary (`LSEC`)** | The speaker-side coil with FEW turns of thick wire (connected to the `8 Ω` speaker). | The heavy-torque rear wheel driving the road. |
| **`N` (Turns Ratio)** | How many primary wire turns exist for every `1` secondary turn (`N = N_primary ÷ N_secondary`, e.g., `25.5 : 1`). | The gear ratio on your bicycle (`25.5` pedal spins = `1` wheel turn). |
| **`N²` (`N` squared)** | `N × N` (`25.5 × 25.5 = 650`). Because voltage goes down by `N` AND current goes up by `N`, impedance multiplies by **`N²`**! | Why shifting gears makes a hill feel `N²` times easier/harder! |
| **`R_speaker` (`RSPK`)** | The loudspeaker's electrical load (`4 Ω`, `8 Ω`, or `16 Ω`). | How steep the hill is beneath your tires. |
| **`Zp` (Reflected Impedance)** | What the `8 Ω` speaker *feels like* to the tube through the transformer: `Zp = N² × R_speaker` (`650 × 8 = 5.2 kΩ`). | How heavy the pedals feel once you pick your gear! |
| **`Vrms` / `Arms`** | "Root-Mean-Square" — the steady heating equivalent of a wiggling sine wave (`Peak ÷ 1.414`). Used to compute real audio watts! | The average steady push that actually heats up a toaster or moves air. |
| **`Vpp` (Peak-to-Peak)** | Total voltage height measured from the very bottom valley to the very top peak of a wave (`2 × Peak`). | Full height of an ocean wave from trough to crest. |
| **`H` (Henry) / `mH`** | Unit of inductance (`L`) — measures how much magnetic energy a coil stores (`1 H = 1,000 mH`). Bigger `L` passes deeper bass! | Size of the magnetic flywheel storing energy in the iron core. |
| **`K1` (Coupling Factor)** | How tightly the magnetic field of `LPRI` links into `LSEC` (`1.000` = ideal; `0.998` = real hi-fi iron!). | How little your bicycle chain slips between gears (`99.8%` tight!). |
| **Load Line** | A straight slanted line drawn on the tube's graph showing every `(Voltage, Current)` pair the tube travels along during a musical note. | The train track that the tube's operating point slides back and forth along. |
| **Pentode Knee** | The sharp bend near `~40–60 V` on a pentode graph where plate current suddenly collapses if plate voltage drops too low. | Hitting the bottom bumper of a trampoline — bounce turns into a hard thud! |
| **`H2` Null** | The magical sweet-spot load (`~1.45 kΩ` for `EL34`) where top-half and bottom-half distortion cancel each other right near `0%`! | Balancing a seesaw so both ends bend identically. |
| **Flyback Spike (`L · dI/dt`)** | A massive `2,000+ V` voltage kick from an iron coil when current tries to stop suddenly with NO speaker connected! | Slamming a water valve shut on a rushing fire hose — huge water-hammer burst! |

</details>

---

## Visual Summary: How to Read the Output-Transformer Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Output transformer schematic](../../figures/tube-lab-transformer-diagram.svg) | Single-ended `EL84` plate driving an `8 Ω` speaker through an `N : 1` transformer | The tube sees `Z_primary = N² × 8 Ω`; the speaker sees the original `8 Ω`. Trace how the AC plate current becomes a secondary speaker current. |
| [Load-line and power plot](../../figures/tube-lab-transformer-plot.svg) | Left: `EL84` load lines for direct `8 Ω`, `2 kΩ`, and `5.2 kΩ` reflected loads. Right: `EL34` output power and `H2` null versus reflected load | Left: a direct `8 Ω` load line is almost vertical (steep, low voltage swing); `5.2 kΩ` is shallow and lets `Vp` swing far. Right: output power rises with load until voltage swing limits; the `H2` null marks the load where even harmonic cancels. |

**How to read a load line on the plate curves:** the x-axis is plate voltage
`Vp`, the y-axis is plate current `Ip`. The straight line passes through
`(B+, 0)` and `(0, B+ / R_load)`. A **smaller reflected load** makes the line
steeper and hits the current limit too early; a **larger reflected load**
makes the line flatter but runs out of voltage swing. The transformer's job is
to place the speaker's `8 Ω` at the reflected impedance where the tube's
available voltage and current swings produce the desired clean power.

---

## 1. The Bicycle Gearbox Analogy

Think of a bicycle climbing a steep hill:
- **A vacuum tube (`EL84`, `EL34`, `300B`)** is a lightweight high-speed rider:
  it loves spinning fast with light pedal force (**high voltage ~`200–400 V`**,
  **small current ~`50–100 mA`**).
- **An `8 Ω` loudspeaker** is a steep, heavy hill: it wants massive pushing
  force at low speed (**small voltage ~`6 V`**, **big current ~`0.75–2 A`**!).

If you connect the tube directly to an `8 Ω` speaker (`N = 1`), it's like
trying to climb a mountain in 21st gear:
- The tube pushes its maximum `±50 mA` through `8 Ω`, producing only
  `0.05 A × 8 Ω = 0.4 V`!
- Power = `0.5 × 0.4 V × 0.05 A = 0.01 W` — almost **zero** sound!

An **Output Transformer** is literally an **electrical gearbox** with **`N`**
times as many wire turns on the tube side (primary) as on the speaker side
(secondary)!

![Lab 3 schematic showing a single-ended EL84 plate driving an 8-ohm speaker through an N-to-1 output transformer gearbox (Zp = N^2 * 8 ohms).](../../figures/tube-lab-transformer-diagram.svg)

---

## 2. The Three Golden Transformer Rules (`N` and `N²`)

For an ideal transformer with turns ratio **`N = N_primary ÷ N_secondary`**:

| Quantity | Tube side → Speaker side | `EL84` example (`N = 25.5 : 1`) |
| --- | --- | --- |
| **Voltage** | Divides by `N` (`V_spk = V_plate ÷ N`) | `145 Vrms` → **`5.7 Vrms`** |
| **Current** | Multiplies by `N` (`I_spk = I_plate × N`) | `28 mArms` → **`0.71 Arms`** |
| **Impedance** | Multiplies by **`N²`** (`Z_primary = N² × R_speaker`) | `8 Ω` looks like **`25.5² × 8 = 5.2 kΩ`**! |

Notice **why impedance scales by `N²` (squared!)**:
Ohm's law says `Z = V / I`. Since the primary has **`N` times more voltage** AND
**`N` times less current**, `V_pri / I_pri = (N·V_sec) / (I_sec / N) = N² × (V_sec / I_sec) = N² × R_speaker`!

![Lab 3 transformer plot showing EL84 load lines for direct 8 ohm, 2 kOhm, and 5.2 kOhm on the left, and EL34 output power and H2 null at 1.45 kOhm versus reflected load on the right.](../../figures/tube-lab-transformer-plot.svg)

Look at the left panel above for an `EL84`:
- **Direct `8 Ω` (`N = 1`, orange vertical line):** Barely budges in voltage (`0.9 Vpp`) → **`0.014 W`**.
- **Matched `5.2 kΩ` (`N = 25.5`, teal line):** Swings all the way from `~40 V` up past `400 V` → **`4.8 W`** (**344× more power** from the same tube!).

---

## Slow-Motion Freeze-Frame: Follow ONE Musical Note Through the Transformer!

Let's freeze time inside our matched **`EL84` single-ended amp** (`VB = 250 V`, `VS = 250 V`, `Vg = −7.3 V` DC idle, `N = 25.5 : 1`, `N² = 650`, `Zp = 5.2 kΩ`, `RSPK = 8 Ω`) as ONE strong, clean musical note drives the primary to `145 Vrms` (`±205 V` peak swing, `4.05 W` continuous clean power — just shy of the `4.8 W` full-tilt peak!):

### Frame 1: Total Silence (Idle / Resting DC State)
No music is playing yet (`Vg = −7.3 V` steady). What does the transformer do with steady DC?

```text
  Tube Grid G:       Sitting quietly at bias             -->  Vg    =  −7.3 V
  Idle Current Ip:   EL84 pulls steady DC through LPRI   -->  Ip    =  48.2 mA
  Primary Coil DC:   A copper wire coil has ~0 Ω DC resistance!
                     So almost ZERO DC voltage drops across LPRI!
  Plate Voltage Vp:  250.0 V − 0.0 V                     -->  Vp    = +250.0 V  (full B+!)
  Speaker Voltage:   Transformers ONLY transmit CHANGING magnetism!
                     Steady 48.2 mA = zero magnetic change -->  V_spk =   0.00 V  (dead silent!)
                     Current in speaker                  -->  I_spk =   0.00 A
```

**PAUSE AND MARVEL AT THAT:** Unlike a `100 kΩ` resistor (which threw away `88 V` of DC in Lab 1!), an inductor coil `LPRI` lets `Vp` sit all the way up at **`+250 V`** at rest — AND during a musical note, magnetic kickback lets `Vp` swing **ABOVE `+250 V` all the way up to `+455 V`!** (Wait — how can a `250 V` amp hit `455 V`?! Because when the tube pinches OFF, the collapsing magnetic field inside `LPRI` boosts the plate voltage above `B+` like a spring rebounding upward!)

### Frame 2: Positive Wave Peak (Grid swings LESS negative → Tube opens WIDE!)
Your musical note pushes Grid `G` UP from `−7.3 V` toward `−2.0 V`:

```text
  Tube Current Ip:   Valve opens wide! Current jumps UP by +39.4 mA:
                     48.2 mA + 39.4 mA  =  87.6 mA       -->  Ip    =   87.6 mA
  Primary Swing:     Extra 39.4 mA flowing through reflected Zp (5,200 Ω):
                     0.0394 A × 5,200 Ω  =  205 V drop!
  Plate Voltage Vp:  250.0 V − 205.0 V  =  +45.0 V       -->  Vp    =  +45.0 V  (just above knee!)

  --- NOW JUMP ACROSS THE MAGNETIC FIELD TO THE 8 Ω SPEAKER (N = 25.5)! ---
  Speaker Voltage:   Divide primary swing (205 V) by N (25.5):
                     205.0 V ÷ 25.5  =  8.04 V peak!     -->  V_spk =   +8.04 V (5.7 Vrms!)
  Speaker Current:   Multiply primary AC change (39.4 mA) by N (25.5):
                     0.0394 A × 25.5  =  1.005 A peak!   -->  I_spk =   +1.00 A (0.71 Arms!)
  Double-Check Ohm:  8.04 V ÷ 8 Ω  =  1.005 A!           EXACT MATCH!
  Power Check:       Primary AC power = 145 Vrms × 0.028 Arms = 4.06 W
                     Speaker AC power = 5.7 Vrms × 0.71 Arms  = 4.05 W  (100% power transferred!)
```

### Frame 3: Negative Wave Valley (Grid swings MORE negative → Tube pinches almost SHUT!)
Half a cycle later, Grid `G` drops from `−7.3 V` down toward `−12.6 V`:

```text
  Tube Current Ip:   Valve pinches tight! Current drops DOWN by −39.4 mA:
                     48.2 mA − 39.4 mA  =   8.8 mA       -->  Ip    =    8.8 mA
  Magnetic Rebound:  As current drops inside LPRI, the coil pushes Vp UP by +205 V!
  Plate Voltage Vp:  250.0 V + 205.0 V  = +455.0 V       -->  Vp    = +455.0 V  (ABOVE B+!)

  --- JUMP ACROSS TO THE 8 Ω SPEAKER ---
  Speaker Voltage:   −205.0 V ÷ 25.5  =  −8.04 V peak!   -->  V_spk =   −8.04 V
  Speaker Current:   −0.0394 A × 25.5 =  −1.005 A peak!  -->  I_spk =   −1.00 A
```

Look how every single watt made by the `EL84` (`±205 V` at `±0.039 A`) magically shapeshifted into speaker-friendly muscle (`±8.04 V` at `±1.00 A`)!

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

1. **Scenario 1 — The Healthy Sweet Spot (`N = 25.5`, `8 Ω` speaker into the `8 Ω` jack → `Zp = 5.2 kΩ`):**
   * **What happens:** The `EL84` swings cleanly from `45 V` to `455 V`, delivering `4.8 W` of rich, bold, dynamic room-filling sound (surprisingly loud through a sensitive guitar or HiFi speaker!).
   * **What you actually hear:** Punchy, open, warm tone with balanced highs, deep mids, and natural tube bloom when turned up.
2. **Scenario 2 — Beginner Mistake: Plugging a `4 Ω` Speaker Into the `8 Ω` Tap (`2×` Too Low!):**
   * **What goes wrong:** Using `Zp = N² × R_speaker`, our `EL84` now sees `650 × 4 = 2.6 kΩ` instead of `5.2 kΩ`. The load line tilts twice as steep vertically!
   * **What you actually hear:** The tube hits its current ceiling much sooner, cutting maximum clean wattage (`~3 W` instead of `4.8 W`), sounding slightly leaner and running the power tube harder on peaks.
   * **1-Step Fix:** Move the speaker plug to the amp's **`4 Ω` tap** (which uses fewer secondary turns so `N` increases to `36 : 1` and `36² × 4 = 5.2 kΩ` returns to normal!).
3. **Scenario 3 — Beginner Mistake: Using a Tiny Cheap Transformer (`LPRI = 2 H` Instead of `15 H`):**
   * **What goes wrong:** The primary inductance `LPRI` acts like a short circuit to super-slow bass waves (`f_low = Z_eff ÷ (2π × LPRI)`). Dropping `LPRI` from `15 H` down to `2 H` shoots the bass cutoff wall up by `7.5×` (from deep `~35 Hz` up past `~250 Hz`!).
   * **What you actually hear:** Thin, boxy, AM-radio tone where bass guitar and kick drums vanish — AND the tiny iron core saturates early, turning loud bass notes into muddy farting distortion!
   * **1-Step Fix:** Size `LPRI` large enough (`12–25 H` for `EL84` single-ended) with an air-gapped iron core built for steady DC current!
4. **Scenario 4 — The Catastrophic Mistake: Unplugging the Speaker While Powered On (`RSPK = ∞ Ω`):**
   * **What goes wrong:** With no `8 Ω` load absorbing the magnetic energy stored in `LPRI`, the instant a guitar note stops, `V = L × (change in I ÷ tiny time)` fires a **`2,000+ V` lightning bolt** across the transformer windings and tube socket!
   * **What you actually hear (and SMELL!):** A scary blue-white spark or snapping "CRACK!" inside the amp, followed by the burnt smell of melted transformer enamel — an expensive repair!
   * **1-Step Fix:** **Golden Rule of Tube Amps:** ALWAYS verify a real speaker (or rated `8 Ω` resistive dummy load) is plugged firmly into the speaker jack BEFORE turning the amp on!

---

## 3. The Famous `EL34` `H2` Distortion Null (`~1.45 kΩ`)

Look closely at the dashed orange **`H2 %`** curve in the right panel above for
a single-ended `EL34`:
- At **low load (`< 1.45 kΩ`)**, the load line stays well above the pentode
  knee, so gentle cutoff spacing creates one direction of asymmetry (`H2` at `0°` phase).
- At **high load (`> 1.45 kΩ`)**, the top end of the load line crashes hard
  into the `~60 V` pentode knee, squashing the opposite half-wave (`H2` flips `180°`!).
- Right at **`Zp ≈ 1.45 kΩ` (`N ≈ 13.5`)**, both curvatures balance each other
  out and **`H2` plunges straight through a razor-sharp null near `0%`!**

> **Worked Real-World Example — What Happens If You Plug a `16 Ω` Cabinet Into the `8 Ω` Jack (or Unplug the Speaker)?**
> Remember **`Z_primary = N² × R_speaker`** (`N² = 650` on our `EL84` amp):
> * **Correct `8 Ω` speaker:** Tube sees `650 × 8 = 5.2 kΩ` (sweet spot: `4.8 W` clean!).
> * **`16 Ω` speaker in the `8 Ω` jack (`2×` mismatch):** Tube suddenly sees **`10.4 kΩ`** — higher plate voltage spikes on loud peaks and slightly earlier knee compression (some guitarists survive a 1-step mismatch safely, though power drops).
> * **UNPLUGGED speaker (`R_speaker = ∞ Ω` — NEVER DO THIS!):** Without a speaker load absorbing magnetic energy, `L_pri` kicks back a **`2,000+ V` inductive flyback spike** (`V = L · dI/dt`) that punches straight through the transformer insulation or arcs inside the tube socket! Always plug in a speaker or dummy load *before* flipping standby!

---

## 4. How to Model an Output Transformer in SPICE

In `SpiceSharpParser`, you build a transformer with **two inductors (`LPRI`,
`LSEC`)** linked by one **mutual coupling line (`K1`)**. Because inductance
scales with **`N²`** (the exact same `N²` rule!), setting the turns ratio is a
one-liner:

```text
L_sec  =  L_pri ÷ N²
Example (EL84, 5.2 kΩ : 8 Ω -> N² = 650):  L_pri = 15 H  ->  L_sec = 15 ÷ 650 = 23.08 mH!
```

```spice
EL84 single-ended output transformer (5.2 kΩ : 8 Ω)
.INCLUDE "standard-analog.lib"
VB b 0 250
VS s 0 250
VG g 0 DC -7.3 SIN(-7.3 5.5 1k)
X1 p s g 0 EL84
LPRI b p 15
LSEC spk 0 23.08m
K1 LPRI LSEC 0.998
RSPK spk 0 8
.TRAN 5u 4m 2m 5u
.FOUR 1k V(spk)
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

Every single line of the output-transformer netlist above decoded into kitchen-table English:

```text
Line 1:  EL84 single-ended output transformer (5.2 kΩ : 8 Ω)
         -> Title line telling us what circuit this file simulates.

Line 2:  .INCLUDE "standard-analog.lib"
         -> Opens SpiceSharpParser's tube catalog so SPICE knows the real EL84 pentode model.

Line 3:  VB b 0 250
         -> Main +250 V B+ power supply connected from node "b" to Ground "0".

Line 4:  VS s 0 250
         -> +250 V Screen Grid power supply connected from node "s" to Ground "0".

Line 5:  VG g 0 DC -7.3 SIN(-7.3 5.5 1k)
         -> Input grid source: rests at −7.3 V DC bias, and adds a 1,000 Hz (1 kHz) sine wave
            wiggling ±5.5 V around −7.3 V (so grid swings from −1.8 V down to −12.8 V!).

Line 6:  X1 p s g 0 EL84
         -> Plugs in our EL84 power pentode: Plate="p", Screen="s", Grid="g", Cathode="0" (Ground).

Line 7:  LPRI b p 15
         -> Primary transformer coil (15 Henries!) sitting between B+ ("b") and Plate ("p").

Line 8:  LSEC spk 0 23.08m
         -> Secondary transformer coil (23.08 millihenries = 0.02308 H!) between speaker "spk" and "0".
            Check the magic N² ratio: 15 H ÷ 0.02308 H = 650  -->  N = √650 = 25.5 : 1!

Line 9:  K1 LPRI LSEC 0.998
         -> The magnetic iron core linking LPRI and LSEC together at 99.8% coupling efficiency!
            Without this single line, LPRI and LSEC would just be two separate coils ignoring each other!

Line 10: RSPK spk 0 8
         -> Our 8 Ω loudspeaker load connected across the secondary ("spk" to Ground "0").

Line 11: .TRAN 5u 4m 2m 5u
         -> Runs a real-time oscilloscope movie ("Transient analysis") for 4 milliseconds total,
            stepping every 5 microseconds (5u), and starts saving clean steady data after 2 ms (2m)
            once startup wiggles settle down!

Line 12: .FOUR 1k V(spk)
         -> Runs a Fourier distortion analyzer at 1 kHz on the speaker voltage V(spk), automatically
            measuring H2, H3, H4, and total harmonic distortion (THD %)!

Line 13: .END
         -> End of netlist — run simulation!
```

</details>

---

## 5. Guided Exercises in Interactive Lab 3

Open [tube-transformer-lab.html](../../interactive/tube-transformer-lab.html) and try:

1. **See the direct-8 Ω disaster:** Click **Story 1** (`N = 1`). Notice the
   vertical load line, motionless speaker cone, and `~14 mW` power readout.
2. **Match an `EL84`:** Click **Story 2** (`N = 25.5`). Slowly drag `N` down
   and up and watch the load line pivot around `(250 V, 48.2 mA)` while output
   watts climb toward `~5 W`!
3. **Hunt the `EL34` `H2` null:** Click **Story 3** (`EL34`, `N = 13.5`). Fine-tune
   `N` between `12` and `15` and watch the orange dot dive right into the bottom
   of the `H2` V-valley!
4. **Compare `4 Ω` vs. `16 Ω` speakers:** Click the `4 Ω`, `8 Ω`, and `16 Ω`
   speaker buttons without changing `N` — watch `Zp` halve or double! That's
   why real tube amps have separate `4 Ω / 8 Ω / 16 Ω` taps on the back!

---

## 6. Run It Yourself in C# (`Program.cs`)

Compare `EL84` speaker voltage with `N = 1` (direct `8 Ω`) vs. `N = 25.5`
(`5.2 kΩ` matched) using a `1 kHz` AC sweep:

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

foreach (var (name, lSec) in new[] { ("Direct 8 Ω (N=1)   ", 15.0), ("Matched 5.2k (25.5)", 15.0 / 650.0) })
{
    var c = new Circuit(
        new VoltageSource("VB", "b", "0", 250.0),
        new VoltageSource("VS", "s", "0", 250.0),
        new VoltageSource("VG", "g", "0", -7.3).SetParameter("acmag", 1.0),
        new Inductor("LPRI", "b", "p", 15.0),
        new Inductor("LSEC", "spk", "0", lSec),
        new MutualInductance("K1", "LPRI", "LSEC", 0.998),
        new Resistor("RSPK", "spk", "0", 8.0));
    analog.AddEl84(c, "X1", "p", "s", "g", "0");

    var ac = new AC("ac", new LinearSweep(1000.0, 1000.0, 1));
    var vSpk = new ComplexVoltageExport(ac, "spk");
    double vMag = 0;
    foreach (int _ in ac.Run(c)) vMag = vSpk.Value.Magnitude;
    Console.WriteLine($"{name} -> Speaker @ 1 Vrms in: {vMag:F3} Vrms ({vMag * vMag / 8.0:F4} W)");
}
```

---

## 7. Quick Junior FAQ

- **Why should you NEVER run a real tube amp without a speaker plugged in?**
  If `RSPK` is disconnected (`∞ Ω`), the load line lays flat horizontal and the
  inductive kick across `LPRI` can spike to **thousands of volts**, arcing
  inside the tube socket or output transformer!
- **Why is `K1` set to `0.998` instead of `1.0`?**
  Real iron transformers have a tiny bit of leakage inductance (`~0.2%`). Using
  `0.995–0.999` is both more realistic and easier for SPICE solvers than `1.0`.
- **Want to go deeper into real iron parasitics & Power Transformers?**
  Continue to [Lab 19: Output & Power Transformers](tube-output-power-transformer-junior-guide.md)
  for primary-inductance bass cutoff, leakage interleaving, SE air gaps,
  `4/8/16 Ω` taps, and full Power Transformer `VA` + heater + `50/60 Hz` sizing!
- **Where can I see a full transformer-coupled amplifier in this repo?**
  Check out [ecc83-el84-single-ended.cir](../../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir)
  and the [300B SET HiFi Cookbook](../../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md)!

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — how on earth can `Vp` swing UP to `+455 V` when my power supply is ONLY `+250 V`?!"**
   That feels like magic until you think of a **spring** or a **heavy spinning flywheel**! While the tube sits at `+250 V`, `48.2 mA` of steady current stores magnetic energy inside the `15 H` primary coil `LPRI`. The instant the tube pinches current DOWN, that collapsing magnetic field pushes current forward and **adds** `+205 V` ON TOP of `+250 V`, launching `Vp` smoothly up to `+455 V`! That is also why transformer-coupled amps can deliver twice the voltage swing of resistor-loaded stages!
2. **"Why is `Zp` equal to `N² × 8 Ω` instead of just `N × 8 Ω`?"**
   Because the transformer scales **BOTH** voltage AND current at the exact same time! Stepping up voltage by `N` makes the primary look `N×` higher impedance; stepping down current by `N` makes it look ANOTHER `N×` higher impedance. Multiply them together: `N × N = N²`!
3. **"Does a transformer amplify power (create extra watts out of thin air)?"**
   **No!** An ideal transformer has `0 W` of gain — if `4.05 W` enters the primary (`145 Vrms × 0.028 A`), `4.05 W` leaves the secondary (`5.7 Vrms × 0.71 A`). It doesn't *create* power; it **unlocks** power that your tube was ALREADY capable of making, simply by letting the tube work in its favorite high-voltage/low-current comfort zone!
4. **"Why don't solid-state transistor amps need heavy output transformers?"**
   Because silicon power transistors are naturally **low-voltage, HUGE-current** beasts (`±30 V` and `5–10 A`!). They already speak the exact same `8 Ω` language as a loudspeaker, so they can connect directly without a gearbox!
5. **"Wait: in SPICE, why did we set `LSEC = 15 ÷ 650` instead of typing `N = 25.5` directly?"**
   Because SPICE models real physics! Inside any iron core, coil inductance `L` is proportional to **(Number of Turns)²** (`L ∝ N²`). So dividing `LPRI` by `N²` (`15 H ÷ 650 = 23.08 mH`) automatically builds an exact `25.5 : 1` transformer!
6. **"Why does an output transformer ALSO make tube amps much safer for humans?"**
   Because `LPRI` and `LSEC` are wrapped separately with thick insulation between them! Energy crosses ONLY as an invisible magnetic field — zero DC copper connection exists between the lethal `+250 V` plate and the speaker jack!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Guess first before peeking at the answers!

1. **Puzzle 1:** A transformer has turns ratio `N = 20 : 1` (`N² = 400`). If you plug a **`16 Ω`** speaker into its secondary, what impedance `Zp` does the tube see on the primary?
   * **Answer:** `Zp = N² × R_speaker = 400 × 16 Ω = 6,400 Ω = 6.4 kΩ`! (If you plugged an `8 Ω` speaker into that same tap instead, the tube would see half: `400 × 8 = 3.2 kΩ`.)
2. **Puzzle 2:** In our SPICE netlist, you want to test an **`EL34` `H2` null** at `N = 13.5 : 1` (`N² = 182.25`) keeping `LPRI = 15 H`. What value should you type for `LSEC`?
   * **Answer:** `LSEC = LPRI ÷ N² = 15 H ÷ 182.25 = 0.0823 H = 82.3 mH`!
3. **Puzzle 3:** On a `25.5 : 1` transformer, an oscilloscope shows `5.1 V` peak on the `8 Ω` speaker wire. Without touching the dangerous high-voltage plate wire, how big is the AC peak voltage swinging on the tube's Plate?
   * **Answer:** Multiply by `N`: `5.1 V × 25.5 = 130.05 V` peak! (So on top of `+250 V` DC, the plate is swinging safely between `120 V` and `380 V`!)
