# Lab 4 Guide: How Guitar Tube Overdrive & Passive Tone Stacks Work

[Open Interactive Lab 4](../interactive/tube-guitar-overdrive-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 3 Guide](tube-transformer-junior-guide.md) · [Lab 5 Guide: Coupling & Bandwidth →](tube-coupling-bandwidth-junior-guide.md)

**Why do electric guitarists still love 70-year-old `ECC83` (`12AX7`) preamp
tubes — and why does twisting the Bass, Mid, and Treble knobs on a tube amp
feel so different from a digital EQ?**

This guide breaks down the **two distinct ways a tube clips a wave** (warm
cutoff rounding vs. crunchy positive-grid clamping) and explains the classic
**passive FMV (Fender/Marshall/Vox) tone stack** in plain English.

> **Play while you read!** Open the offline
> [Lab 4 Interactive Amp Panel](../interactive/tube-guitar-overdrive-lab.html)
> to crank Gain from Clean → Blues Crunch → High-Gain Lead and watch the real
> 6-node passive tone stack scoop out `500 Hz` live!

---

## 1. Two Different Cushions: Warm Crunch vs. High-Gain Grit

When you drive an `ECC83` softly (`±0.2 V`), it stays right in the linear
middle of Class A and outputs a sparkling clean sine wave. As you turn the
**Gain** knob up, the wave runs into **two very different walls** on its two
halves:

1. **Bottom half — Soft Cutoff Rounding (`Vg < −2.5 V`):**
   Remember Koren's Softplus curve! As the grid swings negative toward cutoff,
   plate current tapers gently into a smooth curve instead of slamming into a
   hard corner. Because only one side rounds off gently, you get lots of
   **even 2nd-harmonic (`H2`, one octave up)** → **warm blues crunch**!
2. **Top half — Positive-Grid Diode Clamping (`Vg > 0 V`):**
   When the input wave swings above `0 V`, `ECC83`'s `BGRID` diode
   (`IG1 * Vgk^1.5`) wakes up and starts pulling current through the **grid
   stopper resistor (`R_grid`, typically `100–220 kΩ`)**!
   - Even if the previous stage pushes **`+3.0 V`**, the `220 kΩ` grid stopper
     drops **`2.91 V`** of it, clamping the actual grid pin right near
     **`+0.089 V`**!
   - That flat ceiling squares off the top half of the wave and unleashes
     strong **odd harmonics (`H3`, `H5`)** → thick, singing **high-gain lead**
     sustain!

![Lab 4 guitar lab plot showing ECC83 clean, blues crunch, and flat grid-diode lead clipping waveforms on the left, and exact Marshall/Fender passive FMV tone-stack curves with the 500 Hz mid-scoop on the right.](../figures/tube-lab-overdrive-tone-plot.svg)

![Lab 4 schematic showing an ECC83 grid-stopper overdrive stage feeding a 3-knob passive FMV guitar tone stack.](../figures/tube-lab-overdrive-tone-diagram.svg)

---

## 2. Why Do Guitar Tone Knobs Interact (and Scoop Out `500 Hz`)?

Look at the right panel above — that curve comes straight from solving the real
6-node Marshall/Fender passive RC tone stack (`33 kΩ` slope resistor, `470 pF`
treble cap, two `22 nF` bass/mid caps, and three passive potentiometers).

Three beginner surprises about passive tone stacks:
1. **They ALWAYS lose volume (~`−10 dB`):** Because there are no active chips
   inside, passive resistors and capacitors can only *subtract* frequencies —
   which is why guitar amps put an extra `ECC83` stage right before or after
   the tone stack to make up the loss!
2. **All three knobs affect each other:** Because Bass, Mid, and Treble share
   wires, turning **Mid** down also lowers the overall curve, and setting
   **Bass = 0, Mid = 0, Treble = 0** cuts almost all signal to silence!
3. **The iconic `~500 Hz` Mid-Scoop:** Setting `Bass = 8, Mid = 1, Treble = 8`
   carves a deep **`−19 dB` valley right around `500 Hz`** while keeping deep
   bass and crisp sparkle high — clearing sonic space for vocals and snare
   drums in a band mix!

---

![Voltage buildup diagram tracing a 50 mV guitar pickup through V1A clean boost, Volume/Bright, V1B crunch, V2A cold-clipper, V2B cathode follower, and the passive FMV tone stack.](../figures/tube-lab-guitar-rig-signal-flow-diagram.svg)

## 3. Guided Exercises in Interactive Lab 4

Open [tube-guitar-overdrive-lab.html](../interactive/tube-guitar-overdrive-lab.html)
and try:

1. **Sparkling Clean:** Click **Preset 1**. Watch the orange output wave trace
   almost directly over the dashed pure sine (`THD < 2%`).
2. **Warm Blues Crunch:** Click **Preset 2**. Look at the harmonic bars at the
   bottom right: **teal `H2`** rises tall while **orange `H3`** stays polite!
3. **High-Gain Lead:** Click **Preset 3**. Watch the flat top shelf form from
   positive-grid clamping across `R_grid = 220 kΩ` while orange **`H3` & `H5`**
   shoot upward! Try dragging `R_grid` down to `10 kΩ` and watch the diode
   clamping soften!
4. **Sculpt the Tone Stack:** Click **Preset 4 (`Scoop 8/1/8`)** to see the
   deep `500 Hz` valley, then push **Mid** up to `10` to watch the valley fill
   back in!

---

## 4. Run It Yourself in C# or SPICE

### C# Quickstart (`Program.cs`): Measure Grid-Diode Clamping Across `220 kΩ`!

See how `BGRID` inside `ECC83` clamps a `+3.0 V` overdrive pulse down to just
`+0.089 V` right at the grid pin:

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

foreach (double vSrc in new[] { -1.5, 0.0, 3.0 })
{
    var c = new Circuit(
        new VoltageSource("VP", "p", "0", 250.0),
        new VoltageSource("VSRC", "src", "0", vSrc),
        new Resistor("RG", "src", "g", 220_000.0)); // 220 kΩ grid stopper!
    analog.AddEcc83(c, "X1", "p", "g", "0");

    var op = new OP("op");
    var vg = new RealVoltageExport(op, "g");
    var ig = new RealPropertyExport(op, "VSRC", "i");
    foreach (int _ in op.Run(c))
        Console.WriteLine($"Vsrc = {vSrc,5:+0.0;-0.0} V  ->  Actual Grid Vg = {vg.Value,6:+0.000;-0.000} V  (Ig = {-ig.Value * 1e6,5:F1} µA)");
}
```

**Expected output:**
```text
Vsrc =  -1.5 V  ->  Actual Grid Vg = -1.500 V  (Ig =   0.0 µA)
Vsrc =  +0.0 V  ->  Actual Grid Vg = +0.000 V  (Ig =   0.0 µA)
Vsrc =  +3.0 V  ->  Actual Grid Vg = +0.089 V  (Ig =  13.2 µA)
```

### Quick SPICE `.FOUR` Overdrive Netlist

```spice
ECC83 grid-diode overdrive check
.INCLUDE "standard-analog.lib"
VB b 0 250
RP b p 100k
RG src g 220k
VIN src 0 DC -1.5 SIN(-1.5 2.2 1k)
X1 p g 0 ECC83
.TRAN 5u 4m 2m 5u
.FOUR 1k V(p)
.END
```

---

## 5. Quick Junior FAQ

- **Why do guitar preamps cascade 2, 3, or 4 `ECC83` stages in a row?**
  One `ECC83` gives `~60×` boost — enough to turn a `100 mV` guitar pickup into
  `~6 V`, which just kisses blues crunch on Stage 2. Adding Stage 3 & Stage 4
  drives Stage 4 with `> 50 V` of signal for ultra-saturated metal distortion!
- **What is "blocking distortion"?**
  When a strong positive grid pulse charges the coupling capacitor *before*
  `R_grid` via grid-diode current, that extra negative charge briefly shifts
  the tube's bias deeper into cutoff for a few milliseconds after a loud chord!
- **Does `ECC83` in `SpiceSharpParser` handle big positive overdrive safely?**
  Yes! Our `min(30, V(X,K))` overflow-safe Softplus splice keeps `ECC83`
  smooth and convergence-safe even past `+100 V` on the grid!
