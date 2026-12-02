using PaddleBilling.NET.Models;

namespace PaddleBilling.NET.Models.Requests;

/// <summary>Query parameters for <c>GET /adjustments</c>.</summary>
public sealed class ListAdjustmentsQuery : PaddleBillingQuery, ICursorQuery
{
    /// <summary>Return only the IDs specified. Use a comma-separated list to get multiple entities.</summary>
    public IReadOnlyList<string>? Id { get; set; }

    /// <summary>Return entities after the specified Paddle ID when working with paginated endpoints. Used in the meta.pagination.next URL in responses for list operations.</summary>
    public string? After { get; set; }

    /// <summary>Return entities for the specified action. Use a comma-separated list to specify multiple action values.</summary>
    public IReadOnlyList<AdjustmentAction>? Action { get; set; }

    /// <summary>Return entities related to the specified customer. Use a comma-separated list to specify multiple customer IDs.</summary>
    public IReadOnlyList<string>? CustomerId { get; set; }

    /// <summary>Order returned entities by the specified field and direction ([ASC] or [DESC]). For example, ?order_by=id[ASC]. Valid fields for ordering: id.</summary>
    public string? OrderBy { get; set; }

    /// <summary>Set how many entities are returned per page. Paddle returns the maximum number of results if a number greater than the maximum is requested. Check meta.pagination.per_page in the response to see how many were returned. Default: 10; Maximum: 50.</summary>
    public int? PerPage { get; set; }

    /// <summary>Return entities that match the specified status. Use a comma-separated list to specify multiple status values.</summary>
    public IReadOnlyList<AdjustmentStatus>? Status { get; set; }

    /// <summary>Return entities related to the specified subscription. Use a comma-separated list to specify multiple subscription IDs.</summary>
    public IReadOnlyList<string>? SubscriptionId { get; set; }

    /// <summary>Return entities related to the specified transaction. Use a comma-separated list to specify multiple transaction IDs.</summary>
    public IReadOnlyList<string>? TransactionId { get; set; }

    /// <summary>Set to true to skip the count query on list operations. When set, meta.pagination.estimated_total returns -1 instead of an exact count.</summary>
    public string? SkipCount { get; set; }

    /// <inheritdoc />
    protected override void WriteCore(QueryStringBuilder builder)
    {
        builder.AddList("id", Id);
        builder.Add("after", After);
        builder.AddEnumList("action", Action);
        builder.AddList("customer_id", CustomerId);
        builder.Add("order_by", OrderBy);
        builder.Add("per_page", PerPage);
        builder.AddEnumList("status", Status);
        builder.AddList("subscription_id", SubscriptionId);
        builder.AddList("transaction_id", TransactionId);
    }

    /// <inheritdoc />
    protected override void ApplyHeadersCore(HttpRequestMessage request)
    {
        if (!string.IsNullOrEmpty(SkipCount)) request.Headers.TryAddWithoutValidation("Skip-Count", SkipCount);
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
