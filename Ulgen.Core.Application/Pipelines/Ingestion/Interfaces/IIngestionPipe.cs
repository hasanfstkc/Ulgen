namespace Ulgen.Core.Application.Pipelines.Ingestion.Interfaces
{
    public interface IIngestionPipe
    {
        Task ExecuteAsync(Stream sourceStream, string sourceType, string sourcePath, CancellationToken ct);
    }
}