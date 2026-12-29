using System.Collections.Generic;

namespace SpiceSharpParser.Lexers
{
    public class LexerLineNumberProvider
    {
        private readonly string _text;
        private readonly List<LexerLineRange> _ranges = new List<LexerLineRange>();

        public LexerLineNumberProvider(string text)
        {
            _text = text;

            Init();
        }

        public int GetLineForIndex(int textIndex)
        {
            var range = FindRangeForIndex(textIndex);
            return range != null ? range.LineNumber : -1;
        }

        public int GetColumnForIndex(int textIndex)
        {
            var range = FindRangeForIndex(textIndex);
            return range != null ? textIndex - range.From : -1;
        }

        internal LexerLineRange FindRangeForIndex(int textIndex)
        {
            // binary search over line ranges
            int start = 0;
            int end = _ranges.Count - 1;

            while (start <= end)
            {
                int middle = (end + start) / 2;

                if (_ranges[middle].From <= textIndex && textIndex <= _ranges[middle].To)
                {
                    return _ranges[middle];
                }
                else if (_ranges[middle].From > textIndex)
                {
                    end = middle - 1;
                }
                else if (_ranges[middle].To < textIndex)
                {
                    start = middle + 1;
                }
                else
                {
                    return null;
                }
            }

            return null;
        }

        internal LexerLineRange GetLineRange(int lineNumber)
        {
            if (lineNumber <= 0 || lineNumber > _ranges.Count)
            {
                return null;
            }

            return _ranges[lineNumber - 1];
        }

        private void Init()
        {
            int currentIndex = 0;

            var newRange = new LexerLineRange { From = 0, LineNumber = 1 };
            int currentLineNumber = 1;

            while (currentIndex < _text.Length)
            {
                if (_text[currentIndex] == '\r')
                {
                    if ((_text.Length > currentIndex + 1) && _text[currentIndex + 1] == '\n')
                    {
                        newRange.To = currentIndex + 1;
                        newRange.LineNumber = currentLineNumber;
                        _ranges.Add(newRange);

                        currentLineNumber++;
                        currentIndex += 2;

                        newRange = new LexerLineRange { From = currentIndex, LineNumber = currentLineNumber };
                    }
                    else
                    {
                        newRange.To = currentIndex;
                        newRange.LineNumber = currentLineNumber;
                        _ranges.Add(newRange);

                        currentLineNumber++;
                        currentIndex++;

                        newRange = new LexerLineRange { From = currentIndex, LineNumber = currentLineNumber };
                    }
                }
                else if (_text[currentIndex] == '\n')
                {
                    newRange.To = currentIndex;
                    newRange.LineNumber = currentLineNumber;
                    _ranges.Add(newRange);

                    currentLineNumber++;
                    currentIndex++;

                    newRange = new LexerLineRange { From = currentIndex, LineNumber = currentLineNumber };
                }
                else
                {
                    currentIndex++;
                }
            }

            newRange.To = _text.Length - 1;
            _ranges.Add(newRange);
        }
    }
}