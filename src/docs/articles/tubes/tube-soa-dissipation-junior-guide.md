# Lab 10 Guide: Safe Operating Area (SOA) & Plate Dissipation ("How NOT to Melt a Tube!")

[Open Interactive Lab 10](../../interactive/tube-soa-dissipation-lab.html) · [All 19 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 9 Guide](tube-volume-bright-cap-junior-guide.md) · [Lab 11 Guide →](tube-riaa-phono-junior-guide.md)

**Here is the #1 trap every beginner hits when moving from SPICE to a real
soldering iron: SPICE has NO smoke detector!**

Type `Vp = 400 V, Vg1 = −10 V` into an `EL34` netlist and SpiceSharpParser will
cheerfully report `Ip = 148 mA` and finish with zero warnings. Build that
exact circuit on a real workbench, and within **30 seconds** the steel plate
inside your `EL34` glows bright cherry-red (**"red-plating"**), melts out its
vacuum seal, and takes your expensive output transformer down with it!

> **Play while you read!** Open the offline
> [Lab 10 Interactive Animation](../../interactive/tube-soa-dissipation-lab.html)
> to explore six real vacuum tubes (`ECC83` through `300B`), slide `Vp` and
> `Vg` across the `Vp × Ip = P_max` hyperbola, and watch an `EL34` visibly
> **red-plate** when you cross `25 W`!

---

## If You're Still Confused, Start With These Six Sentences

1. **A tube converts electrical energy into heat.** Plate dissipation is
   `P = Vp × Ip`; for an `EL34` idling at `250 V` and `100 mA`, that is
   `25 W` of heat — right at its maximum rating.
2. **The safe operating area (`SOA`) is a curve, not a single number.** At
   higher voltage the tube can tolerate less current, and at lower voltage it
   can tolerate more, so the limit is the hyperbola `P_max = Vp × Ip`.
3. **Design for margin, not the edge.** Biasing at `70%` of maximum plate
   dissipation leaves room for high signal peaks, high mains voltage, and
   tolerance variations; `100%` idle leaves no headroom and shortens tube life.
4. **The screen grid (`G2`) also gets hot.** Screen current times screen
   voltage is screen dissipation; a screen-stopper resistor limits current
   spikes and protects the delicate grid mesh.
5. **Red plating is a warning sign.** If the plate glows orange/red, it is
   dissipating too much power or losing cooling; turn off and fix the bias/load
   before the tube is damaged.
6. **Measure to verify.** A `1 Ω` resistor in the cathode lets you read idle
   current directly (`V = I × 1 Ω`); multiply by plate-to-cathode voltage and
   check both the idle point and the worst-case signal swing.

### What This Lab Is NOT

- **Not "voltage alone" or "current alone."** Heat comes from the product
  `V × I`; high-voltage/low-current and low-voltage/high-current can both be
  safe or unsafe depending on the product.
- **Not "output watts = tube heat."** A `10 W` output amp may dissipate much
  more than `10 W` as heat; efficiency is often only `20–40%` in Class A.
- **Not only a plate problem.** Screen-grid dissipation can destroy a pentode
  even when the plate looks safe.
- **Not "higher bias always sounds better."** Hotter idle can increase gain
  slightly or reduce crossover distortion, but it also eats headroom and tube
  life.
- **Not "the model's limits prove your hardware is safe."** Temperature,
  ventilation, tube variation, and fault conditions still matter in real amps.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Before we look at any curves or spreadsheets, let's talk about the **single scariest mistake** beginners make when moving from a computer simulator to a real glass vacuum tube!

Imagine standing in your backyard throwing tennis balls at a sheet-metal trash-can lid:
- **How FAST you throw each ball** is the **Plate Voltage (`Vp`)** — say `350 Volts`.
- **How MANY balls you throw per second** is the **Plate Current (`Ip`)** — say `50 milliamps`.
- **How HOT the metal lid gets from getting pounded** is the **Plate Dissipation (`Watts = Volts × Amps`)**!

Inside a vacuum tube, the metal **plate** (the big gray metal box you can see through the glass) sits in a **vacuum** — there is NO air inside the glass to blow cool breezes over it! The ONLY way that metal plate can cool down is by silently radiating heat outward through the glass, just like a campfire.

Because of its physical size, an `EL34` power tube's metal plate can safely radiate up to **`25 Watts`** of heat forever — staying a cool, calm steel-gray. Push it up to **`59 Watts`**, and the metal plate literally **cannot get rid of the heat fast enough**: within 30 seconds it heats past `700 °C` and starts glowing like a cherry-red electric stove burner (**"red-plating"**)! Soon the glass cracks or gas boils out of the metal, shorting the tube dead!

Now here is why the danger zone on a tube graph is a **curved wall (a hyperbola)** instead of a flat straight line:
- If you throw balls **gently** (low voltage, `125 V`), you can safely throw **lots of balls per second** (`200 mA`) and still stay at `25 Watts`!
- If you fire balls like a **cannon** (high voltage, `450 V`), you MUST throw **far fewer balls per second** (under `55 mA`) to stay under that exact same `25 Watt` heat budget!

And SPICE? **SPICE is pure math — it has NO nose for burning plastic and NO eyes for glowing cherry-red steel!** That's why we always add a 1-line automatic **"Smoke Detector"** (`Watts = Volts × Amps`) to every single simulation we run!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every letter, pin name, and safety term in Lab 10 explained in plain everyday words:

| Symbol / Word | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`SOA`** | **Safe Operating Area** — the safe green zone of voltages and currents where the tube stays cool and lives for years. | The green RPM zone on a car tachometer (stay below the redline!). |
| **`Vp` / `V_pk`** | **Plate-to-Cathode Voltage** (Volts pushing electrons from cathode to plate). | How hard each electron slams into the steel plate. |
| **`Ip`** | **Plate Current** (Amps or milliamps: `50 mA = 0.050 A`). | How many electrons slam into the plate every second. |
| **`P_plate` / `Pa`** | **Plate Dissipation (Heat in Watts)**: `Vp × Ip`. | How hot the frying pan gets while cooking (`25 W` = warm lightbulb; `60 W` = glowing stove!). |
| **`P_max`** | **Maximum Datasheet Heat Limit** (`1.2 W` for tiny `ECC83`; `25 W` for big `EL34`; `40 W` for giant `300B`). | The maximum Wattage the frying pan can handle before warping. |
| **`Hyperbola`** | The smooth downward curve `Ip = P_max ÷ Vp` separating cool green operation from red-plating meltdown. | A "budget curve": higher price per item (`Vp`) means you can afford fewer items (`Ip`)! |
| **`g1` (`Vg1`)** | **Control Grid** — the negative voltage "brake pedal" (`−18.8 V`). More negative = LESS current = cooler; closer to `0 V` = HUGE current = meltdown! | A faucet valve: `-30 V` is shut tight, `-18 V` is healthy flow, `-10 V` is wide-open flood! |
| **`g2` (`Vg2`, `Ig2`, `Pg2`)** | **Screen Grid** (extra accelerator wire mesh inside pentodes like `EL34`/`EL84`). Has its OWN tiny heat limit (`Pg2 = Vg2 × Ig2`, only `2–8 W`!). | A thin wire strainer sitting inside the tube — melts much faster than the thick steel plate if unprotected! |
| **`Screen Stopper`** | A protective **`470 Ω – 2.2 kΩ` resistor** wired right in front of pin `g2` to limit screen current surges. | A safety fuse/flow-limiter protecting the delicate screen wire mesh. |
| **`V_hk`** | **Heater-to-Cathode Voltage** — voltage difference between the `6.3 V` glowing heater filament and the cathode sleeve (`max ~180–200 V`). | Thin ceramic paint insulating two metal pipes — put `300 V` across it and electricity punches straight through! |
| **`Red-Plating`** | Emergency overheating where the tube's **big outer gray metal box** glows dull cherry-red (NOT the tiny normal orange heater dot!). | A car brake rotor glowing red-hot from dragging the brakes downhill. |
| **`70%` Class AB Rule** | Setting push-pull idle heat to `0.70 × P_max` (`17.5 W` on a `25 W` `EL34`) — warm enough to avoid crossover buzz, cool enough for loud chords! | Cruising at `70%` throttle so you have `30%` headroom to climb hills without overheating. |
| **`1 Ω` Cathode Probe** | A tiny `1.0 Ω` resistor wired between cathode and ground so **`1 mV = 1 mA`** safely near `0 V`! | Measuring river flow from a safe wooden bridge instead of swimming in the rapids (`450 V`!). |
| **`-I(VP)`** | SPICE's plate current with a **minus sign** in front! SPICE counts current *leaving* a battery's `+` terminal as negative, so `-(-0.0486 A) = +0.0486 A`. | Counting money leaving your wallet as `-$50`, then flipping the sign to say "I spent `+$50`"! |

</details>

---

## Visual Summary: How to Read the SOA Plots

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [SOA schematic](../../figures/tube-lab-soa-dissipation-diagram.svg) | `EL34` showing plate dissipation `Pa`, screen dissipation `Pg2`, protective `1 kΩ` screen stopper, and `1 Ω` cathode current probe | Trace where the heat is created: plate current path, screen current path, and cathode probe. The `1 Ω` resistor lets you measure total cathode current without a current meter in the high-voltage path. |
| [Danger-zone plot](../../figures/tube-lab-soa-dissipation-plot.svg) | Left: `EL34` plate curves with the red danger zone above `25 W` and the `70%` safe dashed curve. Right: maximum plate dissipation ratings across six tubes | Left: pick a bias point `(Vp, Ip)`; if it lies above the red `25 W` hyperbola, the plate overheats. Stay under the dashed `70%` curve for margin. Right: compare ratings — a `300B` handles far more heat than an `ECC83`. |
| [Thermal diagram](../../figures/tube-lab-soa-thermal-diagram.svg) | `EL34` voltage/current map with the `25 W` hyperbolic wall, a safe Class AB1 region, and an over-biased danger point | Follow the hyperbola: points on it all have `P = 25 W`. Moving up/right crosses into the red zone. The over-biased point sits too high at idle; the safe Class AB1 point sits comfortably inside the wall. |

**How to read any dissipation plot:** multiply the x-axis voltage by the y-axis
current at any point. If the product exceeds the tube's rated watts, that point
is outside the safe area. The curved boundary is not arbitrary: `Ip = P_max /
Vp` is a hyperbola that falls steeply as voltage rises. Check not just the idle
point, but the load line's farthest excursion — the peak signal point can enter
the danger zone even when idle looks safe.

---

## 1. The Frying-Pan Analogy (`Watts = Volts × Amps`)

Inside a vacuum tube, electrons leave the cathode and **slam into the metal
plate** like millions of tiny raindrops hitting a roof:
- **Plate Voltage (`Vp`)** is how *hard* each electron hits.
- **Plate Current (`Ip`)** is *how many* electrons hit per second.
- **Plate Heat (`P_plate`)** is simply their product:

```text
P_plate (Watts)  =  V_pk (Volts)  ×  I_p (Amps)
```

Every tube's metal plate is like a frying pan of a fixed size — it can only
radiate away a maximum number of Watts into the glass before turning cherry-red
hot (**`P_max`** on the datasheet)!
- At `350 V` and `50 mA` (`0.050 A`): `350 × 0.050 = 17.5 W` → **cool, happy
  `EL34` (`70%` of `25 W`)!**
- At `400 V` and `148 mA` (`0.148 A`): `400 × 0.148 = 59.2 W` → **more than
  DOUBLE the `25 W` limit → instant red-plating!**

![Lab 10 plot showing EL34 plate curves with the shaded red danger zone above 25 W and 70% safe dashed curve on the left, and maximum plate dissipation ratings across six tubes from 300B to ECC83 on the right.](../../figures/tube-lab-soa-dissipation-plot.svg)

![Lab 10 schematic of an EL34 highlighting plate dissipation Pa, screen grid dissipation Pg2, the protective 1 kOhm screen stopper, and 1-ohm cathode bias probe.](../../figures/tube-lab-soa-dissipation-diagram.svg)

---

## 2. The Curved "Red Wall" (Safe Operating Area Hyperbola)

Because `Vp × Ip = P_max` is a product, the danger boundary on a `Vp` vs. `Ip`
curve sheet is a **curved hyperbola (`Ip = P_max ÷ Vp`)**:
- At **low voltage** (`125 V`), an `EL34` can safely pass up to **`200 mA`**
  (`125 × 0.2 = 25 W`).
- At **high voltage** (`450 V`), that exact same `EL34` must stay below
  **`55 mA`** (`450 × 0.055 = 25 W`)!

### The Golden **`70%` Class AB Bias Rule**

For Push-Pull Class AB amps (like Marshall, Fender, and HiFi `EL34`/`KT88`
stages), technicians bias idle plate heat right around **`70%` of `P_max`**:
- **Why not `100%` at idle?** Because in Class AB, playing loud music pushes
  average plate current UP — leaving a `30%` thermal safety cushion keeps tubes
  safe during loud chords and mains-voltage spikes!
- **Why not `20%` at idle?** Too cold ("under-biased") creates nasty crossover
  notch distortion ([Lab 2](tube-push-pull-junior-guide.md))!
- *(Note: Pure Single-Ended **Class A** amps like a `300B` or `EL84` Champ
  actually run **cooler** when playing music because energy leaves as sound
  into the speaker! So Class A stages safely idle at **`85–95%`** of `P_max`.)*

---

![EL34 plate voltage versus current diagram illustrating the 25 W hyperbolic red-plating wall alongside safe Class AB1 biasing and dangerous over-biased idle points.](../../figures/tube-lab-soa-thermal-diagram.svg)

## 3. Datasheet Safety Roster (Six Built-In SpiceSharpParser Tubes)

Always check these **four** real-world datasheet limits before building hardware:

| Tube | Role | Max Plate Heat (`P_max`) | Safe `70%` Class AB Idle | Typical Max Plate (`Vp_max`) | Max Screen (`Pg2`) |
| --- | --- | ---: | ---: | ---: | ---: |
| **`ECC83` / `12AX7`** | Tiny preamp triode | **`1.2 W`** (per half) | `~0.2 – 0.6 W` | `300 V` | — |
| **`EL84` / `6BQ5`** | Chimey `15 W` pentode | **`12.0 W`** | `8.4 W` | `300 V` | `2.0 W` |
| **`6V6GT`** | Combo beam tetrode | **`14.0 W`** | `9.8 W` | `350 V` | `2.0 W` |
| **`EL34`** | Rock / HiFi pentode | **`25.0 W`** | **`17.5 W`** | `480 V` *(800 V peak)* | `8.0 W` |
| **`KT88` / `6550`** | Big power beam tetrode | **`35.0 W`** | `24.5 W` | `500 V` *(800 V peak)* | `6.0 W` |
| **`300B`** | SET HiFi power triode | **`40.0 W`** | `~32–36 W` *(Class A)* | `450 V` | — |

> **Don't forget two silent tube killers!**
> 1. **Screen Grid Heat (`Pg2 = Vg2 × Ig2`):** On pentodes, the delicate wire
>    screen grid melts at only `2–8 W`! Always put a `470 Ω – 2.2 kΩ` screen
>    stopper resistor in series with `G2`.
> 2. **Heater-to-Cathode Voltage (`V_hk`):** In high-voltage Cathode Followers
>    (like a `164 V` cathode over a `0 V` grounded heater), check the tube's
>    max `V_hk` rating (`~180 V` for `ECC83`, `~200 V` for `12BH7A`) or elevate
>    the heater DC reference to `+60 V`!

> **Worked Real-World Example — The 10-Second Tech Trick for Biasing Real `EL34` Tubes Safely (`1 Ω` Cathode Probe!):**
> How do amp techs measure plate current `Ip` without cutting lethal `450 V` wires? Solder a tiny **`1.0 Ω` (`1%`) resistor** between each `EL34` cathode and ground! By Ohm's law (`V = I × 1 Ω`), **every `1 mV` read safely near ground equals `1 mA` of current!**
> * Measure plate voltage: `Vp = 420 V`. Target safe `70%` Class AB heat (`0.70 × 25 W = 17.5 W`): `Ip_target = 17.5 W ÷ 420 V = 41.7 mA`.
> * Adjust the bias trim pot gently until your multimeter reads **`~42–46 mV`** across the `1 Ω` resistor (accounting for `~4 mA` screen current) — zero red-plating, warm tone, and years of tube life!

---

## Slow-Motion Freeze-Frame: Follow ONE `EL34` Pin-by-Pin (Safe Idle, Loud Note & Red-Plate Meltdown!)

Let's freeze time and check every single pin (`p` = plate, `g2` = screen, `g1` = control grid, `k` = cathode) of our `EL34` (`P_max = 25.0 W`) with baby-step arithmetic!

### Freeze-Frame A: Silence / Happy Safe `70%` Class AB Idle (Our SPICE & C# Netlist!)

- Pin voltages: **`V(p) = 350.0 V`**, **`V(g2) = 250.0 V`**, **`V(g1) = −18.8 V`**, **`V(k) = 0.0 V`**.
- Because `V(g1) = −18.8 V` holds the brake pedal nicely down, the `EL34` draws a calm **`Ip = 48.6 mA` (`0.0486 A`)**:

```text
Step 1: Convert mA to Amps ->  48.6 mA ÷ 1,000  =  0.0486 A
Step 2: Multiply Volts × Amps ->  350.0 V × 0.0486 A  =  17.01 W  (~17.0 W!)
Step 3: Check % of 25 W limit ->  17.0 W ÷ 25.0 W × 100  =  68%!
```

- **Verdict:** **`17.0 W` (`68%` of `25 W`) — GREEN ZONE!** The gray steel plate stays cool, smooth, and happy for thousands of hours!

### Freeze-Frame B: Playing a Loud Musical Note (Positive Peak vs. Negative Valley!)

Wait — beginners always panic: *"If idle is `17 W`, won't playing a loud guitar chord make the plate instantly jump to `50 W` and melt?"* Let's freeze BOTH halves of one musical wave on an `EL34` driving a transformer speaker load!

1. **Positive Grid Wave Peak (`Vg1` swings up from `−18.8 V` toward `−2 V`):**
   - Huge plate current rushes through the tube (`Ip` jumps to **`180 mA` = `0.180 A`**).
   - **HOWEVER**, that huge current pulling through the output transformer causes **`V(p)` to plunge DOWN from `350 V` to `120 V`**! (That dropped `230 V` is being delivered as real sound power to your loudspeaker!)
   - Check instant plate heat: **`120 V × 0.180 A = 21.6 W`** — STILL under `25 W`!!
2. **Negative Grid Wave Valley (`Vg1` swings down from `−18.8 V` to `−36 V`):**
   - Now `V(p)` swings high up to **`550 V`**, **BUT** `−36 V` shuts the tube completely OFF (**`Ip = 0.0 mA`**)!
   - Check instant plate heat: **`550 V × 0.000 A = 0.0 W`**!
3. **Why Class A Runs COOLER Playing Music!** Because during loud peaks, energy exits out of the tube and turns into sound waves moving the speaker cone instead of staying trapped as heat in the steel plate!

### Freeze-Frame C: The Runaway Red-Plate Disaster (`Story 2` — Leaky Coupling Cap!)

Now imagine an old coupling capacitor leaks **`+8.8 V` of stray DC** onto pin `g1`, dragging `V(g1)` from a safe `−18.8 V` up to a dangerous **`−10.0 V`** while `V(p) = 400 V`:

```text
1) Brake pedal lifted (Vg1 = -10 V) -> Plate current explodes to Ip = 148 mA (0.148 A)!
2) Multiply Volts × Amps:  P_plate  =  400 V × 0.148 A  =  59.2 Watts!
3) Compare to 25 W limit:  59.2 W ÷ 25.0 W × 100  =  237% (MORE THAN DOUBLE!)
```

- **What happens in real life:** Within `20–30 seconds`, the big gray steel plate turns angry cherry-red! Meanwhile, if you had a **`1.0 Ω` cathode probe resistor** installed, your multimeter would jump from `~45 mV` up to **`~160+ mV`**, warning you instantly before smoke ever appears!

---

## What If I Change a Part? (4 Concrete Everyday Scenarios & What You Actually See & Hear)

1. **The Healthy Sweet Spot (`EL34` biased at `68–70%` = `17.0–17.5 W`, `1 kΩ` screen stopper installed):**
   - **What you see & hear:** Only the tiny central orange heater dot glows normally; the big gray metal plate stays completely dark gray. Tone is lush, punchy, and warm with zero crossover buzz and years of tube life.
2. **Classic Mistake #1 — Biasing Way Too "Cold" (`Vg1 = −28 V` → `20%` of `P_max` = `5 W`):**
   - **What you see & hear:** The tubes run nice and cool, **but your music sounds thin, sterile, brittle, and weirdly fizzy/buzzy as quiet notes fade out!**
   - **Why:** Cold Class AB leaves a dead gap right around `0 V` where neither push-pull tube is conducting (**crossover notch distortion** from [Lab 2](tube-push-pull-junior-guide.md)).
   - **1-Step Fix:** Gently nudge the bias pot less negative until your `1 Ω` cathode probe reads right around `65–70%` of `P_max` (`~42–46 mV` at `420 V` on an `EL34`).
3. **Classic Mistake #2 — Leaving Out the `1 kΩ` Screen Stopper Resistor on `G2`:**
   - **What you see & hear:** During loud distorted guitar chords, `Vp` drops low while `Vg2` stays high — so electrons suddenly slam into the thin screen wire mesh instead of the plate! Screen heat zooms past **`8 W`**, the tiny internal wires glow white-hot, **CRACK! — loud pop through the speaker, blown HT fuse, dead `EL34`!**
   - **1-Step Fix:** Always solder a rugged **`1 kΩ` (`3–5 W` ceramic/flameproof)** screen stopper resistor directly onto Pin 4 (`g2`) of every `EL34`!
4. **Classic Mistake #3 — Plugging an `EL84` (`12 W` max) Thinking It Has `EL34` (`25 W`) Headroom:**
   - **What you see & hear:** Running an `EL84` at `350 V` and `50 mA` (`17.5 W`) — perfectly safe for an `EL34`! — puts an `EL84` at **`146%`** of its `12 W` ceiling → rapid red-plating and a dead tube in minutes!
   - **1-Step Fix:** Always look up the exact tube's `P_max` in our Section 3 Datasheet Safety Roster (e.g., `EL84` `70%` target = `8.4 W`, or `~28 mA` at `300 V`)!

---

## 4. Guided Exercises in Interactive Lab 10

Open [tube-soa-dissipation-lab.html](../../interactive/tube-soa-dissipation-lab.html)
and test all four scenarios:

1. **Safe `70%` Bias (`Story 1`):** `EL34` at `Vp = 350 V`, `Vg1 = −18 V` →
   `~17 – 19 W` (cool steel-gray plate on the left, green dot cleanly near the
   dashed `70%` curve!).
2. **Watch an `EL34` Red-Plate (`Story 2`):** Click **Story 2** (`400 V`,
   `Vg1 = −10 V` — what happens if a bias resistor opens or a coupling cap leaks
   DC!). Heat skyrockets to **`58+ W`** (`230%+` of limit) and the animated
   plate glows angry cherry-red inside the shaded red zone!
3. **Hot Class A `EL84` (`Story 3`):** Notice how tiny `12 W` is compared to an
   `EL34` (`25 W`) — `250 V × 48 mA = 12 W` puts an `EL84` right on its thermal
   ceiling (famous for running super hot inside Vox AC15/AC30 combos!).
4. **Tiny `ECC83` Limit (`Story 4`):** Switch to **`ECC83`** (`1.2 W` max!).
   Even `250 V × 5 mA = 1.25 W` exceeds a preamp triode's plate rating — which is
   why preamp tubes happily loaf along at just `0.8 – 1.5 mA` (`~0.2 W`)!

---

## 5. Add an Automatic "Smoke Detector" to Your C# & SPICE Simulations!

Never guess whether a simulated tube is melting — add a 3-line power check in
C# (or a `.MEAS OP` line in SPICE) to EVERY tube test you write!

### C# Smoke-Detector Check (`Program.cs`)

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
var c = new Circuit(
    new VoltageSource("VP", "p", "0", 350.0),
    new VoltageSource("VG2", "g2", "0", 250.0),
    new VoltageSource("VG1", "g1", "0", -18.8));
analog.AddEl34(c, "X1", "p", "g2", "g1", "0");

var op = new OP("op");
var vp = new RealVoltageExport(op, "p");
var ip = new RealPropertyExport(op, "VP", "i"); // Current leaving VP is negative
foreach (int _ in op.Run(c))
{
    double plateWatts = vp.Value * (-ip.Value);
    double pct = plateWatts / 25.0 * 100.0;
    Console.WriteLine($"EL34 Plate Heat: {plateWatts:F1} W ({pct:F0}% of 25 W max) -> {(pct <= 75 ? "SAFE!" : "OVERHEATING!")}");
}
```

**Expected output:**
```text
EL34 Plate Heat: 17.0 W (68% of 25 W max) -> SAFE!
```

### SPICE `.MEAS OP` One-Liner (Add to Any `.cir` Netlist!)

```spice
EL34 thermal safety check (25 W max limit -> target <= 17.5 W idle!)
.INCLUDE "standard-analog.lib"
VP p 0 350
VG2 g2 0 250
VG1 g1 0 -18.8
X1 p g2 g1 0 EL34
.OP
.MEAS OP plate_watts PARAM {-I(VP) * V(p)}
.MEAS OP screen_watts PARAM {-I(VG2) * V(g2)}
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

Here is what EVERY single line of that thermal "smoke-detector" netlist does:

- **Line 1 (`EL34 thermal safety check...`):** The **title line** naming the test (ignored as a part by SPICE).
- **Line 2 (`.INCLUDE "standard-analog.lib"`):** Loads SpiceSharpParser's built-in library containing real physical models of the `EL34`, `ECC83`, `EL84`, `6V6GT`, `KT88`, and `300B`.
- **Line 3 (`VP p 0 350`):** Connects a **`350 V` DC plate power supply** between node `p` (plate) and ground (`0`).
- **Line 4 (`VG2 g2 0 250`):** Connects a **`250 V` DC screen-grid supply** between node `g2` (screen grid) and ground (`0`).
- **Line 5 (`VG1 g1 0 -18.8`):** Connects our **`−18.8 V` negative bias supply** between node `g1` (control grid) and ground (`0`). This acts as our current-limiting brake pedal!
- **Line 6 (`X1 p g2 g1 0 EL34`):** Instantiates one **`EL34` power pentode** named `X1`, wiring its 4 pins in exact order: **Plate = `p`**, **Screen Grid = `g2`**, **Control Grid = `g1`**, **Cathode = `0` (ground)**!
- **Line 7 (`.OP`):** Tells SPICE: *"Find the resting DC **Operating Point** (silence / idle) — every node voltage and branch current!"*
- **Line 8 (`.MEAS OP plate_watts PARAM {-I(VP) * V(p)}`):** Our **automatic Plate Smoke Detector!** It multiplies plate current `-I(VP)` (note the `-` sign flips SPICE's outgoing battery current from `-0.0486 A` to `+0.0486 A`!) times plate voltage `V(p)` (`350 V`), storing **`~17.0 W`** in a measurement named `plate_watts`! Check that `plate_watts <= 17.5` (`70%` of `25 W`)!
- **Line 9 (`.MEAS OP screen_watts PARAM {-I(VG2) * V(g2)}`):** Our **automatic Screen-Grid Smoke Detector!** Computes `Ig2 × Vg2` so you verify screen heat stays safely well below the `EL34`'s **`8.0 W`** screen ceiling!
- **Line 10 (`.END`):** Finishes the netlist.

</details>

---

## 6. Quick Junior FAQ

- **Can a tube's instant AC music swing cross ABOVE the `25 W` hyperbola for a millisecond?**
  **YES!** Plate dissipation is a **thermal average** (the steel plate takes
  several seconds to heat up!). As long as the *resting DC point* AND the
  *average* power over a full audio cycle stay below `P_max`, brief `5 ms`
  musical peaks crossing above the hyperbola are completely harmless!
- **Wait — why is the tiny orange glowing dot at the bottom/top of a normal tube okay, while "red-plating" is bad?**
  The tiny orange filament glow you see at the very center of the tube is the
  **heater (`6.3 V`)**, which is *supposed* to glow orange at `~750 °C` to boil
  off electrons! **Red-plating** is when the big outer **gray sheet-metal box
  (the plate)** turns dull glowing red — switch off power immediately if you
  ever see that!
- **What is the #1 real-world cause of sudden red-plating in an old amp?**
  A leaky **coupling capacitor (`Cc`)** from [Lab 5](tube-coupling-bandwidth-junior-guide.md)!
  If `Cc` leaks `+15 V DC` onto the power tube's grid, `Vg1` jumps from `−18 V`
  to `−3 V`, plate current triples, and the tube instantly red-plates!

---

## Wait, I'm Still Confused! (6 Honest Beginner Questions)

1. **"Wait — why does a MORE NEGATIVE grid voltage (`−25 V` instead of `−10 V`) make the tube run COOLER?"**
   Remember electrons carry a **negative** electrical charge — and like charges repel each other (just like trying to push two North magnet poles together)! A strongly negative grid (`−25 V`) pushes electrons BACK toward the cathode so very few escape to hit the plate → tiny `Ip` → cool tube! Moving the grid closer to `0 V` (`−10 V`) removes that barrier, so a flood of electrons smashes into the plate → huge `Ip` → red-plating!
2. **"Why did the C# and SPICE formulas write `-I(VP)` with a minus sign instead of `+I(VP)`?"**
   SPICE uses the "passive sign convention": positive current enters the `+` terminal of a component. Because a battery (`VP`) *supplies* current *out* of its `+` terminal into the plate, SPICE reports `I(VP)` as **`−0.0486 A`**. Adding the minus sign (`-I(VP)`) turns `−0.0486 A` into `+0.0486 A`, so `350 × (+0.0486) = +17.0 W`!
3. **"Does my `1.0 Ω` cathode test resistor change the tone or bias of my amplifier?"**
   Not a bit! At `45 mA`, `1.0 Ω` drops only **`0.045 V` (`45 millivolts`)** out of `350–420 Volts` — about `0.01%`, completely invisible to both the tube and your ears — while giving you a totally safe, ground-referenced test point!
4. **"In the `1 Ω` probe example, why did we target `42–46 mV` when `Ip_target` was `41.7 mA`?"**
   Because inside a pentode (`EL34`), **BOTH** the plate current (`Ip ≈ 41.7 mA`) **AND** the screen grid current (`Ig2 ≈ 4 mA`) come from the cathode! So total cathode current flowing through the `1 Ω` resistor is `Ik = Ip + Ig2 = 41.7 + 4.0 = 45.7 mA` → `45.7 mV`!
5. **"Why is `17.5 W` (`70%`) safe for Push-Pull Class AB, whereas Single-Ended Class A (`300B`) safely idles at `85–95%`?"**
   In Push-Pull Class AB, idle current is low, and playing loud chords pushes average current **UP** (so you need a `30%` heat cushion!). In pure Class A, average current stays completely flat while sound power **leaves** into the speaker — so playing loud music actually makes a Class A tube **COOLER** than silence!
6. **"How do I spot the difference between normal heater glow and dangerous red-plating in the dark?"**
   Look at **WHERE** the glow is! A healthy tube has **1 or 2 tiny bright orange pinpoints** peeking out the very top and bottom center of the metal stack (that's the `6.3 V` filament heater — totally normal!). If the **big outer gray metal box itself** turns a hazy, blushing dull red or cherry-orange, **hit the Power switch OFF immediately!**

---

## 30-Second Sanity Check (Predict Before Peeking!)

Guess each answer before reading the solution!

1. **Puzzle 1:** You measure a `6V6GT` tube (`P_max = 14.0 W`) idling at **`Vp = 350 V`** and **`Ip = 28 mA` (`0.028 A`)**. How many Watts is the plate burning, and is it right on the `70%` Class AB target?
   - *Answer:* `350 V × 0.028 A =` **`9.8 Watts`**! And `9.8 ÷ 14.0 =` **`70%`** — bullseye!
2. **Puzzle 2:** You raise `B+` plate voltage on an `EL34` (`25 W` max) from `350 V` up to **`450 V`**. To keep idle heat at `17.5 W` (`70%`), should you turn idle plate current `Ip` **UP** or **DOWN** — and to how many `mA`?
   - *Answer:* Turn `Ip` **DOWN**! `17.5 W ÷ 450 V = 0.0389 A =` **`38.9 mA`** (down from `50 mA` at `350 V`). Higher voltage = must use less current!
3. **Puzzle 3:** You accidentally wire a **`10 kΩ`** plate resistor on a tiny `ECC83` preamp triode (`P_max = 1.2 W`) and SPICE reports `Vp = 250 V`, `Ip = 6 mA` (`0.006 A`). Will SPICE throw an error — and is the real tube safe?
   - *Answer:* **SPICE will NOT throw an error**, **AND the real tube is OVERHEATING!** `250 V × 0.006 A = 1.50 W`, which is **`125%`** of an `ECC83`'s tiny `1.2 W` plate limit!
4. **Puzzle 4:** Why does a `1 Ω` resistor between an `EL34` cathode and ground let you read milliamps directly in millivolts on a regular voltmeter?
   - *Answer:* By **Ohm's Law (`V = I × R`)**, when `R = 1.0 Ω`, `V = I × 1.0`, so `45 mA` (`0.045 A`) produces exactly **`45 mV`** (`0.045 V`) safely right near `0 V` ground!
