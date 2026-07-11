using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Products.Dtos;
using ECommerce.Domain.Enums;
using Mediator;

namespace ECommerce.Application.Features.Products.Queries.GetPagedProducts;

public sealed record GetPagedProductsQuery : PagedQueryBase, IQuery<PagedResult<ProductDto>>
{
    public Ulid? CategoryId { get; init; }

    public Ulid? BrandId { get; init; }

    public bool? IsActive { get; init; }

    public bool? IsFeatured { get; init; }

    public bool? HasVariants { get; init; }

    public decimal? MinPrice { get; init; }

    public decimal? MaxPrice { get; init; }

    public ProductStatus? Status { get; init; }
}
