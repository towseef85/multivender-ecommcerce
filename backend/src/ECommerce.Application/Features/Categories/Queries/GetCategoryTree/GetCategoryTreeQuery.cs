using ECommerce.Application.Features.Categories.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Categories.Queries.GetCategoryTree;

public sealed record GetCategoryTreeQuery : IQuery<IReadOnlyList<CategoryTreeItemDto>>;
