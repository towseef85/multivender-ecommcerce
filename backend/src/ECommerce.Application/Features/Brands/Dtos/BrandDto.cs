namespace ECommerce.Application.Features.Brands.Dtos;

public sealed record BrandDto(
    Ulid Id,
    string Name,
    string? Description,
    string? ImageUrl,
    bool IsActive);
