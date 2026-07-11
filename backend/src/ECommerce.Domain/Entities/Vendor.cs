namespace ECommerce.Domain.Entities;

/// <summary>
/// Marketplace-level system table — the one entity that does NOT inherit <see cref="Common.BaseEntity"/>,
/// since a vendor cannot belong to itself. Every other domain entity is scoped to a Vendor via
/// BaseEntity.VendorId and the global query filter in AppDbContext.
/// </summary>
public class Vendor
{
    public Ulid Id { get; set; }

    public string Name { get; set; } = default!;

    public string Slug { get; set; } = default!;

    public string? LegalBusinessName { get; set; }

    public string? Email { get; set; }

    public string? PhoneNumber { get; set; }

    public string? LogoUrl { get; set; }

    public string? CountryCode { get; set; }

    public Enums.VendorStatus Status { get; set; } = Enums.VendorStatus.Pending;

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? ApprovedAt { get; set; }

    public DateTimeOffset? SuspendedAt { get; set; }

    public string? SuspensionReason { get; set; }

    public DateTimeOffset? RejectedAt { get; set; }

    public string? RejectionReason { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }
}
