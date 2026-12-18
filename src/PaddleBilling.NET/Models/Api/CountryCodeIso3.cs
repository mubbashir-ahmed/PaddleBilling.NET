using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Three-letter code for the country. Typically an ISO 3166-1 alpha-3 code, though Paddle uses a small number of codes that ISO doesn't currently assign.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<CountryCodeIso3>))]
public enum CountryCodeIso3
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Aruba</summary>
    [JsonStringEnumMemberName("ABW")]
    ABW,

    /// <summary>Angola</summary>
    [JsonStringEnumMemberName("AGO")]
    AGO,

    /// <summary>Anguilla</summary>
    [JsonStringEnumMemberName("AIA")]
    AIA,

    /// <summary>Åland Islands</summary>
    [JsonStringEnumMemberName("ALA")]
    ALA,

    /// <summary>Albania</summary>
    [JsonStringEnumMemberName("ALB")]
    ALB,

    /// <summary>Andorra</summary>
    [JsonStringEnumMemberName("AND")]
    AND,

    /// <summary>United Arab Emirates</summary>
    [JsonStringEnumMemberName("ARE")]
    ARE,

    /// <summary>Argentina</summary>
    [JsonStringEnumMemberName("ARG")]
    ARG,

    /// <summary>Armenia</summary>
    [JsonStringEnumMemberName("ARM")]
    ARM,

    /// <summary>American Samoa</summary>
    [JsonStringEnumMemberName("ASM")]
    ASM,

    /// <summary>French Southern and Antarctic Lands</summary>
    [JsonStringEnumMemberName("ATF")]
    ATF,

    /// <summary>Antigua and Barbuda</summary>
    [JsonStringEnumMemberName("ATG")]
    ATG,

    /// <summary>Australia</summary>
    [JsonStringEnumMemberName("AUS")]
    AUS,

    /// <summary>Austria</summary>
    [JsonStringEnumMemberName("AUT")]
    AUT,

    /// <summary>Azerbaijan</summary>
    [JsonStringEnumMemberName("AZE")]
    AZE,

    /// <summary>Burundi</summary>
    [JsonStringEnumMemberName("BDI")]
    BDI,

    /// <summary>Belgium</summary>
    [JsonStringEnumMemberName("BEL")]
    BEL,

    /// <summary>Benin</summary>
    [JsonStringEnumMemberName("BEN")]
    BEN,

    /// <summary>Caribbean Netherlands (Bonaire, Sint Eustatius, and Saba)</summary>
    [JsonStringEnumMemberName("BES")]
    BES,

    /// <summary>Burkina Faso</summary>
    [JsonStringEnumMemberName("BFA")]
    BFA,

    /// <summary>Bangladesh</summary>
    [JsonStringEnumMemberName("BGD")]
    BGD,

    /// <summary>Bulgaria</summary>
    [JsonStringEnumMemberName("BGR")]
    BGR,

    /// <summary>Bahrain</summary>
    [JsonStringEnumMemberName("BHR")]
    BHR,

    /// <summary>Bahamas</summary>
    [JsonStringEnumMemberName("BHS")]
    BHS,

    /// <summary>Bosnia and Herzegovina</summary>
    [JsonStringEnumMemberName("BIH")]
    BIH,

    /// <summary>Saint Barthélemy</summary>
    [JsonStringEnumMemberName("BLM")]
    BLM,

    /// <summary>Belize</summary>
    [JsonStringEnumMemberName("BLZ")]
    BLZ,

    /// <summary>Bermuda</summary>
    [JsonStringEnumMemberName("BMU")]
    BMU,

    /// <summary>Bolivia</summary>
    [JsonStringEnumMemberName("BOL")]
    BOL,

    /// <summary>Brazil</summary>
    [JsonStringEnumMemberName("BRA")]
    BRA,

    /// <summary>Barbados</summary>
    [JsonStringEnumMemberName("BRB")]
    BRB,

    /// <summary>Brunei</summary>
    [JsonStringEnumMemberName("BRN")]
    BRN,

    /// <summary>Bhutan</summary>
    [JsonStringEnumMemberName("BTN")]
    BTN,

    /// <summary>Bouvet Island</summary>
    [JsonStringEnumMemberName("BVT")]
    BVT,

    /// <summary>Botswana</summary>
    [JsonStringEnumMemberName("BWA")]
    BWA,

    /// <summary>Canada</summary>
    [JsonStringEnumMemberName("CAN")]
    CAN,

    /// <summary>Cocos Islands</summary>
    [JsonStringEnumMemberName("CCK")]
    CCK,

    /// <summary>Switzerland</summary>
    [JsonStringEnumMemberName("CHE")]
    CHE,

    /// <summary>Chile</summary>
    [JsonStringEnumMemberName("CHL")]
    CHL,

    /// <summary>China</summary>
    [JsonStringEnumMemberName("CHN")]
    CHN,

    /// <summary>Côte d'Ivoire (Ivory Coast)</summary>
    [JsonStringEnumMemberName("CIV")]
    CIV,

    /// <summary>Cameroon</summary>
    [JsonStringEnumMemberName("CMR")]
    CMR,

    /// <summary>Republic of Congo</summary>
    [JsonStringEnumMemberName("COG")]
    COG,

    /// <summary>Cook Islands</summary>
    [JsonStringEnumMemberName("COK")]
    COK,

    /// <summary>Colombia</summary>
    [JsonStringEnumMemberName("COL")]
    COL,

    /// <summary>Comoros</summary>
    [JsonStringEnumMemberName("COM")]
    COM,

    /// <summary>Cape Verde</summary>
    [JsonStringEnumMemberName("CPV")]
    CPV,

    /// <summary>Costa Rica</summary>
    [JsonStringEnumMemberName("CRI")]
    CRI,

    /// <summary>Curaçao</summary>
    [JsonStringEnumMemberName("CUW")]
    CUW,

    /// <summary>Christmas Island</summary>
    [JsonStringEnumMemberName("CXR")]
    CXR,

    /// <summary>Cayman Islands</summary>
    [JsonStringEnumMemberName("CYM")]
    CYM,

    /// <summary>Cyprus</summary>
    [JsonStringEnumMemberName("CYP")]
    CYP,

    /// <summary>Czechia (Czech Republic)</summary>
    [JsonStringEnumMemberName("CZE")]
    CZE,

    /// <summary>Germany</summary>
    [JsonStringEnumMemberName("DEU")]
    DEU,

    /// <summary>Djibouti</summary>
    [JsonStringEnumMemberName("DJI")]
    DJI,

    /// <summary>Dominica</summary>
    [JsonStringEnumMemberName("DMA")]
    DMA,

    /// <summary>Denmark</summary>
    [JsonStringEnumMemberName("DNK")]
    DNK,

    /// <summary>Dominican Republic</summary>
    [JsonStringEnumMemberName("DOM")]
    DOM,

    /// <summary>Algeria</summary>
    [JsonStringEnumMemberName("DZA")]
    DZA,

    /// <summary>Ecuador</summary>
    [JsonStringEnumMemberName("ECU")]
    ECU,

    /// <summary>Egypt</summary>
    [JsonStringEnumMemberName("EGY")]
    EGY,

    /// <summary>Eritrea</summary>
    [JsonStringEnumMemberName("ERI")]
    ERI,

    /// <summary>Western Sahara</summary>
    [JsonStringEnumMemberName("ESH")]
    ESH,

    /// <summary>Spain</summary>
    [JsonStringEnumMemberName("ESP")]
    ESP,

    /// <summary>Estonia</summary>
    [JsonStringEnumMemberName("EST")]
    EST,

    /// <summary>Ethiopia</summary>
    [JsonStringEnumMemberName("ETH")]
    ETH,

    /// <summary>Finland</summary>
    [JsonStringEnumMemberName("FIN")]
    FIN,

    /// <summary>Fiji</summary>
    [JsonStringEnumMemberName("FJI")]
    FJI,

    /// <summary>Falkland Islands</summary>
    [JsonStringEnumMemberName("FLK")]
    FLK,

    /// <summary>France</summary>
    [JsonStringEnumMemberName("FRA")]
    FRA,

    /// <summary>Faroe Islands</summary>
    [JsonStringEnumMemberName("FRO")]
    FRO,

    /// <summary>Micronesia</summary>
    [JsonStringEnumMemberName("FSM")]
    FSM,

    /// <summary>Gabon</summary>
    [JsonStringEnumMemberName("GAB")]
    GAB,

    /// <summary>United Kingdom</summary>
    [JsonStringEnumMemberName("GBR")]
    GBR,

    /// <summary>Georgia</summary>
    [JsonStringEnumMemberName("GEO")]
    GEO,

    /// <summary>Guernsey</summary>
    [JsonStringEnumMemberName("GGY")]
    GGY,

    /// <summary>Ghana</summary>
    [JsonStringEnumMemberName("GHA")]
    GHA,

    /// <summary>Gibraltar</summary>
    [JsonStringEnumMemberName("GIB")]
    GIB,

    /// <summary>Guinea</summary>
    [JsonStringEnumMemberName("GIN")]
    GIN,

    /// <summary>Guadeloupe</summary>
    [JsonStringEnumMemberName("GLP")]
    GLP,

    /// <summary>Gambia</summary>
    [JsonStringEnumMemberName("GMB")]
    GMB,

    /// <summary>Guinea-Bissau</summary>
    [JsonStringEnumMemberName("GNB")]
    GNB,

    /// <summary>Equatorial Guinea</summary>
    [JsonStringEnumMemberName("GNQ")]
    GNQ,

    /// <summary>Greece</summary>
    [JsonStringEnumMemberName("GRC")]
    GRC,

    /// <summary>Grenada</summary>
    [JsonStringEnumMemberName("GRD")]
    GRD,

    /// <summary>Greenland</summary>
    [JsonStringEnumMemberName("GRL")]
    GRL,

    /// <summary>Guatemala</summary>
    [JsonStringEnumMemberName("GTM")]
    GTM,

    /// <summary>French Guiana</summary>
    [JsonStringEnumMemberName("GUF")]
    GUF,

    /// <summary>Guam</summary>
    [JsonStringEnumMemberName("GUM")]
    GUM,

    /// <summary>Guyana</summary>
    [JsonStringEnumMemberName("GUY")]
    GUY,

    /// <summary>Hong Kong</summary>
    [JsonStringEnumMemberName("HKG")]
    HKG,

    /// <summary>Heard Island and McDonald Islands</summary>
    [JsonStringEnumMemberName("HMD")]
    HMD,

    /// <summary>Honduras</summary>
    [JsonStringEnumMemberName("HND")]
    HND,

    /// <summary>Croatia</summary>
    [JsonStringEnumMemberName("HRV")]
    HRV,

    /// <summary>Hungary</summary>
    [JsonStringEnumMemberName("HUN")]
    HUN,

    /// <summary>Indonesia</summary>
    [JsonStringEnumMemberName("IDN")]
    IDN,

    /// <summary>Isle of Man</summary>
    [JsonStringEnumMemberName("IMN")]
    IMN,

    /// <summary>India</summary>
    [JsonStringEnumMemberName("IND")]
    IND,

    /// <summary>British Indian Ocean Territory</summary>
    [JsonStringEnumMemberName("IOT")]
    IOT,

    /// <summary>Ireland</summary>
    [JsonStringEnumMemberName("IRL")]
    IRL,

    /// <summary>Iraq</summary>
    [JsonStringEnumMemberName("IRQ")]
    IRQ,

    /// <summary>Iceland</summary>
    [JsonStringEnumMemberName("ISL")]
    ISL,

    /// <summary>Israel</summary>
    [JsonStringEnumMemberName("ISR")]
    ISR,

    /// <summary>Italy</summary>
    [JsonStringEnumMemberName("ITA")]
    ITA,

    /// <summary>Jamaica</summary>
    [JsonStringEnumMemberName("JAM")]
    JAM,

    /// <summary>Jersey</summary>
    [JsonStringEnumMemberName("JEY")]
    JEY,

    /// <summary>Jordan</summary>
    [JsonStringEnumMemberName("JOR")]
    JOR,

    /// <summary>Japan</summary>
    [JsonStringEnumMemberName("JPN")]
    JPN,

    /// <summary>Kazakhstan</summary>
    [JsonStringEnumMemberName("KAZ")]
    KAZ,

    /// <summary>Kenya</summary>
    [JsonStringEnumMemberName("KEN")]
    KEN,

    /// <summary>Kyrgyzstan</summary>
    [JsonStringEnumMemberName("KGZ")]
    KGZ,

    /// <summary>Cambodia</summary>
    [JsonStringEnumMemberName("KHM")]
    KHM,

    /// <summary>Kiribati</summary>
    [JsonStringEnumMemberName("KIR")]
    KIR,

    /// <summary>Saint Kitts and Nevis</summary>
    [JsonStringEnumMemberName("KNA")]
    KNA,

    /// <summary>South Korea</summary>
    [JsonStringEnumMemberName("KOR")]
    KOR,

    /// <summary>Kuwait</summary>
    [JsonStringEnumMemberName("KWT")]
    KWT,

    /// <summary>Lao People's Democratic Republic (Laos)</summary>
    [JsonStringEnumMemberName("LAO")]
    LAO,

    /// <summary>Lebanon</summary>
    [JsonStringEnumMemberName("LBN")]
    LBN,

    /// <summary>Liberia</summary>
    [JsonStringEnumMemberName("LBR")]
    LBR,

    /// <summary>Saint Lucia</summary>
    [JsonStringEnumMemberName("LCA")]
    LCA,

    /// <summary>Liechtenstein</summary>
    [JsonStringEnumMemberName("LIE")]
    LIE,

    /// <summary>Sri Lanka</summary>
    [JsonStringEnumMemberName("LKA")]
    LKA,

    /// <summary>Lesotho</summary>
    [JsonStringEnumMemberName("LSO")]
    LSO,

    /// <summary>Lithuania</summary>
    [JsonStringEnumMemberName("LTU")]
    LTU,

    /// <summary>Luxembourg</summary>
    [JsonStringEnumMemberName("LUX")]
    LUX,

    /// <summary>Latvia</summary>
    [JsonStringEnumMemberName("LVA")]
    LVA,

    /// <summary>Macao</summary>
    [JsonStringEnumMemberName("MAC")]
    MAC,

    /// <summary>Saint Martin</summary>
    [JsonStringEnumMemberName("MAF")]
    MAF,

    /// <summary>Morocco</summary>
    [JsonStringEnumMemberName("MAR")]
    MAR,

    /// <summary>Monaco</summary>
    [JsonStringEnumMemberName("MCO")]
    MCO,

    /// <summary>Moldova</summary>
    [JsonStringEnumMemberName("MDA")]
    MDA,

    /// <summary>Madagascar</summary>
    [JsonStringEnumMemberName("MDG")]
    MDG,

    /// <summary>Maldives</summary>
    [JsonStringEnumMemberName("MDV")]
    MDV,

    /// <summary>Mexico</summary>
    [JsonStringEnumMemberName("MEX")]
    MEX,

    /// <summary>Marshall Islands</summary>
    [JsonStringEnumMemberName("MHL")]
    MHL,

    /// <summary>Macedonia</summary>
    [JsonStringEnumMemberName("MKD")]
    MKD,

    /// <summary>Malta</summary>
    [JsonStringEnumMemberName("MLT")]
    MLT,

    /// <summary>Montenegro</summary>
    [JsonStringEnumMemberName("MNE")]
    MNE,

    /// <summary>Mongolia</summary>
    [JsonStringEnumMemberName("MNG")]
    MNG,

    /// <summary>Northern Mariana Islands</summary>
    [JsonStringEnumMemberName("MNP")]
    MNP,

    /// <summary>Mozambique</summary>
    [JsonStringEnumMemberName("MOZ")]
    MOZ,

    /// <summary>Mauritania</summary>
    [JsonStringEnumMemberName("MRT")]
    MRT,

    /// <summary>Montserrat</summary>
    [JsonStringEnumMemberName("MSR")]
    MSR,

    /// <summary>Martinique</summary>
    [JsonStringEnumMemberName("MTQ")]
    MTQ,

    /// <summary>Mauritius</summary>
    [JsonStringEnumMemberName("MUS")]
    MUS,

    /// <summary>Malawi</summary>
    [JsonStringEnumMemberName("MWI")]
    MWI,

    /// <summary>Malaysia</summary>
    [JsonStringEnumMemberName("MYS")]
    MYS,

    /// <summary>Mayotte</summary>
    [JsonStringEnumMemberName("MYT")]
    MYT,

    /// <summary>Namibia</summary>
    [JsonStringEnumMemberName("NAM")]
    NAM,

    /// <summary>New Caledonia</summary>
    [JsonStringEnumMemberName("NCL")]
    NCL,

    /// <summary>Niger</summary>
    [JsonStringEnumMemberName("NER")]
    NER,

    /// <summary>Norfolk Island</summary>
    [JsonStringEnumMemberName("NFK")]
    NFK,

    /// <summary>Nigeria</summary>
    [JsonStringEnumMemberName("NGA")]
    NGA,

    /// <summary>Niue</summary>
    [JsonStringEnumMemberName("NIU")]
    NIU,

    /// <summary>Netherlands</summary>
    [JsonStringEnumMemberName("NLD")]
    NLD,

    /// <summary>Norway</summary>
    [JsonStringEnumMemberName("NOR")]
    NOR,

    /// <summary>Nepal</summary>
    [JsonStringEnumMemberName("NPL")]
    NPL,

    /// <summary>Nauru</summary>
    [JsonStringEnumMemberName("NRU")]
    NRU,

    /// <summary>New Zealand</summary>
    [JsonStringEnumMemberName("NZL")]
    NZL,

    /// <summary>Oman</summary>
    [JsonStringEnumMemberName("OMN")]
    OMN,

    /// <summary>Pakistan</summary>
    [JsonStringEnumMemberName("PAK")]
    PAK,

    /// <summary>Panama</summary>
    [JsonStringEnumMemberName("PAN")]
    PAN,

    /// <summary>Pitcairn</summary>
    [JsonStringEnumMemberName("PCN")]
    PCN,

    /// <summary>Peru</summary>
    [JsonStringEnumMemberName("PER")]
    PER,

    /// <summary>Philippines</summary>
    [JsonStringEnumMemberName("PHL")]
    PHL,

    /// <summary>Palau</summary>
    [JsonStringEnumMemberName("PLW")]
    PLW,

    /// <summary>Papua New Guinea</summary>
    [JsonStringEnumMemberName("PNG")]
    PNG,

    /// <summary>Poland</summary>
    [JsonStringEnumMemberName("POL")]
    POL,

    /// <summary>Puerto Rico</summary>
    [JsonStringEnumMemberName("PRI")]
    PRI,

    /// <summary>Portugal</summary>
    [JsonStringEnumMemberName("PRT")]
    PRT,

    /// <summary>Paraguay</summary>
    [JsonStringEnumMemberName("PRY")]
    PRY,

    /// <summary>Palestinian territories</summary>
    [JsonStringEnumMemberName("PSE")]
    PSE,

    /// <summary>French Polynesia</summary>
    [JsonStringEnumMemberName("PYF")]
    PYF,

    /// <summary>Qatar</summary>
    [JsonStringEnumMemberName("QAT")]
    QAT,

    /// <summary>Reunion</summary>
    [JsonStringEnumMemberName("REU")]
    REU,

    /// <summary>Romania</summary>
    [JsonStringEnumMemberName("ROM")]
    ROM,

    /// <summary>Rwanda</summary>
    [JsonStringEnumMemberName("RWA")]
    RWA,

    /// <summary>Saudi Arabia</summary>
    [JsonStringEnumMemberName("SAU")]
    SAU,

    /// <summary>Senegal</summary>
    [JsonStringEnumMemberName("SEN")]
    SEN,

    /// <summary>Singapore</summary>
    [JsonStringEnumMemberName("SGP")]
    SGP,

    /// <summary>South Georgia and the South Sandwich Islands</summary>
    [JsonStringEnumMemberName("SGS")]
    SGS,

    /// <summary>Saint Helena</summary>
    [JsonStringEnumMemberName("SHN")]
    SHN,

    /// <summary>Svalbard and Jan Mayen</summary>
    [JsonStringEnumMemberName("SJM")]
    SJM,

    /// <summary>Solomon Islands</summary>
    [JsonStringEnumMemberName("SLB")]
    SLB,

    /// <summary>Sierra Leone</summary>
    [JsonStringEnumMemberName("SLE")]
    SLE,

    /// <summary>El Salvador</summary>
    [JsonStringEnumMemberName("SLV")]
    SLV,

    /// <summary>San Marino</summary>
    [JsonStringEnumMemberName("SMR")]
    SMR,

    /// <summary>Saint Pierre and Miquelon</summary>
    [JsonStringEnumMemberName("SPM")]
    SPM,

    /// <summary>Republic of Serbia</summary>
    [JsonStringEnumMemberName("SRB")]
    SRB,

    /// <summary>São Tomé and Príncipe</summary>
    [JsonStringEnumMemberName("STP")]
    STP,

    /// <summary>Suriname</summary>
    [JsonStringEnumMemberName("SUR")]
    SUR,

    /// <summary>Slovakia</summary>
    [JsonStringEnumMemberName("SVK")]
    SVK,

    /// <summary>Slovenia</summary>
    [JsonStringEnumMemberName("SVN")]
    SVN,

    /// <summary>Sweden</summary>
    [JsonStringEnumMemberName("SWE")]
    SWE,

    /// <summary>Swaziland</summary>
    [JsonStringEnumMemberName("SWZ")]
    SWZ,

    /// <summary>Sint Maarten</summary>
    [JsonStringEnumMemberName("SXM")]
    SXM,

    /// <summary>Seychelles</summary>
    [JsonStringEnumMemberName("SYC")]
    SYC,

    /// <summary>Turks and Caicos Islands</summary>
    [JsonStringEnumMemberName("TCA")]
    TCA,

    /// <summary>Chad</summary>
    [JsonStringEnumMemberName("TCD")]
    TCD,

    /// <summary>Togo</summary>
    [JsonStringEnumMemberName("TGO")]
    TGO,

    /// <summary>Thailand</summary>
    [JsonStringEnumMemberName("THA")]
    THA,

    /// <summary>Tajikistan</summary>
    [JsonStringEnumMemberName("TJK")]
    TJK,

    /// <summary>Tokelau</summary>
    [JsonStringEnumMemberName("TKL")]
    TKL,

    /// <summary>Turkmenistan</summary>
    [JsonStringEnumMemberName("TKM")]
    TKM,

    /// <summary>Timor-Leste</summary>
    [JsonStringEnumMemberName("TLS")]
    TLS,

    /// <summary>Tonga</summary>
    [JsonStringEnumMemberName("TON")]
    TON,

    /// <summary>Trinidad and Tobago</summary>
    [JsonStringEnumMemberName("TTO")]
    TTO,

    /// <summary>Tunisia</summary>
    [JsonStringEnumMemberName("TUN")]
    TUN,

    /// <summary>Turkey</summary>
    [JsonStringEnumMemberName("TUR")]
    TUR,

    /// <summary>Tuvalu</summary>
    [JsonStringEnumMemberName("TUV")]
    TUV,

    /// <summary>Taiwan</summary>
    [JsonStringEnumMemberName("TWN")]
    TWN,

    /// <summary>Tanzania</summary>
    [JsonStringEnumMemberName("TZA")]
    TZA,

    /// <summary>Uganda</summary>
    [JsonStringEnumMemberName("UGA")]
    UGA,

    /// <summary>Ukraine</summary>
    [JsonStringEnumMemberName("UKR")]
    UKR,

    /// <summary>United States Minor Outlying Islands</summary>
    [JsonStringEnumMemberName("UMI")]
    UMI,

    /// <summary>Uruguay</summary>
    [JsonStringEnumMemberName("URY")]
    URY,

    /// <summary>United States</summary>
    [JsonStringEnumMemberName("USA")]
    USA,

    /// <summary>Uzbekistan</summary>
    [JsonStringEnumMemberName("UZB")]
    UZB,

    /// <summary>Holy See (Vatican City)</summary>
    [JsonStringEnumMemberName("VAT")]
    VAT,

    /// <summary>Saint Vincent and the Grenadines</summary>
    [JsonStringEnumMemberName("VCT")]
    VCT,

    /// <summary>British Virgin Islands</summary>
    [JsonStringEnumMemberName("VGB")]
    VGB,

    /// <summary>U.S. Virgin Islands</summary>
    [JsonStringEnumMemberName("VIR")]
    VIR,

    /// <summary>Vietnam</summary>
    [JsonStringEnumMemberName("VNM")]
    VNM,

    /// <summary>Vanuatu</summary>
    [JsonStringEnumMemberName("VUT")]
    VUT,

    /// <summary>Wallis and Futuna</summary>
    [JsonStringEnumMemberName("WLF")]
    WLF,

    /// <summary>Samoa</summary>
    [JsonStringEnumMemberName("WSM")]
    WSM,

    /// <summary>Kosovo</summary>
    [JsonStringEnumMemberName("XXK")]
    XXK,

    /// <summary>South Africa</summary>
    [JsonStringEnumMemberName("ZAF")]
    ZAF,

    /// <summary>Zambia</summary>
    [JsonStringEnumMemberName("ZMB")]
    ZMB,

    /// <summary>Afghanistan</summary>
    [JsonStringEnumMemberName("AFG")]
    AFG,

    /// <summary>Netherlands Antilles. Withdrawn ISO 3166-1 code, succeeded by BQ, CW and SX.</summary>
    [JsonStringEnumMemberName("ANT")]
    ANT,

    /// <summary>Antarctica</summary>
    [JsonStringEnumMemberName("ATA")]
    ATA,

    /// <summary>Belarus</summary>
    [JsonStringEnumMemberName("BLR")]
    BLR,

    /// <summary>Central African Republic</summary>
    [JsonStringEnumMemberName("CAF")]
    CAF,

    /// <summary>Democratic Republic of Congo</summary>
    [JsonStringEnumMemberName("COD")]
    COD,

    /// <summary>Cuba</summary>
    [JsonStringEnumMemberName("CUB")]
    CUB,

    /// <summary>Haiti</summary>
    [JsonStringEnumMemberName("HTI")]
    HTI,

    /// <summary>Iran</summary>
    [JsonStringEnumMemberName("IRN")]
    IRN,

    /// <summary>Libya</summary>
    [JsonStringEnumMemberName("LBY")]
    LBY,

    /// <summary>Mali</summary>
    [JsonStringEnumMemberName("MLI")]
    MLI,

    /// <summary>Myanmar (Burma)</summary>
    [JsonStringEnumMemberName("MMR")]
    MMR,

    /// <summary>Nicaragua</summary>
    [JsonStringEnumMemberName("NIC")]
    NIC,

    /// <summary>North Korea</summary>
    [JsonStringEnumMemberName("PRK")]
    PRK,

    /// <summary>Russia</summary>
    [JsonStringEnumMemberName("RUS")]
    RUS,

    /// <summary>Serbia and Montenegro. Withdrawn ISO 3166-1 code, succeeded by RS and ME.</summary>
    [JsonStringEnumMemberName("SCG")]
    SCG,

    /// <summary>Sudan</summary>
    [JsonStringEnumMemberName("SDN")]
    SDN,

    /// <summary>Somalia</summary>
    [JsonStringEnumMemberName("SOM")]
    SOM,

    /// <summary>South Sudan</summary>
    [JsonStringEnumMemberName("SSD")]
    SSD,

    /// <summary>Syria</summary>
    [JsonStringEnumMemberName("SYR")]
    SYR,

    /// <summary>Venezuela</summary>
    [JsonStringEnumMemberName("VEN")]
    VEN,

    /// <summary>Yemen</summary>
    [JsonStringEnumMemberName("YEM")]
    YEM,

    /// <summary>Zimbabwe</summary>
    [JsonStringEnumMemberName("ZWE")]
    ZWE,
}
