using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Type of Korean payment method used to pay. Deprecated - use top-level type objects instead.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<KoreaLocalUnderlyingPaymentMethodType>))]
public enum KoreaLocalUnderlyingPaymentMethodType
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>BC Card (BCard), a kind of card issued in Korea. (비씨카드)</summary>
    [JsonStringEnumMemberName("bc")]
    Bc,

    /// <summary>Card issued by Citi Bank in Korea. (한국씨티은행)</summary>
    [JsonStringEnumMemberName("citi")]
    Citi,

    /// <summary>Card issued by Hana Bank in Korea. (하나카드)</summary>
    [JsonStringEnumMemberName("hana")]
    Hana,

    /// <summary>Hyundai Card, a credit card issued by Hyundai in Korea. (현대카드)</summary>
    [JsonStringEnumMemberName("hyundai")]
    Hyundai,

    /// <summary>Card issued by Jeju Bank in Korea. (제주은행)</summary>
    [JsonStringEnumMemberName("jeju")]
    Jeju,

    /// <summary>Card issued by Jeonbuk Bank in Korea. (전북은행)</summary>
    [JsonStringEnumMemberName("jeonbuk")]
    Jeonbuk,

    /// <summary>Card issued by Kakaobank in Korea. (주식회사 카카오뱅크)</summary>
    [JsonStringEnumMemberName("kakaobank")]
    Kakaobank,

    /// <summary>KakaoPay digital wallet, popular in Korea. (카카오페이) Deprecated - use type.kakao_pay instead.</summary>
    [JsonStringEnumMemberName("kakaopay")]
    Kakaopay,

    /// <summary>Card issued by K Bank in Korea. (케이뱅크)</summary>
    [JsonStringEnumMemberName("kbank")]
    Kbank,

    /// <summary>Card issued by KDB Bank in Korea. (한국산업은행)</summary>
    [JsonStringEnumMemberName("kdbbank")]
    Kdbbank,

    /// <summary>Card issued by Kookmin Bank in Korea. (국민은행)</summary>
    [JsonStringEnumMemberName("kookmin")]
    Kookmin,

    /// <summary>Card issued by Kwangju Bank in Korea. (광주은행)</summary>
    [JsonStringEnumMemberName("kwangju")]
    Kwangju,

    /// <summary>Lotte Card, a credit card issued by the Lotte Corporation in Korea. (롯데카드)</summary>
    [JsonStringEnumMemberName("lotte")]
    Lotte,

    /// <summary>Card issued by MG Community Credit Cooperatives (KFCC) in Korea. (MG새마을금고)</summary>
    [JsonStringEnumMemberName("mg")]
    Mg,

    /// <summary>Card issued by Naver Pay in Korea. (네이버 페이) Deprecated - use type.naver_pay instead.</summary>
    [JsonStringEnumMemberName("naverpaycard")]
    Naverpaycard,

    /// <summary>Naver Pay digital wallet, popular in Korea. (네이버 페이) Deprecated - use type.naver_pay instead.</summary>
    [JsonStringEnumMemberName("naverpaypoint")]
    Naverpaypoint,

    /// <summary>NH Card, a card issued by Nonghyup Bank in Korea. (NH농협은행)</summary>
    [JsonStringEnumMemberName("nh")]
    Nh,

    /// <summary>PayCo digital wallet, popular in Korea. (페이코) Deprecated - use type.payco instead.</summary>
    [JsonStringEnumMemberName("payco")]
    Payco,

    /// <summary>Card issued by Korea Post. (우체국예금보험)</summary>
    [JsonStringEnumMemberName("post")]
    Post,

    /// <summary>Samsung Card, a card issued by Samsung in Korea. (삼성카드)</summary>
    [JsonStringEnumMemberName("samsung")]
    Samsung,

    /// <summary>Samsung Pay digital wallet, popular in Korea. (삼성 월렛) Deprecated - use type.samsung_pay instead.</summary>
    [JsonStringEnumMemberName("samsungpay")]
    Samsungpay,

    /// <summary>Card issued by the Korean Federation of Savings Banks in Korea. (저축은행중앙회)</summary>
    [JsonStringEnumMemberName("savingsbank")]
    Savingsbank,

    /// <summary>Card issued by Shinhan Bank in Korea. (주식회사 신한은행)</summary>
    [JsonStringEnumMemberName("shinhan")]
    Shinhan,

    /// <summary>Card issued by the National Credit Unit Federation of Korea (Shinhyup) in Korea. (신한은행 신협)</summary>
    [JsonStringEnumMemberName("shinhyup")]
    Shinhyup,

    /// <summary>Card issued by the National Federation of Fisheries Cooperation (Suhyup) in Korea. (수협은행)</summary>
    [JsonStringEnumMemberName("suhyup")]
    Suhyup,

    /// <summary>Card issued by Toss Bank in Korea. (토스뱅크)</summary>
    [JsonStringEnumMemberName("tossbank")]
    Tossbank,

    /// <summary>Underlying payment method not recognized.</summary>
    [JsonStringEnumMemberName("unknown")]
    Unknown,

    /// <summary>Card issued by Woori Bank in Korea. (주식회사 우리은행)</summary>
    [JsonStringEnumMemberName("woori")]
    Woori,
}
