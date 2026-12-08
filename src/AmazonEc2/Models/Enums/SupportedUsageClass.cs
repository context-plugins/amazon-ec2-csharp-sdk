using System;
using System.Text.Json.Serialization;
using AmazonEc2.Core.Enum;

namespace AmazonEc2.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SupportedUsageClass>))]
public sealed class SupportedUsageClass : OpenStringEnum<SupportedUsageClass>
{
    private SupportedUsageClass(string value) : base(value)
    {
    }

    public static readonly SupportedUsageClass Spot = new("spot");

    public static readonly SupportedUsageClass OnDemand = new("on-demand");

    public static readonly SupportedUsageClass CapacityBlock = new("capacity-block");

    public TResult Match<TResult>(Func<TResult> onSpot,
        Func<TResult> onOnDemand,
        Func<TResult> onCapacityBlock,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Spot => onSpot(),
            _ when this == OnDemand => onOnDemand(),
            _ when this == CapacityBlock => onCapacityBlock(),
            _ => otherwise(Value)
        };

    public void Match(Action onSpot, Action onOnDemand, Action onCapacityBlock, Action<string> otherwise)
    {
        if (this == Spot) onSpot();
        else if (this == OnDemand) onOnDemand();
        else if (this == CapacityBlock) onCapacityBlock();
        else otherwise(Value);
    }
}
