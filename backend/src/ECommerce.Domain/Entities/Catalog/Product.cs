using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Entities.Catalog;

public class Product : BaseEntity
{
    public string Name { get; set; } = default!;

    public string? Description { get; set; }

    public string? ShortDescription { get; set; }

    public Ulid CategoryId { get; set; }

    public Category Category { get; set; } = default!;

    public Ulid? BrandId { get; set; }

    public Brand? Brand { get; set; }

    public decimal? BaseCost { get; set; }

    public decimal BasePrice { get; set; }

    public decimal? CompareAtPrice { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsFeatured { get; set; }

    public bool HasVariants { get; set; }

    public string? SKU { get; set; }

    public string? Barcode { get; set; }

    public ProductStatus Status { get; set; } = ProductStatus.Active;

    public ICollection<ProductImage> Images { get; set; } = [];

    public ICollection<ProductVariant> Variants { get; set; } = [];
}
