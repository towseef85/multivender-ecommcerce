using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Categories.Commands.DeleteCategory;

public sealed class DeleteCategoryHandler : ICommandHandler<DeleteCategoryCommand>
{
    private readonly IAppDbContext _context;

    public DeleteCategoryHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<Unit> Handle(DeleteCategoryCommand command, CancellationToken cancellationToken)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Category), command.Id);

        var hasChildren = await _context.Categories.AnyAsync(c => c.ParentCategoryId == command.Id, cancellationToken);
        if (hasChildren)
        {
            throw new ConflictException("Cannot delete a category that has child categories.");
        }

        var hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == command.Id, cancellationToken);
        if (hasProducts)
        {
            throw new ConflictException("Cannot delete a category that has products assigned to it.");
        }

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
