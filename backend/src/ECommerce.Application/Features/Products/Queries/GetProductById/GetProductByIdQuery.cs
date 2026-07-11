using ECommerce.Application.Features.Products.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Products.Queries.GetProductById;

public sealed record GetProductByIdQuery(Ulid Id) : IQuery<ProductDetailDto>;
