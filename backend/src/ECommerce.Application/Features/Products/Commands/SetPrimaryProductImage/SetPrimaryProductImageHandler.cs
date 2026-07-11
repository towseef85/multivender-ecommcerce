using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Products.Commands.SetPrimaryProductImage;

public sealed class SetPrimaryProductImageHandler : ICommandHandler<SetPrimaryProductImageCommand>
{
    private readonly IAppDbContext _context;

    public SetPrimaryProductImageHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<Unit> Handle(SetPrimaryProductImageCommand command, CancellationToken cancellationToken)
    {
        var images = await _context.ProductImages
            .Where(i => i.ProductId == command.ProductId)
            .ToListAsync(cancellationToken);

        var target = images.FirstOrDefault(i => i.Id == command.ImageId)
            ?? throw new NotFoundException(nameof(ProductImage), command.ImageId);

        foreach (var image in images)
        {
            image.IsPrimary = image.Id == target.Id;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
