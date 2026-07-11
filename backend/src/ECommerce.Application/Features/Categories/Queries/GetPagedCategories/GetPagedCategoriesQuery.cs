using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Categories.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Categories.Queries.GetPagedCategories;

public sealed record GetPagedCategoriesQuery : PagedQueryBase, IQuery<PagedResult<CategoryDto>>
{
    public Ulid? ParentCategoryId { get; init; }

    public bool? IsActive { get; init; }
}
