using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The metric used for the disabled subscription.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MetricVariantGyodbk>))]
public sealed class MetricVariantGyodbk : OpenStringEnum<MetricVariantGyodbk>
{
    private MetricVariantGyodbk(string value) : base(value)
    {
    }

    public static readonly MetricVariantGyodbk AggregateLatency = new("aggregate-latency");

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
