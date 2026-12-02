using System.Text.Json.Serialization;
using PaddleBilling.NET.Serialization;

namespace PaddleBilling.NET.Models;

/// <summary>Two-letter country code. Typically an ISO 3166-1 alpha-2 code, though Paddle uses a small number of codes that ISO doesn't currently assign. Includes countries Paddle supports sales to and countries it doesn't.</summary>
[JsonConverter(typeof(PaddleBillingEnumConverter<CountryCode>))]
public enum CountryCode
{
    /// <summary>A value this SDK version does not recognize. Paddle can add values at any time. This member cannot be sent to Paddle.</summary>
    Unrecognized = 0,

    /// <summary>Andorra</summary>
    [JsonStringEnumMemberName("AD")]
    AD,

    /// <summary>United Arab Emirates</summary>
    [JsonStringEnumMemberName("AE")]
    AE,

    /// <summary>Antigua and Barbuda</summary>
    [JsonStringEnumMemberName("AG")]
    AG,

    /// <summary>Anguilla</summary>
    [JsonStringEnumMemberName("AI")]
    AI,

    /// <summary>Albania</summary>
    [JsonStringEnumMemberName("AL")]
    AL,

    /// <summary>Armenia</summary>
    [JsonStringEnumMemberName("AM")]
    AM,

    /// <summary>Angola</summary>
    [JsonStringEnumMemberName("AO")]
    AO,

    /// <summary>Argentina</summary>
    [JsonStringEnumMemberName("AR")]
    AR,

    /// <summary>American Samoa</summary>
    [JsonStringEnumMemberName("AS")]
    AS,

    /// <summary>Austria</summary>
    [JsonStringEnumMemberName("AT")]
    AT,

    /// <summary>Australia</summary>
    [JsonStringEnumMemberName("AU")]
    AU,

    /// <summary>Aruba</summary>
    [JsonStringEnumMemberName("AW")]
    AW,

    /// <summary>Åland Islands</summary>
    [JsonStringEnumMemberName("AX")]
    AX,

    /// <summary>Azerbaijan</summary>
    [JsonStringEnumMemberName("AZ")]
    AZ,

    /// <summary>Bosnia and Herzegovina</summary>
    [JsonStringEnumMemberName("BA")]
    BA,

    /// <summary>Barbados</summary>
    [JsonStringEnumMemberName("BB")]
    BB,

    /// <summary>Bangladesh</summary>
    [JsonStringEnumMemberName("BD")]
    BD,

    /// <summary>Belgium</summary>
    [JsonStringEnumMemberName("BE")]
    BE,

    /// <summary>Burkina Faso</summary>
    [JsonStringEnumMemberName("BF")]
    BF,

    /// <summary>Bulgaria</summary>
    [JsonStringEnumMemberName("BG")]
    BG,

    /// <summary>Bahrain</summary>
    [JsonStringEnumMemberName("BH")]
    BH,

    /// <summary>Burundi</summary>
    [JsonStringEnumMemberName("BI")]
    BI,

    /// <summary>Benin</summary>
    [JsonStringEnumMemberName("BJ")]
    BJ,

    /// <summary>Saint Barthélemy</summary>
    [JsonStringEnumMemberName("BL")]
    BL,

    /// <summary>Bermuda</summary>
    [JsonStringEnumMemberName("BM")]
    BM,

    /// <summary>Brunei</summary>
    [JsonStringEnumMemberName("BN")]
    BN,

    /// <summary>Bolivia</summary>
    [JsonStringEnumMemberName("BO")]
    BO,

    /// <summary>Caribbean Netherlands (Bonaire, Sint Eustatius, and Saba)</summary>
    [JsonStringEnumMemberName("BQ")]
    BQ,

    /// <summary>Brazil</summary>
    [JsonStringEnumMemberName("BR")]
    BR,

    /// <summary>Bahamas</summary>
    [JsonStringEnumMemberName("BS")]
    BS,

    /// <summary>Bhutan</summary>
    [JsonStringEnumMemberName("BT")]
    BT,

    /// <summary>Bouvet Island</summary>
    [JsonStringEnumMemberName("BV")]
    BV,

    /// <summary>Botswana</summary>
    [JsonStringEnumMemberName("BW")]
    BW,

    /// <summary>Belize</summary>
    [JsonStringEnumMemberName("BZ")]
    BZ,

    /// <summary>Canada</summary>
    [JsonStringEnumMemberName("CA")]
    CA,

    /// <summary>Cocos Islands</summary>
    [JsonStringEnumMemberName("CC")]
    CC,

    /// <summary>Republic of Congo</summary>
    [JsonStringEnumMemberName("CG")]
    CG,

    /// <summary>Switzerland</summary>
    [JsonStringEnumMemberName("CH")]
    CH,

    /// <summary>Côte d'Ivoire (Ivory Coast)</summary>
    [JsonStringEnumMemberName("CI")]
    CI,

    /// <summary>Cook Islands</summary>
    [JsonStringEnumMemberName("CK")]
    CK,

    /// <summary>Chile</summary>
    [JsonStringEnumMemberName("CL")]
    CL,

    /// <summary>Cameroon</summary>
    [JsonStringEnumMemberName("CM")]
    CM,

    /// <summary>China</summary>
    [JsonStringEnumMemberName("CN")]
    CN,

    /// <summary>Colombia</summary>
    [JsonStringEnumMemberName("CO")]
    CO,

    /// <summary>Costa Rica</summary>
    [JsonStringEnumMemberName("CR")]
    CR,

    /// <summary>Cape Verde</summary>
    [JsonStringEnumMemberName("CV")]
    CV,

    /// <summary>Curaçao</summary>
    [JsonStringEnumMemberName("CW")]
    CW,

    /// <summary>Christmas Island</summary>
    [JsonStringEnumMemberName("CX")]
    CX,

    /// <summary>Cyprus</summary>
    [JsonStringEnumMemberName("CY")]
    CY,

    /// <summary>Czechia (Czech Republic)</summary>
    [JsonStringEnumMemberName("CZ")]
    CZ,

    /// <summary>Germany</summary>
    [JsonStringEnumMemberName("DE")]
    DE,

    /// <summary>Djibouti</summary>
    [JsonStringEnumMemberName("DJ")]
    DJ,

    /// <summary>Denmark</summary>
    [JsonStringEnumMemberName("DK")]
    DK,

    /// <summary>Dominica</summary>
    [JsonStringEnumMemberName("DM")]
    DM,

    /// <summary>Dominican Republic</summary>
    [JsonStringEnumMemberName("DO")]
    DO,

    /// <summary>Algeria</summary>
    [JsonStringEnumMemberName("DZ")]
    DZ,

    /// <summary>Ecuador</summary>
    [JsonStringEnumMemberName("EC")]
    EC,

    /// <summary>Estonia</summary>
    [JsonStringEnumMemberName("EE")]
    EE,

    /// <summary>Egypt</summary>
    [JsonStringEnumMemberName("EG")]
    EG,

    /// <summary>Western Sahara</summary>
    [JsonStringEnumMemberName("EH")]
    EH,

    /// <summary>Eritrea</summary>
    [JsonStringEnumMemberName("ER")]
    ER,

    /// <summary>Spain</summary>
    [JsonStringEnumMemberName("ES")]
    ES,

    /// <summary>Ethiopia</summary>
    [JsonStringEnumMemberName("ET")]
    ET,

    /// <summary>Finland</summary>
    [JsonStringEnumMemberName("FI")]
    FI,

    /// <summary>Fiji</summary>
    [JsonStringEnumMemberName("FJ")]
    FJ,

    /// <summary>Falkland Islands</summary>
    [JsonStringEnumMemberName("FK")]
    FK,

    /// <summary>Micronesia</summary>
    [JsonStringEnumMemberName("FM")]
    FM,

    /// <summary>Faroe Islands</summary>
    [JsonStringEnumMemberName("FO")]
    FO,

    /// <summary>France</summary>
    [JsonStringEnumMemberName("FR")]
    FR,

    /// <summary>Gabon</summary>
    [JsonStringEnumMemberName("GA")]
    GA,

    /// <summary>United Kingdom</summary>
    [JsonStringEnumMemberName("GB")]
    GB,

    /// <summary>Grenada</summary>
    [JsonStringEnumMemberName("GD")]
    GD,

    /// <summary>Georgia</summary>
    [JsonStringEnumMemberName("GE")]
    GE,

    /// <summary>French Guiana</summary>
    [JsonStringEnumMemberName("GF")]
    GF,

    /// <summary>Guernsey</summary>
    [JsonStringEnumMemberName("GG")]
    GG,

    /// <summary>Ghana</summary>
    [JsonStringEnumMemberName("GH")]
    GH,

    /// <summary>Gibraltar</summary>
    [JsonStringEnumMemberName("GI")]
    GI,

    /// <summary>Greenland</summary>
    [JsonStringEnumMemberName("GL")]
    GL,

    /// <summary>Gambia</summary>
    [JsonStringEnumMemberName("GM")]
    GM,

    /// <summary>Guinea</summary>
    [JsonStringEnumMemberName("GN")]
    GN,

    /// <summary>Guadeloupe</summary>
    [JsonStringEnumMemberName("GP")]
    GP,

    /// <summary>Equatorial Guinea</summary>
    [JsonStringEnumMemberName("GQ")]
    GQ,

    /// <summary>Greece</summary>
    [JsonStringEnumMemberName("GR")]
    GR,

    /// <summary>South Georgia and the South Sandwich Islands</summary>
    [JsonStringEnumMemberName("GS")]
    GS,

    /// <summary>Guatemala</summary>
    [JsonStringEnumMemberName("GT")]
    GT,

    /// <summary>Guam</summary>
    [JsonStringEnumMemberName("GU")]
    GU,

    /// <summary>Guinea-Bissau</summary>
    [JsonStringEnumMemberName("GW")]
    GW,

    /// <summary>Guyana</summary>
    [JsonStringEnumMemberName("GY")]
    GY,

    /// <summary>Hong Kong</summary>
    [JsonStringEnumMemberName("HK")]
    HK,

    /// <summary>Heard Island and McDonald Islands</summary>
    [JsonStringEnumMemberName("HM")]
    HM,

    /// <summary>Honduras</summary>
    [JsonStringEnumMemberName("HN")]
    HN,

    /// <summary>Croatia</summary>
    [JsonStringEnumMemberName("HR")]
    HR,

    /// <summary>Hungary</summary>
    [JsonStringEnumMemberName("HU")]
    HU,

    /// <summary>Indonesia</summary>
    [JsonStringEnumMemberName("ID")]
    ID,

    /// <summary>Ireland</summary>
    [JsonStringEnumMemberName("IE")]
    IE,

    /// <summary>Israel</summary>
    [JsonStringEnumMemberName("IL")]
    IL,

    /// <summary>Isle of Man</summary>
    [JsonStringEnumMemberName("IM")]
    IM,

    /// <summary>India</summary>
    [JsonStringEnumMemberName("IN")]
    IN,

    /// <summary>British Indian Ocean Territory</summary>
    [JsonStringEnumMemberName("IO")]
    IO,

    /// <summary>Iraq</summary>
    [JsonStringEnumMemberName("IQ")]
    IQ,

    /// <summary>Iceland</summary>
    [JsonStringEnumMemberName("IS")]
    IS,

    /// <summary>Italy</summary>
    [JsonStringEnumMemberName("IT")]
    IT,

    /// <summary>Jersey</summary>
    [JsonStringEnumMemberName("JE")]
    JE,

    /// <summary>Jamaica</summary>
    [JsonStringEnumMemberName("JM")]
    JM,

    /// <summary>Jordan</summary>
    [JsonStringEnumMemberName("JO")]
    JO,

    /// <summary>Japan</summary>
    [JsonStringEnumMemberName("JP")]
    JP,

    /// <summary>Kenya</summary>
    [JsonStringEnumMemberName("KE")]
    KE,

    /// <summary>Kyrgyzstan</summary>
    [JsonStringEnumMemberName("KG")]
    KG,

    /// <summary>Cambodia</summary>
    [JsonStringEnumMemberName("KH")]
    KH,

    /// <summary>Kiribati</summary>
    [JsonStringEnumMemberName("KI")]
    KI,

    /// <summary>Comoros</summary>
    [JsonStringEnumMemberName("KM")]
    KM,

    /// <summary>Saint Kitts and Nevis</summary>
    [JsonStringEnumMemberName("KN")]
    KN,

    /// <summary>South Korea</summary>
    [JsonStringEnumMemberName("KR")]
    KR,

    /// <summary>Kuwait</summary>
    [JsonStringEnumMemberName("KW")]
    KW,

    /// <summary>Cayman Islands</summary>
    [JsonStringEnumMemberName("KY")]
    KY,

    /// <summary>Kazakhstan</summary>
    [JsonStringEnumMemberName("KZ")]
    KZ,

    /// <summary>Lao People's Democratic Republic (Laos)</summary>
    [JsonStringEnumMemberName("LA")]
    LA,

    /// <summary>Lebanon</summary>
    [JsonStringEnumMemberName("LB")]
    LB,

    /// <summary>Saint Lucia</summary>
    [JsonStringEnumMemberName("LC")]
    LC,

    /// <summary>Liechtenstein</summary>
    [JsonStringEnumMemberName("LI")]
    LI,

    /// <summary>Sri Lanka</summary>
    [JsonStringEnumMemberName("LK")]
    LK,

    /// <summary>Liberia</summary>
    [JsonStringEnumMemberName("LR")]
    LR,

    /// <summary>Lesotho</summary>
    [JsonStringEnumMemberName("LS")]
    LS,

    /// <summary>Lithuania</summary>
    [JsonStringEnumMemberName("LT")]
    LT,

    /// <summary>Luxembourg</summary>
    [JsonStringEnumMemberName("LU")]
    LU,

    /// <summary>Latvia</summary>
    [JsonStringEnumMemberName("LV")]
    LV,

    /// <summary>Morocco</summary>
    [JsonStringEnumMemberName("MA")]
    MA,

    /// <summary>Monaco</summary>
    [JsonStringEnumMemberName("MC")]
    MC,

    /// <summary>Moldova</summary>
    [JsonStringEnumMemberName("MD")]
    MD,

    /// <summary>Montenegro</summary>
    [JsonStringEnumMemberName("ME")]
    ME,

    /// <summary>Saint Martin</summary>
    [JsonStringEnumMemberName("MF")]
    MF,

    /// <summary>Madagascar</summary>
    [JsonStringEnumMemberName("MG")]
    MG,

    /// <summary>Marshall Islands</summary>
    [JsonStringEnumMemberName("MH")]
    MH,

    /// <summary>Macedonia</summary>
    [JsonStringEnumMemberName("MK")]
    MK,

    /// <summary>Mongolia</summary>
    [JsonStringEnumMemberName("MN")]
    MN,

    /// <summary>Macao</summary>
    [JsonStringEnumMemberName("MO")]
    MO,

    /// <summary>Northern Mariana Islands</summary>
    [JsonStringEnumMemberName("MP")]
    MP,

    /// <summary>Martinique</summary>
    [JsonStringEnumMemberName("MQ")]
    MQ,

    /// <summary>Mauritania</summary>
    [JsonStringEnumMemberName("MR")]
    MR,

    /// <summary>Montserrat</summary>
    [JsonStringEnumMemberName("MS")]
    MS,

    /// <summary>Malta</summary>
    [JsonStringEnumMemberName("MT")]
    MT,

    /// <summary>Mauritius</summary>
    [JsonStringEnumMemberName("MU")]
    MU,

    /// <summary>Maldives</summary>
    [JsonStringEnumMemberName("MV")]
    MV,

    /// <summary>Malawi</summary>
    [JsonStringEnumMemberName("MW")]
    MW,

    /// <summary>Mexico</summary>
    [JsonStringEnumMemberName("MX")]
    MX,

    /// <summary>Malaysia</summary>
    [JsonStringEnumMemberName("MY")]
    MY,

    /// <summary>Mozambique</summary>
    [JsonStringEnumMemberName("MZ")]
    MZ,

    /// <summary>Namibia</summary>
    [JsonStringEnumMemberName("NA")]
    NA,

    /// <summary>New Caledonia</summary>
    [JsonStringEnumMemberName("NC")]
    NC,

    /// <summary>Niger</summary>
    [JsonStringEnumMemberName("NE")]
    NE,

    /// <summary>Norfolk Island</summary>
    [JsonStringEnumMemberName("NF")]
    NF,

    /// <summary>Nigeria</summary>
    [JsonStringEnumMemberName("NG")]
    NG,

    /// <summary>Netherlands</summary>
    [JsonStringEnumMemberName("NL")]
    NL,

    /// <summary>Norway</summary>
    [JsonStringEnumMemberName("NO")]
    NO,

    /// <summary>Nepal</summary>
    [JsonStringEnumMemberName("NP")]
    NP,

    /// <summary>Nauru</summary>
    [JsonStringEnumMemberName("NR")]
    NR,

    /// <summary>Niue</summary>
    [JsonStringEnumMemberName("NU")]
    NU,

    /// <summary>New Zealand</summary>
    [JsonStringEnumMemberName("NZ")]
    NZ,

    /// <summary>Oman</summary>
    [JsonStringEnumMemberName("OM")]
    OM,

    /// <summary>Panama</summary>
    [JsonStringEnumMemberName("PA")]
    PA,

    /// <summary>Peru</summary>
    [JsonStringEnumMemberName("PE")]
    PE,

    /// <summary>French Polynesia</summary>
    [JsonStringEnumMemberName("PF")]
    PF,

    /// <summary>Papua New Guinea</summary>
    [JsonStringEnumMemberName("PG")]
    PG,

    /// <summary>Philippines</summary>
    [JsonStringEnumMemberName("PH")]
    PH,

    /// <summary>Pakistan</summary>
    [JsonStringEnumMemberName("PK")]
    PK,

    /// <summary>Poland</summary>
    [JsonStringEnumMemberName("PL")]
    PL,

    /// <summary>Saint Pierre and Miquelon</summary>
    [JsonStringEnumMemberName("PM")]
    PM,

    /// <summary>Pitcairn</summary>
    [JsonStringEnumMemberName("PN")]
    PN,

    /// <summary>Puerto Rico</summary>
    [JsonStringEnumMemberName("PR")]
    PR,

    /// <summary>Palestinian territories</summary>
    [JsonStringEnumMemberName("PS")]
    PS,

    /// <summary>Portugal</summary>
    [JsonStringEnumMemberName("PT")]
    PT,

    /// <summary>Palau</summary>
    [JsonStringEnumMemberName("PW")]
    PW,

    /// <summary>Paraguay</summary>
    [JsonStringEnumMemberName("PY")]
    PY,

    /// <summary>Qatar</summary>
    [JsonStringEnumMemberName("QA")]
    QA,

    /// <summary>Reunion</summary>
    [JsonStringEnumMemberName("RE")]
    RE,

    /// <summary>Romania</summary>
    [JsonStringEnumMemberName("RO")]
    RO,

    /// <summary>Republic of Serbia</summary>
    [JsonStringEnumMemberName("RS")]
    RS,

    /// <summary>Rwanda</summary>
    [JsonStringEnumMemberName("RW")]
    RW,

    /// <summary>Saudi Arabia</summary>
    [JsonStringEnumMemberName("SA")]
    SA,

    /// <summary>Solomon Islands</summary>
    [JsonStringEnumMemberName("SB")]
    SB,

    /// <summary>Seychelles</summary>
    [JsonStringEnumMemberName("SC")]
    SC,

    /// <summary>Sweden</summary>
    [JsonStringEnumMemberName("SE")]
    SE,

    /// <summary>Singapore</summary>
    [JsonStringEnumMemberName("SG")]
    SG,

    /// <summary>Saint Helena</summary>
    [JsonStringEnumMemberName("SH")]
    SH,

    /// <summary>Slovenia</summary>
    [JsonStringEnumMemberName("SI")]
    SI,

    /// <summary>Svalbard and Jan Mayen</summary>
    [JsonStringEnumMemberName("SJ")]
    SJ,

    /// <summary>Slovakia</summary>
    [JsonStringEnumMemberName("SK")]
    SK,

    /// <summary>Sierra Leone</summary>
    [JsonStringEnumMemberName("SL")]
    SL,

    /// <summary>San Marino</summary>
    [JsonStringEnumMemberName("SM")]
    SM,

    /// <summary>Senegal</summary>
    [JsonStringEnumMemberName("SN")]
    SN,

    /// <summary>Suriname</summary>
    [JsonStringEnumMemberName("SR")]
    SR,

    /// <summary>São Tomé and Príncipe</summary>
    [JsonStringEnumMemberName("ST")]
    ST,

    /// <summary>El Salvador</summary>
    [JsonStringEnumMemberName("SV")]
    SV,

    /// <summary>Sint Maarten</summary>
    [JsonStringEnumMemberName("SX")]
    SX,

    /// <summary>Swaziland</summary>
    [JsonStringEnumMemberName("SZ")]
    SZ,

    /// <summary>Turks and Caicos Islands</summary>
    [JsonStringEnumMemberName("TC")]
    TC,

    /// <summary>Chad</summary>
    [JsonStringEnumMemberName("TD")]
    TD,

    /// <summary>French Southern and Antarctic Lands</summary>
    [JsonStringEnumMemberName("TF")]
    TF,

    /// <summary>Togo</summary>
    [JsonStringEnumMemberName("TG")]
    TG,

    /// <summary>Thailand</summary>
    [JsonStringEnumMemberName("TH")]
    TH,

    /// <summary>Tajikistan</summary>
    [JsonStringEnumMemberName("TJ")]
    TJ,

    /// <summary>Tokelau</summary>
    [JsonStringEnumMemberName("TK")]
    TK,

    /// <summary>Timor-Leste</summary>
    [JsonStringEnumMemberName("TL")]
    TL,

    /// <summary>Turkmenistan</summary>
    [JsonStringEnumMemberName("TM")]
    TM,

    /// <summary>Tunisia</summary>
    [JsonStringEnumMemberName("TN")]
    TN,

    /// <summary>Tonga</summary>
    [JsonStringEnumMemberName("TO")]
    TO,

    /// <summary>Turkey</summary>
    [JsonStringEnumMemberName("TR")]
    TR,

    /// <summary>Trinidad and Tobago</summary>
    [JsonStringEnumMemberName("TT")]
    TT,

    /// <summary>Tuvalu</summary>
    [JsonStringEnumMemberName("TV")]
    TV,

    /// <summary>Taiwan</summary>
    [JsonStringEnumMemberName("TW")]
    TW,

    /// <summary>Tanzania</summary>
    [JsonStringEnumMemberName("TZ")]
    TZ,

    /// <summary>Ukraine</summary>
    [JsonStringEnumMemberName("UA")]
    UA,

    /// <summary>Uganda</summary>
    [JsonStringEnumMemberName("UG")]
    UG,

    /// <summary>United States Minor Outlying Islands</summary>
    [JsonStringEnumMemberName("UM")]
    UM,

    /// <summary>United States</summary>
    [JsonStringEnumMemberName("US")]
    US,

    /// <summary>Uruguay</summary>
    [JsonStringEnumMemberName("UY")]
    UY,

    /// <summary>Uzbekistan</summary>
    [JsonStringEnumMemberName("UZ")]
    UZ,

    /// <summary>Holy See (Vatican City)</summary>
    [JsonStringEnumMemberName("VA")]
    VA,

    /// <summary>Saint Vincent and the Grenadines</summary>
    [JsonStringEnumMemberName("VC")]
    VC,

    /// <summary>British Virgin Islands</summary>
    [JsonStringEnumMemberName("VG")]
    VG,

    /// <summary>U.S. Virgin Islands</summary>
    [JsonStringEnumMemberName("VI")]
    VI,

    /// <summary>Vietnam</summary>
    [JsonStringEnumMemberName("VN")]
    VN,

    /// <summary>Vanuatu</summary>
    [JsonStringEnumMemberName("VU")]
    VU,

    /// <summary>Wallis and Futuna</summary>
    [JsonStringEnumMemberName("WF")]
    WF,

    /// <summary>Samoa</summary>
    [JsonStringEnumMemberName("WS")]
    WS,

    /// <summary>Kosovo</summary>
    [JsonStringEnumMemberName("XK")]
    XK,

    /// <summary>Mayotte</summary>
    [JsonStringEnumMemberName("YT")]
    YT,

    /// <summary>South Africa</summary>
    [JsonStringEnumMemberName("ZA")]
    ZA,

    /// <summary>Zambia</summary>
    [JsonStringEnumMemberName("ZM")]
    ZM,

    /// <summary>Afghanistan</summary>
    [JsonStringEnumMemberName("AF")]
    AF,

    /// <summary>Antarctica</summary>
    [JsonStringEnumMemberName("AQ")]
    AQ,

    /// <summary>Netherlands Antilles. Withdrawn ISO 3166-1 code, succeeded by BQ, CW and SX.</summary>
    [JsonStringEnumMemberName("AN")]
    AN,

    /// <summary>Belarus</summary>
    [JsonStringEnumMemberName("BY")]
    BY,

    /// <summary>Democratic Republic of Congo</summary>
    [JsonStringEnumMemberName("CD")]
    CD,

    /// <summary>Central African Republic</summary>
    [JsonStringEnumMemberName("CF")]
    CF,

    /// <summary>Cuba</summary>
    [JsonStringEnumMemberName("CU")]
    CU,

    /// <summary>Serbia and Montenegro. Withdrawn ISO 3166-1 code, succeeded by RS and ME.</summary>
    [JsonStringEnumMemberName("CS")]
    CS,

    /// <summary>Haiti</summary>
    [JsonStringEnumMemberName("HT")]
    HT,

    /// <summary>Iran</summary>
    [JsonStringEnumMemberName("IR")]
    IR,

    /// <summary>North Korea</summary>
    [JsonStringEnumMemberName("KP")]
    KP,

    /// <summary>Libya</summary>
    [JsonStringEnumMemberName("LY")]
    LY,

    /// <summary>Mali</summary>
    [JsonStringEnumMemberName("ML")]
    ML,

    /// <summary>Myanmar (Burma)</summary>
    [JsonStringEnumMemberName("MM")]
    MM,

    /// <summary>Nicaragua</summary>
    [JsonStringEnumMemberName("NI")]
    NI,

    /// <summary>Russia</summary>
    [JsonStringEnumMemberName("RU")]
    RU,

    /// <summary>Somalia</summary>
    [JsonStringEnumMemberName("SO")]
    SO,

    /// <summary>South Sudan</summary>
    [JsonStringEnumMemberName("SS")]
    SS,

    /// <summary>Sudan</summary>
    [JsonStringEnumMemberName("SD")]
    SD,

    /// <summary>Syria</summary>
    [JsonStringEnumMemberName("SY")]
    SY,

    /// <summary>Venezuela</summary>
    [JsonStringEnumMemberName("VE")]
    VE,

    /// <summary>Yemen</summary>
    [JsonStringEnumMemberName("YE")]
    YE,

    /// <summary>Zimbabwe</summary>
    [JsonStringEnumMemberName("ZW")]
    ZW,
}
