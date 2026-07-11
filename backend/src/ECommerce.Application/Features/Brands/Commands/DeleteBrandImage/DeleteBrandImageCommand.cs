using Mediator;

namespace ECommerce.Application.Features.Brands.Commands.DeleteBrandImage;

public sealed record DeleteBrandImageCommand(Ulid Id) : ICommand;
