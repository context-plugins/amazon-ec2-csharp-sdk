using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The aggregation period used for the data query.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PeriodAmazonElasticComputeCloudOperationsApi>))]
public sealed class PeriodAmazonElasticComputeCloudOperationsApi : OpenStringEnum<PeriodAmazonElasticComputeCloudOperationsApi>
{
    private PeriodAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly PeriodAmazonElasticComputeCloudOperationsApi FiveMinutes = new("five-minutes");

    public static readonly PeriodAmazonElasticComputeCloudOperationsApi FifteenMinutes = new("fifteen-minutes");

    public static readonly PeriodAmazonElasticComputeCloudOperationsApi OneHour = new("one-hour");

    public static readonly PeriodAmazonElasticComputeCloudOperationsApi ThreeHours = new("three-hours");

    public static readonly PeriodAmazonElasticComputeCloudOperationsApi OneDay = new("one-day");

    public static readonly PeriodAmazonElasticComputeCloudOperationsApi OneWeek = new("one-week");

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
