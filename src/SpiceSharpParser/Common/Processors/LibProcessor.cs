using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SpiceSharpParser.Common.FileSystem;
using SpiceSharpParser.Common.Validation;
using SpiceSharpParser.Lexers.Netlist.Spice;
using SpiceSharpParser.Models.Netlist.Spice;
using SpiceSharpParser.Models.Netlist.Spice.Objects;
using SpiceSharpParser.Parsers.Netlist.Spice;

namespace SpiceSharpParser.Common.Processors
{
    /// <summary>
    /// Preprocess .lib statements with 2 parameters from netlist file.
    /// </summary>
    public class LibProcessor : IProcessor
    {
        private static readonly StringComparer PathComparer = Path.DirectorySeparatorChar == '\\'
            ? StringComparer.OrdinalIgnoreCase
            : StringComparer.Ordinal;

        /// <summary>
        /// Initializes a new instance of the <see cref="LibProcessor"/> class.
        /// </summary>
        /// <param name="fileReader">File reader.</param>
        /// <param name="tokenProviderPool">Token provider.</param>
        /// <param name="spiceNetlistParser">Single spice netlist parser.</param>
        /// <param name="includesPreprocessor">Includes preprocessor.</param>
        /// <param name="initialDirectoryPathProvider">Initial directory path provider.</param>
        /// <param name="lexerSettings">Lexer settings.</param>
        public LibProcessor(
            IFileReader fileReader,
            ISpiceTokenProviderPool tokenProviderPool,
            ISingleSpiceNetlistParser spiceNetlistParser,
            IProcessor includesPreprocessor,
            Func<string> initialDirectoryPathProvider,
            SpiceLexerSettings lexerSettings)
        {
            TokenProviderPool = tokenProviderPool ?? throw new ArgumentNullException(nameof(tokenProviderPool));
            IncludesPreprocessor = includesPreprocessor ?? throw new ArgumentNullException(nameof(includesPreprocessor));
            SpiceNetlistParser = spiceNetlistParser ?? throw new ArgumentNullException(nameof(spiceNetlistParser));
            FileReader = fileReader ?? throw new ArgumentNullException(nameof(fileReader));
            InitialDirectoryPathProvider = initialDirectoryPathProvider ?? throw new ArgumentNullException(nameof(initialDirectoryPathProvider));
            LexerSettings = lexerSettings ?? throw new ArgumentNullException(nameof(lexerSettings));
        }

        public SpiceLexerSettings LexerSettings { get; }

        public ISpiceTokenProviderPool TokenProviderPool { get; }

        /// <summary>
        /// Gets the initial directory path.
        /// </summary>
        public string InitialDirectoryPath => InitialDirectoryPathProvider() ?? Directory.GetCurrentDirectory();

        /// <summary>
        /// Gets the file reader.
        /// </summary>
        public IFileReader FileReader { get; }

        /// <summary>
        /// Gets or sets an optional callback that records dependency resolution attempts.
        /// </summary>
        public Action<SpiceDependency> DependencyRecorder { get; set; }

        /// <summary>
        /// Gets the SPICE netlist parser.
        /// </summary>
        public ISingleSpiceNetlistParser SpiceNetlistParser { get; }

        /// <summary>
        /// Gets the include preprocessor.
        /// </summary>
        public IProcessor IncludesPreprocessor { get; }

        /// <summary>
        /// Gets or sets validation.
        /// </summary>
        public ValidationEntryCollection Validation { get; set; }

        internal Func<
            string,
            string,
            SpiceLexerSettings,
            SingleSpiceNetlistParserSettings,
            SpiceNetlist> SourceParser { get; set; }

        protected Func<string> InitialDirectoryPathProvider { get; }

        /// <summary>
        /// Reads .include statements.
        /// </summary>
        /// <param name="statements">Netlist model to search for .include statements.</param>
        public Statements Process(Statements statements)
        {
            if (statements == null)
            {
                throw new ArgumentNullException(nameof(statements));
            }

            var libraryCache = new Dictionary<string, CachedLibraryFile>(PathComparer);
            return Process(statements, InitialDirectoryPath, libraryCache);
        }

        /// <summary>
        /// Reads .include statements.
        /// </summary>
        /// <param name="statements">Netlist model to search for .include statements.</param>
        /// <param name="currentDirectoryPath">Current directory path.</param>
        /// <param name="libraryCache">Cache of already-parsed library files for this pass.</param>
        private Statements Process(
            Statements statements,
            string currentDirectoryPath,
            Dictionary<string, CachedLibraryFile> libraryCache)
        {
            bool libFound = ReadLibs(statements, currentDirectoryPath, libraryCache);

            while (libFound)
            {
                ProcessIncludes(statements, currentDirectoryPath);
                libFound = ReadLibs(statements, currentDirectoryPath, libraryCache);
            }

            return statements;
        }

        private void ProcessIncludes(Statements statements, string currentDirectoryPath)
        {
            if (IncludesPreprocessor is IncludesProcessor includesProcessor)
            {
                includesProcessor.Process(statements, currentDirectoryPath);
            }
            else
            {
                IncludesPreprocessor.Process(statements);
            }
        }

        private bool ReadLibs(
            Statements statements,
            string currentDirectoryPath,
            Dictionary<string, CachedLibraryFile> libraryCache)
        {
            bool result = false;
            var subCircuits = statements.Where(statement => statement is SubCircuit).Cast<SubCircuit>().ToList();
            if (subCircuits.Any())
            {
                foreach (SubCircuit subCircuit in subCircuits)
                {
                    var subCircuitLibs = subCircuit.Statements.Where(statement => statement is Control c && (c.Name.ToLower() == "lib")).Cast<Control>().ToList();

                    foreach (Control include in subCircuitLibs)
                    {
                        result = true;
                        ReadSingleLib(subCircuit.Statements, currentDirectoryPath, include, libraryCache);
                    }
                }
            }

            var libs = statements.Where(statement => statement is Control c && (c.Name.ToLower() == "lib")).Cast<Control>().ToList();

            if (libs.Any())
            {
                result = true;
                foreach (Control include in libs)
                {
                    ReadSingleLib(statements, currentDirectoryPath, include, libraryCache);
                }
            }

            return result;
        }

        private void ReadSingleLib(
            Statements statements,
            string currentDirectoryPath,
            Control lib,
            Dictionary<string, CachedLibraryFile> libraryCache)
        {
            // get full path of .lib
            string requestedPath = lib.Parameters.Get(0).Value;
            string libPath = PathConverter.Convert(requestedPath);
            bool isAbsolutePath = Path.IsPathRooted(libPath);
            string libFullPath = isAbsolutePath ? libPath : Path.Combine(lib.SourceChain?.Directory ?? currentDirectoryPath, libPath);

            // check if file exists
            if (!File.Exists(libFullPath))
            {
                RecordDependency(lib, requestedPath, libFullPath, SpiceDependencyStatus.NotFound);
                Validation.AddError(
                    ValidationEntrySource.Processor,
                    $"Netlist include at {libFullPath} could not be found",
                    lib.LineInfo);
                statements.Replace(lib, Enumerable.Empty<Statement>());
                return;
            }

            string section = lib.Parameters.Count > 1 ? lib.Parameters.Get(1).Value : null;
            var chain = new DependencyChain(lib, libFullPath, section);
            if (chain.IsCircular)
            {
                RecordDependency(lib, requestedPath, libFullPath, SpiceDependencyStatus.Circular);
                Validation.AddError(ValidationEntrySource.Processor, $"Circular dependency: {chain}", lib.LineInfo);
                statements.Replace(lib, Enumerable.Empty<Statement>());
                return;
            }

            string cacheKey = Path.GetFullPath(libFullPath);
            if (!libraryCache.TryGetValue(cacheKey, out CachedLibraryFile cachedLibrary))
            {
                // get lib content
                string libContent;
                try
                {
                    libContent = FileReader.ReadAll(libFullPath);
                }
                catch (IOException exception)
                {
                    RecordUnreadableDependency(lib, requestedPath, libFullPath, exception);
                    statements.Replace(lib, Enumerable.Empty<Statement>());
                    return;
                }
                catch (UnauthorizedAccessException exception)
                {
                    RecordUnreadableDependency(lib, requestedPath, libFullPath, exception);
                    statements.Replace(lib, Enumerable.Empty<Statement>());
                    return;
                }
                catch (System.Security.SecurityException exception)
                {
                    RecordUnreadableDependency(lib, requestedPath, libFullPath, exception);
                    statements.Replace(lib, Enumerable.Empty<Statement>());
                    return;
                }

                if (libContent == null)
                {
                    RecordDependency(lib, requestedPath, libFullPath, SpiceDependencyStatus.Unreadable);
                    Validation.AddError(
                        ValidationEntrySource.Processor,
                        $"Netlist include at {libFullPath} could not be read",
                        lib.LineInfo);
                    statements.Replace(lib, Enumerable.Empty<Statement>());
                    return;
                }

                RecordDependency(lib, requestedPath, libFullPath, SpiceDependencyStatus.Resolved);
                SpiceNetlist includeModel = ParseLibraryContent(libContent, libFullPath);
                cachedLibrary = new CachedLibraryFile(includeModel?.Statements.ToList());
                libraryCache[cacheKey] = cachedLibrary;
            }
            else
            {
                RecordDependency(lib, requestedPath, libFullPath, SpiceDependencyStatus.Resolved);
            }

            if (cachedLibrary.AllStatements == null)
            {
                statements.Replace(lib, Enumerable.Empty<Statement>());
                return;
            }

            Statements libStatements = null;

            try
            {
                if (lib.Parameters.Count == 2)
                {
                    libStatements = cachedLibrary.ExtractSectionStatements(section, libFullPath);
                }
                else if (lib.Parameters.Count == 1)
                {
                    libStatements = cachedLibrary.ExtractAllStatements();
                }
            }
            catch (SpiceSharpParserException exception) when (SourceParser != null)
            {
                SetExceptionSource(exception, libFullPath);
                Validation.AddError(
                    ValidationEntrySource.Processor,
                    exception.Message,
                    exception.LineInfo,
                    exception);
                statements.Replace(lib, Enumerable.Empty<Statement>());
                return;
            }

            if (libStatements != null)
            {
                chain.AttachTo(libStatements);
                ProcessIncludes(libStatements, chain.Directory);
                Process(libStatements, chain.Directory, libraryCache);
                statements.Replace(lib, libStatements);
            }
            else
            {
                Validation.AddError(
                    ValidationEntrySource.Processor,
                    $"Library section '{section}' was not found in {libFullPath}",
                    lib.LineInfo);
                statements.Replace(lib, Enumerable.Empty<Statement>());
            }
        }

        private SpiceNetlist ParseLibraryContent(string libContent, string libFullPath)
        {
            var lexerSettings = new SpiceLexerSettings(LexerSettings.IsDotStatementNameCaseSensitive)
            {
                HasTitle = false,
                Compatibility = LexerSettings.Compatibility,
            };
            var parserSettings = new SingleSpiceNetlistParserSettings(lexerSettings)
            {
                IsNewlineRequired = false,
                IsEndRequired = false,
            };

            if (SourceParser != null)
            {
                return SourceParser(libContent, libFullPath, lexerSettings, parserSettings);
            }

            SpiceToken[] tokens;
            try
            {
                tokens = TokenProviderPool.GetSpiceTokenProvider(lexerSettings).GetTokens(libContent);
            }
            catch (global::SpiceSharpParser.Lexers.LexerException exception)
            {
                if (exception.LineInfo == null)
                {
                    throw new global::SpiceSharpParser.Lexers.LexerException(
                        exception.Message,
                        exception,
                        new SpiceLineInfo { FileName = libFullPath });
                }

                SetExceptionSource(exception, libFullPath);
                throw;
            }

            foreach (var token in tokens)
            {
                token.FileName = libFullPath;
            }

            SpiceNetlistParser.Settings = parserSettings;

            try
            {
                return SpiceNetlistParser.Parse(tokens);
            }
            catch (SpiceSharpParserException exception)
            {
                SetExceptionSource(exception, libFullPath);
                throw;
            }
        }

        private void RecordDependency(
            Control library,
            string requestedPath,
            string resolvedPath,
            SpiceDependencyStatus status)
        {
            string section = library.Parameters.Count > 1 ? library.Parameters.Get(1).Value : null;
            DependencyRecorder?.Invoke(new SpiceDependency(
                SpiceDependencyKind.Library,
                requestedPath,
                resolvedPath,
                status,
                global::SpiceSharpParser.Diagnostics.SourceSpan.FromLineInfo(library.LineInfo),
                section));
        }

        private void SetExceptionSource(SpiceSharpParserException exception, string sourcePath)
        {
            if (exception.LineInfo != null && string.IsNullOrEmpty(exception.LineInfo.FileName))
            {
                exception.LineInfo.FileName = sourcePath;
            }
        }

        private void RecordUnreadableDependency(
            Control library,
            string requestedPath,
            string resolvedPath,
            Exception exception)
        {
            RecordDependency(library, requestedPath, resolvedPath, SpiceDependencyStatus.Unreadable);
            Validation.AddError(
                ValidationEntrySource.Processor,
                $"Netlist library at {resolvedPath} could not be read: {exception.Message}",
                library.LineInfo,
                exception);
        }

        private sealed class CachedLibraryFile
        {
            private readonly bool[] _handedOut;
            private Dictionary<string, SectionRange> _sections;

            public CachedLibraryFile(List<Statement> allStatements)
            {
                AllStatements = allStatements;
                _handedOut = allStatements != null ? new bool[allStatements.Count] : null;
            }

            public List<Statement> AllStatements { get; }

            public Statements ExtractAllStatements()
            {
                var result = new Statements();
                for (int i = 0; i < AllStatements.Count; i++)
                {
                    result.Add(TakeStatement(i));
                }

                return result;
            }

            public Statements ExtractSectionStatements(string sectionName, string libraryPath)
            {
                EnsureSectionIndex();
                if (!_sections.TryGetValue(sectionName, out SectionRange range))
                {
                    return null;
                }

                if (range.MissingEndl)
                {
                    throw new SpiceSharpParserException(
                        "No .ENDL found",
                        new SpiceLineInfo { FileName = libraryPath });
                }

                var result = new Statements();
                int end = range.Start + range.Count;
                for (int i = range.Start; i < end; i++)
                {
                    result.Add(TakeStatement(i));
                }

                return result;
            }

            private Statement TakeStatement(int index)
            {
                if (!_handedOut[index])
                {
                    Statement original = AllStatements[index];
                    AllStatements[index] = (Statement)original.Clone();
                    _handedOut[index] = true;
                    return original;
                }

                return (Statement)AllStatements[index].Clone();
            }

            private void EnsureSectionIndex()
            {
                if (_sections != null)
                {
                    return;
                }

                _sections = new Dictionary<string, SectionRange>(StringComparer.OrdinalIgnoreCase);
                int nextEndl = -1;

                for (int i = AllStatements.Count - 1; i >= 0; i--)
                {
                    if (AllStatements[i] is Control control)
                    {
                        if (control.Name.Equals("endl", StringComparison.OrdinalIgnoreCase))
                        {
                            nextEndl = i;
                        }
                        else if (control.Name.Equals("lib", StringComparison.OrdinalIgnoreCase)
                            && control.Parameters.Count > 0)
                        {
                            string sectionKey = control.Parameters.Get(0).Value;
                            _sections[sectionKey] = nextEndl < 0
                                ? new SectionRange(0, 0, missingEndl: true)
                                : new SectionRange(i + 1, nextEndl - i - 1, missingEndl: false);
                        }
                    }
                }
            }

            private readonly struct SectionRange
            {
                public SectionRange(int start, int count, bool missingEndl)
                {
                    Start = start;
                    Count = count;
                    MissingEndl = missingEndl;
                }

                public int Start { get; }

                public int Count { get; }

                public bool MissingEndl { get; }
            }
        }
    }
}
