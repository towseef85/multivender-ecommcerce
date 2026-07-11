using ECommerce.Application.Features.Auth.Commands.PlatformLogin;
using ECommerce.Application.Features.Auth.Commands.RefreshAccessToken;
using ECommerce.Application.Features.Auth.Commands.VendorLogin;
using ECommerce.Application.Features.Auth.Queries.GetPlatformMe;
using ECommerce.Application.Features.Auth.Queries.GetVendorMe;
using ECommerce.Domain.Enums;
using ECommerce.Infrastructure.Middleware;
using Mediator;

namespace ECommerce.Api.Endpoints;

public sealed record RefreshTokenRequest(string RefreshToken);

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var platform = app.MapGroup("/api/platform/auth").WithTags("Platform Auth");

        platform.MapPost("/login", async (PlatformLoginCommand command, IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(command, ct)))
            .WithName("PlatformLogin")
            .AllowAnonymous()
            .WithMetadata(new VendorAgnosticAttribute());

        platform.MapPost("/refresh-token", async (RefreshTokenRequest request, IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new RefreshAccessTokenCommand(request.RefreshToken, UserType.Platform), ct)))
            .WithName("PlatformRefreshToken")
            .AllowAnonymous()
            .WithMetadata(new VendorAgnosticAttribute());

        platform.MapGet("/me", async (IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new GetPlatformMeQuery(), ct)))
            .WithName("GetPlatformMe")
            .WithMetadata(new VendorAgnosticAttribute());

        var vendor = app.MapGroup("/api/vendor/auth").WithTags("Vendor Auth");

        vendor.MapPost("/login", async (VendorLoginCommand command, IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(command, ct)))
            .WithName("VendorLogin")
            .AllowAnonymous()
            .WithMetadata(new VendorAgnosticAttribute());

        vendor.MapPost("/refresh-token", async (RefreshTokenRequest request, IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new RefreshAccessTokenCommand(request.RefreshToken, UserType.Vendor), ct)))
            .WithName("VendorRefreshToken")
            .AllowAnonymous()
            .WithMetadata(new VendorAgnosticAttribute());

        vendor.MapGet("/me", async (IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new GetVendorMeQuery(), ct)))
            .WithName("GetVendorMe");

        return app;
    }
}
