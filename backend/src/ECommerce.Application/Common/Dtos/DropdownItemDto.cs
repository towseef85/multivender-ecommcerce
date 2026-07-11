namespace ECommerce.Application.Common.Dtos;

/// <summary>Minimal shape for populating select/dropdown controls — never the full entity DTO.</summary>
public sealed record DropdownItemDto(Ulid Id, string Name);
