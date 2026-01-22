using Ulgen.Core.Application.Interfaces;

namespace Ulgen.Core.Application.Services
{
    public sealed class TextSegmenter : ITextSegmenter
    {
        private readonly IAbbreviationProvider _abbrProvider;
        public TextSegmenter(IAbbreviationProvider abbrProvider) => _abbrProvider = abbrProvider;
        public SentenceEnumerator GetSentences(ReadOnlyMemory<char> content)
        {
            return new SentenceEnumerator(content, _abbrProvider);
        }
    }
    public ref struct SentenceEnumerator
    {
        private readonly ReadOnlyMemory<char> _content;
        private readonly IAbbreviationProvider _abbrProvider;
        private static readonly char[] Noktalama = { '.', '!', '?' };
        private int _start;

        public SentenceEnumerator(ReadOnlyMemory<char> content, IAbbreviationProvider abbrProvider)
        {
            _content = content;
            _abbrProvider = abbrProvider;
            _start = 0;
            Current = default;
        }

        public SentenceEnumerator GetEnumerator() => this;
        public ReadOnlyMemory<char> Current { get; private set; }

        public bool MoveNext()
        {
            while (_start < _content.Length)
            {
                var remaining = _content.Slice(_start);
                int terminatorIndex = remaining.Span.IndexOfAny(Noktalama);

                if (terminatorIndex == -1)
                {
                    Current = remaining.Trim();
                    _start = _content.Length;
                    return true;
                }

                int absoluteTerminatorIndex = _start + terminatorIndex;

                // IsAbbreviation kontrolü (Span üzerinden, 0 allocation)
                if (IsAbbreviation(_content.Span, _start, absoluteTerminatorIndex))
                {
                    _start = absoluteTerminatorIndex + 1;
                    continue;
                }

                int length = (absoluteTerminatorIndex - _start) + 1;
                Current = _content.Slice(_start, length).Trim();
                _start = absoluteTerminatorIndex + 1;
                return true;
            }
            return false;
        }

        private bool IsAbbreviation(ReadOnlySpan<char> span, int start, int termIndex)
        {
            if (span[termIndex] != '.') return false;
            int searchArea = termIndex - start;
            int lastSpace = span.Slice(start, searchArea).LastIndexOf(' ');
            int wordStart = lastSpace == -1 ? start : start + lastSpace + 1;
            return _abbrProvider.IsAbbreviation(span.Slice(wordStart, termIndex - wordStart + 1));
        }
    }
}