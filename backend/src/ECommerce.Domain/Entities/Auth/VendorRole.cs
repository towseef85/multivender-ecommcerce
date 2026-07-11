using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Auth;

/// <summary>Vendor-scoped role (VENDOR_OWNER, STORE_MANAGER, ...).</summary>
public class VendorRole : BaseEntity
{
    public string Name { get; set; } = default!;

    public string Code { get; set; } = default!;

    public string? Description { get; set; }

    public bool IsSystemRole { get; set; }

    public bool IsActive { get; set; } = true;
}
