using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Auth.Dtos;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Entities.Auth;
using ECommerce.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Auth.Services;

/// <summary>
/// Assembles roles/permissions, generates the JWT + refresh token pair, and persists the hashed
/// refresh token — shared by login and refresh flows for both user types.
/// </summary>
public sealed class AuthTokenIssuer
{
    /// <summary>Roles whose token carries the "*" wildcard instead of materialized permission rows.</summary>
    private static readonly string[] FullAccessVendorRoles = ["VENDOR_OWNER", "VENDOR_ADMIN"];
    private const string SuperAdminRole = "SUPER_ADMIN";
    public const string WildcardPermission = "*";

    private readonly IAppDbContext _context;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IClientInfo _clientInfo;

    public AuthTokenIssuer(IAppDbContext context, IJwtTokenService jwtTokenService, IClientInfo clientInfo)
    {
        _context = context;
        _jwtTokenService = jwtTokenService;
        _clientInfo = clientInfo;
    }

    public async Task<AuthResultDto> IssueForPlatformUserAsync(PlatformUser user, CancellationToken cancellationToken)
    {
        var (roles, permissions) = await LoadPlatformRolesAndPermissionsAsync(user.Id, cancellationToken);

        var accessToken = _jwtTokenService.GenerateAccessToken(new AccessTokenRequest(
            user.Id, user.Email, user.FullName, UserType.Platform, null, null, roles, permissions));

        var refreshToken = await PersistRefreshTokenAsync(UserType.Platform, user.Id, null, cancellationToken);

        var userDto = new AuthUserDto(
            user.Id, user.FullName, user.Email, UserType.Platform.ToString(),
            null, null, null, roles, permissions);

        return new AuthResultDto(accessToken, refreshToken, _jwtTokenService.AccessTokenMinutes, userDto);
    }

    public async Task<AuthResultDto> IssueForVendorUserAsync(
        VendorUser user, Vendor vendor, CancellationToken cancellationToken)
    {
        var (roles, permissions) = await LoadVendorRolesAndPermissionsAsync(user, cancellationToken);

        var accessToken = _jwtTokenService.GenerateAccessToken(new AccessTokenRequest(
            user.Id, user.Email, user.FullName, UserType.Vendor, vendor.Id, vendor.Slug, roles, permissions));

        var refreshToken = await PersistRefreshTokenAsync(UserType.Vendor, user.Id, vendor.Id, cancellationToken);

        var userDto = new AuthUserDto(
            user.Id, user.FullName, user.Email, UserType.Vendor.ToString(),
            vendor.Id, vendor.Slug, vendor.Status.ToString(), roles, permissions);

        return new AuthResultDto(accessToken, refreshToken, _jwtTokenService.AccessTokenMinutes, userDto);
    }

    public async Task<(IReadOnlyList<string> Roles, IReadOnlyList<string> Permissions)> LoadPlatformRolesAndPermissionsAsync(
        Ulid platformUserId, CancellationToken cancellationToken)
    {
        var roles = await _context.PlatformUserRoles
            .AsNoTracking()
            .Where(ur => ur.PlatformUserId == platformUserId)
            .Join(_context.PlatformRoles.AsNoTracking().Where(r => r.IsActive),
                ur => ur.PlatformRoleId, r => r.Id, (ur, r) => r)
            .ToListAsync(cancellationToken);

        var roleCodes = roles.Select(r => r.Code).ToList();

        if (roleCodes.Contains(SuperAdminRole))
        {
            return (roleCodes, [WildcardPermission]);
        }

        var roleIds = roles.Select(r => r.Id).ToList();
        var permissions = await _context.PlatformRolePermissions
            .AsNoTracking()
            .Where(rp => roleIds.Contains(rp.PlatformRoleId) && rp.IsAllowed)
            .Join(_context.PlatformPermissions.AsNoTracking(),
                rp => rp.PlatformPermissionId, p => p.Id, (rp, p) => p.FeatureCode + "." + p.ActionCode)
            .Distinct()
            .ToListAsync(cancellationToken);

        return (roleCodes, permissions);
    }

    public async Task<(IReadOnlyList<string> Roles, IReadOnlyList<string> Permissions)> LoadVendorRolesAndPermissionsAsync(
        VendorUser user, CancellationToken cancellationToken)
    {
        // Auth flows run before a vendor context is resolved, so the global vendor query filter
        // would silently match nothing — filter explicitly by the user's VendorId instead.
        var roles = await _context.VendorUserRoles
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(ur => ur.VendorId == user.VendorId && ur.VendorUserId == user.Id && !ur.IsDeleted)
            .Join(
                _context.VendorRoles.IgnoreQueryFilters().AsNoTracking()
                    .Where(r => r.VendorId == user.VendorId && r.IsActive && !r.IsDeleted),
                ur => ur.VendorRoleId, r => r.Id, (ur, r) => r)
            .ToListAsync(cancellationToken);

        var roleCodes = roles.Select(r => r.Code).ToList();

        if (user.IsOwner || roleCodes.Any(code => FullAccessVendorRoles.Contains(code)))
        {
            return (roleCodes, [WildcardPermission]);
        }

        var roleIds = roles.Select(r => r.Id).ToList();
        var permissions = await _context.VendorRolePermissions
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(rp => rp.VendorId == user.VendorId && roleIds.Contains(rp.VendorRoleId) && rp.IsAllowed && !rp.IsDeleted)
            .Join(_context.VendorPermissions.AsNoTracking(),
                rp => rp.VendorPermissionId, p => p.Id, (rp, p) => p.FeatureCode + "." + p.ActionCode)
            .Distinct()
            .ToListAsync(cancellationToken);

        return (roleCodes, permissions);
    }

    private async Task<string> PersistRefreshTokenAsync(
        UserType userType, Ulid userId, Ulid? vendorId, CancellationToken cancellationToken)
    {
        var refreshTokenValue = _jwtTokenService.GenerateRefreshTokenValue();

        _context.RefreshTokens.Add(new RefreshToken
        {
            UserType = userType,
            UserId = userId,
            VendorId = vendorId,
            TokenHash = _jwtTokenService.HashRefreshToken(refreshTokenValue),
            ExpiresAt = DateTimeOffset.UtcNow.AddDays(_jwtTokenService.RefreshTokenDays),
            IpAddress = _clientInfo.IpAddress,
            UserAgent = _clientInfo.UserAgent,
        });

        await _context.SaveChangesAsync(cancellationToken);

        return refreshTokenValue;
    }
}
