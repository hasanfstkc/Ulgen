using System.Text;
using System.Xml;
using ICSharpCode.SharpZipLib.BZip2;
using Ulgen.Core.Application.Pipelines.Ingestion.Interfaces;
using Ulgen.Core.Domain.Entities;
using Ulgen.Core.Domain.Utilities;
namespace Ulgen.Core.Application.Pipelines.Ingestion.Services;

public sealed class XmlIngestionPipe : IIngestionPipe
{
    private readonly IRawPersister _persister;
    private const int BatchSize = 1000;
    public XmlIngestionPipe(IRawPersister persister)
    {
        _persister = persister;
    }
    public async Task ExecuteAsync(Stream sourceStream, string sourceType, string sourcePath, CancellationToken ct)
    {
        using var bz2Stream = new BZip2InputStream(sourceStream);
        var settings = new XmlReaderSettings { Async = true, DtdProcessing = DtdProcessing.Ignore };
        using var reader = XmlReader.Create(bz2Stream, settings);
        var batch = new List<RawLog>(BatchSize);
        while (await reader.ReadAsync())
        {
            if (reader.NodeType == XmlNodeType.Element && reader.Name == "page")
            {
                var pageXml = await reader.ReadOuterXmlAsync();
                var decodedXml = System.Net.WebUtility.HtmlDecode(pageXml);
                var payload = Encoding.UTF8.GetBytes(decodedXml);
                batch.Add(new RawLog
                {
                    Id = SequentialGuidGenerator.Create(),
                    SourceType = sourceType,
                    SourcePath = sourcePath,
                    RawPayload = payload,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
                if (batch.Count >= BatchSize)
                {
                    await _persister.BulkPersistAsync(batch, ct);
                    batch.Clear();
                }
            }
        }
        if (batch.Count > 0)
        {
            await _persister.BulkPersistAsync(batch, ct);
        }
    }
}