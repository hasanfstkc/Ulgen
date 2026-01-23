using Ulgen.Core.Application.Interfaces;
using Ulgen.Core.Application.Pipelines.Ingestion.Adapters;
using Ulgen.Core.Application.Pipelines.Ingestion.Interfaces;
namespace Ulgen.Core.Application.Pipelines.Ingestion.Orchestrators
{
    public sealed class FileIngestionOrchestrator
    {
        private readonly FileSourceAdapter _fileAdapter;
        private readonly IIngestionPipe _xmlPipe;
        private readonly IIngestionRulesProvider _rulesProvider;
        public FileIngestionOrchestrator(
            FileSourceAdapter fileAdapter,
            IIngestionPipe xmlPipe,
            IIngestionRulesProvider rulesProvider)
        {
            _fileAdapter = fileAdapter;
            _xmlPipe = xmlPipe;
            _rulesProvider = rulesProvider;
        }

        public async Task RunAsync(CancellationToken ct)
        {
            var rules = await _rulesProvider.GetAsync(ct);
            if (rules.Sources.XmlFiles == null) return;
            await Parallel.ForEachAsync(
                rules.Sources.XmlFiles,
                new ParallelOptions
                {
                    MaxDegreeOfParallelism = rules.Performance.MaxConcurrentFetches,
                    CancellationToken = ct
                },
                async (xmlSource, token) =>
                {
                    var files = _fileAdapter.DiscoverFiles(xmlSource.Path, xmlSource.Pattern);
                    foreach (var file in files)
                    {
                        if (!string.IsNullOrEmpty(xmlSource.IdPattern) && !file.Contains(xmlSource.Name)) continue;
                        await using var stream = _fileAdapter.OpenStream(file);
                        await _xmlPipe.ExecuteAsync(stream, xmlSource.Type, file, token);
                    }
                });
        }
    }
}