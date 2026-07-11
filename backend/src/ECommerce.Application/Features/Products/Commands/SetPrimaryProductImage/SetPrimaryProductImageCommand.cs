using Mediator;

namespace ECommerce.Application.Features.Products.Commands.SetPrimaryProductImage;

public sealed record SetPrimaryProductImageCommand(Ulid ProductId, Ulid ImageId) : ICommand;
