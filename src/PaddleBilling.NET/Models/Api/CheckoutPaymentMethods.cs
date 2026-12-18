namespace PaddleBilling.NET.Models;

/// <summary>Settings for each supported payment method. Every supported payment method is always present; new payment methods appear as new keys when Paddle adds them.</summary>
public sealed class CheckoutPaymentMethods
{
    /// <summary>Settings for the Alipay payment method.</summary>
    public CheckoutPaymentMethodSetting? Alipay { get; set; }

    /// <summary>Settings for the Apple Pay payment method.</summary>
    public CheckoutPaymentMethodSetting? ApplePay { get; set; }

    /// <summary>Settings for the Bancontact payment method.</summary>
    public CheckoutPaymentMethodSetting? Bancontact { get; set; }

    /// <summary>Settings for the BLIK payment method.</summary>
    public CheckoutPaymentMethodSetting? Blik { get; set; }

    /// <summary>Settings for the card payment method.</summary>
    public CheckoutPaymentMethodSetting? Card { get; set; }

    /// <summary>Settings for the Google Pay payment method.</summary>
    public CheckoutPaymentMethodSetting? GooglePay { get; set; }

    /// <summary>Settings for the iDEAL payment method.</summary>
    public CheckoutPaymentMethodSetting? Ideal { get; set; }

    /// <summary>Settings for the KakaoPay payment method.</summary>
    public CheckoutPaymentMethodSetting? KakaoPay { get; set; }

    /// <summary>Settings for the MB WAY payment method.</summary>
    public CheckoutPaymentMethodSetting? MbWay { get; set; }

    /// <summary>Settings for the Naver Pay payment method.</summary>
    public CheckoutPaymentMethodSetting? NaverPay { get; set; }

    /// <summary>Settings for the Payco payment method.</summary>
    public CheckoutPaymentMethodSetting? Payco { get; set; }

    /// <summary>Settings for the PayPal payment method.</summary>
    public CheckoutPaymentMethodSetting? Paypal { get; set; }

    /// <summary>Settings for the Pix payment method.</summary>
    public CheckoutPaymentMethodSetting? Pix { get; set; }

    /// <summary>Settings for the Samsung Pay payment method.</summary>
    public CheckoutPaymentMethodSetting? SamsungPay { get; set; }

    /// <summary>Settings for the South Korea local card payment method.</summary>
    public CheckoutPaymentMethodSetting? SouthKoreaLocalCard { get; set; }

    /// <summary>Settings for the UPI payment method.</summary>
    public CheckoutPaymentMethodSetting? Upi { get; set; }

    /// <summary>Settings for the WeChat Pay payment method.</summary>
    public CheckoutPaymentMethodSetting? WechatPay { get; set; }
}
