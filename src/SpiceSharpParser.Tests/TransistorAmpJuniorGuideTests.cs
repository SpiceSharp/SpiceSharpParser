using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SpiceSharpParser.Testing;
using Xunit;

namespace SpiceSharpParser.Tests
{
    public class TransistorAmpJuniorGuideTests
    {
        private const string GuideFile = "transistor-amp-speaker-power-junior-guide.md";
        private const string HtmlFile = "transistor-amp-speaker-power-lab.html";
        private const string SvgFile = "transistor-amp-speaker-power-plot.svg";

        private static readonly string[] Lessons =
        {
            GuideFile,
            "transistor-amp-coupling.md",
            "transistor-amp-bridge.md",
            "transistor-amp-supply.md",
        };

        private readonly ITestOutputHelper output;

        public TransistorAmpJuniorGuideTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        public static IEnumerable<object[]> GuideSpiceSnippets
        {
            get
            {
                string articlesDir = FindRepoDirectory("src", "docs", "articles", "audio");
                string markdown = string.Join(Environment.NewLine, Lessons.Select(lesson => File.ReadAllText(Path.Combine(articlesDir, lesson))));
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
        public void TransistorGuideSpiceSnippet_CompilesRunsAndMeasuresCleanly(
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
        public void ClassBVsClassAB_DiodeBiasSlashesCrossoverDistortion()
        {
            string snippet = GetSnippetByTitle("Class B vs Class AB Complementary OTL Speaker Stage");
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            var thdB = result.Model.FourierAnalyses.Single(f => f.SignalName.Contains("out_b", StringComparison.OrdinalIgnoreCase)).TotalHarmonicDistortionPercent;
            var thdAB = result.Model.FourierAnalyses.Single(f => f.SignalName.Contains("out_ab", StringComparison.OrdinalIgnoreCase)).TotalHarmonicDistortionPercent;
            double dcAb = result.Model.Measurements["dc_ab"].Single().Value;
            double vrmsAb = result.Model.Measurements["vrms_ab"].Single().Value;

            output.WriteLine($"Class B THD = {thdB:F3}%, Class AB THD = {thdAB:F3}%, dc_ab = {dcAb:F6} V, vrms_ab = {vrmsAb:F3} V");
            Assert.True(thdB > 3.0, $"Expected noticeable Class B crossover THD (>3%), got {thdB:F3}%");
            Assert.True(thdAB < 0.5, $"Expected clean Class AB THD (<0.5%), got {thdAB:F3}%");
            Assert.True(thdB > thdAB * 10.0, $"Expected Class AB to cut THD by >10x (B={thdB:F3}%, AB={thdAB:F3}%)");
            Assert.InRange(Math.Abs(dcAb), 0.0, 0.05);
            Assert.InRange(vrmsAb, 3.5, 4.5);
        }

        [Fact]
        public void SingleSupplyCapCoupled_OutputCapSweepControls40HzBass()
        {
            string snippet = GetSnippetByTitle("Single-Supply (+12 V) Cap-Coupled OTL Bass Cutoff Sweep");
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            var bass40 = result.Model.Measurements["spk_40hz"].Select(m => m.Value).ToArray();
            var mid1k = result.Model.Measurements["spk_1k"].Select(m => m.Value).ToArray();
            Assert.Equal(3, bass40.Length);

            output.WriteLine($"40 Hz gains: 100u={bass40[0]:F4}, 470u={bass40[1]:F4}, 2200u={bass40[2]:F4}");
            output.WriteLine($"1 kHz gains: 100u={mid1k[0]:F4}, 470u={mid1k[1]:F4}, 2200u={mid1k[2]:F4}");
            Assert.True(bass40[0] < 0.25, $"100 uF should heavily attenuate 40 Hz (<0.25), got {bass40[0]:F4}");
            Assert.True(bass40[1] > bass40[0] * 2.5, "470 uF should recover substantial 40 Hz bass over 100 uF");
            Assert.True(bass40[2] / mid1k[2] > 0.92, $"2200 uF should retain >92% of 1 kHz gain at 40 Hz, got {bass40[2] / mid1k[2]:F4}");
        }

        [Fact]
        public void BridgeTiedLoad_DeliversNearly4xPowerWithZeroDcOffset()
        {
            string snippet = GetSnippetByTitle("Single-Supply (+12 V) Cap-Coupled vs Bridge-Tied Load");
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            double seVrms = result.Model.Measurements["se_vrms"].Single().Value;
            double btlVrms = result.Model.Measurements["btl_vrms"].Single().Value;
            double btlDc = result.Model.Measurements["btl_dc"].Single().Value;

            double powerRatio = (btlVrms * btlVrms) / (seVrms * seVrms);
            output.WriteLine($"SE Vrms={seVrms:F3} V ({seVrms * seVrms / 8.0:F2} W), BTL Vrms={btlVrms:F3} V ({btlVrms * btlVrms / 8.0:F2} W), ratio={powerRatio:F2}x, BTL DC={btlDc:F6} V");

            Assert.InRange(Math.Abs(btlDc), 0.0, 0.05);
            Assert.True(powerRatio > 3.5 && powerRatio < 4.2, $"Expected BTL to deliver ~4x SE power, got {powerRatio:F2}x");
        }

        [Fact]
        public void SplitRailPsu_IncreasingFilterCapFrom1000uTo10000uSlashesRipple()
        {
            string snippet = GetSnippetByTitle("Split-Rail Transistor Amp PSU");
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            var ripples = result.Model.Measurements["vp_ripple"].Select(m => m.Value).ToArray();
            var vpAvgs = result.Model.Measurements["vp_avg"].Select(m => m.Value).ToArray();
            var vnAvgs = result.Model.Measurements["vn_avg"].Select(m => m.Value).ToArray();
            Assert.Equal(3, ripples.Length);

            output.WriteLine($"Ripples: 1000u={ripples[0]:F3} Vpp, 4700u={ripples[1]:F3} Vpp, 10000u={ripples[2]:F3} Vpp");
            output.WriteLine($"10000u rails: +V={vpAvgs[2]:F2} V, -V={vnAvgs[2]:F2} V");

            Assert.True(ripples[0] > 6.0, $"1000 uF at ~2 A should show large ripple (>6 Vpp), got {ripples[0]:F3}");
            Assert.True(ripples[1] < ripples[0] * 0.4, "4700 uF should cut ripple sharply vs 1000 uF");
            Assert.True(ripples[2] < 2.0, $"10000 uF should hold ripple under 2 Vpp, got {ripples[2]:F3}");
            Assert.InRange(vpAvgs[2], 20.0, 24.5);
            Assert.InRange(vnAvgs[2], -24.5, -20.0);
        }

        [Fact]
        public void TransistorGuideArtifactsAndLinks_ExistAndResolveCleanly()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles", "audio");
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
            foreach (var lesson in Lessons.Skip(1))
            {
                Assert.Contains($"]({lesson})", guideText);
                string chapter = File.ReadAllText(Path.Combine(articlesDir, lesson));
                Assert.Contains($"]({GuideFile})", chapter);
                Assert.Contains(HtmlFile, chapter);
                Assert.Contains("## Check your understanding", chapter);
                guideText += Environment.NewLine + chapter;
            }

            Assert.Equal(Lessons.Length, GuideSpiceSnippets.Count());
            string htmlText = File.ReadAllText(htmlPath);
            Assert.Contains(HtmlFile, guideText);
            Assert.Contains(SvgFile, guideText);
            Assert.Contains("40.5% of the ideal maximum", guideText);
            Assert.DoesNotContain("40.5%</code> loudness", htmlText);
            Assert.Contains(GuideFile, htmlText);

            foreach (string diag in new[]
            {
                "transistor-amp-otl-topologies-diagram.svg",
                "transistor-amp-power-options-diagram.svg",
                "transistor-amp-speaker-zobel-diagram.svg",
                "transistor-amp-crossover-ripple-plot.svg",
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
