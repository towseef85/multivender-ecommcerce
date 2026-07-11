using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Products.Dtos;
using ECommerce.Application.Features.Products.Mappings;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Products.Commands.CreateProduct;

public sealed class CreateProductHandler : ICommandHandler<CreateProductCommand, ProductDto>
{
    private readonly IAppDbContext _context;

    public CreateProductHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<ProductDto> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var category = await _context.Categories
            .FirstOrDefaultAsync(c => c.Id == command.CategoryId, cancellationToken)
            ?? throw new NotFoundException(nameof(Category), command.CategoryId);

        Brand? brand = null;
        if (command.BrandId.HasValue)
        {
            brand = await _context.Brands.FirstOrDefaultAsync(b => b.Id == command.BrandId.Value, cancellationToken)
                ?? throw new NotFoundException(nameof(Brand), command.BrandId.Value);
        }

        if (!command.HasVariants && !string.IsNullOrWhiteSpace(command.SKU))
        {
            var skuTaken = await _context.Products.AnyAsync(p => p.SKU == command.SKU, cancellationToken);
            if (skuTaken)
            {
                throw new ConflictException($"A product with SKU '{command.SKU}' already exists.");
            }
        }

        var product = new Product
        {
            Name = command.Name,
            Description = command.Description,
            ShortDescription = command.ShortDescription,
            CategoryId = command.CategoryId,
            BrandId = command.BrandId,
            BaseCost = command.BaseCost,
            BasePrice = command.BasePrice,
            CompareAtPrice = command.CompareAtPrice,
            IsActive = command.IsActive,
            IsFeatured = command.IsFeatured,
            HasVariants = command.HasVariants,
            // Product-level SKU/Barcode only make sense when the product has no variants.
            SKU = command.HasVariants ? null : command.SKU,
            Barcode = command.HasVariants ? null : command.Barcode,
            Status = command.Status,
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        product.Category = category;
        product.Brand = brand;

        return product.ToDto();
    }
}
