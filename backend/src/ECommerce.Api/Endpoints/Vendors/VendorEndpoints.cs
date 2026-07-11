using Asp.Versioning;
using Asp.Versioning.Builder;
using ECommerce.Api.Middleware;
using ECommerce.Application.Features.Vendors.Commands.ApproveVendor;
using ECommerce.Application.Features.Vendors.Commands.CreateVendor;
using ECommerce.Application.Features.Vendors.Commands.RejectVendor;
using ECommerce.Application.Features.Vendors.Queries.GetPagedVendors;
using ECommerce.Application.Features.Vendors.Queries.GetVendorById;
using ECommerce.Infrastructure.Middleware;
using Mediator;

namespace ECommerce.Api.Endpoints;

public sealed record RejectVendorRequest(string Reason);

/// <summary>
/// Vendor administration is a platform-only surface — creation, approval, and rejection of a
/// vendor happen before that vendor can log any of its own staff in, so these routes are
/// vendor-agnostic (no vendor_id claim exists yet) and gated by the PlatformUser policy instead.
/// </summary>
public static class VendorEndpoints
{
    public static IEndpointRouteBuilder MapVendorEndpoints(this IEndpointRouteBuilder app)
    {
        var versionSet = app.NewApiVersionSet().HasApiVersion(new ApiVersion(1)).Build();

        var group = app.MapGroup("/api/platform/vendors")
            .WithTags("Platform Vendors")
            .WithApiVersionSet(versionSet)
            .RequireAuthorization(AuthPolicies.PlatformUser)
            .WithMetadata(new VendorAgnosticAttribute());

        group.MapGet("/", async ([AsParameters] GetPagedVendorsQuery query, IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(query, ct)))
            .WithName("GetPagedVendors");

        group.MapGet("/{id}", async (Ulid id, IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new GetVendorByIdQuery(id), ct)))
            .WithName("GetVendorById");

        group.MapPost("/", async (CreateVendorCommand command, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(command, ct);
                return Results.CreatedAtRoute("GetVendorById", new { id = result.Id }, result);
            })
            .WithName("CreateVendor");

        group.MapPost("/{id}/approve", async (Ulid id, IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new ApproveVendorCommand(id), ct)))
            .WithName("ApproveVendor");

        group.MapPost("/{id}/reject", async (Ulid id, RejectVendorRequest request, IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new RejectVendorCommand(id, request.Reason), ct)))
            .WithName("RejectVendor");

        return app;
    }
}
