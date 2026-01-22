namespace Ulgen.Core.Application.DTOs;
public record CreateEntityDto(string EntityType, List<PropertyDto> Properties);
public record PropertyDto(string Key, string Value, string Source);