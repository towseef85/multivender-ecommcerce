using ECommerce.Domain.Enums;

namespace ECommerce.Application.Features.Vendors.Dtos;

public sealed record VendorDto(
    Ulid Id,
    string Name,
    string Slug,
    string? LegalBusinessName,
    string? Email,
    string? PhoneNumber,
    string? LogoUrl,
    string? CountryCode,
    VendorStatus Status,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ApprovedAt);
