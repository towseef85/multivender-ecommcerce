using ECommerce.Application.Features.Vendors.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Vendors.Queries.GetVendorById;

public sealed record GetVendorByIdQuery(Ulid Id) : IQuery<VendorDto>;
