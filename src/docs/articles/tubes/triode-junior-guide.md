# How Triodes Work — A Beginner's Visual & Animated Guide

[Vacuum tubes](README.md) · [Start Here: Power Tubes Junior Guide & Lab](power-tubes-junior-guide.md) · [Animated Triode Lab](../../interactive/triode-junior-animation.html) · [How Pentodes Work](pentode-junior-guide.md) · [19 Junior Circuit Labs](tube-circuits-junior-labs.md) · [Koren Beginner Guide](koren-tube-model-guide.md)

**The triode is the simplest amplifying vacuum tube ever invented — just three
electrodes inside a glass bulb (`P, G, K`).**
Yet from `ECC83` guitar preamps to `300B` audiophile power amps, those three
parts power almost every famous tube sound. This guide explains how triodes
work in plain English, with diagrams, plots, and an offline electron animation.

> **Watch it live!** Open the offline
> [Animated Triode Junior Lab](../../interactive/triode-junior-animation.html)
> in your browser to watch glowing electrons bounce off cutoff, pulse cleanly
> in Class A, get captured by a positive grid, and flip any of the 7 built-in
> triodes between **Gain Stage** and **Cathode Follower** modes.

> **Still confused about power triodes, pentodes and output transformers?**
> Start with the slower, step-by-step
> [Power Tubes Junior Guide & Lab](power-tubes-junior-guide.md)
> ([workbench](../../interactive/power-tubes-junior-lab.html)) — it explains the
> electron faucet, the OPT gearbox, ultra-linear/triode-strapped modes and
> push-pull from zero before returning here for the full 7-triode animation.

---

## If You're Still Confused, Start With These Six Sentences

1. **A triode is a voltage-controlled electron valve.** It has only three
   electrodes inside a glass bulb: a hot **Cathode (`K`)** that boils off
   electrons, a **Grid (`G`)** that acts like a faucet handle, and a
   high-voltage **Plate (`P`)** that collects the electrons.
2. **The grid barely touches the electron stream, yet it controls it.** A small
   negative grid voltage (`−2 V`) pushes electrons back toward the cathode; a
   slightly less negative voltage lets a big steady stream reach the plate. In
   normal Class A operation almost **zero current** flows into the grid, so the
   tube does not load your guitar pickup.
3. **A triode turns current changes into voltage changes with a plate
   resistor.** When more current flows through `Rp` (say `100 kΩ`), more voltage
   is dropped across `Rp`, so the plate voltage goes **down** — that is why a
   common-cathode gain stage is **inverting**.
4. **`μ = gm × rp` is the whole triode personality in one line.** `μ`
   (amplification factor) is the maximum voltage leverage; `gm` is how touchy
   the grid is; `rp` is the tube's own internal resistance. High-`μ` tubes like
   `ECC83` give lots of voltage gain but have high `rp`; low-`μ` power triodes
   like `300B` have low `rp` and can deliver real current.
5. **The same triode can be a megaphone or a buffer.** Take the output from the
   **Plate** and you get a big inverted voltage gain (`−59×`); take it from the
   **Cathode** with the plate tied to `B+` and you get a non-inverting
   near-unity follower (`+0.93×`) with tiny output impedance (`~300 Ω`) — ideal
   for driving cables and heavy loads.
6. **Miller capacitance and curves explain the rest.** The tiny grid-to-plate
   capacitance inside the glass looks `1 + |gain|` times bigger in an inverting
   stage (the Miller effect), which is why `68 kΩ` grid stoppers protect tube
   amps from radio interference. And because the plate curves are curved, not
   straight, the waveform bends smoothly when pushed too hard.

### What a Triode Is NOT

- **Not a complete amplifier by itself.** It needs a DC supply (`B+`), a way to
  set its bias (cathode resistor or fixed supply), and a load resistor or
  transformer. The tube is only the controllable valve.
- **Not a current-controlled device like a BJT.** In normal audio operation the
  grid voltage controls plate current while grid current stays essentially
  zero (`Ig = 0` for `Vgk ≤ 0`).
- **Not always a "warm distortion box."** Triode gain stages can be very clean
  (`< 0.1%` distortion) when kept in their linear region; they only bend warmly
  when overdriven or run with little negative feedback.
- **Not a pentode with a missing pin.** A triode has three electrodes; a
  pentode adds a screen grid (`G2`) and suppressor grid (`G3`) to solve
  different power and capacitance problems — see [How Pentodes Work](pentode-junior-guide.md).
- **Not "upside-down sound is broken."** A single common-cathode stage inverts
  the wave; two inverting stages in a row cancel that flip, and your ear cannot
  tell absolute polarity on a single speaker.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Forget complicated schematics for two minutes and picture a **three-floor
elevator shaft inside a sealed glass jar** with all the air pumped out:

- **Ground Floor — The Cathode (`K`):** Imagine a glowing orange campfire. Heat
  makes millions of tiny negatively charged sparks (**electrons**) float upward
  into the empty glass shaft.
- **Penthouse Roof — The Plate (`P`):** We hook the top metal plate to a strong
  positive battery (`+250 V`, called `B+`). Opposite charges attract, so the
  plate acts like a giant overhead vacuum cleaner pulling those sparks straight
  up to the roof.
- **Second Floor — The Control Grid (`G`):** Right above the campfire sits an
  open wire screen — like a window screen with wide gaps. Because it sits
  **super close** to the campfire, even a tiny negative voltage on that wire
  screen acts like a strict nightclub bouncer:
  - Make the screen **strongly negative (`−4 V`)** → the bouncer slams the door.
    Every spark bounces back down to the campfire (**Cutoff**).
  - Make the screen **gently negative (`−2 V`)** → a smooth, steady crowd
    streams straight through the gaps without touching the screen wires
    (**Class A Clean Amplification**). Because nobody touches the wires, your
    delicate guitar pickup doesn't have to work hard at all (`Ig = 0`)!
  - Make the screen **positive (`+1 V`)** → the bouncer vanishes AND the wire
    screen itself starts grabbing passing sparks (**Positive-Grid Overdrive**),
    softly squashing loud rock guitar peaks!

### Why can this one 3-part bulb do TWO totally opposite jobs?
Imagine holding a **long lever** (that's the triode):
1. **Job 1 — The Megaphone ("Common-Cathode Gain Stage"):** Bolt the bottom
   (`K`) to the floor (`0 V`), wiggle the grid (`G`), and read your signal off
   the top (`P`). Now a whisper-quiet **`1 V`** wiggle makes the top swing a
   giant **`59 V`** (upside-down)! Great for boosting tiny microphones or
   guitars — **but** it's delicate and gets tired easily if you ask it to drive
   long cables or heavy loads.
2. **Job 2 — The Heavy-Duty Helper ("Cathode Follower"):** Bolt the top (`P`)
   solidly to `+250 V`, put a resistor under the bottom (`K`), and take your
   signal from `K`! Now there is **no volume boost** (`+0.93×`, right-side-up),
   **but** the output becomes **`125×` stronger and stiffer** — able to push
   long cables and heavy circuits effortlessly without losing a speck of treble!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (Every Letter Explained!) (click to expand)</strong></summary>

Keep this quick cheat sheet next to you — zero mystery symbols allowed:

| Symbol | Spoken Name | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- | --- |
| **`P`**, **`Va`**, **`Vp`** | **Plate (Anode)** | Top positive metal electrode that collects electrons (`a` = anode, `p` = plate). | The suction fan on the ceiling. |
| **`G`**, **`Vg`** | **Control Grid** | Wire mesh sitting close to the cathode that controls current flow. | The bouncer / faucet handle right above the source. |
| **`K`**, **`Vk`** | **Cathode** | Heated bottom metal electrode that boils off free electrons. | The glowing orange campfire / toaster strip. |
| **`Vgk`**, **`Vpk`** | **Relative Voltages** | `Vgk = Vg − Vk` and `Vpk = Vp − Vk`. A tube *only* cares about voltage differences relative to its own cathode `K`! | Measuring your height from the floor you're standing on, not sea level. |
| **`Ip`**, **`Ig`** | **Plate & Grid Current** | `Ip` = electron flow reaching the plate (`mA`); `Ig` = electrons caught by the grid (`0` during normal negative bias!). | People reaching the roof (`Ip`) vs. bumping into the door frame (`Ig`). |
| **`B+`** | **High-Voltage Supply** | Steady positive DC power rail (e.g., `+250 V` or `+300 V`) powering the tube. | The water tower at the top of the hill. |
| **`Rp`**, **`RK`** | **Plate / Cathode Resistor** | `Rp` sits above `P` to turn current into big output voltage; `RK` sits below `K` in a Cathode Follower. | Turning flow (`mA`) into pressure (`V`) using Ohm's law (`V = I × R`). |
| **`μ`** | **Amplification Factor** | Maximum possible voltage leverage (`1 V` on `G` offsets `μ` volts on `P`). | A seesaw lever ratio (`100.5×` on `ECC83`, `3.9×` on `300B`). |
| **`gm`** | **Transconductance** | How many milliamps (`mA`) plate current moves per `1 V` nudge on the grid (`mS` = milliSiemens = `mA/V`). | How sensitive a car's gas pedal is. |
| **`rp`** | **Plate Resistance** | Tube's own internal resistance to plate-voltage changes (`kΩ` or `Ω`). | How narrow or wide the tube's internal pipe is. |
| **`\|\|`** | **In Parallel** | Two resistors side-by-side sharing current: `R1 \|\| R2 = (R1 × R2) / (R1 + R2)` (always smaller than either one alone!). | Opening a second checkout lane at the grocery store lowers total waiting resistance! |
| **`CGP`**, **Miller Effect** | **Grid-to-Plate Capacitance** | Tiny metal-to-metal capacitor inside the glass (`1.6 pF` on `ECC83`) that *appears* `60×` larger (`~100 pF`) in an inverting gain stage! | Trying to push a door open while somebody on the other side pulls it 59× harder the opposite way. |
| **`mA`, `µA`, `pF`, `kΩ`** | **Units** | `mA` = thousandth of an amp (`0.001 A`), `µA` = millionth (`0.000001 A`), `pF` = trillionth of a farad (`10⁻¹² F`), `kΩ` = `1,000 Ω`. | Just everyday metric sizing, like millimeters and grams. |
| **`H2`**, **`H3`** | **2nd & 3rd Harmonics** | Gentle octave overtone (`H2`, warm & musical) vs. harsher odd overtone (`H3`, crunchy clipping). | Warm acoustic shimmer (`H2`) vs. rock fuzz (`H3`). |

</details>

---

## Visual Summary: How to Read the Triode Graphs

If the equations still feel foggy, keep these four pictures in mind. Every
graph in this guide answers one simple question:

| Figure | Axes / what is drawn | How to read it in plain English |
| --- | --- | --- |
| [3 states of a triode](../../figures/triode-how-it-works-diagram.svg) | Three glass cross-sections: **Cutoff** (`Vg = −4 V`), **Class A** (`Vg = −2 V`), **Overdrive** (`Vg = +1 V`) | Left: negative grid repels electrons (`Ip ≈ 0`). Middle: smooth stream, zero grid current (`Ig = 0`). Right: grid becomes positive and steals electrons like a diode (`Ig = 500 µA`). |
| [Two circuits plot](../../figures/triode-two-circuits-plot.svg) | Left: `Vin` (`−4` to `+1 V`) vs. plate `Vout` (`0–260 V`). Right: `Vin` (`0–180 V`) vs. cathode `Vout` (`0–200 V`) | Left curve slopes **down** steeply: small input wiggle makes a large **inverted** output (`−59×`). Right curve hugs the dashed 1:1 line: output follows the grid **right-side-up** (`+0.93×`) with `~300 Ω` output impedance. |
| [Seven built-in triodes](../../figures/triode-seven-tubes-plot.svg) | Left: horizontal `μ` bars with `rp` and `Ip` badges. Right: bare `CGP` vs. effective Miller input capacitance `Cin` | A long `μ` bar (`ECC83`, `100.5`) comes with a large `rp` (`61 kΩ`) and huge Miller `Cin` (`~100 pF`). The `300B` is the opposite: modest `μ` (`3.9`), tiny `rp` (`709 Ω`), and low gain but high current. |
| Tube plate curves (`Vp` vs. `Ip`) | Horizontal axis = plate voltage `Vp`; vertical axis = plate current `Ip`; each grey curve is one fixed grid voltage `Vg1` | **More negative grid → curve shifts down** (less current). **Steeper curve → lower `rp`** (more current per volt). **Vertical spacing between curves → higher `gm`**. A straight resistor/transformer load line laid over these curves tells you the actual operating point. |

> **Read curves like a map, not a formula:** pick a grid voltage curve, pick a
> plate voltage on the x-axis, and read the plate current on the y-axis. Then
> slide your finger along the load line — that path is what the music follows.

---

## 1. The 3 States of a Triode (Cutoff, Class A, and Overdrive)

Inside a triode (*tri* = 3 electrodes), electrons boil off a hot **Cathode
(`K`)**, fly through a nearby wire mesh called the **Grid (`G`)**, and land on
a high-voltage **Plate (`P`)**. Changing just the voltage on `G` moves the tube
through three distinct states:

![Three glass-tube cross-sections showing an ECC83 triode in Cutoff at -4 V, Class A Sweet Spot at -2 V, and Positive-Grid Overdrive at +1 V.](../../figures/triode-how-it-works-diagram.svg)

1. **Cutoff (`Vg = −4 V`, Faucet OFF):** The grid is strongly negative,
   creating an electric wall right above the cathode. Rising electrons stop and
   bounce back down to `K` — only a tiny trickle (`6.5 µA`) slips through.
2. **Class A Sweet Spot (`Vg = −2 V`, Clean Amplification):** The grid is
   negative enough that **no electrons touch the grid wire (`Ig = 0`)**, yet
   gentle enough that a smooth stream reaches the plate (`1.20 mA`). Because
   `Ig = 0`, the tube draws virtually **zero current** from a guitar pickup or
   microphone!
3. **Positive-Grid Overdrive (`Vg = +1 V`, Diode Clipping):** Push the grid
   above `0 V` and the floodgates fly open (`8.70 mA`) — **and** the now-positive
   grid wire starts pulling electrons into itself like a small diode
   (`Ig = 500 µA`). In a guitar amp, that sudden grid current smoothly rounds
   off the peaks of loud notes.

---

## 2. The Triode Golden Triangle (`μ = gm × rp`)

Every triode datasheet lists three numbers that sound intimidating until you
see how they fit together:

| Symbol | Name | Plain-English meaning | `ECC83` example | `300B` example |
| --- | --- | --- | ---: | ---: |
| **`μ`** | Amplification factor | Maximum voltage leverage (`1 V` on `G` offsets `μ` volts on `P`). | `100.5` | `3.9` |
| **`gm`** | Transconductance | How touchy the faucet is (`mA` of plate current per `1 V` grid nudge). | `1.64 mS` | `5.46 mS` |
| **`rp`** | Plate resistance | How strongly the tube resists plate-voltage changes. | `61.3 kΩ` | `0.71 kΩ` |

They always obey one simple rule:

```text
μ  =  gm × rp
```

Check both examples:
- `ECC83`: `1.64 mS × 61.3 kΩ = 100.5` (huge gain, high internal resistance!)
- `300B`: `5.46 mS × 0.709 kΩ = 3.87` (modest gain, ultra-low internal resistance — can push big speaker currents!)

> **Everyday Intuition & Worked Example 1 — Sports Car (`ECC83`) vs. Tow Truck (`300B`):**
> * You **can't** use a tiny `ECC83` (`rp = 61 kΩ`, `1 mA`) to push a heavy `8 Ω` speaker — it's like towing a boat with a bicycle! Its job is amplifying a **`50 mV` guitar pickup** up to **`3.0 V`** (`60×` boost!).
> * You **wouldn't** plug a quiet `2 mV` microphone straight into a `300B` (`μ = 3.9`) — it would barely lift it to `6 mV`! Instead, you put an `ECC83` *in front* of the `300B` so the sports car builds voltage and the tow truck drives the speaker!

---

## 3. One Triode, Two Classic Jobs: Gain Stage vs. Cathode Follower

Just like pentodes have three wiring modes, a triode has **two iconic circuits**
depending on which pin you take the output from:

![Side-by-side schematics comparing an inverting ECC83 common-cathode voltage amplifier against a non-inverting 12BH7A cathode follower buffer.](../../figures/triode-circuits-schematic-diagram.svg)

![Two-panel comparison: ECC83 Common-Cathode Gain Stage on the left showing steep inverting -59x boost, and 12BH7A Cathode Follower on the right tracking Vin right-side-up at +0.93x.](../../figures/triode-two-circuits-plot.svg)

| Circuit | Output pin | SPICE wiring | Voltage gain | Output impedance | Miller input cap | Best job |
| --- | --- | --- | ---: | ---: | ---: | --- |
| **Common-Cathode Gain Stage** | Plate (`P`) | `X1 p g 0 ECC83` | **`−59×`** *(inverted!)* | High (`~38 kΩ`) | Large (`~97 pF`) | Boost tiny mic / guitar signals loudly |
| **Cathode Follower** | Cathode (`K`) | `X1 bplus g k 12BH7A` | **`+0.93×`** *(same sign)* | Tiny (`~300 Ω`) | Near zero (`~3 pF`) | Buffer & drive long cables or heavy loads |

### What is the "Miller Effect" in 2 sentences?
Inside the glass bulb, the grid and plate form a tiny capacitor (`CGP`, only
`1.6 pF` on an `ECC83`). In an inverting **Gain Stage**, whenever `Vg` goes UP
by `+1 V`, `Vp` plunges DOWN by `−60 V` — so the voltage *across* `CGP` changes
by **`61 V`**, making that tiny `1.6 pF` act like a **`~100 pF`** treble-cutting
capacitor at the input!

In a **Cathode Follower**, `Vp` doesn't swing at all (it's tied straight to
`B+`), so the Miller effect vanishes — which is why pairing an `ECC83` Gain
Stage with a `12BH7A` Cathode Follower (as in
[`ecc83-12bh7a.cir`](../../../../circuits/vacuum-tubes/ecc83-12bh7a.cir)) is a
timeless HiFi recipe!

> **Worked Example 2 — Feel the Miller Effect With Real Guitar-Amp Numbers:**
> Look at the `68 kΩ` input "grid-stopper" resistor sitting right on the grid of almost every Fender or Marshall `ECC83` input stage. Paired with `ECC83`'s `~100 pF` Miller input capacitance, calculate the low-pass cutoff:
> `f_c = 1 / (2π × 68 kΩ × 100 pF) ≈ 23.4 kHz`!
> That tiny `1.6 pF` glass capacitance multiplied `61×` by the Miller effect automatically turns the `68 kΩ` resistor into an invisible **AM-radio blocker** — letting every crisp `20 kHz` guitar harmonic pass while stopping `1 MHz` local radio stations from playing through your guitar amp!

> **Worked Example 3 — Why `μ = 100.5` Does Not Mean Your Stage Has `100×` Gain:**
> The datasheet `μ` is the *maximum possible* voltage leverage when the plate is
> held at a fixed voltage. In a real common-cathode stage, the plate resistor
> `Rp` forms a voltage divider with the tube's own internal resistance `rp`:
>
> ```text
> Small-signal gain:  Av ≈ −μ × Rp / (rp + Rp)
>                     = −100.5 × 100 kΩ / (61.3 kΩ + 100 kΩ)
>                     = −100.5 × 0.620
>                     ≈ −62.3×   (inverted!)
>
> Output impedance:   Z_out = rp || Rp
>                     = (61.3 kΩ × 100 kΩ) / (61.3 kΩ + 100 kΩ)
>                     ≈ 38.0 kΩ
> ```
>
> The quick formula gives `≈ −62×`; the full nonlinear `ECC83` sweep in the
> freeze-frame below measures `−58.8×` for a large `±0.5 V` swing because the
> tube's local `μ` and `rp` change slightly along the curved transfer line.
> Both numbers tell the same story: **a `100 kΩ` plate resistor cannot let the
> tube reach its full open-circuit `μ`, and the stage's output impedance is
> still high (`~38 kΩ`).**

> **Worked Example 4 — Why a `38 kΩ` Gain Stage Loses Almost Everything Into a `10 kΩ` Load (and a Cathode Follower Does Not):**
> Suppose the next stage or a long cable presents a `10 kΩ` AC load:
>
> ```text
> ECC83 Gain Stage (Z_out ≈ 38 kΩ):
>   Voltage divider = 10 kΩ / (38 kΩ + 10 kΩ) = 0.208 → only 20.8% survives!
>   Loss in dB       = 20 × log10(0.208) ≈ −13.6 dB  (thin, muffled, quiet!)
>
> 12BH7A Cathode Follower (Z_out ≈ 300 Ω):
>   Voltage divider = 10 kΩ / (10 kΩ + 0.3 kΩ) = 0.971 → 97.1% survives!
>   Loss in dB       = 20 × log10(0.971) ≈ −0.26 dB  (essentially untouched!)
> ```
>
> This is why a high-gain `ECC83` stage is often followed by a `12BH7A` cathode
> follower: the gain stage supplies **voltage**, and the follower supplies
> **low output impedance** to push that voltage into a real load. The same idea
> appears in [Power Tubes Junior Guide](power-tubes-junior-guide.md) when a
> power tube needs an output transformer to drive an `8 Ω` speaker.

### Slow-Motion Freeze-Frame: Follow ONE Musical Note Through BOTH Triode Circuits!

Let's freeze time and trace real numbers through **both** classic triode
wirings with zero skipped arithmetic!

#### Circuit A — Common-Cathode `ECC83` Gain Stage (`B+ = 250 V`, `Rp = 100 kΩ`, `K = 0 V`)
Handy Ohm's-law trick: with `Rp = 100 kΩ`, every **`1.00 mA`** flowing through
`Rp` drops **`100.0 V`** (`0.001 A × 100,000 Ω = 100 V`), and `Vp = 250.0 V − drop`:

```text
Freeze-Frame 1 — SILENCE / IDLE (Vg = -1.5 V):
  1. Grid sits at -1.5 V, Cathode sits at 0.0 V  -->  Vgk = -1.5 V (Ig = 0!)
  2. ECC83 conducts Ip = 0.777 mA (0.78 mA).
  3. Drop across Rp (100 kΩ) = 0.777 mA × 100 kΩ = 77.7 V.
  4. Plate output Vp = 250.0 V - 77.7 V = 172.3 V.  (Our quiet resting Q-point!)

Freeze-Frame 2 — POSITIVE NOTE PEAK (+0.5 V wave arrives -> Vg = -1.0 V):
  1. Grid moves UP to -1.5 + 0.5 = -1.0 V (less negative -> faucet opens wider!).
  2. ECC83 current rises to Ip = 1.085 mA (1.09 mA).
  3. Drop across Rp (100 kΩ) = 1.085 mA × 100 kΩ = 108.5 V.
  4. Plate output Vp = 250.0 V - 108.5 V = 141.5 V.
  5. Change from idle: 141.5 - 172.3 = -30.8 V! (Input went UP, plate plunged DOWN!)

Freeze-Frame 3 — NEGATIVE NOTE VALLEY (-0.5 V wave arrives -> Vg = -2.0 V):
  1. Grid moves DOWN to -1.5 - 0.5 = -2.0 V (more negative -> faucet pinches tighter!).
  2. ECC83 current drops to Ip = 0.497 mA (0.50 mA).
  3. Drop across Rp (100 kΩ) = 0.497 mA × 100 kΩ = 49.7 V.
  4. Plate output Vp = 250.0 V - 49.7 V = 200.3 V.
  5. Change from idle: 200.3 - 172.3 = +28.0 V! (Input went DOWN, plate rose UP!)

TOTAL SCORE:
  Input swing  = (-1.0 V) - (-2.0 V) =  1.0 V peak-to-peak
  Output swing =  200.3 V - 141.5 V  = 58.8 V peak-to-peak  -->  Gain = -58.8x!
  Output impedance Z_out = rp || Rp = (61.3 × 100) / (61.3 + 100) = 38.0 kΩ (high!)
```

#### Circuit B — `12BH7A` Cathode Follower (`B+ = 250 V`, `P = B+`, `RK = 18 kΩ` under `K`)
Wait — beginners always ask: *"In the C# output below, why is `Vout(cathode) = 106.4 V` HIGHER than `Vin(grid) = 100.0 V`?!"* Watch how automatic self-balancing works in slow motion:

```text
Freeze-Frame 1 — INPUT AT +100.0 V (Grid G = +100.0 V):
  1. Plate is bolted solidly to +250.0 V (never swings -> ZERO Miller effect!).
  2. Current flows through RK (18 kΩ) to ground, lifting Cathode K up to +106.4 V.
  3. Check the tube's own grid-to-cathode voltage:
     Vgk = Vg - Vk = 100.0 V - 106.4 V = -6.4 V!
     Aha!! Even though both pins are over +100 V, G is STILL 6.4 V MORE NEGATIVE
     than K, so the tube sits comfortably in clean Class A with Ig = 0!
  4. Check current through RK: Ik = 106.4 V ÷ 18,000 Ω = 5.91 mA.
  5. Plate-to-cathode voltage: Vpk = 250.0 V - 106.4 V = 143.6 V.

Freeze-Frame 2 — INPUT RISES +40.0 V TO +140.0 V (Grid G = +140.0 V):
  1. Pushing G up opens the tube wider, sending more current down into RK.
  2. Extra current through RK lifts Cathode K right up alongside G to +143.7 V!
  3. Check new Vgk = 140.0 V - 143.7 V = -3.7 V (still negative, still zero grid current!).
  4. Check new Ik = 143.7 V ÷ 18,000 Ω = 7.98 mA.
  5. Check new Vpk = 250.0 V - 143.7 V = 106.3 V.

TOTAL SCORE:
  Input rise  = 140.0 V - 100.0 V = +40.0 V
  Output rise = 143.7 V - 106.4 V = +37.3 V  -->  Gain = +37.3 ÷ 40.0 = +0.93x (right-side-up!)
  Why does it resist heavy loads? Because if a load tries to pull K down, Vgk
  instantly becomes LESS negative, opening the tube wider to shove K right back up!
  Result: tiny ~300 Ω output impedance (125x stiffer than the ECC83 Gain Stage!).
```

---

### What If I Change a Part? (4 Concrete Everyday Triode Scenarios & What You Actually Hear)

1. **Scenario 1 — The Classic HiFi & Guitar Combo (`ECC83` Gain Stage → `12BH7A` Cathode Follower):**
   - **What happens:** The `ECC83` boosts a quiet signal `~59×`, and the `12BH7A` Cathode Follower catches that signal with almost zero loading (`~3 pF`) and drives the outside world at a rock-solid `~300 Ω`.
   - **What you hear:** **Full volume, sparkling highs, tight punchy lows**, and creamy even-harmonic warmth!
2. **Scenario 2 — Beginner Mistake: Driving a Tone Stack or Long Cable Straight From an `ECC83` Plate (No Cathode Follower!):**
   - **What happens:** The `ECC83` plate has a high `38 kΩ` output impedance. Connect a `500 pF` long guitar cable directly to it, and you accidentally build a low-pass filter at `f_c = 1 / (2π × 38 kΩ × 500 pF) = 8.4 kHz` — AND heavy loads drop the gain dramatically!
   - **What you hear:** **Dull, dark, muffled, thin volume** — like someone threw a wool blanket over your speakers!
   - **Simple 1-step fix:** Drop a **Cathode Follower** (`12BH7A` or `ECC82`) right after the gain stage; its `300 Ω` output pushes that same `500 pF` cable flat past `1,000 kHz`!
3. **Scenario 3 — Swapping an `ECC83` (`μ = 100.5`) Out for an `ECC82` (`μ = 17.4`) in the Same Socket:**
   - **What happens:** Because `ECC83` and `ECC82` share the same 9-pin glass base, guitarists actually swap them in real amps! Dropping `μ` from `100.5` down to `17.4` slashes stage voltage gain from `~59×` down to `~12×`.
   - **What you hear:** An amp that used to roar with blues overdrive suddenly turns **much quieter, cleaner, stiffer, and super smooth** — awesome for jazz or acoustic guitars, disappointing if you wanted rock crunch!
   - **Simple 1-step fix:** Keep `ECC83` for high-gain rock distortion, or try `ECC81` (`μ = 61`) as a middle ground!
4. **Scenario 4 — Making the Input Grid-Stopper Resistor Way Too Big (`470 kΩ` instead of `68 kΩ`):**
   - **What happens:** Remember `ECC83`'s `~100 pF` Miller capacitance! With `68 kΩ`, cutoff is `23.4 kHz` (above human hearing — crystal clear). Swap to `470 kΩ` and cutoff plunges to `1 / (2π × 470 kΩ × 100 pF) =` **`3.4 kHz`**!
   - **What you hear:** Every cymbal shimmer, acoustic pick attack, and vocal "s" sound vanishes — **muddy, AM-radio dullness**!
   - **Simple 1-step fix:** Use `10 kΩ–68 kΩ` on an `ECC83` grid stopper so radio stations get blocked without slicing off your music's treble!

---

## 4. Guided Exercises in the Animated Triode Lab

Open [triode-junior-animation.html](../../interactive/triode-junior-animation.html)
and work through the five guided stories. Each story loads a complete setup and
shows a checkpoint task; the checkpoint turns green when your controls match
the idea described. You can also jump to a story by adding
`?story=gain`, `?story=cutoff`, `?story=overdrive`, `?story=follower`, or
`?story=power300b` to the lab URL.

| Story | What it sets up | What to watch | Checkpoint proves |
| --- | --- | --- | --- |
| **1. Class A Gain (`gain`)** | `ECC83`, Gain Stage, `B+ = 250 V`, `Rp = 100 kΩ`, `Vg = −1.5 V`, `±0.5 V` wave | Electron stream pulses smoothly; `Ig = 0`; plate swings `~59 Vpp` upside-down | A small grid voltage controls a big current without loading the source |
| **2. Cutoff (`cutoff`)** | `ECC83`, Curve Tracer, `Vg = −4 V` | Electrons bounce back below the grid; only `~6.5 µA` reaches the plate | Negative grid voltage can pinch the electron stream almost shut |
| **3. Positive Grid (`overdrive`)** | `ECC83`, Curve Tracer, `Vg = +1 V` | Grid turns positive, captures electrons, and `Ig` rises to `~500 µA` | A positive grid acts like a small diode and clips loud signals |
| **4. Cathode Follower (`follower`)** | `12BH7A`, Follower mode, `Vin = 100 V`, `Rk = 18 kΩ` | Cathode tracks the grid right-side-up (`+0.93×`); Miller input capacitance collapses | Taking output from `K` gives low output impedance and almost no Miller load |
| **5. Power Triode (`power300b`)** | `300B`, Gain Stage, `B+ = 360 V`, `Vg = −55 V`, `Rp = 3 kΩ` | Much higher current capability (`~37 mA` in this loaded demo; `~59 mA` at its `300 V / −61 V` datasheet point), low `μ ≈ 4`, low `rp ≈ 700 Ω` | A power triode trades voltage gain for current-driving muscle — still through an output transformer |

Try these follow-up experiments:

1. In **Story 1**, drag **Grid Bias Vg** from `−1.5 V` toward `−4 V` and watch
   the plate current fall while plate voltage rises toward `B+`. That is the
   load line moving toward cutoff.
2. In **Story 4**, switch the tube from `12BH7A` to `ECC83` in Follower mode
   and compare the `rp`, `μ`, and Miller capacitance readouts. The follower
   keeps the output right-side-up, but the current-drive ability changes.
3. In **Story 5**, switch from `300B` back to `ECC83` and compare `rp` and `Ip`.
   Power triodes are not "better" — they are optimized for a completely
   different job.

---

## 5. Meet All 7 Built-In Triodes (`ECC83` → `300B`)

All seven triodes in [`standard-analog.lib`](../../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib)
reveal the fundamental triode trade-off: **high voltage gain (`μ`) and low
internal resistance (`rp`) are opposites!**

![Two-panel comparison across all seven built-in triodes: local amplification factor μ with rp and Ip on the left, and bare CGP versus effective Miller input capacitance on the right.](../../figures/triode-seven-tubes-plot.svg)

| Tube (equivalents) | Typical bias (`Va / Vg`) | `Ip` | Local `μ` | `rp` | `CGP` | Famous real-world job |
| --- | --- | ---: | ---: | ---: | ---: | --- |
| `ECC83` (`12AX7`) | `250 V / −2.0 V` | `1.2 mA` | `100.5` | `61.3 kΩ` | `1.6 pF` | Maximum-gain guitar & HiFi preamp |
| `ECC81` (`12AT7`) | `250 V / −2.0 V` | `10.2 mA` | `61.0` | `11.1 kΩ` | `1.5 pF` | Reverb driver & phase splitter |
| `ECC88` (`6DJ8`) | `90 V / −1.3 V` | `14.9 mA` | `33.6` | `2.67 kΩ` | `1.4 pF` | Low-noise frame-grid preamp (`gm = 12.6 mS`) |
| `6SN7GT` | `250 V / −8.0 V` | `9.0 mA` | `20.4` | `7.69 kΩ` | `4.0 pF` | Ultra-clean octal HiFi preamp & driver |
| `ECC82` (`12AU7`) | `250 V / −8.5 V` | `10.5 mA` | `17.4` | `7.71 kΩ` | `1.5 pF` | Low-gain buffer & phase inverter |
| `12BH7A` | `250 V / −10.5 V` | `11.7 mA` | `17.3` | `5.38 kΩ` | `2.6 pF` | Beefy driver & cathode follower |
| `300B` | `300 V / −61 V` | `59.3 mA` | `3.9` | `709 Ω` | `15.0 pF` | Legendary directly-heated audiophile power triode |

---

## 6. How `KOREN_TRIODE` Computes It in 4 Lines

All seven triodes share `KOREN_TRIODE` (`P, G, K`). In plain C#, the entire
plate-current formula is just 4 steps (see the
[Beginner's Koren Visual Guide](koren-tube-model-guide.md) and
[Koren Knob Playground](../../interactive/koren-junior-playground.html) for the
full parameter breakdown):

```csharp
double x  = kp * (1.0 / mu + (vgk + vct) / Math.Sqrt(kvb + vpk * vpk));   // 1. ON/OFF score
double sp = Math.Log(1.0 + Math.Exp(Math.Min(30.0, x))) + Math.Max(x - 30.0, 0.0); // 2. Smooth ReLU
double e1 = Math.Max(vpk, 0.0) * sp / kp;                                 // 3. Effective volts
double ip = (2.0 / kg1) * Math.Pow(e1, ex);                               // 4. Plate current (A)
double ig = vgk > 0.0 ? ig1 * Math.Pow(vgk, 1.5) : 0.0;                   // + Grid diode when Vgk > 0
```

---

## 7. Try It Yourself in C# or SPICE (30-Second Quickstarts)

### C# Quickstart: Compare a Gain Stage vs. a Cathode Follower!

Drop this into `Program.cs` (with `SpiceSharpParser.CustomComponents`
installed) to run both classic triode circuits side by side:

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

// 1) ECC83 Gain Stage: tiny -2.0 V -> -1.0 V input gives giant inverted swing!
foreach (double vg in new[] { -2.0, -1.0 })
{
    var c = new Circuit(
        new VoltageSource("VB", "b", "0", 250.0),
        new Resistor("RP", "b", "p", 100_000.0),
        new VoltageSource("VG", "g", "0", vg));
    analog.AddEcc83(c, "X1", "p", "g", "0");
    Console.WriteLine($"Gain Stage (ECC83):  Vin = {vg,5:F1} V  ->  Vout(plate) = {ReadNodeV(c, "p"),6:F1} V");
}

// 2) 12BH7A Cathode Follower: output on Cathode K tracks Vin right-side-up!
foreach (double vin in new[] { 100.0, 140.0 })
{
    var c = new Circuit(
        new VoltageSource("VB", "b", "0", 250.0),
        new VoltageSource("VIN", "g", "0", vin),
        new Resistor("RK", "k", "0", 18_000.0));
    analog.Add12Bh7A(c, "X1", "b", "g", "k");
    Console.WriteLine($"Follower (12BH7A):   Vin = {vin,5:F1} V  ->  Vout(cath.) = {ReadNodeV(c, "k"),6:F1} V");
}

static double ReadNodeV(Circuit c, string node)
{
    var op = new OP("op");
    var v = new RealVoltageExport(op, node);
    double val = 0;
    foreach (int _ in op.Run(c)) val = v.Value;
    return val;
}
```

**Expected output:**
```text
Gain Stage (ECC83):  Vin =  -2.0 V  ->  Vout(plate) =  200.3 V
Gain Stage (ECC83):  Vin =  -1.0 V  ->  Vout(plate) =  141.5 V   (inverted -58.8x!)
Follower (12BH7A):   Vin = 100.0 V  ->  Vout(cath.) =  106.4 V
Follower (12BH7A):   Vin = 140.0 V  ->  Vout(cath.) =  143.7 V   (follows +0.93x!)
```

### Quick SPICE Netlist: Sweep `ECC83` from Cutoff (`−4 V`) to Overdrive (`+1 V`)

```spice
ECC83 three-state sweep (cutoff -> Class A -> positive grid)
.INCLUDE "standard-analog.lib"
VP p 0 250
VG g 0 -2
X1 p g 0 ECC83
.DC VG -4 1 0.5
.SAVE I(VP) I(VG)
.END
```

Watch `-I(VG)` stay exactly `0` from `−4 V` to `0 V`, then wake up smoothly to
`500 µA` at `+1 V`!

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

Never read a SPICE netlist before? Here is every single line of the netlist
above translated into everyday English:

- `ECC83 three-state sweep (cutoff -> Class A -> positive grid)` — Line 1 is
  always just a friendly title note for humans.
- `.INCLUDE "standard-analog.lib"` — Loads `SpiceSharpParser`'s built-in tube
  models so SPICE knows what `ECC83` means.
- `VP p 0 250` — Connects a **`V`**oltage source named `VP` with `+` on node
  `p` (plate) and `−` on node `0` (ground), fixed at **`+250 V`**.
- `VG g 0 -2` — Connects our control-grid **`V`**oltage source `VG` between
  node `g` (grid) and `0` (ground), starting at a default of **`−2 V`** (the
  `.DC` line below will automatically sweep this knob!).
- `X1 p g 0 ECC83` — Places an `ECC83` subcircuit (`X` = subcircuit) using
  exact **`P, G, K`** pin order: Plate → `p`, Grid → `g`, Cathode → `0`
  (ground).
- `.DC VG -4 1 0.5` — Tells SPICE: *"Turn knob `VG` slowly from **`−4 V`** up
  to **`+1 V`** in **`0.5 V`** steps (`−4.0, −3.5, −3.0, …, 0.0, +0.5, +1.0 V`
  — 11 steps total!) and solve the circuit at every step!"*
- `.SAVE I(VP) I(VG)` — Records both plate current (`I(VP)`) and grid current
  (`I(VG)`) at each of those 11 steps. Remember SPICE's sign quirk: current
  leaving a source's `+` pin shows up negative, so `Ip = -I(VP)` and
  `Ig = -I(VG)`.
- `.END` — Marks the end of the circuit file.

</details>

---

## 8. Wait, I'm Still Confused! (Honest Beginner Triode Q&A)

- **What is a "dual triode" (`ECC83`, `ECC82`, `ECC81`, `6SN7GT`, `12BH7A`, `ECC88`)?**
  Manufacturers often packed **two independent triodes** inside one glass bulb
  to save space and socket cost (like putting two bedrooms inside one house!).
  Each subcircuit in `SpiceSharpParser` models **one triode section** — just
  place two instances (`XA` and `XB`) in your circuit to use both halves!
- **Wait — why does `300B` need a huge `−61 V` on its grid while `ECC83` only needs `−2 V`?**
  Look at `μ` (grid leverage)! `ECC83` has `μ ≈ 100`, so `250 V ÷ 100 = 2.5 V`
  of negative grid voltage already cancels the plate's pull (`−2 V` sits right
  in the sweet spot!). `300B` has tiny `μ ≈ 3.9`, so at `300 V` plate voltage
  you need `300 ÷ 3.9 ≈ 77 V` to shut it off — meaning `−61 V` puts `300B`
  right in its comfortable `59.3 mA` Class A sweet spot!
- **Why does `ECC83` say `12AX7` in parentheses — are they different tubes?**
  Nope — exact same tube! Europe used the Mullard-Philips naming code
  (`ECC83`, `ECC82`, `ECC81`, `ECC88`), while the USA used RETMA codes
  (`12AX7`, `12AU7`, `12AT7`, `6DJ8`). Just two nicknames for the same glass
  bulb!
- **Why does a Gain Stage flip my music upside-down — can my ears hear an upside-down wave?**
  No! A single speaker pushing forward-then-backward sounds identical to
  backward-then-forward (unless you flip *one* stereo speaker and not the
  other!). And if you chain **two** inverting gain stages in a row, two flips
  cancel out and put the wave right-side-up again!
- **Why does the datasheet say `μ = 100.5` when the stage only gives `~59×`?**
  Because `μ` is the tube's *open-circuit* voltage leverage, while a real
  common-cathode stage uses a plate resistor `Rp` in series with the tube's own
  `rp`. The stage gain is roughly `−μ × Rp / (rp + Rp)`: for `ECC83` with
  `Rp = 100 kΩ` and `rp = 61.3 kΩ`, that is about `−62×` small-signal, and the
  nonlinear large-signal sweep gives `~−59×`. See **Worked Example 3** above.
- **What does `Z_out = 38 kΩ` vs. `300 Ω` actually mean?**
  It tells you how much the output voltage sags when the next stage draws
  current. A `38 kΩ` gain stage feeding a `10 kΩ` load keeps only about `21%` of
  its voltage, while a `300 Ω` cathode follower keeps about `97%`. That is why
  buffers exist — see **Worked Example 4** above.
- **How do I read a triode plate-curve graph?**
  Horizontal axis = plate voltage `Vp`; vertical axis = plate current `Ip`.
  Each grey curve is one fixed grid voltage `Vg`. More negative `Vg` shifts the
  curve down (less current); a steeper curve means lower `rp`; wider vertical
  spacing between curves means higher `gm`. A straight load line shows which
  point on those curves your resistor or transformer actually selects.
- **Why does a triode need a plate resistor or output transformer?**
  The tube controls *current*, not a ready-made output voltage. Passing that
  current through a resistor or transformer converts `ΔI` into `ΔV = ΔI × R`.
  Without a load, the plate current barely changes the plate voltage.
- **Why do triodes sound "warm"?**
  Because triode curves gently spread wider at high current and squeeze closer
  near cutoff, producing mild even-order **2nd harmonic (`H2`, one octave up)**
  with almost zero harsh odd harmonics (`H3`).
- **When should I switch from a triode to a pentode?**
  When you need big speaker power (`10–100 W`) from a smaller grid swing or
  tiny Miller capacitance at high frequencies — see
  [How Pentodes Work](pentode-junior-guide.md) and the
  [300B Single-Ended Triode HiFi Cookbook](../../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md)!

---

## 9. 30-Second Sanity Check (Predict Before Peeking!)

Try predicting these 6 triode puzzles before clicking the answers!

1. **Puzzle 1 (Golden Triangle Math):** A mystery triode has transconductance `gm = 2.0 mS` and plate resistance `rp = 10 kΩ`. What is its amplification factor `μ`?
   <details><summary>Click to peek at the answer</summary>
   Use `μ = gm × rp`: `2.0 mS × 10 kΩ =` **`20`**! (Notice the handy unit magic: `mS` is `10⁻³` and `kΩ` is `10⁺³`, so they cancel right out and you just multiply the plain numbers `2.0 × 10 = 20` — almost identical to a `6SN7GT`!)
   </details>

2. **Puzzle 2 (Spotting Grid Current):** In the SPICE sweep above (`VG` from `−4 V` to `+1 V`), at `VG = −0.5 V`, is grid current `Ig` equal to `0` or nonzero?
   <details><summary>Click to peek at the answer</summary>
   **Exactly `0`!** Because `Vgk = −0.5 V` is still negative, electrons are repelled away from the grid wires. Grid current (`BGRID`) ONLY turns on once `Vgk > 0 V`!
   </details>

3. **Puzzle 3 (Gain Stage vs. Cathode Follower):** You just built a clean tube preamp, but plugging in a long 25-foot cable makes all the treble disappear. Which triode circuit should you add at the output — another `ECC83` Gain Stage or a `12BH7A` Cathode Follower?
   <details><summary>Click to peek at the answer</summary>
   A **`12BH7A` Cathode Follower**! Its tiny `~300 Ω` output impedance drives long cables effortlessly without losing treble, whereas another `ECC83` Gain Stage still has a high `~38 kΩ` output impedance!
   </details>

4. **Puzzle 4 (Miller Effect Multiplier):** Suppose a triode has `CGP = 1.5 pF` and runs in an inverting Gain Stage with voltage gain `−19×`. Roughly how big does `CGP` *look* at the input?
   <details><summary>Click to peek at the answer</summary>
   Multiply by `(1 + |Av|)`: `1.5 pF × (1 + 19) = 1.5 × 20 =` **`30 pF`**! (Much smaller than `ECC83`'s `~97 pF` because the gain is `19×` instead of `59×`!)
   </details>

5. **Puzzle 5 (Stage Gain from μ and rp):** A triode has `μ = 20`, `rp = 10 kΩ`, and drives a `10 kΩ` plate resistor. Ignoring nonlinear curvature, what are the approximate voltage gain and output impedance?
   <details><summary>Click to peek at the answer</summary>
   `Av ≈ −μ × Rp / (rp + Rp) = −20 × 10 / (10 + 10) =` **`−10×`**; output impedance `rp || Rp = 10 kΩ || 10 kΩ =` **`5 kΩ`**. The plate resistor eats about half of the tube's theoretical leverage!
   </details>

6. **Puzzle 6 (Who Survives a 10 kΩ Load?):** You have an `ECC83` gain stage with `Z_out ≈ 38 kΩ` and a `12BH7A` cathode follower with `Z_out ≈ 300 Ω`. Which one keeps more voltage when feeding a `10 kΩ` load, and roughly what fraction survives?
   <details><summary>Click to peek at the answer</summary>
   **The `12BH7A` cathode follower!** The gain stage keeps about `10 / (38 + 10) ≈ 21%`; the follower keeps about `10 / (10 + 0.3) ≈ 97%`. That is why a follower is used as a buffer between a high-impedance gain stage and a heavy load.
   </details>
