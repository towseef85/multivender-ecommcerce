using Asp.Versioning;
using Asp.Versioning.Builder;
using ECommerce.Infrastructure.Middleware;

namespace ECommerce.Api.Endpoints;

public static class HealthEndpoints
{
    public static IEndpointRouteBuilder MapHealthEndpoints(this IEndpointRouteBuilder app)
    {
        var versionSet = app.NewApiVersionSet().HasApiVersion(new ApiVersion(1)).Build();

        app.MapGet("/api/v{version:apiVersion}/health", () => Results.Ok(new { status = "healthy" }))
            .WithApiVersionSet(versionSet)
            .WithTags("Health")
            .WithName("GetHealth")
            .AllowAnonymous()
            .WithMetadata(new VendorAgnosticAttribute());

        return app;
    }
}
