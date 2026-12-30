# Lab 7 Guide: Phase Splitters (Inverters) — Cathodyne vs. Long-Tailed Pair

[Open Interactive Lab 7](../../interactive/tube-phase-splitter-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 6 Guide](tube-nfb-damping-junior-guide.md) · [Lab 8 Guide →](tube-power-supply-sag-junior-guide.md)

**In [Lab 2](tube-push-pull-junior-guide.md), you saw that a Push-Pull output
stage needs TWO opposite mirror-image inputs: when Tube A's grid swings UP
(`+20 V`), Tube B's grid MUST swing DOWN (`−20 V`) at the exact same instant.**

Your guitar or DAC only sends **ONE** signal wire! The circuit sitting right in
front of the power tubes that splits one signal into two opposite mirror images
is the **Phase Splitter** (also called a **Phase Inverter**). Almost every tube
amp ever built uses one of two classics: the **Cathodyne** or the **Long-Tailed
Pair (LTP)**.

> **Play while you read!** Open the offline
> [Lab 7 Interactive Animation](../../interactive/tube-phase-splitter-lab.html) to
> watch the Cathodyne and Long-Tailed Pair split waves live, check their
> gray `Out A + Out B` sum-error line, and tune `R_tail` and `Rp2` to `0.0%`
> imbalance!

---

## If You're Still Confused, Start With These Six Sentences

1. **A push-pull output needs two drive signals of equal size, opposite phase
   (`180°` apart).** One phase splitter takes a single preamp signal and makes
   both.
2. **The Cathodyne split-load splitter uses one triode and equal plate and
   cathode resistors.** The signal appears inverted at the plate and
   non-inverted at the cathode; both outputs are nearly equal in size.
3. **The Long-Tailed Pair (`LTP`) uses two triodes sharing a cathode tail
   resistor.** The input drives one grid while the other grid is held at AC
   ground; the shared cathode couples the signal so the two plates produce
   opposite outputs.
4. **The tail resistor is the LTP's secret.** A high tail impedance forces the
   total cathode current to stay nearly constant, making the two plate currents
   move equal and opposite; that gives good balance but needs a large voltage
   drop or a negative supply.
5. **Balance depends on matching.** Equal plate resistors and matched tube
   sections keep the two outputs equal; mismatches leave residual even
   harmonics and DC flux in the output transformer.
6. **Choose by job:** Cathodyne is simple and exact for a single triode but has
   no voltage gain and unequal output impedances; LTP gives gain and flexible
   drive but needs two triode sections and careful tail design.

### What This Lab Is NOT

- **Not a digital logic inverter.** It is an analog phase splitter; its job is
  equal-amplitude anti-phase audio, not flipping a 0/1 state.
- **Not "two separate input signals."** Both outputs must come from the same
  input waveform so the push-pull stage sees a coherent differential signal.
- **Not perfectly balanced at every frequency.** Tube mismatch, finite tail
  impedance, and stray capacitance unbalance the outputs at high frequency.
- **Not always a gain stage.** A Cathodyne has roughly unity voltage gain; it
  splits phase and buffers, while an LTP can provide gain.
- **Not interchangeable without rechecking the output stage.** Cathodyne output
  impedances are unequal; an LTP has its own bias and drive requirements.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

In [Lab 2](tube-push-pull-junior-guide.md), we saw that a loud, clean Push-Pull output stage uses **two twin power tubes** pushing and pulling from opposite ends of a two-man saw:
* Whenever Tube A gets told **"PUSH UP `+20 V`!"**...
* Tube B MUST get told **"PULL DOWN `−20 V`!"** at the exact same millisecond!

Here is the everyday problem: **your electric guitar cable or streaming DAC only has ONE music wire!** If you split that one wire with a simple Y-adapter into both power tubes, both tubes push UP at the same time — their magnetic fields fight each other head-on inside the center-tapped transformer, and **ZERO sound comes out of the speaker!**

You need a clever traffic cop sitting right in front of the power tubes whose ONLY job is turning **1 single music wire into 2 exact mirror-image copies** (`+` and `−`). That traffic cop is the **Phase Splitter** (also called a **Phase Inverter**).

Every tube amp in history solves this using one of two kitchen-table designs:

1. **Design #1: The Cathodyne (One-Tube Pipe — Automatically `0.0%` Balanced!):**
   Picture water flowing through **one single vertical glass pipe** with an identical narrow nozzle bolted at the **top** (`RP = 56 kΩ`) and an identical narrow nozzle bolted at the **bottom** (`RK = 56 kΩ`).
   * Every single drop of water that leaves the bottom nozzle MUST have entered through the top nozzle!
   * So when the tube opens wider, pressure at the **bottom** jumps UP by `+9.71 V` at the exact instant pressure at the **top** drops DOWN by `−9.71 V`!
   * **The catch:** It is a pure splitter with **zero boost** (`0.97×` gain — slightly *smaller* than `1×`!). Great for easy-to-drive `EL84`/`6V6` tubes, too quiet to drive hungry `EL34`/`KT88` beasts on its own!
2. **Design #2: The Long-Tailed Pair (Two-Tube Seesaw — Huge `~29×` Boost!):**
   Picture **two identical friends standing on a shared bathroom scale** (`R_tail`!) under a ceiling that limits their combined weight (`I1 + I2 ≈ steady`).
   * Your music nudges **Friend 1** to push harder (`+0.30 mA` extra!).
   * Pushing harder lifts the shared platform (`Cathode`) upward, which gently pushes **Friend 2** into easing off by almost the exact same amount (`−0.27 mA`)!
   * Because both tubes are full-strength amplifiers, **BOTH outputs explode with massive `~29×` gain** in opposite directions — AND Friend 2's unused Grid pin is the PERFECT built-in doorway to plug in your Global Negative Feedback wire from [Lab 6](tube-nfb-damping-junior-guide.md)!
   * **The quirky twist:** Because lifting the shared platform steals a tiny bit of current (`~0.03 mA`), Friend 2 ends up about `~9%` quieter than Friend 1 — unless you either give Friend 2 a slightly larger plate resistor (`100 kΩ` vs. `82 kΩ` on every classic Fender/Marshall!) OR make the tail resistor huge!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every letter, pin, and phase-inverter term in Lab 7 decoded in plain human words:

| Symbol or Term | Plain-English Translation | Everyday Analogy |
| --- | --- | --- |
| **Phase Splitter / Inverter** | A circuit taking 1 input wire and creating 2 opposite mirror-image outputs (`0°` in-phase and `180°` inverted). | A seesaw pivot turning one downward push into one UP and one DOWN. |
| **In-Phase (`0°`, `+`)** | Output wave moves UP at the exact same instant the input wave moves UP. | Two dancers jumping upward at the exact same beat. |
| **Inverted (`180°`, `−`)** | Output wave moves DOWN at the exact same instant the input wave moves UP (flipped upside-down!). | Looking at your reflection upside-down in a pond. |
| **Sum-Error (`Out A + Out B`)** | Adding both AC outputs together to test balance! Perfect mirror (`+29 V + −29 V`) equals **dead flat `0.0 V`**! | Weighing both sides of a balance scale — zero tilt means dead equal! |
| **Cathodyne (Split-Load)** | A 1-triode phase splitter with equal plate (`RP`) and cathode (`RK`) resistors (`56 kΩ / 56 kΩ`) giving exact `±0.97×` mirror waves. | One pipe between two identical nozzles — same flow guarantees equal pressure swings. |
| **Long-Tailed Pair (LTP)** | A 2-triode differential phase splitter sharing one large cathode resistor (`R_tail`) giving huge `±28–29×` gain! | Two teammates sharing one seesaw plank (`R_tail`) who amplify while splitting! |
| **`R_tail` (Tail Resistor)** | The big shared resistor (`15 kΩ – 82 kΩ`) below BOTH cathodes in an LTP. Bigger `R_tail` = better automatic balance! | How tall and stiff the fulcrum under the two-tube seesaw is. |
| **`Rp1`, `Rp2`** | Plate load resistors of Tube 1 and Tube 2 in an LTP (`100 kΩ / 109 kΩ`, or classic Fender/Marshall `82 kΩ / 100 kΩ`). | Individual volume multipliers letting us trim quieter Tube 2 up to match Tube 1! |
| **Imbalance Error (%)** | How much bigger `Out B` is than `Out A` (e.g., `~9%` on an untrimmed `15 kΩ` LTP; `0.0%` once `Rp2` is trimmed!). | One side of a seesaw sticking `9%` higher than the other. |
| **Headroom (`Vpp`)** | The maximum clean peak-to-peak voltage swing a splitter can push before clipping (`~45 Vpp` Cathodyne vs. `>100 Vpp` LTP!). | Ceiling height in a room before a tall jumper bumps their head. |
| **Constant-Current Source (CCS)** | A solid-state transistor/chip replacing `R_tail` so `I1 + I2` stays `99.99%` rock-constant (`~∞ Ω` AC tail!). | Replacing a wooden seesaw pivot with a laser-leveled hydraulic balance. |
| **AC Ground** | Holding Tube 2's Grid still for AC music (using a capacitor to `0 V`) while keeping its DC voltage right where it belongs! | Bolting the other end of a spring to the floor so only the moving end stretches it. |
| **`deg` (`0°` vs. `180°`)** | Phase angle measured in degrees of a full `360°` wave cycle (`180°` = exactly half a wave flipped!). | Facing North (`0°`) vs. turning completely around to face South (`180°`). |

</details>

---

## Visual Summary: How to Read the Phase-Splitter Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Cathodyne vs. LTP schematic](../../figures/tube-lab-phase-splitter-diagram.svg) | Side-by-side `Cathodyne` (single triode, plate + cathode outputs) and `Long-Tailed Pair` (two triodes, shared cathode tail) | Trace the signal: in the Cathodyne, the plate output goes down while the cathode output goes up. In the LTP, the input grid pushes one plate down and the shared cathode pushes the other plate up. |
| [Balance and error plot](../../figures/tube-lab-phase-splitter-plot.svg) | Left: LTP `±29 V` outputs summing to `0 V`. Right: LTP balance error versus tail resistor for equal versus trimmed plate resistors | Left: the two outputs are mirror images; add them sample-by-sample and the sum stays near zero. Right: read balance error vertically and tail resistance horizontally — bigger tail resistance improves balance, and trimmed plate resistors remove the remaining error. |

**How to read the balance plot:** perfect balance means `Vout+ = −Vout−`, so
the differential amplitude is maximum and the common-mode sum is zero. A
larger tail resistor makes the shared cathode current harder to change, which
forces the two tube currents to move equally and oppositely. The "equal plate
resistors" curve shows the residual error from tube mismatch; the "trimmed
plate resistors" curve shows how adjusting one plate load can restore balance.

---

## 1. The Seesaw Analogy (One Input → Two Opposite Outputs)

Imagine pushing down on one end of a seesaw: the other end rises by the exact
same height! A phase splitter does that with voltages:
- **Output A (`+`)** follows the input wave going **UP**.
- **Output B (`−`)** flips upside-down going **DOWN**.
- **The Perfect-Mirror Test:** Add the two AC outputs together (`Out A + Out B`).
  If they are a true `0%`-error mirror image, their sum stays **dead flat at
  `0.0 V`** — which is exactly what makes a Push-Pull stage cancel hum and
  even-order `H2` distortion cleanly!

![Lab 7 plot showing balanced ±29 V Long-Tailed Pair outputs summing to 0 V on the left, and LTP balance error versus tail resistor for equal versus trimmed plate resistors on the right.](../../figures/tube-lab-phase-splitter-plot.svg)

![Lab 7 side-by-side schematics of a single-triode Cathodyne phase splitter and a twin-triode Long-Tailed Pair differential phase inverter.](../../figures/tube-lab-phase-splitter-diagram.svg)

---

## 2. Topology 1: The Cathodyne ("Split-Load" — 1 Tube, `0.0%` Error!)

Put **one** `ECC83` triode in the middle of two **identical** resistors:
- `Rp = 56 kΩ` above the **Plate** (`Out B`, inverted `−`).
- `Rk = 56 kΩ` below the **Cathode** (`Out A`, non-inverted `+`).

Why is the Cathodyne **automatically `0.0%` balanced** with no tuning?
Because **every single electron** that climbs out of the cathode through `Rk`
MUST exit through the plate and flow through `Rp`! Same current `I` through two
equal `56 kΩ` resistors means the voltage changes are **mathematically
guaranteed to be equal and opposite**!

| Cathodyne Pros | Cathodyne Cons |
| --- | --- |
| Uses only **half** of one dual-triode (`1/2 ECC83`). | **No voltage gain!** Gain is `~0.97×` (it's a splitter only, not an amplifier). |
| Automatically **`0.0%` gain balance** across audio frequencies. | Limited voltage headroom (`~45 Vpp`) — ideal for `EL84`/`6V6`, tight for big `KT88`s. |
| Super clean — `100%` local cathode feedback keeps distortion ultra-low! | Plate output impedance (`~56 kΩ`) is much higher than cathode (`~600 Ω`) if driven into clipping. |

---

## 3. Topology 2: The Long-Tailed Pair (LTP — 2 Tubes, Huge `~28×` Gain!)

When you need to drive big `EL34` or `KT88` power tubes (which want `35–60 Vpp`
on each grid!) OR want classic Marshall/Fender rock breakup, you use a **Long-
Tailed Pair** (a differential amplifier using BOTH halves of an `ECC83`):

1. **Tube 1's grid** receives your music input (`Vin`).
2. **Tube 2's grid** is held still at AC ground (through a coupling cap to
   `0 V` — or connected to your Global NFB loop from [Lab 6](tube-nfb-damping-junior-guide.md)!).
3. **Both cathodes are tied together** and share a large **Tail Resistor (`R_tail`,
   `15 kΩ – 82 kΩ`)** down to ground (or a negative rail).

**How the seesaw works:**
When `Vin` pushes Tube 1's grid UP, Tube 1 conducts more current → lifting the
shared cathode node UP → which pushes Tube 2's grid *more negative* relative to
its cathode → making Tube 2 conduct LESS! So Tube 1's plate goes **DOWN (`−`)**
while Tube 2's plate goes **UP (`+`)** — with **massive `~28×` gain on BOTH
outputs**!

### The Famous LTP Secret: Why Equal Plate Resistors Aren't Perfectly Balanced!

Wait — look at the orange curve on the right side of the plot above! With equal
`100 kΩ` / `100 kΩ` plate resistors and a typical `R_tail = 15 kΩ – 22 kΩ`,
**Tube 1 always swings slightly harder than Tube 2 (`~5 – 9%` imbalance)!**
Why? Because Tube 2 only gets driven by the cathode wiggle `Vk`, and `Vk` can
only exist if Tube 1's current is slightly larger than Tube 2's current!

Amp engineers have **two famous tricks** to fix that down to **`0.0%`**:

| Trick | How it works | Where you see it |
| --- | --- | --- |
| **1. Trim `Rp2` larger (`~108–110 kΩ` vs `100 kΩ`, or `100 kΩ` vs `82 kΩ`)** | Give slightly quieter Tube 2 an `8–10%` bigger plate resistor so `I2 × Rp2 = I1 × Rp1` hits **`0.0%`** right at your chosen `R_tail`! | Classic Marshall & Fender (`82 kΩ` / `100 kΩ` plate pair!). |
| **2. Huge `R_tail` (`68–100 kΩ` to a negative rail, or a Constant-Current Source)** | A giant tail forces `I1 + I2 = constant` so `ΔI2 = −ΔI1` automatically (`< 1.5%` error with equal plates!). | Modern ultra-linear HiFi amps (like Mullard / Williamson designs). |

> **Worked Real-World Example — Why Famous Marshall & Fender Schematics Use `82 kΩ` on Plate 1 and `100 kΩ` on Plate 2!**
> Every beginner who opens a classic Fender Twin or Marshall Plexi schematic spots that weird mismatched pair (`82 kΩ` vs. `100 kΩ`) on the Long-Tailed Pair phase inverter and wonders: *"Was that a typo?!"* **Nope — it is genius!** Tube 2 receives slightly less drive through the shared cathode resistor than Tube 1, so giving Tube 2 a **`~20%` larger plate resistor (`100 kΩ` vs. `82 kΩ`)** boosts its output voltage right back up to match Tube 1 — giving both `EL34`/`6L6` power tubes an equal mirror-image swing!

---

## Slow-Motion Freeze-Frame: Follow ONE Musical Note Through BOTH Splitters!

Let's freeze time and trace **exact baby-step numbers** through BOTH classic circuits so you can *see* why the Cathodyne is `0.0%` balanced automatically AND why the Long-Tailed Pair needs trimmed `Rp2` (or a giant tail)!

### Part A — Cathodyne Freeze-Frame (`VB = 250 V`, `RP = 56 kΩ`, `RK = 56 kΩ`, Input `±10.0 V` AC)

**Frame 1 — Total Silence (Idle DC State, `Vg = +60.0 V`):**
```text
  Grid G:       Held at DC resting point                 -->  Vg  =  +60.00 V
  Cathode K:    Self-biases ~1.3 V above Grid!           -->  Vk  =  +61.30 V  (Vgk = −1.30 V!)
  Current I:    Flows through RK (56 kΩ):
                61.30 V ÷ 56,000 Ω  =  1.095 mA          -->  I   =   1.095 mA
  RP Drop:      EXACT same 1.095 mA flows through RP (56 kΩ)!
                0.001095 A × 56,000 Ω  =  61.30 V!
  Plate P:      250.00 V − 61.30 V  =  +188.70 V         -->  Vp  = +188.70 V
```

**Frame 2 — Positive Wave Peak (`Vin` rises `+10.00 V` → `Vg = +70.00 V`):**
```text
  Grid G:       60.00 V + 10.00 V                        -->  Vg  =  +70.00 V
  Out A (K):    Cathode follows UP by 0.971 × (+10.0 V)  -->  ΔVk =   +9.71 V  (Vk = +71.01 V!)
  Extra Current:ΔI = +9.71 V ÷ 56,000 Ω  =  +0.1734 mA   (flows through BOTH RK and RP!)
  Out B (P):    That EXACT same +0.1734 mA steals MORE volts across RP (56 kΩ):
                ΔVp = −(0.0001734 A × 56,000 Ω)          -->  ΔVp =   −9.71 V  (Vp = +178.99 V!)
  Mirror Check: Out A + Out B = (+9.71 V) + (−9.71 V)    -->  SUM =    0.00 V  (0.0% ERROR!!)
```

**Frame 3 — Negative Wave Valley (`Vin` drops `−10.00 V` → `Vg = +50.00 V`):**
```text
  Out A (K):    Cathode drops by −9.71 V (Vk = +51.59 V), current drops by −0.1734 mA!
  Out B (P):    Plate rises by +9.71 V   (Vp = +198.41 V)!
  Mirror Check: Out A + Out B = (−9.71 V) + (+9.71 V)    -->  SUM =    0.00 V  (0.0% ERROR!!)
```

### Part B — Long-Tailed Pair Freeze-Frame (`R_tail = 15 kΩ`, Input `+1.00 V` Peak!)
Now watch WHY an untrimmed LTP with equal `100 kΩ / 100 kΩ` plates ALWAYS has `~9–10%` imbalance — and how bumping `Rp2` to `110 kΩ` erases it to `0.0%` in ONE arithmetic step!

**Frame 2 — Positive Peak (`Tube 1 Grid` = `+1.00 V` AC; `Tube 2 Grid` = `0.00 V` AC ground):**
```text
  Shared Cathode (Vk):  Tube 1 pulls extra current, lifting shared Vk UP by --> +0.47 V!

  What Tube 1 feels:    ΔVgk1 = +1.00 V − 0.47 V  =  +0.53 V  -->  ΔI1 = +0.305 mA (UP!)
  What Tube 2 feels:    ΔVgk2 =  0.00 V − 0.47 V  =  −0.47 V  -->  ΔI2 = −0.274 mA (DOWN!)

  WAIT — CHECK THE DIFFERENCE FLOWING INTO R_tail (15 kΩ)!
    Net tail current:   +0.305 mA + (−0.274 mA) = +0.031 mA!
    Check Ohm's Law:    0.000031 A × 15,000 Ω   = +0.465 V ≈ +0.47 V!!  (THAT'S why ΔI1 MUST beat ΔI2!)

  --- CHECK OUTPUTS WITH EQUAL 100 kΩ / 100 kΩ PLATES ---
    Out B (Tube 1 Plate):  −(0.305 mA × 100 kΩ)  =  −30.5 V
    Out A (Tube 2 Plate):  +(0.274 mA × 100 kΩ)  =  +27.4 V
    Mirror Sum Error:      (+27.4 V) + (−30.5 V) =   −3.1 V   (~10% IMBALANCE!)

  --- NOW TRIM Rp2 UP BY ~10% TO 111 kΩ (OR CLASSIC 82k / 100k!) ---
    Out B (Tube 1, 100 kΩ): −(0.305 mA × 100 kΩ) =  −30.5 V
    Out A (Tube 2, 111 kΩ): +(0.274 mA × 111 kΩ) =  +30.5 V
    Mirror Sum Error:       (+30.5 V) + (−30.5 V)=    0.0 V   (0.0% DEAD-FLAT BALANCE!!)
```

*(And at the **Negative Valley**, `Vin = −1.00 V`, every single sign flips cleanly: `Vk = −0.47 V`, `Out B = +30.5 V`, `Out A = −30.5 V`, Sum = `0.0 V`!)*

Look how that 6-line subtraction finally solved the `82 kΩ / 100 kΩ` mystery that puzzles amp builders for years!

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually Hear)

1. **Scenario 1 — The Balanced Sweet Spot (Trimmed LTP `Rp1 = 100 kΩ`, `Rp2 = 109 kΩ`, `R_tail = 15–22 kΩ`):**
   * **What happens:** Both `EL34`/`6L6` power tubes receive exact mirror-image `±29 V` drives (`0.0%` error!).
   * **What you actually hear:** Maximum clean headroom, crystal-clear push-pull `H2` cancellation, silent idle (hum cancels!), and authoritative punchy rock crunch when cranked!
2. **Scenario 2 — Beginner Mistake: Building an LTP With a Tiny Tail Resistor (`R_tail = 1.5 kΩ` Like Lab 1!):**
   * **What goes wrong:** With `R_tail = 1.5 kΩ`, Tube 1 barely lifts `Vk` at all — so Tube 2 receives only a tiny whisper of drive while Tube 1 roars! Imbalance explodes past **`50–70%`**!
   * **What you actually hear:** One power tube does almost ALL the work while its twin loafs — cutting amp wattage nearly in half, ruining push-pull `H2`/hum cancellation, and sounding thin and weirdly lopsided!
   * **1-Step Fix:** Always use a **real "long tail" (`R_tail = 15 kΩ – 82 kΩ`)** — typically a tiny `470 Ω – 1 kΩ` self-bias resistor stacked on top of a big `15 kΩ – 47 kΩ` tail resistor!
3. **Scenario 3 — Beginner Mistake: Putting a Cathodyne (`0.97×` Gain) Directly Ahead of Hungry `EL34`/`KT88` Power Tubes:**
   * **What goes wrong:** An `EL34` needs `±22 V` (`44 Vpp`) on each grid to reach full power, and a `KT88` wants `±35 V` (`70 Vpp`)! A Cathodyne adds ZERO gain (`0.97×`) and clips around `~45 Vpp` — and when a Cathodyne clips, its high-impedance plate (`56 kΩ`) distorts wildly differently from its low-impedance cathode (`600 Ω`), causing ugly harsh **asymmetrical clipping**!
   * **What you actually hear:** The amp never gets as loud as expected and turns raspy and fizzy right when you push it hard!
   * **1-Step Fix:** Use a Cathodyne for easy-to-drive `EL84`/`6V6` HiFi amps (driven by a strong preamp stage), OR switch to a **Long-Tailed Pair** (`~29×` gain, huge `>100 Vpp` swing!) for `EL34`/`6L6`/`KT88` power stages!
4. **Scenario 4 — Classic Bench Mistake: Forgetting the AC Ground Capacitor on Tube 2's Grid in an LTP!**
   * **What goes wrong:** If Tube 2's Grid is left floating (or not anchored to AC ground through a `100 nF` cap or low-impedance NFB wire), Tube 2's Grid floats up and down WITH the cathode — so Tube 2 shuts off as a phase inverter!
   * **What you actually hear:** Weak, tinny, half-power sound with massive `H2` hum and distortion!
   * **1-Step Fix:** Always tie Tube 2's Grid firmly to AC ground through a `47 nF – 100 nF` capacitor (or directly to your `330 Ω` Global NFB return resistor from Lab 6!).

---

## 4. Guided Exercises in Interactive Lab 7

Open [tube-phase-splitter-lab.html](../../interactive/tube-phase-splitter-lab.html)
and compare all four circuits:

1. **Cathodyne (`Circuit 1`):** Notice **`Balance Error = 0.0%`** and the gray
   dashed sum line is glued flat to `0 V`! Try moving the input slider — gain
   stays `±0.97×`.
2. **Raw Long-Tailed Pair (`Circuit 2`):** Click **Circuit 2** (`R_tail = 15 kΩ`,
   equal `100k / 100k` plates). Gain rockets up from `0.97×` to **`~29×`** —
   but look at the gray dashed sum line wobbling up and down (`~9%` imbalance!).
3. **Balanced Marshall/Fender LTP (`Circuit 3`):** Click **Circuit 3** (bumps
   `Rp2` from `100 kΩ` → `108–110 kΩ`). Watch the gray sum wave collapse flat to
   `0 V` (`0.0%` error!) while keeping all `~29×` gain!
4. **Huge HiFi Tail (`Circuit 4`):** Return `Rp2` to `100 kΩ` and drag **`R_tail`**
   up to `82 kΩ`. Watch the two outputs balance themselves automatically!

---

## 5. Run It Yourself in C# (`Program.cs`): Verify a Balanced Cathodyne in 15 Lines!

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
var c = new Circuit(
    new VoltageSource("VB", "b", "0", 250.0),
    new Resistor("RP", "b", "p", 56_000.0),      // Equal 56k plate load
    new Resistor("RK", "k", "0", 56_000.0),      // Equal 56k cathode load
    new VoltageSource("VIN", "g", "0", 60.0).SetParameter("acmag", 1.0));
analog.AddEcc83(c, "X1", "p", "g", "k");

var ac = new AC("ac", new LinearSweep(1000.0, 1000.0, 1));
var vp = new ComplexVoltageExport(ac, "p");
var vk = new ComplexVoltageExport(ac, "k");
foreach (int _ in ac.Run(c))
{
    Console.WriteLine($"Out A (Cathode +): {vk.Value.Magnitude:F3}x  phase {vk.Value.Phase * 180 / Math.PI:F1} deg");
    Console.WriteLine($"Out B (Plate   -): {vp.Value.Magnitude:F3}x  phase {vp.Value.Phase * 180 / Math.PI:F1} deg");
}
```

**Expected output:**
```text
Out A (Cathode +): 0.971x  phase 0.0 deg
Out B (Plate   -): 0.971x  phase 180.0 deg
```

*(Notice how identical `0.971×` magnitudes at exact `0°` and `180°` come straight
out of SpiceSharpParser's real Koren `ECC83` model! For a complete SPICE LTP
inside a full HiFi amp, inspect
[tube-push-pull-hifi-amplifier.cir](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/tube-push-pull-hifi-amplifier.cir).)*

<details>
<summary><strong>Line-by-Line Plain-English C# &amp; SPICE Topology Decoder (click to expand)</strong></summary>

First, here is every single line of our Cathodyne C# simulation translated into plain English:

```text
  var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
    -> Loads our built-in tube catalog (including the real Koren ECC83 triode).

  new VoltageSource("VB", "b", "0", 250.0)
    -> Connects +250 V B+ power supply from wire "b" down to Ground "0".

  new Resistor("RP", "b", "p", 56_000.0)
    -> Top 56 kΩ load resistor between B+ ("b") and Plate ("p" = inverted Out B!).

  new Resistor("RK", "k", "0", 56_000.0)
    -> Identical bottom 56 kΩ load resistor between Cathode ("k" = in-phase Out A!) and Ground ("0").

  new VoltageSource("VIN", "g", "0", 60.0).SetParameter("acmag", 1.0)
    -> Sets Grid "g" at +60 V DC (centered comfortably in the 250 V supply so Plate rests at ~189 V
       and Cathode rests at ~61 V!) AND injects a 1 V AC test signal!

  analog.AddEcc83(c, "X1", "p", "g", "k");
    -> Plugs in our single ECC83 triode: Plate="p", Grid="g", Cathode="k".

  var ac = new AC("ac", new LinearSweep(1000.0, 1000.0, 1));
    -> Runs a 1-point AC measurement at 1,000 Hz (1 kHz) and prints Magnitude AND Phase angle (deg)
       of both Out A (Cathode: 0.971× at 0.0°) and Out B (Plate: 0.971× at 180.0°)!
```

And when you open a real **Long-Tailed Pair (LTP)** inside a SPICE netlist (like [tube-push-pull-hifi-amplifier.cir](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/tube-push-pull-hifi-amplifier.cir)), here is what its **8 core SPICE lines** mean in plain English:

```text
  VB    b   0   300           -> +300 V B+ supply feeding BOTH triode plates.
  RP1   b   p1  100k          -> Tube 1's 100 kΩ plate resistor (gives inverted Out B on node "p1").
  RP2   b   p2  109k          -> Tube 2's trimmed 109 kΩ plate resistor (boosts Out A to 0.0% error!).
  X1    p1  g1  k_sh  ECC83   -> Triode #1: receives music on Grid "g1", shares cathode node "k_sh"!
  X2    p2  g2  k_sh  ECC83   -> Triode #2: shares THE EXACT SAME cathode node "k_sh" as X1!
  RTAIL k_sh 0  22k           -> The 22 kΩ "Long Tail" shared below BOTH cathodes -> seesaw fulcrum!
  CG2   g2  0   100n          -> Holds Tube 2's Grid "g2" rock-still at AC ground (or NFB return!).
  VIN   g1  0   AC 1          -> Feeds 1 V music into Tube 1's Grid -> ±29 V mirror waves at p1 & p2!
```

</details>

---

## 6. Quick Junior FAQ

- **Why did Fender and Marshall pick `82 kΩ` and `100 kΩ` on their LTP instead of `100 kΩ` and `109 kΩ`?**
  Because `82 kΩ` and `100 kΩ` were cheap standard E12 resistor values sitting
  right in the factory parts bin! With their `~10–15 kΩ` tail resistance (plus
  feedback loading on Grid 2), `82k / 100k` puts the LTP right inside `~1–2%`
  of dead-on balance.
- **Which phase splitter is better for HiFi vs. Guitar?**
  - **Small clean HiFi (`EL84` / `6V6`):** A **Cathodyne** is super simple,
    quiet, and dead-accurate when preceded by one `ECC83` gain stage.
  - **Big HiFi (`EL34` / `KT88`) & Rock Guitar:** A **Long-Tailed Pair** gives
    massive drive swing, naturally accepts Global NFB on Grid 2, and overdrives
    with huge punchy crunch when pushed hard in a guitar amp!
- **Wait — can I build an amp with NO phase splitter at all?**
  Yes! **Single-Ended (Class A)** amps (like a Fender Champ or `300B` SET HiFi
  amp) use only one power tube, so they need zero phase splitting — at the cost
  of lower power and no push-pull hum/H2 cancellation.

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — why did the Cathodyne C# code bias Grid `g` way up at `+60.0 V` instead of `0 V`?!"**
   Awesome catch!! Think about where Cathode `k` needs to sit so it can swing `±20 V` cleanly up AND down! If Grid sat at `0 V`, Cathode could only sit at `+1.3 V` — leaving ZERO room to swing negative toward `−20 V`! Lifting Grid up to `+60 V` (either directly from the previous tube's plate OR via a resistor divider) places Cathode comfortably at **`+61.3 V`** (`61 V` above ground!) and Plate comfortably at **`+188.7 V`** (`61 V` below `250 V`!) — giving BOTH outputs generous room to swing symmetrically!
2. **"Why is the Cathodyne's gain `0.971×` instead of an exact `1.000×`?"**
   Remember **Lab 1**! Because Cathode `K` is unbypassed on a massive `56 kΩ` resistor (`100%` local negative feedback!), Cathode `K` chases Grid `G` upward by `+9.71 V` when Grid moves `+10.00 V` — leaving the tiny `0.29 V` difference (`10.00 − 9.71 = 0.29 V`) that the tube actually needs to open its electron valve! Without that tiny `~3%` gap, zero current would change!
3. **"Wait — why does a Long-Tailed Pair give `~29×` gain instead of an `ECC83`'s full `~60×` gain from Lab 1?"**
   Look back at our Freeze-Frame! When `+1.00 V` enters Tube 1's Grid, the shared cathode node `Vk` rises by **`+0.47 V`** — splitting your `1.00 V` signal right down the middle: **`+0.53 V`** drives Tube 1 and **`−0.47 V`** drives Tube 2! Half the input (`~0.5 V`) times `~60×` gain = **`~29–30×` on EACH plate** (`~58×` differential between the two plates added together!).
4. **"How does Global Negative Feedback (Lab 6) plug straight into a Long-Tailed Pair?"**
   It is the cleanest marriage in audio engineering! Tube 1's Grid receives your **music input (`+`)**, while Tube 2's Grid — instead of just going to plain AC ground — receives the **`RNFB / RTAIL` Global Negative Feedback wire (`−`)** from the speaker jack! Because the LTP naturally amplifies the **difference `(Grid 1 − Grid 2)`**, it automatically subtracts speaker errors AND splits the phase at the exact same time!
5. **"Why don't we use coupling capacitors to block `+61 V` and `+189 V` DC after the Cathodyne (or `+190 V` after the LTP)?"**
   **We DO!** Right after BOTH `Out A` and `Out B` of EVERY phase splitter sit **two matching `47 nF` (`400–630 V`) coupling capacitors** (from [Lab 5](tube-coupling-bandwidth-junior-guide.md)!) that strip off all that high `+61 V / +189 V` DC so the `EL34` power-tube grids sit safely at their `−22 V` negative Class AB1 bias!
6. **"Does a tiny `2–5%` LTP imbalance ruin a rock guitar amp?"**
   Not at all — in fact, some vintage guitarists *love* a tiny `2–5%` quirkiness because it lets a whisper of warm `H2` sneak through push-pull! For ultra-clean HiFi amps chasing `< 0.1%` THD and silent hum rejection, though, trimming `Rp2` (or adding a Constant-Current Source tail) gets you dead-on `0.0%` mirror perfection!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Guess first before peeking at the answers!

1. **Puzzle 1:** A Cathodyne phase splitter has `RP = 56 kΩ` and `RK = 56 kΩ`. When a positive musical peak pushes Cathode `K` UP by `+12.0 V`, what happens to Plate `P` at that exact instant (direction AND volts)?
   * **Answer:** Plate `P` swings **DOWN by exactly `−12.0 V`** (`180°` opposite)! Same electron stream through two identical `56 kΩ` resistors guarantees `(+12.0 V) + (−12.0 V) = 0.00 V`!
2. **Puzzle 2:** You build a Long-Tailed Pair with equal `100 kΩ / 100 kΩ` plate resistors and `R_tail = 15 kΩ`. Your oscilloscope shows `Out B` (Tube 1 Plate) swinging `30 V` while `Out A` (Tube 2 Plate) only swings `27 V`. Which resistor should you make ~10% BIGGER to balance them to `0.0%` — `Rp1` or `Rp2`?
   * **Answer:** Make **`Rp2` (Tube 2's plate resistor) ~10% bigger** (`~109–111 kΩ`)! Tube 2 always gets slightly less current drive through the shared cathode tail, so boosting `Rp2` lifts `Out A` right up to match `Out B`!
3. **Puzzle 3:** You are designing a brand-new `50 W` push-pull `EL34` rock guitar amp that needs `±25 V` clean grid drive on each `EL34` AND a built-in Global NFB + Presence loop. Should you pick a **Cathodyne** or a **Long-Tailed Pair**?
   * **Answer:** **Long-Tailed Pair (LTP)!** It delivers huge `~29×` gain, effortlessly swings past `±50 V` for hungry `EL34` grids, and gives you Tube 2's Grid as a ready-made doorway for Global NFB + Presence!
