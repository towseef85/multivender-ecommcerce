using ECommerce.Application.Features.Categories.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Categories.Commands.CreateCategory;

public sealed record CreateCategoryCommand(
    string Name,
    string? Description,
    Ulid? ParentCategoryId,
    bool IsActive,
    int SortOrder) : ICommand<CategoryDto>;
