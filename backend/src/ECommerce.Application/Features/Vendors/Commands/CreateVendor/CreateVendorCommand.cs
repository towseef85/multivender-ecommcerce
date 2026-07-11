using ECommerce.Application.Features.Vendors.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Vendors.Commands.CreateVendor;

public sealed record CreateVendorCommand(
    string Name,
    string Slug,
    string? LegalBusinessName,
    string? Email,
    string? PhoneNumber,
    string? CountryCode) : ICommand<VendorDto>;
