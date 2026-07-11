using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Catalog;

public class Brand : BaseEntity
{
    public string Name { get; set; } = default!;

    public string? Description { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public ICollection<Product> Products { get; set; } = [];
}
