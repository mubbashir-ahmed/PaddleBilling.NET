using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /adjustments</c>.</summary>
/// <remarks>
/// <para><see cref="PaddleBillingListQuery.OrderBy"/>: Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, ?order_by=id[ASC]. Valid fields for ordering: id.</para>
/// <para><see cref="PaddleBillingListQuery.PerPage"/>: Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 10; Maximum: 50.</para>
/// </remarks>
public sealed class ListAdjustmentsQuery : PaddleBillingListQuery
{
    /// <summary>Return only the IDs specified. Use a comma-separated list to get multiple entities.</summary>
    public IReadOnlyList<string>? Id { get; set; }

    /// <summary>Return entities for the specified action. Use a comma-separated list to specify multiple action values.</summary>
    public IReadOnlyList<AdjustmentAction>? Action { get; set; }

    /// <summary>Return entities related to the specified customer. Use a comma-separated list to specify multiple customer IDs.</summary>
    public IReadOnlyList<string>? CustomerId { get; set; }

    /// <summary>Return entities that match the specified status. Use a comma-separated list to specify multiple status values.</summary>
    public IReadOnlyList<AdjustmentStatus>? Status { get; set; }

    /// <summary>Return entities related to the specified subscription. Use a comma-separated list to specify multiple subscription IDs.</summary>
    public IReadOnlyList<string>? SubscriptionId { get; set; }

    /// <summary>Return entities related to the specified transaction. Use a comma-separated list to specify multiple transaction IDs.</summary>
    public IReadOnlyList<string>? TransactionId { get; set; }

    /// <inheritdoc />
    protected override void WriteFilters(QueryStringBuilder builder)
    {
        builder.AddList("id", Id);
        builder.AddEnumList("action", Action);
        builder.AddList("customer_id", CustomerId);
        builder.AddEnumList("status", Status);
        builder.AddList("subscription_id", SubscriptionId);
        builder.AddList("transaction_id", TransactionId);
    }
}

/// <summary>Query parameters for <c>GET /adjustments/{adjustment_id}/credit-note</c>.</summary>
public sealed class GetAdjustmentCreditNoteQuery : PaddleBillingQuery
{
    /// <summary>Determine whether the generated URL should download the PDF as an attachment saved locally, or open it inline in the browser. Default: attachment.</summary>
    public Disposition? Disposition { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddEnum("disposition", Disposition);
    }
}
