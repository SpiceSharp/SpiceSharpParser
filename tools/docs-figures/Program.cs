using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using SpiceSharpParser;
using SpiceSharpParser.Common;
using SpiceSharpParser.CustomComponents;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var root = Path.GetFullPath(args.Single());
var work = Path.Combine(root, "artifacts", "docs-figures");
Directory.CreateDirectory(work);

// Match by title so a new introductory example cannot silently replace a figure's circuit.
string Netlist(string article, string title, string? filename = null)
{
    var markdown = File.ReadAllText(Path.Combine(root, "src", "docs", "articles", $"{article}.md"))
        .ReplaceLineEndings("\n");
    var text = Regex.Matches(markdown, @"^```spice\n(.*?)^```[ \t]*$", RegexOptions.Multiline | RegexOptions.Singleline)
        .Select(match => match.Groups[1].Value)
        .Single(block => block.StartsWith(title + "\n", StringComparison.Ordinal));
    if (!text.TrimEnd().EndsWith("\n.END", StringComparison.OrdinalIgnoreCase))
        throw new InvalidDataException($"Missing .END in {article}.");
    File.WriteAllText(Path.Combine(work, (filename ?? article) + ".cir"), text);
    return text;
}

void Capture(string name, string text, string? probes = null, bool custom = false)
{
    if (probes != null)
        text = Regex.Replace(text, @"(?im)^\.end\s*$", $".SAVE {probes}\n.END\n");
    var options = new SpiceCompileOptions();
    if (custom)
    {
        options.Dialect = SpiceDialect.LTspice;
        options.ConfigureReader = reader => reader.UseCustomComponents();
    }

    var result = SpiceCompiler.CompileText(text, options);
    if (!result.Success)
        throw new InvalidDataException($"{name}: " + string.Join("\n", result.Diagnostics));
    var model = result.Model;
    var traces = new List<object>();
    foreach (var run in model.Simulations)
    {
        if (run is NoiseWithEvents)
        {
            run.Execute(model.Circuit);
            var table = model.Prints.Single();
            traces.Add(new
            {
                run.Name,
                signals = new[] { "output", "input" },
                rows = table.Rows.Select(row => row.Columns)
            });
            continue;
        }

        var signals = model.Exports.Where(e => e.Simulation == run).ToArray();
        var rows = new List<double[]>();
        if (name == "diode" && run is DcWithEvents dcRun)
            SolverTrace.CountLoads(dcRun, work);
        if (name is "rc-train" or "rectifier" && run is TransientWithEvents tranRun)
            SolverTrace.TraceSteps(tranRun, work, name);
        run.EventExportData += (_, _) =>
        {
            double x = run switch
            {
                ACWithEvents ac => ac.Frequency,
                DcWithEvents dc => dc.GetCurrentSweepValue()[0],
                TransientWithEvents tran => tran.Time,
                _ => traces.Count // One operating point per load, temperature or trial.
            };
            rows.Add([x, .. signals.Select(e => e.Extract())]);
        };
        run.Execute(model.Circuit);
        if (rows.Count == 0 || signals.Length == 0)
            throw new InvalidDataException($"No samples for {name}.");
        traces.Add(new { run.Name, signals = signals.Select(e => e.Name), rows });
    }
    var measurements = model.Measurements.ToDictionary(kv => kv.Key, kv => kv.Value.Single().Value);
    var spectra = model.FourierAnalyses.Select(report => report.Success
        ? new
        {
            thd = report.TotalHarmonicDistortionPercent,
            magnitudes = report.Harmonics.Select(h => h.Magnitude)
        }
        : throw new InvalidDataException(report.ErrorMessage));
    File.WriteAllText(Path.Combine(work, name + ".json"), JsonSerializer.Serialize(new { traces, measurements, spectra }));
}

Netlist("netlist-basics", "Six-volt divider");
Netlist("op", "Voltage divider");
var filter = Netlist("ac", "Low-pass filter");
Capture("ac", filter);
Capture("dc", Netlist("dc", "IV Characteristic"));
Capture("tran", Netlist("tran", "Capacitor charge"));
Capture("step", Netlist("step", "Sweep the lower resistor in a voltage divider"));
Capture("diode", Netlist("diode", "Diode IV Characteristic"));
Capture("meas", Netlist("meas", "* RC circuit rise time"), "V(OUT)");
Capture("mosfet", Netlist("mosfet", "CMOS inverter"));
Capture("voltage-delay", Netlist("voltage-delay", "Delay a pulse by 2 ms"));
Capture("a-devices", Netlist("a-devices", "* Set Q, then reset it"), "V(set) V(reset) V(q)", custom: true);

// Apply the resistor sweep described at the end of the introductory tutorial.
Capture("filter-sweep", filter.Replace("R1 IN OUT 1k", "R1 IN OUT {load}\n.STEP PARAM load LIST 1k 2k"));

Netlist("current-source", "Current into a grounded resistor");
Netlist("model", "Two bias currents, one diode model");
Capture("capacitor", Netlist("capacitor", "RC discharge"));
Capture("inductor", Netlist("inductor", "RL step response"));
Capture("temp", Netlist("temp", "Diode forward voltage at three temperatures"));
Capture("transmission-line", Netlist("transmission-line", "Transmission line with matched load"));
Capture("meas-timing", Netlist("meas-timing", "* Propagation delay through RC filter"), "V(IN) V(MID)");
Capture("rc-step", Netlist("transient-integration-methods", "RC charging step", "rc-step"));
Capture("rl-ramp", Netlist("transient-examples", "RL current ramp", "rl-ramp"));
Capture("rlc-ringing", Netlist("transient-examples", "RLC ringing comparison", "rlc-ringing"));
Capture("rc-pulse", Netlist("transient-examples", "Fast pulse through small RC", "rc-pulse"));
Capture("rectifier", Netlist("transient-examples", "Half-wave rectifier with smoothing capacitor", "rectifier"));
Capture("bjt", Netlist("bjt", "Common-emitter amplifier"));
Capture("mc", Netlist("mc", "Voltage divider with a 5 percent resistor tolerance"));
Capture("jfet", Netlist("jfet", "JFET transfer curve"));
var control = Netlist("voltage-switch", "Voltage-controlled pull-down");
Capture("voltage-switch", control);
Capture("switch-return", control.Replace(".DC Vctrl 0 5 0.5", ".DC Vctrl 5 0 -0.5"));
Capture("laplace-examples", Netlist("laplace-examples", "* Signal-conditioning gain with one anti-alias pole"));
Capture("noise", Netlist("noise", "Thermal noise of an RC low-pass filter"));
Capture("four", Netlist("four", "Second harmonic distortion"), "V(A) V(OUT)");
Capture("square", Netlist("four", "Square wave Fourier analysis", "square"), "V(OUT)");
Capture("charge", Netlist("transient-examples", "Nonlinear charge-defined capacitor", "charge"), custom: true);
Capture("flux", Netlist("transient-examples", "Nonlinear flux-defined inductor", "flux"), custom: true);
Capture("rc-train", Netlist("solver/behaviors", "RC response to a pulse train", "rc-train"), "V(in)");
TubeCapture.CaptureAll(root, work);
