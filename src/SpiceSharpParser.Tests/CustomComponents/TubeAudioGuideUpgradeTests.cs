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
            "audio/audio-circuits-spice-junior-handbook.md",
            "audio/audio-grounding-balanced-hum-junior-guide.md",
            "audio/decibels-gain-staging-junior-guide.md",
            "audio/guitar-pedals-clipping-junior-guide.md",
            "audio/opamp-audio-junior-guide.md",
            "audio/speaker-impedance-plots-junior-guide.md",
            "audio/speaker-headphone-response-junior-guide.md",
            "audio/transistor-preamp-junior-guide.md",
            "audio/transistor-amp-speaker-power-junior-guide.md",
            "solver/labs/solver-lab-17-custom-audio-component-junior-guide.md",
            "tubes/power-tubes-junior-guide.md",
            "tubes/tube-output-power-transformer-junior-guide.md",
            "tubes/tube-self-bias-junior-guide.md",
            "tubes/tube-push-pull-junior-guide.md",
            "tubes/tube-transformer-junior-guide.md",
            "tubes/tube-guitar-overdrive-junior-guide.md",
            "tubes/tube-coupling-bandwidth-junior-guide.md",
            "tubes/tube-nfb-damping-junior-guide.md",
            "tubes/tube-phase-splitter-junior-guide.md",
            "tubes/tube-power-supply-sag-junior-guide.md",
            "tubes/tube-volume-bright-cap-junior-guide.md",
            "tubes/tube-soa-dissipation-junior-guide.md",
            "tubes/tube-riaa-phono-junior-guide.md",
            "tubes/tube-realtime-tran-junior-guide.md",
            "tubes/tube-blocking-distortion-junior-guide.md",
            "tubes/tube-aliasing-oversampling-junior-guide.md",
            "tubes/tube-schur-mna-junior-guide.md",
            "tubes/tube-ultralinear-srpp-junior-guide.md",
            "tubes/tube-cold-clipper-pre-eq-junior-guide.md",
            "tubes/tube-audio-wave-lab.md",
            "tubes/koren-tube-model-guide.md",
            "tubes/vacuum-tube-characteristics.md",
            "tubes/tube-circuits-junior-labs.md",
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

                    string resolved = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path), withoutAnchor));
                    Assert.True(
                        File.Exists(resolved) || Directory.Exists(resolved),
                        $"Broken link '{target}' in {file} (resolved: {resolved}).");
                }
            }
        }

        [Fact]
        public void AudioSpecsDecoderGuide_HasNewPlotAndCoreExamples()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles", "audio");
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

            string indexText = File.ReadAllText(Path.Combine(articlesDir, "README.md"));
            Assert.Contains("audio-specs-decoder-junior-guide.md", indexText);
        }

        [Fact]
        public void AudioAmplifierClassesGuide_ExistsAndLinksResolve()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles", "audio");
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

            string indexText = File.ReadAllText(Path.Combine(articlesDir, "README.md"));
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
