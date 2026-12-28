using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;
using SpiceSharpParser.ModelReaders.Netlist.Spice;
using SpiceSharpParser.Testing;
using Xunit;
using Xunit.Abstractions;

namespace SpiceSharpParser.Tests.CustomComponents
{
    public class PowerTubesJuniorGuideTests
    {
        private const string GuideFile = "power-tubes-junior-guide.md";
        private readonly ITestOutputHelper output;

        public PowerTubesJuniorGuideTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        public static IEnumerable<object[]> GuideSpiceSnippets
        {
            get
            {
                string articlesDir = FindRepoDirectory("src", "docs", "articles");
                string markdown = File.ReadAllText(Path.Combine(articlesDir, GuideFile));
                var fenceRegex = new Regex(@"```spice\r?\n(.*?)```", RegexOptions.Singleline);
                int index = 0;
                foreach (Match match in fenceRegex.Matches(markdown))
                {
                    index++;
                    string snippet = match.Groups[1].Value.Trim();
                    if (snippet.IndexOf(".END", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        string title = snippet.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];
                        yield return new object[] { index, title, snippet };
                    }
                }
            }
        }

        [Theory]
        [MemberData(nameof(GuideSpiceSnippets))]
        public void PowerTubeGuideSpiceSnippet_CompilesRunsAndMeasuresCleanly(
            int snippetIndex,
            string title,
            string netlist)
        {
            string libPath = FindRepoFile(
                "src",
                "SpiceSharpParser.CustomComponents",
                "Analog",
                "Netlists",
                "standard-analog.lib");
            netlist = Regex.Replace(
                netlist,
                @"\.INCLUDE\s+""standard-analog\.lib""",
                $".INCLUDE \"{libPath}\"",
                RegexOptions.IgnoreCase);

            SpiceCompilationResult result = SpiceCompiler.CompileText(netlist);
            string compileMsg = $"Snippet #{snippetIndex} ({title}) failed to compile:{Environment.NewLine}" +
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
                        $"Snippet #{snippetIndex} ({title}) measurement '{m.Name}' failed.");
                    Assert.False(double.IsNaN(m.Value) || double.IsInfinity(m.Value));
                    output.WriteLine($"[Snippet #{snippetIndex}] {m.SimulationName} | {m.Name} = {m.Value:G6}");
                }
            }

            foreach (var report in result.Model.FourierAnalyses)
            {
                Assert.True(report.Success, $"Snippet #{snippetIndex} Fourier analysis failed: {report.ErrorMessage}");
                output.WriteLine($"[Snippet #{snippetIndex}] FOUR {report.SignalName}: THD = {report.TotalHarmonicDistortionPercent:F4}%");
            }
        }

        [Fact]
        public void TriodeAndPentodeOperatingPoints_MatchDocumentedNumbers()
        {
            var triode = RunSnippetByTitle("Power triode vs small-signal triode operating point");
            Assert.InRange(Value(triode, "ecc83_ma"), 2.05, 2.20);
            Assert.InRange(Value(triode, "ecc83_watts"), 0.50, 0.56);
            Assert.InRange(Value(triode, "p300b_ma"), 58.5, 60.0);
            Assert.InRange(Value(triode, "p300b_watts"), 17.2, 18.3);

            var pentode = RunSnippetByTitle("EL34 power pentode operating point and screen heat");
            Assert.InRange(Value(pentode, "plate_ma"), 81.5, 84.5);
            Assert.InRange(Value(pentode, "screen_ma"), 11.8, 13.0);
            Assert.InRange(Value(pentode, "screen_share_pct"), 12.2, 13.6);
            Assert.InRange(Value(pentode, "plate_watts"), 20.0, 21.5);
            Assert.InRange(Value(pentode, "screen_watts"), 2.8, 3.4);
        }

        [Fact]
        public void PentodeKeepsConductingWhileTriodeStrapAtLowPlateIsCutOff()
        {
            var low = RunSnippetByTitle("EL34 pentode vs triode-strapped when plate sags to 100 V");
            double pentodePlate = Value(low, "pentode_plate_ma");
            double pentodeScreen = Value(low, "pentode_screen_ma");
            double triodeStrappedTotal = Value(low, "triodestrap_total_ma");

            output.WriteLine($"Pentode at 100 V plate: Ip={pentodePlate:F2} mA, Ig2={pentodeScreen:F2} mA; triode-strapped total={triodeStrappedTotal:F4} mA");
            Assert.InRange(pentodePlate, 75.0, 79.0);
            Assert.InRange(pentodeScreen, 14.0, 15.5);
            Assert.InRange(triodeStrappedTotal, 0.0, 0.2);
            Assert.True(pentodePlate > triodeStrappedTotal * 100.0);
        }

        [Fact]
        public void SingleEnded300BStage_BiasesCleanlyAndMakesWarmH2DominantPower()
        {
            var result = RunSnippetByTitle("Single-ended 300B power triode output stage (3.5 kOhm : 8 Ohm OPT)");

            Assert.InRange(Value(result, "plate_bias"), 295.0, 307.0);
            Assert.InRange(Value(result, "cathode_bias"), 57.0, 65.0);
            Assert.InRange(Value(result, "plate_ma"), 58.0, 64.0);
            Assert.InRange(Value(result, "plate_watts"), 17.0, 20.0);
            Assert.InRange(Value(result, "spk_pp"), 11.5, 16.0);
            Assert.InRange(Value(result, "spk_rms"), 4.0, 5.8);
            Assert.InRange(Value(result, "spk_watts"), 2.2, 3.8);

            var four = Assert.Single(result.FourierAnalyses);
            Assert.True(four.Success, four.ErrorMessage);
            var harmonics = four.Harmonics.ToDictionary(h => h.HarmonicNumber);
            double h2 = harmonics[2].NormalizedMagnitude * 100.0;
            double h3 = harmonics[3].NormalizedMagnitude * 100.0;
            output.WriteLine($"300B SET Lab: {Value(result, "spk_watts"):F2} W, THD={four.TotalHarmonicDistortionPercent:F2}%, H2={h2:F2}%, H3={h3:F2}%");

            Assert.InRange(four.TotalHarmonicDistortionPercent, 3.0, 5.5);
            Assert.InRange(h2, 3.2, 5.0);
            Assert.InRange(h3, 0.3, 1.0);
            Assert.True(h2 > h3 * 4.0, $"Expected H2-dominant SET spectrum, got H2={h2:F3}%, H3={h3:F3}%.");
        }

        [Fact]
        public void CSharpQuickstart_MatchesDocumented300BIdlePoint()
        {
            var analog = AnalogSubcircuitLibrary.LoadBuiltIn();
            var circuit = new Circuit(
                new VoltageSource("VP", "p", "0", 300.0),
                new VoltageSource("VG", "g", "0", -61.0));
            analog.Add300B(circuit, "X1", "p", "g", "0");

            var op = new OP("op");
            var vp = new RealVoltageExport(op, "p");
            var ip = new RealPropertyExport(op, "VP", "i");
            double current = 0;
            double watts = 0;
            foreach (int _ in op.Run(circuit))
            {
                current = -ip.Value;
                watts = vp.Value * current;
            }

            output.WriteLine($"C# 300B quickstart: Ip={current * 1000:F2} mA, Pd={watts:F2} W");
            Assert.InRange(current * 1000.0, 58.5, 60.0);
            Assert.InRange(watts, 17.2, 18.3);
        }

        [Fact]
        public void InteractiveWorkbenchAndFigures_ArePresentAndWiredToGuide()
        {
            string htmlPath = FindRepoFile("src", "docs", "interactive", "power-tubes-junior-lab.html");
            string html = File.ReadAllText(htmlPath);
            Assert.Contains("power-tubes-junior-guide.md", html, StringComparison.Ordinal);
            Assert.Contains("function evalTriode", html, StringComparison.Ordinal);
            Assert.Contains("function evalPentode", html, StringComparison.Ordinal);
            Assert.Contains("function computeStageResult", html, StringComparison.Ordinal);
            Assert.Contains("data-amp=\"pp\"", html, StringComparison.Ordinal);
            Assert.Contains("data-tube=\"300B\"", html, StringComparison.Ordinal);
            Assert.Contains("data-tube=\"EL34\"", html, StringComparison.Ordinal);
            Assert.Contains("data-preset=\"kt88\"", html, StringComparison.Ordinal);
            Assert.DoesNotContain("toFixed?.", html, StringComparison.Ordinal);

            string figuresDir = FindRepoDirectory("src", "docs", "figures");
            Assert.True(File.Exists(Path.Combine(figuresDir, "power-tubes-story-diagram.svg")));
            Assert.True(File.Exists(Path.Combine(figuresDir, "power-tubes-loadline-plot.svg")));
        }

        private static SpiceSharpModel RunSnippetByTitle(string expectedTitle)
        {
            var snippets = GuideSpiceSnippets.Cast<object[]>().ToList();
            object[] match = snippets.Single(s => string.Equals((string)s[1], expectedTitle, StringComparison.Ordinal));
            string netlist = (string)match[2];
            string libPath = FindRepoFile(
                "src",
                "SpiceSharpParser.CustomComponents",
                "Analog",
                "Netlists",
                "standard-analog.lib");
            netlist = Regex.Replace(
                netlist,
                @"\.INCLUDE\s+""standard-analog\.lib""",
                $".INCLUDE \"{libPath}\"",
                RegexOptions.IgnoreCase);

            SpiceCompilationResult result = SpiceCompiler.CompileText(netlist);
            Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
            SpiceSimulationTestHelper.RunSimulations(result.Model);
            return result.Model;
        }

        private static double Value(SpiceSharpModel model, string measurementName)
        {
            return SpiceNetlistAssertions.AssertMeasurementSuccess(model, measurementName).Value;
        }

        private static string FindRepoFile(params string[] segments)
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                string candidate = Path.Combine(new[] { directory.FullName }.Concat(segments).ToArray());
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }

            throw new FileNotFoundException("Could not locate repository file.", string.Join("/", segments));
        }

        private static string FindRepoDirectory(params string[] segments)
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                string candidate = Path.Combine(new[] { directory.FullName }.Concat(segments).ToArray());
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }

            throw new DirectoryNotFoundException($"Could not locate repository directory: {string.Join("/", segments)}");
        }
    }
}
