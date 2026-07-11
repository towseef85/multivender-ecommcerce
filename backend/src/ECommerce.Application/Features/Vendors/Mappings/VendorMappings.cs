using ECommerce.Application.Features.Vendors.Dtos;
using ECommerce.Domain.Entities;

namespace ECommerce.Application.Features.Vendors.Mappings;

public static class VendorMappings
{
    public static VendorDto ToDto(this Vendor vendor) => new(
        vendor.Id,
        vendor.Name,
        vendor.Slug,
        vendor.LegalBusinessName,
        vendor.Email,
        vendor.PhoneNumber,
        vendor.LogoUrl,
        vendor.CountryCode,
        vendor.Status,
        vendor.IsActive,
        vendor.CreatedAt,
        vendor.ApprovedAt);
}
