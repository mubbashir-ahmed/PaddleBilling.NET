using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of payment method used for this payment attempt.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<TransactionPaymentMethodType>))]
public enum TransactionPaymentMethodType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Alipay, popular in China.</summary>
    [JsonStringEnumMemberName("alipay")]
    Alipay,

    /// <summary>Apple Pay on a supported Apple device.</summary>
    [JsonStringEnumMemberName("apple_pay")]
    ApplePay,

    /// <summary>Bancontact, popular in Belgium.</summary>
    [JsonStringEnumMemberName("bancontact")]
    Bancontact,

    /// <summary>BLIK, a popular payment method in Poland.</summary>
    [JsonStringEnumMemberName("blik")]
    Blik,

    /// <summary>Credit or debit card.</summary>
    [JsonStringEnumMemberName("card")]
    Card,

    /// <summary>Google Pay on a supported Android device, Chromebook, or Google Chrome browser.</summary>
    [JsonStringEnumMemberName("google_pay")]
    GooglePay,

    /// <summary>iDEAL, popular in the Netherlands.</summary>
    [JsonStringEnumMemberName("ideal")]
    Ideal,

    /// <summary>Kakao Pay, a popular payment method in Korea.</summary>
    [JsonStringEnumMemberName("kakao_pay")]
    KakaoPay,

    /// <summary>Multi-step Korean payment method workflow, which includes multiple payment options for the Korean market. Deprecated - use south_korea_local_card, kakao_pay, naver_pay, payco, or samsung_pay instead.</summary>
    [JsonStringEnumMemberName("korea_local")]
    KoreaLocal,

    /// <summary>Korean local credit or debit card.</summary>
    [JsonStringEnumMemberName("south_korea_local_card")]
    SouthKoreaLocalCard,

    /// <summary>MB WAY, a popular payment method in Portugal.</summary>
    [JsonStringEnumMemberName("mb_way")]
    MbWay,

    /// <summary>Naver Pay, a popular payment method in Korea.</summary>
    [JsonStringEnumMemberName("naver_pay")]
    NaverPay,

    /// <summary>Payment recorded offline.</summary>
    [JsonStringEnumMemberName("offline")]
    Offline,

    /// <summary>Payco, a popular payment method in Korea.</summary>
    [JsonStringEnumMemberName("payco")]
    Payco,

    /// <summary>PayPal.</summary>
    [JsonStringEnumMemberName("paypal")]
    Paypal,

    /// <summary>Pix, popular in Brazil. Available in early access.</summary>
    [JsonStringEnumMemberName("pix")]
    Pix,

    /// <summary>Samsung Pay, a popular payment method in Korea.</summary>
    [JsonStringEnumMemberName("samsung_pay")]
    SamsungPay,

    /// <summary>Payment method not known.</summary>
    [JsonStringEnumMemberName("unknown")]
    Unknown,

    /// <summary>Unified Payments Interface (UPI), popular in India. Available in early access.</summary>
    [JsonStringEnumMemberName("upi")]
    Upi,

    /// <summary>WeChat Pay, a popular payment method in China.</summary>
    [JsonStringEnumMemberName("wechat_pay")]
    WechatPay,

    /// <summary>Wire transfer, sometimes called bank transfer.</summary>
    [JsonStringEnumMemberName("wire_transfer")]
    WireTransfer,
}
