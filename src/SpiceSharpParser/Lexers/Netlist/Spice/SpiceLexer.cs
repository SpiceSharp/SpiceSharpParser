using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using SpiceSharpParser.Lexers.Expressions;
using SpiceSharpParser.Models.Netlist.Spice;
using SpiceSharpParser.Parsers.Expression;

namespace SpiceSharpParser.Lexers.Netlist.Spice
{
    /// <summary>
    /// A lexer for SPICE netlists.
    /// </summary>
    public class SpiceLexer
    {
        private const string ContinuationNextLinePattern = @"(?>(?:(?:\r\n|\r|\n)(?>[\t 	]*)(?:(?=[*;$])(?>[^\r\n]*)|(?=\r|\n)))*)(?:\r\n|\r|\n)(?>[\t 	]*)\+";
        private static readonly char[] LineBreaks = { '\r', '\n' };
        private static readonly Regex ContinuationNextLineRegex = new Regex(ContinuationNextLinePattern, RegexOptions.Compiled);
        private static readonly Tuple<string, int> EmptyDynamicResult = new Tuple<string, int>(string.Empty, 0);
        private readonly SpiceLexerSettings _options;
        private LexerGrammar<SpiceLexerState> _grammar;

        /// <summary>
        /// Initializes a new instance of the <see cref="SpiceLexer"/> class.
        /// </summary>
        /// <param name="options">options for lexer.</param>
        public SpiceLexer(SpiceLexerSettings options)
        {
            _options = options ?? throw new ArgumentNullException(nameof(options));
            BuildGrammar();
        }

        /// <summary>
        /// Gets tokens for SPICE netlist.
        /// </summary>
        /// <param name="netlistText">A string with SPICE netlist.</param>
        /// <returns>
        /// An enumerable of tokens.
        /// </returns>
        public IEnumerable<SpiceToken> GetTokens(string netlistText)
        {
            if (netlistText == null)
            {
                throw new ArgumentNullException(nameof(netlistText));
            }

            var state = new SpiceLexerState();
            var lexer = new Lexer<SpiceLexerState>(_grammar);

            var lexerResult = lexer.GetTokens(netlistText, state);

            if (!lexerResult.IsValid)
            {
                throw new LexerException("Invalid netlist", lexerResult.LexerException, lexerResult.LexerException.LineInfo);
            }

            return ConvertTokens(lexerResult.Tokens);
        }

        internal SpiceToken[] GetTokensWithRecovery(
            string netlistText,
            Func<LexerException, string, bool> tryRecoverLine)
        {
            if (netlistText == null)
            {
                throw new ArgumentNullException(nameof(netlistText));
            }

            var state = new SpiceLexerState();
            var lexer = new Lexer<SpiceLexerState>(_grammar);

            var lexerResult = lexer.GetTokensWithRecovery(
                netlistText,
                state,
                (innerException, lineText) =>
                {
                    var wrapped = new LexerException("Invalid netlist", innerException, innerException.LineInfo);
                    return tryRecoverLine(wrapped, lineText);
                });

            if (!lexerResult.IsValid)
            {
                return null;
            }

            return ConvertTokens(lexerResult.Tokens);
        }

        private static SpiceToken[] ConvertTokens(List<Token> tokens)
        {
            var result = new SpiceToken[tokens.Count];
            for (int i = 0; i < tokens.Count; i++)
            {
                var token = tokens[i];
                result[i] = new SpiceToken((SpiceTokenType)token.Type, token.Lexem, token.LineNumber, token.StartColumnIndex);
            }

            return result;
        }

        private bool CanUseContinuationNextLine(SpiceLexerState state)
        {
            if (state.InCommentBlock)
            {
                return false;
            }

            if (state.LineNumber == 1 && _options.HasTitle)
            {
                return false;
            }

            int previous = state.PreviousReturnedTokenType;
            return previous != 0
                && previous != (int)SpiceTokenType.NEWLINE
                && previous != (int)SpiceTokenType.COMMENT;
        }

        private static bool IsStartOfLineOrOnlyWhitespace(SpiceLexerState state)
        {
            if (state.NewLine || state.CurrentLineTokenTypes.Count == 0)
            {
                return true;
            }

            for (int i = 0; i < state.CurrentLineTokenTypes.Count; i++)
            {
                if (state.CurrentLineTokenTypes[i] != (int)SpiceTokenType.WHITESPACE)
                {
                    return false;
                }
            }

            return true;
        }

        private static string StripLineContinuations(string text)
        {
            return text.IndexOfAny(LineBreaks) >= 0
                ? ContinuationNextLineRegex.Replace(text, string.Empty)
                : text;
        }

        /// <summary>
        /// Builds SPICE lexer grammar.
        /// </summary>
        private void BuildGrammar()
        {
            var builder = new LexerGrammarBuilder<SpiceLexerState>();
            builder.AddRegexRule(new LexerInternalRule("LETTER", "[a-zA-Zµ]"));
            builder.AddRegexRule(new LexerInternalRule("CHARACTER", @"[a-zA-Z0-9\-\+§µ_&]"));
            builder.AddRegexRule(new LexerInternalRule("DIGIT", "[0-9]"));
            var compatibility = _options.Compatibility ?? CompatibilityOptions.None;
            var specialCharacters = compatibility.IsLTspice || compatibility.IsPSpice
                ? @"[\/\\_\.:%!\#\-;\<\>\^\*\[\]~]"
                : @"[\/\\_\.:%!\#\-;\<\>\^\*\[\]]";
            builder.AddRegexRule(new LexerInternalRule("SPECIAL", specialCharacters));
            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.WHITESPACE,
                "A whitespace characters that will be ignored",
                @"[\t 	]+",
                (SpiceLexerState state, string lexem) => LexerRuleReturnDecision.IgnoreToken,
                topRule: true));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.CONTINUATION_CURRENT_LINE,
                "A current line continuation character that is ignored",
                @"(\\\\)(\r\n|\r|\n)",
                (SpiceLexerState state, string lexem) => LexerRuleReturnDecision.IgnoreToken,
                topRule: true));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.CONTINUATION_NEXT_LINE,
                "A next line continuation character that is ignored",
                ContinuationNextLinePattern,
                (SpiceLexerState state, string lexem) => LexerRuleReturnDecision.IgnoreToken,
                useDecisionProvider: (SpiceLexerState state, string lexem) =>
                {
                    if (!CanUseContinuationNextLine(state))
                    {
                        return LexerRuleUseDecision.Next;
                    }

                    return LexerRuleUseDecision.Use;
                },
                topRule: true)
            {
                PreUsePredicate = CanUseContinuationNextLine,
            });

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.TITLE,
                "The title - first line of SPICE token",
                @"[^\r\n]+",
                null,
                (SpiceLexerState state, string lexem) =>
                {
                    if (state.LineNumber == 1 && _options.HasTitle)
                    {
                        return LexerRuleUseDecision.Use;
                    }

                    return LexerRuleUseDecision.Next;
                })
            {
                PreUsePredicate = state => state.LineNumber == 1 && _options.HasTitle,
            });

            builder.AddDynamicRule(new LexerDynamicRule(
                (int)SpiceTokenType.EXPRESSION_BRACKET,
                "A mathematical (also nested) expression in brackets",
                @"\{.+",
                (string textToLex, int startIndex, int textEnd, LexerState state) =>
                {
                    int openBracketCount = 1;
                    int i;
                    for (i = startIndex + 1; i < textEnd && openBracketCount > 0; i++)
                    {
                        if (textToLex[i] == '}')
                        {
                            openBracketCount--;
                        }
                        else if (textToLex[i] == '{')
                        {
                            openBracketCount++;
                        }
                    }

                    if (openBracketCount == 0)
                    {
                        int length = i - startIndex;
                        var text = textToLex.Substring(startIndex, length);
                        var replaced = StripLineContinuations(text);
                        return new Tuple<string, int>(replaced, length);
                    }

                    throw new LexerException("Not matched brackets for expression", new SpiceLineInfo()
                    {
                        LineNumber = state?.LineNumber ?? 0,
                        StartColumnIndex = state?.StartColumnIndex ?? 0,
                    });
                }));

            builder.AddDynamicRule(new LexerDynamicRule(
                (int)SpiceTokenType.BOOLEAN_EXPRESSION,
                "A mathematical (also nested) expression in brackets",
                @"\(.+",
                (string textToLex, int startIndex, int textEnd, LexerState state) =>
                {
                    int openBracketCount = 1;
                    int i;
                    for (i = startIndex + 1; i < textEnd && openBracketCount > 0; i++)
                    {
                        if (textToLex[i] == ')')
                        {
                            openBracketCount--;
                        }
                        else if (textToLex[i] == '(')
                        {
                            openBracketCount++;
                        }
                    }

                    if (openBracketCount == 0)
                    {
                        int length = i - startIndex;
                        var text = textToLex.Substring(startIndex, length);
                        var replaced = StripLineContinuations(text);
                        return new Tuple<string, int>(replaced, length);
                    }

                    throw new LexerException("Not matched brackets for expression", new SpiceLineInfo()
                    {
                        LineNumber = state?.LineNumber ?? 0,
                        StartColumnIndex = state?.StartColumnIndex ?? 0,
                    });
                }, new int[] { (int)SpiceTokenType.IF, (int)SpiceTokenType.ELSE_IF }));

            builder.AddDynamicRule(new LexerDynamicRule(
                (int)SpiceTokenType.EXPRESSION_BRACKET,
                "A parenthesized assignment expression after equal",
                @"\(.+",
                (string textToLex, int startIndex, int textEnd, LexerState state) =>
                {
                    if (!(state is SpiceLexerState spiceState)
                        || !string.Equals(spiceState.AssignmentNameBeforeEqual, "tbl", StringComparison.OrdinalIgnoreCase))
                    {
                        return EmptyDynamicResult;
                    }

                    int openBracketCount = 1;
                    int i;
                    for (i = startIndex + 1; i < textEnd && openBracketCount > 0; i++)
                    {
                        if (textToLex[i] == ')')
                        {
                            openBracketCount--;
                        }
                        else if (textToLex[i] == '(')
                        {
                            openBracketCount++;
                        }
                    }

                    if (openBracketCount == 0)
                    {
                        int length = i - startIndex;
                        var text = textToLex.Substring(startIndex + 1, length - 2);
                        var replaced = StripLineContinuations(text);
                        return new Tuple<string, int>("{" + replaced + "}", length);
                    }

                    throw new LexerException("Not matched brackets for expression", new SpiceLineInfo()
                    {
                        LineNumber = state?.LineNumber ?? 0,
                        StartColumnIndex = state?.StartColumnIndex ?? 0,
                    });
                }, new int[] { (int)SpiceTokenType.EQUAL }));

            builder.AddDynamicRule(new LexerDynamicRule(
                (int)SpiceTokenType.EXPRESSION_BRACKET,
                "An expression after equal",
                "[^{']",
                (string textToLex, int startIndex, int textEnd, LexerState state) =>
                {
                    try
                    {
                        // Keep a following line (such as a '*' comment) out of the expression.
                        int lineEnd = textToLex.IndexOfAny(LineBreaks, startIndex, textEnd - startIndex);
                        if (lineEnd == startIndex)
                        {
                            return EmptyDynamicResult;
                        }

                        var line = lineEnd < 0
                            ? textToLex.Substring(startIndex, textEnd - startIndex)
                            : textToLex.Substring(startIndex, lineEnd - startIndex);
                        var lexer = Lexer.FromString(line, _options.Compatibility);
                        Parser.Parse(lexer, false);

                        int length = lexer.Index - lexer.Length;

                        while (length > 0 && char.IsWhiteSpace(line[length - 1]))
                        {
                            length--;
                        }

                        var expression = line.Substring(0, length);

                        return new Tuple<string, int>(expression, length);
                    }
                    catch
                    {
                        return EmptyDynamicResult;
                    }
                }, new int[] { (int)SpiceTokenType.EQUAL }));

            if (_options.EnableBusSyntax)
            {
                builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                  (int)SpiceTokenType.SUFFIX,
                  "Suffix notation",
                  @"[a-zA-Z0-9_§µ]+(<[\d,():*\s]+>)+",
                  (SpiceLexerState state, string lexem) => LexerRuleReturnDecision.ReturnToken,
                  (SpiceLexerState state, string lexem) =>
                  {
                      return LexerRuleUseDecision.Use;
                  }));

                builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                  (int)SpiceTokenType.PREFIX_SINGLE,
                  "Prefix notation",
                  @"\<\*\d\>\s*[a-zA-Z0-9\-\+§µ_]+",
                  (SpiceLexerState state, string lexem) => LexerRuleReturnDecision.ReturnToken,
                  (SpiceLexerState state, string lexem) =>
                  {
                      return LexerRuleUseDecision.Use;
                  }));

                builder.AddDynamicRule(new LexerDynamicRule(
                   (int)SpiceTokenType.PREFIX_COMPLEX,
                   "Prefix notation with brackets",
                   @"\<\*\d\>\s*\(",
                   (string textToLex, int startIndex, int textEnd, LexerState state) =>
                   {
                       Match tokenMatch = state.CurrentRuleRegex.Match(textToLex, startIndex, textEnd - startIndex);

                       if (tokenMatch.Success && tokenMatch.Length > 0)
                       {
                           int openBracketCount = 1;
                           int i;
                           for (i = startIndex + tokenMatch.Length; i < textEnd && openBracketCount > 0; i++)
                           {
                               if (textToLex[i] == ')')
                               {
                                   openBracketCount--;
                               }
                               else if (textToLex[i] == '(')
                               {
                                   openBracketCount++;
                               }
                           }

                           if (openBracketCount == 0)
                           {
                               int length = i - startIndex;
                               var complexPrefix = textToLex.Substring(startIndex, length);
                               return new Tuple<string, int>(complexPrefix, length);
                           }
                       }

                       throw new LexerException("Error with prefix complex notatation", new SpiceLineInfo()
                       {
                           LineNumber = state?.LineNumber ?? 0,
                           StartColumnIndex = state?.StartColumnIndex ?? 0,
                       });
                   }));
            }

            builder.AddRegexRule(
                new LexerTokenRule<SpiceLexerState>(
                    (int)SpiceTokenType.DOT,
                    "A dot character",
                    "\\."));

            builder.AddRegexRule(
                new LexerTokenRule<SpiceLexerState>(
                    (int)SpiceTokenType.COMMA,
                    "A comma character",
                    ","));

            builder.AddRegexRule(
                new LexerTokenRule<SpiceLexerState>(
                    (int)SpiceTokenType.DELIMITER,
                    "A delimiter character",
                    @"(\(|\)|\|)",
                    (SpiceLexerState state, string lexem) => LexerRuleReturnDecision.ReturnToken,
                    (SpiceLexerState state, string lexem) =>
                    {
                        if (state.PreviousReturnedTokenType == (int)SpiceTokenType.IF || (state.PreviousReturnedTokenType == (int)SpiceTokenType.ELSE_IF))
                        {
                            return LexerRuleUseDecision.Next;
                        }

                        return LexerRuleUseDecision.Use;
                    })
                {
                    PreUsePredicate = state => state.PreviousReturnedTokenType != (int)SpiceTokenType.IF && state.PreviousReturnedTokenType != (int)SpiceTokenType.ELSE_IF,
                });

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.COM_START,
                "An block comment start",
                @"#COM",
                (SpiceLexerState state, string lexem) =>
                {
                    state.InCommentBlock = true;
                    return LexerRuleReturnDecision.IgnoreToken;
                },
                (SpiceLexerState state, string lexem) =>
                {
                    if (state.NewLine || state.PreviousReturnedTokenType == 0)
                    {
                        return LexerRuleUseDecision.Use;
                    }

                    return LexerRuleUseDecision.Next;
                },
                ignoreCase: true)
            {
                PreUsePredicate = state => state.NewLine || state.PreviousReturnedTokenType == 0,
            });

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
              (int)SpiceTokenType.COM_END,
              "An block comment end",
              "#ENDCOM",
              (SpiceLexerState state, string lexem) =>
              {
                  state.InCommentBlock = false;
                  return LexerRuleReturnDecision.IgnoreToken;
              },
              (SpiceLexerState state, string lexem) =>
              {
                  if (state.InCommentBlock)
                  {
                      return LexerRuleUseDecision.Use;
                  }

                  return LexerRuleUseDecision.Next;
              },
              ignoreCase: true)
            {
                PreUsePredicate = state => state.InCommentBlock,
            });

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
               (int)SpiceTokenType.COM_CONTENT,
               "An block comment content",
               @".*",
               (SpiceLexerState state, string lexem) => LexerRuleReturnDecision.IgnoreToken,
               (SpiceLexerState state, string lexem) =>
               {
                   if (state.InCommentBlock)
                   {
                       return LexerRuleUseDecision.Use;
                   }

                   return LexerRuleUseDecision.Next;
               })
            {
                PreUsePredicate = state => state.InCommentBlock,
            });

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
              (int)SpiceTokenType.EQUAL,
              "An equal character",
              @"=",
              (SpiceLexerState state, string lexem) =>
              {
                  state.AssignmentNameBeforeEqual = state.PreviousReturnedLexem;
                  return LexerRuleReturnDecision.ReturnToken;
              }));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.NEWLINE,
                "A new line characters",
                @"(\r\n|\n|\r)",
                (SpiceLexerState state, string lexem) =>
                {
                    if (state.InCommentBlock)
                    {
                        return LexerRuleReturnDecision.IgnoreToken;
                    }

                    return LexerRuleReturnDecision.ReturnToken;
                }));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.ENDS,
                ".ENDS keyword",
                "\\.ENDS",
                ignoreCase: !_options.IsDotStatementNameCaseSensitive));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.END,
                ".END keyword",
                "\\.END(?=\\s|$)",
                ignoreCase: !_options.IsDotStatementNameCaseSensitive));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
               (int)SpiceTokenType.ENDL,
               ".ENDL keyword",
               "\\.ENDL",
               ignoreCase: !_options.IsDotStatementNameCaseSensitive));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
               (int)SpiceTokenType.ENDP,
               ".ENDP keyword",
               "\\.ENDP",
               ignoreCase: !_options.IsDotStatementNameCaseSensitive));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
              (int)SpiceTokenType.IF,
              ".IF keyword",
              "\\.IF",
              ignoreCase: !_options.IsDotStatementNameCaseSensitive));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
              (int)SpiceTokenType.ENDIF,
              ".ENDIF keyword",
              "\\.ENDIF",
              ignoreCase: !_options.IsDotStatementNameCaseSensitive));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
              (int)SpiceTokenType.ELSE,
              ".ELSE keyword",
              "\\.ELSE",
              ignoreCase: !_options.IsDotStatementNameCaseSensitive));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
              (int)SpiceTokenType.ELSE_IF,
              ".ELSEIF keyword",
              "\\.ELSEIF",
              ignoreCase: !_options.IsDotStatementNameCaseSensitive));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.MODEL,
                ".MODEL keyword",
                "\\.MODEL",
                ignoreCase: !_options.IsDotStatementNameCaseSensitive));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.VALUE,
                "A value with dot separator",
                @"([+-]?((<DIGIT>)+(\.(<DIGIT>)*)?|\.(<DIGIT>)+)(e(\+|-)?(<DIGIT>)+)?[tgmkunpf]?(<LETTER>)*)",
                null,
                (SpiceLexerState state, string lexem) => LexerRuleUseDecision.Use,
                ignoreCase: true));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.PERCENT,
                "A percent value with dot separator",
                @"([+-]?((<DIGIT>)+(\.(<DIGIT>)*)?|\.(<DIGIT>)+)(e(\+|-)?(<DIGIT>)+)?[tgmkunpf]?(<LETTER>)*)%",
                null,
                (SpiceLexerState state, string lexem) => LexerRuleUseDecision.Use,
                ignoreCase: true));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
             (int)SpiceTokenType.COMMENT_HSPICE,
             "A comment - HSpice style",
             @"\$[^\r\n]*",
             (SpiceLexerState state, string lexem) => LexerRuleReturnDecision.IgnoreToken));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
             (int)SpiceTokenType.COMMENT_PSPICE,
             "A comment - PSpice style",
             @";[^\r\n]*",
             (SpiceLexerState state, string lexem) => LexerRuleReturnDecision.IgnoreToken));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.COMMENT,
                "A full line comment",
                @"\w*\*[^\r\n]*",
                null,
                (SpiceLexerState state, string lexem) =>
                {
                    if (state.LineNumber == 1 && _options.HasTitle)
                    {
                        return LexerRuleUseDecision.Next;
                    }

                    if (IsStartOfLineOrOnlyWhitespace(state))
                    {
                        return LexerRuleUseDecision.Use;
                    }

                    return LexerRuleUseDecision.Next;
                },
                ignoreCase: true)
            {
                PreUsePredicate = state => !(state.LineNumber == 1 && _options.HasTitle) && IsStartOfLineOrOnlyWhitespace(state),
            });

            builder.AddRegexRule(
                new LexerTokenRule<SpiceLexerState>(
                    (int)SpiceTokenType.DOUBLE_QUOTED_STRING,
                    "A string with double quotation marks",
                    "\"(?:[^\"\\\\]|\\\\.)*\""));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
             (int)SpiceTokenType.EXPRESSION_SINGLE_QUOTES,
             "A mathematical expression in single quotes",
             @"'[^']*'",
             null,
             (SpiceLexerState state, string lexem) =>
             {
                 if (state.PreviousReturnedTokenType == (int)SpiceTokenType.EQUAL)
                 {
                     return LexerRuleUseDecision.Use;
                 }

                 return LexerRuleUseDecision.Next;
             },
             ignoreCase: !_options.IsDotStatementNameCaseSensitive)
            {
                PreUsePredicate = state => state.PreviousReturnedTokenType == (int)SpiceTokenType.EQUAL,
            });

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.EXPRESSION_BRACKET,
                "A mathematical expression in brackets",
                @"{[^{}\r\n]*}",
                ignoreCase: true));

            builder.AddRegexRule(
              new LexerTokenRule<SpiceLexerState>(
                  (int)SpiceTokenType.SINGLE_QUOTED_STRING,
                  "A string with single quotation marks",
                  @"'[^']*'"));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.REFERENCE,
                "A reference",
                "@(<CHARACTER>(<CHARACTER>|<SPECIAL>)*)",
                null,
                (SpiceLexerState state, string lexem) =>
                {
                    if (lexem.EndsWith("\\", StringComparison.Ordinal) && state.BeforeLineBreak)
                    {
                        return LexerRuleUseDecision.Next;
                    }

                    return LexerRuleUseDecision.Use;
                },
                ignoreCase: true));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.WORD,
                "A word",
                "<LETTER>(<CHARACTER>|<SPECIAL>)*",
                null,
                (SpiceLexerState state, string lexem) => LexerRuleUseDecision.Use,
                ignoreCase: true));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.WORD,
                "A relative path",
                @"(\.\.\\|\.\.\/|\.\/|\.\\)(<CHARACTER>|<SPECIAL>)*",
                null,
                (SpiceLexerState state, string lexem) => LexerRuleUseDecision.Use,
                ignoreCase: true));

            builder.AddRegexRule(
                new LexerTokenRule<SpiceLexerState>(
                    (int)SpiceTokenType.IDENTIFIER,
                    "An identifier",
                    @"((<CHARACTER>|_|\*)(<CHARACTER>|<SPECIAL>)*)",
                    null,
                    (SpiceLexerState state, string lexem) => LexerRuleUseDecision.Use,
                    ignoreCase: true));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.REFERENCE,
                "A reference",
                "@(<CHARACTER>(<CHARACTER>|<SPECIAL>)+)",
                ignoreCase: true));

            builder.AddRegexRule(new LexerTokenRule<SpiceLexerState>(
                (int)SpiceTokenType.ASTERIKS,
                "An asterisk character",
                "\\*"));

            _grammar = builder.GetGrammar();
        }
    }
}
