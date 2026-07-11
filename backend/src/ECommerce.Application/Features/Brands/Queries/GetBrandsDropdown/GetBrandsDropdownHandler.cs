using ECommerce.Application.Common.Dtos;
using ECommerce.Application.Common.Interfaces;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Brands.Queries.GetBrandsDropdown;

public sealed class GetBrandsDropdownHandler : IQueryHandler<GetBrandsDropdownQuery, IReadOnlyList<DropdownItemDto>>
{
    private readonly IAppDbContext _context;

    public GetBrandsDropdownHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<IReadOnlyList<DropdownItemDto>> Handle(GetBrandsDropdownQuery query, CancellationToken cancellationToken)
    {
        return await _context.Brands
            .AsNoTracking()
            .Where(b => b.IsActive)
            .OrderBy(b => b.Name)
            .Select(b => new DropdownItemDto(b.Id, b.Name))
            .ToListAsync(cancellationToken);
    }
}
