using ECommerce.Application.Common.Extensions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Vendors.Dtos;
using ECommerce.Application.Features.Vendors.Mappings;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Vendors.Queries.GetPagedVendors;

public sealed class GetPagedVendorsHandler : IQueryHandler<GetPagedVendorsQuery, PagedResult<VendorDto>>
{
    private readonly IAppDbContext _context;

    public GetPagedVendorsHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<PagedResult<VendorDto>> Handle(GetPagedVendorsQuery query, CancellationToken cancellationToken)
    {
        var vendors = _context.Vendors.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            vendors = vendors.Where(v => v.Name.Contains(term) || v.Slug.Contains(term));
        }

        if (query.Status.HasValue)
        {
            vendors = vendors.Where(v => v.Status == query.Status.Value);
        }

        if (query.IsActive.HasValue)
        {
            vendors = vendors.Where(v => v.IsActive == query.IsActive.Value);
        }

        vendors = query.SortDirection == "desc"
            ? vendors.OrderByDescending(v => v.CreatedAt)
            : vendors.OrderBy(v => v.Name);

        var page = await vendors.Select(v => v.ToDto())
            .ToPagedResultAsync(query.PageNumber ?? 1, query.PageSize ?? 20, cancellationToken);

        return page;
    }
}
