using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Categories.Dtos;
using ECommerce.Application.Features.Categories.Mappings;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Categories.Commands.UpdateCategory;

public sealed class UpdateCategoryHandler : ICommandHandler<UpdateCategoryCommand, CategoryDto>
{
    private readonly IAppDbContext _context;

    public UpdateCategoryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<CategoryDto> Handle(UpdateCategoryCommand command, CancellationToken cancellationToken)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Category), command.Id);

        if (command.ParentCategoryId.HasValue && command.ParentCategoryId != category.ParentCategoryId)
        {
            var parentExists = await _context.Categories
                .AnyAsync(c => c.Id == command.ParentCategoryId.Value, cancellationToken);
            if (!parentExists)
            {
                throw new NotFoundException(nameof(Category), command.ParentCategoryId.Value);
            }

            await EnsureNoCircularReferenceAsync(command.Id, command.ParentCategoryId.Value, cancellationToken);
        }

        category.Name = command.Name;
        category.Description = command.Description;
        category.ParentCategoryId = command.ParentCategoryId;
        category.IsActive = command.IsActive;
        category.SortOrder = command.SortOrder;

        await _context.SaveChangesAsync(cancellationToken);

        var parentName = category.ParentCategoryId.HasValue
            ? await _context.Categories.AsNoTracking()
                .Where(c => c.Id == category.ParentCategoryId.Value).Select(c => c.Name).FirstOrDefaultAsync(cancellationToken)
            : null;

        return category.ToDto() with { ParentCategoryName = parentName };
    }

    /// <summary>
    /// Walks the ancestor chain of the proposed parent — if it ever reaches the category being
    /// updated, re-parenting it there would create a cycle in the tree.
    /// </summary>
    private async Task EnsureNoCircularReferenceAsync(Ulid categoryId, Ulid proposedParentId, CancellationToken cancellationToken)
    {
        var currentId = (Ulid?)proposedParentId;

        while (currentId.HasValue)
        {
            if (currentId.Value == categoryId)
            {
                throw new ConflictException("Cannot set parent category — this would create a circular reference.");
            }

            currentId = await _context.Categories.AsNoTracking()
                .Where(c => c.Id == currentId.Value)
                .Select(c => c.ParentCategoryId)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
