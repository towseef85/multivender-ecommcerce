using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.Auth;
using ECommerce.Domain.Entities.Catalog;
using ECommerce.Domain.Entities.Sales;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Common.Interfaces;

/// <summary>
/// Application-facing view of the EF Core context. Handlers depend on this abstraction,
/// never on the concrete Infrastructure <c>AppDbContext</c>.
/// </summary>
public interface IAppDbContext
{
    DbSet<Vendor> Vendors { get; }

    // --- Catalog ---
    DbSet<Brand> Brands { get; }

    DbSet<Category> Categories { get; }

    DbSet<Product> Products { get; }

    DbSet<ProductImage> ProductImages { get; }

    DbSet<ProductVariant> ProductVariants { get; }

    // --- Sales ---
    DbSet<Order> Orders { get; }

    DbSet<OrderItem> OrderItems { get; }

    DbSet<OrderAddress> OrderAddresses { get; }

    DbSet<OrderStatusHistory> OrderStatusHistories { get; }

    // --- Auth (Platform* is platform-level; VendorUser/Role/UserRole/RolePermission are vendor-scoped) ---
    DbSet<PlatformUser> PlatformUsers { get; }

    DbSet<PlatformRole> PlatformRoles { get; }

    DbSet<PlatformUserRole> PlatformUserRoles { get; }

    DbSet<PlatformPermission> PlatformPermissions { get; }

    DbSet<PlatformRolePermission> PlatformRolePermissions { get; }

    DbSet<VendorUser> VendorUsers { get; }

    DbSet<VendorRole> VendorRoles { get; }

    DbSet<VendorUserRole> VendorUserRoles { get; }

    DbSet<VendorPermission> VendorPermissions { get; }

    DbSet<VendorRolePermission> VendorRolePermissions { get; }

    DbSet<RefreshToken> RefreshTokens { get; }

    DbSet<LoginAuditLog> LoginAuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
