using ECommerce.Application.Common.Extensions;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Features.Orders.Dtos;
using ECommerce.Application.Features.Orders.Mappings;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Orders.Queries.GetPagedOrders;

public sealed class GetPagedOrdersHandler : IQueryHandler<GetPagedOrdersQuery, PagedResult<OrderDto>>
{
    private readonly IAppDbContext _context;

    public GetPagedOrdersHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<PagedResult<OrderDto>> Handle(GetPagedOrdersQuery query, CancellationToken cancellationToken)
    {
        var orders = _context.Orders.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            orders = orders.Where(o =>
                o.OrderNumber.Contains(term) ||
                o.CustomerName.Contains(term) ||
                o.CustomerEmail.Contains(term));
        }

        if (query.OrderStatus.HasValue)
        {
            orders = orders.Where(o => o.OrderStatus == query.OrderStatus.Value);
        }

        if (query.PaymentStatus.HasValue)
        {
            orders = orders.Where(o => o.PaymentStatus == query.PaymentStatus.Value);
        }

        orders = query.SortDirection == "asc"
            ? orders.OrderBy(o => o.PlacedAt)
            : orders.OrderByDescending(o => o.PlacedAt);

        var page = await orders.Select(o => o.ToDto())
            .ToPagedResultAsync(query.PageNumber ?? 1, query.PageSize ?? 20, cancellationToken);

        return page;
    }
}
