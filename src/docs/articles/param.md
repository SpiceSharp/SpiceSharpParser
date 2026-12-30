# .PARAM Statement

Give a circuit value a name with `.PARAM`, then use it in braces wherever
you need it. For example, `.PARAM res=10k` makes `{res}` equal to 10 kΩ
on a resistor line and `{2*res}` equal to 20 kΩ.

## Example

Choose the cutoff frequency of a low-pass filter and let the parser
calculate the capacitor value. Change just `fc` to retune the filter.

```spice
Parameterized filter
.PARAM fc=1k
.PARAM r_val=1k
.PARAM c_val={1/(2*3.14159*fc*r_val)}

V1 IN 0 AC 1
R1 IN OUT {r_val}
C1 OUT 0 {c_val}
.AC DEC 10 1 1MEG
.SAVE VM(OUT)
.END
```

`fc` is the frequency in hertz and `r_val` is the resistance in ohms.
The expression for `c_val` computes $C = 1/(2\pi f_c R)$, about 159 nF.
With a 1 V AC input, [`VM(OUT)`](save.md) gives the output magnitude.
Look for **0.707 V at 1 kHz**.

To compare cutoff frequencies, add
`.STEP PARAM fc LIST 100 1k 10k` before `.END`. Each [.STEP](step.md)
value changes `c_val` through its dependency on `fc`.

## Syntax

```text
.PARAM <name>=<expression> [<name2>=<expression2> ...]
```

Enclose calculations and references in braces. You can define several
parameters on one line and use them in other definitions.

```spice
.PARAM vdd=3.3 res=10k
.PARAM load={2*res}
V1 IN 0 {vdd}
R1 IN OUT {res}
R2 OUT 0 {load}
```

A function definition such as `.PARAM divider(a,b)={b/(a+b)}` also works.
See [.FUNC](func.md) for function arguments and built-in math functions.

Use [.SPARAM](sparam.md) when every reference must share a single
evaluation, such as a random draw. Use [.LET](let.md) for a quantity
calculated from simulation results.

## Scope

- Parameters defined at the top level are visible in the entire netlist.
- A `.PARAM` inside a [.SUBCKT](subckt.md) is local to the subcircuit.
- To allow each [instance](subcircuit-instance.md) to set a different
  value, declare a default on the `.SUBCKT` line and override it on the
  `X` line.

A global [`.STEP PARAM bottom LIST 3k 5k`](step.md) changes `bottom`
wherever the circuit inherits it. In the [divider example](subckt.md#example),
the local default of 1 kΩ and the instance override of 2 kΩ stay fixed.
Use `bottom={bottom}` on the `X` line to pass the swept value into that instance.

<a id="mna-view"></a>

## How a parameter changes the circuit equations

In [modified nodal analysis](solver/mna.md) (MNA), the solver builds equations from
components. A parameter changes those equations through the component
that uses it.

| Parameter use | MNA effect |
|---------------|------------|
| `R1 IN OUT {res}` | Changes resistor conductance `1/res`. |
| `C1 OUT 0 {cap}` | Changes how capacitor current depends on frequency or the rate of voltage change. |
| `V1 IN 0 {vdd}` | Sets the voltage difference in the source equation. |
| `.MODEL ... (Is={is})` | Changes the diode current and its slope during the iterative operating-point solve. |

---

**[Intermediate path · 1 of 6](../learning-paths.md#intermediate)** · [Compare loads →](step.md)
