# Solver Lab 10 Guide: Charge & Flux Conservation — Why `C(V) · dV/dt` Creates Fake Free Energy!

[Open Interactive Lab 10](../interactive/solver-lab-10-charge-flux-conservation.html) · [All 13 Solver Labs](spicesharp-under-the-hood-junior-labs.md) · [← Lab 9: Adaptive Timesteps](solver-lab-09-adaptive-lte-timesteps-junior-guide.md) · [Lab 11: C# Behavior Lifecycle →](solver-lab-11-entity-behavior-lifecycle-junior-guide.md)

**Imagine connecting a pure zero-DC AC current source to a capacitor — and watching the capacitor's DC voltage climb `+1 V, +2 V, +3 V, +4 V...` forever, creating free electrical energy out of thin air!**

In the 1970s, early SPICE MOSFET models actually had this exact bug! Engineers noticed switched-capacitor and charge-pump simulations drifting wildly until Donald Ward and Robert Dutton (1978) proved why: **multiplying a voltage-dependent capacitance $C(V)$ by $\Delta V / \Delta t$ does NOT conserve electric charge!**

> **Watch the fake DC voltage ratchet live!** Open the offline [Solver Lab 10 Interactive Playground](../interactive/solver-lab-10-charge-flux-conservation.html) to compare naive `C(V_prev) · ΔV/dt` (red trace climbing relentlessly!) against `SpiceSharp`'s charge-conserving `dQ(V)/dt` (teal trace with **`0.0000 V` drift** even at 6 coarse steps per cycle!).

---

## 1. Why `I = C(V_prev) · ΔV / Δt` Pumps Fake DC Voltage

By the chain rule of calculus, if stored charge is $Q(V)$, continuous current is:

$$i(t) = \frac{dQ(V(t))}{dt} = \underbrace{\frac{dQ}{dV}}_{C_{\text{inc}}(V)} \cdot \frac{dV}{dt}$$

In continuous calculus ($\Delta t \to 0$), $\frac{dQ}{dt}$ and $C(V)\frac{dV}{dt}$ look identical. **In discrete computer timesteps ($\Delta t > 0$), they are wildly different!**

Suppose capacitance increases with voltage ($C(+1\text{ V}) = 1.4\,\mu\text{F}$, $C(-1\text{ V}) = 0.6\,\mu\text{F}$), and we inject $+1\,\mu\text{C}$ on the half-cycle up and remove $-1\,\mu\text{C}$ on the half-cycle back down:
- **Naive `ΔV = ΔQ / C(V_prev)`:**
  - Starting at $0\text{ V}$ ($C = 1.0\,\mu\text{F}$), $+1\,\mu\text{C}$ raises voltage to **`+1.00 V`**.
  - Starting from $+1.00\text{ V}$ (where $C$ is now larger, $1.4\,\mu\text{F}$!), removing $-1\,\mu\text{C}$ only drops voltage by $-1 / 1.4 = -0.71\text{ V}$ — landing at **`+0.29 V` instead of `0.00 V`**! Every AC cycle ratchets voltage higher and higher!
- **`SpiceSharp` State-Function `Q(V_n) − Q(V_{n-1}) = ΔQ`:**
  - Over $N$ steps of a periodic cycle, the discrete changes **telescope** identically:
    $$\sum_{n=1}^{N} \bigl(Q(V_n) - Q(V_{n-1})\bigr) = Q(V_N) - Q(V_0) = 0 \implies \mathbf{V_N = V_0 \text{ (Zero Drift!)}}$$

![Solver Lab 10 figure comparing the telescoping zero-drift charge integral dQ(V)/dt against the non-conservative naive C(V) dV/dt voltage ratchet over multiple AC cycles.](../figures/solver-lab-10-charge-flux-conservation-plot.svg)

---

## 2. Capacitive Charge `Q(V)` & Inductive Flux `Φ(I)` Side by Side

By electromagnetic duality, the exact same rule governs saturating iron-core inductors and audio transformers ([LTspice-Style Nonlinear Passives](nonlinear-passives.md) & [Nonlinear Devices With History](solver/nonlinear-transient.md)):

| Quantity | Charge-Conserving Capacitor (`Q=`) | Flux-Conserving Inductor (`Flux=`) |
| --- | --- | --- |
| **SPICE Syntax (`UseCustomComponents()`)** | `C1 out 0 Q=1u*x+350n*x*x` | `L1 out 0 Flux=1m*x-100u*x*x*x` |
| **Independent Variable `x`** | Branch voltage $V = V(\text{node}+) - V(\text{node}-)$ | Branch current $I$ entering `node+` |
| **Conserved State Tracked in `IDerivative`** | Electric charge $Q(V)$ [coulombs] | Magnetic flux linkage $\Phi(I)$ [weber-turns] |
| **Exact Time Equation** | $I = \dfrac{dQ(V)}{dt}$ | $V = \dfrac{d\Phi(I)}{dt}$ |
| **Newton Jacobian Slope** | $C_{\text{inc}}(V) = \dfrac{dQ}{dV}$ | $L_{\text{inc}}(I) = \dfrac{d\Phi}{dI}$ |

---

## 3. Guided Exercises in Interactive Lab 10

Open [solver-lab-10-charge-flux-conservation.html](../interactive/solver-lab-10-charge-flux-conservation.html) and try:

1. **Watch the Fake Energy Pump:** In **Story 1**, watch the red naive curve climb to `+1.4 V` DC from a pure zero-mean AC sine current while the teal `dQ/dt` curve returns to `0.0000 V` on every cycle!
2. **Coarse-Step Stress Test (`6` steps/cycle):** Click **Story 2**. Even at ultra-coarse `dt`, `SpiceSharp`'s `Q(V)` state formulation still exhibits **`0.0000 V` net drift**!
3. **Verify Linear Equivalence (`α = 0`):** Click **Story 3** (`α = 0`). Both traces overlap *only* when capacitance is constant.
4. **Flip to Magnetic `Flux=` Mode:** Click **Story 4** to see why saturating transformers must integrate flux $\Phi(I)$ rather than $L(I)\cdot \Delta I/\Delta t$.

---

## 4. Run It Yourself in SPICE & C# (`NonlinearCapacitor` `Q=`)

Enable `UseCustomComponents()` (`SpiceDialect.LTspice`) to run charge-defined `Q=` capacitors and flux-defined `Flux=` inductors directly in `SpiceSharpParser`:

```spice
Solver Lab 10 - Charge-Conserving Nonlinear Capacitor Under Zero-Mean AC Drive
I1 0   out SIN(0 2m 1k)
Rbleed out 0 10MEG
C1 out 0   Q=1u*x+0.35u*x*x
.IC V(out)=0
.TRAN 25u 5m
.MEAS TRAN v_peak MAX V(out)
.MEAS TRAN v_end  FIND V(out) AT=5m
.END
```

Notice that after 5 full `1 kHz` sine cycles (`AT=5m`), `v_end` returns right back near `0.00 V` with zero runaway DC ratchet!

---

## 5. Beginner FAQ

- **How does `SpiceSharp` combine `IDerivative` integration with Newton-Raphson in C#?**
  Inside `Load()`, the component sets `_qCap.Value = Q(V_k)`, calls `_qCap.Integrate()`, and asks `_qCap.GetContributions(dQdV)` for the exact chain-rule Jacobian `G_eq = (2 / dt) · (dQ/dV)` and history `Rhs`! Let's step inside `SpiceSharp`'s C# code right now in [Lab 11: Entities, States & Behavior Lifecycle →](solver-lab-11-entity-behavior-lifecycle-junior-guide.md)!
