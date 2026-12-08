using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The period used for the network performance request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PeriodDataResponse>))]
public sealed class PeriodDataResponse : OpenStringEnum<PeriodDataResponse>
{
    private PeriodDataResponse(string value) : base(value)
    {
    }

    public static readonly PeriodDataResponse FiveMinutes = new("five-minutes");

    public static readonly PeriodDataResponse FifteenMinutes = new("fifteen-minutes");

    public static readonly PeriodDataResponse OneHour = new("one-hour");

    public static readonly PeriodDataResponse ThreeHours = new("three-hours");

    public static readonly PeriodDataResponse OneDay = new("one-day");

    public static readonly PeriodDataResponse OneWeek = new("one-week");

    public TResult Match<TResult>(Func<TResult> onFiveMinutes,
        Func<TResult> onFifteenMinutes,
        Func<TResult> onOneHour,
        Func<TResult> onThreeHours,
        Func<TResult> onOneDay,
        Func<TResult> onOneWeek,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FiveMinutes => onFiveMinutes(),
            _ when this == FifteenMinutes => onFifteenMinutes(),
            _ when this == OneHour => onOneHour(),
            _ when this == ThreeHours => onThreeHours(),
            _ when this == OneDay => onOneDay(),
            _ when this == OneWeek => onOneWeek(),
            _ => otherwise(Value)
        };

    public void Match(Action onFiveMinutes,
        Action onFifteenMinutes,
        Action onOneHour,
        Action onThreeHours,
        Action onOneDay,
        Action onOneWeek,
        Action<string> otherwise)
    {
        if (this == FiveMinutes) onFiveMinutes();
        else if (this == FifteenMinutes) onFifteenMinutes();
        else if (this == OneHour) onOneHour();
        else if (this == ThreeHours) onThreeHours();
        else if (this == OneDay) onOneDay();
        else if (this == OneWeek) onOneWeek();
        else otherwise(Value);
    }
}
