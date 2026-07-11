using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.Auth;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Entities.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ECommerce.Application.UnitTests.Common;

/// <summary>
/// EF Core InMemory-backed stand-in for the real Infrastructure <c>AppDbContext</c> — handler tests
/// depend only on <see cref="IAppDbContext"/>, so this is enough to exercise query/save behavior
/// without a SQL Server dependency.
/// </summary>
public sealed class TestAppDbContext : DbContext, IAppDbContext
{
    public TestAppDbContext(DbContextOptions<TestAppDbContext> options) : base(options)
    {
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

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.Properties<Ulid>().HaveConversion<UlidToStringConverter>();
    }

    public static TestAppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<TestAppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new TestAppDbContext(options);
    }
}

internal sealed class UlidToStringConverter : ValueConverter<Ulid, string>
{
    public UlidToStringConverter() : base(id => id.ToString(), value => Ulid.Parse(value))
    {
    }
}
