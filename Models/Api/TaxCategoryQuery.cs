using System.Text.Json.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>TaxCategoryQuery.</summary>
[JsonConverter(typeof(JsonStringEnumConverter<TaxCategoryQuery>))]
public enum TaxCategoryQuery
{
    /// <summary>Return entities with the tax category of digital-goods. Non-customizable digital files or media (not software) acquired with an up front payment that can be accessed without any physical product being delivered.</summary>
    [JsonStringEnumMemberName("digital-goods")]
    DigitalGoods,

    /// <summary>Return entities with the tax category of ebooks. Digital books and educational material which is sold with permanent rights for use by the customer.</summary>
    [JsonStringEnumMemberName("ebooks")]
    Ebooks,

    /// <summary>Return entities with the tax category of implementation-services. Remote configuration, set-up, and integrating software on behalf of a customer.</summary>
    [JsonStringEnumMemberName("implementation-services")]
    ImplementationServices,

    /// <summary>Return entities with the tax category of professional-services. Services that involve the application of your expertise and specialized knowledge of a software product.</summary>
    [JsonStringEnumMemberName("professional-services")]
    ProfessionalServices,

    /// <summary>Return entities with the tax category of saas. Products that allow users to connect to and use online or cloud-based applications over the Internet.</summary>
    [JsonStringEnumMemberName("saas")]
    Saas,

    /// <summary>Return entities with the tax category of software-programming-services. Services that can be used to customize and white label software products.</summary>
    [JsonStringEnumMemberName("software-programming-services")]
    SoftwareProgrammingServices,

    /// <summary>Return entities with the tax category of standard. Software products that are pre-written and can be downloaded and installed onto a local device.</summary>
    [JsonStringEnumMemberName("standard")]
    Standard,

    /// <summary>Return entities with the tax category of training-services. Training and education services related to software products.</summary>
    [JsonStringEnumMemberName("training-services")]
    TrainingServices,

    /// <summary>Return entities with the tax category of website-hosting. Cloud storage service for personal or corporate information, assets, or intellectual property.</summary>
    [JsonStringEnumMemberName("website-hosting")]
    WebsiteHosting,
}
