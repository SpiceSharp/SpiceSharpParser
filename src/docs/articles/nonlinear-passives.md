# LTspice-Style Nonlinear Passives

A capacitor's effective capacitance can change as it charges. For
example, you may want a model that starts at 1 µF and reaches 1.2 µF
at 1 V. The optional components package lets you describe that behavior
with a **charge curve**.

```spice
C1 out 0 Q=1u*x+100n*x*x
```

Here `x` is the voltage across the capacitor. The expression gives
stored charge in coulombs. Its slope tells you how much extra charge
a small increase in voltage stores. That slope is the **incremental
capacitance**.

| Voltage | Stored charge | Incremental capacitance |
| --- | ---: | ---: |
| 0 V | 0 µC | 1.0 µF |
| 0.5 V | 0.525 µC | 1.1 µF |
| 1 V | 1.1 µC | 1.2 µF |

At 1 V the charge is 1.1 µC, but the slope is 1.2 µF. The simulation
below prints the slope so you can check which quantity you are reading.

## Enable Parser Mappings

Install `SpiceSharpParser.CustomComponents` in the
[console project](intro.md#installation) with
`dotnet add package SpiceSharpParser.CustomComponents`. This example
charges a nonlinear capacitor through 1 kΩ and reports its incremental
capacitance at the end of the run.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;

var netlist = """
    Nonlinear capacitor
    V1 in 0 1
    R1 in out 1k
    C1 out 0 Q=1u*x+100n*x*x
    .ic V(out)=0
    .tran 10u 10m 10u
    .save @C1[capacitance]
    .end
    """;

var result = SpiceCompiler.CompileText(netlist, new SpiceCompileOptions
{
    Dialect = SpiceDialect.LTspice,
    ConfigureReader = settings => settings.UseCustomComponents(),
});
var model = result.Model
    ?? throw new InvalidOperationException(string.Join(Environment.NewLine, result.Diagnostics));
var simulation = model.Simulations.Single();
var capacitance = model.Exports.Single();
double last = double.NaN;
simulation.EventExportData += (_, _) => last = capacitance.Extract();
simulation.Execute(model.Circuit);
Console.WriteLine($"{last * 1e6:F3} µF");
```

Expect approximately `1.200 µF`. Remove the `+100n*x*x` term and run
the program again. The charge curve is now a straight line and its
slope stays at `1.000 µF` throughout the run.

For a separate parse/read workflow, enable
`reader.Settings.UseCustomComponents()` before `reader.ReadResult(...)`.
This registers the `Q=` and `Flux=` forms. Ordinary constant-valued
capacitors and inductors still use the built-in SpiceSharp components.
With the core LTspice reader alone these expressions are unsupported.

## How It Works

Use `Q=` for a capacitor and `Flux=` for an inductor. Each expression
describes one cell. For parallel or series cells, see [scaling](#scaling).

```spice
C<name> <node+> <node-> Q=<expression> [IC=<initial_voltage>] [M=<m>] [N=<n>]
L<name> <node+> <node-> Flux=<expression> [IC=<initial_current>] [M=<m>] [N=<n>]
```

| Component | `x` for one cell | Expression gives | Slope gives |
| --- | --- | --- | --- |
| Capacitor | Voltage in volts | Charge $Q$ in coulombs | Capacitance $dQ/dV$ in farads |
| Inductor | Current in amperes | Flux linkage $\Phi$ in weber-turns | Inductance $d\Phi/dI$ in henries |

For the first example, the slope of `1u*x+100n*x*x` is `1u+200n*x`.
For an inductor, `Flux=1m*x+200u*x*x` has a slope of 1 mH at zero
current and 1.2 mH at 0.5 A.

For a side-by-side simulation, see the [package tutorial](../../SpiceSharpParser.CustomComponents/TUTORIAL.md).
For the solver equations, see the [MNA view](#mna-view).

## Expression Variable

The order of the two terminals sets the sign of `x`. For a single
capacitor, `x` is `V(node+, node-)`. For a single inductor, `x` is
the current flowing from `node+` to `node-`. If the expression
contains even powers such as `x*x`, reversing the terminals can
change the response.

## Capacitor Details

```spice
C1 out 0 Q=1u*x
```

This charge curve is a straight line. Its slope is 1 µF at every
voltage, so it behaves like an ordinary 1 µF capacitor.

| Analysis | How the capacitor behaves |
| --- | --- |
| [`.OP`](op.md) | No steady current flows. The capacitor acts as an open circuit. |
| [`.TRAN`](tran.md) | Current is the rate of change of charge, $i=dQ(V)/dt$. |
| [`.AC`](ac.md) | The slope at the operating point gives $C_{\text{inc}}=dQ/dV$. The admittance is $Y_{\text{ac}}=s C_{\text{inc}}$. |

With `UIC` on `.TRAN`, `IC=` on the capacitor specifies its initial
voltage. The model calculates the initial charge from that voltage.
You can [save](save.md) the voltage, current, charge, incremental
capacitance, power and `dqdt`. For example, `@C1[capacitance]`
reports the slope in farads.

## Inductor Details

```spice
L1 in out Flux=2m*x IC=10m
```

Here `2m*x` gives a constant slope of 2 mH. With `UIC` on `.TRAN`,
`IC=10m` sets the initial current to 10 mA. The initial flux linkage
is therefore 2 mH × 10 mA = 20 µWb-turns.

| Analysis | How the inductor behaves |
| --- | --- |
| [`.OP`](op.md) | There is no steady voltage drop across the ideal inductor. |
| [`.TRAN`](tran.md) | Voltage is the rate of change of flux linkage, $v=d\Phi(I)/dt$. |
| [`.AC`](ac.md) | The slope at the operating point gives $L_{\text{inc}}=d\Phi/dI$. The impedance is $Z_{\text{ac}}=s L_{\text{inc}}$. |

You can save the voltage, current, flux, incremental inductance,
power and `dfluxdt`. For example, `@L1[inductance]` reports the
slope in henries. In both AC formulas, $s=j2\pi f$ for a frequency
$f$ in hertz.

## Scaling

`M` represents parallel cells and `N` represents series cells. The expression is
written for one cell. The generated component scales the stored quantity to the
whole instance.

LTspice natively accepts `M` for capacitor and inductor instances, but it does
not accept `N` for these devices. `N` on the custom nonlinear passives is a
SpiceSharpParser series-cell extension. The optional LTspice-backed golden tests
therefore compare `N` cases with equivalent LTspice circuits: an effective
parallel multiplier for the linear capacitor cases and explicit series
inductors for the inductor cases.

For capacitors, each cell sees the terminal voltage divided by `N`. The
`M` parallel branches add their charges. Differentiating with respect to the
terminal voltage gives the incremental capacitance.

$$
Q_{\text{total}}(V) = M Q_{\text{cell}}\left(\frac{V}{N}\right)
$$

$$
C_{\text{inc,total}}(V) =
\frac{M}{N}\left.\frac{dQ_{\text{cell}}}{dv}\right|_{v=V/N}
$$

For example, with `M=1` and `N=2`, a 4 V terminal voltage evaluates the
charge expression at 2 V. For a linear capacitor this halves the charge
compared with a single cell at 4 V. For a nonlinear capacitor the ratio
depends on the expression.

For inductors, branch current is split across parallel cells and flux linkage is
accumulated across series cells:

$$
\Phi_{\text{total}}(I) = N \Phi_{\text{cell}}\left(\frac{I}{M}\right)
$$

$$
L_{\text{inc,total}}(I) =
\frac{N}{M}\left.\frac{d\Phi_{\text{cell}}}{di}\right|_{i=I/M}
$$

<a id="mna-view"></a>

## How the solver uses charge and flux

In [modified nodal analysis](solver/mna.md#modified-nodal-analysis)
(MNA), each device adds its own terms to a shared system of equations.
For these devices the slope determines the matrix coefficient. Earlier
values of charge or flux contribute to the right-hand side (RHS).
A **stamp** is the set of entries a component adds to the system.

A charge-defined capacitor contributes to the node equations.

```text
evaluate Q(V)
evaluate dQ/dV
use integration history to compute dQ/dt
stamp Jacobian coefficient into the node matrix
stamp history/correction current into RHS
```

A flux-defined inductor adds an equation for its branch.

```text
create branch-current unknown I(L)
evaluate Phi(I)
evaluate dPhi/dI
use integration history to compute dPhi/dt
stamp branch-equation coefficient and RHS history term
```

The MNA Jacobian uses `dQ/dV` and `dPhi/dI` at the current Newton guess.
You can inspect these slopes with `@C1[capacitance]` and `@L1[inductance]`.

For the general matrix assembly algorithm, see
[How SpiceSharp Solves Circuits](solver/mna.md#modified-matrix-algorithm-step-by-step).

## Limitations

- `UseCustomComponents()` is required.
- Both the parser and `SpiceSharpBehavioral` must support each expression.
  For instance, `tanh(x)` in a `Flux=` expression fails during simulation.
  See the [polynomial inductor example](transient-examples.md#worked-example-7-nonlinear-inductor-flux)
  for a curve with decreasing inductance over a specified range.
- Unsupported trailing parameters on `Q=` / `Flux=` instances produce validation
  errors instead of being ignored.

## Related Articles

- [Transient Integration Methods](transient-integration-methods.md)
- [.TRAN](tran.md)
- [.OPTIONS](options.md)
