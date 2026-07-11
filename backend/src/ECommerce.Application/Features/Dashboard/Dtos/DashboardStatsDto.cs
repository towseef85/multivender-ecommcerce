namespace ECommerce.Application.Features.Dashboard.Dtos;

public sealed record DashboardStatsDto(
    int TotalOrders,
    decimal TotalRevenue,
    int VendorCount,
    int PendingVendorApprovals,
    int TotalProducts);
