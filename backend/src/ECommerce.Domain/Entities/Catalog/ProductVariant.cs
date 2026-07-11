using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Catalog;

public class ProductVariant : BaseEntity
{
    public Ulid ProductId { get; set; }

    public Product Product { get; set; } = default!;

    public string SKU { get; set; } = default!;

    public string? Barcode { get; set; }

    public string? Name { get; set; }

    public decimal? Cost { get; set; }

    public decimal Price { get; set; }

    public decimal? CompareAtPrice { get; set; }

    public string? ImageUrl { get; set; }

    public int StockQuantity { get; set; }

    public int? LowStockThreshold { get; set; }

    public bool IsDefault { get; set; }

    public bool IsActive { get; set; } = true;
}
