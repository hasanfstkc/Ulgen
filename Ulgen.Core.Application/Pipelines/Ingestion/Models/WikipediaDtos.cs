using System.Text.Json.Serialization;
namespace Ulgen.Core.Application.Pipelines.Ingestion.Models;
public sealed record WikipediaApiResponse(
    [property: JsonPropertyName("query")] WikipediaQuery Query
);
public sealed record WikipediaQuery(
    [property: JsonPropertyName("pages")] Dictionary<string, WikipediaPage> Pages
);
public sealed record WikipediaPage(
    [property: JsonPropertyName("pageid")] int PageId,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("extract")] string Extract
);