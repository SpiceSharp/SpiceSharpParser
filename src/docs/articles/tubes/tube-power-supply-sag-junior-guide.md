# Lab 8 Guide: Power Supply, Rectifier "Sag" & `100/120 Hz` Hum Filtering

[Open Interactive Lab 8](../../interactive/tube-power-supply-sag-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 7 Guide](tube-phase-splitter-junior-guide.md) · [Lab 9 Guide →](tube-volume-bright-cap-junior-guide.md)

**In beginner SPICE netlists, we always cheat on line 1 by writing `VB b 0 350`
— pretending a magical, infinitely stiff `350 V` battery powers our amplifier.**

Real vacuum-tube amplifiers don't run on `350 V` batteries! They plug into an
AC wall outlet (`50 Hz` in Europe / `60 Hz` in North America), step that voltage
up through a power transformer, convert AC to pulsing DC with a **Rectifier**,
and smooth those pulses with big **Filter Capacitors** (`CRC` or `CLC` filter).
And surprisingly, **how you build that power supply changes the sound and feel
of the entire amp!**

> **Play while you read!** Open the offline
> [Lab 8 Interactive Animation](../../interactive/tube-power-supply-sag-lab.html)
> to swap Silicon vs. `5AR4` vs. `5U4GB` rectifiers, click **Strum Loud Chord!**
> to watch `B+` physically sag, and shrink `C1` to hear why old dried-out caps
> cause loud `100/120 Hz` hum!

---

## If You're Still Confused, Start With These Six Sentences

1. **A power supply turns wall AC into steady DC `B+` for the tubes.** A
   rectifier conducts on alternating peaks, charging a reservoir capacitor;
   the load drains that capacitor between peaks.
2. **The reservoir does not stay perfectly full.** Because it recharges twice
   per mains cycle, the raw `B+` has ripple at `100 Hz` (on `50 Hz` mains) or
   `120 Hz` (on `60 Hz` mains), not `50/60 Hz`.
3. **Ripple gets smaller as it moves toward the preamp.** A choke or resistor
   plus another capacitor forms a low-pass filter; `B+1` (power stage) can
   tolerate more ripple than `B+2/B+3` (sensitive preamp stages).
4. **Sag is the slow drop in `B+` when the amp draws more current.** The
   transformer winding resistance, rectifier voltage drop, and filter
   resistance form an effective series resistance; a loud chord increases
   current and pulls `B+` down.
5. **Tube rectifiers sag more than silicon diodes.** A `5U4GB` or `5AR4` has a
   larger forward voltage drop and dynamic resistance than a `1N4007`; that
   creates the guitar amp's compressed, touch-sensitive "sag."
6. **Power-supply design is a tradeoff.** Bigger capacitors reduce ripple but
   increase inrush current and rectifier stress; a choke filters well but adds
   weight and cost; transformer `VA` must cover all windings and surge currents.

### What This Lab Is NOT

- **Not an ideal battery.** Real `B+` has ripple, finite output impedance, and
  a sag response that changes with signal level.
- **Not "hum is always at 50 or 60 Hz."** Full-wave rectified ripple is at twice
  the mains frequency (`100/120 Hz`); bad grounding can add `50/60 Hz` too.
- **Not "one giant capacitor fixes everything."** Decoupling between stages
  prevents high-current output stages from injecting ripple back into sensitive
  preamp stages.
- **Not "sag is only from a tube rectifier."** Winding resistance, filter
  resistance, and load current all contribute; silicon rectifiers reduce but do
  not eliminate sag.
- **Not "all rails can share the same filtering."** Preamp stages often need
  extra RC decoupling because they amplify tiny signals and hum easily.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Before we look at a single formula, pull up a chair at the kitchen table and picture **how an amplifier actually eats electricity**.

Your wall outlet does **not** give you steady, calm power like a flashlight battery. Instead, wall electricity pushes forward, stops, pulls backward, stops, and repeats **60 times every second** in North America (or **50 times every second** in Europe). Vacuum tubes hate electricity that keeps reversing direction — they need a calm, one-way, high-voltage DC reservoir (called **`B+`**) pushing steadily in one direction.

So inside the bottom corner of every real tube amplifier sits a 3-step "electricity kitchen":

1. **The Power Transformer (The Step-Up Elevator):** Takes safe `120 V` or `230 V` wall AC and boosts it up to high-voltage AC (around `280 Vrms` — almost `400 V` at the wave tips!).
2. **The Rectifier (Two One-Way Swinging Doors):** Allows electricity to push **only forward** into the amp, flipping every backward wave upside-down so it becomes a forward push too. Now you have **120 forward gulps per second** (or **100** in Europe) instead of back-and-forth waves.
3. **The Filter Capacitors (Two Water Buckets Connected by a Narrow Pipe):**
   - **Bucket #1 (`C1`, the Reservoir Cap)** catches those 120 noisy gulps per second and smooths them into a big steady tank for the hungry power tubes (`EL34` / `6L6` / `EL84`). Between gulps, the water level dips just a tiny bit, leaving gentle waves on top (**ripple**).
   - **A Narrow Pipe (`R_filt`) + Bucket #2 (`C2`)** siphons calm water off Bucket #1 to feed the super-sensitive preamp tubes (`ECC83`). Even if Bucket #1 is sloshing wildly during a loud rock chord, Bucket #2 stays mirror-calm so your guitar speaker never hums!

Now here is the magical surprise that guitarists have obsessed over for 70 years: **how wide is the hose filling Bucket #1?**

- **Silicon Diodes (`1N4007`) = A Wide Firehose!** When you slam a loud open guitar chord and the power tubes suddenly gulp `260 mA` of electricity, the firehose instantly refills Bucket #1. The voltage barely flinches (`−3 V`). Every pick strike sounds tight, punchy, and razor-sharp — perfect for HiFi and fast metal!
- **A Vintage Tube Rectifier (`5U4GB`) = A Narrower Garden Hose!** When you slam that exact same loud chord, the tubes momentarily drink faster than the garden hose can refill Bucket #1. For a fraction of a second, the water level dips down by **`−31 V`** (that's **"sag"**!). The sharp harsh click of your guitar pick gets softly cushioned like a built-in pillow, and as the chord gets quieter, the bucket fills back up and the note **swells ("blooms")** organically under your fingers!

That's the entire mystery of power-supply sag and hum filtering — literally just **one-way doors, two water buckets, and a firehose versus a garden hose!**

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Never feel embarrassed if electronics letters look like alphabet soup! Keep this quick kitchen-table decoder open as you read:

| Symbol / Word | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`AC` / `DC`** | **Alternating Current** (pushes back and forth) vs. **Direct Current** (flows one steady way). | A handsaw moving back-and-forth (`AC`) vs. a garden hose spraying straight forward (`DC`). |
| **`50 Hz` / `60 Hz`** | **Wall mains frequency** (`Hz` = cycles per second). Europe = `50`, North America = `60`. | How many full back-and-forth waves leave your wall socket every second. |
| **`100 Hz` / `120 Hz`** | **Full-wave ripple frequency** (`2 ×` wall frequency). | Twice as many forward gulps per second because both halves of the AC wave get flipped forward! |
| **`Vrms` vs. `Vpk` vs. `Vpp`** | **`Vrms`** = average heating voltage (`280 Vrms`); **`Vpk`** = height of one wave peak (`280 × 1.414 = 396 Vpk`); **`Vpp`** = full distance from valley bottom to peak top (`3.1 Vpp`). | Average ocean depth (`Vrms`), wave crest above calm sea (`Vpk`), and crest-to-trough wave height (`Vpp`). |
| **`B+` (`B+1`, `B+2`, `B+3`)** | **High-voltage DC power rails** (historically "Battery B, positive side" from 1920s radios!). `B+1` feeds power tubes; `B+2`/`B+3` are extra-clean rails for preamp tubes. | Main water tank (`B+1`) and calmer filtered drinking tanks (`B+2`, `B+3`). |
| **`Rectifier`** | One-way electrical valve (`1N4007` silicon diodes or `5AR4` / `5U4GB` glass rectifier tubes) turning AC into pulsing DC. | Two one-way saloon doors that let crowds walk into the room, never back out. |
| **`R_rect`** | **Internal resistance of the rectifier** (measured in Ohms, `Ω`). Bigger `Ω` = narrower hose = more sag! | Firehose (`15 Ω` silicon) vs. medium hose (`65 Ω` `5AR4`) vs. narrow hose (`180 Ω` `5U4GB`). |
| **`C1` (`47 µF`)** | **Main reservoir capacitor** (`µF` = microfarads, millionths of a farad). Stores energy between the `120 Hz` gulps. | Big rooftop water tower keeping water flowing between pump strokes. |
| **`CRC` / `CLC` Filter** | **Cap–Resistor–Cap** (`C1`–`R_filt`–`C2`) or **Cap–Inductor–Cap** (`C1`–Choke–`C2`) smoothing chain. | Two water buckets joined by either a narrow pipe (`R`) or a heavy spinning waterwheel (`L` choke). |
| **`R_filt` & `C2`** | The **preamp decoupling resistor** (`1 kΩ`) and **second filter capacitor** (`47 µF`) that scrub out remaining hum. | A narrow drip pipe + second calm fishbowl so preamp tubes never feel ripples from the main tank. |
| **`f_c` (`3.4 Hz`)** | **Corner frequency** — frequencies well *above* `f_c` (like `120 Hz` hum!) get heavily blocked and drained away. | A calm-water filter that lets steady `0 Hz` DC pass while flattening out any rapid `120 Hz` ripples. |
| **`dB` (`−31 dB`)** | **Decibels** — a compact way to describe big shrink/boost ratios (`−20 dB` = `10×` smaller; `−31 dB` ≈ `35×` smaller!). | Turning a loudspeaker volume knob down by 35 times until a buzz becomes a whisper. |
| **`mA`** | **Milliamps** — thousandths of an Amp (`100 mA = 0.10 A`; `260 mA = 0.26 A`). Measures how fast current flows. | Cups of water per second being drunk by the tubes. |
| **`Sag`** | Temporary downward **dip in `B+` voltage** when loud bass or power chords suddenly demand extra current. | Your shower water pressure dipping for a second when someone flushes the toilet downstairs! |
| **`Ripple`** | Tiny leftover **sawtooth wobble** riding on top of the DC `B+` voltage between rectifier gulps. | Small surface ripples left on top of a water bucket as the pump keeps refilling it. |
| **`Motorboating`** | Slow `"putt-putt-putt"` thumping oscillation caused when preamp stages accidentally share a wobbly power rail. | A house whose shaky floor makes the upstairs lamp bounce every time someone walks downstairs. |
| **`Choke`** | Heavy iron-core coil (inductor, `5–10 H`) used instead of `R_filt`. Blocks AC ripple strongly while barely resisting steady DC! | A heavy spinning flywheel: easy to push steadily in one direction (`DC`), super hard to wiggle back and forth (`120 Hz` hum). |

</details>

---

## Visual Summary: How to Read the Power-Supply Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Power-supply schematic](../../figures/tube-lab-power-supply-diagram.svg) | Full-wave tube rectifier with sag resistance, reservoir `C1`, choke, and decoupled `B+1`, `B+2`, `B+3` rails | Follow the energy path from the AC transformer through the rectifier into `C1`; then follow the filter chain and notice where each stage taps off. Each tap should be cleaner than the one before it. |
| [Ripple and sag plot](../../figures/tube-lab-power-supply-plot.svg) | Left: `3.1 Vpp` `120 Hz` sawtooth at `B+1` reduced to `0.08 Vpp` at `B+2`. Right: `B+` droop during a loud guitar chord for silicon, `5AR4`, and `5U4GB` rectifiers | Left: read voltage vertically and time horizontally — the sawtooth repeats every `8.33 ms` (`120 Hz`). Right: the flat baseline is idle `B+`; when the chord hits, the trace dips and recovers. The tube rectifiers dip farther than silicon. |
| [Comparison plot](../../figures/tube-lab-power-supply-sag-comparison-plot.svg) | Left: transient `B+1` sag for silicon vs. `5AR4` vs. `5U4GB`. Right: `B+1` to `B+3` `120 Hz` hum rejection bars | Read the depth of the dip (sag) and how quickly it recovers; read the bars to see how many dB of ripple are removed at each rail. More filtering gives taller rejection. |

**How to read the ripple waveform:** the x-axis is time; `120 Hz` means one
ripple cycle every `1 / 120 = 8.33 ms`. The capacitor charges up quickly near
each peak and discharges more slowly during the rest of the cycle. Adding an RC
or LC filter smooths that sawtooth; the preamp stages see a much smaller
ripple amplitude even though they share the same rectifier.

---

## 1. The Water-Tower & Sponge Analogy

Imagine filling a rooftop water tower with a pump that only pushes water in
**120 short gulps per second** (full-wave rectified `60 Hz` AC = `120 Hz`; in
`50 Hz` countries it's `100 Hz`):
- **The Reservoir Capacitor (`C1`, e.g. `47 µF`)** is the water tower itself.
  Between pump gulps, the tubes drink from `C1`, causing its voltage to dip
  slightly in a **sawtooth ripple (`V_ripple ≈ I ÷ (f_ripple × C1)`)**.
- **The CRC Preamp Filter (`R_filt + C2`)** is a second narrow pipe + calm
  tank feeding the sensitive `ECC83` preamp tubes. Even if the main tower has
  `3 Vpp` of ripple, the second tank scrubs it down to **`0.08 Vpp`** — whisper
  quiet!
- **The Rectifier Resistance (`R_rect`)** is the width of the inlet pipe from
  the pump:
  - **Silicon diodes (`1N4007`, `~15 Ω`):** Wide firehose! Even during a huge
    bass chord, the tank barely drops (`−3 V`) → tight, crisp, snappy attack!
  - **Vintage Vacuum-Tube Rectifier (`5U4GB`, `~180 Ω`):** Narrower hose! When
    power tubes suddenly gulp `260 mA` on a loud chord, the tank voltage sags
    down by **`−30 V`** and slowly bounces back as the chord rings out!

![Lab 8 plot showing 3.1 Vpp 120 Hz B+1 sawtooth ripple scrubbed to 0.08 Vpp at preamp B+2 on the left, and B+ voltage sag during a loud guitar chord across Silicon, 5AR4, and 5U4GB rectifiers on the right.](../../figures/tube-lab-power-supply-plot.svg)

![Lab 8 schematic showing a full-wave tube rectifier with sag resistance, reservoir cap C1, choke, and decoupled B+1, B+2, and B+3 rails.](../../figures/tube-lab-power-supply-diagram.svg)

---

## 2. Ripple Math & Why Preamp Tubes Need Extra Filtering

For full-wave rectification (`f_ripple = 120 Hz` on `60 Hz` mains, or `100 Hz`
on `50 Hz` mains):

```text
V_ripple_B1  ≈  I_load  ÷  (f_ripple × C1)
```

With `I_load = 100 mA` (`0.1 A`) and `C1 = 47 µF`:
- `V_ripple_B1 ≈ 0.1 ÷ (120 × 47×10⁻⁶) ≈ 17.7 V` worst-case, or **`~3.1 Vpp`**
  at realistic push-pull Class AB idle + transformer impedance!
- Why doesn't `3 Vpp` of ripple on `B+1` ruin a Push-Pull power stage? Remember
  [Lab 2](tube-push-pull-junior-guide.md): the center-tapped output transformer
  **cancels out** identical ripple entering both push-pull tubes!
- **BUT** a single-ended `ECC83` preamp tube does NOT cancel ripple — and its
  output gets amplified `100×` by every stage after it! So we add a decoupling
  stage (`R_filt = 1 kΩ`, `C2 = 47 µF`, corner frequency `f_c = 3.4 Hz`), which
  slashes `120 Hz` hum by another **`~35×` (`−31 dB`)**, down to `< 0.1 Vpp`!

### Bonus Benefit: Preventing "Motorboating"!

Every tube stage shares the same power supply. Without `R_filt + C2` isolating
each preamp rail (`B+2`, `B+3`), a bass note pulling `B+1` down slightly feeds
right back into Stage 1's plate — turning the whole amp into a slow `"putt-putt-putt"`
low-frequency oscillator called **motorboating**! Decoupling stages break that
hidden feedback path.

---

## Slow-Motion Freeze-Frame: Follow ONE Guitar Chord Pin-by-Pin!

Let's hit **PAUSE** on time and walk through the exact nodes of our Lab 8 circuit (`sec1`/`sec2` → `D1`/`D2` → `rect_raw` → `RRECT` → `b1` → `RFILT` → `b2` → `RPRE`) with tiny baby-step arithmetic — ZERO skipped steps!

### Freeze-Frame A: Quiet Silence / Idle (`t = 0 ms` to `100 ms`, Load = `100 mA`)

Nobody is touching the guitar strings yet. The amp is warm and waiting:

```text
Wall AC (60 Hz) -> Transformer sec1 & sec2 (280 Vrms each!)
  Why is peak voltage 396 V instead of 280 V?
    V_peak  =  280 Vrms × 1.414  =  396 V!

  How often does a fresh positive wave peak arrive at D1 or D2?
    60 full waves/sec × 2 halves (D1 catches top, D2 catches bottom)
      =  120 gulps per second!
    Time between gulps  =  1 ÷ 120  =  0.00833 seconds  =  8.33 ms!
```

Now trace the DC current flowing out of **`b1`** (`B+1`, resting near `~350 V`):
1. **Main power stage drinks `100 mA` (`0.10 A`)** from node `b1`. Between each `8.33 ms` recharge gulp, reservoir cap `C1 (47 µF)` supplies that current, creating a gentle **`~3.1 Vpp` sawtooth ripple** at realistic Class AB idle.
2. **Preamp stage drinks tiny DC current through `RFILT (1,000 Ω)` into `RPRE (68,000 Ω)`:**
   - Total preamp DC path resistance: `1,000 Ω + 68,000 Ω = 69,000 Ω`.
   - Preamp DC current: `350 V ÷ 69,000 Ω = 0.00507 A = 5.07 mA` (tiny!).
   - DC voltage dropped across `RFILT`: `0.00507 A × 1,000 Ω = 5.1 V`.
   - Resting DC voltage on preamp node **`b2`**: **`350.0 V − 5.1 V = 344.9 V`** (that's why the netlist sets `IC=345`!).
3. **What happens to that `3.1 Vpp` (`120 Hz`) hum trying to sneak from `b1` to `b2`?**
   - To a `120 Hz` wobble, capacitor `C2 (47 µF)` does **NOT** look like an open wall — its AC resistance (reactance) is tiny:
     ```text
     X_C2 (at 120 Hz)  =  1 ÷ (2 × 3.1416 × 120 × 0.000047)
                       =  1 ÷ 0.03544  =  28.2 Ohms!
     ```
   - So `RFILT (1,000 Ω)` and `C2 (28.2 Ω)` form a hum-crushing voltage divider:
     ```text
     Surviving hum fraction  =  28.2 ÷ (1,000 + 28.2)
                             =  28.2 ÷ 1,028.2  =  0.0274  (about 1/36th!)
     Ripple left at b2       =  3.1 Vpp × 0.0274  =  0.085 Vpp!
     ```
   - Look at that miracle: **98.5% of the DC voltage (`345 V` out of `350 V`) passed right through `RFILT`, while over 97% of the `120 Hz` hum got dumped straight to ground through `C2`!**

### Freeze-Frame B: Loud Power-Chord Smash (`t = 100 ms`, Load Jumps `100 mA → 260 mA`!)

WHAM! You strike a huge open E chord. The power tubes immediately demand an extra **`160 mA`** (`260 mA − 100 mA = 160 mA = 0.16 A`)! Let's watch what happens across `RRECT` (the hose between `rect_raw` and `b1`):

```text
Extra current sudden jump:  ΔI  =  0.26 A − 0.10 A  =  0.16 A

Compare two rectifiers using simple Ohm's Law (ΔV = ΔI × R_rect):

  1) Silicon 1N4007 (RRECT = 15 Ω):
       Steady drop increase  =  0.16 A × 15 Ω   =  2.4 V
       (With short peak-charging pulses: ~3 V dip -> ROCK SOLID!)
       B+1 moves from ~350 V -> ~347 V  (barely notices!)

  2) Vintage 5U4GB Tube (RRECT = 180 Ω):
       Steady drop increase  =  0.16 A × 180 Ω  =  28.8 V
       (With short peak-charging pulses: ~31 V dip -> BIG CHEWY SAG!)
       B+1 plunges from ~350 V -> ~319 V  (over 30 Volts lower!)
```

Why is the real dip (`~31 V`) slightly bigger than `28.8 V`? Because the diodes `D1`/`D2` only open during the rounded tips of the `396 V` sine wave, so `RRECT` has to pass short, tall current spikes to refill `C1` — making `RRECT` drop a couple extra Volts!

### Freeze-Frame C: The Chord Rings Out & "Blooms" (`t = 250 ms` to `350 ms`)

As your guitar strings gently fade back toward `100 mA` idle:
- Less current flows through `RRECT (180 Ω)`, so the voltage drop across `RRECT` shrinks back down.
- `C1 (47 µF)` refills over a few `8.33 ms` gulps, lifting `B+1` smoothly back from **`~319 V → ~350 V`**.
- As `B+1` climbs back up, the power tubes regain full headroom and loudness — making your fading chord appear to **swell and breathe ("bloom")**!

---

![Transient B+1 voltage sag plot comparing stiff silicon 1N4007 diodes against 5AR4 and 5U4GB vacuum rectifiers during a power-chord burst on the left, and B+1 to B+3 120 Hz hum rejection bars on the right.](../../figures/tube-lab-power-supply-sag-comparison-plot.svg)

## 3. Rectifier Cheat Sheet: Silicon vs. `5AR4` vs. `5U4GB`

| Rectifier | Internal Drop | Chord Sag (`100 → 260 mA`) | Feel & Classic Amp Examples |
| --- | ---: | ---: | --- |
| **Silicon (`1N4007`)** | `~1.4 V` (`~15 Ω`) | **`−3 V`** (rock solid) | Tight, punchy, crisp transients — **HiFi, Modern Metal, Marshall JCM800**. |
| **Tube `5AR4` / `GZ34`** | `~12 V` (`~65 Ω`) | **`−12 V`** (gentle bloom) | Warm soft start + slight bounce — **Vox AC30, Marshall JTM45, classic HiFi**. |
| **Tube `5U4GB` / `5Y3`** | `~26 V` (`~180 Ω`) | **`−31 V`** (big chewy sag!) | Natural "compression" that softens sharp pick attack and blooms on sustain — **Fender Tweed Twin, vintage Blues amps**. |

> **Worked Real-World Example — Why Old 1970s Amps Hum Louder & What Rectifier Sag Actually *Feels* Like:**
> * **The Dried-Out Cap Test:** Electrolytic filter caps slowly dry out over `20–30` years, shrinking from `47 µF` down to `8 µF`. By `V_ripple = I / (120 × C)`, ripple jumps **6× louder** — producing an unmistakable **`100/120 Hz` low bass drone** even with the Volume knob at `0`! Fresh caps cure it instantly.
> * **Feeling Sag Under Your Guitar Pick:** Hit a loud open E power chord on a `5U4GB` Tweed amp: for `40 milliseconds`, the power tubes gulp `260 mA`, `B+` dips `−31 V`, the initial harsh pick transient softens like a built-in compressor, and as the chord decays, `B+` climbs back up — making the sustained note **swell ("bloom")** organically! Switch to **Silicon diodes (`1N4007`)** and that same chord hits like a razor-sharp sledgehammer (ideal for fast palm-muted metal!).

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

Let's play "what happens on the real workbench if I swap or mess up one part?"

1. **The Healthy Sweet Spot (`C1 = 47 µF`, `R_filt = 1 kΩ`, `C2 = 47 µF`, `5AR4` or Silicon):**
   - **What you hear:** Dead-quiet background when you stop playing (less than `0.1 Vpp` ripple on `B+2`), tight punchy bass with Silicon (`−3 V` sag) or warm musical bloom with a `5AR4` (`−12 V` sag).
   - **Why:** `C1` stays inside tube-rectifier safety limits while `R_filt + C2` crushes preamp hum by `−31 dB`.
2. **Classic Mistake #1 — Old Dried-Out Filter Cap (`C1` drops from `47 µF` down to `8 µF`):**
   - **What you hear:** A loud, annoying, constant **`100 Hz` or `120 Hz` bass hum** (close to the musical note **B2** on a piano!) coming out of the speaker **even when your guitar is unplugged and the Volume knob is at ZERO!** Bass notes also sound ghosty and hollow.
   - **Why:** Shrinking `C1` by `6×` makes the reservoir bucket `6×` too small, so `B+1` dives into deep jagged sawtooth ripples that leak right into the preamp.
   - **1-Step Fix:** Safely discharge the amp and replace the aged electrolytic `C1` (and `C2`) with fresh `47 µF / 450–500 V` high-voltage capacitors!
3. **Classic Mistake #2 — "Bigger Must Be Better!" (`C1 = 1000 µF` Right After a `5U4GB` Tube Rectifier):**
   - **What you see & hear:** The instant you flip the power switch ON, an empty `1000 µF` capacitor looks like a dead short-circuit! A giant `20+ Amp` startup surge slams through the delicate `5U4GB` glass rectifier → **bright blue lightning flash inside the tube, blown fuse, dead rectifier!**
   - **Why:** Tube rectifiers have strict datasheet limits (`40–60 µF` max for `C1`).
   - **1-Step Fix:** Keep `C1` at `32–47 µF` directly after any tube rectifier; if you want even less hum, add extra capacitance **after `R_filt` or after a choke** (at `C2`), where `R_filt` limits the startup surge!
4. **Classic Mistake #3 — Skipping `R_filt + C2` (Connecting Preamp Straight to `B+1`):**
   - **What you hear:** Loud `120 Hz` background hum PLUS, as soon as you turn the amp up past halfway, a bizarre rhythmic **`"putt-putt-putt-putt"` motorboat sound** pulsing from the speaker even with no guitar playing!
   - **Why:** Without decoupling, Stage 1's super-sensitive preamp plate sits on the exact same bouncing power wire as the power tubes, creating an accidental low-frequency feedback loop.
   - **1-Step Fix:** Always insert an `R_filt` (`1 kΩ – 10 kΩ`) + `C2` (`22–47 µF`) decoupling stage between the power tubes and every preamp section!

---

## 4. Guided Exercises in Interactive Lab 8

Open [tube-power-supply-sag-lab.html](../../interactive/tube-power-supply-sag-lab.html)
and test all four scenarios:

1. **Tight Silicon HiFi (`Story 1`):** Click **Strum Loud Chord!** Watch the
   bottom green trace barely dip (`−3 to −4 V`) — instant crisp HiFi power.
2. **Vintage `5U4GB` Blues Sag (`Story 2`):** Click **Story 2** and hit **Strum
   Loud Chord!** Watch `B+1` plunge by `~30 V` on the pick attack and gently
   rebound over `~0.4 seconds`! That smooth voltage dip acts like a built-in
   compressor.
3. **Dried-Out Vintage Filter Caps (`Story 3`):** Shrink `C1` to `10 µF` (what
   happens to 40-year-old electrolytic caps!). Watch `B+1` explode into huge
   jagged sawtooth waves (`> 14 Vpp`) and notice `B+2` jump into audible hum!
4. **Whisper-Quiet Preamp (`Story 4`):** Raise `C1` and `C2` to `100 µF` with
   `R_filt = 1.0 kΩ`. Watch `B+2` flatten into a pure razor-straight DC line
   (`< 0.02 Vpp`)!

---

## 5. Run It Yourself in SPICE (Full-Wave Rectifier + CRC Filter + Sag Surge!)

Copy this standalone SpiceSharpParser netlist to simulate real `120 Hz` ripple
AND a `260 mA` guitar-chord current surge right on your PC:

```spice
Full-wave rectifier + CRC preamp filter + chord sag transient test
* Center-tapped 280 Vrms (396 Vpk) 60 Hz power transformer secondary
VSEC1 sec1 0 SIN(0 396 60)
VSEC2 0 sec2 SIN(0 396 60)

* Swap RRECT: 15 Ohm = Silicon 1N4007 | 65 Ohm = 5AR4 | 180 Ohm = 5U4GB sag!
D1 sec1 rect_raw DRECT
D2 sec2 rect_raw DRECT
RRECT rect_raw b1 180

* Main reservoir cap C1 + CRC preamp decoupling filter (R_filt + C2)
C1 b1 0 47u IC=350
RFILT b1 b2 1k
C2 b2 0 47u IC=345

* Power stage load: 100 mA idle, jumps to 260 mA at t = 100 ms (loud chord!)
ILOAD b1 0 PULSE(0.10 0.26 100m 2m 2m 150m 1)
RPRE b2 0 68k

.MODEL DRECT D(IS=1e-9 RS=1 N=1.5)
.TRAN 0.5m 350m 0 0.5m UIC
.PRINT TRAN V(b1) V(b2)
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

Never guess what a SPICE line means! Here is EVERY single line of the netlist above translated into plain kitchen-table English:

- **Line 1 (`Full-wave rectifier + CRC preamp filter...`):** The **title line**. SPICE always treats Line 1 as the document title (not a circuit part!).
- **Line 2 (`* Center-tapped 280 Vrms...`):** A **comment** (`*` at the start means SPICE ignores it — just a sticky note for humans).
- **Line 3 (`VSEC1 sec1 0 SIN(0 396 60)`):** Top half of the power transformer secondary winding, wired from node `sec1` to ground (`0`). It outputs a `60 Hz` sine wave centered at `0 V` with a **`396 V` peak** (`280 Vrms × 1.414`).
- **Line 4 (`VSEC2 0 sec2 SIN(0 396 60)`):** Bottom half of the center-tapped winding. Notice **`0 sec2`** is flipped backward compared to `sec1 0`! That makes `sec2` swing **exact opposite** to `sec1` — whenever `sec1` is negative, `sec2` is positive!
- **Line 6–7 (`D1 sec1 rect_raw DRECT` and `D2 sec2 rect_raw DRECT`):** The two **one-way rectifier doors**! `D1` catches positive peaks from `sec1` and passes them into node `rect_raw`; `D2` catches positive peaks from `sec2` and passes them into the exact same `rect_raw` node. Together they produce **`120` forward gulps per second**!
- **Line 8 (`RRECT rect_raw b1 180`):** Models the **hose width (internal resistance)** of the rectifier between `rect_raw` and main power rail `b1`. Right now it is set to **`180 Ω`** (`5U4GB` big vintage sag!). Change `180` to `65` for a `5AR4`, or `15` for stiff Silicon diodes!
- **Line 10 (`C1 b1 0 47u IC=350`):** The **`47 µF` main reservoir capacitor** from `b1` to ground (`0`). **`IC=350`** ("Initial Condition = `350 V`") tells SPICE: *"Pretend the amp was already warmed up at `350 V` before we start recording, so we don't waste time watching the power switch turn on from `0 V`!"*
- **Line 11 (`RFILT b1 b2 1k`):** The **`1,000 Ω` (`1 kΩ`) decoupling resistor** linking the main tank (`b1`) to the quiet preamp tank (`b2`).
- **Line 12 (`C2 b2 0 47u IC=345`):** The **`47 µF` preamp filter capacitor** from `b2` to ground (`0`), pre-charged to its warm resting value `345 V`.
- **Line 14 (`ILOAD b1 0 PULSE(0.10 0.26 100m 2m 2m 150m 1)`):** Our simulated **guitarist strumming a loud power chord!** It draws **`0.10 A` (`100 mA`)** idle from `b1`, waits **`100 ms`**, ramps smoothly up over **`2 ms`** to **`0.26 A` (`260 mA`)**, holds the loud chord for **`150 ms`**, then ramps back down over **`2 ms`** (repeating every `1 s`).
- **Line 15 (`RPRE b2 0 68k`):** Models the gentle **`~5 mA` DC load** of the `ECC83` preamp tubes sitting on rail `b2` (`345 V ÷ 68 kΩ ≈ 5.1 mA`).
- **Line 17 (`.MODEL DRECT D(IS=1e-9 RS=1 N=1.5)`):** Defines the electrical recipe for diodes `D1` and `D2` (smooth forward voltage drop with `1 Ω` small series resistance).
- **Line 18 (`.TRAN 0.5m 350m 0 0.5m UIC`):** Run a **Transient (time-movie) simulation** lasting **`350 ms`**, recording snapshots every **`0.5 ms`** (`max step = 0.5 ms`), and **`UIC`** ("Use Initial Conditions") tells SPICE to obey our `IC=350` and `IC=345` warm-start voltages!
- **Line 19 (`.PRINT TRAN V(b1) V(b2)`):** Print out the voltage vs. time of both power rails (`B+1` and `B+2`) so you can inspect the ripple and the `-31 V` chord sag!
- **Line 20 (`.END`):** Tells SPICE: *"That's the whole circuit — go simulate it!"*

</details>

---

## 6. Quick Junior FAQ

- **Why is power-supply hum `120 Hz` (or `100 Hz`) instead of `60 Hz` (or `50 Hz`)?**
  Because a **full-wave** rectifier flips the negative half of every AC sine
  cycle upward, creating **two** positive voltage bumps per AC cycle (`2 × 60 Hz
  = 120 Hz`, `2 × 50 Hz = 100 Hz`)! If you hear pure `60/50 Hz` hum instead,
  it's usually heater AC wiring or a ground loop rather than main filter caps.
- **Can I put a gigantic `1000 µF` cap right after a tube rectifier for zero hum?**
  **NEVER!** Vacuum-tube rectifiers have a strict **maximum first capacitor**
  datasheet limit (typically `40 – 60 µF` for `5U4GB`/`5AR4`). Too large a `C1`
  pulls a massive current spike on startup that causes bright blue arcing
  inside the rectifier tube and destroys it! Put extra capacitance *after*
  `R_filt` (or a choke) instead.
- **How do I size the actual Power Transformer (`VA`, `6.3 V` heaters, `5 V` filament, `50/60 Hz` flux)?**
  Continue to [Lab 19: Output & Power Transformers](tube-output-power-transformer-junior-guide.md)
  for a complete multi-winding SPICE Power Transformer netlist and interactive
  `VA` & current-spike sizer!
- **What is a "choke" (`CLC` filter)?**
  Replace `R_filt` (`1 kΩ` resistor) with a heavy iron-core inductor (`5–10 H`
  choke). The choke blocks `120 Hz` AC hum like a `~4 kΩ` resistor while passing
  DC current with only `~100 Ω` of voltage loss — giving ultra-low hum without
  wasting `B+` voltage as heat!

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — if the voltage at `b1` drops by `31 V` during a loud chord, doesn't that make the amp sound BROKEN?"**
   Not at all! For clean HiFi stereo music, yes, you want Silicon diodes so orchestral hits stay razor-tight. But for electric guitar, a smooth `−31 V` voltage dip acts like a warm, organic **compressor pedal** built right into the power supply — taking the harsh bite off hard pick hits and making sustained blues notes swell back up!
2. **"Why does `396 Vpk` on the transformer turn into `~350 V` DC instead of `396 V` DC?"**
   Because the transformer peaks only touch `396 V` for a tiny instant! Between peaks, the tubes are drinking `100 mA` out of `C1`, AND every gulp has to squeeze through `RRECT` (`180 Ω`), which drops voltage by Ohm's law (`V = I × R`). That's why Silicon (`15 Ω`) always produces a **higher** DC `B+` voltage (`~380 V`) than a `5U4GB` (`180 Ω`, `~350 V`) on the exact same transformer!
3. **"If `C2` drains `120 Hz` hum to ground, why doesn't `C2` drain my `345 V` DC power to ground too?"**
   A capacitor is literally two metal plates separated by an insulating gap! Steady DC (`0 Hz`) hits that gap and **stops dead** once the capacitor is charged up to `345 V`. Only **changing/wiggling** voltages (`120 Hz` ripple) push charge back and forth across the capacitor!
4. **"Why is `100 Hz` / `120 Hz` hum still audible even when I turn my guitar amp's Volume knob to ZERO?"**
   Because the **power supply** sits *behind* the volume knob! Power-rail ripple sneaks straight into the final tube stages and output section even when zero music is coming from your guitar jack. (By contrast, guitar pickup buzz disappears when you turn Volume to `0`!)
5. **"What does `UIC` mean in `.TRAN ... UIC`, and why did we need it here?"**
   Without `IC=350` and `UIC`, SPICE starts every capacitor at `0 V` (amp turned off!), so the first `50 ms` of your plot would just be a giant startup ramp instead of steady hum and sag. `IC=350` + `UIC` fast-forwards straight to a warmed-up amp!
6. **"Are real tube power-supply filter capacitors dangerous to touch?"**
   **YES — VERY!** Even **after you unplug** a real tube amp from the wall, `C1` (`47 µF`) can hold **`350–450 V` DC** for hours like a loaded stun gun. Real amp builders always add a **`220 kΩ` bleed resistor** across `C1` and verify `< 1 V` with a voltmeter before ever touching the circuit!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Test your intuition — guess each answer in your head first, then peek!

1. **Puzzle 1:** You live in Europe (`50 Hz` wall mains) and hear a loud power-supply filter-cap hum in your vintage amp. What exact frequency is that hum?
   - *Answer:* **`100 Hz`** (`2 × 50 Hz`)! Because a full-wave rectifier flips both halves of every `50 Hz` wave into positive gulps.
2. **Puzzle 2:** You replace a dried-out `10 µF` reservoir cap `C1` with a healthy `50 µF` cap (`5×` larger). Roughly how much smaller does the `120 Hz` sawtooth ripple on `B+1` become?
   - *Answer:* Roughly **`5×` smaller!** Because `V_ripple ≈ I ÷ (f × C1)` — bigger bucket (`C1`) = much smaller water-level dips!
3. **Puzzle 3:** You play super-fast, tight, palm-muted modern metal riffs and hate when your bass notes feel soft or spongy. Should you pick a **`5U4GB` tube rectifier (`180 Ω`)** or **Silicon `1N4007` diodes (`15 Ω`)**?
   - *Answer:* **Silicon `1N4007` diodes (`15 Ω`)!** Their wide firehose keeps `B+1` rock-solid (`~−3 V` dip), giving tight, crisp, instant attack.
4. **Puzzle 4:** Why does a `1 kΩ` + `47 µF` decoupling filter drop only **`~5 V`** of DC (`350 V → 345 V`) while cutting `120 Hz` hum by **`~35×`** (`3.1 Vpp → 0.085 Vpp`)?
   - *Answer:* Because to steady `0 Hz` DC, `C2` is a closed brick wall (only `5 mA` flows to `RPRE`), whereas to `120 Hz` AC hum, `C2` looks like a tiny **`28.2 Ω` drain pipe** straight to ground!
