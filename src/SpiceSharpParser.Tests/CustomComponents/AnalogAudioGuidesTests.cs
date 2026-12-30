using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using SpiceSharpParser.Common;
using SpiceSharpParser.Testing;
using Xunit;

namespace SpiceSharpParser.Tests.CustomComponents
{
    public class AnalogAudioGuidesTests
    {
        private static readonly string[] NewGuides =
        {
            "analog-audio-signal-chain-levels-junior-guide.md",
            "audio-filters-eq-tone-controls-junior-guide.md",
            "audio-noise-distortion-troubleshooter-junior-guide.md",
        };

        private static readonly string[] NewFigures =
        {
            "audio-signal-chain-levels-plot.svg",
            "audio-filters-eq-plot.svg",
            "audio-noise-distortion-plot.svg",
        };

        [Fact]
        public void NewAnalogAudioGuides_HaveBeginnerLayerVisualSummaryAndValidLinks()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles", "audio");
            string figuresDir = FindRepoDirectory("src", "docs", "figures");
            var linkRegex = new Regex(@"!?\[[^\]]*\]\(([^)]+)\)", RegexOptions.Compiled);

            foreach (string file in NewGuides)
            {
                string path = Path.Combine(articlesDir, file);
                Assert.True(File.Exists(path), $"Missing guide: {path}");
                string text = File.ReadAllText(path);

                Assert.Contains("If You're Still Confused, Start With These Six Sentences", text);
                Assert.Contains("### What This Guide Is NOT", text);
                Assert.Contains("## Visual Summary: How to Read", text);
                Assert.Contains("30-Second Sanity Check", text);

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

            foreach (string figure in NewFigures)
            {
                string figurePath = Path.Combine(figuresDir, figure);
                Assert.True(File.Exists(figurePath), $"Missing figure: {figurePath}");
                Assert.True(new FileInfo(figurePath).Length > 5000, $"Figure too small: {figurePath}");
            }
        }

        [Fact]
        public void SignalChainGuide_ContainsLevelsImpedanceAndCableExamples()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles", "audio");
            string text = File.ReadAllText(Path.Combine(articlesDir, "analog-audio-signal-chain-levels-junior-guide.md"));

            Assert.Contains("audio-signal-chain-levels-plot.svg", text);
            Assert.Contains("+4 dBu", text);
            Assert.Contains("−10 dBV", text);
            Assert.Contains("Z_in ≥ 10 × Z_out", text);
            Assert.Contains("−0.83 dB", text);
            Assert.Contains("159 Hz", text);
            Assert.Contains("15.9 kHz", text);
            Assert.Contains("8 m", text);
            Assert.Contains("50 W", text);
            Assert.Contains("2.50 A RMS", text);
        }

        [Fact]
        public void FiltersAndToneControlsGuide_ContainsFilterFamiliesQAndCrossoverExamples()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles", "audio");
            string text = File.ReadAllText(Path.Combine(articlesDir, "audio-filters-eq-tone-controls-junior-guide.md"));

            Assert.Contains("audio-filters-eq-plot.svg", text);
            Assert.Contains("Low-pass", text);
            Assert.Contains("High-pass", text);
            Assert.Contains("Band-pass", text);
            Assert.Contains("Notch", text);
            Assert.Contains("Baxandall", text);
            Assert.Contains("dB/oct", text);
            Assert.Contains("Q = 0.707", text);
            Assert.Contains("critically damped", text);
            Assert.DoesNotContain("Q = 0.5 (overdamped)", text);
            Assert.Contains("+14 dB", text);
            Assert.Contains("2.5 kHz", text);
            Assert.Contains("0.509 mH", text);
            Assert.Contains("7.96 µF", text);
        }

        [Fact]
        public void NoiseAndDistortionGuide_ContainsNoiseSourcesMeasurementsAndDiagnostics()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles", "audio");
            string text = File.ReadAllText(Path.Combine(articlesDir, "audio-noise-distortion-troubleshooter-junior-guide.md"));

            Assert.Contains("audio-noise-distortion-plot.svg", text);
            Assert.Contains("50/60 Hz", text);
            Assert.Contains("100/120 Hz", text);
            Assert.Contains("thermal noise", text);
            Assert.Contains("1.82 µV RMS", text);
            Assert.Contains("THD", text);
            Assert.Contains("SINAD", text);
            Assert.Contains("IMD", text);
            Assert.Contains("≈ 88 dB", text);
            Assert.Contains("−10 dBFS", text);
            Assert.Contains("Never lift the mains safety earth", text);
        }

        [Fact]
        public void NewGuides_AreLinkedFromDocsNavigationAndHandbook()
        {
            string docsDir = FindRepoDirectory("src", "docs");
            string indexText = File.ReadAllText(Path.Combine(docsDir, "articles", "audio", "README.md"));
            string learningPathsText = File.ReadAllText(Path.Combine(docsDir, "learning-paths.md"));
            string handbookText = File.ReadAllText(Path.Combine(docsDir, "articles", "audio", "audio-circuits-spice-junior-handbook.md"));

            foreach (string guide in NewGuides)
            {
                Assert.Contains(guide, indexText);
                Assert.Contains(guide, learningPathsText);
                Assert.Contains(guide, handbookText);
            }
        }

        [Fact]
        public void NewAnalogAudioGuides_SpiceSnippetsCompileAndRun()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles", "audio");
            var fenceRegex = new Regex(@"```spice\r?\n(.*?)```", RegexOptions.Singleline);

            foreach (string guide in NewGuides)
            {
                string markdown = File.ReadAllText(Path.Combine(articlesDir, guide));
                int index = 0;
                foreach (Match match in fenceRegex.Matches(markdown))
                {
                    index++;
                    string snippet = match.Groups[1].Value.Trim();
                    if (!snippet.Contains(".END", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    SpiceCompilationResult result = SpiceCompiler.CompileText(snippet);
                    string title = snippet.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];
                    Assert.True(
                        result.Success,
                        $"{guide} snippet #{index} ({title}) failed to compile:{Environment.NewLine}{string.Join(Environment.NewLine, result.Diagnostics)}");
                    Assert.NotNull(result.Model);
                    SpiceSimulationTestHelper.RunSimulations(result.Model);

                    foreach (var four in result.Model.FourierAnalyses)
                    {
                        Assert.True(four.Success, $"{guide} snippet #{index} .FOUR failed: {four.ErrorMessage}");
                    }
                }
            }
        }

        [Fact]
        public void AnalogAudioFigureGenerator_IsRegisteredInPlots()
        {
            string toolsDir = FindRepoDirectory("tools", "docs-figures");
            string generatorPath = Path.Combine(toolsDir, "analog_audio_guides.py");
            Assert.True(File.Exists(generatorPath));

            string generatorText = File.ReadAllText(generatorPath);
            Assert.Contains("audio-signal-chain-levels", generatorText);
            Assert.Contains("audio-filters-eq", generatorText);
            Assert.Contains("audio-noise-distortion", generatorText);
            Assert.Contains("Q = 0.5 (critically damped)", generatorText);
            Assert.Contains("20.0 V", generatorText);
            Assert.Contains("xtick_labels", generatorText);

            string plotsText = File.ReadAllText(Path.Combine(toolsDir, "plots.py"));
            Assert.Contains("import analog_audio_guides", plotsText);
            Assert.Contains("analog_audio_guides.draw()", plotsText);
        }

        [Fact]
        public void DocumentationIndex_ReachesEveryArticleAndInteractiveLab()
        {
            string docsDir = FindRepoDirectory("src", "docs");
            var remaining = new HashSet<string>(Directory.EnumerateFiles(docsDir, "*.md", SearchOption.AllDirectories));
            remaining.UnionWith(Directory.EnumerateFiles(Path.Combine(docsDir, "interactive"), "*.html"));
            var pending = new Queue<string>();
            pending.Enqueue(Path.Combine(docsDir, "index.md"));

            while (pending.TryDequeue(out string path))
            {
                if (!remaining.Remove(path) || !path.EndsWith(".md", StringComparison.Ordinal))
                {
                    continue;
                }

                foreach (Match link in Regex.Matches(File.ReadAllText(path), @"\]\(([\w./-]+\.(?:md|html))(?=[#?)])"))
                {
                    pending.Enqueue(Path.GetFullPath(link.Groups[1].Value, Path.GetDirectoryName(path)));
                }
            }

            Assert.True(remaining.Count == 0, $"Unreachable from the documentation index: {string.Join(", ", remaining)}");
        }

        [Fact]
        public void InteractiveLabs_LinkToExistingArticles()
        {
            string interactiveDir = FindRepoDirectory("src", "docs", "interactive");
            foreach (string lab in Directory.EnumerateFiles(interactiveDir, "*.html"))
            {
                // Some labs also build links inside JavaScript strings.
                foreach (Match link in Regex.Matches(File.ReadAllText(lab), @"\.\./articles/[\w./-]+\.md"))
                {
                    string article = Path.GetFullPath(link.Value, interactiveDir);
                    Assert.True(File.Exists(article), $"Broken article link '{link.Value}' in {lab}.");
                }
            }
        }

        [Fact]
        public void AllDocumentationMarkdown_HasValidLinksBalancedDetailsAndConsistentTables()
        {
            string docsDir = FindRepoDirectory("src", "docs");
            var linkRegex = new Regex(@"!?\[[^\]]*\]\(([^)]+)\)", RegexOptions.Compiled);

            foreach (string path in Directory.GetFiles(docsDir, "*.md", SearchOption.AllDirectories))
            {
                string text = File.ReadAllText(path);
                Assert.Equal(Regex.Matches(text, "<details>").Count, Regex.Matches(text, "</details>").Count);
                Assert.Equal(0, Regex.Matches(text, @"(?m)^\s*```").Count % 2);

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

                    string relative = target.Split('#')[0];
                    if (string.IsNullOrEmpty(relative))
                    {
                        continue;
                    }

                    string resolved = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(path), relative));
                    Assert.True(
                        File.Exists(resolved) || Directory.Exists(resolved),
                        $"Broken link '{target}' in {path} (resolved: {resolved}).");
                }

                bool inFence = false;
                int? tableColumns = null;
                string[] lines = text.Replace("\r\n", "\n").Split('\n');
                for (int i = 0; i < lines.Length; i++)
                {
                    string trimmed = lines[i].Trim();
                    if (trimmed.StartsWith("```", StringComparison.Ordinal))
                    {
                        inFence = !inFence;
                        tableColumns = null;
                        continue;
                    }

                    if (inFence)
                    {
                        continue;
                    }

                    if (trimmed.StartsWith("|", StringComparison.Ordinal) && trimmed.EndsWith("|", StringComparison.Ordinal))
                    {
                        int unescapedPipes = 0;
                        for (int c = 0; c < trimmed.Length; c++)
                        {
                            if (trimmed[c] == '|' && (c == 0 || trimmed[c - 1] != '\\'))
                            {
                                unescapedPipes++;
                            }
                        }

                        int columns = unescapedPipes - 1;
                        if (tableColumns == null)
                        {
                            tableColumns = columns;
                        }
                        else
                        {
                            Assert.True(
                                tableColumns == columns,
                                $"Inconsistent Markdown table in {path}:{i + 1}: got {columns} columns, expected {tableColumns}. Check unescaped '|' inside cells.");
                        }
                    }
                    else
                    {
                        tableColumns = null;
                    }
                }
            }
        }

        [Fact]
        public void AudioAndTubeGuides_HaveBalancedCollapsibleBeginnerSections()
        {
            string articlesDir = FindRepoDirectory("src", "docs", "articles");
            string[] prefixes =
            {
                "analog-audio-", "audio-", "decibels-", "guitar-", "koren-", "opamp-",
                "pentode-", "power-tubes-", "solver-lab-17-", "speaker-", "transistor-",
                "triode-", "tube-", "vacuum-tube-",
            };
            int guidesWithDetails = 0;

            foreach (string path in Directory.GetFiles(articlesDir, "*.md", SearchOption.AllDirectories))
            {
                string name = Path.GetFileName(path);
                bool isAudioOrTubeGuide = false;
                foreach (string prefix in prefixes)
                {
                    if (name.StartsWith(prefix, StringComparison.Ordinal))
                    {
                        isAudioOrTubeGuide = true;
                        break;
                    }
                }

                if (!isAudioOrTubeGuide)
                {
                    continue;
                }

                string text = File.ReadAllText(path);
                int open = Regex.Matches(text, "<details>").Count;
                int close = Regex.Matches(text, "</details>").Count;
                Assert.Equal(open, close);
                if (open > 0)
                {
                    guidesWithDetails++;
                }
            }

            Assert.True(guidesWithDetails >= 30, $"Expected most audio/tube guides to use collapsible beginner sections; found {guidesWithDetails}.");
            foreach (string guide in NewGuides)
            {
                string text = File.ReadAllText(Path.Combine(articlesDir, "audio", guide));
                Assert.Contains("<details>", text);
                Assert.Contains("(click to expand", text);
            }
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
