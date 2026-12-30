using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using SpiceSharpParser.Testing;
using Xunit;

namespace SpiceSharpParser.Tests
{
    public class EasyAudioBasicsGuidesTests
    {
        private static readonly (string Guide, string Diagram, string Plot)[] GuideBundles =
        {
            ("audio-basics-volume-potentiometers.md", "audio-basics-volume-pot-diagram.svg", "audio-basics-volume-pot-plot.svg"),
            ("audio-basics-phase-polarity-summing.md", "audio-basics-phase-summing-diagram.svg", "audio-basics-phase-summing-plot.svg"),
            ("audio-basics-negative-feedback.md", "audio-basics-negative-feedback-diagram.svg", "audio-basics-negative-feedback-plot.svg"),
            ("audio-basics-power-supply-ripple.md", "audio-basics-power-supply-diagram.svg", "audio-basics-power-supply-plot.svg"),
            ("audio-basics-microphones-pickups.md", "audio-basics-microphones-pickups-diagram.svg", "audio-basics-microphones-pickups-plot.svg"),
            ("audio-basics-audio-transformers.md", "audio-basics-audio-transformers-diagram.svg", "audio-basics-audio-transformers-plot.svg"),
        };

        public static IEnumerable<object[]> AllEasyAudioSpiceSnippets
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
        [MemberData(nameof(AllEasyAudioSpiceSnippets))]
        public void EasyAudioSpiceSnippet_CompilesRunsAndMeasuresCleanly(
            string guide,
            int snippetIndex,
            string title,
            string netlist)
        {
            var result = SpiceCompiler.CompileText(netlist);
            string compileMsg = $"{guide} snippet #{snippetIndex} ({title}) failed to compile:{Environment.NewLine}" +
                string.Join(Environment.NewLine, result.Diagnostics);
            Assert.True(result.Success, compileMsg);
            Assert.NotNull(result.Model);
            Assert.NotEmpty(result.Model.Simulations);

            SpiceSimulationTestHelper.RunSimulations(result.Model);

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
        public void VolumePotGuide_LinearAndAudioTaperPlusLoadingMatchPhysics()
        {
            var taper = CompileAndRun("audio-basics-volume-potentiometers.md", "Volume pot: linear vs cube-law audio taper");
            AssertValues(new[] { 0.1, 0.25, 0.5, 0.75, 0.9 }, Values(taper, "lin_out"), 1e-6);
            AssertValues(new[] { 0.001, 0.015625, 0.125, 0.421875, 0.729 }, Values(taper, "log_out"), 1e-6);

            var loading = CompileAndRun("audio-basics-volume-potentiometers.md", "Midpoint volume pot with 1 nF cable");
            double lowPot1k = Values(loading, "v_1k")[0];
            double lowPot20k = Values(loading, "v_20k")[0];
            double highPot1k = Values(loading, "v_1k")[1];
            double highPot20k = Values(loading, "v_20k")[1];
            double lowPotLossDb = 20.0 * Math.Log10(lowPot20k / lowPot1k);
            double highPotLossDb = 20.0 * Math.Log10(highPot20k / highPot1k);

            Assert.InRange(lowPotLossDb, -0.5, -0.3);
            Assert.InRange(highPotLossDb, -10.3, -9.8);
            Assert.True(highPotLossDb < lowPotLossDb - 8.0, "A 100 kOhm pot should lose much more treble into 1 nF than a 10 kOhm pot.");
        }

        [Fact]
        public void PhaseGuide_InPhaseOutOfPhaseAndDelayMatchPhysics()
        {
            var polarity = CompileAndRun("audio-basics-phase-polarity-summing.md", "In-phase vs inverted sum");
            Assert.InRange(polarity.Model.Measurements["in_phase"].Single().Value, 1.999, 2.001);
            Assert.InRange(polarity.Model.Measurements["inverted"].Single().Value, -1e-6, 1e-6);

            var delay = CompileAndRun("audio-basics-phase-polarity-summing.md", "Same 1 ms delay at three frequencies");
            Assert.InRange(delay.Model.Measurements["rms_250"].Single().Value, 0.999, 1.001);
            Assert.InRange(delay.Model.Measurements["rms_500"].Single().Value, -1e-3, 1e-3);
            Assert.InRange(delay.Model.Measurements["rms_1k"].Single().Value, 1.413, 1.415);
        }

        [Fact]
        public void FeedbackGuide_DesensitizesGainReducesDistortionAndWidensBandwidth()
        {
            var gain = CompileAndRun("audio-basics-negative-feedback.md", "Feedback gain desensitization");
            AssertValues(new[] { 100.0, 1000.0, 10000.0 }, Values(gain, "open_gain"), 1e-6);
            AssertValues(new[] { 9.090909, 9.900990, 9.990010 }, Values(gain, "closed_gain"), 1e-5);

            var distortion = CompileAndRun("audio-basics-negative-feedback.md", "Feedback distortion reduction");
            var openFour = distortion.Model.FourierAnalyses.Single(f => f.SignalName.Contains("open", StringComparison.OrdinalIgnoreCase));
            var closedFour = distortion.Model.FourierAnalyses.Single(f => f.SignalName.Contains("out", StringComparison.OrdinalIgnoreCase));
            Assert.True(openFour.TotalHarmonicDistortionPercent > 40.0, $"Expected open-loop THD > 40%, got {openFour.TotalHarmonicDistortionPercent:F2}%.");
            Assert.True(closedFour.TotalHarmonicDistortionPercent < 0.05, $"Expected closed-loop THD < 0.05%, got {closedFour.TotalHarmonicDistortionPercent:F2}%.");
            Assert.True(openFour.TotalHarmonicDistortionPercent > closedFour.TotalHarmonicDistortionPercent * 5000.0);
            Assert.InRange(distortion.Model.Measurements["out_pk"].Single().Value, 2.95, 3.02);

            var bandwidth = CompileAndRun("audio-basics-negative-feedback.md", "Feedback bandwidth");
            Assert.InRange(bandwidth.Model.Measurements["open_10"].Single().Value, 705.0, 708.0);
            Assert.InRange(bandwidth.Model.Measurements["closed_10"].Single().Value, 9.87, 9.91);
            Assert.InRange(bandwidth.Model.Measurements["open_1k"].Single().Value, 9.95, 10.05);
            Assert.InRange(bandwidth.Model.Measurements["closed_1k"].Single().Value, 6.95, 7.10);
        }

        [Fact]
        public void PowerSupplyGuide_RippleFallsWithCapacitanceAndPsrrMatchesFormula()
        {
            var rectifier = CompileAndRun("audio-basics-power-supply-ripple.md", "Full-wave bridge rectifier with three reservoir capacitors");
            double[] ripple = Values(rectifier, "v_pp");
            double[] average = Values(rectifier, "v_avg");
            Assert.Equal(3, ripple.Length);
            Assert.Equal(3, average.Length);
            Assert.InRange(ripple[0], 2.40, 2.52);
            Assert.InRange(ripple[1], 0.59, 0.62);
            Assert.InRange(ripple[2], 0.13, 0.145);
            Assert.True(ripple[0] > ripple[1] && ripple[1] > ripple[2]);
            Assert.True(average[0] < average[1] && average[1] < average[2]);
            Assert.InRange(average[0], 14.6, 14.9);
            Assert.InRange(average[2], 15.5, 15.8);

            var rc = CompileAndRun("audio-basics-power-supply-ripple.md", "RC post-filter for 100 Hz rail ripple");
            double input = rc.Model.Measurements["ripple_in"].Single().Value;
            double output = rc.Model.Measurements["ripple_out"].Single().Value;
            Assert.InRange(input, 0.999, 1.001);
            Assert.InRange(output, 0.0155, 0.0164);
            Assert.InRange(20.0 * Math.Log10(output / input), -36.2, -35.8);

            var psrr = CompileAndRun("audio-basics-power-supply-ripple.md", "Output ripple versus power-supply rejection ratio");
            AssertValues(new[] { 0.1, 0.01, 0.001, 0.0001 }, Values(psrr, "v_out"), 1e-7);
        }

        [Fact]
        public void MicrophonesGuide_DynamicPiezoAndPhantomMatchPhysics()
        {
            var dynamicMic = CompileAndRun("audio-basics-microphones-pickups.md", "Dynamic microphone source resistance versus preamp input impedance");
            AssertValues(new[] { 0.5, 0.769230769, 0.943396226, 0.99940036 }, Values(dynamicMic, "v_mic"), 1e-5);

            var piezo = CompileAndRun("audio-basics-microphones-pickups.md", "Piezo pickup: 10 nF source capacitance into four input impedances");
            double[] at100Hz = Values(piezo, "v_100");
            double[] at1kHz = Values(piezo, "v_1k");
            Assert.InRange(at100Hz[0], 0.060, 0.065);
            Assert.InRange(at100Hz[1], 0.52, 0.54);
            Assert.InRange(at100Hz[2], 0.98, 0.99);
            Assert.InRange(at100Hz[3], 0.999, 1.001);
            Assert.InRange(at1kHz[0], 0.52, 0.54);
            Assert.InRange(at1kHz[1], 0.98, 0.99);
            Assert.InRange(at1kHz[2], 0.999, 1.001);

            var phantom = CompileAndRun("audio-basics-microphones-pickups.md", "48 V phantom feed: voltage falls as total mic current rises");
            double[] hot = Values(phantom, "v_hot");
            double[] cold = Values(phantom, "v_cold");
            double[] differential = Values(phantom, "v_diff");
            AssertValues(new[] { 41.2, 34.4, 24.2 }, hot, 1e-4);
            AssertValues(hot, cold, 1e-6);
            Assert.All(differential, value => Assert.InRange(value, -1e-6, 1e-6));
        }

        [Fact]
        public void TransformersGuide_TurnsRatioReflectedLoadAndBassInductanceMatchPhysics()
        {
            var ratio = CompileAndRun("audio-basics-audio-transformers.md", "17.68:1 output transformer driving an 8 Ohm load");
            Assert.InRange(ratio.Model.Measurements["v_sec"].Single().Value, 0.0565, 0.05662);
            Assert.InRange(ratio.Model.Measurements["v_sec"].Single().Value, 1.0 / 17.68 - 1e-4, 1.0 / 17.68 + 1e-4);

            var bass = CompileAndRun("audio-basics-audio-transformers.md", "Real output transformer bass limit from finite magnetizing inductance");
            double[] at20Hz = Values(bass, "v_20h");
            double[] at1kHz = Values(bass, "v_1k");
            double relative2H = 20.0 * Math.Log10(at20Hz[0] / at1kHz[0]);
            double relative10H = 20.0 * Math.Log10(at20Hz[1] / at1kHz[1]);
            double relative50H = 20.0 * Math.Log10(at20Hz[2] / at1kHz[2]);
            Assert.InRange(relative2H, -14.5, -13.6);
            Assert.InRange(relative10H, -3.2, -2.8);
            Assert.InRange(relative50H, -0.3, -0.05);
            Assert.True(relative2H < relative10H && relative10H < relative50H);
        }

        [Fact]
        public void EasyAudioBasicsGuides_FiguresAndLinksExistAndResolve()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles", "audio");
            string figuresDir = FindRepoDirectory("src", "docs", "figures");
            var linkRegex = new Regex(@"!?\[[^\]]*\]\(([^)]+)\)", RegexOptions.Compiled);

            foreach (var (guide, diagram, plot) in GuideBundles)
            {
                string guideText = File.ReadAllText(Path.Combine(articlesDir, guide));
                foreach (string figure in new[] { diagram, plot })
                {
                    string figurePath = Path.Combine(figuresDir, figure);
                    Assert.True(File.Exists(figurePath), $"Missing figure: {figurePath}");
                    Assert.True(new FileInfo(figurePath).Length > 4000, $"Figure unexpectedly small: {figure}");
                    string figureText = File.ReadAllText(figurePath);
                    Assert.Contains("<title", figureText);
                    Assert.Contains("<desc", figureText);
                    Assert.Contains(figure, guideText);
                }

                Assert.Contains("If You're Still Confused", guideText);
                Assert.Contains("<details>", guideText);
                Assert.Contains("Try It Yourself", guideText);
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
        public void EasyAudioBasicsGuides_AreLinkedFromNavigationHandbookAndFigureGenerator()
        {
            string docsDir = FindRepoDirectory("src", "docs");
            string articlesDir = Path.Combine(docsDir, "articles", "audio");
            string indexText = File.ReadAllText(Path.Combine(docsDir, "articles", "audio", "README.md"));
            string pathsText = File.ReadAllText(Path.Combine(docsDir, "learning-paths.md"));
            string handbookText = File.ReadAllText(Path.Combine(articlesDir, "audio-circuits-spice-junior-handbook.md"));
            string generatorText = File.ReadAllText(Path.Combine(FindRepoDirectory("tools", "docs-figures"), "easy_audio_basics_guides.py"));
            string diagramGeneratorText = File.ReadAllText(Path.Combine(FindRepoDirectory("tools", "docs-figures"), "easy_audio_basics_diagrams.py"));
            string plotsText = File.ReadAllText(Path.Combine(FindRepoDirectory("tools", "docs-figures"), "plots.py"));

            Assert.Contains("## Audio basics", indexText);
            Assert.Contains("](articles/audio/README.md#audio-basics)", pathsText);
            Assert.Contains("easy_audio_basics_guides", plotsText);
            Assert.Contains("easy_audio_basics_guides.draw()", plotsText);
            Assert.Contains("easy_audio_basics_diagrams.draw()", plotsText);

            foreach (var (guide, diagram, plot) in GuideBundles)
            {
                Assert.Contains($"]({guide})", indexText);
                Assert.Contains(guide, handbookText);
                Assert.Contains(plot.Replace("-plot.svg", string.Empty), generatorText);
                Assert.Contains(diagram.Replace("-diagram.svg", string.Empty), diagramGeneratorText);
            }
        }

        private static SpiceCompilationResult CompileAndRun(string guideFile, string titlePrefix)
        {
            string snippet = AllEasyAudioSpiceSnippets
                .Where(row => (string)row[0] == guideFile)
                .Select(row => (Title: (string)row[2], Netlist: (string)row[3]))
                .First(row => row.Title.IndexOf(titlePrefix, StringComparison.OrdinalIgnoreCase) >= 0)
                .Netlist;

            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success, $"{guideFile} ({titlePrefix}) compile failed: {string.Join("; ", result.Diagnostics)}");
            SpiceSimulationTestHelper.RunSimulations(result.Model);
            return result;
        }

        private static double[] Values(SpiceCompilationResult result, string measurementName)
        {
            return result.Model.Measurements[measurementName].Select(m => m.Value).ToArray();
        }

        private static void AssertValues(double[] expected, double[] actual, double tolerance)
        {
            Assert.Equal(expected.Length, actual.Length);
            for (int i = 0; i < expected.Length; i++)
            {
                Assert.InRange(actual[i], expected[i] - tolerance, expected[i] + tolerance);
            }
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
