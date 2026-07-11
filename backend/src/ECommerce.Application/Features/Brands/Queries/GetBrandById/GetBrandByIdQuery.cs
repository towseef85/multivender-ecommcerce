using ECommerce.Application.Features.Brands.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Brands.Queries.GetBrandById;

public sealed record GetBrandByIdQuery(Ulid Id) : IQuery<BrandDto>;
