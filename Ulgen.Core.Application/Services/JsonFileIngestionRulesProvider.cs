using System.Text.Json;
using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Application.Pipelines.Ingestion.Models;

namespace Ulgen.Core.Application.Services
{
    public class JsonFileIngestionRulesProvider : IIngestionRulesProvider
    {
        private readonly string _filePath;
        public JsonFileIngestionRulesProvider(string filePath)
        {
            _filePath = filePath;
        }
        private IngestionRules? _cache;
        public async Task<IngestionRules> GetAsync(CancellationToken ct)
        {
            if (_cache != null) return _cache;
            if (!File.Exists(_filePath)) throw new FileNotFoundException($"Kurallar Json dosyası şu dosya yolunda bulunamadı: {_filePath}");
            await using var fs = File.OpenRead(_filePath);
            _cache = await JsonSerializer.DeserializeAsync<IngestionRules>(fs, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }, ct);
            return _cache!;
        }
    }
}