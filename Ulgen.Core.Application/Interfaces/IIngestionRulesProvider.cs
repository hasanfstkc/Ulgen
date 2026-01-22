using Ulgen.Core.Application.Pipelines.Ingestion.Models;
namespace Ulgen.Core.Application.Interfaces
{
    public interface IIngestionRulesProvider
    {
        Task<IngestionRules> GetAsync(CancellationToken ct);
    }
}