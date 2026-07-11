namespace ECommerce.Domain.Common;

/// <summary>
/// Base class for every persisted entity. Provides vendor isolation, ULID identity,
/// and audit/soft-delete fields enforced centrally by Infrastructure (interceptors + global query filters).
/// </summary>
public abstract class BaseEntity
{
    public Ulid Id { get; set; }

    public Ulid VendorId { get; set; }

    public DateTimeOffset CreatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public DateTimeOffset? UpdatedAt { get; set; }

    public string? UpdatedBy { get; set; }

    public bool IsDeleted { get; set; }

    public DateTimeOffset? DeletedAt { get; set; }
}
