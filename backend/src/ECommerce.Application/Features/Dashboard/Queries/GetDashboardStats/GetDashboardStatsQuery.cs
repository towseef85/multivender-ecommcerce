using ECommerce.Application.Features.Dashboard.Dtos;
using Mediator;

namespace ECommerce.Application.Features.Dashboard.Queries.GetDashboardStats;

public sealed record GetDashboardStatsQuery : IQuery<DashboardStatsDto>;
