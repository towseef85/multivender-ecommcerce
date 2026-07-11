using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Dashboard.Dtos;
using ECommerce.Domain.Enums;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Dashboard.Queries.GetDashboardStats;

/// <summary>
/// A PlatformUser's token carries no vendor_id claim, so VendorResolutionMiddleware never resolves
/// a vendor for them — that's the same "IsResolved" signal the vendor query filter itself relies on
/// — and they see marketplace-wide totals. A VendorUser's figures are scoped to their own vendor by
/// the global query filter that already applies to Orders/Products; Vendors itself has no filter,
/// so vendor counts only make sense platform-side.
/// </summary>
public sealed class GetDashboardStatsHandler : IQueryHandler<GetDashboardStatsQuery, DashboardStatsDto>
{
    private readonly IAppDbContext _context;
    private readonly IVendorProvider _vendorProvider;

    public GetDashboardStatsHandler(IAppDbContext context, IVendorProvider vendorProvider)
    {
        _context = context;
        _vendorProvider = vendorProvider;
    }

    public async ValueTask<DashboardStatsDto> Handle(GetDashboardStatsQuery query, CancellationToken cancellationToken)
    {
        var isPlatformUser = !_vendorProvider.IsResolved;

        var totalOrders = await _context.Orders.CountAsync(cancellationToken);
        var totalRevenue = await _context.Orders.SumAsync(o => (decimal?)o.GrandTotal, cancellationToken) ?? 0m;
        var totalProducts = await _context.Products.CountAsync(cancellationToken);

        var vendorCount = 0;
        var pendingVendorApprovals = 0;

        if (isPlatformUser)
        {
            vendorCount = await _context.Vendors.CountAsync(cancellationToken);
            pendingVendorApprovals = await _context.Vendors
                .CountAsync(v => v.Status == VendorStatus.Pending, cancellationToken);
        }

        return new DashboardStatsDto(totalOrders, totalRevenue, vendorCount, pendingVendorApprovals, totalProducts);
    }
}
