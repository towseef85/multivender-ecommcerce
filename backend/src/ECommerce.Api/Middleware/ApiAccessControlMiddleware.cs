using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Enums;
using ECommerce.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Middleware;

/// <summary>
/// Enforces the platform/vendor boundary on every request by path prefix, so no endpoint can be
/// accidentally left unguarded:
///
///   anonymous:      /api/public/*, /api/*/health, login/refresh/logout
///   platform-only:  /api/platform/*           (userType=Platform)
///   vendor-only:    everything else under /api (userType=Vendor + vendor claim + live status checks)
///
/// Vendor requests additionally verify the vendor is still active on every request, not just at
/// login time — a suspended or rejected vendor is blocked from every vendor-scoped route except
/// its own auth endpoints (so the user can still see why and log out).
/// </summary>
public sealed class ApiAccessControlMiddleware
{
    private static readonly string[] AnonymousPrefixes =
    [
        "/api/public/",
        "/api/platform/auth/login",
        "/api/platform/auth/refresh-token",
        "/api/platform/auth/logout",
        "/api/vendor/auth/login",
        "/api/vendor/auth/refresh-token",
        "/api/vendor/auth/logout",
    ];

    private static readonly string[] SuspendedVendorAllowedPrefixes =
    [
        "/api/vendor/auth/",
    ];

    private readonly RequestDelegate _next;

    public ApiAccessControlMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IAppDbContext dbContext, IVendorProvider vendorProvider)
    {
        var path = context.Request.Path.Value ?? string.Empty;

        if (!path.StartsWith("/api", StringComparison.OrdinalIgnoreCase) || IsAnonymousPath(path))
        {
            await _next(context);
            return;
        }

        var userType = context.User.FindFirst(AppClaimTypes.UserType)?.Value;

        if (path.StartsWith("/api/platform/", StringComparison.OrdinalIgnoreCase))
        {
            if (userType != nameof(UserType.Platform))
            {
                await WriteProblemAsync(context, StatusCodes.Status401Unauthorized, "A platform admin login is required.");
                return;
            }

            await _next(context);
            return;
        }

        // Everything else under /api is vendor seller-panel surface: /api/v1/*, /api/vendor/*.
        if (userType != nameof(UserType.Vendor))
        {
            await WriteProblemAsync(context, StatusCodes.Status401Unauthorized, "A vendor login is required.");
            return;
        }

        // The token's vendor claim is what VendorResolutionMiddleware resolved — but re-verify the
        // vendor is still allowed to operate on EVERY request, not just at login.
        var vendor = await dbContext.Vendors.AsNoTracking()
            .FirstOrDefaultAsync(v => v.Id == vendorProvider.VendorId);

        if (vendor is null || !vendor.IsActive
            || (vendor.Status is VendorStatus.Suspended or VendorStatus.Rejected
                && !IsSuspendedVendorAllowedPath(path)))
        {
            await WriteProblemAsync(context, StatusCodes.Status403Forbidden,
                "Your vendor account is currently suspended. Please contact support.");
            return;
        }

        await _next(context);
    }

    private static bool IsAnonymousPath(string path)
    {
        if (AnonymousPrefixes.Any(prefix => path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        // Versioned anonymous surfaces: /api/v1/health.
        return path.Contains("/health", StringComparison.OrdinalIgnoreCase) && path.StartsWith("/api/v", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsSuspendedVendorAllowedPath(string path) =>
        SuspendedVendorAllowedPrefixes.Any(prefix => path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));

    private static async Task WriteProblemAsync(HttpContext context, int statusCode, string title)
    {
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(new
        {
            type = $"https://httpstatuses.io/{statusCode}",
            title,
            status = statusCode,
            instance = context.Request.Path.Value,
        });
    }
}
