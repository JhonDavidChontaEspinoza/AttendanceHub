using Microsoft.EntityFrameworkCore;

namespace SystemAcApi.Common.Api;

public sealed record PagedResult<T>(int Page, int PageSize, int Total, IReadOnlyCollection<T> Items);

public static class PagingExtensions
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 200);
        var total = await query.CountAsync(ct);
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(ct);
        return new PagedResult<T>(page, pageSize, total, items);
    }
}
