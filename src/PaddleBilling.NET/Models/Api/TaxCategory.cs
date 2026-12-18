using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Tax category for this product. Used for charging the correct rate of tax. Selected tax category must be enabled on your Paddle account.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<TaxCategory>))]
public enum TaxCategory
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Non-customizable digital files or media (not software) acquired with an up front payment that can be accessed without any physical product being delivered.</summary>
    [JsonStringEnumMemberName("digital-goods")]
    DigitalGoods,

    /// <summary>Digital books and educational material which is sold with permanent rights for use by the customer.</summary>
    [JsonStringEnumMemberName("ebooks")]
    Ebooks,

    /// <summary>Remote configuration, set-up, and integrating software on behalf of a customer.</summary>
    [JsonStringEnumMemberName("implementation-services")]
    ImplementationServices,

    /// <summary>Services that involve the application of your expertise and specialized knowledge of a software product.</summary>
    [JsonStringEnumMemberName("professional-services")]
    ProfessionalServices,

    /// <summary>Products that allow users to connect to and use online or cloud-based applications over the Internet.</summary>
    [JsonStringEnumMemberName("saas")]
    Saas,

    /// <summary>Services that can be used to customize and white label software products.</summary>
    [JsonStringEnumMemberName("software-programming-services")]
    SoftwareProgrammingServices,

    /// <summary>Software products that are pre-written and can be downloaded and installed onto a local device.</summary>
    [JsonStringEnumMemberName("standard")]
    Standard,

    /// <summary>Training and education services related to software products.</summary>
    [JsonStringEnumMemberName("training-services")]
    TrainingServices,

    /// <summary>Cloud storage service for personal or corporate information, assets, or intellectual property.</summary>
    [JsonStringEnumMemberName("website-hosting")]
    WebsiteHosting,
}
