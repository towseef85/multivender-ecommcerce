using ECommerce.Application.Common.Extensions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Categories.Dtos;
using ECommerce.Application.Features.Categories.Mappings;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Categories.Queries.GetPagedCategories;

public sealed class GetPagedCategoriesHandler : IQueryHandler<GetPagedCategoriesQuery, PagedResult<CategoryDto>>
{
    private readonly IAppDbContext _context;

    public GetPagedCategoriesHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<PagedResult<CategoryDto>> Handle(GetPagedCategoriesQuery query, CancellationToken cancellationToken)
    {
        var categories = _context.Categories.AsNoTracking()
            .Include(c => c.ParentCategory)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            categories = categories.Where(c => c.Name.Contains(term));
        }

        if (query.ParentCategoryId.HasValue)
        {
            categories = categories.Where(c => c.ParentCategoryId == query.ParentCategoryId.Value);
        }

        if (query.IsActive.HasValue)
        {
            categories = categories.Where(c => c.IsActive == query.IsActive.Value);
        }

        categories = query.SortBy?.ToLowerInvariant() switch
        {
            "name" when query.SortDirection == "desc" => categories.OrderByDescending(c => c.Name),
            "name" => categories.OrderBy(c => c.Name),
            _ when query.SortDirection == "desc" => categories.OrderByDescending(c => c.SortOrder).ThenByDescending(c => c.Name),
            _ => categories.OrderBy(c => c.SortOrder).ThenBy(c => c.Name),
        };

        var page = await categories.ToPagedResultAsync(query.PageNumber ?? 1, query.PageSize ?? 20, cancellationToken);

        return PagedResult<CategoryDto>.Create(
            page.Items.Select(c => c.ToDto()).ToList(),
            page.Page,
            page.PageSize,
            page.TotalCount);
    }
}
