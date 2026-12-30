# How an output capacitor changes bass response

[Power amplifiers](transistor-amp-speaker-power-junior-guide.md) · Part 2 of 4 · [Workbench](../../interactive/transistor-amp-speaker-power-lab.html) · [Next — Bridge drive](transistor-amp-bridge.md)

With one 12 V supply, the amplifier output rests near 6 V so it can swing
up and down. Connecting an 8 Ω resistor directly to that midpoint would
draw 0.75 A at idle if the stage could maintain 6 V. A series capacitor
blocks steady current after charging. It also attenuates low frequencies.

## Sweep the capacitance

Predict which value will pass most of a 40 Hz tone. Run this
[AC sweep](../ac.md) with the [file example](../../../../PROJECT_GUIDE.md#quick-example).
The `AC 1` source makes the measured voltage magnitude numerically equal to
the voltage gain.

```spice
Single-Supply (+12 V) Cap-Coupled OTL Bass Cutoff Sweep
.PARAM cout=470u
VCC vcc 0 12
VIN in 0 DC 0 AC 1

* Symmetric bias network targets +6.0 V idle (Vcc / 2)
RBIAS1 vcc b_top 470
D1 b_top mid_b DBIAS
D2 mid_b b_bot DBIAS
RBIAS2 b_bot 0 470
CIN in mid_b 100u

* Complementary emitter-follower buffer
Q1 vcc b_top e1 QN_PWR
Q2 0   b_bot e2 QP_PWR
RE1 e1 amp_out 0.33
RE2 e2 amp_out 0.33

* Output coupling capacitor blocks +6.0 V DC while passing audio to 8 Ohm speaker
COUT amp_out spk {cout}
RSPK spk 0 8

.MODEL QN_PWR NPN(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
.MODEL QP_PWR PNP(IS=1e-12 BF=100 VAF=80 RB=0.5 RE=0.05)
.MODEL DBIAS  D(IS=1e-12 N=1.0 RS=0.5)

.STEP PARAM cout LIST 100u 470u 2200u
.AC DEC 25 5 20k
.MEAS AC spk_1k   FIND VM(spk) AT=1k
.MEAS AC spk_40hz FIND VM(spk) AT=40
.END
```

| `cout` | Ideal corner with 8 Ω | Gain at 40 Hz | Gain at 1 kHz | 40 Hz relative to 1 kHz |
| ---: | ---: | ---: | ---: | ---: |
| 100 µF | 199 Hz | 0.190 | 0.849 | 22% |
| 470 µF | 42.3 Hz | 0.612 | 0.861 | 71% |
| 2,200 µF | 9.04 Hz | 0.822 | 0.861 | 95% |

## Reading the circuit

![Single-supply, split-rail and bridge output paths.](../../figures/transistor-amp-otl-topologies-diagram.svg)

Trace the path from `amp_out` through `COUT` to `spk`. The bias network
sets the steady voltage on the amplifier side. The load returns the
speaker side to ground. A signal moves charge through this path.

For an ideal voltage source feeding a resistor through a series capacitor,
the corner is `1 / (2πRC)`. At 470 µF and 8 Ω that gives 42.3 Hz.
The full circuit also has transistor output resistance, input coupling
and a gain below one. Compare the two measured points **within each run**
to separate the bass loss from the amplifier's overall gain.

The [TI TPA4861 data sheet, figure 34 and equation 2](https://www.ti.com/lit/ds/symlink/tpa4861.pdf#page=13)
explains the coupling trade-off in a single-supply amplifier.

## Check your understanding

Change `RSPK` from 8 Ω to 4 Ω in the simulation. What happens to the
estimated corner with 470 µF?

<details>
<summary>Check the estimate</summary>

Halving the resistance doubles the ideal corner to about 84.7 Hz.
The changed load can also reduce the stage gain. Measure both frequencies
again before drawing a conclusion from the 40 Hz voltage alone.

</details>

A [bridge output](transistor-amp-bridge.md) uses two driven terminals to
keep the steady voltage **difference** across the load near zero.
