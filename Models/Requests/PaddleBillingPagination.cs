using System.Runtime.CompilerServices;
using PaddleBilling.NET.Models.Common;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>
/// Follows Paddle's cursor pagination. Most callers use the <c>ListAll…Async</c> extension methods
/// on each client instead of calling this directly.
/// </summary>
public static class PaddleBillingPagination
{
    /// <summary>
    /// Requests pages until Paddle reports there are no more, yielding every entity in order.
    /// Pages are fetched lazily as you enumerate, so stopping early stops the requests.
    /// </summary>
    /// <typeparam name="T">The entity type.</typeparam>
    /// <typeparam name="TQuery">The list query type.</typeparam>
    /// <param name="fetchPage">Fetches one page for a query.</param>
    /// <param name="query">Filters for every page. It is copied, never modified. Its <c>After</c> sets where to start.</param>
    /// <param name="cancellationToken">A token that can cancel the requests.</param>
    public static async IAsyncEnumerable<T> ListAllAsync<T, TQuery>(
        Func<TQuery, CancellationToken, Task<PaddleBillingListResponse<T>>> fetchPage,
        TQuery? query,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
        where TQuery : PaddleBillingQuery, ICursorQuery, new()
    {
        if (fetchPage is null)
        {
            throw new ArgumentNullException(nameof(fetchPage));
        }

        var page = query is null ? new TQuery() : (TQuery)query.Copy();
        while (true)
        {
            var response = await fetchPage(page, cancellationToken).ConfigureAwait(false);
            foreach (var item in response.Data)
            {
                yield return item;
            }

            var cursor = response.NextCursor;
            if (!response.HasMore || cursor is null || cursor == page.After)
            {
                yield break;
            }

            page = (TQuery)page.Copy();
            page.After = cursor;
        }
    }
}
