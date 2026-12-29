using System;
using System.Linq;
using SpiceSharpParser.Common.Validation;
using Xunit;

namespace SpiceSharpParser.Tests.Compilation
{
    public class SpiceNetlistParserRecoveryTests
    {
        [Fact]
        public void ParseNetlist_WhenRecoveryUsesDefaultSettings_StopsAtFirstError()
        {
            var parser = new SpiceNetlistParser();
            parser.Settings.Parsing.IsEndRequired = true;

            SpiceNetlistParseResult result = parser.ParseNetlist(BrokenNetlist(), "strict.net");

            Assert.Single(result.ValidationResult.Errors);
            Assert.Null(result.InputModel);
            Assert.Null(result.FinalModel);
        }

        [Fact]
        public void ParseNetlist_WhenRecoveryIsEnabled_ReturnsAllErrorsAndRecoveredModels()
        {
            var parser = new SpiceNetlistParser();
            parser.Settings.Parsing.IsEndRequired = true;
            parser.Settings.ContinueAfterErrors = true;

            SpiceNetlistParseResult result = parser.ParseNetlist(BrokenNetlist(), "recovered.net");

            Assert.Equal(2, result.ValidationResult.Errors.Count());
            Assert.All(
                result.ValidationResult.Errors,
                error => Assert.Equal(ValidationEntrySource.Parser, error.Source));
            Assert.NotNull(result.InputModel);
            Assert.NotNull(result.FinalModel);
        }

        [Fact]
        public void MaximumSyntaxErrors_WhenValueIsNotPositive_Throws()
        {
            var settings = new SpiceNetlistParserSettings();

            Assert.Throws<ArgumentOutOfRangeException>(() => settings.MaximumSyntaxErrors = 0);
        }

        [Fact]
        public void ParseNetlist_WhenEndIsMissing_DoesNotDiscardValidStatementsToRecover()
        {
            var parser = new SpiceNetlistParser();
            parser.Settings.Parsing.IsEndRequired = true;
            parser.Settings.ContinueAfterErrors = true;
            string source = string.Join(
                Environment.NewLine,
                "missing end",
                "V1 out 0 1",
                ".op") + Environment.NewLine;

            SpiceNetlistParseResult result = parser.ParseNetlist(source, "missing-end.net");

            Assert.Single(result.ValidationResult.Errors);
            Assert.Null(result.InputModel);
            Assert.Null(result.FinalModel);
        }

        [Fact]
        public void ParseNetlist_WhenLexerErrorsRecoverInSinglePass_CollectsAllErrorsAndValidStatements()
        {
            var parser = new SpiceNetlistParser();
            parser.Settings.Parsing.IsEndRequired = true;
            parser.Settings.ContinueAfterErrors = true;
            string source = string.Join(
                Environment.NewLine,
                "lexer recovery",
                "R1 in 0 1k}",
                "V1 in 0 5",
                "R2 in 0 {1 + 2",
                "R3 in 0 2k",
                ".op",
                ".end") + Environment.NewLine;

            SpiceNetlistParseResult result = parser.ParseNetlist(source, "lexer-recovery.net");

            Assert.Equal(2, result.ValidationResult.Errors.Count());
            Assert.All(
                result.ValidationResult.Errors,
                error => Assert.Equal(ValidationEntrySource.Lexer, error.Source));
            Assert.Equal(new[] { 2, 4 }, result.ValidationResult.Errors.Select(e => e.LineInfo.LineNumber).ToArray());
            Assert.NotNull(result.InputModel);
            Assert.NotNull(result.FinalModel);
            Assert.Contains(result.FinalModel.Statements, s => s.ToString().Contains("V1"));
            Assert.Contains(result.FinalModel.Statements, s => s.ToString().Contains("R3"));
        }

        [Fact]
        public void ParseNetlist_WhenLexerErrorOccursOnContinuationLine_RecoversFollowingStatements()
        {
            var parser = new SpiceNetlistParser();
            parser.Settings.Parsing.IsEndRequired = true;
            parser.Settings.ContinueAfterErrors = true;
            string source = string.Join(
                Environment.NewLine,
                "continuation recovery",
                "R1 in 0",
                "+ 1k}",
                "V1 in 0 5",
                ".op",
                ".end") + Environment.NewLine;

            SpiceNetlistParseResult result = parser.ParseNetlist(source, "continuation-recovery.net");

            Assert.Contains(
                result.ValidationResult.Errors,
                error => error.Source == ValidationEntrySource.Lexer && error.LineInfo.LineNumber == 3);
            Assert.NotNull(result.InputModel);
            Assert.Contains(result.FinalModel.Statements, s => s.ToString().Contains("V1"));
        }

        [Fact]
        public void ParseNetlist_WhenLexerErrorsExceedMaximumSyntaxErrors_StopsAtLimit()
        {
            var parser = new SpiceNetlistParser();
            parser.Settings.Parsing.IsEndRequired = false;
            parser.Settings.ContinueAfterErrors = true;
            parser.Settings.MaximumSyntaxErrors = 5;

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("many lexer errors");
            for (int i = 0; i < 30; i++)
            {
                sb.AppendLine($"R{i} n1 0 1k}}");
                sb.AppendLine($"Rgood{i} n1 0 2k");
            }

            SpiceNetlistParseResult result = parser.ParseNetlist(sb.ToString(), "many-errors.net");

            Assert.Equal(5, result.ValidationResult.Errors.Count());
            Assert.Null(result.InputModel);
            Assert.Null(result.FinalModel);
        }

        [Fact]
        public void ParseNetlist_WhenLexerErrorOccursOnStructuralLine_StopsRecovery()
        {
            var parser = new SpiceNetlistParser();
            parser.Settings.Parsing.IsEndRequired = true;
            parser.Settings.ContinueAfterErrors = true;
            string source = string.Join(
                Environment.NewLine,
                "structural lexer error",
                ".subckt broken in out }",
                "R1 in out 1k",
                ".ends",
                ".end") + Environment.NewLine;

            SpiceNetlistParseResult result = parser.ParseNetlist(source, "structural-error.net");

            Assert.Single(result.ValidationResult.Errors);
            Assert.Equal(ValidationEntrySource.Lexer, result.ValidationResult.Errors.First().Source);
            Assert.Null(result.InputModel);
        }

        private static string BrokenNetlist()
        {
            return string.Join(
                Environment.NewLine,
                "parser recovery",
                "=",
                "V1 out 0 1",
                ",",
                ".op",
                ".end");
        }
    }
}
