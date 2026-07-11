using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Orders.Dtos;
using ECommerce.Application.Features.Orders.Mappings;
using ECommerce.Domain.Entities.Sales;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Orders.Queries.GetOrderById;

public sealed class GetOrderByIdHandler : IQueryHandler<GetOrderByIdQuery, OrderDetailDto>
{
    private readonly IAppDbContext _context;

    public GetOrderByIdHandler(IAppDbContext context)
    {
        _context = context;
    }

    public async ValueTask<OrderDetailDto> Handle(GetOrderByIdQuery query, CancellationToken cancellationToken)
    {
        var order = await _context.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .Include(o => o.StatusHistory)
            .FirstOrDefaultAsync(o => o.Id == query.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Order), query.Id);

        return order.ToDetailDto();
    }
}
