using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Brands.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Brands.Queries.GetPagedBrands;

public sealed record GetPagedBrandsQuery : PagedQueryBase, IQuery<PagedResult<BrandDto>>
{
    public bool? IsActive { get; init; }
}
