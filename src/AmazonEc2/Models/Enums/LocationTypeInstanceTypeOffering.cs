using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The location type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LocationTypeInstanceTypeOffering>))]
public sealed class LocationTypeInstanceTypeOffering : OpenStringEnum<LocationTypeInstanceTypeOffering>
{
    private LocationTypeInstanceTypeOffering(string value) : base(value)
    {
    }

    public static readonly LocationTypeInstanceTypeOffering Region = new("region");

    public static readonly LocationTypeInstanceTypeOffering AvailabilityZone = new("availability-zone");

    public static readonly LocationTypeInstanceTypeOffering AvailabilityZoneId = new("availability-zone-id");

    public static readonly LocationTypeInstanceTypeOffering Outpost = new("outpost");

    public TResult Match<TResult>(Func<TResult> onRegion,
        Func<TResult> onAvailabilityZone,
        Func<TResult> onAvailabilityZoneId,
        Func<TResult> onOutpost,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Region => onRegion(),
            _ when this == AvailabilityZone => onAvailabilityZone(),
            _ when this == AvailabilityZoneId => onAvailabilityZoneId(),
            _ when this == Outpost => onOutpost(),
            _ => otherwise(Value)
        };

    public void Match(Action onRegion,
        Action onAvailabilityZone,
        Action onAvailabilityZoneId,
        Action onOutpost,
        Action<string> otherwise)
    {
        if (this == Region) onRegion();
        else if (this == AvailabilityZone) onAvailabilityZone();
        else if (this == AvailabilityZoneId) onAvailabilityZoneId();
        else if (this == Outpost) onOutpost();
        else otherwise(Value);
    }
}
