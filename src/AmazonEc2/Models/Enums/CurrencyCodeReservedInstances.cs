using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The currency of the Reserved Instance. It's specified using ISO 4217 standard currency codes. At this time, the only supported currency is USD.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CurrencyCodeReservedInstances>))]
public sealed class CurrencyCodeReservedInstances : OpenStringEnum<CurrencyCodeReservedInstances>
{
    private CurrencyCodeReservedInstances(string value) : base(value)
    {
    }

    public static readonly CurrencyCodeReservedInstances Usd = new("USD");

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
