using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of payment method saved.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<CustomerPaymentMethodType>))]
public enum CustomerPaymentMethodType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Alipay, popular in China.</summary>
    [JsonStringEnumMemberName("alipay")]
    Alipay,

    /// <summary>Apple Pay on a supported Apple device.</summary>
    [JsonStringEnumMemberName("apple_pay")]
    ApplePay,

    /// <summary>BLIK, a popular payment method in Poland.</summary>
    [JsonStringEnumMemberName("blik")]
    Blik,

    /// <summary>Credit or debit card.</summary>
    [JsonStringEnumMemberName("card")]
    Card,

    /// <summary>Google Pay on a supported Android device, Chromebook, or Google Chrome browser.</summary>
    [JsonStringEnumMemberName("google_pay")]
    GooglePay,

    /// <summary>Kakao Pay, a popular payment method in South Korea.</summary>
    [JsonStringEnumMemberName("kakao_pay")]
    KakaoPay,

    /// <summary>Korean payment methods, which includes over 20 payment options for the Korean market. Check underlying_payment_method.korea_local for information about the Korean payment method used to pay. Deprecated - use south_korea_local_card, kakao_pay, naver_pay, payco, or samsung_pay instead.</summary>
    [JsonStringEnumMemberName("korea_local")]
    KoreaLocal,

    /// <summary>Korean local credit or debit card.</summary>
    [JsonStringEnumMemberName("south_korea_local_card")]
    SouthKoreaLocalCard,

    /// <summary>MB WAY, a popular payment method in Portugal.</summary>
    [JsonStringEnumMemberName("mb_way")]
    MbWay,

    /// <summary>Naver Pay, a popular payment method in South Korea.</summary>
    [JsonStringEnumMemberName("naver_pay")]
    NaverPay,

    /// <summary>Payco, a popular payment method in South Korea.</summary>
    [JsonStringEnumMemberName("payco")]
    Payco,

    /// <summary>PayPal.</summary>
    [JsonStringEnumMemberName("paypal")]
    Paypal,

    /// <summary>Pix, popular in Brazil.</summary>
    [JsonStringEnumMemberName("pix")]
    Pix,

    /// <summary>Samsung Pay, a popular payment method in South Korea.</summary>
    [JsonStringEnumMemberName("samsung_pay")]
    SamsungPay,

    /// <summary>Unified Payments Interface (UPI), popular in India.</summary>
    [JsonStringEnumMemberName("upi")]
    Upi,

    /// <summary>WeChat Pay, a popular payment method in China.</summary>
    [JsonStringEnumMemberName("wechat_pay")]
    WechatPay,
}
