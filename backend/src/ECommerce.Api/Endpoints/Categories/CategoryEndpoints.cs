using Asp.Versioning;
using Asp.Versioning.Builder;
using ECommerce.Api.Middleware;
using ECommerce.Application.Features.Categories.Commands.CreateCategory;
using ECommerce.Application.Features.Categories.Commands.DeleteCategory;
using ECommerce.Application.Features.Categories.Commands.DeleteCategoryImage;
using ECommerce.Application.Features.Categories.Commands.UpdateCategory;
using ECommerce.Application.Features.Categories.Commands.UploadCategoryImage;
using ECommerce.Application.Features.Categories.Queries.GetCategoriesDropdown;
using ECommerce.Application.Features.Categories.Queries.GetCategoryById;
using ECommerce.Application.Features.Categories.Queries.GetCategoryTree;
using ECommerce.Application.Features.Categories.Queries.GetPagedCategories;
using Mediator;

namespace ECommerce.Api.Endpoints;

public static class CategoryEndpoints
{
    public static IEndpointRouteBuilder MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var versionSet = app.NewApiVersionSet().HasApiVersion(new ApiVersion(1)).Build();

        var group = app.MapGroup("/api/v{version:apiVersion}/categories")
            .WithTags("Categories")
            .WithApiVersionSet(versionSet)
            .RequireAuthorization(AuthPolicies.VendorUser);

        group.MapGet("/", async (
                [AsParameters] GetPagedCategoriesQuery query,
                IMediator mediator,
                CancellationToken ct) => Results.Ok(await mediator.Send(query, ct)))
            .WithName("GetPagedCategories");

        group.MapGet("/dropdown", async (IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new GetCategoriesDropdownQuery(), ct)))
            .WithName("GetCategoriesDropdown");

        group.MapGet("/tree", async (IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new GetCategoryTreeQuery(), ct)))
            .WithName("GetCategoryTree");

        group.MapGet("/{id}", async (Ulid id, IMediator mediator, CancellationToken ct) =>
                Results.Ok(await mediator.Send(new GetCategoryByIdQuery(id), ct)))
            .WithName("GetCategoryById");

        group.MapPost("/", async (CreateCategoryCommand command, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(command, ct);
                return Results.CreatedAtRoute("GetCategoryById", new { id = result.Id }, result);
            })
            .WithName("CreateCategory");

        group.MapPut("/{id}", async (Ulid id, UpdateCategoryCommand command, IMediator mediator, CancellationToken ct) =>
            {
                var result = await mediator.Send(command with { Id = id }, ct);
                return Results.Ok(result);
            })
            .WithName("UpdateCategory");

        group.MapDelete("/{id}", async (Ulid id, IMediator mediator, CancellationToken ct) =>
            {
                await mediator.Send(new DeleteCategoryCommand(id), ct);
                return Results.NoContent();
            })
            .WithName("DeleteCategory");

        group.MapPost("/{id}/image", async (Ulid id, IFormFile file, IMediator mediator, CancellationToken ct) =>
            {
                await using var stream = file.OpenReadStream();
                var imageUrl = await mediator.Send(
                    new UploadCategoryImageCommand(id, stream, file.FileName, file.ContentType), ct);
                return Results.Ok(new { imageUrl });
            })
            .WithName("UploadCategoryImage")
            .DisableAntiforgery();

        group.MapDelete("/{id}/image", async (Ulid id, IMediator mediator, CancellationToken ct) =>
            {
                await mediator.Send(new DeleteCategoryImageCommand(id), ct);
                return Results.NoContent();
            })
            .WithName("DeleteCategoryImage");

        return app;
    }
}
