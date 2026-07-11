using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Auth;

/// <summary>Platform permission (feature + action, e.g. VENDORS.SUSPEND).</summary>
public class PlatformPermission : PlatformEntity
{
    public string FeatureCode { get; set; } = default!;

    public string ActionCode { get; set; } = default!;

    public string? Description { get; set; }
}
