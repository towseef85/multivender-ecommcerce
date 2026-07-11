namespace ECommerce.Domain.Common;

/// <summary>
/// Base class for platform (marketplace-operator) level data shared across all vendors — no
/// VendorId, no vendor query filter. Mirrors how <see cref="Entities.Vendor"/> itself is scoped.
/// </summary>
public abstract class PlatformEntity
{
    public Ulid Id { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }
}
