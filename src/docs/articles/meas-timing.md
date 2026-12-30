# Measuring Delays and Sampling Signals with .MEAS

[Measurement guide](meas.md) · [Edge qualifiers](meas.md#common-qualifiers) · [Reading results in C#](meas.md#accessing-results-in-c)

Choose the measurement by the question you need to answer.

| Question | Measurement |
| --- | --- |
| How long does a transition take? | [TRIG/TARG](#trigtarg--timing-measurements) subtracts two crossing times. |
| When does a signal reach a threshold? | [WHEN](#when--threshold-crossing-time) returns the time of a crossing. |
| What is the output when the input crosses a threshold? | [FIND/WHEN](#findwhen--value-at-a-threshold-crossing) reads a signal at that crossing. |
| What is the voltage at 5 ms? | [FIND/AT](#findat--value-at-a-specific-point) reads a signal at a chosen point. |

## TRIG/TARG — Timing Measurements

Use `TRIG` and `TARG` to measure rise time, fall time or propagation delay.
The evaluator performs three steps.

1. Find the requested `TRIG` crossing using its threshold, edge count and delay.
2. Independently search the entire waveform for the requested `TARG` crossing
   using its own qualifiers.
3. Return `target − trigger`. In a transient analysis the result can be negative
   if the selected target occurs before the trigger.

```text
.MEAS <analysis> <name> TRIG <signal> VAL=<v> [<edge>] [TD=<t>]
+                       TARG <signal> VAL=<v> [<edge>] [TD=<t>]
```

See the [rise-time example](meas.md#example-1--rise-time-of-an-rc-circuit) for
two crossings of the same signal.

### Example 2 — Propagation delay between input and output

Use 2.5 V, half the 5 V pulse height, as the threshold for both
the input (`IN`) and the output (`MID`) of the RC filter.

![A pulse at IN charges C1 (10 nF) through R1 (1 kΩ). MID is the output across C1.](../figures/meas-timing-schematic.svg)

```spice
* Propagation delay through RC filter
V1 IN 0 PULSE(0 5 0 1n 1n 100u 200u)
R1 IN MID 1k
C1 MID 0 10n
.IC V(MID)=0.0
.TRAN 1e-8 50e-6

* How long after V(IN) hits 2.5V does V(MID) hit 2.5V?
.MEAS TRAN tpd TRIG V(IN) VAL=2.5 RISE=1 TARG V(MID) VAL=2.5 RISE=1
.END
```

![The input rises almost instantly to 5 V. The charging curve at MID crosses 2.5 V about 6.94 µs after IN.](../figures/meas-timing-plot.svg)

`RISE=1` selects the first rising crossing of each signal. Read the
horizontal gap between the dots to get `tpd`, about **6.94 µs**.

### Example 3 — Fall time with FALL qualifier

Swap `RISE` for `FALL` to measure falling-edge timing:

```spice
* Fall time measurement
V1 IN 0 PULSE(10 0 10e-3 1n 1n 50e-3 100e-3)
R1 IN OUT 10k
C1 OUT 0 1u
.IC V(OUT)=10.0
.TRAN 1e-5 70e-3

* Time from V(OUT)=9V falling to V(OUT)=1V falling
.MEAS TRAN fall_time TRIG V(OUT) VAL=9.0 FALL=1 TARG V(OUT) VAL=1.0 FALL=1
.END
```

### Example 4 — Using CROSS to match any edge direction

`CROSS=n` counts crossings regardless of direction (rising or falling). Useful for measuring a half-period of a repeating signal:

```spice
* Half-period of a square wave using CROSS
V1 OUT 0 PULSE(0 5 0 1n 1n 10e-6 20e-6)
R1 OUT 0 1k
.TRAN 1e-8 60e-6

* Time between the 2nd and 3rd crossing of 2.5V (= half the period)
.MEAS TRAN t_between TRIG V(OUT) VAL=2.5 CROSS=2 TARG V(OUT) VAL=2.5 CROSS=3
.END
```

**Expected result:** approximately $10\,\mu\text{s}$, half of the
$20\,\mu\text{s}$ period.

### Example 5 — Using TD to delay the search start

`TD` sets the earliest crossing time for the clause where it appears.
This capacitor reaches 1 V at about 1.05 ms, before the 5 ms delay expires.
Choose a 5 V trigger so that a rising crossing remains in the search interval.

```spice
* Skip the first 5ms before searching for the trigger
V1 IN 0 10.0
R1 IN OUT 10k
C1 OUT 0 1u
.IC V(OUT)=0.0
.TRAN 10u 50m 10u

.MEAS TRAN delayed TRIG V(OUT) VAL=5 RISE=1 TD=5m TARG V(OUT) VAL=9 RISE=1
.END
```

The 5 V and 9 V crossings occur at about 6.93 ms and 23.03 ms. Their difference
is approximately 16.09 ms.

---

## WHEN — Threshold Crossing Time

Use `WHEN` to find the time, frequency or sweep value where the signal
crosses a threshold. You can write the threshold in either form below.

```text
* Combined syntax: signal=value in one expression
.MEAS <analysis> <name> WHEN <signal>=<value> [<edge>] [TD=<t>]

* Separate syntax: signal and VAL as separate tokens
.MEAS <analysis> <name> WHEN <signal> VAL=<value> [<edge>] [TD=<t>]
```

### Example 1 — When does V(OUT) reach 5 V?

```spice
* Simple RC charge — find time to reach 50%
V1 IN 0 10.0
R1 IN OUT 10k
C1 OUT 0 1u
.IC V(OUT)=0.0
.TRAN 10u 50m 10u

.MEAS TRAN t50 WHEN V(OUT)=5.0
.END
```

**Expected result:** approximately $6.93\,\text{ms}$
($\tau\ln 2 = 10\,\text{ms} \times 0.693$).

### Example 2 — Second rising crossing of a square wave

For periodic signals, `RISE=2` skips the first rising crossing and returns the second:

```spice
* 20µs square wave — find the start of the 2nd rising edge
V1 OUT 0 PULSE(0 5 0 1n 1n 10e-6 20e-6)
R1 OUT 0 1k
.TRAN 1e-8 60e-6

.MEAS TRAN t_rise2 WHEN V(OUT)=2.5 RISE=2
.END
```

**Expected result:** approximately $20\,\mu\text{s}$, when the second period
begins.

### Example 3 — First falling crossing

```spice
* Find the time of the first falling edge
V1 OUT 0 PULSE(0 5 0 1n 1n 10e-6 20e-6)
R1 OUT 0 1k
.TRAN 1e-8 60e-6

.MEAS TRAN t_fall1 WHEN V(OUT)=2.5 FALL=1
.END
```

**Expected result:** approximately $10\,\mu\text{s}$.

### Example 4 — Using TD to skip early crossings

`WHEN` counts crossings at or after `TD`. If the waveform begins on the
threshold, its initial departure counts as a crossing.

```spice
* Sine wave crosses 0V many times. With TD=0.8ms, skip crossings before 0.8ms
V1 OUT 0 SIN(0 1 1e3)
R1 OUT 0 1k
.TRAN 1u 5m 5u

.MEAS TRAN t_first WHEN V(OUT)=0 CROSS=1
.MEAS TRAN t_after_td WHEN V(OUT)=0 CROSS=1 TD=0.8m
.END
```

The sine starts at zero and rises, so `t_first` is 0 s. The next crossing is
at 0.5 ms. The delay excludes both events, giving `t_after_td` of about 1 ms.

### Example 5 — Finding the LAST crossing

Use `CROSS=LAST`, `RISE=LAST`, or `FALL=LAST` to find the final matching crossing in the simulation data:

```spice
* Find the last time V(OUT) crosses 0V
V1 OUT 0 SIN(0 1 1e3)
R1 OUT 0 1k
.TRAN 1u 5.25m 5u

.MEAS TRAN t_last WHEN V(OUT)=0 CROSS=LAST
.END
```

The final crossing is near 5 ms. Stopping at 5.25 ms lets the solver sample
both sides of that crossing.

### Example 6 — What happens when the signal never crosses the threshold?

If the threshold is never reached, the measurement result has `Success = false` and `Value = NaN`:

```spice
* V(OUT) is constant at 5V — it never reaches 10V
V1 OUT 0 5.0
R1 OUT 0 1k
.TRAN 1e-7 10e-6

.MEAS TRAN impossible WHEN V(OUT)=10.0
.END
```

The simulation completes, but `impossible` reports `Success = false` and `Value = NaN`. Test the measurement’s own `Success` flag before using its value in another calculation. A successful compilation alone cannot tell you whether the crossing occurred.

For a positive control, replace `V1 OUT 0 5.0` with `V1 OUT 0 PWL(0 0 10u 20)`. The ramp crosses 10 V halfway through the run, at 5 µs.

---

## FIND/WHEN — Value at a Threshold Crossing

Use `FIND` to sample **signal A** when **signal B** crosses a threshold.
The evaluator linearly interpolates the crossing position and the value of
signal A at that position.

```text
.MEAS <analysis> <name> FIND <signal_A> WHEN <signal_B>=<value> [<edge>] [TD=<t>]
```

### Example 1 — Output voltage when input crosses 2.5 V

A pulse drives an RC filter. We want to know V(OUT) at the moment V(IN) crosses 2.5 V:

```spice
* What is V(OUT) when V(IN) first crosses 2.5V?
V1 IN 0 PULSE(0 5 0 1e-6 1e-6 10e-6 20e-6)
R1 IN OUT 1k
C1 OUT 0 10n
.IC V(OUT)=0.0
.TRAN 1e-8 30e-6

.MEAS TRAN vout_at_cross FIND V(OUT) WHEN V(IN)=2.5
.END
```

**Expected result:** A value between 0 V and 5 V (V(OUT) lags V(IN) due to the RC filter).

### Example 2 — Find current through a resistor when voltage reaches a threshold

```spice
* What is I(R1) when V(OUT) reaches 5V?
V1 IN 0 10.0
R1 IN OUT 10k
C1 OUT 0 1u
.IC V(OUT)=0.0
.TRAN 10u 50m 10u

.MEAS TRAN i_at_5v FIND I(R1) WHEN V(OUT)=5.0
.END
```

At the threshold the resistor carries $(10-5)/10\,000 = 0.5$ mA.

### Example 3 — Using RISE=2 to pick a specific crossing

```spice
* Find V(OUT) at the 2nd rising crossing of V(IN)
V1 IN 0 PULSE(0 5 0 1n 1n 10e-6 20e-6)
R1 IN OUT 1k
C1 OUT 0 10n
.IC V(OUT)=0.0
.TRAN 1e-8 60e-6

.MEAS TRAN v_at_rise2 FIND V(OUT) WHEN V(IN)=2.5 RISE=2
.END
```

---

## FIND/AT — Value at a Specific Point

Use `FIND ... AT` to sample a signal at a chosen time, frequency or sweep value.
The evaluator interpolates linearly between samples. If `AT` falls outside the
sampled range, it returns the nearest endpoint value.

**Syntax:**
```
.MEAS <analysis> <name> FIND <signal> AT=<value>
```

### Example 1 — Voltage at a specific time

```spice
* RC charge — what is V(OUT) at t=5ms?
V1 IN 0 10.0
R1 IN OUT 10k
C1 OUT 0 1u
.IC V(OUT)=0.0
.TRAN 10u 50m 10u

.MEAS TRAN v_at_5ms FIND V(OUT) AT=5m
.END
```

**Expected result:** approximately $3.935\,\text{V}$
($10\left(1 - e^{-5/10}\right) \approx 3.935$).

### Example 2 — Constant voltage check

```spice
* Constant 5V — FIND AT any time returns 5V
V1 OUT 0 5.0
R1 OUT 0 1k
.TRAN 1e-4 10e-3

.MEAS TRAN v_check FIND V(OUT) AT=5m
.END
```

**Expected result:** 5.0 V.

For averages, extrema and formulas, continue to [statistics and calculations](meas-statistics.md).
