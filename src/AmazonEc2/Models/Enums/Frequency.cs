using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The frequency of the recurring charge.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Frequency>))]
public sealed class Frequency : OpenStringEnum<Frequency>
{
    private Frequency(string value) : base(value)
    {
    }

    public static readonly Frequency Hourly = new("Hourly");

    public TResult Match<TResult>(Func<TResult> onHourly, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Hourly => onHourly(),
            _ => otherwise(Value)
        };

    public void Match(Action onHourly, Action<string> otherwise)
    {
        if (this == Hourly) onHourly();
        else otherwise(Value);
    }
}
