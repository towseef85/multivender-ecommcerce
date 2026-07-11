using Asp.Versioning;
using Asp.Versioning.Builder;
using ECommerce.Api.Middleware;
using ECommerce.Application.Features.Brands.Commands.CreateBrand;
using ECommerce.Application.Features.Brands.Commands.DeleteBrand;
using ECommerce.Application.Features.Brands.Commands.DeleteBrandImage;
using ECommerce.Application.Features.Brands.Commands.UpdateBrand;
using ECommerce.Application.Features.Brands.Commands.UploadBrandImage;
using ECommerce.Application.Features.Brands.Queries.GetBrandById;
using ECommerce.Application.Features.Brands.Queries.GetBrandsDropdown;
using ECommerce.Application.Features.Brands.Queries.GetPagedBrands;
using Mediator;

namespace ECommerce.Api.Endpoints;

public static class BrandEndpoints
{
    public static IEndpointRouteBuilder MapBrandEndpoints(this IEndpointRouteBuilder app)
    {
        var versionSet = app.NewApiVersionSet().HasApiVersion(new ApiVersion(1)).Build();

        var group = app.MapGroup("/api/v{version:apiVersion}/brands")
            .WithTags("Brands")
            .WithApiVersionSet(versionSet)
            .RequireAuthorization(AuthPolicies.VendorUser);

        group.MapGet("/", async (
                [AsParameters] GetPagedBrandsQuery query,
                IMediator mediator,
                CancellationToken ct) => Results.Ok(await mediator.Send(query, ct)))
            .WithName("GetPagedBrands");

        group.MapGet("/dropdown", async (IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new GetBrandsDropdownQuery(), ct)))
            .WithName("GetBrandsDropdown");

        group.MapGet("/{id}", async (Ulid id, IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new GetBrandByIdQuery(id), ct)))
            .WithName("GetBrandById");

        group.MapPost("/", async (CreateBrandCommand command, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(command, ct);
                return Results.CreatedAtRoute("GetBrandById", new { id = result.Id }, result);
            })
            .WithName("CreateBrand");

        group.MapPut("/{id}", async (Ulid id, UpdateBrandCommand command, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(command with { Id = id }, ct);
                return Results.Ok(result);
            })
            .WithName("UpdateBrand");

        group.MapDelete("/{id}", async (Ulid id, IMediator mediator, CancellationToken ct) =>
            {
                await mediator.Send(new DeleteBrandCommand(id), ct);
                return Results.NoContent();
            })
            .WithName("DeleteBrand");

        group.MapPost("/{id}/image", async (Ulid id, IFormFile file, IMediator mediator, CancellationToken ct) =>
            {
                await using var stream = file.OpenReadStream();
                var imageUrl = await mediator.Send(
                    new UploadBrandImageCommand(id, stream, file.FileName, file.ContentType), ct);
                return Results.Ok(new { imageUrl });
            })
            .WithName("UploadBrandImage")
            .DisableAntiforgery();

        group.MapDelete("/{id}/image", async (Ulid id, IMediator mediator, CancellationToken ct) =>
            {
                await mediator.Send(new DeleteBrandImageCommand(id), ct);
                return Results.NoContent();
            })
            .WithName("DeleteBrandImage");

        return app;
    }
}
