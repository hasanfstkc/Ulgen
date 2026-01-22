using AngleSharp;
using Ulgen.Core.Application.Interfaces;

namespace Ulgen.Core.Application.Services
{
    public class AngleSharpParser : IContentParser
    {
        public async Task<ParsedContent> ParseAsync(string html)
        {
            // 1. Sanal bir tarayıcı bağlamı oluştur
            var context = BrowsingContext.New(Configuration.Default);
            var doc = await context.OpenAsync(req => req.Content(html));

            // 2. Çöpleri temizle (Reklam, Script, Stil)
            var junk = doc.QuerySelectorAll("script, style, nav, footer, iframe, .ads, .sidebar");
            foreach (var element in junk) element.Remove();

            // 3. Verileri ayıkla
            var title = doc.QuerySelector("h1")?.TextContent?.Trim() ?? doc.Title ?? "No Title";

            // Sadece ana metin odaklı temizlik (p, h2, h3 etiketlerini birleştir)
            var paragraphs = doc.QuerySelectorAll("p, h2, h3").Select(p => p.TextContent.Trim());
            var cleanText = string.Join("\n\n", paragraphs);

            var author = doc.QuerySelector(".author, [rel='author'], meta[name='author']")?.GetAttribute("content")
                         ?? doc.QuerySelector(".author")?.TextContent?.Trim() ?? "Unknown";

            var links = doc.QuerySelectorAll("a[href]")
                .Select(a => a.GetAttribute("href"))
                .Where(href => !string.IsNullOrEmpty(href) && href.StartsWith("http"))
                .Distinct().ToList();

            return new ParsedContent(title, cleanText, author, links);
        }
    }
}