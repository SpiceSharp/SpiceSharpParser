# Lab 10 Guide: Safe Operating Area (SOA) & Plate Dissipation ("How NOT to Melt a Tube!")

[Open Interactive Lab 10](../interactive/tube-soa-dissipation-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 9 Guide](tube-volume-bright-cap-junior-guide.md) · [Lab 11 Guide →](tube-riaa-phono-junior-guide.md)

**Here is the #1 trap every beginner hits when moving from SPICE to a real
soldering iron: SPICE has NO smoke detector!**

Type `Vp = 400 V, Vg1 = −10 V` into an `EL34` netlist and SpiceSharpParser will
cheerfully report `Ip = 148 mA` and finish with zero warnings. Build that
exact circuit on a real workbench, and within **30 seconds** the steel plate
inside your `EL34` glows bright cherry-red (**"red-plating"**), melts out its
vacuum seal, and takes your expensive output transformer down with it!

> **Play while you read!** Open the offline
> [Lab 10 Interactive Animation](../interactive/tube-soa-dissipation-lab.html)
> to explore six real vacuum tubes (`ECC83` through `300B`), slide `Vp` and
> `Vg` across the `Vp × Ip = P_max` hyperbola, and watch an `EL34` visibly
> **red-plate** when you cross `25 W`!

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

![Lab 10 plot showing EL34 plate curves with the shaded red danger zone above 25 W and 70% safe dashed curve on the left, and maximum plate dissipation ratings across six tubes from 300B to ECC83 on the right.](../figures/tube-lab-soa-dissipation-plot.svg)

![Lab 10 schematic of an EL34 highlighting plate dissipation Pa, screen grid dissipation Pg2, the protective 1 kOhm screen stopper, and 1-ohm cathode bias probe.](../figures/tube-lab-soa-dissipation-diagram.svg)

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

![EL34 plate voltage versus current diagram illustrating the 25 W hyperbolic red-plating wall alongside safe Class AB1 biasing and dangerous over-biased idle points.](../figures/tube-lab-soa-thermal-diagram.svg)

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

---

## 4. Guided Exercises in Interactive Lab 10

Open [tube-soa-dissipation-lab.html](../interactive/tube-soa-dissipation-lab.html)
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
