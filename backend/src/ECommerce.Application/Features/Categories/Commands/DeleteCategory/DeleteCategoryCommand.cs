using Mediator;

namespace ECommerce.Application.Features.Categories.Commands.DeleteCategory;

public sealed record DeleteCategoryCommand(Ulid Id) : ICommand;
