# .NOISE Statement

Use `.NOISE` to see how much electrical noise reaches an output at
different frequencies. **Output noise** includes the circuit's filtering.
**Input-referred noise** is the equivalent noise at the chosen input that
would give the same output through that circuit.

## Example

Use the [AC filter](ac.md#typical-usage) again. This time, measure the
noise across `C1` and compare it with the noise referred back to `V1`.

![A 1 kΩ resistor connects IN to OUT. A 1 µF capacitor filters the noise at OUT.](../figures/ac-schematic.svg)

```spice
Thermal noise of an RC low-pass filter
V1 IN 0 AC 1
R1 IN OUT 1k
C1 OUT 0 1u
.NOISE V(OUT) V1 DEC 1 10 1k
.PRINT NOISE
.END
```

[`.PRINT NOISE`](print.md) selects the noise sweep and produces three rows in this
example, at 10, 100 and 1000 Hz. With the voltage source as the input reference,
the columns are frequency in Hz, output noise density in V²/Hz and input-referred
noise density in V²/Hz. Take the square root of each density for V/√Hz.

| Frequency | Output density (V²/Hz) | Input-referred density (V²/Hz) |
|---:|---:|---:|
| 10 Hz | 1.65 × 10⁻¹⁷ | 1.66 × 10⁻¹⁷ |
| 100 Hz | 1.19 × 10⁻¹⁷ | 1.66 × 10⁻¹⁷ |
| 1 kHz | 4.09 × 10⁻¹⁹ | 1.66 × 10⁻¹⁷ |

![At 10 Hz the two noise densities are nearly equal. At 1 kHz the output density is about one fortieth of the input-referred density.](../figures/noise-plot.svg)

At 10 Hz the two bars are almost the same height. At 1 kHz the capacitor
shunts much more noise to ground. The output density falls to about 2.5%
of the input-referred density. The input-referred bars stay level because
the calculation removes the filter's gain.

The resistor contributes $4k_\mathrm{B}TR$ at the input, about
$1.66 \times 10^{-17}$ V²/Hz at 300 K. The output density falls with
frequency as $4k_\mathrm{B}TR/(1+(2\pi fRC)^2)$.

Omit signal expressions to get the two noise densities. Adding `V(OUT)` to
`.PRINT NOISE` requests a voltage export instead. For [`.MEAS NOISE`](meas.md),
`AT`, `FROM` and `TO` use frequencies in hertz.

## Syntax

```
.NOISE V(<output_node>[, <ref_node>]) <input_source> <sweep_type> <points> <fstart> <fstop>
```

| Parameter | Description |
|-----------|-------------|
| `V(<output_node>)` | Output node for noise measurement |
| `<ref_node>` | Optional reference node (default: ground) |
| `<input_source>` | Input source for input-referred noise |
| `<sweep_type>` | `DEC`, `OCT`, or `LIN` |
| `<points>` | Number of frequency points (per decade/octave, or total) |
| `<fstart>` | Starting frequency (Hz) |
| `<fstop>` | Ending frequency (Hz) |

## C# API

Save the example as `noise.cir` and run the console program with
`dotnet run -- noise.cir`. Read the table after the simulation finishes.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Common;

var compilation = SpiceCompiler.CompileFile(args[0]);
var model = compilation.Model
    ?? throw new InvalidOperationException(string.Join(Environment.NewLine, compilation.Diagnostics));
model.Simulations.Single().Execute(model.Circuit);

var table = model.Prints.Single();
foreach (var row in table.Rows)
{
    var columns = row.Columns;
    Console.WriteLine($"{columns[0]} Hz, output {columns[1]:E3} V²/Hz, input {columns[2]:E3} V²/Hz");
}
```

<a id="mna-view"></a>

## How the operating point enters the noise calculation

Like [`.AC`](ac.md), noise analysis first finds the DC operating point.
It uses **[modified nodal analysis](solver/mna.md) (MNA)** to calculate the output response
to small changes around that point, including each device's noise.

```text
solve DC operating point
linearize devices around that point
for each frequency:
  evaluate device noise sources
  solve small-signal matrix responses
  accumulate output and input-referred noise
```

The `.NOISE` statement itself does not create a normal circuit component. It
asks the simulator to use the linearized MNA model and the devices' noise
behaviors to compute spectral density.

For the related frequency-domain matrix view, see
[.AC](ac.md#mna-view).
