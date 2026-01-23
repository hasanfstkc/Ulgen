using AngleSharp;
using Ulgen.Core.Application.Interfaces;

namespace Ulgen.Core.Application.Services
{
    public class AngleSharpParser : IContentParser
    {
        public async Task<ParsedContent> ParseAsync(string html)
        {
            var context = BrowsingContext.New(Configuration.Default);
            var doc = await context.OpenAsync(req => req.Content(html));
            var junk = doc.QuerySelectorAll("script, style, nav, footer, iframe, .ads, .sidebar");
            foreach (var element in junk) element.Remove();
            var title = doc.QuerySelector("h1")?.TextContent?.Trim() ?? doc.Title ?? "No Title";
            var paragraphs = doc.QuerySelectorAll("p, h2, h3").Select(p => p.TextContent.Trim());
            var cleanText = string.Join("\n\n", paragraphs);
            var author = doc.QuerySelector(".author, [rel='author'], meta[name='author']")?
                .GetAttribute("content") ?? 
                doc.QuerySelector(".author")?
                .TextContent?
                .Trim() ?? "Unknown";
            var links = doc.QuerySelectorAll("a[href]")
                .Select(a => a.GetAttribute("href"))
                .Where(href => !string.IsNullOrEmpty(href) && href.StartsWith("http"))
                .Distinct().ToList();
            return new ParsedContent(title, cleanText, author, links);
        }
    }
}