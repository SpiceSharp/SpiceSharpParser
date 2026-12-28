# Lab 13 Guide: How Newton-Raphson & Native `KorenTriode` Solve a Nonlinear Tube in 3 Guesses

[Open Interactive Lab 13](../interactive/tube-newton-koren-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 12: Real-Time `.TRAN`](tube-realtime-tran-junior-guide.md) · [Lab 14: Blocking Distortion →](tube-blocking-distortion-junior-guide.md)

**Here is the classic chicken-and-egg puzzle of every vacuum-tube circuit:**
- To find the **plate current `Ip`** through an `ECC83`, you need to know its
  **plate voltage `Vp`**.
- To find the **plate voltage `Vp = 250 V − Ip × 100 kΩ`**, you need to know
  its **plate current `Ip`**!

And unlike a plain resistor, the Norman Koren tube equation has `sqrt`, `exp`,
`log`, and a `1.356` power law inside it — there is **no algebra formula** you
can rearrange on paper to isolate `Vp`!

This guide shows how SPICE breaks that chicken-and-egg loop in **2 to 3
lightning-fast tangent guesses** using **Newton-Raphson**, and why compiling
tubes into native C# `KorenTriode` / `KorenPentode` components runs **`3.1×`
faster** than expanding behavioral subcircuits.

> **Play while you read!** Open the offline
> [Lab 13 Interactive Playground](../interactive/tube-newton-koren-lab.html) to
> step through `Guess 0 → Guess 1 → Guess 2 → Converged` on a live `ECC83` load
> line and X-ray the MNA matrix stamp!

---

## 1. The Laser-Pointer Tangent Trick (Newton-Raphson in Plain English)

Suppose we don't know `Vp` yet, so we start with a rough guess — say
**`Vp₀ = 240 V`** (or in real-time `.TRAN`, **the previous audio sample's
voltage `Vp[n − 1]`!**):

1. **Check the mismatch:** At `Vp₀ = 240 V` and `Vgk = −1.5 V`:
   - The `100 kΩ` resistor from `+250 V` wants to supply
     `(250 − 240) / 100 kΩ = 0.10 mA`.
   - The `ECC83` tube at `240 V` actually wants to draw **`1.66 mA`**!
   - They disagree by `1.56 mA` (Kirchhoff's Current Law isn't balanced yet).
2. **Replace the curved tube with a straight tangent line at `240 V`:**
   At `Vp₀ = 240 V`, we know the tube's exact slope (**plate conductance
   `gp = ∂Ip/∂Vpk`**) and grid sensitivity (**transconductance
   `gm = ∂Ip/∂Vgk`**):
   ```text
   Ip(Vp)   ≈   Ip(Vp0)  +  gp * (Vp - Vp0)   =   gp * Vp  +  I_eq
   ```
   Look! A straight line `gp * Vp + I_eq` is just **a linear resistor `gp` in
   parallel with a current source `I_eq`**!
3. **Solve the straight-line intersection:** Two straight lines (the tangent
   and the `100 kΩ` load line) cross at a single point `Vp₁` that linear matrix
   algebra finds in one shot!
4. **Repeat 2–3 times:** Because the Koren curve is smooth (`C¹` continuous
   everywhere, even across `X = 30` overdrive!), **the number of accurate
   digits doubles on every single guess**:
   - `Guess 0`: off by `~85 V`
   - `Guess 1`: off by `~2.1 V`
   - `Guess 2`: off by `~3.8 mV`
   - `Guess 3`: off by **`< 0.0001 mV`** — **DONE!**

And during `48 kHz` audio `.TRAN`, adjacent audio samples are only `20.8 µs`
apart, so starting from the previous sample's voltage (`warm start`) usually
converges in **1 to 2 guesses**!

![Lab 13 plot showing three Newton-Raphson tangent shots converging onto the ECC83 100 kOhm load-line operating point on the left, and comparing 11 behavioral subcircuit entities against 1 native C# KorenPentode component on the right.](../figures/tube-lab-newton-koren-plot.svg)

![Lab 13 architecture diagram showing the Newton-Raphson tangent companion loop accelerated by native C# Koren triode and pentode stamps.](../figures/tube-lab-newton-koren-diagram.svg)

---

## 2. Why Native C# `KorenTriode` & `KorenPentode` Are `3.1×` Faster

In portable SPICE netlists (`standard-analog.lib` without custom components),
a single pentode like `EL34` or `KT88` has to be built out of **11 separate
SPICE elements**:
- `5` behavioral sources (`BX`, `BE1`, `BPLATE`, `BSCREEN`, `BGRID`)
- `3` `1 TΩ` DC-path resistors (`RPK`, `RG2K`, `RG1K`)
- `3` inter-electrode capacitors (`CGK`, `CGP`, `CPK`)

On every Newton iteration, those 11 elements added **4 extra internal MNA rows**
(`X`, `E1`, and their voltage-source branches) and evaluated expression trees
that recomputed `exp`, `log`, `pow`, and `atan` multiple times.

When you enable `UseCustomComponents()` (or call
`AnalogSubcircuitLibrary.LoadBuiltIn()`), `KorenTubeSubcircuitGenerator`
automatically replaces all 11 parts with **one native C# `KorenTriode` (`3×3`
stamp) or `KorenPentode` (`4×4` stamp)**:

| Metric (per tube, per Newton iteration) | Behavioral `.SUBCKT` | Native `KorenTriode` / `KorenPentode` |
| --- | --- | --- |
| **Circuit entities per tube** | `8` (triode) / `11` (pentode) | **`1` component** |
| **Extra internal MNA matrix rows** | `+2` (triode) / `+4` (pentode) | **`0` internal rows** |
| **Transcendental math calls** | ~15–25 tree delegates | **`1 Sqrt + 1 Exp + 1 Log + 1 Pow`** |
| **Sparse matrix `ElementSet.Add` calls** | `8–11` virtual calls | **`1` fused stamp (DC + `CGK`/`CGP`/`CPK`)** |
| **4-Tube `KT88` `.TRAN` (`100 ms` @ `48 kHz`)** | `116.7 ms` | **`37.4 ms` (`3.1×` faster = `2.7×` real-time!)** |

---

## 3. Guided Exercises in Interactive Lab 13

Open [tube-newton-koren-lab.html](../interactive/tube-newton-koren-lab.html)
and try these four experiments:

1. **Step through Newton one shot at a time:** Drag **Show Up To Newton Step #**
   from `1 → 2 → 3`. Watch the orange tangent line slide down the `ECC83` curve
   and snap onto the purple `100 kΩ` load line!
2. **Test `.TRAN` warm-starting:** Click **Story 2** (`Vp₀ = 165 V`, right near
   the previous audio sample). Watch the KCL error drop below `0.01 µA` in
   just **2 iterations**!
3. **Slam the grid to `+2.2 V` overdrive:** Click **Story 3**. Even deep inside
   positive-grid compression near the low-voltage knee, the smooth `X = 30`
   softplus derivative converges cleanly without oscillating.
4. **X-ray the MNA matrix:** Uncheck **`r.UseCustomComponents()`** on the left
   card to see the extra orange `X_int` and `I_BX` rows appear in the `5×5`
   matrix, then check it again to collapse back to the `3×3` native stamp!

---

## 4. Run It Yourself in C# or SPICE

### C# Quickstart: Compile Any Tube Netlist with Native `KorenTriode` / `KorenPentode`

Pass `ConfigureReader = r => r.UseCustomComponents()` to `SpiceCompiler` — your
standard `.INCLUDE "standard-analog.lib"` netlist stays 100% unchanged, while
every `ECC83`, `300B`, `EL84`, `EL34`, `6L6GC`, `6V6GT`, and `KT88` compiles to
native C# components automatically:

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.CustomComponents;

var options = new SpiceCompileOptions
{
    ConfigureReader = reader => reader.UseCustomComponents(),
};

var result = SpiceCompiler.CompileText(@"
Native KorenTriode ECC83 Operating Point
.INCLUDE ""standard-analog.lib""
VB b 0 250
RP b p 100k
VG g 0 -1.5
X1 p g 0 ECC83
.OP
.MEAS OP v_plate FIND V(p) AT=0
.END", options);

foreach (var sim in result.Model.Simulations)
    sim.Execute(result.Model.Circuit);

var triode = result.Model.Circuit.OfType<KorenTriode>().Single();
Console.WriteLine($"Entity: {triode.Name} ({result.Model.Circuit.Count} total entities), V(p) = {result.Model.Measurements["v_plate"][0].Value:F2} V");
```

### SPICE Verification Netlist (`.OP` + `.AC` Small-Signal Derivatives)

Because `TriodeFrequency` and `PentodeFrequency` stamp the exact same analytic
`gm`, `gp`, `gpg2`, `g2m`, and `CGK`/`CGP`/`CPK` derivatives, `.AC` matches
`.OP` and `.TRAN` to 15 digits:

```spice
ECC83 operating point and 1 kHz small-signal gain
.INCLUDE "standard-analog.lib"
VB b 0 250
RP b p 100k
VIN g 0 DC -1.5 AC 1
X1 p g 0 ECC83
.OP
.AC LIN 2 1k 2k
.MEAS OP vp_dc FIND V(p) AT=0
.MEAS AC gain_1k FIND VM(p) AT=1k
.END
```

---

## 5. Beginner FAQ

- **Do I have to rewrite my `.cir` files to use `KorenTriode`?**
  No! Keep writing standard `X1 p g k ECC83` or `X2 p g2 g1 k EL34` with
  `.INCLUDE "standard-analog.lib"`. Without `UseCustomComponents()`, the
  portable behavioral subcircuits run anywhere; with `UseCustomComponents()`,
  they automatically upgrade to native C#.
- **Why does derivative continuity (`C¹`) matter so much for Newton-Raphson?**
  If a model uses a sharp `if (x > 0)` corner where the slope suddenly jumps,
  Newton's tangent line can bounce back and forth across the corner forever
  ("non-convergence"). Smooth `log(1 + exp(x))` transitions guarantee the slope
  changes smoothly everywhere.
