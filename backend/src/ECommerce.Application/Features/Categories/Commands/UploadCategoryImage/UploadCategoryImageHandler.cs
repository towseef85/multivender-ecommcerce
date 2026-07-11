using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Categories.Commands.UploadCategoryImage;

public sealed class UploadCategoryImageHandler : ICommandHandler<UploadCategoryImageCommand, string>
{
    private const string ModuleName = "categories";

    private readonly IAppDbContext _context;
    private readonly IImageStorageService _imageStorageService;

    public UploadCategoryImageHandler(IAppDbContext context, IImageStorageService imageStorageService)
    {
        _context = context;
        _imageStorageService = imageStorageService;
    }

    public async ValueTask<string> Handle(UploadCategoryImageCommand command, CancellationToken cancellationToken)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Category), command.Id);

        var previousImageUrl = category.ImageUrl;

        var result = await _imageStorageService.UploadAsync(
            command.FileStream, command.FileName, command.ContentType, ModuleName, cancellationToken);

        category.ImageUrl = result.ImageUrl;
        await _context.SaveChangesAsync(cancellationToken);

        _imageStorageService.Delete(previousImageUrl);

        return result.ImageUrl;
    }
}
