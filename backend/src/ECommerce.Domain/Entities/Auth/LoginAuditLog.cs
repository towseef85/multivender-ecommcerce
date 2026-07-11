using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Entities.Auth;

/// <summary>Security audit trail of every login attempt.</summary>
public class LoginAuditLog : PlatformEntity
{
    public UserType UserType { get; set; }

    public Ulid? UserId { get; set; }

    public Ulid? VendorId { get; set; }

    public string Email { get; set; } = default!;

    public string? IpAddress { get; set; }

    public string? UserAgent { get; set; }

    public bool IsSuccess { get; set; }

    public string? FailureReason { get; set; }
}
