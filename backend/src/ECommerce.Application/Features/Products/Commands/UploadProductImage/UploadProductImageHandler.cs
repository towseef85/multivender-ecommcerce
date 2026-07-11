using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Products.Dtos;
using ECommerce.Application.Features.Products.Mappings;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Products.Commands.UploadProductImage;

public sealed class UploadProductImageHandler : ICommandHandler<UploadProductImageCommand, ProductImageDto>
{
    private const string ModuleName = "products";

    private readonly IAppDbContext _context;
    private readonly IImageStorageService _imageStorageService;

    public UploadProductImageHandler(IAppDbContext context, IImageStorageService imageStorageService)
    {
        _context = context;
        _imageStorageService = imageStorageService;
    }

    public async ValueTask<ProductImageDto> Handle(UploadProductImageCommand command, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .Include(p => p.Images)
            .FirstOrDefaultAsync(p => p.Id == command.ProductId, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), command.ProductId);

        var result = await _imageStorageService.UploadAsync(
            command.FileStream, command.FileName, command.ContentType, ModuleName, cancellationToken);

        var image = new ProductImage
        {
            ProductId = product.Id,
            ImageUrl = result.ImageUrl,
            SortOrder = product.Images.Count,
            IsPrimary = product.Images.Count == 0,
        };

        _context.ProductImages.Add(image);
        await _context.SaveChangesAsync(cancellationToken);

        return image.ToDto();
    }
}
