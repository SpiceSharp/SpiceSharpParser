using System;
using System.IO;
using System.Linq;
using SpiceSharpParser.Diagnostics;
using Xunit;

namespace SpiceSharpParser.Tests.Compilation
{
    public sealed class DependencyCycleTests : IDisposable
    {
        private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory(nameof(DependencyCycleTests));

        [Theory]
        [InlineData(".include root.cir")]
        [InlineData(".lib root.cir")]
        public void CompileFile_WhenRootLoadsItself_StopsAtFirstReference(string directive)
        {
            string root = WriteFile("root.cir", "root cycle", directive, "R1 out 0 1k", ".end");

            SpiceCompilationResult result = Compile(root);

            Assert.Single(result.Dependencies);
            SpiceDiagnostic diagnostic = AssertCycle(result, root, 2);
            Assert.Empty(diagnostic.IncludeStack);
            Assert.Contains(result.TranslatedModel.Circuit, entity => entity.Name == "R1");
        }

        [Fact]
        public void CompileText_WhenIncludeIsCircular_SkipsOnlyTheClosingDirective()
        {
            string parent = WriteFile("parent.inc", ".inc parent.inc", ".include shared.inc");
            WriteFile("shared.inc", "*shared");
            string source = string.Join(Environment.NewLine, "in-memory source", ".include parent.inc", ".inc shared.inc", ".end");

            var result = SpiceCompiler.CompileText(
                source,
                parent,
                new SpiceCompileOptions { WorkingDirectory = _directory.FullName, RunLinter = false });

            AssertCycle(result, parent, 1);
            Assert.Equal(
                new[] { SpiceDependencyStatus.Resolved, SpiceDependencyStatus.Circular, SpiceDependencyStatus.Resolved, SpiceDependencyStatus.Resolved },
                result.Dependencies.Select(item => item.Status));
            Assert.Equal(new[] { "*shared", "*shared" }, result.TranslatedModel.Comments);
        }

        [Fact]
        public void CompileFile_WhenRelativePathPointsBackToAncestor_DetectsIncludeCycle()
        {
            string root = WriteFile("root.cir", "indirect cycle", ".include a.inc", ".end");
            string parent = WriteFile("a.inc", ".include nested/b.inc");
            string child = WriteFile("nested/b.inc", ".include ../a.inc");

            SpiceCompilationResult result = Compile(root);

            Assert.Equal(3, result.Dependencies.Count);
            Assert.Equal(parent, Path.GetFullPath(result.Dependencies.Last().ResolvedPath));
            SpiceDiagnostic diagnostic = AssertCycle(result, child, 1);
            Assert.Equal(new[] { root, parent }, diagnostic.IncludeStack.Select(span => span.FilePath));
        }

        [Fact]
        public void CompileFile_WhenSectionLoadsItselfWithDifferentCase_ReportsCircularLibrary()
        {
            string root = WriteFile("root.cir", "section cycle", ".lib models.lib TT", ".end");
            string library = WriteFile("models.lib", ".lib TT", ".lib models.lib tt", ".endl");

            SpiceCompilationResult result = Compile(root);

            Assert.Equal(2, result.Dependencies.Count);
            Assert.Equal("tt", result.Dependencies.Last().LibrarySection);
            SpiceDiagnostic diagnostic = AssertCycle(result, library, 2);
            Assert.Contains($"{library} [TT] -> {library} [tt]", diagnostic.Message);
        }

        [Fact]
        public void CompileFile_WhenDeferredLibraryIncludesItsParent_ReportsFirstBackReference()
        {
            string root = WriteFile("root.cir", "mixed cycle", ".include parts.inc", ".end");
            string parent = WriteFile("parts.inc", ".lib models.lib TT");
            string library = WriteFile("models.lib", ".lib TT", ".include parts.inc", ".endl");

            SpiceCompilationResult result = Compile(root);

            Assert.Equal(3, result.Dependencies.Count);
            Assert.Equal(parent, result.Dependencies.Last().ResolvedPath);
            SpiceDiagnostic diagnostic = AssertCycle(result, library, 2);
            Assert.Equal(new[] { root, parent }, diagnostic.IncludeStack.Select(span => span.FilePath));
        }

        [Fact]
        public void CompileFile_WhenSeparateBranchesLoadAnotherSectionOfSameFile_ExpandsEachReference()
        {
            string root = WriteFile("root.cir", "shared section", ".lib models.lib TT", ".lib models.lib common", ".end");
            WriteFile("models.lib", ".lib TT", ".lib models.lib common", ".endl", ".lib common", "*shared", ".endl");

            SpiceCompilationResult result = Compile(root);

            Assert.True(result.Success, string.Join(Environment.NewLine, result.Diagnostics));
            Assert.Equal(new[] { "TT", "common", "common" }, result.Dependencies.Select(item => item.LibrarySection));
            Assert.Equal(new[] { "*shared", "*shared" }, result.Model.Comments);
        }

        public void Dispose()
        {
            _directory.Delete(recursive: true);
        }

        private static SpiceDiagnostic AssertCycle(SpiceCompilationResult result, string source, int line)
        {
            Assert.False(result.Success);
            SpiceDependency cycle = Assert.Single(result.Dependencies, item => !item.IsResolved);
            Assert.Equal(SpiceDependencyStatus.Circular, cycle.Status);
            SpiceDiagnostic diagnostic = Assert.Single(result.Diagnostics, item => item.Stage == DiagnosticStage.Preprocessor);
            Assert.Equal(SpiceDiagnosticCodes.PreprocessorError, diagnostic.Code);
            Assert.StartsWith("Circular dependency:", diagnostic.Message);
            Assert.Equal(source, diagnostic.Span.FilePath);
            Assert.Equal(line, diagnostic.Span.Start.Line);
            return diagnostic;
        }

        private static SpiceCompilationResult Compile(string path)
        {
            return SpiceCompiler.CompileFile(path, new SpiceCompileOptions { RunLinter = false });
        }

        private string WriteFile(string name, params string[] lines)
        {
            string path = Path.GetFullPath(Path.Combine(_directory.FullName, name));
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllLines(path, lines);
            return path;
        }
    }
}
