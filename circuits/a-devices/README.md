# Runnable LTspice A-device Examples

Each file exercises one LTspice-style eight-terminal `A...` device. The
[guides](guides/README.md) explain the pin order, expected measurements and
how to run the examples. The parser uses the optional
[CustomComponents package](../../src/SpiceSharpParser.CustomComponents/README.md)
to simulate these circuits. A native LTspice installation is optional.

| Example | Pattern demonstrated | Guide |
| --- | --- | --- |
| [`clock-divider.cir`](clock-divider.cir) | Divide-by-four clock with complementary outputs | [COUNTER guide](guides/clock-divider.md) |
| [`edge-capture-dff.cir`](edge-capture-dff.cir) | Capture high and low data on successive clock edges | [DFLOP guide](guides/edge-capture-dff.md) |
| [`sample-and-hold-sensor.cir`](sample-and-hold-sensor.cir) | Capture a ramp and retain the sample for seconds | [SAMPLEHOLD guide](guides/sample-and-hold-sensor.md) |
| [`ota-current-limiter.cir`](ota-current-limiter.cir) | Symmetric `Iout` limiting measured through a zero-volt sense source | [OTA guide](guides/ota-current-limiter.md) |
| [`phase-detector.cir`](phase-detector.cir) | Convert input-edge skew into a signed charge-pump voltage | [PHASEDET guide](guides/phase-detector.md) |
| [`controlled-clamp-varistor.cir`](controlled-clamp-varistor.cir) | Clamp positive and negative excursions to a controlled magnitude | [VARISTOR guide](guides/controlled-clamp-varistor.md) |
| [`fm-modulator.cir`](fm-modulator.cir) | Switch between SPACE and MARK frequencies with the AM input unused | [MODULATOR guide](guides/fm-modulator.md) |
| [`non-ground-common-latch.cir`](non-ground-common-latch.cir) | Use a non-ground common node and detach an unused output correctly | [SRFLOP guide](guides/non-ground-common-latch.md) |

## Run the clock divider

Set up the [cookbook console program](../README.md#run-a-circuit) once.
From the repository root, run the following command.

```powershell
dotnet run --project artifacts/CookbookDemo -- "$PWD/circuits/a-devices/clock-divider.cir" --custom
```

Look for `output_period` near `4e-5` seconds and `output_low` near 0 V.
The [clock divider guide](guides/clock-divider.md) explains how four input
cycles give one 40 µs output period. Replace the filename for another
example and keep `--custom`.

To use the files in an existing project, follow the
[A-device setup](../../src/docs/articles/a-devices.md#enable-a-device-parsing).
See [repository tests](guides/README.md#repository-tests) to run all eight.

## Adapting the netlists

- Terminal 8 is the device common node. Repeat that node in every unused
  position. Use `0` for an unused terminal only when common is global ground.
- `MODULATOR` requires both `Mark` and `Space`. Connecting its AM terminal to
  common marks AM as unused and selects the native default amplitude of 1.
- `COUNTER` requires `Cycles`.
- `SAMPLEHOLD Td` is intentionally rejected because its native timing
  semantics are not implemented.

For a complete application, see how the [simple PLL](../cookbook/custom-components/simple-pll/README.md)
combines `PHASEDET` and `MODULATOR` with a loop filter.
