using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The metric data aggregation period, p50, between the specified startDate and endDate. For example, a metric of five_minutes is the median of all the data points gathered within those five minutes. p50 is the only supported metric.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatisticAmazonElasticComputeCloudOperationsApi>))]
public sealed class StatisticAmazonElasticComputeCloudOperationsApi : OpenStringEnum<StatisticAmazonElasticComputeCloudOperationsApi>
{
    private StatisticAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatisticAmazonElasticComputeCloudOperationsApi P50 = new("p50");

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
