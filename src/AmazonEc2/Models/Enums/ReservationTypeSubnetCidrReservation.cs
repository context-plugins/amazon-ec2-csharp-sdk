using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of reservation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReservationTypeSubnetCidrReservation>))]
public sealed class ReservationTypeSubnetCidrReservation : OpenStringEnum<ReservationTypeSubnetCidrReservation>
{
    private ReservationTypeSubnetCidrReservation(string value) : base(value)
    {
    }

    public static readonly ReservationTypeSubnetCidrReservation Prefix = new("prefix");

    public static readonly ReservationTypeSubnetCidrReservation Explicit = new("explicit");

    public TResult Match<TResult>(Func<TResult> onPrefix, Func<TResult> onExplicit, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Prefix => onPrefix(),
            _ when this == Explicit => onExplicit(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrefix, Action onExplicit, Action<string> otherwise)
    {
        if (this == Prefix) onPrefix();
        else if (this == Explicit) onExplicit();
        else otherwise(Value);
    }
}
