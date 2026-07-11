using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Brands.Dtos;
using ECommerce.Application.Features.Brands.Mappings;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Brands.Queries.GetBrandById;

public sealed class GetBrandByIdHandler : IQueryHandler<GetBrandByIdQuery, BrandDto>
{
    private readonly IAppDbContext _context;

    public GetBrandByIdHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<BrandDto> Handle(GetBrandByIdQuery query, CancellationToken cancellationToken)
    {
        var brand = await _context.Brands.AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Brand), query.Id);

        return brand.ToDto();
    }
}
