using ECommerce.Domain.Enums;

namespace ECommerce.Application.Features.Products.Dtos;

public sealed record ProductDto(
    Ulid Id,
    string Name,
    string? ShortDescription,
    Ulid CategoryId,
    string? CategoryName,
    Ulid? BrandId,
    string? BrandName,
    decimal BasePrice,
    decimal? CompareAtPrice,
    string? ImageUrl,
    bool IsActive,
    bool IsFeatured,
    bool HasVariants,
    string? SKU,
    ProductStatus Status);

public sealed record ProductImageDto(Ulid Id, string ImageUrl, string? AltText, int SortOrder, bool IsPrimary);

public sealed record ProductVariantSummaryDto(
    Ulid Id,
    string SKU,
    string? Name,
    decimal Price,
    int StockQuantity,
    bool IsDefault,
    bool IsActive,
    string? ImageUrl);

public sealed record ProductDetailDto(
    Ulid Id,
    string Name,
    string? Description,
    string? ShortDescription,
    Ulid CategoryId,
    string? CategoryName,
    Ulid? BrandId,
    string? BrandName,
    decimal? BaseCost,
    decimal BasePrice,
    decimal? CompareAtPrice,
    string? ImageUrl,
    bool IsActive,
    bool IsFeatured,
    bool HasVariants,
    string? SKU,
    string? Barcode,
    ProductStatus Status,
    IReadOnlyList<ProductImageDto> Images,
    IReadOnlyList<ProductVariantSummaryDto> Variants);
