using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Auth;

/// <summary>Join entity: platform role ↔ platform permission.</summary>
public class PlatformRolePermission : PlatformEntity
{
    public Ulid PlatformRoleId { get; set; }

    public Ulid PlatformPermissionId { get; set; }

    public bool IsAllowed { get; set; } = true;
}
