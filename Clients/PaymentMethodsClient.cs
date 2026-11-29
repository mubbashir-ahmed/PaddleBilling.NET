using PaddleBilling.NET.Clients.Base;
using PaddleBilling.NET.Http;
using PaddleBilling.NET.Interfaces.Clients;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Clients;

/// <inheritdoc cref="IPaymentMethodsClient"/>
public sealed class PaymentMethodsClient : ApiClientBase, IPaymentMethodsClient
{
    /// <summary>Initializes a new instance of the <see cref="PaymentMethodsClient"/> class.</summary>
    public PaymentMethodsClient(HttpClient httpClient)
        : base(httpClient)
    {
    }

    /// <inheritdoc />
    public Task<PaddleBillingListResponse<CustomerPaymentMethod>> ListCustomerPaymentMethodsAsync(string customerId, ListCustomerPaymentMethodsQuery? query = null, CancellationToken cancellationToken = default)
    {
        if (customerId is null) throw new ArgumentNullException(nameof(customerId));

        var path = ApiEndpoints.ListCustomerPaymentMethods;
        path = path.Replace("{customer_id}", Uri.EscapeDataString(customerId));

        return GetListAsync<CustomerPaymentMethod>(path, query, cancellationToken);
    }

    /// <inheritdoc />
    public Task<PaddleBillingResponse<CustomerPaymentMethod>> GetCustomerPaymentMethodAsync(string customerId, string paymentMethodId, CancellationToken cancellationToken = default)
    {
        if (customerId is null) throw new ArgumentNullException(nameof(customerId));
        if (paymentMethodId is null) throw new ArgumentNullException(nameof(paymentMethodId));

        var path = ApiEndpoints.GetCustomerPaymentMethod;
        path = path.Replace("{customer_id}", Uri.EscapeDataString(customerId));
        path = path.Replace("{payment_method_id}", Uri.EscapeDataString(paymentMethodId));

        return GetAsync<CustomerPaymentMethod>(path, null, cancellationToken);
    }

    /// <inheritdoc />
    public Task DeleteCustomerPaymentMethodAsync(string customerId, string paymentMethodId, CancellationToken cancellationToken = default)
    {
        if (customerId is null) throw new ArgumentNullException(nameof(customerId));
        if (paymentMethodId is null) throw new ArgumentNullException(nameof(paymentMethodId));

        var path = ApiEndpoints.DeleteCustomerPaymentMethod;
        path = path.Replace("{customer_id}", Uri.EscapeDataString(customerId));
        path = path.Replace("{payment_method_id}", Uri.EscapeDataString(paymentMethodId));

        return DeleteNoContentAsync(path, null, cancellationToken);
    }
}
