using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Whether the Reserved Instance is applied to instances in a Region or an Availability Zone.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScopeReservedInstancesOffering>))]
public sealed class ScopeReservedInstancesOffering : OpenStringEnum<ScopeReservedInstancesOffering>
{
    private ScopeReservedInstancesOffering(string value) : base(value)
    {
    }

    public static readonly ScopeReservedInstancesOffering AvailabilityZone = new("Availability Zone");

    public static readonly ScopeReservedInstancesOffering Region = new("Region");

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
