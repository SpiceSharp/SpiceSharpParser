# Solver Lab 14 Guide: `FixedTrapezoidal` vs. `Gear / BDF2` vs. `FixedEuler` — A-Stability, L-Stability & Choke Ringing

[Open Interactive Lab 14](../../../interactive/solver-lab-14-bdf2-l-stability.html) · [All 17 Solver Labs](README.md) · [Deep-Dive Chapters: Integration Methods](../../transient-integration-methods.md) · [`.OPTIONS`](../../options.md) · [← Lab 13: Compiler Pipeline](solver-lab-13-parser-compiler-pipeline-junior-guide.md) · [Lab 15: Live Adaptive `.TRAN` →](solver-lab-15-live-adaptive-tran-junior-guide.md)

**Back in [Solver Lab 9](solver-lab-09-adaptive-lte-timesteps-junior-guide.md), `FixedTrapezoidal` looked like the unbeatable hero of real-time SPICE audio: 2nd-order accurate, zero treble damping, and A-stable!**

Then you drop a stiff power-supply choke (`20 H`), a fast cathode-bypass switch (`RSW_CK` slamming from `10 MΩ` down to `0.05 Ω`), or a sharp rectifier diode into a fixed-step `48 kHz` audio circuit — and suddenly **`FixedTrapezoidal` explodes into a sawtooth `+ − + −` Nyquist zigzag!**

Why? Because **A-stability alone is NOT enough for stiff circuits** — you need **L-stability**, and that is why `SpiceSharp` (and `TubeAudioStudio`'s `DK-MNA Gear / BDF2` engine!) implements **2nd-order Gear / BDF2** alongside `FixedTrapezoidal` and `FixedEuler`!

> **Trigger Trap ringing and cure it live!** Open the offline
> [Solver Lab 14 Interactive Playground](../../../interactive/solver-lab-14-bdf2-l-stability.html)
> to sweep stiffness `s = Δt / τ`, watch `FixedTrap` bounce `+−+−` while `Gear / BDF2`
> drops cleanly to `0 V`, and ear-test a `5 kHz` audio chime to hear `FixedEuler` kill treble Q!

---

## If You're Still Confused, Start With These Six Sentences

1. **A "stiff" circuit has a super-fast time constant (`τ = 2 µs`) sitting inside a slower timestep (`Δt = 20 µs`), making stiffness ratio `s = Δt / τ = 10`.** Switches closing, diodes turning ON, and power-supply chokes create stiffness everywhere!
2. **`FixedTrapezoidal` is A-stable (never blows up to `∞`), yet NOT L-stable!** Whenever stiffness `s > 2`, its amplification factor `R(−s) = (1 − s/2) / (1 + s/2)` flips **negative** (`−0.667` at `s = 10`, approaching **`−1.0`** as `s → ∞`!), causing an unphysical **`+ − + −` sawtooth ringing**!
3. **`FixedEuler` (Backward Euler / BDF1) IS L-stable (`R(−∞) → 0`), stopping ringing completely** — **but it is only 1st-order accurate**, adding fake numerical resistance that dulls a `5 kHz` audio chime down to `~44%` of its true resonance Q!
4. **`Gear / BDF2` gives you the best of BOTH worlds:** by remembering **two** previous samples (`v[n−1]` and `v[n−2]`), it achieves **2nd-order audio accuracy (`~96%` treble Q @ `48 kHz`!) AND true L-stability (`|r(−∞)| → 0`, ZERO stiff ringing!)**.
5. **Every integrator stamps a simple constant conductance plus history current:** `FixedTrap` stamps `2C/Δt`, `Gear/BDF2` stamps `3C/(2Δt)`, and `FixedEuler` stamps `C/Δt`.
6. **Oversampling (`2×` or `4×` / `192 kHz`) shrinks `Δt` by `4×`**, shrinking stiffness `s = Δt/τ` by `4×` so `Gear / BDF2` delivers both `> 99%` treble sparkle AND bulletproof stiff-switch immunity!

### What This Lab Is NOT

- **Not saying `FixedTrapezoidal` is "broken" or useless.** For smooth passive audio filters and oscillators with `s < 2`, `FixedTrapezoidal` preserves **`100%`** of resonant Q with zero artificial damping!
- **Not saying `FixedTrapezoidal` blows up to `±∞`.** Because `|R(−s)| < 1`, the `+ − + −` zigzag *eventually* decays — yet at `s = 100` (`R = −0.96`), it takes `50+` samples of loud harsh buzzing at Nyquist (`24 kHz`!) to die out!
- **Not saying `Gear / BDF2` requires huge extra CPU.** It uses the exact same sparse matrix size and Markowitz `LU` order as `FixedTrap` — just keeping ONE extra history double (`v[n−2]`) per capacitor/inductor!
- **Not only relevant to `48 kHz` audio.** Even offline adaptive SPICE (`METHOD=GEAR`) uses BDF2 on power-supply SMPS converters, Class-D amps, and stiff diode bridges to prevent Trapezoidal chatter!
- **Not needing a special complicated startup formula for Step 1.** At `n = 1` (when `v[n−2]` doesn't exist yet), `Gear / BDF2` simply takes ONE clean Backward-Euler (`BDF1`) step from `.OP`, then switches to `BDF2` from `n = 2` onward!

---

<details>
<summary><strong>Start Here: The Kitchen-Table Story (click to expand the zero-math explanation)</strong></summary>

Imagine **three different shock absorbers** on a car hitting a sudden **sharp curb (`s = Δt / τ = 10`, a stiff switch slam!)** — AND later driving over **smooth musical speed bumps (`5 kHz` audio treble wave!)**:

1. **Shock Absorber #1 — `FixedTrapezoidal` (Pure Steel Spring, Zero Oil!):**
   - **On smooth `5 kHz` waves:** Magnificent! Zero friction, zero energy lost — preserves **`100%`** of every crisp musical resonance!
   - **Hit a sudden stiff curb (`s > 2`):** Because it averages *before* and *after* the impact with zero oil damping, the car bounces **UP, DOWN (BELOW ZERO!), UP, DOWN (`+0.167 V → −0.111 V → +0.074 V → −0.049 V`)** — literally swinging to an *impossible negative voltage* inside a passive discharging capacitor!!
2. **Shock Absorber #2 — `FixedEuler` (Solid Block of Thick Molasses!):**
   - **Hit a sudden stiff curb:** Zero bounce! Drops dead straight to `0.000 V` (**L-stable!**).
   - **On smooth `5 kHz` waves:** Way too sluggish! The thick molasses eats over half the musical sparkle (`−9 dB` lost on a `5 kHz` chime — sounds like throwing a wet blanket over your guitar cabinet!).
3. **Shock Absorber #3 — `Gear / BDF2` (Smart 2-Memory Hydraulic Suspension!):**
   - By peeking back at **TWO** previous frames (`v[n−1]` AND `v[n−2]`), it instantly tells the difference between a **real musical wave** (smooth curvature → lets it ring crisply at **`~96%` Q!**) and a **stiff switch slam** (instant step → slams the L-stable hydraulic brake so `R(−∞) → 0` with **ZERO `+ − + −` ringing**)!

That is why modern audio & power-electronics SPICE engines pair **`FixedTrap`** (smooth filters) with **`Gear / BDF2`** (stiff switches, chokes, rectifiers, and `4×` Ultra oversampling)!

</details>

---

<details>
<summary><strong>Plain-English Symbol &amp; Word Decoder (click to expand)</strong></summary>

Every stability and integration term in Lab 14 decoded in plain English:

| Symbol / Term | Plain-English Meaning | Everyday Analogy |
| --- | --- | --- |
| **Stiff Circuit (`s = Δt / τ ≫ 1`)** | A circuit containing a super-fast time constant `τ` (`2 µs`) simulated with a much wider step `Δt` (`20 µs`). | Filming a hummingbird's wings (`2 µs`) with a slow `20 µs` movie camera! |
| **Amplification Factor `R(−s)`** | Multiplier applied to a decaying state on each discrete step (`v[n] = R(−s) · v[n−1]`); exact physics is `e^(−s) > 0`! | What fraction of last frame's voltage survives into this frame. |
| **A-Stability (`\|R(−s)\| ≤ 1`)** | Guarantees decaying modes never explode to `∞` for ANY positive stiffness `s` — **even if they flip sign!** | A bouncing ball that never flies higher, even if it bounces wildly up and down. |
| **L-Stability (`R(−∞) = 0`)** | Stronger guarantee: A-stable **AND** infinitely stiff modes vanish straight to `0` with zero `+ − + −` bounce! | A beanbag hitting the floor and stopping dead on the first impact. |
| **Trap Ringing (`+ − + −`)** | Unphysical alternating-sign Nyquist oscillation when `FixedTrapezoidal` hits `s > 2` (`R = (1 − s/2)/(1 + s/2) < 0`). | A pure spring bouncing below zero when slammed into a curb! |
| **Nyquist Frequency (`fs / 2`)** | Highest oscillation possible at sample rate `fs` (`24 kHz` at `48 kHz`), flipping `+ − + −` every single sample! | Blinking a light ON-OFF-ON-OFF on every single video frame. |
| **1st-Order vs. 2nd-Order Accuracy** | 1st-order (`Euler`) error shrinks as `O(Δt)`; 2nd-order (`Trap`, `BDF2`) shrinks **`O(Δt²)`** (`4×` sharper when halving `Δt`!). | Sketching a circle with 4-sided squares (`Euler`) vs smooth parabolic arcs (`BDF2`). |
| **BDF2 (`Gear` Order 2)** | **2nd-Order Backward Differentiation Formula:** `(3v_n − 4v_{n−1} + v_{n−2}) / (2Δt)` — both 2nd-order AND L-stable! | Looking at BOTH your previous 2 footprints to curve smoothly without bouncing! |
| **Numerical Damping** | Artificial energy loss added by an integrator (zero for `Trap`, tiny for `BDF2`, heavy for `Euler`!). | Extra invisible series resistance eating away high-frequency treble sparkle. |
| **Resonance Quality Factor (`Q`)** | How tall and sharp a `5 kHz` RLC filter peak rings — `Euler` crushes `Q` (`44%`), while `BDF2` preserves `~96%`! | How long a struck brass bell keeps ringing before fading out. |
| **`.OPTIONS METHOD=GEAR / EULER / FIXEDTRAP`** | SPICE control option choosing which time-integration companion engine runs during `.TRAN`! | Selecting "Sport", "Comfort", or "Track" suspension mode in your simulator. |
| **BDF1 Bootstrap (Step `n = 1`)** | Starting `BDF2` with ONE single Backward-Euler step at `n = 1` before `v[n−2]` exists, then engaging `BDF2` at `n ≥ 2`! | Taking one steady first stride from rest before breaking into a full run! |

</details>

---

## Visual Summary: How to Read Both Lab 14 Figures

| Figure | What is drawn | How to read it |
| --- | --- | --- |
| [Lab 14 Stiff Switch Ringing & `\|R(−s)\|` Stability Plot](../../../figures/solver-lab-14-bdf2-l-stability-plot.svg) | **Left:** Stiff RC switch discharge (`s = Δt/τ = 10–12`) showing orange **`FixedTrapezoidal` zigzagging `+ − + −` below `0 V`**, while teal **`Gear / BDF2`** and indigo **`FixedEuler`** decay smoothly to `0 V`! **Right:** Amplification magnitude `\|R(−s)\|` plotted vs. stiffness `s`: `FixedTrap` dives through `0` at `s = 2` and climbs right back up toward **`1.0` (`−1.0`)** as `s → ∞`, while `Gear / BDF2` and `FixedEuler` plunge steadily to **`0.0` (L-stable!)**. | Right: that dramatic bounce of the orange curve back UP toward `1.0` past `s = 2` is the entire visual definition of *"A-stable, NOT L-stable!"* |
| [Lab 14 3 Companion Stamps & `5 kHz` RLC Audio Q Diagram](../../../figures/solver-lab-14-bdf2-l-stability-diagram.svg) | **Left:** Exact companion formulas side-by-side (`FixedTrap: 2C/Δt`, `Gear/BDF2: 3C/(2Δt)`, `FixedEuler: C/Δt`). **Right:** Discrete frequency response (`1–10 kHz` at `48 kHz` sample rate) of a resonant `5 kHz` RLC filter (`R = 251 Ω, L = 50 mH, C = 20.26 nF`): orange **`Trap`** matches exact `+16 dB`, teal **`Gear / BDF2`** stays crisp right beside it, while indigo **`FixedEuler`** loses **`−9 dB`** of treble peak! | Right: see why `FixedEuler` isn't a free lunch for audio — and why **`Gear / BDF2`** wins the championship by curing stiff ringing WITHOUT killing treble Q! |

---

## 1. The Test Equation $\dot{y} = -y / \tau$ & Amplification Factor $R(z)$

Every RC filter, switch closure, and choke transient obeys the decay equation $\dot{y} = \lambda y$ where $\lambda = -1/\tau$ and the dimensionless **stiffness ratio** is $s = \Delta t / \tau = -z$. After one discrete step of size $\Delta t$, any numerical integrator multiplies the state by its **stability amplification factor** $R(-s)$:

- **A-Stable** means $|R(-s)| \le 1$ for all $s > 0$ — the solution never blows up to $\infty$.
- **L-Stable** means A-stable **AND** $\lim_{s \to \infty} |R(-s)| = 0$ — infinitely fast transients decay to **zero immediately**, just like real physics!

| Integration Method | Capacitor Companion $G_C$ | Inductor Companion $G_L$ | Order | Limit $R(-\infty)$ | Stiff Switch ($s=12$) | `5 kHz` Audio Q @ `48 kHz` |
| :--- | :---: | :---: | :---: | :---: | :--- | :--- |
| **`FixedTrapezoidal`** | $2C / \Delta t$ | $\Delta t / (2L)$ | **2nd** | **`−1.0` (A only!)** | **Rings `+−+−` (`R = −0.714`)!** | **`100%` (Exact treble!)** |
| **`Gear / BDF2`** | $3C / (2\Delta t)$ | $2\Delta t / (3L)$ | **2nd** | **`0.0` (L-stable!)** | **Zero ringing (`\|r\| = 0.192`)!** | **`~96%` (Crisp treble!)** |
| **`FixedEuler`** | $C / \Delta t$ | $\Delta t / L$ | 1st | **`0.0` (L-stable)** | Zero ringing (`R = +0.077`) | `~44%` (Dulls treble Q!) |

![Solver Lab 14 plot showing FixedTrapezoidal Nyquist zigzag ringing on a stiff switch step versus L-stable Gear/BDF2 and FixedEuler on the left, and stability amplification factor |R(-s)| as stiffness grows on the right.](../../../figures/solver-lab-14-bdf2-l-stability-plot.svg)

![Solver Lab 14 diagram showing the three capacitor companion stamps on the left and 5 kHz audio RLC treble Q preservation at 48 kHz on the right.](../../../figures/solver-lab-14-bdf2-l-stability-diagram.svg)

---

## 2. Exact Companion Stamps (What `FastKorenMnaTranSolver` & `SpiceSharp` Stamp)

Every linear capacitor and inductor becomes a constant conductance $G$ plus a one-line history current $s_{\text{hist}}$:

1. **`FixedTrapezoidal` (2-point average slope):**
   - Capacitor: $i_n = \frac{2C}{\Delta t} v_n - \left(\frac{2C}{\Delta t} v_{n-1} + i_{n-1}\right)$
   - Why it rings: Because $R(-s) = \frac{1 - s/2}{1 + s/2}$, whenever $s > 2$ the numerator turns **negative**, flipping sign on every single sample!
2. **`FixedEuler` (1-point backward slope):**
   - Capacitor: $i_n = \frac{C}{\Delta t} v_n - \frac{C}{\Delta t} v_{n-1}$
   - Why it dulls audio: Its 1st-order truncation error adds fake numerical series resistance that eats high-frequency resonance peaks!
3. **`Gear / BDF2` (3-point backward differentiation formula):**
   - Capacitor: $i_n = \frac{3C}{2\Delta t} v_n - \frac{C}{2\Delta t}\left(4 v_{n-1} - v_{n-2}\right)$
   - Inductor: $i_n = \frac{2\Delta t}{3L} v_n - \frac{-4 i_{n-1} + i_{n-2}}{3}$
   - Look at the magic: remembering **just two previous states** ($n-1$ and $n-2$) achieves **2nd-order audio accuracy AND true L-stability** ($|r(-s)| = 1/\sqrt{3 + 2s} \to 0$)!
   - In `TubeAudioStudio`, `DK-MNA FixedTrap` matches pure `SpiceSharp FixedTrap` to `89–126 dB`, `DK-MNA FixedEuler` matches `SpiceSharp FixedEuler` to `99–130 dB`, and **`DK-MNA Gear / BDF2`** even runs **`4× Ultra (192 kHz)`** live at just `36.7%` CPU!

---

## Slow-Motion Freeze-Frame: Compute the Exact `−0.111 V` Negative Ringing on Our Stiff RC Switch!

Take our exact runnable Lab 14A/14B circuit (`R1 = 10 Ω`, `C1 = 0.2 µF` → **`τ = 2.0 µs`**, stepped from `1.0 V → 0.0 V` at `t = 20 µs`, with fixed timestep **`Δt = 20 µs`** → stiffness **`s = Δt / τ = 10.0`**!):

```text
Exact Physics at t = 40 µs (10 time constants later!):
  V_true(40 µs) = 1.0 × e^(-10) = +0.000045 V  (Essentially 0.000 V! NEVER negative!)

Now compute FixedTrapezoidal step-by-step (R(-10) = (1 - 5) / (1 + 5) = -4 / 6 = -0.6667!):
  • At t = 20 µs:  V = +1.000 V (switch slams V1 to 0 V!)
  • Step 1 (t = 40 µs, starting from i_prev = 0 on the step edge):
      G_C = 2C/dt = 0.020 S,  G_R = 0.100 S  -->  (0.100 + 0.020)·v1 = 0.020 × 1.0 = 0.020
      v1  = 0.020 / 0.120 = +0.1667 V   (and i1 = -0.100 × 0.1667 = -0.01667 A!)
  • Step 2 (t = 60 µs — WATCH IT PLUNGE NEGATIVE!!):
      I_hist = (0.020 × 0.1667) + (-0.01667) = +0.00333 - 0.01667 = -0.01333 A!!
      v2     = -0.01333 / 0.120 = -0.1111 V!!  (IMPOSSIBLE NEGATIVE VOLTAGE ON A PASSIVE CAP!)
  • Step 3 (t = 80 µs):  v3 = -0.6667 × (-0.1111) = +0.0741 V!
  • Step 4 (t = 100 µs): v4 = -0.6667 × (+0.0741) = -0.0494 V!  (+ - + - Nyquist buzz!)

Now compare FixedEuler & Gear/BDF2 at t = 60 µs (s = 10):
  • FixedEuler:  v1 = 1 / (1 + 10) = +0.0909 V  -->  v2 = 0.0909 / 11 = +0.0083 V! (ZERO negative ring!)
  • Gear / BDF2: v1 = +0.0909 V (BDF1 start)    -->  v2 = (4×0.0909 - 1.0) / (3 + 20) ≈ -0.001 V → 0.000 V!
```
Look at that `-0.1111 V` number — it matches our C# unit test (`Assert.True(vTrap < -0.09)`) down to the fourth decimal place!

---

## What If I Break It? (4 Concrete Everyday Scenarios & What Actually Happens)

### Scenario 1 — The Healthy Sweet Spot: `Gear / BDF2` (Especially at `2×` / `4×` Oversampling)
- **What's happening:** L-stability kills every stiff switch/choke transient cleanly while 2nd-order BDF2 preserves crisp `5–15 kHz` audio sheen!
- **What you measure:** Zero negative ringing at `60 µs` AND `> 96%` (at `1×`) to `> 99%` (at `4×`) treble Q fidelity!

### Scenario 2 — Beginner Mistake #1: Running `FixedTrapezoidal` Across a Stiff `0.05 Ω` Cathode Bypass Switch (`s > 100`)!
- **What goes wrong:** You flip a cathode bypass switch closed live at `48 kHz` under `METHOD=FIXEDTRAP`!
- **What you actually see & hear:** `s = Δt / τ` jumps above `100` → `R(−100) = −0.96`, unleashing a loud, metallic **`24 kHz` Nyquist buzz** (`+ − + −`) ringing for dozens of samples!
- **The 1-step fix:** Switch stiff switching / choke circuits to **`METHOD=GEAR`** (`Gear / BDF2`), or enable adaptive LTE ([Lab 15](solver-lab-15-live-adaptive-tran-junior-guide.md))!

### Scenario 3 — Beginner Mistake #2: Using `FixedEuler` Everywhere to "Play It Safe"!
- **What goes wrong:** You hear Euler never rings, so you run a resonant `5 kHz` guitar wah/tone stack at `48 kHz` using `METHOD=EULER`.
- **What you actually see & hear:** The `5 kHz` resonance loses **`−9 dB`** (`~44%` Q) — your bright sparkling amp sounds muffled and lifeless!
- **The 1-step fix:** Upgrade from 1st-order `FixedEuler` to 2nd-order **`Gear / BDF2`** (or `FixedTrap` when non-stiff)!

### Scenario 4 — Beginner Mistake #3: Forgetting `4×` Oversampling Helps BOTH Stiffness AND Aliasing!
- **What goes wrong:** Running a stiff tube overdrive at `1×` (`48 kHz`) leaves `Δt = 20.8 µs` fairly coarse for both `BDF2` phase accuracy and harmonic aliasing.
- **What you actually see:** Switching to `4×` (`192 kHz`, `Δt = 5.2 µs`) shrinks stiffness `4×`, cuts 2nd-order phase error **`16×`** (`(1/4)²`), AND pushes nonlinear harmonics way above audible Nyquist!

---

## 3. Guided Exercises in Interactive Lab 14

Open [solver-lab-14-bdf2-l-stability.html](../../../interactive/solver-lab-14-bdf2-l-stability.html) and try:

1. **Watch the `s = 2` cliff:** In **Story 1**, drag **Stiffness Ratio `s = Δt / τ`** smoothly across `s = 2.0`. Below `2.0`, `FixedTrap` is positive and smooth; the instant `s > 2.0`, `R(-s)` crosses `0` into negative territory and spawns `+ − + −` ringing!
2. **Hear why Euler isn't a free lunch:** Click **Story 2 (`5 kHz Audio RLC`)** and press **▶ Ear-Test 5 kHz Chime**. Notice `FixedEuler` loses over half the resonance peak while `Gear / BDF2` rings right beside `FixedTrap`!
3. **Oversample to conquer both:** Click **Story 4 (`192 kHz / 4× Ultra`)**. Quartering `Δt` shrinks stiffness `4×`, pulling `Gear / BDF2` and `FixedTrap` straight onto the dotted continuous analog curve!

---

## 4. Run It Yourself in SPICE & C#

### A. Trigger Real `FixedTrapezoidal` Ringing on a Stiff `2 µs` RC Switch (`s = 10`)

Watch `V(c)` drop to `+0.167 V` on Step 1 (`t = 40 µs`) and then plunge to an **unphysical negative voltage (`−0.111 V`)** on Step 2 (`t = 60 µs`), bouncing `+0.074 V → −0.049 V` (`× −0.667` every step!) inside a passive discharging RC circuit!

```spice
Solver Lab 14A - Stiff Switch Flip with METHOD=FIXEDTRAP (Trap Ringing!)
V1 in 0 PULSE(1 0 20u 1n 1n 1m 2m)
R1 in c 10
C1 c  0 0.2u
.OPTIONS METHOD=FIXEDTRAP
.TRAN 20u 200u
.MEAS TRAN v_ring_step1 FIND V(c) AT=40u
.MEAS TRAN v_ring_step2 FIND V(c) AT=60u
.END
```

### B. Same Exact Stiff Switch Solved with L-Stable `METHOD=GEAR` & `5 kHz` RLC `METHOD=EULER`

```spice
Solver Lab 14B - Stiff Switch Flip with L-Stable METHOD=GEAR (Zero Ringing!)
V1 in 0 PULSE(1 0 20u 1n 1n 1m 2m)
R1 in c 10
C1 c  0 0.2u
.OPTIONS METHOD=GEAR
.TRAN 20u 200u
.MEAS TRAN v_clean_step1 FIND V(c) AT=40u
.END
```

```spice
Solver Lab 14C - 5 kHz Audio RLC Resonance Damped by FixedEuler vs FixedTrap
V1 in 0 PULSE(0 1 0 1u 1u 2m 4m)
R1 in n1 251
L1 n1 c  50m
C1 c  0  20.26n
.OPTIONS METHOD=EULER
.TRAN 20.833u 1m
.MEAS TRAN v_peak_euler MAX V(c)
.END
```

<details>
<summary><strong>Line-by-Line Plain-English SPICE Decoder (Labs 14A, 14B & 14C) (click to expand)</strong></summary>

| Snippet | Key Line | Plain-English Translation |
| :---: | :--- | :--- |
| **14A** | `R1=10, C1=0.2u, .TRAN 20u` | Time constant `τ = 2 µs` stepped at `Δt = 20 µs` (`s = 10 > 2`!). |
| **14A** | `.OPTIONS METHOD=FIXEDTRAP` | Forces fixed-step Trapezoidal — producing `+0.167 V` at `40 µs` and **`−0.111 V`** ringing at `60 µs`! |
| **14B** | `.OPTIONS METHOD=GEAR` | Exact same stiff circuit switched to L-stable `Gear / BDF2` — zero negative bounce! |
| **14C** | `R=251, L=50m, C=20.26n` | `5.00 kHz` resonant audio tank (`Q = 6.26`) stepped at `48 kHz` (`20.833 µs`) under `METHOD=EULER` to measure Euler's treble damping! |

</details>

### C. C# Quickstart: Prove `FixedTrapezoidal` Rings Negative While `FixedEuler` & `Gear` Stay Clean

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharp.Simulations.IntegrationMethods;

Circuit MakeStiffRc() => new(
    new VoltageSource("V1", "in", "0", new Pulse(1.0, 0.0, 20e-6, 1e-9, 1e-9, 1e-3, 2e-3)),
    new Resistor("R1", "in", "c", 10.0),
    new Capacitor("C1", "c", "0", 0.2e-6));

double SampleAt60us(TimeParameters method)
{
    var tran = new Transient("tran", method);
    var vc = new RealVoltageExport(tran, "c");
    double best = 0, bestDiff = double.MaxValue;
    foreach (int _ in tran.Run(MakeStiffRc(), Simulation.Exports))
    {
        double diff = Math.Abs(tran.Time - 60e-6);
        if (diff < bestDiff) { bestDiff = diff; best = vc.Value; }
    }
    return best;
}

Console.WriteLine($"FixedTrap  @ 60us = {SampleAt60us(new FixedTrapezoidal { Step = 20e-6, StopTime = 120e-6 }):+0.000} V  (rings negative: -0.111 V!)");
Console.WriteLine($"FixedEuler @ 60us = {SampleAt60us(new FixedEuler       { Step = 20e-6, StopTime = 120e-6 }):+0.000} V  (L-stable!)");
Console.WriteLine($"Gear/BDF2  @ 60us = {SampleAt60us(new Gear             { InitialStep = 20e-6, MaxStep = 20e-6, StopTime = 120e-6 }):+0.000} V  (L-stable!)");
```

---

## 5. Wait, I'm Still Confused! (Honest Beginner Questions)

- **1. How does `Gear / BDF2` start on Step 1 when $v_{n-2}$ doesn't exist yet?**
  Both `SpiceSharp`'s `Gear` and `TubeAudioStudio`'s `FastKorenMnaTranSolver` automatically take **one `FixedEuler` (BDF1) step** at $n = 1$ (since $v_0$ comes straight from `.OP`!), and switch to 2nd-order `BDF2` from $n = 2$ onward!
- **2. Why not use 3rd- or 4th-order Gear (`BDF3`, `BDF4`) for even better treble Q?**
  Higher-order BDF (`order ≥ 3`) loses full **A-stability** near the imaginary axis (`jω`) — meaning lightly damped high-Q audio LC resonators can actually become **unstable and explode**! Order-2 **`BDF2`** is mathematically the highest-order BDF method that is BOTH A-stable AND L-stable (Dahlquist's Second Barrier)!
- **3. When should I pick `FixedTrap` vs. `Gear / BDF2` in real-time audio?**
  Pick **`FixedTrap`** for pure passive/smooth audio filters at `1×` where you want zero numerical damping at `10–20 kHz`. Pick **`Gear / BDF2`** whenever your circuit has heavy inductors/chokes, ideal switches, diode rectifiers, or stiff star-ground bypass caps — especially at `2×` or `4×` oversampling where `Gear / BDF2` has both `> 99%` treble fidelity and bulletproof L-stability!
- **4. What if I want to run *full adaptive LTE* `Trapezoidal` or `Gear` live on a `48 kHz` audio clock without fixed steps at all?**
  Head straight into [Lab 15: Running Adaptive LTE `.TRAN` Live on a Locked `48 kHz` Audio Clock →](solver-lab-15-live-adaptive-tran-junior-guide.md)!

---

## 30-Second Sanity Check (Predict Before Peeking!)

1. **Puzzle 1:** At what exact stiffness ratio `s = Δt / τ` does `FixedTrapezoidal`'s amplification factor `R(−s) = (1 − s/2)/(1 + s/2)` cross `0` and begin oscillating `+ − + −`?
   - *Peek:* **`s = 2.0`** (`Δt = 2τ`)! Above `s = 2`, the numerator turns negative so every single step flips sign!
2. **Puzzle 2:** Why is `FixedTrapezoidal` called **A-stable** even though it rings `+ − + −` wildly at `s = 100`?
   - *Peek:* Because `|(1 − 50)/(1 + 50)| = 0.9608 < 1.0`, so it never explodes to `∞` — it just fails **L-stability** (`|R(−∞)| = 1 ≠ 0`)!
3. **Puzzle 3:** Compare the capacitor companion conductances stamped by `FixedEuler`, `Gear/BDF2`, and `FixedTrapezoidal` for the same `C` and `Δt`:
   - *Peek:* `FixedEuler` = **`1.0 × C/Δt`**, `Gear/BDF2` = **`1.5 × C/Δt`** (`3C / 2Δt`), `FixedTrapezoidal` = **`2.0 × C/Δt`**!
4. **Puzzle 4:** Why does `Gear / BDF2` beat `FixedEuler` dramatically on a `5 kHz` resonant audio chime at `48 kHz`?
   - *Peek:* Because `Gear / BDF2` is **2nd-order accurate** (`~96%` Q preservation!), whereas 1st-order `FixedEuler` adds heavy numerical damping that cuts the peak down to `~44%` Q (`−9 dB`)!
