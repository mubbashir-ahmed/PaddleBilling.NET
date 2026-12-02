namespace PaddleBilling.NET.Models.Requests;

/// <summary>
/// Base type for generated operation query objects. Null properties are omitted.
/// </summary>
public class PaddleBillingQuery
{
    /// <summary>Writes query parameters onto <paramref name="builder"/>.</summary>
    public void Write(QueryStringBuilder builder) => WriteCore(builder);

    /// <summary>The query string, including the leading <c>?</c>, or empty.</summary>
    public string ToQueryString()
    {
        var builder = new QueryStringBuilder();
        WriteCore(builder);
        return builder.ToString();
    }

    /// <summary>Applies header parameters, such as <c>Skip-Count</c>, to the outgoing request.</summary>
    public void ApplyHeaders(HttpRequestMessage request) => ApplyHeadersCore(request);

    /// <summary>A shallow copy, so paging can set the cursor without changing the caller's query.</summary>
    internal PaddleBillingQuery Copy() => (PaddleBillingQuery)MemberwiseClone();

    /// <summary>Override to append query parameters.</summary>
    protected virtual void WriteCore(QueryStringBuilder builder)
    {
    }

    /// <summary>Override to set header parameters.</summary>
    protected virtual void ApplyHeadersCore(HttpRequestMessage request)
    {
    }
}
