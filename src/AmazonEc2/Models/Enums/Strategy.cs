using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// The placement strategy.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Strategy>))]
public sealed class Strategy : OpenStringEnum<Strategy>
{
    private Strategy(string value) : base(value)
    {
    }

    public static readonly Strategy Cluster = new("cluster");

    public static readonly Strategy Spread = new("spread");

    public static readonly Strategy Partition = new("partition");

    public static readonly Strategy PrecisionTime = new("precision-time");

    public TResult Match<TResult>(Func<TResult> onCluster,
        Func<TResult> onSpread,
        Func<TResult> onPartition,
        Func<TResult> onPrecisionTime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cluster => onCluster(),
            _ when this == Spread => onSpread(),
            _ when this == Partition => onPartition(),
            _ when this == PrecisionTime => onPrecisionTime(),
            _ => otherwise(Value)
        };

    public void Match(Action onCluster,
        Action onSpread,
        Action onPartition,
        Action onPrecisionTime,
        Action<string> otherwise)
    {
        if (this == Cluster) onCluster();
        else if (this == Spread) onSpread();
        else if (this == Partition) onPartition();
        else if (this == PrecisionTime) onPrecisionTime();
        else otherwise(Value);
    }
}
