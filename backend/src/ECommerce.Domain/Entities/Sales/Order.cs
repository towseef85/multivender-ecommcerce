using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Entities.Sales;

public class Order : BaseEntity
{
    public string OrderNumber { get; set; } = default!;

    // Snapshot fields — preserved even if the underlying customer record changes later.
    public string CustomerName { get; set; } = default!;

    public string CustomerEmail { get; set; } = default!;

    public string? CustomerPhoneNumber { get; set; }

    public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;

    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Pending;

    public string CurrencyCode { get; set; } = "USD";

    public decimal SubtotalAmount { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal TaxAmount { get; set; }

    public decimal ShippingAmount { get; set; }

    public decimal GrandTotal { get; set; }

    public string? CustomerNote { get; set; }

    public string? AdminNote { get; set; }

    public DateTimeOffset PlacedAt { get; set; }

    public DateTimeOffset? CancelledAt { get; set; }

    public string? CancellationReason { get; set; }

    public ICollection<OrderItem> Items { get; set; } = [];

    public ICollection<OrderAddress> Addresses { get; set; } = [];

    public ICollection<OrderStatusHistory> StatusHistory { get; set; } = [];
}
