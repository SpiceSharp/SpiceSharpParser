# How Pentodes Work — A Beginner's Visual & Animated Guide

[Animated Pentode Lab](../interactive/pentode-junior-animation.html) · [How Triodes Work](triode-junior-guide.md) · [18 Junior Circuit Labs](tube-circuits-junior-labs.md) · [Koren Beginner Guide](koren-tube-model-guide.md)

**Why do power amps use 4-pin pentodes (`EL84`, `EL34`, `6L6GC`, `6V6GT`, `KT88`)
instead of simple 3-pin triodes?**
This guide tells the whole story in plain English — no electrical-engineering
degree needed — with diagrams, plots, and an interactive electron animation you
can run offline in your browser.

> **Watch it live!** Open the offline
> [Animated Pentode Junior Lab](../interactive/pentode-junior-animation.html)
> to watch glowing electrons fly through all 5 parts inside the glass, turn
> Suppressor `G3` ON/OFF to see the famous "tetrode kink" appear and vanish,
> and flip a live `EL34` between **Pentode**, **Ultra-Linear**, and **Triode**
> modes.

---

## 1. The 3-Step Story: Why Engineers Invented the Pentode

The word **pentode** simply means **five electrodes** (*penta* = 5) inside the
glass bulb. Engineers didn't add extra wire meshes for fun — each extra mesh
fixed one specific headache:

![Three-step diagram showing the evolution from a 3-part Triode to a 4-part Tetrode and finally a 5-part Pentode with internal G3-to-K tie.](../figures/pentode-evolution-diagram.svg)

### Step 1 — The Triode's headache (`P, G, K`)
In a triode, the plate (`P`) has to do **two jobs at once**:
1. Pull electrons away from the cathode (`K`), and
2. Swing wildly up and down in voltage to drive your music signal.

When the plate voltage dips downward to push current into a speaker, its pull on
the cathode weakens — so the triode fights itself and wastes power. Worse, `P`
sits right next to `G`, forming a tiny capacitor (`CGP`) that leaks high
frequencies backward and dulls treble (the **Miller effect**).

### Step 2 — Add the Screen Grid (`G2`) → Tetrode!
Engineers inserted a second wire mesh — the **Screen Grid (`G2`)** — between
`G1` and `P`, and connected `G2` to a **rock-steady `+250 V`** supply:

- **Problem solved #1 (Flat curves, big power):** `G2` sits right in front of
  the cathode and shields it from the plate. Now the cathode only "sees" steady
  `+250 V`, so the plate voltage can swing all the way down near `60 V` without
  choking off the electron stream!
- **Problem solved #2 (10× less Miller capacitance):** `G2` acts like a metal
  shield wall between `G1` and `P`, cutting `CGP` from `~15 pF` (`300B`) down to
  just `0.5–1.2 pF` (`EL84`, `EL34`).
- **One new catch (The "Splash-Back Kink"):** Electrons accelerated by `+250 V`
  slam into the plate so hard that they knock loose slow **"secondary
  electrons"** off the metal surface. Whenever `Vp` dips below `Vg2` (`250 V`),
  those bounced electrons get sucked *backwards* to the screen `G2`, carving an
  ugly dip ("tetrode kink") into the plate curves.

### Step 3 — Add the Suppressor Grid (`G3`) → Pentode!
Engineers added one final wide-spaced wire mesh — the **Suppressor Grid (`G3`)**
— right in front of the plate and tied it permanently to the **Cathode (`0 V`)**
inside the tube:

- Fast incoming electrons zoom right past `G3` and hit the plate.
- Slow splashed-off electrons hit `G3`'s `0 V` barrier and get **bounced right
  back into the plate**!
- The ugly tetrode kink disappears completely!

> **Beginner FAQ: Why does a 5-part pentode only have 4 pins (`P, G2, G1, K`) in SpiceSharpParser?**
> Because the 5th electrode (`G3` suppressor, or beam-forming plates) is already
> tied to cathode `K` inside the glass bulb!

---

## 2. Pentode vs. Beam Power Tetrode (in 2 sentences!)

In `SpiceSharpParser`, `EL84` and `EL34` are **pentodes**, while `6V6GT`,
`6L6GC`, and `KT88` are **beam power tetrodes**.

Instead of a wire-mesh `G3`, a **beam tetrode** uses two solid side metal plates
(tied to `K`) and lines up the `G1` and `G2` wires directly behind each other.
That funnels electrons into neat flat beams that shoot straight through the gaps
in `G2` — so **way fewer electrons crash into the screen grid** (leaving more
current for the plate and less heat in `G2`!).

---

## 3. One Tube, Three Ways to Wire Pin `G2`

The coolest trick with any power pentode is that **changing one single wire
(pin `G2`)** completely changes the tube's personality:

![Three-column schematic showing how wiring screen grid G2 to B+, to a 43% OPT tap, or to the plate turns the exact same EL34 into Pentode, Ultra-Linear, or Triode-Strapped mode.](../figures/pentode-three-modes-diagram.svg)

![Two-panel plot comparing EL34 in Pentode, Ultra-Linear (40% tap), and Triode-strapped modes on the left, and the full EL34 pentode plate curve family with a 2.5 kΩ speaker load line and shaded knee zone on the right.](../figures/pentode-three-modes-plot.svg)

| Wiring mode | Where pin `G2` connects | SPICE line (`EL34`) | Plate resistance `rp` | Plain-English personality |
| --- | --- | --- | ---: | --- |
| **Pentode** | Steady `+250 V` supply (`s`) | `X1 p s g 0 EL34` | `15.1 kΩ` | **Flat plateau, maximum speaker wattage** — plate swings cleanly down to the `~60 V` knee. |
| **Ultra-Linear (UL)** | ~40% tap on output transformer (`tap`) | `X1 p tap g 0 EL34` | `2.1 kΩ` | **Goldilocks HiFi balance** — almost pentode power with much lower distortion and tighter bass. |
| **Triode-Strapped** | Wired straight to plate (`p`) | `X1 p p g 0 EL34` | `0.9 kΩ` | **Warm classic triode** — sloping curves, lowest distortion, about half the output wattage. |

Look at the left panel above: at `Vp = 250 V` and `Vg1 = −13.5 V`, **all three
wiring modes pass through the exact same resting point (`99.3 mA`)** — because
at `250 V`, `G2` happens to sit at `250 V` in all three modes!

---

## 4. What Is the "Knee" (`atan(Vp / KVB)`)?

Look at the shaded amber **Knee** zone on the right panel above (and the left
panel below):

- **Above the knee (`Vp >> KVB`, e.g., `100–400 V`):** The plate is plenty
  positive to catch almost every electron flying past `G2`. Raising `Vp` even
  higher barely changes `Ip` → **flat horizontal plateau** (`atan` approaches
  `π/2 ≈ 1.57`).
- **Below the knee (`Vp < KVB`, e.g., `0–60 V`):** The plate gets too weak to
  pull in the electrons, so `Ip` plunges steeply toward `0`!

![Two-panel pentode math plot: atan(Vp / KVB) knee and flat plateau on the left, and EL34 pentode versus triode-strapped curves on the right.](../figures/koren-pentode-plot.svg)

In C# (matching `KOREN_PENTODE` in [`standard-analog.lib`](../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib#L104-L120)),
the entire pentode model is just **two simple additions** to a triode:

```csharp
// 1. Screen voltage Vg2 (NOT Vp!) pulls electrons past control grid G1
double x  = kp * (1.0 / mu
            + vg1k / Math.Sqrt(1.0 + vg2k * vg2k)
            + vct * vg2k / (1.0 + kvb * kvb + vg2k * vg2k));
double sp = Math.Log(1.0 + Math.Exp(Math.Min(30.0, x))) + Math.Max(x - 30.0, 0.0);
double e1 = Math.Max(vg2k, 0.0) * sp / kp;
double stream = Math.Pow(Math.Max(e1, 0.0), ex);

// 2. Plate collects electrons via atan(Vp / KVB); Screen intercepts a fixed slice
double ip  = (2.0 / kg1) * stream * Math.Atan(Math.Max(vpk, 0.0) / kvb);
double ig2 = (1.0 / kg2) * stream;
```

---

## 5. Meet All 5 Built-In Power Pentodes & Beam Tetrodes

All five power tubes in `SpiceSharpParser` share `KOREN_PENTODE` and match
their classic Mullard / RCA / GEC 250 V datasheet specs within ~1–2%:

![Two-panel comparison of 6V6GT, EL84, 6L6GC, EL34, and KT88 plate curves at 250 V on the left, and stacked Plate Ip versus Screen Ig2 current share bars on the right.](../figures/pentode-five-tubes-plot.svg)

Look at the right panel — it makes the difference between **beam tetrodes** and
**pentodes** jump right off the page:

| Tube | Type | Plate `Ip` @ 250 V | Screen `Ig2` | Screen % | Famous real-world role |
| --- | --- | ---: | ---: | ---: | --- |
| `6V6GT` | Beam tetrode | `45.7 mA` | `4.5 mA` | `9.0%` | Classic 5–15 W small combos (Champ / Deluxe) |
| `EL84` | Pentode | `48.2 mA` | `5.5 mA` | `10.3%` | Chimey 5–15 W British amps & compact HiFi |
| `6L6GC` | Beam tetrode | `71.8 mA` | `4.9 mA` | `6.4%` | Clean high-headroom American amps & HiFi |
| `EL34` | Pentode | `99.3 mA` | `14.8 mA` | `13.0%` | Iconic British rock & 35 W HiFi amplifiers |
| `KT88` | Beam tetrode | `140.2 mA` | `3.0 mA` | **`2.1%`** | Heavyweight HiFi & high-power bass amps |

---

## 6. Try It Yourself in C# or SPICE (30-Second Quickstarts)

### C# Quickstart: Test all 3 wiring modes on `EL34`!

Drop this into `Program.cs` (with `SpiceSharpParser.CustomComponents` installed)
to compare **Pentode** vs. **Triode-Strapped** at `Vp = 250 V` and `Vp = 300 V`:

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

foreach (double vp in new[] { 250.0, 300.0 })
{
    // 1) Pentode mode: G2 tied to steady 250 V screen supply
    var pent = new Circuit(
        new VoltageSource("VP", "p", "0", vp),
        new VoltageSource("VS", "s", "0", 250.0),
        new VoltageSource("VG", "g", "0", -13.5));
    analog.AddEl34(pent, "X1", "p", "s", "g", "0");

    // 2) Triode-strapped mode: G2 wired straight to plate "p"!
    var tri = new Circuit(
        new VoltageSource("VP", "p", "0", vp),
        new VoltageSource("VG", "g", "0", -13.5));
    analog.AddEl34(tri, "X1", "p", "p", "g", "0");

    double ipPent = RunCurrentMa(pent, "VP");
    double ig2Pent = RunCurrentMa(pent, "VS");
    double itotTri = RunCurrentMa(tri, "VP");

    Console.WriteLine($"Vp = {vp:F0} V | Pentode: Ip = {ipPent,5:F1} mA (Ig2 = {ig2Pent:F1} mA) | Triode-strapped total: {itotTri,5:F1} mA");
}

static double RunCurrentMa(Circuit c, string source)
{
    var op = new OP("op");
    var i = new RealPropertyExport(op, source, "i");
    double val = 0;
    foreach (int _ in op.Run(c)) val = -i.Value * 1000.0;
    return val;
}
```

**Expected output:**
```text
Vp = 250 V | Pentode: Ip =  99.3 mA (Ig2 = 14.8 mA) | Triode-strapped total: 114.1 mA
Vp = 300 V | Pentode: Ip = 102.1 mA (Ig2 = 14.8 mA) | Triode-strapped total: 180.7 mA
```

Raising `Vp` by `+50 V` barely budged the pentode (`+2.8 mA` — flat plateau!),
while the triode-strapped tube jumped by `+66.6 mA`!

### Quick SPICE Netlist: Sweep `Vg2` to see screen control

```spice
EL34 screen-voltage sweep
.INCLUDE "standard-analog.lib"
VP p 0 250
VS s 0 250
VG g 0 -13.5
X1 p s g 0 EL34
.DC VS 150 300 50
.SAVE I(VP) I(VS)
.END
```

Watch how changing `VS` (`Vg2`) dramatically scales plate current even though
`VP` and `VG` never move — proving that `G2` (not `P`) is the electron
accelerator!

---

## 7. Quick Junior Pentode FAQ

- **What pin order do pentodes use in `SpiceSharpParser`?**
  Always **`P, G2, G1, K`** (Plate, Screen, Control Grid, Cathode) — matching
  LTspice's standard tetrode symbol.
- **Why do real amps put a resistor (`100 Ω`–`1 kΩ`) in series with `G2`?**
  Because `G2` is a delicate wire mesh inside the tube. If `Vp` drops below the
  knee in real hardware, screen current surges and can overheat `G2` — a screen
  stopper resistor limits that current and suppresses oscillation.
- **Does `KOREN_PENTODE` model screen-current surge below the knee?**
  No — like Norman Koren's standard SPICE pentode model, `Ig2 = (1/KG2) * E1^EX`
  tracks `Vg2` and `Vg1` without surging when `Vp` dips below `KVB`.
- **Where can I see complete working pentode amplifiers?**
  Check out the checked-in [Single-Ended EL84 Amplifier](../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir)
  and the [Push-Pull EL34 HiFi Cookbook Recipe](../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md)!
