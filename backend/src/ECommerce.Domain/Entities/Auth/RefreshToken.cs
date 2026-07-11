using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Entities.Auth;

/// <summary>
/// Refresh token for session renewal — platform-level so revocation works regardless of vendor
/// context. Only the SHA-256 hash of the token is stored, never the raw value.
/// </summary>
public class RefreshToken : PlatformEntity
{
    public UserType UserType { get; set; }

    public Ulid UserId { get; set; }

    public Ulid? VendorId { get; set; }

    public string TokenHash { get; set; } = default!;

    public DateTimeOffset ExpiresAt { get; set; }

    public DateTimeOffset? RevokedAt { get; set; }

    public string? IpAddress { get; set; }

    public string? UserAgent { get; set; }
}
