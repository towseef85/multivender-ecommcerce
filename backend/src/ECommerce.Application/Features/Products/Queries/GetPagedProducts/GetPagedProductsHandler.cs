using ECommerce.Application.Common.Extensions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Products.Dtos;
using ECommerce.Application.Features.Products.Mappings;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Products.Queries.GetPagedProducts;

public sealed class GetPagedProductsHandler : IQueryHandler<GetPagedProductsQuery, PagedResult<ProductDto>>
{
    private readonly IAppDbContext _context;

    public GetPagedProductsHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<PagedResult<ProductDto>> Handle(GetPagedProductsQuery query, CancellationToken cancellationToken)
    {
        var products = _context.Products.AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            products = products.Where(p =>
                p.Name.Contains(term) ||
                (p.SKU != null && p.SKU.Contains(term)) ||
                (p.Barcode != null && p.Barcode.Contains(term)));
        }

        if (query.CategoryId.HasValue)
        {
            products = products.Where(p => p.CategoryId == query.CategoryId.Value);
        }

        if (query.BrandId.HasValue)
        {
            products = products.Where(p => p.BrandId == query.BrandId.Value);
        }

        if (query.IsActive.HasValue)
        {
            products = products.Where(p => p.IsActive == query.IsActive.Value);
        }

        if (query.IsFeatured.HasValue)
        {
            products = products.Where(p => p.IsFeatured == query.IsFeatured.Value);
        }

        if (query.HasVariants.HasValue)
        {
            products = products.Where(p => p.HasVariants == query.HasVariants.Value);
        }

        if (query.MinPrice.HasValue)
        {
            products = products.Where(p => p.BasePrice >= query.MinPrice.Value);
        }

        if (query.MaxPrice.HasValue)
        {
            products = products.Where(p => p.BasePrice <= query.MaxPrice.Value);
        }

        if (query.Status.HasValue)
        {
            products = products.Where(p => p.Status == query.Status.Value);
        }

        products = query.SortBy?.ToLowerInvariant() switch
        {
            "price" when query.SortDirection == "desc" => products.OrderByDescending(p => p.BasePrice),
            "price" => products.OrderBy(p => p.BasePrice),
            "name" when query.SortDirection == "desc" => products.OrderByDescending(p => p.Name),
            _ => products.OrderBy(p => p.Name),
        };

        var page = await products.ToPagedResultAsync(query.PageNumber ?? 1, query.PageSize ?? 20, cancellationToken);

        return PagedResult<ProductDto>.Create(
            page.Items.Select(p => p.ToDto()).ToList(),
            page.Page,
            page.PageSize,
            page.TotalCount);
    }
}
