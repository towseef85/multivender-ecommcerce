using ECommerce.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations.Catalog;

public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
{
    public void Configure(EntityTypeBuilder<ProductVariant> builder)
    {
        builder.ToTable("ProductVariants");

        builder.Property(v => v.SKU).HasMaxLength(100).IsRequired();
        builder.Property(v => v.Barcode).HasMaxLength(100);
        builder.Property(v => v.Name).HasMaxLength(200);
        builder.Property(v => v.ImageUrl).HasMaxLength(500);

        builder.Property(v => v.Cost).HasPrecision(18, 2);
        builder.Property(v => v.Price).HasPrecision(18, 2);
        builder.Property(v => v.CompareAtPrice).HasPrecision(18, 2);

        builder.HasOne(v => v.Product)
            .WithMany(p => p.Variants)
            .HasForeignKey(v => v.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(v => v.ProductId);
        builder.HasIndex(v => new { v.VendorId, v.SKU });
    }
}
