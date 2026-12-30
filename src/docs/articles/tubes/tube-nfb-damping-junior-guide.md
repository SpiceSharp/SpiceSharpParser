# Lab 6 Guide: Global Negative Feedback (NFB), Damping Factor & Guitar "Presence"

[Open Interactive Lab 6](../../interactive/tube-nfb-damping-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 5 Guide](tube-coupling-bandwidth-junior-guide.md) · [Lab 7 Guide →](tube-phase-splitter-junior-guide.md)

**A raw pentode output stage (like an `EL34` or `KT88`) has two awkward quirks:
it produces around `6%` distortion AND its output impedance is weirdly high
(`~10 Ω` into an `8 Ω` speaker), letting the speaker cone wobble freely like a
loose trampoline.**

How do classic HiFi amps — and legendary Marshall/Fender guitar amps — tame a
wild power stage using **one single resistor**? They run a tiny slice of the
speaker output *backward* to an earlier tube's cathode! That loop is **Global
Negative Feedback (NFB)**.

> **Play while you read!** Open the offline
> [Lab 6 Interactive Animation](../../interactive/tube-nfb-damping-lab.html) to
> dial `R_nfb`, turn up the guitar **Presence** capacitor, watch the bass
> speaker cone stop ringing, and see what happens if you wire the transformer
> backward!

---

## If You're Still Confused, Start With These Six Sentences

1. **Negative feedback (`NFB`) means sampling a little of the output and
   subtracting it from the input.** If the output gets too loud or distorted,
   the fed-back signal pushes back in the opposite direction and corrects it.
2. **NFB trades spare gain for accuracy.** A stage with lots of open-loop gain
   can give up some of that gain to flatten frequency response, lower
   distortion, lower output impedance, and reduce sensitivity to tube variations.
3. **Damping factor is `DF = 8 Ω / Z_out`.** A low output impedance (`0.05 Ω`,
   `DF = 160`) holds a speaker cone tightly; a high output impedance (`2.5 Ω`,
   `DF = 3.2`) lets the speaker's impedance peak at `65 Hz` lift the bass.
4. **NFB lowers `Z_out` by the feedback factor.** With `12 dB` of feedback
   (`4×`), an amplifier's output impedance drops by roughly `4×`, improving
   speaker grip and flattening its response into a real speaker.
5. **A presence capacitor changes the feedback network at high frequencies.**
   It bypasses part of the feedback divider at treble, reducing high-frequency
   NFB and creating the guitar-amp "presence" boost.
6. **Feedback is not free.** Too much feedback with too much phase shift can
   make an amplifier oscillate; stability, compensation, and wiring matter just
   as much as the feedback resistor value.

### What This Lab Is NOT

- **Not "more NFB is always better."** HiFi wants low distortion and low
  `Z_out`; guitar amps often want looser damping and touch-sensitive bloom, so
  they use little or no global NFB.
- **Not the same as a cathode resistor's local feedback.** Global NFB wraps
  around multiple stages and the output transformer; local degeneration acts
  inside one stage.
- **Not only a distortion knob.** NFB changes output impedance, bandwidth,
  speaker damping, noise, and clipping behavior all at once.
- **Not a fix for an unstable layout.** Adding feedback around a stage with poor
  phase margin can turn a small squeal into a full oscillation.
- **Not "DF = 160 means 160× more bass."** DF compares amplifier output
  impedance to the nominal `8 Ω` load; the audible result depends on the real
  speaker impedance curve.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine trying to steer a heavy shopping cart with **two wobbly front wheels** straight down a grocery aisle while blindfolded (**Zero Negative Feedback**):
* You push the cart forward (`your music`) and hope for the best.
* If the floor slopes slightly right, or the cart's wheels wobble (`6% pentode distortion`!), nobody corrects it — you crash straight into the cereal boxes!
* Worse, when you stop pushing at the end of a bass drum hit, the heavy cart keeps coasting and bouncing backward on its own (**low Damping Factor = boomy, loose bass!**).

Now take off the blindfold (**Global Negative Feedback — NFB!**):
* You look straight at the **actual cart position** (`the real speaker output wire!`), compare it to where you *wanted* to go (`your input music`), and immediately push in the **opposite (negative) direction** to erase any wobble!
* Notice the trade-off: instead of pushing wildly at full sprint (`100×` raw open-loop gain), you deliberately calm down to a crisp, controlled stride (`25×` closed-loop gain) — trading away `4×` of spare gain so you can keep tight eyes on the road!
* In return for spending that `4×` of spare gain, **EVERY flaw shrinks `4×` at the exact same instant:**
  * Cart wobble (distortion) drops **`4×`** (`6.0% → 1.5%`)!
  * Loose coasting (output impedance `Rout`) drops **`4×`** (`10.0 Ω → 2.5 Ω`) — locking the speaker cone down like an electric brake!
  * Frequency walls stretch **`~4×` wider** in both bass and treble!

Now here is the coolest guitar-amp trick of all — **how the "Presence" knob works!**
Suppose you're steering that cart cleanly, and you want **extra sizzle and sparkle ONLY on high-pitched treble** (`3–10 kHz`) while keeping bass super tight. You slip a tiny **capacitor (`C_pres`)** across the feedback return wire:
* For deep bass and mids, the capacitor ignores the signal — so your eyes stay wide open and bass stays rock-tight!
* For crisp high treble (`> 3 kHz`), the capacitor gently **slips sunglasses over your eyes ONLY for high frequencies** — quietly turning OFF negative feedback in the highs so the amp's raw sparkle jumps right back up!

And what happens if you accidentally swap the two wires coming off the output transformer? Instead of steering *opposite* to a wobble (**Negative** Feedback), you accidentally steer *deeper INTO* the wobble (**Positive** Feedback!) — and within one millisecond your amp screams like a fire-truck siren!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every symbol, letter, and feedback term in Lab 6 decoded in plain human words:

| Symbol or Term | Plain-English Translation | Everyday Analogy |
| --- | --- | --- |
| **Global NFB** | Negative Feedback wrapping all the way from the final speaker jack back to an earlier preamp tube's cathode! | Steering by watching the actual wheels at the front of the car. |
| **Open-Loop Gain (`A`)** | The amp's wild, untamed raw amplification BEFORE connecting the feedback wire (`100×` = `40 dB` here). | Engine speed with no cruise control or speedometer. |
| **Closed-Loop Gain** | The calm, accurate final gain AFTER connecting NFB (`25×` = `28 dB` here). | Steady cruise-control speed set on the highway. |
| **`β` (Beta — Feedback Factor)** | The tiny fraction of speaker voltage sent back through the feedback divider (`RTAIL ÷ (RNFB + RTAIL)` ≈ `0.03` = `3%`). | How closely the cruise-control sensor watches your speedometer. |
| **`(1 + A·β)` (Feedback Factor)** | The magic improvement multiplier (`4×` = `12 dB` here). Gain, THD, and `Rout` ALL divide by this exact same number! | The "strength dial" of your cruise control (`4×` stronger correction!). |
| **`R_nfb` (`RNFB`)** | The single feedback resistor (`10 kΩ` here) carrying a tiny sample of speaker voltage backward to the driver cathode. | The messenger wire reporting actual speaker motion back to the driver. |
| **`R_tail` (`RTAIL`)** | The small ground resistor (`330 Ω` here) at the driver cathode forming a voltage divider with `RNFB`. | The bottom half of the measuring ruler setting `β = 3%`. |
| **`C_pres` (`CPRES`)** | Guitar **Presence** capacitor (`100–220 nF`) wired across `RTAIL` to short away high-frequency feedback so treble rises! | Selective sunglasses that turn off cruise control ONLY on high treble notes. |
| **Output Impedance (`Rout`)** | How much internal resistance the amp shows to the speaker (`10 Ω` raw pentode → `2.5 Ω` with `12 dB` NFB!). | How spongy or rigid the brake pedal gripping the speaker cone feels. |
| **Damping Factor (`DF`)** | Speaker load divided by amp output impedance (`8 Ω ÷ Rout`). Bigger `DF` = tighter, punchier bass stops! | How fast shock absorbers stop a car from bouncing after a pothole. |
| **Back-EMF** | Unwanted reverse voltage generated by a heavy moving speaker cone acting like a mini electric generator after a beat stops. | A bicycle wheel still spinning after you stop pedaling. |
| **Polarity (`180°` vs. `0°`)** | **Negative** (`180°` opposite) = subtracts error (stable!); **Positive** (`0°` same direction) = adds error (loud howling siren!). | Pushing a swing backward to stop it vs. pushing it forward into orbit! |
| **Phase Margin** | Safety cushion before ultrasonic phase shifts inside a transformer accidentally turn Negative feedback into Positive feedback at `50–150 kHz`! | How much extra shoulder room exists before your car drifts off the highway. |
| **Resonance / Depth** | The bass-end cousin of Presence: a small cap in *series* with `RNFB` that turns off NFB ONLY below `100 Hz` for huge sub-bass! | Turning off the bass brakes below `100 Hz` for massive stadium thump. |

</details>

---

## Visual Summary: How to Read the NFB & Damping Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Global NFB schematic](../../figures/tube-lab-nfb-damping-diagram.svg) | Feedback path from the `8 Ω` speaker tap through `Rnfb` back to the driver cathode, with a Presence bypass capacitor | Trace the loop: output voltage is sampled, divided by the feedback network, and subtracted from the input. The presence cap changes how much high-frequency signal is fed back. |
| [Response and cone motion plot](../../figures/tube-lab-nfb-damping-plot.svg) | Left: open-loop, `12 dB` flat HiFi NFB, and Presence-boost frequency responses. Right: damped versus ringing speaker cone motion | Left: compare how NFB flattens the bass/mid response while Presence lifts the top end. Right: read time across the bottom — the damped cone settles quickly; the ringing cone keeps bouncing after the pulse ends. |

**How to read the frequency plot:** the left panel puts frequency on the
horizontal axis and relative level in dB on the vertical axis. Open-loop gain
often peaks or droops with speaker impedance; adding global NFB flattens that
curve. The Presence curve shows a deliberate high-frequency lift caused by
reduced feedback at treble. **How to read the cone-motion plot:** it is a
time-domain view of the speaker's bass resonance. A low-`Z_out` transistor-like
amplifier brakes the cone quickly (small tail after the pulse); a high-`Z_out`
tube amp lets the cone ring longer, which adds bass bloom but sounds less
tight.

---

## 1. The Cruise-Control Analogy (Trade Spare Gain for Perfection!)

Imagine driving uphill with **no cruise control**: the hill slows your car
down, and you stay too slow until you notice. Now turn on **cruise control**:
it measures your actual speed (`speaker output`), compares it to your target
speed (`input music`), and subtracts any error immediately!

Global Negative Feedback does the exact same thing inside a tube amp:
- You start with **more gain than you need** (say `100×` = `40 dB` open-loop).
- A feedback resistor **`R_nfb`** takes a fraction `β` of the speaker voltage
  and subtracts it at an earlier cathode resistor (`R_tail`).
- The amplifier trades away a factor of `(1 + A·β)` of spare gain — and in
  return, **EVERY major flaw shrinks by that EXACT same factor `(1 + A·β)`!**

![Lab 6 plot comparing open-loop, 12 dB flat HiFi negative feedback, and guitar Presence boost on the left, alongside damped versus ringing bass speaker cone motion on the right.](../../figures/tube-lab-nfb-damping-plot.svg)

![Lab 6 schematic showing global negative feedback from the 8-ohm speaker tap through Rnfb back to the driver cathode with a Presence bypass cap.](../../figures/tube-lab-nfb-damping-diagram.svg)

---

## 2. The Four Superpowers of `12 dB` NFB (`4×` Feedback Factor)

Suppose your amp has `40 dB` (`100×`) raw open-loop gain and you apply
**`12 dB` (`4×`)** of global NFB (`1 + A·β = 4`):

| Property | Raw Open-Loop (`0 dB` NFB) | With `12 dB` NFB (`4×` loop) | Why you hear it immediately |
| --- | ---: | ---: | --- |
| **Voltage Gain** | `100×` (`40 dB`) | **`25×` (`28 dB`)** | We spent spare gain to buy accuracy. |
| **Distortion (THD)** | `6.0%` | **`1.5%`** (`÷ 4`) | `4×` cleaner mids and highs! |
| **Output Impedance (`Rout`)** | `10.0 Ω` | **`2.5 Ω`** (`÷ 4`) | Amp grabs the speaker like an electric brake! |
| **Damping Factor (`8 Ω / Rout`)** | `0.8` (boomy, loose) | **`3.2`** (tight, punchy) | Bass drum hits stop dead instead of ringing! |
| **Bandwidth (`-3 dB` walls)** | `22 Hz – 32 kHz` | **`~6 Hz – 100+ kHz`** | Extends both bass and treble automatically! |

### What Is "Damping Factor"?

A speaker cone is a heavy paper disc attached to a springy rubber surround.
After a bass drum hits, the cone *wants* to keep vibrating back and forth —
generating a reverse electrical voltage (**back-EMF**) like a tiny bicycle
dynamo!
- If the amp's output impedance **`Rout`** is high (`10 Ω`, zero NFB), that
  back-EMF has nowhere to short out, so the speaker rings and sounds boomy.
- If NFB shrinks **`Rout`** down to `2 Ω` or `0.5 Ω`, the amp acts like a short
  circuit to the speaker's unwanted recoil — **clamping the cone dead still!**

---

## Slow-Motion Freeze-Frame: Follow ONE Musical Note Around the NFB Loop!

Most beginners think feedback sounds like a time-travel paradox (*"Wait — how can the output talk back to the input before the sound comes out?!"*). Electricity travels near the speed of light — millions of times faster than a `1 kHz` sound wave — so the loop settles instantaneously!

Let's freeze time inside our **`12 dB` (`4×`) NFB amp** (`Raw open-loop gain A = 100×`, feedback fraction **`β = 0.03` = `3%`**, so `1 + A·β = 1 + (100 × 0.03) = 4`, final closed-loop gain = `100 ÷ 4 = 25×`) as ONE clean musical note (`Vin = ±0.40 V` peak) plays:

### Frame 1: Total Silence (Idle / Resting State)
No music is entering (`Vin = 0.00 V`):

```text
  Input Grid (in):       No signal yet                     -->  Vin    =   0.00 V
  Speaker Output (spk):  Sitting dead still                -->  Vspk   =   0.00 V
  Feedback at Cathode:   3% of 0.00 V                      -->  Vfb    =   0.00 V
  Net Tube Error:        Vin − Vfb = 0.00 − 0.00           -->  Verror =   0.00 V  (quiet!)
```

### Frame 2: Positive Wave Peak (`Vin = +0.40 V` — Watch Self-Correction in Baby Steps!)
Your musical note pushes Input Grid UP to **`+0.40 V`**:

```text
  Input Grid (in):       Music pushes UP                   -->  Vin    =  +0.40 V
  Speaker Output (spk):  Settles smoothly at 25× (+0.40 V) -->  Vspk   = +10.00 V
  Feedback at Cathode:   RNFB & RTAIL send 3% (0.03) back:
                         0.03 × 10.00 V  =  +0.30 V        -->  Vfb    =  +0.30 V
  Net Tube Error:        Grid MINUS Cathode:
                         +0.40 V − 0.30 V  =  +0.10 V!     -->  Verror =  +0.10 V
  Double-Check Amp:      Raw 100× amp amplifies Verror:
                         100 × (+0.10 V)  =  +10.00 V!     EXACT CLOSED-LOOP MATCH!!
```

**NOW FREEZE AND WATCH THE `4×` DISTORTION MIRACLE!**
Pretend the sloppy raw pentode suddenly adds an ugly **`+1.00 V` distortion lump** at the speaker! Watch what the `4×` loop does in a nanosecond:
```text
  Without NFB:  Full +1.00 V lump blasts straight out to your ears!
  With 4× NFB:  Suppose Vspk only manages to creep UP by +0.25 V (to +10.25 V).
                RNFB immediately reports 3% of +0.25 V (+0.0075 V) back to Cathode!
                Net Verror shrinks by −0.0075 V!
                The 100× amp pulls DOWN by:  100 × (−0.0075 V) = −0.75 V!
                Final error left on speaker: +1.00 V − 0.75 V = ONLY +0.25 V!!  (4× CLEANER!!)
```

### Frame 3: Negative Wave Valley (`Vin = −0.40 V`) — PLUS Bass Drum Stops Dead!
Half a cycle later, Input Grid swings DOWN to **`−0.40 V`**:

```text
  Input Grid (in):       Music pulls DOWN                  -->  Vin    =  −0.40 V
  Speaker Output (spk):  Swings smoothly to                -->  Vspk   = −10.00 V
  Feedback at Cathode:   0.03 × (−10.00 V) = −0.30 V       -->  Vfb    =  −0.30 V
  Net Tube Error:        −0.40 V − (−0.30 V) = −0.10 V     -->  Verror =  −0.10 V
  Double-Check Amp:      100 × (−0.10 V) = −10.00 V!       PERFECT MIRROR!
```

**Now the bass drum stops (`Vin = 0.00 V`), yet the loose paper speaker cone tries to bounce outward, generating `+1.00 V` of unwanted Back-EMF:**

```text
  Input Grid (in):       Song went silent!                 -->  Vin    =   0.00 V
  Speaker Recoil:        Bouncing cone pushes +1.00 V back into speaker wire!
  Feedback at Cathode:   RNFB immediately sends 3% (+0.03 V) to Cathode!
  Net Tube Error:        0.00 V − (+0.03 V) = −0.03 V!     (OPPOSITE sign!)
  Electric Brake:        100× amp fires −3.00 V straight back against the cone!
  Result:                Effective Rout shrinks 4× (10.0 Ω -> 2.5 Ω) and Damping Factor
                         jumps 4× (0.8 -> 3.2) — braking the cone DEAD STILL!!
```

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

1. **Scenario 1 — The Balanced HiFi Sweet Spot (`RNFB = 10 kΩ`, `RTAIL = 330 Ω`, `CPRES = 0`):**
   * **What happens:** Clean flat negative feedback across the whole `20 Hz – 20 kHz` band — slashes distortion `4×`, widens bandwidth, and raises Damping Factor from `0.8` to `3.2`.
   * **What you actually hear:** Tight, crisp bass guitar notes where you can hear every single pluck, silky clear vocals, and zero bloated mud!
2. **Scenario 2 — Guitar Rock Mod: Adding `CPRES = 150 nF` Across `RTAIL` (Turning Up "Presence"):**
   * **What happens:** Above **`3.2 kHz`** (`1 ÷ (2π × 330 Ω × 150 nF)`), `CPRES` shorts the feedback wire toward ground — turning NFB OFF ONLY in the upper treble while keeping `100 Hz` bass tightly damped!
   * **What you actually hear:** Palm-muted low strings stay heavy and punchy like a sledgehammer, while high strings and pick attack suddenly jump forward with shimmering, glassy Marshall crunch!
3. **Scenario 3 — Beginner Mistake: Decreasing `RNFB` Way Too Low (`RNFB = 1 kΩ` → Over `25 dB` of Heavy NFB!):**
   * **What goes wrong:** Pumping excessive NFB around a real iron output transformer eats up all your **Phase Margin** at `50–150 kHz`!
   * **What you actually hear:** Even before full audible howling starts, the amp sounds strangely **sterile, brittle, and harsh** when it clips — or bursts into an invisible `80 kHz` ultrasonic oscillation that makes power tubes run scorching hot for "no reason"!
   * **1-Step Fix:** Keep tube-amp global NFB in the sweet spot (**`6–12 dB`** for guitar amps; **`10–16 dB`** for HiFi), and verify wide `.AC` sweeps out to `200–500 kHz`!
4. **Scenario 4 — The Classic First-Build Horror: Swapping the Two Output Transformer Secondary Wires!**
   * **What goes wrong:** Flipping the transformer leads flips the feedback phase from `180°` (**Negative**) to `0°` (**Positive**)!
   * **What you actually hear:** The nanosecond the tubes warm up, a **deafening ear-splitting motorcycle/boat-horn scream** erupts out of your speaker even with Volume at ZERO!
   * **1-Step Fix:** Power off immediately! Do NOT panic — nothing is ruined! Simply **unsolder and swap the two secondary wires** (or the two primary plate wires on a push-pull transformer) to flip phase by `180°`, and the scream instantly turns into pure silent bliss!

---

## 3. Secret Behind the Guitar "Presence" Knob!

Every classic Marshall and Fender guitar amp has a **Presence** knob — and
beginners are always surprised to learn it is NOT a regular treble filter!

**Presence works by *removing* negative feedback at high frequencies:**
- Put a small capacitor (**`C_pres`, e.g. `100 nF – 220 nF`**) across the NFB
  ground resistor (`R_tail`).
- At **bass and midrange frequencies**, `C_pres` looks like an open circuit →
  full NFB keeps bass tight and controlled.
- At **upper treble (`3 – 10 kHz`)**, `C_pres` shorts the feedback signal to
  ground → NFB disappears ONLY in the highs → the power stage jumps back up
  toward its raw open-loop gain, adding crisp, biting "presence" sparkle!

> **Worked Real-World Example — Vox AC30 (`0 dB` NFB) vs. Marshall JCM800 (`~10 dB` NFB) vs. HiFi (`15–20 dB` NFB):**
> * **Vox AC30 (Zero NFB!):** Raw, wild, chimey, loose interactive feel — the amp breathes with your speaker's resonance!
> * **Marshall / Fender (`6–12 dB` NFB + Presence knob):** Tight, authoritative low-end chunk when palm-muting, plus adjustable upper-mid cut via the Presence knob!
> * **Studio HiFi (`15–20 dB` NFB):** Slashes distortion below `0.2%` and raises Damping Factor high enough to grip modern bookshelf speakers cleanly!
> * *Bonus trick:* Put a **"Resonance / Depth"** cap in *series* with `R_nfb` (blocking NFB ONLY below `100 Hz`), and you get the exact bass-end cousin of the Presence knob — instant massive stadium sub-bass punch!

---

## 4. Warning: Backward Transformer Wires = Instant Howling!

Notice the word **Negative** in Negative Feedback! Your output transformer's
secondary winding has two wires (`0 Ω` ground and `8 Ω` hot).
- Wired the **right way**, feedback subtracts errors (`180°` out of phase) →
  rock-solid, clean audio.
- Swap those two transformer leads by accident and feedback **adds** to the
  input (**Positive Feedback**) → the amp turns into a deafening siren/oscillator
  the instant you turn it on! (Every amp builder does this at least once — the
  fix is simply swapping the two primary or secondary transformer leads!)

Even with the right polarity, **too much NFB (`> 20 dB`)** around a real
output transformer can run out of **Phase Margin** at ultrasonic frequencies
(`50 – 150 kHz`), causing a sharp high-frequency peak or hidden ultrasonic
oscillation. Real HiFi amps usually stop around **`10 – 16 dB`** of global NFB!

---

## 5. Guided Exercises in Interactive Lab 6

Open [tube-nfb-damping-lab.html](../../interactive/tube-nfb-damping-lab.html)
and try all four stories:

1. **Zero NFB (`Story 1`):** Watch the raw pentode's bass cone swing back and
   forth for 4+ cycles (`DF = 0.8`, `THD = 6.0%`). That loose, raw feel is why
   vintage zero-NFB amps like the Vox AC30 sound livelier and looser!
2. **Sweet HiFi NFB (`Story 2`):** Apply `12 dB` NFB (`R_nfb = 10 kΩ`). Watch
   THD drop `4×` (`6.0% → 1.5%`), the Bode line stretch ruler-flat across the
   entire audio band, and the speaker cone stop almost immediately!
3. **Guitar Presence Knob (`Story 3`):** Keep NFB on and crank **`C_pres`** up
   to `150 nF`. Watch the Bode curve stay tight in the bass while rising smoothly
   at `3 – 10 kHz`!
4. **Backward Transformer Wires (`Story 4`):** Toggle **Polarity** to
   **POSITIVE**. Watch the loop ignite into violent red oscillation — and see
   why checking phase polarity in SPICE `.AC` saves your speakers in hardware!

---

## 6. Run It Yourself in SPICE (Global NFB + Presence Loop)

You can drop a feedback resistor `RNFB` and Presence cap `CPRES` straight onto
any multi-stage tube amplifier netlist in SpiceSharpParser (for a full worked
Push-Pull HiFi example, see
[tube-push-pull-hifi-amplifier.cir](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/tube-push-pull-hifi-amplifier.cir)):

```spice
Global Negative Feedback + Guitar Presence loop (runnable .AC check!)
* Open-loop amp model: 40 dB (100x) gain, 10 Ohm pentode Rout into 8 Ohm speaker
VIN in 0 AC 1
EAMP raw 0 in k_drv 100
ROUT raw spk 10
RLOAD spk 0 8

* Global NFB divider + Guitar Presence cap from speaker back to cathode (k_drv)
RNFB  spk    k_drv  10k     ; Lower RNFB = stronger NFB (more damping, less THD)
RTAIL k_drv  0      330     ; Sets feedback factor beta = 330 / (10k + 330)
CPRES k_drv  0      150n    ; Guitar Presence cap: lifts treble above ~3.2 kHz!

* Always check ultrasonic behavior with a wide .AC sweep up to 200 kHz:
.AC DEC 30 10 200k
.MEAS AC gain_100hz FIND VDB(spk) AT=100
.MEAS AC gain_8khz FIND VDB(spk) AT=8k
.PRINT AC VDB(spk) VP(spk)
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

Every single line of the runnable NFB + Presence netlist above explained in plain kitchen-table English:

```text
Line 1:  Global Negative Feedback + Guitar Presence loop (runnable .AC check!)
         -> Title line naming our simulation.

Line 2:  * Open-loop amp model: ...
         -> Any line starting with "*" is a friendly human comment — SPICE ignores it!

Line 3:  VIN in 0 AC 1
         -> Our 1 V AC test signal feeding the amp's input wire "in" relative to Ground "0".

Line 4:  EAMP raw 0 in k_drv 100
         -> A Voltage-Controlled Voltage Source ("E") modeling the entire tube amp cleanly!
            Look at its 4 wires: it measures the DIFFERENCE between Input Grid ("in") and
            Driver Cathode ("k_drv"), multiplies (V(in) − V(k_drv)) by 100×, and puts that
            boosted signal on node "raw"! Notice how feeding voltage to "k_drv" AUTOMATICALLY
            subtracts from "in" — that's Negative Feedback in 1 single line!

Line 5:  ROUT raw spk 10
         -> Models a raw pentode's loose 10 Ω output impedance sitting between "raw" and speaker "spk".

Line 6:  RLOAD spk 0 8
         -> Our 8 Ω loudspeaker load connected from "spk" down to Ground "0".

Line 7:  RNFB spk k_drv 10k
         -> THE global feedback wire! A 10 kΩ resistor carrying a tiny taste of real speaker voltage
            ("spk") backward all the way to the driver cathode ("k_drv").

Line 8:  RTAIL k_drv 0 330
         -> 330 Ω cathode ground resistor forming a voltage divider with RNFB:
            beta = 330 ÷ (10,000 + 330) = 0.03195 (~3.2% of speaker voltage reaches k_drv!).

Line 9:  CPRES k_drv 0 150n
         -> Our 150 nF Guitar Presence capacitor wired in parallel with RTAIL!
            At 100 Hz bass, its reactance is giant (10.6 kΩ — invisible next to 330 Ω -> full NFB!).
            At 8,000 Hz treble, its reactance shrinks to just 133 Ω — shorting away NFB so treble rises!
            Its corner frequency: 1 ÷ (2π × 330 × 150n) = 3,215 Hz (~3.2 kHz)!

Line 10: .AC DEC 30 10 200k
         -> Sweeps frequency from 10 Hz all the way up to 200,000 Hz (ultrasonic safety check!),
            testing 30 points per decade so any dangerous high-frequency peak shows up immediately!

Line 11: .MEAS AC gain_100hz FIND VDB(spk) AT=100
         -> Automatically measures speaker gain in decibels (VDB) at deep 100 Hz bass (full NFB!).

Line 12: .MEAS AC gain_8khz FIND VDB(spk) AT=8k
         -> Automatically measures speaker gain in dB at crisp 8 kHz treble — proving Presence boosts highs!

Line 13: .PRINT AC VDB(spk) VP(spk)
         -> Prints both Gain in dB ("VDB") AND Phase angle in degrees ("VP") across the sweep.

Line 14: .END
         -> End of netlist — run the sweep!
```

</details>

---

## 7. Quick Junior FAQ

- **If NFB cuts distortion and tightens bass, why don't all guitar amps use `20 dB` of NFB?**
  Because guitar players *like* speaker interaction and smooth gradual breakup!
  Heavy NFB keeps an amp super clean right up until it hits the power rail, and
  then clips suddenly and harshly. Most classic guitar amps use `0 dB` (Vox AC30,
  Tweed Deluxe) or mild `4 – 8 dB` (Marshall Plexi, Fender Blackface).
- **What is the difference between Local NFB (Lab 1) and Global NFB (Lab 6)?**
  In [Lab 1](tube-self-bias-junior-guide.md), leaving `CK` off creates **local
  feedback** around *one* tube — it cleans up that single tube, but cannot fix
  the output transformer or lower speaker output impedance. **Global NFB** wraps
  around the *entire* amp including the output transformer, fixing transformer
  roll-off and clamping the speaker cone!
- **How do I check stability before building a tube amp with NFB?**
  Run a SPICE `.AC` sweep from `10 Hz` all the way to `500 kHz` (not just `20 kHz`!).
  If you see a tall sharp spike (`+4 dB` or more) around `50 – 150 kHz`, reduce
  NFB slightly or add a small `47 – 100 pF` phase-lead capacitor in parallel
  with `R_nfb`!

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — if NFB makes the amp `4×` QUIETER (`100× → 25×` gain), does it make my `50 W` amp only put out `12.5 W`?!"**
   **NO! Awesome question!** Maximum wattage stays **100% the full `50 W`!** All NFB changes is *how far you turn the Volume knob* to reach `50 W` (for example, turning Volume to `6` instead of `3`)! You didn't lose a single watt of muscle — you just traded extra sensitivity for `4×` cleaner, tighter sound!
2. **"Why does putting feedback onto an earlier tube's CATHODE subtract it instead of adding it?"**
   Remember **Lab 1**! A tube only cares about `Vgk = V(Grid) − V(Cathode)`! When a positive speaker wave returns through `RNFB` and pushes the driver's **Cathode UP** in the exact same direction as the input Grid, the difference `Grid − Cathode` **shrinks**! Pushing the Cathode up is built-in subtraction!
3. **"Wait — why does a raw pentode (`EL34` / `EL84`) have such a weird, high `10 Ω` output impedance while a triode (`300B`) doesn't?"**
   Because a pentode's screen grid shields the plate so strongly that plate current barely cares about plate voltage (giving pentodes huge internal plate resistance `rp` — `15 kΩ–40 kΩ` — which reflects through the transformer as `~10 Ω–25 Ω` at the speaker!). A triode like a `300B` has tiny `rp` (`~700 Ω`), giving natural damping even with `0 dB` NFB!
4. **"How does adding a tiny `47–100 pF` capacitor across `RNFB` stop high-frequency howling?"**
   That tiny capacitor is invisible to `20 Hz – 20 kHz` audio — **but** at dangerous `100 kHz` ultrasonic frequencies, it bypasses `RNFB` slightly and advances the phase angle (**phase lead!**), restoring healthy Phase Margin so the loop stays rock-solid instead of ringing!
5. **"Wait — what if I turn a guitar amp's Presence knob to `10` AND turn its Treble knob to `10`? Aren't they doing the same thing?"**
   Not quite! Your **Treble** knob sits in the *preamp* tone stack (Lab 4), shaping tone BEFORE overdrive/power tubes; your **Presence** knob sits inside the *power amp's* NFB loop, changing how the **power tubes and speaker interact** at `3–10 kHz` — giving an unmistakable open, 3D "air and bite" you can't get from a preamp Treble knob alone!
6. **"Can NFB fix an amp that is already clipping flat against its `250 V` power supply rail?"**
   No! Once the power tubes are slammed `100%` wide open or `100%` shut off, the loop runs out of spare voltage to correct anything — which is why heavy-NFB amps stay razor-clean right up to `99%` of max volume and then suddenly snap into harsh clipping when pushed past `100%`!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Guess first before checking the answers!

1. **Puzzle 1:** A raw tube amp has `THD = 8.0%`, `Rout = 12.0 Ω`, and open-loop gain `80×`. You wire a global NFB loop with feedback factor `(1 + A·β) = 4` (`12 dB` NFB). Predict the new Gain, new THD, new `Rout`, and new Damping Factor into an `8 Ω` speaker!
   * **Answer:** Divide ALL THREE by `4`:
     * Gain = `80 ÷ 4 = 20×`!
     * THD = `8.0% ÷ 4 = 2.0%`!
     * `Rout` = `12.0 Ω ÷ 4 = 3.0 Ω`!
     * Damping Factor = `8 Ω ÷ 3.0 Ω = 2.67` (up `4×` from `0.67`!)
2. **Puzzle 2:** You want **STRONGER** negative feedback (tighter bass, lower distortion). Should you make `RNFB` **LARGER** (`22 kΩ`) or **SMALLER** (`4.7 kΩ`)?
   * **Answer:** **SMALLER (`4.7 kΩ`)!** A smaller `RNFB` lets a *bigger* fraction (`β`) of the speaker voltage flow back to the driver cathode — creating stronger correction! (Infinite `RNFB` = open wire = ZERO feedback!)
3. **Puzzle 3:** You finish wiring your brand-new tube amp, flip the power switch, and it immediately blasts a terrifying, nonstop loud squeal even with nothing plugged in! Before tearing the whole amp apart, what is the #1 simplest 30-second test to prove whether your NFB polarity is backwards?
   * **Answer:** **Temporarily disconnect one leg of `RNFB`!** If the howling vanishes into dead silence the instant `RNFB` is lifted, your NFB wiring was `100%` backwards (Positive Feedback!) — simply swap the two output transformer secondary (or push-pull primary) wires and reconnect `RNFB`!
