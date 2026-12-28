# Lab 5 Guide: How Coupling Capacitors (`Cc`) & Audio Bandwidth Work

[Open Interactive Lab 5](../interactive/tube-coupling-bandwidth-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 4 Guide](tube-guitar-overdrive-junior-guide.md) · [Lab 6 Guide →](tube-nfb-damping-junior-guide.md)

**Stage 1's plate sits way up at `+172 V DC`, while Stage 2's grid needs to sit
peacefully at `0 V DC` (or `−1.5 V` relative to its cathode).**
Wire Stage 1's plate straight into Stage 2's grid and `+172 V` slams Stage 2
wide open into total grid-diode meltdown!

The hero that lets two tube stages talk cleanly is a humble two-part bridge: a
**Coupling Capacitor (`Cc`)** plus a **Grid-Leak Resistor (`Rg`)**. Together
with Stage 2's **Miller capacitance (`Cin`)**, they define your amplifier's
entire `20 Hz – 20 kHz` audio window!

> **Play while you read!** Open the offline
> [Lab 5 Interactive Animation](../interactive/tube-coupling-bandwidth-lab.html)
> to watch `Cc` strip off `+172 V DC`, slide the test frequency across the
> `20 Hz – 20 kHz` hearing band, and swap Stage 2 to a Cathode Follower!

---

## 1. The Rubber-Drumhead Analogy (Block DC, Pass AC!)

Think of a **Coupling Capacitor (`Cc`)** as a flexible **rubber drumhead
stretched tightly across a water pipe**:
- **Steady pressure (`+172 V DC`):** Pushes the drumhead slightly to one side —
  and then **stops dead**! Not a single drop of steady DC water ever crosses to
  the other side.
- **Fast vibrations (`AC music`):** Make the drumhead vibrate back and forth,
  transmitting the exact same musical wiggle cleanly into Stage 2!

Right after `Cc`, you **must** place a **Grid-Leak Resistor (`Rg`, typically
`220 kΩ–1 MΩ`)** from Stage 2's grid to ground (`0 V`):
- `Rg` gently pins Stage 2's average DC voltage right at **`0 V`** (without
  `Rg`, the grid floats in midair and SPICE reports a singular matrix!).
- Keep `Rg` large (`>= 220 kΩ`) so it doesn't steal Stage 1's audio signal.

![Lab 5 schematic showing coupling capacitor Cc blocking +172 V DC into Rg for the bass corner and R_stop plus Miller Cin forming the treble corner.](../figures/tube-lab-coupling-bandwidth-diagram.svg)

---

## 2. The Two Walls of the `20 Hz – 20 kHz` Audio Window

Human hearing runs roughly from **`20 Hz`** (deep subwoofer rumble) up to
**`20 kHz`** (crisp cymbal shimmer). Every RC-coupled tube stage automatically
forms **one low-frequency wall** and **one high-frequency wall**:

![Lab 5 coupling plot showing +172 V DC stripped off by Cc on the left, and the full 2 Hz to 200 kHz audio bandwidth Bode plot comparing HiFi, tiny 2 nF bass loss, and ECC83 Miller treble roll-off on the right.](../figures/tube-lab-coupling-bandwidth-plot.svg)

### Wall 1 — Bass Cutoff (High-Pass Filter set by `Cc` and `Rg`)

```text
f_low  =  1 ÷ (2π × (R_out1 + Rg) × Cc)
```

| `Cc` + `Rg` choice | `f_low` (−3 dB) | How it sounds |
| --- | ---: | --- |
| `Cc = 2 nF`, `Rg = 220 kΩ` | **`308 Hz`** | Thin AM-radio sound — all deep bass vanished! |
| `Cc = 22 nF`, `Rg = 470 kΩ` | **`14.2 Hz`** | Tight, punchy guitar amp low end. |
| `Cc = 47 nF`, `Rg = 470 kΩ` | **`6.7 Hz`** | Ruler-flat HiFi bass (`−0.5 dB` at `20 Hz`!). |

### Wall 2 — Treble Cutoff (Low-Pass Filter set by `R_drive` and Miller `Cin`)

```text
f_high  =  1 ÷ (2π × R_drive × Cin_stage2)
```

Here `R_drive = (R_out1 ∥ Rg) + R_stopper` (Stage 1's `~38 kΩ` output
impedance plus any grid stopper resistor in front of Stage 2):

| Stage 2 tube + stopper (`R_stopper`) | Stage 2 `Cin` | `f_high` (−3 dB) | Takeaway |
| --- | ---: | ---: | --- |
| `ECC83` Gain Stage + `10 kΩ` stopper | `99.6 pF` | **`35.4 kHz`** | Great HiFi highs! |
| `ECC83` Gain Stage + `120 kΩ` stopper | `99.6 pF` | **`10.3 kHz`** | **Dull, muffled treble** (`−6.8 dB` at `20 kHz`!) |
| `12BH7A` Cathode Follower + `120 kΩ` | `3.1 pF` | **`331 kHz`** | Follower kills Miller → effortless treble! |

---

## 3. Guided Exercises in Interactive Lab 5

Open [tube-coupling-bandwidth-lab.html](../interactive/tube-coupling-bandwidth-lab.html)
and try:

1. **HiFi Flat Bandwidth:** Click **Story 1** (`Cc = 47 nF, Rg = 470 kΩ`).
   Notice both the orange bass dot (`6.7 Hz`) and teal treble dot (`35.4 kHz`)
   sit comfortably *outside* the shaded `20 Hz – 20 kHz` hearing window!
2. **Kill the Bass:** Click **Story 2** (`Cc = 2 nF`, test tone at `50 Hz`).
   Watch the Stage-2 teal wave collapse right inside the animated bridge while
   the orange bass dot jumps into the middle of the hearing band!
3. **Kill the Treble with Miller Capacitance:** Click **Story 3** (`R_stopper =
   120 kΩ` into `ECC83`). Notice the teal treble dot plunges down to `10.3 kHz`
   — half the top octave is gone!
4. **Fix Treble Instantly with a Cathode Follower:** Click **Story 4** (same
   `120 kΩ` stopper, Stage 2 swapped to `12BH7A` Cathode Follower). Watch the
   entire treble roll-off vanish off the right side of the graph (`> 300 kHz`)!

---

## 4. Run It Yourself in C# or SPICE

### C# Quickstart (`Program.cs`): Verify `+172 V DC` Before `Cc` → `0.0 V DC` After `Cc`!

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
var c = new Circuit(
    new VoltageSource("VB", "b", "0", 250.0),
    new Resistor("RP1", "b", "p1", 100_000.0),
    new VoltageSource("VG1", "g1", "0", -1.5),
    new Capacitor("CC", "p1", "g2", 47e-9),      // Strips +172 V DC!
    new Resistor("RG2", "g2", "0", 470_000.0));  // References Stage 2 to 0 V!
analog.AddEcc83(c, "X1", "p1", "g1", "0");

var op = new OP("op");
var vp1 = new RealVoltageExport(op, "p1");
var vg2 = new RealVoltageExport(op, "g2");
foreach (int _ in op.Run(c))
    Console.WriteLine($"Before Cc: V(p1) = +{vp1.Value:F1} V DC  |  After Cc: V(g2) = {vg2.Value:F3} V DC");
```

**Expected output:**
```text
Before Cc: V(p1) = +172.3 V DC  |  After Cc: V(g2) = 0.000 V DC
```

### Quick SPICE `.AC` Sweep: Measure Both `-3 dB` Corners Automatically!

```spice
ECC83 interstage bandwidth check
.INCLUDE "standard-analog.lib"
VB b 0 250
RP1 b p1 100k
VG1 g1 0 DC -1.5 AC 1
X1 p1 g1 0 ECC83
CC p1 g2a 47n
RG g2a 0 470k
RSTOP g2a g2 10k
RP2 b p2 100k
X2 p2 g2 0 ECC83
.AC DEC 25 2 200k
.SAVE VM(g2)
.END
```

---

## 5. Quick Junior FAQ

- **Why not use a gigantic coupling capacitor like `100 µF` everywhere?**
  Huge capacitors take a long time to charge up when you switch the amp on
  (loud speaker "thump"), are physically huge at `400 V` DC ratings, and can
  cause slow sub-sonic "motorboating" oscillation below `5 Hz`. `22–100 nF`
  film capacitors are the sweet spot!
- **Wait — why did [ecc83-12bh7a.cir](../../../circuits/vacuum-tubes/ecc83-12bh7a.cir) skip `Cc` between Stage 1 and Stage 2?**
  Because Stage 2 in that circuit is a **direct-coupled Cathode Follower**! A
  Cathode Follower's cathode happily floats right up to `+164 V` to match Stage
  1's `+162 V` plate — eliminating one capacitor completely!
- **What voltage rating does `Cc` need in real hardware?**
  At least the full `B+` supply voltage (e.g., `400 V` or `630 V` film cap),
  since the full `~172 V` DC (and `250 V` at warm-up before tubes conduct!)
  sits permanently across `Cc`.
