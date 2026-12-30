# Solver Lab 16 Guide: `.NOISE` Analysis & the Adjoint Transpose Trick (`Yᵀ · z = e_out`)

[Open Interactive Lab 16](../../../interactive/solver-lab-16-noise-adjoint-matrix.html) · [All 17 Solver Labs](README.md) · [Deep-Dive Chapters: `.NOISE`](../../noise.md) · [Analyses](../analyses.md#noise) · [← Lab 15: Live Adaptive `.TRAN`](solver-lab-15-live-adaptive-tran-junior-guide.md) · [Lab 17: Build a Custom Audio Component →](solver-lab-17-custom-audio-component-junior-guide.md)

**Every real resistor in your audio preamp is a tiny hiss generator.** At room temperature ($300.15\text{ K}$), thermal electron motion gives every resistor `R` an unavoidable **Johnson-Nyquist noise** spectral density:

$$S_{i,R} = \frac{4 k_B T}{R} = 4 k_B T G \quad [\text{A}^2/\text{Hz}] \qquad \Longleftrightarrow \qquad S_{v,R} = 4 k_B T R \quad [\text{V}^2/\text{Hz}]$$

At $300.15\text{ K}$, $4 k_B T \approx 1.658 \times 10^{-20}\text{ W/Hz}$, so a `1 kΩ` resistor hisses at **`4.07 nV/√Hz`**, a `10 kΩ` resistor at **`12.9 nV/√Hz`**, and a `100 kΩ` resistor at **`40.7 nV/√Hz`**! Active junctions (diodes, BJTs, tubes) add **shot noise** ($S_{i,\text{shot}} = 2 q |I|$) on top.

Now here is the million-dollar solver question: **if your guitar amp or RIAA phono stage has `K = 100` noisy components, does `SpiceSharp` really solve `Y(jω) · v = e_k` 100 separate times at every single frequency?**

**No! It solves just ONCE per frequency — by flipping `Y` into its transpose `Yᵀ` and reusing the exact `L · U` factors `.AC` already built!**

> **Watch `Y` flip to `Yᵀ` and HEAR preamp hiss live!** Open the offline
> [Solver Lab 16 Interactive Playground](../../../interactive/solver-lab-16-noise-adjoint-matrix.html)
> to drag `R_in` from `1 kΩ → 100 kΩ`, toggle **WebAudio Filtered Hiss**, turn on an
> RIAA/cab treble filter `C_filt`, and compare Adjoint `Yᵀ` (`1` solve) vs. Naive
> Forward `Y` (`100` solves)!

---

## If You're Still Confused, Start With These Six Sentences

1. **Every resistor generates random thermal hiss (`4kTG`) and every diode/tube current generates electron shot noise (`2q|I|`).** Because those microscopic random fluctuations are uncorrelated, their **noise powers (`V²/Hz`) simply ADD** at the output!
2. **Doing `.NOISE` the naive way (`1` matrix solve per noisy resistor) would take `100` solves at EVERY frequency** on a 100-part mixing console — brutally slow!
3. **The Adjoint Transpose Trick (`Yᵀ · z = e_out`) solves ALL 100 noisy parts in ONE SINGLE SOLVE!** Instead of pushing `1 A` forward from each part one by one, `SpiceSharp` pulls `1 A` *backward* from the output node through the transposed matrix `Yᵀ`!
4. **Even better: `SpiceSharp` doesn't even re-factor `Yᵀ`!** Because `.AC` already computed `Y = L · U`, transposing gives `Yᵀ = Uᵀ · Lᵀ` — so `Solver.SolveTransposed(z)` reuses the existing `L` and `U` factors for almost zero cost!
5. **The resulting vector `z` gives every single node's exact sensitivity (`|z_p − z_n|` in Ohms) to the output.** In our preamp, `|z_g| = 357 kΩ` while `|z_out| = 19.7 kΩ` — squaring that ratio (`330×`!) explains why **`R_in` (`10 kΩ`) causes `90.8%` of all preamp hiss while `R_p` (`20 kΩ`) causes only `0.1%`!**
6. **Output filtering (`C_filt`) lowers *output* hiss above `5.3 kHz`, yet *input-referred noise* stays razor-flat (`13.5 nV/√Hz`).** Because dividing output noise by `|H(jω)|²` cancels any downstream filter, you can't cheat input-referred noise with a treble-cut cap!

### What This Lab Is NOT

- **Not simulating random white-noise waveforms in `.TRAN`.** Just like `.AC` ([Lab 8](solver-lab-08-ac-complex-matrix-junior-guide.md)), `.NOISE` freezes the DC `.OP` operating point and computes exact analytic power spectral densities (`V²/Hz`) in the frequency domain!
- **Not adding noise voltages directly (`V1 + V2`).** Uncorrelated noise adds in **power (root-sum-of-squares, `√(v1² + v2²)`)** — two equal `10 nV/√Hz` resistors combine to `14.14 nV/√Hz` (`+3 dB`), NOT `20 nV/√Hz`!
- **Not saying "bigger resistors are always noisier" without checking series vs. shunt!** In series (`R_in`), noise voltage is `4kTR` (bigger = noisier!); in shunt to ground (`R_g` in parallel with small `R_in`), noise current is `4kT/R_g` (**bigger `R_g` = QUIETER!**).
- **Not slowing down as you add more noisy resistors.** Whether a circuit has `3` resistors or `300` resistors, `.NOISE` STILL executes **1 forward `.AC` solve + 1 transposed adjoint solve** per frequency!
- **Not ignoring custom C# components.** Any custom component implementing `INoiseBehavior` (like `AudioSoftClipper` in [Lab 17](solver-lab-17-custom-audio-component-junior-guide.md)!) plugs straight into `Yᵀ` automatically!

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine you own a **100-room haunted mansion** where **every single room has a leaky dripping faucet** (our 100 noisy resistors!), and you are standing in the **Basement Listening Room (Output `out`)** holding a microphone! You want to know: *"How loud is EACH of the 100 rooms' drips from down here in the basement?"*

- **The Exhausting Naive Way (`100` Forward Solves):**
  Walk all the way up to Room #1, tap the pipe, run back down to the basement to measure the sound. Climb back up to Room #2, tap, run back down... Repeat **`100` times** for EVERY musical pitch (`20 Hz, 25 Hz, 30 Hz... 20 kHz`)! You collapse from exhaustion!
- **The Adjoint Transpose Genius Shortcut (`Yᵀ · z = e_out` — `1` Backward Solve!):**
  Flip all the one-way megaphones (`+gm` amplifiers) in the mansion **BACKWARDS (`Y → Yᵀ`)**! Now stay right inside the **Basement Listening Room** and fire **ONE SINGLE SHOUT (`e_out = 1 A`)** upward into the reversed pipes!
  In ONE instant, your shout echoes up into **ALL 100 ROOMS AT ONCE**!
  - Room `out` (the basement itself, plate resistor `R_p`) hears a normal **`20 kΩ`** echo.
  - Room `g` (the first preamp input stage, `R_in` and `R_g`, sitting BEFORE the `36.4×` amplifier!) gets blasted by a gigantic **`357 kΩ`** echo!
  Now square each room's echo (`|z_p − z_n|²`), multiply by its local drip rate (`4kTG`), and add them up — **ALL 100 ROOMS MEASURED IN ONE SINGLE SHOUT!**

**And look at the #1 Audio Engineering Lesson that jumps straight out of that echo:**
Because Room `g` sits *before* the amplifier, its echo is **`18×` louder in voltage (`330×` louder in noise power!)** than the basement! So a modest `10 kΩ` input resistor (`R_in`) produces **`90.8%`** of the entire preamp's audible hiss, while a `2×` larger `20 kΩ` plate resistor (`R_p`) produces a measly **`0.1%`**!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every noise-physics and adjoint-matrix term in Lab 16 decoded in plain English:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **Johnson-Nyquist Thermal Noise** | Unavoidable white hiss generated by thermal electron jiggling inside every resistor: $S_v = 4 k_B T R$, $S_i = 4 k_B T G$. | Microscopic heat fizz inside every warm resistor — even with `0 V` applied! |
| **Boltzmann Constant (`k_B`)** | `1.3806 × 10⁻²³ J/K`; at `27 °C` (`300.15 K`), `4·k_B·T = 1.658 × 10⁻²⁰ W/Hz`. | Converts room temperature (Kelvin) into thermal energy per Hertz. |
| **Shot Noise (`2q\|I\|`)** | Random hiss caused because DC current flows as individual discrete electrons (`q = 1.602 × 10⁻¹⁹ C`) crossing a barrier! | The quiet pitter-patter of individual raindrops hitting a tin roof! |
| **Spectral Density (`nV/√Hz`)** | Noise voltage in a `1 Hz`-wide slice (`√(V²/Hz)`). Multiply by `√Bandwidth` (`√20,000 ≈ 141`) to get audio-band RMS hiss! | Measuring rain intensity per square inch before multiplying by roof size! |
| **Uncorrelated Power Addition** | Independent noise sources add in **variance (`V²/Hz`)**, NEVER in volts (`V_tot = √(V_1² + V_2²)`). | Two independent crowds murmuring — their sound *energies* add together. |
| **Adjoint Matrix (`Yᵀ`)** | Transpose of `Y(jω)` (swapping rows ↔ columns), turning forward gain (`g → out`) into backward sensitivity (`out → g`)! | Running every one-way amplifier megaphone in reverse! |
| **Adjoint Transfer Impedance (`z_i`)** | Complex entry of `z = (Yᵀ)⁻¹ · e_out` (in Ohms!): exact `∂V_out / ∂I_i` from node `i` to the output! | How loud a `1 A` test drip at node `i` sounds at the output speaker. |
| **`Solver.SolveTransposed(z)`** | Solves `Uᵀ · Lᵀ · z = e_out` by reusing `.AC`'s existing `L · U` factors — **zero extra matrix factorization!** | Re-reading an already-sorted lookup table backwards for free! |
| **Output-Referred Noise (`onoise`)** | Total hiss measured directly at `V(out)` (in `V²/Hz` or `nV/√Hz`) — rolls off whenever `C_filt` cuts treble! | The hiss you actually hear coming out of the preamp's output jack. |
| **Input-Referred Noise (`inoise`)** | `onoise / \|H(jω)\|²` — equivalent hiss placed at `VIN` to compare fairly against a mic or guitar pickup! | Dividing speaker hiss by amplifier volume to measure how quiet the input stage truly is! |
| **Integrated RMS Hiss (`µV rms`)** | Square root of the area under `OutputNoiseDensity(f)` from `20 Hz` to `20 kHz` (`√∫ S_out(f) df`)! | Total audible hiss volume across the entire human hearing band! |
| **`INoiseBehavior`** | `SpiceSharp` interface calling `Compute()` right after `NzIterate()` fills `CPos`/`CNeg` with the solved `z` vector! | Every noisy component reading its own echo `\|z_p − z_n\|²` in one quick loop! |

</details>

---

## Visual Summary: How to Read Both Lab 16 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 16 Matrix Flip & Noise Spectrum Plot](../../../figures/solver-lab-16-noise-adjoint-matrix-plot.svg) | **Left:** Forward lower-triangular matrix `Y` (`+gm` below diagonal) flipping across the diagonal into upper-triangular Adjoint **`Yᵀ`** (`+gm` above diagonal!). **Right:** Audio-band (`20 Hz – 20 kHz`) spectral density showing teal **Output Noise** (`~483 nV/√Hz` rolling off past `5.3 kHz` due to `C_filt`) vs. dashed indigo **Input-Referred Noise** staying razor-flat at **`13.5 nV/√Hz`**! | Right: notice the shaded area under the teal output curve — taking the square root of that area gives total `20 Hz – 20 kHz` RMS hiss (`~45 µV rms`), while dividing by gain `\|H(f)\|` flattens out `C_filt`'s roll-off completely! |
| [Lab 16 Preamp Forward/Backward Flow & Hiss Share Diagram](../../../figures/solver-lab-16-noise-adjoint-matrix-diagram.svg) | **Left:** Runnable 2-node transconductance preamp schematic (`RIN = 10 kΩ`, `RG = 100 kΩ`, `GAMP = 2 mS`, `RP = 20 kΩ`, `CFILT = 1.5 nF`) overlaid with teal **Forward Gain (`36.4× →`)** and red **Backward Adjoint (`← \|z_g\| = 357 kΩ!`)**. **Right:** Horizontal bar chart of exact hiss shares (**`RIN: 90.8%`**, **`RG: 9.1%`**, **`RP: 0.1%`**) + **`100 Parts → 1 Solve!`** badge! | Right: one glance at the red `90.8%` bar vs. tiny `0.1%` bar teaches the #1 rule of low-noise audio design — optimize your input stage first! |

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

![Solver Lab 16 diagram showing forward admittance matrix Y flipping into upper-triangular adjoint transpose Y^T on the left, and audio preamp output versus flat input-referred noise density from 20 Hz to 20 kHz on the right.](../../../figures/solver-lab-16-noise-adjoint-matrix-plot.svg)

![Solver Lab 16 diagram showing the preamp forward versus backward adjoint sensitivity flow on the left and the per-resistor hiss share bar chart on the right.](../../../figures/solver-lab-16-noise-adjoint-matrix-diagram.svg)

---

## 2. Why `Yᵀ` Explains the #1 Rule of Low-Noise Audio Design

Look at our 2-node transconductance preamp (`R_in = 10 kΩ`, `R_g = 100 kΩ`, `g_m = 2 mS`, `R_p = 20 kΩ`, `C_filt = 1.5 nF`, passband gain `|A_v| = 36.4×` = `31.2 dB`):

```text
Forward AC matrix Y (signal pushes g → out):        Adjoint matrix Yᵀ (sensitivity pulls out → g):
[ Y_in     0    ] [ v_g   ]   [ G_in·Vin ]          [ Y_in   +gm  ] [ z_g   ]   [ 0 ]
[ +gm     Y_out ] [ v_out ] = [    0     ]          [  0     Y_out] [ z_out ] = [ 1 ]
```

| Component | Position in Amp | Adjoint Weight `\|z_p − z_n\|` @ 1 kHz | Output Noise Density | Share of Total Hiss |
| :--- | :--- | :---: | :---: | :---: |
| **`R_in` (`10 kΩ`)** | Input / Grid stopper (`in ↔ g`) | **`357 kΩ`** (`z_in = 0`) | **`460 nV/√Hz`** | **`90.8%`** |
| **`R_g` (`100 kΩ`)** | Grid-leak (`g ↔ 0`) | **`357 kΩ`** | **`146 nV/√Hz`** | **`9.1%`** |
| **`R_p` (`20 kΩ`)** | Plate load (`out ↔ 0`) | **`19.7 kΩ`** (NOT amplified!) | **`17.8 nV/√Hz`** | **`0.1%`** |
| **Total Preamp** | Combined uncorrelated sum | Passband gain `36.4×` | **`483 nV/√Hz` (`13.5 nV/√Hz` in)** | **`100.0%`** |

---

## Slow-Motion Freeze-Frame: Compute Every Single `nV/√Hz` Number by Hand at `100 Hz`!

At `100 Hz`, `C_filt = 1.5 nF` is tiny (`X_C = 1.06 MΩ ≫ 20 kΩ`), so every number is pure real! Let `4 k_B T = 1.658 × 10⁻²⁰ W/Hz`:

```text
Step 1 — Solve Adjoint Yᵀ · z = [0, 1]ᵀ in 2 lines:
  • Row 2:  Y_out · z_out = 1  -->  z_out = 20.0 kΩ!
  • Row 1:  Y_in · z_g + gm · z_out = 0  (where Y_in = 1/10k + 1/100k = 0.11 mS -> Z_in = 9.091 kΩ)
            z_g = -gm · Z_in · z_out = -(2 mS)(9.091 kΩ)(20.0 kΩ) = -363.6 kΩ!
            (Note: node 'in' is tied to AC ground by VIN, so z_in = 0!)

Step 2 — Multiply Each Resistor's 4kTG by |z_p - z_n|²:
  • RIN (G = 100 µS, |z_in - z_g| = 363.6 kΩ):
      S_RIN = 1.658e-20 × 1e-4 × (363,600)² = 2.192 × 10⁻¹³ V²/Hz  -->  √ = 468.2 nV/√Hz!
  • RG  (G =  10 µS, |z_g - 0|    = 363.6 kΩ):
      S_RG  = 1.658e-20 × 1e-5 × (363,600)² = 2.192 × 10⁻¹⁴ V²/Hz  -->  √ = 148.1 nV/√Hz!
      (Exactly 10× less power than RIN because RG is 10× bigger in parallel!)
  • RP  (G =  50 µS, |z_out - 0|  =  20.0 kΩ):
      S_RP  = 1.658e-20 × 5e-5 × (20,000)²  = 3.316 × 10⁻¹⁶ V²/Hz  -->  √ =  18.2 nV/√Hz!

Step 3 — Add Uncorrelated Powers & Compute Input-Referred Noise:
  • Total Output PSD:  S_out = (2.192 + 0.2192 + 0.0033) × 10⁻¹³ = 2.415 × 10⁻¹³ V²/Hz
  • Output Density:    √S_out = 491.4 nV/√Hz!   (Shares: RIN = 90.8%, RG = 9.1%, RP = 0.14%!)
  • Passband Gain:     |H|    = (100k / 110k) × (2 mS × 20 kΩ) = 36.36×
  • Input-Referred:    491.4 nV/√Hz ÷ 36.36 = 13.51 nV/√Hz!
```
Every single digit matches `SpiceSharp`'s live `.NOISE` unit test (`491 nV/√Hz` out, `13.51 nV/√Hz` in, `90.8% / 9.1% / 0.1%` shares)!

---

## What If I Break It? (4 Concrete Everyday Scenarios & What Actually Happens)

### Scenario 1 — The Healthy Sweet Spot: Small `R_in` (`1–10 kΩ`) + Large `R_g` (`100 kΩ–1 MΩ`)
- **What's happening:** Input series resistance is kept small while shunt grid-leak `R_g` is large (tiny `4kT/R_g` noise current!).
- **What you measure & hear:** Clean, quiet `13.5 nV/√Hz` input floor (`~45 µV rms` total hiss across `20 Hz – 20 kHz` → **`+87 dB` SNR** vs. `1 Vrms`!).

### Scenario 2 — Beginner Mistake #1: Dropping a Giant `100 kΩ` Grid-Stopper Resistor at the Input!
- **What goes wrong:** You swap `R_in` from `10 kΩ` to `100 kΩ` to tame RF radio pickup on a sensitive phono/mic preamp!
- **What you actually see & hear:** Input-referred noise jumps from `13.5 → 57.6 nV/√Hz` — destroying your SNR by **`−12.6 dB`** (over `4×` louder hiss!)!
- **The 1-step fix:** Keep series input stoppers as small as practical (`1 kΩ–10 kΩ` for low-noise preamps; reserve `68 kΩ` only for high-gain guitar amps where guitar pickups already have `10 kΩ` DC resistance!).

### Scenario 3 — Beginner Mistake #2: Thinking a Smaller Shunt `R_g` (`100 kΩ → 10 kΩ`) Makes the Amp Quieter!
- **What goes wrong:** You remember *"smaller resistor = less `4kTR` noise"* and shrink shunt grid-leak `R_g` from `100 kΩ` down to `10 kΩ`!
- **What you actually see:** Because `R_g` is wired in **shunt** to ground (parallel with `R_in`), shrinking `R_g` increases its noise current `4kT/R_g` **`10×`** AND cuts your signal gain in half — **making input-referred noise WORSE!**
- **The 1-step fix:** Remember the rule: **Series resistors want to be SMALL; Shunt bias resistors want to be LARGE!**

### Scenario 4 — Beginner Mistake #3: Adding `AC 0` (or Omitting `AC 1`) on `VIN` in `.NOISE V(out) VIN`!
- **What goes wrong:** `.NOISE` needs forward gain `H(jω) = V(out) / V(in)` to compute `InputNoiseDensity = OutputNoiseDensity / |H|²`.
- **What you actually see:** Without an AC stimulus on `VIN`, `|H| = 0` → `InputNoiseDensity` becomes `Infinity` / `NaN`!
- **The 1-step fix:** Always put **`AC 1`** on your `.NOISE` reference input source `VIN`!

---

## 3. Guided Exercises in Interactive Lab 16

Open [solver-lab-16-noise-adjoint-matrix.html](../../../interactive/solver-lab-16-noise-adjoint-matrix.html) and try:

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

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Solver Lab 16 - Audio...` | **Title line.** Names our 2-node audio preamp `.NOISE` adjoint verification. |
| **2** | `VIN in 0 DC 0 AC 1` | Reference input source (`AC 1`) used to measure forward gain `H(jω)` for input-referred noise! |
| **3–4** | `RIN 10k`, `RG 100k` | Input series stopper (`90.8%` of hiss!) + shunt grid-leak (`9.1%` of hiss!). |
| **5–7** | `GAMP 2m`, `RP 20k`, `CFILT 1.5n` | `36.4×` transconductance gain stage + plate load (`0.1%` of hiss!) + `5.3 kHz` treble-smoothing cap. |
| **8** | `.NOISE V(out) VIN DEC 20 20 20k` | Runs forward `.AC` + 1 transposed Adjoint `Yᵀ` solve at 20 points/decade across the full `20 Hz – 20 kHz` hearing band! |
| **9–11** | `.PRINT NOISE` & `.MEAS` | Verifies output noise rolls off sharply between `100 Hz` and `10 kHz` due to `CFILT`! |
| **12** | `.END` | **End of netlist.** |

</details>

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

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. Wait — why does a *larger* grid-leak resistor `R_g` (`100 kΩ → 1 MΩ`) actually *lower* noise here?**
  Look at the parallel current-noise formula $S_{i,R_g} = 4 k_B T / R_g$! Because `R_g` is wired in *shunt* to ground in parallel with a much smaller `R_in = 10 kΩ`, the node impedance `Z_in = R_in || R_g` is controlled by `R_in` (`~10 kΩ`). Making `R_g` larger *shrinks* its noise current $4k_BT/R_g$ while barely changing `Z_in`! (By contrast, if the input jack is unplugged so `R_in = ∞`, then `Z_in = R_g` and a bigger `R_g` makes *more* noise: $4k_B T R_g$!)
- **2. Why don't ideal capacitors (`CFILT`) and inductors add thermal noise of their own?**
  Ideal reactive components (`C` and `L`) store and release energy without dissipating heat (`Re(Z) = 0`), so by the Fluctuation-Dissipation Theorem they generate **zero** thermal noise! Only resistive loss (`R`, `ESR`, `DCR`) and current-carrying junctions (`2q|I|`) create hiss!
- **3. How does `SpiceSharp` integrate total RMS noise across a logarithmic decade sweep?**
  `Noise` integrates `OutputNoiseDensity` piecewise on a log-log scale between adjacent frequency points (`TotalOutputNoise` / `TotalInputNoise`), and our C# loop above cross-checks the same integral directly with trapezoidal rule!
- **4. Does `SpiceSharp`'s `.NOISE` handle nonlinear circuits like tubes or diodes?**
  Yes! Just like `.AC` ([Lab 8](solver-lab-08-ac-complex-matrix-junior-guide.md)), `.NOISE` solves `.OP` first, freezes every nonlinear device at its DC small-signal slope (`G_eq`, `g_m`), and evaluates noise around that operating point — which is why our custom `AudioSoftClipper` in **[Lab 17](solver-lab-17-custom-audio-component-junior-guide.md)** plugs straight into `Yᵀ` via `INoiseBehavior`!

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** A mixing console has `250` noisy resistors and transistors. At each `.NOISE` frequency point, how many transposed adjoint matrix solves (`Yᵀ · z = e_out`) does `SpiceSharp` execute?
   - *Peek:* **Exactly ONE (`1`)!** (Not `250` — and it doesn't even re-factor `L · U`!)
2. **Puzzle 2:** Two identical `10 kΩ` resistors (each `12.9 nV/√Hz`) are wired in series. What is their combined noise voltage density?
   - *Peek:* `√(12.9² + 12.9²) = 12.9 × √2 =` **`18.2 nV/√Hz`** (equals one `20 kΩ` resistor — noise adds in *power*, NOT linearly!).
3. **Puzzle 3:** In our preamp, `R_in = 10 kΩ` sits at the input and `R_p = 20 kΩ` sits at the plate output. Why does `R_in` produce `~660×` more output noise power than `R_p` even though `R_p` is twice as big?
   - *Peek:* Because `R_in`'s hiss gets amplified by the stage's `36.4×` gain (`330×` power boost via `|z_g / z_out|²`), whereas `R_p`'s hiss sits AFTER the gain stage and isn't amplified!
4. **Puzzle 4:** Adding a `10 nF` treble-cut capacitor across the preamp's *output* cuts audible output hiss in half. What happens to the preamp's **input-referred noise density** (`nV/√Hz`) at `10 kHz`?
   - *Peek:* **Nothing — it stays flat!** Because input-referred noise divides output noise by `|H(jω)|²`, any output filter attenuates signal and noise equally and cancels right out!
