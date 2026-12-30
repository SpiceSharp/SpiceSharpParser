using System;
using System.IO;
using System.Linq;
using SpiceSharp;
using SpiceSharp.Components;
using SpiceSharp.Simulations;
using SpiceSharpParser.CustomComponents.Analog;
using Xunit;

namespace SpiceSharpParser.Tests.CustomComponents
{
    public class TriodePentodeNewtonJuniorGuideTests
    {
        [Fact]
        public void GuidesContainBeginnerExplanationsGraphGuidesExamplesAndLabCheckpoints()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles", "tubes");
            string interactiveDir = FindRepoDirectory("src", "docs", "interactive");
            string figuresDir = FindRepoDirectory("src", "docs", "figures");

            string triode = File.ReadAllText(Path.Combine(articlesDir, "triode-junior-guide.md"));
            string pentode = File.ReadAllText(Path.Combine(articlesDir, "pentode-junior-guide.md"));
            string newton = File.ReadAllText(Path.Combine(articlesDir, "tube-newton-koren-junior-guide.md"));

            Assert.Contains("If You're Still Confused, Start With These Six Sentences", triode);
            Assert.Contains("What a Triode Is NOT", triode);
            Assert.Contains("Visual Summary: How to Read the Triode Graphs", triode);
            Assert.Contains("Worked Example 3", triode);
            Assert.Contains("Worked Example 4", triode);
            Assert.Contains("Guided Exercises in the Animated Triode Lab", triode);
            Assert.Contains("triode-junior-animation.html", triode);

            Assert.Contains("If You're Still Confused, Start With These Six Sentences", pentode);
            Assert.Contains("What a Pentode Is NOT", pentode);
            Assert.Contains("Visual Summary: How to Read the Pentode Graphs", pentode);
            Assert.Contains("Worked Example 3", pentode);
            Assert.Contains("Worked Example 4", pentode);
            Assert.Contains("Guided Exercises in the Animated Pentode Lab", pentode);
            Assert.Contains("pentode-junior-animation.html", pentode);

            Assert.Contains("If You're Still Confused, Start With These Six Sentences", newton);
            Assert.Contains("What This Lab Is NOT", newton);
            Assert.Contains("Visual Summary: How to Read the Lab 13 Graphs", newton);
            Assert.Contains("Guided Exercises in Interactive Lab 13", newton);
            Assert.Contains("?story=three", newton);
            Assert.Contains("tube-newton-koren-lab.html", newton);

            foreach (string figure in new[]
            {
                "triode-how-it-works-diagram.svg",
                "triode-two-circuits-plot.svg",
                "triode-seven-tubes-plot.svg",
                "triode-circuits-schematic-diagram.svg",
                "pentode-evolution-diagram.svg",
                "pentode-three-modes-diagram.svg",
                "pentode-three-modes-plot.svg",
                "pentode-five-tubes-plot.svg",
                "koren-pentode-plot.svg",
                "tube-lab-newton-koren-plot.svg",
                "tube-lab-newton-koren-diagram.svg",
            })
            {
                string path = Path.Combine(figuresDir, figure);
                Assert.True(File.Exists(path), $"Missing figure: {path}");
                Assert.True(new FileInfo(path).Length > 2000, $"Figure unexpectedly small: {figure}");
            }

            foreach (string html in new[]
            {
                "triode-junior-animation.html",
                "pentode-junior-animation.html",
                "tube-newton-koren-lab.html",
            })
            {
                string htmlPath = Path.Combine(interactiveDir, html);
                string text = File.ReadAllText(htmlPath);
                Assert.True(File.Exists(htmlPath));
                Assert.Contains("exerciseCheck", text);
                Assert.Contains("check-line", text);
                Assert.Contains("Checkpoint reached", text);
                Assert.Contains("URLSearchParams(location.search)", text);
                Assert.Contains("aria-label", text);
            }

            string triodeLab = File.ReadAllText(Path.Combine(interactiveDir, "triode-junior-animation.html"));
            Assert.Contains("power300b", triodeLab);
            Assert.Contains("STORY_CHECKS", triodeLab);

            string pentodeLab = File.ReadAllText(Path.Combine(interactiveDir, "pentode-junior-animation.html"));
            Assert.Contains("kink", pentodeLab);
            Assert.Contains("STORY_CHECKS", pentodeLab);
            Assert.Contains("screen-stopper resistor", pentodeLab);

            string newtonLab = File.ReadAllText(Path.Combine(interactiveDir, "tube-newton-koren-lab.html"));
            Assert.Contains("data-story=\"overdrive\"", newtonLab);
            Assert.Contains("+2.2 V Grid Overdrive", newtonLab);
            Assert.Contains("Math.abs(fErr) < 1e-9", newtonLab);
        }

        [Fact]
        public void TriodeQuickstart_GainStageAndCathodeFollowerMatchDocumentedOutputs()
        {
            var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

            var gain = new Circuit(
                new VoltageSource("VB", "b", "0", 250.0),
                new Resistor("RP", "b", "p", 100_000.0),
                new VoltageSource("VG", "g", "0", -2.0));
            analog.AddEcc83(gain, "X1", "p", "g", "0");
            double vpCold = ReadNodeVoltage(gain, "p");

            var gainHot = new Circuit(
                new VoltageSource("VB", "b", "0", 250.0),
                new Resistor("RP", "b", "p", 100_000.0),
                new VoltageSource("VG", "g", "0", -1.0));
            analog.AddEcc83(gainHot, "X1", "p", "g", "0");
            double vpHot = ReadNodeVoltage(gainHot, "p");

            Assert.InRange(vpCold, 198.0, 202.0);
            Assert.InRange(vpHot, 139.0, 144.0);
            Assert.InRange(vpHot - vpCold, -61.0, -57.0);

            var follower = new Circuit(
                new VoltageSource("VB", "b", "0", 250.0),
                new VoltageSource("VIN", "g", "0", 100.0),
                new Resistor("RK", "k", "0", 18_000.0));
            analog.Add12Bh7A(follower, "X1", "b", "g", "k");
            double vkLow = ReadNodeVoltage(follower, "k");

            var followerHigh = new Circuit(
                new VoltageSource("VB", "b", "0", 250.0),
                new VoltageSource("VIN", "g", "0", 140.0),
                new Resistor("RK", "k", "0", 18_000.0));
            analog.Add12Bh7A(followerHigh, "X1", "b", "g", "k");
            double vkHigh = ReadNodeVoltage(followerHigh, "k");

            Assert.InRange(vkLow, 105.5, 107.5);
            Assert.InRange(vkHigh, 142.5, 145.0);
            Assert.InRange(vkHigh - vkLow, 36.5, 38.0);
        }

        [Fact]
        public void PentodeQuickstart_AllThreeWiringModesMatchDocumentedCurrents()
        {
            var analog = AnalogSubcircuitLibrary.LoadBuiltIn();

            foreach (double vp in new[] { 250.0, 300.0 })
            {
                var pentode = new Circuit(
                    new VoltageSource("VP", "p", "0", vp),
                    new VoltageSource("VS", "s", "0", 250.0),
                    new VoltageSource("VG", "g", "0", -13.5));
                analog.AddEl34(pentode, "X1", "p", "s", "g", "0");
                double ipPent = ReadSourceCurrentMa(pentode, "VP");
                double ig2Pent = ReadSourceCurrentMa(pentode, "VS");

                var triode = new Circuit(
                    new VoltageSource("VP", "p", "0", vp),
                    new VoltageSource("VG", "g", "0", -13.5));
                analog.AddEl34(triode, "X1", "p", "p", "g", "0");
                double itotTri = ReadSourceCurrentMa(triode, "VP");

                if (Math.Abs(vp - 250.0) < 0.1)
                {
                    Assert.InRange(ipPent, 98.0, 101.0);
                    Assert.InRange(ig2Pent, 14.0, 15.5);
                    Assert.InRange(itotTri, 112.5, 116.0);
                }
                else
                {
                    Assert.InRange(ipPent, 100.5, 104.0);
                    Assert.InRange(ig2Pent, 14.0, 15.5);
                    Assert.InRange(itotTri, 178.0, 183.5);
                }
            }
        }

        private static double ReadNodeVoltage(Circuit circuit, string node)
        {
            var op = new OP("op");
            var export = new RealVoltageExport(op, node);
            double value = 0;
            foreach (int _ in op.Run(circuit))
            {
                value = export.Value;
            }

            return value;
        }

        private static double ReadSourceCurrentMa(Circuit circuit, string source)
        {
            var op = new OP("op");
            var export = new RealPropertyExport(op, source, "i");
            double value = 0;
            foreach (int _ in op.Run(circuit))
            {
                value = -export.Value * 1000.0;
            }

            return value;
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
