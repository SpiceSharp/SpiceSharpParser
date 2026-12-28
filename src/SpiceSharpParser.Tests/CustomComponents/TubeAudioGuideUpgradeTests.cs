using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Xunit;

namespace SpiceSharpParser.Tests.CustomComponents
{
    public class TubeAudioGuideUpgradeTests
    {
        private static readonly string[] UpgradedGuideFiles =
        {
            "audio-circuits-spice-junior-handbook.md",
            "audio-grounding-balanced-hum-junior-guide.md",
            "decibels-gain-staging-junior-guide.md",
            "guitar-pedals-clipping-junior-guide.md",
            "opamp-audio-junior-guide.md",
            "speaker-impedance-plots-junior-guide.md",
            "speaker-headphone-response-junior-guide.md",
            "transistor-preamp-junior-guide.md",
            "transistor-amp-speaker-power-junior-guide.md",
            "solver-lab-17-custom-audio-component-junior-guide.md",
            "power-tubes-junior-guide.md",
            "tube-output-power-transformer-junior-guide.md",
            "tube-self-bias-junior-guide.md",
            "tube-push-pull-junior-guide.md",
            "tube-transformer-junior-guide.md",
            "tube-guitar-overdrive-junior-guide.md",
            "tube-coupling-bandwidth-junior-guide.md",
            "tube-nfb-damping-junior-guide.md",
            "tube-phase-splitter-junior-guide.md",
            "tube-power-supply-sag-junior-guide.md",
            "tube-volume-bright-cap-junior-guide.md",
            "tube-soa-dissipation-junior-guide.md",
            "tube-riaa-phono-junior-guide.md",
            "tube-realtime-tran-junior-guide.md",
            "tube-blocking-distortion-junior-guide.md",
            "tube-aliasing-oversampling-junior-guide.md",
            "tube-schur-mna-junior-guide.md",
            "tube-ultralinear-srpp-junior-guide.md",
            "tube-cold-clipper-pre-eq-junior-guide.md",
            "tube-audio-wave-lab.md",
            "koren-tube-model-guide.md",
            "vacuum-tube-characteristics.md",
            "tube-circuits-junior-labs.md",
        };

        [Fact]
        public void UpgradedTubeAndAudioGuides_HaveBeginnerLayerAndVisualSummaryAndValidLinks()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles");
            var linkRegex = new Regex(@"!?\[[^\]]*\]\(([^)]+)\)", RegexOptions.Compiled);

            foreach (string file in UpgradedGuideFiles)
            {
                string path = Path.Combine(articlesDir, file);
                Assert.True(File.Exists(path), $"Missing guide: {path}");
                string text = File.ReadAllText(path);

                Assert.Contains("If You're Still Confused, Start With These Six Sentences", text);
                Assert.Contains("## Visual Summary: How to Read", text);

                foreach (Match match in linkRegex.Matches(text))
                {
                    string target = match.Groups[1].Value.Trim();
                    if (target.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                        target.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                        target.StartsWith("#", StringComparison.Ordinal) ||
                        target.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    string withoutAnchor = target.Split('#')[0];
                    if (string.IsNullOrEmpty(withoutAnchor))
                    {
                        continue;
                    }

                    string resolved = Path.GetFullPath(Path.Combine(articlesDir, withoutAnchor));
                    Assert.True(
                        File.Exists(resolved) || Directory.Exists(resolved),
                        $"Broken link '{target}' in {file} (resolved: {resolved}).");
                }
            }
        }

        [Fact]
        public void AudioSpecsDecoderGuide_HasNewPlotAndCoreExamples()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles");
            string figuresDir = FindRepoDirectory("src", "docs", "figures");
            string guidePath = Path.Combine(articlesDir, "audio-specs-decoder-junior-guide.md");
            string plotPath = Path.Combine(figuresDir, "audio-specs-decoder-plot.svg");

            Assert.True(File.Exists(guidePath));
            Assert.True(File.Exists(plotPath));
            Assert.True(new FileInfo(plotPath).Length > 5000);

            string text = File.ReadAllText(guidePath);
            Assert.Contains("audio-specs-decoder-plot.svg", text);
            Assert.Contains("RMS power", text);
            Assert.Contains("THD", text);
            Assert.Contains("SNR", text);
            Assert.Contains("headroom", text);
            Assert.Contains("+0.05 dB", text);
            Assert.Contains("+2.15 dB", text);
            Assert.Contains("30-Second Sanity Check", text);

            string indexText = File.ReadAllText(Path.Combine(FindRepoDirectory("src", "docs"), "index.md"));
            Assert.Contains("audio-specs-decoder-junior-guide.md", indexText);
        }

        [Fact]
        public void AudioAmplifierClassesGuide_ExistsAndLinksResolve()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles");
            string path = Path.Combine(articlesDir, "audio-amplifier-classes-junior-guide.md");
            Assert.True(File.Exists(path));
            string text = File.ReadAllText(path);
            Assert.Contains("If You're Still Confused, Start With These Six Sentences", text);
            Assert.Contains("Class A", text);
            Assert.Contains("Class AB", text);
            Assert.Contains("Class D", text);
            Assert.Contains("OTL", text);
            Assert.Contains("BTL", text);
            Assert.Contains("30-Second Sanity Check", text);

            var linkRegex = new Regex(@"!?\[[^\]]*\]\(([^)]+)\)", RegexOptions.Compiled);
            foreach (Match match in linkRegex.Matches(text))
            {
                string target = match.Groups[1].Value.Trim();
                if (target.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    target.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                    target.StartsWith("#", StringComparison.Ordinal) ||
                    target.StartsWith("file://", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                string withoutAnchor = target.Split('#')[0];
                string resolved = Path.GetFullPath(Path.Combine(articlesDir, withoutAnchor));
                Assert.True(
                    File.Exists(resolved) || Directory.Exists(resolved),
                    $"Broken link '{target}' in audio-amplifier-classes-junior-guide.md (resolved: {resolved}).");
            }

            string indexText = File.ReadAllText(Path.Combine(FindRepoDirectory("src", "docs"), "index.md"));
            Assert.Contains("audio-amplifier-classes-junior-guide.md", indexText);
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
