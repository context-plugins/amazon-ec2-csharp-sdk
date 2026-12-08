using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The metric used for the network performance request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MetricAmazonElasticComputeCloudOperationsApi>))]
public sealed class MetricAmazonElasticComputeCloudOperationsApi : OpenStringEnum<MetricAmazonElasticComputeCloudOperationsApi>
{
    private MetricAmazonElasticComputeCloudOperationsApi(string value) : base(value)
    {
    }

    public static readonly MetricAmazonElasticComputeCloudOperationsApi AggregateLatency = new("aggregate-latency");

    public TResult Match<TResult>(Func<TResult> onAggregateLatency, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AggregateLatency => onAggregateLatency(),
            _ => otherwise(Value)
        };

    public void Match(Action onAggregateLatency, Action<string> otherwise)
    {
        if (this == AggregateLatency) onAggregateLatency();
        else otherwise(Value);
    }
}
