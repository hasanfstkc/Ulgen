using Ulgen.Core.Application.Interfaces;
namespace Ulgen.Core.Application.Services
{
    public sealed class FastTokenizer : ITokenizer
    {
        public SafeNGramEnumerator GetNGrams(ReadOnlyMemory<char> sentence, int maxGram = 3)
        {
            return new SafeNGramEnumerator(sentence.Span, maxGram);
        }
    }
    public ref struct SafeNGramEnumerator
    {
        private readonly ReadOnlySpan<char> _text;
        private readonly int _maxGram;
        private int _currentN;
        private int _position;
        public SafeNGramEnumerator(ReadOnlySpan<char> text, int maxGram)
        {
            _text = text;
            _maxGram = maxGram;
            _currentN = maxGram;
            _position = 0;
            Current = default;
        }
        public SafeNGramEnumerator GetEnumerator() => this;
        public ReadOnlySpan<char> Current { get; private set; }
        public bool MoveNext()
        {
            while (_currentN >= 1)
            {
                if (TryGetNextNGram(_text, _position, _currentN, out int start, out int end, out int nextPosition))
                {
                    Current = _text.Slice(start, end - start);
                    _position = nextPosition;
                    return true;
                }
                _currentN--;
                _position = 0;
            }
            return false;
        }
        private static bool TryGetNextNGram(ReadOnlySpan<char> text, int startPos, int n, out int start, out int end, out int nextPos)
        {
            start = -1;
            end = -1;
            nextPos = -1;
            int currentPos = startPos;
            int wordsFound = 0;
            int firstWordEnd = -1;
            while (currentPos < text.Length && char.IsWhiteSpace(text[currentPos])) currentPos++;
            if (currentPos >= text.Length) return false;
            start = currentPos;
            int scanPos = currentPos;
            while (wordsFound < n && scanPos < text.Length)
            {
                while (scanPos < text.Length && !char.IsWhiteSpace(text[scanPos])) scanPos++;
                wordsFound++;
                if (wordsFound == 1) firstWordEnd = scanPos;
                if (wordsFound == n)
                {
                    end = scanPos;
                    nextPos = firstWordEnd;
                    return true;
                }
                while (scanPos < text.Length && char.IsWhiteSpace(text[scanPos])) scanPos++;
            }
            return false;
        }
    }
}