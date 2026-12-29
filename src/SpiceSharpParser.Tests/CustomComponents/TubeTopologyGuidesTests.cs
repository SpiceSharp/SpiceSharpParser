using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SpiceSharpParser.Testing;
using Xunit;

namespace SpiceSharpParser.Tests.CustomComponents
{
    public class TubeTopologyGuidesTests
    {
        private static readonly (string Guide, string Diagram, string Plot)[] GuideBundles =
        {
            ("tube-topology-cathode-follower.md", "tube-topology-cathode-follower-diagram.svg", "tube-topology-cathode-follower-plot.svg"),
            ("tube-topology-direct-coupled-preamp.md", "tube-topology-direct-coupled-preamp-diagram.svg", "tube-topology-direct-coupled-preamp-plot.svg"),
            ("tube-topology-cascode-ground-grid.md", "tube-topology-cascode-ground-grid-diagram.svg", "tube-topology-cascode-ground-grid-plot.svg"),
            ("tube-topology-choke-parafeed.md", "tube-topology-choke-parafeed-diagram.svg", "tube-topology-choke-parafeed-plot.svg"),
            ("tube-topology-paraphase.md", "tube-topology-paraphase-diagram.svg", "tube-topology-paraphase-plot.svg"),
            ("tube-topology-parallel-single-ended.md", "tube-topology-parallel-single-ended-diagram.svg", "tube-topology-parallel-single-ended-plot.svg"),
        };

        public static IEnumerable<object[]> AllTubeTopologySpiceSnippets
        {
            get
            {
                string articlesDir = FindRepoDirectory("src", "docs", "articles");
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
        [MemberData(nameof(AllTubeTopologySpiceSnippets))]
        public void TubeTopologySpiceSnippet_CompilesRunsAndMeasuresCleanly(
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
        public void CathodeFollowerGuide_MatchesLowZBufferVsCommonCathodePhysics()
        {
            var cf = CompileAndRun("tube-topology-cathode-follower.md", "Self-Biased ECC88 Cathode Follower");
            double[] cfGain = Values(cf, "gain_1k");
            Assert.Equal(4, cfGain.Length);
            Assert.InRange(cfGain[0], 0.95, 0.97);
            Assert.InRange(cfGain[1], 0.94, 0.96);
            Assert.InRange(cfGain[2], 0.90, 0.92);
            Assert.InRange(cfGain[3], 0.80, 0.83);

            var cc = CompileAndRun("tube-topology-cathode-follower.md", "ECC88 Common-Cathode into four loads");
            double[] ccGain = Values(cc, "gain_1k");
            Assert.Equal(4, ccGain.Length);
            Assert.InRange(ccGain[0], 22.0, 23.5);
            Assert.InRange(ccGain[3], 4.2, 4.7);

            double cfDropDb = 20.0 * Math.Log10(cfGain[3] / cfGain[0]);
            double ccDropDb = 20.0 * Math.Log10(ccGain[3] / ccGain[0]);
            Assert.InRange(cfDropDb, -1.6, -1.2);
            Assert.InRange(ccDropDb, -14.5, -13.8);
            Assert.True(cfDropDb > ccDropDb + 10.0);
        }

        [Fact]
        public void DirectCoupledPreampGuide_BufferingAndActiveCcsUnlockGain()
        {
            var unbuf = CompileAndRun("tube-topology-direct-coupled-preamp.md", "Unbuffered ECC83 Common-Cathode");
            var dccf = CompileAndRun("tube-topology-direct-coupled-preamp.md", "Direct-Coupled ECC83 CC + Cathode Follower");
            var ccs = CompileAndRun("tube-topology-direct-coupled-preamp.md", "Active-Loaded ECC83 (CCS)");

            double[] unbufG = Values(unbuf, "gain_1k");
            double[] dccfG = Values(dccf, "gain_1k");
            double[] ccsG = Values(ccs, "gain_1k");

            Assert.InRange(unbufG[0], 58.0, 62.0);
            Assert.InRange(unbufG[2], 2.8, 3.3);
            Assert.InRange(dccfG[0], 60.0, 63.0);
            Assert.InRange(dccfG[2], 47.0, 50.0);
            Assert.InRange(ccsG[0], 99.0, 102.0);
            Assert.InRange(ccsG[2], 78.0, 81.0);

            Assert.True(dccfG[2] > unbufG[2] * 14.0);
            Assert.True(ccsG[0] > dccfG[0] * 1.5);
        }

        [Fact]
        public void CascodeAndGroundedGridGuide_DefeatMillerCapacitanceAtHighFrequency()
        {
            var cc = CompileAndRun("tube-topology-cascode-ground-grid.md", "ECC88 Common-Cathode driven from 100 kOhm source");
            var cascode = CompileAndRun("tube-topology-cascode-ground-grid.md", "ECC88 Cascode driven from 100 kOhm source");
            var gg = CompileAndRun("tube-topology-cascode-ground-grid.md", "ECC88 Grounded-Grid driven from 50 Ohm source");

            double cc1k = SingleValue(cc, "g_1k");
            double cc100k = SingleValue(cc, "g_100k");
            double cc1m = SingleValue(cc, "g_1m");
            Assert.InRange(cc1k, 22.0, 23.5);
            Assert.InRange(cc100k, 8.5, 9.6);
            Assert.InRange(cc1m, 0.9, 1.1);

            double cas1k = SingleValue(cascode, "g_1k");
            double cas100k = SingleValue(cascode, "g_100k");
            double cas1m = SingleValue(cascode, "g_1m");
            Assert.InRange(cas1k, 78.0, 82.0);
            Assert.InRange(cas100k, 68.0, 72.0);
            Assert.InRange(cas1m, 13.0, 15.0);
            Assert.True(cas100k > cc100k * 7.0);

            double gg1k = SingleValue(gg, "g_1k");
            double gg1m = SingleValue(gg, "g_1m");
            double gg10m = SingleValue(gg, "g_10m");
            Assert.InRange(gg1k, 17.0, 18.0);
            Assert.InRange(gg1m, 17.0, 18.0);
            Assert.InRange(gg10m, 14.8, 15.8);
            Assert.True(Math.Abs(gg1m - gg1k) < 0.2);
        }

        [Fact]
        public void ChokeAndParafeedGuide_BoostsHeadroomAndDrives600OhmDcFree()
        {
            var choke = CompileAndRun("tube-topology-choke-parafeed.md", "ECC88 Plate Resistor vs Plate Choke");
            Assert.InRange(SingleValue(choke, "vp_res"), 76.0, 79.5);
            Assert.InRange(SingleValue(choke, "vp_choke"), 148.0, 150.0);
            Assert.InRange(SingleValue(choke, "r_1k"), 21.5, 22.5);
            Assert.InRange(SingleValue(choke, "d_1k"), 24.5, 25.5);
            Assert.InRange(SingleValue(choke, "c_1k"), 25.5, 26.5);
            Assert.True(SingleValue(choke, "c_1k") > SingleValue(choke, "d_1k"));
            Assert.True(SingleValue(choke, "d_1k") > SingleValue(choke, "r_1k"));

            var parafeed = CompileAndRun("tube-topology-choke-parafeed.md", "ECC88 Parafeed 2.5:1 Output Transformer");
            Assert.InRange(SingleValue(parafeed, "vsec_dc"), -1e-6, 1e-6);
            Assert.InRange(SingleValue(parafeed, "vp_dc"), 148.0, 150.0);
            Assert.InRange(SingleValue(parafeed, "v_20"), 3.0, 3.25);
            Assert.InRange(SingleValue(parafeed, "v_100"), 4.75, 5.0);
            Assert.InRange(SingleValue(parafeed, "v_1k"), 4.95, 5.15);
            Assert.InRange(SingleValue(parafeed, "v_20k"), 4.95, 5.15);
        }

        [Fact]
        public void ParaphaseGuide_BalancesAt14k9AndCancelsInTransient()
        {
            var step = CompileAndRun("tube-topology-paraphase.md", "ECC83 Paraphase Phase Splitter balance trim");
            double[] va = Values(step, "va");
            double[] vb = Values(step, "vb");
            double[] pa = Values(step, "pa");
            double[] pb = Values(step, "pb");
            Assert.Equal(3, va.Length);
            Assert.InRange(va[1], 64.5, 65.5);
            Assert.InRange(vb[1], 64.5, 65.5);
            Assert.True(Math.Abs(va[1] - vb[1]) / va[1] < 0.002, "Outputs A and B should match within 0.2% at 14.9 kOhm.");
            Assert.True(vb[0] < va[0] && vb[2] > va[2]);
            Assert.InRange(Math.Abs(pa[1] - pb[1]), 3.08, 3.16);

            var tran = CompileAndRun("tube-topology-paraphase.md", "ECC83 Paraphase Phase Splitter 1 kHz transient check");
            double aRms = SingleValue(tran, "a_rms");
            double bRms = SingleValue(tran, "b_rms");
            double sumRms = SingleValue(tran, "sum_rms");
            Assert.InRange(aRms, 8.5, 9.0);
            Assert.InRange(bRms, 8.1, 8.6);
            Assert.True(sumRms < aRms * 0.08, $"Expected strong mirror cancellation, got sum_rms={sumRms:F3} V vs a_rms={aRms:F3} V.");
        }

        [Fact]
        public void ParallelSingleEnded300BGuide_DoublesCurrentAndPowerAtIdenticalThd()
        {
            var se = CompileAndRun("tube-topology-parallel-single-ended.md", "Single-Ended 300B Parafeed");
            var pse = CompileAndRun("tube-topology-parallel-single-ended.md", "Parallel Single-Ended 2x 300B Parafeed");

            double ip1 = -SingleValue(se, "ip_dc");
            double ip2 = -SingleValue(pse, "ip_dc");
            Assert.InRange(ip1, 0.062, 0.066);
            Assert.InRange(ip2, 0.124, 0.132);
            Assert.InRange(ip2 / ip1, 1.99, 2.01);

            double v1 = SingleValue(se, "vspk_rms");
            double v2 = SingleValue(pse, "vspk_rms");
            double p1 = v1 * v1 / 8.0;
            double p2 = v2 * v2 / 8.0;
            Assert.InRange(p1, 2.85, 3.05);
            Assert.InRange(p2, 5.75, 6.05);
            Assert.InRange(p2 / p1, 1.98, 2.02);

            double thd1 = se.Model.FourierAnalyses.Single().TotalHarmonicDistortionPercent;
            double thd2 = pse.Model.FourierAnalyses.Single().TotalHarmonicDistortionPercent;
            Assert.InRange(thd1, 3.4, 3.9);
            Assert.InRange(thd2, 3.4, 3.9);
            Assert.True(Math.Abs(thd1 - thd2) < 0.05);
        }

        [Fact]
        public void TubeTopologyGuides_DiagramsPlotsStructureAndLinksAreValid()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles");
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

                Assert.Contains("If You're Still Confused", guideText);
                Assert.Contains("<details>", guideText);
                Assert.Contains("## Visual Summary: How to Read", guideText);
                Assert.Contains("Try It Yourself", guideText);
                Assert.Contains("Remember This", guideText);
                Assert.Contains("Where to Go Next", guideText);

                foreach (Match match in linkRegex.Matches(guideText))
                {
                    string target = match.Groups[1].Value.Trim();
                    if (target.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                        target.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                        target.StartsWith("#", StringComparison.Ordinal))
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
        public void TubeTopologyGuides_AreLinkedFromNavigationAndFigureGenerators()
        {
            string docsDir = FindRepoDirectory("src", "docs");
            string indexText = File.ReadAllText(Path.Combine(docsDir, "index.md"));
            string pathsText = File.ReadAllText(Path.Combine(docsDir, "learning-paths.md"));
            string toolsDir = FindRepoDirectory("tools", "docs-figures");
            string plotsText = File.ReadAllText(Path.Combine(toolsDir, "plots.py"));
            string diagramsGen = File.ReadAllText(Path.Combine(toolsDir, "tube_topology_diagrams.py"));
            string plotsGen = File.ReadAllText(Path.Combine(toolsDir, "tube_topology_guides.py"));

            Assert.Contains("## Easy Tube Amp and Preamp Circuits", indexText);
            Assert.Contains("## Easy Tube Amp and Preamp Circuits", pathsText);
            Assert.Contains("tube_topology_diagrams.draw()", plotsText);
            Assert.Contains("tube_topology_guides.draw()", plotsText);

            foreach (var (guide, diagram, plot) in GuideBundles)
            {
                Assert.Contains(guide, indexText);
                Assert.Contains(guide, pathsText);
                Assert.Contains(diagram.Replace("-diagram.svg", string.Empty), diagramsGen);
                Assert.Contains(plot.Replace("-plot.svg", string.Empty), plotsGen);
            }
        }

        private static SpiceCompilationResult CompileAndRun(string guideFile, string titlePrefix)
        {
            string snippet = AllTubeTopologySpiceSnippets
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
