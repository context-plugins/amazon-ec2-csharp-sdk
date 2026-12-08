using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Indicates whether this is a Spot Instance or a Scheduled Instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<InstanceLifecycle>))]
public sealed class InstanceLifecycle : OpenStringEnum<InstanceLifecycle>
{
    private InstanceLifecycle(string value) : base(value)
    {
    }

    public static readonly InstanceLifecycle Spot = new("spot");

    public static readonly InstanceLifecycle Scheduled = new("scheduled");

    public static readonly InstanceLifecycle CapacityBlock = new("capacity-block");

    public static readonly InstanceLifecycle InterruptibleCapacityReservation = new(
        "interruptible-capacity-reservation");

    public TResult Match<TResult>(Func<TResult> onSpot,
        Func<TResult> onScheduled,
        Func<TResult> onCapacityBlock,
        Func<TResult> onInterruptibleCapacityReservation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Spot => onSpot(),
            _ when this == Scheduled => onScheduled(),
            _ when this == CapacityBlock => onCapacityBlock(),
            _ when this == InterruptibleCapacityReservation => onInterruptibleCapacityReservation(),
            _ => otherwise(Value)
        };

    public void Match(Action onSpot,
        Action onScheduled,
        Action onCapacityBlock,
        Action onInterruptibleCapacityReservation,
        Action<string> otherwise)
    {
        if (this == Spot) onSpot();
        else if (this == Scheduled) onScheduled();
        else if (this == CapacityBlock) onCapacityBlock();
        else if (this == InterruptibleCapacityReservation) onInterruptibleCapacityReservation();
        else otherwise(Value);
    }
}
