using System.Text.Json;
using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Payment methods to update, keyed by payment method. Send only the payment methods that you want to change. Payment methods that you omit keep their current value.</summary>
public sealed class CheckoutPaymentMethodsUpdate
{
    /// <summary>Settings to update for the Alipay payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? Alipay { get; set; }

    /// <summary>Settings to update for the Apple Pay payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? ApplePay { get; set; }

    /// <summary>Settings to update for the Bancontact payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? Bancontact { get; set; }

    /// <summary>Settings to update for the BLIK payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? Blik { get; set; }

    /// <summary>Settings to update for the card payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? Card { get; set; }

    /// <summary>Settings to update for the Google Pay payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? GooglePay { get; set; }

    /// <summary>Settings to update for the iDEAL payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? Ideal { get; set; }

    /// <summary>Settings to update for the KakaoPay payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? KakaoPay { get; set; }

    /// <summary>Settings to update for the MB WAY payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? MbWay { get; set; }

    /// <summary>Settings to update for the Naver Pay payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? NaverPay { get; set; }

    /// <summary>Settings to update for the Payco payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? Payco { get; set; }

    /// <summary>Settings to update for the PayPal payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? Paypal { get; set; }

    /// <summary>Settings to update for the Pix payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? Pix { get; set; }

    /// <summary>Settings to update for the Samsung Pay payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? SamsungPay { get; set; }

    /// <summary>Settings to update for the South Korea local card payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? SouthKoreaLocalCard { get; set; }

    /// <summary>Settings to update for the UPI payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? Upi { get; set; }

    /// <summary>Settings to update for the WeChat Pay payment method.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Optional<CheckoutPaymentMethodSettingUpdate>? WechatPay { get; set; }
}
