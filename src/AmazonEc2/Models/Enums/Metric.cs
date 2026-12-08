using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The metric used for the subscription.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Metric>))]
public sealed class Metric : OpenStringEnum<Metric>
{
    private Metric(string value) : base(value)
    {
    }

    public static readonly Metric AggregateLatency = new("aggregate-latency");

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
