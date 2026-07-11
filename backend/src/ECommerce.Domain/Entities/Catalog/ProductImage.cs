using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Catalog;

public class ProductImage : BaseEntity
{
    public Ulid ProductId { get; set; }

    public Product Product { get; set; } = default!;

    public string ImageUrl { get; set; } = default!;

    public string? AltText { get; set; }

    public int SortOrder { get; set; }

    public bool IsPrimary { get; set; }
}
