using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Brands.Dtos;
using ECommerce.Application.Features.Brands.Mappings;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Brands.Commands.CreateBrand;

public sealed class CreateBrandHandler : ICommandHandler<CreateBrandCommand, BrandDto>
{
    private readonly IAppDbContext _context;

    public CreateBrandHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<BrandDto> Handle(CreateBrandCommand command, CancellationToken cancellationToken)
    {
        var nameTaken = await _context.Brands.AnyAsync(b => b.Name == command.Name, cancellationToken);
        if (nameTaken)
        {
            throw new ConflictException($"A brand named '{command.Name}' already exists.");
        }

        var brand = new Brand
        {
            Name = command.Name,
            Description = command.Description,
            IsActive = command.IsActive,
        };

        _context.Brands.Add(brand);
        await _context.SaveChangesAsync(cancellationToken);

        return brand.ToDto();
    }
}
