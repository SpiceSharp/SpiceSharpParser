using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SpiceSharpParser.Testing;
using Xunit;

namespace SpiceSharpParser.Tests
{
    public class AudioHandbookJuniorGuideTests
    {
        private const string GuideFile = "audio-circuits-spice-junior-handbook.md";
        private const string HtmlFile = "audio-circuits-spice-handbook-lab.html";

        private static readonly string[] Figures =
        {
            "audio-handbook-signal-chain-diagram.svg",
            "audio-handbook-rc-pot-bias-diagram.svg",
            "audio-handbook-four-analyses-plot.svg",
        };

        private readonly ITestOutputHelper output;

        public AudioHandbookJuniorGuideTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        public static IEnumerable<object[]> HandbookSpiceSnippets
        {
            get
            {
                string articlesDir = FindRepoDirectory("src", "docs", "articles", "audio");
                var lessons = Directory.GetFiles(Path.Combine(articlesDir, "handbook"), "*.md")
                    .OrderBy(path => path, StringComparer.Ordinal);
                string markdown = string.Join(Environment.NewLine, lessons.Select(File.ReadAllText));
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
        [MemberData(nameof(HandbookSpiceSnippets))]
        public void HandbookSpiceSnippet_CompilesRunsAndMeasuresCleanly(
            int snippetIndex,
            string title,
            string netlist)
        {
            var result = SpiceCompiler.CompileText(netlist);
            string compileMsg = $"Lab #{snippetIndex} ({title}) failed to compile:{Environment.NewLine}" +
                string.Join(Environment.NewLine, result.Diagnostics);
            Assert.True(result.Success, compileMsg);
            Assert.NotNull(result.Model);
            Assert.NotEmpty(result.Model.Simulations);

            SpiceSimulationTestHelper.RunSimulations(result.Model);

            foreach (var group in result.Model.Measurements.Values)
            {
                foreach (var m in group)
                {
                    Assert.True(m.Success, $"Lab #{snippetIndex} ({title}) measurement '{m.Name}' failed.");
                    Assert.False(double.IsNaN(m.Value) || double.IsInfinity(m.Value));
                    output.WriteLine($"[Lab #{snippetIndex}] {m.SimulationName} | {m.Name} = {m.Value:G6}");
                }
            }

            foreach (var f in result.Model.FourierAnalyses)
            {
                Assert.True(f.Success, $"Lab #{snippetIndex} .FOUR '{f.SignalName}' failed: {f.ErrorMessage}");
                output.WriteLine($"[Lab #{snippetIndex}] .FOUR {f.SignalName}: THD = {f.TotalHarmonicDistortionPercent:F2}%");
            }
        }

        [Fact]
        public void Labs1Through4_VolumeRcFiltersImpedanceAndDcElevatorMatchPhysics()
        {
            // Lab 1: Volume divider (40% = 0.400 V)
            var r1 = CompileAndRun("Lab 1:");
            Assert.InRange(r1.Model.Measurements["in_pk"].Single().Value, 0.99, 1.01);
            Assert.InRange(r1.Model.Measurements["out_pk"].Single().Value, 0.395, 0.405);

            // Lab 2: Coupling cap sweep & low-pass tone knob
            var r2 = CompileAndRun("Lab 2:");
            var hp50 = r2.Model.Measurements["hp_50hz"].Select(m => m.Value).OrderBy(v => v).ToArray();
            Assert.Equal(3, hp50.Length);
            Assert.True(hp50[0] < 0.05 && hp50[1] > 0.25 && hp50[1] < 0.35 && hp50[2] > 0.93);
            double lp10k = r2.Model.Measurements["lp_10k"].First().Value;
            Assert.InRange(lp10k, 0.30, 0.35);

            // Lab 3: Impedance loading disaster vs unity buffer rescue
            var r3 = CompileAndRun("Lab 3:");
            Assert.InRange(r3.Model.Measurements["direct_1k"].Single().Value, 0.16, 0.175);
            Assert.InRange(r3.Model.Measurements["buf_1k"].Single().Value, 0.98, 1.00);

            // Lab 4: Single-supply +9 V DC elevator biasing
            var r4 = CompileAndRun("Lab 4:");
            Assert.InRange(r4.Model.Measurements["mid_avg"].Single().Value, 4.45, 4.55);
            Assert.InRange(r4.Model.Measurements["mid_max"].Single().Value, 5.40, 5.55);
            Assert.InRange(r4.Model.Measurements["mid_min"].Single().Value, 3.45, 3.60);
            Assert.InRange(r4.Model.Measurements["out_avg"].Single().Value, -0.05, 0.05);
            Assert.InRange(r4.Model.Measurements["out_max"].Single().Value, 0.95, 1.02);
        }

        [Fact]
        public void Labs5Through8_PreampOverdrivePowerAmpAndFull4StageSystemMatchPhysics()
        {
            // Lab 5: Single-transistor Class-A preamp (4-scope check)
            var r5 = CompileAndRun("Lab 5:");
            double vc = r5.Model.Measurements["vc_dc"].Single().Value;
            double ve = r5.Model.Measurements["ve_dc"].Single().Value;
            double g1k = r5.Model.Measurements["gain_1k"].Single().Value;
            double g40 = r5.Model.Measurements["gain_40"].Single().Value;
            double outPk = r5.Model.Measurements["out_pk"].Single().Value;
            double thd5 = r5.Model.FourierAnalyses.Single().TotalHarmonicDistortionPercent;
            output.WriteLine($"Lab 5 Preamp: Vc={vc:F2}V, Ve={ve:F2}V, Av(1k)={g1k:F2}x, Av(40Hz)={g40:F2}x, outPk={outPk:F3}V, THD={thd5:F3}%");
            Assert.InRange(vc, 5.0, 8.0);
            Assert.InRange(g1k, 10.0, 14.0);
            Assert.True(g40 > g1k * 0.92, "40 Hz bass should stay flat within 1 dB");
            Assert.True(thd5 < 0.5, $"Clean Class-A preamp THD should stay < 0.5%, got {thd5:F2}%");

            // Lab 6: Dynamic drive sweep (clean -> warm OD -> heavy saturation)
            var r6 = CompileAndRun("Lab 6:");
            var thds = r6.Model.FourierAnalyses.Select(f => f.TotalHarmonicDistortionPercent).OrderBy(v => v).ToArray();
            var pks6 = r6.Model.Measurements["out_pk"].Select(m => m.Value).OrderBy(v => v).ToArray();
            output.WriteLine($"Lab 6 Drive Sweep: peaks=[{string.Join(", ", pks6.Select(v => $"{v:F3}V"))}], THDs=[{string.Join(", ", thds.Select(v => $"{v:F2}%"))}]");
            Assert.Equal(3, thds.Length);
            Assert.True(thds[0] < 0.5 && thds[1] > 3.0 && thds[2] > 20.0);

            // Lab 7: 1 kOhm preamp vs Class-AB push-pull into 8 Ohms
            var r7 = CompileAndRun("Lab 7:");
            double dirPk = r7.Model.Measurements["direct_pk"].Single().Value;
            double abPk = r7.Model.Measurements["ab_pk"].Single().Value;
            double abThd = r7.Model.FourierAnalyses.Single().TotalHarmonicDistortionPercent;
            output.WriteLine($"Lab 7 Speaker Drive: direct={dirPk:F4}V vs Class-AB={abPk:F3}V (THD={abThd:F2}%)");
            Assert.True(dirPk < 0.05);
            Assert.True(abPk > 4.3 && abThd < 2.0);

            // Lab 8: Complete 4-Stage End-to-End Audio System into Resonant 8-Ohm Speaker
            var r8 = CompileAndRun("Lab 8:");
            double s1 = r8.Model.Measurements["s1_1k"].Single().Value;
            double s2 = r8.Model.Measurements["s2_1k"].Single().Value;
            double spk1k = r8.Model.Measurements["spk_1k"].Single().Value;
            double spk50 = r8.Model.Measurements["spk_50"].Single().Value;
            double spkPk = r8.Model.Measurements["spk_pk"].Single().Value;
            double spkThd = r8.Model.FourierAnalyses.Single().TotalHarmonicDistortionPercent;
            output.WriteLine($"Lab 8 Full Chain: S1={s1:F4}V -> S2={s2:F3}V -> Spk(1k)={spk1k:F3}V, Spk(50Hz)={spk50:F3}V, SpkPk={spkPk:F3}V, THD={spkThd:F2}%");
            Assert.InRange(s1, 0.048, 0.051);
            Assert.InRange(s2, 0.48, 0.52);
            Assert.True(spkPk > 4.3 && spk50 > 4.0 && spkThd < 2.0);
        }

        [Fact]
        public void HandbookArtifactsFiguresAndLinks_ExistAndResolveCleanly()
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

            string[] lessons = Directory.GetFiles(Path.Combine(articlesDir, "handbook"), "*.md");
            Assert.Equal(8, lessons.Length);
            foreach (string lesson in lessons)
            {
                Assert.Contains($"](handbook/{Path.GetFileName(lesson)})", guideText);
                string lessonText = File.ReadAllText(lesson);
                Assert.Contains("## Change one thing", lessonText);
                Assert.Single(Regex.Matches(lessonText, @"(?m)^```spice\r?$").Cast<Match>());
                Assert.Contains($"../{GuideFile}#run-the-labs-in-c", lessonText);
            }

            foreach (string fig in Figures)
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
                if (string.IsNullOrEmpty(target) ||
                    target.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    target.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string resolved = Path.GetFullPath(Path.Combine(articlesDir, target));
                Assert.True(File.Exists(resolved), $"Broken link in {GuideFile}: {target} -> {resolved}");
            }
        }

        private static SpiceCompilationResult CompileAndRun(string titlePrefix)
        {
            string snippet = HandbookSpiceSnippets
                .Select(row => (Title: (string)row[1], Netlist: (string)row[2]))
                .First(row => row.Title.IndexOf(titlePrefix, StringComparison.OrdinalIgnoreCase) >= 0)
                .Netlist;

            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success, $"{titlePrefix} compile failed: {string.Join("; ", result.Diagnostics)}");
            SpiceSimulationTestHelper.RunSimulations(result.Model);
            return result;
        }

        private static string FindRepoDirectory(params string[] relativeParts)
        {
            string current = AppContext.BaseDirectory;
            for (int i = 0; i < 8 && current != null; i++)
            {
                string candidate = Path.Combine(new[] { current }.Concat(relativeParts).ToArray());
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }

                current = Directory.GetParent(current)?.FullName;
            }

            throw new DirectoryNotFoundException($"Could not locate directory '{Path.Combine(relativeParts)}'.");
        }
    }
}
