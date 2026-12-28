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
    public class AudioEssentialsJuniorGuidesTests
    {
        private static readonly (string Guide, string Html, string[] Figures)[] GuideBundles =
        {
            (
                "opamp-audio-junior-guide.md",
                "opamp-audio-lab.html",
                new[] { "opamp-topologies-diagram.svg", "opamp-baxandall-gbw-plot.svg" }
            ),
            (
                "guitar-pedals-clipping-junior-guide.md",
                "guitar-pedals-clipping-lab.html",
                new[] { "guitar-pedals-clipping-diagram.svg", "guitar-pedals-diodes-plot.svg" }
            ),
            (
                "audio-grounding-balanced-hum-junior-guide.md",
                "audio-grounding-hum-lab.html",
                new[] { "audio-grounding-balanced-diagram.svg", "audio-cmrr-cable-loss-plot.svg" }
            ),
            (
                "decibels-gain-staging-junior-guide.md",
                "decibels-gain-staging-lab.html",
                new[] { "decibels-gain-staging-diagram.svg", "decibels-snr-headroom-plot.svg" }
            ),
        };

        private readonly ITestOutputHelper output;

        public AudioEssentialsJuniorGuidesTests(ITestOutputHelper output)
        {
            this.output = output;
        }

        public static IEnumerable<object[]> AllGuideSpiceSnippets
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
        [MemberData(nameof(AllGuideSpiceSnippets))]
        public void AllAudioEssentialsSpiceSnippets_CompileRunAndMeasureCleanly(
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
                foreach (var m in group)
                {
                    Assert.True(m.Success, $"{guide} #{snippetIndex} measurement '{m.Name}' failed.");
                    Assert.False(double.IsNaN(m.Value) || double.IsInfinity(m.Value));
                    output.WriteLine($"[{guide} #{snippetIndex}] {m.SimulationName} | {m.Name} = {m.Value:G6}");
                }
            }

            foreach (var f in result.Model.FourierAnalyses)
            {
                Assert.True(f.Success, $"{guide} #{snippetIndex} .FOUR '{f.SignalName}' failed: {f.ErrorMessage}");
                output.WriteLine($"[{guide} #{snippetIndex}] .FOUR {f.SignalName}: THD = {f.TotalHarmonicDistortionPercent:F2}%");
            }
        }

        [Fact]
        public void OpAmpGuide_TopologiesBaxandallAndGbwMatchPhysics()
        {
            // 1. Core Topologies
            var r1 = CompileAndRun("opamp-audio-junior-guide.md", "Op-Amp Core Topologies");
            Assert.InRange(r1.Model.Measurements["buf_1k"].Single().Value, 0.99, 1.01);
            Assert.InRange(r1.Model.Measurements["ni_1k"].Single().Value, 10.95, 11.05);
            Assert.InRange(r1.Model.Measurements["inv_1k"].Single().Value, 9.95, 10.05);
            Assert.InRange(r1.Model.Measurements["mix_1k"].Single().Value, 1.49, 1.51);
            Assert.True(r1.Model.Measurements["vg_1k"].Single().Value < 1e-3, "Virtual ground should sit below 1 mV");

            // 2. Active Baxandall Bass Control (Cut / Flat / Boost)
            var r2 = CompileAndRun("opamp-audio-junior-guide.md", "Active Baxandall Bass Control");
            var bass40 = r2.Model.Measurements["bass_40hz"].Select(m => m.Value).OrderBy(v => v).ToArray();
            var treb10k = r2.Model.Measurements["treb_10k"].Select(m => m.Value).ToArray();
            Assert.Equal(3, bass40.Length);
            double cutDb = 20.0 * Math.Log10(bass40[0]);
            double flatDb = 20.0 * Math.Log10(bass40[1]);
            double boostDb = 20.0 * Math.Log10(bass40[2]);
            output.WriteLine($"Baxandall 40 Hz: Cut={cutDb:F2} dB, Flat={flatDb:F2} dB, Boost={boostDb:+0.00} dB");
            Assert.InRange(flatDb, -0.2, 0.2);
            Assert.True(boostDb > 12.0 && cutDb < -12.0, $"Expected > ±12 dB bass shelf, got {cutDb:F2}/{boostDb:F2} dB");
            Assert.All(treb10k, v => Assert.InRange(20.0 * Math.Log10(v), -0.5, 0.5));

            // 3. Finite 10 MHz GBW: 1-stage +60 dB droops at 20 kHz, 2-stage +30/+30 stays flat!
            var r3 = CompileAndRun("opamp-audio-junior-guide.md", "Finite 10 MHz GBW Op-Amp");
            double droop1 = 20.0 * Math.Log10(
                r3.Model.Measurements["g60_1s_20k"].Single().Value /
                r3.Model.Measurements["g60_1s_100"].Single().Value);
            double droop2 = 20.0 * Math.Log10(
                r3.Model.Measurements["g60_2s_20k"].Single().Value /
                r3.Model.Measurements["g60_2s_100"].Single().Value);
            output.WriteLine($"10 MHz GBW @ 20 kHz: 1-stage +60dB droop={droop1:F2} dB | 2-stage droop={droop2:F2} dB");
            Assert.InRange(droop1, -8.0, -6.0);
            Assert.InRange(droop2, -0.2, 0.05);
        }

        [Fact]
        public void GuitarPedalsGuide_SoftHardDiodesAsymH2AndMidHumpMatchPhysics()
        {
            // 1. Soft vs Hard Clipping
            var r1 = CompileAndRun("guitar-pedals-clipping-junior-guide.md", "Soft Feedback Clipping");
            double softPk = r1.Model.Measurements["soft_pk"].Single().Value;
            double hardPk = r1.Model.Measurements["hard_pk"].Single().Value;
            var softFour = r1.Model.FourierAnalyses.First(f => f.SignalName.Contains("soft_out", StringComparison.OrdinalIgnoreCase));
            var hardFour = r1.Model.FourierAnalyses.First(f => f.SignalName.Contains("hard_out", StringComparison.OrdinalIgnoreCase));
            output.WriteLine($"Soft: pk={softPk:F3}V THD={softFour.TotalHarmonicDistortionPercent:F1}% | Hard: pk={hardPk:F3}V THD={hardFour.TotalHarmonicDistortionPercent:F1}%");
            Assert.True(softPk > hardPk, "Non-inverting soft feedback clipper adds 1x clean dry swing above diode knee");
            Assert.True(hardFour.TotalHarmonicDistortionPercent > softFour.TotalHarmonicDistortionPercent,
                "Hard shunt clipper should produce higher THD than soft feedback clipper");

            // 2. Diode Flavors & Asymmetric 2-vs-1 H2 Generation
            var r2 = CompileAndRun("guitar-pedals-clipping-junior-guide.md", "Diode Flavors");
            double gePk = r2.Model.Measurements["ge_pk"].Single().Value;
            double siPk = r2.Model.Measurements["si_pk"].Single().Value;
            double ledPk = r2.Model.Measurements["led_pk"].Single().Value;
            double asymP = r2.Model.Measurements["asym_p"].Single().Value;
            double asymN = Math.Abs(r2.Model.Measurements["asym_n"].Single().Value);
            var siFour = r2.Model.FourierAnalyses.First(f => f.SignalName.Contains("si_out", StringComparison.OrdinalIgnoreCase));
            var asymFour = r2.Model.FourierAnalyses.First(f => f.SignalName.Contains("asym_out", StringComparison.OrdinalIgnoreCase));
            double siH2 = siFour.Harmonics.First(h => h.HarmonicNumber == 2).Magnitude;
            double asymH2 = asymFour.Harmonics.First(h => h.HarmonicNumber == 2).Magnitude;
            output.WriteLine($"Peaks: Ge={gePk:F3}V < Si={siPk:F3}V < LED={ledPk:F3}V | Asym +{asymP:F2}/-{asymN:F2}V | H2: Si={siH2:F4}V vs Asym={asymH2:F4}V");
            Assert.True(gePk < siPk && siPk < ledPk);
            Assert.True(asymP > asymN * 1.6);
            Assert.True(asymH2 > siH2 * 10.0 && asymH2 > 0.05, "Asymmetric 2-vs-1 diodes must generate strong even harmonic H2");

            // 3. Tube Screamer 720 Hz Mid-Hump
            var r3 = CompileAndRun("guitar-pedals-clipping-junior-guide.md", "Tube Screamer Small-Signal");
            double db80 = 20.0 * Math.Log10(r3.Model.Measurements["ts_80hz"].Single().Value);
            double db720 = 20.0 * Math.Log10(r3.Model.Measurements["ts_720hz"].Single().Value);
            double db10k = 20.0 * Math.Log10(r3.Model.Measurements["ts_10k"].Single().Value);
            output.WriteLine($"Tube Screamer EQ: 80Hz={db80:+0.00} dB, 720Hz={db720:+0.00} dB, 10kHz={db10k:+0.00} dB");
            Assert.True(db720 > db80 + 7.0, "720 Hz mid-hump should exceed 80 Hz bass by > 7 dB");
            Assert.True(db720 > db10k + 12.0, "720 Hz mid-hump should exceed 10 kHz treble fizz by > 12 dB");
        }

        [Fact]
        public void GroundingGuide_BalancedCmrrStarGroundAndCableLossMatchPhysics()
        {
            // 1. Balanced XLR CMRR vs Resistor Tolerance
            var r1 = CompileAndRun("audio-grounding-balanced-hum-junior-guide.md", "Balanced Differential Receiver CMRR");
            var cmrrs = r1.Model.Measurements["bal_60hz"].Select(m => -20.0 * Math.Log10(m.Value)).OrderBy(v => v).ToArray();
            Assert.Equal(3, cmrrs.Length);
            output.WriteLine($"Balanced CMRR: 5%={cmrrs[0]:F1} dB, 1%={cmrrs[1]:F1} dB, 0.1%={cmrrs[2]:F1} dB");
            Assert.InRange(cmrrs[0], 31.0, 33.5);
            Assert.InRange(cmrrs[1], 45.0, 47.5);
            Assert.InRange(cmrrs[2], 64.5, 67.5);

            // 2. Daisy-Chain vs Star Grounding
            var r2 = CompileAndRun("audio-grounding-balanced-hum-junior-guide.md", "Daisy-Chain Shared Ground");
            double bounce = r2.Model.Measurements["gnd_bounce"].Single().Value;
            double daisyHum = r2.Model.Measurements["daisy_hum"].Single().Value;
            double starHum = r2.Model.Measurements["star_hum"].Single().Value;
            output.WriteLine($"Ground bounce={bounce:F3}V, Daisy hum={daisyHum:F3}V, Star hum={starHum:G4}V");
            Assert.InRange(bounce, 0.39, 0.41);
            Assert.InRange(daisyHum, 7.9, 8.1);
            Assert.True(starHum < 1e-6, "Star grounding must completely eliminate shared power-amp hum");

            // 3. Guitar Cable Capacitance Treble Roll-Off
            var r3 = CompileAndRun("audio-grounding-balanced-hum-junior-guide.md", "Passive Guitar Pickup");
            var v6k = r3.Model.Measurements["v_6khz"].Select(m => 20.0 * Math.Log10(m.Value)).ToArray();
            Assert.Equal(3, v6k.Length);
            output.WriteLine($"Pickup @ 6 kHz: 120pF={v6k[0]:+0.00} dB, 600pF={v6k[1]:+0.00} dB, 1500pF={v6k[2]:+0.00} dB");
            Assert.True(v6k[0] > v6k[1] + 5.0 && v6k[1] > v6k[2] + 5.0, "Longer cable capacitance must roll off 6 kHz treble");
        }

        [Fact]
        public void DecibelsGuide_VoltagePowerGainStagingSnrAndLineMatchWork()
        {
            // 1. Voltage vs Power dB Proof
            var r1 = CompileAndRun("decibels-gain-staging-junior-guide.md", "Decibel Proof");
            Assert.InRange(r1.Model.Measurements["v6_1k"].Single().Value, 1.99, 2.01);
            Assert.InRange(r1.Model.Measurements["v20_1k"].Single().Value, 9.99, 10.01);
            Assert.InRange(r1.Model.Measurements["pad6_1k"].Single().Value, 0.495, 0.505);
            Assert.InRange(r1.Model.Measurements["pad20_1k"].Single().Value, 0.099, 0.101);

            // 2. Gain Staging SNR Penalty (+30 dB improvement!)
            var r2 = CompileAndRun("decibels-gain-staging-junior-guide.md", "Gain Staging Proof");
            double sigBad = r2.Model.Measurements["sig_bad"].Single().Value;
            double noiBad = r2.Model.Measurements["noi_bad"].Single().Value;
            double sigOpt = r2.Model.Measurements["sig_opt"].Single().Value;
            double noiOpt = r2.Model.Measurements["noi_opt"].Single().Value;
            double snrBad = 20.0 * Math.Log10(sigBad / noiBad);
            double snrOpt = 20.0 * Math.Log10(sigOpt / noiOpt);
            output.WriteLine($"Gain Staging: Bad SNR={snrBad:F2} dB vs Optimal SNR={snrOpt:F2} dB (delta=+{snrOpt - snrBad:F2} dB)");
            Assert.InRange(sigBad, 0.99, 1.01);
            Assert.InRange(sigOpt, 0.99, 1.01);
            Assert.InRange(snrBad, 19.9, 20.1);
            Assert.InRange(snrOpt, 49.9, 50.1);

            // 3. Consumer -10 dBV to Pro +4 dBu Matcher
            var r3 = CompileAndRun("decibels-gain-staging-junior-guide.md", "Consumer (-10 dBV");
            double proV = r3.Model.Measurements["pro_v"].Single().Value;
            double proDbu = 20.0 * Math.Log10(proV / 0.77459667);
            output.WriteLine($"Consumer->Pro matcher: Vout={proV:F4} Vrms ({proDbu:+0.00} dBu)");
            Assert.InRange(proV, 1.22, 1.24);
            Assert.InRange(proDbu, 3.95, 4.05);
        }

        [Fact]
        public void AllAudioEssentialsArtifactsFiguresAndLinks_ExistAndResolveCleanly()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles");
            string interactiveDir = FindRepoDirectory("src", "docs", "interactive");
            string figuresDir = FindRepoDirectory("src", "docs", "figures");
            var linkRegex = new Regex(@"\[[^\]]+\]\(([^)#]+)(?:#[^)]*)?\)", RegexOptions.Compiled);

            foreach (var (guide, html, figures) in GuideBundles)
            {
                string guidePath = Path.Combine(articlesDir, guide);
                string htmlPath = Path.Combine(interactiveDir, html);
                Assert.True(File.Exists(guidePath), $"Missing guide: {guidePath}");
                Assert.True(File.Exists(htmlPath), $"Missing interactive lab: {htmlPath}");
                Assert.True(new FileInfo(htmlPath).Length > 8000, $"HTML lab unexpectedly small: {html}");

                string guideText = File.ReadAllText(guidePath);
                string htmlText = File.ReadAllText(htmlPath);
                Assert.Contains(html, guideText);
                Assert.Contains(guide, htmlText);

                foreach (string fig in figures)
                {
                    string figPath = Path.Combine(figuresDir, fig);
                    Assert.True(File.Exists(figPath), $"Missing figure: {figPath}");
                    Assert.True(new FileInfo(figPath).Length > 2000, $"Figure unexpectedly small: {fig}");
                    Assert.Contains(fig, guideText);
                }

                foreach (Match match in linkRegex.Matches(guideText))
                {
                    string target = match.Groups[1].Value.Trim();
                    if (target.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                        target.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    string resolved = Path.GetFullPath(Path.Combine(articlesDir, target));
                    Assert.True(File.Exists(resolved), $"Broken link in {guide}: {target} -> {resolved}");
                }
            }
        }

        private static SpiceCompilationResult CompileAndRun(string guideFile, string titlePrefix)
        {
            string snippet = AllGuideSpiceSnippets
                .Where(row => (string)row[0] == guideFile)
                .Select(row => (Title: (string)row[2], Netlist: (string)row[3]))
                .First(row => row.Title.IndexOf(titlePrefix, StringComparison.OrdinalIgnoreCase) >= 0)
                .Netlist;

            var result = SpiceCompiler.CompileText(snippet);
            Assert.True(result.Success, $"{guideFile} ({titlePrefix}) compile failed: {string.Join("; ", result.Diagnostics)}");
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
