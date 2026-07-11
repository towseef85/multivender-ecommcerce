using Mediator;

namespace ECommerce.Application.Features.Brands.Commands.DeleteBrand;

public sealed record DeleteBrandCommand(Ulid Id) : ICommand;
