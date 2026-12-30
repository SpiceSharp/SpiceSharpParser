# Lab 9 Guide: Signal Levels, Volume Pots & Treble Bleed ("Bright Cap")

[Open Interactive Lab 9](../../interactive/tube-volume-bright-cap-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 8 Guide](tube-power-supply-sag-junior-guide.md) · [Lab 10 Guide →](tube-soa-dissipation-junior-guide.md)

**Have you ever turned your guitar amp's Volume knob down from `10` to `5` —
and noticed the sound didn't just get quieter, it suddenly turned dark and
muddy like someone threw a thick blanket over the speaker?**

That isn't your ears playing tricks! A volume potentiometer isn't a magic
lossless dimmer — halfway down, a `1 MΩ` pot secretly turns into a **`250 kΩ`
series resistor** feeding right into the next `ECC83`'s **`100 pF` Miller
capacitance** (from [Lab 5](tube-coupling-bandwidth-junior-guide.md)), cutting
off your treble! And the legendary Fender **"Bright Switch"** fixes it using
a single tiny capacitor (`100 pF – 1000 pF`) soldered across two lugs of the
volume knob!

> **Play while you read!** Open the offline
> [Lab 9 Interactive Animation](../../interactive/tube-volume-bright-cap-lab.html)
> to turn the volume knob from `100%` to `50%`, watch `R_th` peak right at
> halfway, and test a `120 pF` neutral Treble Bleed vs. a `1000 pF` Fender
> Bright Switch!

---

## If You're Still Confused, Start With These Six Sentences

1. **A guitar volume pot is a variable voltage divider.** The top of the pot
   connects to the previous stage, the bottom to ground, and the wiper sends a
   fraction of the signal to the next stage.
2. **At mid-position, the pot's output impedance is highest.** The Thevenin
   resistance is `R_top || R_bottom`; for a `1 MΩ` pot that peaks around
   `250 kΩ` at `50%`, much higher than most players expect.
3. **That high resistance forms a low-pass filter with the next tube's Miller
   capacitance.** As you turn down the volume, treble can disappear even though
   the pot itself is supposed to be "flat."
4. **A bright cap (`treble bleed`) jumps over the top part of the pot.** At
   high frequencies it bypasses the pot resistance, restoring treble that would
   otherwise be lost through the Miller capacitance.
5. **Pot value is a tradeoff.** A `100 kΩ` pot has lower worst-case treble loss
   than a `1 MΩ` pot, but it loads the preceding stage more heavily; a
   `1 MΩ` pot preserves pickup/previous-stage level but needs a bright cap.
6. **Gain staging and pot location matter.** Some amps need one stage, others
   need three to build enough voltage; where the volume pot sits determines both
   how much signal it attenuates and how much Miller capacitance follows it.

### What This Lab Is NOT

- **Not "the volume pot is a plain resistor."** Its impedance changes with
  wiper position, and that changing source resistance filters treble.
- **Not "a bright cap adds gain everywhere."** It is a high-frequency bypass;
  it changes the treble shape, not the overall bass/mid level.
- **Not "bigger bright cap = better."** Too large a cap makes the amp harsh and
  thin at low volume; too small does almost nothing.
- **Not "lower pot value always wins."** Lower resistance reduces treble loss
  but loads the previous stage and may reduce pickup output or change gain.
- **Not separate from the rest of the amp.** Miller capacitance changes with
  the following stage's gain; swapping tubes or adding a buffer changes the
  volume control's behavior.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Have you ever wondered why turning a volume knob halfway down doesn't just make your guitar quieter — it makes your guitar sound like **someone threw a heavy winter blanket over the speaker**?

Let's explain it at the kitchen table with **zero math**:

Imagine your guitar signal is water flowing down a garden pipe toward the next vacuum tube (`ECC83`). Right at the entrance of that next tube sits an invisible **treble-drinking sponge** (`C_miller`, about `100 pF`). Low bass notes walk right past this sponge untouched, because slow bass waves barely notice tiny capacitors. Fast, sparkly high treble notes, however, **get sucked straight into the sponge and drained to ground** if the pipe pushing them is too narrow!

Now look at what your **Volume Knob (a `1 MΩ` potentiometer)** actually does inside the amp:
- **Volume on `10` (Wide Open!):** Your music takes a direct express wire straight into the next tube. Zero resistance stands in the way! Because the source pushes so strongly, the little `100 pF` sponge can't steal any treble — your guitar shimmers brightly!
- **Volume on `5` (Halfway Down!):** Turning the knob halfway puts a **huge `500 kΩ` roadblock** in front of the next tube, AND another `500 kΩ` drain to ground. Now your signal is trying to push treble through a **tiny drinking straw (`250 kΩ` effective resistance)** right into that thirsty `100 pF` sponge! Low bass notes still trickle through at half loudness (`50%`), **but fast `10 kHz` treble notes get gobbled up by the sponge before they ever reach the tube!** Result: dark, dull, muffled tone!
- **Now Add One Tiny "Bright Cap" (`C_bright`):** Solder one tiny capacitor (`100 pF` to `1000 pF`, smaller than a fingernail!) directly across the top half of the volume knob. Slow bass notes ignore this tiny capacitor and stay quietly turned down. **Fast treble notes leap right OVER the `500 kΩ` roadblock like cars taking an express overpass!**
  - Make `C_bright` **just right (`100 pF`)** → the overpass hands back the *exact* amount of treble the sponge stole! Now turning the volume down sounds **100% identical in tone**, just quieter (**Treble Bleed**).
  - Make `C_bright` **extra big (`680–1000 pF`)** → even MORE treble leaps over the roadblock than the sponge can drink! Now turning the knob down adds a shimmering, glassy high-end boost (**The famous Fender Bright Switch**)!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every single weird symbol in Lab 9 decoded into plain everyday English:

| Symbol / Word | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`Pot` (Potentiometer)** | A variable resistor with 3 lugs: Top (`input`), Middle (`wiper` — moves when you twist the knob), and Bottom (`ground`). | A sliding doorway that splits one long hallway into a top section and a bottom section. |
| **`α` (Alpha)** | **Knob position written as a decimal** from `0.0` (Volume = `0`, silent) to `0.5` (`50%`, halfway) to `1.0` (`100%`, full blast). | A dimmer slider marked from `0.0` (dark) to `1.0` (full bright). |
| **`R_pot`** | **Total resistance of the volume knob** (`1 MΩ = 1,000,000 Ω` in guitar amps; `50–100 kΩ` in HiFi stereos). | Total length of the resistor track inside the volume knob. |
| **`R_top` & `R_bot`** | **`R_top`** is the resistance *above* the wiper (`(1 − α) × R_pot`); **`R_bot`** is the resistance *below* the wiper (`α × R_pot`). | How much resistor sits before the sliding pointer vs. after it. |
| **`∥` (Parallel Symbol)** | Means **"wired side-by-side"**. Two equal resistors in parallel have **HALF** the resistance (`500 kΩ ∥ 500 kΩ = 250 kΩ`). | Opening a second identical checkout lane at a grocery store — traffic flows twice as easily (`½` the resistance!). |
| **`R_th`** | **Thevenin (Effective Source) Resistance** seen looking back into the wiper (`R_top ∥ R_bot`). Peaks at `¼ × R_pot` right at halfway (`50%`)! | How narrow the straw feels when you try to push treble into the next tube. |
| **`pF` (Picofarads)** | **Trillionths of a Farad** (`100 pF = 0.0000000001 F`). Tiny capacitors that ignore bass (`100 Hz`) and only talk to treble (`5–20 kHz`)! | A microscopic thimble — huge bass waves don't even feel it, tiny fast treble ripples fill it instantly. |
| **`C_miller` / `C_load`** | **Hidden input capacitance (`~100 pF`)** of the next `ECC83` tube caused by the Miller effect (amplifying its tiny `1.6 pF` grid-to-plate cap by `~60×`!). | The invisible treble-drinking sponge sitting right on the next tube's front doorstep. |
| **`C_bright`** | **Bright Cap / Treble Bleed Cap** (`100–1000 pF`) wired across `R_top` (from `in` to `wiper`). | The treble-only express overpass bridging right over `R_top`! |
| **`f_high`** | **Upper corner frequency (`−3 dB` treble roll-off point)**. Above `f_high`, treble drops rapidly. | The ceiling height of your amp's sparkle — `6.37 kHz` feels dull; `63.7 kHz` sounds completely open! |
| **`Vrms` & `mV`** | **`Vrms`** = everyday average signal loudness; **`mV`** = millivolts (thousandths of a Volt: `5 mV = 0.005 V`, `150 mV = 0.15 V`). | Whispering (`5 mV` turntable) vs. talking (`150 mV` guitar) vs. shouting (`2,000 mV` CD/DAC). |
| **`dB` (Decibels)** | Logarithmic gain/loss units: **`−6 dB`** = half voltage (`0.5×`); **`+20 dB`** = `10×` voltage; **`+40 dB`** = `100×`; **`+60 dB`** = `1,000×`. | A compact loudness ruler so we don't have to write `3,000×` or `0.0003×` on graphs. |
| **`A500K` vs. `B500K`** | **`A` = Audio (Log) taper** (smooth human volume feel); **`B` = Linear taper** (jumps way too loud right near `1–2` on the knob!). | A smooth gas pedal (`A`) vs. a twitchy on/off switch (`B`). |

</details>

---

## Visual Summary: How to Read the Volume & Bright-Cap Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Volume/bright-cap schematic](../../figures/tube-lab-volume-bright-diagram.svg) | `1 MΩ` volume pot feeding Stage 2 Miller capacitance, with a Bright Cap across the top portion | Trace the signal from the pot wiper to the next grid. The bright cap provides a high-frequency path around `R_top`; without it, the wiper resistance adds in series with the signal. |
| [Impedance and treble plot](../../figures/tube-lab-volume-bright-plot.svg) | Left: Thevenin resistance versus pot rotation for a `1 MΩ` guitar pot and a `100 kΩ` HiFi pot. Right: normalized treble response for `0 pF`, `100 pF` bleed, and `680 pF` bright cap | Left: resistance peaks at mid-rotation (`~250 kΩ` for `1 MΩ`, `~25 kΩ` for `100 kΩ`). Right: the `0 pF` curve droops most; `100 pF` restores some treble; `680 pF` lifts it more and moves the corner lower. |

**How to read the orange/teal pot curves:** the horizontal axis is wiper
position from `0%` (off) to `100%` (full). At both ends one side of the pot is
near zero, so `R_top || R_bottom` is small. At `50%` both sides are large, so
the output impedance peaks — that is why treble loss is worst halfway down.
The bright cap gives high frequencies a low-impedance detour around the top of
the pot, flattening the treble curve; choose its value by how much brightness
you want at low volume without making full-volume tone harsh.

---

## 1. First: Why Do Some Amps Need 1 Tube Stage While Others Need 3?

Before you even reach the volume knob, notice how wildly different real audio
sources are in voltage! Every tube power stage (`EL34` / `EL84` / `300B`)
typically needs **`~10 – 25 V`** of AC swing on its grid to reach full power:

| Audio Source | Typical Voltage (`Vrms`) | Gain Needed to Hit `15 V` | Preamp Stages Required |
| --- | ---: | ---: | --- |
| **Vinyl Phono Cartridge (MM)** | **`~5 mV`** | **`~3,000×` (`~70 dB`!)** | 2–3 `ECC83` stages + RIAA EQ ([Lab 11](tube-riaa-phono-junior-guide.md)) |
| **Dynamic Microphone** | **`~10 mV`** | **`~1,500×` (`~64 dB`)** | Step-up transformer + 2 `ECC83` stages |
| **Electric Guitar Pickup** | **`~150 mV`** | **`~100×` (`~40 dB`)** | 1–2 `ECC83` stages (3–4 stages for high-gain rock!) |
| **HiFi DAC / CD / Phone Line-Out** | **`~1.0 – 2.0 V`** | **`~10×` (`~20 dB`)** | Just **1** clean triode stage (`12AU7` / `ECC83`)! |

*Junior takeaway:* Plugging a `1 V` HiFi DAC straight into a high-gain guitar
input slams the very first `ECC83` into immediate clipping — while plugging a
`5 mV` turntable into a `1 V` Line input is practically silent!

![Lab 9 schematic showing a 1 MOhm volume pot feeding Stage 2 Miller capacitance with a Bright Cap leaping over R_top to restore treble.](../../figures/tube-lab-volume-bright-diagram.svg)

---

## 2. Why Halfway Volume (`50%`) Is the Worst Treble Killer!

A Volume knob is just **one resistor split into two halves** by a moving wiper:
- **`R_top = (1 − α) × R_pot`** (between input and wiper).
- **`R_bot = α × R_pot`** (between wiper and ground).

When you look backward from the next tube's grid into the wiper, the pot's
effective source resistance (**Thevenin resistance**) is `R_top` in parallel
with `R_bot`:

```text
R_th  =  R_top ∥ R_bot  =  α × (1 − α) × R_pot
```

Check three knob positions on a **`1 MΩ` (`1000 kΩ`)** guitar volume pot:
- **At `100%` (Volume on 10):** `R_top = 0 Ω` → **`R_th = 0 Ω`**! Zero treble
  loss — full sparkle!
- **At `50%` (Halfway!):** `R_top = 500 kΩ`, `R_bot = 500 kΩ` → **`R_th = 250 kΩ`
  (MAXIMUM!)** Driving an `ECC83`'s `100 pF` Miller input capacitance creates a
  low-pass filter right at:
  ```text
  f_high  =  1 ÷ (2π × 250 kΩ × 100 pF)  =  6.37 kHz!
  ```
  By `10 kHz`, your bright guitar shimmer has already plunged **`−5.4 dB`**!
- **Why HiFi preamps use `50 kΩ` or `100 kΩ` pots instead of `1 MΩ`:**
  At `50%` rotation, a **`100 kΩ`** HiFi pot peaks at only **`25 kΩ`** — pushing
  `f_high` all the way out to **`63.7 kHz`** (`10×` higher, dead flat across
  all human hearing!).

![Lab 9 plot showing pot Thevenin resistance peaking at 250 kOhm for a 1 MOhm guitar pot versus 25 kOhm for a 100 kOhm HiFi pot on the left, and normalized treble response with 0 pF, 100 pF bleed, and 680 pF bright cap on the right.](../../figures/tube-lab-volume-bright-plot.svg)

---

## 3. How a Tiny "Bright Cap" (`C_bright`) Solves It (and Creates Fender Sparkle!)

Solder one tiny capacitor **`C_bright`** directly across the top half of the
volume pot (`R_top`, from input lug to wiper lug):
- **Bass & mids** ignore `C_bright` and obey the regular volume divider.
- **High treble** jumps right *over* `R_top` through `C_bright`, counteracting
  the `C_load` treble loss on the bottom half!

### The Magic Exact-Flat Formula (Compensated Divider)

When the RC time constant of the top equals the RC time constant of the bottom:

```text
R_top × C_bright  =  R_bot × C_load     →     C_bright  =  C_load × α ÷ (1 − α)
```

- **At `50%` (`α = 0.5`) with `C_load = 100 pF`:** Picking **`C_bright = 100 pF`**
  makes the volume pot **100% frequency-flat (`0.0 dB` from `20 Hz` to `40 kHz`!)**
  just like a calibrated `10×` oscilloscope probe!
- **Make `C_bright` bigger (`500 – 1000 pF`):** Now treble jumps *ahead* of
  bass whenever you turn the volume down below `7`, creating a **`+8` to `+12 dB`**
  high-end sparkle boost — the exact secret behind the famous **Fender Twin
  Reverb "Bright Switch"** and **Marshall "Bright Channel"**!

> **Worked Real-World Example — Why a Fender Twin Reverb Sounds "Ice-Picky" at Bedroom Volume (`2`), Yet Glorious on Stage (`6`):**
> On a classic Fender Twin with the Bright Switch ON (`120 pF`–`1000 pF` across the `1 MΩ` volume pot):
> * At **bedroom volume (`2/10`)**, `R_top` is huge (`~900 kΩ`), so almost all bass/mids are blocked while treble leaps straight over `C_bright` → **razor-bright, jangly sparkle** (sometimes too bright with overdrive pedals!).
> * Crank the knob to **stage volume (`6–8/10`)**: `R_top` shrinks dramatically, so bass and mids flood through and catch up to treble → **fat, balanced, shimmering rock tone!** That is why many players flip the Bright Switch OFF at low volume and ON in a dense band mix!

---

## Slow-Motion Freeze-Frame: Follow a Bass Note (`100 Hz`) AND a Treble Shimmer (`10 kHz`) Pin-by-Pin!

Let's send a **`1.00 V`** musical signal into node **`in`** of our `1 MΩ` volume pot (`RTOP` + `RBOT`) feeding an `ECC83` tube (`CMILLER = 100 pF` from `wiper` to `0`), and freeze time at four knob setups using tiny baby-step arithmetic!

### Freeze-Frame A: Volume Wide Open (`10/10`, `α = 1.0`) — Full Sparkle!

- `RTOP = (1 − 1.0) × 1,000 kΩ = 0 Ω` (a direct piece of copper wire!).
- `RBOT = 1.0 × 1,000 kΩ = 1,000 kΩ` (`1 MΩ` down to ground).
- **What reaches `wiper`?** Because `RTOP = 0 Ω`, **`wiper` is wired straight to `in`!**
  - `100 Hz` bass note at `wiper`: **`1.000 V`** (`0.0 dB`).
  - `10 kHz` treble shimmer at `wiper`: **`1.000 V`** (`0.0 dB`).
- Zero blanket! `CMILLER (100 pF)` tries to sip treble, but the zero-ohm input wire effortlessly holds `wiper` at `1.000 V`.

### Freeze-Frame B: Volume Halfway (`5/10`, `α = 0.5`) — **NO Bright Cap (`0 pF`) = Muddy!**

Now turn the knob to halfway (`50%`): `RTOP = 500 kΩ`, `RBOT = 500 kΩ`. Remember how a capacitor acts as a frequency-dependent resistor (`X_C = 1 ÷ (2π × f × C)`):

```text
1) Follow the LOW 100 Hz Bass Note:
   How hard does CMILLER (100 pF) pull at 100 Hz?
     X_C (100 Hz) = 1 ÷ (2 × 3.1416 × 100 × 100×10⁻¹²) = 15,915 kΩ (15.9 MΩ!)
   15.9 MΩ is HUGE compared to RBOT (500 kΩ) — so bass completely ignores CMILLER!
   Voltage divider:  V_wiper (100 Hz) = 1.00 V × (500 kΩ ÷ (500 kΩ + 500 kΩ))
                                      = 1.00 V × 0.500 = 0.500 V  (-6.0 dB, exact half!)

2) Follow the HIGH 10 kHz Treble Shimmer:
   How hard does CMILLER (100 pF) pull at 10 kHz?
     X_C (10 kHz) = 1 ÷ (2 × 3.1416 × 10,000 × 100×10⁻¹²) = 159.2 kΩ!
   UH-OH! 159.2 kΩ is MORE than 3× SMALLER than RBOT (500 kΩ)!
   It drags the bottom half way down!
   Effective corner:  R_th = 500 kΩ ∥ 500 kΩ = 250 kΩ
                      f_high = 1 ÷ (2π × 250 kΩ × 100 pF) = 6.37 kHz
   Extra loss at 10 kHz:  ratio = 10 ÷ 6.37 = 1.57
                          factor = 1 ÷ √(1 + 1.57²) = 1 ÷ √3.465 = 0.537 (-5.4 dB!)
   V_wiper (10 kHz) = 0.500 V × 0.537 = 0.268 V!
```

**Look at what just happened to your music at halfway volume:**
- Your `100 Hz` bass note arrived at **`0.500 V`**.
- Your `10 kHz` cymbal/pick sparkle arrived at only **`0.268 V`** — **nearly HALF as loud as the bass (`−5.4 dB` darker)!** That's the exact "blanket over the speaker"!

### Freeze-Frame C: Same Halfway (`5/10`), Add Neutral Treble Bleed (`CBRIGHT = 100 pF`)!

Now solder **`CBRIGHT = 100 pF`** across `RTOP` (from `in` to `wiper`):
- Look at the **TOP half** (`in` → `wiper`): **`500 kΩ` in parallel with `100 pF`**.
- Look at the **BOTTOM half** (`wiper` → `0`): **`500 kΩ` in parallel with `100 pF`**.
- **THEY ARE 100% IDENTICAL TWINS AT EVERY SINGLE FREQUENCY!**
  - `100 Hz` bass note at `wiper`: **`0.500 V` (`−6.0 dB`)**.
  - `1 kHz` vocal note at `wiper`: **`0.500 V` (`−6.0 dB`)**.
  - `10 kHz` treble shimmer at `wiper`: **`0.500 V` (`−6.0 dB`)** — **0.0 dB loss!**
  - `40 kHz` ultrasonic note at `wiper`: **`0.500 V` (`−6.0 dB`)**!

### Freeze-Frame D: Bedroom Volume (`2/10`, `α = 0.2`) + Fender Bright Switch (`CBRIGHT = 680 pF`)!

Now turn the knob down low (`RTOP = 800 kΩ`, `RBOT = 200 kΩ`) with **`CBRIGHT = 680 pF`**:
- **`100 Hz` bass note** ignores the tiny caps and obeys the resistors: `1.00 V × (200 ÷ 1,000) = 0.200 V` (quiet bedroom bass!).
- **`10 kHz` treble shimmer** zooms straight through `CBRIGHT (680 pF)` whose reactance at `10 kHz` is only **`23.4 kΩ`** (ignoring `RTOP = 800 kΩ` completely!) and divides against `CMILLER (100 pF, 159.2 kΩ)`:
  ```text
  Capacitive divider at high treble:
    V_wiper (10 kHz) ≈ 1.00 V × (680 pF ÷ (680 pF + 100 pF))
                     = 1.00 V × (680 ÷ 780) = 0.872 V!
  ```
- Compare treble (`0.872 V`) against bass (`0.200 V`): **`0.872 ÷ 0.200 = 4.36×` louder treble (`+12.8 dB` boost!)** — instant crystalline Fender chime at quiet apartment volume!

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

1. **The Healthy HiFi Sweet Spot (`R_pot = 100 kΩ` Audio Taper, `C_bright = 0 pF`):**
   - **What you hear:** Crystal-clear, dead-flat stereo music from `20 Hz` to `20 kHz` at EVERY single notch of the volume dial — no bright cap needed!
   - **Why:** Even at worst-case `50%`, `R_th = 25 kΩ`, pushing `f_high` out to **`63.7 kHz`** (more than `3×` above human hearing!).
2. **Classic Mistake #1 — Using a `1 MΩ` Guitar Pot with ZERO Bright Cap (and Long Cable):**
   - **What you hear:** Sounds bright and lively with Volume on `10`, then turns **dark, dull, and muffled** the second you roll Volume back to `5` or `6` for rhythm playing.
   - **Why:** `R_th` peaks at `250 kΩ` against `100 pF` Miller capacitance, slicing treble down `−5.4 dB` at `10 kHz`.
   - **1-Step Fix:** Solder a **`100 pF – 150 pF`** ceramic/silver-mica Treble Bleed capacitor between the Input lug and Wiper lug of the volume pot!
3. **Classic Mistake #2 — Leaving a Huge `1000 pF` Bright Switch ON at Low Volume (`2/10`) with a Fuzz/Overdrive Pedal:**
   - **What you hear:** **Harsh, brittle, "ice-pick-in-the-ear" fizzy buzz!**
   - **Why:** At low volume (`α = 0.2`), a `1000 pF` bright cap shoots treble **`+12` to `+15 dB`** above the bass, letting every harsh clipped harmonic from your overdrive pedal bypass the volume control at nearly full blast!
   - **1-Step Fix:** Flip the Bright Switch **OFF** at bedroom volume (or swap `1000 pF` for a gentler **`120 pF`** treble bleed, or turn the amp up past `6/10` so `R_top` shorts the bright cap out!).
4. **Classic Mistake #3 — Buying a Linear (`B500K` / `B1M`) Pot Instead of an Audio/Log (`A500K` / `A1M`) Pot:**
   - **What you hear:** Dead silence at `0`, suddenly **EAR-SPLITTINGLY LOUD by `2`**, and barely any louder from `3` to `10`!
   - **Why:** Human hearing is logarithmic — `10%` voltage sounds roughly half as loud to our ears, and a linear pot already hits `20%` voltage at knob mark `2`!
   - **1-Step Fix:** Always check the letter stamped on the pot casing — buy **`A` (Audio / Log)** for Volume controls!

---

## 4. Guided Exercises in Interactive Lab 9

Open [tube-volume-bright-cap-lab.html](../../interactive/tube-volume-bright-cap-lab.html)
and test all four stories:

1. **Volume on 10 (`Story 1`):** Notice `R_th ≈ 0 Ω` and the treble line stays
   flat at `0.0 dB`.
2. **Halfway Muddy Loss (`Story 2`):** Set Volume to `50%` on a `1 MΩ` pot with
   `C_bright = 0 pF`. Watch `R_th` hit **`250 kΩ`** and the `10 kHz` treble
   meter drop to **`−5.4 dB`**! *(Bonus: slide `R_pot` down to `100 kΩ` like a
   HiFi preamp and watch the mud vanish immediately!)*
3. **Neutral Treble Bleed (`Story 3`):** Keep Volume at `50%` (`1 MΩ` pot) and
   add **`C_bright = 100 – 120 pF`**. Watch the teal Bode line snap right back
   to **ruler-flat `0.0 dB`**!
4. **Fender Bright Switch (`Story 4`):** Turn Volume down to `30%` and flip
   `C_bright` up to **`1000 pF`**. Watch the curve shoot up `+10 dB` above
   `1 kHz` — instant glassy clean sparkle at bedroom volumes! Now turn Volume
   back up toward `100%` and watch the bright boost automatically fade away as
   `R_top` shrinks to `0 Ω`!

---

## 5. Run It Yourself in SPICE (Compare `0 pF` vs. `100 pF` vs. `680 pF`!)

```spice
Volume pot at 50% (1 MOhm) driving ECC83 Miller input (100 pF)
VIN in 0 AC 1

* Pot split at 50%: RTOP = 500k, RBOT = 500k
RTOP in wiper 500k
RBOT wiper 0  500k

* Try swapping CBRIGHT: 0.01p (off) | 100p (flat bleed!) | 680p (Bright Switch!)
CBRIGHT in wiper 100p

* Next ECC83 tube's Miller input capacitance (~100 pF)
CMILLER wiper 0 100p

.AC DEC 25 20 40k
.PRINT AC VDB(wiper)
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

Here is what EVERY single line of that netlist connects and tells SPICE to measure:

- **Line 1 (`Volume pot at 50% (1 MOhm)...`):** The **title line** describing the circuit (always ignored as a component by SPICE).
- **Line 2 (`VIN in 0 AC 1`):** Connects a **`1.0 V` AC test tone generator** between node `in` (top lug of the volume pot) and ground (`0`). Because it's `1.0 V` (`0 dB`), any voltage measured at `wiper` immediately shows the pot's exact gain/loss!
- **Line 4–5 (`RTOP in wiper 500k` and `RBOT wiper 0 500k`):** A **`1 MΩ` (`1,000 kΩ`) volume potentiometer frozen right at halfway (`50%`)!** `RTOP` (`500 kΩ`) is the top half from `in` to the moving `wiper`, and `RBOT` (`500 kΩ`) is the bottom half from `wiper` down to ground (`0`).
- **Line 8 (`CBRIGHT in wiper 100p`):** The **`100 pF` Bright / Treble Bleed capacitor** bridged directly across `RTOP` (from `in` to `wiper`). Try editing **`100p`** to **`0.01p`** (effectively disconnected → see the `−5.4 dB` treble drop!), **`100p`** (exact flat `−6.0 dB` everywhere!), or **`680p`** (Fender Bright Switch sparkle boost!).
- **Line 11 (`CMILLER wiper 0 100p`):** Represents the next `ECC83` tube's hidden **`100 pF` Miller input capacitance** sitting between the `wiper` (Stage 2's grid) and ground (`0`).
- **Line 13 (`.AC DEC 25 20 40k`):** Run an **AC Frequency Sweep** from **`20 Hz`** (deepest bass) up to **`40 kHz`** (`40,000 Hz`, ultrasonic treble), checking **`25` test frequencies per decade** (each `10×` jump in frequency: `20→200`, `200→2k`, `2k→20k`).
- **Line 14 (`.PRINT AC VDB(wiper)`):** Print the voltage at node `wiper` in **decibels (`VDB`)** at every frequency! Flat `−6.02 dB` across the whole table means **zero tone loss!**
- **Line 15 (`.END`):** Signals the end of the netlist.

</details>

---

## 6. Quick Junior FAQ

- **Why do guitar amps use `1 MΩ` volume pots if `100 kΩ` loses less treble?**
  Because a passive guitar pickup (or a high-impedance `ECC83` tone stack from
  [Lab 4](tube-guitar-overdrive-junior-guide.md)) has a high source impedance
  itself (`50–250 kΩ`). Putting a low `50 kΩ` pot directly behind a guitar
  pickup loads down the pickup's resonant peak and kills output level — so
  guitar amps use `500 kΩ – 1 MΩ` pots and fix the treble loss with bright caps!
- **Why do real volume knobs use "Audio / Log Taper" (`A500K`) instead of Linear (`B500K`)?**
  Human ears hear loudness **logarithmically**! A linear pot jumps from quiet
  to almost full blast between `0` and `2` on the dial, leaving `3` through `10`
  feeling barely louder. An Audio-taper pot stays around `10–15%` resistance at
  halfway rotation so every notch on the dial sounds smoothly louder!
- **Why does my bright switch sound harsh/ice-picky at volume `2`, then disappear at volume `9`?**
  Because at low volume (`α = 0.2`), `C_bright` is much bigger than the flat
  balance value `C_load × 0.2/0.8`, giving a huge `+12 dB` treble boost. Near
  full volume (`α = 0.95`), `R_top` is tiny and shorts right across `C_bright`,
  so the bright cap turns itself off automatically!

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — why does `500 kΩ` in parallel with `500 kΩ` equal `250 kΩ` instead of `1,000 kΩ`?"**
   Great question! When resistors are wired **end-to-end (series)**, electricity must push through BOTH, so resistances ADD (`500 + 500 = 1,000 kΩ`). When they are wired **side-by-side (parallel)**, electricity gets TWO lanes to flow through at the same time — twice as easy to flow means **HALF the resistance** (`500 ÷ 2 = 250 kΩ`)! Looking out from the wiper, `RTOP` goes to the low-impedance input source and `RBOT` goes to ground — both act as side-by-side AC paths!
2. **"If `100 pF` makes halfway (`50%`) dead-flat, what happens at `25%` or `75%`?"**
   Look at the exact formula `C_bright = C_load × α ÷ (1 − α)`:
   - At `50%` (`α = 0.5`), `100 pF` is exact (`0.0 dB`).
   - At `25%` (`α = 0.25`), the exact flat value would be `100 × (0.25 ÷ 0.75) = 33 pF` — so a fixed `100 pF` cap gives a gentle, pleasing treble lift as you turn quieter!
   - At `75%` (`α = 0.75`), `R_top` shrinks to `250 kΩ`, so the pot is already bright and `100 pF` still keeps it within `~1 dB` of flat!
3. **"Can I put a tiny resistor in series with `C_bright` to tame a harsh Bright Switch?"**
   **YES!** That is the classic **"Kinman / Duncan Treble Bleed"** trick! Putting a `100 kΩ – 220 kΩ` resistor in series (or parallel) with `C_bright` caps how much treble can leap across at very low volumes, preventing ice-pick brightness at `1–2/10` while still saving your highs at `5/10`!
4. **"Why is `0.01p` used in the SPICE comment to turn `CBRIGHT` 'off' instead of `0`?"**
   Some SPICE solvers warn or ignore a `0 pF` capacitor, whereas `0.01 pF` (`10 femtofarads`, ten-thousandths of `100 pF`) has a giant `1.6 GΩ` reactance at `10 kHz` — acting 100% electrically invisible while keeping the circuit topology identical!
5. **"Why can't I plug my phone (`1 V`) straight into a vinyl Phono input (`5 mV`)?"**
   Because a phono input amplifies signals by **`~100×` to `1,000×` (`+40` to `+60 dB`)** AND boosts bass by `+20 dB`! Feeding `1,000 mV` into an input expecting `5 mV` slams the very first `ECC83` tube `200×` past its ceiling → horrible, deafening distorted fuzz!
6. **"Wait — does a guitar's own onboard Volume knob (inside the guitar body!) suffer from the EXACT same treble loss?"**
   **YES!!** Inside your guitar, your `250 kΩ` or `500 kΩ` Volume pot feeds straight into your **guitar cable** (a `15 ft` cable has **`~450 pF`** of capacitance — even BIGGER than a tube's `100 pF` Miller cap!). That's why millions of guitarists solder a tiny `180–680 pF` treble-bleed capacitor right onto their guitar's volume knob too!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Guess each answer before reading the solution!

1. **Puzzle 1:** You have a **`500 kΩ`** volume potentiometer. At what knob position does its effective source resistance `R_th` reach its WORST (highest) value, and how many `kΩ` is `R_th` there?
   - *Answer:* Right at **halfway (`50%`, `α = 0.5`)**! `R_top = 250 kΩ`, `R_bot = 250 kΩ`, and `250 kΩ ∥ 250 kΩ =` **`125 kΩ`** (always `¼` of `R_pot`!).
2. **Puzzle 2:** Your friend builds a clean HiFi tube preamp for a `2 V` DAC and asks whether to use a **`1 MΩ`** pot or a **`50 kΩ`** pot. Which one keeps treble completely flat with zero bright cap?
   - *Answer:* **`50 kΩ`!** At halfway (`50%`), `R_th = 12.5 kΩ`, putting `f_high` above **`127 kHz`** — effortlessly flat across all audio frequencies!
3. **Puzzle 3:** On a `1 MΩ` guitar volume pot turned to **`50%`** feeding a `100 pF` `ECC83` Miller load, what exact `C_bright` value makes the pot **100% frequency-flat (`0.0 dB` tilt)**?
   - *Answer:* **`100 pF`**! Because `R_top = R_bot = 500 kΩ`, making `C_bright = C_load = 100 pF` turns top and bottom into identical twins.
4. **Puzzle 4:** Why does a `1000 pF` Fender Bright Switch stop sounding extra-bright when you crank the Volume knob all the way up to `10/10`?
   - *Answer:* Because at `10/10`, `R_top` shrinks to **`0 Ω`** (a direct wire connecting `in` to `wiper`), which completely bypasses/shorts out `C_bright` so bass, mids, and treble all pass at full `100%`!
