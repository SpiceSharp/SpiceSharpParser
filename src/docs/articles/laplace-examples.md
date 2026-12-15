# Modeling Filters, Amplifiers and Sensors with LAPLACE

[Source syntax](laplace.md) · [Choosing a source](laplace.md#choose-a-source) · [Troubleshooting](laplace.md#common-mistakes)

Start with [a unity-gain filter](#unity-low-pass-e-source) for an operating-point check.
To see how a frequency sweep reveals the cutoff, try the [1 kHz low-pass](#parameterized-low-pass-ac-response)
and compare it with the [high-pass response](#high-pass-ac-response).

## Practical Modeling Examples

Use `LAPLACE` when the real circuit block is mostly linear and you know the intended gain, bandwidth, pole, zero, or damping. It is useful for fast system-level models before replacing a block with detailed components.

| Real-life block | Useful transfer |
|-----------------|-----------------|
| ADC input anti-alias or signal-conditioning pole | $\frac{\text{gain}\cdot\omega_c}{s+\omega_c}$ |
| Closed-loop amplifier with finite bandwidth | $\frac{a_{\text{cl}}\omega_p}{s+\omega_p}$ |
| Current-output sensor or transconductance stage | $\frac{g_m\omega_c}{s+\omega_c}$ on a `G` source |
| Damped mechanical, LC, or control plant response | $\frac{\omega_n^2}{s^2 + 2\zeta\omega_n s + \omega_n^2}$ |
| Lead/lag compensation block | $\frac{1+s/\omega_z}{1+s/\omega_p}$ |

These examples stay within the SpiceSharpParser subset: `E` and `G` sources, voltage input probes, finite DC gain, and proper rational polynomials in `s`.

### ADC Anti-Alias Or Signal-Conditioning Pole

A front-end filter before an ADC is often modeled as a low-pass block. This example gives a gain of 2 and a 10 kHz pole:

```spice
* Signal-conditioning gain with one anti-alias pole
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

With a 1 V AC input, `VM(OUT)` gives the magnitude of the gain. It falls
from about 2 at low frequency to $2/\sqrt{2}$ at 10 kHz. At that frequency,
`VP(OUT)` reports the phase in radians, about $-\pi/4$. Using `V(OUT)`
would give the real part, which is 1 at the pole.

![The simulated output rolls off from 2 V, crossing 1.414 V at the 10 kHz cutoff.](../figures/laplace-examples-plot.svg)

Try doubling `fc`. The bend moves to the right, while the low-frequency
gain stays at 2. Compare the [sensor example](laplace-basics.md#running-example-sensor-to-adc)
for a walkthrough of the same filter.

### Finite-Bandwidth Amplifier Approximation

An op-amp circuit with closed-loop gain `acl` cannot keep that gain forever. A simple one-pole approximation places the closed-loop pole at:

$$
f_p = \frac{\text{gain bandwidth}}{a_{\text{cl}}}
$$

```spice
* Closed-loop gain of 20 with a 10 MHz gain-bandwidth approximation
.PARAM acl=20
.PARAM gbw=10MEG
.PARAM fp={gbw/acl}
.PARAM wp={2*PI*fp}
VIN IN 0 AC 1
EAMP OUT 0 LAPLACE {V(IN)} = {acl*wp/(s+wp)}
RLOAD OUT 0 10k
.AC DEC 40 100 100MEG
.SAVE VM(OUT) VP(OUT)
.END
```

This is not a full op-amp macro-model. It is a compact way to include the dominant bandwidth limit in a larger signal-chain model.

### Current-Output Sensor Front End

A `G` LAPLACE source maps an input voltage to an output current. That makes it useful for transconductance stages or simplified current-output sensor blocks. In this example, `1 V` at `SENSE` represents one unit of measured signal:

```spice
* Low-pass transconductance block into a load resistor
.PARAM gm=100u
.PARAM fc=20k
.PARAM wc={2*PI*fc}
VSENSE SENSE 0 AC 1
GSENSOR OUT 0 LAPLACE {V(SENSE)} = {gm*wc/(s+wc)}
RLOAD OUT 0 10k
.AC DEC 40 100 1MEG
.SAVE V(OUT) VM(OUT)
.END
```

At low frequency, the current is approximately $g_mV(SENSE)$. With a grounded
load from `OUT` to `0`, the output voltage is negative because the `G` source
current direction is from `OUT` to `0`.

### Damped Second-Order Block

Use a second-order block for a simplified LC network, mechanical resonance, or control plant:

```spice
* Damped second-order response at 5 kHz
.PARAM fn=5k
.PARAM wn={2*PI*fn}
.PARAM zeta=0.7
VIN IN 0 AC 1
ERES OUT 0 LAPLACE {V(IN)} = {wn*wn/(s*s + 2*zeta*wn*s + wn*wn)}
RLOAD OUT 0 10k
.AC DEC 50 10 1MEG
.SAVE VM(OUT) VP(OUT)
.END
```

Lower $\zeta$ gives more peaking near `fn`; higher $\zeta$ gives a flatter,
more damped response.

### Lead/Lag Control Block

Many control examples use pure integrators such as $1/s$, but SpiceSharpParser
rejects those because their DC gain is singular. A finite lead/lag block is
supported:

```spice
* Lead block: zero at 1 kHz, pole at 10 kHz
.PARAM fz=1k
.PARAM fp=10k
.PARAM wz={2*PI*fz}
.PARAM wp={2*PI*fp}
VIN ERR 0 AC 1
ELEAD CTRL 0 LAPLACE {V(ERR)} = {(1+s/wz)/(1+s/wp)}
RLOAD CTRL 0 10k
.AC DEC 40 10 1MEG
.SAVE VM(CTRL) VP(CTRL)
.END
```

With $f_z < f_p$, this block adds phase lead and increases gain between the
zero and pole. Swap the pole and zero placement for lag-style behavior.

## Worked Examples

### Unity Low-Pass E Source

```spice
* Unity DC gain, one-pole low-pass
.PARAM tau=1u
VIN IN 0 1
ELOW OUT 0 LAPLACE {V(IN)} = {1/(1+s*tau)}
RLOAD OUT 0 1k
.OP
.SAVE V(OUT)
.END
```

At `.OP`, $s = 0$, so:

$$
\begin{aligned}
H(0) &= \frac{1}{1 + 0\cdot\tau} = 1 \\
V(OUT) &= 1\cdot V(IN) = 1\,\text{V}
\end{aligned}
$$

### Parameterized Low-Pass AC Response

```spice
* Cutoff at 1 kHz
.PARAM fc=1k
.PARAM wc={2*PI*fc}
VIN IN 0 AC 1
ELOW OUT 0 LAPLACE {V(IN)} = {wc/(s+wc)}
RLOAD OUT 0 1k
.AC DEC 20 10 100k
.MEAS AC vm_fc FIND VM(OUT) AT=1k
.MEAS AC vp_fc FIND VP(OUT) AT=1k
.END
```

At $f = f_c$, expect:

$$
\begin{aligned}
VM(OUT) &\approx 0.707 \\
VP(OUT) &\approx -\frac{\pi}{4} \approx -0.785
\end{aligned}
$$

### High-Pass AC Response

```spice
* High-pass filter with a 1 kHz cutoff
.PARAM fc=1k
.PARAM wc={2*PI*fc}
VIN IN 0 AC 1
EHIGH OUT 0 LAPLACE {V(IN)} = {s/(s+wc)}
RLOAD OUT 0 1k
.AC DEC 20 10 100k
.MEAS AC vm_fc FIND VM(OUT) AT=1k
.MEAS AC vp_fc FIND VP(OUT) AT=1k
.END
```

At $f = f_c$, expect:

$$
\begin{aligned}
VM(OUT) &\approx 0.707 \\
VP(OUT) &\approx \frac{\pi}{4} \approx 0.785
\end{aligned}
$$

### Inverting Low-Pass

```spice
* Inverting low-pass filter with a DC gain of -10
.PARAM gain=10
.PARAM fc=1k
.PARAM wc={2*PI*fc}
VIN IN 0 AC 1
EINV OUT 0 LAPLACE {V(IN)} = {-gain*wc/(s+wc)}
RLOAD OUT 0 1k
.AC DEC 20 10 100k
.SAVE V(OUT) VM(OUT) VP(OUT)
.END
```

At DC:

$$
H(0) = -\text{gain}
$$

The negative sign adds 180 degrees of phase inversion to the low-pass response.

### G Source Through A Load

```spice
* 1 mS low-pass transconductance into a 1 k load
.PARAM gm=1m
.PARAM tau=1u
VIN IN 0 1
GLOW OUT 0 LAPLACE {V(IN)} = {gm/(1+s*tau)}
RLOAD OUT 0 1k
.OP
.SAVE V(OUT)
.END
```

At `.OP`:

$$
\begin{aligned}
I_{\text{out}} &= g_mV(IN) = 1\,\text{mS}\cdot 1\,\text{V}
               = 1\,\text{mA} \\
V(OUT) &= -I_{\text{out}}R_{\text{LOAD}}
       = -1\,\text{mA}\cdot 1\,\text{k}\Omega
       = -1\,\text{V}
\end{aligned}
$$

The negative voltage comes from the current direction of the `G` source and the grounded load.

### Differential Input

```spice
* Low-pass filter driven by the difference between two inputs
VINP INP 0 2
VINN INN 0 0.5
EDIFF OUT 0 LAPLACE {V(INP,INN)} = {1/(1+s*1u)}
RLOAD OUT 0 1k
.OP
.SAVE V(OUT)
.END
```

At `.OP`:

$$
\begin{aligned}
V(INP,INN) &= V(INP) - V(INN) = 1.5\,\text{V} \\
H(0) &= 1 \\
V(OUT) &= 1.5\,\text{V}
\end{aligned}
$$

See [magnitude and phase](laplace.md#magnitude-and-phase) for the calculation and [the polynomial rules](laplace.md#transfer-polynomials) when adapting a model.
