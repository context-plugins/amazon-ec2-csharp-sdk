using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The currency of the offering.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CurrencyCode>))]
public sealed class CurrencyCode : OpenStringEnum<CurrencyCode>
{
    private CurrencyCode(string value) : base(value)
    {
    }

    public static readonly CurrencyCode Usd = new("USD");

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
