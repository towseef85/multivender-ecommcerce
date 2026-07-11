using Mediator;

namespace ECommerce.Application.Features.Products.Commands.DeleteProductImage;

public sealed record DeleteProductImageCommand(Ulid ProductId, Ulid ImageId) : ICommand;
