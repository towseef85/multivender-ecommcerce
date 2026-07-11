using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Products.Dtos;
using ECommerce.Application.Features.Products.Mappings;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Products.Commands.UpdateProduct;

public sealed class UpdateProductHandler : ICommandHandler<UpdateProductCommand, ProductDto>
{
    private readonly IAppDbContext _context;

    public UpdateProductHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<ProductDto> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.Id == command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), command.Id);

        if (command.CategoryId != product.CategoryId)
        {
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == command.CategoryId, cancellationToken);
            if (!categoryExists)
            {
                throw new NotFoundException(nameof(Category), command.CategoryId);
            }
        }

        if (command.BrandId.HasValue && command.BrandId != product.BrandId)
        {
            var brandExists = await _context.Brands.AnyAsync(b => b.Id == command.BrandId.Value, cancellationToken);
            if (!brandExists)
            {
                throw new NotFoundException(nameof(Brand), command.BrandId.Value);
            }
        }

        var effectiveSku = command.HasVariants ? null : command.SKU;

        if (!string.IsNullOrWhiteSpace(effectiveSku))
        {
            var skuTaken = await _context.Products
                .AnyAsync(p => p.SKU == effectiveSku && p.Id != command.Id, cancellationToken);
            if (skuTaken)
            {
                throw new ConflictException($"A product with SKU '{effectiveSku}' already exists.");
            }
        }

        product.Name = command.Name;
        product.Description = command.Description;
        product.ShortDescription = command.ShortDescription;
        product.CategoryId = command.CategoryId;
        product.BrandId = command.BrandId;
        product.BaseCost = command.BaseCost;
        product.BasePrice = command.BasePrice;
        product.CompareAtPrice = command.CompareAtPrice;
        product.IsActive = command.IsActive;
        product.IsFeatured = command.IsFeatured;
        product.HasVariants = command.HasVariants;
        product.SKU = effectiveSku;
        product.Barcode = command.HasVariants ? null : command.Barcode;
        product.Status = command.Status;

        await _context.SaveChangesAsync(cancellationToken);

        // Re-resolve names in case Category/Brand changed — avoids relying on change-tracker
        // navigation fixup, which IAppDbContext's narrow surface doesn't expose.
        var categoryName = await _context.Categories.AsNoTracking()
            .Where(c => c.Id == product.CategoryId).Select(c => c.Name).FirstAsync(cancellationToken);
        var brandName = product.BrandId.HasValue
            ? await _context.Brands.AsNoTracking()
                .Where(b => b.Id == product.BrandId.Value).Select(b => b.Name).FirstOrDefaultAsync(cancellationToken)
            : null;

        return product.ToDto() with { CategoryName = categoryName, BrandName = brandName };
    }
}
