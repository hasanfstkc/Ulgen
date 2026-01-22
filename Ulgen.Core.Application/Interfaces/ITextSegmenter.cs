using Ulgen.Core.Application.Services;
namespace Ulgen.Core.Application.Interfaces
{
    public interface ITextSegmenter
    {
        SentenceEnumerator GetSentences(ReadOnlyMemory<char> content);
    }
}