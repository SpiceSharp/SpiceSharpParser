# Solver lab 3 · Controlled sources and negative feedback

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-03-controlled-sources.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [← Lab 2](solver-lab-02-voltage-branch-mna-junior-guide.md) · [Lab 4 →](solver-lab-04-sparse-lu-pivoting-junior-guide.md)

An amplifier with a gain of 10,000 sees a 0.5 V input. A divider feeds a tenth of the output back to
the negative input. Will the output be 5,000 V or close to 5 V?

## Run the experiment

```spice
Solver Lab 03 - Non-Inverting Op-Amp Feedback via VCVS E1
V1 in  0  0.5
Rf out fb 9k
Rg fb  0  1k
RL out 0  2k
E1 out 0  in fb 10000
.OP
.MEAS OP v_out FIND V(out) AT=0
.MEAS OP v_fb  FIND V(fb)  AT=0
.END
```

**V(out) ≈ 4.995 V** and **V(fb) ≈ 0.4995 V**. The controlled source amplifies the difference between `in` and `fb`. Only about 0.5 mV remains across the two control nodes.

![Lab 3 diagram of the feedback curve.](../../../figures/solver-lab-03-controlled-sources-diagram.svg)

## Key ideas

The line `E1 out 0 in fb 10000` imposes `vout = A (vin − vfb)`. The ideal control input draws no
current, so `vfb = β vout` with `β = 1k/(9k + 1k) = 0.1`. Substitution gives

```text
(1 + Aβ) vout = A vin
vout / vin = A / (1 + Aβ) = 10000 / 1001 ≈ 9.990
```

The output voltage constraint adds a row with coefficients `+1` at `out`, `−A` at `in` and `+A` at
`fb`. The control pins sense voltage without providing a reciprocal current path. Controlled sources
can therefore make the matrix asymmetric.

| Source | Control | Output | Gain unit |
| --- | --- | --- | --- |
| [E](../../vcvs.md) | Voltage | Voltage | V/V |
| [G](../../vccs.md) | Voltage | Current | A/V |
| [F](../../cccs.md) | Current | Current | A/A |
| [H](../../ccvs.md) | Current | Voltage | V/A |

## Reading the feedback curve

Follow the gain curve as A increases. The limiting gain is 1/β = 10. The ideal E source has no
supply rails, bandwidth limit or output current limit.

![Lab 3 plot of the feedback curve.](../../../figures/solver-lab-03-controlled-sources-plot.svg)

## Try one change

Set A to 10. The output falls to 2.5 V. Swap the control nodes only as a separate experiment.
Positive feedback changes the denominator to `1 − Aβ` and can make the DC equations singular. A
finite DC solution alone says nothing about dynamic stability.

## Run the C# example

The sweep holds the divider fixed and varies only open-loop gain. Compare each line with the
equation above.

The closed-loop gain rises from 5 to about 9.99 as A increases from 10 to 10,000.

```csharp
using System;
using SpiceSharpParser;
using SpiceSharpParser.Common;

foreach (double gain in new[] { 10.0, 100.0, 1_000.0, 10_000.0 })
{
    var res = SpiceCompiler.CompileText($@"Op-Amp Gain Sweep A={gain}
V1 in 0 0.5
Rf out fb 9k
Rg fb 0 1k
RL out 0 2k
E1 out 0 in fb {gain}
.OP
.MEAS OP v_out FIND V(out) AT=0
.END");

    if (!res.Success)
        throw new InvalidOperationException(string.Join(Environment.NewLine, res.Diagnostics));

    foreach (var sim in res.Model.Simulations)
        sim.Execute(res.Model.Circuit);

    foreach (var group in res.Model.Measurements.Values)
        foreach (var measurement in group)
            if (!measurement.Success)
                throw new InvalidOperationException(measurement.Name);

    double vOut = res.Model.Measurements["v_out"][0].Value;
    Console.WriteLine($"A={gain,6:F0} -> V(out)={vOut:F4} V  (Closed-Loop Gain = {vOut / 0.5:F3}x)");
}
```

[Controlled-source stamps](../device-stamps.md) · [Lab 5](solver-lab-05-nonlinear-companion-junior-guide.md)
