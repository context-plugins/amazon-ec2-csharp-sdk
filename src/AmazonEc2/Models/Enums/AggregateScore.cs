using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The score for all instance type and Availability Zone combinations in the request together. A high aggregate score with lower individual scores means that no single combination can support the full request, but the combinations together can.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AggregateScore>))]
public sealed class AggregateScore : OpenStringEnum<AggregateScore>
{
    private AggregateScore(string value) : base(value)
    {
    }

    public static readonly AggregateScore High = new("high");

    public static readonly AggregateScore Medium = new("medium");

    public static readonly AggregateScore Low = new("low");

    public static readonly AggregateScore Unsupported = new("unsupported");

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
