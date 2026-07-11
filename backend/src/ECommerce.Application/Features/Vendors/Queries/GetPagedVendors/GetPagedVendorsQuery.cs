using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Vendors.Dtos;
using ECommerce.Domain.Enums;
using Mediator;

namespace ECommerce.Application.Features.Vendors.Queries.GetPagedVendors;

public sealed record GetPagedVendorsQuery : PagedQueryBase, IQuery<PagedResult<VendorDto>>
{
    public VendorStatus? Status { get; init; }

    public bool? IsActive { get; init; }
}
