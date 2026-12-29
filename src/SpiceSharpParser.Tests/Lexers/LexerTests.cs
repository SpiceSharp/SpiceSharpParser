using SpiceSharpParser.Lexers;
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace SpiceSharpParser.Tests.Lexers
{
    public class LexerTests
    {
        [Fact]
        public void EmptyGrammarEmptyText()
        {
            LexerGrammar<LexerState> grammar = new LexerGrammar<LexerState>(new List<LexerTokenRule<LexerState>>(), new List<LexerDynamicRule>());
            Lexer<LexerState> lexer = new Lexer<LexerState>(grammar);
            var tokens = lexer.GetTokens(string.Empty).Tokens;
            Assert.Single(tokens);
        }

        [Fact]
        public void EmptyGrammarNonEmptyText()
        {
            LexerGrammar<LexerState> grammar = new LexerGrammar<LexerState>(new List<LexerTokenRule<LexerState>>(), new List<LexerDynamicRule>());
            Lexer<LexerState> lexer = new Lexer<LexerState>(grammar);
            Assert.False(lexer.GetTokens("Line1\nLine2\n").IsValid);
        }

        [Fact]
        public void NonEmptyGrammarNonEmptyText()
        {
            LexerGrammar<LexerState> grammar = new LexerGrammar<LexerState>(
                new List<LexerTokenRule<LexerState>>()
                {
                    new LexerTokenRule<LexerState>(1, "Text", "[a-zA-Z0-9]*"),
                    new LexerTokenRule<LexerState>(
                        2,
                        "NewLine",
                        "\n",
                        (LexerState state, string lexem) =>
                        {
                            state.LineNumber++;
                            return LexerRuleReturnDecision.ReturnToken;
                        }),
                },
                new List<LexerDynamicRule>());

            Lexer<LexerState> lexer = new Lexer<LexerState>(grammar);
            var s = new LexerState();
            var tokens = lexer.GetTokens("Line1\nLine2\n", s).Tokens.ToArray();
            Assert.Equal(5, tokens.Length);

            Assert.Equal(3, s.LineNumber);
        }

        [Fact]
        public void DynamicRuleReceivesOnlyCurrentLogicalLineWhenBalanced()
        {
            int maxObservedLength = 0;
            var dynamicRule = new LexerDynamicRule(
                10,
                "Braced",
                @"\{",
                (text, state) =>
                {
                    if (text.Length > maxObservedLength)
                    {
                        maxObservedLength = text.Length;
                    }

                    int closeIndex = text.IndexOf('}');
                    if (closeIndex < 0)
                    {
                        throw new LexerException("Unclosed brace");
                    }

                    return System.Tuple.Create(text.Substring(0, closeIndex + 1), closeIndex + 1);
                });

            var grammar = new LexerGrammar<LexerState>(
                new List<LexerTokenRule<LexerState>>()
                {
                    new LexerTokenRule<LexerState>(1, "Space", "[ ]+", (s, l) => LexerRuleReturnDecision.IgnoreToken),
                    new LexerTokenRule<LexerState>(2, "NewLine", "\r\n|\n|\r"),
                    new LexerTokenRule<LexerState>(3, "Word", "[a-zA-Z0-9]+"),
                },
                new List<LexerDynamicRule> { dynamicRule });

            var lexer = new Lexer<LexerState>(grammar);
            string tail = new string('x', 5000);
            string input = "{a\n+b}\n" + tail + "\n";

            var result = lexer.GetTokens(input, new LexerState());

            Assert.True(result.IsValid);
            Assert.Equal("{a\n+b}", result.Tokens[0].Lexem);
            Assert.True(maxObservedLength < 100, $"Expected only the logical line to be copied, got {maxObservedLength} chars.");
        }

        [Fact]
        public void DynamicRuleFallsBackToRemainingTextWhenSpanningNonContinuationLines()
        {
            var dynamicRule = new LexerDynamicRule(
                10,
                "Braced",
                @"\{",
                (text, state) =>
                {
                    int closeIndex = text.IndexOf('}');
                    if (closeIndex < 0)
                    {
                        throw new LexerException("Unclosed brace");
                    }

                    return System.Tuple.Create(text.Substring(0, closeIndex + 1), closeIndex + 1);
                });

            var grammar = new LexerGrammar<LexerState>(
                new List<LexerTokenRule<LexerState>>()
                {
                    new LexerTokenRule<LexerState>(1, "NewLine", "\r\n|\n|\r"),
                    new LexerTokenRule<LexerState>(2, "Word", "[a-zA-Z0-9]+"),
                },
                new List<LexerDynamicRule> { dynamicRule });

            var lexer = new Lexer<LexerState>(grammar);
            var result = lexer.GetTokens("{a\nb}\nend\n", new LexerState());

            Assert.True(result.IsValid);
            Assert.Equal("{a\nb}", result.Tokens[0].Lexem);
            Assert.Equal("end", result.Tokens[2].Lexem);
        }
    }
}