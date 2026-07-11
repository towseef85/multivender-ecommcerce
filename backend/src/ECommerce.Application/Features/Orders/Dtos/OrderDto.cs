using ECommerce.Domain.Enums;

namespace ECommerce.Application.Features.Orders.Dtos;

public sealed record OrderDto(
    Ulid Id,
    string OrderNumber,
    string CustomerName,
    string CustomerEmail,
    OrderStatus OrderStatus,
    PaymentStatus PaymentStatus,
    string CurrencyCode,
    decimal GrandTotal,
    DateTimeOffset PlacedAt);

public sealed record OrderItemDto(
    Ulid Id,
    Ulid ProductId,
    string ProductName,
    string? SKU,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal);

public sealed record OrderStatusHistoryDto(OrderStatus FromStatus, OrderStatus ToStatus, string? Note, DateTimeOffset ChangedAt);

public sealed record OrderDetailDto(
    Ulid Id,
    string OrderNumber,
    string CustomerName,
    string CustomerEmail,
    string? CustomerPhoneNumber,
    OrderStatus OrderStatus,
    PaymentStatus PaymentStatus,
    string CurrencyCode,
    decimal SubtotalAmount,
    decimal DiscountAmount,
    decimal TaxAmount,
    decimal ShippingAmount,
    decimal GrandTotal,
    string? CustomerNote,
    string? AdminNote,
    DateTimeOffset PlacedAt,
    IReadOnlyList<OrderItemDto> Items,
    IReadOnlyList<OrderStatusHistoryDto> StatusHistory);
