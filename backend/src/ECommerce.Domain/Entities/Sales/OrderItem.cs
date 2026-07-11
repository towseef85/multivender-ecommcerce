using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Sales;

public class OrderItem : BaseEntity
{
    public Ulid OrderId { get; set; }

    public Order Order { get; set; } = default!;

    public Ulid ProductId { get; set; }

    public Ulid? ProductVariantId { get; set; }

    // Snapshot fields — preserved even if the product changes/is deleted later.
    public string ProductName { get; set; } = default!;

    public string? SKU { get; set; }

    public decimal UnitPrice { get; set; }

    public int Quantity { get; set; }

    public decimal LineTotal { get; set; }
}
