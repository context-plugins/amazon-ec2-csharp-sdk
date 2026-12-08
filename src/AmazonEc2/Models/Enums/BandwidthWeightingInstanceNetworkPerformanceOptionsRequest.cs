using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// Specify the bandwidth weighting option to boost the associated type of baseline bandwidth, as follows: default This option uses the standard bandwidth configuration for your instance type. vpc-1 This option boosts your networking baseline bandwidth and reduces your EBS baseline bandwidth. ebs-1 This option boosts your EBS baseline bandwidth and reduces your networking baseline bandwidth.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BandwidthWeightingInstanceNetworkPerformanceOptionsRequest>))]
public sealed class BandwidthWeightingInstanceNetworkPerformanceOptionsRequest : OpenStringEnum<BandwidthWeightingInstanceNetworkPerformanceOptionsRequest>
{
    private BandwidthWeightingInstanceNetworkPerformanceOptionsRequest(string value) : base(value)
    {
    }

    public static readonly BandwidthWeightingInstanceNetworkPerformanceOptionsRequest Default = new("default");

    public static readonly BandwidthWeightingInstanceNetworkPerformanceOptionsRequest Vpc1 = new("vpc-1");

    public static readonly BandwidthWeightingInstanceNetworkPerformanceOptionsRequest Ebs1 = new("ebs-1");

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
