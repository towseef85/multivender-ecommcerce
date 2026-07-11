using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Categories.Commands.DeleteCategoryImage;

public sealed class DeleteCategoryImageHandler : ICommandHandler<DeleteCategoryImageCommand>
{
    private readonly IAppDbContext _context;
    private readonly IImageStorageService _imageStorageService;

    public DeleteCategoryImageHandler(IAppDbContext context, IImageStorageService imageStorageService)
    {
        _context = context;
        _imageStorageService = imageStorageService;
    }

    public async ValueTask<Unit> Handle(DeleteCategoryImageCommand command, CancellationToken cancellationToken)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Category), command.Id);

        _imageStorageService.Delete(category.ImageUrl);
        category.ImageUrl = null;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
