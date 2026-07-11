using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Entities.Sales;

public class OrderStatusHistory : BaseEntity
{
    public Ulid OrderId { get; set; }

    public Order Order { get; set; } = default!;

    public OrderStatus FromStatus { get; set; }

    public OrderStatus ToStatus { get; set; }

    public string? Note { get; set; }

    public DateTimeOffset ChangedAt { get; set; }
}
