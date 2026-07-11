using System.Reflection;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Common;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.Auth;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Entities.Sales;
using ECommerce.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ECommerce.Infrastructure.Persistence;

public class AppDbContext : DbContext, IAppDbContext
{
    private readonly IVendorProvider _vendorProvider;
    private readonly AuditableEntitySaveChangesInterceptor _auditInterceptor;

    public AppDbContext(
        DbContextOptions<AppDbContext> options,
        IVendorProvider vendorProvider,
        AuditableEntitySaveChangesInterceptor auditInterceptor)
        : base(options)
    {
        _vendorProvider = vendorProvider;
        _auditInterceptor = auditInterceptor;
    }

    public DbSet<Vendor> Vendors => Set<Vendor>();

    public DbSet<Brand> Brands => Set<Brand>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductImage> ProductImages => Set<ProductImage>();

    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<OrderAddress> OrderAddresses => Set<OrderAddress>();

    public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();

    public DbSet<PlatformUser> PlatformUsers => Set<PlatformUser>();

    public DbSet<PlatformRole> PlatformRoles => Set<PlatformRole>();

    public DbSet<PlatformUserRole> PlatformUserRoles => Set<PlatformUserRole>();

    public DbSet<PlatformPermission> PlatformPermissions => Set<PlatformPermission>();

    public DbSet<PlatformRolePermission> PlatformRolePermissions => Set<PlatformRolePermission>();

    public DbSet<VendorUser> VendorUsers => Set<VendorUser>();

    public DbSet<VendorRole> VendorRoles => Set<VendorRole>();

    public DbSet<VendorUserRole> VendorUserRoles => Set<VendorUserRole>();

    public DbSet<VendorPermission> VendorPermissions => Set<VendorPermission>();

    public DbSet<VendorRolePermission> VendorRolePermissions => Set<VendorRolePermission>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<LoginAuditLog> LoginAuditLogs => Set<LoginAuditLog>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(_auditInterceptor);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        // Single global value converter for Ulid <-> CHAR(26) — never configured per-entity.
        configurationBuilder.Properties<Ulid>()
            .HaveConversion<UlidToStringConverter>()
            .HaveMaxLength(26)
            .AreFixedLength();
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        foreach (var entityType in builder.Model.GetEntityTypes()
                     .Where(t => typeof(BaseEntity).IsAssignableFrom(t.ClrType)))
        {
            var method = typeof(AppDbContext)
                .GetMethod(nameof(SetGlobalFilter), BindingFlags.NonPublic | BindingFlags.Instance)!
                .MakeGenericMethod(entityType.ClrType);
            method.Invoke(this, [builder]);
        }

        base.OnModelCreating(builder);
    }

    private void SetGlobalFilter<T>(ModelBuilder builder) where T : BaseEntity
    {
        builder.Entity<T>().HasQueryFilter(e => !e.IsDeleted && e.VendorId == _vendorProvider.VendorId);
    }
}

public sealed class UlidToStringConverter : ValueConverter<Ulid, string>
{
    public UlidToStringConverter() : base(id => id.ToString(), value => Ulid.Parse(value))
    {
    }
}
