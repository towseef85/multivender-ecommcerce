using ECommerce.Application.Common.Extensions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Brands.Dtos;
using ECommerce.Application.Features.Brands.Mappings;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Brands.Queries.GetPagedBrands;

public sealed class GetPagedBrandsHandler : IQueryHandler<GetPagedBrandsQuery, PagedResult<BrandDto>>
{
    private readonly IAppDbContext _context;

    public GetPagedBrandsHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<PagedResult<BrandDto>> Handle(GetPagedBrandsQuery query, CancellationToken cancellationToken)
    {
        var brands = _context.Brands.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            brands = brands.Where(b => b.Name.Contains(term));
        }

        if (query.IsActive.HasValue)
        {
            brands = brands.Where(b => b.IsActive == query.IsActive.Value);
        }

        brands = query.SortDirection == "desc" ? brands.OrderByDescending(b => b.Name) : brands.OrderBy(b => b.Name);

        var page = await brands.ToPagedResultAsync(query.PageNumber ?? 1, query.PageSize ?? 20, cancellationToken);

        return PagedResult<BrandDto>.Create(
            page.Items.Select(b => b.ToDto()).ToList(),
            page.Page,
            page.PageSize,
            page.TotalCount);
    }
}
