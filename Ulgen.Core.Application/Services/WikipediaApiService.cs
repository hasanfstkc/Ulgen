using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Application.Pipelines.Ingestion.Models;
namespace Ulgen.Core.Application.Services
{
    public class WikipediaApiService : IWikipediaService
    {
        //private readonly HttpClient _httpClient;
        //private readonly ILogger<WikipediaApiService> _logger;
        //public WikipediaApiService(HttpClient httpClient, ILogger<WikipediaApiService> logger)
        //{
        //    _httpClient = httpClient;
        //    _logger = logger;
        //    if (!_httpClient.DefaultRequestHeaders.Contains("User-Agent"))
        //    {
        //        _httpClient.DefaultRequestHeaders.Add("User-Agent", "UlgenBot/1.0 (canhasan35@gmail.com)");
        //    }
        //}
        //public async Task<string?> GetPageContentAsync(string title, CancellationToken ct)
        //{
        //    // explaintext=1: HTML'den arındırılmış temiz metin getirir.
        //    // redirects=1: Yönlendirmeleri (Örn: THY -> Türk Hava Yolları) takip eder.
        //    var url = $"https://tr.wikipedia.org/w/api.php?action=query&format=json&prop=extracts&titles={Uri.EscapeDataString(title)}&explaintext=1&redirects=1";
        //    try
        //    {
        //        var response = await _httpClient.GetFromJsonAsync<WikipediaApiResponse>(url, ct);
        //        var page = response?.Query.Pages.Values.FirstOrDefault();
        //        if (page == null || page.PageId < 0) return null;
        //        return page.Extract;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Wikipedia fetch failed for: {Title}", title);
        //        return null;
        //    }
        //}
    }
}