using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Application.Pipelines.Ingestion.Models;
using Ulgen.Core.Application.Services;
using Ulgen.Core.Domain.Entities;
namespace Ulgen.Core.Application.Pipelines.Ingestion.Orchestrators
{
    public sealed class SeedScrapeOrchestrator
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IIngestionRulesProvider _rulesProvider;
        private readonly ContentHashService _hashService;
        private readonly IScrapedDataService _scrapedDataService;
        private readonly Random _rng = new();
        private readonly ILogger<SeedScrapeOrchestrator> _logger;
        private readonly IContentParser _parser;
        public SeedScrapeOrchestrator(
            IHttpClientFactory httpClientFactory,
            IIngestionRulesProvider rulesProvider,
            ContentHashService hashService,
            IScrapedDataService scrapedDataService,
            ILogger<SeedScrapeOrchestrator> logger,
            IContentParser parser)
        {
            _httpClientFactory = httpClientFactory;
            _rulesProvider = rulesProvider;
            _hashService = hashService;
            _scrapedDataService = scrapedDataService;
            _logger = logger;
            _parser = parser;
        }
        #region Main Logic (Orchestration)
        public async Task RunOnceAsync(CancellationToken ct)
        {
            var rules = await _rulesProvider.GetAsync(ct);
            var seedUrls = PickSeedUrls(rules, batchSize: 20);
            var fetchTasks = seedUrls.Select(url => FetchHtmlSafeAsync(url, rules, ct));
            var results = (await Task.WhenAll(fetchTasks)).Where(r => r.IsSuccess).ToList();
            var scrapedList = new List<ScrapedData>();
            var salt = Environment.GetEnvironmentVariable(rules.Hashing?.HashSaltEnvVar ?? "ULGEN_HASH_SALT");
            foreach (var page in results)
            {
                if (!rules.Core.AllowedLanguages.Any(lang => page.Html.Contains($"lang=\"{lang}\""))) continue;
                var hash = _hashService.ComputeSha256Hex(page.Html, salt);
                if (await _scrapedDataService.AnyAsync(x => x.Hash == hash))
                    continue;
                var parsed = await _parser.ParseAsync(page.Html);
                scrapedList.Add(new ScrapedData
                {
                    Title = parsed.Title,
                    Author = parsed.Author,
                    ScrapedAt = DateTime.UtcNow,
                    SourceUrl = page.Url,
                    Content = parsed.CleanText,
                    Hash = hash
                });
            }
            if (scrapedList.Any())
            {
                await _scrapedDataService.AddRangeAsync(scrapedList);
                await _scrapedDataService.SaveAsync();
            }
        }
        #endregion
        #region Fetching & Network Logic (Stealth & Memory Safety)
        private async Task<FetchResult> FetchHtmlSafeAsync(string url, IngestionRules rules, CancellationToken ct)
        {
            try
            {
                var html = await FetchHtmlAsync(url, rules, ct);
                return FetchResult.Success(url, html);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching URL: {Url}", url, ex.Message);
                return FetchResult.Fail(url, ex.Message);
            }
        }
        private async Task<string> FetchHtmlAsync(string url, IngestionRules rules, CancellationToken ct)
        {
            var client = _httpClientFactory.CreateClient("Ulgen");
            await Task.Delay(_rng.Next(1000, 5000), ct);

            using var req = CreateStealthRequest(url);

            using var resp = await client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
            resp.EnsureSuccessStatusCode();

            var contentType = resp.Content.Headers.ContentType?.MediaType ?? string.Empty;
            bool isAllowed = rules.Formats?.Enabled?.Any(f => contentType.Contains(f, StringComparison.OrdinalIgnoreCase)) ?? contentType.Contains("html");

            if (!isAllowed) throw new InvalidOperationException($"Disallowed Content-Type: {contentType}");

            ValidateContentSize(resp, rules);

            return await ReadHtmlStreamAsync(resp, rules, ct);
        }
        #endregion
        #region Private Helpers
        private HttpRequestMessage CreateStealthRequest(string url)
        {
            var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Version = HttpVersion.Version20;
            var userAgents = new[]
            {
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) Chrome/120.0.0.0 Safari/537.36",
            "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) Safari/605.1.15",
            "Mozilla/5.0 (X11; Linux x86_64) Firefox/121.0"
        };
            var referers = new[] { "https://www.google.com/", "https://www.bing.com/", "https://x.com/", "https://www.reddit.com/" };
            req.Headers.UserAgent.ParseAdd(userAgents[_rng.Next(userAgents.Length)]);
            req.Headers.Referrer = new Uri(referers[_rng.Next(referers.Length)]);

            req.Headers.Add("Accept-Language", "tr-TR,tr;q=0.9,en-US;q=0.8,en;q=0.7");
            req.Headers.Add("Sec-Fetch-Site", "none");
            req.Headers.Add("Sec-Fetch-User", "?1");
            req.Headers.Add("Sec-Fetch-Dest", "document");
            req.Headers.Add("Sec-Fetch-Mode", "navigate");
            req.Headers.Add("Upgrade-Insecure-Requests", "1");
            req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xhtml+xml"));
            req.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("text/html"));
            return req;
        }
        private void ValidateContentSize(HttpResponseMessage resp, IngestionRules rules)
        {
            long maxBytes = resp.Content.Headers.ContentType?.MediaType == "application/pdf"
                ? rules.Formats?.PdfLimits?.MaxPdfBytes ?? 20000000
                : 5000000;
            var contentLength = resp.Content.Headers.ContentLength;
            if (contentLength.HasValue && contentLength > maxBytes) throw new InvalidOperationException($"File too large: {contentLength} bytes");
        }
        private async Task<string> ReadHtmlStreamAsync(HttpResponseMessage resp, IngestionRules rules, CancellationToken ct)
        {
            using var stream = await resp.Content.ReadAsStreamAsync(ct);

            int previewSize = rules.Formats?.PreviewFetchBytes ?? 4096;

            byte[] buffer = new byte[previewSize];


            int totalRead = 0;
            int bytesRead;

            while (totalRead < previewSize && (bytesRead = await stream.ReadAsync(buffer, totalRead, previewSize - totalRead, ct)) > 0)
            {
                totalRead += bytesRead;
            }

            var previewText = Encoding.UTF8.GetString(buffer, 0, totalRead);
            using var reader = new StreamReader(stream, Encoding.UTF8);
            var remainingText = await reader.ReadToEndAsync();

            return previewText + remainingText;
        }
        private static IReadOnlyList<string> PickSeedUrls(IngestionRules rules, int batchSize)
        {
            return rules.Sources.Seeds
                .SelectMany(s => s.EntryUrls ?? Enumerable.Empty<string>())
                .Where(u => !string.IsNullOrWhiteSpace(u))
                .Take(batchSize)
                .ToList();
        }
        private sealed record FetchResult(string Url, string Html, bool IsSuccess, string? ErrorMessage = null)
        {
            public static FetchResult Success(string url, string html) => new(url, html, true);
            public static FetchResult Fail(string url, string message) => new(url, string.Empty, false, message);
        }
        #endregion
    }
}