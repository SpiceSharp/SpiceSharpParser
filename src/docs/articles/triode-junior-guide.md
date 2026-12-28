# How Triodes Work — A Beginner's Visual & Animated Guide

[Animated Triode Lab](../interactive/triode-junior-animation.html) · [How Pentodes Work](pentode-junior-guide.md) · [18 Junior Circuit Labs](tube-circuits-junior-labs.md) · [Koren Beginner Guide](koren-tube-model-guide.md)

**The triode is the simplest amplifying vacuum tube ever invented — just three
electrodes inside a glass bulb (`P, G, K`).**
Yet from `ECC83` guitar preamps to `300B` audiophile power amps, those three
parts power almost every famous tube sound. This guide explains how triodes
work in plain English, with diagrams, plots, and an offline electron animation.

> **Watch it live!** Open the offline
> [Animated Triode Junior Lab](../interactive/triode-junior-animation.html)
> in your browser to watch glowing electrons bounce off cutoff, pulse cleanly
> in Class A, get captured by a positive grid, and flip any of the 7 built-in
> triodes between **Gain Stage** and **Cathode Follower** modes.

---

## 1. The 3 States of a Triode (Cutoff, Class A, and Overdrive)

Inside a triode (*tri* = 3 electrodes), electrons boil off a hot **Cathode
(`K`)**, fly through a nearby wire mesh called the **Grid (`G`)**, and land on
a high-voltage **Plate (`P`)**. Changing just the voltage on `G` moves the tube
through three distinct states:

![Three glass-tube cross-sections showing an ECC83 triode in Cutoff at -4 V, Class A Sweet Spot at -2 V, and Positive-Grid Overdrive at +1 V.](../figures/triode-how-it-works-diagram.svg)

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

---

## 3. One Triode, Two Classic Jobs: Gain Stage vs. Cathode Follower

Just like pentodes have three wiring modes, a triode has **two iconic circuits**
depending on which pin you take the output from:

![Side-by-side schematics comparing an inverting ECC83 common-cathode voltage amplifier against a non-inverting 12BH7A cathode follower buffer.](../figures/triode-circuits-schematic-diagram.svg)

![Two-panel comparison: ECC83 Common-Cathode Gain Stage on the left showing steep inverting -59x boost, and 12BH7A Cathode Follower on the right tracking Vin right-side-up at +0.93x.](../figures/triode-two-circuits-plot.svg)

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
[`ecc83-12bh7a.cir`](../../../circuits/vacuum-tubes/ecc83-12bh7a.cir)) is a
timeless HiFi recipe!

---

## 4. Meet All 7 Built-In Triodes (`ECC83` → `300B`)

All seven triodes in [`standard-analog.lib`](../../SpiceSharpParser.CustomComponents/Analog/Netlists/standard-analog.lib)
reveal the fundamental triode trade-off: **high voltage gain (`μ`) and low
internal resistance (`rp`) are opposites!**

![Two-panel comparison across all seven built-in triodes: local amplification factor μ with rp and Ip on the left, and bare CGP versus effective Miller input capacitance on the right.](../figures/triode-seven-tubes-plot.svg)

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

## 5. How `KOREN_TRIODE` Computes It in 4 Lines

All seven triodes share `KOREN_TRIODE` (`P, G, K`). In plain C#, the entire
plate-current formula is just 4 steps (see the
[Beginner's Koren Visual Guide](koren-tube-model-guide.md) and
[Koren Knob Playground](../interactive/koren-junior-playground.html) for the
full parameter breakdown):

```csharp
double x  = kp * (1.0 / mu + (vgk + vct) / Math.Sqrt(kvb + vpk * vpk));   // 1. ON/OFF score
double sp = Math.Log(1.0 + Math.Exp(Math.Min(30.0, x))) + Math.Max(x - 30.0, 0.0); // 2. Smooth ReLU
double e1 = Math.Max(vpk, 0.0) * sp / kp;                                 // 3. Effective volts
double ip = (2.0 / kg1) * Math.Pow(e1, ex);                               // 4. Plate current (A)
double ig = vgk > 0.0 ? ig1 * Math.Pow(vgk, 1.5) : 0.0;                   // + Grid diode when Vgk > 0
```

---

## 6. Try It Yourself in C# or SPICE (30-Second Quickstarts)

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

---

## 7. Quick Junior Triode FAQ

- **What is a "dual triode" (`ECC83`, `ECC82`, `ECC81`, `6SN7GT`, `12BH7A`, `ECC88`)?**
  Manufacturers often packed **two independent triodes** inside one glass bulb
  to save space. Each subcircuit in `SpiceSharpParser` models **one section** —
  just place two instances (`XA` and `XB`) to use both halves!
- **Why does `300B` need `−61 V` on its grid while `ECC83` only needs `−2 V`?**
  Look at `μ`! `ECC83` has `μ ≈ 100`, so `250 V / 100 = 2.5 V` of grid voltage
  already shuts it off. `300B` has `μ ≈ 3.9`, so at `300 V` plate voltage you
  need `300 / 3.9 ≈ 77 V` to shut it off (`−61 V` puts it right in Class A!).
- **Why do triodes sound "warm"?**
  Because triode curves gently spread wider at high current and squeeze closer
  near cutoff, producing mild even-order **2nd harmonic (`H2`, one octave up)**
  with almost zero harsh odd harmonics (`H3`).
- **When should I switch from a triode to a pentode?**
  When you need big speaker power (`10–100 W`) from a smaller grid swing or
  tiny Miller capacitance at high frequencies — see
  [How Pentodes Work](pentode-junior-guide.md) and the
  [300B Single-Ended Triode HiFi Cookbook](../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md)!
