using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Products.Commands.DeleteProduct;

public sealed class DeleteProductHandler : ICommandHandler<DeleteProductCommand>
{
    private readonly IAppDbContext _context;

    public DeleteProductHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<Unit> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.Id == command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), command.Id);

        // Soft delete never cascades at the DB level, so related rows must be removed explicitly —
        // otherwise they'd stay "visible" while pointing at a now-deleted parent.
        var images = await _context.ProductImages.Where(i => i.ProductId == command.Id).ToListAsync(cancellationToken);
        var variants = await _context.ProductVariants.Where(v => v.ProductId == command.Id).ToListAsync(cancellationToken);

        _context.ProductVariants.RemoveRange(variants);
        _context.ProductImages.RemoveRange(images);
        _context.Products.Remove(product);

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
