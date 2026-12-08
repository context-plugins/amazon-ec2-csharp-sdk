using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The statistic used for the subscription.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Statistic>))]
public sealed class Statistic : OpenStringEnum<Statistic>
{
    private Statistic(string value) : base(value)
    {
    }

    public static readonly Statistic P50 = new("p50");

    public TResult Match<TResult>(Func<TResult> onP50, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == P50 => onP50(),
            _ => otherwise(Value)
        };

    public void Match(Action onP50, Action<string> otherwise)
    {
        if (this == P50) onP50();
        else otherwise(Value);
    }
}
