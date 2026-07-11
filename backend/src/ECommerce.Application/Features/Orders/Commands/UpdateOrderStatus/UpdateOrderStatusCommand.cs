using ECommerce.Application.Features.Orders.Dtos;
using ECommerce.Domain.Enums;
using Mediator;

namespace ECommerce.Application.Features.Orders.Commands.UpdateOrderStatus;

public sealed record UpdateOrderStatusCommand(Ulid Id, OrderStatus NewStatus, string? Note) : ICommand<OrderDto>;
