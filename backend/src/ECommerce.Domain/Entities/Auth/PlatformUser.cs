using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Auth;

/// <summary>Marketplace-level staff account (Super Admin, support, finance).</summary>
public class PlatformUser : PlatformEntity
{
    public string FullName { get; set; } = default!;

    public string Email { get; set; } = default!;

    public string? PhoneNumber { get; set; }

    public string PasswordHash { get; set; } = default!;

    public bool IsActive { get; set; } = true;

    public bool IsEmailVerified { get; set; }

    public DateTimeOffset? LastLoginAt { get; set; }
}
