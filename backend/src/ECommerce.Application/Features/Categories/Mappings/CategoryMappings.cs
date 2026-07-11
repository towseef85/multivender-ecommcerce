using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Categories.Dtos;
using ECommerce.Domain.Entities.Catalog;

namespace ECommerce.Application.Features.Categories.Mappings;

public static class CategoryMappings
{
    public static CategoryDto ToDto(this Category category) => new(
        category.Id,
        category.Name,
        category.Description,
        category.ParentCategoryId,
        category.ParentCategory?.Name,
        category.ImageUrl,
        category.IsActive,
        category.SortOrder);

    public static CategoryDto ToDto(this Category category, IImageUrlResolver imageUrlResolver) =>
        category.ToDto() with { ImageUrl = imageUrlResolver.Resolve(category.ImageUrl) };
}
