using ECommerce.Application.Features.Brands.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Brands.Commands.UpdateBrand;

public sealed record UpdateBrandCommand(
    Ulid Id,
    string Name,
    string? Description,
    bool IsActive) : ICommand<BrandDto>;
