using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The currency in which the upfrontPrice and hourlyPrice amounts are specified. At this time, the only supported currency is USD.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CurrencyCodeHostReservation>))]
public sealed class CurrencyCodeHostReservation : OpenStringEnum<CurrencyCodeHostReservation>
{
    private CurrencyCodeHostReservation(string value) : base(value)
    {
    }

    public static readonly CurrencyCodeHostReservation Usd = new("USD");

    public TResult Match<TResult>(Func<TResult> onUsd, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Usd => onUsd(),
            _ => otherwise(Value)
        };

    public void Match(Action onUsd, Action<string> otherwise)
    {
        if (this == Usd) onUsd();
        else otherwise(Value);
    }
}
