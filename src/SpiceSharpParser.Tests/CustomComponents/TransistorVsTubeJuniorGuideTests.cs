using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SpiceSharpParser.Common;
using SpiceSharpParser.Testing;
using Xunit;

namespace SpiceSharpParser.Tests.CustomComponents
{
    public class TransistorVsTubeJuniorGuideTests
    {
        private const string GuideFile = "transistor-vs-tube-audio-junior-guide.md";
        private const string HtmlFile = "transistor-vs-tube-audio-lab.html";
        private const string DiagramFile = "transistor-vs-tube-architecture-diagram.svg";
        private const string PlotFile = "transistor-vs-tube-physics-plot.svg";
        private const string WaveformPlotFile = "transistor-vs-tube-transfer-waveforms-plot.svg";

        private readonly ITestOutputHelper output;

        public TransistorVsTubeJuniorGuideTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        public static IEnumerable<object[]> GuideSpiceSnippets
        {
            get
            {
                string articlesDir = FindRepoDirectory("src", "docs", "articles", "audio");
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
        public void TransistorVsTubeSpiceSnippet_CompilesRunsAndMeasuresCleanly(
            int snippetIndex,
            string title,
            string rawSnippet)
        {
            string netlist = ResolveStandardAnalogLib(rawSnippet);
            var result = SpiceCompiler.CompileText(netlist);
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
                output.WriteLine($"[Snippet #{snippetIndex}] FOUR {report.SignalName}: THD = {report.TotalHarmonicDistortionPercent:F3}%");
            }
        }

        [Fact]
        public void HeadToHeadClipping_TubeAndJfetFavorEvenH2WhileBrickWallProducesOddHarmonics()
        {
            string snippet = ResolveStandardAnalogLib(GetSnippetByTitle("Head-to-Head Overdrive"));
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            var tubeF = result.Model.FourierAnalyses.Single(f => f.SignalName.Contains("out_tube", StringComparison.OrdinalIgnoreCase));
            var jfetF = result.Model.FourierAnalyses.Single(f => f.SignalName.Contains("out_jfet", StringComparison.OrdinalIgnoreCase));
            var ssF = result.Model.FourierAnalyses.Single(f => f.SignalName.Contains("out_ss", StringComparison.OrdinalIgnoreCase));

            static double HarmonicRatio(SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Fourier.FourierAnalysisResult r, int n)
            {
                double h1 = r.Harmonics.Single(h => h.HarmonicNumber == 1).Magnitude;
                double hn = r.Harmonics.Single(h => h.HarmonicNumber == n).Magnitude;
                return (hn / h1) * 100.0;
            }

            double tubeH2 = HarmonicRatio(tubeF, 2), tubeH5 = HarmonicRatio(tubeF, 5);
            double jfetH2 = HarmonicRatio(jfetF, 2), jfetH5 = HarmonicRatio(jfetF, 5);
            double ssH2 = HarmonicRatio(ssF, 2), ssH3 = HarmonicRatio(ssF, 3), ssH5 = HarmonicRatio(ssF, 5);

            output.WriteLine($"Tube: H2={tubeH2:F2}%, H5={tubeH5:F2}%, THD={tubeF.TotalHarmonicDistortionPercent:F2}%");
            output.WriteLine($"JFET: H2={jfetH2:F2}%, H5={jfetH5:F2}%, THD={jfetF.TotalHarmonicDistortionPercent:F2}%");
            output.WriteLine($"SS Brick-Wall: H2={ssH2:F2}%, H3={ssH3:F2}%, H5={ssH5:F2}%, THD={ssF.TotalHarmonicDistortionPercent:F2}%");

            Assert.True(tubeH2 > tubeH5 * 2.0, "Tube soft clipping should favor even H2 strongly over high odd H5");
            Assert.True(jfetH2 > jfetH5 * 3.0, "JFET square-law clipping should favor warm even H2 over H5");
            Assert.True(ssH3 > ssH2 * 5.0 && ssH5 > 2.0, "Symmetric brick-wall rail clipping should produce dominant odd H3 & H5 with near-zero H2");
        }

        [Fact]
        public void SpeakerDampingVoicing_TubeLifts65HzResonanceWhileTransistorStaysFlat()
        {
            string snippet = GetSnippetByTitle("Clean Speaker Damping Test");
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            double ss400 = result.Model.Measurements["ss_400hz"].Single().Value;
            double ss65 = result.Model.Measurements["ss_65hz"].Single().Value;
            double tb400 = result.Model.Measurements["tb_400hz"].Single().Value;
            double tb65 = result.Model.Measurements["tb_65hz"].Single().Value;

            double ssBoostDb = 20.0 * Math.Log10(ss65 / ss400);
            double tbBoostDb = 20.0 * Math.Log10(tb65 / tb400);
            output.WriteLine($"65 Hz Bass Voicing: Transistor DF=160 -> {ssBoostDb:+0.00} dB | Tube DF=3.2 -> {tbBoostDb:+0.00} dB");

            Assert.InRange(ssBoostDb, -0.1, 0.15);
            Assert.True(tbBoostDb > 1.5, $"Expected Tube DF=3.2 to lift 65 Hz resonance by >1.5 dB, got {tbBoostDb:F2} dB");
        }

        [Fact]
        public void HybridAmp_TubePreampDrives8OhmSpeakerDirectlyViaTransistorBuffer()
        {
            string snippet = ResolveStandardAnalogLib(GetSnippetByTitle("Hybrid Amplifier"));
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            double vrms = result.Model.Measurements["spk_vrms"].Single().Value;
            double vpp = result.Model.Measurements["spk_pp"].Single().Value;
            double powerW = (vrms * vrms) / 8.0;
            output.WriteLine($"Hybrid Amp into 8 Ohm (NO OPT!): Vrms={vrms:F2} V, Vpp={vpp:F2} V, Power={powerW:F2} W");

            Assert.True(vrms > 2.5, $"Expected Hybrid Amp to drive >2.5 Vrms into 8 Ohm directly, got {vrms:F2} V");
        }

        [Fact]
        public void TransistorVsTubeArtifactsAndLinks_ExistAndResolveCleanly()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles", "audio");
            string interactiveDir = FindRepoDirectory("src", "docs", "interactive");
            string figuresDir = FindRepoDirectory("src", "docs", "figures");

            string guidePath = Path.Combine(articlesDir, GuideFile);
            string htmlPath = Path.Combine(interactiveDir, HtmlFile);
            Assert.True(File.Exists(guidePath));
            Assert.True(File.Exists(htmlPath));
            Assert.True(new FileInfo(htmlPath).Length > 10000);

            string guideText = File.ReadAllText(guidePath);
            string htmlText = File.ReadAllText(htmlPath);
            Assert.Contains(HtmlFile, guideText);
            Assert.Contains(GuideFile, htmlText);

            foreach (string fig in new[] { DiagramFile, PlotFile, WaveformPlotFile })
            {
                string figPath = Path.Combine(figuresDir, fig);
                Assert.True(File.Exists(figPath), $"Missing figure: {figPath}");
                Assert.True(new FileInfo(figPath).Length > 2000, $"Figure unexpectedly small: {fig}");
                Assert.Contains(fig, guideText);
            }

            var linkRegex = new Regex(@"\[[^\]]+\]\(([^)#]+)(?:#[^)]*)?\)", RegexOptions.Compiled);
            foreach (Match match in linkRegex.Matches(guideText))
            {
                string target = match.Groups[1].Value.Trim();
                if (target.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    target.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                Assert.False(target.StartsWith("file:///", StringComparison.OrdinalIgnoreCase));
                string resolved = Path.GetFullPath(Path.Combine(articlesDir, target));
                Assert.True(
                    File.Exists(resolved) || Directory.Exists(resolved),
                    $"Broken relative link '{target}' in {GuideFile} (resolved: {resolved}).");
            }
        }

        [Fact]
        public void QuickstartDampingNetlist_ExecutesViaCommonExtensionAndReturnsExpectedBoost()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles", "audio");
            string guideText = File.ReadAllText(Path.Combine(articlesDir, GuideFile));
            Assert.Contains("using SpiceSharpParser.Common;", guideText);
            Assert.Contains("## Key ideas", guideText);
            Assert.Contains("## Reading the plots", guideText);
            Assert.Contains("## Check your understanding", guideText);
            Assert.Contains("diode rail clamp", guideText);
            Assert.Contains("different input amplitudes, bias points and loads", guideText);
            Assert.Contains("+2.15 dB", guideText);
            Assert.Contains("D_TOP out_ss vp_c DCLAMP", GetSnippetByTitle("Head-to-Head Overdrive"));

            const string netlist = """
                Damping Factor Speaker Voicing Check
                VIN src 0 DC 0 AC 1
                RZ_SS src spk_ss 0.05
                RE_SS spk_ss n1_ss 6.4
                LVC_SS n1_ss n2_ss 0.6m
                RM_SS n2_ss 0 24
                LM_SS n2_ss 0 18m
                CM_SS n2_ss 0 333u
                RZ_TB src spk_tb 2.5
                RE_TB spk_tb n1_tb 6.4
                LVC_TB n1_tb n2_tb 0.6m
                RM_TB n2_tb 0 24
                LM_TB n2_tb 0 18m
                CM_TB n2_tb 0 333u
                .AC DEC 40 20 20k
                .MEAS AC ss_400 FIND VM(spk_ss) AT=400
                .MEAS AC ss_65  FIND VM(spk_ss) AT=65
                .MEAS AC tb_400 FIND VM(spk_tb) AT=400
                .MEAS AC tb_65  FIND VM(spk_tb) AT=65
                .END
                """;

            var result = SpiceCompiler.CompileText(netlist);
            Assert.True(result.Success);
            Assert.NotEmpty(result.Model.Simulations);
            foreach (var sim in result.Model.Simulations)
            {
                sim.Execute(result.Model.Circuit);
            }

            double ssBoost = 20.0 * Math.Log10(
                result.Model.Measurements["ss_65"].Single().Value /
                result.Model.Measurements["ss_400"].Single().Value);
            double tbBoost = 20.0 * Math.Log10(
                result.Model.Measurements["tb_65"].Single().Value /
                result.Model.Measurements["tb_400"].Single().Value);

            output.WriteLine($"Quickstart: Transistor = {ssBoost:+0.00} dB | Tube = {tbBoost:+0.00} dB");
            Assert.InRange(ssBoost, -0.1, 0.15);
            Assert.InRange(tbBoost, 1.9, 2.4);
        }

        private static string GetSnippetByTitle(string titlePrefix)
        {
            return GuideSpiceSnippets
                .Select(row => (Title: (string)row[1], Netlist: (string)row[2]))
                .Single(s => s.Title.StartsWith(titlePrefix, StringComparison.OrdinalIgnoreCase))
                .Netlist;
        }

        private static string ResolveStandardAnalogLib(string rawSnippet)
        {
            string libPath = Path.Combine(
                FindRepoDirectory("src", "SpiceSharpParser.CustomComponents", "Analog", "Netlists"),
                "standard-analog.lib");
            return Regex.Replace(
                rawSnippet,
                @"(\.INCLUDE\s+"")standard-analog\.lib("")",
                $"$1{libPath}$2",
                RegexOptions.IgnoreCase);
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
    }
}
