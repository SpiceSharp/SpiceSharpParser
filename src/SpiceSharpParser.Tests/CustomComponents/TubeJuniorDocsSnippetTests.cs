using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents;
using SpiceSharpParser.CustomComponents.Analog;
using SpiceSharpParser.Testing;
using Xunit;

namespace SpiceSharpParser.Tests.CustomComponents
{
    public class TubeJuniorDocsSnippetTests
    {
        private static readonly string[] TubeArticleFiles =
        {
            "koren-tube-model-guide.md",
            "triode-junior-guide.md",
            "pentode-junior-guide.md",
            "power-tubes-junior-guide.md",
            "vacuum-tube-characteristics.md",
            "tube-circuits-junior-labs.md",
            "tube-audio-wave-lab.md",
            "tube-self-bias-junior-guide.md",
            "tube-push-pull-junior-guide.md",
            "tube-transformer-junior-guide.md",
            "tube-guitar-overdrive-junior-guide.md",
            "tube-coupling-bandwidth-junior-guide.md",
            "tube-nfb-damping-junior-guide.md",
            "tube-phase-splitter-junior-guide.md",
            "tube-power-supply-sag-junior-guide.md",
            "tube-volume-bright-cap-junior-guide.md",
            "tube-soa-dissipation-junior-guide.md",
            "tube-riaa-phono-junior-guide.md",
            "tube-realtime-tran-junior-guide.md",
            "tube-newton-koren-junior-guide.md",
            "tube-blocking-distortion-junior-guide.md",
            "tube-aliasing-oversampling-junior-guide.md",
            "tube-schur-mna-junior-guide.md",
            "tube-ultralinear-srpp-junior-guide.md",
            "tube-cold-clipper-pre-eq-junior-guide.md",
            "tube-output-power-transformer-junior-guide.md",
        };

        private readonly ITestOutputHelper output;

        public TubeJuniorDocsSnippetTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        public static IEnumerable<object[]> SpiceDocSnippets
        {
            get
            {
                string articlesDir = FindRepoDirectory("src", "docs", "articles", "tubes");
                var fenceRegex = new Regex(@"```spice\r?\n(.*?)```", RegexOptions.Singleline);

                foreach (string fileName in TubeArticleFiles)
                {
                    string filePath = Path.Combine(articlesDir, fileName);
                    if (!File.Exists(filePath))
                    {
                        continue;
                    }

                    string markdown = File.ReadAllText(filePath);
                    int index = 0;
                    foreach (Match match in fenceRegex.Matches(markdown))
                    {
                        index++;
                        string snippet = match.Groups[1].Value.Trim();
                        if (snippet.IndexOf(".END", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            string title = snippet.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];
                            yield return new object[] { fileName, index, title, snippet };
                        }
                    }
                }
            }
        }

        [Theory]
        [MemberData(nameof(SpiceDocSnippets))]
        public void TubeDocumentationSpiceSnippet_CompilesAndRunsCleanly(
            string fileName,
            int snippetIndex,
            string title,
            string rawSnippet)
        {
            string libPath = FindStandardAnalogLib();
            string tempDir = Path.Combine(Path.GetTempPath(), "spicesharp-doc-snippet-" + Guid.NewGuid().ToString("N"));
            bool usesTempDir = false;

            try
            {
                string netlist = Regex.Replace(
                    rawSnippet,
                    @"(\.INCLUDE\s+"")standard-analog\.lib("")",
                    $"$1{libPath}$2",
                    RegexOptions.IgnoreCase);

                // If a snippet uses wavefile= or .WAVE, redirect to an isolated temp directory and speed up long audio clips
                if (netlist.IndexOf("wavefile=", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    netlist.IndexOf(".WAVE ", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    usesTempDir = true;
                    Directory.CreateDirectory(tempDir);
                    string dryInputWav = Path.Combine(tempDir, "my-dry-guitar.wav");
                    string reampOutWav = Path.Combine(tempDir, "my-tube-reamp-stereo.wav");
                    WriteTestToneWav(dryInputWav, sampleRate: 22050, durationSeconds: 0.05, frequencyHz: 440.0);

                    netlist = netlist
                        .Replace("\"my-dry-guitar.wav\"", $"\"{dryInputWav}\"")
                        .Replace("\"my-tube-reamp-stereo.wav\"", $"\"{reampOutWav}\"")
                        .Replace(".TRAN 22u 2 0 22u", ".TRAN 45u 30m 0 45u")
                        .Replace(" 44100 ", " 22050 ");
                }

                SpiceCompilationResult result = SpiceCompiler.CompileText(netlist);
                string compileMsg = $"{fileName} snippet #{snippetIndex} ({title}) failed to compile:{Environment.NewLine}" +
                    string.Join(Environment.NewLine, result.Diagnostics);
                Assert.True(result.Success, compileMsg);
                Assert.NotNull(result.Model);
                Assert.NotEmpty(result.Model.Simulations);

                SpiceSimulationTestHelper.RunSimulations(result.Model);

                foreach (var group in result.Model.Measurements.Values)
                {
                    foreach (var m in group)
                    {
                        Assert.True(
                            m.Success,
                            $"{fileName} snippet #{snippetIndex} ({title}) measurement '{m.Name}' failed.");
                    }
                }

                foreach (var four in result.Model.FourierAnalyses)
                {
                    Assert.True(
                        four.Success,
                        $"{fileName} snippet #{snippetIndex} ({title}) .FOUR failed: {four.ErrorMessage}");
                }

                this.output.WriteLine("PASS: {0} #{1} — {2}", fileName, snippetIndex, title);
            }
            finally
            {
                if (usesTempDir && Directory.Exists(tempDir))
                {
                    Directory.Delete(tempDir, true);
                }
            }
        }

        [Fact]
        public void JuniorGuideCSharpQuickstarts_MatchDocumentedOutputs()
        {
            var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

            // Lab 5 Quickstart: Cc strips +172 V DC -> 0.000 V DC at Stage 2 grid
            {
                var c = new Circuit(
                    new VoltageSource("VB", "b", "0", 250.0),
                    new Resistor("RP1", "b", "p1", 100_000.0),
                    new VoltageSource("VG1", "g1", "0", -1.5),
                    new Capacitor("CC", "p1", "g2", 47e-9),
                    new Resistor("RG2", "g2", "0", 470_000.0));
                analog.AddEcc83(c, "X1", "p1", "g1", "0");

                var op = new OP("op");
                var vp1 = new RealVoltageExport(op, "p1");
                var vg2 = new RealVoltageExport(op, "g2");
                double vBefore = 0, vAfter = 999;
                foreach (int code in op.Run(c))
                {
                    vBefore = vp1.Value;
                    vAfter = vg2.Value;
                }

                Assert.InRange(vBefore, 165.0, 180.0);
                Assert.InRange(vAfter, -1e-6, 1e-6);
            }

            // Lab 7 Quickstart: Cathodyne phase splitter produces exact equal/opposite 0.971x outputs
            {
                var c = new Circuit(
                    new VoltageSource("VB", "b", "0", 250.0),
                    new Resistor("RP", "b", "p", 56_000.0),
                    new Resistor("RK", "k", "0", 56_000.0),
                    new VoltageSource("VIN", "g", "0", 60.0).SetParameter("acmag", 1.0));
                analog.AddEcc83(c, "X1", "p", "g", "k");

                var ac = new AC("ac", new LinearSweep(1000.0, 1000.0, 1));
                var vp = new ComplexVoltageExport(ac, "p");
                var vk = new ComplexVoltageExport(ac, "k");
                double gA = 0, gB = 0, phaseDiff = 0;
                foreach (int code in ac.Run(c))
                {
                    gA = vk.Value.Magnitude;
                    gB = vp.Value.Magnitude;
                    phaseDiff = Math.Abs((vp.Value.Phase - vk.Value.Phase) * 180.0 / Math.PI);
                }

                Assert.InRange(gA, 0.96, 0.985);
                Assert.InRange(gB, 0.96, 0.985);
                Assert.True(Math.Abs(gA - gB) < 0.005, $"Expected balanced Cathodyne outputs, got {gA:F4} vs {gB:F4}.");
                Assert.InRange(phaseDiff, 179.0, 181.0);
            }

            // Lab 10 Quickstart: EL34 SOA smoke detector check (~17 W = 68% of 25 W max)
            {
                var c = new Circuit(
                    new VoltageSource("VP", "p", "0", 350.0),
                    new VoltageSource("VG2", "g2", "0", 250.0),
                    new VoltageSource("VG1", "g1", "0", -18.8));
                analog.AddEl34(c, "X1", "p", "g2", "g1", "0");

                var op = new OP("op");
                var vp = new RealVoltageExport(op, "p");
                var ip = new RealPropertyExport(op, "VP", "i");
                double plateWatts = 0;
                foreach (int code in op.Run(c))
                {
                    plateWatts = vp.Value * (-ip.Value);
                }

                Assert.InRange(plateWatts, 15.0, 19.0);
            }

            // Lab 12 Quickstart: Breakpoint-free in-memory Wave + FixedTrapezoidal at 48 kHz
            {
                const int sampleRate = 48000;
                var drySamples = new double[480];
                for (int i = 0; i < drySamples.Length; i++)
                {
                    drySamples[i] = 0.25 * Math.Sin(2.0 * Math.PI * 1000.0 * i / sampleRate);
                }

                var c = new Circuit(
                    new VoltageSource("VB", "b", "0", 250.0),
                    new VoltageSource("VIN", "in", "0", new SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Waveforms.Wave.Wave(drySamples, sampleRate)),
                    new Resistor("RP", "b", "p", 100_000.0),
                    new Resistor("RK", "k", "0", 1_500.0),
                    new Capacitor("CK", "k", "0", 22e-6));
                analog.AddEcc83(c, "X1", "p", "in", "k");

                var tran = new Transient("tran", new SpiceSharp.Simulations.IntegrationMethods.FixedTrapezoidal { Step = 1.0 / sampleRate, StopTime = 0.010 });
                var vPlate = new RealVoltageExport(tran, "p");
                int steps = 0;
                double finalVp = double.NaN;
                foreach (int code in tran.Run(c, Simulation.Exports))
                {
                    steps++;
                    finalVp = vPlate.Value;
                }

                Assert.InRange(steps, 481, 483); // DC + 480 uniform steps + final StopTime endpoint (zero PWL sub-steps!)
                Assert.InRange(finalVp, 140.0, 185.0);
            }

            // Lab 13 Quickstart: UseCustomComponents() compiles ECC83 netlist to single native KorenTriode
            {
                string libPath = FindStandardAnalogLib();
                var options = new SpiceCompileOptions
                {
                    ConfigureReader = reader => reader.UseCustomComponents(),
                };
                var res = SpiceCompiler.CompileText(
                    string.Join(
                        Environment.NewLine,
                        "Native KorenTriode ECC83 Operating Point",
                        $".INCLUDE \"{libPath}\"",
                        "VB b 0 250",
                        "RP b p 100k",
                        "VG g 0 -1.5",
                        "X1 p g 0 ECC83",
                        ".OP",
                        ".MEAS OP v_plate FIND V(p) AT=0",
                        ".END"),
                    options);

                Assert.True(res.Success, string.Join(Environment.NewLine, res.Diagnostics));
                SpiceSimulationTestHelper.RunSimulations(res.Model);
                Assert.Single(res.Model.Circuit.OfType<KorenTriode>());
                Assert.Equal(4, res.Model.Circuit.Count); // VB, RP, VG, X1.XSECTION
                Assert.InRange(res.Model.Measurements["v_plate"][0].Value, 165.0, 180.0);
            }

            // Lab 18 Quickstart: SLO 39 kOhm Cold-Clipper shifts ECC83 idle V(p3) near 300 V cutoff rail vs 1.5 kOhm hot stage
            {
                double SolvePlate(double rk, out double vkOut)
                {
                    var ckt = new Circuit(
                        new VoltageSource("VB", "b", "0", 300.0),
                        new Resistor("RP3", "b", "p3", 100_000.0),
                        new Resistor("RG3", "g3", "0", 470_000.0),
                        new Resistor("RK3", "k3", "0", rk));
                    analog.AddEcc83(ckt, "X3", "p3", "g3", "k3");

                    var op = new OP("op");
                    var vp = new RealVoltageExport(op, "p3");
                    var vk = new RealVoltageExport(op, "k3");
                    double vPlate = 0, vCath = 0;
                    foreach (int _ in op.Run(ckt))
                    {
                        vPlate = vp.Value;
                        vCath = vk.Value;
                    }

                    vkOut = vCath;
                    return vPlate;
                }

                double vpHot = SolvePlate(1_500.0, out double vkHot);
                double vpCold = SolvePlate(39_000.0, out double vkCold);
                Assert.InRange(vpHot, 175.0, 200.0);
                Assert.InRange(vpCold, 286.0, 297.0);
                Assert.True(vkCold > vkHot + 1.2, $"Expected 39k cold-clipper cathode ({vkCold:F2} V) well above 1.5k ({vkHot:F2} V).");
            }

            // Lab 19 Quickstart: Interleaved OPT (15 mH leakage) keeps 20 kHz flat vs un-interleaved (300 mH leakage)
            {
                double Measure20kDropDb(double lLeak)
                {
                    var ckt = new Circuit(
                        new VoltageSource("VIN", "in", "0", 0.0).SetParameter("acmag", 1.0),
                        new Resistor("RS", "in", "p_dcr", 2_500.0),
                        new Resistor("RPRI", "p_dcr", "p_leak", 120.0),
                        new Inductor("LLEAK", "p_leak", "pri", lLeak),
                        new Capacitor("CW", "pri", "0", 250e-12),
                        new Inductor("LPRI", "pri", "0", 20.0),
                        new Inductor("LSEC", "sec", "0", 20.0 / 650.0),
                        new MutualInductance("K1", "LPRI", "LSEC", 0.9999),
                        new Resistor("RSEC", "sec", "spk", 0.25),
                        new Resistor("RSPK", "spk", "0", 8.0));

                    var ac = new AC("ac", new DecadeSweep(10.0, 200_000.0, 20));
                    var vSpk = new ComplexVoltageExport(ac, "spk");
                    double mag1k = 0, mag20k = 0;
                    foreach (int code in ac.Run(ckt))
                    {
                        if (Math.Abs(ac.Frequency - 1000.0) < 60.0)
                        {
                            mag1k = vSpk.Value.Magnitude;
                        }

                        if (Math.Abs(ac.Frequency - 20_000.0) < 1200.0)
                        {
                            mag20k = vSpk.Value.Magnitude;
                        }
                    }

                    return 20.0 * Math.Log10(mag20k / mag1k);
                }

                double dropUninterleaved = Measure20kDropDb(0.300);
                double dropInterleaved = Measure20kDropDb(0.015);
                Assert.True(dropUninterleaved < -12.0, $"Expected severe 20 kHz roll-off with 300 mH leakage, got {dropUninterleaved:F2} dB.");
                Assert.True(dropInterleaved > -1.0, $"Expected flat 20 kHz with 15 mH interleaved leakage, got {dropInterleaved:F2} dB.");
            }
        }

        [Fact]
        public void AllNineteenJuniorLabs_HaveMatchingGuidesInteractiveHtmlAndSvgFigures()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles", "tubes");
            string interactiveDir = FindRepoDirectory("src", "docs", "interactive");
            string figuresDir = FindRepoDirectory("src", "docs", "figures");

            (string guide, string html, string svg)[] allLabs =
            {
                ("tube-self-bias-junior-guide.md", "tube-self-bias-lab.html", "tube-lab-self-bias-plot.svg"),
                ("tube-push-pull-junior-guide.md", "tube-push-pull-lab.html", "tube-lab-push-pull-plot.svg"),
                ("tube-transformer-junior-guide.md", "tube-transformer-lab.html", "tube-lab-transformer-plot.svg"),
                ("tube-guitar-overdrive-junior-guide.md", "tube-guitar-overdrive-lab.html", "tube-lab-overdrive-tone-plot.svg"),
                ("tube-coupling-bandwidth-junior-guide.md", "tube-coupling-bandwidth-lab.html", "tube-lab-coupling-bandwidth-plot.svg"),
                ("tube-nfb-damping-junior-guide.md", "tube-nfb-damping-lab.html", "tube-lab-nfb-damping-plot.svg"),
                ("tube-phase-splitter-junior-guide.md", "tube-phase-splitter-lab.html", "tube-lab-phase-splitter-plot.svg"),
                ("tube-power-supply-sag-junior-guide.md", "tube-power-supply-sag-lab.html", "tube-lab-power-supply-plot.svg"),
                ("tube-volume-bright-cap-junior-guide.md", "tube-volume-bright-cap-lab.html", "tube-lab-volume-bright-plot.svg"),
                ("tube-soa-dissipation-junior-guide.md", "tube-soa-dissipation-lab.html", "tube-lab-soa-dissipation-plot.svg"),
                ("tube-riaa-phono-junior-guide.md", "tube-riaa-phono-lab.html", "tube-lab-riaa-phono-plot.svg"),
                ("tube-realtime-tran-junior-guide.md", "tube-realtime-tran-lab.html", "tube-lab-realtime-tran-plot.svg"),
                ("tube-newton-koren-junior-guide.md", "tube-newton-koren-lab.html", "tube-lab-newton-koren-plot.svg"),
                ("tube-blocking-distortion-junior-guide.md", "tube-blocking-distortion-lab.html", "tube-lab-blocking-distortion-plot.svg"),
                ("tube-aliasing-oversampling-junior-guide.md", "tube-aliasing-oversampling-lab.html", "tube-lab-aliasing-oversampling-plot.svg"),
                ("tube-schur-mna-junior-guide.md", "tube-schur-mna-lab.html", "tube-lab-schur-mna-plot.svg"),
                ("tube-ultralinear-srpp-junior-guide.md", "tube-ultralinear-srpp-lab.html", "tube-lab-ultralinear-srpp-plot.svg"),
                ("tube-cold-clipper-pre-eq-junior-guide.md", "tube-cold-clipper-pre-eq-lab.html", "tube-lab-cold-clipper-pre-eq-plot.svg"),
                ("tube-output-power-transformer-junior-guide.md", "tube-output-power-transformer-lab.html", "tube-lab-output-power-transformer-plot.svg"),
            };

            string hubContent = File.ReadAllText(Path.Combine(articlesDir, "tube-circuits-junior-labs.md"));

            foreach (var (guide, html, svg) in allLabs)
            {
                string diagramSvg = svg.Replace("-plot.svg", "-diagram.svg", StringComparison.Ordinal);
                string guidePath = Path.Combine(articlesDir, guide);
                string htmlPath = Path.Combine(interactiveDir, html);
                string svgPath = Path.Combine(figuresDir, svg);
                string diagramPath = Path.Combine(figuresDir, diagramSvg);

                Assert.True(File.Exists(guidePath), $"Missing junior guide: {guidePath}");
                Assert.True(File.Exists(htmlPath), $"Missing interactive HTML lab: {htmlPath}");
                Assert.True(File.Exists(svgPath), $"Missing SVG plot: {svgPath}");
                Assert.True(File.Exists(diagramPath), $"Missing SVG diagram: {diagramPath}");
                Assert.True(new FileInfo(htmlPath).Length > 8000, $"Interactive HTML lab unexpectedly small: {html}");
                Assert.True(new FileInfo(svgPath).Length > 5000, $"SVG plot unexpectedly small: {svg}");
                Assert.True(new FileInfo(diagramPath).Length > 2000, $"SVG diagram unexpectedly small: {diagramSvg}");

                string guideText = File.ReadAllText(guidePath);
                string htmlText = File.ReadAllText(htmlPath);
                Assert.Contains("## First experiment", guideText);
                Assert.Contains("## Check your understanding", guideText);
                Assert.Contains("**Expected result**", guideText);
                Assert.DoesNotContain("SAFE!", guideText);
                Assert.Contains(html, guideText);
                Assert.Contains(svg, guideText);
                Assert.Contains(diagramSvg, guideText);
                Assert.Contains(guide, htmlText);
                Assert.Contains(guide, hubContent);
                Assert.Contains(html, hubContent);
                Assert.Contains(svg, hubContent);
            }

            (string article, string extraSvg)[] extraTubeFigures =
            {
                ("tube-circuits-junior-labs.md", "tube-amp-master-map-diagram.svg"),
                ("tube-audio-wave-lab.md", "tube-audio-wave-pipeline-diagram.svg"),
                ("triode-junior-guide.md", "triode-circuits-schematic-diagram.svg"),
                ("pentode-junior-guide.md", "pentode-three-modes-diagram.svg"),
                ("tube-push-pull-junior-guide.md", "tube-lab-push-pull-waveforms-diagram.svg"),
                ("tube-guitar-overdrive-junior-guide.md", "tube-lab-guitar-rig-signal-flow-diagram.svg"),
                ("tube-power-supply-sag-junior-guide.md", "tube-lab-power-supply-sag-comparison-plot.svg"),
                ("tube-soa-dissipation-junior-guide.md", "tube-lab-soa-thermal-diagram.svg"),
                ("tube-riaa-phono-junior-guide.md", "tube-lab-riaa-eq-curve-diagram.svg"),
                ("tube-output-power-transformer-junior-guide.md", "tube-lab-output-power-transformer-anatomy-diagram.svg"),
            };

            foreach (var (article, extraSvg) in extraTubeFigures)
            {
                string extraPath = Path.Combine(figuresDir, extraSvg);
                Assert.True(File.Exists(extraPath), $"Missing extra tube figure: {extraPath}");
                Assert.True(new FileInfo(extraPath).Length > 2000, $"Extra tube figure unexpectedly small: {extraSvg}");
                Assert.Contains(extraSvg, File.ReadAllText(Path.Combine(articlesDir, article)));
            }
        }

        [Fact]
        public void TubeDocumentation_HasNoBrokenLinksOrStaleStudioPaths()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles", "tubes");
            var linkRegex = new Regex(@"\[[^\]]+\]\(([^)#]+)(?:#[^)]*)?\)", RegexOptions.Compiled);

            foreach (string fileName in TubeArticleFiles)
            {
                string filePath = Path.Combine(articlesDir, fileName);
                Assert.True(File.Exists(filePath), $"Missing tube doc article: {filePath}");

                string markdown = File.ReadAllText(filePath);
                Assert.DoesNotContain("tools/tube-audio-studio", markdown, StringComparison.OrdinalIgnoreCase);

                foreach (Match match in linkRegex.Matches(markdown))
                {
                    string target = match.Groups[1].Value.Trim();
                    if (target.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                        target.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                        target.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    Assert.False(
                        target.StartsWith("file:///", StringComparison.OrdinalIgnoreCase),
                        $"{fileName} contains non-portable file:/// link: {target}");

                    string resolved = Path.GetFullPath(Path.Combine(articlesDir, target));
                    Assert.True(
                        File.Exists(resolved) || Directory.Exists(resolved),
                        $"{fileName} contains broken relative link '{target}' (resolved: {resolved}).");
                }
            }
        }

        private static void WriteTestToneWav(string path, int sampleRate, double durationSeconds, double frequencyHz)
        {
            int sampleCount = (int)(sampleRate * durationSeconds);
            int dataBytes = sampleCount * 2; // 16-bit mono
            using var fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            using var bw = new BinaryWriter(fs, Encoding.ASCII);
            bw.Write(Encoding.ASCII.GetBytes("RIFF"));
            bw.Write(36 + dataBytes);
            bw.Write(Encoding.ASCII.GetBytes("WAVE"));
            bw.Write(Encoding.ASCII.GetBytes("fmt "));
            bw.Write(16);
            bw.Write((short)1); // PCM
            bw.Write((short)1); // Mono
            bw.Write(sampleRate);
            bw.Write(sampleRate * 2);
            bw.Write((short)2);
            bw.Write((short)16);
            bw.Write(Encoding.ASCII.GetBytes("data"));
            bw.Write(dataBytes);
            for (int i = 0; i < sampleCount; i++)
            {
                double val = 0.7 * Math.Sin(2.0 * Math.PI * frequencyHz * i / sampleRate);
                bw.Write((short)Math.Round(val * 32767.0));
            }
        }

        private static string FindRepoDirectory(params string[] segments)
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                string candidate = Path.Combine(directory.FullName, Path.Combine(segments));
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }

            throw new DirectoryNotFoundException("Could not locate repository directory: " + Path.Combine(segments));
        }

        private static string FindStandardAnalogLib()
        {
            string dir = FindRepoDirectory("src", "SpiceSharpParser.CustomComponents", "Analog", "Netlists");
            return Path.Combine(dir, "standard-analog.lib");
        }
    }
}
