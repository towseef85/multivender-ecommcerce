using Asp.Versioning;
using Asp.Versioning.Builder;
using ECommerce.Api.Middleware;
using ECommerce.Application.Features.Orders.Commands.UpdateOrderStatus;
using ECommerce.Application.Features.Orders.Queries.GetOrderById;
using ECommerce.Application.Features.Orders.Queries.GetPagedOrders;
using ECommerce.Domain.Enums;
using Mediator;

namespace ECommerce.Api.Endpoints;

public sealed record UpdateOrderStatusRequest(OrderStatus NewStatus, string? Note);

public static class OrderEndpoints
{
    public static IEndpointRouteBuilder MapOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var versionSet = app.NewApiVersionSet().HasApiVersion(new ApiVersion(1)).Build();

        var group = app.MapGroup("/api/v{version:apiVersion}/orders")
            .WithTags("Orders")
            .WithApiVersionSet(versionSet)
            .RequireAuthorization(AuthPolicies.VendorUser);

        group.MapGet("/", async (
                [AsParameters] GetPagedOrdersQuery query,
                IMediator mediator,
                CancellationToken ct) => Results.Ok(await mediator.Send(query, ct)))
            .WithName("GetPagedOrders");

        group.MapGet("/{id}", async (Ulid id, IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new GetOrderByIdQuery(id), ct)))
            .WithName("GetOrderById");

        group.MapPut("/{id}/status", async (
                Ulid id, UpdateOrderStatusRequest request, IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new UpdateOrderStatusCommand(id, request.NewStatus, request.Note), ct)))
            .WithName("UpdateOrderStatus");

        return app;
    }
}
