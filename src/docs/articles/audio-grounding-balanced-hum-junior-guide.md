# Audio Cables, Ground Loops, Balanced XLR & Hum Hunting: A Junior Guide & Interactive Lab

You finish building a clean amplifier or connecting your audio interface to your studio monitors, flip the power switch, and hear it immediately: **`BZZZZZZZZZZ!`** — a relentless **`50 Hz` or `60 Hz` hum** (or `100/120 Hz` buzz).

Hum and cable tone-loss frustrate almost every beginner, yet they are **not black magic**. They obey three simple, rock-solid rules of Ohm's law, magnetic loops, and capacitance. Once you know how **Balanced XLR cables**, **Star Grounding**, and **Low-Z Buffers** work, you can track down and eliminate hum in minutes — **safely**.

> [!CAUTION]
> **NEVER lift, tape over, or cut off the 3rd safety-earth prong on a wall plug to cure a ground loop!** That ground pin is what trips the circuit breaker if a hot mains wire ever touches the metal chassis. Lifting it can make your guitar strings or amp case **lethal**. Always break audio ground loops on the **signal cable** (via an isolation transformer / DI box with a ground-lift switch), never on the mains power cord!

> **Interactive workbench:** Open [audio-grounding-hum-lab.html](../interactive/audio-grounding-hum-lab.html) (works 100% offline) to watch **Balanced XLR phase cancellation** erase `60 Hz` hum, see how **resistor tolerance ruins CMRR**, test **Daisy-Chain vs. Star Grounding**, and hear/see how **long guitar cables steal treble**!

![Unbalanced Ground Loop vs Balanced XLR and Star Grounding Diagram](../figures/audio-grounding-balanced-diagram.svg)

---

## If You're Still Confused, Start With These Six Sentences

1. **Hum and buzz are usually wiring problems, not "bad tone."** A ground loop
   happens when two pieces of gear connect to ground through two different
   paths and a small mains-frequency voltage difference drives current through
   the shield.
2. **An unbalanced cable carries the signal on one wire referenced to ground.**
   The shield blocks some electric noise, but any voltage difference between
   the two ends' grounds appears directly in series with your audio.
3. **A balanced XLR cable sends the signal on two wires with opposite phase.**
   The receiver subtracts the two wires, so the wanted signal doubles while
   noise picked up equally on both wires cancels — that is common-mode
   rejection (`CMRR`).
4. **Star grounding keeps noisy currents out of sensitive signal ground.**
   Power-supply return currents, speaker returns, and preamp signal ground meet
   at one planned reference point instead of sharing a daisy-chained wire.
5. **Long guitar cables also act as low-pass filters.** The cable capacitance
   (`~100 pF/m`) forms an RC low-pass with the pickup's source impedance,
   rolling off treble; a buffer or lower-capacitance cable preserves highs.
6. **Diagnose systematically:** unplug inputs, short the input jack, swap
   cables, separate power amps from preamps, and compare `50/60 Hz` hum with
   `100/120 Hz` ripple. Never lift the mains safety earth to "fix" hum.

### What This Lab Is NOT

- **Not "ground is always 0 V everywhere."** Wires have resistance and
  inductance; mains-frequency currents create small voltage drops between
  outlets and chassis.
- **Not "balanced cables magically improve tone."** They reject common-mode
  noise and allow long runs; they do not fix a bad source, pickup, or speaker.
- **Not "lift the ground pin."** Defeating safety earth can make the chassis
  live and is dangerous; use proper isolation, balanced connections, or a DI.
- **Not only a cable problem.** Hum can come from power-supply ripple, heater
  wiring, fluorescent dimmers, USB/computer noise, or a ground loop inside the
  chassis.
- **Not "more shielding always fixes it."** Shielding helps electric fields,
  but magnetic hum from transformers needs distance, orientation, or humbucking
  coils.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Hum and dull cable tone feel like haunted-house curses when you're new to audio — until you picture **four everyday scenes right at your kitchen table**:

1. **What Is a Ground Loop? (Two Floors at Slightly Different Heights!):**
   In electronics, `"0 V Ground"` is supposed to be a dead-flat floor that every piece of gear agrees on. Now plug your computer into Wall Outlet A and your studio speakers into Wall Outlet B across the room. Because your house wiring carries tiny stray currents from lights and appliances, Outlet A's ground might sit at `0.000 V` while Outlet B's ground wobbles at `0.015 V` (`60 Hz` wall power wiggle!). When you plug an **unbalanced `RCA` or guitar cable** between them, the outer copper braid touches **both** floors. Current immediately rushes through the braid trying to equalize them — putting `15 mV` of `60 Hz` hum right onto the *same* wire your music uses as its reference! Your speaker amp has NO way to tell that `60 Hz` hum apart from a real bass guitar!
2. **How Does a Balanced `XLR` Cable Erase Hum? (The Mirror-Twin Secret!):**
   A balanced cable fires the outer shield from doing audio work — now the shield is **ONLY** an outer raincoat! Inside the cable sit **two tightly twisted inner wires**: **Hot (`+`)** carries your normal song (`+1.0 V`), and **Cold (`−`)** carries an exact upside-down twin (`−1.0 V`). When `60 Hz` hum sneaks in from a dimmer switch, it pushes BOTH tightly twisted wires up by the exact same `+0.5 V`. At the mixer input, a simple subtractor computes **`Hot MINUS Cold`**:
   `(+1.0 V + 0.5 V) − (−1.0 V + 0.5 V) = +1.0 − (−1.0) + 0.5 − 0.5 = +2.0 V + 0.0 V`!
   Your song **DOUBLES**, and the `60 Hz` hum **erases itself completely!**
3. **Why Does Star Grounding Stop Inside-the-Box Buzz? (The Shaky Porch Plank!):**
   Imagine a `250 lb` bodybuilder (your `2 A` power amp) doing jumping jacks on one end of a flimsy wooden plank (`0.2 Ω` shared ground wire), while a jeweler (your tiny `10 mV` preamp) tries to hold a needle steady at the other end of that **exact same plank** — the jeweler's hand bounces wildly! **Star Grounding** simply gives the bodybuilder his OWN plank bolted directly to one solid concrete pillar (**the Star Point**), and gives the jeweler a SEPARATE plank bolted to that same pillar. Now the bodybuilder can jump all day and the jeweler's hand moves **`0.000 mm`**!
4. **Why Does a `50 ft` Guitar Cable Steal Your Sparkle? (Coffee Straw Filling a Pool!):**
   Every shielded audio cable has a center wire wrapped closely by a grounded copper braid with thin plastic in between — which turns the cable itself into a long **capacitor** (`~30 pF` per foot = `1,500 pF` for `50 ft`)! A low-impedance studio microphone (`150 Ω`) fills that tiny capacitor effortlessly like a firehose filling a thimble. A passive guitar pickup (`10,000 Ω` + `3 H` coil) is a **tiny coffee straw** — fast `6 kHz` treble wiggles drain away into the cable's capacitance long before they ever reach your amp! Adding a simple **Unity Buffer** turns that coffee straw into a firehose so your sparkle survives any cable length!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every single grounding, cabling, and hum-hunting term in this guide decoded into plain human words:

| Symbol or Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **Unbalanced (`RCA`, `TS` 1/4")** | A **2-wire** cable (center Signal + outer Shield). The shield has to act as BOTH noise armor AND the audio `0 V` return wire — easy target for hum! | Using the same garden hose for clean drinking water AND muddy runoff. |
| **Balanced (`XLR`, `TRS` 1/4")** | A **3-wire** cable (**Pin 1 Shield**, **Pin 2 Hot `+`**, **Pin 3 Cold `−`**) carrying mirror-opposite copies of audio so hum cancels out at the receiver! | Twin messengers carrying opposite halves of a secret code across a noisy crowd. |
| **Ground Loop** | An accidental closed circle of ground wiring between two wall outlets or boxes that lets `50/60 Hz` wall hum circulate right through your audio shield! | Two rooms with uneven floors connected by a pipe — water (hum current) flows nonstop between them! |
| **Common-Mode (`V_hum`)** | Any unwanted noise/hum that shows up **identically** (same size, same direction) on BOTH `Hot` and `Cold` wires. | Wind pushing BOTH runners sideways by the exact same amount. |
| **Differential (`V_sig`)** | Your real music signal — equal and **opposite** on `Hot (+)` vs `Cold (−)`. The receiver amplifies ONLY the *difference*! | Two kids pulling opposite ends of a rope while ignoring the wind blowing them both left! |
| **`CMRR` (`dB`)** | **Common-Mode Rejection Ratio** — how many decibels quieter a balanced input makes hum compared to music! `66 dB` = hum shrunk by **`2,000×`**! | Soundproof rating of noise-canceling headphones (`66 dB` = dead silent!). |
| **Resistor Tolerance (`5%` vs `0.1%`)** | How closely a resistor's *real* Ohms match its printed label! In a 4-resistor balanced input, even a `5%` mismatch ruins `CMRR` down to `32 dB`! | Two balance scales: sloppy plastic toy (`5%`) vs. precision goldsmith scale (`0.1%`). |
| **`INA134`** | A famous `$3` studio receiver chip with four **laser-trimmed `0.01%`** internal resistors that effortlessly achieves `~90 dB` `CMRR`! | Buying a factory-calibrated precision scale instead of hand-matching resistors! |
| **Daisy-Chain vs. Star Ground** | **Daisy-Chain:** chaining power amp + preamp grounds along one shared wire (causes huge ground bounce!). **Star Ground:** giving each stage its own private wire meeting at **one** central Star Point! | One shared shaky plank (Daisy-Chain) vs. separate solid spokes bolted to one hub (Star)! |
| **Ground Bounce (`I × R`)** | Unwanted voltage created when big power-amp current (`2 A`) flows through tiny wire resistance (`0.2 Ω` → `400 mV` bounce!). | A heavy truck shaking the road underneath a nearby table! |
| **`50/60 Hz` vs `100/120 Hz` vs `SMPS`** | **`50/60 Hz`** (smooth low hum) = wall AC ground loop / magnetic pickup. **`100/120 Hz`** (raspy, 1 octave up) = rectified power-supply ripple. **`1–8 kHz` whine** = digital USB / switching power supply! | Pitch fingerprint: smooth bass hum = loop; angry raspy buzz = power supply; mosquito whine = digital USB! |
| **DI Box / Isolation Transformer (`Ground Lift`)** | Uses a tiny audio transformer (magnetic coils with NO metal wire touching!) to safely break an audio ground loop while BOTH wall cords keep their life-saving 3rd safety prong! | Passing a note through a glass window — the message gets across, zero electrical ground loop passes! |
| **Cable Capacitance (`pF/ft`)** | Hidden capacitance between center wire and shield (`~30 pF/ft` = `100 pF/m`). **`1 pF`** = `0.000000000001` Farad — tiny, yet enough to kill guitar treble! | A stretchy sponge lining the inside of a pipe that absorbs fast water pulses! |
| **Source Impedance (`Z_out`)** | Internal Ohms of whatever feeds the cable (`150 Ω` pro mic/buffer vs. `10 kΩ + 3 H` passive guitar pickup!). | Firehose (`150 Ω`) vs. tiny coffee straw (`10 kΩ`)! |
| **Humbucker vs. Single-Coil** | **Single-coil** (Strat) acts like one magnetic antenna (picks up `60 Hz` lamp hum!). **Humbucker** wires TWO opposite-wound coils together so magnetic hum cancels out just like balanced `XLR`! | One microphone picking up room noise vs. two noise-canceling coils erasing hum! |
| **`.AC LIN` & `E_PRE_D`** | **`.AC LIN 5 50 70`** sweeps evenly in straight linear steps (`50, 55, 60, 65, 70 Hz`) right across hum! **`E_PRE_D`** is a SPICE Voltage-Controlled Voltage Source (`20×` ideal preamp!). | Zooming in tightly with a magnifying glass right at `60 Hz` or `120 Hz`! |

</details>

---

## Visual Summary: How to Read the Hum & Cable Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Unbalanced vs. balanced and star-ground diagram](../figures/audio-grounding-balanced-diagram.svg) | Unbalanced ground loop, balanced XLR differential path, and star grounding | Trace the noise current loop on the left; then see how the balanced receiver subtracts equal noise on the two signal wires; then follow the star-ground returns meeting at one point. |
| [CMRR and cable treble plot](../figures/audio-cmrr-cable-loss-plot.svg) | Balanced `CMRR` versus frequency and guitar-cable capacitance treble loss | Left: higher `CMRR` (dB) means more common-mode noise rejection; it typically falls at high frequency. Right: read frequency horizontally and level vertically — longer/higher-capacitance cable moves the treble roll-off lower. |

**How to read the cable-loss curves:** each curve is a low-pass filter formed
by source impedance and cable capacitance. The `−3 dB` point moves down as
capacitance increases, so a `5 m` cable with a passive guitar can sound duller
than a `2 m` cable or a buffered signal. **How to read the CMRR plot:** CMRR is
the ratio of wanted differential gain to unwanted common-mode gain; `60 dB`
means common-mode noise is reduced by `1000×`. Balanced wiring works best when
the two signal legs and the receiver's input impedances are well matched.

---

## 1. Why Unbalanced Cables Hum — and How Balanced XLR Erases It

### Unbalanced Cables (`RCA` & Guitar `TS` 1/4")
An unbalanced cable has only **two conductors**: a center **Signal** wire and an outer braided **Shield/Ground** wire. Here is the fatal flaw: **the shield has to do two jobs at once** — it blocks radio interference *and* acts as the `0 V` return reference for your audio.

When two AC-powered boxes (say, your PC and your studio monitors) are plugged into different wall outlets, their chassis grounds can sit a few millivolts apart. That tiny voltage drives a `50/60 Hz` loop current right down your cable shield. By Ohm's law ($V_{\text{hum}} = I_{\text{loop}} \cdot R_{\text{shield}}$), that hum voltage lands directly in series with your music — and the receiving amplifier **cannot tell the hum apart from the audio**!

### Balanced Cables (`XLR` & `TRS` 1/4")
A balanced cable uses **three conductors**:
1. **Pin 1 (`Shield`):** Protective outer screen — carries **zero audio signal**!
2. **Pin 2 (`Hot +`):** Carries the normal audio waveform ($+V_{\text{sig}}$).
3. **Pin 3 (`Cold −`):** Carries an exact upside-down mirror copy ($-V_{\text{sig}}$).

As the `100 ft` stage snake runs past lighting dimmers and power cords, the exact same `60 Hz` hum ($+V_{\text{hum}}$) gets induced onto **both** tightly twisted wires (`Hot` and `Cold`). At the mixer's differential receiver, an op-amp subtracts `Cold` from `Hot`:

$$V_{\text{out}} = (\underbrace{+V_{\text{sig}} + V_{\text{hum}}}_{\text{Hot}}) - (\underbrace{-V_{\text{sig}} + V_{\text{hum}}}_{\text{Cold}}) = 2V_{\text{sig}} + \mathbf{0}$$

The music **doubles (`+6 dB`)**, while the hum **cancels to zero!**

> **Everyday Intuition — The Noise-Cancelling Secret Inside Every XLR Mic Cable:**
> Picture two runners (`Hot` and `Cold`) carrying opposite halves of a secret number (`+5` and `−5`) across a windy bridge where the wind pushes **both** runners sideways by `+2` (making them `+7` and `−3`). At the finish line, the mixer subtracts Runner B from Runner A: `(+7) − (−3) = +10` — **the `+2` wind vanished completely**, and the secret signal doubled!
>
> **Worked Example — Why a Cheap `20 ft` Unbalanced Cable Buzzes Behind Your Desk:**
> Your PC (Outlet A) and studio monitor (Outlet B) sit `15 mV` apart in ground potential. That tiny difference drives `30 mA` of `60 Hz` hum current through your `0.5 Ω` RCA shield (`30 mA × 0.5 Ω = 15 mV` of hum!). On a `316 mV` (`−10 dBV`) consumer cable, `15 mV` of `60 Hz` hum is only **`26 dB` below the music** — an unmistakable loud drone! Switching to a **Balanced TRS/XLR cable** (with `66 dB` CMRR) knocks that exact `15 mV` hum down to **`0.007 mV` (dead silent!)**.

### The Secret Behind Real-World `CMRR`: Matched Resistors!
How well a balanced input rejects hum is called its **Common-Mode Rejection Ratio (`CMRR`)**, measured in decibels (`dB`). In a simple 4-resistor op-amp differential receiver, even a tiny resistor mismatch lets hum leak right through:

| Resistor Tolerance | Worst-Case `CMRR` | Hum Left Over (from `100 mV` Hum) | Verdict |
| --- | --- | --- | --- |
| **`5%` carbon film** | `~32 dB` | `2.44 mV` | Audible hum in quiet rooms |
| **`1%` metal film** | `~46 dB` | `0.50 mV` | Okay for line-level DIY |
| **`0.1%` precision / `INA134` IC** | **`~66–90 dB`** | **`≤ 0.05 mV`** | Dead-silent studio standard! |

![Balanced CMRR and Guitar Cable Capacitance Treble Loss Plot](../figures/audio-cmrr-cable-loss-plot.svg)

---

## 2. Inside the Chassis: Daisy-Chain Ground vs. Star Grounding

Even inside a single amplifier box with zero external cables, bad ground wiring can create roaring **`100/120 Hz` buzz**.

* **The Mistake (Daisy-Chain Ground):** You run a thin ground wire from the **power supply** → **power amp** → **preamp** → **input jack**. Now the power amp's heavy `2 A` charging pulses flow through the *same* `0.2 Ω` copper track that the tiny `10 mV` preamp uses as its `0 V` reference! That creates $2\text{ A} \times 0.2\text{ }\Omega = 400\text{ mV}$ of dirty ground bounce right at the preamp input.
* **The Fix (Star Grounding):** Give every subsystem (power supply capacitors, power amp, preamp, input jack) its **own separate return wire** meeting at **one single physical Star Point** (usually the main filter capacitor's negative terminal). Now high power-amp currents stay locked in their own private loop and never share a single millimeter of wire with the sensitive input stage!

---

## 3. Why Long Guitar Cables Steal Your Treble (The `RC` Tone-Suck)

Why can a pro microphone send audio cleanly down a **`300 ft` XLR cable** without losing any sparkle, while a passive electric guitar loses noticeable treble on just a **`25 ft` cable**?

It is NOT because guitar cables are "bad" — it is **Source Impedance (`Z_out`) × Cable Capacitance (`C_cable`)**:
* Every shielded audio cable acts like a capacitor of roughly **`30 pF per foot`** (`~100 pF/m`). A `20 ft` cable adds **`600 pF`**, and a coiled `50 ft` cable adds **`1,500 pF`**.
* A **low-impedance microphone or buffered pedal (`Z_out = 150 Ω`)** driving `1,500 pF` puts its `-3 dB` treble cutoff at **`707 kHz`** — 35× above human hearing!
* A **passive electric guitar pickup** has huge source impedance (**`10 kΩ` resistance + `3 H` inductance**). Paired with `1,500 pF` of cable capacitance, it forms a resonant **`RLC` low-pass filter** peaking way down at **`2.4 kHz`** and nosediving above **`3 kHz`**!
* **The Fix:** Put a simple **Unity Buffer** (an op-amp or JFET emitter/source follower with `Z_in = 1 MΩ`, `Z_out = 100 Ω`) right at the start of your pedalboard! That isolates the pickup from the long cable run back to your amp.

---

## 4. The 5-Step Junior Hum-Hunting Checklist

1. **Listen to the pitch:**
   * **`50 Hz` or `60 Hz` (deep, smooth hum):** Almost always a **ground loop** or magnetic induction into an unshielded cable/guitar pickup.
   * **`100 Hz` or `120 Hz` (raspy buzz, an octave higher):** **Power-supply ripple** (bad filter cap or daisy-chained rectifier ground trace).
   * **High-pitched whine (`1 kHz–8 kHz`):** Digital USB power noise or un-isolated switching power supply (`SMPS`) sharing ground with analog audio.
2. **Unplug the input cable at the amp.** If the hum vanishes immediately, your amplifier is fine — the hum is coming from the cable or upstream source!
3. **Plug both boxes into the exact same wall power strip.** Minimizing the AC ground-loop area often drops hum by `10–20 dB` instantly.
4. **Switch from unbalanced `RCA/TS` to Balanced `XLR/TRS`.**
5. **Insert a passive Audio Isolation Transformer / DI Box (`Ground Lift` switch on the audio line).** This breaks the DC ground loop galvanically while keeping both boxes safely earthed at the wall!

---

## Slow-Motion Freeze-Frame: Follow ONE Hum Wave & ONE Buzz Pulse Pin-by-Pin!

Let's freeze time and trace **BOTH** Lab 1 (how a `5%` resistor leaks `60 Hz` hum through a Balanced XLR receiver while a `0.1%` resistor crushes it!) AND Lab 2 (how Star Grounding erases `8.00 V` of `120 Hz` buzz with one single wire move!) using tiny baby-step arithmetic!

### Trace A: Lab 1 Balanced Differential Receiver Fighting `1.000 V` Peak `60 Hz` Hum

```text
                        R1 = 10.0 kΩ              R2 = 10.0 kΩ
V_HUM (+1.000 V) ──┬───[ 10.0 kΩ ]───( inv_n )───[ 10.0 kΩ ]───( bal_out )
                   │                     │
                   │                  (−) Op-Amp ──▶ bal_out!
                   │                  (+)
                   └───[ 10.0 kΩ ]───( noninv_n )───[ R4 ]─── GND (0 V)
                        R3 = 10.0 kΩ
```

1. **Freeze-Frame (a) — Silence / Zero Hum (`V_hum = 0.000 V`):**
   * No hum on the cable → `noninv_n = 0.000 V`, `inv_n = 0.000 V`, `bal_out = 0.000 V`.
2. **Freeze-Frame (b) — Positive `60 Hz` Hum Peak (`V_hum = +1.000 V` hitting BOTH `Hot` and `Cold` equally!):**
   * **First test PERFECT matched resistors (`R4 = 10.000 kΩ`, `0.0%` error):**
     1. Bottom voltage divider (`R3 = 10k`, `R4 = 10k`):
        `V(noninv_n) = +1.000 V × 10k ÷ (10k + 10k) = +1.000 V × 0.5000 =` **`+0.5000 V`**.
     2. Op-Amp Golden Rule #2 holds `inv_n` equal to `noninv_n`: `V(inv_n) =` **`+0.5000 V`**.
     3. Current flowing through `R1 = 10k`:
        `I_R1 = (+1.000 V − 0.5000 V) ÷ 10,000 Ω = +0.5000 V ÷ 10,000 Ω =` **`+0.0500 mA`**.
     4. All `+0.0500 mA` flows straight through `R2 = 10k`, dropping `0.00005 A × 10,000 Ω = +0.5000 V`!
     5. Subtract that drop from `inv_n`:
        `V(bal_out) = +0.5000 V − 0.5000 V =` **`0.0000 V`!! (100% ERASED!)**
   * **Now watch ONE cheap `5%` resistor (`R4 = 10.500 kΩ`) let hum sneak right through!**
     1. Bottom voltage divider (`R3 = 10.0k`, `R4 = 10.5k`):
        `V(noninv_n) = +1.000 V × 10.5 ÷ (10.0 + 10.5) = 10.5 ÷ 20.5 =` **`+0.5122 V`** (shifted up by `+12.2 mV`!).
     2. Op-Amp locks `V(inv_n) =` **`+0.5122 V`**.
     3. Current flowing through `R1 = 10.0k`:
        `I_R1 = (+1.000 V − 0.5122 V) ÷ 10,000 Ω = 0.4878 V ÷ 10,000 Ω =` **`+0.04878 mA`**.
     4. Drop across `R2 = 10.0k`: `0.00004878 A × 10,000 Ω =` **`0.4878 V`**.
     5. Subtract from `inv_n`:
        `V(bal_out) = +0.5122 V − 0.4878 V =` **`+0.0244 V` (`24.4 mV`!!)** — matching SPICE's exact `24.4 mV` (`32.3 dB` CMRR)!
   * **Now upgrade `R4` to a `0.1%` precision metal-film resistor (`R4 = 10.010 kΩ`):**
     1. `V(noninv_n) = 10.01 ÷ 20.01 = +0.50025 V`.
     2. Drop across `R2` = `1.000 − 0.50025 = 0.49975 V`.
     3. `V(bal_out) = +0.50025 V − 0.49975 V =` **`+0.00050 V` (`0.50 mV`, `66.0 dB` CMRR!!)** — **50× quieter** just by picking tighter resistor tolerance!
3. **Freeze-Frame (c) — Negative `60 Hz` Hum Valley (`V_hum = −1.000 V`):**
   * Every single voltage flips sign cleanly (`bal_out = −24.4 mV` with `5%`, `−0.50 mV` with `0.1%`, while the unbalanced cable swings all the way to **`−0.990 V`**!).

### Trace B: Lab 2 Daisy-Chain vs. Star Grounding (`2.0 A` Peak `120 Hz` Power-Amp Ripple!)
```text
DAISY-CHAIN (Shared 0.2 Ω wire):
  2.0 A ripple × 0.2 Ω shared wire = +0.400 V bounce at gnd_dirty!
  Preamp sees (Input 0.000 V − Local Ground 0.400 V) = −0.400 V fake signal!
  Preamp multiplies by 20×:  20 × 0.400 V = 8.00 V ROARING 120 Hz BUZZ!

STAR GROUND (Two separate 0.2 Ω wires meeting at Star 0 V):
  Power-amp wire: 2.0 A × 0.2 Ω = +0.400 V at gnd_pwr (stays locked in power-amp loop!)
  Preamp wire:    0.0 A × 0.2 Ω =  0.000 V at gnd_pre!
  Preamp sees (Input 0.000 V − Local Ground 0.000 V) = 0.000 V!
  Preamp multiplies by 20×:  20 × 0.000 V = 0.000 V (DEAD SILENT!)
```

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

### Scenario 1 — The Healthy Sweet Spot (`0.1%` Balanced XLR + Star Ground + Guitar Unity Buffer)
* **Setup:** `INA134` (or `0.1%` matched resistors) balanced XLR link between interface and monitors, Star Ground inside your DIY amp, and a `100 Ω` Unity Buffer right at the start of your pedalboard.
* **What happens electrically:** `60 Hz` cable hum is crushed by `66–90 dB` (`≤ 0.05 mV`), preamp ground ripple is `0.000 V`, and guitar cable treble stays bright past `6 kHz` (`+2.78 dB` natural pickup sparkle!).
* **What you actually hear:** Dead-black background silence when you pause the music, crystal-clear bell-like guitar highs, and zero buzz at any volume setting.

### Scenario 2 — Beginner Mistake #1: Connecting Studio Monitors With Long Unbalanced `RCA`/`TS` Cables Across Two Wall Outlets (OR Using `5%` Resistors in a Balanced DIY Receiver!)
* **What goes wrong:** Unbalanced cables have **`0 dB` CMRR** — every millivolt of wall-outlet ground difference (`15 mV`) lands straight on top of your audio! And cheap `5%` resistors in a DIY balanced receiver drop CMRR from `66 dB` down to `32 dB` (`50×` worse!).
* **What you actually hear:** A constant, smooth, deep **`BZZZZZZZ` (`50/60 Hz`) drone** that sits right underneath quiet acoustic intros and gets louder whenever your PC graphics card works hard!
* **The 1-Step Fix:** Switch to **Balanced `TRS`/`XLR`** cables (with `0.1%` resistors or an `INA134` IC!), plug PC + monitors into the **same power strip**, or drop a `$30` passive stereo **audio isolation transformer** (`ground lift` on the signal cable — NEVER on the wall plug!) inline!

### Scenario 3 — Beginner Mistake #2: Daisy-Chaining Preamp Ground Onto the Power-Amp Ground Trace!
* **What goes wrong:** You save two inches of wire inside your DIY amplifier box by soldering the preamp ground to the nearest power-amp ground pad (`0.2 Ω` away from the main filter caps). Now `2 A` power-supply charging spikes bounce the preamp ground by `400 mV` — amplified `20×` to **`8.00 V`**!
* **What you actually hear:** A loud, harsh, **raspy `100/120 Hz` buzz** (one full musical octave higher than smooth `60 Hz` ground-loop hum!) that blasts from the speaker even with NO input cable plugged in!
* **The 1-Step Fix:** Lift the preamp's ground wire off the power-amp board and run its **own dedicated wire** directly to the negative terminal of the main power-supply filter capacitor (**Star Point**)! The `120 Hz` buzz vanishes instantly!

### Scenario 4 — Beginner Mistake #3: Running a Passive Stratocaster Through `50 ft` (`1500 pF`) of Unbuffered Pedalboard Cable!
* **What goes wrong:** Your `10 kΩ + 3 H` passive pickup paired with `1500 pF` of shielded cable capacitance drags the pickup's resonant peak all the way down from `~8 kHz` to `2.3 kHz`, dropping `6 kHz` treble to **`−14.68 dB`** (`17.5 dB` quieter than a short `3 ft` cable!)!
* **What you actually hear:** **Dull, dark, cardboard-like guitar tone** — all the glassy shimmer and crisp pick snap disappear as if someone rolled your guitar's Tone knob halfway down!
* **The 1-Step Fix:** Put ONE clean **Unity Buffer** (like a Boss tuner/buffer pedal or `TL072` voltage follower) right after your first `6–10 ft` cable — your `6 kHz` sparkle immediately snaps back!

---

## 5. Interactive Lab Guided Exercises

Open [audio-grounding-hum-lab.html](../interactive/audio-grounding-hum-lab.html) and run these three interactive tests:

1. **Watch Hum Vanish:** On the **Balanced XLR & CMRR** tab, crank the injected `60 Hz` hum up to `0.5 V`. Compare **Unbalanced** (total mess!) against **Balanced `0.1%` matched resistors** (pure clean sine wave!), then loosen tolerance to **`5%`** to see the `60 Hz` wobble creep back in.
2. **Compare Daisy-Chain vs. Star Ground:** On the **Ground Loop Simulator** tab, raise the power amp's ripple current to `3.0 A` on a `0.2 Ω` shared ground track, then click **Switch to Star Grounding** and watch the preamp's hum floor drop by more than `80 dB`.
3. **Test Your Guitar Cable Length:** On the **Cable Capacitance & Buffer** tab, drag cable length from `3 ft` (`90 pF`) to `50 ft` (`1500 pF`) with a passive pickup — watch the resonant peak slide down from `8 kHz` into muddy `2.4 kHz` territory, then click **Enable Unity Buffer** to lock the sparkle back in!

---

## 6. Runnable SPICE Labs (Verified in SpiceSharpParser)

### Lab 1 — Balanced XLR Receiver `CMRR` vs. Resistor Tolerance (`.STEP`)

```spice
* Balanced Differential Receiver CMRR vs. Resistor Tolerance (5%, 1%, 0.1%)
.SUBCKT OPAMP_IDEAL INP INM OUT
RIN INP INM 10MEG
E1 INT 0 INP INM 100k
ROUT INT OUT 50
.ENDS

.PARAM tol=0.01

* Pure 1.0 V Common-Mode 60 Hz Hum injected identically into Hot and Cold wires
V_HUM cm 0 DC 0 AC 1

* Unbalanced reference receives 100% of the hum (0 dB CMRR)
R_UNB cm unbal_out 1k
RL_UNB unbal_out 0 100k

* Balanced Differential Op-Amp Receiver (R1=R2=R3=10k, R4 mismatched by tol)
R1 cm inv_n 10k
R2 inv_n bal_out 10k
R3 cm noninv_n 10k
R4 noninv_n 0 {10k * (1 + tol)}
XDIFF noninv_n inv_n bal_out OPAMP_IDEAL
RL_BAL bal_out 0 10k

.STEP PARAM tol LIST 0.05 0.01 0.001
.AC LIN 5 50 70
.MEAS AC unb_60hz FIND VM(unbal_out) AT=60
.MEAS AC bal_60hz FIND VM(bal_out)   AT=60
.SAVE VM(unbal_out) VM(bal_out)
.END
```

**What to observe:**
* **`VM(unbal_out)`** stays stuck near **`~0.99 V`** (`0 dB` rejection).
* **`VM(bal_out)`** drops dramatically as resistor matching tightens:
  * `5%` (`tol=0.05`): **`24.4 mV`** → **`32.3 dB` CMRR**
  * `1%` (`tol=0.01`): **`4.98 mV`** → **`46.1 dB` CMRR**
  * `0.1%` (`tol=0.001`): **`0.50 mV`** → **`66.0 dB` CMRR**

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 1) (click to expand)</strong></summary>

* **`.SUBCKT OPAMP_IDEAL INP INM OUT` ... `.ENDS`**: Our clean ideal op-amp building block so every drop of leaked hum comes strictly from resistor tolerance!
* **`.PARAM tol=0.01`**: Declares a mismatch variable called **`tol`** (`0.01` = `1%` error, which `.STEP` will sweep automatically!).
* **`V_HUM cm 0 DC 0 AC 1`**: A pure **`1.000 V` `60 Hz` common-mode hum wave** placed on wire `cm` — representing ugly hum induced identically onto BOTH wires of a stage cable!
* **`R_UNB cm unbal_out 1k`** & **`RL_UNB unbal_out 0 100k`**: The **Unbalanced Reference** channel — `100k ÷ (1k + 100k) = 0.990 V` (`~99%` of the hum walks straight into the speaker, `0 dB` rejection!).
* **`R1 cm inv_n 10k`**, **`R2 inv_n bal_out 10k`**, **`R3 cm noninv_n 10k`**, **`R4 noninv_n 0 {10k * (1 + tol)}`**: The classic **4-Resistor Balanced Differential Receiver**! Look closely: BOTH `R1` (Hot/inverting leg) and `R3` (Cold/non-inverting leg) connect to the **EXACT same hum wire `cm`**, while `R4` is deliberately nudged off `10 kΩ` by `{10k * (1 + tol)}` (`10.5 kΩ`, `10.1 kΩ`, `10.01 kΩ`)!
* **`XDIFF noninv_n inv_n bal_out OPAMP_IDEAL`** & **`RL_BAL bal_out 0 10k`**: The op-amp doing `Hot − Cold` subtraction and driving a `10 kΩ` load.
* **`.STEP PARAM tol LIST 0.05 0.01 0.001`**: Runs THREE full simulations automatically — `5%` carbon resistors, `1%` metal film, and `0.1%` precision!
* **`.AC LIN 5 50 70`**: Linear frequency sweep (`5` evenly spaced points: `50, 55, 60, 65, 70 Hz`) zoomed right onto wall-power hum!
* **`.MEAS AC unb_60hz / bal_60hz FIND VM(...) AT=60`**, **`.SAVE`**, **`.END`**: Reads exact `60 Hz` hum leaking out of both unbalanced and balanced channels!

</details>

---

### Lab 2 — Daisy-Chain Shared Ground Trace vs. Star Grounding (`120 Hz` Hum)

```spice
* Daisy-Chain Shared Ground Resistance (0.2 Ohm) vs. Star Grounding at 120 Hz
* Power-amp return carries 2.0 A of 120 Hz rectifier ripple current

* 1. DAISY-CHAIN: Preamp shares the 0.2 Ohm ground wire with the 2 A power amp
I_PWR_D 0 gnd_dirty DC 0 AC 2
R_SHARED gnd_dirty 0 0.2
* Preamp (20x gain) amplifies the voltage between input-ref (0) and its local gnd_dirty!
E_PRE_D daisy_out 0 0 gnd_dirty 20
RL_D daisy_out 0 10k

* 2. STAR GROUND: Power amp and Preamp have SEPARATE 0.2 Ohm wires to node 0 (Star)
I_PWR_S 0 gnd_pwr DC 0 AC 2
R_PWR_STAR gnd_pwr 0 0.2
* Preamp has its own clean 0.2 Ohm wire carrying only tiny 1 mA bias (0 A AC ripple)
R_PRE_STAR gnd_pre 0 0.2
E_PRE_S star_out 0 0 gnd_pre 20
RL_S star_out 0 10k

.AC LIN 5 100 140
.MEAS AC gnd_bounce FIND VM(gnd_dirty) AT=120
.MEAS AC daisy_hum  FIND VM(daisy_out) AT=120
.MEAS AC star_hum   FIND VM(star_out)  AT=120
.SAVE VM(gnd_dirty) VM(daisy_out) VM(star_out)
.END
```

**What to observe:**
* On the daisy-chain track, `VM(gnd_dirty)` bounces by **`400 mV`**, and the `20×` preamp blasts **`8.00 V`** of roaring `120 Hz` hum at `VM(daisy_out)`!
* On the **Star Ground**, `VM(star_out)` is **`0.000 V`** — moving a single ground wire eliminates the entire hum!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 2) (click to expand)</strong></summary>

* **Circuit 1 — Daisy-Chain Mistake:**
  * **`I_PWR_D 0 gnd_dirty DC 0 AC 2`**: A **`2.0 A` AC current source** mimicking the heavy `120 Hz` power-supply charging pulses returning from your power amplifier into wire `gnd_dirty`.
  * **`R_SHARED gnd_dirty 0 0.2`**: The tiny **`0.2 Ω`** copper PCB track/wire shared between `gnd_dirty` and true power-supply ground (`0`)! By Ohm's law, `2.0 A × 0.2 Ω = 0.400 V` (`400 mV` bounce!).
  * **`E_PRE_D daisy_out 0 0 gnd_dirty 20`**: A **Voltage-Controlled Voltage Source (`E`)** modeling a **`20×` preamp**! Look at its 4 middle node names: output is `daisy_out` to `0`, and it measures **`(0 − gnd_dirty)`** — the voltage between the quiet input jack (`0`) and the bouncing preamp ground (`gnd_dirty`)! Multiply `0.400 V × 20` = **`8.00 V` roaring buzz!**
  * **`RL_D daisy_out 0 10k`**: Load resistor on the preamp output.
* **Circuit 2 — Star Ground Fix:**
  * **`I_PWR_S 0 gnd_pwr DC 0 AC 2`** & **`R_PWR_STAR gnd_pwr 0 0.2`**: The exact same `2.0 A` power-amp pulses returning through the power amp's **OWN private `0.2 Ω` wire** directly to Star node `0`!
  * **`R_PRE_STAR gnd_pre 0 0.2`**: The preamp now gets its **OWN separate `0.2 Ω` wire** directly to Star node `0` — carrying **`0.0 A`** of power-amp ripple, so `gnd_pre` stays dead quiet at `0.000 V`!
  * **`E_PRE_S star_out 0 0 gnd_pre 20`** & **`RL_S star_out 0 10k`**: The identical `20×` preamp now sees `(0 − 0) = 0.000 V` → **`0.000 V` output buzz!**
* **`.AC LIN 5 100 140`**, **`.MEAS AC ... AT=120`**, **`.SAVE`**, **`.END`**: Sweeps right across `120 Hz` power-supply buzz (`100, 110, 120, 130, 140 Hz`) and prints all three voltages!

</details>

---

### Lab 3 — Passive Guitar Pickup + Cable Capacitance Treble Roll-Off (`.STEP`)

```spice
* Passive Guitar Pickup (10 kOhm + 3.0 H) Driving Short vs. Long Shielded Cables
.PARAM ccab=600p

V_PICKUP in 0 DC 0 AC 1
R_PU in n1 10k
L_PU n1 out 3.0
C_CABLE out 0 {ccab}
R_POT out 0 250k

.STEP PARAM ccab LIST 120p 600p 1500p
.AC DEC 30 50 20k
.MEAS AC v_200hz FIND VM(out) AT=200
.MEAS AC v_6khz  FIND VM(out) AT=6k
.SAVE VM(out)
.END
```

**What to observe:**
* **`120 pF` (buffered / `3 ft` cable):** Resonant sparkle sits high, keeping **`6 kHz` crisp at `+2.78 dB`**.
* **`600 pF` (`20 ft` stage cable):** Peak shifts down to `~3.7 kHz`; by **`6 kHz`**, output has already dropped to **`−4.34 dB`**.
* **`1500 pF` (`50 ft` long cable):** Peak drops all the way to `~2.3 kHz` — at **`6 kHz`**, the treble is buried at **`−14.68 dB`** (a massive **`17.5 dB`** loss compared to the `120 pF` short/buffered cable)!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Lab 3) (click to expand)</strong></summary>

* **`.PARAM ccab=600p`**: Creates a variable **`ccab`** for cable capacitance (`p` = picofarad = `10⁻¹²` Farads, defaulting to `600 pF` = a `20 ft` cable!).
* **`V_PICKUP in 0 DC 0 AC 1`**: A steady `1.0 V` AC test signal pretending to be the vibrating guitar string inducing voltage inside your pickup coil.
* **`R_PU in n1 10k`** & **`L_PU n1 out 3.0`**: A realistic **passive electric guitar pickup**! Thousands of turns of hair-thin copper wire create **`10,000 Ω`** (`10k`) of wire resistance and a huge **`3.0 Henry`** (`3.0`) magnetic inductance!
* **`C_CABLE out 0 {ccab}`**: The **shielded guitar cable's hidden capacitance** wired from the hot center conductor (`out`) straight to the grounded shield (`0`)! Together with `L_PU (3.0 H)`, it creates a resonant low-pass filter at `f_res = 1 ÷ (2π√(L_PU × ccab))`!
* **`R_POT out 0 250k`**: Your guitar's built-in **`250 kΩ` Volume potentiometer** wired to ground (which gently damps the resonant peak!).
* **`.STEP PARAM ccab LIST 120p 600p 1500p`**: Automatically runs all three cable lengths: **`120 pF`** (`3 ft` / buffered), **`600 pF`** (`20 ft`), and **`1500 pF`** (`50 ft` long stage run!).
* **`.AC DEC 30 50 20k`**, **`.MEAS AC v_200hz / v_6khz`**, **`.SAVE`**, **`.END`**: Sweeps `50 Hz–20 kHz` and checks low warmth (`200 Hz`) vs. crisp pick sparkle (`6 kHz`)!

</details>

---

## 7. Running This in C# (`SpiceSharpParser`)

```csharp
using System;
using SpiceSharpParser;

var result = SpiceCompiler.CompileText(netlistText);
foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

foreach (var m in result.Model.Measurements["bal_60hz"])
{
    double cmrrDb = -20.0 * Math.Log10(m.Value);
    Console.WriteLine($"{m.SimulationName}: CMRR = {cmrrDb:F1} dB");
}
```

---

## 8. Junior FAQ

* **Do `$200` "audiophile" oxygen-free copper cables sound brighter than `$15` studio cables?**
  Only if they have **lower capacitance per foot (`pF/ft`)** when connected to a high-impedance source like a passive guitar pickup or phono cartridge! For low-impedance line-level outputs (`100 Ω`) or short speaker runs with decent gauge (`14–16 AWG`), electrical physics (`R`, `L`, `C`) determines 100% of the sound.
* **Can I connect a Balanced `XLR` output to an Unbalanced `RCA` input?**
  Yes, with the right adapter — just check the source manual! On most modern op-amp balanced outputs, tie `Shield (Pin 1)` to RCA sleeve and `Hot (Pin 2)` to RCA tip, and check whether `Cold (Pin 3)` should be left floating or tied to ground (transformer outputs require Pin 3 grounded; simple active op-amp outputs prefer Pin 3 floating so you don't short an op-amp!).
* **Why does my single-coil Stratocaster hum stop when I turn my body 90 degrees?**
  That is **magnetic pickup hum** (your guitar coil acts like a transformer secondary picking up magnetic fields from monitors and dimmers), not a ground loop! Turning 90° aligns the coil perpendicular to the magnetic flux. Switching to a **humbucker** (two opposite-wound coils wired in series) cancels magnetic hum the exact same way a balanced XLR cable does!

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — WHY is taping over the 3rd ground prong on a wall plug lethal, when a DI box has a button literally labeled `GROUND LIFT`?!"**
   Huge, life-saving difference!
   * Your **wall cord's 3rd prong** connects your metal amp case straight to the Earth rod outside your house. If a `120 V / 230 V` mains wire ever shakes loose inside your amp and touches the metal chassis, that 3rd prong dumps huge current into Earth and **instantly trips your home circuit breaker** so you stay alive! If you tape over or cut off that 3rd prong, the metal chassis (and your guitar strings!) quietly sits at lethal **`120 V / 230 V`** waiting for *your body* to complete the path to ground!
   * A **DI box's `GROUND LIFT` switch** NEVER touches the wall plug! It ONLY disconnects **Pin 1 (the thin audio cable shield)** between two boxes that are BOTH still safely earthed at the wall, while passing the audio magnetically across an isolated transformer! Safe AND silent!

2. **"Wait — why did Lab 1's SPICE netlist inject `V_HUM` into BOTH `R1` and `R3` with ZERO music signal?"**
   Because we wanted to measure **Common-Mode Rejection (`CMRR`)** directly! By setting `V_sig = 0 V` and `V_hum = 1.000 V` equally on both inputs, any voltage appearing at `bal_out` is `100%` leaked hum — so `CMRR (dB) = −20 × log10(VM(bal_out))`! With `0.50 mV` (`0.0005 V`) leaking out, `−20 × log10(0.0005) = +66.0 dB` straight from ONE measurement!

3. **"Wait — how can my bare ears tell `60 Hz` hum apart from `120 Hz` power-supply buzz without an oscilloscope?"**
   Think of a guitar or piano!
   * **`60 Hz`** (or `50 Hz` in Europe) sounds like a **deep, smooth, pure bass-guitar note** (almost exactly a low **B1** on a 5-string bass, or low **G1** at `50 Hz`)! That's pure wall AC from a ground loop or magnetic pickup hum.
   * **`120 Hz`** (or `100 Hz` in Europe) is **one full musical octave higher** AND sounds **buzzy, raspy, and edgy** (like an angry bumblebee!) because full-wave power-supply rectifiers produce spiky twice-per-cycle pulses rich in harmonics (`240 Hz`, `360 Hz`)!

4. **"Wait — why did Lab 3's short `120 pF` guitar cable actually BOOST `6 kHz` up to `+2.78 dB`? How can passive wires with NO battery amplify anything?!"**
   Awesome catch! It's **RLC resonance** — the exact same physics as pushing a playground swing at its natural bounce speed! Your pickup's `3.0 H` coil (`L_PU`) and the `120 pF` cable (`C_CABLE`) bounce energy back and forth right around `f_res = 1 ÷ (2π√(3.0 × 120e-12)) =` **`8.39 kHz`**! Near that bounce pitch, voltage across the capacitor rises gently above `1.0 V` (`+2.78 dB` at `6 kHz`!) — that exact resonant sparkle peak is what gives classic Fender Stratocasters and Telecasters their famous glassy chime!

5. **"Wait — why don't electric guitars just switch to Balanced XLR cables if XLR is so great?"**
   Two practical reasons: first, a passive guitar pickup has NO battery or internal preamp — its output impedance (`10 kΩ + 3 H`) is `60×` too high to drive long studio lines properly without active electronics; second, 70+ years of guitar pedals and amps all standardize on `1/4" TS` jacks! That's why pros run a short `10–15 ft` guitar cable into a buffered pedalboard (or a **DI Box** on stage!), which immediately converts the guitar into a rock-solid **low-impedance Balanced XLR** signal to travel `200 ft` to the soundboard!

6. **"Wait — in Lab 2, why did `E_PRE_D daisy_out 0 0 gnd_dirty 20` have TWO zeros (`0 0`) right next to each other?!"**
   Every SPICE `E` source takes **four nodes + gain**: `E_Name  Out+  Out−  Sense+  Sense−  Gain`!
   * Output pins: `Out+ = daisy_out`, `Out− = 0` (reference ground).
   * Input sensing pins: `Sense+ = 0` (the quiet input jack tied to true ground!), `Sense− = gnd_dirty` (the preamp's bouncing local ground!).
   * So the two zeros are simply `Out− = 0` right beside `Sense+ = 0` — meaning `V(daisy_out) = 20 × (0 − V(gnd_dirty))`!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Try predicting each answer before opening the spoiler!

**Puzzle 1 (Do the Balanced XLR Cancellation Math!):** A microphone sends **`Hot = +0.40 V`** and **`Cold = −0.40 V`** down a `100 ft` XLR cable. A lighting dimmer blasts **`+0.30 V` of `60 Hz` hum** onto BOTH wires equally.
1. What voltage arrives at the mixer on `Hot` and on `Cold`?
2. What comes out after the mixer computes **`Hot − Cold`**?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

1. Add `+0.30 V` hum to BOTH wires:
   * `Hot = +0.40 V + 0.30 V =` **`+0.70 V`**!
   * `Cold = −0.40 V + 0.30 V =` **`−0.10 V`**!
2. Now subtract `Cold` from `Hot`:
   * `Hot − Cold = (+0.70 V) − (−0.10 V) = +0.70 V + 0.10 V =` **`+0.80 V`**!
   *(Double the original `0.40 V` voice, and **`0.00 V`** of the `0.30 V` lighting hum survived!)*

</details>

**Puzzle 2 (Calculate Daisy-Chain Ground Bounce!):** Inside a DIY amplifier, a `3.0 A` power-amp return current accidentally shares a thin **`0.15 Ω`** ground track with a **`10×`** preamp. How much `120 Hz` buzz voltage appears at the preamp's output?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

1. Find the shared ground bounce using Ohm's law (`V = I × R`):
   `3.0 A × 0.15 Ω =` **`0.45 V` (`450 mV`)**!
2. The `10×` preamp amplifies that fake ground bounce by `10`:
   `0.45 V × 10 =` **`4.50 V`** of roaring `120 Hz` buzz!
*(Giving the preamp its own Star Ground wire straight to the filter capacitor drops that `4.50 V` straight to **`0.000 V`**!)*

</details>

**Puzzle 3 (Calculate Cable Capacitance!):** Your guitar cable is rated at **`30 pF per foot`**, and you plug in a **`30 ft`** cable without a buffer. How much total capacitance (`pF`) loads down your pickup?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

Multiply `30 pF/ft × 30 ft =` **`900 pF`**! That's right between Lab 3's `600 pF` (`−4.3 dB` at `6 kHz`) and `1500 pF` (`−14.7 dB`), noticeably darkening your guitar until you add a short cable or Unity Buffer!

</details>

**Puzzle 4 (First-Aid Hum Diagnosis!):** You hear loud `60 Hz` hum from your studio monitors. You unplug the audio cable at the back of the monitor — and the hum **vanishes completely into dead silence!** Is the problem inside your monitor amplifier, or upstream in the cable/ground loop?

<details>
<summary>Peek at the gentle step-by-step answer</summary>

The monitor amplifier is **100% healthy!** Because unplugging the input cable silenced the hum immediately, the noise was entering through the **cable or an upstream ground loop** (switch to Balanced TRS/XLR, put both boxes on one power strip, or insert an audio isolation transformer!).

</details>

---

## Next Steps
* Want to make sure your signal sits high above any remaining hum or hiss floor? Continue to **[Decibels (`dB`), `dBu/dBV/dBFS`, Gain Staging & Headroom](decibels-gain-staging-junior-guide.md)**.
* Ready to build the differential receiver or guitar buffer itself? Read **[Op-Amps, Active Filters & Baxandall Tone Controls](opamp-audio-junior-guide.md)**.
* See how power-supply hum decoupling works inside discrete preamps in **[Transistor Preamps: A Junior Guide & Interactive Lab](transistor-preamp-junior-guide.md)**.
