using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Brands.Commands.UploadBrandImage;

public sealed class UploadBrandImageHandler : ICommandHandler<UploadBrandImageCommand, string>
{
    private const string ModuleName = "brands";

    private readonly IAppDbContext _context;
    private readonly IImageStorageService _imageStorageService;

    public UploadBrandImageHandler(IAppDbContext context, IImageStorageService imageStorageService)
    {
        _context = context;
        _imageStorageService = imageStorageService;
    }

    public async ValueTask<string> Handle(UploadBrandImageCommand command, CancellationToken cancellationToken)
    {
        var brand = await _context.Brands.FirstOrDefaultAsync(b => b.Id == command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Brand), command.Id);

        var previousImageUrl = brand.ImageUrl;

        var result = await _imageStorageService.UploadAsync(
            command.FileStream, command.FileName, command.ContentType, ModuleName, cancellationToken);

        brand.ImageUrl = result.ImageUrl;
        await _context.SaveChangesAsync(cancellationToken);

        _imageStorageService.Delete(previousImageUrl);

        return result.ImageUrl;
    }
}
