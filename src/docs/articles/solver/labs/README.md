# Interactive solver labs

[Documentation](../../../index.md) · [Solver overview](../../spicesharp-architecture.md) · [All 16 chapters](../../spicesharp-architecture.md#chapters) · [Tube labs](../../tubes/tube-circuits-junior-labs.md#lab-directory)

Follow a voltage divider from the netlist to the matrix, then change the
circuit and see why a solve succeeds or fails. Each guide includes a worked
example and figures. Open the matching HTML file from a local checkout
to run the experiment offline.

Start with [lab 1](solver-lab-01-mna-stamps-junior-guide.md), browse the
[illustrated tracks](#visual-tour-of-the-7-learning-tracks) or run the
[verification netlist](#verification-netlist).

## Lab directory

| Guide | Try it | Offline lab | Reference |
| --- | --- | --- | --- |
| [1. Matrix stamps](solver-lab-01-mna-stamps-junior-guide.md) | Disconnect ground and find the floating nodes. | [Lab 1](../../../interactive/solver-lab-01-mna-stamps.html) | [MNA](../mna.md) · [Stamps](../stamps.md) |
| [2. Voltage sources and inductors](solver-lab-02-voltage-branch-mna-junior-guide.md) | Connect unequal ideal voltage sources in parallel. | [Lab 2](../../../interactive/solver-lab-02-voltage-branch-mna.html) | [Equations](../equations.md) · [Inductors](../inductors.md) |
| [3. Controlled sources](solver-lab-03-controlled-sources-junior-guide.md) | Swap the inputs of a feedback amplifier. | [Lab 3](../../../interactive/solver-lab-03-controlled-sources.html) | [Device Stamps](../device-stamps.md) |
| [4. Sparse LU factorization](solver-lab-04-sparse-lu-pivoting-junior-guide.md) | Compare pivot orders and count new matrix entries. | [Lab 4](../../../interactive/solver-lab-04-sparse-lu-pivoting.html) | [Sparse Matrix](../sparse-matrix.md) · [Pivoting](../factorization.md) |
| [5. Nonlinear devices](solver-lab-05-nonlinear-companion-junior-guide.md) | Remove the intercept from the tangent model. | [Lab 5](../../../interactive/solver-lab-05-nonlinear-companion.html) | [Linearization](../linearization.md) · [Ideal Diode](../../ideal-diode.md) |
| [6. Diode convergence](solver-lab-06-pnjlim-convergence-junior-guide.md) | Disable `pnjlim` and follow the Newton iterations. | [Lab 6](../../../interactive/solver-lab-06-pnjlim-convergence.html) | [Convergence System](../newton.md) |
| [7. Convergence aids](solver-lab-07-homotopy-rescues-junior-guide.md) | Use `.NODESET` to steer a latch to a different solution. | [Lab 7](../../../interactive/solver-lab-07-homotopy-rescues.html) | [Analyses](../analyses.md) · [`.NODESET`](../../nodeset.md) |
| [8. AC analysis](solver-lab-08-ac-complex-matrix-junior-guide.md) | Change the input amplitude in a linearized circuit. | [Lab 8](../../../interactive/solver-lab-08-ac-complex-matrix.html) | [`.AC` Sweep](../../ac.md) · [AC Math](../analyses.md#ac-small-signal-linearization) |
| [9. Adaptive timesteps](solver-lab-09-adaptive-lte-timesteps-junior-guide.md) | Disable breakpoints and look for a missed pulse. | [Lab 9](../../../interactive/solver-lab-09-adaptive-lte-timesteps.html) | [Timesteps](../timesteps.md) · [Transient](../transient.md) |
| [10. Charge and flux](solver-lab-10-charge-flux-conservation-junior-guide.md) | Compare two ways of integrating a nonlinear capacitor. | [Lab 10](../../../interactive/solver-lab-10-charge-flux-conservation.html) | [Nonlinear Passives](../../nonlinear-passives.md) · [History](../nonlinear-transient.md) |
| [11. C# behavior lifecycle](solver-lab-11-entity-behavior-lifecycle-junior-guide.md) | Trace a component through bias, transient and AC solves. | [Lab 11](../../../interactive/solver-lab-11-entity-behavior-lifecycle.html) | [Behaviors](../behaviors.md) · [Models](../models.md) |
| [12. Behavioral sources](solver-lab-12-behavioral-autodiff-junior-guide.md) | Compare symbolic and numerical derivatives. | [Lab 12](../../../interactive/solver-lab-12-behavioral-autodiff.html) | [Behavioral Sources](../../behavioral-source.md) |
| [13. Compiler pipeline](solver-lab-13-parser-compiler-pipeline-junior-guide.md) | Trace a missing title and a floating divider. | [Lab 13](../../../interactive/solver-lab-13-parser-compiler-pipeline.html) | [Source Map](../source-map.md) · [Inspector](../../circuit-inspection.md) |
| [14. Integration methods](solver-lab-14-bdf2-l-stability-junior-guide.md) | Compare ringing with trapezoidal, Gear and Euler methods. | [Lab 14](../../../interactive/solver-lab-14-bdf2-l-stability.html) | [Integration Methods](../../transient-integration-methods.md) · [`.OPTIONS`](../../options.md) |
| [15. Live transient audio](solver-lab-15-live-adaptive-tran-junior-guide.md) | Watch adaptive steps meet the 48 kHz audio clock. | [Lab 15](../../../interactive/solver-lab-15-live-adaptive-tran.html) | [Timesteps](../timesteps.md) · [Audio Studio](../../../../../samples/tube-audio-studio/README.md) |
| [16. Noise analysis](solver-lab-16-noise-adjoint-matrix-junior-guide.md) | Trace input noise contributions with an adjoint solve. | [Lab 16](../../../interactive/solver-lab-16-noise-adjoint-matrix.html) | [`.NOISE`](../../noise.md) · [Analyses](../analyses.md#noise) |
| [17. Custom audio component](solver-lab-17-custom-audio-component-junior-guide.md) | Disconnect a behavior and check which analyses change. | [Lab 17](../../../interactive/solver-lab-17-custom-audio-component.html) | [Models](../models.md#custom-component-extension-points) · [Behaviors](../behaviors.md) |

## Visual Tour of the 7 Learning Tracks

### Track 1 (Labs 1–4): How Circuits Become Sparse Matrices (`Y · v = b` & `L · U`)

Start here if you want to understand how Kirchhoff's laws become numbers in RAM:
- **[Lab 1](solver-lab-01-mna-stamps-junior-guide.md)** shows how every resistor drops a 4-corner `+g / −g` conductance stamp into `Y`.
- **[Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md)** explains why `0 Ω` voltage sources and DC inductors expand the matrix with extra branch-current rows (`0` on the diagonal!).
- **[Lab 3](solver-lab-03-controlled-sources-junior-guide.md)** reveals how active devices (`G, E, F, H`) break matrix symmetry (`Y ≠ Yᵀ`) and make negative feedback emerge automatically.
- **[Lab 4](solver-lab-04-sparse-lu-pivoting-junior-guide.md)** turns sparse `LU` factorization into an interactive graph game where eliminating leaves first beats hub-first fill-in (`0` vs. `+30` new nonzeros!).

![Track 1 preview: Beat Markowitz sparse LU fill-in comparison between hub-first elimination and leaf-first minimum-degree elimination.](../../../figures/solver-lab-04-sparse-lu-pivoting-plot.svg)

---

### Track 2 (Labs 5–7): How Linear Matrices Solve Curved Semiconductors

Once you can solve `A · x = b`, how do you solve $I = I_S(e^{V/V_T} - 1)$?
- **[Lab 5](solver-lab-05-nonlinear-companion-junior-guide.md)** linearizes any curve at guess $V_k$ into a tangent resistor $G_{\text{eq}}$ (`Y` stamp) in parallel with intercept current $I_{\text{eq}}$ (`b` stamp).
- **[Lab 6](solver-lab-06-pnjlim-convergence-junior-guide.md)** toggles SPICE's famous `pnjlim` junction limiter ON/OFF (`7` steps vs. $10^{70}\text{ A}$ overflow!) and unpacks dual `|ΔV|` + `|Î − I|` convergence.
- **[Lab 7](solver-lab-07-homotopy-rescues-junior-guide.md)** animates `SpiceSharp`'s `Gmin` stepping, source stepping (`α: 0% → 100%`), and two-pass `.NODESET` springs on a 3-state latch butterfly diagram.

![Track 2 preview: pnjlim logarithmic junction clamping converging in 7 steps versus raw Newton overshooting to 5 V.](../../../figures/solver-lab-06-pnjlim-convergence-plot.svg)

---

### Track 3 (Labs 8–10): Frequency Phasors (`.AC`), Adaptive Time (`.TRAN`) & Conservation Laws

- **[Lab 8](solver-lab-08-ac-complex-matrix-junior-guide.md)** traces the hand-off from Stage 1 real `.OP` (`ElementSet<double>`) to Stage 2 `ElementSet<Complex>` ($s = j2\pi f$).
- **[Lab 9](solver-lab-09-adaptive-lte-timesteps-junior-guide.md)** opens the hood on discrete capacitor companions ($G_{\text{eq}} = 2C/\Delta t$), `LTE` step rejections/rollbacks, `PULSE` breakpoints, and real-time `FixedTrapezoidal`.
- **[Lab 10](solver-lab-10-charge-flux-conservation-junior-guide.md)** demonstrates the 1978 Ward-Dutton discovery: why integrating state functions `Q(V)` and `Flux(I)` prevents fake perpetual DC drift!

![Track 3 preview: Exact charge-conserving dQ(V)/dt integration versus naive C(V) dV/dt upward DC voltage ratchet.](../../../figures/solver-lab-10-charge-flux-conservation-plot.svg)

---

### Tracks 4 & 5 (Labs 11–13): `SpiceSharp` C# Internals, Auto-Diff ASTs & `SpiceCompiler`

Ready to write your own custom C# models or contribute to `SpiceSharp` and `SpiceSharpParser`?
- **[Lab 11](solver-lab-11-entity-behavior-lifecycle-junior-guide.md)** steps line-by-line through `Entity`, `IBiasingBehavior`, `ITimeBehavior`, `IFrequencyBehavior`, and cached zero-GC `ElementSet<double>` pointers.
- **[Lab 12](solver-lab-12-behavioral-autodiff-junior-guide.md)** visualizes how `SpiceSharpBehavioral` symbolically differentiates expression ASTs to 16-digit precision (beating floating-point finite differences) and when native C# CSE wins by `3.1×`.
- **[Lab 13](solver-lab-13-parser-compiler-pipeline-junior-guide.md)** walks all 5 stages of `SpiceCompiler.CompileText()` from lexing and `.SUBCKT` flattening to Ground-BFS floating-node detection!

![Track 5 preview: 5-stage SpiceCompiler pipeline from raw SPICE text to flattened SpiceSharp.Circuit.](../../../figures/solver-lab-13-parser-compiler-pipeline-plot.svg)

---

### Track 6 (Labs 14–15): Stiff L-Stability (`Gear / BDF2`) & Live Adaptive LTE Streaming

Ready to understand how `TubeAudioStudio` runs **all 9 live SPICE `.TRAN` engines** (including pure, unmodified adaptive `SpiceSharp` without DK-MNA!) glitch-free on a `48 kHz` WASAPI audio clock?
- **[Lab 14](solver-lab-14-bdf2-l-stability-junior-guide.md)** contrasts A-stability vs. **L-stability** (`|R(-∞)| → 0`), demonstrating why `FixedTrapezoidal` rings `+−+−` on stiff switches/chokes while 2nd-order **`Gear / BDF2`** tames ringing without dulling `5 kHz` treble like `FixedEuler`.
- **[Lab 15](solver-lab-15-live-adaptive-tran-junior-guide.md)** opens the hood on `RealtimeSpiceTranSession`'s **`1`-sample lookahead (`20.8 µs`)**, zero-breakpoint `64`-sample ring buffer, bounded `MaxSubSteps = 24`, and `¼×` Catmull-Rom upsampling!

![Track 6 preview: FixedTrapezoidal Nyquist zigzag ringing versus L-stable Gear/BDF2 and FixedEuler on a stiff switch step.](../../../figures/solver-lab-14-bdf2-l-stability-plot.svg)

![Track 6 preview: Dual timeline showing 1-sample lookahead ring buffer bridging a locked 48 kHz audio clock with adaptive LTE substeps and rollbacks.](../../../figures/solver-lab-15-live-adaptive-tran-plot.svg)

---

### Track 7 (Labs 16–17): `.NOISE` Adjoint Transpose (`Yᵀ · z = e_out`) & Full 5-Behavior Custom Audio Components

Ready to understand how `SpiceSharp` computes audio-band hiss across 100+ parts in a single solve — and how to write your own custom C# audio component that runs in every simulation?
- **[Lab 16](solver-lab-16-noise-adjoint-matrix-junior-guide.md)** shows how `Noise.NzIterate` flips forward signal flow `Y` into backward sensitivity `Yᵀ`, reuses `L · U` via `SolveTransposed`, and reveals why an upstream `10 kΩ` input resistor causes `90.8%` of preamp hiss while the `20 kΩ` plate load causes only `0.1%`!
- **[Lab 17](solver-lab-17-custom-audio-component-junior-guide.md)** builds a complete **`AudioSoftClipper`** custom `Component<T>` from scratch stacking all 5 behaviors (`ITemperatureBehavior`, `IBiasingBehavior` + `IConvergenceBehavior`, `IFrequencyBehavior`, `ITimeBehavior`, and `INoiseBehavior`) — with live WebAudio preview and "Break It!" unwiring switches!

![Track 7 preview: Forward matrix Y flipping into adjoint transpose Y^T for one-shot preamp noise calculation alongside 20 Hz to 20 kHz output and input-referred noise density.](../../../figures/solver-lab-16-noise-adjoint-matrix-plot.svg)

![Track 7 preview: Five-layer SpiceSharp custom component behavior inheritance stack alongside AudioSoftClipper 27 C versus 85 C clipping waveforms.](../../../figures/solver-lab-17-custom-audio-component-plot.svg)

---

## Verification netlist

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
