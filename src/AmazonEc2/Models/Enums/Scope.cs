using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Whether the Reserved Instance is applied to instances in a Region or instances in a specific Availability Zone.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Scope>))]
public sealed class Scope : OpenStringEnum<Scope>
{
    private Scope(string value) : base(value)
    {
    }

    public static readonly Scope AvailabilityZone = new("Availability Zone");

    public static readonly Scope Region = new("Region");

    public TResult Match<TResult>(Func<TResult> onAvailabilityZone,
        Func<TResult> onRegion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AvailabilityZone => onAvailabilityZone(),
            _ when this == Region => onRegion(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailabilityZone, Action onRegion, Action<string> otherwise)
    {
        if (this == AvailabilityZone) onAvailabilityZone();
        else if (this == Region) onRegion();
        else otherwise(Value);
    }
}
