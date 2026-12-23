# A Beginner's Visual Guide to the Koren Vacuum-Tube Model

[Interactive Junior Playground](../interactive/koren-junior-playground.html) · [How Triodes Work](triode-junior-guide.md) · [How Pentodes Work](pentode-junior-guide.md) · [11 Junior Circuit Labs](tube-circuits-junior-labs.md) · [12-Tube Explorer](../interactive/vacuum-tubes-explorer.html)

**Never touched a vacuum tube or SPICE before? You are in the right place.**
You do not need an electrical engineering degree or calculus to understand how
tubes work or how `SpiceSharpParser` models them. If you understand basic code
(`if`, `Math.Max`, functions) and Ohm's law (`V = I × R`), you already know
enough to follow every picture and line of code on this page.

> **Hands-on learner?** Open the offline
> [Koren Junior Interactive Playground](../interactive/koren-junior-playground.html)
> in your browser while you read — drag any knob (`MU`, `KG1`, `KP`, `Vg`),
> complete the 5 guided missions, and watch the math and amplified audio wave
> react live!

---

## 1. 60-Second Tube Dictionary (No Jargon!)

Tube datasheets and circuit guides reuse a handful of short words. Here is
what every single one means in everyday English:

| Term | Symbol | Plain-English meaning |
| --- | --- | --- |
| **Cathode** | `K` | Heated metal strip that boils off electrons (the source of the stream). |
| **Plate (Anode)** | `P`, `Va`, `Vp` | Positive metal plate that pulls electrons across the vacuum. |
| **Control Grid** | `G`, `G1`, `Vg` | Wire mesh sitting right next to `K` — acts like a faucet handle. |
| **Screen Grid** | `G2`, `Vg2` | Second wire mesh *(pentodes only)* held at high voltage to shield `K` from `P`. |
| **B+ supply** | `B+` | The main high-voltage DC power supply (often `250 V`–`350 V`). |
| **Bias / Q-point** | `Vg0`, `Q` | The tube's quiet resting state when no music is playing. |
| **Cutoff** | — | Grid is so negative that the electron faucet shuts off (`Ip ≈ 0`). |
| **Load line** | `Rp`, `RL` | Just a straight Ohm's-law line (`Ip = (B+ − Vp) / Rp`) set by the resistor above the plate. |
| **Amplification factor** | `μ`, `MU` | How many plate volts are canceled by `1 V` on the grid (max voltage leverage). |
| **Transconductance** | `gm` (`mS`) | How sensitive plate current is to a tiny wiggle on the grid (`mA per volt`). |
| **Plate resistance** | `rp` (`kΩ`) | How much the tube resists plate-voltage changes (pentodes have huge `rp`). |
| **Harmonics** | `H2`, `H3` | Extra musical overtones added by gentle curve bending (`H2` = octave / "warm"; `H3` = crunch / "buzzy"). |

---

## 2. What happens inside a vacuum tube? (The Faucet Analogy)

Think of a vacuum tube as a **voltage-controlled electron faucet** sealed inside
a glass bulb with all the air pumped out:

1. **Cathode (`K`)** gets warm and releases a cloud of free electrons.
2. **Plate (`P`)** sits at a high positive voltage (like `+250 V`) and **pulls**
   electrons upward. That stream is the **plate current `Ip`**.
3. **Control grid (`G`)** sits **very close to the cathode**. Making `G`
   negative (like `−2 V`) **pushes** electrons back and pinches the stream.

Because the grid is much closer to the cathode than the plate is, it has huge
leverage: **`1 V` on the grid counts as much as `MU` volts on the plate.**

> **Quick mental check (`ECC83` where `MU ≈ 100`):**
> `+250 V` on the plate has about the same pull as `+2.5 V` on the grid.
> - Put **`−2 V`** on the grid → `+2.5 − 2.0 = +0.5 V` net pull → **tube is ON** (electrons flow).
> - Put **`−4 V`** on the grid → `+2.5 − 4.0 = −1.5 V` net push → **tube is OFF** (cutoff).

![Diagram comparing the electrodes inside a triode and a pentode alongside the 4-step Koren calculation pipeline with ECC83 numbers.](../figures/koren-tube-analogy-diagram.svg)

---

## 3. How a tube turns a tiny music wiggle into a giant signal

Before looking at equations, see **why** people build circuits with tubes.
Connect just **three parts**:

1. A `250 V` power supply (`B+`),
2. A `100 kΩ` plate resistor (`Rp`) connected between `B+` and the plate `P`,
3. One `ECC83` tube with its cathode at `0 V`.

Now Ohm's law forces the plate voltage to follow one simple rule:

```text
Vp = 250 V − (Ip × 100 kΩ)
```

Draw that straight line on top of the tube's curves — that straight orange line
is all a **DC Load Line** is! Because both the resistor and the tube carry the
exact same current, the circuit's operating dot can **only slide along that
straight orange line**:

![Three-panel amplifier story showing the ECC83 DC load line and Q-point on the left, a tiny ±0.5 V grid input wave on the top right, and a giant 58.8 Vpp inverted plate output wave with gentle H2 asymmetry on the bottom right.](../figures/koren-amplifier-story-plot.svg)

Watch what happens when a tiny `±0.5 V` music tone wiggles the grid around
`−1.5 V`:

- **Resting (no signal):** `Vg = −1.5 V` → `Ip = 0.78 mA` → resistor drops
  `78 V` → plate sits at **`172.3 V`** (the orange **Q-point**).
- **Input goes UP (`−1.0 V`):** tube opens wider (`1.09 mA`) → resistor drops
  `109 V` → plate plunges **DOWN** to **`141.5 V`** (`−30.8 V`).
- **Input goes DOWN (`−2.0 V`):** tube pinches tighter (`0.50 mA`) → resistor
  drops `50 V` → plate rises **UP** to **`200.3 V`** (`+28.0 V`).

Two beginner "aha!" moments happen right in that picture:

1. **Why is the output upside down (inverted)?** Higher grid voltage lets *more*
   current flow through `Rp`, which creates a *larger* voltage drop across `Rp`,
   pulling `Vp` *down*.
2. **Why do people say tubes sound "warm"?** Look at the two halves: the bottom
   swings `−30.8 V`, while the top swings `+28.0 V` (slightly gentler because the
   tube curves squeeze together near cutoff). That mild lopsidedness adds a
   soft **2nd harmonic (`H2 ≈ 2.4%`, one musical octave up)** instead of harsh
   flat-top clipping!

---

## 4. Meet all 12 built-in tubes (Which one should I pick?)

`SpiceSharpParser` ships with **12 ready-to-use tubes** in
[`standard-analog.lib`](../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib).
You don't need to memorize model numbers — every tube falls into one of
**three simple jobs**:

![Beginner's visual roster of all 12 built-in SpiceSharpParser tubes grouped into preamps, drivers, and speaker power tubes with Class A plate current bars.](../figures/koren-tube-family-map-diagram.svg)

- **Need big voltage gain from a tiny signal (mic, guitar, turntable)?** Pick a
  **Preamp** (`ECC83` for maximum gain, `ECC88` for low-noise low-voltage).
- **Need to feed a heavy load cleanly without much distortion?** Pick a
  **Driver** (`ECC82`, `6SN7GT`, or `12BH7A`).
- **Need real current to drive an output transformer & speaker?** Pick a
  **Power Tube** (`EL84` or `6V6GT` for small amps, `EL34` / `6L6GC` / `KT88`
  for big amps, or `300B` for classic audiophile triode sound).

---

## 5. From the 1930s 2-line model to Koren's Softplus

Long before SPICE existed, textbooks modeled a triode in just two lines of code
(the **Child–Langmuir 3/2 law**):

```csharp
// Classic 1930s textbook triode (simple, but has a sharp corner at 0)
double effectiveVolts = vp / mu + vg;
double ip = k * Math.Pow(Math.Max(effectiveVolts, 0.0), 1.5);
```

This gets the basic physics right, **but it fails in two ways**:

1. **Hard kink at zero breaks SPICE.** Right at `0`, `Math.Max(x, 0)` jumps
   abruptly from flat (`0`) to sloped. SPICE uses [Newton's method](solver/newton.md)
   to walk along slopes — sudden cliffs can make the solver bounce or stall.
2. **Real glass tubes don't shut off like a light switch.** Near cutoff, real
   tube current curves smoothly down into tiny microamps instead of slamming
   into a brick wall at `0`.

In 1996, Norman Koren kept the same structure and replaced the sharp
`max(x, 0)` with a smooth function that machine-learning developers call
**Softplus**:

```text
softplus(x) = ln(1 + exp(x))
```

Try plugging three numbers into `softplus(x)`:

| Input `x` | Sharp `max(x, 0)` | Smooth `ln(1 + exp(x))` | What the tube is doing |
| ---: | ---: | ---: | --- |
| `+5` | `5.000` | `5.007` | Clearly **ON** (almost identical to `x`) |
| `0` | `0.000` | `0.693` | Right at the **cutoff knee** (rounded!) |
| `−5` | `0.000` | `0.0067` | Almost **OFF** (gentle positive tail, never `< 0`) |

![Two-panel comparison: sharp max(x, 0) versus smooth Softplus on the left, and the 1930s textbook curve versus Koren's ECC83 curve on the right.](../figures/koren-softplus-plot.svg)

### The clever cancellation trick (`KP`)

In Koren's pipeline:
1. Step 1 multiplies by `KP` to get the ON/OFF score `x`.
2. Step 2 passes `x` through `softplus(x)`.
3. Step 3 **divides right back by `KP`** (`E1 = Vp * softplus(x) / KP`).

Why multiply by `KP` and then immediately divide by `KP`? Because when the tube
is clearly **ON**, `softplus(x) ≈ x`, so **the two `KP`s cancel out** and you
get right back to `Vp / MU + Vg + VCT`! Only near `x ≈ 0` (cutoff) does `KP`
matter — making `KP` a clean **"cutoff corner roundness"** knob.

---

## 6. C# vs. SPICE Rosetta Stone (`KOREN_TRIODE`)

Now that you know every piece, here is the exact `KOREN_TRIODE` calculation in
normal C# code — zero mystery!

```csharp
// Exact equivalent of KOREN_TRIODE in standard-analog.lib
double ComputeTriodePlateCurrent(
    double vp, double vg, double vk,
    double mu = 105.6, double ex = 1.356, double kg1 = 1381.0,
    double kp = 665.0, double kvb = 3288.0, double vct = 0.421)
{
    double vpk = vp - vk;   // All voltages are measured relative to cathode K
    double vgk = vg - vk;

    // Step 1 (SPICE line BX): dimensionless ON/OFF score
    double denom = Math.Sqrt(kvb + vpk * vpk);
    double x = kp * (1.0 / mu + (vgk + vct) / denom);

    // Step 2 (inside BPLATE): overflow-safe Softplus ≈ ln(1 + exp(x))
    double sp = Math.Log(1.0 + Math.Exp(Math.Min(30.0, x))) + Math.Max(x - 30.0, 0.0);

    // Step 3 (inside BPLATE): smooth effective control voltage E1 (volts)
    double e1 = Math.Max(vpk, 0.0) * sp / kp;

    // Step 4 (inside BPLATE): Child-Langmuir power law → plate current (amps)
    return (2.0 / kg1) * Math.Pow(e1, ex);
}
```

Now read the actual SPICE lines in
[`standard-analog.lib`](../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib#L54-L67)
side-by-side with that C# method:

| Line in `standard-analog.lib` | Plain-English meaning |
| --- | --- |
| `BX X K V={KP*(1/MU+(V(G,K)+VCT)*(KVB+V(P,K)*V(P,K))**(-0.5))}` | Computes Step 1 (`x`) and stores it on helper node `X`. `**(-0.5)` is just `1 / sqrt(...)`. |
| `BPLATE P K I={2/KG1*(max(V(P,K),0)/KP*(log(1+exp(min(30,V(X,K))))+max(V(X,K)-30,0)))**EX}` | Runs Steps 2, 3, and 4 to drive plate current from `P` to `K`. `max(V(P,K),0)` blocks reverse current if `Vp < Vk`. |
| `BGRID G K I={IG1*max(V(G,K),0)**1.5}` | If the grid goes **positive** (`Vg > Vk`), it acts like a small diode and steals current. At normal negative bias (`Vg <= Vk`), this is `0`. |
| `RPK P K 1T` and `RGK G K 1T` | Invisible `1 TΩ` (`10¹² Ω`) safety resistors so SPICE never hits a floating node when the tube is off. |
| `CGK`, `CGP`, `CPK` | Tiny real-world capacitors (`~0.3–15 pF`) between the metal plates inside the glass bulb. |

### Trace real `ECC83` numbers by hand

Plug `ECC83`'s datasheet operating point (`Vpk = 250 V`, `Vgk = −2 V`) into the
C# function:

1. `denom = sqrt(3288 + 250²) = 256.5 V` *(slightly softened `250 V`)*
2. `x = 665 * (1/105.6 + (−2 + 0.421) / 256.5) = +2.20` *(positive → ON)*
3. `sp = ln(1 + exp(2.20)) = 2.31` *(slightly above `2.20`)*
4. `e1 = 250 * 2.31 / 665 = 0.868 V`
5. `ip = (2 / 1381) * 0.868^1.356 = 0.001195 A` = **`1.195 mA`** *(Philips datasheet: `1.20 mA`)*

Push the grid down to `Vgk = −4 V`:
- `x = −2.98`, `sp = 0.0495`, `e1 = 0.0186 V`, `ip = 6.5 µA` — a smooth cutoff
  tail.

---

## 7. Turn one knob at a time (Visual Parameter Guide)

Each mini-plot below starts with the default `ECC83` (teal curve) and turns
**only one knob** — lower (slate dashed) vs. higher (orange):

![Six-panel chart on ECC83 showing the individual effect of varying MU, KG1, EX, KP, KVB, and VCT one at a time.](../figures/koren-triode-knobs-plot.svg)

| Knob | Plain-English job | Watch out for… |
| --- | --- | --- |
| `MU` | Grid leverage (amplification factor) | Higher `MU` makes the grid stronger, so a smaller negative grid voltage shuts the tube off sooner. |
| `KG1` | Overall current **divider** | **Classic gotcha:** `KG1` is in the denominator (`2 / KG1`), so **doubling `KG1` cuts current in half!** |
| `EX` | Power-law bend (usually `1.15–1.7`) | Higher `EX` curves more steeply upward at higher current. |
| `KP` | Cutoff-knee sharpness | Lower `KP` makes a wide, lazy cutoff tail; higher `KP` snaps sharply into cutoff. |
| `KVB` | Low-voltage curve softener | In triodes, higher `KVB` lifts and softens the low-`Vp` curves. |
| `VCT` | Horizontal shift (contact potential) | Slides the entire curve left (`VCT > 0`) or right (`VCT < 0`). |
| `IG1` | Positive-grid diode current at `+1 V` | Set `IG1=0` to disable grid current completely. |
| `CGK`, `CGP`, `CPK` | Interelectrode capacitances | Only matter for AC / high-frequency speed (especially `CGP` via Miller effect). |

---

## 8. Pentodes (`EL84`, `EL34`, `6L6GC`, `6V6GT`, `KT88`): just two extra ideas!

> **Want the full animated pentode story?** Read
> [How Pentodes Work — A Beginner's Visual & Animated Guide](pentode-junior-guide.md)
> or watch live electrons fly through `G1`, `G2`, and `G3` in the offline
> [Animated Pentode Junior Lab](../interactive/pentode-junior-animation.html).

A power pentode inserts a second wire mesh — the **screen grid (`G2`)** —
between `G1` and `P`, and holds `G2` at a steady high voltage (like `+250 V`).
That changes the triode code in only **two places**:

```csharp
// Exact equivalent of KOREN_PENTODE in standard-analog.lib
(double ip, double ig2) ComputePentodeCurrents(
    double vp, double vg2, double vg1, double vk,
    double mu = 10.8, double ex = 1.296, double kg1 = 650.0, double kg2 = 1629.0,
    double kp = 114.0, double kvb = 58.9, double vct = 2.1)
{
    double vpk = vp - vk, vg2k = vg2 - vk, vg1k = vg1 - vk;

    // IDEA 1: Screen voltage Vg2k (not Vpk!) accelerates electrons past G1
    double x = kp * (1.0 / mu
        + vg1k / Math.Sqrt(1.0 + vg2k * vg2k)
        + vct * vg2k / (1.0 + kvb * kvb + vg2k * vg2k));
    double sp = Math.Log(1.0 + Math.Exp(Math.Min(30.0, x))) + Math.Max(x - 30.0, 0.0);
    double e1 = Math.Max(vg2k, 0.0) * sp / kp;
    double stream = Math.Pow(Math.Max(e1, 0.0), ex);

    // IDEA 2: Plate collects via atan(Vp / KVB); screen grabs a fixed slice
    double ip  = (2.0 / kg1) * stream * Math.Atan(Math.Max(vpk, 0.0) / kvb);
    double ig2 = (1.0 / kg2) * stream;
    return (ip, ig2);
}
```

1. **The screen (`G2`) replaces the plate (`P`) as the accelerator.** Because
   `G2` sits right in front of `K`, the cathode barely feels the plate — so `E1`
   depends on `Vg2k`, not `Vpk`.
2. **The plate collects electrons through `atan(Vp / KVB)`.** Below `KVB` (the
   **knee**), `atan` rises steeply; once `Vp >> KVB`, `atan` flattens near
   `π/2 ≈ 1.57`, creating the famous **flat pentode plateau**.

![Two-panel pentode plot: atan(Vp / KVB) collector curve on the left, and EL34 pentode mode versus triode-strapped mode intersecting at 250 V on the right.](../figures/koren-pentode-plot.svg)

Look at the right panel: wiring `G2` to `250 V` produces a flat plateau, while
wiring `G2` straight to `P` (**triode-strapped**) tilts it right back into a
sloping triode curve — and **both cross at `(250 V, 99.3 mA)`**!

---

## 9. Two sneaky SPICE bugs our library prevents

If you compare [`standard-analog.lib`](../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib)
with old web netlists, you will notice three extra engineering safeguards:

![Two-panel safeguard plot: derivative continuity at x = 30 for min(30, x) versus min(x, 30) on the left, and EL34 low-screen-voltage cutoff cleanup on the right.](../figures/koren-safety-tricks-plot.svg)

1. **`min(30, V(X,K))` + `max(V(X,K) - 30, 0)` (with `30` first!):**
   Without a cap, heavy grid overdrive drives `x > 709` and `exp(x)` overflows
   to `Infinity` (`NaN`). Above `x = 30`, `ln(1 + exp(x))` already equals `x` to
   13 digits, so switching to a straight line is exact and safe. Putting `30`
   **first** prevents a subtle tie bug right at `x = 30` where `min(x, 30)`
   would drop the derivative to `0` (orange spike above).
2. **Split `VCT * Vg2 / (1 + KVB² + Vg2²)` in `KOREN_PENTODE`:**
   In naive pentode netlists, `VCT / sqrt(1 + Vg2²)` leaks `7.1 mA` on an `EL34`
   at `Vg2 = 10 V` even when it should be cut off! Splitting `VCT` matches
   `VCT / Vg2` at normal screen voltages (`180–400 V`) and fades cleanly to `0`
   near `Vg2 = 0 V`.
3. **`**(-0.5)` instead of `/ sqrt(...)`:**
   Keeps `SpiceSharpBehavioral 3.2.0` symbolic derivatives exact for `.AC` gain
   and Newton convergence even when the cathode sits above ground.

---

## 10. Try it yourself in C# or SPICE (30-Second Quickstarts)

### C# Quickstart (Zero SPICE text needed!)

In a [console project](intro.md#installation) with `SpiceSharpParser.CustomComponents`
installed, drop this into `Program.cs` to simulate the `ECC83` amplifier from
Section 3:

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

// Build the exact 3-part amplifier: 250 V supply + 100 kΩ resistor + ECC83 tube
foreach (double vg in new[] { -2.0, -1.5, -1.0 })
{
    var circuit = new Circuit(
        new VoltageSource("VB", "bplus", "0", 250.0),
        new Resistor("RP", "bplus", "plate", 100_000.0),
        new VoltageSource("VG", "grid", "0", vg));
    analog.AddEcc83(circuit, "X1", "plate", "grid", "0");

    var op = new OP("op");
    var vp = new RealVoltageExport(op, "plate");
    var ib = new RealPropertyExport(op, "VB", "i");

    foreach (int _ in op.Run(circuit))
        Console.WriteLine($"Vg = {vg,5:F1} V  ->  Vp = {vp.Value,6:F1} V,  Ip = {-ib.Value * 1000:F2} mA");
}
```

**Expected console output:**
```text
Vg =  -2.0 V  ->  Vp =  200.3 V,  Ip = 0.50 mA
Vg =  -1.5 V  ->  Vp =  172.3 V,  Ip = 0.78 mA
Vg =  -1.0 V  ->  Vp =  141.5 V,  Ip = 1.09 mA
```

Notice that moving `Vg` by `1.0 V` (from `−2.0 V` to `−1.0 V`) swung `Vp` by
**`−58.8 V`** — that's `58.8×` inverting voltage gain in 20 lines of C#!

### Three quick SPICE netlist experiments

#### Experiment 1: Verify the `ECC83` hand calculation

```spice
ECC83 hand-calculation check
.INCLUDE "standard-analog.lib"
VP p 0 250
VG g 0 -2
X1 p g 0 ECC83
.OP
.SAVE I(VP)
.END
```

**Expected:** `I(VP) ≈ −1.195 mA` (negative because current leaves the `+` pin
of `VP` into the plate).

#### Experiment 2: Test the `KG1` gotcha with `.STEP PARAM`

```spice
Sweep KG1 on ECC83
.INCLUDE "standard-analog.lib"
.PARAM scale=1
VP p 0 250
VG g 0 -2
X1 p g 0 ECC83 KG1={1381*scale}
.STEP PARAM scale LIST 0.5 1 2
.OP
.SAVE I(VP)
.END
```

**Expected:** `scale=0.5` doubles current (`2.39 mA`), `scale=1` gives
`1.195 mA`, and `scale=2` halves current (`0.597 mA`).

#### Experiment 3: Wire `EL34` as a pentode vs. a triode

```spice
EL34 pentode vs triode at 250 V
.INCLUDE "standard-analog.lib"
VP1 p1 0 250
VS1 s1 0 250
VG1 g1 0 -13.5
XPENT p1 s1 g1 0 EL34
VP2 p2 0 250
VG2 g2 0 -13.5
XTRI p2 p2 g2 0 EL34
.OP
.SAVE I(VP1) I(VS1) I(VP2)
.END
```

**Expected:** Both tubes run at `Vp = Vg2 = 250 V`, so `I(VP1) = −99.3 mA`,
`I(VS1) = −14.8 mA`, and `I(VP2)` carries both combined (`−114.1 mA`). Change
`VP1` and `VP2` from `250` to `300`: the pentode plate barely moves
(`−102.1 mA`), while the triode-strapped total jumps to `−180.7 mA`
(`157.8 mA` plate + `22.9 mA` screen)!

---

## 11. Quick Junior FAQ

- **Why is `I(VP)` negative in SPICE?**
  SPICE counts current as positive when flowing *into* a voltage source's `+`
  pin. A power supply *delivers* current out of its `+` pin into the tube, so
  `I(VP) = −Ip`.
- **Why does `BPLATE` say `2 / KG1` instead of `1 / KG1`?**
  Historical SPICE compatibility. Koren's 1996 formula added two power terms
  (`PWR + PWRS`) to zero out negative numbers, giving `2 * E1^EX` when positive.
  Keeping `2` means standard published `KG1` numbers drop straight in.
- **Where are the heater (filament) pins?**
  The model assumes the tube is already warmed up to operating temperature, so
  heater pins are omitted to keep circuits simple and fast.
- **What happens if `Vg` goes positive (`Vg > 0`)?**
  Plate current keeps rising smoothly (overflow-safe via the `x = 30` splice),
  and `BGRID` turns on so the grid draws diode current `IG1 * Vgk^1.5`.
- **Where should I go next?**
  Play with the sliders in the
  [Koren Junior Playground](../interactive/koren-junior-playground.html),
  explore all 12 tubes and animations in the
  [Full Interactive Explorer](../interactive/vacuum-tubes-explorer.html), or
  browse complete HiFi circuits in
  [Analog Special-Function Subcircuit Library](analog-subcircuits.md#vacuum-triodes).
