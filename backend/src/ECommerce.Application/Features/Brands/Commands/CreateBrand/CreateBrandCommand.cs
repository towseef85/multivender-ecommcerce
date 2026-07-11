using ECommerce.Application.Features.Brands.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Brands.Commands.CreateBrand;

public sealed record CreateBrandCommand(
    string Name,
    string? Description,
    bool IsActive) : ICommand<BrandDto>;
