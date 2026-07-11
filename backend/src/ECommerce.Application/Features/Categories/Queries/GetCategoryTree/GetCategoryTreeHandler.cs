using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Categories.Dtos;
using ECommerce.Domain.Entities.Catalog;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Categories.Queries.GetCategoryTree;

public sealed class GetCategoryTreeHandler : IQueryHandler<GetCategoryTreeQuery, IReadOnlyList<CategoryTreeItemDto>>
{
    private readonly IAppDbContext _context;

    public GetCategoryTreeHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<IReadOnlyList<CategoryTreeItemDto>> Handle(GetCategoryTreeQuery query, CancellationToken cancellationToken)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .Where(c => c.IsActive)
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);

        var byParent = categories.ToLookup(c => c.ParentCategoryId);

        return Build(null, byParent);
    }

    private static IReadOnlyList<CategoryTreeItemDto> Build(Ulid? parentId, ILookup<Ulid?, Category> byParent) =>
        byParent[parentId]
            .Select(c => new CategoryTreeItemDto(c.Id, c.Name, c.ParentCategoryId, Build(c.Id, byParent)))
            .ToList();
}
