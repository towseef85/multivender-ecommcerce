using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.Auth;
using ECommerce.Domain.Enums;
using ECommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api;

/// <summary>
/// Seeds one platform superadmin and one approved vendor + vendor owner so local dev has working
/// logins for both auth flows without a manual SQL step. Dev-only: production accounts must be
/// provisioned through a real onboarding flow, not baked into the binary.
/// </summary>
public static class DevDataSeeder
{
    public const string SuperAdminEmail = "admin@marketplace.local";
    public const string SuperAdminPassword = "Passw0rd!123";

    public const string VendorOwnerEmail = "vendor@acme.local";
    public const string VendorOwnerPassword = "Passw0rd!123";

    public static async Task SeedAsync(AppDbContext db, IPasswordHasher passwordHasher, CancellationToken ct = default)
    {
        await SeedPlatformSuperAdminAsync(db, passwordHasher, ct);
        await SeedVendorOwnerAsync(db, passwordHasher, ct);
    }

    private static async Task SeedPlatformSuperAdminAsync(AppDbContext db, IPasswordHasher passwordHasher, CancellationToken ct)
    {
        if (await db.PlatformUsers.AnyAsync(ct))
        {
            return;
        }

        var role = new PlatformRole
        {
            Id = Ulid.NewUlid(),
            Name = "Super Admin",
            Code = "SUPER_ADMIN",
            Description = "Full platform access.",
            IsSystemRole = true,
            IsActive = true,
        };

        var user = new PlatformUser
        {
            Id = Ulid.NewUlid(),
            FullName = "Platform Super Admin",
            Email = SuperAdminEmail,
            PasswordHash = passwordHasher.Hash(SuperAdminPassword),
            IsActive = true,
            IsEmailVerified = true,
        };

        var userRole = new PlatformUserRole
        {
            Id = Ulid.NewUlid(),
            PlatformUserId = user.Id,
            PlatformRoleId = role.Id,
        };

        db.PlatformRoles.Add(role);
        db.PlatformUsers.Add(user);
        db.PlatformUserRoles.Add(userRole);

        await db.SaveChangesAsync(ct);
    }

    private static async Task SeedVendorOwnerAsync(AppDbContext db, IPasswordHasher passwordHasher, CancellationToken ct)
    {
        // VendorUser/VendorRole/etc. inherit BaseEntity, whose global query filter scopes every
        // query to the ambient vendor context — there is none at startup, so this must ignore it
        // the same way VendorLoginHandler does for the same reason.
        if (await db.VendorUsers.IgnoreQueryFilters().AnyAsync(ct))
        {
            return;
        }

        var vendor = new Vendor
        {
            Id = Ulid.NewUlid(),
            Name = "Acme Supplies",
            Slug = "acme-supplies",
            Email = VendorOwnerEmail,
            Status = VendorStatus.Active,
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow,
            ApprovedAt = DateTimeOffset.UtcNow,
        };

        // IsOwner grants the wildcard permission set directly (see AuthTokenIssuer.LoadVendorRolesAndPermissionsAsync),
        // so no VendorRole/VendorPermission catalog rows are needed for this seeded account to pass VendorUser authorization.
        var vendorUser = new VendorUser
        {
            Id = Ulid.NewUlid(),
            VendorId = vendor.Id,
            FullName = "Acme Vendor Owner",
            Email = VendorOwnerEmail,
            PasswordHash = passwordHasher.Hash(VendorOwnerPassword),
            IsOwner = true,
            IsActive = true,
            IsEmailVerified = true,
            CreatedAt = DateTimeOffset.UtcNow,
        };

        db.Vendors.Add(vendor);
        db.VendorUsers.Add(vendorUser);

        await db.SaveChangesAsync(ct);
    }
}
