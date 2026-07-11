using ECommerce.Application.Features.Products.Dtos;
using ECommerce.Domain.Enums;
using Mediator;

namespace ECommerce.Application.Features.Products.Commands.UpdateProduct;

public sealed record UpdateProductCommand(
    Ulid Id,
    string Name,
    string? Description,
    string? ShortDescription,
    Ulid CategoryId,
    Ulid? BrandId,
    decimal? BaseCost,
    decimal BasePrice,
    decimal? CompareAtPrice,
    bool IsActive,
    bool IsFeatured,
    bool HasVariants,
    string? SKU,
    string? Barcode,
    ProductStatus Status) : ICommand<ProductDto>;
