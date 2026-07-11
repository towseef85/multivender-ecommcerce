using ECommerce.Application.Features.Orders.Dtos;
using ECommerce.Domain.Entities.Sales;

namespace ECommerce.Application.Features.Orders.Mappings;

public static class OrderMappings
{
    public static OrderDto ToDto(this Order order) => new(
        order.Id,
        order.OrderNumber,
        order.CustomerName,
        order.CustomerEmail,
        order.OrderStatus,
        order.PaymentStatus,
        order.CurrencyCode,
        order.GrandTotal,
        order.PlacedAt);

    public static OrderItemDto ToDto(this OrderItem item) => new(
        item.Id,
        item.ProductId,
        item.ProductName,
        item.SKU,
        item.UnitPrice,
        item.Quantity,
        item.LineTotal);

    public static OrderStatusHistoryDto ToDto(this OrderStatusHistory history) => new(
        history.FromStatus,
        history.ToStatus,
        history.Note,
        history.ChangedAt);

    public static OrderDetailDto ToDetailDto(this Order order) => new(
        order.Id,
        order.OrderNumber,
        order.CustomerName,
        order.CustomerEmail,
        order.CustomerPhoneNumber,
        order.OrderStatus,
        order.PaymentStatus,
        order.CurrencyCode,
        order.SubtotalAmount,
        order.DiscountAmount,
        order.TaxAmount,
        order.ShippingAmount,
        order.GrandTotal,
        order.CustomerNote,
        order.AdminNote,
        order.PlacedAt,
        order.Items.Select(i => i.ToDto()).ToList(),
        order.StatusHistory.OrderByDescending(h => h.ChangedAt).Select(h => h.ToDto()).ToList());
}
