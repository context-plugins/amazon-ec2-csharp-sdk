using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The day on which the time range ends.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EndWeekDay>))]
public sealed class EndWeekDay : OpenStringEnum<EndWeekDay>
{
    private EndWeekDay(string value) : base(value)
    {
    }

    public static readonly EndWeekDay Sunday = new("sunday");

    public static readonly EndWeekDay Monday = new("monday");

    public static readonly EndWeekDay Tuesday = new("tuesday");

    public static readonly EndWeekDay Wednesday = new("wednesday");

    public static readonly EndWeekDay Thursday = new("thursday");

    public static readonly EndWeekDay Friday = new("friday");

    public static readonly EndWeekDay Saturday = new("saturday");

    public TResult Match<TResult>(Func<TResult> onSunday,
        Func<TResult> onMonday,
        Func<TResult> onTuesday,
        Func<TResult> onWednesday,
        Func<TResult> onThursday,
        Func<TResult> onFriday,
        Func<TResult> onSaturday,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sunday => onSunday(),
            _ when this == Monday => onMonday(),
            _ when this == Tuesday => onTuesday(),
            _ when this == Wednesday => onWednesday(),
            _ when this == Thursday => onThursday(),
            _ when this == Friday => onFriday(),
            _ when this == Saturday => onSaturday(),
            _ => otherwise(Value)
        };

    public void Match(Action onSunday,
        Action onMonday,
        Action onTuesday,
        Action onWednesday,
        Action onThursday,
        Action onFriday,
        Action onSaturday,
        Action<string> otherwise)
    {
        if (this == Sunday) onSunday();
        else if (this == Monday) onMonday();
        else if (this == Tuesday) onTuesday();
        else if (this == Wednesday) onWednesday();
        else if (this == Thursday) onThursday();
        else if (this == Friday) onFriday();
        else if (this == Saturday) onSaturday();
        else otherwise(Value);
    }
}
