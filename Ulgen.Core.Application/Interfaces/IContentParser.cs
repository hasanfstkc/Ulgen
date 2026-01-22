namespace Ulgen.Core.Application.Interfaces
{
    public interface IContentParser
    {
        Task<ParsedContent> ParseAsync(string html);
    }
    public record ParsedContent(string Title, string CleanText, string Author, List<string> Links);
}