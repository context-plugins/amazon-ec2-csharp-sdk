using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The scope of the Reserved Instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScopeReservedInstances>))]
public sealed class ScopeReservedInstances : OpenStringEnum<ScopeReservedInstances>
{
    private ScopeReservedInstances(string value) : base(value)
    {
    }

    public static readonly ScopeReservedInstances AvailabilityZone = new("Availability Zone");

    public static readonly ScopeReservedInstances Region = new("Region");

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
