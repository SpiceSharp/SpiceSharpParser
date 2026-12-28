# Lab 1 Guide: How Self-Bias & Cathode Bypass Capacitors (`RK` / `CK`) Work

[Open Interactive Lab 1](../interactive/tube-self-bias-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [How Triodes Work](triode-junior-guide.md) · [Lab 2 Guide: Push-Pull →](tube-push-pull-junior-guide.md)

**If you look at beginner tube diagrams, you usually see a little `−1.5 V`
battery wired to the grid. Then you open a real amplifier schematic — and the
negative battery is gone!** Instead, the grid is tied straight to ground (`0 V`)
and a tiny resistor + capacitor (`RK` and `CK`) sit underneath the cathode.

This guide explains that clever trick in plain English so you can read, design,
and simulate real self-biased tube stages in `SpiceSharpParser`.

> **Play while you read!** Open the offline
> [Lab 1 Interactive Animation](../interactive/tube-self-bias-lab.html) to watch
> Cathode `K` lift automatically above ground, toggle `CK` ON/OFF, and see the
> bass shelf move in real time.

---

## 1. The Step-Stool Analogy (Where Did the Negative Battery Go?)

A vacuum tube does **not** care about absolute voltages relative to ground —
it only cares about the **difference** between its Grid and Cathode:

```text
Vgk  =  V(Grid) − V(Cathode)
```

Think of measuring height between two friends standing next to each other:
- **Old way (Fixed bias):** Keep Cathode at floor level (`0 V`) and dig a
  `1.32 V` pit for the Grid (`−1.32 V`). Result: Grid is `1.32 V` below Cathode.
- **Self-bias way (Step stool):** Leave Grid right on the floor (`0 V`) and let
  Cathode stand on a **`+1.32 V` step stool**! Result: Grid is *still*
  `1.32 V` below Cathode (`0 − 1.32 = −1.32 V`) — **with zero extra power
  supply!**

How do we build a `+1.32 V` step stool? Just put a resistor **`RK`** between
Cathode `K` and ground! As the tube's own resting current (`0.88 mA`) flows down
through `RK = 1.5 kΩ`, Ohm's law automatically lifts Cathode `K` to:

```text
Vk  =  Ip × RK  =  0.88 mA × 1.5 kΩ  =  +1.32 V   →   Vgk  =  −1.32 V!
```

Even better, **self-bias is self-stabilizing:** if a replacement tube tries to
draw too much current, `Vk` rises higher, making `Vgk` more negative and
automatically throttling the tube back down!

![Lab 1 schematic showing ECC83 self-bias with RG tying the grid to 0 V, RK lifting the cathode to +1.32 V, and CK bypassing AC to ground.](../figures/tube-lab-self-bias-diagram.svg)

---

## 2. What Does the Cathode Bypass Capacitor (`CK`) Do?

Adding `RK` solved DC bias, **but it introduced an AC side effect**:
- When a positive music wiggle enters Grid `G`, more current flows through the
  tube and through `RK`.
- That extra current lifts Cathode `K` **upward** in the exact same direction
  as the input wiggle!
- Because `K` chases `G` upward, the net `Vgk` wiggle shrinks by about half —
  which cuts voltage gain in half (`~61× → ~32×`), **and** cuts `H2` distortion
  dramatically (this is **local negative feedback**!).

Putting a **Cathode Bypass Capacitor (`CK`)** in parallel with `RK` gives you a
choice:
- **Remove `CK` (unbypassed):** Lower gain (`~32×`), super flat frequency
  response, and much cleaner sound (`H2` drops by ~`73%` at fixed input, or
  `50%` at matched output swing!).
- **Add a large `CK` (`22–47 µF`):** Acts as an AC short circuit straight to
  ground — locking `Vk` steady at `+1.32 V` DC so you get **full gain (`~61×`)**
  all the way down to `20 Hz`.
- **Add a small `CK` (`0.68–2.2 µF`):** Shorts treble and mids for full gain,
  but stops shorting deep bass — creating a deliberate **bass shelf** that
  guitar amp builders use to keep overdrive tight and punchy!

![Lab 1 self-bias plot comparing CK = 22 uF, CK = 1 uF bass shelf, and unbypassed RK frequency response on the left, and the gain versus H2 distortion tradeoff on the right.](../figures/tube-lab-self-bias-plot.svg)

---

## 3. Two 10-Second Design Rules

| What you want to pick | Simple rule of thumb | `ECC83` example |
| --- | --- | --- |
| **Cathode resistor `RK`** | `RK = |desired Vgk| ÷ desired Ip` | `1.32 V ÷ 0.88 mA = 1.5 kΩ` |
| **Bypass cap `CK` (full bass)** | `CK ≈ 1 ÷ (2π × 10 Hz × R_eff)` *(where `R_eff` ≈ `RK ∥ (1 / gm)`)* | `R_eff ≈ 730 Ω` → `CK ≈ 22 µF` |

---

## 4. Guided Exercises in Interactive Lab 1

Open [tube-self-bias-lab.html](../interactive/tube-self-bias-lab.html) and try
these four quick experiments:

1. **Watch automatic self-bias:** Click **Story 1**, then slowly drag `RK` from
   `0.47 kΩ` up to `4.7 kΩ`. Watch `Vk` climb and `Ip` drop — notice you never
   touched any grid battery!
2. **See local negative feedback:** Click **Story 2** (`CK` removed). Look at
   the orange Cathode `Vk` wave at the bottom — it wiggles right along with the
   input, cutting gain from `~61×` to `~32×` and slashing `H2`!
3. **Sculpt a guitar bass shelf:** Click **Story 3** (`CK = 1 µF`). Look at the
   Bode plot: full `35.5 dB` gain above `500 Hz`, gently shelving down to
   `30 dB` below `100 Hz`.
4. **Build a HiFi full-range stage:** Click **Story 4** (`CK = 47 µF`). Notice
   the bass corner drops below `5 Hz`, keeping gain ruler-flat down to `20 Hz`.

---

## 5. Run It Yourself in C# or SPICE

### C# Quickstart (`Program.cs`)

Verify automatic self-bias on an `ECC83` with zero negative grid supply:

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
var circuit = new Circuit(
    new VoltageSource("VB", "b", "0", 250.0),
    new Resistor("RP", "b", "p", 100_000.0),
    new Resistor("RG", "g", "0", 1_000_000.0), // Grid tied to 0 V!
    new Resistor("RK", "k", "0", 1_500.0));    // Step stool lifts K!
analog.AddEcc83(circuit, "X1", "p", "g", "k");

var op = new OP("op");
var vp = new RealVoltageExport(op, "p");
var vk = new RealVoltageExport(op, "k");
var ib = new RealPropertyExport(op, "VB", "i");

foreach (int _ in op.Run(circuit))
    Console.WriteLine($"Vp = {vp.Value:F1} V,  Vk = +{vk.Value:F2} V (Vgk = -{vk.Value:F2} V),  Ip = {-ib.Value * 1000:F2} mA");
```

**Expected output:**
```text
Vp = 162.1 V,  Vk = +1.32 V (Vgk = -1.32 V),  Ip = 0.88 mA
```

### Quick SPICE `.AC` Sweep (Compare `CK = 22 µF` vs. `CK = 1 µF`)

```spice
ECC83 cathode bypass cap comparison
.INCLUDE "standard-analog.lib"
.PARAM ckval=22u
VB b 0 250
RP b p 100k
VIN g 0 DC 0 AC 1
RK k 0 1.5k
CK k 0 {ckval}
X1 p g k ECC83
.STEP PARAM ckval LIST 1u 22u
.AC DEC 15 10 20k
.SAVE VM(p)
.END
```

---

## 6. Quick Junior FAQ

- **Why is there a `1 MΩ` resistor (`RG`) from Grid `G` to ground?**
  Without `RG`, Grid `G` would float with no DC reference to `0 V` (remember
  normal negative grids draw zero current!). `RG` gently pins DC at `0 V`
  without loading down your guitar or audio source.
- **Does `CK` change the DC resting point (`Vp`, `Vk`, `Ip`)?**
  **No!** Capacitors block DC completely, so `CK` is invisible at DC and only
  changes AC gain and bass response.
- **Where is this used in `SpiceSharpParser`'s real circuits?**
  Both [ecc83-12bh7a.cir](../../../circuits/vacuum-tubes/ecc83-12bh7a.cir)
  (unbypassed `1.5 kΩ` for clean HiFi feedback) and
  [ecc83-el84-single-ended.cir](../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir)
  (self-biased `ECC83` and `EL84`) use this exact technique!
