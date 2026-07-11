using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Brands.Dtos;
using ECommerce.Application.Features.Brands.Mappings;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Brands.Commands.UpdateBrand;

public sealed class UpdateBrandHandler : ICommandHandler<UpdateBrandCommand, BrandDto>
{
    private readonly IAppDbContext _context;

    public UpdateBrandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<BrandDto> Handle(UpdateBrandCommand command, CancellationToken cancellationToken)
    {
        var brand = await _context.Brands.FirstOrDefaultAsync(b => b.Id == command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Brand), command.Id);

        if (command.Name != brand.Name)
        {
            var nameTaken = await _context.Brands.AnyAsync(b => b.Name == command.Name && b.Id != command.Id, cancellationToken);
            if (nameTaken)
            {
                throw new ConflictException($"A brand named '{command.Name}' already exists.");
            }
        }

        brand.Name = command.Name;
        brand.Description = command.Description;
        brand.IsActive = command.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        return brand.ToDto();
    }
}
