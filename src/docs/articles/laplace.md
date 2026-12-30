# LAPLACE Transfer Sources

Use `LAPLACE` when you know how a linear circuit should change a signal.
A **transfer function** gives the ratio of output to input. For example,
the [RC filter](intro.md#quick-example) passes low frequencies and
reduces high frequencies. You can describe that response in one line.

## Read a source line

```spice
ELOW OUT 0 LAPLACE {V(IN)} = {1/(1+s*1m)}
```

The first three fields name the source and its output terminals.
The two expressions in braces specify the input and the filter.

| Part | Meaning |
| --- | --- |
| `ELOW OUT 0` | Drive the voltage from `OUT` to ground. The `E` prefix selects voltage control and voltage output. |
| `{V(IN)}` | Use the voltage at `IN` relative to ground as the input. |
| `{1/(1+s*1m)}` | Apply a low-pass response with a time constant of 1 ms. This matches the product of 1 kΩ and 1 µF. |

The 1 ms time constant gives the same cutoff as the RC circuit,
about 159 Hz. To try it, replace the `R1` and `C1` lines in the
[filter program](intro.md#quick-example) with the `ELOW` line above.
Keep the input source, the analysis and the output request. With no
additional load, both versions give about 0.157 V at 1 kHz.

To run the transfer function on its own, save this netlist as `filter.cir`
and use the [AC analysis program](ac.md#c-api).

```spice
Low-pass transfer with a 1 ms time constant
V1 IN 0 AC 1
ELOW OUT 0 LAPLACE {V(IN)} = {1/(1+s*1m)}
.AC DEC 10 1 1MEG
.SAVE AC VM(OUT) VP(OUT)
.END
```

Compare your results with the [RC filter's gain and phase plot](ac.md#typical-usage).
Both models should have the same frequency response with this load.

For a **different cutoff**, try the [parameterized filter](laplace-examples.md#parameterized-low-pass-ac-response).
It sets the cutoff to 1 kHz and measures the response there. Expect
a magnitude of about 0.707 and a phase of −0.785 radians (−45°).
See [Laplace transform basics](laplace-basics.md) for the calculation.

## Mental Model

Multiply the input $X(s)$ by the transfer function $H(s)$ to find the
output $Y(s)$. The parser accepts $H(s)$ as a fraction of two polynomials,
a numerator $N(s)$ and a denominator $D(s)$.

$$
Y(s) = H(s)X(s), \qquad H(s) = \frac{N(s)}{D(s)}
$$

The simulator supplies $s$. In a DC calculation, set $s = 0$. The source
above then has a gain of $1/(1+0)=1$, so a steady 2 V input gives 2 V out.
In an AC sweep, $s = j2\pi f$, where $f$ is the frequency in hertz and
$j$ is the imaginary unit. The magnitude of $H(s)$ gives the gain and its
angle gives the phase shift.

## Choose a source

| What you sense | To produce a voltage | To produce a current |
| --- | --- | --- |
| Voltage, such as `V(IN)` | [`E` source](#e-source) | [`G` source](#g-source) |
| Current, such as `I(Vsense)` | [`H` source](#h-source) | [`F` source](#f-source) |

Use [function-style `LAPLACE`](#function-style-laplace) inside `VALUE` or
a [behavioral source](behavioral-source.md) to combine several signals.
If the parser rejects a line, check the [polynomial rules](#transfer-polynomials)
and [common mistakes](#common-mistakes).

## Supported Syntax

A **probe** tells the source which signal to read. A source line
takes one of these probes.

| Probe | Value | Source types |
| --- | --- | --- |
| `V(node)` | Voltage relative to ground, equivalent to `V(node,0)` | `E`, `G` |
| `V(node1,node2)` | Voltage difference `V(node1) − V(node2)` | `E`, `G` |
| `I(source)` | Current through the named voltage source | `F`, `H` |

### E Source

An `E` LAPLACE source is a voltage-controlled voltage source:

$$
V(out+,out-) = H(s)V(ctrl+,ctrl-)
$$

Supported spellings:

```spice
E<name> <out+> <out-> LAPLACE {<input>} = {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
E<name> <out+> <out-> LAPLACE {<input>} {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
E<name> <out+> <out-> LAPLACE = {<input>} {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
```

### G Source

A `G` LAPLACE source is a voltage-controlled current source:

$$
I(out+ \to out-) = H(s)V(ctrl+,ctrl-)
$$

For a grounded load resistor connected from `out` to `0`, a positive transconductance usually produces a negative output voltage because the source current is defined from `out+` to `out-`:

$$
V(out) = -I_{\text{out}}R_{\text{load}}
$$

Supported spellings:

```spice
G<name> <out+> <out-> LAPLACE {<input>} = {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
G<name> <out+> <out-> LAPLACE {<input>} {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
G<name> <out+> <out-> LAPLACE = {<input>} {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
```

### F Source

An `F` LAPLACE source is a current-controlled current source:

$$
I(out+ \to out-) = H(s)I(V_{\text{sense}})
$$

Supported spellings:

```spice
F<name> <out+> <out-> LAPLACE {I(<source>)} = {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
F<name> <out+> <out-> LAPLACE {I(<source>)} {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
F<name> <out+> <out-> LAPLACE = {I(<source>)} {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
```

### H Source

An `H` LAPLACE source is a current-controlled voltage source:

$$
V(out+,out-) = H(s)I(V_{\text{sense}})
$$

Supported spellings:

```spice
H<name> <out+> <out-> LAPLACE {I(<source>)} = {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
H<name> <out+> <out-> LAPLACE {I(<source>)} {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
H<name> <out+> <out-> LAPLACE = {I(<source>)} {<transfer>} [M=<m>] [TD=<delay>|DELAY=<delay>]
```

### Function-Style LAPLACE

The same transfer can be written inside behavioral expressions:

```spice
ELOW OUT 0 VALUE={LAPLACE(V(IN), 1/(1+s*tau))}
GLOW OUT 0 VALUE={LAPLACE(V(IN), gm/(1+s*tau))}
BLOW OUT 0 V={LAPLACE(V(IN), wc/(s+wc))}
BGM OUT 0 I={LAPLACE(V(IN), gm/(1+s*tau))}
BMIX OUT 0 V={1 + 2*LAPLACE(V(IN), 1/(1+s))}
BDELAY OUT 0 V={LAPLACE(V(IN), 1/(1+s*tau), M=2, TD=1n)}
BDIFF OUT 0 V={LAPLACE(V(A)-V(B), 1/(1+s))}
BINHELP OUT 0 V={LAPLACE(2*V(IN), 1/(1+s))}
```

If the whole expression is one `LAPLACE(...)` call, SpiceSharpParser creates the matching Laplace source directly. If the expression mixes `LAPLACE(...)` with other terms, each call is lowered to an internal helper voltage source and the behavioral expression references the helper voltage. These helper entities are an implementation detail, but they can appear during low-level circuit inspection.

Function-style calls also accept arbitrary scalar input expressions. Direct probes such as `V(node)`, `V(node1,node2)`, `V(a)-V(b)`, and `I(source)` stay fast paths. Other inputs, such as `2*V(IN)` or `V(A)+I(VSENSE)*rscale`, are lowered through an internal behavioral voltage helper before the Laplace transfer.

### Options

Supported options must use assignment syntax:

| Option | Meaning |
|--------|---------|
| `M=<m>` | Finite constant multiplier. It may be positive, negative, or zero. SpiceSharpParser folds it into the numerator coefficients. |
| `TD=<delay>` | Finite constant non-negative runtime delay parameter in seconds. |
| `DELAY=<delay>` | Alias for `TD`. |

Use either `TD` or `DELAY`, not both, and specify delay only once. Bare forms such as `TD 1n` are not supported.

For function-style `LAPLACE(...)`, options may be passed inside the call:

```spice
LAPLACE(V(IN), 1/(1+s*tau), M=2)
LAPLACE(V(IN), 1/(1+s*tau), TD=1n)
LAPLACE(V(IN), 1/(1+s*tau), DELAY=1n)
```

Options inside the parentheses belong to that call. In an expression
with two filters, for example, each filter can have its own delay.

- **Delay on the source line.** Use either `TD=` or `DELAY=`. The
  expression must contain exactly one `LAPLACE(...)` call with no
  delay of its own.
- **Multiplier on the source line.** For a single transfer, `M=` scales
  its result. For a current expression that combines terms, it scales
  the final current. A voltage expression that combines terms requires
  the multiplier inside the individual call.

## Transfer Polynomials

The transfer expression must be a rational polynomial in $s$:

$$
H(s) =
\frac{b_0 + b_1s + b_2s^2 + \cdots}
{a_0 + a_1s + a_2s^2 + \cdots}
$$

SpiceSharpParser stores coefficients in ascending powers of $s$:

| Expression | Stored coefficients |
|------------|---------------------|
| $1+s\tau$ | `[1, tau]` |
| $s^2+1$ | `[1, 0, 1]` |
| $\frac{\omega_c}{s+\omega_c}$ | numerator `[wc]`, denominator `[wc, 1]` |

A **proper** transfer has no higher power of `s` in the numerator than
in the denominator. For example, `s/(s+wc)` has degree one on both sides
and passes this check. `s²/(s+wc)` has degree two over degree one and
fails it.

The DC gain is found by setting $s = 0$:

$$
H(0) = \frac{N(0)}{D(0)}
$$

Examples:

| Transfer | DC gain |
|----------|---------|
| $\frac{1}{1+s\tau}$ | $H(0) = 1$ |
| $\frac{\omega_c}{s+\omega_c}$ | $H(0) = 1$ |
| $\frac{s}{s+\omega_c}$ | $H(0) = 0$ |
| $\frac{10\omega_c}{s+\omega_c}$ | $H(0) = 10$ |

Transfers with singular DC gain, such as $1/s$, are rejected.

## Magnitude And Phase

For AC analysis, substitute $s = j\omega$:

$$
H(j\omega) = \mathrm{real} + j\,\mathrm{imag}
$$

Magnitude:

$$
\left|H(j\omega)\right| =
\sqrt{\mathrm{real}^2 + \mathrm{imag}^2}
$$

Phase:

$$
\text{phase} = \mathrm{atan2}(\mathrm{imag}, \mathrm{real})
$$

### Low-Pass Example

First-order low-pass:

$$
H(s) = \frac{1}{1+s\tau}
$$

The cutoff frequency is:

$$
\begin{aligned}
f_c &= \frac{1}{2\pi\tau} \\
\omega_c &= 2\pi f_c = \frac{1}{\tau}
\end{aligned}
$$

At cutoff:

$$
\begin{aligned}
H(j\omega_c) &= \frac{1}{1+j}
             = 0.5 - j0.5 \\
\left|H\right| &= \frac{1}{\sqrt{2}} \\
\text{phase} &= -\frac{\pi}{4}
\end{aligned}
$$

Equivalent form:

$$
H(s) = \frac{\omega_c}{s+\omega_c}
$$

### High-Pass Example

First-order high-pass:

$$
H(s) = \frac{s}{s+\omega_c}
$$

At cutoff:

$$
\begin{aligned}
H(j\omega_c) &= \frac{j}{1+j}
             = 0.5 + j0.5 \\
\left|H\right| &= \frac{1}{\sqrt{2}} \\
\text{phase} &= \frac{\pi}{4}
\end{aligned}
$$

## Example circuits

- <a id="practical-modeling-examples"></a><a id="adc-anti-alias-or-signal-conditioning-pole"></a><a id="finite-bandwidth-amplifier-approximation"></a><a id="current-output-sensor-front-end"></a><a id="damped-second-order-block"></a><a id="leadlag-control-block"></a>[Practical models](laplace-examples.md#practical-modeling-examples) include an amplifier, a sensor front end and a damped second-order response.
- <a id="worked-examples"></a><a id="unity-low-pass-e-source"></a><a id="parameterized-low-pass-ac-response"></a><a id="high-pass-ac-response"></a><a id="inverting-low-pass"></a><a id="g-source-through-a-load"></a><a id="differential-input"></a>[Worked examples](laplace-examples.md#worked-examples) show how to check gain, phase, inversion and differential inputs.

## Equivalent Supported Spellings

These three lines are equivalent:

```spice
E1 OUT 0 LAPLACE {V(IN)} = {1/(1+s*1u)}
E1 OUT 0 LAPLACE {V(IN)} {1/(1+s*1u)}
E1 OUT 0 LAPLACE = {V(IN)} {1/(1+s*1u)}
```

The same spelling variants are supported for `G` sources and for differential inputs such as `{V(INP,INN)}`.
For `F` and `H`, use the same spelling variants with current input, such as `{I(VSENSE)}`.

## Common Mistakes

| Mistake | Why it fails | Use instead |
|---------|--------------|-------------|
| `1/s` | Singular DC gain at `s = 0` | Use a finite DC-gain transfer |
| `s` | Improper transfer: numerator order is greater than denominator order | Use `s/(s+wc)` |
| `sin(s)` | Not a rational polynomial in `s` | Use polynomial/rational expressions only |
| source-level `V(a)-V(b)` | Source-level input shape is unsupported | Use `V(a,b)` |
| `I(Vsense)` on `E` or `G` | `E` and `G` require voltage input | Use `V(node)` or switch to `F`/`H` |
| `V(node)` on `F` or `H` | `F` and `H` require current input | Use `I(Vsense)` or switch to `E`/`G` |
| `M=inf` | The multiplier must be finite | Use a finite constant expression |
| `TD=1n DELAY=2n` | Only one delay option may be used | Use either `TD` or `DELAY` |
| `TD=-1n` | Delay must be non-negative | Use `TD=0` or a positive delay |
| `TD 1n` | Options require assignment syntax | Use `TD=1n` |
| source-level delay with multiple function calls | One source-level delay cannot be shared by several calls | Move `TD=` or `DELAY=` into each `LAPLACE(...)` call |
| `LAPLACE(V(in), H(s), FOO=1)` | Unknown inline option | Use only `M=`, `TD=`, or `DELAY=` |
| nested `LAPLACE(...)` inside a function input | Dynamic Laplace calls cannot be nested | Lower the inner transfer to a separate source |

<a id="mna-view"></a>

## How the solver handles each controlled source

SpiceSharp uses [modified nodal analysis](solver/mna.md#modified-nodal-analysis)
(MNA) to solve the whole circuit. The type of output determines where
the transfer contributes to the equations.

| Source | Input | Contribution |
| --- | --- | --- |
| `E` | Voltage | Adds an equation for the output voltage and an unknown for the current through the source. |
| `H` | Current | Adds the same voltage equation and branch-current unknown, controlled by a current. |
| `G` | Voltage | Adds current to the current-balance equations at the output nodes. |
| `F` | Current | Adds current to the same equations, controlled by another branch current. |

For a `LAPLACE(...)` call inside an expression, the parser can create
helper sources to represent intermediate signals. An [AC analysis](ac.md)
uses complex coefficients that depend on frequency. A [transient analysis](tran.md)
keeps track of the filter's state and solves for it with the other
circuit variables at each attempted time.

## Further Reading

These references are useful for the engineering context behind transfer-function models. Some examples use broader PSpice or LTspice syntax than SpiceSharpParser currently supports, so adapt them to the supported source-level rational-polynomial subset described above.

- [Model Transfer Functions by Applying the Laplace Transform in LTspice](https://www.analog.com/en/resources/technical-articles/model-transfer-functions-by-applying-the-laplace-transform-in-ltspice.html)
- [Cadence PSpice User Guide: Analog Behavioral Modeling](https://resources.pcb.cadence.com/pspiceuserguide/06-analog-behavioral-modeling)

## Current Limitations

- `E` and `G` require `V(node)` or `V(node1,node2)` input expressions.
- `F` and `H` require `I(source)` input expressions.
- Function-style `LAPLACE(...)` accepts direct probes and arbitrary scalar input expressions by generating helpers when needed.
- Function-style options inside the call support `M=`, `TD=`, and `DELAY=`.
- Explicit internal-state options are not supported yet.
- Transient response is verified for undelayed first-order `E` / `G` low-pass sources. Delayed transient sources and current-controlled `F` / `H` transient sources are not currently claimed beyond runtime support covered by focused tests.
- Transfers must be finite, proper rational polynomials in `s` with non-singular DC gain.

---

**[Advanced path · 3 of 5](../learning-paths.md#advanced)** · [← Transfer functions](laplace-basics.md) · [Transient integration →](transient-integration-methods.md)
