# Lab 6 Guide: Global Negative Feedback (NFB), Damping Factor & Guitar "Presence"

[Open Interactive Lab 6](../interactive/tube-nfb-damping-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 5 Guide](tube-coupling-bandwidth-junior-guide.md) · [Lab 7 Guide →](tube-phase-splitter-junior-guide.md)

**A raw pentode output stage (like an `EL34` or `KT88`) has two awkward quirks:
it produces around `6%` distortion AND its output impedance is weirdly high
(`~10 Ω` into an `8 Ω` speaker), letting the speaker cone wobble freely like a
loose trampoline.**

How do classic HiFi amps — and legendary Marshall/Fender guitar amps — tame a
wild power stage using **one single resistor**? They run a tiny slice of the
speaker output *backward* to an earlier tube's cathode! That loop is **Global
Negative Feedback (NFB)**.

> **Play while you read!** Open the offline
> [Lab 6 Interactive Animation](../interactive/tube-nfb-damping-lab.html) to
> dial `R_nfb`, turn up the guitar **Presence** capacitor, watch the bass
> speaker cone stop ringing, and see what happens if you wire the transformer
> backward!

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

![Lab 6 plot comparing open-loop, 12 dB flat HiFi negative feedback, and guitar Presence boost on the left, alongside damped versus ringing bass speaker cone motion on the right.](../figures/tube-lab-nfb-damping-plot.svg)

![Lab 6 schematic showing global negative feedback from the 8-ohm speaker tap through Rnfb back to the driver cathode with a Presence bypass cap.](../figures/tube-lab-nfb-damping-diagram.svg)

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

Open [tube-nfb-damping-lab.html](../interactive/tube-nfb-damping-lab.html)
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
[tube-push-pull-hifi-amplifier.cir](../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/tube-push-pull-hifi-amplifier.cir)):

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
