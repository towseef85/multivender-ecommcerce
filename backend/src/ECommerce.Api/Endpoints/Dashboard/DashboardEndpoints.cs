using Asp.Versioning;
using Asp.Versioning.Builder;
using ECommerce.Api.Middleware;
using ECommerce.Application.Features.Dashboard.Queries.GetDashboardStats;
using ECommerce.Infrastructure.Middleware;
using Mediator;

namespace ECommerce.Api.Endpoints;

/// <summary>
/// The same query handler serves both audiences — it branches on whether a vendor was resolved —
/// but <see cref="ECommerce.Api.Middleware.ApiAccessControlMiddleware"/> enforces the
/// platform/vendor path boundary, so each audience needs its own route under its own prefix rather
/// than one shared path.
/// </summary>
public static class DashboardEndpoints
{
    public static IEndpointRouteBuilder MapDashboardEndpoints(this IEndpointRouteBuilder app)
    {
        var versionSet = app.NewApiVersionSet().HasApiVersion(new ApiVersion(1)).Build();

        app.MapGet("/api/v{version:apiVersion}/dashboard/stats", async (IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new GetDashboardStatsQuery(), ct)))
            .WithApiVersionSet(versionSet)
            .WithTags("Dashboard")
            .WithName("GetVendorDashboardStats")
            .RequireAuthorization(AuthPolicies.VendorUser);

        app.MapGet("/api/platform/dashboard/stats", async (IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new GetDashboardStatsQuery(), ct)))
            .WithTags("Platform Dashboard")
            .WithName("GetPlatformDashboardStats")
            .RequireAuthorization(AuthPolicies.PlatformUser)
            .WithMetadata(new VendorAgnosticAttribute());

        return app;
    }
}
