using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Auth;

/// <summary>Join entity: vendor user ↔ vendor role (both vendor-scoped).</summary>
public class VendorUserRole : BaseEntity
{
    public Ulid VendorUserId { get; set; }

    public Ulid VendorRoleId { get; set; }
}
