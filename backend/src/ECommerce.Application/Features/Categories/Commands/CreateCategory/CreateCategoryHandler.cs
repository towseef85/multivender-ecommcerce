using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Categories.Dtos;
using ECommerce.Application.Features.Categories.Mappings;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Categories.Commands.CreateCategory;

public sealed class CreateCategoryHandler : ICommandHandler<CreateCategoryCommand, CategoryDto>
{
    private readonly IAppDbContext _context;

    public CreateCategoryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<CategoryDto> Handle(CreateCategoryCommand command, CancellationToken cancellationToken)
    {
        Category? parentCategory = null;
        if (command.ParentCategoryId.HasValue)
        {
            parentCategory = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == command.ParentCategoryId.Value, cancellationToken)
                ?? throw new NotFoundException(nameof(Category), command.ParentCategoryId.Value);
        }

        var category = new Category
        {
            Name = command.Name,
            Description = command.Description,
            ParentCategoryId = command.ParentCategoryId,
            IsActive = command.IsActive,
            SortOrder = command.SortOrder,
        };

        _context.Categories.Add(category);
        await _context.SaveChangesAsync(cancellationToken);

        category.ParentCategory = parentCategory;

        return category.ToDto();
    }
}
