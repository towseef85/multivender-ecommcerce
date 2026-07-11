using ECommerce.Application.Common.Interfaces;

namespace ECommerce.Infrastructure.Services;

public sealed class SystemDateTime : IDateTime
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}
