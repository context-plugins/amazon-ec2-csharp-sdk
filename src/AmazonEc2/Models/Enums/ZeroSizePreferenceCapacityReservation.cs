using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The zero-size preference configured for the interruptible Capacity Reservation. A value of retain keeps the interruptible Capacity Reservation active at zero capacity when you reduce its allocation to zero. A value of default cancels the interruptible Capacity Reservation when you reduce its allocation to zero.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ZeroSizePreferenceCapacityReservation>))]
public sealed class ZeroSizePreferenceCapacityReservation : OpenStringEnum<ZeroSizePreferenceCapacityReservation>
{
    private ZeroSizePreferenceCapacityReservation(string value) : base(value)
    {
    }

    public static readonly ZeroSizePreferenceCapacityReservation Retain = new("retain");

    public static readonly ZeroSizePreferenceCapacityReservation Default = new("default");

    public TResult Match<TResult>(Func<TResult> onRetain, Func<TResult> onDefault, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Retain => onRetain(),
            _ when this == Default => onDefault(),
            _ => otherwise(Value)
        };

    public void Match(Action onRetain, Action onDefault, Action<string> otherwise)
    {
        if (this == Retain) onRetain();
        else if (this == Default) onDefault();
        else otherwise(Value);
    }
}
