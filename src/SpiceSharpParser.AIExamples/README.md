# Circuit examples

The suite contains 914 xUnit examples. Each test includes a short description, a SPICE netlist and checks for the circuit's intended behavior. The circuits use the parser's default settings. Ideal sources and simplified semiconductor models limit how far the results can be extrapolated to hardware.

## Run a single example

Start with the [first RC high-pass filter](AcceptedExampleTests.cs#L8-L28).
From the repository root with the .NET 8 SDK installed, run the following
command. The filter selects the test by the last 16 characters of its name.

```sh
dotnet test src/SpiceSharpParser.AIExamples/SpiceSharpParser.AIExamples.csproj -c Release --filter "FullyQualifiedName~951f7676ae5f2db6"
```

The test drives a 1 µF capacitor in series with a 1 kΩ load. Its
[AC sweep](../docs/articles/ac.md) uses a unit input, so `VM(out)` is the
gain magnitude. Two [measurements](../docs/articles/meas.md) check the response.

| Measurement | Frequency | Expected magnitude | Absolute tolerance |
| --- | ---: | ---: | ---: |
| `gain_low` | 10 Hz | 0.06271 | 0.0001 |
| `gain_high` | 100 kHz | 1 | 0.0001 |

Search [the test methods](AcceptedExampleTests.cs) for a device, directive
or circuit description to find another example. To simulate one outside
xUnit, save its full netlist, including the first line and `.END`, as a
`.cir` file and pass the path to the [console example](../../circuits/README.md#run-a-circuit).

## Run the full suite

```sh
dotnet test src/SpiceSharpParser.AIExamples/SpiceSharpParser.AIExamples.csproj -c Release
```

## Reading the examples

- For AC amplitude, use `VM` or `IM`. In this parser, plain `V` and `I` report the real component. `VP` returns radians. When the drive is not unity, divide by the input amplitude to obtain gain.
- Use `V(drain,source)` for a differential voltage. Group arithmetic in a quoted `PARAM` expression, or measure peak-to-peak voltage directly with `PP`.
- For a constant DC input and a resistive load, delivered input power is minus the supply voltage times mean source current. Average load power is RMS output voltage squared divided by load resistance. Use the same settled measurement window for both.
- Give transient tests an explicit maximum timestep when charging pulses, edges or high-frequency carriers matter. Pair timing crossings from the same event and verify the sign of the interval. Check oscillator behavior after startup.

The two fifth-order Bessel ladders use the equal-termination coefficients in [Normalized Filter Design Tables, table 11-42](https://www-9.unipv.it/lde/didattica_elettronica/NormalizedFilterDesignTables.pdf#page=46). They scale each coefficient by impedance and cutoff frequency, then check both the magnitude corner and phase linearity. The power checks follow the input and output power balance in [TI’s Working with Boost Converters](https://www.ti.com/lit/an/snva731/snva731.pdf#page=4).

## Updating a case

The [test helpers](AcceptedExampleTests.Helpers.cs) run the circuits and
check their results. The [fixture loader](AcceptedExampleFixture.cs) reads
the [case records](accepted_examples_fixture.jsonl) and
[manifest](accepted_examples_manifest.json).

1. Keep the prompt, netlist title and test name consistent. Check a physical quantity or logic state with a justified tolerance. Include the relevant operating points, polarities and timing windows.
2. The last 16 characters of the method name and fixture ID are the first 16 lowercase hex digits of the netlist's SHA-256. Hash the UTF-8 text after converting line endings to LF, trimming outer whitespace and appending one LF. The title line participates in the hash.
3. Keep one row per method in `accepted_examples_fixture.jsonl`. Update the prompt, hash and measured results together. The helper checks the expected measurement names and multiplicities, including repeated sweep points. The assertions in the method define the numerical acceptance criteria.
4. Update the retained prompt and example counts in `accepted_examples_manifest.json` when adding or removing entries. The test helper checks those counts and matches the fixture hashes to the runnable methods.

The manifest paths and SHA-256 values identify the original input datasets. The counts describe the curated suite. The source, generator, pair IDs and original quality and pytest fields record import provenance. A revised netlist carries its original ID in `upstream_id`. When a case has been renamed, `upstream_test_name` preserves its original dataset name. The current xUnit results establish whether the revised examples pass.
