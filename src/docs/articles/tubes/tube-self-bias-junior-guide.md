# Lab 1 Guide: How Self-Bias & Cathode Bypass Capacitors (`RK` / `CK`) Work

[Open Interactive Lab 1](../../interactive/tube-self-bias-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [How Triodes Work](triode-junior-guide.md) · [Lab 2 Guide: Push-Pull →](tube-push-pull-junior-guide.md)

**If you look at beginner tube diagrams, you usually see a little `−1.5 V`
battery wired to the grid. Then you open a real amplifier schematic — and the
negative battery is gone!** Instead, the grid is tied straight to ground (`0 V`)
and a tiny resistor + capacitor (`RK` and `CK`) sit underneath the cathode.

This guide explains that clever trick in plain English so you can read, design,
and simulate real self-biased tube stages in `SpiceSharpParser`.

> **Play while you read!** Open the offline
> [Lab 1 Interactive Animation](../../interactive/tube-self-bias-lab.html) to watch
> Cathode `K` lift automatically above ground, toggle `CK` ON/OFF, and see the
> bass shelf move in real time.

---

## If You're Still Confused, Start With These Six Sentences

1. **A tube needs a negative grid-to-cathode voltage to sit in its clean Class A
   sweet spot.** For an `ECC83`, that is roughly `−1.5 V`; too close to `0 V`
   and the tube draws too much current, too negative and it shuts off.
2. **A cathode resistor (`RK`) creates that negative bias without a battery.**
   The grid is tied to `0 V` through `RG`, while the cathode current flows
   through `RK` and lifts the cathode to `+1.3 V` or so. The tube sees
   `Vgk = 0 − 1.3 = −1.3 V` automatically.
3. **The tube is a current-controlled valve, so `RK` also provides DC
   stabilization.** If plate current tries to rise, the cathode voltage rises
   with it, making the grid more negative and opposing the change. That is
   local negative feedback.
4. **A bypass capacitor (`CK`) restores AC gain.** Without `CK`, audio current
   through `RK` creates an AC voltage that fights the grid signal (degeneration)
   and reduces gain. With a large enough `CK`, the cathode is held steady at
   audio frequencies and the stage gets its full `~59×` gain.
5. **The `RK`/`CK` values set two different things:** `RK` (with the tube and
   supply) sets the DC operating point and bias stability; `CK` sets how low in
   frequency the bypass stays effective, so it controls the bass shelf and
   clean-versus-distorted tradeoff.
6. **Check heat and signal swing after choosing `RK`.** Measure the cathode
   voltage to find idle current (`Ik = Vk / RK`) and check plate dissipation;
   then confirm the AC signal stays in the linear region you intended.

### What This Lab Is NOT

- **Not a hidden negative battery.** The negative bias appears because the
  cathode sits above ground, not because a battery is wired to the grid.
- **Not "just put a resistor under the cathode and forget it."** `RK` sets both
  bias and local feedback; its value changes gain, headroom, and distortion.
- **Not "the bypass capacitor filters the power supply."** `CK` bypasses the
  cathode to ground for AC audio; power-supply decoupling is a different job.
- **Not "unbypassed is always bad."** Leaving `CK` off lowers gain but also
  linearizes the stage, which can be useful in a guitar preamp or cold clipper.
- **Not a cure for an unsafe operating point.** A wrong `RK` can bias the tube
  too hot or too cold; always check plate dissipation and cathode current.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Before we touch a single number, let's sit down at the kitchen table and picture what is actually happening inside a glass vacuum tube.

Imagine a tall water pipe running from a tank on your roof (**the high-voltage power supply, `+250 V`**) straight down to a floor drain (**ground, `0 V`**). Inside that glass pipe sits a tiny spring-loaded gate valve (**the Grid**) hovering just above a hot metal nozzle (**the Cathode**).

Here is the #1 rule of how a vacuum tube works: **the valve (Grid) MUST stay slightly *below* the nozzle (Cathode) in electrical pressure** — just a tiny bit more negative — so it can hold back most of the water and smoothly widen or narrow the stream when your guitar or music wiggles it.

If the Grid ever climbs *higher* than the Cathode, the valve flies completely wide open, water floods the pipe, and your music crushes into ugly distortion.

So every beginner asks the obvious question:
> *"Wait... if the Cathode is sitting on the floor (`0 V`), how do I hold the Grid **below** the floor at `−1.32 V`? Do I have to tape a tiny upside-down AA battery onto every tube in my amplifier?"*

In the 1920s, people actually DID use separate "C-batteries" just to pull the Grid below zero! They leaked, died, and cost money.

Then an engineer had a genius kitchen-table realization: **the tube has NO IDEA where the floor is!** It only feels the *height difference* between the Grid and the Cathode.

Instead of digging a `1.32`-foot hole in the floor for the Grid to stand in, just **leave the Grid standing right on the floor (`0 V`) and slide a `1.32`-foot wooden step stool underneath the Cathode!**

* Grid height = `0` feet (resting right on the floor!).
* Cathode height = `+1.32` feet (standing on the step stool!).
* Ask the tube: *"Hey tube, how far below the Cathode is your Grid?"*
* The tube answers: **"Exactly `1.32` feet lower!"** — the exact same result, with ZERO batteries!

And what is that wooden step stool made of in a real circuit? Just one tiny, ten-cent resistor (**`RK`**) placed under the Cathode! As the tube's steady resting trickle of electricity flows down through `RK` to reach the drain, it naturally builds up `+1.32 V` of back-pressure — **building its own step stool automatically!**

Wait — there's ONE tiny catch with a wooden step stool! What if the step stool is actually made of a **squishy foam cushion** instead of solid wood?

* When a loud musical note pushes extra current down through the tube, the extra weight squishes/pushes the Cathode UP too!
* Because the Cathode moves *up* at the same time your music pushes the Grid *up*, the gap between them barely changes — so your volume gets cut in half!
* **Enter `CK` (the Cathode Bypass Capacitor):** Think of `CK` as sliding a **heavy steel brace** right beside that resistor, ONLY for fast musical wiggles! Steady resting current still uses the resistor to hold the step stool at `+1.32 V`, while fast musical wiggles bounce straight into the floor through `CK`. The step stool stops wobbling, and you get ALL your volume back!

That's the ENTIRE secret of Lab 1. Every formula below is just putting friendly numbers on that exact step stool and steel brace.

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Never guess what a letter or symbol means! Keep this decoder open as you read:

| Symbol or Term | Plain-English Translation | Everyday Analogy |
| --- | --- | --- |
| **`B+` or `VB`** | The main high-voltage DC power supply (`+250 V` here) that feeds energy into the top of the tube. | A pressurized water tank up on the roof. |
| **`P` (Plate / Anode)** | The top metal pin inside the tube that collects electrons; your boosted output music comes off this pin! | The upper pipe where water pressure rises and falls loudly. |
| **`G` (Grid)** | The middle wire mesh inside the tube where your quiet input music enters to steer the electron stream. | A feather-light shower handle controlling a huge water flow. |
| **`K` (Cathode)** | The heated bottom metal sleeve that boils off electrons into the glass tube. | The bottom nozzle where water enters the valve. |
| **`0 V` (Ground)** | The common "floor" reference point that all other voltages in the amp are measured against. | Sea level (`0` feet) on a map. |
| **`Vp`, `Vg`, `Vk`** | Voltage measured from Plate (`p`), Grid (`g`), or Cathode (`k`) down to Ground (`0 V`). | How many feet above floor level each pin is sitting. |
| **`Vgk`** | Voltage of Grid **minus** Cathode (`Vg − Vk`). The ONLY control voltage the tube actually feels! | How much shorter you are than your friend standing on a stool. |
| **`Ip`** | Plate current — how many electrons flow through the tube per second, measured in milliamps (`mA`, thousandths of an amp). | Gallons per minute flowing down the pipe. |
| **`RP`** | Plate load resistor (`100 kΩ` = `100,000 Ω`) between `B+` and Plate `P`. Turns current changes into big voltage swings! | A narrow pipe restriction that creates big pressure swings. |
| **`RK`** | Cathode bias resistor (`1.5 kΩ` = `1,500 Ω`) between Cathode `K` and Ground. Builds the automatic DC "step stool." | The step stool lifting the Cathode above the floor. |
| **`RG`** | Grid-leak resistor (`1 MΩ` = `1,000,000 Ω`) gently tying Grid `G` to `0 V` so it never floats away. | A gentle rubber band keeping a floating balloon tethered to floor level. |
| **`CK`** | Cathode bypass capacitor (`0.68 µF – 47 µF`) wired alongside `RK` to anchor Cathode `K` rock-still for AC music. | A shock absorber / rigid brace that stops the step stool from wobbling during music. |
| **`DC` vs. `AC`** | **DC** (Direct Current) = steady, unchanging resting voltage. **AC** (Alternating Current) = wiggling back-and-forth music! | Still lake water level (`DC`) vs. ripples moving across the surface (`AC`). |
| **`Ω`, `kΩ`, `MΩ`** | Ohms (electrical resistance). `1 kΩ = 1,000 Ω`; `1 MΩ = 1,000,000 Ω`. Bigger = harder for current to squeeze through. | Tighter and tighter kink in a garden hose. |
| **`µF` (microfarad)** | Millionths of a farad — measures capacitor storage size. Bigger `µF` passes deeper bass more easily! | A bigger water bucket that takes longer to fill and empty. |
| **`Hz` (Hertz)** | Cycles per second — musical pitch! Low bass = `40–80 Hz`; middle guitar = `300–1,000 Hz`; crisp cymbals = `8,000–16,000 Hz`. | How many times a guitar string vibrates back and forth every second. |
| **`dB` (decibel)** | A handy loudness scale. `+6 dB` = `2×` the voltage; `+20 dB` = `10×` the voltage; `+35.5 dB` ≈ `60×` the voltage! | Volume steps that match how human ears actually hear loudness. |
| **`gm`** | Transconductance — how strongly a `1 V` wiggle on the Grid changes the Plate current (`Ip`). | How sensitive your shower handle is (a tiny nudge = huge splash!). |
| **`∥` (Parallel)** | Two resistors side-by-side sharing current. Total resistance is always *smaller* than either one alone: `(R1 × R2) ÷ (R1 + R2)`. | Opening a second checkout lane at the grocery store — traffic flows faster! |
| **`H2` (2nd Harmonic)** | A gentle extra tone at **twice** the note's frequency (one musical octave higher), giving tubes their warm, creamy glow. | Playing a note and softly adding the exact same note one octave higher on a piano. |
| **Local NFB** | Local Negative Feedback — when the Cathode chases the Grid, automatically lowering gain *and* cleaning up distortion. | A gentle governor on a go-kart that trades top speed for smoother steering. |

</details>

---

## Visual Summary: How to Read the Self-Bias Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Self-bias schematic](../../figures/tube-lab-self-bias-diagram.svg) | `ECC83` with `RG` to ground, `RK` from cathode to ground, and `CK` in parallel with `RK` | Follow the DC path: grid is held at `0 V`, cathode rises by `Ik × RK`, so `Vgk` becomes negative. Follow the AC path: `CK` gives audio current a low-impedance path around `RK`. |
| [Self-bias frequency/gain plot](../../figures/tube-lab-self-bias-plot.svg) | Left: frequency response for `CK = 22 µF`, `CK = 1 µF`, and no bypass. Right: gain versus `H2` distortion tradeoff | Left: flat line = full bypassed gain; lower shelf = smaller `CK` starts degenerating the bass. Right: compare how much gain you trade for lower distortion when you leave part of `RK` unbypassed. |

**How to read the left plot:** the horizontal axis is log frequency; the
vertical axis is output level in dB. A large `CK` keeps the bypass effective
down to low audio frequencies (`20 Hz–20 kHz` guitar range), so the curve stays
flat. A small `CK` loses bypassing at low frequencies first, creating a bass
shelf. With no `CK`, the entire audio band is degenerated and the whole gain
curve drops. **How to read the right plot:** moving along the gain axis shows
what extra local feedback costs in gain; lower gain usually means lower `H2`
distortion because the stage is more linear.

---

## 1. The Step-Stool Analogy (Where Did the Negative Battery Go?)

A vacuum tube does **not** care about absolute voltages relative to ground —
it only cares about the **difference** between its Grid and Cathode:

```text
Vgk  =  V(Grid) − V(Cathode)
```

Think of measuring height between two friends standing next to each other:
- **Old way (Fixed bias):** Keep Cathode at floor level (`0 V`) and dig a
  `1.32 V` pit for the Grid (`−1.32 V`). Result: Grid is `1.32 V` below Cathode.
- **Self-bias way (Step stool):** Leave Grid right on the floor (`0 V`) and let
  Cathode stand on a **`+1.32 V` step stool**! Result: Grid is *still*
  `1.32 V` below Cathode (`0 − 1.32 = −1.32 V`) — **with zero extra power
  supply!**

How do we build a `+1.32 V` step stool? Just put a resistor **`RK`** between
Cathode `K` and ground! As the tube's own resting current (`0.88 mA`) flows down
through `RK = 1.5 kΩ`, Ohm's law automatically lifts Cathode `K` to:

```text
Vk  =  Ip × RK  =  0.88 mA × 1.5 kΩ  =  +1.32 V   →   Vgk  =  −1.32 V!
```

Even better, **self-bias is self-stabilizing:** if a replacement tube tries to
draw too much current, `Vk` rises higher, making `Vgk` more negative and
automatically throttling the tube back down!

![Lab 1 schematic showing ECC83 self-bias with RG tying the grid to 0 V, RK lifting the cathode to +1.32 V, and CK bypassing AC to ground.](../../figures/tube-lab-self-bias-diagram.svg)

---

## 2. What Does the Cathode Bypass Capacitor (`CK`) Do?

Adding `RK` solved DC bias, **but it introduced an AC side effect**:
- When a positive music wiggle enters Grid `G`, more current flows through the
  tube and through `RK`.
- That extra current lifts Cathode `K` **upward** in the exact same direction
  as the input wiggle!
- Because `K` chases `G` upward, the net `Vgk` wiggle shrinks by about half —
  which cuts voltage gain in half (`~61× → ~32×`), **and** cuts `H2` distortion
  dramatically (this is **local negative feedback**!).

Putting a **Cathode Bypass Capacitor (`CK`)** in parallel with `RK` gives you a
choice:
- **Remove `CK` (unbypassed):** Lower gain (`~32×`), super flat frequency
  response, and much cleaner sound (`H2` drops by ~`73%` at fixed input, or
  `50%` at matched output swing!).
- **Add a large `CK` (`22–47 µF`):** Acts as an AC short circuit straight to
  ground — locking `Vk` steady at `+1.32 V` DC so you get **full gain (`~61×`)**
  all the way down to `20 Hz`.
- **Add a small `CK` (`0.68–2.2 µF`):** Shorts treble and mids for full gain,
  but stops shorting deep bass — creating a deliberate **bass shelf** that
  guitar amp builders use to keep overdrive tight and punchy!

![Lab 1 self-bias plot comparing CK = 22 uF, CK = 1 uF bass shelf, and unbypassed RK frequency response on the left, and the gain versus H2 distortion tradeoff on the right.](../../figures/tube-lab-self-bias-plot.svg)

---

## 3. Two 10-Second Design Rules

| What you want to pick | Simple rule of thumb | `ECC83` example |
| --- | --- | --- |
| **Cathode resistor `RK`** | `RK = \|desired Vgk\| ÷ desired Ip` | `1.32 V ÷ 0.88 mA = 1.5 kΩ` |
| **Bypass cap `CK` (full bass)** | `CK ≈ 1 ÷ (2π × 10 Hz × R_eff)` *(where `R_eff` ≈ `RK ∥ (1 / gm)`)* | `R_eff ≈ 730 Ω` → `CK ≈ 22 µF` |

> **Worked Real-World Example — Fender Blackface (`25 µF`) vs. Marshall Plexi (`0.68 µF`)!**
> Both iconic guitar amps use the *exact same* `ECC83` tube and nearly identical `RK` (`1.5 kΩ` vs. `2.7 kΩ`). Look at what changing just **one `$0.25` capacitor (`CK`)** does to the sound:
> * **Fender (`CK = 25 µF` across `1.5 kΩ`):** Full gain (`~61×`) all the way down to `~9 Hz` → **deep, lush, piano-like clean bass**.
> * **Marshall Plexi (`CK = 0.68 µF` across `2.7 kΩ`):** Treble & upper-mids above `~300 Hz` get full `+35 dB` crunch while deep `80 Hz` low-E bass only gets half gain → **tight, snarling rock lead that never turns muddy!**
> * **HiFi Preamp (`CK` removed completely!):** Cuts `H2` distortion in half while trading away `6 dB` of spare gain → **effortless, open acoustic purity**.

---

## Slow-Motion Freeze-Frame: Follow ONE Musical Note Pin-by-Pin!

Reading formulas is one thing — *watching* the exact voltages move in slow motion is when the light bulb truly turns on!

Let's freeze time inside our real `ECC83` stage (`VB = 250 V`, `RP = 100 kΩ`, `RG = 1 MΩ`, `RK = 1.5 kΩ`) as **one tiny musical note** arrives at Grid `G`, gently wiggling up to **`+0.10 V`** and down to **`−0.10 V`**.

First, let's watch what happens **WITH a big bypass capacitor (`CK = 22 µF`)** locking the step stool steady:

### Frame 1: Total Silence (Idle / Resting DC State)
No music is playing yet (`Vin = 0.00 V`). Every meter sits totally still:

```text
  Grid G:    Pinned to floor through RG (1 MΩ)           -->  Vg  =   0.00 V
  Current:   Tube rests peacefully at                    -->  Ip  =   0.88 mA  (0.00088 A)
  Cathode K: Current flows through RK (1.5 kΩ):
             0.00088 A × 1,500 Ω  =  +1.32 V             -->  Vk  =  +1.32 V
  Gap Vgk:   Vg − Vk  =  0.00 V − 1.32 V                 -->  Vgk =  −1.32 V   (perfect bias!)
  RP drop:   Current flows through RP (100 kΩ):
             0.000879 A × 100,000 Ω  =  87.9 V used up!
  Plate P:   Start at 250.0 V, subtract 87.9 V lost in RP:
             250.0 V − 87.9 V  =  162.1 V                -->  Vp  = +162.1 V   (resting output!)
```

Look how simple that was! Notice why `Vp` sits at `+162.1 V` instead of `+250 V`: `RP` acts like a toll booth that spends `87.9 V` pushing `0.88 mA` through `100 kΩ`, leaving `162.1 V` at the Plate!

### Frame 2: Positive Wave Peak (`Vg` rises to `+0.10 V`) — WITH `CK = 22 µF`
Now your guitar string swings to its positive crest, nudging Grid `G` up from `0.00 V` to **`+0.10 V`**:

```text
  Grid G:    Music pushes Grid UP                        -->  Vg  =  +0.10 V
  Cathode K: Big CK (22 µF) holds step stool rock-solid  -->  Vk  =  +1.32 V   (barely budges!)
  Gap Vgk:   Vg − Vk  =  +0.10 V − 1.32 V                -->  Vgk =  −1.22 V   (0.10 V LESS negative!)
  Current:   Less negative Grid = valve opens WIDER!
             Ip jumps UP by +0.061 mA:
             0.880 mA + 0.061 mA  =  0.941 mA            -->  Ip  =   0.941 mA
  RP drop:   Extra current spends MORE voltage across RP:
             0.000941 A × 100,000 Ω  =  94.1 V used up!
  Plate P:   250.0 V − 94.1 V  =  155.9 V                -->  Vp  = +155.9 V   (DOWN by −6.2 V!)
```

**WHOA — pause and appreciate TWO magic moments right there!**
1. A tiny **`+0.10 V`** nudge at the Grid turned into a huge **`−6.1 V` to `−6.2 V`** swing at the Plate — **`~61×` bigger!**
2. Notice the direction flipped (**phase inversion**): when Grid went **UP**, the tube opened wider, stole *more* voltage across `RP`, so Plate went **DOWN**!

### Frame 3: Negative Wave Valley (`Vg` drops to `−0.10 V`) — WITH `CK = 22 µF`
Half a cycle later, your guitar string swings the opposite way, pulling Grid `G` down to **`−0.10 V`**:

```text
  Grid G:    Music pulls Grid DOWN                       -->  Vg  =  −0.10 V
  Cathode K: Big CK still holds step stool rock-solid    -->  Vk  =  +1.32 V
  Gap Vgk:   Vg − Vk  =  −0.10 V − 1.32 V                -->  Vgk =  −1.42 V   (0.10 V MORE negative!)
  Current:   More negative Grid = valve pinches TIGHTER!
             Ip drops DOWN by −0.061 mA:
             0.880 mA − 0.061 mA  =  0.819 mA            -->  Ip  =   0.819 mA
  RP drop:   Less current spends LESS voltage across RP:
             0.000819 A × 100,000 Ω  =  81.9 V used up!
  Plate P:   250.0 V − 81.9 V  =  168.1 V                -->  Vp  = +168.1 V   (UP by +6.0 V!)
```

### Bonus Freeze-Frame: What Changes If You UNPLUG `CK`?
Now repeat **Frame 2 (`Vg = +0.10 V`)**, except pull out `CK` so Cathode `K` is free to bounce on its squishy `1.5 kΩ` resistor!

```text
  Grid G:    Music pushes Grid UP                        -->  Vg  =  +0.100 V
  Current:   Tube tries to open wider, adding +0.032 mA:
             0.880 mA + 0.032 mA  =  0.912 mA            -->  Ip  =   0.912 mA
  Cathode K: UH-OH! That extra 0.032 mA runs through RK (1.5 kΩ)!
             0.000032 A × 1,500 Ω  =  +0.048 V extra lift!
             Vk climbs from +1.320 V up to               -->  Vk  =  +1.368 V  (K chased G UP!)
  Gap Vgk:   Vg − Vk  =  +0.100 V − 1.368 V              -->  Vgk =  −1.268 V
             Compare to silence (−1.320 V): tube ONLY felt a +0.052 V change instead of +0.100 V!
  Plate P:   RP drop = 0.000912 A × 100,000 Ω = 91.2 V
             250.0 V − 91.2 V  =  158.8 V                -->  Vp  = +158.9 V  (ONLY −3.2 V swing!)
```

**Look at that baby-step proof:** Without `CK`, Cathode `K` chased Grid `G` upward by `+0.048 V`, cancelling almost half of your `+0.100 V` note before the tube could even amplify it! That is why removing `CK` cuts gain cleanly in half (`~61× → ~32×`) — and because any uneven wobble in the tube automatically fights itself back down, it cuts distortion dramatically at the same time!

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

Here is what happens on a real workbench — and in your speakers — when you swap parts around:

1. **Scenario 1 — The Healthy Sweet Spot (`RK = 1.5 kΩ`, `CK = 22 µF`, `RG = 1 MΩ`):**
   * **What the meter reads:** `Vp = +162.1 V`, `Vk = +1.32 V`, `Ip = 0.88 mA`. Plenty of room to swing both up toward `250 V` and down toward `40 V`.
   * **What you actually hear:** Big, bold, warm, full-bodied audio from deep `20 Hz` bass drums all the way up to shimmering cymbals, with classic `~61×` (`35.5 dB`) tube boost!
2. **Scenario 2 — Beginner Mistake: `RK` Way Too Small (`RK = 100 Ω` instead of `1.5 kΩ`):**
   * **What goes wrong:** The step stool collapses! `Vk` drops to almost `0 V` (`~0.15 V`), so `Vgk` sits barely below zero. Plate current surges up toward `1.6+ mA`, dragging `Vp` way down near `80–90 V`.
   * **What you actually hear:** The very instant you strum a medium chord, Grid `G` slams past `0 V` into ugly harsh clipping — fizzy, choked, squashed sound with almost zero clean headroom!
   * **1-Step Fix:** Put `RK` back in the `1.2 kΩ – 2.7 kΩ` sweet spot so `Vk` sits comfortably between `+1.2 V` and `+1.8 V`.
3. **Scenario 3 — Beginner Mistake: `CK` Way Too Tiny in a HiFi Preamp (`CK = 0.47 µF` instead of `22 µF`):**
   * **What goes wrong:** A tiny `0.47 µF` capacitor only acts as a rigid brace for high notes above `~460 Hz`. For low `60 Hz` bass guitar notes, `CK` looks nearly invisible — so bass gets half the gain (`~32×`) while treble gets full gain (`~61×`)!
   * **What you actually hear:** In a HiFi stereo, vocals and cymbals sound bright and forward while the bass player sounds thin and hollow. *(Funny plot twist: in a rock Marshall lead channel, builders pick `0.68 µF` **on purpose** to keep distorted bass tight instead of flabby!)*
   * **1-Step Fix:** For full, deep HiFi bass, increase `CK` to `22 µF – 47 µF` (rated for at least `10 V – 25 V` DC — since only `+1.32 V` sits across it!).
4. **Scenario 4 — Classic Bench Mistake: Forgetting `RG` (or Wiring Electrolytic `CK` Backwards!):**
   * **What goes wrong:** Forget `RG` (`1 MΩ`), and stray electrons collect on the floating Grid until it builds up a huge negative static charge and shuts the tube completely **silent** (and SPICE refuses to solve with a "singular matrix" error!). Or install a polarized electrolytic `CK` backwards (`+` to ground, `−` to cathode), and it leaks DC current like a short resistor, collapsing your `+1.32 V` bias!
   * **What you actually hear:** Either dead silence / crackling cutouts (missing `RG`), or weak, raspy distortion and a warm/bulging capacitor (backwards `CK`).
   * **1-Step Fix:** Always connect `RG` (`470 kΩ – 1 MΩ`) from Grid to Ground, and ALWAYS point `CK`'s **`+` stripe/lead toward Cathode `K`** (since `K` is `+1.32 V` higher than Ground `0 V`)!

---

## 4. Guided Exercises in Interactive Lab 1

Open [tube-self-bias-lab.html](../../interactive/tube-self-bias-lab.html) and try
these four quick experiments:

1. **Watch automatic self-bias:** Click **Story 1**, then slowly drag `RK` from
   `0.47 kΩ` up to `4.7 kΩ`. Watch `Vk` climb and `Ip` drop — notice you never
   touched any grid battery!
2. **See local negative feedback:** Click **Story 2** (`CK` removed). Look at
   the orange Cathode `Vk` wave at the bottom — it wiggles right along with the
   input, cutting gain from `~61×` to `~32×` and slashing `H2`!
3. **Sculpt a guitar bass shelf:** Click **Story 3** (`CK = 1 µF`). Look at the
   Bode plot: full `35.5 dB` gain above `500 Hz`, gently shelving down to
   `30 dB` below `100 Hz`.
4. **Build a HiFi full-range stage:** Click **Story 4** (`CK = 47 µF`). Notice
   the bass corner drops below `5 Hz`, keeping gain ruler-flat down to `20 Hz`.

---

## 5. Run It Yourself in C# or SPICE

### C# Quickstart (`Program.cs`)

Verify automatic self-bias on an `ECC83` with zero negative grid supply:

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
var circuit = new Circuit(
    new VoltageSource("VB", "b", "0", 250.0),
    new Resistor("RP", "b", "p", 100_000.0),
    new Resistor("RG", "g", "0", 1_000_000.0), // Grid tied to 0 V!
    new Resistor("RK", "k", "0", 1_500.0));    // Step stool lifts K!
analog.AddEcc83(circuit, "X1", "p", "g", "k");

var op = new OP("op");
var vp = new RealVoltageExport(op, "p");
var vk = new RealVoltageExport(op, "k");
var ib = new RealPropertyExport(op, "VB", "i");

foreach (int _ in op.Run(circuit))
    Console.WriteLine($"Vp = {vp.Value:F1} V,  Vk = +{vk.Value:F2} V (Vgk = -{vk.Value:F2} V),  Ip = {-ib.Value * 1000:F2} mA");
```

**Expected output:**
```text
Vp = 162.1 V,  Vk = +1.32 V (Vgk = -1.32 V),  Ip = 0.88 mA
```

#### Quick Plain-English C# Decoder
* `var analog = AnalogSubcircuitLibrary.LoadBuiltIn();` — Opens SpiceSharpParser's parts drawer containing real vacuum tubes (`ECC83`, `EL84`, `EL34`, etc.).
* `new VoltageSource("VB", "b", "0", 250.0)` — Connects a `+250 V` power supply between wire `"b"` (our roof tank) and `"0"` (floor/ground).
* `new Resistor("RP", "b", "p", 100_000.0)` — Drops a `100 kΩ` plate resistor between power `"b"` and Plate `"p"`.
* `new Resistor("RG", "g", "0", 1_000_000.0)` — Gently anchors Grid `"g"` to floor `"0"` with `1 MΩ` (no battery needed!).
* `new Resistor("RK", "k", "0", 1_500.0)` — Slides our `1.5 kΩ` step stool between Cathode `"k"` and floor `"0"`.
* `analog.AddEcc83(circuit, "X1", "p", "g", "k");` — Plugs in tube `X1` (`ECC83`) with pins in standard order: **Plate (`p`), Grid (`g`), Cathode (`k`)**.
* `new OP("op")` — Runs a **DC Operating Point** check (Frame 1: total silence!) and prints the resting voltages and current (note `-ib.Value` flips the sign because SPICE measures current *entering* a voltage source's `+` terminal, so current *leaving* `VB` into the circuit is negative!).

### Quick SPICE `.AC` Sweep (Compare `CK = 22 µF` vs. `CK = 1 µF`)

```spice
ECC83 cathode bypass cap comparison
.INCLUDE "standard-analog.lib"
.PARAM ckval=22u
VB b 0 250
RP b p 100k
VIN g 0 DC 0 AC 1
RK k 0 1.5k
CK k 0 {ckval}
X1 p g k ECC83
.STEP PARAM ckval LIST 1u 22u
.AC DEC 15 10 20k
.SAVE VM(p)
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

Every line of a SPICE netlist follows the exact same friendly recipe: **`PartName  Wire1  Wire2  Value`**. Here is every single line of the netlist above translated into plain English:

```text
Line 1:  ECC83 cathode bypass cap comparison
         -> Just the title at the top of the file! SPICE always treats Line 1 as a title.

Line 2:  .INCLUDE "standard-analog.lib"
         -> "Hey SPICE, open the library file so you know how an ECC83 tube behaves!"

Line 3:  .PARAM ckval=22u
         -> Creates a changeable nickname called "ckval" and sets its starting value to 22 µF.

Line 4:  VB b 0 250
         -> Voltage source "VB" connects +250 V from wire "b" (B+ supply) down to wire "0" (Ground).

Line 5:  RP b p 100k
         -> Plate resistor "RP" (100,000 Ω) sits between wire "b" (+250 V) and wire "p" (Plate).

Line 6:  VIN g 0 DC 0 AC 1
         -> Our test music generator between Grid "g" and Ground "0":
            "DC 0" holds the resting average at 0 V (just like RG does!),
            while "AC 1" wiggles a 1 V test tone so output VM(p) directly equals the voltage gain!

Line 7:  RK k 0 1.5k
         -> Our step-stool cathode resistor "RK" (1,500 Ω) between Cathode "k" and Ground "0".

Line 8:  CK k 0 {ckval}
         -> Our bypass capacitor "CK" wired in parallel with RK (also between "k" and "0"),
            using curly braces {ckval} so SPICE can swap its size automatically!

Line 9:  X1 p g k ECC83
         -> Plugs in subcircuit "X1" (an ECC83 triode) wired to Plate "p", Grid "g", Cathode "k".

Line 10: .STEP PARAM ckval LIST 1u 22u
         -> Tells SPICE: "Run the entire test TWICE — first with CK = 1 µF, then with CK = 22 µF!"

Line 11: .AC DEC 15 10 20k
         -> Sweeps a musical test tone smoothly from 10 Hz (sub-bass) up to 20,000 Hz (treble),
            checking 15 evenly spaced frequency points per decade (10× jump in pitch).

Line 12: .SAVE VM(p)
         -> Tells SPICE to record the AC Voltage Magnitude ("VM") at Plate wire "p".
            Since AC input = 1 V, VM(p) = 61 means 61× gain!

Line 13: .END
         -> Tells SPICE: "That's the whole circuit — start simulating!"
```

</details>

---

## 6. Quick Junior FAQ

- **Why is there a `1 MΩ` resistor (`RG`) from Grid `G` to ground?**
  Without `RG`, Grid `G` would float with no DC reference to `0 V` (remember
  normal negative grids draw zero current!). `RG` gently pins DC at `0 V`
  without loading down your guitar or audio source.
- **Does `CK` change the DC resting point (`Vp`, `Vk`, `Ip`)?**
  **No!** Capacitors block DC completely, so `CK` is invisible at DC and only
  changes AC gain and bass response.
- **Where is this used in `SpiceSharpParser`'s real circuits?**
  Both [ecc83-12bh7a.cir](../../../../circuits/vacuum-tubes/ecc83-12bh7a.cir)
  (unbypassed `1.5 kΩ` for clean HiFi feedback) and
  [ecc83-el84-single-ended.cir](../../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir)
  (self-biased `ECC83` and `EL84`) use this exact technique!

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — if Cathode `K` is at `+1.32 V` and Grid `G` is at `0 V`, isn't the Grid POSITIVE or ZERO? How can `Vgk` be negative?!"**
   Totally normal to pause on this! Think about standing on the ground floor (`0` feet) while your tall friend stands on a `1.32`-foot porch (`+1.32` feet). From your friend's eyes, **you are `1.32` feet BELOW them (`−1.32`)!** In electronics, `Vgk` literally means *"Grid minus Cathode"* = `0.00 − 1.32 = −1.32 V`. Zero is STILL more negative than `+1.32`!
2. **"Why doesn't all the DC current just take a shortcut through `CK` and ruin my `+1.32 V` step stool?"**
   Inside a capacitor are two metal plates separated by an insulating gap (plastic or oxide) — steady DC electricity literally **cannot jump across that gap**! So DC has no choice: 100% of resting DC current flows through `RK` and builds your `+1.32 V` step stool. Only fast back-and-forth AC wiggles can push and pull electrical charge across the gap!
3. **"Does `RK` waste power or make my `250 V` supply smaller?"**
   Barely! Subtracting `1.32 V` from a `250 V` power supply leaves `248.68 V` — less than half of `1%` lost! And the heat dissipated in `RK` is tiny: `1.32 V × 0.00088 A = 0.00116 W` (barely one thousandth of a watt — a standard quarter-watt resistor stays ice cold!).
4. **"How can ONE resistor (`RK`) automatically stabilize a worn-out or extra-hot replacement tube?"**
   Suppose you plug in a "hot" new `ECC83` that tries to draw `1.1 mA` instead of `0.88 mA`. Immediately, `1.1 mA × 1.5 kΩ = +1.65 V` lifts the Cathode higher! That makes `Vgk = −1.65 V` (more negative), which pinches the valve back down until it settles safely around `~0.95 mA`. It's a built-in automatic thermostat!
5. **"Wait — if removing `CK` makes the sound cleaner (`50–73%` less `H2` distortion!), why doesn't EVERY tube stage leave `CK` off?"**
   Because gain isn't free! If you want a screaming guitar overdrive amp — or if you only have two tubes to bring a quiet turntable or microphone up to full loudness — you NEED that extra `~2×` (`+6 dB`) of gain that `CK` unlocks. HiFi designers with spare gain leave `CK` off; guitar designers use `CK` (or small `0.68 µF` `CK`) to shape gain AND tone!
6. **"Why did the SPICE netlist NOT have an `RG` resistor, even though the C# code and schematic did?"**
   Eagle eyes! In the SPICE `.AC` sweep, line 6 (`VIN g 0 DC 0 AC 1`) connects an ideal voltage source directly between Grid `g` and Ground `0` — which ALREADY pins Grid `g` rigidly at `0 V` DC! In real life (and in our C# DC test where no `VIN` source was connected), your guitar or previous coupling capacitor doesn't provide a DC path to ground, so `RG` (`1 MΩ`) is mandatory.

---

## 30-Second Sanity Check (Predict Before Peeking!)

Test your intuition on three quick kitchen-table puzzles — guess first, then check!

1. **Puzzle 1:** You measure a self-biased `ECC83` stage with a multimeter and see `Vg = 0.00 V` and `Vk = +1.80 V` across `RK = 2.0 kΩ`. What is `Vgk`, and what is the resting plate current `Ip`?
   * **Answer:** `Vgk = 0.00 − 1.80 = −1.80 V`! And by Ohm's law, `Ip = Vk ÷ RK = 1.80 V ÷ 2,000 Ω = 0.0009 A = 0.90 mA`! (You just measured tube current WITHOUT cutting a single wire!)
2. **Puzzle 2:** You clip a brand-new `22 µF` capacitor across `RK = 1.5 kΩ` while your multimeter is still measuring DC voltage on Plate `P` (`+162.1 V`). Does the DC voltmeter reading jump up, drop down, or stay dead still?
   * **Answer:** **Stays dead still at `+162.1 V`!** Capacitors block steady DC completely, so `CK` never changes resting DC voltages — only the AC music volume jumps up (`~32× → ~61×`)!
3. **Puzzle 3:** Your friend builds a guitar preamp and complains: *"My low E string sounds super muddy and flabby when I turn up the gain, even though my `CK` is a giant `47 µF`!"* What 25-cent swap fixes it in 10 seconds?
   * **Answer:** Swap `CK` from `47 µF` down to **`0.68 µF` or `1 µF`** (like a classic Marshall)! That cuts bass gain by half below `~200–300 Hz` while keeping screaming full treble/mid gain — instantly tightening the low E string!
