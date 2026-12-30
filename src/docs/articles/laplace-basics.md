# Laplace Transform Basics for Circuit Simulation

Suppose a sensor produces a small, slowly changing voltage mixed with
high-frequency noise. You want to double the useful signal and reduce
the noise before an analog-to-digital converter (ADC) samples it.
What should you expect to measure?

## Running Example: Sensor To ADC

```text
sensor ───► amplifier and low-pass filter ───► ADC input
 IN                  gain of 2                    OUT
```

A **transfer function** describes how the middle block changes a signal.
Here is what this particular block does to a 1 V sine wave.

| Input frequency | Output magnitude | What the ADC sees |
| --- | ---: | --- |
| 10 Hz | About 2 V | The slowly changing signal is almost doubled. |
| 10 kHz | About 1.414 V | The output is about 71% of its low-frequency level. |
| 100 kHz | About 0.199 V | Only about one tenth of the low-frequency output remains. |

![The filter delivers nearly 2 V at low frequencies. The curve passes through 1.414 V at 10 kHz and approaches zero at high frequencies.](../figures/laplace-examples-plot.svg)

The **gain** is output magnitude divided by input magnitude. A gain of
2 means a 100 mV signal becomes 200 mV. We chose **10 kHz** as the
cutoff, where the gain falls to about 71% of its low-frequency value.

### Try it in SPICE

Use this netlist with the [AC sweep program](intro.md#quick-example).
Replace the text between the triple quotes, keeping the indentation.
The program already reads `VM(OUT)`.

```spice
* Gain of 2 with one low-pass pole at 10 kHz
.PARAM gain=2
.PARAM fc=10k
.PARAM wc={2*PI*fc}
VIN IN 0 AC 1
EAAF OUT 0 LAPLACE {V(IN)} = {gain*wc/(s+wc)}
RLOAD OUT 0 10k
.AC DEC 40 10 1MEG
.SAVE VM(OUT) VP(OUT)
.END
```

- `VIN IN 0 AC 1` supplies 1 V, so the output magnitude in volts has
  the same numerical value as the gain.
- `EAAF` reads `V(IN)` and drives `OUT`. The expression after `=`
  sets the gain at every frequency. `RLOAD` represents a 10 kΩ load.
- `VM(OUT)` gives magnitude. `VP(OUT)` gives phase in radians. To
  print phase with the same program, select the `VP(OUT)` export and
  change the printed unit to radians. At 10 kHz the output lags by
  45° (about −0.785 radians). The real part, `V(OUT)`, is 1 V there.

### Connect the numbers to the formula

The name $H(s)$ stands for the transfer function. For zero initial
conditions, output equals input multiplied by $H(s)$. This filter uses

$$
H(s) = \frac{\text{gain}\cdot\omega_c}{s+\omega_c},
\qquad \omega_c = 2\pi f_c
$$

`gain` is 2. `fc` is the cutoff in hertz. `wc` is the same cutoff in
radians per second, which is why the netlist multiplies by $2\pi$.
The simulator supplies [the value of `s`](#what-s-means).

Try setting `gain=1`. All three output magnitudes halve, while the
cutoff stays at 10 kHz. Changing `fc` instead moves the cutoff.
For the exact netlist forms, see [LAPLACE transfer sources](laplace.md).

## What You Can Use This For

Laplace-domain transfer functions are useful when you know the behavior you want, but do not need a detailed component-level model yet.

| Application | What the transfer function captures |
|-------------|-------------------------------------|
| ADC anti-alias or input filtering | Pass the signal band, reduce high-frequency noise. |
| Sensor front-end bandwidth | Model a sensor or conditioning circuit that cannot respond instantly. |
| Amplifier bandwidth | Keep the desired gain at low frequency, then roll off at high frequency. |
| AC coupling | Block DC while passing changing signals. |
| Control-loop blocks | Model plant, compensator, lead, lag, or finite bandwidth terms. |
| LC or mechanical resonance | Model peaking, ringing, and damping. |
| Phase shaping | Add phase lead or lag without building the full circuit yet. |

Use this style for linear, small-signal behavior. If the important behavior is clipping, saturation, slew rate, switching, startup sequencing, or device physics, use a more detailed circuit or behavioral model instead.

## Time Domain And Frequency Domain

A voltage trace and a frequency sweep show the same filter from two
angles. Choose the one that matches your question.

| If you want to know… | Run | Read |
| --- | --- | --- |
| How quickly can I sample after the sensor changes? | [`.TRAN`](tran.md) with a step input | The time for `V(OUT)` to settle near its final value. |
| How much noise at 100 kHz reaches the ADC? | [`.AC`](ac.md) with a unit input | The magnitude `VM(OUT)` at 100 kHz. |
| How far does the output lag the input? | `.AC` with zero input phase | The phase `VP(OUT)` at the frequency of interest. |

A low-pass filter reduces rapid changes, so it also rounds off a sharp
step. For the 10 kHz example the time constant is about 16 µs. A step
from 0 V to 1 V brings the output to about 1.26 V after one time
constant, on its way to 2 V.

Some second-order filters overshoot and ring after a step. In a
frequency sweep the same filter may have a peak near its natural frequency.

## Three SPICE Views

The same `H(s)` is interpreted differently by different analyses.

| SPICE view | What it asks | How to think about `s` |
|------------|--------------|-------------------------|
| `.OP` | What is the DC operating point? | Set $s = 0$. |
| `.AC` | What is gain and phase versus frequency? | Set $s = j\omega$. |
| `.TRAN` | What waveform happens over time? | The simulator uses the equivalent dynamic behavior. |

For the sensor-to-ADC low-pass:

$$
H(s) = \frac{\text{gain}\cdot\omega_c}{s+\omega_c}
$$

In `.OP`, set $s = 0$:

$$
H(0) =
\frac{\text{gain}\cdot\omega_c}{\omega_c}
= \text{gain}
$$

So the DC sensor value is multiplied by `gain`.

In `.AC`, the simulator evaluates:

$$
H(j\omega)
$$

At low frequency, $\omega$ is small and the gain is close to `gain`. At high
frequency, $\omega$ is large and the gain gets smaller.

In `.TRAN`, a sudden input step does not appear instantly at the output. The output moves toward the final value with a rounded response.

## What `s` Means

The simulator supplies `s` when evaluating a transfer function. Leave
`s` in the formula and use `.PARAM` for quantities you choose, such
as the gain or cutoff frequency.

- For the operating point, substitute $s=0$.
- For an AC sweep, substitute $s=j2\pi f$ at each frequency $f$ in
  hertz. The imaginary unit $j$ satisfies $j^2=-1$.

At the cutoff, $s=j\omega_c$. The example simplifies to

$$
H(j\omega_c)=\frac{2\omega_c}{j\omega_c+\omega_c}
=\frac{2}{1+j}=1-j
$$

The real part is 1 and the imaginary part is −1. Together they give a
magnitude of $\sqrt{1^2+(-1)^2}=\sqrt{2}$ and a phase of −45°.
That explains why `V(OUT)` and `VM(OUT)` give different answers.

## Units Sanity Check

Units make Laplace formulas feel less arbitrary.

| Symbol | Unit | Meaning |
|--------|------|---------|
| $f$ | Hz | Cycles per second. |
| $\omega$, $\omega_c$, $\omega_p$, $\omega_z$, $\omega_n$ | rad/s | Angular frequency. |
| $\tau$ | seconds | Time constant. |
| $s$ | 1/seconds | Laplace variable. |
| `gain` | usually unitless | Voltage gain for an `E` source. |
| $g_m$ | siemens | Transconductance for a `G` source. |

The terms added together in a transfer function must have compatible units.

In this low-pass:

$$
H(s) = \frac{1}{1+s\tau}
$$

$s$ has units of 1/seconds, and $\tau$ has units of seconds, so $s\tau$ is
unitless. That is why it can be added to 1.

In this equivalent low-pass:

$$
H(s) = \frac{\omega_c}{s+\omega_c}
$$

$s$ and $\omega_c$ both have units of 1/seconds, so they can be added. The
ratio is unitless.

To move between hertz and angular frequency:

$$
\begin{aligned}
\omega &= 2\pi f \\
f &= \frac{\omega}{2\pi}
\end{aligned}
$$

## Gain And Phase

Gain says how much bigger or smaller the output is than the input.

$$
\text{gain} = \frac{\text{output}}{\text{input}}
$$

Examples:

| Gain | Meaning |
|------|---------|
| `1` | Same amplitude |
| `10` | Ten times larger |
| `0.5` | Half amplitude |
| `-10` | Ten times larger and inverted |

Phase says how much the output sine wave is shifted relative to the input sine wave.

| Phase | Meaning |
|-------|---------|
| `0 deg` | Output lines up with input |
| `-45 deg` | Output lags input |
| `+45 deg` | Output leads input |
| `180 deg` | Output is inverted |

For many first-order filters, the phase shift is most noticeable around the cutoff frequency.

In the sensor-to-ADC example, phase lag means the ADC input sine wave reaches its peak later than the sensor sine wave. This can matter a lot in feedback systems and sampled control loops.

## Bode Plot Intuition

A Bode plot is just a frequency-domain plot:

- Magnitude tells you gain versus frequency.
- Phase tells you shift versus frequency.

You can understand the common shapes without drawing the plot.

| Shape | What it means |
|-------|---------------|
| Flat magnitude | The block behaves almost like a simple gain. |
| Magnitude rolls down | High frequencies are being reduced. |
| Magnitude rises | Low frequencies are blocked or a zero is adding gain. |
| Phase moves negative | The output lags the input. |
| Phase moves positive | The output leads the input. |
| Magnitude has a bump | The system may overshoot or ring in time. |

For a low-pass filter, the magnitude is flat at low frequency and slopes down after the cutoff. The phase starts changing before the cutoff, is most active near the cutoff, and then approaches its high-frequency limit.

For a resonant system, the magnitude may show a bump. In time-domain language, that bump is the same energy storage behavior that can create overshoot and ringing.

## Time Constants And Cutoff Frequency

A first-order RC low-pass has this transfer function:

$$
H(s) = \frac{1}{1+s\tau}
$$

`tau` is the time constant:

$$
\tau = RC
$$

The cutoff frequency is:

$$
f_c = \frac{1}{2\pi\tau}
$$

At the cutoff frequency:

- The gain is about `0.707` of the low-frequency gain.
- The magnitude is down by about `3 dB`.
- The phase is about `-45 deg`.

The time-domain meaning of `tau` is also useful: after one time constant, a first-order step response has moved about 63 percent of the way toward its final value.

Smaller `tau` means faster response and higher cutoff frequency. Larger `tau` means slower response and lower cutoff frequency.

## Poles And Zeros

Poles and zeros are places where a transfer function changes behavior.

A pole usually makes gain start falling and phase start lagging:

$$
H(s) = \frac{\omega_c}{s+\omega_c}
$$

That is a one-pole low-pass filter. Below `fc`, it passes signals. Above `fc`, it rolls off.

A zero usually makes gain start rising and phase start leading:

$$
H(s) = \frac{s}{s+\omega_c}
$$

That is a one-pole high-pass filter. It blocks DC and low frequencies, then passes high frequencies.

In real circuits:

| Circuit behavior | Typical cause |
|------------------|---------------|
| Low-pass pole | Capacitance, bandwidth limit, averaging |
| High-pass zero at origin | AC coupling, DC blocking |
| Extra pole | Op-amp bandwidth, sensor bandwidth, compensation capacitor |
| Second-order poles | RLC network, mechanical resonance, control-loop plant |

## Reading `H(s)` Without Doing Full Math

Use this quick checklist:

1. Set $s = 0$ to find the DC gain.
2. Look for terms like $s+\omega_c$ or $1+s\tau$; these are poles.
3. Look for `s` in the numerator; that often means DC is blocked or phase lead is added.
4. Look for a frequency such as $\omega_c$, $\omega_p$, $\omega_z$, or $\omega_n$; that is where behavior changes.
5. Compare the numerator degree with the denominator degree; in SpiceSharpParser, the numerator degree must not be greater.
6. Convert angular frequency to hertz with $f_c = \omega_c/(2\pi)$.

Examples:

| Transfer | What it does |
|----------|--------------|
| $\frac{1}{1+s\tau}$ | Unity-gain low-pass |
| $\frac{\omega_c}{s+\omega_c}$ | Same low-pass, written with angular cutoff |
| $\frac{s}{s+\omega_c}$ | High-pass that blocks DC |
| $\frac{10\omega_c}{s+\omega_c}$ | Gain of 10 with one-pole bandwidth |
| $\frac{1+s/\omega_z}{1+s/\omega_p}$ | Lead or lag block, depending on pole/zero placement |

## Choose Your Transfer Function

Start with the behavior you need, then choose a simple transfer function.

| Goal | Try this transfer | Time-domain intuition | Frequency-domain intuition |
|------|-------------------|-----------------------|----------------------------|
| Smooth noise or limit bandwidth | $\frac{\omega_c}{s+\omega_c}$ | Edges become rounded. | Flat, then rolls off. |
| Add gain and bandwidth limit | $\frac{\text{gain}\cdot\omega_p}{s+\omega_p}$ | Finite-speed output. | Flat gain, then rolloff. |
| Block DC | $\frac{s}{s+\omega_c}$ | A step causes a temporary response that returns toward zero. | Low frequencies are reduced, high frequencies pass. |
| Model peaking or ringing | $\frac{\omega_n^2}{s^2 + 2\zeta\omega_n s + \omega_n^2}$ | May overshoot or ring before settling. | May show a bump near `fn`. |
| Shape phase in a loop | $\frac{1+s/\omega_z}{1+s/\omega_p}$ | Can improve or slow loop response. | Adds lead or lag between zero and pole. |

For the running sensor-to-ADC example, the first or second row is usually the starting point.

## What Changes As Frequency Increases?

This table is a quick way to read common blocks.

| Block | Low frequency | Near cutoff or natural frequency | High frequency |
|-------|---------------|----------------------------------|----------------|
| Low-pass | Passes signal with normal gain. | Gain drops and phase lags. | Signal is reduced. |
| High-pass | DC and slow changes are reduced. | Gain rises and phase changes. | Signal passes. |
| Finite-bandwidth amplifier | Acts like a normal gain block. | Gain starts falling. | Amplifier cannot keep up. |
| Damped resonance | Often near normal gain. | May peak and shift phase quickly. | Usually rolls off. |
| Lead block | Starts at lower gain. | Adds positive phase over a band. | Ends at higher gain. |
| Lag block | Starts at higher gain. | Adds negative phase over a band. | Ends at lower gain. |

When you see a strong frequency-domain change, expect a related time-domain effect. Rolloff means smoothing and slower edges. Peaking means possible overshoot. Heavy phase shift means delay-like behavior for sine waves.

## Common Physical Blocks

### RC Low-Pass

A resistor feeding a capacitor to ground is a low-pass filter:

$$
H(s) = \frac{1}{1+sRC}
$$

Use it for simple bandwidth limits, anti-alias filters, smoothing, and sensor front ends.

In the time domain, it slows edges and smooths noise. In the frequency domain, it passes low frequencies and reduces high frequencies.

### AC Coupling High-Pass

A series capacitor with a resistor to ground blocks DC:

$$
H(s) = \frac{s}{s+\omega_c}
$$

Use it when you want changes or AC content, but not the DC level.

In the time domain, a step appears as a temporary pulse-like response. In the frequency domain, low frequencies are reduced and high frequencies pass.

### Finite Op-Amp Bandwidth

An ideal gain block has the same gain forever, but a real amplifier loses gain at high frequency. A simple closed-loop approximation is:

$$
H(s) = \frac{\text{gain}\cdot\omega_p}{s+\omega_p}
$$

where:

$$
\begin{aligned}
f_p &= \frac{\text{gain bandwidth}}{\text{gain}} \\
\omega_p &= 2\pi f_p
\end{aligned}
$$

This is not a full op-amp macro-model. It is a compact way to include a dominant bandwidth limit.

### Damped Resonance

Some systems have a natural frequency and damping:

$$
H(s) =
\frac{\omega_n^2}{s^2 + 2\zeta\omega_n s + \omega_n^2}
$$

where:

| Term | Meaning |
|------|---------|
| $\omega_n$ | Natural angular frequency |
| $\zeta$ | Damping ratio |

Smaller $\zeta$ gives more peaking and ringing. Larger $\zeta$ gives a
flatter, more damped response.

## Common Misconceptions

| Misconception | Better way to think about it |
|---------------|------------------------------|
| `s` is a normal variable I can set with `.PARAM`. | `s` is reserved for Laplace behavior inside the transfer expression. |
| `AC 1` on a source means the input is always 1 V in every simulation. | `AC 1` sets that source's small-signal AC magnitude; it is mainly a convenient way to read gain directly during `.AC` analysis. |
| A Laplace source is a perfect replacement for a real op-amp. | It is a linear approximation of selected behavior, such as gain and bandwidth. |
| A good `.AC` plot guarantees every transient behavior is good. | Nonlinear effects, clipping, slew rate, and startup behavior may still matter. |
| Higher cutoff is always better. | Higher cutoff is faster, but it also lets more high-frequency noise through. |
| More poles and zeros always make a better model. | Use the simplest model that answers the design question. |

## Good Uses Of LAPLACE Sources

`LAPLACE` sources are best for linear, small-signal behavior:

- Filters with known poles and zeros.
- Sensor or amplifier bandwidth limits.
- Approximate transimpedance or transconductance stages.
- Control-system blocks.
- Comparing an ideal transfer function with a detailed circuit.

They are not a good fit for behavior that is strongly nonlinear:

- Clipping or saturation.
- Slew-rate limiting.
- Startup sequencing.
- Switching ripple.
- Digital logic.
- Temperature-dependent device physics.

For those, use detailed circuit models, behavioral expressions, or device models that directly represent the nonlinear behavior.

## Small Exercises

These are quick checks for reading transfer functions.

| Question | Answer |
|----------|--------|
| What is the DC gain of $\frac{10\omega_c}{s+\omega_c}$? | Set $s = 0$, so the gain is 10. |
| Does $\frac{s}{s+\omega_c}$ pass DC? | No. At $s = 0$, the numerator is 0. |
| If $f_c$ increases in $\frac{\omega_c}{s+\omega_c}$, does the block get faster or slower? | Faster. Higher cutoff means shorter time constant. |
| What does `AC 1` on an input source help with in `.AC` analysis? | It sets the input magnitude to 1, so the output magnitude is directly the transfer gain from that source. |
| What does lower $\zeta$ usually mean in a second-order block? | More peaking and more ringing. |
| Why avoid a pure integrator such as $\frac{1}{s}$ here? | Its DC gain is singular, so it is outside the supported finite-DC-gain subset. |

## Intuition Checklist

When you see a transfer function, ask:

1. What is the DC gain when $s = 0$?
2. Does it pass or block low frequencies?
3. Where does the gain start changing?
4. Does the output lead or lag the input?
5. Would a step be smooth, fast, slow, or ringing?
6. Is this linear approximation enough, or do nonlinear details matter?

For the sensor-to-ADC example, this checklist says: the DC gain is `gain`,
low-frequency sensor signals pass, high-frequency noise is reduced above $f_c$,
phase lag appears near the cutoff, and time-domain edges become smoother.

## SpiceSharpParser Subset

To check an expression before using it, compare the highest power of
`s` above and below the fraction bar. The top power must be at most
the bottom power. The denominator must also be nonzero at `s=0`.
See the [polynomial examples](laplace.md#transfer-polynomials).

The parser supports these forms.

- `E`, `G`, `F`, and `H` LAPLACE sources.
- Voltage input expressions for `E` / `G`: `V(node)` and `V(node1,node2)`.
- Current input expressions for `F` / `H`: `I(source)`.
- Proper rational polynomials in `s`.
- Finite DC gain.
- Constant `M=`, `TD=`, and `DELAY=` options on supported source-level forms.
- Function-style `LAPLACE(input, transfer, ...)` in behavioral expressions, including inline `M=`, `TD=`, and `DELAY=` options.
- Arbitrary function-style input expressions, lowered through internal helpers when they are not direct probes.

Inside the transfer expression, avoid functions such as `exp()` and
`sqrt()` and a pure integrator such as `1/s`. Use `TD=` or `DELAY=`
for a constant delay. Nested `LAPLACE(...)` calls and explicit
internal-state options are unsupported.

<a id="mna-view"></a>

## How a transfer function connects to circuit nodes

For readers working on the solver, **modified nodal analysis** (MNA)
is the set of equations SpiceSharp solves for voltages and currents.
A voltage-output source adds an equation that fixes its voltage.
A current-output source contributes to the current balance at its
terminals. See the [four source types](laplace.md#mna-view) and the
[solver walkthrough](solver/mna.md#modified-nodal-analysis)
for the details.

---

**[Advanced path · 2 of 5](../learning-paths.md#advanced)** · [← Behavioral sources](behavioral-source.md) · [LAPLACE filters →](laplace.md)
