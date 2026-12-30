# Solver lab 13 · From netlist text to a model you can inspect

[Solver labs](README.md) · [Interactive lab](../../../interactive/solver-lab-13-parser-compiler-pipeline.html) · [Run instructions](README.md#run-a-netlist) · [C# example](#run-the-c-example) · [← Lab 12](solver-lab-12-behavioral-autodiff-junior-guide.md) · [Lab 14 →](solver-lab-14-bdf2-l-stability-junior-guide.md)

Two stages use the same subcircuit definition. One passes a resistance directly and the other
multiplies it by three. Can the parser resolve both uses when the parameter appears later in the
file?

## Run the experiment

```spice
Solver Lab 13 - Out-of-Order .PARAM and Lexical Subcircuit Flattening
V1 in  0   PULSE(0 5 0 10u 10u 4m 8m)
X1 in  mid LP_STAGE R={Rbase}
X2 mid out LP_STAGE R={Rbase * 3}

.SUBCKT LP_STAGE a b R=1k C=100n
R1 a b {R}
C1 b 0 {C}
.ENDS LP_STAGE

* Defined AFTER X1 and X2 — hoisted automatically by SpiceStatementsOrderer!
.PARAM Rbase=2k
.TRAN 50u 3.5m
.MEAS TRAN v_out_3m FIND V(out) AT=3.5m
.END
```

**V(out) ≈ 4.897 V at 3.5 ms**. The measurement name `v_out_3m` is only a label. The actual time comes from `AT=3.5m`.

![Lab 13 diagram of the compilation stages.](../../../figures/solver-lab-13-parser-compiler-pipeline-diagram.svg)

## Key ideas

A useful way to investigate a result is to follow the data through compilation.

1. **Parse the text.** The first line is the title by default. A source on that line can disappear from the circuit. Keep the title when copying an example.
2. **Resolve definitions.** In this example the reader processes the parameter definition in time for both instances. This behavior applies to the directives and scopes used here. It does not imply arbitrary order for all statements.
3. **Expand each instance.** X1 connects `in` to `mid` with 2 kΩ. X2 connects `mid` to `out` with 6 kΩ. Both keep the 100 nF default. Their components have separate identities.
4. **Inspect the resulting circuit.** Look for both stages and the expected connections. The second stage draws current from the first during charging, so multiplying two unloaded RC responses would miss their interaction.
5. **Check diagnostics.** A structural check can identify a missing DC path. It cannot prove that the dynamics match your intention. Compare measured voltages with an independent estimate.

In steady DC the capacitors draw no current and both resistor drops tend to zero. The measured value
just below the 5 V plateau is consistent with a circuit still settling.

## Reading the compilation stages

Track the names at the instance boundary. A local resistor called R1 is distinct in each copy. The
diagram groups operations for teaching. For actual code paths, follow the linked source map.

![Lab 13 plot of the compilation stages.](../../../figures/solver-lab-13-parser-compiler-pipeline-plot.svg)

## Try one change

Move `.PARAM` just below the title and repeat the run. The result should agree. Then double Rbase
and check the same time. The larger resistance slows charging.

## Run the C# example

This DC example uses two loaded dividers. Inspect the five component names, then check V(mid) ≈ 3.43
V and V(out) ≈ 1.71 V. The second divider places a 4 kΩ path in parallel with the first 2 kΩ shunt.

```csharp
using System;
using System.Linq;
using SpiceSharpParser;
using SpiceSharpParser.Analysis;

var result = SpiceCompiler.CompileText(@"Two-Stage Subcircuit Pipeline Demo
V1 in 0 6
X1 in mid DIV Rtop={Rbase}
X2 mid out DIV Rtop={Rbase * 2}
.SUBCKT DIV a b Rtop=1k
R1 a b {Rtop}
R2 b 0 2k
.ENDS
.PARAM Rbase=1k
.OP
.END");

if (!result.Success)
    throw new InvalidOperationException(string.Join(Environment.NewLine, result.Diagnostics));

var inspector = new CircuitInspector(result.Model);
Console.WriteLine("Flattened components: " + string.Join(", ", inspector.GetComponentNames().OrderBy(n => n)));

var smoke = SmokeTester.QuickCheck(result.Model);
if (!smoke.IsPass)
    throw new InvalidOperationException(smoke.DiagnosticSummary());
Console.WriteLine($"SmokeCheck Pass={smoke.IsPass}, V(mid)={smoke.NodeVoltages["mid"]:F3} V, V(out)={smoke.NodeVoltages["out"]:F3} V");
```

[Solver source map](../source-map.md) · [Circuit inspection](../../circuit-inspection.md) · [Lab 15](solver-lab-15-live-adaptive-tran-junior-guide.md) · [Tube labs](../../tubes/tube-circuits-junior-labs.md)
