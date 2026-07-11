using ECommerce.Application.Features.Categories.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Categories.Queries.GetCategoryById;

public sealed record GetCategoryByIdQuery(Ulid Id) : IQuery<CategoryDto>;
