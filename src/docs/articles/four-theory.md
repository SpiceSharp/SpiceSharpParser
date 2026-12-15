# How Fourier Analysis Works (The Concept)

The [two-tone circuit](four.md#circuit-examples) has a 1 V fundamental and a 0.1 V
second harmonic. Why does that give 10% total harmonic distortion (THD)?
Start with [the worked calculations](#worked-math-examples), or trace how
[the calculator](#algorithm-used-by-four) turns simulation samples into harmonic amplitudes.

## Fundamental Frequency

The *fundamental frequency* $f_0$ is the base repeat rate of the waveform. If the
waveform repeats every period $T$:

$$
f_0 = \frac{1}{T}
$$

$$
T = \frac{1}{f_0}
$$

Harmonic frequencies are integer multiples of $f_0$:

$$
\begin{aligned}
\text{harmonic 1} &= 1 \cdot f_0 \quad \text{(the fundamental itself)} \\
\text{harmonic 2} &= 2 \cdot f_0 \\
\text{harmonic 3} &= 3 \cdot f_0 \\
&\ldots
\end{aligned}
$$

For a 1 kHz analysis:

| Harmonic | Frequency |
|----------|-----------|
| 1 | `1 kHz` |
| 2 | `2 kHz` |
| 3 | `3 kHz` |
| 9 | `9 kHz` |

Common choices:

| Waveform | Period | Correct $f_0$ | Notes |
|----------|--------|--------------|-------|
| 1 kHz sine wave | `1 ms` | `1k` | Harmonic 1 is the sine itself. |
| 10 kHz square wave | `100 us` | `10k` | Odd harmonics at `30k`, `50k`, … |
| 20 kHz pulse train | `50 us` | `20k` | Use the repetition rate, not the edge rate. |
| 60 Hz mains | `16.6667 ms` | `60` | Harmonics at `120 Hz`, `180 Hz`, … |

Choosing the wrong $f_0$ is the easiest way to get misleading results. If the
real signal is 1 kHz but you analyze at 900 Hz, the analyzer probes 900 Hz,
1.8 kHz, 2.7 kHz … the energy no longer lands cleanly on harmonic 1 and spreads
across bins. This is **spectral leakage**.

## Harmonics And THD

| Term | Meaning |
|------|---------|
| DC | Average value of the waveform over the analyzed window. |
| fundamental | Harmonic 1, at $f_0$. |
| second harmonic | Harmonic 2, at $2 \cdot f_0$. |
| THD | Square root of the sum of squared amplitudes of higher harmonics, divided by the fundamental amplitude. |

The distorted sine
$\sin(2\pi f_0 t) + 0.1 \cdot \sin(2\pi \cdot 2 f_0 \cdot t)$ has a
fundamental of `1` and a second harmonic of `0.1`, giving a THD of about `10%`.
DC is excluded from THD.

## Math Background

Using harmonics up to order $H$ gives this approximation over one period $T = 1 / f_0$.

$$
x(t) \approx \text{dc} + \sum_{k=1}^{H}
\left[a_k \cos(2\pi k f_0 t) + b_k \sin(2\pi k f_0 t)\right]
$$

| Symbol | Meaning |
|--------|---------|
| $x(t)$ | Signal being analyzed, e.g. `V(OUT)`. |
| $\text{dc}$ | Average value of $x(t)$ over one period. |
| $k$ | Harmonic number. |
| $H$ | Highest harmonic considered. |
| $a_k$, $b_k$ | Cosine / sine coefficients for harmonic $k$. |
| $f_0$ | Fundamental frequency. |

### Correlation In Plain Language

Sine/cosine correlation asks, *"how much does this waveform look like a sine or
cosine at this exact frequency?"* For each harmonic `k` the waveform is compared
to $\cos(2\pi k f_0 t)$ and $\sin(2\pi k f_0 t)$. If the waveform rises and
falls in the same pattern as the reference, the sum is large; if it has unrelated
shape, the positive and negative parts cancel and the sum is small. That is why
a pure 1 kHz sine correlates strongly at 1 kHz and weakly at 2 kHz.

### Discrete Formulas

For `M` uniformly spaced samples `x[0]…x[M-1]` covering one period starting at
time zero, the coefficients are as follows. The sample at the end of the
period would repeat the first sample, so it is excluded.

$$
\text{dc} = \frac{1}{M} \sum_{n=0}^{M-1} x[n]
$$

$$
a_k = \frac{2}{M} \sum_{n=0}^{M-1} x[n]\cos\left(\frac{2\pi k n}{M}\right)
$$

$$
b_k = \frac{2}{M} \sum_{n=0}^{M-1} x[n]\sin\left(\frac{2\pi k n}{M}\right)
$$

### Magnitude And Phase

$$
\text{magnitude}_k = \sqrt{a_k^2 + b_k^2}
$$

$$
\text{phase}_k = \mathrm{atan2}(-b_k, a_k) \cdot \frac{180}{\pi}
$$

`.FOUR` reports phase in degrees relative to a cosine. `WaveformAnalyzer.FFT`
returns magnitudes only.

| Waveform | Phase |
|----------|-------|
| $\cos(2\pi f_0 t)$ | about `0 deg` |
| $\sin(2\pi f_0 t)$ | about `-90 deg` |
| $-\cos(2\pi f_0 t)$ | about `±180 deg` |
| $-\sin(2\pi f_0 t)$ | about `90 deg` |

### Normalized Magnitude And dB

$$
\text{normalized}_k = \frac{\text{magnitude}_k}{\text{magnitude}_1}
$$

$$
\text{normalized\_db}_k = 20 \cdot \log_{10}(\text{normalized}_k)
$$

| $\text{normalized}_k$ | $\text{normalized\_db}_k$ | Meaning |
|----------------|-------------------|---------|
| `1` | `0 dB` | Equal to the fundamental. |
| `0.5` | about `-6.02 dB` | Half the fundamental. |
| `0.1` | `-20 dB` | One tenth of the fundamental. |
| `0.01` | `-40 dB` | One hundredth of the fundamental. |

### THD

$$
\text{THD percent} =
100 \cdot
\frac{\sqrt{\text{magnitude}_2^2 + \text{magnitude}_3^2 + \ldots}}
     {\text{magnitude}_1}
$$

- DC does not count toward THD.
- Harmonic 1 does not count (it is the reference).
- If $\text{magnitude}_1 \approx 0$, THD is undefined (`NaN`) — no useful
  denominator.

### Worked Math Examples

Pure cosine $x(t) = \cos(2\pi f_0 t)$:

| Quantity | Value |
|----------|-------|
| $\text{dc}$ | `0` |
| $\text{magnitude}_1$ | `1` |
| $\text{phase}_1$ (concept) | `0 deg` |
| `THD` | `0%` |

Pure sine $x(t) = \sin(2\pi f_0 t)$:

| Quantity | Value |
|----------|-------|
| $\text{dc}$ | `0` |
| $\text{magnitude}_1$ | `1` |
| $\text{phase}_1$ (concept) | `-90 deg` |
| `THD` | `0%` |

DC offset plus sine $x(t) = 2 + \sin(2\pi f_0 t)$:

| Quantity | Value |
|----------|-------|
| $\text{dc}$ | `2` |
| $\text{magnitude}_1$ | `1` |
| `THD` | `0%` (offset is not distortion) |

Fundamental plus second harmonic
$x(t) = \sin(2\pi f_0 t) + 0.1 \cdot \sin(2\pi \cdot 2 f_0 \cdot t)$:

| Quantity | Value |
|----------|-------|
| $\text{magnitude}_1$ | `1` |
| $\text{magnitude}_2$ | `0.1` |
| $\text{normalized}_2$ | `0.1` (`-20 dB`) |
| `THD` | `10%` |

Ideal 50% square wave — odd harmonics only, relative to the fundamental:

| Harmonic | Normalized magnitude | Normalized dB |
|----------|----------------------|---------------|
| 1 | `1` | `0 dB` |
| 3 | $1/3 \approx 0.333$ | about `-9.54 dB` |
| 5 | $1/5 = 0.2$ | about `-13.98 dB` |
| 7 | $1/7 \approx 0.143$ | about `-16.90 dB` |
| 9 | $1/9 \approx 0.111$ | about `-19.08 dB` |

Real simulated square waves have finite edges, so high harmonics are smaller
than these ideal ratios.

---

## Algorithm Used by `.FOUR`

`.FOUR` uses **linear uniform resampling followed by direct Fourier projection
at nine exact harmonic frequencies**. It does not call
`WaveformAnalyzer.FFT`, and it does not calculate a complete FFT spectrum.

The implementation is split between:

- [`FourControl`](../../SpiceSharpParser/ModelReaders/Netlist/Spice/Readers/Controls/FourControl.cs),
  which collects `(time, value)` samples during `.TRAN`; and
- [`FourierAnalysisCalculator`](../../SpiceSharpParser/ModelReaders/Netlist/Spice/Readers/Controls/Fourier/FourierAnalysisCalculator.cs),
  which analyzes the samples after the transient simulation finishes.

For a requested fundamental frequency $f_0$, the calculator first determines
the period:

$$
T = \frac{1}{f_0}
$$

It analyzes the final complete interval:

$$
[t_{\mathrm{end}} - T,\ t_{\mathrm{end}}]
$$

SpiceSharp transient samples normally use adaptive, non-uniform timesteps.
The calculator therefore linearly interpolates that interval onto a uniform
grid:

$$
N = \max(256,\ \text{number of original samples in the final period})
$$

$$
t_i = t_{\mathrm{start}} + \frac{iT}{N},
\qquad i = 0,\ldots,N-1
$$

The DC component is the arithmetic mean of the uniformly spaced samples:

$$
A_0 = \frac{1}{N}\sum_{i=0}^{N-1}x_i
$$

For each harmonic $k=1,\ldots,9$, the calculator projects the samples onto
cosine and sine at exactly $k f_0$:

$$
a_k = \frac{2}{N}\sum_{i=0}^{N-1}
x_i\cos(2\pi k f_0 t_i)
$$

$$
b_k = \frac{2}{N}\sum_{i=0}^{N-1}
x_i\sin(2\pi k f_0 t_i)
$$

Magnitude and phase are then:

$$
A_k = \sqrt{a_k^2+b_k^2}
$$

$$
\phi_k = \operatorname{atan2}(-b_k,a_k) \cdot \frac{180}{\pi}
$$

Phase uses a cosine reference. A cosine therefore has phase $0^\circ$, while
a sine has phase approximately $-90^\circ$.

Each non-DC magnitude is normalized to the fundamental:

$$
A_{k,\mathrm{normalized}} = \frac{A_k}{A_1}
$$

$$
A_{k,\mathrm{dB}} =
20\log_{10}\left(\frac{A_k}{A_1}\right)
$$

Finally, THD is computed from harmonics 2 through 9:

$$
\mathrm{THD} =
100\frac{\sqrt{A_2^2+A_3^2+\cdots+A_9^2}}{A_1}
$$

In short, the algorithm is:

> Final-period selection → linear uniform resampling → direct nine-bin DFT →
> normalization and THD.

The projection takes $O(9N)$ operations after sorting and resampling the input.

Return to [`.FOUR`](four.md) for netlist examples or [analyze your own samples in C#](four-waveform-analyzer.md).
