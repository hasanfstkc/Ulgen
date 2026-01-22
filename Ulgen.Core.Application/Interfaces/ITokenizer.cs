using Ulgen.Core.Application.Services;

namespace Ulgen.Core.Application.Interfaces
{
    public interface ITokenizer
    {
        SafeNGramEnumerator GetNGrams(ReadOnlyMemory<char> sentence, int maxGram = 3);
    }
}