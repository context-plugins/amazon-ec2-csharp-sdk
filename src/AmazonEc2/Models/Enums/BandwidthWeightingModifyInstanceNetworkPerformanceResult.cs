using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Contains the updated configuration for bandwidth weighting on the specified instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BandwidthWeightingModifyInstanceNetworkPerformanceResult>))]
public sealed class BandwidthWeightingModifyInstanceNetworkPerformanceResult : OpenStringEnum<BandwidthWeightingModifyInstanceNetworkPerformanceResult>
{
    private BandwidthWeightingModifyInstanceNetworkPerformanceResult(string value) : base(value)
    {
    }

    public static readonly BandwidthWeightingModifyInstanceNetworkPerformanceResult Default = new("default");

    public static readonly BandwidthWeightingModifyInstanceNetworkPerformanceResult Vpc1 = new("vpc-1");

    public static readonly BandwidthWeightingModifyInstanceNetworkPerformanceResult Ebs1 = new("ebs-1");

    public TResult Match<TResult>(Func<TResult> onDefault,
        Func<TResult> onVpc1,
        Func<TResult> onEbs1,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Default => onDefault(),
            _ when this == Vpc1 => onVpc1(),
            _ when this == Ebs1 => onEbs1(),
            _ => otherwise(Value)
        };

    public void Match(Action onDefault, Action onVpc1, Action onEbs1, Action<string> otherwise)
    {
        if (this == Default) onDefault();
        else if (this == Vpc1) onVpc1();
        else if (this == Ebs1) onEbs1();
        else otherwise(Value);
    }
}
