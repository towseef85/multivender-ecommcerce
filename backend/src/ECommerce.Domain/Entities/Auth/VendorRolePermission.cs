using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Auth;

/// <summary>Join entity: vendor role ↔ permission (vendor-scoped side of the permission model).</summary>
public class VendorRolePermission : BaseEntity
{
    public Ulid VendorRoleId { get; set; }

    public Ulid VendorPermissionId { get; set; }

    public bool IsAllowed { get; set; } = true;
}
