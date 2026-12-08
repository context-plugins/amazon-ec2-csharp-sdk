using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The type of end date for the capacity reservation. This indicates whether the reservation has a fixed end date, is open-ended, or follows a specific termination pattern.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ReservationEndDateType>))]
public sealed class ReservationEndDateType : OpenStringEnum<ReservationEndDateType>
{
    private ReservationEndDateType(string value) : base(value)
    {
    }

    public static readonly ReservationEndDateType Limited = new("limited");

    public static readonly ReservationEndDateType Unlimited = new("unlimited");

    public TResult Match<TResult>(Func<TResult> onLimited,
        Func<TResult> onUnlimited,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Limited => onLimited(),
            _ when this == Unlimited => onUnlimited(),
            _ => otherwise(Value)
        };

    public void Match(Action onLimited, Action onUnlimited, Action<string> otherwise)
    {
        if (this == Limited) onLimited();
        else if (this == Unlimited) onUnlimited();
        else otherwise(Value);
    }
}
