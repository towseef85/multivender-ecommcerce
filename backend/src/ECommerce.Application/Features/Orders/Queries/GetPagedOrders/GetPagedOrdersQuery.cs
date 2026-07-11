using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Orders.Dtos;
using ECommerce.Domain.Enums;
using Mediator;

namespace ECommerce.Application.Features.Orders.Queries.GetPagedOrders;

public sealed record GetPagedOrdersQuery : PagedQueryBase, IQuery<PagedResult<OrderDto>>
{
    public OrderStatus? OrderStatus { get; init; }

    public PaymentStatus? PaymentStatus { get; init; }
}
