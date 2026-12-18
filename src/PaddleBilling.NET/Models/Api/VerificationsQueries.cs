using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /verifications</c>.</summary>
/// <remarks>
/// <para><see cref="PaddleBillingListQuery.OrderBy"/>: Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, ?order_by=id[ASC]. Valid fields for ordering: id.</para>
/// <para><see cref="PaddleBillingListQuery.PerPage"/>: Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 50; Maximum: 200.</para>
/// </remarks>
public sealed class ListVerificationsQuery : PaddleBillingListQuery
{
    /// <summary>Return only the IDs specified. Use a comma-separated list to get multiple entities.</summary>
    public IReadOnlyList<string>? Id { get; set; }

    /// <summary>Filter verifications by type. If omitted, verifications of all types are returned.</summary>
    public VerificationType? VerificationType { get; set; }

    /// <inheritdoc />
    protected override void WriteFilters(QueryStringBuilder builder)
    {
        builder.AddList("id", Id);
        builder.AddEnum("verification_type", VerificationType);
    }
}
