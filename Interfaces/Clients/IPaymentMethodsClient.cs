using PaddleBilling.NET.Interfaces.Clients.Base;
using PaddleBilling.NET.Models;
using PaddleBilling.NET.Models.Common;
using PaddleBilling.NET.Models.Requests;

namespace PaddleBilling.NET.Interfaces.Clients;

/// <summary>Calls the Paddle Billing payment methods endpoints. Each method names the operation and path it sends.</summary>
public interface IPaymentMethodsClient : IApiClient
{
    /// <summary>List payment methods for a customer. <c>GET /customers/{customer_id}/payment-methods</c>.</summary>
    /// <param name="customerId">Paddle ID of the customer entity to work with.</param>
    /// <param name="query">Optional query and header parameters.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingListResponse<CustomerPaymentMethod>> ListCustomerPaymentMethodsAsync(string customerId, ListCustomerPaymentMethodsQuery? query = null, CancellationToken cancellationToken = default);

    /// <summary>Get a payment method for a customer. <c>GET /customers/{customer_id}/payment-methods/{payment_method_id}</c>.</summary>
    /// <param name="customerId">Paddle ID of the customer entity to work with.</param>
    /// <param name="paymentMethodId">Paddle ID of the payment method entity to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task<PaddleBillingResponse<CustomerPaymentMethod>> GetCustomerPaymentMethodAsync(string customerId, string paymentMethodId, CancellationToken cancellationToken = default);

    /// <summary>Delete a payment method for a customer. <c>DELETE /customers/{customer_id}/payment-methods/{payment_method_id}</c>.</summary>
    /// <param name="customerId">Paddle ID of the customer entity to work with.</param>
    /// <param name="paymentMethodId">Paddle ID of the payment method entity to work with.</param>
    /// <param name="cancellationToken">A token that can cancel the request.</param>
    Task DeleteCustomerPaymentMethodAsync(string customerId, string paymentMethodId, CancellationToken cancellationToken = default);
}
