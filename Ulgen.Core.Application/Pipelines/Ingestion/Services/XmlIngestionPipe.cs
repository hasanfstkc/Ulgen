using System.Buffers;
using System.IO.Pipelines;
using Ulgen.Core.Application.Pipelines.Ingestion.Interfaces;
using Ulgen.Core.Domain.Utilities;
namespace Ulgen.Core.Application.Pipelines.Ingestion.Services;
public sealed class XmlIngestionPipe : IIngestionPipe
{
    private readonly IRawPersister _persister;
    public XmlIngestionPipe(IRawPersister persister)
    {
        _persister = persister;
    }
    public async Task ExecuteAsync(Stream sourceStream, string sourceType, string sourcePath, CancellationToken ct)
    {
        var jobId = SequentialGuidGenerator.Create();
        var reader = PipeReader.Create(sourceStream);
        try
        {
            while (true)
            {
                ReadResult result = await reader.ReadAsync(ct);
                ReadOnlySequence<byte> buffer = result.Buffer;

                if (!buffer.IsEmpty)
                {
                    foreach (var segment in buffer)
                    {
                        await _persister.PersistAsync(jobId, sourceType, sourcePath, segment, ct);
                    }
                }
                reader.AdvanceTo(buffer.End);
                if (result.IsCompleted) break;
            }
        }
        finally
        {
            await reader.CompleteAsync();
        }
    }
}