# How to Read and Run the A-device Examples

Choose a [runnable circuit](../README.md) and open its `.cir` file beside
the corresponding guide. The eight terminal positions on the `A...` line
come before the model name, even when only a few pins are active.

```text
A<name> n1 n2 n3 n4 n5 n6 n7 n8 <model> [parameter=value ...] [flag ...]
```

Terminal 8 is `common`. Voltages, thresholds, inputs, and outputs are normally
interpreted relative to this node. A terminal is unused only when its node is
the same as terminal 8. Consequently, `0` means “unused” only for a device
whose common node is global ground.

## Reading the results

1. Follow the [voltage sources](../../../src/docs/articles/voltage-source.md)
   to see which input changes first. Find that node on the `A...` line.
2. Read [`.TRAN`](../../../src/docs/articles/tran.md) to find the stop time
   and maximum step. Each file uses `UIC` to skip the initial DC solve.
3. Check [`.MEAS`](../../../src/docs/articles/meas.md) for the crossing
   numbers, sample times and thresholds used to test the device.
4. Inspect the same signals over time with [`.PLOT`](../../../src/docs/articles/plot.md)
   or read [`.SAVE`](../../../src/docs/articles/save.md) exports as the simulation runs.

## Guides

- [COUNTER clock divider](clock-divider.md)
- [DFLOP edge capture](edge-capture-dff.md)
- [SAMPLEHOLD sensor capture](sample-and-hold-sensor.md)
- [OTA current limiter](ota-current-limiter.md)
- [PHASEDET charge pump](phase-detector.md)
- [VARISTOR controlled clamp](controlled-clamp-varistor.md)
- [MODULATOR frequency switch](fm-modulator.md)
- [SRFLOP with a non-ground common](non-ground-common-latch.md)

## Running an Example

Follow the [clock divider walkthrough](../README.md#run-the-clock-divider).
When adapting a circuit, keep the title line, `.END`, all eight terminal
positions and a maximum time step small enough to resolve the relevant
edges or carrier period. Update the measurement times if the timing changes.

## Repository tests

Run the [A-device example tests](../../../src/SpiceSharpParser.Tests/CustomComponents/LTspiceADeviceExampleTests.cs)
from the repository root. Eight tests compile and simulate the files with
SpiceSharpParser. A ninth test checks the same measurement ranges in native
LTspice and is skipped when `LTSPICE_EXE` is unset.

```powershell
dotnet test src/SpiceSharpParser.Tests/SpiceSharpParser.Tests.csproj `
  --filter 'FullyQualifiedName~LTspiceADeviceExampleTests'
```

For the optional comparison, set the path to the installed LTspice executable
in the same PowerShell session, then repeat the test command. For example,
if LTspice is installed in its usual Windows directory, use
`$env:LTSPICE_EXE = 'C:\Program Files\ADI\LTspice\LTspice.exe'`.
A configured path that does not exist fails the comparison.
