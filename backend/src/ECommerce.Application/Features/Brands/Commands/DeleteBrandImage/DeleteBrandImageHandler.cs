using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Brands.Commands.DeleteBrandImage;

public sealed class DeleteBrandImageHandler : ICommandHandler<DeleteBrandImageCommand>
{
    private readonly IAppDbContext _context;
    private readonly IImageStorageService _imageStorageService;

    public DeleteBrandImageHandler(IAppDbContext context, IImageStorageService imageStorageService)
    {
        _context = context;
        _imageStorageService = imageStorageService;
    }

    public async ValueTask<Unit> Handle(DeleteBrandImageCommand command, CancellationToken cancellationToken)
    {
        var brand = await _context.Brands.FirstOrDefaultAsync(b => b.Id == command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Brand), command.Id);

        _imageStorageService.Delete(brand.ImageUrl);
        brand.ImageUrl = null;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
