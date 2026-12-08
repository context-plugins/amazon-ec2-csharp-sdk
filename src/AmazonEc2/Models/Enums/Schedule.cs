using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The frequency at which data exports are generated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Schedule>))]
public sealed class Schedule : OpenStringEnum<Schedule>
{
    private Schedule(string value) : base(value)
    {
    }

    public static readonly Schedule Hourly = new("hourly");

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
