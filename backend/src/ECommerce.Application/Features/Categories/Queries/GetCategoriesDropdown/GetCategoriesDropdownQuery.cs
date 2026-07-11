using ECommerce.Application.Common.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Categories.Queries.GetCategoriesDropdown;

public sealed record GetCategoriesDropdownQuery : IQuery<IReadOnlyList<DropdownItemDto>>;
