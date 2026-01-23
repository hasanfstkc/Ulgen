using Ulgen.Core.Domain.Entities;
namespace Ulgen.Core.Application.Pipelines.Ingestion.Interfaces;
public interface IRawPersister
{
    Task PersistAsync(RawLog log, CancellationToken ct);
    Task PersistAsync(Guid id, string sourceType, string sourcePath, ReadOnlyMemory<byte> payload, CancellationToken ct);
    Task BulkPersistAsync(IEnumerable<RawLog> logs, CancellationToken ct);
}