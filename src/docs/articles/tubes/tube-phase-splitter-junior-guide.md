# Tube lab 7 · Two opposite outputs from one triode

[Open lab 7](../../interactive/tube-phase-splitter-lab.html) · [All labs](tube-circuits-junior-labs.md) · [← Lab 6 Guide](tube-nfb-damping-junior-guide.md) · [Lab 8 Guide →](tube-power-supply-sag-junior-guide.md)

## First experiment

Compare plate and cathode voltages in the 1 kHz AC calculation. Look at phase as well as magnitude.

[Set up the examples and read the results](README.md#running-the-examples). Use simulation only.

```csharp
using System;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;

var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
var c = new Circuit(
    new VoltageSource("VB", "b", "0", 250.0),
    new Resistor("RP", "b", "p", 56_000.0),      // Equal 56k plate load
    new Resistor("RK", "k", "0", 56_000.0),      // Equal 56k cathode load
    new VoltageSource("VIN", "g", "0", 60.0).SetParameter("acmag", 1.0));
analog.AddEcc83(c, "X1", "p", "g", "k");

var ac = new AC("ac", new LinearSweep(1000.0, 1000.0, 1));
var vp = new ComplexVoltageExport(ac, "p");
var vk = new ComplexVoltageExport(ac, "k");
foreach (int _ in ac.Run(c, AC.ExportSmallSignal))
{
    Console.WriteLine($"Out A (Cathode +): {vk.Value.Magnitude:F3}x  phase {vk.Value.Phase * 180 / Math.PI:F1} deg");
    Console.WriteLine($"Out B (Plate   -): {vp.Value.Magnitude:F3}x  phase {vp.Value.Phase * 180 / Math.PI:F1} deg");
}
```

**Expected result** — Each output is about 0.970 times the input. The cathode is close to 0° and the plate is near ±180°. Equal magnitudes alone would not demonstrate phase inversion. Use `AC.ExportSmallSignal` so that only the frequency response appears in the output.

## Key ideas

The same change of plate current increases the voltage drop across both 56 kΩ resistors. This raises the cathode voltage and lowers the plate voltage. The near-equal swings rely on equal effective loads and negligible grid current. A long-tailed pair uses two active devices and a shared tail impedance instead.

## Reading the circuit and plots

Find the two outputs taken from the same triode. Check that the cathode rises while the plate falls. Compare this with the two plate outputs of a long-tailed pair. The C# example measures the single-triode circuit.

![Lab 7 plot showing balanced ±29 V Long-Tailed Pair outputs summing to 0 V on the left, and LTP balance error versus tail resistor for equal versus trimmed plate resistors on the right.](../../figures/tube-lab-phase-splitter-plot.svg)

![Lab 7 side-by-side schematics of a single-triode Cathodyne phase splitter and a twin-triode Long-Tailed Pair differential phase inverter.](../../figures/tube-lab-phase-splitter-diagram.svg)

## Try the interactive lab

[Open lab 7](../../interactive/tube-phase-splitter-lab.html). Choose preset 1 for the single-triode splitter. Compare presets 2 and 3 for the two-triode version. Record the two output amplitudes before and after the second plate resistor changes to 108 kΩ.

## Check your understanding

What if a downstream resistor loads only the plate?

<details>
<summary>Answer (click to expand)</summary>

The effective plate load decreases. The balance can change even if the two original 56 kΩ resistors are perfectly matched. Test this in the model by adding an AC-coupled load.

</details>

## Related resources

- [Lab 2](tube-push-pull-junior-guide.md)
- [tube-push-pull-hifi-amplifier.cir](../../../../circuits/cookbook/custom-components/tube-push-pull-hifi-amplifier/tube-push-pull-hifi-amplifier.cir)
- [Lab 5](tube-coupling-bandwidth-junior-guide.md)
