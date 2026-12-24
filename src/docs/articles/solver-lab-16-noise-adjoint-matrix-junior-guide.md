# Solver Lab 16 Guide: `.NOISE` Analysis & the Adjoint Transpose Trick (`Yᵀ · z = e_out`)

[Open Interactive Lab 16](../interactive/solver-lab-16-noise-adjoint-matrix.html) · [All 17 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [← Lab 15: Live Adaptive `.TRAN`](solver-lab-15-live-adaptive-tran-junior-guide.md) · [Lab 17: Build a Custom Audio Component →](solver-lab-17-custom-audio-component-junior-guide.md)

**Every real resistor in your audio preamp is a tiny hiss generator.** At room temperature ($300.15\text{ K}$), thermal electron motion gives every resistor `R` an unavoidable **Johnson-Nyquist noise** spectral density:

$$S_{i,R} = \frac{4 k_B T}{R} = 4 k_B T G \quad [\text{A}^2/\text{Hz}] \qquad \Longleftrightarrow \qquad S_{v,R} = 4 k_B T R \quad [\text{V}^2/\text{Hz}]$$

At $300.15\text{ K}$, $4 k_B T \approx 1.658 \times 10^{-20}\text{ W/Hz}$, so a `1 kΩ` resistor hisses at `4.07 nV/√Hz`, a `10 kΩ` resistor at `12.9 nV/√Hz`, and a `100 kΩ` resistor at `40.7 nV/√Hz`! Active junctions (diodes, BJTs, tubes) add **shot noise** ($S_{i,\text{shot}} = 2 q |I|$) on top.

Now here is the million-dollar solver question: **if your guitar amp or RIAA phono stage has `K = 100` noisy components, does `SpiceSharp` really solve `Y(jω) · v = e_k` 100 separate times at every frequency?**

**No! It solves just ONCE per frequency — by flipping `Y` into its transpose `Yᵀ` and reusing the exact `L · U` factors `.AC` already built!**

> **Watch `Y` flip to `Yᵀ` and HEAR preamp hiss live!** Open the offline
> [Solver Lab 16 Interactive Playground](../interactive/solver-lab-16-noise-adjoint-matrix.html)
> to drag `R_in` from `1 kΩ → 100 kΩ`, toggle **WebAudio Filtered Hiss**, turn on an RIAA/cab treble filter `C_filt`, and compare Adjoint `Yᵀ` (`1` solve) vs. Naive Forward `Y` (`100` solves)!

---

## 1. The Adjoint Transpose Trick (`Noise.NzIterate` Inside `SpiceSharp`)

Suppose noise source $k$ injects a `1 A` test current between nodes $p_k$ and $n_k$ (vector $e_k$). Its voltage at the amplifier output node is the scalar dot product:

$$Z_{k \to \text{out}} = e_{\text{out}}^T \cdot v = e_{\text{out}}^T \cdot Y^{-1} e_k = \bigl((Y^T)^{-1} e_{\text{out}}\bigr)^T e_k = z^T e_k = z_{p_k} - z_{n_k}$$

Read that middle equality twice — it is one of the cleanest tricks in numerical linear algebra:
1. **Stage 1 (Forward `.AC` pass):** At frequency `f`, `SpiceSharp.Simulations.Noise` loads `Y(jω)`, runs `Factor()` (`Y = L · U`), and solves `Y · v_ac = b_ac` to measure the amplifier's gain `H(jω) = V(out) / V(in)` and store `InverseGainSquared = 1 / |H(jω)|²`.
2. **Stage 2 (One Adjoint Transpose Solve — Zero Extra LU!):** `Noise.NzIterate(outputPos, outputNeg)` clears the RHS, stamps `+1` at `outputPos` (and `−1` at `outputNeg`), calls `INoiseBehavior.Load()`, and runs **`Solver.SolveTransposed(z)`**. Because `Y = L · U` implies `Yᵀ = Uᵀ · Lᵀ`, solving `Yᵀ · z = e_out` only runs one cheap transposed forward/backward substitution!
3. **Stage 3 (One Pass Over Every Device):** Now every complex variable in `IComplexSimulationState` holds its exact **adjoint transfer impedance** $z_i = \partial V_{\text{out}} / \partial I_i$ (in Ohms!). Every device's `INoiseBehavior.Compute()` simply multiplies its local current PSD by $|z_p - z_n|^2$:
   - **`NoiseThermal.Compute(g, T)`:** `OutputNoiseDensity = 4 * k_B * T * g * |z_p - z_n|²`
   - **`NoiseShot.Compute(I)`:** `OutputNoiseDensity = 2 * q * |I| * |z_p - z_n|²`
4. **Stage 4 (Power Summation & Audio-Band Integration):** Because independent noise sources are uncorrelated, their powers (`V²/Hz`) simply **add** into `INoiseSimulationState.OutputNoiseDensity`. Dividing by $|H(j\omega)|^2$ gives **Input-Referred Noise**, and integrating `OutputNoiseDensity` across `20 Hz – 20 kHz` gives total output noise variance (`V²`) → **RMS Audio Hiss (`√V²`)**!

![Solver Lab 16 diagram showing forward admittance matrix Y flipping into upper-triangular adjoint transpose Y^T on the left, and audio preamp output versus flat input-referred noise density from 20 Hz to 20 kHz on the right.](../figures/solver-lab-16-noise-adjoint-matrix-plot.svg)

---

## 2. Why `Yᵀ` Explains the #1 Rule of Low-Noise Audio Design

Look at our 2-node transconductance preamp (`R_in = 10 kΩ`, `R_g = 100 kΩ`, `g_m = 2 mS`, `R_p = 20 kΩ`, `C_filt = 1.5 nF`, passband gain `|A_v| = 36.4×` = `31.2 dB`):

```text
Forward AC matrix Y (signal pushes g → out):        Adjoint matrix Yᵀ (sensitivity pulls out → g):
[ Y_in     0    ] [ v_g   ]   [ G_in·Vin ]          [ Y_in   +gm  ] [ z_g   ]   [ 0 ]
[ +gm     Y_out ] [ v_out ] = [    0     ]          [  0     Y_out] [ z_out ] = [ 1 ]
```

- Notice **`Y` is lower-triangular**, while **`Yᵀ` is upper-triangular**!
- Solving `Yᵀ · z = [0, 1]ᵀ` by hand takes two lines:
  - $z_{\text{out}} = Z_{\text{out}} = 20\text{ kΩ}$ (at DC/midband)
  - $z_g = -g_m \cdot Z_{\text{in}} \cdot Z_{\text{out}} = -(2\text{ mS})(9.09\text{ kΩ})(20\text{ kΩ}) = -363.6\text{ kΩ}$!
- Now square the ratio $(|z_g| / |z_{\text{out}}|)^2 = (363.6 / 20)^2 = \mathbf{330\times}$ (and with `R_in` having `2×` the conductance of `R_p`, `R_in` produces **`~660×`** more output noise power than `R_p`!):

| Component | Position in Amp | Adjoint Weight `\|z_p − z_n\|` @ 1 kHz | Output Noise Density | Share of Total Hiss |
| :--- | :--- | :---: | :---: | :---: |
| **`R_in` (`10 kΩ`)** | Input / Grid stopper (`in ↔ g`) | **`357 kΩ`** (`z_in = 0`) | **`460 nV/√Hz`** | **`90.8%`** |
| **`R_g` (`100 kΩ`)** | Grid-leak (`g ↔ 0`) | **`357 kΩ`** | **`146 nV/√Hz`** | **`9.1%`** |
| **`R_p` (`20 kΩ`)** | Plate load (`out ↔ 0`) | **`19.7 kΩ`** (NOT amplified!) | **`17.8 nV/√Hz`** | **`0.1%`** |
| **Total Preamp** | Combined uncorrelated sum | Passband gain `36.4×` | **`483 nV/√Hz` (`13.5 nV/√Hz` in)** | **`100.0%`** |

**Audio Takeaway:** Keep series resistances at the **very first input stage** as small as your source allows (a `100 kΩ` grid stopper destroys SNR by `−12.6 dB`, while a `20 kΩ` plate load barely contributes `0.1%`!). And notice what `C_filt = 1.5 nF` (`f_c = 5.3 kHz`) does: it cuts **output** hiss above `5.3 kHz`, while **input-referred noise stays dead flat** (`13.5 nV/√Hz`) because dividing by `|H(jω)|²` removes output filtering!

---

## 3. Guided Exercises in Interactive Lab 16

Open [solver-lab-16-noise-adjoint-matrix.html](../interactive/solver-lab-16-noise-adjoint-matrix.html) and try:

1. **Watch `Y` flip to `Yᵀ`:** Start on **Story 1**. See `+gm` jump across the diagonal so `|z_g| = 364 kΩ` towers over `|z_out| = 20 kΩ`, making `R_in` dominate `90.8%` of total hiss!
2. **Break It! Huge `100 kΩ` Input Stopper:** Click **Story 2** and toggle **🔊 Hear Filtered Preamp Hiss**. Listen to the noise floor jump as input-referred noise leaps from `13.5 → 57.6 nV/√Hz` (`−12.6 dB` SNR loss!).
3. **RIAA / Cab Treble Roll-Off:** Click **Story 3** (`C_filt = 4.7 nF`). Watch the shaded teal output hiss area shrink while the indigo dashed input-referred line stays razor-flat!
4. **Hot Chassis + Shot Noise + Naive Solve Explosion:** Click **Story 4** (`120 °C`, `6 mA` shot noise, Naive mode). Compare `100` forward solves per frequency vs. SpiceSharp's `1` adjoint solve!

---

## 4. Run It Yourself in SPICE & C#

### A. Preamp `.NOISE` Sweep With `20 Hz – 20 kHz` Audio Filtering

```spice
Solver Lab 16 - Audio Preamp Thermal Noise & Adjoint Verification
VIN   in  0   DC 0 AC 1
RIN   in  g   10k
RG    g   0   100k
GAMP  0   out g 0 2m
RP    out 0   20k
CFILT out 0   1.5n
.NOISE V(out) VIN DEC 20 20 20k
.PRINT NOISE
.MEAS NOISE vout_100  FIND V(out) AT=100
.MEAS NOISE vout_10k  FIND V(out) AT=10k
.END
```

### B. C# Quickstart: Read Audio RMS Hiss, Input-Referred Noise & Per-Resistor Adjoint Contributions

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.Simulations;

var ckt = new Circuit(
    new VoltageSource("VIN", "in", "0", 0.0).SetParameter("acmag", 1.0),
    new Resistor("RIN", "in", "g", 10_000.0),
    new Resistor("RG", "g", "0", 100_000.0),
    new VoltageControlledCurrentSource("GAMP", "0", "out", "g", "0", 2e-3),
    new Resistor("RP", "out", "0", 20_000.0),
    new Capacitor("CFILT", "out", "0", 1.5e-9));

var noise = new Noise("audio-noise", "VIN", "out", new DecadeSweep(20.0, 20_000.0, 25));
var outDensity = new OutputNoiseDensityExport(noise);
var inDensity = new InputNoiseDensityExport(noise);

double out1k = 0, in1k = 0;
double prevF = 0, prevOut = 0, prevRin = 0, prevRg = 0, prevRp = 0;
double totalOut = 0, rinVar = 0, rgVar = 0, rpVar = 0;
bool first = true;

foreach (int _ in noise.Run(ckt, Noise.ExportNoise))
{
    double f = noise.Frequency;
    double dOut = outDensity.Value;
    double dRin = noise.EntityBehaviors["RIN"].GetValue<INoiseBehavior>().OutputNoiseDensity;
    double dRg = noise.EntityBehaviors["RG"].GetValue<INoiseBehavior>().OutputNoiseDensity;
    double dRp = noise.EntityBehaviors["RP"].GetValue<INoiseBehavior>().OutputNoiseDensity;

    if (!first)
    {
        double df = f - prevF;
        totalOut += 0.5 * (prevOut + dOut) * df;
        rinVar += 0.5 * (prevRin + dRin) * df;
        rgVar += 0.5 * (prevRg + dRg) * df;
        rpVar += 0.5 * (prevRp + dRp) * df;
    }

    if (Math.Abs(f - 1000.0) < 60.0)
    {
        out1k = Math.Sqrt(dOut) * 1e9;
        in1k = Math.Sqrt(inDensity.Value) * 1e9;
    }

    first = false;
    prevF = f; prevOut = dOut; prevRin = dRin; prevRg = dRg; prevRp = dRp;
}

double rmsOutUv = Math.Sqrt(totalOut) * 1e6;
double snrDb = 20.0 * Math.Log10(1.0 / Math.Sqrt(totalOut));

Console.WriteLine($"1 kHz Density: Out = {out1k:F1} nV/√Hz, Input-Referred = {in1k:F2} nV/√Hz");
Console.WriteLine($"20 Hz–20 kHz Output RMS Hiss = {rmsOutUv:F2} µV rms (SNR vs 1 Vrms = {snrDb:F1} dB)");
Console.WriteLine($"Shares: RIN={100 * rinVar / totalOut:F1}%, RG={100 * rgVar / totalOut:F1}%, RP={100 * rpVar / totalOut:F2}%");
```

---

## 5. Beginner FAQ

- **Wait — why does a *larger* grid-leak resistor `R_g` (`100 kΩ → 1 MΩ`) actually *lower* noise here?**
  Look at the parallel current-noise formula $S_{i,R_g} = 4 k_B T / R_g$! Because `R_g` is wired in *shunt* to ground in parallel with a much smaller `R_in = 10 kΩ`, the node impedance `Z_in = R_in || R_g` is controlled by `R_in` (`~10 kΩ`). Making `R_g` larger *shrinks* its noise current $4k_BT/R_g$ while barely changing `Z_in`! (By contrast, if the input jack is unplugged so `R_in = ∞`, then `Z_in = R_g` and a bigger `R_g` makes *more* noise: $4k_B T R_g$!)
- **Does `SpiceSharp`'s `.NOISE` handle nonlinear circuits like tubes or diodes?**
  Yes! Just like `.AC` ([Lab 8](solver-lab-08-ac-complex-matrix-junior-guide.md)), `.NOISE` solves `.OP` first, freezes every nonlinear device at its DC small-signal slope (`G_eq`, `g_m`), and evaluates noise around that operating point — which is why our custom `AudioSoftClipper` in **[Lab 17](solver-lab-17-custom-audio-component-junior-guide.md)** plugs straight into `Yᵀ` via `INoiseBehavior`!
