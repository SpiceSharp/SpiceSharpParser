using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SpiceSharpParser;
using SpiceSharpParser.Common;
using SpiceSharpParser.ModelReaders.Netlist.Spice.Readers.Controls.Fourier;
using SpiceSharpParser.Testing;
using Xunit;

namespace SpiceSharpParser.Tests.CustomComponents
{
    public class JfetMosfetAudioGuidesTests
    {
        private const string GuideFile = "jfet-mosfet-audio-circuits-junior-guide.md";
        private const string DiagramFile = "jfet-mosfet-audio-diagram.svg";
        private const string PlotFile = "jfet-mosfet-audio-plot.svg";

        private static readonly (string Guide, string Diagram, string Plot)[] GuideBundles =
        {
            (GuideFile, DiagramFile, PlotFile),
        };

        public static IEnumerable<object[]> AllGuideSpiceSnippets
        {
            get
            {
                string articlesDir = FindRepoDirectory("src", "docs", "articles", "audio");
                var fenceRegex = new Regex(@"```spice\r?\n(.*?)```", RegexOptions.Singleline);

                foreach (var (guide, _, _) in GuideBundles)
                {
                    string markdown = File.ReadAllText(Path.Combine(articlesDir, guide));
                    int index = 0;
                    foreach (Match match in fenceRegex.Matches(markdown))
                    {
                        index++;
                        string snippet = match.Groups[1].Value.Trim();
                        if (snippet.IndexOf(".END", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            string title = snippet.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];
                            yield return new object[] { guide, index, title, snippet };
                        }
                    }
                }
            }
        }

        [Theory]
        [MemberData(nameof(AllGuideSpiceSnippets))]
        public void JfetMosfetAudioSpiceSnippet_CompilesRunsAndMeasuresCleanly(
            string guide,
            int snippetIndex,
            string title,
            string rawSnippet)
        {
            var result = CompileAndRunNetlist(rawSnippet, $"{guide} #{snippetIndex} ({title})");

            foreach (var group in result.Model.Measurements.Values)
            {
                foreach (var measurement in group)
                {
                    Assert.True(measurement.Success, $"{guide} #{snippetIndex} measurement '{measurement.Name}' failed.");
                    Assert.False(double.IsNaN(measurement.Value) || double.IsInfinity(measurement.Value));
                }
            }

            foreach (var four in result.Model.FourierAnalyses)
            {
                Assert.True(four.Success, $"{guide} #{snippetIndex} .FOUR '{four.SignalName}' failed: {four.ErrorMessage}");
            }
        }

        [Fact]
        public void OverdriveHarmonics_JfetAndTriodeFavorEvenH2WhileJfetHasLessH3()
        {
            var result = CompileAndRun(GuideFile, "JFET and Triode Overdrive Harmonics");

            var jfetF = result.Model.FourierAnalyses.Single(f => f.SignalName.Contains("out_jfet", StringComparison.OrdinalIgnoreCase));
            var tubeF = result.Model.FourierAnalyses.Single(f => f.SignalName.Contains("out_tube", StringComparison.OrdinalIgnoreCase));

            double jfetH2 = HarmonicPercent(jfetF, 2);
            double jfetH3 = HarmonicPercent(jfetF, 3);
            double tubeH2 = HarmonicPercent(tubeF, 2);
            double tubeH3 = HarmonicPercent(tubeF, 3);

            Assert.InRange(SingleValue(result, "pp_jfet"), 2.8, 3.5);
            Assert.InRange(SingleValue(result, "pp_tube"), 100.0, 120.0);
            Assert.InRange(jfetH2, 3.5, 4.2);
            Assert.InRange(jfetH3, 0.0, 0.08);
            Assert.InRange(jfetF.TotalHarmonicDistortionPercent, 3.5, 4.2);
            Assert.True(jfetH2 > jfetH3 * 80.0, $"Expected JFET H2 >> H3, got H2={jfetH2:F2}%, H3={jfetH3:F3}%.");
            Assert.InRange(tubeH2, 3.5, 4.2);
            Assert.InRange(tubeH3, 1.2, 1.7);
            Assert.InRange(tubeF.TotalHarmonicDistortionPercent, 3.8, 4.4);
            Assert.True(tubeH2 > tubeH3 * 2.0, $"Expected triode H2 > 2x H3, got H2={tubeH2:F2}%, H3={tubeH3:F2}%.");
            Assert.True(jfetH3 < tubeH3 / 40.0, "The square-law JFET should be much cleaner in H3 than the triode at ~4% THD.");
        }

        [Fact]
        public void HighZLoading_JfetPreservesPickupAndPiezoNeedsOneMegOhm()
        {
            var pickup = CompileAndRun(GuideFile, "High-Z Guitar Pickup");
            double jfetKeep = SingleValue(pickup, "pickup_jfet");
            double bjtKeep = SingleValue(pickup, "pickup_bjt");

            Assert.InRange(jfetKeep, 0.985, 0.995);
            Assert.InRange(bjtKeep, 0.59, 0.60);
            Assert.True(jfetKeep > bjtKeep * 1.6, "A 1 MOhm JFET gate should preserve far more pickup signal than a 15 kOhm BJT divider.");

            var piezo = CompileAndRun(GuideFile, "Piezo Pickup Loading");
            double[] at82 = Values(piezo, "piezo_82");
            double[] at1k = Values(piezo, "piezo_1k");
            Assert.Equal(3, at82.Length);
            Assert.Equal(3, at1k.Length);
            Assert.InRange(at82[0], 0.045, 0.058);
            Assert.InRange(at82[1], 0.44, 0.47);
            Assert.InRange(at82[2], 0.975, 0.988);
            Assert.InRange(at1k[0], 0.52, 0.545);
            Assert.InRange(at1k[1], 0.98, 0.992);
            Assert.InRange(at1k[2], 0.999, 1.0001);
            Assert.True(at82[2] > at82[0] * 15.0, "1 MOhm should pass almost all 82 Hz piezo signal while 10 kOhm cuts it.");
        }

        [Fact]
        public void FetzerValve_BiasGainAndWarmH2ThenHarshH3WhenOverdriven()
        {
            var result = CompileAndRun(GuideFile, "Fetzer Valve J201 Preamp");

            Assert.InRange(SingleValue(result, "vd"), 3.8, 4.0);
            Assert.InRange(SingleValue(result, "vs"), 0.56, 0.60);
            Assert.InRange(Math.Abs(SingleValue(result, "isup")), 0.00022, 0.00024);
            Assert.InRange(SingleValue(result, "gain_1k"), 15.0, 16.5);
            Assert.InRange(SingleValue(result, "pp_out"), 3.0, 3.3);

            var four = result.Model.FourierAnalyses.Single();
            double h2 = HarmonicPercent(four, 2);
            double h3 = HarmonicPercent(four, 3);
            Assert.InRange(h2, 3.5, 4.2);
            Assert.InRange(h3, 0.0, 0.05);
            Assert.InRange(four.TotalHarmonicDistortionPercent, 3.5, 4.2);
            Assert.True(h2 > h3 * 100.0, $"Expected Fetzer H2 > 100x H3 at 0.10 Vpk, got H2={h2:F2}%, H3={h3:F3}%.");

            string pushedSnippet = GetSnippetByTitle("Fetzer Valve J201 Preamp")
                .Replace("SIN(0 0.10 1k)", "SIN(0 0.30 1k)");
            var pushed = CompileAndRunNetlist(pushedSnippet, "Fetzer Valve high drive");
            var pushedFour = pushed.Model.FourierAnalyses.Single();
            double pushedH2 = HarmonicPercent(pushedFour, 2);
            double pushedH3 = HarmonicPercent(pushedFour, 3);
            Assert.InRange(pushedFour.TotalHarmonicDistortionPercent, 12.0, 17.0);
            Assert.InRange(pushedH2, 6.0, 9.0);
            Assert.InRange(pushedH3, 10.0, 13.5);
            Assert.True(pushedH3 > pushedH2, "Pushing the JFET to 0.30 Vpk should raise odd H3 above even H2.");
        }

        [Fact]
        public void SourceFollowers_JfetAndTubeBothNearUnityWithExpectedOutputImpedance()
        {
            var result = CompileAndRun(GuideFile, "JFET Source Follower vs ECC88 Cathode Follower");
            double[] jfet = Values(result, "gain_j");
            double[] tube = Values(result, "gain_t");

            Assert.Equal(4, jfet.Length);
            Assert.Equal(4, tube.Length);
            Assert.InRange(jfet[0], 0.935, 0.955);
            Assert.InRange(jfet[1], 0.91, 0.932);
            Assert.InRange(jfet[2], 0.82, 0.86);
            Assert.InRange(jfet[3], 0.64, 0.69);
            Assert.InRange(tube[0], 0.945, 0.97);
            Assert.InRange(tube[1], 0.935, 0.96);
            Assert.InRange(tube[2], 0.89, 0.93);
            Assert.InRange(tube[3], 0.79, 0.84);

            double jfetZout = 600.0 * (jfet[0] / jfet[3] - 1.0);
            double tubeZout = 600.0 * (tube[0] / tube[3] - 1.0);
            Assert.InRange(jfetZout, 220.0, 280.0);
            Assert.InRange(tubeZout, 90.0, 120.0);
            Assert.True(jfetZout > tubeZout * 2.0, $"Expected JFET Zout {jfetZout:F1} Ohms to exceed tube Zout {tubeZout:F1} Ohms by >2x.");
            Assert.True(jfet[3] > 0.60, "The JFET buffer should still hold better than 0.60x into 600 Ohms.");
            Assert.True(tube[3] > jfet[3] + 0.10, "The ECC88 cathode follower should be clearly stiffer into 600 Ohms.");

            double jfetCurrent = Math.Abs(Values(result, "iq_j")[0]);
            double tubeCurrent = Math.Abs(Values(result, "iq_t")[0]);
            Assert.InRange(jfetCurrent, 0.0024, 0.0028);
            Assert.InRange(tubeCurrent, 0.0100, 0.0112);
            Assert.True(tubeCurrent > jfetCurrent * 3.5);
        }

        [Fact]
        public void PowerMosfets_ZeroGateCurrentClassABBeatsBAndClassAIsInefficient()
        {
            var ab = CompileAndRun(GuideFile, "MOSFET Class AB vs Class B Output Stage");

            Assert.InRange(SingleValue(ab, "ig_ab_n"), -1e-12, 1e-12);
            Assert.InRange(SingleValue(ab, "ig_ab_p"), -1e-12, 1e-12);
            Assert.InRange(SingleValue(ab, "vout_ab_dc"), -1e-6, 1e-6);
            Assert.InRange(Math.Abs(SingleValue(ab, "iq_ab")), 0.085, 0.11);
            Assert.InRange(SingleValue(ab, "gain_ab"), 0.76, 0.90);
            Assert.InRange(SingleValue(ab, "gain_b"), -1e-9, 1e-9);

            double vrmsAb = SingleValue(ab, "vrms_ab");
            double vrmsB = SingleValue(ab, "vrms_b");
            double ppAb = SingleValue(ab, "pp_ab");
            double ppB = SingleValue(ab, "pp_b");
            double isupAb = Math.Abs(SingleValue(ab, "isup_ab"));
            double isupB = Math.Abs(SingleValue(ab, "isup_b"));

            Assert.InRange(vrmsAb, 8.0, 8.8);
            Assert.InRange(vrmsB, 5.8, 6.4);
            Assert.InRange(ppAb, 22.0, 25.0);
            Assert.InRange(ppB, 17.0, 20.0);
            Assert.InRange(isupAb, 0.45, 0.50);
            Assert.InRange(isupB, 0.30, 0.34);

            double powerAb = vrmsAb * vrmsAb / 8.0;
            double powerB = vrmsB * vrmsB / 8.0;
            double dcAb = 2.0 * 20.0 * isupAb;
            double efficiencyAb = powerAb / dcAb;
            Assert.InRange(powerAb, 8.2, 9.4);
            Assert.InRange(powerB, 4.2, 5.1);
            Assert.InRange(efficiencyAb, 0.42, 0.50);

            var fourAb = ab.Model.FourierAnalyses.Single(f => f.SignalName.Contains("out_ab", StringComparison.OrdinalIgnoreCase));
            var fourB = ab.Model.FourierAnalyses.Single(f => f.SignalName.Contains("out_b", StringComparison.OrdinalIgnoreCase));
            Assert.InRange(fourAb.TotalHarmonicDistortionPercent, 0.4, 0.7);
            Assert.InRange(HarmonicPercent(fourAb, 2), 0.0, 0.01);
            Assert.InRange(HarmonicPercent(fourAb, 3), 0.45, 0.62);
            Assert.True(HarmonicPercent(fourAb, 3) > HarmonicPercent(fourAb, 5) * 4.0);
            Assert.InRange(fourB.TotalHarmonicDistortionPercent, 12.0, 16.0);
            Assert.InRange(HarmonicPercent(fourB, 3), 10.0, 14.0);
            Assert.True(fourAb.TotalHarmonicDistortionPercent * 15.0 < fourB.TotalHarmonicDistortionPercent);

            var classA = CompileAndRun(GuideFile, "Class A Single-Ended MOSFET Source Follower");
            Assert.InRange(Math.Abs(SingleValue(classA, "iq_a")), 1.15, 1.25);
            Assert.InRange(SingleValue(classA, "vout_a_dc"), 0.25, 0.42);
            Assert.InRange(SingleValue(classA, "gain_a"), 0.86, 0.94);
            double vrmsA = SingleValue(classA, "vrms_a");
            double isupA = Math.Abs(SingleValue(classA, "isup_a"));
            Assert.InRange(vrmsA, 3.5, 4.1);
            Assert.InRange(SingleValue(classA, "pp_a"), 10.0, 11.5);
            Assert.InRange(isupA, 1.15, 1.25);
            double powerA = vrmsA * vrmsA / 8.0;
            double efficiencyA = powerA / (20.0 * isupA);
            Assert.InRange(powerA, 1.6, 2.1);
            Assert.InRange(efficiencyA, 0.065, 0.09);

            var fourA = classA.Model.FourierAnalyses.Single();
            Assert.InRange(fourA.TotalHarmonicDistortionPercent, 0.40, 0.58);
            Assert.InRange(HarmonicPercent(fourA, 2), 0.40, 0.55);
            Assert.InRange(HarmonicPercent(fourA, 3), 0.06, 0.11);
            Assert.True(HarmonicPercent(fourA, 2) > HarmonicPercent(fourA, 3) * 4.0);
        }

        [Fact]
        public void ThermalStability_MosfetSelfLimitsWhileFixedVbeBjtRunsAway()
        {
            var result = CompileAndRun(GuideFile, "Thermal Stability: MOSFET vs BJT");
            double[] bjt = Values(result, "ic_bjt").Select(Math.Abs).ToArray();
            double[] low = Values(result, "id_low").Select(Math.Abs).ToArray();
            double[] high = Values(result, "id_high").Select(Math.Abs).ToArray();

            Assert.Equal(4, bjt.Length);
            Assert.Equal(4, low.Length);
            Assert.Equal(4, high.Length);

            Assert.True(bjt[0] < bjt[1] && bjt[1] < bjt[2] && bjt[2] < bjt[3], "Fixed-VBE BJT current must rise with temperature.");
            Assert.InRange(bjt[0] * 1000.0, 0.25, 0.31);
            Assert.InRange(bjt[3], 0.50, 0.60);
            Assert.True(bjt[3] / bjt[0] > 1000.0, $"Expected runaway ratio >1000x, got {bjt[3] / bjt[0]:F0}x.");

            Assert.True(high[0] > high[1] && high[1] > high[2] && high[2] > high[3], "High-current MOSFET current must fall with temperature.");
            Assert.InRange(Math.Abs(high[3] / high[0] - 0.556), 0.0, 0.05);
            Assert.InRange(high[0], 1.0, 1.15);
            Assert.InRange(high[3], 0.55, 0.63);

            Assert.True(low[0] < low[1] && low[1] < low[2] && low[2] < low[3], "Near-threshold MOSFET current should rise with temperature in this model.");
            Assert.InRange(low[0] * 1000.0, 27.0, 29.5);
            Assert.InRange(low[3] * 1000.0, 35.0, 38.0);
            Assert.InRange(low[3] / low[0], 1.25, 1.34);
        }

        [Fact]
        public void Switching_MosfetTurnsOnAndOffMuchFasterThanSaturatedBjt()
        {
            var result = CompileAndRun(GuideFile, "Switching Speed: MOSFET vs BJT Low-Side Switch");
            double delayMos = SingleValue(result, "delay_m");
            double delayBjt = SingleValue(result, "delay_q");
            double offMos = SingleValue(result, "off_m");
            double offBjt = SingleValue(result, "off_q");

            Assert.InRange(delayMos, 80e-9, 130e-9);
            Assert.InRange(delayBjt, 2.4e-6, 3.5e-6);
            Assert.InRange(offMos, 30e-9, 65e-9);
            Assert.InRange(offBjt, 4.0e-6, 5.5e-6);
            Assert.True(delayBjt / delayMos > 20.0, "MOSFET turn-on should be >20x faster than the saturated BJT.");
            Assert.True(offBjt / offMos > 80.0, "MOSFET turn-off should be >80x faster; the BJT suffers charge-storage delay.");
        }

        [Fact]
        public void FetzerValve_VtoSpreadDriftsDrainBiasAndCollapsesGainAtHighPinchOff()
        {
            var result = CompileAndRun(GuideFile, "JFET VTO Spread and Drain Bias Drift");

            double[] vd = Values(result, "vd_bias");
            double[] vs = Values(result, "vs_bias");
            double[] gain = Values(result, "gain_1k");

            Assert.Equal(3, vd.Length);
            Assert.Equal(3, vs.Length);
            Assert.Equal(3, gain.Length);

            // VTO = -0.8 V -> low ID, VD drifts high toward 9 V rail
            Assert.InRange(vd[0], 5.8, 6.4);
            Assert.InRange(vs[0], 0.30, 0.37);
            Assert.InRange(gain[0], 11.0, 13.0);

            // VTO = -1.2 V -> nominal sweet spot
            Assert.InRange(vd[1], 3.7, 4.1);
            Assert.InRange(vs[1], 0.55, 0.61);
            Assert.InRange(gain[1], 15.0, 16.5);

            // VTO = -1.8 V -> high ID slams VD down into triode and collapses gain
            Assert.InRange(vd[2], 1.1, 1.8);
            Assert.InRange(vs[2], 0.80, 0.95);
            Assert.True(vd[0] > vd[1] && vd[1] > vd[2] + 2.0, $"Expected VD to drop sharply with VTO: {string.Join(", ", vd)}");
            Assert.True(gain[2] < gain[1] * 0.45, $"Expected triode gain collapse at VTO=-1.8 V, got {gain[2]:F2} vs {gain[1]:F2}.");
        }

        [Fact]
        public void JfetMosfetAudioGuides_DiagramsPlotsStructureAndLinksAreValid()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles", "audio");
            string figuresDir = FindRepoDirectory("src", "docs", "figures");
            var linkRegex = new Regex(@"!?\[[^\]]*\]\(([^)]+)\)", RegexOptions.Compiled);

            foreach (var (guide, diagram, plot) in GuideBundles)
            {
                string guideText = File.ReadAllText(Path.Combine(articlesDir, guide));

                foreach (string svgName in new[] { diagram, plot })
                {
                    string svgPath = Path.Combine(figuresDir, svgName);
                    Assert.True(File.Exists(svgPath), $"Missing figure: {svgPath}");
                    Assert.True(new FileInfo(svgPath).Length > 4000, $"Figure unexpectedly small: {svgName}");
                    string svgText = File.ReadAllText(svgPath);
                    Assert.Contains("<title", svgText);
                    Assert.Contains("<desc", svgText);
                    Assert.Contains(svgName, guideText);
                }

                Assert.Contains("If You're Still Confused, Start With These Six Sentences", guideText);
                Assert.Contains("<details>", guideText);
                Assert.Contains("## Visual Summary: How to Read", guideText);
                Assert.Contains("## Try It Yourself", guideText);
                Assert.Contains("## Remember This", guideText);
                Assert.Contains("## Where to Go Next", guideText);

                foreach (Match match in linkRegex.Matches(guideText))
                {
                    string target = match.Groups[1].Value.Trim();
                    if (target.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                        target.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                        target.StartsWith("#", StringComparison.Ordinal) ||
                        target.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    string relative = target.Split('#')[0];
                    if (string.IsNullOrEmpty(relative))
                    {
                        continue;
                    }

                    string resolved = Path.GetFullPath(Path.Combine(articlesDir, relative));
                    Assert.True(File.Exists(resolved) || Directory.Exists(resolved), $"Broken link '{target}' in {guide}.");
                }
            }
        }

        [Fact]
        public void JfetMosfetAudioGuides_AreLinkedFromNavigationDevicePagesAndFigureGenerators()
        {
            string docsDir = FindRepoDirectory("src", "docs");
            string articlesDir = Path.Combine(docsDir, "articles", "audio");
            string interactiveDir = Path.Combine(docsDir, "interactive");
            string labPath = Path.Combine(interactiveDir, "jfet-mosfet-audio-lab.html");
            string guideText = File.ReadAllText(Path.Combine(articlesDir, GuideFile));
            string indexText = File.ReadAllText(Path.Combine(docsDir, "articles", "audio", "README.md"));
            string pathsText = File.ReadAllText(Path.Combine(docsDir, "learning-paths.md"));
            string jfetText = File.ReadAllText(Path.Combine(docsDir, "articles", "jfet.md"));
            string mosfetText = File.ReadAllText(Path.Combine(docsDir, "articles", "mosfet.md"));
            string handbookText = File.ReadAllText(Path.Combine(articlesDir, "audio-circuits-spice-junior-handbook.md"));
            string toolsDir = FindRepoDirectory("tools", "docs-figures");
            string plotsText = File.ReadAllText(Path.Combine(toolsDir, "plots.py"));
            string diagramsGen = File.ReadAllText(Path.Combine(toolsDir, "jfet_mosfet_audio_diagrams.py"));
            string plotsGen = File.ReadAllText(Path.Combine(toolsDir, "jfet_mosfet_audio_guides.py"));

            Assert.True(File.Exists(labPath), $"Missing interactive lab: {labPath}");
            string labHtml = File.ReadAllText(labPath);
            Assert.DoesNotContain("https://", labHtml, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("http://", labHtml, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("jfet-mosfet-audio-lab.html", guideText);
            Assert.Contains("jfet-mosfet-audio-lab.html", indexText);
            Assert.Contains("jfet-mosfet-audio-lab.html", pathsText);
            Assert.Contains("jfet-fetzer-valve-preamp/README.md", guideText);

            Assert.Contains("## Amplifiers and speakers", indexText);
            Assert.Contains("](articles/audio/README.md#amplifiers-and-speakers)", pathsText);
            Assert.Contains(GuideFile, indexText);
            Assert.Contains(GuideFile, pathsText);
            Assert.Contains(GuideFile, jfetText);
            Assert.Contains(GuideFile, mosfetText);
            Assert.Contains(GuideFile, handbookText);
            Assert.Contains("jfet_mosfet_audio_diagrams.draw()", plotsText);
            Assert.Contains("jfet_mosfet_audio_guides.draw()", plotsText);

            foreach (var (guide, diagram, plot) in GuideBundles)
            {
                Assert.Contains(guide, indexText);
                Assert.Contains(guide, pathsText);
                Assert.Contains(diagram.Replace("-diagram.svg", string.Empty), diagramsGen);
                Assert.Contains(plot.Replace("-plot.svg", string.Empty), plotsGen);
            }
        }

        private static double HarmonicPercent(FourierAnalysisResult report, int harmonicNumber)
        {
            double h1 = report.Harmonics.Single(h => h.HarmonicNumber == 1).Magnitude;
            double hn = report.Harmonics.Single(h => h.HarmonicNumber == harmonicNumber).Magnitude;
            return (hn / h1) * 100.0;
        }

        private static string GetSnippetByTitle(string titlePrefix)
        {
            return AllGuideSpiceSnippets
                .Select(row => (Title: (string)row[2], Netlist: (string)row[3]))
                .Single(row => row.Title.StartsWith(titlePrefix, StringComparison.OrdinalIgnoreCase))
                .Netlist;
        }

        private static SpiceCompilationResult CompileAndRun(string guideFile, string titlePrefix)
        {
            string snippet = AllGuideSpiceSnippets
                .Where(row => (string)row[0] == guideFile)
                .Select(row => (Title: (string)row[2], Netlist: (string)row[3]))
                .First(row => row.Title.IndexOf(titlePrefix, StringComparison.OrdinalIgnoreCase) >= 0)
                .Netlist;

            return CompileAndRunNetlist(snippet, $"{guideFile} ({titlePrefix})");
        }

        private static SpiceCompilationResult CompileAndRunNetlist(string rawSnippet, string label)
        {
            string libPath = FindStandardAnalogLib();
            string netlist = Regex.Replace(
                rawSnippet,
                @"(\.INCLUDE\s+"")standard-analog\.lib("")",
                $"$1{libPath}$2",
                RegexOptions.IgnoreCase);

            var result = SpiceCompiler.CompileText(netlist);
            string compileMsg = $"{label} failed to compile:{Environment.NewLine}" +
                string.Join(Environment.NewLine, result.Diagnostics);
            Assert.True(result.Success, compileMsg);
            Assert.NotNull(result.Model);
            Assert.NotEmpty(result.Model.Simulations);

            SpiceSimulationTestHelper.RunSimulations(result.Model);
            return result;
        }

        private static double[] Values(SpiceCompilationResult result, string measurementName)
        {
            return result.Model.Measurements[measurementName].Select(m => m.Value).ToArray();
        }

        private static double SingleValue(SpiceCompilationResult result, string measurementName)
        {
            return result.Model.Measurements[measurementName].Single().Value;
        }

        private static string FindStandardAnalogLib()
        {
            string current = AppContext.BaseDirectory;
            for (int i = 0; i < 8 && current != null; i++)
            {
                string candidate = Path.Combine(current, "src", "SpiceSharpParser.CustomComponents", "Analog", "Netlists", "standard-analog.lib");
                if (File.Exists(candidate))
                {
                    return candidate;
                }

                current = Directory.GetParent(current)?.FullName;
            }

            throw new FileNotFoundException("Could not find standard-analog.lib");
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
