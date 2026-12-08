using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

/// <summary>
/// When you configure network bandwidth weighting, you can boost baseline bandwidth for either networking or EBS by up to 25%. The total available baseline bandwidth for your instance remains the same. The default option uses the standard bandwidth configuration for your instance type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<BandwidthWeightingLaunchTemplateNetworkPerformanceOptions>))]
public sealed class BandwidthWeightingLaunchTemplateNetworkPerformanceOptions : OpenStringEnum<BandwidthWeightingLaunchTemplateNetworkPerformanceOptions>
{
    private BandwidthWeightingLaunchTemplateNetworkPerformanceOptions(string value) : base(value)
    {
    }

    public static readonly BandwidthWeightingLaunchTemplateNetworkPerformanceOptions Default = new("default");

    public static readonly BandwidthWeightingLaunchTemplateNetworkPerformanceOptions Vpc1 = new("vpc-1");

    public static readonly BandwidthWeightingLaunchTemplateNetworkPerformanceOptions Ebs1 = new("ebs-1");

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
