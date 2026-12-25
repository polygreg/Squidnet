using Microsoft.EntityFrameworkCore;

namespace Squidnet.Web.Infrastructure;

/// <summary>One page of the results of a query.</summary>
public record PagedList<T>(IReadOnlyList<T> Items, int PageNumber, int TotalPages, int TotalCount);

/// <summary>Adds paging to queries.</summary>
public static class PagedListExtensions
{
    /// <summary>
    /// Runs the query and gets one page of results. The query must have a fixed sort order.
    /// A page number that is out of range changes to the nearest page.
    /// </summary>
    public static async Task<PagedList<T>> ToPagedListAsync<T>(
        this IQueryable<T> query, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        pageNumber = Math.Clamp(pageNumber, 1, totalPages);

        var items = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedList<T>(items, pageNumber, totalPages, totalCount);
    }
}
