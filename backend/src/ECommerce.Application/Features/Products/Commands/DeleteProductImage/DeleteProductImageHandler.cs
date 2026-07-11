using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Products.Commands.DeleteProductImage;

public sealed class DeleteProductImageHandler : ICommandHandler<DeleteProductImageCommand>
{
    private readonly IAppDbContext _context;
    private readonly IImageStorageService _imageStorageService;

    public DeleteProductImageHandler(IAppDbContext context, IImageStorageService imageStorageService)
    {
        _context = context;
        _imageStorageService = imageStorageService;
    }

    public async ValueTask<Unit> Handle(DeleteProductImageCommand command, CancellationToken cancellationToken)
    {
        var images = await _context.ProductImages
            .Where(i => i.ProductId == command.ProductId)
            .OrderBy(i => i.SortOrder)
            .ToListAsync(cancellationToken);

        var image = images.FirstOrDefault(i => i.Id == command.ImageId)
            ?? throw new NotFoundException(nameof(ProductImage), command.ImageId);

        _imageStorageService.Delete(image.ImageUrl);
        _context.ProductImages.Remove(image);

        if (image.IsPrimary)
        {
            var nextPrimary = images.FirstOrDefault(i => i.Id != image.Id);
            if (nextPrimary is not null)
            {
                nextPrimary.IsPrimary = true;
            }
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
