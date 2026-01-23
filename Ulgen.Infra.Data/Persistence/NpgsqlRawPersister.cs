using Npgsql;
using Ulgen.Core.Application.Pipelines.Ingestion.Interfaces;
using Ulgen.Core.Domain.Entities;
namespace Ulgen.Infra.Data.Persistence;
public sealed class NpgsqlRawPersister : IRawPersister 
{
    private readonly NpgsqlDataSource _dataSource;
    public NpgsqlRawPersister(NpgsqlDataSource dataSource)
    {
        _dataSource = dataSource;
    }
    public async Task PersistAsync(RawLog log, CancellationToken ct)
    {
        await PersistAsync(log.Id, log.SourceType, log.SourcePath, log.RawPayload, ct);
    }
    public async Task PersistAsync(Guid id, string sourceType, string sourcePath, ReadOnlyMemory<byte> payload, CancellationToken ct)
    {
        const string copySql = @"COPY ""RawLogs"" (""Id"", ""CreatedAt"", ""UpdatedAt"", ""SourceType"", ""SourcePath"", ""RawPayload"") FROM STDIN (FORMAT BINARY)";
        await using var connection = await _dataSource.OpenConnectionAsync(ct);
        await using var writer = await connection.BeginBinaryImportAsync(copySql, ct);
        await writer.StartRowAsync(ct);
        await writer.WriteAsync(id, ct);
        await writer.WriteAsync(DateTime.UtcNow, ct);
        await writer.WriteAsync(DateTime.UtcNow, ct);
        await writer.WriteAsync(sourceType, ct);
        await writer.WriteAsync(sourcePath ?? (object)DBNull.Value, ct);
        await writer.WriteAsync(payload, ct);
        await writer.CompleteAsync(ct);
    }

    public async Task BulkPersistAsync(IEnumerable<RawLog> logs, CancellationToken ct)
    {
        const string copySql = @"COPY ""RawLogs"" (""Id"", ""CreatedAt"", ""UpdatedAt"", ""SourceType"", ""SourcePath"", ""RawPayload"") FROM STDIN (FORMAT BINARY)";
        await using var connection = await _dataSource.OpenConnectionAsync(ct);
        await using var writer = await connection.BeginBinaryImportAsync(copySql, ct);
        foreach (var log in logs)
        {
            await writer.StartRowAsync(ct);
            await writer.WriteAsync(log.Id, ct);
            await writer.WriteAsync(log.CreatedAt, ct);
            await writer.WriteAsync(log.UpdatedAt, ct);
            await writer.WriteAsync(log.SourceType, ct);
            await writer.WriteAsync(log.SourcePath ?? (object)DBNull.Value, ct);
            await writer.WriteAsync(log.RawPayload.AsMemory(), ct);
        }
        await writer.CompleteAsync(ct);
    }
}