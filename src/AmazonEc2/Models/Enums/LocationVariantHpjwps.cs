using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Only supported for instances in Local Zones. If the source instance is not in a Local Zone, omit this parameter. To create local snapshots in the same Local Zone as the source instance, specify local. To create regional snapshots in the parent Region of the Local Zone, specify regional or omit this parameter. Default value: regional
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LocationVariantHpjwps>))]
public sealed class LocationVariantHpjwps : OpenStringEnum<LocationVariantHpjwps>
{
    private LocationVariantHpjwps(string value) : base(value)
    {
    }

    public static readonly LocationVariantHpjwps Regional = new("regional");

    public static readonly LocationVariantHpjwps Local = new("local");

    public TResult Match<TResult>(Func<TResult> onRegional, Func<TResult> onLocal, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Regional => onRegional(),
            _ when this == Local => onLocal(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegional, Action onLocal, Action<string> otherwise)
    {
        if (this == Regional) onRegional();
        else if (this == Local) onLocal();
        else otherwise(Value);
    }
}
