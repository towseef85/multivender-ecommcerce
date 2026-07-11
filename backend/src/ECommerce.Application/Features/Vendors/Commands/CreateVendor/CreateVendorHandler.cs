using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Vendors.Dtos;
using ECommerce.Application.Features.Vendors.Mappings;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Vendors.Commands.CreateVendor;

public sealed class CreateVendorHandler : ICommandHandler<CreateVendorCommand, VendorDto>
{
    private readonly IAppDbContext _context;
    private readonly IDateTime _dateTime;

    public CreateVendorHandler(IAppDbContext context, IDateTime dateTime)
    {
        _context = context;
        _dateTime = dateTime;
    }

    public async ValueTask<VendorDto> Handle(CreateVendorCommand command, CancellationToken cancellationToken)
    {
        var slugTaken = await _context.Vendors.AnyAsync(v => v.Slug == command.Slug, cancellationToken);
        if (slugTaken)
        {
            throw new ConflictException($"A vendor with slug '{command.Slug}' already exists.");
        }

        var vendor = new Vendor
        {
            Id = Ulid.NewUlid(),
            Name = command.Name,
            Slug = command.Slug,
            LegalBusinessName = command.LegalBusinessName,
            Email = command.Email,
            PhoneNumber = command.PhoneNumber,
            CountryCode = command.CountryCode,
            Status = Domain.Enums.VendorStatus.Pending,
            IsActive = true,
            CreatedAt = _dateTime.UtcNow,
        };

        _context.Vendors.Add(vendor);
        await _context.SaveChangesAsync(cancellationToken);

        return vendor.ToDto();
    }
}
