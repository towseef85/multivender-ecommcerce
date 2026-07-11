namespace ECommerce.Application.Features.Categories.Dtos;

public sealed record CategoryDto(
    Ulid Id,
    string Name,
    string? Description,
    Ulid? ParentCategoryId,
    string? ParentCategoryName,
    string? ImageUrl,
    bool IsActive,
    int SortOrder);

public sealed record CategoryTreeItemDto(
    Ulid Id,
    string Name,
    Ulid? ParentCategoryId,
    IReadOnlyList<CategoryTreeItemDto> Children);
