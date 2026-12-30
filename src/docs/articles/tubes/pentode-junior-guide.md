# How Pentodes Work — A Beginner's Visual & Animated Guide

[Vacuum tubes](README.md) · [Start Here: Power Tubes Junior Guide & Lab](power-tubes-junior-guide.md) · [Animated Pentode Lab](../../interactive/pentode-junior-animation.html) · [How Triodes Work](triode-junior-guide.md) · [19 Junior Circuit Labs](tube-circuits-junior-labs.md) · [Koren Beginner Guide](koren-tube-model-guide.md)

**Why do power amps use 4-pin pentodes (`EL84`, `EL34`, `6L6GC`, `6V6GT`, `KT88`)
instead of simple 3-pin triodes?**
This guide tells the whole story in plain English — no electrical-engineering
degree needed — with diagrams, plots, and an interactive electron animation you
can run offline in your browser.

> **Watch it live!** Open the offline
> [Animated Pentode Junior Lab](../../interactive/pentode-junior-animation.html)
> to watch glowing electrons fly through all 5 parts inside the glass, turn
> Suppressor `G3` ON/OFF to see the famous "tetrode kink" appear and vanish,
> and flip a live `EL34` between **Pentode**, **Ultra-Linear**, and **Triode**
> modes.

> **Still confused about why power tubes need a screen grid, a suppressor and
> an output transformer?** Start with the slower, step-by-step
> [Power Tubes Junior Guide & Lab](power-tubes-junior-guide.md)
> ([workbench](../../interactive/power-tubes-junior-lab.html)) — it explains the
> electron faucet, the OPT gearbox, the 43% ultra-linear tap and push-pull H2
> cancellation from zero before returning here for the full 5-tube animation.

---

## If You're Still Confused, Start With These Six Sentences

1. **A pentode is a triode plus two helper wire meshes.** It has five
   electrodes: **Plate (`P`)**, **Control Grid (`G1`)**, **Screen Grid (`G2`)**,
   **Suppressor Grid (`G3`)**, and **Cathode (`K`)** — but `G3` is wired to `K`
   inside the glass, so SPICE models it with **four pins: `P, G2, G1, K`**.
2. **`G1` is still the music volume control.** Its voltage sits near the
   cathode and controls how many electrons leave the hot cathode.
3. **`G2` is a steady accelerator and shield.** Held at a steady `+250 V`, it
   pulls electrons strongly even when the plate voltage drops. That flattens
   the plate curves and lets the plate swing much closer to `0 V` without
   choking the current.
4. **`G3` fixes the tetrode's "splash-back" bug.** Fast electrons hit the plate
   hard enough to knock loose slow secondary electrons; `G3` at `0 V` bounces
   those slow electrons back to the plate so they cannot be stolen by `G2`.
5. **One pentode has three personalities depending on where `G2` connects.**
   To `+250 V` = **Pentode** (maximum power, high `rp`); to a `~40%` output
   transformer tap = **Ultra-Linear** (middle ground); to the plate = **Triode-
   Strapped** (warmest, lowest `rp`, about half the power).
6. **The pentode's `60 V` knee sets its clean power limit.** Above the knee the
   plate curves are nearly flat, so `G2` controls the current; below the knee
   the plate loses its pull and `Ip` collapses. Keep clean audio swings above
   the knee, and in real amps always add a screen-stopper resistor to protect
   `G2`.

### What a Pentode Is NOT

- **Not "five external pins."** The internal `G3` connection makes the standard
  SPICE pin order `P, G2, G1, K` — four pins.
- **Not always "better" than a triode.** Pentodes deliver more clean power and
  less Miller capacitance, but they have higher `rp`, more screen current, and
  need negative feedback or an ultra-linear tap for tight HiFi bass.
- **Not the same as a beam power tetrode.** `EL34` and `EL84` are true
  pentodes; `6V6GT`, `6L6GC`, and `KT88` use beam-forming plates instead of a
  wire `G3`, but behave like pentodes in SPICE.
- **Not "just a triode with extra unused wires."** Removing or mis-wiring `G2`
  or losing `G3` changes the plate curves dramatically: `G2` raises and flattens
  the current, and missing `G3` creates the ugly tetrode kink.
- **Not automatically clean at maximum power.** Pushing the plate below `KVB`
  (the knee) creates hard, asymmetric clipping; the tube's clean power rating
  is limited by the knee and thermal dissipation.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

If a simple 3-part **triode** (`P, G, K`) already sounds warm and musical, why
on Earth did engineers stuff **two more wire meshes** inside power tubes like
`EL84`, `EL34`, `6L6GC`, and `KT88`? Let's explain it over coffee with a
simple **fire-bucket brigade** story!

### The Triode's Power Problem
Imagine trying to fill a giant water tank (your loudspeaker!) using a 3-part
triode. In a triode, the top **Plate (`P`)** has to pull electrons away from
the bottom **Cathode (`K`)** *and* swing violently down to low voltage to push
big bursts of current into your speaker.
- The exact moment you want **maximum** current to push the speaker cone hard,
  the plate voltage plunges downward — which **weakens the plate's suction**!
- It is like trying to sprint uphill while your own shoelaces are tied together:
  a triode runs out of clean pulling strength early, wasting half its power!

### Fix #1: Add a Dedicated Conveyor Belt — Screen Grid `G2`!
Engineers slipped a second wire mesh — the **Screen Grid (`G2`)** — between the
control grid `G1` and the plate `P`, and bolted `G2` permanently to a steady
**`+250 V`**.
- Because `G2` sits right in front of the cathode, the cathode *only feels*
  `G2`'s rock-steady `+250 V` suction — like a motorized conveyor belt pulling
  electrons upward at full speed no matter how low the plate dips!
- Most flying electrons shoot straight **through the wide gaps** in `G2`'s thin
  wires and land on the plate `P` (only ~`2%–13%` accidentally bump into `G2`).
- Bonus superpower: `G2` also acts like a metal privacy wall between `G1` and
  `P`, slashing that treble-stealing **Miller capacitance (`CGP`)** by `10×`!

### Fix #2: Stop the "Water-Splash Bounce" — Suppressor Grid `G3`!
One funny accident happened when they tested that 4-part tube (a **tetrode**):
electrons accelerated by `+250 V` slammed into the plate so hard they splashed
tiny slow sparks ("secondary electrons") *back off the metal* — like heavy rain
splashing up off a sidewalk. Whenever the plate dipped below `+250 V`, `G2` was
*more positive* than the plate, so `G2` accidentally sucked those splashed
sparks backward! That created an ugly dip in the curve called the **tetrode
kink**.

The fix was genius: drop one last wide-open mesh — **Suppressor Grid `G3`** —
right in front of the plate and wire it straight to **`0 V` (Cathode `K`)**
inside the bulb!
- Fast incoming electrons zoom straight through `G3`'s wide gaps like baseballs
  flying through a loose net.
- Slow splashed-off sparks bump into `G3`'s `0 V` barrier and get **bounced
  right back onto the plate!**
- Result: **5 electrodes** (*penta* = 5) → a **Pentode** with glass-smooth,
  table-flat curves and **double the clean speaker wattage**!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (Every Pin &amp; Term Explained!) (click to expand)</strong></summary>

No hidden engineering shorthand — here is every symbol used on this page:

| Symbol | Spoken Name | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- | --- |
| **`P`**, **`Vp`**, **`Va`** | **Plate (Anode)** | Top collector electrode that swings wildly up and down to drive your speaker transformer. | The delivery truck hauling boxes to the speaker. |
| **`G2`**, **`Vg2`** | **Screen Grid** | Second wire mesh held at high `+` voltage (`+250 V`) that accelerates electrons steadily and shields `G1` from `P`. | A steady motorized conveyor belt + privacy shield. |
| **`G1`**, **`Vg1`** | **Control Grid** | First wire mesh nearest the cathode — receives your music signal (`−13.5 V` idle on `EL34`). | The faucet valve controlling the stream. |
| **`G3`** | **Suppressor Grid** | Third coarse wire mesh (tied internally to `K` at `0 V`) that blocks secondary splash-back electrons. | A tennis backboard net right in front of the plate. |
| **`K`** | **Cathode** | Heated bottom metal strip (`0 V` here) that boils off electrons. | The glowing orange toaster strip at the bottom. |
| **`Ip`**, **`Ig2`** | **Plate & Screen Current** | `Ip` = useful current reaching the plate (`99.3 mA` on `EL34`); `Ig2` = smaller slice caught by `G2` wires (`14.8 mA`). | Packages arriving at the truck (`Ip`) vs. snagged on the belt (`Ig2`). |
| **`Screen %`** | **Screen Current Share** | `Ig2 ÷ (Ip + Ig2)` — lower is more efficient (beam tetrodes like `KT88` get down to **`2.1%`**!). | Percentage of water spilled on the floor instead of reaching the bucket. |
| **`OPT`** | **Output Transformer** | Heavy iron coil matching a high-voltage tube (`2.5 kΩ`) down to a low-voltage loudspeaker (`8 Ω`). | A bicycle gearbox translating fast light pedaling into strong uphill torque. |
| **`UL`** | **Ultra-Linear Mode** | Wiring `G2` to a `~40%–43%` tap on the output transformer — halfway between Pentode and Triode! | Setting a car's suspension to "Sport-Touring" instead of "Track" or "Sofa." |
| **Triode-Strapped** | **Triode Mode** | Connecting pin `G2` straight to pin `P` (`X1 p p g 0 EL34`) so the pentode behaves like a warm triode. | Locking the conveyor belt to the truck so both move together. |
| **`KVB` (The Knee)** | **Pentode Knee Voltage** | Plate voltage (`~59 V` on `EL34`) below which the plate becomes too weak to catch electrons and `Ip` plunges to `0`. | The cliff edge at the end of a flat tabletop (`60 V` to `400 V`). |
| **`atan(Vp / KVB)`** | **Arctangent Curve** | Smooth math ramp that climbs steeply from `0` up to `Vp ≈ KVB`, then flattens gently toward `π/2 ≈ 1.57`. | Driving up a steep highway on-ramp onto a flat elevated plateau. |
| **`rp`** | **Plate Resistance** | How flat the plate curve is (high `rp = 15.1 kΩ` = flat pentode plateau; low `rp = 0.9 kΩ` = steep triode slope). | How stiffly the tube resists voltage changes. |
| **`−3 dB`** | **Minus Three Decibels** | Audio shorthand for **half the electrical wattage** (`40 W → 18–20 W` sounds noticeably gentler, not silent!). | Turning a bedroom amp down one clear notch. |
| **`KG1`, `KG2`, `EX`** | **Koren Scale Factors** | `KG1` divides plate current (`2 / KG1`); `KG2` divides screen current (`1 / KG2`); `EX` sets power-law curvature. | Bigger `KG1`/`KG2` means **less** current! |

</details>

---

## Visual Summary: How to Read the Pentode Graphs

Before the equations, here is the mental picture behind every pentode plot:

| Figure | Axes / what is drawn | How to read it in plain English |
| --- | --- | --- |
| [Pentode evolution diagram](../../figures/pentode-evolution-diagram.svg) | Three glass cross-sections: Triode (`P, G, K`) → Tetrode (`+G2`) → Pentode (`+G3`) | Adding `G2` gives a steady conveyor belt and shields `G1`; adding `G3` (tied to `K`) bounces splash-back electrons into the plate. |
| [Three wiring modes plot](../../figures/pentode-three-modes-plot.svg) | Left: `Vp` (`0–350 V`) vs. `Ip` (`0–200 mA`) for Pentode, Ultra-Linear, and Triode-strapped `EL34`. Right: full pentode curve family with a `2.5 kΩ` load line and shaded knee | All three modes cross at the same `(250 V, 99.3 mA)` resting point, but their **slopes** differ. Flatter curve = higher `rp` (pentode, `15 kΩ`); steeper = lower `rp` (triode, `0.9 kΩ`). On the right, the plate can swing down only to the `~60 V` knee before current collapses. |
| [Five power tubes plot](../../figures/pentode-five-tubes-plot.svg) | Left: plate curves at `250 V` for `6V6GT`, `EL84`, `6L6GC`, `EL34`, `KT88`. Right: stacked `Ip` + `Ig2` bars and screen percentage | Left: higher curves deliver more plate current. Right: the orange sliver is current intercepted by `G2`. `EL34` loses `13%` to the screen; beam tetrode `KT88` loses only `2.1%`. |
| [Koren pentode knee plot](../../figures/koren-pentode-plot.svg) | Left: `atan(Vp / KVB)` rising steeply then flattening near `π/2`; right: `EL34` pentode vs. triode-strapped curves | This is the math behind the knee: above `KVB`, `atan` is almost flat (plate current barely changes with `Vp`); below it, `atan` drops steeply. |

> **How to read any pentode plate curve:** horizontal axis = plate voltage
> `Vp`, vertical axis = plate current `Ip`, and each grey curve is one fixed
> control-grid voltage `Vg1`. More negative `Vg1` moves the curve down. Flat
> right side = pentode constant-current plateau; steep left side = knee. The
> slope of the flat part tells you `rp`: flatter = higher `rp`.

---

## 1. The 3-Step Story: Why Engineers Invented the Pentode

The word **pentode** simply means **five electrodes** (*penta* = 5) inside the
glass bulb. Engineers didn't add extra wire meshes for fun — each extra mesh
fixed one specific headache:

![Three-step diagram showing the evolution from a 3-part Triode to a 4-part Tetrode and finally a 5-part Pentode with internal G3-to-K tie.](../../figures/pentode-evolution-diagram.svg)

### Step 1 — The Triode's headache (`P, G, K`)
In a triode, the plate (`P`) has to do **two jobs at once**:
1. Pull electrons away from the cathode (`K`), and
2. Swing wildly up and down in voltage to drive your music signal.

When the plate voltage dips downward to push current into a speaker, its pull on
the cathode weakens — so the triode fights itself and wastes power. Worse, `P`
sits right next to `G`, forming a tiny capacitor (`CGP`) that leaks high
frequencies backward and dulls treble (the **Miller effect**).

### Step 2 — Add the Screen Grid (`G2`) → Tetrode!
Engineers inserted a second wire mesh — the **Screen Grid (`G2`)** — between
`G1` and `P`, and connected `G2` to a **rock-steady `+250 V`** supply:

- **Problem solved #1 (Flat curves, big power):** `G2` sits right in front of
  the cathode and shields it from the plate. Now the cathode only "sees" steady
  `+250 V`, so the plate voltage can swing all the way down near `60 V` without
  choking off the electron stream!
- **Problem solved #2 (10× less Miller capacitance):** `G2` acts like a metal
  shield wall between `G1` and `P`, cutting `CGP` from `~15 pF` (`300B`) down to
  just `0.5–1.2 pF` (`EL84`, `EL34`).
- **One new catch (The "Splash-Back Kink"):** Electrons accelerated by `+250 V`
  slam into the plate so hard that they knock loose slow **"secondary
  electrons"** off the metal surface. Whenever `Vp` dips below `Vg2` (`250 V`),
  those bounced electrons get sucked *backwards* to the screen `G2`, carving an
  ugly dip ("tetrode kink") into the plate curves.

### Step 3 — Add the Suppressor Grid (`G3`) → Pentode!
Engineers added one final wide-spaced wire mesh — the **Suppressor Grid (`G3`)**
— right in front of the plate and tied it permanently to the **Cathode (`0 V`)**
inside the tube:

- Fast incoming electrons zoom right past `G3` and hit the plate.
- Slow splashed-off electrons hit `G3`'s `0 V` barrier and get **bounced right
  back into the plate**!
- The ugly tetrode kink disappears completely!

> **Beginner FAQ: Why does a 5-part pentode only have 4 pins (`P, G2, G1, K`) in SpiceSharpParser?**
> Because the 5th electrode (`G3` suppressor, or beam-forming plates) is already
> tied to cathode `K` inside the glass bulb!

> **Everyday Intuition — The Stadium Conveyor Belt (`G2`) & The Backboard Net (`G3`):**
> Think of the **Screen Grid `G2`** as a steady motorized conveyor belt that pulls a rock-solid stream of electrons away from the cathode no matter how wildly the Plate `P` swings up and down — giving you **twice the clean speaker wattage** of a triode! And think of the **Suppressor Grid `G3`** as a tennis net right in front of the Plate that catches bounced-off "splash-back" electrons and knocks them right back into the Plate so the curves stay smooth!

---

## 2. Pentode vs. Beam Power Tetrode (in 2 sentences!)

In `SpiceSharpParser`, `EL84` and `EL34` are **pentodes**, while `6V6GT`,
`6L6GC`, and `KT88` are **beam power tetrodes**.

Instead of a wire-mesh `G3`, a **beam tetrode** uses two solid side metal plates
(tied to `K`) and lines up the `G1` and `G2` wires directly behind each other.
That funnels electrons into neat flat beams that shoot straight through the gaps
in `G2` — so **way fewer electrons crash into the screen grid** (leaving more
current for the plate and less heat in `G2`!).

---

## 3. One Tube, Three Ways to Wire Pin `G2`

The coolest trick with any power pentode is that **changing one single wire
(pin `G2`)** completely changes the tube's personality:

![Three-column schematic showing how wiring screen grid G2 to B+, to a 43% OPT tap, or to the plate turns the exact same EL34 into Pentode, Ultra-Linear, or Triode-Strapped mode.](../../figures/pentode-three-modes-diagram.svg)

![Two-panel plot comparing EL34 in Pentode, Ultra-Linear (40% tap), and Triode-strapped modes on the left, and the full EL34 pentode plate curve family with a 2.5 kΩ speaker load line and shaded knee zone on the right.](../../figures/pentode-three-modes-plot.svg)

| Wiring mode | Where pin `G2` connects | SPICE line (`EL34`) | Plate resistance `rp` | Plain-English personality |
| --- | --- | --- | ---: | --- |
| **Pentode** | Steady `+250 V` supply (`s`) | `X1 p s g 0 EL34` | `15.1 kΩ` | **Flat plateau, maximum speaker wattage** — plate swings cleanly down to the `~60 V` knee. |
| **Ultra-Linear (UL)** | ~40% tap on output transformer (`tap`) | `X1 p tap g 0 EL34` | `2.1 kΩ` | **Goldilocks HiFi balance** — almost pentode power with much lower distortion and tighter bass. |
| **Triode-Strapped** | Wired straight to plate (`p`) | `X1 p p g 0 EL34` | `0.9 kΩ` | **Warm classic triode** — sloping curves, lowest distortion, about half the output wattage. |

Look at the left panel above: at `Vp = 250 V` and `Vg1 = −13.5 V`, **all three
wiring modes pass through the exact same resting point (`99.3 mA`)** — because
at `250 V`, `G2` happens to sit at `250 V` in all three modes!

> **Worked Example 1 — Flipping the "Pentode / Ultra-Linear / Triode" Switch on a Real `EL34` Amp (What Do Your Ears Hear?):**
> * **Pentode (`~40 W` push-pull):** Loudest, punchiest rock authority, slight upper-mid sparkle, looser bass (`rp = 15.1 kΩ` unless tamed by negative feedback).
> * **Ultra-Linear (`~32 W`):** **The HiFi favorite** — keeps `80%` of the wattage while slashing output impedance `7×` (`rp = 2.1 kΩ`), tightening bass and smoothing vocals!
> * **Triode-Strapped (`~18 W`):** Half the volume (`−3 dB`), **silky, intimate late-night warmth** (`rp = 0.9 kΩ`), breaking up earlier and softer when cranked!

> **Worked Example 2 — Why the `60 V` Pentode Knee Sets Your Exact Maximum Clean Power:**
> With `B+ = 250 V`, the `EL34` plate can swing smoothly down to the **`~60 V` knee** before crashing into the cliff — giving a **`250 − 60 = 190 V` peak swing**! Through a `2.5 kΩ` speaker transformer load, that yields `190² / (2 × 2500 Ω) ≈ 7.2 W` clean Class-A single-ended power (or **`~35–45 W`** in a `400 V` push-pull pair!).

> **Worked Example 3 — The Hidden Screen-Current Tax (`13%` on `EL34` vs. `2.1%` on `KT88`):**
> The cathode current splits into two paths: useful plate current `Ip` and
> screen-grid current `Ig2`. Using the exact `250 V` table:
>
> ```text
> EL34 (pentode):
>   Ip = 99.3 mA,  Ig2 = 14.8 mA
>   Total cathode current = 99.3 + 14.8 = 114.1 mA
>   Screen share = 14.8 / 114.1 = 12.97% ≈ 13.0%
>   Screen heat at 250 V = 250 V × 14.8 mA ≈ 3.7 W
>   Plate heat at 250 V  = 250 V × 99.3 mA ≈ 24.8 W
>
> KT88 (beam tetrode):
>   Ip = 140.2 mA, Ig2 = 3.0 mA
>   Total cathode current = 143.2 mA → screen share = 2.09% ≈ 2.1%
>   Screen heat at 250 V ≈ 0.75 W;  plate heat ≈ 35.1 W
> ```
>
> The screen grid is not a free lunch: `EL34` spends about `3.7 W` heating `G2`
> just to accelerate electrons, while `KT88` spends only `0.75 W` because its
> aligned beam-forming plates keep electrons away from `G2`. That is one reason
> `KT88` can deliver much more plate current in a similar glass envelope. A
> small `470 Ω` screen-stopper resistor on an `EL34` drops only
> `14.8 mA × 470 Ω ≈ 7.0 V` and dissipates `~0.10 W`, but it protects `G2` from
> current spikes and high-frequency oscillation.

> **Worked Example 4 — Why Pentode Voltage Gain Depends So Strongly on the Load:**
> At the `EL34` operating point, `gm ≈ 11.0 mS` and `rp ≈ 15.1 kΩ`. The effective
> AC plate load is `rp` in parallel with whatever the plate drives:
>
> ```text
> Into a light 100 kΩ next-stage grid load:
>   R_load' = rp || 100 kΩ = (15.1 × 100) / (15.1 + 100) ≈ 13.1 kΩ
>   Voltage gain ≈ gm × R_load' = 11.0 mS × 13.1 kΩ ≈ 144×
>
> Into a 2.5 kΩ output-transformer primary:
>   R_load' = rp || 2.5 kΩ = (15.1 × 2.5) / (15.1 + 2.5) ≈ 2.15 kΩ
>   Voltage gain ≈ gm × R_load' = 11.0 mS × 2.15 kΩ ≈ 23.6×
> ```
>
> The pentode has plenty of voltage gain in both cases — but the low-impedance
> transformer load **swings lots of current** (`±76 mA` in the freeze-frame).
> Voltage gain alone does not drive a speaker; current swing through the
> reflected load does. This is why the output transformer's turns ratio is just
> as important as the tube's `gm`.

### Slow-Motion Freeze-Frame: Follow ONE Loud Bass Note Pin-by-Pin Through an `EL34` Pentode!

Let's pause time on our single-ended **`EL34` Pentode** (`B+ = 250.0 V`, steady
Screen `G2 = 250.0 V`, Cathode `K = 0.0 V`, feeding an output transformer that
looks like **`2.5 kΩ` = `2,500 Ω`** to AC music waves, and almost `0 Ω` to
steady DC!).

> **Quick "Aha!" Before We Start:** Why does a transformer-coupled plate idle
> right at **`+250.0 V`** instead of dropping `78 V` like a preamp resistor?
> Because a copper transformer coil has almost **zero DC resistance** — DC flows
> through with virtually no voltage lost, while **changing AC music current**
> sees the reflected `2,500 Ω` speaker load! Every **`10 mA`** of AC current
> change swings the plate by `0.010 A × 2,500 Ω =` **`25.0 V`**!

```text
   +250.0 V  [B+ Supply]     +250.0 V [Steady Screen Supply]
       |                           |
   [ OPT Coil ]  (0 Ω DC, 2,500 Ω AC speaker load!)
       |                           |
   [Node: P]  <-- Plate Output     |
       |                           |
    (  P  )                        |
   ( G3--- ) (tied to K = 0 V)     |
   ( G2- - ) ----------------------+   (Rock-steady +250.0 V conveyor belt!)
   ( G1- - ) <--- Music Input!
    (  K  )
       |
     0.0 V   [Ground]
```

#### Freeze-Frame A — Silence / Idle (No Note Playing)
- **Control Grid `G1`:** Sits calmly at **`−13.5 V`**.
- **Screen Grid `G2`:** Locked steady at **`+250.0 V`**, drawing **`Ig2 = 14.8 mA`**.
- **Plate `P`:** Draws **`Ip = 99.3 mA`** straight through the copper coil (`0 V` DC loss) → Plate sits right at **`Vp = +250.0 V`**!
- **Suppressor `G3`:** Sits quietly at **`0.0 V`** waiting for any splashed electrons.

#### Freeze-Frame B — Loud Positive Peak (Grid `G1` Rises Up Toward `−5 V`!)
1. **At Control Grid `G1`:** Input wave pushes `G1` less negative → the faucet swings wide open!
2. **Inside the glass:** Plate current jumps by **`+76.0 mA`** (from `99.3 mA` up to **`175.3 mA`**!).
3. **Across the `2,500 Ω` AC Transformer Load:** That `+76.0 mA` surge creates an AC voltage drop of:
   - `0.076 A × 2,500 Ω =` **`190.0 V`**!
4. **At Plate `P`:** Subtract `190.0 V` from the `+250.0 V` resting voltage:
   - `Vp = 250.0 V − 190.0 V =` **`+60.0 V`**!
5. **THE PENTODE MAGIC MOMENT:** Even though `Vp` just plunged all the way down to **`+60.0 V`** (right above the `58.9 V` knee!), **Screen Grid `G2` is STILL sitting at `+250.0 V`**! The cathode doesn't even notice `Vp` fell, so the tube delivers the ENTIRE `175.3 mA` cleanly! (A triode would have choked way earlier around `140 V`!) Meanwhile, **`G3` (`0 V`)** catches any slow secondary electrons splashed off the `60 V` plate and bounces them right back so `G2` can't steal them!

#### Freeze-Frame C — Loud Negative Valley (Grid `G1` Dips Down Toward `−22 V`!)
1. **At Control Grid `G1`:** Input wave pushes `G1` strongly negative → the faucet pinches almost shut!
2. **Inside the glass:** Plate current plunges by **`−76.0 mA`** (from `99.3 mA` down to **`23.3 mA`**).
3. **Across the `2,500 Ω` AC Transformer Load:** When current through a magnetic coil suddenly drops, the collapsing magnetic field kicks the plate voltage **UPWARD** by `+76.0 mA × 2,500 Ω =` **`+190.0 V`**!
4. **At Plate `P`:** Add `+190.0 V` onto the `+250.0 V` resting voltage:
   - `Vp = 250.0 V + 190.0 V =` **`+440.0 V`**! *(Whoa — higher than `B+`! That's why transformer-coupled amps double their voltage headroom!)*

#### Baby-Step Clean Wattage Check:
- **Peak AC voltage swing (`V_peak`):** `190.0 V` down (to `60 V`) and `190.0 V` up (to `440 V`).
- **Peak AC current swing (`I_peak`):** `0.076 A` (`76.0 mA`).
- **Average (RMS) clean speaker power:** `Power = (V_peak × I_peak) ÷ 2 = (190.0 × 0.076) ÷ 2 = 14.44 ÷ 2 =` **`7.22 Watts`** (matches `190² / (2 × 2500) = 7.2 W` to the penny!).

---

### What If I Change a Part? (4 Concrete Everyday Pentode Scenarios & What You Actually Hear)

1. **Scenario 1 — Flipping One Single Wire (`G2`): Pentode vs. Ultra-Linear vs. Triode-Strapped (`EL34`):**
   - **Pentode (`G2` → `+250 V`):** Loudest (`~40 W` push-pull), punchy rock bark, looser woofer grip (`rp = 15.1 kΩ`) unless tamed by negative feedback.
   - **Ultra-Linear (`G2` → `40%` OPT tap):** Keeps `80%` of the volume (`~32 W`) while dropping `rp` `7×` down to `2.1 kΩ` — **tight bass, sparkling mids, HiFi goldilocks!**
   - **Triode-Strapped (`G2` → `P`):** Drops to half power (`~18 W`, `−3 dB`), `rp = 0.9 kΩ` — **creamy, intimate, silky late-night bedroom warmth!**
2. **Scenario 2 — Beginner Mistake: Pushing Plate Voltage BELOW the `60 V` Knee (or Omitting the `G2` Screen Stopper Resistor!):**
   - **What happens:** Below `KVB ≈ 59 V`, `atan(Vp / KVB)` falls off a cliff, slamming the bottom of the plate wave flat. In real hardware, electrons that the weak plate can't catch get sucked sideways into the delicate `G2` wire mesh!
   - **What you hear (and smell!):** Sudden **hard, fizzy, asymmetric crunch** when pushed past clean headroom — and in real life without a screen resistor, `G2` can glow bright orange and burn out!
   - **Simple 1-step fix:** Keep clean HiFi swings above the `~60 V` knee, and in real amps ALWAYS put a **`470 Ω–1 kΩ`** screen-stopper resistor in series with `G2`!
3. **Scenario 3 — Swapping Power Tube Families (`EL84` vs. `6V6GT` vs. `EL34` vs. `KT88`):**
   - **`EL84` (`48.2 mA`, `10.3%` screen):** Bright, **chimey British jangle** (Vox AC15/AC30) that breaks up into singing compression at club volume.
   - **`6V6GT` (`45.7 mA`, `9.0%` screen):** **Warm, woody American Tweed blues** with sweet midrange grit.
   - **`EL34` (`99.3 mA`, `13.0%` screen):** Iconic **thick British rock roar** and lush 35 W HiFi authority.
   - **`KT88` (`140.2 mA`, only `2.1%` screen!):** **Massive, thunderous, razor-clean studio bass** with almost zero wasted screen heat!
4. **Scenario 4 — Classic SPICE Wiring Mistake: Mixing Up `P, G2, G1, K` Pin Order!**
   - **The mistake:** Typing `X1 p g s 0 EL34` (putting Control Grid `g` in slot #2 and `+250 V` Screen `s` in slot #3!).
   - **What happens:** Now `+250 V` slams straight into Control Grid `G1` while `−13.5 V` turns off Screen `G2` — SPICE reports either `0 mA` dead silence or gigantic `BGRID` amps!
   - **Simple 1-step fix:** Always read **top-to-bottom inside the glass bulb**: **`P` (Plate), `G2` (Screen), `G1` (Control Grid), `K` (Cathode)** → `X1 p s g 0 EL34`!

---

## 4. Guided Exercises in the Animated Pentode Lab

Open [pentode-junior-animation.html](../../interactive/pentode-junior-animation.html)
and work through the five guided stories. Each story loads a complete setup and
shows a checkpoint task; the checkpoint turns green when the controls match the
concept. You can jump directly with `?story=normal`, `?story=knee`,
`?story=kink`, `?story=modes`, or `?story=beam` in the lab URL.

| Story | What it sets up | What to watch | Checkpoint proves |
| --- | --- | --- | --- |
| **1. Normal Pentode (`normal`)** | `EL34`, Pentode mode, `Vp = 250 V`, `Vg1 = −13.5 V`, `G3` ON | `Ip ≈ 99.3 mA`, `Ig2 ≈ 14.8 mA`; teal electrons fly past G1/G2/G3 to the plate, while G3 bounces orange secondary electrons back | `G2` supplies steady acceleration and `G3` stops splash-back |
| **2. Hit the Plate Knee (`knee`)** | `EL34`, `Vp = 40 V` (below `KVB ≈ 59 V`) | `atan(Vp/KVB)` drops and plate current collapses; drag `Vp` from `0 V` to `250 V` to climb back onto the flat plateau | Below the knee a pentode cannot deliver clean current |
| **3. Turn OFF G3 (`kink`)** | `EL34`, `Vp = 105 V`, `G3` OFF | Orange splash-back electrons escape to `G2`, carving the tetrode kink in the curve (compare with the dashed pentode curve); turn G3 back ON and the kink vanishes | `G3` is why real pentodes have smooth curves |
| **4. Pentode → UL → Triode (`modes`)** | `EL34`, Ultra-Linear 40% tap, live audio wave ON | Click Pentode / Ultra-Linear / Triode-Strapped while the wave plays; all cross at `(250 V, 99.3 mA)` but slopes (`rp`) change dramatically | Wiring one pin `G2` changes power, `rp`, and tone |
| **5. Beam Tetrode (`beam`)** | `KT88`, Pentode mode, `Vg1 = −15.0 V` | Only `~3.0 mA` screen current (`2.1%` share) even at `140.2 mA` plate current | Beam-forming plates reduce screen losses and raise power |

Try these extra experiments:

1. In **Story 2**, compare the current at `Vp = 40 V` with `Vp = 250 V`.
   Notice how the `atan` value and `Ip` meter move together as you cross the
   shaded knee.
2. In **Story 4**, compare `rp` and `gm` in Pentode vs. Triode-Strapped mode.
   Lower `rp` means the plate voltage affects plate current much more strongly.
3. In **Story 3**, toggle `G3` off and on several times. This is an educational
   kink model; real `KOREN_PENTODE` tubes always have `G3` connected to `K`, so
   the normal SPICE model stays smooth. In real hardware, an open `G3` or
   missing screen resistor can damage the tube.

---

## 5. What Is the "Knee" (`atan(Vp / KVB)`)?

Look at the shaded amber **Knee** zone on the right panel above (and the left
panel below):

- **Above the knee (`Vp >> KVB`, e.g., `100–400 V`):** The plate is plenty
  positive to catch almost every electron flying past `G2`. Raising `Vp` even
  higher barely changes `Ip` → **flat horizontal plateau** (`atan` approaches
  `π/2 ≈ 1.57`).
- **Below the knee (`Vp < KVB`, e.g., `0–60 V`):** The plate gets too weak to
  pull in the electrons, so `Ip` plunges steeply toward `0`!

![Two-panel pentode math plot: atan(Vp / KVB) knee and flat plateau on the left, and EL34 pentode versus triode-strapped curves on the right.](../../figures/koren-pentode-plot.svg)

In C# (matching `KOREN_PENTODE` in [`standard-analog.lib`](../../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib#L104-L120)),
the entire pentode model is just **two simple additions** to a triode:

```csharp
// 1. Screen voltage Vg2 (NOT Vp!) pulls electrons past control grid G1
double x  = kp * (1.0 / mu
            + vg1k / Math.Sqrt(1.0 + vg2k * vg2k)
            + vct * vg2k / (1.0 + kvb * kvb + vg2k * vg2k));
double sp = Math.Log(1.0 + Math.Exp(Math.Min(30.0, x))) + Math.Max(x - 30.0, 0.0);
double e1 = Math.Max(vg2k, 0.0) * sp / kp;
double stream = Math.Pow(Math.Max(e1, 0.0), ex);

// 2. Plate collects electrons via atan(Vp / KVB); Screen intercepts a fixed slice
double ip  = (2.0 / kg1) * stream * Math.Atan(Math.Max(vpk, 0.0) / kvb);
double ig2 = (1.0 / kg2) * stream;
```

---

## 6. Meet All 5 Built-In Power Pentodes & Beam Tetrodes

All five power tubes in `SpiceSharpParser` share `KOREN_PENTODE` and match
their classic Mullard / RCA / GEC 250 V datasheet specs within ~1–2%:

![Two-panel comparison of 6V6GT, EL84, 6L6GC, EL34, and KT88 plate curves at 250 V on the left, and stacked Plate Ip versus Screen Ig2 current share bars on the right.](../../figures/pentode-five-tubes-plot.svg)

Look at the right panel — it makes the difference between **beam tetrodes** and
**pentodes** jump right off the page:

| Tube | Type | Plate `Ip` @ 250 V | Screen `Ig2` | Screen % | Famous real-world role |
| --- | --- | ---: | ---: | ---: | --- |
| `6V6GT` | Beam tetrode | `45.7 mA` | `4.5 mA` | `9.0%` | Classic 5–15 W small combos (Champ / Deluxe) |
| `EL84` | Pentode | `48.2 mA` | `5.5 mA` | `10.3%` | Chimey 5–15 W British amps & compact HiFi |
| `6L6GC` | Beam tetrode | `71.8 mA` | `4.9 mA` | `6.4%` | Clean high-headroom American amps & HiFi |
| `EL34` | Pentode | `99.3 mA` | `14.8 mA` | `13.0%` | Iconic British rock & 35 W HiFi amplifiers |
| `KT88` | Beam tetrode | `140.2 mA` | `3.0 mA` | **`2.1%`** | Heavyweight HiFi & high-power bass amps |

---

## 7. Try It Yourself in C# or SPICE (30-Second Quickstarts)

### C# Quickstart: Test all 3 wiring modes on `EL34`!

Drop this into `Program.cs` (with `SpiceSharpParser.CustomComponents` installed)
to compare **Pentode** vs. **Triode-Strapped** at `Vp = 250 V` and `Vp = 300 V`:

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

foreach (double vp in new[] { 250.0, 300.0 })
{
    // 1) Pentode mode: G2 tied to steady 250 V screen supply
    var pent = new Circuit(
        new VoltageSource("VP", "p", "0", vp),
        new VoltageSource("VS", "s", "0", 250.0),
        new VoltageSource("VG", "g", "0", -13.5));
    analog.AddEl34(pent, "X1", "p", "s", "g", "0");

    // 2) Triode-strapped mode: G2 wired straight to plate "p"!
    var tri = new Circuit(
        new VoltageSource("VP", "p", "0", vp),
        new VoltageSource("VG", "g", "0", -13.5));
    analog.AddEl34(tri, "X1", "p", "p", "g", "0");

    double ipPent = RunCurrentMa(pent, "VP");
    double ig2Pent = RunCurrentMa(pent, "VS");
    double itotTri = RunCurrentMa(tri, "VP");

    Console.WriteLine($"Vp = {vp:F0} V | Pentode: Ip = {ipPent,5:F1} mA (Ig2 = {ig2Pent:F1} mA) | Triode-strapped total: {itotTri,5:F1} mA");
}

static double RunCurrentMa(Circuit c, string source)
{
    var op = new OP("op");
    var i = new RealPropertyExport(op, source, "i");
    double val = 0;
    foreach (int _ in op.Run(c)) val = -i.Value * 1000.0;
    return val;
}
```

**Expected output:**
```text
Vp = 250 V | Pentode: Ip =  99.3 mA (Ig2 = 14.8 mA) | Triode-strapped total: 114.1 mA
Vp = 300 V | Pentode: Ip = 102.1 mA (Ig2 = 14.8 mA) | Triode-strapped total: 180.7 mA
```

Raising `Vp` by `+50 V` barely budged the pentode (`+2.8 mA` — flat plateau!),
while the triode-strapped tube jumped by `+66.6 mA`!

### Quick SPICE Netlist: Sweep `Vg2` to see screen control

```spice
EL34 screen-voltage sweep
.INCLUDE "standard-analog.lib"
VP p 0 250
VS s 0 250
VG g 0 -13.5
X1 p s g 0 EL34
.DC VS 150 300 50
.SAVE I(VP) I(VS)
.END
```

Watch how changing `VS` (`Vg2`) dramatically scales plate current even though
`VP` and `VG` never move — proving that `G2` (not `P`) is the electron
accelerator!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

Here is every single line of that `EL34` SPICE netlist translated into plain
English:

- `EL34 screen-voltage sweep` — Title line (for human readers; SPICE treats
  line 1 as a label).
- `.INCLUDE "standard-analog.lib"` — Loads `SpiceSharpParser`'s built-in tube
  subcircuits so SPICE knows what `EL34` (and `KOREN_PENTODE`) means.
- `VP p 0 250` — Connects a **`V`**oltage source named `VP` between node `p`
  (Plate) and `0` (Ground), locked at **`+250 V`** for the entire test.
- `VS s 0 250` — Connects our **Screen Grid** voltage source `VS` between node
  `s` (Screen) and `0` (Ground). Its default is `250 V`, **and** the `.DC`
  command below will sweep this exact knob!
- `VG g 0 -13.5` — Connects our **Control Grid** bias source `VG` between node
  `g` and `0` (Ground), held rock-steady at **`−13.5 V`**.
- `X1 p s g 0 EL34` — Places an `EL34` pentode (`X` = subcircuit) in strict
  **`P, G2, G1, K`** pin order: Plate → `p`, Screen → `s`, Control Grid → `g`,
  Cathode → `0` (Ground). (Remember: Suppressor `G3` is already tied to `K`
  internally!)
- `.DC VS 150 300 50` — Tells SPICE: *"Sweep screen voltage `VS` from
  **`150 V`** up to **`300 V`** in **`50 V`** steps — that tests `150 V`,
  `200 V`, `250 V`, and `300 V` — while `VP` stays frozen at `250 V` and `VG`
  stays frozen at `−13.5 V`!"*
- `.SAVE I(VP) I(VS)` — Records both Plate current (`I(VP)`) and Screen current
  (`I(VS)`) at every voltage step (flip the minus sign to read positive mA:
  `Ip = -I(VP)`, `Ig2 = -I(VS)`).
- `.END` — Marks the end of the circuit file.

</details>

---

## 8. Wait, I'm Still Confused! (Honest Beginner Pentode Q&A)

- **What pin order do pentodes use in `SpiceSharpParser`?**
  Always **`P, G2, G1, K`** (Plate, Screen, Control Grid, Cathode) — matching
  LTspice's standard tetrode symbol, and matching the physical top-to-bottom
  layout inside the glass bulb!
- **Wait — if `G2` is held at `+250 V`, why don't ALL the electrons crash straight into `G2` instead of reaching the plate?**
  Because `G2` is made of super-thin spaced-out wire (mostly empty air/vacuum!).
  Electrons accelerate so fast toward `G2` that `87%–98%` of them fly right
  through the wide open gaps and slam into the solid metal Plate behind it!
  Beam tetrodes like `KT88` even line up `G1` and `G2` wires behind each other
  so `G1` casts a "shadow" hiding `G2` from the electron beams — cutting screen
  hits down to just **`2.1%`**!
- **If `G3` sits at `0 V`, why doesn't `G3` stop the main electron stream on its way TO the plate?**
  Think of throwing a fast baseball vs. tossing a feather at a chain-link fence
  with wide holes! Incoming electrons were just slingshotted by `+250 V` on `G2`,
  so they have tons of momentum and breeze straight past `G3`'s wide wires.
  Secondary electrons knocked off the plate are slow and sluggish, so `G3`'s
  `0 V` push easily turns them right back onto the plate!
- **Why do real amps put a resistor (`100 Ω`–`1 kΩ`) in series with `G2`?**
  Because `G2` is a delicate wire mesh inside the tube. If `Vp` drops below the
  knee in real hardware, screen current surges and can overheat `G2` — a screen
  stopper resistor limits that current and suppresses high-frequency oscillation.
- **Does `KOREN_PENTODE` model screen-current surge below the knee?**
  No — like Norman Koren's standard SPICE pentode model, `Ig2 = (1/KG2) * E1^EX`
  tracks `Vg2` and `Vg1` without surging when `Vp` dips below `KVB`. That keeps
  the equations ultra-clean and fast while staying `1%–2%` accurate across the
  entire normal operating area above the knee!
- **If screen current is only `13%`, why does it matter?**
  It is real heat and real wasted current: at `250 V`, `EL34`'s `14.8 mA` screen
  current is about `3.7 W` of extra heating, compared with `0.75 W` for `KT88`'s
  `3.0 mA`. It also means the cathode must supply `Ip + Ig2` (`114.1 mA` for
  `EL34`), and a real screen-stopper resistor is needed to protect the delicate
  `G2` mesh. See **Worked Example 3** above.
- **Why does the C# quickstart say triode-strapped `EL34` total current is `114.1 mA` at `250 V` when the pentode table says `Ip = 99.3 mA`?**
  When `G2` is strapped to the plate, the screen current can no longer go to a
  separate `250 V` supply — it flows through the plate connection too. So the
  plate supply now delivers `Ip + Ig2 = 99.3 + 14.8 = 114.1 mA` at `250 V`. At
  `300 V`, the flat pentode plate current barely changes (`102.1 mA`), while
  the triode-strapped total rises to `180.7 mA` because the plate and screen
  move together and the curve is much steeper (`rp` is much lower).
- **Why does a pentode's flat curve make a good current source but a poor direct speaker driver?**
  Flat curves mean high `rp`: plate current barely changes when plate voltage
  changes. An `8 Ω` speaker wants large current changes with small voltage
  changes, so the pentode needs an output transformer to transform the `8 Ω`
  load up to a few kilo-ohms (`N = √(Z_primary / 8 Ω)`). The transformer does
  the impedance matching; the pentode supplies the high-voltage swing and
  current.
- **Where can I see complete working pentode amplifiers?**
  Check out the checked-in [Single-Ended EL84 Amplifier](../../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir)
  and the [Push-Pull EL34 HiFi Cookbook Recipe](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md)!

---

## 9. 30-Second Sanity Check (Predict Before Peeking!)

Guess each answer in your head first, then click to verify!

1. **Puzzle 1 (Triode-Strapping Trick):** Look at `X1 p s g 0 EL34`. What ONE letter do you change on that line to turn the `EL34` from a Pentode into a Triode-Strapped tube?
   <details><summary>Click to peek at the answer</summary>
   Change `s` to `p` → **`X1 p p g 0 EL34`**! Connecting `G2` directly to Plate `p` forces `Vg2` to move up and down with `Vp`, instantly creating warm, low-`rp` triode behavior!
   </details>

2. **Puzzle 2 (Spotting the Beam Tetrode):** Tube A has `Ip = 99.3 mA` and `Ig2 = 14.8 mA` (`13%` screen share). Tube B has `Ip = 140.2 mA` and `Ig2 = 3.0 mA` (`2.1%` screen share). Which one is the aligned-wire **beam power tetrode**?
   <details><summary>Click to peek at the answer</summary>
   **Tube B (`KT88`)!** Aligned `G1`/`G2` wires funnel electrons into narrow beams that miss `G2`, keeping screen current tiny (`2.1%`)!
   </details>

3. **Puzzle 3 (Flat Plateau Test):** An `EL34` in Pentode mode has `Vp = 250 V`, `Vg2 = 250 V`, `Vg1 = −13.5 V`, and draws `Ip = 99.3 mA`. If you raise **`Vp`** to `300 V` (leaving `Vg2` at `250 V`), does `Ip` jump to `~160 mA` or stay near `~102 mA`?
   <details><summary>Click to peek at the answer</summary>
   It stays right near **`102.1 mA`**! Above the `60 V` knee, `atan(Vp / KVB)` is already flat, and `G2` (not `P`) controls the electron stream!
   </details>

4. **Puzzle 4 (Ultra-Linear Goldilocks):** You want `80%` of your `EL34` amp's loud pentode power, **plus** tight, controlled bass (`rp = 2.1 kΩ` instead of `15.1 kΩ`) without cutting power in half. Where should you wire pin `G2`?
   <details><summary>Click to peek at the answer</summary>
   To the **`~40%` Ultra-Linear tap** on the Output Transformer (`X1 p tap g 0 EL34`)!
   </details>

5. **Puzzle 5 (Screen-Current Tax):** An `EL34` runs at `Ip = 99.3 mA` and `Ig2 = 14.8 mA` at `250 V`. What fraction of cathode current goes to the screen, and roughly how much power heats `G2`? Is that better or worse than `KT88` at `140.2 mA` plate and `3.0 mA` screen?
   <details><summary>Click to peek at the answer</summary>
   `Ig2 / (Ip + Ig2) = 14.8 / 114.1 ≈ 13%`, and `250 V × 14.8 mA ≈ 3.7 W` heats `G2`. The `KT88` spends only `3.0 / 143.2 ≈ 2.1%` (`0.75 W`), so its beam-forming plates reduce screen loss dramatically.
   </details>

6. **Puzzle 6 (Load-Dependent Voltage Gain):** An `EL34` pentode has `gm ≈ 11 mS` and `rp ≈ 15.1 kΩ`. Roughly what voltage gain does it produce into a `100 kΩ` next-stage load versus a `2.5 kΩ` output-transformer primary? Why does that matter for a speaker?
   <details><summary>Click to peek at the answer</summary>
   `100 kΩ`: `rp || 100 kΩ ≈ 13.1 kΩ` → `11 mS × 13.1 kΩ ≈ 144×`. `2.5 kΩ`: `rp || 2.5 kΩ ≈ 2.15 kΩ` → `11 mS × 2.15 kΩ ≈ 24×`. The speaker does not need `144×` open-circuit voltage; it needs current swing through the reflected load, which is why the output transformer is essential.
   </details>
