using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Features.Orders.Dtos;
using ECommerce.Application.Features.Orders.Mappings;
using ECommerce.Domain.Entities.Sales;
using ECommerce.Domain.Exceptions;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Features.Orders.Commands.UpdateOrderStatus;

public sealed class UpdateOrderStatusHandler : ICommandHandler<UpdateOrderStatusCommand, OrderDto>
{
    private readonly IAppDbContext _context;
    private readonly IDateTime _dateTime;

    public UpdateOrderStatusHandler(IAppDbContext context, IDateTime dateTime)
    {
        _context = context;
        _dateTime = dateTime;
    }

    public async ValueTask<OrderDto> Handle(UpdateOrderStatusCommand command, CancellationToken cancellationToken)
    {
        var order = await _context.Orders.FirstOrDefaultAsync(o => o.Id == command.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Order), command.Id);

        if (order.OrderStatus == command.NewStatus)
        {
            throw new ConflictException($"Order is already in status '{order.OrderStatus}'.");
        }

        var previousStatus = order.OrderStatus;
        order.OrderStatus = command.NewStatus;

        if (command.NewStatus == Domain.Enums.OrderStatus.Cancelled)
        {
            order.CancelledAt = _dateTime.UtcNow;
            order.CancellationReason = command.Note;
        }

        _context.OrderStatusHistories.Add(new OrderStatusHistory
        {
            OrderId = order.Id,
            FromStatus = previousStatus,
            ToStatus = command.NewStatus,
            Note = command.Note,
            ChangedAt = _dateTime.UtcNow,
        });

        await _context.SaveChangesAsync(cancellationToken);

        return order.ToDto();
    }
}
