using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Vendors.Dtos;
using ECommerce.Application.Features.Vendors.Mappings;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Vendors.Commands.ApproveVendor;

public sealed class ApproveVendorHandler : ICommandHandler<ApproveVendorCommand, VendorDto>
{
    private readonly IAppDbContext _context;
    private readonly IDateTime _dateTime;

    public ApproveVendorHandler(IAppDbContext context, IDateTime dateTime)
    {
        _context = context;
        _dateTime = dateTime;
    }

    public async ValueTask<VendorDto> Handle(ApproveVendorCommand command, CancellationToken cancellationToken)
    {
        var vendor = await _context.Vendors.FirstOrDefaultAsync(v => v.Id == command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Vendor), command.Id);

        if (vendor.Status != VendorStatus.Pending)
        {
            throw new ConflictException($"Vendor is currently '{vendor.Status}' and cannot be approved.");
        }

        vendor.Status = VendorStatus.Active;
        vendor.IsActive = true;
        vendor.ApprovedAt = _dateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return vendor.ToDto();
    }
}
