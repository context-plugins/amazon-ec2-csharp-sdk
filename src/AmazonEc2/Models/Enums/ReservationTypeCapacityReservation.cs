using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of Capacity Reservation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReservationTypeCapacityReservation>))]
public sealed class ReservationTypeCapacityReservation : OpenStringEnum<ReservationTypeCapacityReservation>
{
    private ReservationTypeCapacityReservation(string value) : base(value)
    {
    }

    public static readonly ReservationTypeCapacityReservation Default = new("default");

    public static readonly ReservationTypeCapacityReservation CapacityBlock = new("capacity-block");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onCapacityBlock,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == CapacityBlock => onCapacityBlock(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onCapacityBlock, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == CapacityBlock) onCapacityBlock();
        else otherwise(Value);
    }
}
