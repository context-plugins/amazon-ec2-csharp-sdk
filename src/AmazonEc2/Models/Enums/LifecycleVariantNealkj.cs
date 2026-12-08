using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates if the instance that was launched is a Spot, On-Demand, Capacity Block for ML, or interruptible Capacity Reservation instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LifecycleVariantNealkj>))]
public sealed class LifecycleVariantNealkj : OpenStringEnum<LifecycleVariantNealkj>
{
    private LifecycleVariantNealkj(string value) : base(value)
    {
    }

    public static readonly LifecycleVariantNealkj Spot = new("spot");

    public static readonly LifecycleVariantNealkj OnDemand = new("on-demand");

    public static readonly LifecycleVariantNealkj InterruptibleCapacityReservation = new(
        "interruptible-capacity-reservation");

    public static readonly LifecycleVariantNealkj CapacityBlock = new("capacity-block");

    public TResult Match<TResult>(Func<TResult> onSpot,
        Func<TResult> onOnDemand,
        Func<TResult> onInterruptibleCapacityReservation,
        Func<TResult> onCapacityBlock,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Spot => onSpot(),
            _ when this == OnDemand => onOnDemand(),
            _ when this == InterruptibleCapacityReservation => onInterruptibleCapacityReservation(),
            _ when this == CapacityBlock => onCapacityBlock(),
            _ => otherwise(Value)
        };

    public void Match(Action onSpot,
        Action onOnDemand,
        Action onInterruptibleCapacityReservation,
        Action onCapacityBlock,
        Action<string> otherwise)
    {
        if (this == Spot) onSpot();
        else if (this == OnDemand) onOnDemand();
        else if (this == InterruptibleCapacityReservation) onInterruptibleCapacityReservation();
        else if (this == CapacityBlock) onCapacityBlock();
        else otherwise(Value);
    }
}
