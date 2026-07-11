using Mediator;

namespace ECommerce.Application.Features.Categories.Commands.DeleteCategoryImage;

public sealed record DeleteCategoryImageCommand(Ulid Id) : ICommand;
