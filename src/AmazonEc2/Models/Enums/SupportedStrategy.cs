using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SupportedStrategy>))]
public sealed class SupportedStrategy : OpenStringEnum<SupportedStrategy>
{
    private SupportedStrategy(string value) : base(value)
    {
    }

    public static readonly SupportedStrategy Cluster = new("cluster");

    public static readonly SupportedStrategy Partition = new("partition");

    public static readonly SupportedStrategy Spread = new("spread");

    public TResult Match<TResult>(Func<TResult> onCluster,
        Func<TResult> onPartition,
        Func<TResult> onSpread,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Cluster => onCluster(),
            _ when this == Partition => onPartition(),
            _ when this == Spread => onSpread(),
            _ => otherwise(Value)
        };

    public void Match(Action onCluster, Action onPartition, Action onSpread, Action<string> otherwise)
    {
        if (this == Cluster) onCluster();
        else if (this == Partition) onPartition();
        else if (this == Spread) onSpread();
        else otherwise(Value);
    }
}
