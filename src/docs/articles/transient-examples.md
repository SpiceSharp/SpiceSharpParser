# Transient circuit examples

**Part 2 of 5** · [Overview](transient-integration-methods.md#guide-chapters) · [Previous — RC charging](transient-integration-methods.md) · [Next — Circuit matrix](transient-matrix.md)

Start with the [RC charging step](transient-integration-methods.md#worked-example-1-rc-charging-step) for a voltage that rises toward 5 V.
Here the first circuit replaces the capacitor with an inductor. Watch how
the current changes over the same 1 ms time constant.

## Worked Examples

Look for the component that stores energy. The solver carries its
charge or flux forward from one accepted timestep to the next. A resistor
needs no stored history, but its value sets how quickly that energy
can dissipate.

## Worked Example 2: RL Current Ramp

Follow **current** through the inductor. At first, almost the entire
5 V appears across `L1`. As current builds, more of the supply voltage
appears across `R1` and the inductor voltage falls toward zero.

![A 5 V pulse drives a 10 Ω resistor R1 in series with a 10 mH inductor L1. The node out is at their junction.](../figures/rl-ramp-schematic.svg)

```spice
RL current ramp
V1 in 0 PULSE(0 5 0 1n 1n 5m 10m)
R1 in out 10
L1 out 0 10m
.OPTIONS METHOD=TRAP
.TRAN 10u 5m 10u
.SAVE V(out) I(L1)
.END
```

The steady current is $5\,\text{V}/10\,\Omega = 0.5\,\text{A}$.
The time constant tells you when to expect 63% of that current.

$$
\tau = \frac{L}{R} = \frac{10\,\text{mH}}{10\,\Omega} = 1\,\text{ms}
$$

![Inductor current rises toward 500 mA. The marked point is 316 mA at 1 ms, and the current reaches about 497 mA at 5 ms.](../figures/rl-ramp-plot.svg)

Check the marked point against the other saved signal. At 316 mA,
`R1` drops 3.16 V, leaving **1.84 V** across `L1` at `V(out)`.

| Component | What it represents | What it contributes in `.TRAN` | Integration/history term |
|-----------|--------------------|--------------------------------|--------------------------|
| `V1` | Input step source. | Time-dependent voltage at node `in`. | No stored history; pulse edge affects timestep choice. |
| `R1` | Current limiter and damping. | Algebraic conductance in series with `L1`. | None directly; sets `L/R`. |
| `L1` | Stored magnetic energy. | Branch-current unknown plus branch equation. | Flux history and `dPhi/dt`. |
| `I(L1)` | Inductor branch current. | Extra MNA unknown solved with node voltages. | Accepted current seeds future flux history. |

## Worked Example 3: RLC Ringing And Method Choice

The pulse lasts only 1 µs. After it ends, `L1` and `C1` keep exchanging
energy. The output swings above and below zero as the resistors
dissipate energy. These shrinking oscillations are called **ringing**.

![A 5 V pulse drives a 1 Ω resistor and a 10 µH inductor in series. A 100 nF capacitor and a 1 kΩ load connect in parallel from out to ground.](../figures/rlc-ringing-schematic.svg)

```spice
RLC ringing comparison
V1 in 0 PULSE(0 5 0 1n 1n 1u 10m)
R1 in tank 1
L1 tank out 10u
C1 out 0 100n
Rload out 0 1k
.OPTIONS METHOD=TRAP
.TRAN 50n 200u 50n
.SAVE V(out) I(L1)
.END
```

The plot shows the first 50 µs of the 200 µs run with trapezoidal
integration. Use the first three positive peaks as reference points.

![With METHOD=TRAP, V(out) oscillates around zero. The first three positive peaks fall from 4.41 V to 3.12 V to 2.21 V.](../figures/rlc-ringing-plot.svg)

Replace the `.OPTIONS` line and repeat the run.

```spice
.OPTIONS METHOD=GEAR
```

Compare the peak heights at the same timestep limit. Gear can add
numerical damping, so later peaks may be lower. If the results differ,
halve the last `50n` in `.TRAN` to `25n` and compare again. Check that
the resistance values reflect the losses in your circuit.

Trapezoidal integration usually preserves smooth oscillations well.
Gear can help when abrupt transitions cause successive samples to
alternate high and low.

## Worked Example 4: Pulse Edge Through An RC

The pulse stays high for 100 ns, but its rising edge lasts only 1 ns.
The circuit's time constant is also 1 ns. Zoom in on the edge to see
how much the output lags the input.

![A 5 V pulse drives a 100 Ω resistor R1. A 10 pF capacitor C1 connects the output to ground.](../figures/rc-pulse-schematic.svg)

```spice
Fast pulse through small RC
V1 in 0 PULSE(0 5 100n 1n 1n 100n 500n)
R1 in out 100
C1 out 0 10p
.OPTIONS METHOD=TRAP
.TRAN 1n 1u 0 0.5n
.SAVE V(in) V(out)
.END
```

![From 99 to 107 ns, the input rises from 0 to 5 V between 100 and 101 ns. At 101 ns the output is still at 1.82 V, then approaches 5 V.](../figures/rc-pulse-plot.svg)

At **101 ns** the input has reached 5 V, but the output is only
**1.82 V**. The source spent the whole first time constant rising to
5 V. An instantaneous step would have given the capacitor the full
5 V drive from the start, bringing the output to 3.16 V by then.

To check the accuracy of the marked value, reduce the maximum step
from `0.5n` to `0.1n` and compare `V(out)` at 101 ns. A sharp edge can
require extra Newton iterations. If the estimated error is too large,
the solver retries with a shorter step and recalculates the capacitor's
equivalent conductance for that interval.

## Worked Example 5: Rectifier With Smoothing Capacitor

The diode charges `C1` when the input rises far enough above the
capacitor voltage. Between pulses, `C1` supplies the load.

![A 50 Hz sine source drives the anode of D1. Its cathode feeds a 100 µF capacitor and a 1 kΩ load in parallel to ground.](../figures/rectifier-schematic.svg)

```spice
Half-wave rectifier with smoothing capacitor
V1 ac 0 SIN(0 12 50)
D1 ac out Dmod
Rload out 0 1k
C1 out 0 100u
.MODEL Dmod D(IS=1e-14)
.OPTIONS METHOD=GEAR
.TRAN 100u 100m 100u
.SAVE V(ac) V(out) I(D1)
.END
```

![Over five cycles, the output stays positive and recharges near each positive input peak. The lower trace shows a 394 mA startup peak in D1 and later bursts near 223 mA.](../figures/rectifier-plot.svg)

Read the panels together. Each burst of diode current lines up with a
rise in `V(out)`. The first burst is largest because `C1` starts empty.
Later bursts supply the load and replace the charge lost between peaks.

The discharge time constant is **100 ms**, five times the 20 ms input
period. The short charging intervals and slow discharge make Gear a
useful choice here. Near each switching point, the diode's conductance
changes rapidly and the solver may need shorter steps.

## Worked Example 6: Nonlinear Capacitor `Q=...`

Replace the fixed 1 µF capacitor in Example 1 with a capacitor whose
capacitance increases with voltage. Enable the custom component mappings
with [`UseCustomComponents()`](nonlinear-passives.md). The core parser alone rejects `Q=` here.

```spice
Nonlinear charge-defined capacitor
V1 in 0 PULSE(0 5 0 1n 1n 5m 10m)
R1 in out 1k
C1 out 0 Q=1u*x+100n*x*x
.OPTIONS METHOD=TRAP
.TRAN 10u 5m 10u
.SAVE V(out) @C1[q] @C1[capacitance] @C1[dqdt]
.END
```

![At 1 ms the nonlinear capacitor reaches 2.69 V while the fixed 1 µF capacitor reaches 3.16 V. The lower trace shows incremental capacitance growing from 1 to 1.95 µF over 5 ms.](../figures/charge-plot.svg)

The upper curves start together, then the voltage across the nonlinear
capacitor rises more slowly. The lower curve explains why. As the voltage
rises, each additional volt requires more charge.

In the `Q=` expression, `x` is the capacitor voltage. The expression
gives the stored charge in coulombs.

$$
Q(V) = 1u \cdot V + 100n \cdot V^2
$$

The slope of this curve gives the **incremental capacitance** plotted
in the lower panel.

$$
C_{\text{inc}} = \frac{dQ}{dV} = 1u + 200n \cdot V
$$

Use these exports to follow the charge, capacitance and current separately.

| Export | Meaning |
|--------|---------|
| `@C1[q]` | Present stored charge. |
| `@C1[capacitance]` | Present incremental capacitance `dQ/dV`. |
| `@C1[dqdt]` | Time derivative of charge, which is capacitor current. |

## Worked Example 7: Nonlinear Inductor `Flux=...`

Keep the 10 Ω resistor from Example 2 and replace the fixed 10 mH
inductor with a flux model. Use the same [custom reader setup](nonlinear-passives.md) as in Example 6 so that `Flux=` is interpreted as a function of current.

```spice
Nonlinear flux-defined inductor
V1 in 0 PULSE(0 5 0 1n 1n 5m 10m)
R1 in out 10
L1 out 0 Flux=10m*x-2m*x*x*x
.OPTIONS METHOD=TRAP
.TRAN 10u 5m 10u
.SAVE I(L1) @L1[flux] @L1[inductance] @L1[dfluxdt]
.END
```

![The nonlinear inductor current rises slightly faster than the fixed 10 mH reference. Both approach 0.5 A. Incremental inductance falls from 10 mH to 8.51 mH over 5 ms.](../figures/flux-plot.svg)

The current curves nearly overlap. Compare them at **2 ms**. The
nonlinear inductor carries about 440 mA and the fixed inductor about
432 mA. The lower trace shows why the gap opens. As inductance falls,
the same voltage can change the current more quickly.

Here `x` is the branch current in amperes. For this 0 to 0.5 A pulse
response, the flux linkage in weber-turns is

$$
\Phi(I) = 0.010 I - 0.002 I^3
$$

The slope of the flux curve gives the **incremental inductance**.

$$
L_{\text{inc}} = \frac{d\Phi}{dI} = 0.010 - 0.006 I^2
$$

The incremental inductance falls from 10 mH at zero current to 8.5 mH
at 0.5 A. Use this polynomial only over the illustrated current range.
Its slope eventually becomes negative if extrapolated.

Use these exports to follow the flux linkage, inductance and voltage.

| Export | Meaning |
|--------|---------|
| `@L1[flux]` | Present stored flux linkage. |
| `@L1[inductance]` | Present incremental inductance `dPhi/dI`. |
| `@L1[dfluxdt]` | Time derivative of flux, which is inductor voltage. |

## Worked Example 8: UIC Initial Conditions

Initial conditions matter because they seed integration history.

```spice
Capacitor starts charged
V1 in 0 0
R1 in out 1k
C1 out 0 1u IC=5
.TRAN 10u 5m 10u UIC
.SAVE V(out)
.END
```

With `UIC`, SpiceSharp skips the DC operating point and initializes the
capacitor's stored charge from `IC=5`. To set the exported node voltage at
time zero as well, add `.IC V(out)=5`. After one time constant (1 ms),
the voltage should be about 1.84 V.

For an inductor:

```spice
Inductor starts with current
V1 in 0 0
R1 in out 10
L1 out 0 10m IC=100m
.TRAN 10u 5m 10u UIC
.SAVE I(L1)
.END
```

Components used across the two `UIC` cases:

| Component | What it represents | What it contributes in `.TRAN` | Integration/history term |
|-----------|--------------------|--------------------------------|--------------------------|
| `V1` | Zero source/reference drive. | Keeps the external drive fixed at 0 V. | No stored history. |
| `R1` | Discharge path or damping path. | Algebraic conductance. | None directly; sets decay rate. |
| `C1 IC=5` | Initially charged capacitor. | Starts with terminal voltage from `IC`. | Initial charge history. |
| `L1 IC=100m` | Initially energized inductor. | Starts with branch current from `IC`. | Initial flux history. |
| `UIC` | Initial-condition mode. | Skips DC operating point initialization. | Uses device `IC=` values to seed dynamic state. |

Without `UIC`, SpiceSharp starts from a DC operating point. A node-voltage
statement such as [`.IC V(out)=5`](ic.md) constrains that solve, then the
solver releases the constraint. With `UIC`, the node voltage seeds the
initial state directly. The `IC=` values on the capacitor and inductor
above specify device states for the `UIC` path.

**Part 2 of 5** · [Overview](transient-integration-methods.md#guide-chapters) · [Previous — RC charging](transient-integration-methods.md) · [Next — Circuit matrix](transient-matrix.md)
