# Solver Lab 17 Guide: Build a Complete 5-Behavior Custom `SpiceSharp` Audio Component

[Open Interactive Lab 17](../../../interactive/solver-lab-17-custom-audio-component.html) · [All 17 Solver Labs](README.md) · [← Lab 16: `.NOISE` & Adjoint `Yᵀ`](solver-lab-16-noise-adjoint-matrix-junior-guide.md)

In [Lab 11](solver-lab-11-entity-behavior-lifecycle-junior-guide.md) you met `SpiceSharp`'s `Entity` → `Behavior` pattern with a minimal DC-only `CubicResistor`. That raises the ultimate internals question: **what does it take to write a *production-grade* custom C# audio component that works cleanly across EVERY SPICE analysis — `.TEMP`, `.OP`, `.DC`, `.AC`, `.TRAN`, AND `.NOISE`?**

Meet **`AudioSoftClipper`**: a realistic 2-pin Tube-Screamer / overdrive-pedal anti-parallel diode clipper ($I(V) = 2 I_s \sinh(V / N V_T) + G_{\text{leak}} V$) with a built-in junction/snubber capacitor `C_j`, thermal voltage drift $V_T(T) = k_B T / q$, and shot noise $2 q I$ — implemented in one clean C# `Component<T>` by stacking **5 `SpiceSharp` behavior interfaces**!

> **Break any behavior live and listen to the clipper!** Open the offline
> [Solver Lab 17 Interactive Playground](../../../interactive/solver-lab-17-custom-audio-component.html)
> to click any of the 5 behavior layers ON/OFF (watch `.AC` collapse to flat `0 dB`, `.TEMP 85` freeze, `.NOISE` report fake `0.0 nV/√Hz`, or Newton stop early!), and click **🔊 Audition AudioSoftClipper** to hear the drive & `C_j` snubber live!

---

## If You're Still Confused, Start With These Six Sentences

1. **A custom `SpiceSharp` component is a C# class that plugs into the solver.**
   Instead of describing a device as many tiny subcircuit elements, you write
   its equations and matrix stamps directly.
2. **The component uses a five-behavior inheritance stack.** Each behavior
   supplies the part of the device needed by one analysis: DC biasing, AC
   small-signal, transient, noise/parameters, and event/state handling. The
   solver calls the appropriate behavior at the right time.
3. **`CreateBehaviors` wires the layers together.** It clones parameters and
   builds the behavior objects; the component's behaviors then expose the
   currents, charges, conductances, and derivatives the solver stamps.
4. **`AudioSoftClipper` is the concrete example.** It implements a smooth
   soft-clipping transfer curve; the plot compares `27 °C` and `85 °C` responses
   to show that temperature/parameters actually change the model.
5. **All behaviors must agree.** DC, AC, transient, and noise calculations must
   use the same device equations and derivatives; otherwise `.OP` and `.TRAN`
   disagree or Newton fails to converge.
6. **Custom components are a performance and reuse tool.** They run faster than
   expanded behavioral subcircuits and are reusable from C# code, parsed
   netlists, and `.SUBCKT` libraries, but they must be validated against the
   reference model.

### What This Lab Is NOT

- **Not just overriding one method.** A complete component must implement every
  analysis behavior it supports and keep them mathematically consistent.
- **Not an approximation-free shortcut.** A custom component is still a model;
  if its equations or derivatives are wrong, it is fast and wrong.
- **Not only for C# users.** The goal is parity across pure SpiceSharp,
  parser-created circuits, and text netlists; a custom component should behave
  the same wherever it is used.
- **Not a replacement for testing.** Compare DC, AC, transient, and noise
  results against the reference implementation and check convergence.
- **Not magic performance.** The speedup comes from eliminating extra internal
  entities/rows and computing derivatives analytically, not from skipping
  physics.

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Does **"Implementing a 5-Behavior C# Component with `ElementSet<Complex>`, `IDerivative`, and Adjoint `Yᵀ` Shot Noise"** sound like an alien spaceship manual? Breathe easy — let's translate the entire architecture into a **5-hat restaurant actor**!

Imagine you invent a brand-new guitar-pedal part called **`AudioSoftClipper`** (two tiny silicon diodes wired head-to-toe like a classic Tube Screamer overdrive, plus a tiny treble-smoothing capacitor `C_j`). Now you want to drop your new part into `SpiceSharp` so **every single bench test works automatically** — `.OP`, `.DC`, `.TEMP`, `.AC`, `.TRAN`, and `.NOISE`.

Here is the secret behind `SpiceSharp`'s design:
- **Your `Component` (`AudioSoftClipper`) is just the blueprint on paper** — it only holds your part's name (`"DCLIP1"`), its two wire names (`"out"`, `"0"`), and its settings (`Is = 10 nA`, `N = 2.0`, `Cj = 10 nF`). By itself, a blueprint does **zero math**!
- When you press **Run** on a simulation, `SpiceSharp` calls **`CreateBehaviors(sim)`** and asks: *"Hey blueprint, put on the right worker uniform for TODAY'S test!"*
- Because real electronic tests build on top of each other (you can't measure `.AC` frequency response until you first find the `.OP` DC bias, and you can't find `.OP` DC bias until you first check `.TEMP` room temperature!), we dress our actor in a **5-layer stack of coats** — each coat inherits everything from the coat underneath:
  1. **Coat 1 — The Thermometer (`ITemperatureBehavior`):** Walks onto the stage *first* and checks the room thermometer! Is the guitar pedal sitting in a cool `27 °C` bedroom or baking at `85 °C` under hot stage lights? Hot silicon clips **earlier and squishier** (`±0.39 V` instead of `±0.53 V`)!
  2. **Coat 2 — The DC Sculptor & Referee (`IBiasingBehavior` + `IConvergenceBehavior`):** Puts on Coat 1, plus draws the exact smooth S-curve of two opposing diodes (`2·Is·sinh(...)`) into the matrix — AND acts as a strict referee (`IsConvergent()`) who yells *"Hold it! Try one more Newton guess!"* if the currents don't balance to the microamp!
  3. **Coat 3 — The Frequency Sweeper (`IFrequencyBehavior`):** Puts on Coats 1 + 2! Once DC finishes, it freezes the diode's DC slope and adds the `10 nF` snubber capacitor's treble roll-off (`jω·C_j`) for `.AC` Bode plots!
  4. **Coat 4 — The Time-Traveler (`ITimeBehavior`):** Puts on Coats 1 + 2! Instead of hardcoding `2C/dt`, it borrows `SpiceSharp`'s built-in charge tracker (`IDerivative`), so your snubber capacitor tracks `Q = C · V` cleanly whether the user picks `Trapezoidal`, `Gear`, `FixedTrap`, or `FixedEuler`!
  5. **Coat 5 — The Hiss Detective (`INoiseBehavior`):** Puts on Coats 1 + 2 + 3! Plugs straight into `SpiceSharp`'s Adjoint `Yᵀ` noise engine so `.NOISE` reports the real microscopic "raindrops-on-a-tin-roof" electron shot noise (`2qI`) instead of lying with a fake `0.0 nV/√Hz`!

**And why does `AudioSoftClipper` use `sinh(x)` instead of two separate diodes?**
Because wiring Diode 1 forward (`I_s·(e^x − 1)`) in parallel with Diode 2 backward (`−I_s·(e^(−x) − 1)`) cancels the `−1` and `+1` cleanly into `I_s·(e^x − e^(−x))` — which mathematicians nicknamed **`2 · I_s · sinh(x)`**! That turns two diodes + one snubber cap into **one ultra-fast, smooth, symmetrical guitar-overdrive component!**

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every C# interface, math symbol, and SPICE term in this lab decoded in one friendly sentence:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **`Component<T>` (Entity)** | The inert schematic part holding wire connections and user parameters (`AudioSoftClipperParams`). Does no math itself! | A recipe card sitting on the kitchen counter. |
| **`Behavior` / `BehaviorContainer`** | The live C# worker object created by `CreateBehaviors()` that actually stamps numbers into the simulator's matrix. | The chef reading the recipe card and actually cooking. |
| **`ITemperatureBehavior`** | Layer 1: runs once before solving (or on `.TEMP`) to compute temperature-dependent physics (`V_T`, `I_s(T)`). | Checking the oven thermometer before baking. |
| **`IBiasingBehavior`** | Layer 2a: stamps the device's DC Norton companion (`G_eq`, `I_eq`) into the real MNA matrix on every Newton iteration. | Updating the balance weights on a scale until both pans level out. |
| **`IConvergenceBehavior`** | Layer 2b: double-checks `\|i_predicted − i_actual\| <= tol` so Newton-Raphson never quits early on a steep diode knee. | A quality inspector refusing to ship a box until the weight is exact. |
| **`IFrequencyBehavior`** | Layer 3: runs during `.AC` sweeps, stamping complex admittance `G_eq + jω·C_j` into the complex matrix. | Testing a speaker with every pitch from `20 Hz` to `20 kHz`. |
| **`ITimeBehavior`** | Layer 4: runs during `.TRAN` movies, integrating capacitor charge `Q = C_j · V` across time steps via `IDerivative`. | Flipping through frames of a slow-motion movie while remembering the last frame. |
| **`INoiseBehavior` / `INoiseSource`** | Layer 5: plugs real thermal (`4kTR`) and shot (`2qI`) hiss sources into `.NOISE`'s Adjoint `Yᵀ` sweep. | Holding a sensitive microphone up to the pedal to hear its background hiss. |
| **`V_T = k_B T / q`** | **Thermal voltage** of electrons (`25.86 mV` at `27 °C`, climbing to `30.86 mV` at `85 °C`). Sets how sharply diodes bend. | How fast warm water molecules jiggle compared to cold water. |
| **`I_s(T)`** | **Diode saturation current** (`10 nA` at `27 °C`). Roughly **doubles every `+10 °C`**, making hot diodes turn ON earlier (`±0.39 V` at `85 °C`!). | Butter melting faster on a hot frying pan — needs less pressure to spread. |
| **`sinh(x)` & `cosh(x)`** | Hyperbolic sine `(e^x − e^(−x))/2` (anti-parallel diode current!) and cosine `(e^x + e^(−x))/2` (its exact slope AND total shot-noise current!). | Two identical slides pointing opposite directions glued back-to-back. |
| **`C¹` Linear Continuation (`lim = 20`)** | Above `\|x\| > 20` (`~1.03 V`), smoothly replaces exponential growth with a straight tangent line so `Math.Sinh()` NEVER overflows to `Infinity`/`NaN`! | Putting a guard rail on a steep roller coaster so the cart never flies off the track. |
| **`ElementSet<double>` / `<Complex>`** | Pre-cached pointers straight to our 4 matrix cells `(p,p), (p,n), (n,p), (n,n)` — lets `Load()` run with **zero heap allocations (Zero GC)**! | Bookmarking 4 exact cells in Excel so you never search for them again. |
| **Norton Companion (`G_eq`, `I_eq`)** | Replaces a curved diode at one Newton guess with a straight tangent resistor (`G_eq`) plus an offset current (`I_eq = I − G_eq · V`). | Approximating a curved hill at your feet with a flat wooden plank touching the ground. |
| **`IDerivative` (`qCap`)** | `SpiceSharp`'s universal charge-differentiation helper — automatically computes exact `dQ/dt` for Trap, Gear, FixedTrap, AND FixedEuler! | A universal power adapter that works in every country's wall socket. |
| **`CState.Laplace`** | The complex frequency variable `s = jω = j·2πf` during `.AC` and `.NOISE` sweeps (so `s · C_j = jω·C_j`). | A shortcut symbol meaning "multiply by frequency and rotate phase by `90°`." |
| **Shot Noise (`2qI`) & `Yᵀ`** | Tiny electrical hiss created because current arrives as individual discrete electrons (`q = 1.602 × 10⁻¹⁹ C`), propagated to the output via Adjoint `Yᵀ`. | The quiet pitter-patter sound of individual raindrops hitting a metal roof. |

</details>

---

## Visual Summary: How to Read Both Lab 17 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Five-behavior inheritance stack and clipper plot](../../../figures/solver-lab-17-custom-audio-component-plot.svg) | Left: the five SpiceSharp component-behavior layers and how `CreateBehaviors` dispatches them. Right: `AudioSoftClipper` waveforms at `27 °C` vs. `85 °C` | Left: follow each layer from component API down to the matrix stamp it contributes; each analysis calls a different behavior. Right: read time horizontally and output voltage vertically; compare how temperature changes the clipping knee/amplitude (`±0.53 V` → `±0.39 V`). |
| [AudioSoftClipper circuit & two-branch inheritance tree diagram](../../../figures/solver-lab-17-custom-audio-component-diagram.svg) | Left: equivalent circuit of `AudioSoftClipper` (`RSER 4.7 kΩ` feeding anti-parallel `D1/D2` + `Cj = 10 nF` fused into ONE custom component). Right: exact two-branch C# inheritance tree (`TempBeh → BiasBeh` splitting into real `TimeBeh` vs. complex `FreqBeh → NoiseBeh`) and the "Most-Specific-First" dispatch rule. | Left: see how 3 physical parts collapse into 1 lean component (`2·Is·sinh(V/NVt)` + `3.4 kHz` snubber). Right: see why `TimeBeh` branches directly off `BiasBeh` instead of `FreqBeh` (because `.TRAN` has no `IComplexSimulationState`!). |

**How to read the inheritance diagram:** the component class is the public
front door (name, pins, parameters). Each behavior is a specialist that answers
one solver question: "What is the DC current?" "What is the small-signal
conductance?" "What charge/current update does this timestep need?" Keeping
those responsibilities separate is what lets the same device work in `.OP`,
`.AC`, and `.TRAN`. **How to read the clipper waveform:** the smooth curve is
the soft-clipping transfer function; changing temperature/parameters changes
where it bends, demonstrating that the custom component is genuinely evaluating
its device equations rather than returning a fixed shape.

---

## 1. The 5-Behavior Inheritance Stack (`CreateBehaviors` Dispatch)

Look at how `SpiceSharp`'s built-in `Resistor`, `Diode`, and our repo's [`KorenTriode`](../../../../SpiceSharpParser.CustomComponents/KorenTriode.cs) organize behaviors into a clean inheritance ladder — each layer adds one simulation capability on top of the previous layer:

| Layer | `SpiceSharp` Interface | Methods Implemented | What Happens If You Omit It |
| :---: | :--- | :--- | :--- |
| **1** | **`ITemperatureBehavior`** | `Temperature()` | `.TEMP 85` is ignored (`V_T` and `I_s(T)` stay frozen at `27 °C`!), and live knob updates can't recompute cached math. |
| **2** | **`IBiasingBehavior` + `IConvergenceBehavior`** | `Load()`, `IsConvergent()` | Without `Load()` the device is an open circuit; without `IsConvergent()` Newton can stop early on steep knees with huge KCL error! |
| **3** | **`IFrequencyBehavior`** | `InitializeParameters()`, `Load()` | `.AC` sweeps skip your component completely — dynamic conductance `G_eq` and `jω·C_j` roll-off vanish! |
| **4** | **`ITimeBehavior`** | `InitializeStates()`, `Load()` | `.TRAN` runs DC biasing only — `C_j` charge integration (`IDerivative`) vanishes, turning warm rounded clipping sharp and harsh! |
| **5** | **`INoiseBehavior`** (`INoiseSource`) | `Load()`, `Compute()`, `Initialize()` | `.NOISE` ([Lab 16](solver-lab-16-noise-adjoint-matrix-junior-guide.md)) ignores your device, reporting a fake `0.0 nV/√Hz` silent shot-noise floor! |

Notice the dispatch order inside `CreateBehaviors(ISimulation simulation)`: **`Noise` inherits `Frequency`, which inherits `Biasing`, which inherits `Temperature`** — so `CreateBehaviors` checks the **most specific** interface first (`INoiseBehavior` → `IFrequencyBehavior` → `ITimeBehavior` → `IBiasingBehavior`), registering **one** behavior instance that satisfies every base interface automatically!

> **Everyday Intuition — Building a Swiss-Army-Knife Audio Part (Why 5 Layers Matter!):**
> Imagine building a digital twin of a Tube Screamer diode clipper that behaves identically on every workbench instrument:
> * **Layer 1 (`ITemperatureBehavior`):** Knows your pedal sits on a hot outdoor stage (`85 °C` inside the chassis drops the silicon clipping knee from **`±0.53 V` down to `±0.39 V`** — earlier, squishier overdrive!).
> * **Layer 2 (`IBiasingBehavior` + `IConvergenceBehavior`):** Draws the exact smooth `sinh()` S-curve and refuses to let Newton-Raphson stop until currents balance to the microamp!
> * **Layer 3 (`IFrequencyBehavior`):** Tells `.AC` sweeps how the tiny `C_j` capacitor softens high-frequency fizz!
> * **Layer 4 (`ITimeBehavior`):** Tracks exact capacitor charge `Q = C · V` cleanly under **every** integration engine (`Trap`, `Gear`, `FixedTrap`, `FixedEuler`)!
> * **Layer 5 (`INoiseBehavior`):** Reports real physical **shot noise** (`2qI`) so you can compare diode hiss against op-amp hiss before soldering a single board!

![Solver Lab 17 diagram showing the 5-behavior SpiceSharp C# inheritance stack on the left and AudioSoftClipper soft-clipping waveforms at 27 C versus 85 C on the right.](../../../figures/solver-lab-17-custom-audio-component-plot.svg)

![Solver Lab 17 diagram showing the AudioSoftClipper equivalent circuit on the left and the two-branch C# five-behavior inheritance tree plus most-specific-first dispatch rule on the right.](../../../figures/solver-lab-17-custom-audio-component-diagram.svg)

---

## 2. Inside Each of the 5 Layers (Key Internals Tricks)

### Layer 1 — `ITemperatureBehavior`: Precomputing Physics Once
`Temperature()` runs **once** before DC biasing (and again if `.TEMP` sweeps or if `TubeAudioStudio` mutates a pot live on the audio thread!). Reading `ITemperatureSimulationState.Temperature` (in Kelvin) lets us compute:

```text
V_T    = (Constants.Boltzmann * T) / Constants.Charge   // 25.86 mV @ 27 °C → 30.86 mV @ 85 °C
Is(T)  = Is_nom * 2^((T - 300.15) / 10.0)               // silicon saturation current doubles ~every 10 °C
V_sc   = N * V_T                                        // shifts clipping knee down by ~2.4 mV/°C!
```

### Layer 2 — `IBiasingBehavior` + `IConvergenceBehavior`: Zero-GC Stamps & Newton Safety
In the constructor, cache the matrix pointers ONCE via `new ElementSet<double>(state.Solver, locs, rhs)` (zero heap allocations inside `Load()`!). To keep Newton-Raphson overflow-proof even under `100 V` input spikes, use a **$C^1$-smooth linear continuation** above `|v / V_sc| > 20`, stamp the Norton companion `G_eq` and `I_eq = I − G_eq · v`, and implement `IConvergenceBehavior.IsConvergent()`:

```text
i_predicted = i_prev + g_prev * (v_now - v_prev)
converged   = |i_predicted - i_now| <= reltol * max(|i_predicted|, |i_now|) + abstol
```

### Layer 3 — `IFrequencyBehavior`: Handing Off `.OP` Slope to `Complex` MNA
`InitializeParameters()` runs right after `.OP` finishes, freezing the DC tangent conductance `G_eq`. Then at every frequency `f`, `Load()` stamps `Complex y = G_eq + (complex.Laplace * C_j)` into `ElementSet<Complex>`!

### Layer 4 — `ITimeBehavior`: Charge-Conserving `IDerivative` Works With ALL Methods!
Never hardcode `2*C/dt` inside a custom component! Instead, ask `IIntegrationMethod` for `_q = method.CreateDerivative(true)`. Inside `InitializeStates()` set `_q.Value = C_j * v`, and inside `Load()` (when `!_time.UseDc`):

```csharp
_q.Value = Cj * v;
_q.Derive();
var info = _q.GetContributions(Cj, v); // Works automatically with Trap, Gear, FixedTrap, AND FixedEuler!
```

### Layer 5 — `INoiseBehavior`: Plugging Straight Into Lab 16's Adjoint `Yᵀ`
Because `Noise` inherits `Frequency`, you already have the complex node variables `cPos` and `cNeg`! Construct `new NoiseShot("shot", cPos, cNeg)` and `new NoiseThermal("leak", cPos, cNeg)`. Inside `Compute()`, `SpiceSharp` has ALREADY solved `Yᵀ · z = e_out` and stored `z_pos` / `z_neg` inside `cPos.Value` / `cNeg.Value` — so calling `_shot.Compute(iShotAbs)` automatically computes $2 q I \cdot |z_{\text{pos}} - z_{\text{neg}}|^2$ and integrates it across the frequency sweep!

---

## Slow-Motion Freeze-Frame: Follow ONE Guitar Note Through All 5 C# Layers!

Let's freeze time and trace **our real reference circuit (`VIN = 1.8 Vpk @ 1 kHz`, `RSER = 4.7 kΩ`, `Is = 10 nA`, `N = 2.0`, `C_j = 10 nF`)** through every single layer using baby-step arithmetic — so you see the exact numbers flying inside C#!

### Frame 1 — Layer 1 (`Temperature()`) Before Solving Starts: Cool Bedroom (`27 °C`) vs. Hot Stage (`85 °C`)
```text
At 27 °C (300.15 Kelvin — cool bedroom):
  • Thermal voltage:   Vt = (1.3806e-23 × 300.15) ÷ 1.6022e-19 = 0.02586 V (25.86 mV)
  • Softness scale:    VScale = N × Vt = 2.0 × 25.86 mV = 51.73 mV (0.05173 V)
  • Saturation curr:   IsTemp = 10 nA × 2^((300.15 - 300.15) ÷ 10) = 10 nA × 1.0 = 10.0 nA

Now crank the pedal to 85 °C (358.15 Kelvin — hot outdoor gig!):
  • Thermal voltage:   Vt = 25.86 mV × (358.15 ÷ 300.15) = 30.86 mV
  • Softness scale:    VScale = 2.0 × 30.86 mV = 61.72 mV (0.06172 V)
  • Temp rise:         358.15 - 300.15 = +58.0 °C  -->  58.0 ÷ 10.0 = 5.8 doublings!
  • Saturation curr:   IsTemp = 10 nA × 2^(5.8) = 10 nA × 55.72 = 557.2 nA (56x leakier!)
```

### Frame 2 — Layer 2 (`LoadBias()` + `IsConvergent()`) at Guitar Wave Peak (`VIN = +1.80 V`)
Watch how Newton-Raphson balances the `4.7 kΩ` resistor against our `sinh()` diode curve at **`27 °C`** vs. **`85 °C`**:

```text
At 27 °C (VScale = 0.05173 V, IsTemp = 10 nA) — Check V(out) = +0.53 V:
  • Current arriving from VIN through RSER (4.7 kΩ):
      I_res = (1.80 V - 0.53 V) ÷ 4,700 Ω = 1.27 V ÷ 4,700 Ω = 270 µA (0.270 mA).
  • Current swallowed by AudioSoftClipper (Eval at v = 0.53 V):
      x     = 0.53 ÷ 0.05173 = 10.245   (safely <= lim = 20, so exact sinh!)
      i     = 2 × 10 nA × sinh(10.245) ≈ 2 × 10 nA × 14,070 = 281 µA!  (Matches 270 µA at ~0.528 V!)
  • Tangent slope stamped into ElementSet<double>:
      g     = (2 × 10 nA ÷ 0.05173) × cosh(10.245) ≈ 0.00543 S  (acts like a 184 Ω soft clamp!)
      ieq   = 0.000281 - (0.00543 × 0.53) = -0.00260 A (-2.60 mA Norton offset!)
  • IsConvergent() referee check:
      Compares straight-line predicted current iPred against true iNow.
      Only returns TRUE when |iPred - iNow| <= 0.001 × max(|iPred|, |iNow|) + 1e-12!

Now re-check the EXACT SAME +1.80 V guitar peak at 85 °C (VScale = 0.06172 V, IsTemp = 557.2 nA):
  • Try V(out) = +0.39 V:
      I_res = (1.80 V - 0.39 V) ÷ 4,700 Ω = 1.41 V ÷ 4,700 Ω = 300 µA.
      x     = 0.39 ÷ 0.06172 = 6.319
      i     = 2 × 557.2 nA × sinh(6.319) ≈ 2 × 557.2 nA × 277.5 = 309 µA!  (Balances at ~0.388 V!)
  • Result: Heating from 27 °C to 85 °C drops the clipping ceiling from ±0.53 V down to ±0.39 V
    (140 mV ÷ 58 °C = ~2.4 mV/°C — earlier, squishier overdrive!)
```

### Frame 3 — Layers 3, 4 & 5 Working Together (`.AC`, `.TRAN`, and `.NOISE`)
```text
Layer 3 — IFrequencyBehavior (.AC at silence, V_DC = 0.0 V):
  • InitializeParameters() freezes DC slope at v = 0:
      LastG = (2 × 10e-9 ÷ 0.05173) × cosh(0) + 1e-9 = 387 nS + 1 nS = 388 nS (~2.58 MΩ open!).
  • Load() stamps Complex y = LastG + (j × 2π × f × 10 nF).
  • Snubber low-pass cutoff with RSER = 4.7 kΩ:
      f_c = 1 ÷ (2 × 3.1416 × 4,700 × 10e-9) = 3,386 Hz (~3.4 kHz silky Tube-Screamer treble roll-off!).

Layer 4 — ITimeBehavior (.TRAN at dt = 5 µs, moving through v = +0.53 V):
  • Total charge stored on C_j:  qCap.Value = 10 nF × 0.53 V = 5.3 nanoCoulombs (5.3e-9 C).
  • qCap.Derive() + qCap.GetContributions(10 nF, 0.53 V) computes exact Jacobian & history Rhs
    for whatever integration engine the user chose (Trap, Gear, FixedTrap, OR FixedEuler!).

Layer 5 — INoiseBehavior (.NOISE at peak current 281 µA):
  • Why does shot noise use iShotAbs = 2 × Is × cosh(|x|) instead of |sinh(x)|?
    Because at v = 0 V, forward diode (+10 nA) and backward diode (-10 nA) cancel to 0 net DC,
    YET their random electron raindrops ADD in noise power: |+10 nA| + |-10 nA| = 20 nA = 2·Is·cosh(0)!
  • At 281 µA clipping peak:
      i_noise = √(2 × 1.602e-19 × 0.000281) = 9.49 pA/√Hz -> through 184 Ω ≈ 1.75 nV/√Hz real hiss!
```

---

## What If I Forget a Behavior Layer? (4 Concrete Everyday Scenarios & What Actually Breaks!)

### Scenario 1 — The Healthy Sweet Spot: All 5 Layers Wired in Proper Inheritance Order
- **What's happening:** `CreateBehaviors` checks most-specific first (`Noise` → `Frequency` → `Time` → `Bias` → `Temp`), registering ONE shared behavior object per simulation that inherits everything below it!
- **What you actually hear & measure:** Warm, rounded `±0.53 V` Tube-Screamer overdrive at `27 °C`, authentic `±0.39 V` hot-stage squish at `85 °C`, smooth `3.4 kHz` snubber roll-off in `.AC` and `.TRAN`, tight microamp KCL accuracy, and realistic physical `nV/√Hz` shot-noise floor in `.NOISE`!

### Scenario 2 — Beginner Mistake #1: Omitting `IFrequencyBehavior` & `ITimeBehavior` (Only Writing `IBiasingBehavior`!)
- **What goes wrong:** You think *"I already stamped my diode curve in `IBiasingBehavior.Load()` — `.AC` and `.TRAN` should just work, right?"*
- **What you actually see & hear:**
  - In **`.AC`**, `SpiceSharp` looks for `IFrequencyBehavior`, finds **nothing**, and treats your `AudioSoftClipper` like an **empty hole in the circuit** — your Bode plot turns into a **fake `0 dB` straight ruler all the way to `100 kHz`**!
  - In **`.TRAN`**, DC clipping still happens, **yet the `10 nF` snubber cap `C_j` completely vanishes** (`qCap` never stamps!) — turning warm, smooth `3.4 kHz`-rounded overdrive into **harsh, jagged, fizzy buzzing**!
- **The 1-step fix:** Add `FreqBeh : BiasBeh, IFrequencyBehavior` (stamping `LastG + Laplace * P.Cj`) and `TimeBeh : BiasBeh, ITimeBehavior` (using `IDerivative`) and register them in `CreateBehaviors`!

### Scenario 3 — Beginner Mistake #2: Forgetting `C¹` Linear Continuation (`lim = 20`) or Omitting `IConvergenceBehavior`
- **What goes wrong:** You type the raw textbook formula `i = 2 * Is * Math.Sinh(v / VScale)` with no clamp above `|x| > 20`, AND skip `IConvergenceBehavior`!
- **What you actually see & hear:**
  - The very first time someone slams a `10 V` guitar boost into your pedal, Newton tries an intermediate jump of `v = 40 V` (`x = 773`) → `Math.Sinh(773)` returns **`double.PositiveInfinity` → `NaN` → `ConvergenceException` crash!**
  - Even on smaller waves, without `IConvergenceBehavior.IsConvergent()`, `SpiceSharp` only checks whether node *voltages* moved little, stopping early right on the sharp `0.5 V` diode knee — leaving **ugly jagged stair-step glitches and huge KCL current errors** in your audio waveform!
- **The 1-step fix:** Always add a **`C¹`-smooth tangent continuation** past `|x| = 20` (value AND slope match seamlessly at `±20`!), and implement `IConvergenceBehavior.IsConvergent()` so Newton never exits early on a steep knee!

### Scenario 4 — Beginner Mistake #3: Registering `IBiasingBehavior` FIRST Inside `CreateBehaviors()`!
- **What goes wrong:** You write `if (sim.UsesBehaviors<IBiasingBehavior>()) b.Add(new BiasBeh(ctx));` at the **TOP** of your `if / else if` chain instead of the bottom!
- **What you actually see:** Because **EVERY** simulation (`.OP`, `.AC`, `.TRAN`, AND `.NOISE`!) uses `IBiasingBehavior` as its foundation, that first `if` line **catches 100% of simulations** — so `NoiseBeh`, `FreqBeh`, and `TimeBeh` are **NEVER CREATED!** Your `.AC`, `.TRAN` cap, and `.NOISE` layers silently vanish with zero compiler errors!
- **The 1-step fix:** ALWAYS order `CreateBehaviors()` from **MOST specific → LEAST specific**: `INoiseBehavior` → `IFrequencyBehavior` → `ITimeBehavior` → `IBiasingBehavior` → `ITemperatureBehavior`!

---

## 3. Guided Exercises in Interactive Lab 17

Open [solver-lab-17-custom-audio-component.html](../../../interactive/solver-lab-17-custom-audio-component.html) and try:

1. **Healthy 5-Behavior AudioSoftClipper:** Start on **Story 1**. Click **🔊 Audition AudioSoftClipper**, sweep **Input Drive** from `0.3 V → 2.5 Vpk`, and sweep **Snubber Cap `C_j`** from `0 nF → 60 nF` to hear warm analog clipping and treble smoothing!
2. **Break It! Omit `IFrequencyBehavior` & `ITimeBehavior`:** Click **Story 2**. Watch the `.AC` Bode panel flatten into a fake `0 dB` straight line and watch the `35 nF` snubber vanish from `.TRAN`!
3. **Break It! Heat to `85 °C` Without `ITemperatureBehavior`:** Click **Story 3**. Notice the peak stays frozen at `±0.53 V`. Click **Layer 1 (`ITemperatureBehavior`)** to wire it back in — the silicon knee immediately drops to **`±0.39 V`**!
4. **Break It! Omit `INoiseBehavior` & `IConvergenceBehavior`:** Click **Story 4**. Watch shot noise drop to a fake `0.0 nV/√Hz` and watch the KCL residual meter turn red when Newton stops after 2 iterations!

---

## 4. Run It Yourself in SPICE & C#

### A. Reference Anti-Parallel Silicon Diode Clipper Netlist (Compare Against Our Custom C# Class!)

```spice
Solver Lab 17 - Reference Anti-Parallel Diode Audio Soft Clipper
VIN  in  0   SIN(0 1.8 1k)
RSER in  out 4.7k
D1   out 0   DCLIP
D2   0   out DCLIP
CJ   out 0   10n
.MODEL DCLIP D(IS=10n N=2.0)
.TRAN 5u 2m
.MEAS TRAN v_clip_pk MAX V(out) FROM=1m TO=2m
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Reference Anti-Parallel Clipper) (click to expand)</strong></summary>

| Line | SPICE Code | Plain-English Translation |
| :---: | :--- | :--- |
| **1** | `Solver Lab 17 - Reference...` | **Title line.** Names our reference Tube-Screamer-style diode clipper. |
| **2** | `VIN in 0 SIN(0 1.8 1k)` | **Guitar overdrive input!** Feeds a `1,000 Hz` sine wave swinging `±1.8 V` peak between wire `in` and ground `0` — `3.4×` taller than the diodes' `±0.53 V` ceiling so it clips richly! |
| **3** | `RSER in out 4.7k` | **Current-limiting series resistor (`4.7 kΩ`)** between `in` and `out`. Without `RSER`, the voltage source would fight the diodes head-on (`∞` amps!). Also teams up with `CJ` (`10 nF`) to smooth treble above `3.4 kHz`! |
| **4** | `D1 out 0 DCLIP` | **Positive-half silicon clipping diode:** conducts when `V(out)` pushes above `~+0.53 V`, gently rounding the top peaks! |
| **5** | `D2 0 out DCLIP` | **Negative-half silicon clipping diode (wired backwards: `0 → out`)!** Conducts when `V(out)` plunges below `~−0.53 V`, rounding the bottom valleys identically! Together, `D1 + D2` equal our `2·Is·sinh(...)` formula! |
| **6** | `CJ out 0 10n` | **Built-in `10 nF` snubber capacitor** shunting harsh clipping fizz above `~3.4 kHz` to ground! |
| **7** | `.MODEL DCLIP D(IS=10n N=2.0)` | **Diode recipe matching our C# defaults!** `IS = 10 nA` saturation current and `N = 2.0` emission/softness factor! |
| **8** | `.TRAN 5u 2m` | **Time movie:** steps every `5 µs` (`200 kHz` ultra-fine resolution!) for `2 milliseconds` (`2` full cycles of our `1 kHz` note). |
| **9** | `.MEAS TRAN v_clip_pk MAX V(out)...` | **Checks the clipped ceiling** during the second clean cycle (`1 ms → 2 ms`) — verifying `v_clip_pk ≈ 0.53 V` at `27 °C`! |
| **10** | `.END` | **End of netlist.** |

</details>

### B. Complete 5-Behavior Custom `SpiceSharp` C# Component (`AudioSoftClipper`)

```csharp
using System;
using System.Numerics;
using SpiceSharp;
using SpiceSharp.Algebra;
using SpiceSharp.Behaviors;
using SpiceSharp.Components;
using SpiceSharp.Components.NoiseSources;
using SpiceSharp.Entities;
using SpiceSharp.ParameterSets;
using SpiceSharp.Simulations;

public sealed class AudioSoftClipperParams : ParameterSet<AudioSoftClipperParams>
{
    public double Is { get; set; } = 1e-8;     // Saturation current @ 27 C (10 nA)
    public double N { get; set; } = 2.0;       // Softness / emission factor
    public double Cj { get; set; } = 10e-9;    // Built-in snubber / junction cap
    public double Gleak { get; set; } = 1e-9;  // Parallel leakage conductance
}

public sealed class AudioSoftClipper : Component<AudioSoftClipperParams>
{
    public AudioSoftClipper(string name, string pos, string neg) : base(name, 2) => Connect(pos, neg);

    public override void CreateBehaviors(ISimulation sim)
    {
        var b = new BehaviorContainer(Name);
        var ctx = new ComponentBindingContext(this, sim, b);
        if (sim.UsesBehaviors<INoiseBehavior>()) b.Add(new NoiseBeh(ctx));
        else if (sim is IFrequencySimulation || sim.UsesBehaviors<IFrequencyBehavior>()) b.Add(new FreqBeh(ctx));
        else if (sim.UsesBehaviors<ITimeBehavior>()) b.Add(new TimeBeh(ctx));
        else if (sim.UsesBehaviors<IBiasingBehavior>()) b.Add(new BiasBeh(ctx));
        else if (sim.UsesBehaviors<ITemperatureBehavior>()) b.Add(new TempBeh(ctx));
        sim.EntityBehaviors.Add(b);
    }

    // 1. ITemperatureBehavior: update Vt = k*T/q and Is(T) on .TEMP
    private class TempBeh : Behavior, ITemperatureBehavior
    {
        protected readonly AudioSoftClipperParams P;
        protected readonly ITemperatureSimulationState TempState;
        protected double Vt, VScale, IsTemp;

        public TempBeh(IComponentBindingContext ctx) : base(ctx)
        {
            P = ctx.GetParameterSet<AudioSoftClipperParams>();
            TempState = ctx.GetState<ITemperatureSimulationState>();
        }

        public virtual void Temperature()
        {
            double tK = TempState.Temperature;
            Vt = (Constants.Boltzmann * tK) / Constants.Charge;
            VScale = P.N * Vt;
            IsTemp = P.Is * Math.Pow(2.0, (tK - Constants.ReferenceTemperature) / 10.0);
        }

        protected void Eval(double v, out double i, out double g, out double iShotAbs)
        {
            const double lim = 20.0;
            double x = v / VScale;
            if (Math.Abs(x) <= lim)
            {
                i = (2.0 * IsTemp * Math.Sinh(x)) + (P.Gleak * v);
                g = ((2.0 * IsTemp / VScale) * Math.Cosh(x)) + P.Gleak;
                iShotAbs = 2.0 * IsTemp * Math.Cosh(Math.Abs(x));
            }
            else
            {
                double s = Math.Sign(x);
                double gEdge = (2.0 * IsTemp / VScale) * Math.Cosh(lim);
                i = (2.0 * IsTemp * Math.Sinh(s * lim)) + (gEdge * (v - (s * lim * VScale))) + (P.Gleak * v);
                g = gEdge + P.Gleak;
                iShotAbs = 2.0 * IsTemp * Math.Cosh(lim);
            }
        }
    }

    // 2. IBiasingBehavior + IConvergenceBehavior: zero-GC ElementSet<double> + KCL tolerance check
    private class BiasBeh : TempBeh, IBiasingBehavior, IConvergenceBehavior
    {
        protected readonly IVariable<double> VPos, VNeg;
        protected readonly ElementSet<double> Elements;
        protected readonly IBiasingSimulationState BiasState;
        protected double LastV, LastI, LastG, LastShotAbs;

        public BiasBeh(IComponentBindingContext ctx) : base(ctx)
        {
            BiasState = ctx.GetState<IBiasingSimulationState>();
            VPos = BiasState.GetSharedVariable(ctx.Nodes[0]);
            VNeg = BiasState.GetSharedVariable(ctx.Nodes[1]);
            int p = BiasState.Map[VPos], n = BiasState.Map[VNeg];
            Elements = new ElementSet<double>(BiasState.Solver,
                new[] { new MatrixLocation(p, p), new MatrixLocation(p, n), new MatrixLocation(n, p), new MatrixLocation(n, n) },
                new[] { p, n });
        }

        void IBiasingBehavior.Load() => LoadBias();

        protected virtual void LoadBias()
        {
            double v = VPos.Value - VNeg.Value;
            Eval(v, out double i, out double g, out double iShot);
            double ieq = i - (g * v);
            LastV = v; LastI = i; LastG = g; LastShotAbs = iShot;
            Elements.Add(g, -g, -g, g, -ieq, ieq);
        }

        bool IConvergenceBehavior.IsConvergent()
        {
            double vNow = VPos.Value - VNeg.Value;
            Eval(vNow, out double iNow, out _, out _);
            double iPred = LastI + (LastG * (vNow - LastV));
            double tol = (1e-3 * Math.Max(Math.Abs(iPred), Math.Abs(iNow))) + 1e-12;
            return Math.Abs(iPred - iNow) <= tol;
        }
    }

    // 3. IFrequencyBehavior: freeze .OP slope G_eq + stamp j*omega*Cj into ElementSet<Complex>
    private class FreqBeh : BiasBeh, IFrequencyBehavior
    {
        protected readonly IComplexSimulationState CState;
        protected readonly IVariable<Complex> CPos, CNeg;
        private readonly ElementSet<Complex> cElems;

        public FreqBeh(IComponentBindingContext ctx) : base(ctx)
        {
            CState = ctx.GetState<IComplexSimulationState>();
            CPos = CState.GetSharedVariable(ctx.Nodes[0]);
            CNeg = CState.GetSharedVariable(ctx.Nodes[1]);
            int p = CState.Map[CPos], n = CState.Map[CNeg];
            cElems = new ElementSet<Complex>(CState.Solver,
                new[] { new MatrixLocation(p, p), new MatrixLocation(p, n), new MatrixLocation(n, p), new MatrixLocation(n, n) });
        }

        void IFrequencyBehavior.InitializeParameters() => Eval(VPos.Value - VNeg.Value, out LastI, out LastG, out LastShotAbs);

        void IFrequencyBehavior.Load()
        {
            Complex y = LastG + (CState.Laplace * P.Cj);
            cElems.Add(y, -y, -y, y);
        }
    }

    // 4. ITimeBehavior: charge-conserving IDerivative (works with Trap, Gear, FixedTrap, FixedEuler!)
    private sealed class TimeBeh : BiasBeh, ITimeBehavior
    {
        private readonly ITimeSimulationState tState;
        private readonly IDerivative qCap;

        public TimeBeh(IComponentBindingContext ctx) : base(ctx)
        {
            tState = ctx.GetState<ITimeSimulationState>();
            qCap = ctx.GetState<IIntegrationMethod>().CreateDerivative(true);
        }

        void ITimeBehavior.InitializeStates() => qCap.Value = P.Cj * (VPos.Value - VNeg.Value);

        protected override void LoadBias()
        {
            base.LoadBias();
            if (tState.UseDc || P.Cj <= 0.0) return;
            double v = VPos.Value - VNeg.Value;
            qCap.Value = P.Cj * v;
            qCap.Derive();
            var c = qCap.GetContributions(P.Cj, v);
            Elements.Add(c.Jacobian, -c.Jacobian, -c.Jacobian, c.Jacobian, -c.Rhs, c.Rhs);
        }
    }

    // 5. INoiseBehavior: plugs directly into Lab 16's Adjoint Y^T solver!
    private sealed class NoiseBeh : FreqBeh, INoiseBehavior
    {
        private readonly NoiseShot shot;
        private readonly NoiseThermal leak;

        public NoiseBeh(IComponentBindingContext ctx) : base(ctx)
        {
            shot = new NoiseShot("shot", CPos, CNeg);
            leak = new NoiseThermal("leak", CPos, CNeg);
        }

        public double OutputNoiseDensity => shot.OutputNoiseDensity + leak.OutputNoiseDensity;
        public double TotalOutputNoise => shot.TotalOutputNoise + leak.TotalOutputNoise;
        public double TotalInputNoise => shot.TotalInputNoise + leak.TotalInputNoise;
        void INoiseSource.Initialize() { shot.Initialize(); leak.Initialize(); }
        void INoiseBehavior.Load() { }
        void INoiseBehavior.Compute()
        {
            shot.Compute(LastShotAbs);
            leak.Compute(P.Gleak, TempState.Temperature);
        }
    }
}
```

#### Block-by-Block Plain-English C# Decoder (`AudioSoftClipper`)

Never feel intimidated by a 160-line C# class! Every block above has one tiny, crystal-clear job:

| Code Block | Plain-English Translation |
| :--- | :--- |
| **`AudioSoftClipperParams`** | **The 4 front-panel knobs** (`Is`, `N`, `Cj`, `Gleak`). Anyone using our part can tweak them via `.SetParameter(...)` just like a built-in SPICE diode! |
| **`AudioSoftClipper : Component<...>`** | **The 2-pin blueprint.** `base(name, 2)` tells `SpiceSharp` *"I have exactly 2 wire legs (`pos` and `neg`)."* |
| **`CreateBehaviors(ISimulation sim)`** | **The smart wardrobe dispatcher!** Checks **most-specific first** (`Noise` → `Freq` → `Time` → `Bias` → `Temp`) and hands `SpiceSharp` ONE worker object that automatically satisfies every base layer beneath it! |
| **`TempBeh` (`Temperature()` + `Eval()`)** | **Layer 1 (Physics Brain):** Updates `Vt`, `VScale`, and `IsTemp` once per temperature, and houses our single shared `Eval(v, ...)` formula with the `lim = 20.0` `C¹` anti-overflow guard rail so ALL layers share identical physics! |
| **`BiasBeh` constructor (`ElementSet`)** | **Layer 2 Setup (Zero-GC Secret):** Looks up the 4 matrix spots `(p,p), (p,n), (n,p), (n,n)` and 2 right-hand-side slots `(p, n)` **once** at startup — so `LoadBias()` never allocates memory inside the hot inner loop! |
| **`BiasBeh.LoadBias()` & `IsConvergent()`** | **Layer 2 Action & Referee:** Reads `v = VPos.Value - VNeg.Value`, computes exact `i`, slope `g`, and Norton offset `ieq = i - g * v`, stamps `(g, -g, -g, g, -ieq, ieq)`, and refuses to let Newton exit early until predicted vs. actual current match within `0.1% + 1 pA`! |
| **`FreqBeh` (`InitializeParameters` + `Load`)** | **Layer 3 (`.AC` Sweeper):** Grabs the frozen DC slope `LastG` right after `.OP` finishes, then stamps `Complex y = LastG + CState.Laplace * P.Cj` at every audio frequency! |
| **`TimeBeh` (`InitializeStates` + `override LoadBias`)** | **Layer 4 (`.TRAN` Movie Maker):** Calls `base.LoadBias()` for the diodes first; if we're past DC startup (`!tState.UseDc`), updates `qCap.Value = P.Cj * v`, lets `SpiceSharp`'s `IDerivative` differentiate charge cleanly for ANY integration method, and adds `c.Jacobian` & `c.Rhs` right on top! |
| **`NoiseBeh` (`NoiseShot` + `NoiseThermal`)** | **Layer 5 (`.NOISE` Hiss Detective):** Inherits `FreqBeh` (so `CPos` and `CNeg` ALREADY hold the solved Adjoint `Yᵀ` sensitivities!), then calls `shot.Compute(LastShotAbs)` (`2qI` diode hiss) and `leak.Compute(P.Gleak, T)` (`4kTG` thermal hiss)! |

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. Why does `AudioSoftClipper` inherit `Noise → Frequency → Biasing → Temperature` instead of putting 5 separate objects in `BehaviorContainer`?**
  In `SpiceSharp`, a `BehaviorContainer` stores **one behavior per interface**. When `NoiseBeh` inherits `FreqBeh` (which inherits `BiasBeh`, which inherits `TempBeh`), `b.Add(new NoiseBeh(ctx))` registers the **same object** for all four interfaces — sharing `Vt`, `IsTemp`, `LastG`, and `LastShotAbs` directly in CPU registers with zero extra dictionary lookups!
- **2. Why did `KorenTriode` omit `INoiseBehavior` and how could you add tube shot/thermal noise to it?**
  Look at [`TriodeFrequency.cs`](../../../../SpiceSharpParser.CustomComponents/KorenTubes/TriodeFrequency.cs): adding `TriodeNoise : TriodeFrequency, INoiseBehavior` takes just ~25 lines — attach a `NoiseThermal("plate", cPlate, cCathode)` using the triode's equivalent noise resistance $R_{\text{eq}} \approx 2.5 / g_m$ and register it first in `KorenTriode.CreateBehaviors`!
- **3. Wait — why did `TimeBeh` inherit from `BiasBeh` instead of `FreqBeh`?**
  Think about what `.TRAN` (time-domain movie) needs vs. what `.AC` (frequency-domain complex numbers) needs! `.TRAN` works purely with **real `double` numbers** and never creates an `IComplexSimulationState`! If `TimeBeh` inherited `FreqBeh`, calling `ctx.GetState<IComplexSimulationState>()` during `.TRAN` would crash because `.TRAN` has no complex solver! So the real inheritance tree has two neat branches above `BiasBeh`: `BiasBeh → TimeBeh` (real time movies) and `BiasBeh → FreqBeh → NoiseBeh` (complex frequency & noise sweeps)!
- **4. Why is `void INoiseBehavior.Load() { }` completely empty in `NoiseBeh`?! Is that a bug?**
  **Not a bug — super clever design!** Because `NoiseBeh` inherits from `FreqBeh`, `SpiceSharp` ALREADY calls `IFrequencyBehavior.Load()` to stamp our `y = LastG + jω·C_j` admittance into the complex matrix before solving `Yᵀ`! `INoiseBehavior.Load()` is only needed if a device has special noise-only matrix terms; for `AudioSoftClipper`, `FreqBeh.Load()` already did all the matrix stamping, and `Compute()` reads the solved Adjoint voltages to tally the noise!
- **5. Why did `TimeBeh.LoadBias()` have that `if (tState.UseDc || P.Cj <= 0.0) return;` line?**
  Remember how `.TRAN` always begins! Before Step 1 of the time movie starts, `.TRAN` first runs a **DC Operating Point (`UseDc == true`)** to find the resting voltages at `t = 0`. At DC (`0 Hz`), a capacitor is an **open circuit** (`0` current)! Skipping `qCap` while `tState.UseDc` is `true` keeps the capacitor properly open during `t = 0` DC startup, then activates `qCap` cleanly on the very first real time step!
- **6. Why add `P.Gleak = 1e-9` (`1 GΩ` tiny leakage resistor) in parallel with our diodes?**
  Imagine someone connects our `AudioSoftClipper` in series with a floating capacitor or checks it at `0 V` with tiny `Is`: `1 nS` (`1,000,000,000 Ω`) is totally invisible to audio (`100,000×` bigger than `4.7 kΩ`!), yet guarantees the MNA matrix diagonal `g` is NEVER mathematically zero — protecting the linear solver from singular-matrix crashes!

---

## 30-Second Sanity Check (Predict Before Peeking!)

Test your `SpiceSharp` builder instincts — guess out loud before peeking!

1. **Puzzle 1:** You write a brand-new custom C# component and accidentally put `if (sim.UsesBehaviors<IBiasingBehavior>())` at the **very top** of `CreateBehaviors()` ahead of `IFrequencyBehavior` and `INoiseBehavior`. What happens when you run an `.AC` sweep?
   - *Peek:* Because `.AC` ALSO uses `IBiasingBehavior` (for its `.OP` DC step!), the top `if` catches it and **only creates `BiasBeh`** — `FreqBeh` is never created, so `.AC` ignores your component completely! Always check **most-specific first** (`Noise → Freq → Time → Bias → Temp`)!
2. **Puzzle 2:** Why should a custom component call `IDerivative` (`CreateDerivative(true)`) inside `ITimeBehavior` instead of hardcoding `g_cap = 2 * Cj / dt`?
   - *Peek:* Because `2 * Cj / dt` ONLY works for the Trapezoidal rule! Using `IDerivative.GetContributions()` automatically works with **Trapezoidal, Gear/BDF2, FixedTrap, AND FixedEuler** — and guarantees charge conservation on nonlinear capacitors too!
3. **Puzzle 3:** You take your `AudioSoftClipper` guitar pedal from a cool `27 °C` bedroom onto a blazing `85 °C` outdoor festival stage. Does its silicon clipping ceiling go **UP** (cleaner) or **DOWN** (earlier, squishier overdrive)?
   - *Peek:* **DOWN** — from `±0.53 V` down to **`±0.39 V`** (`~2.4 mV/°C` drop)! Because silicon saturation current `I_s(T)` roughly doubles every `+10 °C` (`56×` bigger at `85 °C`!), the diodes turn ON earlier!
4. **Puzzle 4:** At `V = 0.0 V` silence, the net DC current through two anti-parallel diodes is `0.0 A` (`sinh(0) = 0`). Why does `AudioSoftClipper` pass `iShotAbs = 2 * Is * cosh(0) = 2 * Is` to `NoiseShot.Compute(...)` instead of `0.0`?
   - *Peek:* Because the two opposing diodes' tiny random electron trickles (`+I_s` and `−I_s`) cancel in *average* DC current, **yet their random shot-noise powers ADD together** (`|+I_s| + |−I_s| = 2·I_s`)! Using `cosh(|x|)` captures the true physical shot noise at every voltage, even at `0 V`!
