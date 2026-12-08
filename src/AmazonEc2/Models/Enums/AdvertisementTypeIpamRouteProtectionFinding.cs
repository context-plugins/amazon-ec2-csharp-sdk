using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The advertisement type. Possible values: regional - The IP address is advertised from a single location (regional services such as Amazon EC2). global - The IP address is advertised from multiple global locations simultaneously (global services such as Amazon CloudFront).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdvertisementTypeIpamRouteProtectionFinding>))]
public sealed class AdvertisementTypeIpamRouteProtectionFinding : OpenStringEnum<AdvertisementTypeIpamRouteProtectionFinding>
{
    private AdvertisementTypeIpamRouteProtectionFinding(string value) : base(value)
    {
    }

    public static readonly AdvertisementTypeIpamRouteProtectionFinding Regional = new("regional");

    public static readonly AdvertisementTypeIpamRouteProtectionFinding Global = new("global");

    public TResult Match<TResult>(Func<TResult> onRegional, Func<TResult> onGlobal, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Regional => onRegional(),
            _ when this == Global => onGlobal(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegional, Action onGlobal, Action<string> otherwise)
    {
        if (this == Regional) onRegional();
        else if (this == Global) onGlobal();
        else otherwise(Value);
    }
}
