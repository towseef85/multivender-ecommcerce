namespace ECommerce.Domain.Enums;

/// <summary>Publication state of a product, independent of the boolean <c>Product.IsActive</c>
/// (kept in sync by handlers: IsActive = Status == Active).</summary>
public enum ProductStatus
{
    Active,
    Inactive,
    Draft,
}
