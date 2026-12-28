# Lab 7 Guide: Phase Splitters (Inverters) — Cathodyne vs. Long-Tailed Pair

[Open Interactive Lab 7](../interactive/tube-phase-splitter-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 6 Guide](tube-nfb-damping-junior-guide.md) · [Lab 8 Guide →](tube-power-supply-sag-junior-guide.md)

**In [Lab 2](tube-push-pull-junior-guide.md), you saw that a Push-Pull output
stage needs TWO opposite mirror-image inputs: when Tube A's grid swings UP
(`+20 V`), Tube B's grid MUST swing DOWN (`−20 V`) at the exact same instant.**

Your guitar or DAC only sends **ONE** signal wire! The circuit sitting right in
front of the power tubes that splits one signal into two opposite mirror images
is the **Phase Splitter** (also called a **Phase Inverter**). Almost every tube
amp ever built uses one of two classics: the **Cathodyne** or the **Long-Tailed
Pair (LTP)**.

> **Play while you read!** Open the offline
> [Lab 7 Interactive Animation](../interactive/tube-phase-splitter-lab.html) to
> watch the Cathodyne and Long-Tailed Pair split waves live, check their
> gray `Out A + Out B` sum-error line, and tune `R_tail` and `Rp2` to `0.0%`
> imbalance!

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

![Lab 7 plot showing balanced ±29 V Long-Tailed Pair outputs summing to 0 V on the left, and LTP balance error versus tail resistor for equal versus trimmed plate resistors on the right.](../figures/tube-lab-phase-splitter-plot.svg)

![Lab 7 side-by-side schematics of a single-triode Cathodyne phase splitter and a twin-triode Long-Tailed Pair differential phase inverter.](../figures/tube-lab-phase-splitter-diagram.svg)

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

---

## 4. Guided Exercises in Interactive Lab 7

Open [tube-phase-splitter-lab.html](../interactive/tube-phase-splitter-lab.html)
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
[tube-push-pull-hifi-amplifier.cir](../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/tube-push-pull-hifi-amplifier.cir).)*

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
