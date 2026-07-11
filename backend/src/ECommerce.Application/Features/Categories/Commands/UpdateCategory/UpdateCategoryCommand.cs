using ECommerce.Application.Features.Categories.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Categories.Commands.UpdateCategory;

public sealed record UpdateCategoryCommand(
    Ulid Id,
    string Name,
    string? Description,
    Ulid? ParentCategoryId,
    bool IsActive,
    int SortOrder) : ICommand<CategoryDto>;
