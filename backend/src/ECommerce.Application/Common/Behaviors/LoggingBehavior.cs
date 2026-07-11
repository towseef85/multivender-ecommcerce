using System.Diagnostics;
using ECommerce.Application.Common.Interfaces;
using Mediator;
using Microsoft.Extensions.Logging;

namespace ECommerce.Application.Common.Behaviors;

/// <summary>Logs request name, vendor, user, and elapsed time for every message that flows through the mediator.</summary>
public sealed class LoggingBehavior<TMessage, TResponse> : IPipelineBehavior<TMessage, TResponse>
    where TMessage : IMessage
{
    private readonly ILogger<LoggingBehavior<TMessage, TResponse>> _logger;
    private readonly IVendorProvider _vendorProvider;
    private readonly ICurrentUser _currentUser;

    public LoggingBehavior(
        ILogger<LoggingBehavior<TMessage, TResponse>> logger,
        IVendorProvider vendorProvider,
        ICurrentUser currentUser)
    {
        _logger = logger;
        _vendorProvider = vendorProvider;
        _currentUser = currentUser;
    }

    public async ValueTask<TResponse> Handle(
        TMessage message,
        MessageHandlerDelegate<TMessage, TResponse> next,
        CancellationToken cancellationToken)
    {
        var messageName = typeof(TMessage).Name;
        var stopwatch = Stopwatch.StartNew();

        _logger.LogInformation(
            "Handling {MessageName} for vendor {VendorId} by user {UserId}",
            messageName,
            _vendorProvider.IsResolved ? _vendorProvider.VendorId.ToString() : "(unresolved)",
            _currentUser.UserId ?? "(anonymous)");

        try
        {
            return await next(message, cancellationToken);
        }
        finally
        {
            stopwatch.Stop();
            _logger.LogInformation(
                "Handled {MessageName} in {ElapsedMilliseconds}ms",
                messageName,
                stopwatch.ElapsedMilliseconds);
        }
    }
}
