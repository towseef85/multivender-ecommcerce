using ECommerce.Application.Common.Dtos;
using ECommerce.Application.Common.Interfaces;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Categories.Queries.GetCategoriesDropdown;

public sealed class GetCategoriesDropdownHandler : IQueryHandler<GetCategoriesDropdownQuery, IReadOnlyList<DropdownItemDto>>
{
    private readonly IAppDbContext _context;

    public GetCategoriesDropdownHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<IReadOnlyList<DropdownItemDto>> Handle(GetCategoriesDropdownQuery query, CancellationToken cancellationToken)
    {
        return await _context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .Select(c => new DropdownItemDto(c.Id, c.Name))
            .ToListAsync(cancellationToken);
    }
}
