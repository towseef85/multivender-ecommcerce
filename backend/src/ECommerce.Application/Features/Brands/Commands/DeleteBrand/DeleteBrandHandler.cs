using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Brands.Commands.DeleteBrand;

public sealed class DeleteBrandHandler : ICommandHandler<DeleteBrandCommand>
{
    private readonly IAppDbContext _context;

    public DeleteBrandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<Unit> Handle(DeleteBrandCommand command, CancellationToken cancellationToken)
    {
        var brand = await _context.Brands.FirstOrDefaultAsync(b => b.Id == command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Brand), command.Id);

        var hasProducts = await _context.Products.AnyAsync(p => p.BrandId == command.Id, cancellationToken);
        if (hasProducts)
        {
            throw new ConflictException("Cannot delete a brand that has products assigned to it.");
        }

        _context.Brands.Remove(brand);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
