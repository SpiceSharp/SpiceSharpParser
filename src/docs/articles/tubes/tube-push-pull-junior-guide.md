# Lab 2 Guide: How Push-Pull Amps & Class A / AB / B Work

[Open Interactive Lab 2](../../interactive/tube-push-pull-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 1 Guide](tube-self-bias-junior-guide.md) · [Lab 3 Guide: Output Transformer →](tube-transformer-junior-guide.md)

**A single power tube (`EL84` or `EL34`) in Class A usually produces `4–10 W`
of audio power. Yet pair just TWO of those same `EL34` tubes in a push-pull
stage and you suddenly get `35–50 W` — with almost ZERO 2nd-harmonic (`H2`)
distortion!**

How does doubling the tube count give you **4× the power** and erase `H2`
distortion? This guide explains push-pull amplifiers, Class A/AB/B bias, and
even-harmonic cancellation in plain English.

> **Play while you read!** Open the offline
> [Lab 2 Interactive Animation](../../interactive/tube-push-pull-lab.html) to watch
> two `EL34` tubes take turns driving a speaker, drag bias into cold Class B to
> see a **crossover notch**, and test mismatched tubes live.

---

## If You're Still Confused, Start With These Six Sentences

1. **Push-pull means two output tubes work as a team, 180° out of phase.** When
   Tube A's grid goes positive and its plate current rises, Tube B's grid goes
   negative and its current falls.
2. **The output transformer combines the two currents.** Its primary has a
   center tap fed by `B+`; the two tube plates connect to opposite ends. The
   AC magnetic fields add in the secondary while the equal DC bias currents
   cancel in the core.
3. **This cancellation removes even harmonics.** If both halves clip or curve
   identically, the mirrored distortion subtracts at the output: `H2` and `H4`
   drop toward zero, while odd harmonics remain. That is why a balanced
   push-pull stage sounds cleaner and delivers more power than a single-ended
   stage of the same tubes.
4. **Biasing decides how smooth the handoff is.** Class A keeps both tubes
   conducting all the time; Class AB1 biases them slightly into conduction so
   they overlap around the crossing; cold Class B lets each tube shut off and
   can create a crossover notch.
5. **The phase splitter and output transformer must be balanced.** Unequal
   drive, mismatched tubes, or unequal plate loads leave some even harmonics
   and DC flux behind, reducing the cancellation benefit.
6. **Push-pull does not double voltage gain by magic.** It increases available
   output power and lowers even-order distortion; it still needs correct load
   impedance, bias, and feedback design.

### What This Lab Is NOT

- **Not just two tubes wired in parallel.** Parallel tubes move in the same
  direction; push-pull tubes move in opposite directions so their even
  harmonics and DC flux cancel.
- **Not automatically "zero distortion."** Odd harmonics (`H3`, `H5`) do not
  cancel, and imperfect balance or bias leaves residual even harmonics.
- **Not only a guitar-rock trick.** Push-pull is used in HiFi tube amps, PA
  amps, and transformer-coupled transistor stages too.
- **Not "Class B is always bad."** Class B is efficient; with ideal bias it
  works, but real tubes have a turn-on region that causes crossover distortion
  unless biased into Class AB.
- **Not a replacement for a phase splitter.** The two grids need opposite-phase
  signals; a single input cannot drive both grids directly without one.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Before we look at a single tube curve or equation, picture **two people using an old-fashioned two-man crosscut saw** to cut through a thick oak log.

First, imagine **just ONE person** trying to saw that log alone (**a Single-Ended Class A amp**):
* You have to push the saw forward AND pull it back all by yourself, non-stop.
* Even during quiet passages, your muscles stay tensed at full strength right in the middle of the stroke so you're ready to push or pull at any instant.
* You get super tired and hot very fast, and you can only cut small logs (`4–10 W` of audio power).

Now bring in a **second matched partner** on the opposite side of the log (**a Push-Pull Class AB amp**):
* Your partner gets the **exact opposite instructions**: whenever the music says *"PUSH!"* to you, it whispers *"REST!"* to your partner.
* Half a heartbeat later, when the music says *"PULL!"*, your partner pulls with all their might while YOU take a tiny breather!
* Because each person gets to rest for nearly half of every single musical wave, **both of you can pull MUCH harder without overheating!** That is why two `EL34` tubes working as a Push-Pull team don't just double the power (`2×`) — they **quadruple** it (`4×`, jumping from `~10 W` up to `35–50 W`!)

Even better, there are **two secret superpowers** built into this two-person team:
1. **Steady Pull Cancels Out (Lighter Transformer!):** While waiting in silence before the song starts, both partners lean back gently with equal `30 mA` tension. Because they pull in *opposite* directions on the center-tapped transformer, the transformer doesn't feel any steady sideways pull at all — so its iron core never gets magnetized sideways and can be **half the size and weight**!
2. **Matching Mistakes Erase Each Other (`0.00% H2`!):** Suppose both partners have the exact same quirky habit of pulling slightly harder at the top of a stroke than at the bottom (that asymmetry is **2nd-harmonic `H2` distortion**). Because they stand face-to-face on opposite ends of the saw, your quirky extra tug pushes *against* your partner's identical quirky tug — and the two flaws **cancel out to dead `0.00%`!**

The ONLY tricky part of a two-person team is **the handoff in the middle**:
* If both partners drop the saw completely while resting (**Cold Class B**), there is a clumsy split-second clunk every time the saw changes direction — that ugly clunk is a **crossover notch**, and it sounds buzzy and harsh!
* If both partners keep a light, gentle `30 mA` grip on the handle even while resting (**Class AB1**), the handoff is silk-smooth, zero clunk, cool at idle, and thunderous at full volume!

That single story explains 100% of Push-Pull amplifiers. Let's decode every symbol you'll see below!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Keep this quick reference handy — zero jargon assumed:

| Symbol or Term | Plain-English Translation | Everyday Analogy |
| --- | --- | --- |
| **Push-Pull** | Two matched power tubes taking turns: Tube A pushes the top half of every sound wave, Tube B pulls the bottom half. | Two lumberjacks sharing opposite ends of a two-man saw. |
| **Single-Ended (SE)** | One lone power tube carrying both halves of the sound wave by itself (always Class A). | One person pushing and pulling a hand saw solo. |
| **`EL34` / `EL84` / `6L6` / `6V6`** | Popular power pentode/beam vacuum tubes built to drive heavy loudspeakers. | Heavy-duty workhorse muscles at the end of the amp. |
| **`Va` (or `VP`)** | Plate (Anode) DC power voltage (`+360 V` here) feeding the main power current through the tube. | High-pressure water main supplying energy to the muscles. |
| **`Vg2` (or `VS`)** | Screen Grid DC voltage (`+260 V` here) — an extra internal accelerator grid inside a pentode that boosts power. | A turbocharger helping pull electrons rapidly toward the Plate. |
| **`Vg1` (or `VG`)** | Control Grid DC bias voltage (`−14 V`, `−22 V`, or `−38 V`) that decides how "awake" the tube sits at silence! | Setting the idle speed screw on a car engine. |
| **`IA`, `IB`** | Plate currents flowing through Tube A and Tube B, measured in milliamps (`mA`). | How hard Partner A and Partner B are pulling on the saw right now. |
| **Center-Tapped Output Transformer** | Special transformer whose primary coil has a middle wire (`B+` tap) feeding BOTH Tube A (top) and Tube B (bottom) in opposite directions. | A balanced seesaw pivot that subtracts Partner B's pull from Partner A's pull (`IA − IB`). |
| **Phase Splitter** | The stage right before the power tubes that splits 1 music wire into two exact mirror-image signals (`+Vin` and `−Vin`). | A team coach yelling *"Push!"* to A and *"Pull!"* to B simultaneously. |
| **Class A / AB1 / B** | How much of each musical wave a tube stays turned ON: **A** = 100% ON; **AB1** = slightly >50% ON (smooth overlap!); **B** = exactly 50% ON (dead zone!). | Both hands gripping tightly (A), light overlap handoff (AB1), or dropping the baton mid-air (B). |
| **Crossover Notch** | A flat, jagged step right where the sound wave crosses `0 V`, caused when Tube A turns OFF before Tube B wakes up. | A sticky dead spot right in the center of a car's steering wheel. |
| **`H2`, `H4` (Even Harmonics)** | Extra distortion tones at `2×`, `4×` the original note frequency (warm octaves). Matched push-pull erases them to `0.00%`! | Adding warm octave-up notes that mirror-image tubes cancel out. |
| **`H3`, `H5` (Odd Harmonics)** | Extra distortion tones at `3×`, `5×` the original frequency (punchy rock roar). Push-pull keeps these! | Edgy, focused crunch that shines through a rock band mix. |
| **`KG1`** | A SPICE tube parameter that sets how much current a specific tube draws (real glass tubes vary slightly from the factory!). | One teammate being 20% stronger or weaker than the other. |
| **Matched Pair** | Two power tubes tested at the factory to draw nearly identical currents so `H2` and hum cancel cleanly. | Two teammates of the same height and strength on a seesaw. |
| **Efficiency (%)** | How much wall-outlet power turns into real speaker music vs. wasted room heat (`25%` = space heater; `60%` = cool & loud!). | Miles per gallon for your amplifier. |

</details>

---

## Visual Summary: How to Read the Push-Pull Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Push-pull schematic](../../figures/tube-lab-push-pull-diagram.svg) | Two `EL34` tubes driven out of phase into a center-tapped output transformer | Follow each tube's plate current into opposite ends of the primary. The center tap receives `B+`; the secondary sends the combined AC difference to the speaker. |
| [Class and harmonic plot](../../figures/tube-lab-push-pull-plot.svg) | Left: smooth Class AB1 versus cold Class B crossover notch. Right: single-tube versus matched push-pull `H2/H4` bars | Left: look for a flat/dead spot around the zero crossing in Class B. Right: matched push-pull bars shrink even harmonics toward zero; odd harmonics are what remain. |
| [Waveform proof diagram](../../figures/tube-lab-push-pull-waveforms-diagram.svg) | Three aligned panels: Tube A, Tube B, and their difference at the transformer | Tube A and Tube B are mirror images. The transformer subtracts them; the shared even-harmonic bump cancels, leaving the odd-harmonic residual. |

**How to read the harmonic bars:** the vertical axis is distortion percentage
relative to the fundamental. In single-ended operation, the tube's asymmetric
curve produces clear `H2`; in a balanced push-pull pair, the two `H2`
components are opposite in phase and cancel. If the pair is unbalanced, a
small `H2` bar comes back — that makes `H2` a useful balance check in SPICE and
on a real amp.

---

## 1. The Playground-Swing Analogy

Imagine pushing a heavy friend on a playground swing:
- **Single-Ended (1 tube, Class A):** One person has to stand on one side and
  keep pushing hard the whole time — running hot even when the music is quiet!
- **Push-Pull (2 tubes, Class AB):** Two matched friends stand on **opposite
  sides**. Tube A pushes the positive half of the wave while Tube B rests; then
  Tube B pulls the negative half while Tube A rests!

In electronics, a **phase splitter** creates two exact mirror-image copies of
your music (`+Vin` for Tube A, `−Vin` for Tube B). Both plates feed opposite
ends of a **center-tapped output transformer**, which subtracts their currents
(`IA − IB`) into the speaker.

**Bonus benefit:** Because equal resting DC currents (`IA` and `IB`) flow in
*opposite* directions from the transformer's center tap, their steady DC
magnetic fields **cancel out** — so push-pull output transformers can be much
smaller and cheaper than single-ended ones!

![Lab 2 schematic showing twin EL34 tubes driven out of phase into a center-tapped output transformer that cancels DC flux and H2 distortion.](../../figures/tube-lab-push-pull-diagram.svg)

---

## 2. Class A vs. Class AB1 vs. Cold Class B

In a push-pull amp, turning **one single knob** — the resting negative grid
bias `Vg1` — chooses which "Class" the amp runs in:

| Class | `EL34` bias (`Vg1`) | Idle current per tube | What each tube does | Pros & Cons |
| --- | ---: | ---: | --- | --- |
| **Class A** | `−14 V` | `~110 mA` | Both tubes stay ON 100% of every cycle. | Ultra-smooth, zero crossover notch; runs very hot, lowest efficiency (~25–35%). |
| **Class AB1** *(sweet spot!)* | `−22 V` | `~30 mA` | Both idle gently ON, then take turns shutting off during loud peaks. | **Best of both worlds:** smooth handoff, big power (`35–50 W`), ~50–60% efficiency! |
| **Cold Class B** | `−38 V` | `~0 mA` | Both tubes sit completely OFF at rest. | Cool idle, high efficiency — **but leaves a jagged "crossover notch"** right at 0 V! |

![Lab 2 push-pull plot contrasting smooth Class AB1 against a cold Class B crossover notch on the left, and showing single-tube versus matched push-pull H2/H4 cancellation to 0.00% on the right.](../../figures/tube-lab-push-pull-plot.svg)

Look at the left panel above: in **cold Class B (`−38 V`)**, right as the
signal crosses `0`, Tube A has already turned OFF and Tube B hasn't woken up
yet — creating a brief flat dead zone (**crossover notch**) that sounds buzzy
and harsh. Raising idle current just a little into **Class AB1 (`−22 V`)**
overlaps the handoff so both tubes glide seamlessly across zero!

---

![Three aligned waveform panels visually proving how subtracting Tube A and Tube B currents in a push-pull output transformer erases even-harmonic H2 distortion to 0.00%.](../../figures/tube-lab-push-pull-waveforms-diagram.svg)

## 3. Why Does Push-Pull Erase `H2` to `0.00%`? (2-Line Proof!)

You don't need Fourier calculus to see why even harmonics (`H2`, `H4`) vanish
in push-pull! Suppose each tube adds a tiny squared distortion term (`+ 0.1 × x²`,
which creates 2nd-harmonic `H2`):

- **Tube A** gets `+x` → outputs `(+x) + 0.1 × (+x)² = +x + 0.1·x²`
- **Tube B** gets `−x` → outputs `(−x) + 0.1 × (−x)² = −x + 0.1·x²` *(notice `(−x)²` is STILL positive!)*

Now let the output transformer subtract **Tube A minus Tube B**:

```text
Output = (+x + 0.1·x²) − (−x + 0.1·x²)  =  2x + 0   ← the x² (H2) term vanished completely!
```

What about odd harmonics like `x³` (`H3`)? Because `(−x)³ = −x³`, subtracting
adds them up (`+x³ − (−x³) = 2·x³`)! That is why **matched push-pull amps erase
even harmonics (`H2`, `H4`) completely while leaving odd harmonics (`H3`, `H5`)
unchanged** — and why buying a **"matched pair"** matters: if Tube B has a
different `KG1`, the `0.1·x²` terms are no longer equal and `H2` leaks back!

### Plug In Real Numbers to See That `0.00%` Magic With Zero Algebra Fear!
Don't like letters like `x`? Plug in **`+10`** for Tube A and **`−10`** for Tube B, and pretend each tube adds a `0.01 × (input)²` lump of `H2` distortion:

```text
  Tube A gets +10:
    Clean part:       +10.0
    Distortion lump:  +0.01 × (+10 × +10) = +1.0
    Tube A output:    +10.0 + 1.0         = +11.0   <-- 10% lopsided!

  Tube B gets −10:
    Clean part:       −10.0
    Distortion lump:  +0.01 × (−10 × −10) = +1.0    <-- Negative × Negative is STILL POSITIVE!
    Tube B output:    −10.0 + 1.0         =  −9.0   <-- Also shifted UP by +1.0!

  Output Transformer subtracts (Tube A MINUS Tube B):
    (+11.0) − (−9.0)  =  +11.0 + 9.0  =  +20.0!

  Check against pure undistorted 2 × 10 = +20.0:
    Error = 20.0 − 20.0 = 0.00!   Both "+1.0" lumps cancelled out completely!
```

Now see what happens with a **mismatched Tube B** whose distortion lump is `+1.3` instead of `+1.0`:
`(+11.0) − (−10.0 + 1.3) = +11.0 − (−8.7) = +19.7` → that missing `0.3` is `H2` distortion leaking straight back into your speaker!

---

## Slow-Motion Freeze-Frame: Follow ONE Musical Note Pin-by-Pin!

Let's freeze time inside our **Class AB1 `EL34` Push-Pull pair** (`Va = 360 V`, `Vg2 = 260 V`, idle grid bias **`Vg1 = −22.0 V`**) as the phase splitter feeds a loud **`±16.0 V`** musical wave (`+16 V` to Tube A, `−16 V` to Tube B):

### Frame 1: Total Silence (Idle / Resting DC State)
No music is playing (`Vin = 0.0 V`). Both grids sit peacefully at **`−22.0 V`**:

```text
  Tube A Grid:  −22.0 V + 0.0 V = −22.0 V  -->  IA = 29.79 mA  (~30 mA flowing UP-half coil)
  Tube B Grid:  −22.0 V − 0.0 V = −22.0 V  -->  IB = 29.79 mA  (~30 mA flowing DOWN-half coil)
  Net Speaker:  IA − IB = 29.79 mA − 29.79 mA = 0.00 mA  -->  Dead silent speaker!
  Idle Heat:    360 V × 0.02979 A = 10.7 W per tube  (cool & safe! EL34 limit is 25 W!)
  DC Magnetism: +30 mA UP cancels −30 mA DOWN  -->  ZERO net DC magnetism in iron core!
```

*(Compare that to **Class A at `Vg1 = −14.0 V`**: `360 V × 0.1095 A = 39.4 W` of idle heat per tube just sitting in silence — nearly `4×` hotter!)*

### Frame 2: Positive Wave Peak (`+16.0 V` to Tube A, `−16.0 V` to Tube B)
Your guitar or cello hits a big positive crest!

```text
  Tube A Grid:  −22.0 V + 16.0 V =  −6.0 V  (still negative! Zero grid current = pure Class AB1!)
                Tube A opens wide!         -->  IA surges up to ~220 mA!
  Tube B Grid:  −22.0 V − 16.0 V = −38.0 V  (right at EL34 cutoff from our table!)
                Tube B shuts gently OFF!   -->  IB drops smoothly to 0.01 mA (~0 mA)!
  Net Speaker:  IA − IB = 220 mA − 0 mA    -->  +220 mA BIG POSITIVE PUSH into speaker!
```

Notice how Tube B is **completely resting (`0 mA`)** during the peak while Tube A delivers the entire `+220 mA` thunderbolt!

### Frame 3: Negative Wave Valley (`−16.0 V` to Tube A, `+16.0 V` to Tube B)
Half a cycle later, the roles swap like clockwork:

```text
  Tube A Grid:  −22.0 V − 16.0 V = −38.0 V  -->  IA shuts smoothly OFF (~0 mA — Tube A rests!)
  Tube B Grid:  −22.0 V + 16.0 V =  −6.0 V  -->  IB surges up to ~220 mA! (Tube B carries the load!)
  Net Speaker:  IA − IB = 0 mA − 220 mA    -->  −220 mA BIG NEGATIVE PULL into speaker!
```

### Bonus Freeze-Frame: Why Cold Class B (`Vg1 = −38.0 V`) Makes a Harsh Buzz!
Now turn the bias knob too cold (`Vg1 = −38.0 V`, idle `0.01 mA`) and play a **quiet** `±2.0 V` whisper:

```text
  Tube A Grid:  −38.0 V + 2.0 V = −36.0 V  -->  IA barely wakes up (~0.2 mA — practically asleep!)
  Tube B Grid:  −38.0 V − 2.0 V = −40.0 V  -->  IB stays stone cold dead (0.00 mA)
  Net Speaker:  0.2 mA − 0.0 mA ≈ 0 mA!    -->  Flat "dead-zone" shelf right across 0 V!
```

Every single time the sound wave crosses `0 V`, BOTH tubes go momentarily asleep — carving a jagged flat notch into quiet notes that your ears immediately hear as **nasty, raspy, mosquito-like crossover buzz**! Raising bias just enough to wake both tubes up to `~30 mA` (**Class AB1**) keeps BOTH tubes gently overlapping across `0 V` so the notch disappears completely!

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

Here is what really happens inside a tube amp when you tweak bias or swap tubes:

1. **Scenario 1 — The Healthy Sweet Spot (Matched `EL34` Pair, Class AB1 at `Vg1 = −22 V`, `~30 mA` idle):**
   * **What the meter reads:** `IA = 29.8 mA`, `IB = 29.8 mA`, idle plate dissipation `10.7 W` per tube (comfortable warm orange heater glow, plates stay dark gray).
   * **What you actually hear:** Crystal-clear, punchy, deep bass, zero hum, zero crossover buzz even at whisper volume, and effortless `35–50 W` rock roar when cranked!
2. **Scenario 2 — Beginner Mistake: Setting Bias Too Cold (`Vg1 = −38 V`, Cold Class B):**
   * **What goes wrong:** Idle current falls near `0 mA`. Both tubes turn off completely before handing the wave to their partner.
   * **What you actually hear:** Weirdly, loud chords almost hide it — **until you turn the guitar volume DOWN or let a note fade out!** As the note decays, a harsh, fizzy, transistor-radio buzz clings to the tail of every note (classic **crossover distortion**!).
   * **1-Step Fix:** Gently turn the internal bias trimpot warmer (less negative, e.g., toward `−22 V`) until each `EL34` idles around `~30–35 mA` (`~50–70%` of maximum plate wattage).
3. **Scenario 3 — Dangerous Mistake: Setting Bias Way Too Hot (`Vg1 = −10 V` at `360 V` B+):**
   * **What goes wrong:** Idle current shoots past `140+ mA` per tube (`360 V × 0.14 A = 50 W` — **double** an `EL34`'s `25 W` maximum rating!).
   * **What you actually hear (and SEE!):** The sound may briefly seem lush and compressed, then within 60 seconds the gray metal plates inside the glass start **glowing cherry-red ("red-plating"!)**, hum rises, and the tubes permanently cook themselves!
   * **1-Step Fix:** Flip standby OFF immediately! Turn bias MORE negative (`−22 V` to `−26 V`) and verify idle heat (`Va × Ip`) stays safely under `70%` of the tube's rating (`<= 17.5 W` for an `EL34`).
4. **Scenario 4 — Unmatched Replacement Tubes (`Tube B` has `+24%` different `KG1`):**
   * **What goes wrong:** Tube A idles at `30 mA` while Tube B idles at `22 mA` (`8 mA` imbalance!). Their DC magnetic pulls no longer cancel in the transformer, AND their `H2` lumps no longer match.
   * **What you actually hear:** Noticeable `100/120 Hz` power-supply hum bleeding into the speaker during silence, slightly softer bass, and `H2` rising from `0.00%` back up to `1–3%`!
   * **1-Step Fix:** Install a factory-**matched pair** of power tubes (or add a dual bias-balance pot so both idle currents match within `1–2 mA`).

---

> **Worked Real-World Example — Why a `5 W` Tweed Champ Sounds "Sweeter" Than a `40 W` Push-Pull Combo:**
> * A **Single-Ended (`1`-tube) Tweed Champ (`6V6`)** has no second tube to cancel `H2` — so even at living-room volume, its output is drenched in warm octave-up `H2` (**creamy, vocal, intimate warmth**).
> * A **Push-Pull (`2`-tube) Fender Twin or Marshall (`6L6`/`EL34`)** erases `H2` to `0.00%` — staying **glassy, crisp, and punchy** at clean volume, and breaking into **tight, focused `H3`-rich rock roar** when cranked!
> * **Quick Bench Tip:** Hear a harsh, thin buzz when you turn a push-pull amp *down* quiet? Your bias is too cold (`Class B` crossover notch!) — warming bias from `−38 V` up to `−22 V` (`Class AB1`) makes that buzz disappear instantly!

---

## 4. Guided Exercises in Interactive Lab 2

Open [tube-push-pull-lab.html](../../interactive/tube-push-pull-lab.html) and try:

1. **See Class AB1 magic:** Click **Story 1**. Look at the harmonic bars at the
   bottom right: a single `EL34` has huge `H2`, yet the combined push-pull teal
   bar sits dead flat at **`0.00%`**.
2. **Watch Class A stay always ON:** Click **Story 2** (`−14 V`). Notice `IA`
   and `IB` in the top waveform never touch the bottom `0 mA` floor.
3. **Create a Crossover Notch:** Click **Story 3** (`−38 V`). Watch the center
   crossing flatten into a jagged step — then slowly drag **Grid Bias** warmer
   toward `−22 V` until the notch disappears!
4. **Break tube matching:** Click **Story 4** (`+24% KG1` on Tube B). Watch
   the teal `H2` bar pop right back up as soon as the pair stops matching!

---

## 5. Run It Yourself in C# or SPICE

### C# Quickstart (`Program.cs`)

Check idle currents of an `EL34` at Class A (`−14 V`), Class AB1 (`−22 V`),
and Cold Class B (`−38 V`) bias (`Va = 360 V`, `Vg2 = 260 V`):

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

foreach (var (label, vg1) in new[] { ("Class A  ", -14.0), ("Class AB1", -22.0), ("Class B  ", -38.0) })
{
    var c = new Circuit(
        new VoltageSource("VP", "p", "0", 360.0),
        new VoltageSource("VS", "s", "0", 260.0),
        new VoltageSource("VG", "g", "0", vg1));
    analog.AddEl34(c, "X1", "p", "s", "g", "0");

    var op = new OP("op");
    var i = new RealPropertyExport(op, "VP", "i");
    double ma = 0;
    foreach (int _ in op.Run(c)) ma = -i.Value * 1000.0;
    Console.WriteLine($"{label} (Vg1 = {vg1,5:F1} V)  ->  Idle Ip = {ma,6:F2} mA");
}
```

**Expected output:**
```text
Class A   (Vg1 = -14.0 V)  ->  Idle Ip = 109.50 mA
Class AB1 (Vg1 = -22.0 V)  ->  Idle Ip =  29.79 mA
Class B   (Vg1 = -38.0 V)  ->  Idle Ip =   0.01 mA
```

<details>
<summary><strong>Line-by-Line Plain-English C# &amp; SPICE Topology Decoder (click to expand)</strong></summary>

First, here is what every single line of the C# bias test above does:

```text
  var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
    -> Loads SpiceSharpParser's built-in tube catalog (including our real Koren EL34 model!).

  foreach (var (label, vg1) in new[] { ("Class A  ", -14.0), ("Class AB1", -22.0), ("Class B  ", -38.0) })
    -> Runs the exact same circuit 3 times, turning ONLY the negative grid bias knob (Vg1)!

  new VoltageSource("VP", "p", "0", 360.0)
    -> Connects +360 V high-voltage plate supply between Plate "p" and Ground "0".

  new VoltageSource("VS", "s", "0", 260.0)
    -> Connects +260 V screen grid supply between Screen "s" and Ground "0".

  new VoltageSource("VG", "g", "0", vg1)
    -> Sets our negative control grid bias (−14 V, −22 V, or −38 V) on Grid "g".

  analog.AddEl34(c, "X1", "p", "s", "g", "0");
    -> Plugs in an EL34 pentode in standard 4-pin order: Plate (p), Screen (s), Grid (g), Cathode (0).

  var op = new OP("op");  ...  ma = -i.Value * 1000.0;
    -> Measures steady DC resting current leaving VP, flips the SPICE sign (−), and converts Amps -> mA!
```

And when you open a real two-tube Push-Pull SPICE netlist (like the cookbook recipe linked below), here is how the **7 core push-pull lines** read in plain English:

```text
  VB   b   0  360              -> Main +360 V power supply feeding the transformer's CENTER TAP "b"!
  VS   s   0  260              -> +260 V screen supply shared by both EL34 screen grids ("s").
  VGA  ga  0  DC -22 SIN(-22 16 1k)    -> Tube A bias (−22 V) PLUS +16 V musical wave (0° phase!).
  VGB  gb  0  DC -22 SIN(-22 -16 1k)   -> Tube B bias (−22 V) PLUS −16 V mirror wave (180° flipped!).
  XA   pa  s  ga  0  EL34      -> Tube A connected to top coil "pa", screen "s", grid "ga", ground "0".
  XB   pb  s  gb  0  EL34      -> Tube B connected to bottom coil "pb", screen "s", grid "gb", ground "0".
  LPA  b  pa  10   /  LPB  pb  b  10   -> Twin primary halves wired OPPOSITE from center tap "b" so
                                          their magnetic fields ADD for AC music and CANCEL for DC!
```

</details>

### Full Push-Pull Amplifier in This Repo
Want to simulate a complete working `EL34` push-pull HiFi amp with phase
splitter, negative feedback, `.FOUR` distortion tests, and schematics? Check
out the [Push-Pull EL34 HiFi Amplifier Cookbook Recipe](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md)!

---

## 6. Quick Junior FAQ

- **What does the `"1"` in `"Class AB1"` mean?**
  The `"1"` means the control grids stay negative (`Vg1 <= 0`, zero grid
  current). `"Class AB2"` pushes grids positive (`Vg1 > 0`), which requires a
  beefy low-impedance driver to supply grid current.
- **Why do some audiophiles still prefer Single-Ended Class A (`300B`) if Push-Pull has lower `H2`?**
  Taste! Single-ended triodes keep gentle octave-up `H2` warmth and avoid
  phase splitters altogether, while push-pull amps prioritize higher power,
  tighter bass, and lower overall distortion.
- **Can I simulate mismatched tubes easily in `SpiceSharpParser`?**
  Yes! Just add `KG1={KG1*1.2}` on one instance (`XB pb s gb 0 EL34 KG1={KG1*1.2}`)
  and run `.FOUR 1k` to watch `H2` rise.

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — how can TWO `10 W` tubes suddenly make `40 W` (`4×`) instead of just `20 W` (`2×`)?!"**
   Because in Single-Ended Class A, ONE tube has to run hot 100% of the time and wastes `70–75%` of its electrical energy as pure heat! In Push-Pull Class AB1, each tube sleeps during half of every wave, so efficiency doubles (`~25% → ~55%`) AND you have two tubes working together — `2×` the tubes times `2×` the efficiency = **`4×` the speaker power!**
2. **"Why does the transformer SUBTRACT `IA − IB` instead of adding them?"**
   Look closely at the schematic: the `+360 V` power wire connects to the **exact middle** (center tap) of the primary coil! Tube A pulls current **UP** from the center tap through the top half of the coil, while Tube B pulls current **DOWN** from the center tap through the bottom half. Opposite directions through the same iron core automatically means subtraction (`IA − IB`)!
3. **"Does Push-Pull cancel power-supply hum too?"**
   **YES!** That is one of its biggest secret perks! If your `+360 V` power supply has a little `100/120 Hz` ripple hum riding on it, that ripple pushes equally into BOTH halves of the center-tapped transformer in opposite directions — and cancels itself right out before ever reaching the speaker!
4. **"If Class A has zero crossover distortion, why don't all `50 W` amps run in Class A?"**
   Heat and size! To get `50 W` of clean Class A audio at `25%` efficiency, your amp has to burn **`200 W` of nonstop furnace heat** even when you're not playing a single note — requiring huge heavy transformers, cooling fans, and short tube life! Class AB1 gives you almost identical smoothness with a tiny fraction of the heat.
5. **"Wait: if `H2` is `0.00%`, why does a Marshall `EL34` push-pull amp still distort gloriously when cranked?"**
   Because Push-Pull ONLY erases **even** harmonics (`H2`, `H4`, `H6` — lopsided asymmetry). When you crank a push-pull amp hard, BOTH the top half (Tube A) and bottom half (Tube B) flatten out symmetrically — creating tons of **odd** harmonics (`H3`, `H5`, `H7`), which is the exact aggressive, roaring rock crunch you hear on classic albums!
6. **"How do I know if my amp needs 'matched tubes' — do preamp `ECC83` tubes need matching too?"**
   Power tubes (`EL34`, `6L6`, `EL84`, `6V6`) sitting in a Push-Pull output pair benefit the MOST from matching so their big `30–50 mA` idle currents cancel cleanly in the output transformer. Small preamp `ECC83` tubes don't need matching (except optionally balanced triode halves for a HiFi phase inverter in Lab 7!).

---

## 30-Second Sanity Check (Predict Before Peeking!)

Guess first before peeking at each gentle answer!

1. **Puzzle 1:** A Push-Pull `EL34` pair idles at `IA = 30 mA` and `IB = 30 mA` during silence. What is the total steady DC current drawn from the `360 V` power supply (`VB`), and what is the net DC magnetic current (`IA − IB`) magnetizing the output transformer?
   * **Answer:** The power supply feeds BOTH tubes (`30 mA + 30 mA = 60 mA` total leaving `VB`), **yet** the transformer sees `30 mA − 30 mA = 0 mA` net DC magnetism because the two currents flow in opposite halves of the center-tapped coil!
2. **Puzzle 2:** You swap in two brand-new `EL34` tubes and set bias to `Vg1 = −38 V` (`0.01 mA` idle) because *"cooler tubes last longer, right?"* The amp plays loud chords okay, but sounds raspy and buzzy on soft acoustic picking. What happened?
   * **Answer:** You biased it into **Cold Class B** — creating a **crossover notch** dead zone right at `0 V`! Warming bias up to `Vg1 = −22 V` (`~30 mA`, **Class AB1**) smoothly overlaps both tubes across zero and eliminates the buzz instantly!
3. **Puzzle 3:** Tube A creates `4%` `H2` distortion and `2%` `H3` distortion on its own. An identically matched Tube B does the exact same thing in Push-Pull. Roughly how much `H2` and `H3` come out of the speaker?
   * **Answer:** **`H2` drops to `0.00%`** (even harmonics cancel!), while **`H3` stays at `~2%`** (odd harmonics reinforce cleanly!).
