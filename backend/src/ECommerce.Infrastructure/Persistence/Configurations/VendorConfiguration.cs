using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public class VendorConfiguration : IEntityTypeConfiguration<Vendor>
{
    public void Configure(EntityTypeBuilder<Vendor> builder)
    {
        builder.ToTable("Vendors");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.Name).HasMaxLength(200).IsRequired();
        builder.Property(v => v.Slug).HasMaxLength(100).IsRequired();
        builder.Property(v => v.LegalBusinessName).HasMaxLength(200);
        builder.Property(v => v.Email).HasMaxLength(320);
        builder.Property(v => v.PhoneNumber).HasMaxLength(50);
        builder.Property(v => v.LogoUrl).HasMaxLength(500);
        builder.Property(v => v.CountryCode).HasMaxLength(2);
        builder.Property(v => v.SuspensionReason).HasMaxLength(500);
        builder.Property(v => v.RejectionReason).HasMaxLength(500);

        builder.HasIndex(v => v.Slug).IsUnique();
    }
}
