using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Auth;

/// <summary>
/// Platform-owned catalog of permissions available inside every vendor seller panel
/// (PRODUCTS.VIEW, ...). Deliberately NOT vendor-scoped — the catalog of what CAN be permitted is
/// defined by the platform; which role gets which permission is the vendor-scoped part
/// (VendorRolePermission).
/// </summary>
public class VendorPermission : PlatformEntity
{
    public string FeatureCode { get; set; } = default!;

    public string ActionCode { get; set; } = default!;

    public string? Description { get; set; }
}
