# Lab 2 Guide: How Push-Pull Amps & Class A / AB / B Work

[Open Interactive Lab 2](../interactive/tube-push-pull-lab.html) · [All 18 Junior Labs](tube-circuits-junior-labs.md) · [← Lab 1 Guide](tube-self-bias-junior-guide.md) · [Lab 3 Guide: Output Transformer →](tube-transformer-junior-guide.md)

**A single power tube (`EL84` or `EL34`) in Class A usually produces `4–10 W`
of audio power. Yet pair just TWO of those same `EL34` tubes in a push-pull
stage and you suddenly get `35–50 W` — with almost ZERO 2nd-harmonic (`H2`)
distortion!**

How does doubling the tube count give you **4× the power** and erase `H2`
distortion? This guide explains push-pull amplifiers, Class A/AB/B bias, and
even-harmonic cancellation in plain English.

> **Play while you read!** Open the offline
> [Lab 2 Interactive Animation](../interactive/tube-push-pull-lab.html) to watch
> two `EL34` tubes take turns driving a speaker, drag bias into cold Class B to
> see a **crossover notch**, and test mismatched tubes live.

---

## 1. The Playground-Swing Analogy

Imagine pushing a heavy friend on a playground swing:
- **Single-Ended (1 tube, Class A):** One person has to stand on one side and
  keep pushing hard the whole time — running hot even when the music is quiet!
- **Push-Pull (2 tubes, Class AB):** Two matched friends stand on **opposite
  sides**. Tube A pushes the positive half of the wave while Tube B rests; then
  Tube B pulls the negative half while Tube A rests!

In electronics, a **phase splitter** creates two exact mirror-image copies of
your music (`+Vin` for Tube A, `−Vin` for Tube B). Both plates feed opposite
ends of a **center-tapped output transformer**, which subtracts their currents
(`IA − IB`) into the speaker.

**Bonus benefit:** Because equal resting DC currents (`IA` and `IB`) flow in
*opposite* directions from the transformer's center tap, their steady DC
magnetic fields **cancel out** — so push-pull output transformers can be much
smaller and cheaper than single-ended ones!

![Lab 2 schematic showing twin EL34 tubes driven out of phase into a center-tapped output transformer that cancels DC flux and H2 distortion.](../figures/tube-lab-push-pull-diagram.svg)

---

## 2. Class A vs. Class AB1 vs. Cold Class B

In a push-pull amp, turning **one single knob** — the resting negative grid
bias `Vg1` — chooses which "Class" the amp runs in:

| Class | `EL34` bias (`Vg1`) | Idle current per tube | What each tube does | Pros & Cons |
| --- | ---: | ---: | --- | --- |
| **Class A** | `−14 V` | `~110 mA` | Both tubes stay ON 100% of every cycle. | Ultra-smooth, zero crossover notch; runs very hot, lowest efficiency (~25–35%). |
| **Class AB1** *(sweet spot!)* | `−22 V` | `~30 mA` | Both idle gently ON, then take turns shutting off during loud peaks. | **Best of both worlds:** smooth handoff, big power (`35–50 W`), ~50–60% efficiency! |
| **Cold Class B** | `−38 V` | `~0 mA` | Both tubes sit completely OFF at rest. | Cool idle, high efficiency — **but leaves a jagged "crossover notch"** right at 0 V! |

![Lab 2 push-pull plot contrasting smooth Class AB1 against a cold Class B crossover notch on the left, and showing single-tube versus matched push-pull H2/H4 cancellation to 0.00% on the right.](../figures/tube-lab-push-pull-plot.svg)

Look at the left panel above: in **cold Class B (`−38 V`)**, right as the
signal crosses `0`, Tube A has already turned OFF and Tube B hasn't woken up
yet — creating a brief flat dead zone (**crossover notch**) that sounds buzzy
and harsh. Raising idle current just a little into **Class AB1 (`−22 V`)**
overlaps the handoff so both tubes glide seamlessly across zero!

---

![Three aligned waveform panels visually proving how subtracting Tube A and Tube B currents in a push-pull output transformer erases even-harmonic H2 distortion to 0.00%.](../figures/tube-lab-push-pull-waveforms-diagram.svg)

## 3. Why Does Push-Pull Erase `H2` to `0.00%`? (2-Line Proof!)

You don't need Fourier calculus to see why even harmonics (`H2`, `H4`) vanish
in push-pull! Suppose each tube adds a tiny squared distortion term (`+ 0.1 × x²`,
which creates 2nd-harmonic `H2`):

- **Tube A** gets `+x` → outputs `(+x) + 0.1 × (+x)² = +x + 0.1·x²`
- **Tube B** gets `−x` → outputs `(−x) + 0.1 × (−x)² = −x + 0.1·x²` *(notice `(−x)²` is STILL positive!)*

Now let the output transformer subtract **Tube A minus Tube B**:

```text
Output = (+x + 0.1·x²) − (−x + 0.1·x²)  =  2x + 0   ← the x² (H2) term vanished completely!
```

What about odd harmonics like `x³` (`H3`)? Because `(−x)³ = −x³`, subtracting
adds them up (`+x³ − (−x³) = 2·x³`)! That is why **matched push-pull amps erase
even harmonics (`H2`, `H4`) completely while leaving odd harmonics (`H3`, `H5`)
unchanged** — and why buying a **"matched pair"** matters: if Tube B has a
different `KG1`, the `0.1·x²` terms are no longer equal and `H2` leaks back!

---

## 4. Guided Exercises in Interactive Lab 2

Open [tube-push-pull-lab.html](../interactive/tube-push-pull-lab.html) and try:

1. **See Class AB1 magic:** Click **Story 1**. Look at the harmonic bars at the
   bottom right: a single `EL34` has huge `H2`, yet the combined push-pull teal
   bar sits dead flat at **`0.00%`**.
2. **Watch Class A stay always ON:** Click **Story 2** (`−14 V`). Notice `IA`
   and `IB` in the top waveform never touch the bottom `0 mA` floor.
3. **Create a Crossover Notch:** Click **Story 3** (`−38 V`). Watch the center
   crossing flatten into a jagged step — then slowly drag **Grid Bias** warmer
   toward `−22 V` until the notch disappears!
4. **Break tube matching:** Click **Story 4** (`+24% KG1` on Tube B). Watch
   the teal `H2` bar pop right back up as soon as the pair stops matching!

---

## 5. Run It Yourself in C# or SPICE

### C# Quickstart (`Program.cs`)

Check idle currents of an `EL34` at Class A (`−14 V`), Class AB1 (`−22 V`),
and Cold Class B (`−38 V`) bias (`Va = 360 V`, `Vg2 = 260 V`):

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

foreach (var (label, vg1) in new[] { ("Class A  ", -14.0), ("Class AB1", -22.0), ("Class B  ", -38.0) })
{
    var c = new Circuit(
        new VoltageSource("VP", "p", "0", 360.0),
        new VoltageSource("VS", "s", "0", 260.0),
        new VoltageSource("VG", "g", "0", vg1));
    analog.AddEl34(c, "X1", "p", "s", "g", "0");

    var op = new OP("op");
    var i = new RealPropertyExport(op, "VP", "i");
    double ma = 0;
    foreach (int _ in op.Run(c)) ma = -i.Value * 1000.0;
    Console.WriteLine($"{label} (Vg1 = {vg1,5:F1} V)  ->  Idle Ip = {ma,6:F2} mA");
}
```

**Expected output:**
```text
Class A   (Vg1 = -14.0 V)  ->  Idle Ip = 109.50 mA
Class AB1 (Vg1 = -22.0 V)  ->  Idle Ip =  29.79 mA
Class B   (Vg1 = -38.0 V)  ->  Idle Ip =   0.01 mA
```

### Full Push-Pull Amplifier in This Repo
Want to simulate a complete working `EL34` push-pull HiFi amp with phase
splitter, negative feedback, `.FOUR` distortion tests, and schematics? Check
out the [Push-Pull EL34 HiFi Amplifier Cookbook Recipe](../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/README.md)!

---

## 6. Quick Junior FAQ

- **What does the `"1"` in `"Class AB1"` mean?**
  The `"1"` means the control grids stay negative (`Vg1 <= 0`, zero grid
  current). `"Class AB2"` pushes grids positive (`Vg1 > 0`), which requires a
  beefy low-impedance driver to supply grid current.
- **Why do some audiophiles still prefer Single-Ended Class A (`300B`) if Push-Pull has lower `H2`?**
  Taste! Single-ended triodes keep gentle octave-up `H2` warmth and avoid
  phase splitters altogether, while push-pull amps prioritize higher power,
  tighter bass, and lower overall distortion.
- **Can I simulate mismatched tubes easily in `SpiceSharpParser`?**
  Yes! Just add `KG1={KG1*1.2}` on one instance (`XB pb s gb 0 EL34 KG1={KG1*1.2}`)
  and run `.FOUR 1k` to watch `H2` rise.
