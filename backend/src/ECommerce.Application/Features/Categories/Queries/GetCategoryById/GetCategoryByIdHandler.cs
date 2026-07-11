using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Categories.Dtos;
using ECommerce.Application.Features.Categories.Mappings;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Categories.Queries.GetCategoryById;

public sealed class GetCategoryByIdHandler : IQueryHandler<GetCategoryByIdQuery, CategoryDto>
{
    private readonly IAppDbContext _context;

    public GetCategoryByIdHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<CategoryDto> Handle(GetCategoryByIdQuery query, CancellationToken cancellationToken)
    {
        var category = await _context.Categories
            .AsNoTracking()
            .Include(c => c.ParentCategory)
            .FirstOrDefaultAsync(c => c.Id == query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Category), query.Id);

        return category.ToDto();
    }
}
