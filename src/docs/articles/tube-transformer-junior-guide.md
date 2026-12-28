# Lab 3 Guide: How Output Transformers & Speaker Matching Work

[Open Interactive Lab 3](../interactive/tube-transformer-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 2 Guide](tube-push-pull-junior-guide.md) · [Lab 4 Guide: Overdrive & Tone →](tube-guitar-overdrive-junior-guide.md)

**Have you ever wondered why every vacuum-tube amplifier has a big heavy block
of iron and copper sitting right between the power tubes and the speaker jack?**
Try connecting an `8 Ω` speaker straight to an `EL84` plate in SPICE and you'll
get barely **`0.014 W`** — quieter than a pair of earbuds! Add an output
transformer and the exact same tube jumps **340× louder** to **`4.8 W`**!

This guide explains *why* tubes need an output transformer, the simple **`N²`**
impedance rule, how to model transformers cleanly in `SpiceSharpParser`, and
how to hunt the famous `EL34` `H2` distortion null.

> **Play while you read!** Open the offline
> [Lab 3 Interactive Animation](../interactive/tube-transformer-lab.html) to
> drag turns ratio `N` from `1:1` to `34:1`, watch the load line pivot live,
> and see the speaker cone vibrate at real output wattage.

---

## 1. The Bicycle Gearbox Analogy

Think of a bicycle climbing a steep hill:
- **A vacuum tube (`EL84`, `EL34`, `300B`)** is a lightweight high-speed rider:
  it loves spinning fast with light pedal force (**high voltage ~`200–400 V`**,
  **small current ~`50–100 mA`**).
- **An `8 Ω` loudspeaker** is a steep, heavy hill: it wants massive pushing
  force at low speed (**small voltage ~`6 V`**, **big current ~`0.75–2 A`**!).

If you connect the tube directly to an `8 Ω` speaker (`N = 1`), it's like
trying to climb a mountain in 21st gear:
- The tube pushes its maximum `±50 mA` through `8 Ω`, producing only
  `0.05 A × 8 Ω = 0.4 V`!
- Power = `0.5 × 0.4 V × 0.05 A = 0.01 W` — almost **zero** sound!

An **Output Transformer** is literally an **electrical gearbox** with **`N`**
times as many wire turns on the tube side (primary) as on the speaker side
(secondary)!

![Lab 3 schematic showing a single-ended EL84 plate driving an 8-ohm speaker through an N-to-1 output transformer gearbox (Zp = N^2 * 8 ohms).](../figures/tube-lab-transformer-diagram.svg)

---

## 2. The Three Golden Transformer Rules (`N` and `N²`)

For an ideal transformer with turns ratio **`N = N_primary ÷ N_secondary`**:

| Quantity | Tube side → Speaker side | `EL84` example (`N = 25.5 : 1`) |
| --- | --- | --- |
| **Voltage** | Divides by `N` (`V_spk = V_plate ÷ N`) | `145 Vrms` → **`5.7 Vrms`** |
| **Current** | Multiplies by `N` (`I_spk = I_plate × N`) | `28 mArms` → **`0.71 Arms`** |
| **Impedance** | Multiplies by **`N²`** (`Z_primary = N² × R_speaker`) | `8 Ω` looks like **`25.5² × 8 = 5.2 kΩ`**! |

Notice **why impedance scales by `N²` (squared!)**:
Ohm's law says `Z = V / I`. Since the primary has **`N` times more voltage** AND
**`N` times less current**, `V_pri / I_pri = (N·V_sec) / (I_sec / N) = N² × (V_sec / I_sec) = N² × R_speaker`!

![Lab 3 transformer plot showing EL84 load lines for direct 8 ohm, 2 kOhm, and 5.2 kOhm on the left, and EL34 output power and H2 null at 1.45 kOhm versus reflected load on the right.](../figures/tube-lab-transformer-plot.svg)

Look at the left panel above for an `EL84`:
- **Direct `8 Ω` (`N = 1`, orange vertical line):** Barely budges in voltage (`0.9 Vpp`) → **`0.014 W`**.
- **Matched `5.2 kΩ` (`N = 25.5`, teal line):** Swings all the way from `~40 V` up past `400 V` → **`4.8 W`** (**344× more power** from the same tube!).

---

## 3. The Famous `EL34` `H2` Distortion Null (`~1.45 kΩ`)

Look closely at the dashed orange **`H2 %`** curve in the right panel above for
a single-ended `EL34`:
- At **low load (`< 1.45 kΩ`)**, the load line stays well above the pentode
  knee, so gentle cutoff spacing creates one direction of asymmetry (`H2` at `0°` phase).
- At **high load (`> 1.45 kΩ`)**, the top end of the load line crashes hard
  into the `~60 V` pentode knee, squashing the opposite half-wave (`H2` flips `180°`!).
- Right at **`Zp ≈ 1.45 kΩ` (`N ≈ 13.5`)**, both curvatures balance each other
  out and **`H2` plunges straight through a razor-sharp null near `0%`!**

---

## 4. How to Model an Output Transformer in SPICE

In `SpiceSharpParser`, you build a transformer with **two inductors (`LPRI`,
`LSEC`)** linked by one **mutual coupling line (`K1`)**. Because inductance
scales with **`N²`** (the exact same `N²` rule!), setting the turns ratio is a
one-liner:

```text
L_sec  =  L_pri ÷ N²
Example (EL84, 5.2 kΩ : 8 Ω -> N² = 650):  L_pri = 15 H  ->  L_sec = 15 ÷ 650 = 23.08 mH!
```

```spice
EL84 single-ended output transformer (5.2 kΩ : 8 Ω)
.INCLUDE "standard-analog.lib"
VB b 0 250
VS s 0 250
VG g 0 DC -7.3 SIN(-7.3 5.5 1k)
X1 p s g 0 EL84
LPRI b p 15
LSEC spk 0 23.08m
K1 LPRI LSEC 0.998
RSPK spk 0 8
.TRAN 5u 4m 2m 5u
.FOUR 1k V(spk)
.END
```

---

## 5. Guided Exercises in Interactive Lab 3

Open [tube-transformer-lab.html](../interactive/tube-transformer-lab.html) and try:

1. **See the direct-8 Ω disaster:** Click **Story 1** (`N = 1`). Notice the
   vertical load line, motionless speaker cone, and `~14 mW` power readout.
2. **Match an `EL84`:** Click **Story 2** (`N = 25.5`). Slowly drag `N` down
   and up and watch the load line pivot around `(250 V, 48.2 mA)` while output
   watts climb toward `~5 W`!
3. **Hunt the `EL34` `H2` null:** Click **Story 3** (`EL34`, `N = 13.5`). Fine-tune
   `N` between `12` and `15` and watch the orange dot dive right into the bottom
   of the `H2` V-valley!
4. **Compare `4 Ω` vs. `16 Ω` speakers:** Click the `4 Ω`, `8 Ω`, and `16 Ω`
   speaker buttons without changing `N` — watch `Zp` halve or double! That's
   why real tube amps have separate `4 Ω / 8 Ω / 16 Ω` taps on the back!

---

## 6. Run It Yourself in C# (`Program.cs`)

Compare `EL84` speaker voltage with `N = 1` (direct `8 Ω`) vs. `N = 25.5`
(`5.2 kΩ` matched) using a `1 kHz` AC sweep:

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

foreach (var (name, lSec) in new[] { ("Direct 8 Ω (N=1)   ", 15.0), ("Matched 5.2k (25.5)", 15.0 / 650.0) })
{
    var c = new Circuit(
        new VoltageSource("VB", "b", "0", 250.0),
        new VoltageSource("VS", "s", "0", 250.0),
        new VoltageSource("VG", "g", "0", -7.3).SetParameter("acmag", 1.0),
        new Inductor("LPRI", "b", "p", 15.0),
        new Inductor("LSEC", "spk", "0", lSec),
        new MutualInductance("K1", "LPRI", "LSEC", 0.998),
        new Resistor("RSPK", "spk", "0", 8.0));
    analog.AddEl84(c, "X1", "p", "s", "g", "0");

    var ac = new AC("ac", new LinearSweep(1000.0, 1000.0, 1));
    var vSpk = new ComplexVoltageExport(ac, "spk");
    double vMag = 0;
    foreach (int _ in ac.Run(c)) vMag = vSpk.Value.Magnitude;
    Console.WriteLine($"{name} -> Speaker @ 1 Vrms in: {vMag:F3} Vrms ({vMag * vMag / 8.0:F4} W)");
}
```

---

## 7. Quick Junior FAQ

- **Why should you NEVER run a real tube amp without a speaker plugged in?**
  If `RSPK` is disconnected (`∞ Ω`), the load line lays flat horizontal and the
  inductive kick across `LPRI` can spike to **thousands of volts**, arcing
  inside the tube socket or output transformer!
- **Why is `K1` set to `0.998` instead of `1.0`?**
  Real iron transformers have a tiny bit of leakage inductance (`~0.2%`). Using
  `0.995–0.999` is both more realistic and easier for SPICE solvers than `1.0`.
- **Want to go deeper into real iron parasitics & Power Transformers?**
  Continue to [Lab 19: Output & Power Transformers](tube-output-power-transformer-junior-guide.md)
  for primary-inductance bass cutoff, leakage interleaving, SE air gaps,
  `4/8/16 Ω` taps, and full Power Transformer `VA` + heater + `50/60 Hz` sizing!
- **Where can I see a full transformer-coupled amplifier in this repo?**
  Check out [ecc83-el84-single-ended.cir](../../../circuits/vacuum-tubes/ecc83-el84-single-ended.cir)
  and the [300B SET HiFi Cookbook](../../../circuits/cookbook/custom-components/tube-300b-set-hifi-amplifier/README.md)!
