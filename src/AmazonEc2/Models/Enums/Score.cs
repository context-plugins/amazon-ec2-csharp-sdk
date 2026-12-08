using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// How well the combination can support the requested capacity right now. high means that the combination holds several times the requested amount. medium means that it can cover the request with little to spare. low means that it holds less than the requested amount.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Score>))]
public sealed class Score : OpenStringEnum<Score>
{
    private Score(string value) : base(value)
    {
    }

    public static readonly Score High = new("high");

    public static readonly Score Medium = new("medium");

    public static readonly Score Low = new("low");

    public static readonly Score Unsupported = new("unsupported");

    public TResult Match<TResult>(Func<TResult> onHigh,
        Func<TResult> onMedium,
        Func<TResult> onLow,
        Func<TResult> onUnsupported,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == High => onHigh(),
            _ when this == Medium => onMedium(),
            _ when this == Low => onLow(),
            _ when this == Unsupported => onUnsupported(),
            _ => otherwise(Value)
        };

    public void Match(Action onHigh, Action onMedium, Action onLow, Action onUnsupported, Action<string> otherwise)
    {
        if (this == High) onHigh();
        else if (this == Medium) onMedium();
        else if (this == Low) onLow();
        else if (this == Unsupported) onUnsupported();
        else otherwise(Value);
    }
}
