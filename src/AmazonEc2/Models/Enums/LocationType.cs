using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The location type. availability-zone - The Availability Zone. When you specify a location filter, it must be an Availability Zone for the current Region. availability-zone-id - The AZ ID. When you specify a location filter, it must be an AZ ID for the current Region. outpost - The Outpost ARN. When you specify a location filter, it must be an Outpost ARN for the current Region. region - The current Region. If you specify a location filter, it must match the current Region.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LocationType>))]
public sealed class LocationType : OpenStringEnum<LocationType>
{
    private LocationType(string value) : base(value)
    {
    }

    public static readonly LocationType Region = new("region");

    public static readonly LocationType AvailabilityZone = new("availability-zone");

    public static readonly LocationType AvailabilityZoneId = new("availability-zone-id");

    public static readonly LocationType Outpost = new("outpost");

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
