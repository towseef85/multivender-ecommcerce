using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Vendors.Dtos;
using ECommerce.Application.Features.Vendors.Mappings;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Vendors.Queries.GetVendorById;

public sealed class GetVendorByIdHandler : IQueryHandler<GetVendorByIdQuery, VendorDto>
{
    private readonly IAppDbContext _context;

    public GetVendorByIdHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<VendorDto> Handle(GetVendorByIdQuery query, CancellationToken cancellationToken)
    {
        var vendor = await _context.Vendors.AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Vendor), query.Id);

        return vendor.ToDto();
    }
}
