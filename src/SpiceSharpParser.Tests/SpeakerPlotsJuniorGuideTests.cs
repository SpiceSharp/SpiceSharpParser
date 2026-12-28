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
    public class SpeakerPlotsJuniorGuideTests
    {
        private const string GuideFile = "speaker-impedance-plots-junior-guide.md";
        private const string HtmlFile = "speaker-impedance-plots-lab.html";

        private readonly ITestOutputHelper output;

        public SpeakerPlotsJuniorGuideTests(ITestOutputHelper output)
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
        public void SpeakerGuideSpiceSnippet_CompilesRunsAndMeasuresCleanly(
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
        public void SealedWooferImpedance_Shows65HzPeakAndExactZobelFlatteningAt20kHz()
        {
            string snippet = GetSnippetByTitle("Real 8-Ohm Sealed Woofer Impedance");
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            double zPeak = result.Model.Measurements["z_peak_65"].Single().Value;
            double zMid = result.Model.Measurements["z_mid_300"].Single().Value;
            double zRaw20k = result.Model.Measurements["z_raw_20k"].Single().Value;
            double zZob20k = result.Model.Measurements["z_zob_20k"].Single().Value;

            output.WriteLine($"Sealed |Z|: 65 Hz={zPeak:F2} Ω, 300 Hz={zMid:F2} Ω, 20 kHz bare={zRaw20k:F2} Ω, 20 kHz Zobel={zZob20k:F2} Ω");

            Assert.InRange(zPeak, 28.0, 32.0);
            Assert.InRange(zMid, 6.4, 8.0);
            Assert.True(zRaw20k > 70.0, $"Expected bare 20 kHz voice-coil |Z| > 70 Ω, got {zRaw20k:F2} Ω");
            Assert.InRange(zZob20k, 6.2, 6.6);
        }

        [Fact]
        public void PortedBassReflexImpedance_ShowsClassicDoubleHumpAround55HzSaddle()
        {
            string snippet = GetSnippetByTitle("Ported Bass-Reflex Speaker Double-Hump");
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            double zLow = result.Model.Measurements["z_peak_low"].Single().Value;
            double zSaddle = result.Model.Measurements["z_saddle_fb"].Single().Value;
            double zHigh = result.Model.Measurements["z_peak_high"].Single().Value;

            output.WriteLine($"Ported |Z|: 34 Hz peak={zLow:F2} Ω, 55 Hz saddle={zSaddle:F2} Ω, 88 Hz peak={zHigh:F2} Ω");

            Assert.True(zLow > zSaddle * 1.8, "Lower ported resonance peak should sit well above f_B saddle");
            Assert.True(zHigh > zSaddle * 2.0, "Upper ported resonance peak should sit well above f_B saddle");
        }

        [Fact]
        public void TwoWayLinkwitzRileyCrossover_MeetsAtMinus6dBAndProtectsTweeterFromBass()
        {
            string snippet = GetSnippetByTitle("2-Way Passive Linkwitz-Riley Crossover");
            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success);
            SpiceSimulationTestHelper.RunSimulations(result.Model);

            double w200 = result.Model.Measurements["woof_200hz"].Single().Value;
            double w2500 = result.Model.Measurements["woof_2500"].Single().Value;
            double w10k = result.Model.Measurements["woof_10k"].Single().Value;
            double t200 = result.Model.Measurements["twt_200hz"].Single().Value;
            double t2500 = result.Model.Measurements["twt_2500"].Single().Value;
            double t10k = result.Model.Measurements["twt_10k"].Single().Value;

            output.WriteLine($"Woofer:  200 Hz={w200:F3}, 2.5 kHz={w2500:F3}, 10 kHz={w10k:F3}");
            output.WriteLine($"Tweeter: 200 Hz={t200:F4}, 2.5 kHz={t2500:F3}, 10 kHz={t10k:F3}");

            Assert.True(w200 > 0.95, "Woofer should pass 200 Hz bass cleanly");
            Assert.True(t200 < 0.02, $"Tweeter HPF must block 200 Hz bass (<0.02), got {t200:F4}");
            Assert.InRange(w2500, 0.45, 0.55);
            Assert.InRange(t2500, 0.45, 0.55);
            Assert.True(t10k > 0.90, "Tweeter should pass 10 kHz treble cleanly");
            Assert.True(w10k < 0.10, "Woofer LPF should attenuate 10 kHz treble");
        }

        [Fact]
        public void SpeakerGuideArtifactsAndLinks_ExistAndResolveCleanly()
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
                "speaker-equivalent-circuit-diagram.svg",
                "speaker-impedance-phase-plot.svg",
                "speaker-spl-crossover-plot.svg",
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
