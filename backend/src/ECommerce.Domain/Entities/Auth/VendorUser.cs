using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Auth;

/// <summary>
/// A user inside one vendor's seller panel. Inherits <see cref="BaseEntity"/> deliberately — the
/// global vendor query filter is what guarantees one vendor's users can never leak into another
/// vendor's queries.
/// </summary>
public class VendorUser : BaseEntity
{
    public string FullName { get; set; } = default!;

    public string Email { get; set; } = default!;

    public string? PhoneNumber { get; set; }

    public string PasswordHash { get; set; } = default!;

    public bool IsOwner { get; set; }

    public bool IsActive { get; set; } = true;

    public bool IsEmailVerified { get; set; }

    public DateTimeOffset? LastLoginAt { get; set; }
}
