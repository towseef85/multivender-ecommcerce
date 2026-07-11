using System.Security.Claims;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Infrastructure.Services;
using Microsoft.AspNetCore.Http;

namespace ECommerce.Infrastructure.Middleware;

/// <summary>
/// Resolves the current vendor from the "vendor_id" JWT claim of the authenticated principal.
/// Endpoints marked vendor-agnostic (platform routes, health checks) opt out via
/// <see cref="VendorAgnosticAttribute"/> and simply run with no vendor resolved.
/// </summary>
public sealed class VendorResolutionMiddleware
{
    private readonly RequestDelegate _next;

    public VendorResolutionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IVendorProvider vendorProvider)
    {
        var endpoint = context.GetEndpoint();
        var isVendorAgnostic = endpoint?.Metadata.GetMetadata<VendorAgnosticAttribute>() is not null;

        var vendorId = ResolveFromClaim(context.User);

        if (vendorId is { } resolved)
        {
            vendorProvider.SetVendor(resolved);
        }
        else if (!isVendorAgnostic && context.User.Identity?.IsAuthenticated == true
                 && context.User.FindFirst(AppClaimTypes.UserType)?.Value == "Vendor")
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(new { error = "Unable to resolve vendor for this request." });
            return;
        }

        await _next(context);
    }

    private static Ulid? ResolveFromClaim(ClaimsPrincipal user)
    {
        var claim = user.FindFirst(AppClaimTypes.VendorId)?.Value;
        return claim is not null && Ulid.TryParse(claim, out var vendorId) ? vendorId : null;
    }
}

/// <summary>Marks an endpoint as not requiring a resolved vendor (e.g. platform super-admin routes).</summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public sealed class VendorAgnosticAttribute : Attribute;
