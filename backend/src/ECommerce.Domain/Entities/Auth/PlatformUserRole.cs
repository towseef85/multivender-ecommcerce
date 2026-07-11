using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Auth;

/// <summary>Join entity: platform user ↔ platform role.</summary>
public class PlatformUserRole : PlatformEntity
{
    public Ulid PlatformUserId { get; set; }

    public Ulid PlatformRoleId { get; set; }
}
