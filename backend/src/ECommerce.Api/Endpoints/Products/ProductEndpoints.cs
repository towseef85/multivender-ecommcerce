using Asp.Versioning;
using Asp.Versioning.Builder;
using ECommerce.Api.Middleware;
using ECommerce.Application.Features.Products.Commands.CreateProduct;
using ECommerce.Application.Features.Products.Commands.DeleteProduct;
using ECommerce.Application.Features.Products.Commands.DeleteProductImage;
using ECommerce.Application.Features.Products.Commands.SetPrimaryProductImage;
using ECommerce.Application.Features.Products.Commands.UpdateProduct;
using ECommerce.Application.Features.Products.Commands.UploadProductImage;
using ECommerce.Application.Features.Products.Queries.GetPagedProducts;
using ECommerce.Application.Features.Products.Queries.GetProductById;
using Mediator;

namespace ECommerce.Api.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var versionSet = app.NewApiVersionSet().HasApiVersion(new ApiVersion(1)).Build();

        var group = app.MapGroup("/api/v{version:apiVersion}/products")
            .WithTags("Products")
            .WithApiVersionSet(versionSet)
            .RequireAuthorization(AuthPolicies.VendorUser);

        group.MapGet("/", async (
                [AsParameters] GetPagedProductsQuery query,
                IMediator mediator,
                CancellationToken ct) => Results.Ok(await mediator.Send(query, ct)))
            .WithName("GetPagedProducts");

        group.MapGet("/{id}", async (Ulid id, IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new GetProductByIdQuery(id), ct)))
            .WithName("GetProductById");

        group.MapPost("/", async (CreateProductCommand command, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(command, ct);
                return Results.CreatedAtRoute("GetProductById", new { id = result.Id }, result);
            })
            .WithName("CreateProduct");

        group.MapPut("/{id}", async (Ulid id, UpdateProductCommand command, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(command with { Id = id }, ct);
                return Results.Ok(result);
            })
            .WithName("UpdateProduct");

        group.MapDelete("/{id}", async (Ulid id, IMediator mediator, CancellationToken ct) =>
            {
                await mediator.Send(new DeleteProductCommand(id), ct);
                return Results.NoContent();
            })
            .WithName("DeleteProduct");

        group.MapPost("/{id}/images", async (Ulid id, IFormFile file, IMediator mediator, CancellationToken ct) =>
            {
                await using var stream = file.OpenReadStream();
                var image = await mediator.Send(
                    new UploadProductImageCommand(id, stream, file.FileName, file.ContentType), ct);
                return Results.Ok(image);
            })
            .WithName("UploadProductImage")
            .DisableAntiforgery();

        group.MapDelete("/{id}/images/{imageId}", async (Ulid id, Ulid imageId, IMediator mediator, CancellationToken ct) =>
            {
                await mediator.Send(new DeleteProductImageCommand(id, imageId), ct);
                return Results.NoContent();
            })
            .WithName("DeleteProductImage");

        group.MapPut("/{id}/images/{imageId}/primary", async (Ulid id, Ulid imageId, IMediator mediator, CancellationToken ct) =>
            {
                await mediator.Send(new SetPrimaryProductImageCommand(id, imageId), ct);
                return Results.NoContent();
            })
            .WithName("SetPrimaryProductImage");

        return app;
    }
}
