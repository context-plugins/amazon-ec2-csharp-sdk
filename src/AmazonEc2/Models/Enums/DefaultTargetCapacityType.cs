using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The default target capacity type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DefaultTargetCapacityType>))]
public sealed class DefaultTargetCapacityType : OpenStringEnum<DefaultTargetCapacityType>
{
    private DefaultTargetCapacityType(string value) : base(value)
    {
    }

    public static readonly DefaultTargetCapacityType Spot = new("spot");

    public static readonly DefaultTargetCapacityType OnDemand = new("on-demand");

    public static readonly DefaultTargetCapacityType CapacityBlock = new("capacity-block");

    public static readonly DefaultTargetCapacityType ReservedCapacity = new("reserved-capacity");

    public TResult Match<TResult>(Func<TResult> onSpot,
        Func<TResult> onOnDemand,
        Func<TResult> onCapacityBlock,
        Func<TResult> onReservedCapacity,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Spot => onSpot(),
            _ when this == OnDemand => onOnDemand(),
            _ when this == CapacityBlock => onCapacityBlock(),
            _ when this == ReservedCapacity => onReservedCapacity(),
            _ => otherwise(Value)
        };

    public void Match(Action onSpot,
        Action onOnDemand,
        Action onCapacityBlock,
        Action onReservedCapacity,
        Action<string> otherwise)
    {
        if (this == Spot) onSpot();
        else if (this == OnDemand) onOnDemand();
        else if (this == CapacityBlock) onCapacityBlock();
        else if (this == ReservedCapacity) onReservedCapacity();
        else otherwise(Value);
    }
}
