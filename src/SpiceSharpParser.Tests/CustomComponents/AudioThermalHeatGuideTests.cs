using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SpiceSharpParser;
using SpiceSharpParser.Testing;
using Xunit;

namespace SpiceSharpParser.Tests.CustomComponents
{
    public class AudioThermalHeatGuideTests
    {
        private const string GuideFile = "audio-thermal-heat-management-junior-guide.md";
        private const string DiagramFile = "audio-thermal-heat-management-diagram.svg";
        private const string PlotFile = "audio-thermal-heat-management-plot.svg";
        private const string LabFile = "audio-thermal-heat-lab.html";

        private readonly ITestOutputHelper output;

        public AudioThermalHeatGuideTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        public static IEnumerable<object[]> AllThermalSpiceSnippets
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
        [MemberData(nameof(AllThermalSpiceSnippets))]
        public void ThermalGuideSpiceSnippet_CompilesRunsAndMeasuresCleanly(
            int snippetIndex,
            string title,
            string rawSnippet)
        {
            var result = CompileAndRunNetlist(rawSnippet, $"{GuideFile} #{snippetIndex} ({title})");

            foreach (var group in result.Model.Measurements.Values)
            {
                foreach (var measurement in group)
                {
                    Assert.True(measurement.Success, $"#{snippetIndex} ({title}) measurement '{measurement.Name}' failed.");
                    Assert.False(double.IsNaN(measurement.Value) || double.IsInfinity(measurement.Value));
                    this.output.WriteLine($"[#{snippetIndex} {title}] {measurement.Name} = {measurement.Value:G6}");
                }
            }
        }

        [Fact]
        public void ThermalRcNetwork_GoodHeatsinkStaysSafeWhileDryMicaExceedsSiliconLimit()
        {
            var result = CompileAndRun("SPICE Thermal RC Network and Dry Mica Fault");

            double good60 = SingleValue(result, "tj_good_60s");
            double good300 = SingleValue(result, "tj_good_300s");
            double goodFinal = SingleValue(result, "tj_good_final");
            double hsGood = SingleValue(result, "ts_good_final");
            double bad60 = SingleValue(result, "tj_bad_60s");
            double badFinal = SingleValue(result, "tj_bad_final");
            double hsBad = SingleValue(result, "ts_bad_final");

            Assert.InRange(goodFinal, 69.0, 71.0);
            Assert.InRange(hsGood, 46.5, 48.5);
            Assert.True(good60 < good300 && good300 < goodFinal);
            Assert.True(bad60 > 90.0, $"Expected dry-mica die to jump past 90 C within 1 min, got {bad60:F1} C.");
            Assert.True(badFinal > 150.0, $"Expected dry-mica fault to exceed 150 C silicon limit, got {badFinal:F1} C.");
            Assert.True(hsBad > 85.0);
        }

        [Fact]
        public void ClassAB_WorstCaseHeatPeaksAtModerateDriveNotFullOutput()
        {
            var result = CompileAndRun("Class AB 40 Percent Volume Worst-Case Heat Peak");

            double[] vrms = Values(result, "vrms_spk");
            double[] ipos = Values(result, "i_pos_avg");
            double[] ineg = Values(result, "i_neg_avg");
            Assert.Equal(4, vrms.Length);

            double[] pSpk = new double[4];
            double[] pHeat = new double[4];
            for (int i = 0; i < 4; i++)
            {
                pSpk[i] = (vrms[i] * vrms[i]) / 8.0;
                double pSup = 20.0 * (Math.Abs(ipos[i]) + Math.Abs(ineg[i]));
                pHeat[i] = pSup - pSpk[i];
                this.output.WriteLine($"ClassAB step {i}: Vrms={vrms[i]:F3} V, Pspk={pSpk[i]:F3} W, Psup={pSup:F3} W, Pheat={pHeat[i]:F3} W");
            }

            // Step 2 (12.7 Vpk, ~64% rail) must dissipate MORE heat than both idle (step 0) and full blast (step 3)!
            Assert.True(pHeat[2] > pHeat[0] * 3.0);
            Assert.True(pHeat[2] > pHeat[1]);
            Assert.True(pHeat[2] > pHeat[3], $"Expected peak heat at 12.7 Vpk ({pHeat[2]:F2} W) > full drive 18 Vpk ({pHeat[3]:F2} W).");
            Assert.True(pSpk[3] > pSpk[2] * 1.7, "Speaker power should nearly double at full drive even while transistor heat drops.");
        }

        [Fact]
        public void ClassA_RunsHottestAtSilenceAndCoolsDownWithSignalWhileClassABHeatsUp()
        {
            var result = CompileAndRun("Class A vs Class AB Heat Dissipation vs Drive");

            double[] vrmsA = Values(result, "vrms_a");
            double[] iaAvg = Values(result, "ia_avg");
            double[] vrmsAb = Values(result, "vrms_ab");
            double[] iabP = Values(result, "iab_p");
            double[] iabN = Values(result, "iab_n");
            Assert.Equal(4, vrmsA.Length);

            double[] heatA = new double[4];
            double[] heatAb = new double[4];
            for (int i = 0; i < 4; i++)
            {
                double pSpkA = (vrmsA[i] * vrmsA[i]) / 8.0;
                double pSupA = 15.0 * Math.Abs(iaAvg[i]) + 15.0 * 1.5;
                heatA[i] = pSupA - pSpkA;

                double pSpkAb = (vrmsAb[i] * vrmsAb[i]) / 8.0;
                double pSupAb = 15.0 * (Math.Abs(iabP[i]) + Math.Abs(iabN[i]));
                heatAb[i] = pSupAb - pSpkAb;
                this.output.WriteLine($"ClassA vs AB step {i}: PspkA={pSpkA:F2} W, HeatA={heatA[i]:F2} W | PspkAB={pSpkAb:F2} W, HeatAB={heatAb[i]:F2} W");
            }

            // Class A is hottest at idle and drops monotonically with drive
            Assert.True(heatA[0] > heatA[1] && heatA[1] > heatA[2] && heatA[2] > heatA[3]);
            Assert.True(heatA[0] > heatAb[0] * 15.0, "Class A idle heat should dwarf Class AB idle heat.");
            // Class AB peaks at step 2 (9.5 Vpk)
            Assert.True(heatAb[2] > heatAb[0] && heatAb[2] > heatAb[3]);
        }

        [Fact]
        public void SpeakerLoadHalving_FourOhmsNearlyDoublesClassABHeat()
        {
            var result = CompileAndRun("Speaker Load Halving 8 Ohm vs 4 Ohm Heat Stress");

            double[] vrms = Values(result, "vrms_spk");
            double[] ipos = Values(result, "i_pos_avg");
            double[] ineg = Values(result, "i_neg_avg");
            Assert.Equal(2, vrms.Length);

            double pSpk8 = (vrms[0] * vrms[0]) / 8.0;
            double pSup8 = 20.0 * (Math.Abs(ipos[0]) + Math.Abs(ineg[0]));
            double pHeat8 = pSup8 - pSpk8;

            double pSpk4 = (vrms[1] * vrms[1]) / 4.0;
            double pSup4 = 20.0 * (Math.Abs(ipos[1]) + Math.Abs(ineg[1]));
            double pHeat4 = pSup4 - pSpk4;

            this.output.WriteLine($"Load 8 Ohm: Pspk={pSpk8:F2} W, Psup={pSup8:F2} W, Pheat={pHeat8:F2} W");
            this.output.WriteLine($"Load 4 Ohm: Pspk={pSpk4:F2} W, Psup={pSup4:F2} W, Pheat={pHeat4:F2} W (ratio={pHeat4 / pHeat8:F2}x)");

            Assert.True(pHeat4 > pHeat8 * 1.75, $"Expected 4 Ohm heat ({pHeat4:F2} W) to be >1.75x 8 Ohm heat ({pHeat8:F2} W).");
        }

        [Fact]
        public void ThermalRunaway_FixedVbeBjtExplodesWhileTrackedBjtAndMosfetStayControlled()
        {
            var result = CompileAndRun("Thermal Runaway Comparison Across Temperature");

            double[] fix = Values(result, "i_bjt_fix").Select(Math.Abs).ToArray();
            double[] trk = Values(result, "i_bjt_trk").Select(Math.Abs).ToArray();
            double[] mos = Values(result, "i_mos_pwr").Select(Math.Abs).ToArray();

            Assert.Equal(4, fix.Length);
            Assert.Equal(4, trk.Length);
            Assert.Equal(4, mos.Length);

            double fixRatio = fix[3] / fix[0];
            double trkRatio = trk[3] / trk[0];
            double mosRatio = mos[3] / mos[0];
            this.output.WriteLine($"Fixed BJT (mA): {string.Join(", ", fix.Select(x => (x * 1e3).ToString("F2")))} (ratio={fixRatio:F2}x)");
            this.output.WriteLine($"Tracked BJT (mA): {string.Join(", ", trk.Select(x => (x * 1e3).ToString("F2")))} (ratio={trkRatio:F2}x)");
            this.output.WriteLine($"MOSFET 4V (mA): {string.Join(", ", mos.Select(x => (x * 1e3).ToString("F2")))} (ratio={mosRatio:F2}x)");

            Assert.True(fixRatio > 10.0, $"Expected fixed-VBE BJT runaway >10x across 25..125 C, got {fixRatio:F2}x.");
            Assert.InRange(trkRatio, 0.7, 1.5);
            Assert.True(mos[3] < mos[0] * 0.85, $"Expected MOSFET at 4.0 V to self-limit with temperature, got {mosRatio:F2}x.");
        }

        [Fact]
        public void VacuumTubeEL84_HealthyClassAStaysBelow12WWhileLeakyGridCapRedPlates()
        {
            var result = CompileAndRun("EL84 Vacuum Tube Plate Screen and Red-Plating Heat Budget");

            double iaOk = Math.Abs(SingleValue(result, "ia_ok"));
            double vkOk = SingleValue(result, "vk_ok");
            double vg2Ok = SingleValue(result, "vg2_ok");
            double iaBad = Math.Abs(SingleValue(result, "ia_bad"));
            double vkBad = SingleValue(result, "vk_bad");
            double vg2Bad = SingleValue(result, "vg2_bad");

            double paOk = (250.0 - vkOk) * iaOk;
            double ig2Ok = (250.0 - vg2Ok) / 1000.0;
            double pg2Ok = (vg2Ok - vkOk) * ig2Ok;

            double paBad = (250.0 - vkBad) * iaBad;
            double ig2Bad = (250.0 - vg2Bad) / 1000.0;
            double pg2Bad = (vg2Bad - vkBad) * ig2Bad;

            this.output.WriteLine($"EL84 OK:  Vpk={250.0 - vkOk:F1} V, Ia={iaOk * 1e3:F2} mA, Pa={paOk:F2} W, Pg2={pg2Ok:F2} W");
            this.output.WriteLine($"EL84 BAD: Vpk={250.0 - vkBad:F1} V, Ia={iaBad * 1e3:F2} mA, Pa={paBad:F2} W, Pg2={pg2Bad:F2} W");

            Assert.InRange(paOk, 7.0, 11.9);
            Assert.InRange(pg2Ok, 0.4, 2.0);
            Assert.True(paBad > 14.0, $"Expected leaky-grid EL84 to exceed 12 W red-plating limit, got {paBad:F2} W.");
            Assert.True(pg2Bad > 2.0, $"Expected leaky-grid EL84 screen to exceed 2 W limit, got {pg2Bad:F2} W.");
        }

        [Fact]
        public void ThermalGuide_DiagramsPlotsOfflineLabNavigationAndLinksAreValid()
        {
            string docsDir = FindRepoDirectory("src", "docs");
            string articlesDir = Path.Combine(docsDir, "articles", "audio");
            string figuresDir = Path.Combine(docsDir, "figures");
            string interactiveDir = Path.Combine(docsDir, "interactive");
            string toolsDir = FindRepoDirectory("tools", "docs-figures");

            string guideText = File.ReadAllText(Path.Combine(articlesDir, GuideFile));
            string indexText = File.ReadAllText(Path.Combine(docsDir, "articles", "audio", "README.md"));
            string pathsText = File.ReadAllText(Path.Combine(docsDir, "learning-paths.md"));
            string plotsText = File.ReadAllText(Path.Combine(toolsDir, "plots.py"));
            string labPath = Path.Combine(interactiveDir, LabFile);

            foreach (string svgName in new[] { DiagramFile, PlotFile })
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

            Assert.True(File.Exists(labPath), $"Missing interactive lab: {labPath}");
            string labHtml = File.ReadAllText(labPath);
            Assert.DoesNotContain("https://", labHtml, StringComparison.OrdinalIgnoreCase);
            Assert.DoesNotContain("http://", labHtml, StringComparison.OrdinalIgnoreCase);
            Assert.Contains(LabFile, guideText);
            Assert.Contains(GuideFile, indexText);
            Assert.Contains(LabFile, indexText);
            Assert.Contains("](articles/audio/README.md#amplifiers-and-speakers)", pathsText);
            Assert.Contains(LabFile, pathsText);
            Assert.Contains("audio_thermal_diagrams.draw()", plotsText);
            Assert.Contains("audio_thermal_guides.draw()", plotsText);

            var linkRegex = new Regex(@"!?\[[^\]]*\]\(([^)]+)\)", RegexOptions.Compiled);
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
                Assert.True(File.Exists(resolved) || Directory.Exists(resolved), $"Broken link '{target}' in {GuideFile}.");
            }
        }

        private static SpiceCompilationResult CompileAndRun(string titlePrefix)
        {
            string snippet = AllThermalSpiceSnippets
                .Select(row => (Title: (string)row[1], Netlist: (string)row[2]))
                .Single(row => row.Title.StartsWith(titlePrefix, StringComparison.OrdinalIgnoreCase))
                .Netlist;

            return CompileAndRunNetlist(snippet, titlePrefix);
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
