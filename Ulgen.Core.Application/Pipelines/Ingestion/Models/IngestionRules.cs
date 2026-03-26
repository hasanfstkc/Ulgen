using System.Text.Json.Serialization;
namespace Ulgen.Core.Application.Pipelines.Ingestion.Models;
public sealed record IngestionRules(
    [property: JsonPropertyName("version")] string Version,
    [property: JsonPropertyName("core")] CoreSettings Core,
    [property: JsonPropertyName("formats")] FormatsSettings Formats,
    [property: JsonPropertyName("performance")] PerformanceSettings Performance,
    [property: JsonPropertyName("hashing")] HashingSettings Hashing,
    [property: JsonPropertyName("source_types")] Dictionary<string, SourceTypeSettings> SourceTypes,
    [property: JsonPropertyName("entity_types")] EntityTypeSettings EntityTypes,
    [property: JsonPropertyName("fact_classes")] FactClassSettings FactClasses,
    [property: JsonPropertyName("sources")] SourcesSettings Sources,
    [property: JsonPropertyName("ontology_seeding")] OntologySeedingSettings OntologySeeding,
    [property: JsonPropertyName("identification_rules")] IdentificationRules IdentificationRules
);
public sealed record CoreSettings(
    [property: JsonPropertyName("allowed_languages")] IReadOnlyList<string> AllowedLanguages,
    [property: JsonPropertyName("fallback_first_seen_year")] int FallbackFirstSeenYear,
    [property: JsonPropertyName("use_conditional_requests")] bool UseConditionalRequests,
    [property: JsonPropertyName("start_when_program_starts")] bool StartWhenProgramStarts,
    [property: JsonPropertyName("start_when_program_starts_Files")] bool StartWhenProgramStartsFiles,
    [property: JsonPropertyName("start_when_program_starts_Semantic")] bool StartWhenProgramStartsSemantic

);
public sealed record FormatsSettings(
    [property: JsonPropertyName("enabled")] IReadOnlyList<string> Enabled,
    [property: JsonPropertyName("preview_fetch_bytes")] int PreviewFetchBytes,
    [property: JsonPropertyName("pdf_limits")] PdfLimits PdfLimits,
    [property: JsonPropertyName("image_limits")] ImageLimits ImageLimits
);
public sealed record PdfLimits(
    [property: JsonPropertyName("max_pdf_bytes")] long MaxPdfBytes,
    [property: JsonPropertyName("allowed_mime_types")] IReadOnlyList<string> AllowedMimeTypes
);
public sealed record ImageLimits(
    [property: JsonPropertyName("max_image_bytes")] long MaxImageBytes,
    [property: JsonPropertyName("allowed_mime_types")] IReadOnlyList<string> AllowedMimeTypes
);
public sealed record PerformanceSettings(
    [property: JsonPropertyName("max_concurrent_fetches")] int MaxConcurrentFetches,
    [property: JsonPropertyName("max_requests_per_minute_per_domain")] int MaxRequestsPerMinute
);
public sealed record HashingSettings(
    [property: JsonPropertyName("hash_algorithm")] string HashAlgorithm,
    [property: JsonPropertyName("hash_salt_env_var")] string HashSaltEnvVar
);
public sealed record SourceTypeSettings(
    [property: JsonPropertyName("base_reliability")] double BaseReliability
);
public sealed record EntityTypeSettings(
    [property: JsonPropertyName("allowed")] IReadOnlyList<string> Allowed
);
public sealed record FactClassSettings(
    [property: JsonPropertyName("anchor_fact")] AnchorFactSettings AnchorFact,
    [property: JsonPropertyName("event_fact")] EventFactSettings EventFact
);
public sealed record AnchorFactSettings(
    [property: JsonPropertyName("ignore_time")] bool IgnoreTime,
    [property: JsonPropertyName("allowed_keys")] IReadOnlyList<string> AllowedKeys
);
public sealed record EventFactSettings(
    [property: JsonPropertyName("ignore_time")] bool IgnoreTime,
    [property: JsonPropertyName("allowed_keys")] IReadOnlyList<string> AllowedKeys
);
public sealed record SourcesSettings(
    [property: JsonPropertyName("seedsUrl")] IReadOnlyList<SeedSource> Seeds,
    [property: JsonPropertyName("XmlFiles")] IReadOnlyList<XmlSource> XmlFiles
);
public sealed record SeedSource(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("domains")] IReadOnlyList<string> Domains,
    [property: JsonPropertyName("entry_urls")] IReadOnlyList<string> EntryUrls
);
public sealed record XmlSource(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("path")] string Path,
    [property: JsonPropertyName("pattern")] string Pattern,
    [property: JsonPropertyName("id_pattern")] string IdPattern
);
public sealed record OntologySeedingSettings(
    [property: JsonPropertyName("enabled")] bool Enabled,
    [property: JsonPropertyName("concept_entity_type")] string ConceptEntityType,
    [property: JsonPropertyName("issue_entity_type")] string IssueEntityType,
    [property: JsonPropertyName("category_entity_type")] string CategoryEntityType,
    [property: JsonPropertyName("controlled_vocabulary")] ControlledVocabularySettings ControlledVocabulary
);
public sealed record ControlledVocabularySettings(
    [property: JsonPropertyName("enabled")] bool Enabled,
    [property: JsonPropertyName("strategy")] string Strategy,
    [property: JsonPropertyName("similarity_config")] SimilarityConfig SimilarityConfig,
    [property: JsonPropertyName("synonym_predicate")] string SynonymPredicate,
    [property: JsonPropertyName("is_a_predicate")] string IsAPredicate,
    [property: JsonPropertyName("canonical_name_key")] string CanonicalNameKey,
    [property: JsonPropertyName("alias_key")] string AliasKey
);
public sealed record SimilarityConfig(
    [property: JsonPropertyName("min_score")] double MinScore,
    [property: JsonPropertyName("algorithm")] string Algorithm
);
public sealed record IdentificationRules(
    [property: JsonPropertyName("issue_identifiers")] IReadOnlyList<string> IssueIdentifiers,
    [property: JsonPropertyName("concept_identifiers")] IReadOnlyList<string> ConceptIdentifiers,
    [property: JsonPropertyName("category_identifiers")] IReadOnlyList<string> CategoryIdentifiers,
    [property: JsonPropertyName("organization_identifiers")] IReadOnlyList<string> OrganizationIdentifiers
);