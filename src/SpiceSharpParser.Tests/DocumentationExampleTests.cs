using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace SpiceSharpParser.Tests
{
    public class DocumentationExampleTests
    {
        [Fact]
        public void StandaloneCSharpExamples_CompileAsConsoleApplications()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null && !Directory.Exists(Path.Combine(directory.FullName, "docs", "articles")))
            {
                directory = directory.Parent;
            }

            Assert.NotNull(directory);
            string articles = Path.Combine(directory.FullName, "docs", "articles");
            var references = ((string)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES"))
                .Split(Path.PathSeparator)
                .Where(path => Path.GetFileName(path).StartsWith("System.", StringComparison.Ordinal)
                    || Path.GetFileName(path) is "mscorlib.dll" or "netstandard.dll" or "Microsoft.CSharp.dll")
                .Concat(Directory.EnumerateFiles(AppContext.BaseDirectory, "Spice*.dll")
                    .Where(path => !path.EndsWith(".Tests.dll", StringComparison.OrdinalIgnoreCase)))
                .Append(typeof(SyntaxNode).Assembly.Location)
                .Append(typeof(CSharpCompilation).Assembly.Location)
                .Select(path => MetadataReference.CreateFromFile(path));
            var compilation = CSharpCompilation.Create(
                "DocumentationExample",
                references: references,
                options: new CSharpCompilationOptions(OutputKind.ConsoleApplication));

            // Compile each program in isolation, without implicit usings or helpers from other examples.
            var errors = new List<string>();
            int programs = 0;
            foreach (string file in Directory.EnumerateFiles(articles, "*.md", SearchOption.AllDirectories))
            {
                string markdown = File.ReadAllText(file);
                foreach (Match block in Regex.Matches(markdown, @"(?ms)^```csharp\r?\n(.*?)^```"))
                {
                    string code = block.Groups[1].Value;
                    if (!Regex.IsMatch(code, @"(?m)^using "))
                    {
                        continue;
                    }

                    programs++;
                    var tree = CSharpSyntaxTree.ParseText(code, path: Path.GetRelativePath(articles, file), cancellationToken: TestContext.Current.CancellationToken);
                    int offset = markdown.Take(block.Groups[1].Index).Count(c => c == '\n');
                    foreach (var diagnostic in compilation.AddSyntaxTrees(tree).GetDiagnostics(TestContext.Current.CancellationToken))
                    {
                        if (diagnostic.Severity == DiagnosticSeverity.Error)
                        {
                            int line = offset + diagnostic.Location.GetLineSpan().StartLinePosition.Line + 1;
                            errors.Add($"{tree.FilePath}:{line} {diagnostic.Id} {diagnostic.GetMessage()}");
                        }
                    }
                }
            }

            Assert.True(programs > 0, "No standalone C# examples found.");
            Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
        }
    }
}
