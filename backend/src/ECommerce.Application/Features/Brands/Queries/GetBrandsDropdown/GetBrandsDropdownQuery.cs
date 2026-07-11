using ECommerce.Application.Common.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Brands.Queries.GetBrandsDropdown;

public sealed record GetBrandsDropdownQuery : IQuery<IReadOnlyList<DropdownItemDto>>;
