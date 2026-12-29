# 17 Interactive Under-the-Hood `SpiceSharp` & `SpiceSharpParser` Junior Labs

[Read Architecture Overview](spicesharp-architecture.md) · [Start Lab 1 Playground →](../interactive/solver-lab-01-mna-stamps.html) · [19 Tube & Real-Time Audio SPICE Labs](tube-circuits-junior-labs.md)

Ever wondered **what actually happens inside C#** between calling `SpiceCompiler.CompileText(netlist)` and reading `V(out) = 4.00 V`?
- How do resistors, batteries, op-amps, and inductors turn into a sparse matrix (`Y · v = b`)?
- Why does raw Newton-Raphson explode to $10^{70}\text{ Amps}$ on a `5 V` silicon diode without `pnjlim`?
- How does `.AC` sweep hundreds of frequencies without a single Newton loop, why does `.TRAN` reject converged steps, and why does `I = C(V)·ΔV/Δt` invent fake free DC energy?

Every lab below pairs a **100% offline interactive `<canvas>` HTML playground** (with Guided Stories, sliders, and *"Break It!"* failure switches) with a **full beginner-friendly Junior Guide** (6-sentence quick start, Kitchen-Table zero-math story, Plain-English Symbol Decoder, slow-motion worked arithmetic freeze-frame, "What If I Break It?" scenarios, and 30-Second Sanity Check), **two companion SVG figures** (both an analytical plot AND a schematic/architecture diagram!), **C# / SPICE verification snippets**, and links into the [16 reference solver chapters](spicesharp-architecture.md#chapters).

---

## Master Directory — All 17 Under-the-Hood Solver Labs

| # | Track | Junior Guide | Offline HTML Playground | Deep-Dive Reference | What You Can "Break & Rescue" Live |
| :-: | :--- | :--- | :--- | :--- | :--- |
| **1** | **Track 1:** Matrices & `LU` | [MNA Stamps & KCL Ledger](solver-lab-01-mna-stamps-junior-guide.md) | [Open Lab 1](../interactive/solver-lab-01-mna-stamps.html) | [MNA](solver/mna.md) · [Stamps](solver/stamps.md) | Cut ground → floating island (`det(Y)=0`) + `Gmin` rescue |
| **2** | **Track 1:** Matrices & `LU` | [Voltage Sources, Inductors & Branch Rows](solver-lab-02-voltage-branch-mna-junior-guide.md) | [Open Lab 2](../interactive/solver-lab-02-voltage-branch-mna.html) | [Equations](solver/equations.md) · [Inductors](solver/inductors.md) | Parallel `6 V \|\| 5 V` battery loop crash + `Rser` rescue |
| **3** | **Track 1:** Matrices & `LU` | [Controlled Sources (`G,E,F,H`) & Feedback](solver-lab-03-controlled-sources-junior-guide.md) | [Open Lab 3](../interactive/solver-lab-03-controlled-sources.html) | [Device Stamps](solver/device-stamps.md) | Asymmetric matrices (`Y ≠ Yᵀ`) & swapped `+ / −` op-amp pins |
| **4** | **Track 1:** Matrices & `LU` | [Sparse Matrices, `LU` Fill-In & Markowitz Game](solver-lab-04-sparse-lu-pivoting-junior-guide.md) | [Open Lab 4](../interactive/solver-lab-04-sparse-lu-pivoting.html) | [Sparse Matrix](solver/sparse-matrix.md) · [Pivoting](solver/factorization.md) | Hub-first `+30` red fill-ins vs. `0` Markowitz fill-in + `0`-diag pivot |
| **5** | **Track 2:** Nonlinear & Newton | [Nonlinear Devices & Norton Companion (`G_eq + I_eq`)](solver-lab-05-nonlinear-companion-junior-guide.md) | [Open Lab 5](../interactive/solver-lab-05-nonlinear-companion.html) | [Linearization](solver/linearization.md) · [Ideal Diode](ideal-diode.md) | Omit RHS intercept `I_eq` → tangent forced through `(0, 0)`! |
| **6** | **Track 2:** Nonlinear & Newton | [Why Raw Newton Explodes on Diodes (`pnjlim`)](solver-lab-06-pnjlim-convergence-junior-guide.md) | [Open Lab 6](../interactive/solver-lab-06-pnjlim-convergence.html) | [Convergence System](solver/newton.md) | Disable `pnjlim` → $10^{70}\text{ A}$ jump & `173`-step `ITL1` crash! |
| **7** | **Track 2:** Nonlinear & Newton | [`Gmin` Stepping, Source Stepping & `.NODESET`](solver-lab-07-homotopy-rescues-junior-guide.md) | [Open Lab 7](../interactive/solver-lab-07-homotopy-rescues.html) | [Analyses](solver/analyses.md) · [`.NODESET`](nodeset.md) | 3-root CMOS/BJT latch bifurcation & two-pass `.NODESET` steering |
| **8** | **Track 3:** `.AC` & `.TRAN` | [`.AC` Linearization & `Complex` Phasor Matrices](solver-lab-08-ac-complex-matrix-junior-guide.md) | [Open Lab 8](../interactive/solver-lab-08-ac-complex-matrix.html) | [`.AC` Sweep](ac.md) · [AC Math](solver/analyses.md#ac-small-signal-linearization) | Why `AC 1000` outputs `15,000 V` without clipping + Miller `C_gd` |
| **9** | **Track 3:** `.AC` & `.TRAN` | [Adaptive `.TRAN` Timesteps, LTE & Breakpoints](solver-lab-09-adaptive-lte-timesteps-junior-guide.md) | [Open Lab 9](../interactive/solver-lab-09-adaptive-lte-timesteps.html) | [Timesteps](solver/timesteps.md) · [Transient](solver/transient.md) | Disable `PULSE` breakpoints → narrow pulse completely skipped! |
| **10** | **Track 3:** `.AC` & `.TRAN` | [Charge `Q(V)` & Flux `Φ(I)` Conservation](solver-lab-10-charge-flux-conservation-junior-guide.md) | [Open Lab 10](../interactive/solver-lab-10-charge-flux-conservation.html) | [Nonlinear Passives](nonlinear-passives.md) · [History](solver/nonlinear-transient.md) | Naive `C(V_prev)·ΔV/dt` pumps fake perpetual DC free energy! |
| **11** | **Track 4:** C# & Auto-Diff | [`SpiceSharp` C# Entities, States & Behavior Lifecycle](solver-lab-11-entity-behavior-lifecycle-junior-guide.md) | [Open Lab 11](../interactive/solver-lab-11-entity-behavior-lifecycle.html) | [Behaviors](solver/behaviors.md) · [Models](solver/models.md) | Step through `.OP/.TRAN/.AC` & zero-GC `ElementSet<double>` |
| **12** | **Track 4:** C# & Auto-Diff | [Behavioral `B`-Sources & Symbolic AST Auto-Diff](solver-lab-12-behavioral-autodiff-junior-guide.md) | [Open Lab 12](../interactive/solver-lab-12-behavioral-autodiff.html) | [Behavioral Sources](behavioral-source.md) | Float64 finite-difference V-error curve & `if()` derivative cliffs |
| **13** | **Track 5:** Compiler | [5-Stage `SpiceCompiler` Pipeline & Ground-BFS Linter](solver-lab-13-parser-compiler-pipeline-junior-guide.md) | [Open Lab 13](../interactive/solver-lab-13-parser-compiler-pipeline.html) | [Source Map](solver/source-map.md) · [Inspector](circuit-inspection.md) | Missing Line-1 Title bug & floating capacitive divider BFS check |
| **14** | **Track 6:** Stiff & Live `.TRAN` | [`FixedTrapezoidal` vs. `Gear / BDF2` vs. `FixedEuler` (L-Stability)](solver-lab-14-bdf2-l-stability-junior-guide.md) | [Open Lab 14](../interactive/solver-lab-14-bdf2-l-stability.html) | [Integration Methods](transient-integration-methods.md) · [`.OPTIONS`](options.md) | Stiff `Δt/τ = 12` Trap `+−+−` ringing vs. L-stable `Gear/BDF2` & `5 kHz` audio Q |
| **15** | **Track 6:** Stiff & Live `.TRAN` | [Running Adaptive LTE `.TRAN` Live on a `48 kHz` Audio Clock](solver-lab-15-live-adaptive-tran-junior-guide.md) | [Open Lab 15](../interactive/solver-lab-15-live-adaptive-tran.html) | [Timesteps](solver/timesteps.md) · [Audio Studio](../../../samples/tube-audio-studio/README.md) | Live `CK` switch LTE rollbacks, disable 1-sample lookahead glitch & `¼×` Catmull-Rom |
| **16** | **Track 7:** `.NOISE` & Custom C# | [`.NOISE` Analysis & the Adjoint Transpose Trick (`Yᵀ · z = e_out`)](solver-lab-16-noise-adjoint-matrix-junior-guide.md) | [Open Lab 16](../interactive/solver-lab-16-noise-adjoint-matrix.html) | [`.NOISE`](noise.md) · [Analyses](solver/analyses.md#noise) | Flip `Y → Yᵀ` (1 solve vs `100` naive), `100 kΩ` grid stopper `−12.6 dB` SNR & WebAudio hiss! |
| **17** | **Track 7:** `.NOISE` & Custom C# | [Build a Complete 5-Behavior Custom `SpiceSharp` Audio Component](solver-lab-17-custom-audio-component-junior-guide.md) | [Open Lab 17](../interactive/solver-lab-17-custom-audio-component.html) | [Models](solver/models.md#custom-component-extension-points) · [Behaviors](solver/behaviors.md) | Unwire any of the 5 interfaces (`.TEMP`/`.AC`/`.TRAN`/`.NOISE`/conv) + WebAudio clipper! |

---

## Visual Tour of the 7 Learning Tracks

### Track 1 (Labs 1–4): How Circuits Become Sparse Matrices (`Y · v = b` & `L · U`)

Start here if you want to understand how Kirchhoff's laws become numbers in RAM:
- **[Lab 1](solver-lab-01-mna-stamps-junior-guide.md)** shows how every resistor drops a 4-corner `+g / −g` conductance stamp into `Y`.
- **[Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md)** explains why `0 Ω` voltage sources and DC inductors expand the matrix with extra branch-current rows (`0` on the diagonal!).
- **[Lab 3](solver-lab-03-controlled-sources-junior-guide.md)** reveals how active devices (`G, E, F, H`) break matrix symmetry (`Y ≠ Yᵀ`) and make negative feedback emerge automatically.
- **[Lab 4](solver-lab-04-sparse-lu-pivoting-junior-guide.md)** turns sparse `LU` factorization into an interactive graph game where eliminating leaves first beats hub-first fill-in (`0` vs. `+30` new nonzeros!).

![Track 1 preview: Beat Markowitz sparse LU fill-in comparison between hub-first elimination and leaf-first minimum-degree elimination.](../figures/solver-lab-04-sparse-lu-pivoting-plot.svg)

---

### Track 2 (Labs 5–7): How Linear Matrices Solve Curved Semiconductors

Once you can solve `A · x = b`, how do you solve $I = I_S(e^{V/V_T} - 1)$?
- **[Lab 5](solver-lab-05-nonlinear-companion-junior-guide.md)** linearizes any curve at guess $V_k$ into a tangent resistor $G_{\text{eq}}$ (`Y` stamp) in parallel with intercept current $I_{\text{eq}}$ (`b` stamp).
- **[Lab 6](solver-lab-06-pnjlim-convergence-junior-guide.md)** toggles SPICE's famous `pnjlim` junction limiter ON/OFF (`7` steps vs. $10^{70}\text{ A}$ overflow!) and unpacks dual `|ΔV|` + `|Î − I|` convergence.
- **[Lab 7](solver-lab-07-homotopy-rescues-junior-guide.md)** animates `SpiceSharp`'s `Gmin` stepping, source stepping (`α: 0% → 100%`), and two-pass `.NODESET` springs on a 3-state latch butterfly diagram.

![Track 2 preview: pnjlim logarithmic junction clamping converging in 7 steps versus raw Newton overshooting to 5 V.](../figures/solver-lab-06-pnjlim-convergence-plot.svg)

---

### Track 3 (Labs 8–10): Frequency Phasors (`.AC`), Adaptive Time (`.TRAN`) & Conservation Laws

- **[Lab 8](solver-lab-08-ac-complex-matrix-junior-guide.md)** traces the hand-off from Stage 1 real `.OP` (`ElementSet<double>`) to Stage 2 `ElementSet<Complex>` ($s = j2\pi f$).
- **[Lab 9](solver-lab-09-adaptive-lte-timesteps-junior-guide.md)** opens the hood on discrete capacitor companions ($G_{\text{eq}} = 2C/\Delta t$), `LTE` step rejections/rollbacks, `PULSE` breakpoints, and real-time `FixedTrapezoidal`.
- **[Lab 10](solver-lab-10-charge-flux-conservation-junior-guide.md)** demonstrates the 1978 Ward-Dutton discovery: why integrating state functions `Q(V)` and `Flux(I)` prevents fake perpetual DC drift!

![Track 3 preview: Exact charge-conserving dQ(V)/dt integration versus naive C(V) dV/dt upward DC voltage ratchet.](../figures/solver-lab-10-charge-flux-conservation-plot.svg)

---

### Tracks 4 & 5 (Labs 11–13): `SpiceSharp` C# Internals, Auto-Diff ASTs & `SpiceCompiler`

Ready to write your own custom C# models or contribute to `SpiceSharp` and `SpiceSharpParser`?
- **[Lab 11](solver-lab-11-entity-behavior-lifecycle-junior-guide.md)** steps line-by-line through `Entity`, `IBiasingBehavior`, `ITimeBehavior`, `IFrequencyBehavior`, and cached zero-GC `ElementSet<double>` pointers.
- **[Lab 12](solver-lab-12-behavioral-autodiff-junior-guide.md)** visualizes how `SpiceSharpBehavioral` symbolically differentiates expression ASTs to 16-digit precision (beating floating-point finite differences) and when native C# CSE wins by `3.1×`.
- **[Lab 13](solver-lab-13-parser-compiler-pipeline-junior-guide.md)** walks all 5 stages of `SpiceCompiler.CompileText()` from lexing and `.SUBCKT` flattening to Ground-BFS floating-node detection!

![Track 5 preview: 5-stage SpiceCompiler pipeline from raw SPICE text to flattened SpiceSharp.Circuit.](../figures/solver-lab-13-parser-compiler-pipeline-plot.svg)

---

### Track 6 (Labs 14–15): Stiff L-Stability (`Gear / BDF2`) & Live Adaptive LTE Streaming

Ready to understand how `TubeAudioStudio` runs **all 9 live SPICE `.TRAN` engines** (including pure, unmodified adaptive `SpiceSharp` without DK-MNA!) glitch-free on a `48 kHz` WASAPI audio clock?
- **[Lab 14](solver-lab-14-bdf2-l-stability-junior-guide.md)** contrasts A-stability vs. **L-stability** (`|R(-∞)| → 0`), demonstrating why `FixedTrapezoidal` rings `+−+−` on stiff switches/chokes while 2nd-order **`Gear / BDF2`** tames ringing without dulling `5 kHz` treble like `FixedEuler`.
- **[Lab 15](solver-lab-15-live-adaptive-tran-junior-guide.md)** opens the hood on `RealtimeSpiceTranSession`'s **`1`-sample lookahead (`20.8 µs`)**, zero-breakpoint `64`-sample ring buffer, bounded `MaxSubSteps = 24`, and `¼×` Catmull-Rom upsampling!

![Track 6 preview: FixedTrapezoidal Nyquist zigzag ringing versus L-stable Gear/BDF2 and FixedEuler on a stiff switch step.](../figures/solver-lab-14-bdf2-l-stability-plot.svg)

![Track 6 preview: Dual timeline showing 1-sample lookahead ring buffer bridging a locked 48 kHz audio clock with adaptive LTE substeps and rollbacks.](../figures/solver-lab-15-live-adaptive-tran-plot.svg)

---

### Track 7 (Labs 16–17): `.NOISE` Adjoint Transpose (`Yᵀ · z = e_out`) & Full 5-Behavior Custom Audio Components

Ready to understand how `SpiceSharp` computes audio-band hiss across 100+ parts in a single solve — and how to write your own custom C# audio component that runs in every simulation?
- **[Lab 16](solver-lab-16-noise-adjoint-matrix-junior-guide.md)** shows how `Noise.NzIterate` flips forward signal flow `Y` into backward sensitivity `Yᵀ`, reuses `L · U` via `SolveTransposed`, and reveals why an upstream `10 kΩ` input resistor causes `90.8%` of preamp hiss while the `20 kΩ` plate load causes only `0.1%`!
- **[Lab 17](solver-lab-17-custom-audio-component-junior-guide.md)** builds a complete **`AudioSoftClipper`** custom `Component<T>` from scratch stacking all 5 behaviors (`ITemperatureBehavior`, `IBiasingBehavior` + `IConvergenceBehavior`, `IFrequencyBehavior`, `ITimeBehavior`, and `INoiseBehavior`) — with live WebAudio preview and "Break It!" unwiring switches!

![Track 7 preview: Forward matrix Y flipping into adjoint transpose Y^T for one-shot preamp noise calculation alongside 20 Hz to 20 kHz output and input-referred noise density.](../figures/solver-lab-16-noise-adjoint-matrix-plot.svg)

![Track 7 preview: Five-layer SpiceSharp custom component behavior inheritance stack alongside AudioSoftClipper 27 C versus 85 C clipping waveforms.](../figures/solver-lab-17-custom-audio-component-plot.svg)

---

## Quick Verification Netlist (Exercises All 5 Tracks in One Run!)

This compact circuit combines an MNA voltage branch (`V1`), a subcircuit (`X1`) with an out-of-order `.PARAM`, a nonlinear silicon diode (`D1` with `pnjlim`), a behavioral `B`-source (`B1` with symbolic auto-diff), and adaptive `.TRAN` integration:

```spice
All-in-One Under-the-Hood Verification Circuit
V1 in  0   PULSE(0 5 0.2m 20u 20u 1.2m 3m)
X1 in  mid RC_PAD Rval={Rmain}
D1 mid clp D1N4148
R2 mid clp 10k
B1 out 0   V={0.5 * V(clp) * (1 + 0.1 * V(clp))}
RL out 0   2k

.SUBCKT RC_PAD a b Rval=1k
R1 a b {Rval}
C1 b 0 0.22u
.ENDS RC_PAD

.MODEL D1N4148 D(IS=2.52n RS=0.568 N=1.752)
.PARAM Rmain=1.5k
.TRAN 40u 2m
.MEAS TRAN v_clamp_pk MAX V(clp)
.MEAS TRAN v_out_pk   MAX V(out)
.END
```
