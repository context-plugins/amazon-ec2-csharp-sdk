using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The payment option selected for this reservation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentOptionHostReservation>))]
public sealed class PaymentOptionHostReservation : OpenStringEnum<PaymentOptionHostReservation>
{
    private PaymentOptionHostReservation(string value) : base(value)
    {
    }

    public static readonly PaymentOptionHostReservation AllUpfront = new("AllUpfront");

    public static readonly PaymentOptionHostReservation PartialUpfront = new("PartialUpfront");

    public static readonly PaymentOptionHostReservation NoUpfront = new("NoUpfront");

    public TResult Match<TResult>(Func<TResult> onAllUpfront,
        Func<TResult> onPartialUpfront,
        Func<TResult> onNoUpfront,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AllUpfront => onAllUpfront(),
            _ when this == PartialUpfront => onPartialUpfront(),
            _ when this == NoUpfront => onNoUpfront(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllUpfront, Action onPartialUpfront, Action onNoUpfront, Action<string> otherwise)
    {
        if (this == AllUpfront) onAllUpfront();
        else if (this == PartialUpfront) onPartialUpfront();
        else if (this == NoUpfront) onNoUpfront();
        else otherwise(Value);
    }
}
