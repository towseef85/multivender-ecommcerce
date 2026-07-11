using ECommerce.Application.Common.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Common.Extensions;

public static class QueryableExtensions
{
    /// <summary>
    /// Executes <paramref name="query"/> (already filtered, sorted, and projected to <typeparamref name="T"/>)
    /// as a single paged result. Never returns an unbounded list.
    /// </summary>
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return PagedResult<T>.Create(items, pageNumber, pageSize, totalCount);
    }
}
