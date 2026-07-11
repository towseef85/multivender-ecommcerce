using Mediator;

namespace ECommerce.Application.Features.Products.Commands.DeleteProduct;

public sealed record DeleteProductCommand(Ulid Id) : ICommand;
