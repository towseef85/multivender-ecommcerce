using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities.Catalog;

public class Category : BaseEntity
{
    public string Name { get; set; } = default!;

    public string? Description { get; set; }

    public Ulid? ParentCategoryId { get; set; }

    public Category? ParentCategory { get; set; }

    public ICollection<Category> ChildCategories { get; set; } = [];

    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public int SortOrder { get; set; }

    public ICollection<Product> Products { get; set; } = [];
}
