using ECommerce.Application.Features.Orders.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Orders.Queries.GetOrderById;

public sealed record GetOrderByIdQuery(Ulid Id) : IQuery<OrderDetailDto>;
