namespace ECommerce.Application.Common.Models;

/// <summary>
/// Common paging/search/sort parameters shared by every "get paged list" query. All properties are
/// nullable — ASP.NET Core's <c>[AsParameters]</c> binding treats a non-nullable value-type property
/// as a REQUIRED query string parameter. Handlers apply defaults via <c>?? 1</c> / <c>?? 20</c>.
/// </summary>
public abstract record PagedQueryBase
{
    public int? PageNumber { get; init; }

    public int? PageSize { get; init; }

    public string? Search { get; init; }

    public string? SortBy { get; init; }

    public string? SortDirection { get; init; }
}
