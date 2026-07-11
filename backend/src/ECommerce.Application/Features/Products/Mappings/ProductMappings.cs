using ECommerce.Application.Features.Products.Dtos;
using ECommerce.Domain.Entities.Catalog;

namespace ECommerce.Application.Features.Products.Mappings;

public static class ProductMappings
{
    public static ProductDto ToDto(this Product product) => new(
        product.Id,
        product.Name,
        product.ShortDescription,
        product.CategoryId,
        product.Category?.Name,
        product.BrandId,
        product.Brand?.Name,
        product.BasePrice,
        product.CompareAtPrice,
        product.PrimaryImageUrl(),
        product.IsActive,
        product.IsFeatured,
        product.HasVariants,
        product.SKU,
        product.Status);

    /// <summary>
    /// The image shown for this product on cards/lists — whichever ProductImage is flagged
    /// IsPrimary, falling back to the lowest-SortOrder one. Returns null if the product has no
    /// images yet, which is expected — images are optional.
    /// </summary>
    private static string? PrimaryImageUrl(this Product product) =>
        (product.Images.FirstOrDefault(i => i.IsPrimary) ?? product.Images.OrderBy(i => i.SortOrder).FirstOrDefault())?.ImageUrl;

    public static ProductImageDto ToDto(this ProductImage image) => new(
        image.Id,
        image.ImageUrl,
        image.AltText,
        image.SortOrder,
        image.IsPrimary);

    public static ProductVariantSummaryDto ToSummaryDto(this ProductVariant variant) => new(
        variant.Id,
        variant.SKU,
        variant.Name,
        variant.Price,
        variant.StockQuantity,
        variant.IsDefault,
        variant.IsActive,
        variant.ImageUrl);

    public static ProductDetailDto ToDetailDto(this Product product) => new(
        product.Id,
        product.Name,
        product.Description,
        product.ShortDescription,
        product.CategoryId,
        product.Category?.Name,
        product.BrandId,
        product.Brand?.Name,
        product.BaseCost,
        product.BasePrice,
        product.CompareAtPrice,
        product.PrimaryImageUrl(),
        product.IsActive,
        product.IsFeatured,
        product.HasVariants,
        product.SKU,
        product.Barcode,
        product.Status,
        product.Images.OrderBy(i => i.SortOrder).Select(i => i.ToDto()).ToList(),
        product.Variants.Select(v => v.ToSummaryDto()).ToList());
}
