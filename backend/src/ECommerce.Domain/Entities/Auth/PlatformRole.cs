using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Auth;

/// <summary>Platform-level role (SUPER_ADMIN, PLATFORM_SUPPORT, ...).</summary>
public class PlatformRole : PlatformEntity
{
    public string Name { get; set; } = default!;

    public string Code { get; set; } = default!;

    public string? Description { get; set; }

    public bool IsSystemRole { get; set; }

    public bool IsActive { get; set; } = true;
}
