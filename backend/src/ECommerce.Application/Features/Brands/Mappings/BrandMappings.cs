using ECommerce.Application.Features.Brands.Dtos;
using ECommerce.Domain.Entities.Catalog;

namespace ECommerce.Application.Features.Brands.Mappings;

public static class BrandMappings
{
    public static BrandDto ToDto(this Brand brand) => new(
        brand.Id,
        brand.Name,
        brand.Description,
        brand.ImageUrl,
        brand.IsActive);
}
