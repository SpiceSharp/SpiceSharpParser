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
    public class SpeakerHeadphoneResponseTests
    {
        private const string GuideFile = "speaker-headphone-response-junior-guide.md";
        private const string HtmlFile = "speaker-headphone-response-lab.html";

        private readonly ITestOutputHelper output;

        public SpeakerHeadphoneResponseTests(ITestOutputHelper output)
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
        public void ResponseGuideSpiceSnippet_CompilesRunsAndMeasuresCleanly(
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
        }

        [Fact]
        public void HeadphoneEighthRule_PlanarStaysFlatWhileMultiBaIemSkewsStronglyOn30OhmJack()
        {
            string snippet = GetSnippetByTitle("Headphone Output Impedance (1/8th Rule)");
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            double plSkew = 20.0 * Math.Log10(
                result.Model.Measurements["planar_5k"].Single().Value /
                result.Model.Measurements["planar_400"].Single().Value);
            double dynBump = 20.0 * Math.Log10(
                result.Model.Measurements["dyn_100"].Single().Value /
                result.Model.Measurements["dyn_400"].Single().Value);
            double iemLoSkew = 20.0 * Math.Log10(
                result.Model.Measurements["iem_lo_5k"].Single().Value /
                result.Model.Measurements["iem_lo_400"].Single().Value);
            double iemHiSkew = 20.0 * Math.Log10(
                result.Model.Measurements["iem_hi_5k"].Single().Value /
                result.Model.Measurements["iem_hi_400"].Single().Value);

            output.WriteLine($"Planar 30Ω skew={plSkew:+0.00} dB | Dyn300 100Hz bump={dynBump:+0.00} dB | IEM 0.5Ω={iemLoSkew:+0.00} dB | IEM 30Ω={iemHiSkew:+0.00} dB");

            Assert.InRange(plSkew, -0.01, 0.01);
            Assert.True(dynBump > 0.15 && dynBump < 0.6, $"Expected gentle 100 Hz bump on 300 Ohm dynamic (DF=10), got {dynBump:F2} dB");
            Assert.True(Math.Abs(iemLoSkew) < 0.35, $"0.5 Ohm amp should keep multi-BA IEM flat (<0.35 dB), got {iemLoSkew:F2} dB");
            Assert.True(iemHiSkew > 4.0, $"30 Ohm jack should strongly skew 16 Ohm multi-BA IEM (>4 dB), got {iemHiSkew:F2} dB");
        }

        [Fact]
        public void BaffleStepCompensation_Passes100HzBassAndAttenuates4kHzByApprox5dB()
        {
            string snippet = GetSnippetByTitle("Passive Speaker Baffle-Step Compensation");
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            double v100 = result.Model.Measurements["bsc_100hz"].Single().Value;
            double v500 = result.Model.Measurements["bsc_500hz"].Single().Value;
            double v4k = result.Model.Measurements["bsc_4k"].Single().Value;
            double shelfDb = 20.0 * Math.Log10(v4k / v100);

            output.WriteLine($"BSC: 100 Hz={v100:F3}, 500 Hz={v500:F3}, 4 kHz={v4k:F3} (shelf={shelfDb:F2} dB)");

            Assert.True(v100 > 0.95, "100 Hz bass should pass nearly unattenuated through L_BSC");
            Assert.InRange(shelfDb, -6.0, -4.5);
        }

        [Fact]
        public void BreakupStepResponse_HighQDriverOvershootsStronglyWhileDampedStaysClean()
        {
            string snippet = GetSnippetByTitle("Speaker Step Response");
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            double pkDamped = result.Model.Measurements["peak_damped"].Single().Value;
            double pkRing = result.Model.Measurements["peak_ring"].Single().Value;

            output.WriteLine($"Step peak: Well-damped Q=0.71 -> {pkDamped:F3} V | Breakup Q=6.0 -> {pkRing:F3} V");

            Assert.InRange(pkDamped, 1.00, 1.10);
            Assert.True(pkRing > 1.65, $"Expected Q=6 breakup step peak > 1.65 V, got {pkRing:F3} V");
        }

        [Fact]
        public void ResponseGuideArtifactsAndLinks_ExistAndResolveCleanly()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles");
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

            foreach (string fig in new[]
            {
                "speaker-headphone-ear-target-diagram.svg",
                "headphone-target-and-zout-plot.svg",
                "speaker-room-spinorama-csd-plot.svg",
            })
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
