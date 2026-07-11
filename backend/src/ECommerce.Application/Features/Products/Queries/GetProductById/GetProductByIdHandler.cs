using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Products.Dtos;
using ECommerce.Application.Features.Products.Mappings;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Products.Queries.GetProductById;

public sealed class GetProductByIdHandler : IQueryHandler<GetProductByIdQuery, ProductDetailDto>
{
    private readonly IAppDbContext _context;

    public GetProductByIdHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<ProductDetailDto> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        var product = await _context.Products
            .AsNoTracking()
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Images)
            .Include(p => p.Variants)
            .FirstOrDefaultAsync(p => p.Id == query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), query.Id);

        return product.ToDetailDto();
    }
}
