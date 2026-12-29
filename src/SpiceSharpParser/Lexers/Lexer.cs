using SpiceSharpParser.Models.Netlist.Spice;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace SpiceSharpParser.Lexers
{
    /// <summary>
    /// General lexer. It produces tokens from given text.
    /// </summary>
    /// <typeparam name="TLexerState">Type of lexer state.</typeparam>
    public class Lexer<TLexerState>
        where TLexerState : LexerState
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Lexer{TLexerState}"/> class.
        /// </summary>
        /// <param name="grammar">Lexer grammar.</param>
        public Lexer(LexerGrammar<TLexerState> grammar)
        {
            Grammar = grammar ?? throw new ArgumentNullException(nameof(grammar));
        }

        /// <summary>
        /// Gets lexer grammar.
        /// </summary>
        protected LexerGrammar<TLexerState> Grammar { get; }

        /// <summary>
        /// Gets tokens for grammar.
        /// </summary>
        /// <param name="text">A text for which tokens will be returned.</param>
        /// <param name="state">A state for lexer.</param>
        /// <returns>An enumerable of tokens.</returns>
        public LexerResult GetTokens(string text, TLexerState state = null)
        {
            return GetTokensInternal(text, state, tryRecoverLine: null);
        }

        internal LexerResult GetTokensWithRecovery(
            string text,
            TLexerState state,
            Func<LexerException, string, bool> tryRecoverLine)
        {
            return GetTokensInternal(text, state, tryRecoverLine);
        }

        private LexerResult GetTokensInternal(
            string text,
            TLexerState state,
            Func<LexerException, string, bool> tryRecoverLine)
        {
            if (text == null)
            {
                throw new ArgumentNullException(nameof(text));
            }

            var result = new LexerResult();

            int currentTokenIndex = 0;
            var lineProvider = new LexerLineNumberProvider(text);
            int effectiveEnd = text.Length;
            int nextMaskedLine = -1;
            HashSet<int> maskedLines = null;

            int checkpointLine = 0;
            int checkpointStartIndex = 0;
            int checkpointTokenCount = 0;
            LexerState checkpointState = tryRecoverLine != null ? state?.CreateSnapshot() : null;

            if (state != null)
            {
                state.LineNumber = 0;
            }

            while (currentTokenIndex < text.Length)
            {
                if (currentTokenIndex == effectiveEnd && nextMaskedLine > 0)
                {
                    var maskedRange = lineProvider.GetLineRange(nextMaskedLine);
                    int maskedContentEnd = FindLineContentEnd(text, maskedRange);
                    currentTokenIndex = maskedContentEnd;
                    if (state != null)
                    {
                        state.LineNumber = nextMaskedLine;
                        state.NewLine = false;
                        state.StartColumnIndex = maskedContentEnd - maskedRange.From;
                        state.CurrentLineTokenTypes.Clear();
                    }

                    if (tryRecoverLine != null)
                    {
                        checkpointLine = nextMaskedLine;
                        checkpointStartIndex = currentTokenIndex;
                        checkpointTokenCount = result.Tokens.Count;
                        if (state != null)
                        {
                            checkpointState.CopyFrom(state);
                        }
                    }

                    effectiveEnd = FindNextMaskedLineStart(lineProvider, maskedLines, nextMaskedLine, text.Length, out nextMaskedLine);
                    continue;
                }

                var currentRange = lineProvider.FindRangeForIndex(currentTokenIndex);
                int currentLineIndex = currentRange != null ? currentRange.LineNumber : -1;

                if (tryRecoverLine != null && currentRange != null && currentTokenIndex == currentRange.From)
                {
                    checkpointLine = currentLineIndex;
                    checkpointStartIndex = currentTokenIndex;
                    checkpointTokenCount = result.Tokens.Count;
                    if (state != null)
                    {
                        checkpointState.CopyFrom(state);
                    }
                }

                if (state != null)
                {
                    state.NewLine = state.LineNumber != currentLineIndex;
                    state.LineNumber = currentLineIndex;
                    state.StartColumnIndex = currentRange != null ? currentTokenIndex - currentRange.From : -1;

                    if (state.NewLine)
                    {
                        state.CurrentLineTokenTypes.Clear();
                    }
                }

                try
                {
                    if (FindBestRule(text, currentTokenIndex, effectiveEnd, state, out var tokenType, out var returnToken, out var bestMatch, out var length))
                    {
                        if (state != null)
                        {
                            state.CurrentLineTokenTypes.Add(tokenType);
                        }

                        if (returnToken)
                        {
                            if (state != null)
                            {
                                state.PreviousReturnedTokenType = tokenType;
                                state.PreviousReturnedLexem = bestMatch;
                            }

                            result.Tokens.Add(new Token(
                                tokenType,
                                bestMatch,
                                state?.LineNumber ?? 0,
                                state?.StartColumnIndex ?? 0,
                                null));
                        }

                        currentTokenIndex += length;
                    }
                    else
                    {
                        throw new LexerException(
                            "Can't get next token from text",
                            new SpiceLineInfo
                            {
                                LineNumber = state?.LineNumber ?? 0,
                                StartColumnIndex = state?.StartColumnIndex ?? 0,
                            });
                    }
                }
                catch (LexerException ex)
                {
                    if (tryRecoverLine == null)
                    {
                        result.LexerException = ex;
                        return result;
                    }

                    int errorLine = ex.LineInfo?.LineNumber ?? (state?.LineNumber ?? 0);
                    var errorRange = lineProvider.GetLineRange(errorLine);
                    int errorLineContentEnd = errorRange != null ? FindLineContentEnd(text, errorRange) : 0;
                    string errorLineText = errorRange != null
                        ? text.Substring(errorRange.From, errorLineContentEnd - errorRange.From)
                        : string.Empty;

                    if (!tryRecoverLine(ex, errorLineText) || errorRange == null || errorLine < checkpointLine)
                    {
                        result.LexerException = ex;
                        return result;
                    }

                    maskedLines ??= new HashSet<int>();
                    maskedLines.Add(errorLine);

                    if (result.Tokens.Count > checkpointTokenCount)
                    {
                        result.Tokens.RemoveRange(checkpointTokenCount, result.Tokens.Count - checkpointTokenCount);
                    }

                    if (state != null)
                    {
                        state.CopyFrom(checkpointState);
                    }

                    if (errorLine == checkpointLine)
                    {
                        currentTokenIndex = errorLineContentEnd;
                        if (state != null)
                        {
                            state.LineNumber = errorLine;
                            state.NewLine = false;
                            state.StartColumnIndex = errorLineContentEnd - errorRange.From;
                            state.CurrentLineTokenTypes.Clear();
                        }

                        checkpointLine = errorLine;
                        checkpointStartIndex = currentTokenIndex;
                        checkpointTokenCount = result.Tokens.Count;
                        if (state != null)
                        {
                            checkpointState.CopyFrom(state);
                        }

                        effectiveEnd = FindNextMaskedLineStart(lineProvider, maskedLines, errorLine, text.Length, out nextMaskedLine);
                    }
                    else
                    {
                        // The error occurred on a continuation line; re-lex only from the start of the
                        // current logical statement up to the masked line so line-break tokens match.
                        currentTokenIndex = checkpointStartIndex;
                        effectiveEnd = FindNextMaskedLineStart(lineProvider, maskedLines, checkpointLine, text.Length, out nextMaskedLine);
                    }
                }
            }

            result.Tokens.Add(new Token(-1, "EOF", state?.LineNumber ?? 0, state?.StartColumnIndex ?? 0, null));
            return result;
        }

        /// <summary>
        /// Finds the best matched <see cref="LexerTokenRule{TLexerState}" /> for remaining text to generate new token.
        /// </summary>
        /// <returns>
        /// True if there is matching <see cref="LexerTokenRule{TLexerState}" />.
        /// </returns>
        private bool FindBestRule(
            string textToLex,
            int startIndex,
            int textEnd,
            TLexerState state,
            out int tokenType,
            out bool returnToken,
            out string bestMatch,
            out int bestMatchTotalLength)
        {
            returnToken = false;
            bestMatch = null;
            tokenType = 0;
            bestMatchTotalLength = 0;
            bool skipDynamic = false;
            int remainingLength = textEnd - startIndex;

            foreach (LexerTokenRule<TLexerState> tokenRule in Grammar.RegexRules)
            {
                if (tokenRule.PreUsePredicate != null && !tokenRule.PreUsePredicate(state))
                {
                    continue;
                }

                if (state != null)
                {
                    state.CurrentRuleRegex = tokenRule.RegularExpression;
                }

                Match tokenMatch = tokenRule.RegularExpression.Match(textToLex, startIndex, remainingLength);
                if (tokenMatch.Success && tokenMatch.Length > 0 && tokenMatch.Index == startIndex)
                {
                    if (bestMatch == null || tokenMatch.Length > bestMatch.Length || tokenRule.TopRule)
                    {
                        bool isFullMatch = tokenMatch.Length == remainingLength;
                        if (state != null)
                        {
                            state.FullMatch = isFullMatch;
                        }

                        string matchValue = tokenMatch.Value;

                        if (tokenRule.CanUse(state, matchValue))
                        {
                            bestMatch = matchValue;
                            bestMatchTotalLength = bestMatch.Length;
                            returnToken = tokenRule.ReturnDecisionProvider(state, bestMatch) == LexerRuleReturnDecision.ReturnToken;
                            tokenType = tokenRule.TokenType;
                            if (isFullMatch)
                            {
                                skipDynamic = true;
                                break;
                            }

                            if (tokenRule.TopRule)
                            {
                                skipDynamic = true;
                            }
                        }
                    }
                }
            }

            if (!skipDynamic && Grammar.DynamicRules.Count > 0)
            {
                // Most external dynamic tokens end on the current logical line. Copying only that part keeps
                // tokenizing linear in the size of the text.
                string logicalLine = null;
                int previousTokenType = state?.PreviousReturnedTokenType ?? 0;

                foreach (LexerDynamicRule dynamicRule in Grammar.DynamicRules)
                {
                    if (!MatchesPreviousTokenType(dynamicRule.PreviousReturnedTokenTypes, previousTokenType))
                    {
                        continue;
                    }

                    if (state != null)
                    {
                        state.CurrentRuleRegex = dynamicRule.PrefixExpression;
                    }

                    Match tokenMatch = dynamicRule.PrefixExpression.Match(textToLex, startIndex, remainingLength);
                    if (tokenMatch.Success)
                    {
                        Tuple<string, int> dynamicResult;
                        if (dynamicRule.SliceAction != null)
                        {
                            dynamicResult = dynamicRule.SliceAction(textToLex, startIndex, textEnd, state);
                        }
                        else
                        {
                            logicalLine ??= textToLex.Substring(startIndex, FindLogicalLineEnd(textToLex, startIndex, textEnd) - startIndex);

                            try
                            {
                                dynamicResult = dynamicRule.Action(logicalLine, state);
                            }
                            catch (LexerException) when (startIndex + logicalLine.Length < textEnd)
                            {
                                // The token may span lines that do not start with a continuation character.
                                dynamicResult = dynamicRule.Action(textToLex.Substring(startIndex, remainingLength), state);
                            }
                        }

                        if (bestMatch == null || dynamicResult.Item2 > bestMatch.Length)
                        {
                            bestMatch = dynamicResult.Item1;
                            returnToken = true;
                            tokenType = dynamicRule.TokenType;
                            bestMatchTotalLength = dynamicResult.Item2;
                        }
                    }
                }
            }

            return !string.IsNullOrEmpty(bestMatch);
        }

        private static bool MatchesPreviousTokenType(int[] allowedTypes, int previousTokenType)
        {
            if (allowedTypes == null)
            {
                return true;
            }

            for (int i = 0; i < allowedTypes.Length; i++)
            {
                if (allowedTypes[i] == previousTokenType)
                {
                    return true;
                }
            }

            return false;
        }

        private static int FindLineContentEnd(string text, LexerLineRange range)
        {
            int end = range.From;
            int limit = Math.Min(range.To + 1, text.Length);
            while (end < limit && text[end] != '\r' && text[end] != '\n')
            {
                end++;
            }

            return end;
        }

        private static int FindNextMaskedLineStart(
            LexerLineNumberProvider lineProvider,
            HashSet<int> maskedLines,
            int afterLine,
            int textLength,
            out int nextMaskedLine)
        {
            nextMaskedLine = -1;
            if (maskedLines == null || maskedLines.Count == 0)
            {
                return textLength;
            }

            int earliestLine = int.MaxValue;
            foreach (int line in maskedLines)
            {
                if (line > afterLine && line < earliestLine)
                {
                    earliestLine = line;
                }
            }

            if (earliestLine == int.MaxValue)
            {
                return textLength;
            }

            nextMaskedLine = earliestLine;
            var range = lineProvider.GetLineRange(earliestLine);
            return range != null ? range.From : textLength;
        }

        /// <summary>
        /// Finds the end of the current line, including continuation lines that start with '+'
        /// (allowing blank and comment lines before a continuation).
        /// </summary>
        private static int FindLogicalLineEnd(string text, int startIndex, int textEnd)
        {
            int end = FindLineBreak(text, startIndex, textEnd);
            int scan = end;

            while (scan < textEnd)
            {
                int next = scan;
                while (next < textEnd && (text[next] == '\r' || text[next] == '\n' || text[next] == ' ' || text[next] == '\t'))
                {
                    next++;
                }

                if (next == textEnd)
                {
                    break;
                }

                if (text[next] == '*' || text[next] == ';' || text[next] == '$')
                {
                    scan = FindLineBreak(text, next, textEnd);
                    continue;
                }

                if (text[next] != '+')
                {
                    break;
                }

                end = FindLineBreak(text, next, textEnd);
                scan = end;
            }

            return end;
        }

        private static int FindLineBreak(string text, int startIndex, int textEnd)
        {
            int index = startIndex;
            while (index < textEnd && text[index] != '\r' && text[index] != '\n')
            {
                index++;
            }

            return index;
        }
    }
}
