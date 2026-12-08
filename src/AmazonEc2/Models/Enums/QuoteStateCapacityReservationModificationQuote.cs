using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The state of the modification quote itself. Possible values are: active - The quote can still be used. expired - The quote can no longer be used. A quote becomes expired at its expirationTime.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QuoteStateCapacityReservationModificationQuote>))]
public sealed class QuoteStateCapacityReservationModificationQuote : OpenStringEnum<QuoteStateCapacityReservationModificationQuote>
{
    private QuoteStateCapacityReservationModificationQuote(string value) : base(value)
    {
    }

    public static readonly QuoteStateCapacityReservationModificationQuote Active = new("active");

    public static readonly QuoteStateCapacityReservationModificationQuote Expired = new("expired");

    public TResult Match<TResult>(Func<TResult> onActive, Func<TResult> onExpired, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onExpired, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
