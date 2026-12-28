using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SpiceSharpParser.Testing;
using Xunit;
using Xunit.Abstractions;

namespace SpiceSharpParser.Tests
{
    public class TransistorPreampJuniorGuideTests
    {
        private const string GuideFile = "transistor-preamp-junior-guide.md";
        private const string HtmlFile = "transistor-preamp-lab.html";
        private const string SvgFile = "transistor-preamp-plot.svg";

        private readonly ITestOutputHelper output;

        public TransistorPreampJuniorGuideTests(ITestOutputHelper output)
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
        public void PreampGuideSpiceSnippet_CompilesRunsAndMeasuresCleanly(
            int snippetIndex,
            string title,
            string netlist)
        {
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
                output.WriteLine($"[Snippet #{snippetIndex}] FOUR {report.SignalName}: THD = {report.TotalHarmonicDistortionPercent:F4}%");
            }
        }

        [Fact]
        public void BetaSpreadBias_VoltageDividerHoldsSteadyWhileNaiveSaturates()
        {
            string snippet = GetSnippetByTitle("Beta-Spread Bias Test");
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            var vcNaive = result.Model.Measurements["vc_naive"].Select(m => m.Value).ToArray();
            var vcDiv = result.Model.Measurements["vc_div"].Select(m => m.Value).ToArray();
            Assert.Equal(3, vcNaive.Length);
            Assert.Equal(3, vcDiv.Length);

            output.WriteLine($"Naive Vc (beta 100/200/400): {vcNaive[0]:F2} / {vcNaive[1]:F2} / {vcNaive[2]:F2} V");
            output.WriteLine($"Div+RE Vc (beta 100/200/400): {vcDiv[0]:F2} / {vcDiv[1]:F2} / {vcDiv[2]:F2} V");

            Assert.True(vcNaive[0] > 7.0, $"Naive bias at beta=100 should sit high (>7 V), got {vcNaive[0]:F2} V");
            Assert.True(vcNaive[2] < 0.5, $"Naive bias at beta=400 should slam into saturation (<0.5 V), got {vcNaive[2]:F2} V");
            Assert.All(vcDiv, v => Assert.InRange(v, 5.0, 7.0));
            Assert.True(Math.Abs(vcDiv[0] - vcDiv[2]) < 1.2, "Voltage-divider collector bias should shift <1.2 V across 4:1 beta spread");
        }

        [Fact]
        public void SplitEmitterResistor_SlashesDistortionOverFullBypass()
        {
            string snippet = GetSnippetByTitle("Preamp Emitter Degeneration");
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            double thdFull = result.Model.FourierAnalyses.Single(f => f.SignalName.Contains("out_full", StringComparison.OrdinalIgnoreCase)).TotalHarmonicDistortionPercent;
            double thdSplit = result.Model.FourierAnalyses.Single(f => f.SignalName.Contains("out_split", StringComparison.OrdinalIgnoreCase)).TotalHarmonicDistortionPercent;
            double thdUnbyp = result.Model.FourierAnalyses.Single(f => f.SignalName.Contains("out_unbyp", StringComparison.OrdinalIgnoreCase)).TotalHarmonicDistortionPercent;

            double ppFull = result.Model.Measurements["pp_full"].Single().Value;
            double ppSplit = result.Model.Measurements["pp_split"].Single().Value;
            double ppUnbyp = result.Model.Measurements["pp_unbyp"].Single().Value;

            output.WriteLine($"Full Bypass: {ppFull:F3} Vpp, THD={thdFull:F3}%");
            output.WriteLine($"Split RE:    {ppSplit:F3} Vpp, THD={thdSplit:F3}%");
            output.WriteLine($"Unbypassed:  {ppUnbyp:F3} Vpp, THD={thdUnbyp:F3}%");

            Assert.True(thdFull > 8.0, $"Expected heavy distortion on fully bypassed stage (>8%), got {thdFull:F3}%");
            Assert.True(thdSplit < 0.5, $"Expected low distortion on split-RE stage (<0.5%), got {thdSplit:F3}%");
            Assert.True(thdFull > thdSplit * 25.0, $"Split-RE should cut THD by >25x (full={thdFull:F2}%, split={thdSplit:F3}%)");
            Assert.True(ppSplit > ppUnbyp * 3.5, "Split-RE should deliver >3.5x more gain than fully unbypassed RE");
        }

        [Fact]
        public void ImpedanceMatching_JfetPreservesPickupAndEmitterFollowerDrives1kLoad()
        {
            string snippet = GetSnippetByTitle("Preamp Impedance Matching");
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            double pBjt = result.Model.Measurements["pickup_bjt"].Single().Value;
            double pJfet = result.Model.Measurements["pickup_jfet"].Single().Value;
            double gRaw = result.Model.Measurements["gain_raw_1k"].Single().Value;
            double gBuf = result.Model.Measurements["gain_buf_1k"].Single().Value;

            output.WriteLine($"10k Pickup kept: BJT={pBjt * 100:F1}%, JFET={pJfet * 100:F1}%");
            output.WriteLine($"Gain into 1k load: Bare CE={gRaw:F2}x, With EF Buffer={gBuf:F2}x (boost={gBuf / gRaw:F2}x)");

            Assert.True(pJfet > 0.97, $"1 MOhm JFET should preserve >97% of 10k pickup, got {pJfet * 100:F1}%");
            Assert.True(pBjt < 0.70, $"Low-Z BJT divider should load down 10k pickup (<70%), got {pBjt * 100:F1}%");
            Assert.True(gBuf > gRaw * 3.5, $"Emitter-follower buffer should recover >3.5x gain into 1k load (raw={gRaw:F2}x, buf={gBuf:F2}x)");
        }

        [Fact]
        public void PowerRailDecoupler_Crushes120HzHumByOver25dB()
        {
            string snippet = GetSnippetByTitle("Preamp Power-Rail Hum Rejection");
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            double humDirect = result.Model.Measurements["hum_unfiltered"].Single().Value;
            double humFilt = result.Model.Measurements["hum_filtered"].Single().Value;
            double reductionDb = 20.0 * Math.Log10(humDirect / humFilt);

            output.WriteLine($"120 Hz output hum: Direct={humDirect * 1000:F2} mV, Filtered={humFilt * 1000:F2} mV, Reduction={reductionDb:F1} dB");
            Assert.True(humDirect > 0.04, $"Unfiltered preamp should leak significant 120 Hz hum (>40 mV), got {humDirect * 1000:F2} mV");
            Assert.True(reductionDb > 25.0, $"220 Ohm + 220 uF decoupler should cut 120 Hz hum by >25 dB, got {reductionDb:F1} dB");
        }

        [Fact]
        public void PreampGuideArtifactsAndLinks_ExistAndResolveCleanly()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles");
            string interactiveDir = FindRepoDirectory("src", "docs", "interactive");
            string figuresDir = FindRepoDirectory("src", "docs", "figures");

            string guidePath = Path.Combine(articlesDir, GuideFile);
            string htmlPath = Path.Combine(interactiveDir, HtmlFile);
            string svgPath = Path.Combine(figuresDir, SvgFile);

            Assert.True(File.Exists(guidePath), $"Missing junior guide: {guidePath}");
            Assert.True(File.Exists(htmlPath), $"Missing interactive HTML lab: {htmlPath}");
            Assert.True(File.Exists(svgPath), $"Missing SVG plot: {svgPath}");
            Assert.True(new FileInfo(htmlPath).Length > 10000, "Interactive HTML lab unexpectedly small.");
            Assert.True(new FileInfo(svgPath).Length > 5000, "SVG plot unexpectedly small.");

            string guideText = File.ReadAllText(guidePath);
            string htmlText = File.ReadAllText(htmlPath);
            Assert.Contains(HtmlFile, guideText);
            Assert.Contains(SvgFile, guideText);
            Assert.Contains(GuideFile, htmlText);

            foreach (string diag in new[]
            {
                "transistor-preamp-topology-diagram.svg",
                "transistor-preamp-chain-diagram.svg",
                "transistor-preamp-impedance-hum-plot.svg",
            })
            {
                string diagPath = Path.Combine(figuresDir, diag);
                Assert.True(File.Exists(diagPath), $"Missing figure: {diagPath}");
                Assert.True(new FileInfo(diagPath).Length > 2000, $"Figure unexpectedly small: {diag}");
                Assert.Contains(diag, guideText);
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

        private static string GetSnippetByTitle(string titlePrefix)
        {
            return GuideSpiceSnippets
                .Select(row => (Title: (string)row[1], Netlist: (string)row[2]))
                .Single(s => s.Title.StartsWith(titlePrefix, StringComparison.OrdinalIgnoreCase))
                .Netlist;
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
