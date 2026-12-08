using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The advertisement type of the route. Possible values: regional - The IP address is advertised from a single location (regional services such as Amazon EC2). global - The IP address is advertised from multiple global locations simultaneously (global services such as Amazon CloudFront).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AdvertisementType>))]
public sealed class AdvertisementType : OpenStringEnum<AdvertisementType>
{
    private AdvertisementType(string value) : base(value)
    {
    }

    public static readonly AdvertisementType Regional = new("regional");

    public static readonly AdvertisementType Global = new("global");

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
