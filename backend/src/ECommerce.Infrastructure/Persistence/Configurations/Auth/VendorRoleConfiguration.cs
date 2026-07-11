using ECommerce.Domain.Entities.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations.Auth;

public class VendorRoleConfiguration : IEntityTypeConfiguration<VendorRole>
{
    public void Configure(EntityTypeBuilder<VendorRole> builder)
    {
        builder.ToTable("VendorRoles");

        builder.Property(r => r.Name).HasMaxLength(100).IsRequired();
        builder.Property(r => r.Code).HasMaxLength(100).IsRequired();
        builder.Property(r => r.Description).HasMaxLength(500);

        builder.HasIndex(r => new { r.VendorId, r.Code }).IsUnique().HasFilter("[IsDeleted] = 0");
    }
}

public class VendorPermissionConfiguration : IEntityTypeConfiguration<VendorPermission>
{
    public void Configure(EntityTypeBuilder<VendorPermission> builder)
    {
        builder.ToTable("VendorPermissions");

        builder.Property(p => p.FeatureCode).HasMaxLength(100).IsRequired();
        builder.Property(p => p.ActionCode).HasMaxLength(100).IsRequired();
        builder.Property(p => p.Description).HasMaxLength(500);

        builder.HasIndex(p => new { p.FeatureCode, p.ActionCode }).IsUnique();
    }
}

public class VendorRolePermissionConfiguration : IEntityTypeConfiguration<VendorRolePermission>
{
    public void Configure(EntityTypeBuilder<VendorRolePermission> builder)
    {
        builder.ToTable("VendorRolePermissions");

        builder.HasIndex(rp => new { rp.VendorRoleId, rp.VendorPermissionId }).IsUnique();
    }
}

public class VendorUserRoleConfiguration : IEntityTypeConfiguration<VendorUserRole>
{
    public void Configure(EntityTypeBuilder<VendorUserRole> builder)
    {
        builder.ToTable("VendorUserRoles");

        builder.HasIndex(ur => new { ur.VendorUserId, ur.VendorRoleId }).IsUnique();
    }
}
